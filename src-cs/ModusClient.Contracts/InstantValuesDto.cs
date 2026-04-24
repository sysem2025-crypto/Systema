namespace ModusClient.Contracts;

public sealed class InstantValuesDto
{
    public double Pressure { get; set; }
    public double Temperature { get; set; }
    public double Z { get; set; }
    public double C { get; set; }
    public uint Vm { get; set; }
    public uint Vb { get; set; }
    public uint Ve { get; set; }
}
