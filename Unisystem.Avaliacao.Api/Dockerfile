# Base image para execução com ASP.NET 8.0
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base

# Instala dependências necessárias para uso de LDAP
RUN apt-get update && apt-get install -y \
    libldap-2.5-0 \
    libssl3 \
    && rm -rf /var/lib/apt/lists/*

# Configuração padrão do contêiner
USER $APP_UID
WORKDIR /app
EXPOSE 5000


# Fase de build do projeto
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Unisystem.Avaliacao.Api/Unisystem.Avaliacao.Api.csproj", "Unisystem.Avaliacao.Api/"]
RUN dotnet restore "./Unisystem.Avaliacao.Api/Unisystem.Avaliacao.Api.csproj"
COPY . .
WORKDIR "/src/Unisystem.Avaliacao.Api"
RUN dotnet build "./Unisystem.Avaliacao.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build


# Fase de publish (gera os artefatos finais para execução)
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Unisystem.Avaliacao.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false


# Fase final: imagem de produção
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

# Início da aplicação
ENTRYPOINT ["dotnet", "Unisystem.Avaliacao.Api.dll"]