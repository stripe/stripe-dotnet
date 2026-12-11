// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System.Threading.Tasks;
    using Stripe.V2;

    /// <summary>
    /// Occurs whenever a bank account attached to a customer passes full verification.
    /// </summary>
    public class V1CustomerSourceVerifiedEventNotification : V2.Core.EventNotification
    {
        public V1CustomerSourceVerifiedEvent FetchEvent()
        {
            return this.FetchEvent<V1CustomerSourceVerifiedEvent>();
        }

        public Task<V1CustomerSourceVerifiedEvent> FetchEventAsync()
        {
            return this.FetchEventAsync<V1CustomerSourceVerifiedEvent>();
        }
    }
}
