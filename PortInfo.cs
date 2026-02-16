namespace notePort;

public class PortInfo
{
    public int Port { get; set; }
    public string Protocol { get; set; } = string.Empty;
    public string LocalAddress { get; set; } = string.Empty;
    public int ProcessId { get; set; }
    public string ProcessName { get; set; } = string.Empty;
    public string ProcessPath { get; set; } = string.Empty;
    public string Note { get; set; } = string.Empty;
}
