// File generated from our OpenAPI spec
namespace Stripe.SharedPayment
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class IssuedTokenNextActionInitiateOtpAuthMethod : StripeEntity<IssuedTokenNextActionInitiateOtpAuthMethod>, IHasId
    {
        /// <summary>
        /// The opaque partner authentication method ID.
        /// </summary>
        [JsonProperty("id")]
        [STJS.JsonPropertyName("id")]
        public string Id { get; set; }

        /// <summary>
        /// The masked phone number or email address supplied by the issuer.
        /// </summary>
        [JsonProperty("masked_destination")]
        [STJS.JsonPropertyName("masked_destination")]
        public string MaskedDestination { get; set; }

        /// <summary>
        /// The verification code delivery channel.
        /// One of: <c>email</c>, or <c>sms</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("type")]
        [STJS.JsonPropertyName("type")]
        public string Type { get; set; }
    }
}
