namespace ModusClient.Contracts;

public sealed class ConnectionSettings
{
    public ProtocolKind Protocol { get; set; } = ProtocolKind.Genius;
    public string DllPath { get; set; } = string.Empty;
    public string Host { get; set; } = string.Empty;
    public int Port { get; set; } = 4059;
    public int ComPort { get; set; }
    public int BaudRate { get; set; } = 9600;
    public int TimeoutMs { get; set; } = 2000;
    public int SlaveId { get; set; } = 1;
    public string Notes { get; set; } = string.Empty;
}
