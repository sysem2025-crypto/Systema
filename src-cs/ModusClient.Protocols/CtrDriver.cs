using ModusClient.Contracts;

namespace ModusClient.Protocols;

public sealed class CtrDriver : BaseProtocolDriver
{
    public override ProtocolKind Protocol => ProtocolKind.Ctr;

    public override Task<InstantValuesDto?> ReadInstantValuesAsync(CancellationToken cancellationToken = default)
    {
        if (!IsConnected)
        {
            return Task.FromResult<InstantValuesDto?>(null);
        }

        return Task.FromResult<InstantValuesDto?>(new InstantValuesDto
        {
            Pressure = 1.205,
            Temperature = 22.0,
            Z = 1.000,
            C = 1.000,
            Vm = 2210,
            Vb = 2190,
            Ve = 1
        });
    }
}
