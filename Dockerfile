FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src-cs/ ./src-cs/
WORKDIR /src/src-cs

RUN dotnet restore ModusClient.slnx
RUN dotnet publish ModusClient.Web/ModusClient.Web.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

ENV ASPNETCORE_URLS=http://0.0.0.0:8080
ENV ASPNETCORE_ENVIRONMENT=Production

COPY --from=build /app/publish .

EXPOSE 8080
EXPOSE 4059

ENTRYPOINT ["dotnet", "ModusClient.Web.dll"]
