// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System.Threading.Tasks;
    using Stripe.V2;

    /// <summary>
    /// Occurs whenever a payment attempt is initiated.
    /// </summary>
    public class V1PaymentAttemptRecordEntryInitiatedEventNotification : V2.Core.EventNotification
    {
        public V1PaymentAttemptRecordEntryInitiatedEvent FetchEvent()
        {
            return this.FetchEvent<V1PaymentAttemptRecordEntryInitiatedEvent>();
        }

        public Task<V1PaymentAttemptRecordEntryInitiatedEvent> FetchEventAsync()
        {
            return this.FetchEventAsync<V1PaymentAttemptRecordEntryInitiatedEvent>();
        }
    }
}
