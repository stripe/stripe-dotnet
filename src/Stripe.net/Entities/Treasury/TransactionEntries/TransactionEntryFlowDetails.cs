// File generated from our OpenAPI spec
namespace Stripe.Treasury
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class TransactionEntryFlowDetails : StripeEntity<TransactionEntryFlowDetails>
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
        /// Legacy DebitReversals are part of the v1 version of Treasury for platforms and do not
        /// support many of the features introduced in <a
        /// href="https://docs.stripe.com/treasury/connect">Treasury for platforms v2</a>.
        ///
        /// You can reverse some <a
        /// href="https://docs.stripe.com/api#received_debits">ReceivedDebits</a> depending on their
        /// network and source flow. Reversing a ReceivedDebit leads to the creation of a new object
        /// known as a DebitReversal.
        /// </summary>
        [JsonProperty("debit_reversal")]
        [STJS.JsonPropertyName("debit_reversal")]
        public DebitReversal DebitReversal { get; set; }

        /// <summary>
        /// Legacy InboundTransfers are part of the v1 version of Treasury for platforms and do not
        /// support many of the features introduced in <a
        /// href="https://docs.stripe.com/treasury/connect">Treasury for platforms v2</a>. Use <a
        /// href="https://docs.stripe.com/api/v2/money-management/inbound-transfers">Inbound
        /// Transfers</a> instead of building a new v1 integration.
        ///
        /// Use <a
        /// href="https://docs.stripe.com/docs/treasury/moving-money/financial-accounts/into/inbound-transfers">InboundTransfers</a>
        /// to add funds to your <a
        /// href="https://docs.stripe.com/api#financial_accounts">FinancialAccount</a> via a
        /// PaymentMethod that is owned by you. The funds will be transferred via an ACH debit.
        ///
        /// Related guide: <a
        /// href="https://docs.stripe.com/docs/treasury/moving-money/financial-accounts/into/inbound-transfers">Moving
        /// money with Treasury using InboundTransfer objects</a>.
        /// </summary>
        [JsonProperty("inbound_transfer")]
        [STJS.JsonPropertyName("inbound_transfer")]
        public InboundTransfer InboundTransfer { get; set; }

        /// <summary>
        /// When an <a href="https://docs.stripe.com/issuing">issued card</a> is used to make a
        /// purchase, an Issuing <c>Authorization</c> object is created. <a
        /// href="https://docs.stripe.com/issuing/purchases/authorizations">Authorizations</a> must
        /// be approved for the purchase to be completed successfully.
        ///
        /// Related guide: <a href="https://docs.stripe.com/issuing/purchases/authorizations">Issued
        /// card authorizations</a>.
        /// </summary>
        [JsonProperty("issuing_authorization")]
        [STJS.JsonPropertyName("issuing_authorization")]
        public Issuing.Authorization IssuingAuthorization { get; set; }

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
        /// Legacy ReceivedCredits are part of the v1 version of Treasury for platforms and do not
        /// support many of the features introduced in <a
        /// href="https://docs.stripe.com/treasury/connect">Treasury for platforms v2</a>. Use <a
        /// href="https://docs.stripe.com/api/v2/money-management/received-credits?api-version=preview">Received
        /// Credits</a> instead of building a new v1 integration.
        ///
        /// ReceivedCredits represent funds sent to a <a
        /// href="https://docs.stripe.com/api#financial_accounts">FinancialAccount</a> (for example,
        /// via ACH or wire). These money movements are not initiated from the FinancialAccount.
        /// </summary>
        [JsonProperty("received_credit")]
        [STJS.JsonPropertyName("received_credit")]
        public ReceivedCredit ReceivedCredit { get; set; }

        /// <summary>
        /// Legacy ReceivedDebits are part of the v1 version of Treasury for platforms and do not
        /// support many of the features introduced in <a
        /// href="https://docs.stripe.com/treasury/connect">Treasury for platforms v2</a>. Use <a
        /// href="https://docs.stripe.com/api/v2/money-management/received-debits?api-version=preview">Received
        /// Debits</a> instead of building a new v1 integration.
        ///
        /// ReceivedDebits represent funds pulled from a <a
        /// href="https://docs.stripe.com/api#financial_accounts">FinancialAccount</a>. These are
        /// not initiated from the FinancialAccount.
        /// </summary>
        [JsonProperty("received_debit")]
        [STJS.JsonPropertyName("received_debit")]
        public ReceivedDebit ReceivedDebit { get; set; }

        /// <summary>
        /// Type of the flow that created the Transaction. Set to the same value as
        /// <c>flow_type</c>.
        /// One of: <c>credit_reversal</c>, <c>debit_reversal</c>, <c>inbound_transfer</c>,
        /// <c>issuing_authorization</c>, <c>other</c>, <c>outbound_payment</c>,
        /// <c>outbound_transfer</c>, <c>received_credit</c>, or <c>received_debit</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("type")]
        [STJS.JsonPropertyName("type")]
        public string Type { get; set; }
    }
}
