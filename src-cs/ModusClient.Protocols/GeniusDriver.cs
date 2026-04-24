using ModusClient.Contracts;

namespace ModusClient.Protocols;

public sealed class GeniusDriver : BaseProtocolDriver
{
    public override ProtocolKind Protocol => ProtocolKind.Genius;

    public override Task<InstantValuesDto?> ReadInstantValuesAsync(CancellationToken cancellationToken = default)
    {
        if (!IsConnected)
        {
            return Task.FromResult<InstantValuesDto?>(null);
        }

        return Task.FromResult<InstantValuesDto?>(new InstantValuesDto
        {
            Pressure = 1.234,
            Temperature = 22.4,
            Z = 0.998,
            C = 1.012,
            Vm = 1245,
            Vb = 1180,
            Ve = 14
        });
    }
}
