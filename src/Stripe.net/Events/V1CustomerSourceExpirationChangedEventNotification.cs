// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System.Threading.Tasks;
    using Stripe.V2;

    /// <summary>
    /// Occurs whenever a card attached to a customer has its expiration date updated.
    /// </summary>
    public class V1CustomerSourceExpirationChangedEventNotification : V2.Core.EventNotification
    {
        public V1CustomerSourceExpirationChangedEvent FetchEvent()
        {
            return this.FetchEvent<V1CustomerSourceExpirationChangedEvent>();
        }

        public Task<V1CustomerSourceExpirationChangedEvent> FetchEventAsync()
        {
            return this.FetchEventAsync<V1CustomerSourceExpirationChangedEvent>();
        }
    }
}
