// File generated from our OpenAPI spec
namespace Stripe.V2.Core
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    /// <summary>
    /// The result of an Account tax information requirements update. This does not indicate
    /// that tax information collection is complete.
    /// </summary>
    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class AccountTaxInformationRequirementsUpdateResult : StripeEntity<AccountTaxInformationRequirementsUpdateResult>, IHasObject
    {
        /// <summary>
        /// String representing the object's type. Objects of the same type share the same value of
        /// the object field.
        /// </summary>
        [JsonProperty("object")]
        [STJS.JsonPropertyName("object")]
        public string Object { get; set; }

        /// <summary>
        /// Has the value <c>true</c> if the object exists in live mode or the value <c>false</c> if
        /// the object exists in test mode.
        /// </summary>
        [JsonProperty("livemode")]
        [STJS.JsonPropertyName("livemode")]
        public bool Livemode { get; set; }

        /// <summary>
        /// Whether the update completed successfully. This does not indicate that tax information
        /// collection is complete.
        /// </summary>
        [JsonProperty("success")]
        [STJS.JsonPropertyName("success")]
        public bool Success { get; set; }
    }
}
