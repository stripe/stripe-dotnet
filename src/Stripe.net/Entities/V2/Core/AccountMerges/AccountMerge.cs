// File generated from our OpenAPI spec
namespace Stripe.V2.Core
{
    using System;
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    /// <summary>
    /// An Account Merge tracks an asynchronous merge of a source resource onto a target
    /// Account. It contains the source and target identifiers, the current merge status, and
    /// any recorded errors and guidance for resolving them. <!-- --> The merge unifies separate
    /// representations of the same person or business into a single Account v2 with multiple
    /// configurations. After the merge, the source’s associated resources are available through
    /// the target Account. The merge preserves balances and transaction history and prepares
    /// eligible credentials for use on the target. The target keeps its ID, and its identity
    /// remains the primary identity of the merged Account. <!-- --> Stripe checks corresponding
    /// fields on the source and target for conflicts before merging. If a corresponding field
    /// is <c>null</c> on the source and set on the target, Stripe fills the source field with
    /// the target value. Stripe combines metadata from both resources. <!-- --> In private
    /// preview, the source can be a <a
    /// href="https://docs.stripe.com/api/customers/object">Customer</a> that doesn’t already
    /// exist as an Account v2. The target can be an Account v2 with a merchant, money manager,
    /// or recipient configuration.
    /// </summary>
    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class AccountMerge : StripeEntity<AccountMerge>, IHasId, IHasObject
    {
        /// <summary>
        /// Unique identifier for the object.
        /// </summary>
        [JsonProperty("id")]
        [STJS.JsonPropertyName("id")]
        public string Id { get; set; }

        /// <summary>
        /// String representing the object's type. Objects of the same type share the same value of
        /// the object field.
        /// </summary>
        [JsonProperty("object")]
        [STJS.JsonPropertyName("object")]
        public string Object { get; set; }

        /// <summary>
        /// The ID of the target <a href="https://docs.stripe.com/api/v2/core/accounts">Account</a>
        /// for the merge.
        /// </summary>
        [JsonProperty("account")]
        [STJS.JsonPropertyName("account")]
        public string Account { get; set; }

        /// <summary>
        /// Time at which the object was created. Represented as an RFC 3339 date and time in UTC
        /// with millisecond precision, for example, <c>2022-09-18T13:22:18.123Z</c>.
        /// </summary>
        [JsonProperty("created")]
        [STJS.JsonPropertyName("created")]
        public DateTime Created { get; set; } = Stripe.Infrastructure.DateTimeUtils.UnixEpoch;

        /// <summary>
        /// Errors recorded for the latest merge submission. Stripe can compute errors during
        /// submission or asynchronously afterward. To recompute the errors for a failed merge,
        /// resubmit it with the same source and target. Retrieving the merge or updating the source
        /// or target doesn't recompute the errors. When listing, <c>errors</c> is <c>null</c>
        /// unless requested with <c>include=errors</c>; when included and no errors are recorded,
        /// it's an empty array.
        /// </summary>
        [JsonProperty("errors")]
        [STJS.JsonPropertyName("errors")]
        public List<AccountMergeError> Errors { get; set; }

        /// <summary>
        /// Has the value <c>true</c> if the object exists in live mode or the value <c>false</c> if
        /// the object exists in test mode.
        /// </summary>
        [JsonProperty("livemode")]
        [STJS.JsonPropertyName("livemode")]
        public bool Livemode { get; set; }

        /// <summary>
        /// Whether the merge uses values from the source to fill otherwise conflicting <c>null</c>
        /// fields on the target Account.
        /// </summary>
        [JsonProperty("populate_null_target_fields_from_source")]
        [STJS.JsonPropertyName("populate_null_target_fields_from_source")]
        public bool PopulateNullTargetFieldsFromSource { get; set; }

        /// <summary>
        /// Time at which the merge was reverted. Represented as an RFC 3339 date and time in UTC
        /// with millisecond precision. <c>null</c> if the merge hasn't been reverted.
        /// </summary>
        [JsonProperty("reverted_at")]
        [STJS.JsonPropertyName("reverted_at")]
        public DateTime? RevertedAt { get; set; } = Stripe.Infrastructure.DateTimeUtils.UnixEpoch;

        /// <summary>
        /// The source resource for the merge.
        /// </summary>
        [JsonProperty("source")]
        [STJS.JsonPropertyName("source")]
        public AccountMergeSource Source { get; set; }

        /// <summary>
        /// The current status of the merge.
        /// One of: <c>failed</c>, <c>pending</c>, <c>reverted</c>, or <c>succeeded</c>.
        /// </summary>
        [JsonProperty("status")]
        [STJS.JsonPropertyName("status")]
        public string Status { get; set; }

        /// <summary>
        /// Details about the current status and any action the user can take. <c>null</c> if the
        /// merge succeeded or was reverted.
        /// </summary>
        [JsonProperty("status_details")]
        [STJS.JsonPropertyName("status_details")]
        public AccountMergeStatusDetails StatusDetails { get; set; }
    }
}
