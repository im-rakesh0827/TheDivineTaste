# -------- BUILD STAGE --------
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

# Copy everything
COPY . ./

# Restore dependencies
RUN dotnet restore

# Publish app
RUN dotnet publish -c Release -o out


# -------- RUNTIME STAGE --------
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app

COPY --from=build /app/out .

# ✅ IMPORTANT FOR RAILWAY
ENV ASPNETCORE_URLS=http://0.0.0.0:$PORT

# ✅ CHANGE THIS 👇 (VERY IMPORTANT)
ENTRYPOINT ["dotnet", "TheDivineTaste.Api.dll"]