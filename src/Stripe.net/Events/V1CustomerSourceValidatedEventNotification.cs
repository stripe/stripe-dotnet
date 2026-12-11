// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System.Threading.Tasks;
    using Stripe.V2;

    /// <summary>
    /// Occurs whenever a bank account attached to a customer is validated.
    /// </summary>
    public class V1CustomerSourceValidatedEventNotification : V2.Core.EventNotification
    {
        public V1CustomerSourceValidatedEvent FetchEvent()
        {
            return this.FetchEvent<V1CustomerSourceValidatedEvent>();
        }

        public Task<V1CustomerSourceValidatedEvent> FetchEventAsync()
        {
            return this.FetchEventAsync<V1CustomerSourceValidatedEvent>();
        }
    }
}
