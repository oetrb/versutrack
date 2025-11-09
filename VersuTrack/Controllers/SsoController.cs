using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.DirectoryServices.Protocols;
using VersuTrack.Auth;
using VersuTrack.Configuration;
using VersuTrack.Data;
using VersuTrack.Models;
using VersuTrack.Services;

namespace VersuTrack.Controllers
{
    [Route("sso")]
    [ApiController]
    public class SsoController : ControllerBase
    {
        private readonly VersuTrackContext _context;
        private readonly TokenService _tokenService;
        private readonly LdapOptions _ldapOptions;
        private readonly ILogger<SsoController> _logger;

        public SsoController(
            VersuTrackContext context,
            TokenService tokenService,
            IOptions<LdapOptions> ldapOptions,
            ILogger<SsoController> logger)
        {
            _context = context;
            _tokenService = tokenService;
            _ldapOptions = ldapOptions.Value;
            _logger = logger;
        }

        [HttpPost("callback")]
        public async Task<IActionResult> SsoCallback([FromHeader(Name = "uid")] string uid,
                                                    [FromHeader(Name = "displayName")] string displayName,
                                                    [FromHeader(Name = "mail")] string? mail)
        {
            if (string.IsNullOrEmpty(uid))
                return BadRequest(new { message = "Missing uid header from Shibboleth" });

            _logger.LogInformation("SSO login attempt from {Uid}", uid);

            string? groups = null;

            try
            {
                using var ldap = new LdapConnection(new LdapDirectoryIdentifier(_ldapOptions.Host, _ldapOptions.Port));
                ldap.SessionOptions.SecureSocketLayer = _ldapOptions.UseLdaps;
                ldap.AuthType = AuthType.Negotiate;

                ldap.Bind();

                var searchRequest = new SearchRequest(
                    _ldapOptions.BaseDn,
                    $"(uid={uid})",
                    SearchScope.Subtree,
                    new[] { "mail", "memberOf" });

                var searchResponse = (SearchResponse)ldap.SendRequest(searchRequest);
                var entry = searchResponse.Entries.Cast<SearchResultEntry>().FirstOrDefault();

                if (entry != null)
                {
                    mail ??= entry.Attributes["mail"]?[0]?.ToString();

                    if (entry.Attributes.Contains("memberOf"))
                        groups = string.Join(",", entry.Attributes["memberOf"].GetValues(typeof(string)));
                }

                _logger.LogInformation("LDAP lookup successful for {Uid}", uid);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "LDAP lookup failed for {Uid}", uid);
            }

            var role = MapRole(groups);

            // Try to find existing user
            var user = await _context.Users.FirstOrDefaultAsync(u => u.ExternalId == uid);

            if (user == null)
            {
                user = new User
                {
                    ExternalId = uid,
                    DisplayName = displayName,
                    Email = mail,
                    Role = role
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                _logger.LogInformation("New user created: {Uid} with role {Role}", uid, role);
            }
            else
            {
                user.DisplayName = displayName ?? user.DisplayName;
                user.Email = mail ?? user.Email;
                user.Role = role;
                await _context.SaveChangesAsync();

                _logger.LogInformation("Existing user {Uid} updated with role {Role}", uid, role);
            }

            var token = _tokenService.GenerateToken(user);

            // Frontend expects redirect to /sso/callback?token=JWT-TOKEN
            return Redirect($"/sso/callback?token={token}");
        }

        private string MapRole(string? groups)
        {
            if (groups?.Contains("VersuTrack-Admin", StringComparison.OrdinalIgnoreCase) == true)
                return Roles.Admin;
            if (groups?.Contains("VersuTrack-Facility", StringComparison.OrdinalIgnoreCase) == true)
                return Roles.FacilityManager;
            if (groups?.Contains("VersuTrack-Vet", StringComparison.OrdinalIgnoreCase) == true)
                return Roles.Veterinarian;
            if (groups?.Contains("VersuTrack-PI-", StringComparison.OrdinalIgnoreCase) == true)
                return Roles.PI;
            if (groups?.Contains("VersuTrack-Member-", StringComparison.OrdinalIgnoreCase) == true)
                return Roles.ProjectMember;

            return Roles.Guest;
        }
    }
}
