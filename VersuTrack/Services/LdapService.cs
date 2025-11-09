using Microsoft.Extensions.Options;
using System.DirectoryServices.Protocols;
using System.Net;
using VersuTrack.Configuration;

namespace VersuTrack.Services
{
    public class LdapService
    {
        private readonly LdapOptions _options;

        public LdapService(IOptions<LdapOptions> options)
        {
            _options = options.Value;
        }

        public bool TestBind(string username, string password)
        {
            try
            {
                var server = $"{_options.Host}:{_options.Port}";
                using var connection = new LdapConnection(server);

                connection.AuthType = AuthType.Basic;
                connection.SessionOptions.SecureSocketLayer = _options.UseLdaps;
                connection.SessionOptions.ProtocolVersion = 3;

                var bindUser = username + _options.UserUpnSuffix;
                connection.Credential = new NetworkCredential(bindUser, password);

                connection.Bind(); // throws if invalid
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"LDAP bind failed: {ex.Message}");
                return false;
            }
        }
    }
}
