// File generated from our OpenAPI spec
namespace Stripe.Terminal
{
    using System.Collections.Generic;
    using System.Linq;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class ReaderSoftware : StripeEntity<ReaderSoftware>
    {
        #region Expandable DeviceAssetVersions

        /// <summary>
        /// (IDs of the DeviceAssetVersions)
        /// list of installed android apks on this reader.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public List<string> DeviceAssetVersionIds
        {
            get => this.InternalDeviceAssetVersions?.Select((x) => x.Id).ToList();
            set => this.InternalDeviceAssetVersions = SetExpandableArrayIds<DeviceAssetVersion>(value);
        }

        /// <summary>
        /// (Expanded)
        /// list of installed android apks on this reader.
        ///
        /// For more information, see the <a href="https://stripe.com/docs/expand">expand documentation</a>.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public List<DeviceAssetVersion> DeviceAssetVersions
        {
            get => this.InternalDeviceAssetVersions?.Select((x) => x.ExpandedObject).ToList();
            set => this.InternalDeviceAssetVersions = SetExpandableArrayObjects(value);
        }

        [JsonProperty("device_asset_versions", ItemConverterType = typeof(ExpandableFieldConverter<DeviceAssetVersion>))]
        [STJS.JsonPropertyName("device_asset_versions")]
        internal List<ExpandableField<DeviceAssetVersion>> InternalDeviceAssetVersions { get; set; }
        #endregion

        /// <summary>
        /// A description of software versions on this reader.
        /// </summary>
        [JsonProperty("version")]
        [STJS.JsonPropertyName("version")]
        public string Version { get; set; }
    }
}
