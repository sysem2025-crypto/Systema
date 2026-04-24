using System.Collections.ObjectModel;
using System.Text;

using ModusClient.Contracts;
using ModusClient.Core.Interfaces;
using ModusClient.Core.Services;
using ModusClient.Native;
using ModusClient.Protocols;

namespace ModusClient.App.ViewModels;

public sealed class MainWindowViewModel : ViewModelBase
{
    private readonly IDeviceSessionService _deviceSessionService;
    private ProtocolOptionViewModel _selectedProtocol;
    private string _dllPath = string.Empty;
    private string _host = "192.168.1.10";
    private int _port = 4059;
    private int _comPort = 3;
    private int _baudRate = 9600;
    private int _timeoutMs = 2000;
    private int _slaveId = 1;
    private string _statusMessage = "Pronto.";
    private bool _isBusy;
    private string _instantValuesText = "Nessun dato letto.";
    private string _txLogText = "Nessun comando trasmesso.";
    private string _rxLogText = "Nessuna risposta ricevuta.";

    public MainWindowViewModel()
    {
        _deviceSessionService = new DeviceSessionService(new ProtocolDriverFactory());
        Protocols = new ObservableCollection<ProtocolOptionViewModel>
        {
            new(ProtocolKind.Genius, "Genius"),
            new(ProtocolKind.Dlms, "DLMS"),
            new(ProtocolKind.Modbus, "Modbus"),
            new(ProtocolKind.Ctr, "CTR")
        };
        _selectedProtocol = Protocols[0];
        DllPath = GetDefaultDllPath(_selectedProtocol.Kind);

        ConnectCommand = new RelayCommand(
            execute: () => _ = ConnectAsync(),
            canExecute: () => !IsBusy);
        DisconnectCommand = new RelayCommand(
            execute: () => _ = DisconnectAsync(),
            canExecute: () => !IsBusy && IsConnected);
        ReadInstantValuesCommand = new RelayCommand(
            execute: () => _ = ReadInstantValuesAsync(),
            canExecute: () => !IsBusy && IsConnected);
    }

    public ObservableCollection<ProtocolOptionViewModel> Protocols { get; }

    public ProtocolOptionViewModel SelectedProtocol
    {
        get => _selectedProtocol;
        set
        {
            if (SetProperty(ref _selectedProtocol, value))
            {
                DllPath = GetDefaultDllPath(value.Kind);
                RaisePropertyChanged(nameof(IsNetworkProtocol));
                RaisePropertyChanged(nameof(IsSerialProtocol));
                RaisePropertyChanged(nameof(IsModbusProtocol));
                RaisePropertyChanged(nameof(RequiresDll));
                InstantValuesText = "Nessun dato letto.";
                TxLogText = "Nessun comando trasmesso.";
                RxLogText = "Nessuna risposta ricevuta.";
            }
        }
    }

    public string DllPath
    {
        get => _dllPath;
        set => SetProperty(ref _dllPath, value);
    }

    public string Host
    {
        get => _host;
        set => SetProperty(ref _host, value);
    }

    public int Port
    {
        get => _port;
        set => SetProperty(ref _port, value);
    }

    public int ComPort
    {
        get => _comPort;
        set => SetProperty(ref _comPort, value);
    }

    public int BaudRate
    {
        get => _baudRate;
        set => SetProperty(ref _baudRate, value);
    }

    public int TimeoutMs
    {
        get => _timeoutMs;
        set => SetProperty(ref _timeoutMs, value);
    }

    public int SlaveId
    {
        get => _slaveId;
        set => SetProperty(ref _slaveId, value);
    }

    public string StatusMessage
    {
        get => _statusMessage;
        private set => SetProperty(ref _statusMessage, value);
    }

    public string InstantValuesText
    {
        get => _instantValuesText;
        private set => SetProperty(ref _instantValuesText, value);
    }

    public string TxLogText
    {
        get => _txLogText;
        private set => SetProperty(ref _txLogText, value);
    }

