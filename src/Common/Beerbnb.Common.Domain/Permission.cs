namespace Beerbnb.Common.Domain;

public sealed class Permission
{
    // Identity
    public static readonly Permission IdentityGetUser = new("identity:user:get");
    public static readonly Permission IdentityUpdateUser = new("identity:user:update");
    
    // Booking Context
    public static readonly Permission BookingsCreateBooking = new("bookings:booking:create");
    public static readonly Permission BookingsUpdateBooking = new("bookings:booking:update");
    public static readonly Permission BookingsConfirmBooking = new("bookings:booking:confirm");
    public static readonly Permission BookingsCompleteBooking = new("bookings:booking:complete");
    public static readonly Permission BookingsCancelBooking = new("bookings:booking:cancel");
    
    //Brewery Operations Context
    public static readonly Permission BreweryOperationsCreateBrewery = new("brewery_operations:brewery:create");
    public static readonly Permission BreweryOperationsUpdateBrewery = new("brewery_operations:brewery:update");
    public static readonly Permission BreweryOperationsAddBeerToBrewery = new("brewery_operations:brewery:add_beer_to_brewery");
    public static readonly Permission BreweryOperationsRemoveBeerFromBrewery = new("brewery_operations:brewery:remove_beer_from_brewery");
    public static readonly Permission BreweryOperationsUpdatePourPriceForBeer = new("brewery_operations:brewery:update_pour_price_for_beer");
    
    public static readonly Permission BreweryOperationsCreateBeer = new("brewery_operations:beer:create");
    public static readonly Permission BreweryOperationsUpdateBeer = new("brewery_operations:beer:update");
    public static readonly Permission BreweryOperationsChangeBeerAvailability = new("brewery_operations:beer:change_beer_availability");
    
    //Property Management Context
    public static readonly Permission PropertyManagementCreateSite = new("property_management:site:create");
    public static readonly Permission PropertyManagementUpdateSite = new("property_management:site:update");
    public static readonly Permission PropertyManagementGetSite = new("property_management:site:get");
    
    public static readonly Permission PropertyManagementCreateBnbListing = new("property_management:bnb_listing:create");
    public static readonly Permission PropertyManagementUpdateBnbListing = new("property_management:bnb_listing:update");
    public static readonly Permission PropertyManagementDeactivateBnbListing = new("property_management:bnb_listing:deactivate");
    public static readonly Permission PropertyManagementActivateBnbListing = new("property_management:bnb_listing:activate");
    public static readonly Permission PropertyManagementChangeBnbListingPrice = new("property_management:bnb_listing:change_price");
    
    public static readonly Permission PropertyManagementUpdateBnbOwner = new("property_management:bnb_owner:update");
    
    

    public Permission(string code)
    {
        Code = code;
    }

    public string Code { get; }
}
