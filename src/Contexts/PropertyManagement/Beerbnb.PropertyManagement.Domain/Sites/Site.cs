using Beerbnb.Common.Domain;
using Beerbnb.Common.Domain.ValueObjects;

namespace Beerbnb.PropertyManagement.Domain.Sites;

public sealed class Site : AggregateRoot<SiteId>
{
    private readonly List<string> _images = [];
    private readonly List<string> _amenities = [];

    private Site()
    {
    }

    public Guid BnbOwnerId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public Address Address { get; private set; } = null!;
    public ContactDetails ContactDetails { get; private set; } = null!;
    public OperatingStatus Status { get; private set; }
    public Guid? BreweryId { get; private set; }
    public IReadOnlyCollection<string> Images => _images.AsReadOnly();
    public IReadOnlyCollection<string> Amenities => _amenities.AsReadOnly();

    public static Site Create(
        Guid bnbOwnerId,
        string name,
        string description,
        Address address,
        ContactDetails contactDetails)
    {
        var site = new Site
        {
            Id = new SiteId(Guid.NewGuid()),
            BnbOwnerId = bnbOwnerId,
            Name = name,
            Description = description,
            Address = address,
            ContactDetails = contactDetails,
            Status = OperatingStatus.Draft
        };

        site.Raise(new SiteCreatedDomainEvent(site.Id.Value));

        return site;
    }

    public void Update(string name, string description, Address address, ContactDetails contactDetails)
    {
        Name = name;
        Description = description;
        Address = address;
        ContactDetails = contactDetails;

        Raise(new SiteUpdatedDomainEvent(Id.Value));
    }

    public void ChangeStatus(OperatingStatus newStatus)
    {
        if (Status == newStatus)
        {
            return;
        }

        Status = newStatus;

        Raise(new SiteStatusChangedDomainEvent(Id.Value, Status));
    }

    public void LinkBrewery(Guid breweryId)
    {
        BreweryId = breweryId;
    }

    public void AddImage(string imageUrl)
    {
        _images.Add(imageUrl);
    }

    public void RemoveImage(string imageUrl)
    {
        _images.Remove(imageUrl);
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