// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System.Threading.Tasks;
    using Stripe.V2;

    /// <summary>
    /// Occurs whenever a payment attempt reaches guaranteed status.
    /// </summary>
    public class V1PaymentAttemptRecordEntryGuaranteedEventNotification : V2.Core.EventNotification
    {
        public V1PaymentAttemptRecordEntryGuaranteedEvent FetchEvent()
        {
            return this.FetchEvent<V1PaymentAttemptRecordEntryGuaranteedEvent>();
        }

        public Task<V1PaymentAttemptRecordEntryGuaranteedEvent> FetchEventAsync()
        {
            return this.FetchEventAsync<V1PaymentAttemptRecordEntryGuaranteedEvent>();
        }
    }
}
