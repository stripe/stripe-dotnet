// File generated from our OpenAPI spec
namespace Stripe.V2.Core
{
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class AccountMergeError : StripeEntity<AccountMergeError>
    {
        /// <summary>
        /// A machine-readable code identifying the error. Stripe can add new codes over time.
        /// One of: <c>deleted_source</c>, <c>deleted_target</c>, <c>field_conflict</c>,
        /// <c>field_conflict_with_null_target</c>, <c>key_conflict</c>,
        /// <c>metadata_union_exceeds_limit</c>, <c>source_address_country_invalid</c>,
        /// <c>source_address_country_invalid_postal_code</c>,
        /// <c>source_address_country_invalid_state</c>, <c>source_address_field_empty_string</c>,
        /// <c>source_address_state_postal_code_mismatch</c>,
        /// <c>source_customer_exists_as_v2_account</c>, <c>source_customer_is_shared</c>,
        /// <c>source_invalid_email</c>, <c>source_invalid_phone</c>,
        /// <c>source_unsupported_address_postal_code</c>,
        /// <c>target_has_additional_configurations</c>,
        /// <c>target_has_existing_deactivated_source_configuration</c>,
        /// <c>target_has_existing_source_configuration</c>,
        /// <c>target_has_no_eligible_configuration</c>, or <c>target_is_not_cbsp</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("code")]
        [STJS.JsonPropertyName("code")]
        public string Code { get; set; }

        /// <summary>
        /// A list of Account configurations associated with the error. <c>null</c> if the error
        /// doesn't identify any impacted configurations.
        /// One of: <c>borrower</c>, <c>cardholder</c>, <c>card_creator</c>, <c>custom</c>,
        /// <c>customer</c>, <c>developer</c>, <c>merchant</c>, <c>recipient</c>, or
        /// <c>money_manager</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("impacted_configurations")]
        [STJS.JsonPropertyName("impacted_configurations")]
        public List<string> ImpactedConfigurations { get; set; }

        /// <summary>
        /// A reference to the pair of field paths or metadata keys on the source and target
        /// associated with the error. <c>null</c> if the error doesn't identify a pair.
        /// </summary>
        [JsonProperty("impacted_fields")]
        [STJS.JsonPropertyName("impacted_fields")]
        public AccountMergeErrorImpactedFields ImpactedFields { get; set; }

        /// <summary>
        /// Whether or not the user can take an action to resolve the error.
        /// </summary>
        [JsonProperty("resolvable")]
        [STJS.JsonPropertyName("resolvable")]
        public bool Resolvable { get; set; }
    }
}
