#!/usr/bin/env bash

read -r -p "Do you really know what you are doing? Type 'yes' to continue: " confirmation
if [[ "$confirmation" != "yes" ]]; then
  echo "Aborted."
  exit 0
fi

echo "Deleting local data"
rm -r .containers

docker volume rm beerbnb_sql_data


echo "Deleting Booking Migrations"
rm -r src/Contexts/Booking/Beerbnb.Booking.Infrastructure/Database/Migrations

echo "Creating Booking Migration"
dotnet ef migrations add Initial_Create \
  --project src/Contexts/Booking/Beerbnb.Booking.Infrastructure/Beerbnb.Booking.Infrastructure.csproj \
  --startup-project src/Api/Beerbnb.Api/Beerbnb.Api.csproj \
  --context BookingDbContext \
  -o Database/Migrations
  
echo "Deleting BreweryOperations Migrations"
rm -r src/Contexts/BreweryOperations/Beerbnb.BreweryOperations.Infrastructure/Database/Migrations

echo "Creating BreweryOperations Migration"
dotnet ef migrations add Initial_Create \
  --project src/Contexts/BreweryOperations/Beerbnb.BreweryOperations.Infrastructure/Beerbnb.BreweryOperations.Infrastructure.csproj \
  --startup-project src/Api/Beerbnb.Api/Beerbnb.Api.csproj \
  --context BreweryOperationsDbContext \
  -o Database/Migrations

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
  
echo "Deleting PropertyManagement Migrations"  
rm -r src/Contexts/PropertyManagement/Beerbnb.PropertyManagement.Infrastructure/Database/Migrations

echo "Creating PropertyManagement Migration"  
dotnet ef migrations add Initial_Create \
  --project src/Contexts/PropertyManagement/Beerbnb.PropertyManagement.Infrastructure/Beerbnb.PropertyManagement.Infrastructure.csproj \
  --startup-project src/Api/Beerbnb.Api/Beerbnb.Api.csproj \
  --context PropertyManagementDbContext \
  -o Database/Migrations
  
echo "Deleting Reviews Migrations"  
rm -r src/Contexts/Reviews/Beerbnb.Reviews.Infrastructure/Database/Migrations

echo "Creating Reviews Migration"  
dotnet ef migrations add Initial_Create \
  --project src/Contexts/Reviews/Beerbnb.Reviews.Infrastructure/Beerbnb.Reviews.Infrastructure.csproj \
  --startup-project src/Api/Beerbnb.Api/Beerbnb.Api.csproj \
  --context ReviewsDbContext \
  -o Database/Migrations
  
echo "Deleting Search Migrations"  
rm -r src/Contexts/Search/Beerbnb.Search.Infrastructure/Database/Migrations

echo "Creating Search Migration"  
dotnet ef migrations add Initial_Create \
  --project src/Contexts/Search/Beerbnb.Search.Infrastructure/Beerbnb.Search.Infrastructure.csproj \
  --startup-project src/Api/Beerbnb.Api/Beerbnb.Api.csproj \
  --context SearchDbContext \
  -o Database/Migrations
