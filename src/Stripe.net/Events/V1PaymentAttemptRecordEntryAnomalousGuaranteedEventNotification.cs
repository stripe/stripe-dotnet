// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System.Threading.Tasks;
    using Stripe.V2;

    /// <summary>
    /// Occurs whenever a payment attempt is marked anomalously guaranteed.
    /// </summary>
    public class V1PaymentAttemptRecordEntryAnomalousGuaranteedEventNotification : V2.Core.EventNotification
    {
        public V1PaymentAttemptRecordEntryAnomalousGuaranteedEvent FetchEvent()
        {
            return this.FetchEvent<V1PaymentAttemptRecordEntryAnomalousGuaranteedEvent>();
        }

        public Task<V1PaymentAttemptRecordEntryAnomalousGuaranteedEvent> FetchEventAsync()
        {
            return this.FetchEventAsync<V1PaymentAttemptRecordEntryAnomalousGuaranteedEvent>();
        }
    }
}
