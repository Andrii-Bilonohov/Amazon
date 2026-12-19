FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY Server/Services/Order/Order/Order.csproj Server/Services/Order/Order/
RUN dotnet restore Server/Services/Order/Order/Order.csproj
COPY Server/Services/Order/Order/ Server/Services/Order/Order/
RUN dotnet publish Server/Services/Order/Order/Order.csproj -c Release -o /app/publish --no-restore

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "Order.dll"]
