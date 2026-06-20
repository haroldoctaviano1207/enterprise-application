FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["BuildingBlocks/Domain/EP.BuildingBlocks.Domain.csproj", "BuildingBlocks/Domain/"]
COPY ["BuildingBlocks/Application/EP.BuildingBlocks.Application.csproj", "BuildingBlocks/Application/"]
COPY ["BuildingBlocks/Infrastructure/EP.BuildingBlocks.Infrastructure.csproj", "BuildingBlocks/Infrastructure/"]
COPY ["Services/NotificationService/EP.NotificationService.Domain/EP.NotificationService.Domain.csproj", "Services/NotificationService/EP.NotificationService.Domain/"]
COPY ["Services/NotificationService/EP.NotificationService.Application/EP.NotificationService.Application.csproj", "Services/NotificationService/EP.NotificationService.Application/"]
COPY ["Services/NotificationService/EP.NotificationService.Infrastructure/EP.NotificationService.Infrastructure.csproj", "Services/NotificationService/EP.NotificationService.Infrastructure/"]
COPY ["Services/NotificationService/EP.NotificationService.Api/EP.NotificationService.Api.csproj", "Services/NotificationService/EP.NotificationService.Api/"]

RUN dotnet restore "Services/NotificationService/EP.NotificationService.Api/EP.NotificationService.Api.csproj"

COPY . .
WORKDIR /src/Services/NotificationService/EP.NotificationService.Api
RUN dotnet publish -c Release -o /app/publish --no-restore

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "EP.NotificationService.Api.dll"]