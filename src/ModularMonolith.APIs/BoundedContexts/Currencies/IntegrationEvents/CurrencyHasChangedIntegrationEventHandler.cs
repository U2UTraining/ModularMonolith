namespace ModularMonolith.APIs.BoundedContexts.Currencies.IntegrationEvents;

[Register(
  serviceType: typeof(IIntegrationEventHandler<CurrencyHasChangedIntegrationEvent>)
, lifetime: ServiceLifetime.Scoped
, methodNameHint: "AddCurrencyServices")]

internal sealed class CurrencyHasChangedIntegrationEventHandler
  : IIntegrationEventHandler<CurrencyHasChangedIntegrationEvent>
{
  private readonly ICommandSender _commandSender;
  private readonly IOptions<CurrencyNotificationOptions> _options;

  public CurrencyHasChangedIntegrationEventHandler(
   ICommandSender commandSender
  , IOptions<CurrencyNotificationOptions> options)
  {
    _commandSender = commandSender;
    _options = options;
  }

  public async ValueTask HandleAsync(
    CurrencyHasChangedIntegrationEvent @event
  , CancellationToken cancellationToken)
  {

    SendEmailCommand cmd = new(
      From: _options.Value.From,
      To: [.. _options.Value.To],
      CC: [],
      Subject: $"Currency {@event.CurrencyName} has been updated",
      Body: $"Currency {@event.CurrencyName} has been updated to {@event.NewValueInEuro}"
    );

    await _commandSender.ExecuteAsync(cmd);
  }
}
