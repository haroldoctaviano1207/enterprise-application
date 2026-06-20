FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["EP.Gateway/EP.Gateway.csproj", "EP.Gateway/"]

RUN dotnet restore "EP.Gateway/EP.Gateway.csproj"

COPY EP.Gateway/ EP.Gateway/
WORKDIR /src/EP.Gateway
RUN dotnet publish -c Release -o /app/publish --no-restore

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "EP.Gateway.dll"]