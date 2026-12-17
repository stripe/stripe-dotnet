// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System.Threading.Tasks;
    using Stripe.V2;

    /// <summary>
    /// Occurs when the release schedule for a reserve hold changes.
    /// </summary>
    public class V1ReserveHoldReleaseScheduleChangedEventNotification : V2.Core.EventNotification
    {
        public V1ReserveHoldReleaseScheduleChangedEvent FetchEvent()
        {
            return this.FetchEvent<V1ReserveHoldReleaseScheduleChangedEvent>();
        }

        public Task<V1ReserveHoldReleaseScheduleChangedEvent> FetchEventAsync()
        {
            return this.FetchEventAsync<V1ReserveHoldReleaseScheduleChangedEvent>();
        }
    }
}
