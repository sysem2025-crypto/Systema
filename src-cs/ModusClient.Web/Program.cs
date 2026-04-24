using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ModusClient.Contracts;
using ModusClient.Core.Interfaces;
using ModusClient.Core.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IDeviceSessionService, DeviceSessionService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/error");
}

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/", () => Results.Redirect("/index.html"));
app.MapGet("/error", () => Results.Problem("Si e' verificato un errore interno."));

app.MapGet("/api/state", (IDeviceSessionService session) =>
{
    return Results.Ok(new SessionStateResponse(
        ActiveProtocol: session.ActiveProtocol?.ToString() ?? string.Empty,
        IsListening: session.IsListening,
        IsConnected: session.IsConnected,
        ListeningPort: session.ListeningPort,
        RemoteEndpoint: session.RemoteEndpoint,
        SocketTarget: session.IsListening ? $"0.0.0.0:{session.ListeningPort}" : string.Empty));
});

app.MapPost("/api/listen/start", async (ListenRequest request, IDeviceSessionService session, CancellationToken cancellationToken) =>
{
    var result = await session.StartListeningAsync(request.ToSettings(), cancellationToken);
    return Results.Ok(SessionActionResponse.FromResult(result, session, request.SocketTarget));
});

app.MapPost("/api/listen/stop", async (IDeviceSessionService session, CancellationToken cancellationToken) =>
{
    var result = await session.StopListeningAsync(cancellationToken);
    return Results.Ok(SessionActionResponse.FromResult(result, session, string.Empty));
});

app.MapPost("/api/read-values", async (IDeviceSessionService session, CancellationToken cancellationToken) =>
{
    var values = await session.ReadInstantValuesAsync(cancellationToken);
    if (values is null)
    {
        return Results.Ok(new ReadValuesResponse(
            Success: false,
            Message: "Nessun device connesso o nessun dato disponibile.",
            ActiveProtocol: session.ActiveProtocol?.ToString() ?? string.Empty,
            IsListening: session.IsListening,
            IsConnected: session.IsConnected,
            ListeningPort: session.ListeningPort,
            RemoteEndpoint: session.RemoteEndpoint,
            SocketTarget: string.Empty,
            InstantValues: null,
            TxLog: string.Empty,
            RxLog: $"[{DateTime.Now:HH:mm:ss}] Nessun dato disponibile dal device connesso"));
    }

    return Results.Ok(new ReadValuesResponse(
        Success: true,
        Message: $"Lettura istantanei completata via socket per {session.ActiveProtocol}.",
        ActiveProtocol: session.ActiveProtocol?.ToString() ?? string.Empty,
        IsListening: session.IsListening,
        IsConnected: session.IsConnected,
        ListeningPort: session.ListeningPort,
        RemoteEndpoint: session.RemoteEndpoint,
        SocketTarget: string.Empty,
        InstantValues: new InstantValuesResponse(
            values.Pressure,
            values.Temperature,
            values.Z,
            values.C,
            values.Vm,
            values.Vb,
            values.Ve),
        TxLog: $"[{DateTime.Now:HH:mm:ss}] {session.ActiveProtocol} TX -> READ_INSTANT_VALUES",
        RxLog: $"[{DateTime.Now:HH:mm:ss}] {session.ActiveProtocol} RX <- valori istantanei ricevuti"));
});

app.Run();

sealed record ListenRequest(
    ProtocolKind Protocol,
    int ListenPort,
    int TimeoutMs)
{
    public string SocketTarget => $"0.0.0.0:{ListenPort}";

    public ListenerSettings ToSettings() => new()
    {
        Protocol = Protocol,
        ListenPort = ListenPort,
        TimeoutMs = TimeoutMs
    };
}

sealed record SessionStateResponse(string ActiveProtocol, bool IsListening, bool IsConnected, int ListeningPort, string RemoteEndpoint, string SocketTarget);

sealed record InstantValuesResponse(double Pressure, double Temperature, double Z, double C, uint Vm, uint Vb, uint Ve);

sealed record SessionActionResponse(bool Success, string Message, string ActiveProtocol, bool IsConnected, string SocketTarget)
{
    public static SessionActionResponse FromResult(OperationResult result, IDeviceSessionService session, string socketTarget) =>
        new(result.IsSuccess, result.Message, session.ActiveProtocol?.ToString() ?? string.Empty, session.IsConnected, socketTarget);
}

sealed record ReadValuesResponse(bool Success, string Message, string ActiveProtocol, bool IsListening, bool IsConnected, int ListeningPort, string RemoteEndpoint, string SocketTarget, InstantValuesResponse? InstantValues, string TxLog, string RxLog);
