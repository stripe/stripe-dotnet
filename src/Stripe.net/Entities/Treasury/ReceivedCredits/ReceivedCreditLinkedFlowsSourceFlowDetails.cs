// File generated from our OpenAPI spec
namespace Stripe.Treasury
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class ReceivedCreditLinkedFlowsSourceFlowDetails : StripeEntity<ReceivedCreditLinkedFlowsSourceFlowDetails>
    {
        /// <summary>
        /// Legacy CreditReversals are part of the v1 version of Treasury for platforms and do not
        /// support many of the features introduced in <a
        /// href="https://docs.stripe.com/treasury/connect">Treasury for platforms v2</a>. Use <a
        /// href="https://docs.stripe.com/api/v2/money-management/received-credits?api-version=preview">Received
        /// Credits</a> instead of building a new v1 integration.
        ///
        /// You can reverse some <a
        /// href="https://docs.stripe.com/api#received_credits">ReceivedCredits</a> depending on
        /// their network and source flow. Reversing a ReceivedCredit leads to the creation of a new
        /// object known as a CreditReversal.
        /// </summary>
        [JsonProperty("credit_reversal")]
        [STJS.JsonPropertyName("credit_reversal")]
        public CreditReversal CreditReversal { get; set; }

        /// <summary>
        /// Legacy OutboundPayments are part of the v1 version of Treasury for platforms and do not
        /// support many of the features introduced in <a
        /// href="https://docs.stripe.com/treasury/connect">Treasury for platforms v2</a>. Use <a
        /// href="https://docs.stripe.com/api/v2/money-management/outbound-payments">Outbound
        /// Payments</a> instead of building a new v1 integration.
        ///
        /// Use <a
        /// href="https://docs.stripe.com/docs/treasury/moving-money/financial-accounts/out-of/outbound-payments">OutboundPayments</a>
        /// to send funds to another party's external bank account or <a
        /// href="https://docs.stripe.com/api#financial_accounts">FinancialAccount</a>. To send
        /// money to an account belonging to the same user, use an <a
        /// href="https://docs.stripe.com/api#outbound_transfers">OutboundTransfer</a>.
        ///
        /// Simulate OutboundPayment state changes with the
        /// <c>/v1/test_helpers/treasury/outbound_payments</c> endpoints. These methods can only be
        /// called on objects in a sandbox.
        ///
        /// Related guide: <a
        /// href="https://docs.stripe.com/docs/treasury/moving-money/financial-accounts/out-of/outbound-payments">Moving
        /// money with Treasury using OutboundPayment objects</a>.
        /// </summary>
        [JsonProperty("outbound_payment")]
        [STJS.JsonPropertyName("outbound_payment")]
        public OutboundPayment OutboundPayment { get; set; }

        /// <summary>
        /// Legacy OutboundTransfers are part of the v1 version of Treasury for platforms and do not
        /// support many of the features introduced in <a
        /// href="https://docs.stripe.com/treasury/connect">Treasury for platforms v2</a>. Use <a
        /// href="https://docs.stripe.com/api/v2/money-management/outbound-transfers?api-version=preview">Outbound
        /// Transfers</a> instead of building a new v1 integration.
        ///
        /// Use <a
        /// href="https://docs.stripe.com/docs/treasury/moving-money/financial-accounts/out-of/outbound-transfers">OutboundTransfers</a>
        /// to transfer funds from a <a
        /// href="https://docs.stripe.com/api#financial_accounts">FinancialAccount</a> to a
        /// PaymentMethod belonging to the same entity. To send funds to a different party, use <a
        /// href="https://docs.stripe.com/api#outbound_payments">OutboundPayments</a> instead. You
        /// can send funds over ACH rails or through a domestic wire transfer to a user's own
        /// external bank account.
        ///
        /// Simulate OutboundTransfer state changes with the
        /// <c>/v1/test_helpers/treasury/outbound_transfers</c> endpoints. These methods can only be
        /// called on objects in a sandbox.
        ///
        /// Related guide: <a
        /// href="https://docs.stripe.com/docs/treasury/moving-money/financial-accounts/out-of/outbound-transfers">Moving
        /// money with Treasury using OutboundTransfer objects</a>.
        /// </summary>
        [JsonProperty("outbound_transfer")]
        [STJS.JsonPropertyName("outbound_transfer")]
        public OutboundTransfer OutboundTransfer { get; set; }

        /// <summary>
        /// A <c>Payout</c> object is created when you receive funds from Stripe, or when you
        /// initiate a payout to either a bank account or debit card of a <a
        /// href="https://stripe.com/docs/connect/bank-debit-card-payouts">connected Stripe
        /// account</a>. You can retrieve individual payouts, and list all payouts. Payouts are made
        /// on <a href="https://stripe.com/docs/connect/manage-payout-schedule">varying
        /// schedules</a>, depending on your country and industry.
        ///
        /// Related guide: <a href="https://docs.stripe.com/payouts">Receiving payouts</a>.
        /// </summary>
        [JsonProperty("payout")]
        [STJS.JsonPropertyName("payout")]
        public Payout Payout { get; set; }

        /// <summary>
        /// The type of the source flow that originated the ReceivedCredit.
        /// One of: <c>credit_reversal</c>, <c>other</c>, <c>outbound_payment</c>,
        /// <c>outbound_transfer</c>, or <c>payout</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("type")]
        [STJS.JsonPropertyName("type")]
        public string Type { get; set; }
    }
}
