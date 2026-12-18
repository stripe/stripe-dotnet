// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System.Threading.Tasks;
    using Stripe.V2;

    /// <summary>
    /// Occurs whenever capture of a payment attempt is initiated.
    /// </summary>
    public class V1PaymentAttemptRecordEntryCaptureInitiatedEventNotification : V2.Core.EventNotification
    {
        public V1PaymentAttemptRecordEntryCaptureInitiatedEvent FetchEvent()
        {
            return this.FetchEvent<V1PaymentAttemptRecordEntryCaptureInitiatedEvent>();
        }

        public Task<V1PaymentAttemptRecordEntryCaptureInitiatedEvent> FetchEventAsync()
        {
            return this.FetchEventAsync<V1PaymentAttemptRecordEntryCaptureInitiatedEvent>();
        }
    }
}
