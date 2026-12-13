FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY common.props .
COPY src/ src/

RUN dotnet restore src/DaemonNexus.DbMigrator/DaemonNexus.DbMigrator.csproj
RUN dotnet publish src/DaemonNexus.DbMigrator/DaemonNexus.DbMigrator.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "DaemonNexus.DbMigrator.dll"]