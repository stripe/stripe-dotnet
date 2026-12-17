// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System.Threading.Tasks;
    using Stripe.V2;

    /// <summary>
    /// Occurs whenever an external account's verification fails.
    /// </summary>
    public class V1AccountExternalAccountVerificationFailedEventNotification : V2.Core.EventNotification
    {
        public V1AccountExternalAccountVerificationFailedEvent FetchEvent()
        {
            return this.FetchEvent<V1AccountExternalAccountVerificationFailedEvent>();
        }

        public Task<V1AccountExternalAccountVerificationFailedEvent> FetchEventAsync()
        {
            return this.FetchEventAsync<V1AccountExternalAccountVerificationFailedEvent>();
        }
    }
}
