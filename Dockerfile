# -------- BUILD STAGE --------
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

WORKDIR /src

COPY . .

RUN dotnet restore TheDivineTaste.sln

RUN dotnet publish TheDivineTaste.Api/TheDivineTaste.Api.csproj \
    -c Release \
    -o /app/publish

# -------- RUNTIME STAGE --------
FROM mcr.microsoft.com/dotnet/aspnet:8.0

WORKDIR /app

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "TheDivineTaste.Api.dll"]