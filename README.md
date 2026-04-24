# Modus Client

Base applicativa per gestire apparati remoti che chiamano il server via socket.

## Struttura

- `src-cs/ModusClient.Web`: web app ASP.NET Core per browser e API
- `src-cs/ModusClient.Core`: logica di sessione socket
- `src-cs/ModusClient.Contracts`: tipi condivisi
- `src-cs/ModusClient.Protocols`, `src-cs/ModusClient.Native`, `src-cs/ModusClient.App`: riferimenti legacy e componenti storiche

## Flusso previsto

1. il server web ascolta su una porta TCP pubblica
2. l'apparato sul territorio apre la connessione verso l'IP del server
3. la web app interroga la sessione socket gia' aperta

## Avvio locale

```powershell
cd .\src-cs
$env:DOTNET_CLI_HOME=(Resolve-Path .dotnet-home).Path
dotnet build ModusClient.slnx
dotnet run --project .\ModusClient.Web\ModusClient.Web.csproj
```

## Deploy Docker

```powershell
docker build -t modusclient-web .
docker run --rm -p 8080:8080 -p 4059:4059 modusclient-web
```

La web app sara' raggiungibile su `http://localhost:8080`.
La porta socket dell'apparato va esposta separatamente con il mapping che scegli per il listener.

## Deploy Hetzner

Configurazione consigliata:

- VPS Linux con IP pubblico
- porta web `8080` o reverse proxy su `80/443`
- porta socket dedicata per gli apparati
- firewall che apre solo le porte necessarie

## Stato attuale

- web app browser-based
- listener socket in ingresso
- lettura istantanei via sessione socket
- build .NET valida

## Prossimi passi

1. definire il protocollo reale dei frame socket
2. aggiungere autenticazione per l'interfaccia web
3. preparare il deploy su VPS con reverse proxy e servizio automatico
