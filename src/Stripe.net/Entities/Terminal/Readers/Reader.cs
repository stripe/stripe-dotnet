// File generated from our OpenAPI spec
namespace Stripe.Terminal
{
    using System;
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    /// <summary>
    /// A Reader represents a physical device for accepting payment details.
    ///
    /// Related guide: <a
    /// href="https://docs.stripe.com/terminal/payments/connect-reader">Connecting to a
    /// reader</a>.
    /// </summary>
    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class Reader : StripeEntity<Reader>, IHasId, IHasMetadata, IHasObject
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
        /// The most recent action performed by the reader.
        /// </summary>
        [JsonProperty("action")]
        [STJS.JsonPropertyName("action")]
        public ReaderAction Action { get; set; }

        /// <summary>
        /// Whether this object is deleted or not.
        /// </summary>
        [JsonProperty("deleted", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("deleted")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public bool? Deleted { get; set; }

        /// <summary>
        /// Details about the last deployment for this Reader.
        /// </summary>
        [JsonProperty("deployment_details")]
        [STJS.JsonPropertyName("deployment_details")]
        public ReaderDeploymentDetails DeploymentDetails { get; set; }

        #region Expandable DeviceDeployGroup

        /// <summary>
        /// (ID of the DeviceDeployGroup)
        /// The DeviceDeployGroup which this reader belongs to.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public string DeviceDeployGroupId
        {
            get => this.InternalDeviceDeployGroup?.Id;
            set => this.InternalDeviceDeployGroup = SetExpandableFieldId(value, this.InternalDeviceDeployGroup);
        }

        /// <summary>
        /// (Expanded)
        /// The DeviceDeployGroup which this reader belongs to.
        ///
        /// For more information, see the <a href="https://stripe.com/docs/expand">expand documentation</a>.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public DeviceDeployGroup DeviceDeployGroup
        {
            get => this.InternalDeviceDeployGroup?.ExpandedObject;
            set => this.InternalDeviceDeployGroup = SetExpandableFieldObject(value, this.InternalDeviceDeployGroup);
        }

        [JsonProperty("device_deploy_group")]
        [JsonConverter(typeof(ExpandableFieldConverter<DeviceDeployGroup>))]
        [STJS.JsonPropertyName("device_deploy_group")]
        [STJS.JsonConverter(typeof(STJExpandableFieldConverter<DeviceDeployGroup>))]
        internal ExpandableField<DeviceDeployGroup> InternalDeviceDeployGroup { get; set; }
        #endregion

        /// <summary>
        /// The reported device health of the reader. Device health is currently available only for
        /// smart readers. <c>needs_attention</c> indicates a reported security issue. Informational
        /// only, reports can originate from unauthenticated devices, so this field should not be
        /// used to block payments or money movement.
        /// One of: <c>needs_attention</c>, <c>no_issues_detected</c>, or <c>unavailable</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("device_health")]
        [STJS.JsonPropertyName("device_health")]
        public string DeviceHealth { get; set; }

        /// <summary>
        /// The reported conditions affecting the reader's device health. Empty when device health
        /// is unavailable or no conditions are reported. Informational only, reports can originate
        /// from unauthenticated devices, so this field should not be used to block payments or
        /// money movement.
        /// </summary>
        [JsonProperty("device_health_details")]
        [STJS.JsonPropertyName("device_health_details")]
        public List<ReaderDeviceHealthDetail> DeviceHealthDetails { get; set; }

        /// <summary>
        /// The current software version of the reader.
        /// </summary>
        [JsonProperty("device_sw_version")]
        [STJS.JsonPropertyName("device_sw_version")]
        public string DeviceSwVersion { get; set; }

        /// <summary>
        /// Device type of the reader.
        /// One of: <c>bbpos_chipper2x</c>, <c>bbpos_wisepad3</c>, <c>bbpos_wisepos_e</c>,
        /// <c>mobile_phone_reader</c>, <c>simulated_stripe_s700</c>, <c>simulated_stripe_s710</c>,
        /// <c>simulated_stripe_t600</c>, <c>simulated_verifone_m425</c>,
        /// <c>simulated_verifone_p630</c>, <c>simulated_verifone_ux700</c>,
        /// <c>simulated_verifone_v660p</c>, <c>simulated_wisepos_e</c>, <c>stripe_m2</c>,
        /// <c>stripe_s700</c>, <c>stripe_s700_devkit</c>, <c>stripe_s710</c>,
        /// <c>stripe_s710_devkit</c>, <c>stripe_t600</c>, <c>stripe_t600_devkit</c>,
        /// <c>verifone_P400</c>, <c>verifone_m425</c>, <c>verifone_p630</c>, <c>verifone_ux700</c>,
        /// <c>verifone_ux700_devkit</c>, <c>verifone_v660p</c>, or <c>verifone_v660p_devkit</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("device_type")]
        [STJS.JsonPropertyName("device_type")]
        public string DeviceType { get; set; }

        /// <summary>
        /// The local IP address of the reader.
        /// </summary>
        [JsonProperty("ip_address")]
        [STJS.JsonPropertyName("ip_address")]
        public string IpAddress { get; set; }

        /// <summary>
        /// Custom label given to the reader for easier identification.
        /// </summary>
        [JsonProperty("label")]
        [STJS.JsonPropertyName("label")]
        public string Label { get; set; }

        /// <summary>
        /// The last time this reader reported to Stripe backend. Measured in seconds since the Unix
        /// epoch.
        /// </summary>
        [JsonProperty("last_reported_at")]
        [JsonConverter(typeof(UnixDateTimeConverter))]
        [STJS.JsonPropertyName("last_reported_at")]
        [STJS.JsonConverter(typeof(STJUnixDateTimeConverter))]
        public DateTime? LastReportedAt { get; set; }

        /// <summary>
        /// The last time this reader reported to Stripe backend. Timestamp is measured in
        /// milliseconds since the Unix epoch. Unlike most other Stripe timestamp fields which use
        /// seconds, this field uses milliseconds.
        /// </summary>
        [JsonProperty("last_seen_at")]
        [JsonConverter(typeof(UnixDateTimeConverter))]
        [STJS.JsonPropertyName("last_seen_at")]
        [STJS.JsonConverter(typeof(STJUnixDateTimeConverter))]
        public DateTime? LastSeenAt { get; set; }

        /// <summary>
        /// If the object exists in live mode, the value is <c>true</c>. Otherwise, the value is
        /// <c>false</c>, including for objects in a sandbox.
        /// </summary>
        [JsonProperty("livemode")]
        [STJS.JsonPropertyName("livemode")]
        public bool Livemode { get; set; }

        #region Expandable Location

        /// <summary>
        /// (ID of the Location)
        /// The location identifier of the reader.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public string LocationId
        {
            get => this.InternalLocation?.Id;
            set => this.InternalLocation = SetExpandableFieldId(value, this.InternalLocation);
        }

        /// <summary>
        /// (Expanded)
        /// The location identifier of the reader.
        ///
        /// For more information, see the <a href="https://stripe.com/docs/expand">expand documentation</a>.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public Location Location
        {
            get => this.InternalLocation?.ExpandedObject;
            set => this.InternalLocation = SetExpandableFieldObject(value, this.InternalLocation);
        }

        [JsonProperty("location")]
        [JsonConverter(typeof(ExpandableFieldConverter<Location>))]
        [STJS.JsonPropertyName("location")]
        [STJS.JsonConverter(typeof(STJExpandableFieldConverter<Location>))]
        internal ExpandableField<Location> InternalLocation { get; set; }
        #endregion

        /// <summary>
        /// Set of <a href="https://docs.stripe.com/api/metadata">key-value pairs</a> that you can
        /// attach to an object. This can be useful for storing additional information about the
        /// object in a structured format.
        /// </summary>
        [JsonProperty("metadata")]
        [STJS.JsonPropertyName("metadata")]
        public Dictionary<string, string> Metadata { get; set; }

        /// <summary>
        /// Serial number of the reader.
        /// </summary>
        [JsonProperty("serial_number")]
        [STJS.JsonPropertyName("serial_number")]
        public string SerialNumber { get; set; }

        /// <summary>
        /// A description of software versions on this reader.
        /// </summary>
        [JsonProperty("software")]
        [STJS.JsonPropertyName("software")]
        public ReaderSoftware Software { get; set; }

        /// <summary>
        /// The networking status of the reader. This value is <c>null</c> for mobile readers. We do
        /// not recommend using this field in flows that may block taking payments.
        /// One of: <c>offline</c>, or <c>online</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("status")]
        [STJS.JsonPropertyName("status")]
        public string Status { get; set; }
    }
}
