// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System.Threading.Tasks;
    using Stripe.V2;

    /// <summary>
    /// Occurs whenever a bank account attached to a customer fails verification.
    /// </summary>
    public class V1CustomerSourceVerificationFailedEventNotification : V2.Core.EventNotification
    {
        public V1CustomerSourceVerificationFailedEvent FetchEvent()
        {
            return this.FetchEvent<V1CustomerSourceVerificationFailedEvent>();
        }

        public Task<V1CustomerSourceVerificationFailedEvent> FetchEventAsync()
        {
            return this.FetchEventAsync<V1CustomerSourceVerificationFailedEvent>();
        }
    }
}
