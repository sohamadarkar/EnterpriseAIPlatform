FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ../EnterpriseAI.Core ./EnterpriseAI.Core
COPY ../EnterpriseAI.Infrastructure ./EnterpriseAI.Infrastructure
COPY ./EnterpriseAI.Api ./EnterpriseAI.Api

RUN dotnet restore EnterpriseAI.Api/EnterpriseAI.Api.csproj
RUN dotnet publish EnterpriseAI.Api/EnterpriseAI.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

COPY --from=build /app/publish .

EXPOSE 8080

HEALTHCHECK --interval=30s --timeout=5s --retries=3 CMD curl --fail http://localhost:8080/api/live || exit 1

ENTRYPOINT ["dotnet", "EnterpriseAI.Api.dll"]
