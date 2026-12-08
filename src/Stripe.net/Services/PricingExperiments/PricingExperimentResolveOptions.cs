// File generated from our OpenAPI spec
namespace Stripe
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class PricingExperimentResolveOptions : BaseOptions
    {
        /// <summary>
        /// A stable, opaque identifier for the visitor, such as a first-party cookie value. Don't
        /// send direct identifiers such as email addresses. Stripe stores only a keyed hash scoped
        /// to your account, mode and this experiment, and never returns the value.
        /// </summary>
        [JsonProperty("visitor")]
        [STJS.JsonPropertyName("visitor")]
        public string Visitor { get; set; }
    }
}
