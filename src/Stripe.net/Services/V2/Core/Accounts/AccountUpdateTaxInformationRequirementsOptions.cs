// File generated from our OpenAPI spec
namespace Stripe.V2.Core
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class AccountUpdateTaxInformationRequirementsOptions : BaseOptions
    {
        /// <summary>
        /// W-8/W-9 collection options. Requires a recipient configuration when provided. Omitting
        /// these options leaves enrollment and tax information requests unchanged.
        /// </summary>
        [JsonProperty("us_w8_or_w9")]
        [STJS.JsonPropertyName("us_w8_or_w9")]
        public AccountUpdateTaxInformationRequirementsUsW8OrW9Options UsW8OrW9 { get; set; }
    }
}
