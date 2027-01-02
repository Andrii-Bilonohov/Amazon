FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY Server/Services/Order/Domain/Domain.csproj Server/Services/Order/Domain/
COPY Server/Services/Order/Application/Application.csproj Server/Services/Order/Application/
COPY Server/Services/Order/Infrastructure/Infrastructure.csproj Server/Services/Order/Infrastructure/
COPY Server/Services/Order/Presentation/Presentation.csproj Server/Services/Order/Presentation/
COPY Server/BuildingBlocks/SharedKernel/SharedKernel.csproj Server/BuildingBlocks/SharedKernel/
COPY Server/BuildingBlocks/EventBus/EventBus.csproj Server/BuildingBlocks/EventBus/
COPY Server/BuildingBlocks/Persistence/Persistence.csproj Server/BuildingBlocks/Persistence/
RUN dotnet restore Server/Services/Order/Presentation/Presentation.csproj
COPY Server/Services/Order/ Server/Services/Order/
COPY Server/BuildingBlocks/ Server/BuildingBlocks/
RUN dotnet publish Server/Services/Order/Presentation/Presentation.csproj -c Release -o /app/publish --no-restore

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "Presentation.dll"]
