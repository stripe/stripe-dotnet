// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System.Threading.Tasks;
    using Stripe.V2;

    /// <summary>
    /// Occurs whenever an external account is added as a payout method.
    /// </summary>
    public class V1AccountExternalAccountPayoutMethodAddedEventNotification : V2.Core.EventNotification
    {
        public V1AccountExternalAccountPayoutMethodAddedEvent FetchEvent()
        {
            return this.FetchEvent<V1AccountExternalAccountPayoutMethodAddedEvent>();
        }

        public Task<V1AccountExternalAccountPayoutMethodAddedEvent> FetchEventAsync()
        {
            return this.FetchEventAsync<V1AccountExternalAccountPayoutMethodAddedEvent>();
        }
    }
}
