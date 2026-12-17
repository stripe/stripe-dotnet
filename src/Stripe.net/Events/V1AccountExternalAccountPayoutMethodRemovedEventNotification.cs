// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System.Threading.Tasks;
    using Stripe.V2;

    /// <summary>
    /// Occurs whenever an external account is removed as a payout method.
    /// </summary>
    public class V1AccountExternalAccountPayoutMethodRemovedEventNotification : V2.Core.EventNotification
    {
        public V1AccountExternalAccountPayoutMethodRemovedEvent FetchEvent()
        {
            return this.FetchEvent<V1AccountExternalAccountPayoutMethodRemovedEvent>();
        }

        public Task<V1AccountExternalAccountPayoutMethodRemovedEvent> FetchEventAsync()
        {
            return this.FetchEventAsync<V1AccountExternalAccountPayoutMethodRemovedEvent>();
        }
    }
}
