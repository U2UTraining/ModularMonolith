namespace ModularMonolith.APIs.BoundedContexts.Shopping.IntegrationEvents;

public sealed record class ShoppingBasketHasBeenCreatedEvent(
  Guid EventId
, ShoppingBasket basket
)
: IIntegrationEvent
{ }
