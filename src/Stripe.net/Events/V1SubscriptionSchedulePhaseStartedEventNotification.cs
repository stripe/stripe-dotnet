// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System.Threading.Tasks;
    using Newtonsoft.Json;
    using Stripe.V2;
    using STJS = System.Text.Json.Serialization;

    /// <summary>
    /// Occurs when a subscription schedule enters a different current phase.
    /// </summary>
    public class V1SubscriptionSchedulePhaseStartedEventNotification : V2.Core.EventNotification
    {
        /// <summary>
        /// Object containing the reference to API resource relevant to the event.
        /// </summary>
        [JsonProperty("related_object")]
        [STJS.JsonPropertyName("related_object")]
        public V2.Core.EventNotificationRelatedObject RelatedObject { get; set; }

        /// <summary>
        /// Asynchronously retrieves the related object from the API. Make an API request on every
        /// call.
        /// </summary>
        public Task<SubscriptionSchedule> FetchRelatedObjectAsync()
        {
            return this.FetchRelatedObjectAsync<SubscriptionSchedule>(this.RelatedObject);
        }

        /// <summary>
        /// Retrieves the related object from the API. Make an API request on every call.
        /// </summary>
        public SubscriptionSchedule FetchRelatedObject()
        {
            return this.FetchRelatedObject<SubscriptionSchedule>(this.RelatedObject);
        }

        public V1SubscriptionSchedulePhaseStartedEvent FetchEvent()
        {
            return this.FetchEvent<V1SubscriptionSchedulePhaseStartedEvent>();
        }

        public Task<V1SubscriptionSchedulePhaseStartedEvent> FetchEventAsync()
        {
            return this.FetchEventAsync<V1SubscriptionSchedulePhaseStartedEvent>();
        }
    }
}
