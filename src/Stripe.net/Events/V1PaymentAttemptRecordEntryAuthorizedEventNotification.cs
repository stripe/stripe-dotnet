// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System.Threading.Tasks;
    using Stripe.V2;

    /// <summary>
    /// Occurs whenever a payment attempt is authorized.
    /// </summary>
    public class V1PaymentAttemptRecordEntryAuthorizedEventNotification : V2.Core.EventNotification
    {
        public V1PaymentAttemptRecordEntryAuthorizedEvent FetchEvent()
        {
            return this.FetchEvent<V1PaymentAttemptRecordEntryAuthorizedEvent>();
        }

        public Task<V1PaymentAttemptRecordEntryAuthorizedEvent> FetchEventAsync()
        {
            return this.FetchEventAsync<V1PaymentAttemptRecordEntryAuthorizedEvent>();
        }
    }
}
