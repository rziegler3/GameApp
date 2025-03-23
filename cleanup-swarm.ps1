# cleanup-swarm.ps1

Write-Host "Removing Docker Stack..."
docker stack rm gameapp_project

Write-Host "Waiting for services to shut down..."
Start-Sleep -Seconds 5

Write-Host "Removing unused images..."
docker image prune -a -f

Write-Host "Removing unused volumes..."
docker volume prune -f

Write-Host "Removing unused networks..."
docker network prune -f

Write-Host "Leaving Docker Swarm..."
docker swarm leave --force

Write-Host "Cleanup complete!"
docker system df
