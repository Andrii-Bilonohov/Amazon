FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Копіюйте з кореня solution (context: .)
COPY BuildingBlocks/ BuildingBlocks/
COPY Services/Cart/ Services/Cart/

RUN dotnet restore Services/Cart/Cart.Api/Cart.Api.csproj
RUN dotnet publish Services/Cart/Cart.Api/Cart.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "Cart.Api.dll"]
