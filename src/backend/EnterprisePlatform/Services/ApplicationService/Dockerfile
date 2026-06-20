FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy project files
COPY ["BuildingBlocks/Domain/EP.BuildingBlocks.Domain.csproj", "BuildingBlocks/Domain/"]
COPY ["BuildingBlocks/Application/EP.BuildingBlocks.Application.csproj", "BuildingBlocks/Application/"]
COPY ["BuildingBlocks/Infrastructure/EP.BuildingBlocks.Infrastructure.csproj", "BuildingBlocks/Infrastructure/"]
COPY ["Services/ApplicationService/Domain/EP.ApplicationService.Domain.csproj", "Services/ApplicationService/Domain/"]
COPY ["Services/ApplicationService/Application/EP.ApplicationService.Application.csproj", "Services/ApplicationService/Application/"]
COPY ["Services/ApplicationService/Infrastructure/EP.ApplicationService.Infrastructure.csproj", "Services/ApplicationService/Infrastructure/"]
COPY ["Services/ApplicationService/Api/EP.ApplicationService.Api.csproj", "Services/ApplicationService/Api/"]

RUN dotnet restore "Services/ApplicationService/Api/EP.ApplicationService.Api.csproj"

# Copy everything and build
COPY . .
WORKDIR /src/Services/ApplicationService/Api
RUN dotnet publish -c Release -o /app/publish --no-restore

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "EP.ApplicationService.Api.dll"]