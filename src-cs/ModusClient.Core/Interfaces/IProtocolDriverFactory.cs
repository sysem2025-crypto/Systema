using ModusClient.Contracts;

namespace ModusClient.Core.Interfaces;

public interface IProtocolDriverFactory
{
    IProtocolDriver Create(ProtocolKind protocol);
}
