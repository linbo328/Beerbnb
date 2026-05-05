FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/Api/Beerbnb.Api/Beerbnb.Api.csproj", "src/Api/Beerbnb.Api/"]
COPY ["src/Contexts/Booking/Beerbnb.Booking.Integration/Beerbnb.Booking.Integration.csproj", "src/Contexts/Booking/Beerbnb.Booking.Integration/"]
COPY ["src/Common/Beerbnb.Common.Application/Beerbnb.Common.Application.csproj", "src/Common/Beerbnb.Common.Application/"]
COPY ["src/Common/Beerbnb.Common.Domain/Beerbnb.Common.Domain.csproj", "src/Common/Beerbnb.Common.Domain/"]
COPY ["src/Contexts/Identity/Beerbnb.Identity.Integration/Beerbnb.Identity.Integration.csproj", "src/Contexts/Identity/Beerbnb.Identity.Integration/"]
COPY ["src/Common/Beerbnb.Common.Infrastructure/Beerbnb.Common.Infrastructure.csproj", "src/Common/Beerbnb.Common.Infrastructure/"]
COPY ["src/Common/Beerbnb.Common.Presentation/Beerbnb.Common.Presentation.csproj", "src/Common/Beerbnb.Common.Presentation/"]
COPY ["src/Contexts/Identity/Beerbnb.Identity.Domain/Beerbnb.Identity.Domain.csproj", "src/Contexts/Identity/Beerbnb.Identity.Domain/"]
COPY ["src/Contexts/Booking/Beerbnb.Booking.Domain/Beerbnb.Booking.Domain.csproj", "src/Contexts/Booking/Beerbnb.Booking.Domain/"]
COPY ["src/Contexts/Booking/Beerbnb.Booking.Application/Beerbnb.Booking.Application.csproj", "src/Contexts/Booking/Beerbnb.Booking.Application/"]
COPY ["src/Contexts/Notification/Beerbnb.Notification.Application/Beerbnb.Notification.Application.csproj", "src/Contexts/Notification/Beerbnb.Notification.Application/"]
COPY ["src/Contexts/Notification/Beerbnb.Notification.Domain/Beerbnb.Notification.Domain.csproj", "src/Contexts/Notification/Beerbnb.Notification.Domain/"]
COPY ["src/Contexts/Booking/Beerbnb.Booking.Infrastructure/Beerbnb.Booking.Infrastructure.csproj", "src/Contexts/Booking/Beerbnb.Booking.Infrastructure/"]
COPY ["src/Contexts/Booking/Beerbnb.Booking.Presentation/Beerbnb.Booking.Presentation.csproj", "src/Contexts/Booking/Beerbnb.Booking.Presentation/"]
COPY ["src/Contexts/Identity/Beerbnb.Identity.Application/Beerbnb.Identity.Application.csproj", "src/Contexts/Identity/Beerbnb.Identity.Application/"]
COPY ["src/Contexts/Notification/Beerbnb.Notification.Presentation/Beerbnb.Notification.Presentation.csproj", "src/Contexts/Notification/Beerbnb.Notification.Presentation/"]
COPY ["src/Contexts/Notification/Beerbnb.Notification.Infrastructure/Beerbnb.Notification.Infrastructure.csproj", "src/Contexts/Notification/Beerbnb.Notification.Infrastructure/"]
COPY ["src/Contexts/Identity/Beerbnb.Identity.Presentation/Beerbnb.Identity.Presentation.csproj", "src/Contexts/Identity/Beerbnb.Identity.Presentation/"]
COPY ["src/Contexts/Identity/Beerbnb.Identity.Infrastructure/Beerbnb.Identity.Infrastructure.csproj", "src/Contexts/Identity/Beerbnb.Identity.Infrastructure/"]
COPY ["src/Contexts/PropertyManagement/Beerbnb.PropertyManagement.Infrastructure/Beerbnb.PropertyManagement.Infrastructure.csproj", "src/Contexts/PropertyManagement/Beerbnb.PropertyManagement.Infrastructure/"]
COPY ["src/Contexts/PropertyManagement/Beerbnb.PropertyManagement.Application/Beerbnb.PropertyManagement.Application.csproj", "src/Contexts/PropertyManagement/Beerbnb.PropertyManagement.Application/"]
COPY ["src/Contexts/PropertyManagement/Beerbnb.PropertyManagement.Domain/Beerbnb.PropertyManagement.Domain.csproj", "src/Contexts/PropertyManagement/Beerbnb.PropertyManagement.Domain/"]
COPY ["src/Contexts/PropertyManagement/Beerbnb.PropertyManagement.Integration/Beerbnb.PropertyManagement.Integration.csproj", "src/Contexts/PropertyManagement/Beerbnb.PropertyManagement.Integration/"]
COPY ["src/Contexts/PropertyManagement/Beerbnb.PropertyManagement.Presentation/Beerbnb.PropertyManagement.Presentation.csproj", "src/Contexts/PropertyManagement/Beerbnb.PropertyManagement.Presentation/"]
COPY ["src/Contexts/Reviews/Beerbnb.Reviews.Infrastructure/Beerbnb.Reviews.Infrastructure.csproj", "src/Contexts/Reviews/Beerbnb.Reviews.Infrastructure/"]
COPY ["src/Contexts/Reviews/Beerbnb.Reviews.Application/Beerbnb.Reviews.Application.csproj", "src/Contexts/Reviews/Beerbnb.Reviews.Application/"]
COPY ["src/Contexts/Reviews/Beerbnb.Reviews.Domain/Beerbnb.Reviews.Domain.csproj", "src/Contexts/Reviews/Beerbnb.Reviews.Domain/"]
COPY ["src/Contexts/Reviews/Beerbnb.Reviews.Integration/Beerbnb.Reviews.Integration.csproj", "src/Contexts/Reviews/Beerbnb.Reviews.Integration/"]
COPY ["src/Contexts/Reviews/Beerbnb.Reviews.Presentation/Beerbnb.Reviews.Presentation.csproj", "src/Contexts/Reviews/Beerbnb.Reviews.Presentation/"]
COPY ["src/Contexts/BreweryOperations/Beerbnb.BreweryOperations.Infrastructure/Beerbnb.BreweryOperations.Infrastructure.csproj", "src/Contexts/BreweryOperations/Beerbnb.BreweryOperations.Infrastructure/"]
COPY ["src/Contexts/BreweryOperations/Beerbnb.BreweryOperations.Application/Beerbnb.BreweryOperations.Application.csproj", "src/Contexts/BreweryOperations/Beerbnb.BreweryOperations.Application/"]
COPY ["src/Contexts/BreweryOperations/Beerbnb.BreweryOperations.Domain/Beerbnb.BreweryOperations.Domain.csproj", "src/Contexts/BreweryOperations/Beerbnb.BreweryOperations.Domain/"]
COPY ["src/Contexts/BreweryOperations/Beerbnb.BreweryOperations.Integration/Beerbnb.BreweryOperations.Integration.csproj", "src/Contexts/BreweryOperations/Beerbnb.BreweryOperations.Integration/"]
COPY ["src/Contexts/BreweryOperations/Beerbnb.BreweryOperations.Presentation/Beerbnb.BreweryOperations.Presentation.csproj", "src/Contexts/BreweryOperations/Beerbnb.BreweryOperations.Presentation/"]
RUN dotnet restore "src/Api/Beerbnb.Api/Beerbnb.Api.csproj"
COPY . .
WORKDIR "/src/src/Api/Beerbnb.Api"
RUN dotnet build "./Beerbnb.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Beerbnb.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Beerbnb.Api.dll"]
