// File generated from our OpenAPI spec
namespace Stripe
{
    using System;
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    /// <summary>
    /// ConfirmationTokens help transport client side data collected by Stripe JS over to your
    /// server for confirming a PaymentIntent or SetupIntent. If the confirmation is successful,
    /// values present on the ConfirmationToken are written onto the Intent.
    ///
    /// If unused, the ConfirmationToken expires 12 hours after creation.
    ///
    /// To learn more about how to use ConfirmationToken, visit the related guides: - <a
    /// href="https://docs.stripe.com/payments/finalize-payments-on-the-server">Finalize
    /// payments on the server</a> - <a
    /// href="https://docs.stripe.com/payments/build-a-two-step-confirmation">Build two-step
    /// confirmation</a>.
    /// </summary>
    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class ConfirmationToken : StripeEntity<ConfirmationToken>, IHasId, IHasMetadata, IHasObject
    {
        /// <summary>
        /// Unique identifier for the object.
        /// </summary>
        [JsonProperty("id")]
        [STJS.JsonPropertyName("id")]
        public string Id { get; set; }

        /// <summary>
        /// String representing the object's type. Objects of the same type share the same value.
        /// </summary>
        [JsonProperty("object")]
        [STJS.JsonPropertyName("object")]
        public string Object { get; set; }

        /// <summary>
        /// Time at which the object was created. Measured in seconds since the Unix epoch.
        /// </summary>
        [JsonProperty("created")]
        [JsonConverter(typeof(UnixDateTimeConverter))]
        [STJS.JsonPropertyName("created")]
        [STJS.JsonConverter(typeof(STJUnixDateTimeConverter))]
        public DateTime Created { get; set; } = Stripe.Infrastructure.DateTimeUtils.UnixEpoch;

        /// <summary>
        /// Time at which this ConfirmationToken expires and can no longer be used to confirm a
        /// PaymentIntent or SetupIntent. If unused, the ConfirmationToken expires 12 hours after
        /// creation.
        /// </summary>
        [JsonProperty("expires_at")]
        [JsonConverter(typeof(UnixDateTimeConverter))]
        [STJS.JsonPropertyName("expires_at")]
        [STJS.JsonConverter(typeof(STJUnixDateTimeConverter))]
        public DateTime? ExpiresAt { get; set; }

        /// <summary>
        /// If the object exists in live mode, the value is <c>true</c>. Otherwise, the value is
        /// <c>false</c>, including for objects in a sandbox.
        /// </summary>
        [JsonProperty("livemode")]
        [STJS.JsonPropertyName("livemode")]
        public bool Livemode { get; set; }

        /// <summary>
        /// Data used for generating a Mandate.
        /// </summary>
        [JsonProperty("mandate_data")]
        [STJS.JsonPropertyName("mandate_data")]
        public ConfirmationTokenMandateData MandateData { get; set; }

        /// <summary>
        /// Set of key-value pairs that you can attach to an object. This can be useful for storing
        /// additional information about the object in a structured format.
        /// </summary>
        [JsonProperty("metadata")]
        [STJS.JsonPropertyName("metadata")]
        public Dictionary<string, string> Metadata { get; set; }

        /// <summary>
        /// ID of the PaymentIntent that this ConfirmationToken was used to confirm, or null if this
        /// ConfirmationToken has not yet been used.
        /// </summary>
        [JsonProperty("payment_intent")]
        [STJS.JsonPropertyName("payment_intent")]
        public string PaymentIntent { get; set; }

        /// <summary>
        /// Payment-method-specific configuration for this ConfirmationToken.
        /// </summary>
        [JsonProperty("payment_method_options")]
        [STJS.JsonPropertyName("payment_method_options")]
        public ConfirmationTokenPaymentMethodOptions PaymentMethodOptions { get; set; }

        /// <summary>
        /// Payment details collected by the Payment Element, used to create a PaymentMethod when a
        /// PaymentIntent or SetupIntent is confirmed with this ConfirmationToken.
        /// </summary>
        [JsonProperty("payment_method_preview")]
        [STJS.JsonPropertyName("payment_method_preview")]
        public ConfirmationTokenPaymentMethodPreview PaymentMethodPreview { get; set; }

        /// <summary>
        /// Return URL used to confirm the Intent.
        /// </summary>
        [JsonProperty("return_url")]
        [STJS.JsonPropertyName("return_url")]
        public string ReturnUrl { get; set; }

        /// <summary>
        /// Indicates that you intend to make future payments with this ConfirmationToken's payment
        /// method.
        ///
        /// The presence of this property will <a
        /// href="https://docs.stripe.com/payments/save-during-payment">attach the payment
        /// method</a> to the PaymentIntent's Customer, if present, after the PaymentIntent is
        /// confirmed and any required actions from the user are complete.
        /// One of: <c>off_session</c>, or <c>on_session</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("setup_future_usage")]
        [STJS.JsonPropertyName("setup_future_usage")]
        public string SetupFutureUsage { get; set; }

        /// <summary>
        /// ID of the SetupIntent that this ConfirmationToken was used to confirm, or null if this
        /// ConfirmationToken has not yet been used.
        /// </summary>
        [JsonProperty("setup_intent")]
        [STJS.JsonPropertyName("setup_intent")]
        public string SetupIntent { get; set; }

        /// <summary>
        /// Shipping information collected on this ConfirmationToken.
        /// </summary>
        [JsonProperty("shipping")]
        [STJS.JsonPropertyName("shipping")]
        public ConfirmationTokenShipping Shipping { get; set; }

        /// <summary>
        /// Indicates whether the Stripe SDK is used to handle confirmation flow. Defaults to
        /// <c>true</c> on ConfirmationToken.
        /// </summary>
        [JsonProperty("use_stripe_sdk")]
        [STJS.JsonPropertyName("use_stripe_sdk")]
        public bool UseStripeSdk { get; set; }
    }
}
