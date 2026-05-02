#!/usr/bin/env bash

read -r -p "Do you really know what you are doing? Type 'yes' to continue: " confirmation
if [[ "$confirmation" != "yes" ]]; then
  echo "Aborted."
  exit 0
fi

echo "Deleting local data"
rm -r .containers

echo "Deleting Identity Migrations"
rm -r src/Contexts/Identity/Beerbnb.Identity.Infrastructure/Database/Migrations

echo "Creating Identity Migration"
dotnet ef migrations add Initial_Create \
  --project src/Contexts/Identity/Beerbnb.Identity.Infrastructure/Beerbnb.Identity.Infrastructure.csproj \
  --startup-project src/Api/Beerbnb.Api/Beerbnb.Api.csproj \
  --context IdentityDbContext \
  -o Database/Migrations
  
echo "Deleting Notification Migrations"  
rm -r src/Contexts/Notification/Beerbnb.Notification.Infrastructure/Database/Migrations

echo "Creating Notification Migration"  
dotnet ef migrations add Initial_Create \
  --project src/Contexts/Notification/Beerbnb.Notification.Infrastructure/Beerbnb.Notification.Infrastructure.csproj \
  --startup-project src/Api/Beerbnb.Api/Beerbnb.Api.csproj \
  --context NotificationDbContext \
  -o Database/Migrations
