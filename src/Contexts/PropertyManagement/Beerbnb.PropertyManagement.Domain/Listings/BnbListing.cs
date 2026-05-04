using Beerbnb.Common.Domain;
using Beerbnb.Common.Domain.ValueObjects;
using Beerbnb.PropertyManagement.Domain.Sites;

namespace Beerbnb.PropertyManagement.Domain.Listings;

public sealed class BnbListing : AggregateRoot<ListingId>
{
    private readonly List<string> _amenities = [];

    private BnbListing()
    {
    }

    public SiteId SiteId { get; private set; } = null!;
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public int MaxGuests { get; private set; }
    public int BedroomCount { get; private set; }
    public int BathroomCount { get; private set; }
    public Money BasePricePerNight { get; private set; } = null!;
    public Money CleaningFee { get; private set; } = null!;
    public ListingStatus Status { get; private set; }
    public Time CheckInTime { get; private set; } = null!;
    public Time CheckOutTime { get; private set; } = null!;
    public CancellationPolicy CancellationPolicy { get; private set; }
    public IReadOnlyCollection<string> Amenities => _amenities.AsReadOnly();

    public static BnbListing Create(
        SiteId siteId,
        string name,
        string description,
        int maxGuests,
        int bedroomCount,
        int bathroomCount,
        Money basePricePerNight,
        Money cleaningFee,
        Time checkInTime,
        Time checkOutTime,
        CancellationPolicy cancellationPolicy)
    {
        var listing = new BnbListing
        {
            Id = new ListingId(Guid.NewGuid()),
            SiteId = siteId,
            Name = name,
            Description = description,
            MaxGuests = maxGuests,
            BedroomCount = bedroomCount,
            BathroomCount = bathroomCount,
            BasePricePerNight = basePricePerNight,
            CleaningFee = cleaningFee,
            Status = ListingStatus.Draft,
            CheckInTime = checkInTime,
            CheckOutTime = checkOutTime,
            CancellationPolicy = cancellationPolicy
        };

        listing.Raise(new BnbListingCreatedDomainEvent(listing.Id.Value, listing.SiteId.Value));

        return listing;
    }

    public void Update(
        string name,
        string description,
        int maxGuests,
        int bedroomCount,
        int bathroomCount,
        Time checkInTime,
        Time checkOutTime,
        CancellationPolicy cancellationPolicy)
    {
        Name = name;
        Description = description;
        MaxGuests = maxGuests;
        BedroomCount = bedroomCount;
        BathroomCount = bathroomCount;
        CheckInTime = checkInTime;
        CheckOutTime = checkOutTime;
        CancellationPolicy = cancellationPolicy;

        Raise(new BnbListingUpdatedDomainEvent(Id.Value));
    }

    public void ChangeStatus(ListingStatus newStatus)
    {
        if (Status == newStatus)
        {
            return;
        }

        var previousStatus = Status;
        Status = newStatus;

        if (newStatus == ListingStatus.Active)
        {
            Raise(new BnbListingActivatedDomainEvent(Id.Value, SiteId.Value));
        }
        else if (previousStatus == ListingStatus.Active)
        {
            Raise(new BnbListingDeactivatedDomainEvent(Id.Value, SiteId.Value));
        }
    }

    public void SetPrice(Money basePricePerNight, Money cleaningFee)
    {
        if (BasePricePerNight == basePricePerNight && CleaningFee == cleaningFee)
        {
            return;
        }

        BasePricePerNight = basePricePerNight;
        CleaningFee = cleaningFee;

        Raise(new BnbListingPriceChangedDomainEvent(Id.Value, SiteId.Value, basePricePerNight, cleaningFee));
    }

    public void AddAmenity(string amenity)
    {
        if (!_amenities.Contains(amenity))
        {
            _amenities.Add(amenity);
        }
    }

    public void RemoveAmenity(string amenity)
    {
        _amenities.Remove(amenity);
    }
}