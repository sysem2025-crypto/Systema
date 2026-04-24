using ModusClient.Contracts;
using ModusClient.Core.Interfaces;
using ModusClient.Native;

namespace ModusClient.Protocols;

public abstract class BaseProtocolDriver : IProtocolDriver
{
    protected ConnectionSettings? CurrentSettings { get; private set; }

    public abstract ProtocolKind Protocol { get; }

    public bool IsConnected { get; protected set; }

    public virtual Task<OperationResult> ProbeAsync(ConnectionSettings settings, CancellationToken cancellationToken = default)
    {
        if (settings.Protocol is ProtocolKind.Modbus)
        {
            return Task.FromResult(OperationResult.Success("Protocollo Modbus senza DLL nativa."));
        }

        if (string.IsNullOrWhiteSpace(settings.DllPath))
        {
            return Task.FromResult(OperationResult.Failure("Indicare il path della DLL."));
        }

        return Task.FromResult(
            NativeLibraryResolver.CanLoad(settings.DllPath, out var message)
                ? OperationResult.Success(message)
                : OperationResult.Failure(message));
    }

    public virtual Task<OperationResult> ConnectAsync(ConnectionSettings settings, CancellationToken cancellationToken = default)
    {
        CurrentSettings = settings;
        IsConnected = true;
        return Task.FromResult(OperationResult.Success($"{Protocol} connesso in modalita' stub."));
    }

    public virtual Task<OperationResult> DisconnectAsync(CancellationToken cancellationToken = default)
    {
        IsConnected = false;
        CurrentSettings = null;
        return Task.FromResult(OperationResult.Success($"{Protocol} disconnesso."));
    }

    public abstract Task<InstantValuesDto?> ReadInstantValuesAsync(CancellationToken cancellationToken = default);
}
