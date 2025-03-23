# start-swarm.ps1

Write-Host "Initializing Docker Swarm..."
docker swarm init

Write-Host "Building Backend Image..."
cd source/GameApp_Backend/GameApp-Backend
docker build -t gameapp_backend:latest .
cd ../../../

Write-Host "Building Frontend Image..."
cd source/GameApp_Frontend_V2/GameApp-Frontend
docker build -t gameapp_frontend:latest .
cd ../../../

Write-Host "Deploying Stack to Swarm..."
docker stack deploy -c docker-compose.yml gameapp_project

Write-Host "Verifying Services..."
docker service ls
