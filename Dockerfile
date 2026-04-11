# ── Stage 1: Build ────────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy project file first for better layer caching on restore
COPY TerminalQr/TerminalQr.csproj TerminalQr/
# Restore must include the target RID so publish --no-restore can use cached assets
RUN dotnet restore TerminalQr/TerminalQr.csproj -r linux-x64

# Copy the rest and publish
COPY TerminalQr/ TerminalQr/
RUN dotnet publish TerminalQr/TerminalQr.csproj \
    --configuration Release \
    --no-restore \
    --output /app/publish \
    --runtime linux-x64 \
    --self-contained false

# ── Stage 2: Runtime ──────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/runtime:8.0 AS runtime
WORKDIR /app

# Non-root user for security
RUN addgroup --system --gid 1001 appgroup \
    && adduser --system --uid 1001 --ingroup appgroup appuser

COPY --from=build /app/publish .

USER appuser

ENTRYPOINT ["dotnet", "TerminalQr.dll"]
