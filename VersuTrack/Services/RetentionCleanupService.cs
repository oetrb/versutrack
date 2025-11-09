using Microsoft.EntityFrameworkCore;
using VersuTrack.Data;
using VersuTrack.Models;

namespace VersuTrack.Services
{
    public class RetentionCleanupService : BackgroundService
    {
        private readonly IServiceProvider _services;
        private readonly ILogger<RetentionCleanupService> _logger;
        private readonly IConfiguration _config;

        public RetentionCleanupService(IServiceProvider services, ILogger<RetentionCleanupService> logger, IConfiguration config)
        {
            _services = services;
            _logger = logger;
            _config = config;
        }

        protected override async System.Threading.Tasks.Task ExecuteAsync(CancellationToken stoppingToken)
        {
            // Run loop until app shuts down
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await CleanUpExpiredDocuments(stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error running retention cleanup.");
                }

                // Wait 24h before running again
                await System.Threading.Tasks.Task.Delay(TimeSpan.FromHours(24), stoppingToken);
            }
        }

        private async System.Threading.Tasks.Task CleanUpExpiredDocuments(CancellationToken stoppingToken)
        {
            using var scope = _services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<VersuTrackContext>();

            var expiredDocs = await db.Documents
                .Where(d => d.RetentionUntil != null && d.RetentionUntil < DateTime.UtcNow && !d.IsDeleted)
                .ToListAsync(stoppingToken);

            if (!expiredDocs.Any())
            {
                _logger.LogInformation("No expired documents found at {Time}.", DateTime.UtcNow);
                return;
            }

            string fileRoot = _config["Storage:RootPath"]!;

            foreach (var doc in expiredDocs)
            {
                try
                {
                    // Soft delete in DB
                    doc.IsDeleted = true;

                    // Physically delete file from disk
                    var relativePath = BuildRelativePath(doc);
                    var fullPath = Path.Combine(fileRoot, relativePath);

                    if (File.Exists(fullPath))
                    {
                        File.Delete(fullPath);
                        _logger.LogInformation("Deleted file {Path} for Document {Id}.", fullPath, doc.DocumentId);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to delete Document {Id}.", doc.DocumentId);
                }
            }

            await db.SaveChangesAsync(stoppingToken);
        }

        private string BuildRelativePath(Document doc)
        {
            var year = doc.UploadedAt.Year.ToString();
            return doc.ProjectId != null
                ? Path.Combine("projects", doc.Project!.ProjectCode, doc.DocType.ToString(), year)
                : Path.Combine("animals", doc.Animal!.AnimalNumber, doc.DocType.ToString(), year);
        }
    }
}

