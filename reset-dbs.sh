#!/usr/bin/env bash

read -r -p "Do you really know what you are doing? Type 'yes' to continue: " confirmation
if [[ "$confirmation" != "yes" ]]; then
  echo "Aborted."
  exit 0
fi

echo "Deleting local data"
rm -r .containers

docker volume rm beerbnb_sql_data


echo "Deleting Availability Migrations"
rm -r src/Contexts/Availability/Beerbnb.Availability.Infrastructure/Database/Migrations

echo "Creating Availability Migration"
dotnet ef migrations add Initial_Create \
  --project src/Contexts/Availability/Beerbnb.Availability.Infrastructure/Beerbnb.Availability.Infrastructure.csproj \
  --startup-project src/Api/Beerbnb.Api/Beerbnb.Api.csproj \
  --context AvailabilityDbContext \
  -o Database/Migrations
  
echo "Deleting Brewery Migrations"
rm -r src/Contexts/Brewery/Beerbnb.Brewery.Infrastructure/Database/Migrations

echo "Creating Brewery Migration"
dotnet ef migrations add Initial_Create \
  --project src/Contexts/Brewery/Beerbnb.Brewery.Infrastructure/Beerbnb.Brewery.Infrastructure.csproj \
  --startup-project src/Api/Beerbnb.Api/Beerbnb.Api.csproj \
  --context BreweryDbContext \
  -o Database/Migrations
  
echo "Deleting Catalog Migrations"
rm -r src/Contexts/Catalog/Beerbnb.Catalog.Infrastructure/Database/Migrations

echo "Creating Catalog Migration"
dotnet ef migrations add Initial_Create \
  --project src/Contexts/Catalog/Beerbnb.Catalog.Infrastructure/Beerbnb.Catalog.Infrastructure.csproj \
  --startup-project src/Api/Beerbnb.Api/Beerbnb.Api.csproj \
  --context CatalogDbContext \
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
  
echo "Deleting Payment Migrations"  
rm -r src/Contexts/Payment/Beerbnb.Payment.Infrastructure/Database/Migrations

echo "Creating Payment Migration"  
dotnet ef migrations add Initial_Create \
  --project src/Contexts/Payment/Beerbnb.Payment.Infrastructure/Beerbnb.Payment.Infrastructure.csproj \
  --startup-project src/Api/Beerbnb.Api/Beerbnb.Api.csproj \
  --context PaymentDbContext \
  -o Database/Migrations
  
echo "Deleting Reservation Migrations"  
rm -r src/Contexts/Reservation/Beerbnb.Reservation.Infrastructure/Database/Migrations

echo "Creating Reservation Migration"  
dotnet ef migrations add Initial_Create \
  --project src/Contexts/Reservation/Beerbnb.Reservation.Infrastructure/Beerbnb.Reservation.Infrastructure.csproj \
  --startup-project src/Api/Beerbnb.Api/Beerbnb.Api.csproj \
  --context ReservationDbContext \
  -o Database/Migrations
