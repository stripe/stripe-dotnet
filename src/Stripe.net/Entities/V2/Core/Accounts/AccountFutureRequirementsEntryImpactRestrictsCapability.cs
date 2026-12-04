// File generated from our OpenAPI spec
namespace Stripe.V2.Core
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class AccountFutureRequirementsEntryImpactRestrictsCapability : StripeEntity<AccountFutureRequirementsEntryImpactRestrictsCapability>
    {
        /// <summary>
        /// The name of the Capability which will be restricted.
        /// One of: <c>ach_debit_payments</c>, <c>acss_debit_payments</c>, <c>affirm_payments</c>,
        /// <c>afterpay_clearpay_payments</c>, <c>alma_payments</c>, <c>amazon_pay_payments</c>,
        /// <c>automatic_indirect_tax</c>, <c>au_becs_debit_payments</c>,
        /// <c>bacs_debit_payments</c>, <c>bancontact_payments</c>, <c>bank_accounts.ach</c>,
        /// <c>bank_accounts.fedwire</c>, <c>bank_accounts.fps</c>, <c>bank_accounts.local</c>,
        /// <c>bank_accounts.rtp</c>, <c>bank_accounts.sepa</c>, <c>bank_accounts.sepa_instant</c>,
        /// <c>bank_accounts.swift</c>, <c>bank_accounts.wire</c>, <c>billie_payments</c>,
        /// <c>blik_payments</c>, <c>blik_recurring_payments</c>, <c>boleto_payments</c>,
        /// <c>business_storage.inbound.eur</c>, <c>business_storage.inbound.gbp</c>,
        /// <c>business_storage.inbound.usd</c>, <c>business_storage.outbound.eur</c>,
        /// <c>business_storage.outbound.gbp</c>, <c>business_storage.outbound.usd</c>,
        /// <c>cards</c>, <c>card_payments</c>, <c>cartes_bancaires_payments</c>,
        /// <c>cashapp_payments</c>, <c>crypto_wallets</c>, <c>eps_payments</c>,
        /// <c>financial_addresses.bank_accounts</c>, <c>fpx_payments</c>,
        /// <c>gb_bank_transfer_payments</c>, <c>grabpay_payments</c>, <c>holds_currencies.eur</c>,
        /// <c>holds_currencies.gbp</c>, <c>holds_currencies.usd</c>, <c>ideal_payments</c>,
        /// <c>inbound_transfers.bank_accounts</c>, <c>jcb_payments</c>,
        /// <c>jp_bank_transfer_payments</c>, <c>kakao_pay_payments</c>, <c>klarna_payments</c>,
        /// <c>konbini_payments</c>, <c>kr_card_payments</c>, <c>link_payments</c>,
        /// <c>mb_way_payments</c>, <c>mobilepay_payments</c>, <c>multibanco_payments</c>,
        /// <c>mx_bank_transfer_payments</c>, <c>naver_pay_payments</c>,
        /// <c>nz_bank_account_becs_debit_payments</c>, <c>outbound_payments.bank_accounts</c>,
        /// <c>outbound_payments.cards</c>, <c>outbound_payments.financial_accounts</c>,
        /// <c>outbound_transfers.bank_accounts</c>, <c>outbound_transfers.financial_accounts</c>,
        /// <c>oxxo_payments</c>, <c>p24_payments</c>, <c>payco_payments</c>,
        /// <c>paynow_payments</c>, <c>paypay_payments</c>, <c>pay_by_bank_payments</c>,
        /// <c>pix_payments</c>, <c>promptpay_payments</c>, <c>received_credits.bank_accounts</c>,
        /// <c>received_debits.bank_accounts</c>, <c>revolut_pay_payments</c>,
        /// <c>samsung_pay_payments</c>, <c>satispay_payments</c>,
        /// <c>sepa_bank_transfer_payments</c>, <c>sepa_debit_payments</c>,
        /// <c>stripe_balance.payouts</c>, <c>stripe_balance.stripe_transfers</c>,
        /// <c>swish_payments</c>, <c>twint_payments</c>, <c>us_bank_transfer_payments</c>,
        /// <c>wero_payments</c>, or <c>zip_payments</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("capability")]
        [STJS.JsonPropertyName("capability")]
        public string Capability { get; set; }

        /// <summary>
        /// The configuration which specifies the Capability which will be restricted.
        /// One of: <c>customer</c>, <c>merchant</c>, <c>money_manager</c>, <c>recipient</c>, or
        /// <c>storer</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("configuration")]
        [STJS.JsonPropertyName("configuration")]
        public string Configuration { get; set; }

        /// <summary>
        /// Details about when in the account lifecycle the requirement must be collected by the
        /// avoid the Capability restriction.
        /// </summary>
        [JsonProperty("deadline")]
        [STJS.JsonPropertyName("deadline")]
        public AccountFutureRequirementsEntryImpactRestrictsCapabilityDeadline Deadline { get; set; }
    }
}
