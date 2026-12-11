// File generated from our OpenAPI spec
namespace Stripe.V2.Core
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class AccountTokenCreateIdentityIndividualScriptNamesOptions : INestedOptions
    {
        /// <summary>
        /// Persons name in Chinese script. The surname and given name combined can't exceed 32
        /// characters.
        /// </summary>
        [JsonProperty("chinese")]
        [STJS.JsonPropertyName("chinese")]
        public AccountTokenCreateIdentityIndividualScriptNamesChineseOptions Chinese { get; set; }

        /// <summary>
        /// Persons name in kana script.
        /// </summary>
        [JsonProperty("kana")]
        [STJS.JsonPropertyName("kana")]
        public AccountTokenCreateIdentityIndividualScriptNamesKanaOptions Kana { get; set; }

        /// <summary>
        /// Persons name in kanji script.
        /// </summary>
        [JsonProperty("kanji")]
        [STJS.JsonPropertyName("kanji")]
        public AccountTokenCreateIdentityIndividualScriptNamesKanjiOptions Kanji { get; set; }
    }
}
