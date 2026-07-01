# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["PhotoGalleryApp/PhotoGalleryApp.csproj", "PhotoGalleryApp/"]
RUN dotnet restore "PhotoGalleryApp/PhotoGalleryApp.csproj"

COPY . .
WORKDIR "/src/PhotoGalleryApp"
RUN dotnet publish "PhotoGalleryApp.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

RUN mkdir -p /app/wwwroot/uploads /app/wwwroot/uploads/thumbnails

ENV ASPNETCORE_URLS=http://+:8080

EXPOSE 8080

ENTRYPOINT ["dotnet", "PhotoGalleryApp.dll"]