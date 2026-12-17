// File generated from our OpenAPI spec
namespace Stripe
{
    using System;
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class PromotionCodeCreateOptions : BaseOptions, IHasMetadata
    {
        /// <summary>
        /// Whether the promotion code is currently active.
        /// </summary>
        [JsonProperty("active")]
        [STJS.JsonPropertyName("active")]
        public bool? Active { get; set; }

        /// <summary>
        /// The customer-facing code. Regardless of case, this code must be unique across all active
        /// promotion codes for a specific customer. Valid characters are lower case letters (a-z),
        /// upper case letters (A-Z), digits (0-9), dashes (-), and underscores (_).
        ///
        /// If left blank, we will generate one automatically.
        /// </summary>
        [JsonProperty("code")]
        [STJS.JsonPropertyName("code")]
        public string Code { get; set; }

        /// <summary>
        /// The customer who can use this promotion code. If not set, all customers can use the
        /// promotion code.
        /// </summary>
        [JsonProperty("customer")]
        [STJS.JsonPropertyName("customer")]
        public string Customer { get; set; }

        /// <summary>
        /// The account representing the customer who can use this promotion code. If not set, all
        /// customers can use the promotion code.
        /// </summary>
        [JsonProperty("customer_account")]
        [STJS.JsonPropertyName("customer_account")]
        public string CustomerAccount { get; set; }

        /// <summary>
        /// The timestamp at which this promotion code will expire. If the coupon has specified a
        /// <c>redeem_by</c>, then this value cannot be after the coupon's <c>redeem_by</c>.
        /// </summary>
        [JsonProperty("expires_at")]
        [JsonConverter(typeof(UnixDateTimeConverter))]
        [STJS.JsonPropertyName("expires_at")]
        [STJS.JsonConverter(typeof(STJUnixDateTimeConverter))]
        public DateTime? ExpiresAt { get; set; }

        /// <summary>
        /// A positive integer specifying the number of times the promotion code can be redeemed. If
        /// the coupon has specified a <c>max_redemptions</c>, then this value cannot be greater
        /// than the coupon's <c>max_redemptions</c>.
        /// </summary>
        [JsonProperty("max_redemptions")]
        [STJS.JsonPropertyName("max_redemptions")]
        public long? MaxRedemptions { get; set; }

        /// <summary>
        /// Set of <a href="https://docs.stripe.com/api/metadata">key-value pairs</a> that you can
        /// attach to an object. This can be useful for storing additional information about the
        /// object in a structured format. Individual keys can be unset by posting an empty value to
        /// them. All keys can be unset by posting an empty value to <c>metadata</c>.
        /// </summary>
        [JsonProperty("metadata")]
        [STJS.JsonPropertyName("metadata")]
        public Dictionary<string, string> Metadata { get; set; }

        /// <summary>
        /// The promotion referenced by this promotion code.
        /// </summary>
        [JsonProperty("promotion")]
        [STJS.JsonPropertyName("promotion")]
        public PromotionCodePromotionOptions Promotion { get; set; }

        /// <summary>
        /// Settings that restrict the redemption of the promotion code.
        /// </summary>
        [JsonProperty("restrictions")]
        [STJS.JsonPropertyName("restrictions")]
        public PromotionCodeRestrictionsOptions Restrictions { get; set; }
    }
}
