FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

COPY src/Washup.Web/Washup.Web.csproj src/Washup.Web/

RUN dotnet restore src/Washup.Web/Washup.Web.csproj

COPY . .

RUN dotnet publish src/Washup.Web/Washup.Web.csproj \
    -c Release \
    -o /app/publish \
    --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_HTTP_PORTS=8080
ENV ASPNETCORE_ENVIRONMENT=Production
ENV Deployment__ApplyMigrations=true
ENV Deployment__PersistentPath=/app/App_Data
ENV ConnectionStrings__DefaultConnection="Data Source=/app/App_Data/washup.db;Foreign Keys=True"

RUN mkdir -p /app/App_Data

EXPOSE 8080

ENTRYPOINT ["dotnet", "Washup.Web.dll"]
