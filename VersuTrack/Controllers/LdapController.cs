using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VersuTrack.Services;

namespace VersuTrack.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LdapController : ControllerBase    //for testing
    {
        private readonly LdapService _ldap;

        public LdapController(LdapService ldap)
        {
            _ldap = ldap;
        }

        [HttpPost("test")]
        public IActionResult Test([FromBody] LdapLoginRequest req)
        {
            var ok = _ldap.TestBind(req.Username, req.Password);
            if (ok)
                return Ok(new { message = "LDAP bind successful!" });
            else
                return Unauthorized(new { message = "LDAP bind failed." });
        }
    }

    public class LdapLoginRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
