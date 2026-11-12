namespace ModularMonolith.APIs.BoundedContexts.Shopping.DomainEvents;

public sealed record class ShoppingBasketHasNewGameEvent(
  ShoppingBasket basket
, Guid EventId
, PK<int> GameId
)
: IIntegrationEvent
{ }
