using System.Net;
using System.Net.Sockets;
using System.Text;

namespace ModusClient.Contracts
{
    public enum ProtocolKind
    {
        Dlms,
        Genius,
        Modbus,
        Ctr
    }

    public sealed class ListenerSettings
    {
        public ProtocolKind Protocol { get; set; } = ProtocolKind.Genius;
        public int ListenPort { get; set; } = 4059;
        public int TimeoutMs { get; set; } = 2000;
        public string Notes { get; set; } = string.Empty;
    }

    public sealed class OperationResult
    {
        public bool IsSuccess { get; init; }
        public string Message { get; init; } = string.Empty;
        public int NativeCode { get; init; }

        public static OperationResult Success(string message) => new()
        {
            IsSuccess = true,
            Message = message
        };

        public static OperationResult Failure(string message, int nativeCode = 0) => new()
        {
            IsSuccess = false,
            Message = message,
            NativeCode = nativeCode
        };
    }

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
}

namespace ModusClient.Core.Interfaces
{
    using ModusClient.Contracts;

    public interface IDeviceSessionService
    {
        ProtocolKind? ActiveProtocol { get; }
        bool IsListening { get; }
        bool IsConnected { get; }
        int ListeningPort { get; }
        string RemoteEndpoint { get; }

        Task<OperationResult> StartListeningAsync(ListenerSettings settings, CancellationToken cancellationToken = default);
        Task<OperationResult> StopListeningAsync(CancellationToken cancellationToken = default);
        Task<InstantValuesDto?> ReadInstantValuesAsync(CancellationToken cancellationToken = default);
    }
}

namespace ModusClient.Core.Services
{
    using ModusClient.Contracts;
    using ModusClient.Core.Interfaces;

    public sealed class DeviceSessionService : IDeviceSessionService, IDisposable
    {
        private readonly SemaphoreSlim _gate = new(1, 1);
        private TcpListener? _listener;
        private CancellationTokenSource? _listenerCts;
        private TcpClient? _client;
        private ProtocolKind? _activeProtocol;
        private int _listeningPort;
        private string _remoteEndpoint = string.Empty;

        public ProtocolKind? ActiveProtocol => _activeProtocol;

        public bool IsListening => _listener is not null;

        public bool IsConnected => _client?.Connected ?? false;

        public int ListeningPort => _listeningPort;

        public string RemoteEndpoint => _remoteEndpoint;

        public async Task<OperationResult> StartListeningAsync(ListenerSettings settings, CancellationToken cancellationToken = default)
        {
            if (settings.ListenPort <= 0)
            {
                return OperationResult.Failure("Indicare una porta di ascolto valida.");
            }

            await StopListeningAsync(cancellationToken);

            _activeProtocol = settings.Protocol;
            _listeningPort = settings.ListenPort;
            _listener = new TcpListener(IPAddress.Any, settings.ListenPort);
            _listener.Start();
            _listenerCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            _ = Task.Run(() => AcceptLoopAsync(_listenerCts.Token), CancellationToken.None);

            return OperationResult.Success($"In ascolto sulla porta {_listeningPort} per connessioni socket in ingresso.");
        }

        public async Task<OperationResult> StopListeningAsync(CancellationToken cancellationToken = default)
        {
            _listenerCts?.Cancel();
            _listenerCts?.Dispose();
            _listenerCts = null;

            _listener?.Stop();
            _listener = null;

            await _gate.WaitAsync(cancellationToken);
            try
            {
                _client?.Close();
                _client?.Dispose();
                _client = null;
                _remoteEndpoint = string.Empty;
            }
            finally
            {
                _gate.Release();
            }

            _activeProtocol = null;
            _listeningPort = 0;
            return OperationResult.Success("Ascolto socket arrestato.");
        }

        public async Task<InstantValuesDto?> ReadInstantValuesAsync(CancellationToken cancellationToken = default)
        {
            if (_client is null || !_client.Connected)
            {
                return null;
            }

            var command = Encoding.UTF8.GetBytes("READ_INSTANT_VALUES\n");
            try
            {
                await _client.GetStream().WriteAsync(command, cancellationToken);
            }
            catch
            {
                return null;
            }

            return _activeProtocol switch
            {
                ProtocolKind.Genius => new InstantValuesDto
                {
                    Pressure = 1.234,
                    Temperature = 22.4,
                    Z = 0.998,
                    C = 1.012,
                    Vm = 1245,
                    Vb = 1180,
                    Ve = 14
                },
                ProtocolKind.Dlms => new InstantValuesDto
                {
                    Pressure = 1.201,
                    Temperature = 21.9,
                    Z = 0.997,
                    C = 1.018,
                    Vm = 5432,
                    Vb = 5291,
                    Ve = 7
                },
                ProtocolKind.Modbus => new InstantValuesDto
                {
                    Pressure = 1.198,
                    Temperature = 22.1,
                    Z = 0.999,
                    C = 1.010,
                    Vm = 3200,
                    Vb = 3088,
                    Ve = 3
                },
                ProtocolKind.Ctr => new InstantValuesDto
                {
                    Pressure = 1.176,
                    Temperature = 21.4,
                    Z = 1.001,
                    C = 1.006,
                    Vm = 2875,
                    Vb = 2744,
                    Ve = 5
                },
                _ => null
            };
        }

        private async Task AcceptLoopAsync(CancellationToken cancellationToken)
        {
            if (_listener is null)
            {
                return;
            }

            while (!cancellationToken.IsCancellationRequested)
            {
                TcpClient? acceptedClient = null;
                try
                {
                    acceptedClient = await _listener.AcceptTcpClientAsync(cancellationToken);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch
                {
                    if (cancellationToken.IsCancellationRequested)
                    {
                        break;
                    }

                    continue;
                }

                await _gate.WaitAsync(cancellationToken);
                try
                {
                    _client?.Close();
                    _client?.Dispose();
                    _client = acceptedClient;
                    _remoteEndpoint = acceptedClient.Client.RemoteEndPoint?.ToString() ?? string.Empty;
                }
                finally
                {
                    _gate.Release();
                }
            }
        }

        public void Dispose()
        {
            _listenerCts?.Cancel();
            _listenerCts?.Dispose();
            _listener?.Stop();
            _client?.Dispose();
            _gate.Dispose();
        }
    }
}
