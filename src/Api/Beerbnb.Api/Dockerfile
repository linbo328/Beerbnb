FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/Api/Beerbnb.Api/Beerbnb.Api.csproj", "src/Api/Beerbnb.Api/"]
COPY ["src/Contexts/Notification/Beerbnb.Notification.Infrastructure/Beerbnb.Notification.Infrastructure.csproj", "src/Contexts/Notification/Beerbnb.Notification.Infrastructure/"]
COPY ["src/Common/Beerbnb.Common.Infrastructure/Beerbnb.Common.Infrastructure.csproj", "src/Common/Beerbnb.Common.Infrastructure/"]
COPY ["src/Common/Beerbnb.Common.Application/Beerbnb.Common.Application.csproj", "src/Common/Beerbnb.Common.Application/"]
COPY ["src/Common/Beerbnb.Common.Domain/Beerbnb.Common.Domain.csproj", "src/Common/Beerbnb.Common.Domain/"]
COPY ["src/Contexts/Notification/Beerbnb.Notification.Application/Beerbnb.Notification.Application.csproj", "src/Contexts/Notification/Beerbnb.Notification.Application/"]
COPY ["src/Contexts/Notification/Beerbnb.Notification.Domain/Beerbnb.Notification.Domain.csproj", "src/Contexts/Notification/Beerbnb.Notification.Domain/"]
COPY ["src/Contexts/Identity/Beerbnb.Identity.Integration/Beerbnb.Identity.Integration.csproj", "src/Contexts/Identity/Beerbnb.Identity.Integration/"]
COPY ["src/Contexts/Notification/Beerbnb.Notification.Presentation/Beerbnb.Notification.Presentation.csproj", "src/Contexts/Notification/Beerbnb.Notification.Presentation/"]
COPY ["src/Common/Beerbnb.Common.Presentation/Beerbnb.Common.Presentation.csproj", "src/Common/Beerbnb.Common.Presentation/"]
COPY ["src/Contexts/Reservation/Beerbnb.Reservation.Integration/Beerbnb.Reservation.Integration.csproj", "src/Contexts/Reservation/Beerbnb.Reservation.Integration/"]
COPY ["src/Contexts/Identity/Beerbnb.Identity.Infrastructure/Beerbnb.Identity.Infrastructure.csproj", "src/Contexts/Identity/Beerbnb.Identity.Infrastructure/"]
COPY ["src/Contexts/Identity/Beerbnb.Identity.Application/Beerbnb.Identity.Application.csproj", "src/Contexts/Identity/Beerbnb.Identity.Application/"]
COPY ["src/Contexts/Identity/Beerbnb.Identity.Domain/Beerbnb.Identity.Domain.csproj", "src/Contexts/Identity/Beerbnb.Identity.Domain/"]
COPY ["src/Contexts/Identity/Beerbnb.Identity.Presentation/Beerbnb.Identity.Presentation.csproj", "src/Contexts/Identity/Beerbnb.Identity.Presentation/"]
COPY ["src/Contexts/Reservation/Beerbnb.Reservation.Infrastructure/Beerbnb.Reservation.Infrastructure.csproj", "src/Contexts/Reservation/Beerbnb.Reservation.Infrastructure/"]
COPY ["src/Contexts/Reservation/Beerbnb.Reservation.Application/Beerbnb.Reservation.Application.csproj", "src/Contexts/Reservation/Beerbnb.Reservation.Application/"]
COPY ["src/Contexts/Reservation/Beerbnb.Reservation.Domain/Beerbnb.Reservation.Domain.csproj", "src/Contexts/Reservation/Beerbnb.Reservation.Domain/"]
COPY ["src/Contexts/Reservation/Beerbnb.Reservation.Presentation/Beerbnb.Reservation.Presentation.csproj", "src/Contexts/Reservation/Beerbnb.Reservation.Presentation/"]
COPY ["src/Contexts/Availability/Beerbnb.Availability.Infrastructure/Beerbnb.Availability.Infrastructure.csproj", "src/Contexts/Availability/Beerbnb.Availability.Infrastructure/"]
COPY ["src/Contexts/Brewery/Beerbnb.Brewery.Infrastructure/Beerbnb.Brewery.Infrastructure.csproj", "src/Contexts/Brewery/Beerbnb.Brewery.Infrastructure/"]
COPY ["src/Contexts/Payment/Beerbnb.Payment.Infrastructure/Beerbnb.Payment.Infrastructure.csproj", "src/Contexts/Payment/Beerbnb.Payment.Infrastructure/"]
COPY ["src/Contexts/Catalog/Beerbnb.Catalog.Infrastructure/Beerbnb.Catalog.Infrastructure.csproj", "src/Contexts/Catalog/Beerbnb.Catalog.Infrastructure/"]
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
