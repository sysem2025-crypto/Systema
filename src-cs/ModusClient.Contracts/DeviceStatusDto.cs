namespace ModusClient.Contracts;

public sealed class DeviceStatusDto
{
    public bool IsConnected { get; set; }
    public string Summary { get; set; } = string.Empty;
}
