// File generated from our OpenAPI spec
namespace Stripe
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class PaymentLinkCustomFieldOptions : INestedOptions
    {
        /// <summary>
        /// Configuration for <c>type=dropdown</c> fields.
        /// </summary>
        [JsonProperty("dropdown")]
        [STJS.JsonPropertyName("dropdown")]
        public PaymentLinkCustomFieldDropdownOptions Dropdown { get; set; }

        /// <summary>
        /// String of your choice that your integration can use to reconcile this field. Must be
        /// unique to this field, contain only ASCII letters, digits, underscores, or hyphens, and
        /// be up to 200 characters.
        /// </summary>
        [JsonProperty("key")]
        [STJS.JsonPropertyName("key")]
        public string Key { get; set; }

        /// <summary>
        /// The label for the field, displayed to the customer.
        /// </summary>
        [JsonProperty("label")]
        [STJS.JsonPropertyName("label")]
        public PaymentLinkCustomFieldLabelOptions Label { get; set; }

        /// <summary>
        /// Configuration for <c>type=numeric</c> fields.
        /// </summary>
        [JsonProperty("numeric")]
        [STJS.JsonPropertyName("numeric")]
        public PaymentLinkCustomFieldNumericOptions Numeric { get; set; }

        /// <summary>
        /// Whether the customer is required to complete the field before completing the Checkout
        /// Session. Defaults to <c>false</c>.
        /// </summary>
        [JsonProperty("optional")]
        [STJS.JsonPropertyName("optional")]
        public bool? Optional { get; set; }

        /// <summary>
        /// Configuration for <c>type=text</c> fields.
        /// </summary>
        [JsonProperty("text")]
        [STJS.JsonPropertyName("text")]
        public PaymentLinkCustomFieldTextOptions Text { get; set; }

        /// <summary>
        /// The type of the field.
        /// One of: <c>dropdown</c>, <c>numeric</c>, or <c>text</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("type")]
        [STJS.JsonPropertyName("type")]
        public string Type { get; set; }
    }
}
