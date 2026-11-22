using ECommerce.Application.Common;
using ECommerce.Application.Contracts;
using Microsoft.Extensions.Options;
using Stripe;

namespace ECommerce.Infrastructure.Payments
{
    internal class StripePaymentGateway : IPaymentGateway
    {

        private readonly PaymentGatewaySettings _settings;
        private readonly PaymentIntentService _paymentIntentService = new();
        public StripePaymentGateway(IOptions<PaymentGatewaySettings> options)
        {
            _settings = options.Value;
            StripeConfiguration.ApiKey = _settings.SecretKey; // Integrate With Stripe
        }
        public async Task<PaymentIntentResult> CreatePaymentIntentAsync(decimal amount, string currency, CancellationToken ct = default)
        {
            var options = new PaymentIntentCreateOptions
            {
                Amount = (long)(amount * 100), // Stripe expects amount in cents
                Currency = currency.ToLower(),
                AllowedPaymentMethodTypes = ["card"]
            };
            var intent = await _paymentIntentService.CreateAsync(options, cancellationToken: ct);

            return new PaymentIntentResult(intent.ClientSecret, intent.Id);
        }

        public async Task<PaymentIntentResult> UpdatePaymentIntentAsync(decimal amount, string paymentIntentId, CancellationToken ct = default)
        {


            var options = new PaymentIntentUpdateOptions
            {
                Amount = (long)(amount * 100), // Stripe expects amount in cents
            };

            var intent = await _paymentIntentService.UpdateAsync(paymentIntentId, options, cancellationToken: ct);
            return new PaymentIntentResult(intent.ClientSecret, intent.Id);



        }
    }
}
