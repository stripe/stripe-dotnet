// File generated from our OpenAPI spec
namespace Stripe.Terminal
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class DeviceAssetVersionAppReviewOptions : INestedOptions, IHasSetTracking
    {
        private string instructions;

        [JsonIgnore]
        [STJS.JsonIgnore]
        internal SetTracker SetTracker { get; } = new SetTracker();

        /// <summary>
        /// Optional instructions and test credentials for the app reviewer to complete review.
        /// </summary>
        [JsonProperty("instructions", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("instructions")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public string Instructions
        {
            get => this.instructions;
            set
            {
                this.instructions = value;
                this.SetTracker.Track();
            }
        }

        bool IHasSetTracking.IsPropertySet(string propertyName)
        {
            return this.SetTracker.IsSet(propertyName);
        }
    }
}
