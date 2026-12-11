// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System.Threading.Tasks;
    using Stripe.V2;

    /// <summary>
    /// Occurs whenever a payment attempt's capture settles.
    /// </summary>
    public class V1PaymentAttemptRecordEntryCaptureSettledEventNotification : V2.Core.EventNotification
    {
        public V1PaymentAttemptRecordEntryCaptureSettledEvent FetchEvent()
        {
            return this.FetchEvent<V1PaymentAttemptRecordEntryCaptureSettledEvent>();
        }

        public Task<V1PaymentAttemptRecordEntryCaptureSettledEvent> FetchEventAsync()
        {
            return this.FetchEventAsync<V1PaymentAttemptRecordEntryCaptureSettledEvent>();
        }
    }
}
