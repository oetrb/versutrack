namespace VersuTrack.Configuration
{
    public class LdapOptions                //in appsettings.json
    {
        public string Host { get; set; } = string.Empty;
        public int Port { get; set; }
        public bool UseLdaps { get; set; }
        public string BaseDn { get; set; } = string.Empty;
        public string UserUpnSuffix { get; set; } = string.Empty;
        public int PageSize { get; set; }
        public int SearchTimeoutSeconds { get; set; }
    }
}
