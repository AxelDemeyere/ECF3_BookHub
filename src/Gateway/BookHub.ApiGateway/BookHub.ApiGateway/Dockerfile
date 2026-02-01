FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copier les fichiers de projet
COPY ["src/Gateway/BookHub.ApiGateway/BookHub.ApiGateway/BookHub.ApiGateway.csproj", "src/Gateway/BookHub.ApiGateway/BookHub.ApiGateway/"]

# Restaurer les dépendances
RUN dotnet restore "src/Gateway/BookHub.ApiGateway/BookHub.ApiGateway/BookHub.ApiGateway.csproj"

# Copier tout le reste et compiler
COPY . .
WORKDIR "/src/src/Gateway/BookHub.ApiGateway/BookHub.ApiGateway"
RUN dotnet build "BookHub.ApiGateway.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "BookHub.ApiGateway.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "BookHub.ApiGateway.dll"]
