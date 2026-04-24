namespace ModusClient.Contracts;

public sealed class DeviceIdentity
{
    public string SerialNumber { get; set; } = string.Empty;
    public string FirmwareVersion { get; set; } = string.Empty;
    public string HardwareVersion { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
}
