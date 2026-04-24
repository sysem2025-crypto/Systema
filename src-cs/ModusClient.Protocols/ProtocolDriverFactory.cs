using ModusClient.Contracts;
using ModusClient.Core.Interfaces;

namespace ModusClient.Protocols;

public sealed class ProtocolDriverFactory : IProtocolDriverFactory
{
    public IProtocolDriver Create(ProtocolKind protocol) =>
        protocol switch
        {
            ProtocolKind.Genius => new GeniusDriver(),
            ProtocolKind.Dlms => new DlmsDriver(),
            ProtocolKind.Modbus => new ModbusDriver(),
            ProtocolKind.Ctr => new CtrDriver(),
            _ => throw new ArgumentOutOfRangeException(nameof(protocol), protocol, null)
        };
}
