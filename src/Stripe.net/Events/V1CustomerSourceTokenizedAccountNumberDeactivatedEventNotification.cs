// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System.Threading.Tasks;
    using Stripe.V2;

    /// <summary>
    /// Occurs whenever a bank account's tokenized account number attached to a customer is
    /// deactivated.
    /// </summary>
    public class V1CustomerSourceTokenizedAccountNumberDeactivatedEventNotification : V2.Core.EventNotification
    {
        public V1CustomerSourceTokenizedAccountNumberDeactivatedEvent FetchEvent()
        {
            return this.FetchEvent<V1CustomerSourceTokenizedAccountNumberDeactivatedEvent>();
        }

        public Task<V1CustomerSourceTokenizedAccountNumberDeactivatedEvent> FetchEventAsync()
        {
            return this.FetchEventAsync<V1CustomerSourceTokenizedAccountNumberDeactivatedEvent>();
        }
    }
}
