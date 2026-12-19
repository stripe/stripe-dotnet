// File generated from our OpenAPI spec
namespace Stripe.V2.Extend
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class WorkflowTrigger : StripeEntity<WorkflowTrigger>
    {
        /// <summary>
        /// The Workflow can be launched when Stripe emits a certain event. The trigger payload is a
        /// snapshot of the event's object when the Workflow fired. To use the object's current
        /// state, such as after a wait step, or an object referenced only by ID, add an api step
        /// that retrieves it (for example, <c>stripe.v1.customers.retrieve</c>) and read that
        /// step's output.
        /// </summary>
        [JsonProperty("event_trigger")]
        [STJS.JsonPropertyName("event_trigger")]
        public WorkflowTriggerEventTrigger EventTrigger { get; set; }

        /// <summary>
        /// The Workflow can be launched through a direct call, using either the Dashboard or the
        /// Stripe API.
        /// </summary>
        [JsonProperty("manual")]
        [STJS.JsonPropertyName("manual")]
        public WorkflowTriggerManual Manual { get; set; }

        /// <summary>
        /// Which type of trigger this is.
        /// One of: <c>event_trigger</c>, or <c>manual</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("type")]
        [STJS.JsonPropertyName("type")]
        public string Type { get; set; }
    }
}