    public string RxLogText
    {
        get => _rxLogText;
        private set => SetProperty(ref _rxLogText, value);
    }

    public bool IsBusy
    {
        get => _isBusy;
        private set
        {
            if (SetProperty(ref _isBusy, value))
            {
                ConnectCommand.NotifyCanExecuteChanged();
                DisconnectCommand.NotifyCanExecuteChanged();
                ReadInstantValuesCommand.NotifyCanExecuteChanged();
            }
        }
    }

    public bool IsConnected => _deviceSessionService.IsConnected;

    public bool IsNetworkProtocol => false;

    public bool IsSerialProtocol => SelectedProtocol.Kind is ProtocolKind.Genius or ProtocolKind.Ctr or ProtocolKind.Modbus or ProtocolKind.Dlms;

    public bool IsModbusProtocol => SelectedProtocol.Kind is ProtocolKind.Modbus;

    public bool RequiresDll => SelectedProtocol.Kind is not ProtocolKind.Modbus;

    public RelayCommand ConnectCommand { get; }

    public RelayCommand DisconnectCommand { get; }

    public RelayCommand ReadInstantValuesCommand { get; }

    private ConnectionSettings BuildSettings() => new()
    {
        Protocol = SelectedProtocol.Kind,
        DllPath = DllPath.Trim(),
        Host = Host,
        Port = Port,
        ComPort = ComPort,
        BaudRate = BaudRate,
        TimeoutMs = TimeoutMs,
        SlaveId = SlaveId
    };

    private async Task ConnectAsync()
    {
        try
        {
            IsBusy = true;
            var result = await _deviceSessionService.ConnectAsync(BuildSettings());
            StatusMessage = result.Message;
            RaiseConnectionStateChanged();
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task DisconnectAsync()
    {
        try
        {
            IsBusy = true;
            var result = await _deviceSessionService.DisconnectAsync();
            StatusMessage = result.Message;
            InstantValuesText = "Nessun dato letto.";
            TxLogText = "Nessun comando trasmesso.";
            RxLogText = "Nessuna risposta ricevuta.";
            RaiseConnectionStateChanged();
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task ReadInstantValuesAsync()
    {
        try
        {
            IsBusy = true;
            var values = await _deviceSessionService.ReadInstantValuesAsync();
            if (values is null)
            {
                StatusMessage = "Nessun driver attivo o nessun dato disponibile.";
                RxLogText = $"[{DateTime.Now:HH:mm:ss}] Nessun dato disponibile dal driver attivo";
                return;
            }

            var builder = new StringBuilder();
            builder.AppendLine($"Pressure: {values.Pressure}");
            builder.AppendLine($"Temperature: {values.Temperature}");
            builder.AppendLine($"Z: {values.Z}");
            builder.AppendLine($"C: {values.C}");
            builder.AppendLine($"Vm: {values.Vm}");
            builder.AppendLine($"Vb: {values.Vb}");
            builder.AppendLine($"Ve: {values.Ve}");
            InstantValuesText = builder.ToString();
            TxLogText = $"[{DateTime.Now:HH:mm:ss}] {SelectedProtocol.Label} TX -> richiesta lettura istantanei";
            RxLogText = $"[{DateTime.Now:HH:mm:ss}] {SelectedProtocol.Label} RX <- valori istantanei ricevuti";
            StatusMessage = $"Lettura istantanei completata via {SelectedProtocol.Label}.";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void RaiseConnectionStateChanged()
    {
        RaisePropertyChanged(nameof(IsConnected));
        ConnectCommand.NotifyCanExecuteChanged();
        DisconnectCommand.NotifyCanExecuteChanged();
        ReadInstantValuesCommand.NotifyCanExecuteChanged();
    }

    private static string GetDefaultDllPath(ProtocolKind protocol) =>
        ProtocolNativeLibraryMap.ResolveDefaultDllPath(protocol, AppContext.BaseDirectory) ?? string.Empty;
}
