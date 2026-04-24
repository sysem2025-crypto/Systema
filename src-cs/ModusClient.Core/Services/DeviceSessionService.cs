using ModusClient.Contracts;
using ModusClient.Core.Interfaces;

namespace ModusClient.Core.Services;

public sealed class DeviceSessionService : IDeviceSessionService
{
    private readonly IProtocolDriverFactory _driverFactory;
    private IProtocolDriver? _activeDriver;

    public DeviceSessionService(IProtocolDriverFactory driverFactory)
    {
        _driverFactory = driverFactory;
    }

    public ProtocolKind? ActiveProtocol => _activeDriver?.Protocol;

    public bool IsConnected => _activeDriver?.IsConnected ?? false;

    public async Task<OperationResult> ConnectAsync(ConnectionSettings settings, CancellationToken cancellationToken = default)
    {
        if (_activeDriver is not null && _activeDriver.IsConnected)
        {
            await _activeDriver.DisconnectAsync(cancellationToken);
        }

        var driver = _driverFactory.Create(settings.Protocol);
        var probeResult = await driver.ProbeAsync(settings, cancellationToken);
        if (!probeResult.IsSuccess)
        {
            return probeResult;
        }

        var connectResult = await driver.ConnectAsync(settings, cancellationToken);
        if (connectResult.IsSuccess)
        {
            _activeDriver = driver;
        }

        return connectResult;
    }

    public async Task<OperationResult> DisconnectAsync(CancellationToken cancellationToken = default)
    {
        if (_activeDriver is null)
        {
            return OperationResult.Success("Nessuna sessione attiva.");
        }

        var result = await _activeDriver.DisconnectAsync(cancellationToken);
        _activeDriver = null;
        return result;
    }

    public Task<InstantValuesDto?> ReadInstantValuesAsync(CancellationToken cancellationToken = default)
    {
        return _activeDriver is null
            ? Task.FromResult<InstantValuesDto?>(null)
            : _activeDriver.ReadInstantValuesAsync(cancellationToken);
    }
}
