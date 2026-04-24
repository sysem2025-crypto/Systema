using ModusClient.Contracts;

namespace ModusClient.Protocols;

public sealed class ModbusDriver : BaseProtocolDriver
{
    public override ProtocolKind Protocol => ProtocolKind.Modbus;

    public override Task<InstantValuesDto?> ReadInstantValuesAsync(CancellationToken cancellationToken = default)
    {
        if (!IsConnected)
        {
            return Task.FromResult<InstantValuesDto?>(null);
        }

        return Task.FromResult<InstantValuesDto?>(new InstantValuesDto
        {
            Pressure = 1.198,
            Temperature = 22.1,
            Z = 0.999,
            C = 1.010,
            Vm = 3200,
            Vb = 3088,
            Ve = 3
        });
    }
}
