# Build Blazor WebAssembly app
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

# Copy only the csproj first and restore dependencies (faster caching)
COPY GameApp-Frontend/GameApp-Frontend.csproj GameApp-Frontend/
WORKDIR /app/GameApp-Frontend
RUN dotnet restore

# Copy the entire frontend project
WORKDIR /app
COPY GameApp-Frontend GameApp-Frontend
WORKDIR /app/GameApp-Frontend
RUN dotnet publish -c Release -o /publish

# Use Nginx to serve Blazor
FROM nginx:alpine
WORKDIR /usr/share/nginx/html

# Copy Blazor build output from the build stage
COPY --from=build /publish/wwwroot .  

# Copy the new configuration files
COPY nginx.conf /etc/nginx/nginx.conf  
COPY default.conf /etc/nginx/conf.d/default.conf  

EXPOSE 8080
CMD ["nginx", "-g", "daemon off;"]

