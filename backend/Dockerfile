# syntax=docker/dockerfile:1.7
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY Directory.Packages.props global.json BlueContacts.slnx ./
COPY src/BlueContacts.Api/BlueContacts.Api.csproj src/BlueContacts.Api/
COPY src/BlueContacts.Application/BlueContacts.Application.csproj src/BlueContacts.Application/
COPY src/BlueContacts.Domain/BlueContacts.Domain.csproj src/BlueContacts.Domain/
COPY src/BlueContacts.Infrastructure/BlueContacts.Infrastructure.csproj src/BlueContacts.Infrastructure/
RUN dotnet restore src/BlueContacts.Api/BlueContacts.Api.csproj

COPY src/ ./src/
RUN dotnet publish src/BlueContacts.Api/BlueContacts.Api.csproj \
    --configuration Release \
    --no-restore \
    --output /out/api \
    /p:UseAppHost=false

RUN export ConnectionStrings__Postgres='Host=build-placeholder;Port=5432;Database=build_placeholder;Username=build_placeholder;Password=build_placeholder' \
    && dotnet restore src/BlueContacts.Api/BlueContacts.Api.csproj --runtime linux-x64 \
    && dotnet build src/BlueContacts.Api/BlueContacts.Api.csproj \
        --configuration Release \
        --runtime linux-x64 \
        --no-restore \
    && dotnet tool install --tool-path /tools dotnet-ef --version 10.0.15 \
    && /tools/dotnet-ef migrations bundle \
        --project src/BlueContacts.Infrastructure/BlueContacts.Infrastructure.csproj \
        --startup-project src/BlueContacts.Api/BlueContacts.Api.csproj \
        --configuration Release \
        --no-build \
        --runtime linux-x64 \
        --output /out/migrations/efbundle

# The framework-dependent linux-x64 EF bundle requires glibc, so this runtime
# intentionally uses the Debian-based ASP.NET image rather than Alpine.
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

# curl is used only by the Compose readiness health check.
RUN apt-get update \
    && apt-get install --yes --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*
COPY --from=build --chown=$APP_UID:$APP_UID /out/api/ ./
COPY --from=build --chown=$APP_UID:$APP_UID /out/migrations/ ./migrations/

ENV ASPNETCORE_URLS=http://+:8080 \
    ASPNETCORE_FORWARDEDHEADERS_ENABLED=true
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "BlueContacts.Api.dll"]
