FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY common.props .
COPY src/ src/

RUN dotnet restore src/DaemonNexus.HttpApi.Host/DaemonNexus.HttpApi.Host.csproj
RUN dotnet publish src/DaemonNexus.HttpApi.Host/DaemonNexus.HttpApi.Host.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
LABEL org.opencontainers.image.source="https://github.com/daemon-nexus/daemon-nexus"
LABEL org.opencontainers.image.description="Daemon Nexus API Server"

# Ubuntu archive can be unreachable from CI runners; retry, then fall back to the Azure mirror.
RUN printf 'Acquire::Retries "3";\nAcquire::http::Timeout "15";\nAcquire::ForceIPv4 "true";\n' > /etc/apt/apt.conf.d/80-retries \
    && ( apt-get update && apt-get install -y --no-install-recommends curl openssl ) \
    || ( echo "Default mirror failed, falling back to Azure mirror" \
         && sed -i -E 's#https?://(archive|security)\.ubuntu\.com/ubuntu#http://azure.archive.ubuntu.com/ubuntu#g' /etc/apt/sources.list.d/ubuntu.sources /etc/apt/sources.list 2>/dev/null \
         ; apt-get update && apt-get install -y --no-install-recommends curl openssl ) \
    && rm -rf /var/lib/apt/lists/*

WORKDIR /app
COPY --from=build /app/publish .
COPY src/DaemonNexus.HttpApi.Host/docker-entrypoint.sh .
RUN chmod +x docker-entrypoint.sh

EXPOSE 5000
ENV ASPNETCORE_URLS=http://0.0.0.0:5000
HEALTHCHECK --interval=30s --timeout=5s --start-period=15s --retries=3 \
  CMD curl -sf http://localhost:5000/health-status || exit 1

ENTRYPOINT ["./docker-entrypoint.sh"]