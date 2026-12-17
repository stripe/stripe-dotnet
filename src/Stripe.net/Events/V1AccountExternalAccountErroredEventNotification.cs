// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System.Threading.Tasks;
    using Stripe.V2;

    /// <summary>
    /// Occurs whenever an external account is errored.
    /// </summary>
    public class V1AccountExternalAccountErroredEventNotification : V2.Core.EventNotification
    {
        public V1AccountExternalAccountErroredEvent FetchEvent()
        {
            return this.FetchEvent<V1AccountExternalAccountErroredEvent>();
        }

        public Task<V1AccountExternalAccountErroredEvent> FetchEventAsync()
        {
            return this.FetchEventAsync<V1AccountExternalAccountErroredEvent>();
        }
    }
}
