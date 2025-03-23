# Use the official .NET SDK image to build the app
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

# Copy the project files and restore dependencies
COPY . . 
RUN dotnet restore "./GameApp-Frontend/GameApp-Frontend.csproj"

# Build the project and publish it to the "publish" folder
RUN dotnet publish "./GameApp-Frontend/GameApp-Frontend.csproj" -c Release -o /app/publish

# Use Nginx as the runtime image
FROM nginx:alpine
WORKDIR /usr/share/nginx/html

# Remove the default Nginx HTML files
RUN rm -rf ./*

# Copy the Blazor WASM build output to Nginx's serving directory
COPY --from=build /app/publish/wwwroot .

# Expose port 80 for the frontend
EXPOSE 80

# Start Nginx
CMD ["nginx", "-g", "daemon off;"]
