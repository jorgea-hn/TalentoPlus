FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy project files
COPY ["src/TalentoPlus.Domain/TalentoPlus.Domain.csproj", "src/TalentoPlus.Domain/"]
COPY ["src/TalentoPlus.Application/TalentoPlus.Application.csproj", "src/TalentoPlus.Application/"]
COPY ["src/TalentoPlus.Infrastructure/TalentoPlus.Infrastructure.csproj", "src/TalentoPlus.Infrastructure/"]
COPY ["src/TalentoPlus.Api/TalentoPlus.Api.csproj", "src/TalentoPlus.Api/"]

# Restore
RUN dotnet restore "src/TalentoPlus.Api/TalentoPlus.Api.csproj"

# Copy all source
COPY . .

# Build
WORKDIR "/src/src/TalentoPlus.Api"
RUN dotnet build "TalentoPlus.Api.csproj" -c Release -o /app/build

# Publish
FROM build AS publish
RUN dotnet publish "TalentoPlus.Api.csproj" -c Release -o /app/publish

# Final runtime image
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "TalentoPlus.Api.dll"]
