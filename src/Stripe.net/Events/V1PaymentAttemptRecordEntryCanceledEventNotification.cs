// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System.Threading.Tasks;
    using Stripe.V2;

    /// <summary>
    /// Occurs whenever a payment attempt is canceled.
    /// </summary>
    public class V1PaymentAttemptRecordEntryCanceledEventNotification : V2.Core.EventNotification
    {
        public V1PaymentAttemptRecordEntryCanceledEvent FetchEvent()
        {
            return this.FetchEvent<V1PaymentAttemptRecordEntryCanceledEvent>();
        }

        public Task<V1PaymentAttemptRecordEntryCanceledEvent> FetchEventAsync()
        {
            return this.FetchEventAsync<V1PaymentAttemptRecordEntryCanceledEvent>();
        }
    }
}
