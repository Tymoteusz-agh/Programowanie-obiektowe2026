# Etap 1: budowanie programu w obrazie z SDK
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS budowanie
WORKDIR /src
COPY src/MonitorUslug/ src/MonitorUslug/
RUN dotnet publish src/MonitorUslug/MonitorUslug.csproj -c Release -o /app

# Etap 2: uruchamianie (sam ASP.NET Core, bez SDK)
FROM mcr.microsoft.com/dotnet/aspnet:10.0

# iputils-ping: .NET bez uprawnień roota wysyła ping programem systemowym.
# tzdata: strefa Europe/Warsaw, bez niej CzasPolski nie zadziała.
RUN apt-get update \
    && apt-get install -y --no-install-recommends iputils-ping tzdata \
    && rm -rf /var/lib/apt/lists/* \
    && mkdir -p /data \
    && chown "$APP_UID" /data

WORKDIR /app
COPY --from=budowanie /app .

ENV Monitor__KatalogDanych=/data

# Zwykły użytkownik bez uprawnień roota (zdefiniowany w obrazie Microsoftu)
USER $APP_UID
ENTRYPOINT ["dotnet", "MonitorUslug.dll"]
