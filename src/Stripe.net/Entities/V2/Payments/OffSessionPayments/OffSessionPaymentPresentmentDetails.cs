// File generated from our OpenAPI spec
namespace Stripe.V2.Payments
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class OffSessionPaymentPresentmentDetails : StripeEntity<OffSessionPaymentPresentmentDetails>
    {
        /// <summary>
        /// Three-letter ISO currency code configured on the associated FuturePaymentContext, in
        /// lowercase, for example, cad.
        /// </summary>
        [JsonProperty("presentment_currency")]
        [STJS.JsonPropertyName("presentment_currency")]
        public string PresentmentCurrency { get; set; }
    }
}
