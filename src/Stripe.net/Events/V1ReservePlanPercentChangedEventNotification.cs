// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System.Threading.Tasks;
    using Stripe.V2;

    /// <summary>
    /// Occurs when the reserve percentage per charge on a reserve plan changes.
    /// </summary>
    public class V1ReservePlanPercentChangedEventNotification : V2.Core.EventNotification
    {
        public V1ReservePlanPercentChangedEvent FetchEvent()
        {
            return this.FetchEvent<V1ReservePlanPercentChangedEvent>();
        }

        public Task<V1ReservePlanPercentChangedEvent> FetchEventAsync()
        {
            return this.FetchEventAsync<V1ReservePlanPercentChangedEvent>();
        }
    }
}
