// File generated from our OpenAPI spec
namespace Stripe
{
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class PaymentAttemptRecordPaymentMethodDetailsLink : StripeEntity<PaymentAttemptRecordPaymentMethodDetailsLink>
    {
        /// <summary>
        /// Two-letter ISO code representing the funding source country beneath the Link payment.
        /// You could use this attribute to get a sense of international fees.
        /// </summary>
        [JsonProperty("country")]
        [STJS.JsonPropertyName("country")]
        public string Country { get; set; }

        /// <summary>
        /// The <a href="https://docs.stripe.com/payments/link/link-payment-methods">funding source
        /// group code</a> applied to this Link payment at confirmation time.
        /// </summary>
        [JsonProperty("funding_source_group")]
        [STJS.JsonPropertyName("funding_source_group")]
        public string FundingSourceGroup { get; set; }

        /// <summary>
        /// The underlying funding sources used to fund the Link payment.
        /// </summary>
        [JsonProperty("funding_sources")]
        [STJS.JsonPropertyName("funding_sources")]
        public List<PaymentAttemptRecordPaymentMethodDetailsLinkFundingSource> FundingSources { get; set; }
    }
}
