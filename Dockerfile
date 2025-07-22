# -----------------------------
# Build stage
# -----------------------------
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copiar apenas os .csproj necessários para restaurar com cache eficiente
COPY CoreService.API/CoreService.API.csproj CoreService.API/
COPY CoreService.Domain/CoreService.Domain.csproj CoreService.Domain/
COPY CoreService.CrossCutting/CoreService.CrossCutting.csproj CoreService.CrossCutting/
COPY CoreService.Application/CoreService.Application.csproj CoreService.Application/
COPY CoreService.Infrastructure/CoreService.Infrastructure.csproj CoreService.Infrastructure/
COPY CoreService.Persistence/CoreService.Persistence.csproj CoreService.Persistence/

RUN dotnet restore CoreService.API/CoreService.API.csproj

# Copiar o restante do código
COPY . .

RUN dotnet publish CoreService.API/CoreService.API.csproj -c Release -o /app/publish

# -----------------------------
# Runtime stage
# -----------------------------
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "CoreService.API.dll"]
