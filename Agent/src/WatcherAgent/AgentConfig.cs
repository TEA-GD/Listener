using System.Net;

namespace WatcherAgent;

internal sealed class AgentConfig
{
    public string mail_token { get; set; } = "";
    public int mail_port { get; set; } = 58766;
    public string device_category { get; set; } = "legacy";
    public bool endy_tls { get; set; }
    public string endy_token { get; set; } = "";
    public string agent_id { get; set; } = "";
    public string spool_dir { get; set; } = "";
    public bool collect_udp { get; set; } = true;
    public string collector_host { get; set; } = CollectorSettings.Host;
    public int collector_port { get; set; } = CollectorSettings.Port;

    public void ValidateCollector()
    {
        WatcherShared.DeviceCategories.Validate(device_category);
        if (endy_token is null || (endy_token.Length != 0 &&
            (endy_token.Length != 64 || !endy_token.All(Uri.IsHexDigit))))
            throw new ArgumentException("endy_token must be empty or contain exactly 64 hexadecimal characters.");
        collector_host = collector_host?.Trim() ?? "";
        if (string.IsNullOrEmpty(collector_host) || Uri.CheckHostName(collector_host) == UriHostNameType.Unknown)
            throw new ArgumentException("Enter a collector DNS hostname, such as collector.example.local (no http://, path or port). IP addresses are also supported.");
        if (collector_port is < 1 or > 65535)
            throw new ArgumentException("Collector port must be between 1 and 65535.");
    }
}
