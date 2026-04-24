using ModusClient.Contracts;

namespace ModusClient.Core.Interfaces;

public interface IProtocolDriver
{
    ProtocolKind Protocol { get; }
    bool IsConnected { get; }

    Task<OperationResult> ConnectAsync(ConnectionSettings settings, CancellationToken cancellationToken = default);
    Task<OperationResult> DisconnectAsync(CancellationToken cancellationToken = default);
    Task<OperationResult> ProbeAsync(ConnectionSettings settings, CancellationToken cancellationToken = default);
    Task<InstantValuesDto?> ReadInstantValuesAsync(CancellationToken cancellationToken = default);
}
