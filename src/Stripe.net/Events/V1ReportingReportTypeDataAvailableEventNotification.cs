// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System.Threading.Tasks;
    using Newtonsoft.Json;
    using Stripe.V2;
    using STJS = System.Text.Json.Serialization;

    /// <summary>
    /// Occurs whenever new data becomes available for a report type.
    /// </summary>
    public class V1ReportingReportTypeDataAvailableEventNotification : V2.Core.EventNotification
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
        public Task<Reporting.ReportType> FetchRelatedObjectAsync()
        {
            return this.FetchRelatedObjectAsync<Reporting.ReportType>(this.RelatedObject);
        }

        /// <summary>
        /// Retrieves the related object from the API. Make an API request on every call.
        /// </summary>
        public Reporting.ReportType FetchRelatedObject()
        {
            return this.FetchRelatedObject<Reporting.ReportType>(this.RelatedObject);
        }

        public V1ReportingReportTypeDataAvailableEvent FetchEvent()
        {
            return this.FetchEvent<V1ReportingReportTypeDataAvailableEvent>();
        }

        public Task<V1ReportingReportTypeDataAvailableEvent> FetchEventAsync()
        {
            return this.FetchEventAsync<V1ReportingReportTypeDataAvailableEvent>();
        }
    }
}
