# ============================================================
# AI-Generated Dockerfile
# Language: dotnet | Framework: aspnet-core
# Builder: mcr.microsoft.com/dotnet/sdk:8.0-slim → Runtime: mcr.microsoft.com/dotnet/aspnet:8.0-slim
# ============================================================

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS builder
WORKDIR /src
COPY . .
RUN --mount=type=secret,id=gh_token \
    GH_TOKEN=$(cat /run/secrets/gh_token) dotnet restore
RUN dotnet publish -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=builder /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
USER app
EXPOSE 8080
ENTRYPOINT ["sh", "-c", "dotnet $(ls /app/*.runtimeconfig.json | head -n1 | sed 's/\\.runtimeconfig\\.json$/.dll/')"]