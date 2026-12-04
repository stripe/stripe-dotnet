// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System.Threading.Tasks;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    public class V2CoreAccountIncludingConfigurationMoneyManagerCapabilityStatusUpdatedEventData : StripeEntity<V2CoreAccountIncludingConfigurationMoneyManagerCapabilityStatusUpdatedEventData>
    {
        /// <summary>
        /// Open Enum. The capability which had its status updated.
        /// One of: <c>business_custodial_storage.inbound.ousd</c>,
        /// <c>business_custodial_storage.inbound.usdc</c>,
        /// <c>business_custodial_storage.outbound.ousd</c>,
        /// <c>business_custodial_storage.outbound.usdc</c>,
        /// <c>business_demand_deposit_account_fifth_third_storage.inbound.usd</c>,
        /// <c>business_demand_deposit_account_fifth_third_storage.outbound.usd</c>,
        /// <c>business_storage.inbound.cad</c>, <c>business_storage.inbound.chf</c>,
        /// <c>business_storage.inbound.czk</c>, <c>business_storage.inbound.eur</c>,
        /// <c>business_storage.inbound.gbp</c>, <c>business_storage.inbound.hkd</c>,
        /// <c>business_storage.inbound.huf</c>, <c>business_storage.inbound.jpy</c>,
        /// <c>business_storage.inbound.nok</c>, <c>business_storage.inbound.ousd</c>,
        /// <c>business_storage.inbound.pln</c>, <c>business_storage.inbound.ron</c>,
        /// <c>business_storage.inbound.sek</c>, <c>business_storage.inbound.usd</c>,
        /// <c>business_storage.inbound.usdc</c>, <c>business_storage.inbound.zar</c>,
        /// <c>business_storage.outbound.cad</c>, <c>business_storage.outbound.chf</c>,
        /// <c>business_storage.outbound.czk</c>, <c>business_storage.outbound.eur</c>,
        /// <c>business_storage.outbound.gbp</c>, <c>business_storage.outbound.hkd</c>,
        /// <c>business_storage.outbound.huf</c>, <c>business_storage.outbound.jpy</c>,
        /// <c>business_storage.outbound.nok</c>, <c>business_storage.outbound.ousd</c>,
        /// <c>business_storage.outbound.pln</c>, <c>business_storage.outbound.ron</c>,
        /// <c>business_storage.outbound.sek</c>, <c>business_storage.outbound.usd</c>,
        /// <c>business_storage.outbound.usdc</c>, <c>business_storage.outbound.zar</c>,
        /// <c>consumer_storage.inbound.eur</c>, <c>consumer_storage.inbound.gbp</c>,
        /// <c>consumer_storage.inbound.usd</c>, <c>consumer_storage.inbound.usdc</c>,
        /// <c>consumer_storage.outbound.eur</c>, <c>consumer_storage.outbound.gbp</c>,
        /// <c>consumer_storage.outbound.usd</c>, <c>consumer_storage.outbound.usdc</c>,
        /// <c>inbound_fundings.paper_checks</c>, <c>inbound_transfers.bank_accounts</c>,
        /// <c>outbound_payments.bank_accounts</c>, <c>outbound_payments.cards</c>,
        /// <c>outbound_payments.crypto_wallets</c>, <c>outbound_payments.financial_accounts</c>,
        /// <c>outbound_payments.offramp.bank_accounts.brl</c>,
        /// <c>outbound_payments.offramp.bank_accounts.cop</c>,
        /// <c>outbound_payments.offramp.bank_accounts.eur</c>,
        /// <c>outbound_payments.offramp.bank_accounts.gbp</c>,
        /// <c>outbound_payments.offramp.bank_accounts.mxn</c>,
        /// <c>outbound_payments.offramp.bank_accounts.usd</c>,
        /// <c>outbound_payments.onramp.crypto_wallets.brl</c>,
        /// <c>outbound_payments.onramp.crypto_wallets.cop</c>,
        /// <c>outbound_payments.onramp.crypto_wallets.eur</c>,
        /// <c>outbound_payments.onramp.crypto_wallets.gbp</c>,
        /// <c>outbound_payments.onramp.crypto_wallets.mxn</c>,
        /// <c>outbound_payments.onramp.crypto_wallets.usd</c>,
        /// <c>outbound_payments.paper_checks</c>, <c>outbound_transfers.bank_accounts</c>,
        /// <c>outbound_transfers.crypto_wallets</c>, <c>outbound_transfers.financial_accounts</c>,
        /// <c>outbound_transfers.offramp.bank_accounts.brl</c>,
        /// <c>outbound_transfers.offramp.bank_accounts.cop</c>,
        /// <c>outbound_transfers.offramp.bank_accounts.eur</c>,
        /// <c>outbound_transfers.offramp.bank_accounts.gbp</c>,
        /// <c>outbound_transfers.offramp.bank_accounts.mxn</c>,
        /// <c>outbound_transfers.offramp.bank_accounts.usd</c>,
        /// <c>outbound_transfers.onramp.crypto_wallets.brl</c>,
        /// <c>outbound_transfers.onramp.crypto_wallets.cop</c>,
        /// <c>outbound_transfers.onramp.crypto_wallets.eur</c>,
        /// <c>outbound_transfers.onramp.crypto_wallets.gbp</c>,
        /// <c>outbound_transfers.onramp.crypto_wallets.mxn</c>,
        /// <c>outbound_transfers.onramp.crypto_wallets.usd</c>,
        /// <c>received_credits.bank_accounts</c>, <c>received_credits.crypto_wallets</c>,
        /// <c>received_credits.offramp.bank_accounts.brl</c>,
        /// <c>received_credits.offramp.bank_accounts.cop</c>,
        /// <c>received_credits.offramp.bank_accounts.eur</c>,
        /// <c>received_credits.offramp.bank_accounts.gbp</c>,
        /// <c>received_credits.offramp.bank_accounts.mxn</c>,
        /// <c>received_credits.offramp.bank_accounts.usd</c>,
        /// <c>received_credits.onramp.crypto_wallets.brl</c>,
        /// <c>received_credits.onramp.crypto_wallets.cop</c>,
        /// <c>received_credits.onramp.crypto_wallets.eur</c>,
        /// <c>received_credits.onramp.crypto_wallets.gbp</c>,
        /// <c>received_credits.onramp.crypto_wallets.mxn</c>,
        /// <c>received_credits.onramp.crypto_wallets.usd</c>, or
        /// <c>received_debits.bank_accounts</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("updated_capability")]
        [STJS.JsonPropertyName("updated_capability")]
        public string UpdatedCapability { get; set; }
    }
}
