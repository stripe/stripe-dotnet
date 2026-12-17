// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System.Threading.Tasks;
    using Stripe.V2;

    /// <summary>
    /// Occurs whenever an external account's tokenized account number is deactivated.
    /// </summary>
    public class V1AccountExternalAccountTokenizedAccountNumberDeactivatedEventNotification : V2.Core.EventNotification
    {
        public V1AccountExternalAccountTokenizedAccountNumberDeactivatedEvent FetchEvent()
        {
            return this.FetchEvent<V1AccountExternalAccountTokenizedAccountNumberDeactivatedEvent>();
        }

        public Task<V1AccountExternalAccountTokenizedAccountNumberDeactivatedEvent> FetchEventAsync()
        {
            return this.FetchEventAsync<V1AccountExternalAccountTokenizedAccountNumberDeactivatedEvent>();
        }
    }
}
