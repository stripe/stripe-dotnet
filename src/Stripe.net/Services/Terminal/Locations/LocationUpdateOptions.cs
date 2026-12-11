// File generated from our OpenAPI spec
namespace Stripe.Terminal
{
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class LocationUpdateOptions : BaseOptions, IHasMetadata
    {
        private string configurationOverrides;
        private List<string> deviceDeployGroups;
        private string displayName;
        private string displayNameKana;
        private string displayNameKanji;
        private Dictionary<string, string> metadata;
        private string phone;

        /// <summary>
        /// The full address of the location. You can't change the location's <c>country</c>. If you
        /// need to modify the <c>country</c> field, create a new <c>Location</c> object and
        /// re-register any existing readers to that location.
        /// </summary>
        [JsonProperty("address")]
        [STJS.JsonPropertyName("address")]
        public AddressOptions Address { get; set; }

        /// <summary>
        /// The Kana variation of the full address of the location (Japan only).
        /// </summary>
        [JsonProperty("address_kana")]
        [STJS.JsonPropertyName("address_kana")]
        public AddressJapanOptions AddressKana { get; set; }

        /// <summary>
        /// The Kanji variation of the full address of the location (Japan only).
        /// </summary>
        [JsonProperty("address_kanji")]
        [STJS.JsonPropertyName("address_kanji")]
        public AddressJapanOptions AddressKanji { get; set; }

        /// <summary>
        /// The ID of a configuration that will be used to customize all readers in this location.
        /// </summary>
        [JsonProperty("configuration_overrides", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("configuration_overrides")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public string ConfigurationOverrides
        {
            get => this.configurationOverrides;
            set
            {
                this.configurationOverrides = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// An array of device deploy groups.
        /// </summary>
        [JsonProperty("device_deploy_groups", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("device_deploy_groups")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public List<string> DeviceDeployGroups
        {
            get => this.deviceDeployGroups;
            set
            {
                this.deviceDeployGroups = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// A name for the location.
        /// </summary>
        [JsonProperty("display_name", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("display_name")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public string DisplayName
        {
            get => this.displayName;
            set
            {
                this.displayName = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// The Kana variation of the name for the location (Japan only).
        /// </summary>
        [JsonProperty("display_name_kana", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("display_name_kana")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public string DisplayNameKana
        {
            get => this.displayNameKana;
            set
            {
                this.displayNameKana = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// The Kanji variation of the name for the location (Japan only).
        /// </summary>
        [JsonProperty("display_name_kanji", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("display_name_kanji")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public string DisplayNameKanji
        {
            get => this.displayNameKanji;
            set
            {
                this.displayNameKanji = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// Set of <a href="https://docs.stripe.com/api/metadata">key-value pairs</a> that you can
        /// attach to an object. This can be useful for storing additional information about the
        /// object in a structured format. Individual keys can be unset by posting an empty value to
        /// them. All keys can be unset by posting an empty value to <c>metadata</c>.
        /// </summary>
        [JsonProperty("metadata", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("metadata")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public Dictionary<string, string> Metadata
        {
            get => this.metadata;
            set
            {
                this.metadata = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// The phone number for the location.
        /// </summary>
        [JsonProperty("phone", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("phone")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public string Phone
        {
            get => this.phone;
            set
            {
                this.phone = value;
                this.SetTracker.Track();
            }
        }
    }
}
