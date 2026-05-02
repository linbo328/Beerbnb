using Microsoft.Extensions.Options;

namespace Beerbnb.Payment.Infrastructure;

internal sealed class PaymentProcessingOptionsValidator : IValidateOptions<PaymentProcessingOptions>
{
    public ValidateOptionsResult Validate(string? name, PaymentProcessingOptions options)
    {
        if (options.DelayInSeconds < 0 || options.DelayInSeconds > 300)
        {
            return ValidateOptionsResult.Fail("Payment:Processing:DelayInSeconds must be between 0 and 300.");
        }

        return ValidateOptionsResult.Success;
    }
}
