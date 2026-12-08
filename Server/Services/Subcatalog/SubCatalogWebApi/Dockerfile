FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY Services/Subcatalog/Domain/Domain.csproj Services/Subcatalog/Domain/
COPY Services/Subcatalog/Application/Application.csproj Services/Subcatalog/Application/
COPY Services/Subcatalog/Infrastructure/Infrastructure.csproj Services/Subcatalog/Infrastructure/
COPY Services/Subcatalog/SubCatalogWebApi/SubcatalogWebApi.csproj Services/Subcatalog/SubCatalogWebApi/
RUN dotnet restore Services/Subcatalog/SubCatalogWebApi/SubcatalogWebApi.csproj
COPY Services/Subcatalog/Domain/ Services/Subcatalog/Domain/
COPY Services/Subcatalog/Application/ Services/Subcatalog/Application/
COPY Services/Subcatalog/Infrastructure/ Services/Subcatalog/Infrastructure/
COPY Services/Subcatalog/SubCatalogWebApi/ Services/Subcatalog/SubCatalogWebApi/
RUN dotnet publish Services/Subcatalog/SubCatalogWebApi/SubcatalogWebApi.csproj -c Release -o /app/publish --no-restore

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "SubcatalogWebApi.dll"]
