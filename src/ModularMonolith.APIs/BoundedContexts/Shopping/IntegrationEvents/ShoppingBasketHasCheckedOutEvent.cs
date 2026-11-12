namespace ModularMonolith.APIs.BoundedContexts.Shopping.IntegrationEvents;

public sealed record class ShoppingBasketHasCheckedOutEvent(
  Guid EventId
, PK<int> ShoppingBasketId)
: IIntegrationEvent
{ }
