// File generated from our OpenAPI spec
namespace Stripe.V2.Core
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class AccountConfigurationMoneyManagerCapabilitiesConsumerStorageOutbound : StripeEntity<AccountConfigurationMoneyManagerCapabilitiesConsumerStorageOutbound>
    {
        /// <summary>
        /// Can send consumer storage-type funds on Stripe in EUR.
        /// </summary>
        [JsonProperty("eur")]
        [STJS.JsonPropertyName("eur")]
        public AccountConfigurationMoneyManagerCapabilitiesConsumerStorageOutboundEur Eur { get; set; }

        /// <summary>
        /// Can send consumer storage-type funds on Stripe in GBP.
        /// </summary>
        [JsonProperty("gbp")]
        [STJS.JsonPropertyName("gbp")]
        public AccountConfigurationMoneyManagerCapabilitiesConsumerStorageOutboundGbp Gbp { get; set; }

        /// <summary>
        /// Can send consumer storage-type funds on Stripe in USD.
        /// </summary>
        [JsonProperty("usd")]
        [STJS.JsonPropertyName("usd")]
        public AccountConfigurationMoneyManagerCapabilitiesConsumerStorageOutboundUsd Usd { get; set; }

        /// <summary>
        /// Can send consumer storage-type funds on Stripe in USDC.
        /// </summary>
        [JsonProperty("usdc")]
        [STJS.JsonPropertyName("usdc")]
        public AccountConfigurationMoneyManagerCapabilitiesConsumerStorageOutboundUsdc Usdc { get; set; }
    }
}
