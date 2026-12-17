// File generated from our OpenAPI spec
namespace Stripe
{
    using System;
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    /// <summary>
    /// Invoice Rendering Templates are used to configure how invoices are rendered on surfaces
    /// like the PDF. Invoice Rendering Templates can be created from within the Dashboard, and
    /// they can be used over the API when creating invoices.
    /// </summary>
    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class InvoiceRenderingTemplate : StripeEntity<InvoiceRenderingTemplate>, IHasId, IHasMetadata, IHasObject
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
        /// Deprecated: use rendering_settings.line_items.hidden_if_zero. The policy that controls
        /// how individual line items are rendered.
        /// </summary>
        [JsonProperty("line_item_policy")]
        [STJS.JsonPropertyName("line_item_policy")]
        public InvoiceRenderingTemplateLineItemPolicy LineItemPolicy { get; set; }

        /// <summary>
        /// If the object exists in live mode, the value is <c>true</c>. Otherwise, the value is
        /// <c>false</c>, including for objects in a sandbox.
        /// </summary>
        [JsonProperty("livemode")]
        [STJS.JsonPropertyName("livemode")]
        public bool Livemode { get; set; }

        /// <summary>
        /// Set of <a href="https://docs.stripe.com/api/metadata">key-value pairs</a> that you can
        /// attach to an object. This can be useful for storing additional information about the
        /// object in a structured format.
        /// </summary>
        [JsonProperty("metadata")]
        [STJS.JsonPropertyName("metadata")]
        public Dictionary<string, string> Metadata { get; set; }

        /// <summary>
        /// A brief description of the template, hidden from customers.
        /// </summary>
        [JsonProperty("nickname")]
        [STJS.JsonPropertyName("nickname")]
        public string Nickname { get; set; }

        [JsonProperty("rendering_settings")]
        [STJS.JsonPropertyName("rendering_settings")]
        public InvoiceRenderingTemplateRenderingSettings RenderingSettings { get; set; }

        /// <summary>
        /// The status of the template, one of <c>active</c> or <c>archived</c>.
        /// One of: <c>active</c>, or <c>archived</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("status")]
        [STJS.JsonPropertyName("status")]
        public string Status { get; set; }

        /// <summary>
        /// Deprecated: use rendering_settings.line_items.summary_items. The policies that control
        /// how line items are grouped into summary items.
        /// </summary>
        [JsonProperty("summary_item_policies")]
        [STJS.JsonPropertyName("summary_item_policies")]
        public List<InvoiceRenderingTemplateSummaryItemPolicy> SummaryItemPolicies { get; set; }

        /// <summary>
        /// Version of this template; version increases by one when an update on the template
        /// changes any field that controls invoice rendering.
        /// </summary>
        [JsonProperty("version")]
        [STJS.JsonPropertyName("version")]
        public long Version { get; set; }
    }
}
