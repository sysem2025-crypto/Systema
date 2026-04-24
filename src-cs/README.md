# Modus Client

Soluzione .NET per la web app e i servizi di sessione socket.

## Progetti principali

- `ModusClient.Web`: UI browser + API
- `ModusClient.Core`: sessione socket e logica operativa
- `ModusClient.Contracts`: DTO e tipi condivisi

## Avvio

```powershell
cd H:\Life_OS\01_Lavoro\02_ProgettiClienti\20_RemoteModusClient\src-cs
$env:DOTNET_CLI_HOME=(Resolve-Path .dotnet-home).Path
dotnet build ModusClient.slnx
dotnet run --project .\ModusClient.Web\ModusClient.Web.csproj
```

## Deploy locale con Docker

```powershell
cd H:\Life_OS\01_Lavoro\02_ProgettiClienti\20_RemoteModusClient
docker build -t modusclient-web .
docker run --rm -p 8080:8080 -p 4059:4059 modusclient-web
```

## Note operative

- la web app riceve connessioni socket in ingresso dagli apparati
- l'host pubblico del VPS deve essere raggiungibile dai modem GPRS
- la porta socket va lasciata aperta nel firewall del server
- la porta HTTP della web app va esposta solo dove serve
