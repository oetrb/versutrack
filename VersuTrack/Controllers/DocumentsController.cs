using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using VersuTrack.Data;
using VersuTrack.Models;
using VersuTrack.Models.Enums;

namespace VersuTrack.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class DocumentsController : ControllerBase
    {
        private readonly VersuTrackContext _context;
        private readonly string _fileRoot;

        private static readonly HashSet<string> AllowedContentTypes = new()
        {
            "application/pdf",
            "image/jpeg"
        };

        public DocumentsController(VersuTrackContext context, IConfiguration config)
        {
            _context = context;
            _fileRoot = config["Storage:RootPath"]     //The rootpath, where the files are saved, is configured in appsettings.json
                ?? throw new InvalidOperationException("Storage:RootPath is not configured in appsettings.json");
        }

        //POST: Upload Document
        [HttpPost("upload")]
        [RequestSizeLimit(5 * 1024 * 1024)] // 5 MB max
        public async Task<IActionResult> UploadDocument(
            IFormFile file,
            [FromForm] string title,
            [FromForm] DocumentType docType,
            [FromForm] int? projectId,
            [FromForm] int? animalId,
            [FromForm] int? roomId,
            [FromForm] DateTime? retentionUntil,
            [FromForm] string? confidentialityLevel)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded.");

            if (!AllowedContentTypes.Contains(file.ContentType))
                return BadRequest("Only PDF and JPEG files are allowed.");

            if (file.Length > 5 * 1024 * 1024)
                return BadRequest("File too large (max 5 MB).");

            // Compute checksum
            string hash;
            using (var sha256 = SHA256.Create())
            using (var stream = file.OpenReadStream())
            {
                var hashBytes = sha256.ComputeHash(stream);
                hash = BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
            }

            //Deduplication
            var duplicate = await _context.Documents.FirstOrDefaultAsync(d =>
            d.Hash == hash &&
            d.DocType == docType &&
            (d.ProjectId == projectId || d.AnimalId == animalId || d.RoomId == roomId));

            if (duplicate != null)
            {
                return Conflict(new
                {
                    message = "Identical file already uploaded for this scope.",
                    existingDocumentId = duplicate.DocumentId
                });
            }

            // Build storage path
            string year = DateTime.UtcNow.Year.ToString();
            string fileName = $"{Guid.NewGuid()}_{Path.GetFileName(file.FileName)}";

            string relativePath;
            if (projectId != null)
            {
                var project = await _context.Projects.FindAsync(projectId);
                if (project == null) return BadRequest("Invalid ProjectId.");
                relativePath = Path.Combine("projects", project.ProjectCode, docType.ToString(), year, fileName);
            }
            else if (animalId != null)
            {
                var animal = await _context.Animals.FindAsync(animalId);
                if (animal == null) return BadRequest("Invalid AnimalId.");
                relativePath = Path.Combine("animals", animal.AnimalNumber, docType.ToString(), year, fileName);
            }
            else if (roomId != null)
            {
                var room = await _context.Rooms.FindAsync(roomId);
                if (room == null) return BadRequest("Invalid RoomId.");
                relativePath = Path.Combine("rooms", room.Name, docType.ToString(), year, fileName);
            }
            else
            {
                return BadRequest("Either ProjectId, AnimalId, or RoomId is required.");
            }

            string fullPath = Path.Combine(_fileRoot, relativePath);
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var document = new Document
            {
                Title = title,
                DocType = docType,
                ProjectId = projectId,
                AnimalId = animalId,
                RoomId = roomId,
                Version = "1.0",
                Hash = hash,
                RelativePath = relativePath,
                ContentType = file.ContentType,
                UploadedBy = User.Identity?.Name ?? "system",
                UploadedAt = DateTime.UtcNow,
                RetentionUntil = retentionUntil,
                ConfidentialityLevel = confidentialityLevel
            };

            _context.Documents.Add(document);
            await _context.SaveChangesAsync();

            return Ok(new { document.DocumentId, document.Title, relativePath });
        }

        //GET: Download Document
        [HttpGet("{id}")]
        public async Task<IActionResult> DownloadDocument(int id)
        {
            var doc = await _context.Documents
                .Include(d => d.Project)
                .Include(d => d.Animal)
                .Include(d => d.Room)
                .FirstOrDefaultAsync(d => d.DocumentId == id);

            if (doc == null) return NotFound();

            string fullPath = Path.Combine(_fileRoot, doc.RelativePath);
            if (!System.IO.File.Exists(fullPath))
                return NotFound("File not found on storage.");

            using (var fs = new FileStream(fullPath, FileMode.Open, FileAccess.Read))
            using (var sha256 = SHA256.Create())
            {
                var currentHash = BitConverter.ToString(sha256.ComputeHash(fs)).Replace("-", "").ToLower();
                if (currentHash != doc.Hash)
                    return BadRequest("File integrity verification failed.");
            }

            return PhysicalFile(fullPath, doc.ContentType, Path.GetFileName(fullPath));
        }

        //GET: List Documents (Metadata) for an Animal
        [HttpGet("animal/{animalId}")]
        public async Task<ActionResult<IEnumerable<object>>> GetDocumentsForAnimal(int animalId)
        {
            var docs = await _context.Documents
                .Where(d => d.AnimalId == animalId)
                .OrderByDescending(d => d.UploadedAt)
                .Select(d => new {
                    d.DocumentId,
                    d.Title,
                    d.DocType,
                    d.Version,
                    d.ContentType,
                    d.UploadedBy,
                    d.UploadedAt,
                    d.RetentionUntil,
                    d.ConfidentialityLevel
                })
                .ToListAsync();

            return Ok(docs);
        }

        //GET: List Documents (Metadata) for a Project
        [HttpGet("project/{projectId}")]
        public async Task<ActionResult<IEnumerable<object>>> GetDocumentsForProject(int projectId)
        {
            var docs = await _context.Documents
                .Where(d => d.ProjectId == projectId)
                .OrderByDescending(d => d.UploadedAt)
                .Select(d => new {
                    d.DocumentId,
                    d.Title,
                    d.DocType,
                    d.Version,
                    d.ContentType,
                    d.UploadedBy,
                    d.UploadedAt,
                    d.RetentionUntil,
                    d.ConfidentialityLevel
                })
                .ToListAsync();

            return Ok(docs);
        }

        //GET: List Documents (Metadata) for a Room
        [HttpGet("room/{roomId}")]
        public async Task<ActionResult<IEnumerable<object>>> GetDocumentsForRoom(int roomId)
        {
            var docs = await _context.Documents
                .Where(d => d.RoomId == roomId)
                .OrderByDescending(d => d.UploadedAt)
                .Select(d => new {
                    d.DocumentId,
                    d.Title,
                    d.DocType,
                    d.Version,
                    d.ContentType,
                    d.UploadedBy,
                    d.UploadedAt,
                    d.RetentionUntil,
                    d.ConfidentialityLevel
                })
                .ToListAsync();

            return Ok(docs);
        }
    }
}
