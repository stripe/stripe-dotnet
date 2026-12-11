// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System.Threading.Tasks;
    using Stripe.V2;

    /// <summary>
    /// Occurs whenever a payment attempt is authenticated.
    /// </summary>
    public class V1PaymentAttemptRecordEntryAuthenticatedEventNotification : V2.Core.EventNotification
    {
        public V1PaymentAttemptRecordEntryAuthenticatedEvent FetchEvent()
        {
            return this.FetchEvent<V1PaymentAttemptRecordEntryAuthenticatedEvent>();
        }

        public Task<V1PaymentAttemptRecordEntryAuthenticatedEvent> FetchEventAsync()
        {
            return this.FetchEventAsync<V1PaymentAttemptRecordEntryAuthenticatedEvent>();
        }
    }
}
