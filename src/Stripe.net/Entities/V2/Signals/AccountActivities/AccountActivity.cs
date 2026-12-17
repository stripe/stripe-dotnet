// File generated from our OpenAPI spec
namespace Stripe.V2.Signals
{
    using System;
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    /// <summary>
    /// Account Activity resource for the Signals API. Account activities are available through
    /// the API for 180 days after creation.
    /// </summary>
    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class AccountActivity : StripeEntity<AccountActivity>, IHasId, IHasMetadata, IHasObject
    {
        /// <summary>
        /// Unique identifier for the account activity.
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
        /// The account, customer, or inline account data associated with the activity.
        /// </summary>
        [JsonProperty("account_details")]
        [STJS.JsonPropertyName("account_details")]
        public AccountActivityAccountDetails AccountDetails { get; set; }

        /// <summary>
        /// The account evaluation this activity is associated with, when applicable.
        /// </summary>
        [JsonProperty("account_evaluation")]
        [STJS.JsonPropertyName("account_evaluation")]
        public string AccountEvaluation { get; set; }

        /// <summary>
        /// Details for the account restriction. Present only when type is account_restricted. The
        /// activity requires an existing account_details.account or account_details.customer;
        /// inline data is unsupported.
        /// </summary>
        [JsonProperty("account_restricted")]
        [STJS.JsonPropertyName("account_restricted")]
        public AccountActivityAccountRestricted AccountRestricted { get; set; }

        /// <summary>
        /// Details for the account review. Present only when type is account_reviewed. The activity
        /// requires an existing account_details.account or account_details.customer; inline data is
        /// unsupported.
        /// </summary>
        [JsonProperty("account_reviewed")]
        [STJS.JsonPropertyName("account_reviewed")]
        public AccountActivityAccountReviewed AccountReviewed { get; set; }

        /// <summary>
        /// Details for the account suspension. Present only when type is account_suspended. The
        /// activity requires an existing account_details.customer; account_details.account and
        /// inline data are unsupported.
        /// </summary>
        [JsonProperty("account_suspended")]
        [STJS.JsonPropertyName("account_suspended")]
        public AccountActivityAccountSuspended AccountSuspended { get; set; }

        /// <summary>
        /// Details for the merchant's takeover confirmation. Present only when type is
        /// account_takeover_confirmation.
        /// </summary>
        [JsonProperty("account_takeover_confirmation")]
        [STJS.JsonPropertyName("account_takeover_confirmation")]
        public AccountActivityAccountTakeoverConfirmation AccountTakeoverConfirmation { get; set; }

        /// <summary>
        /// Details for the account holder's takeover report. Present only when type is
        /// account_takeover_report.
        /// </summary>
        [JsonProperty("account_takeover_report")]
        [STJS.JsonPropertyName("account_takeover_report")]
        public AccountActivityAccountTakeoverReport AccountTakeoverReport { get; set; }

        /// <summary>
        /// Timestamp at which the account activity was created.
        /// </summary>
        [JsonProperty("created")]
        [STJS.JsonPropertyName("created")]
        public DateTime Created { get; set; } = Stripe.Infrastructure.DateTimeUtils.UnixEpoch;

        /// <summary>
        /// Details for the credential change. Present only when type is credential_change.
        /// </summary>
        [JsonProperty("credential_change")]
        [STJS.JsonPropertyName("credential_change")]
        public AccountActivityCredentialChange CredentialChange { get; set; }

        /// <summary>
        /// Details for the custom marketing action. Present only when type is
        /// custom_marketing_action.
        /// </summary>
        [JsonProperty("custom_marketing_action")]
        [STJS.JsonPropertyName("custom_marketing_action")]
        public AccountActivityCustomMarketingAction CustomMarketingAction { get; set; }

        /// <summary>
        /// Has the value <c>true</c> if the object exists in live mode or the value <c>false</c> if
        /// the object exists in test mode.
        /// </summary>
        [JsonProperty("livemode")]
        [STJS.JsonPropertyName("livemode")]
        public bool Livemode { get; set; }

        /// <summary>
        /// Details for the login attempt. Present only when type is login_attempt.
        /// </summary>
        [JsonProperty("login_attempt")]
        [STJS.JsonPropertyName("login_attempt")]
        public AccountActivityLoginAttempt LoginAttempt { get; set; }

        /// <summary>
        /// Details for the login decision. Present only when type is login_decision.
        /// </summary>
        [JsonProperty("login_decision")]
        [STJS.JsonPropertyName("login_decision")]
        public AccountActivityLoginDecision LoginDecision { get; set; }

        /// <summary>
        /// Additional information about the activity.
        /// </summary>
        [JsonProperty("metadata")]
        [STJS.JsonPropertyName("metadata")]
        public Dictionary<string, string> Metadata { get; set; }

        /// <summary>
        /// Details for the MFA addition. Present only when type is mfa_addition.
        /// </summary>
        [JsonProperty("mfa_addition")]
        [STJS.JsonPropertyName("mfa_addition")]
        public AccountActivityMfaAddition MfaAddition { get; set; }

        /// <summary>
        /// Details for the MFA removal. Present only when type is mfa_removal.
        /// </summary>
        [JsonProperty("mfa_removal")]
        [STJS.JsonPropertyName("mfa_removal")]
        public AccountActivityMfaRemoval MfaRemoval { get; set; }

        /// <summary>
        /// Timestamp at which the activity occurred. Defaults to the created time if not provided.
        /// </summary>
        [JsonProperty("occurred_at")]
        [STJS.JsonPropertyName("occurred_at")]
        public DateTime OccurredAt { get; set; } = Stripe.Infrastructure.DateTimeUtils.UnixEpoch;

        /// <summary>
        /// Details for the registration attempt. Present only when type is registration_attempt.
        /// </summary>
        [JsonProperty("registration_attempt")]
        [STJS.JsonPropertyName("registration_attempt")]
        public AccountActivityRegistrationAttempt RegistrationAttempt { get; set; }

        /// <summary>
        /// Details for the registration decision. Present only when type is registration_decision.
        /// </summary>
        [JsonProperty("registration_decision")]
        [STJS.JsonPropertyName("registration_decision")]
        public AccountActivityRegistrationDecision RegistrationDecision { get; set; }

        /// <summary>
        /// The AccountSignal that prompted this activity, when applicable. This historical
        /// reference may coexist with account_evaluation and remains present after the signal
        /// expires.
        /// </summary>
        [JsonProperty("triggering_signal")]
        [STJS.JsonPropertyName("triggering_signal")]
        public string TriggeringSignal { get; set; }

        /// <summary>
        /// The type of activity.
        /// One of: <c>account_restricted</c>, <c>account_reviewed</c>, <c>account_suspended</c>,
        /// <c>account_takeover_confirmation</c>, <c>account_takeover_mitigation</c>,
        /// <c>account_takeover_report</c>, <c>credential_change</c>,
        /// <c>custom_marketing_action</c>, <c>login_attempt</c>, <c>login_decision</c>,
        /// <c>mfa_addition</c>, <c>mfa_removal</c>, <c>registration_attempt</c>, or
        /// <c>registration_decision</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("type")]
        [STJS.JsonPropertyName("type")]
        public string Type { get; set; }
    }
}
