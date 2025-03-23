# Use official .NET image for building
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

# Copy and restore dependencies
COPY GameApp-Backend/GameApp-Backend.csproj ./
RUN dotnet restore

# Copy entire project and build
COPY . ./
RUN dotnet publish -c Release -o /publish

# Use runtime image
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app

# Create a non-root user
RUN useradd -m appuser
USER appuser

# Copy the published application from build image
COPY --from=build /publish ./

# Expose API port
EXPOSE 5000

# Run the application
ENTRYPOINT ["dotnet", "GameApp-Backend.dll"]
