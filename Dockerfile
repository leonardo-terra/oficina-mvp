# syntax=docker/dockerfile:1

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Restaura primeiro, para reaproveitar o cache enquanto os projetos não mudarem.
COPY global.json Directory.Build.props ./
COPY src/Oficina.Domain/Oficina.Domain.csproj src/Oficina.Domain/
COPY src/Oficina.Application/Oficina.Application.csproj src/Oficina.Application/
COPY src/Oficina.Infrastructure/Oficina.Infrastructure.csproj src/Oficina.Infrastructure/
COPY src/Oficina.Api/Oficina.Api.csproj src/Oficina.Api/
RUN dotnet restore src/Oficina.Api/Oficina.Api.csproj

COPY src/ src/
RUN dotnet publish src/Oficina.Api/Oficina.Api.csproj -c Release --no-restore -o /app /p:UseAppHost=false

# Imagem "chiseled": sem shell nem gerenciador de pacotes, com menos superfície de ataque.
# A variante "extra" mantém ICU e fusos horários.
FROM mcr.microsoft.com/dotnet/aspnet:10.0-noble-chiseled-extra AS final
WORKDIR /app
COPY --from=build /app ./
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
# Usuário sem privilégios fornecido pela imagem base.
USER $APP_UID
ENTRYPOINT ["dotnet", "Oficina.Api.dll"]
