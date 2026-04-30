# ─── Build Stage ───────────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /source

# Copy solution and project files first for better layer caching
COPY TaskManagementAPI.sln .
COPY src/TaskManagement.Domain/TaskManagement.Domain.csproj         src/TaskManagement.Domain/
COPY src/TaskManagement.Application/TaskManagement.Application.csproj   src/TaskManagement.Application/
COPY src/TaskManagement.Infrastructure/TaskManagement.Infrastructure.csproj src/TaskManagement.Infrastructure/
COPY src/TaskManagement.API/TaskManagement.API.csproj               src/TaskManagement.API/

# Restore dependencies
RUN dotnet restore

# Copy remaining source files
COPY src/ src/

# Build and publish in Release mode
RUN dotnet publish src/TaskManagement.API/TaskManagement.API.csproj \
    -c Release \
    -o /app/publish \
    --no-restore

# ─── Runtime Stage ─────────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app

# Create non-root user for security
RUN addgroup --system --gid 1001 appgroup && \
    adduser --system --uid 1001 --ingroup appgroup --no-create-home appuser

# Copy published output
COPY --from=build /app/publish .

# Set ownership
RUN chown -R appuser:appgroup /app

USER appuser

EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Docker

HEALTHCHECK --interval=30s --timeout=10s --start-period=30s --retries=3 \
    CMD curl -f http://localhost:8080/health || exit 1

ENTRYPOINT ["dotnet", "TaskManagement.API.dll"]
