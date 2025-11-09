using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace VersuTrack.Services
{
    public interface ICurrentUserService
    {
        int? UserId { get; }
        string Username { get; }
        string Role { get; }
        bool IsInRole(string role);
    }

    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _http;

        public CurrentUserService(IHttpContextAccessor http)
        {
            _http = http;
        }

        public int? UserId
        {
            get
            {
                var sub = _http.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier)
                          ?? _http.HttpContext?.User?.FindFirstValue(JwtRegisteredClaimNames.Sub);
                return int.TryParse(sub, out var id) ? id : null;
            }
        }

        public string Username =>
            _http.HttpContext?.User?.Identity?.Name
            ?? _http.HttpContext?.User?.FindFirstValue(JwtRegisteredClaimNames.UniqueName)
            ?? "system";

        public string Role =>
            _http.HttpContext?.User?.FindFirstValue(ClaimTypes.Role) ?? "Guest";

        public bool IsInRole(string role) =>
            _http.HttpContext?.User?.IsInRole(role) ?? false;
    }
}
