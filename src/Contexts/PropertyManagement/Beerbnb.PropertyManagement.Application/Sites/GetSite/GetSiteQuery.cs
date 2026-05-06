using Beerbnb.Common.Application.Messaging;

namespace Beerbnb.PropertyManagement.Application.Sites.GetSite;

public sealed record GetSiteQuery(Guid SiteId) : IQuery<SiteResponse>;