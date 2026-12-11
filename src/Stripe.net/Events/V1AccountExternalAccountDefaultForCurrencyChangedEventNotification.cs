// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System.Threading.Tasks;
    using Stripe.V2;

    /// <summary>
    /// Occurs whenever an external account's default_for_currency value changes.
    /// </summary>
    public class V1AccountExternalAccountDefaultForCurrencyChangedEventNotification : V2.Core.EventNotification
    {
        public V1AccountExternalAccountDefaultForCurrencyChangedEvent FetchEvent()
        {
            return this.FetchEvent<V1AccountExternalAccountDefaultForCurrencyChangedEvent>();
        }

        public Task<V1AccountExternalAccountDefaultForCurrencyChangedEvent> FetchEventAsync()
        {
            return this.FetchEventAsync<V1AccountExternalAccountDefaultForCurrencyChangedEvent>();
        }
    }
}
