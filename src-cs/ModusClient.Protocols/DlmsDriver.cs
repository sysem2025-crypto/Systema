using ModusClient.Contracts;

namespace ModusClient.Protocols;

public sealed class DlmsDriver : BaseProtocolDriver
{
    public override ProtocolKind Protocol => ProtocolKind.Dlms;

    public override Task<InstantValuesDto?> ReadInstantValuesAsync(CancellationToken cancellationToken = default)
    {
        if (!IsConnected)
        {
            return Task.FromResult<InstantValuesDto?>(null);
        }

        return Task.FromResult<InstantValuesDto?>(new InstantValuesDto
        {
            Pressure = 1.201,
            Temperature = 21.9,
            Z = 0.997,
            C = 1.018,
            Vm = 5432,
            Vb = 5291,
            Ve = 7
        });
    }
}
