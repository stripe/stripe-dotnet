// File generated from our OpenAPI spec
namespace Stripe
{
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class PaymentLinkUpdateOptions : BaseOptions, IHasMetadata
    {
        private long? applicationFeeAmount;
        private decimal? applicationFeePercent;
        private List<PaymentLinkCustomFieldOptions> customFields;
        private string inactiveMessage;
        private PaymentLinkNameCollectionOptions nameCollection;
        private string onBehalfOf;
        private List<PaymentLinkOptionalItemOptions> optionalItems;
        private PaymentLinkPaymentMethodOptionsOptions paymentMethodOptions;
        private List<string> paymentMethodTypes;
        private PaymentLinkRestrictionsOptions restrictions;
        private PaymentLinkShippingAddressCollectionOptions shippingAddressCollection;
        private List<PaymentLinkShippingOptionOptions> shippingOptions;
        private PaymentLinkTransferDataOptions transferData;

        /// <summary>
        /// Whether the payment link's <c>url</c> is active. If <c>false</c>, customers visiting the
        /// URL will be shown a page saying that the link has been deactivated.
        /// </summary>
        [JsonProperty("active")]
        [STJS.JsonPropertyName("active")]
        public bool? Active { get; set; }

        /// <summary>
        /// Behavior after the purchase is complete.
        /// </summary>
        [JsonProperty("after_completion")]
        [STJS.JsonPropertyName("after_completion")]
        public PaymentLinkAfterCompletionOptions AfterCompletion { get; set; }

        /// <summary>
        /// Enables user redeemable promotion codes.
        /// </summary>
        [JsonProperty("allow_promotion_codes")]
        [STJS.JsonPropertyName("allow_promotion_codes")]
        public bool? AllowPromotionCodes { get; set; }

        /// <summary>
        /// The amount of the application fee (if any) that will be requested to be applied to the
        /// payment and transferred to the application owner's Stripe account. Can only be applied
        /// when there are no line items with recurring prices.
        /// </summary>
        [JsonProperty("application_fee_amount", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("application_fee_amount")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public long? ApplicationFeeAmount
        {
            get => this.applicationFeeAmount;
            set
            {
                this.applicationFeeAmount = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// A non-negative decimal between 0 and 100, with at most two decimal places. This
        /// represents the percentage of the subscription invoice total that will be transferred to
        /// the application owner's Stripe account. There must be at least 1 line item with a
        /// recurring price to use this field.
        /// </summary>
        [JsonProperty("application_fee_percent", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("application_fee_percent")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public decimal? ApplicationFeePercent
        {
            get => this.applicationFeePercent;
            set
            {
                this.applicationFeePercent = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// Configuration for automatic tax collection.
        /// </summary>
        [JsonProperty("automatic_tax")]
        [STJS.JsonPropertyName("automatic_tax")]
        public PaymentLinkAutomaticTaxOptions AutomaticTax { get; set; }

        /// <summary>
        /// Configuration for collecting the customer's billing address. Defaults to <c>auto</c>.
        /// One of: <c>auto</c>, or <c>required</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("billing_address_collection")]
        [STJS.JsonPropertyName("billing_address_collection")]
        public string BillingAddressCollection { get; set; }

        /// <summary>
        /// Configure fields to gather active consent from customers.
        /// </summary>
        [JsonProperty("consent_collection")]
        [STJS.JsonPropertyName("consent_collection")]
        public PaymentLinkConsentCollectionOptions ConsentCollection { get; set; }

        /// <summary>
        /// Collect additional information from your customer using custom fields. Up to 3 fields
        /// are supported. You can't set this parameter if <c>ui_mode</c> is <c>elements</c>.
        /// </summary>
        [JsonProperty("custom_fields", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("custom_fields")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public List<PaymentLinkCustomFieldOptions> CustomFields
        {
            get => this.customFields;
            set
            {
                this.customFields = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// Display additional text for your customers using custom text. You can't set this
        /// parameter if <c>ui_mode</c> is <c>elements</c>.
        /// </summary>
        [JsonProperty("custom_text")]
        [STJS.JsonPropertyName("custom_text")]
        public PaymentLinkCustomTextOptions CustomText { get; set; }

        /// <summary>
        /// Configures whether <a href="https://docs.stripe.com/api/checkout/sessions">checkout
        /// sessions</a> created by this payment link create a <a
        /// href="https://docs.stripe.com/api/customers">Customer</a>.
        /// One of: <c>always</c>, or <c>if_required</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("customer_creation")]
        [STJS.JsonPropertyName("customer_creation")]
        public string CustomerCreation { get; set; }

        /// <summary>
        /// The custom message to be displayed to a customer when a payment link is no longer
        /// active.
        /// </summary>
        [JsonProperty("inactive_message", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("inactive_message")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public string InactiveMessage
        {
            get => this.inactiveMessage;
            set
            {
                this.inactiveMessage = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// Generate a post-purchase Invoice for one-time payments.
        /// </summary>
        [JsonProperty("invoice_creation")]
        [STJS.JsonPropertyName("invoice_creation")]
        public PaymentLinkInvoiceCreationOptions InvoiceCreation { get; set; }

        /// <summary>
        /// The line items representing what is being sold. Each line item represents an item being
        /// sold. Up to 20 line items are supported.
        /// </summary>
        [JsonProperty("line_items")]
        [STJS.JsonPropertyName("line_items")]
        public List<PaymentLinkLineItemOptions> LineItems { get; set; }

        /// <summary>
        /// Set of <a href="https://docs.stripe.com/api/metadata">key-value pairs</a> that you can
        /// attach to an object. This can be useful for storing additional information about the
        /// object in a structured format. Individual keys can be unset by posting an empty value to
        /// them. All keys can be unset by posting an empty value to <c>metadata</c>. Metadata
        /// associated with this Payment Link will automatically be copied to <a
        /// href="https://docs.stripe.com/api/checkout/sessions">checkout sessions</a> created by
        /// this payment link.
        /// </summary>
        [JsonProperty("metadata")]
        [STJS.JsonPropertyName("metadata")]
        public Dictionary<string, string> Metadata { get; set; }

        /// <summary>
        /// Controls settings applied for collecting the customer's name.
        /// </summary>
        [JsonProperty("name_collection", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("name_collection")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentLinkNameCollectionOptions NameCollection
        {
            get => this.nameCollection;
            set
            {
                this.nameCollection = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// The account on behalf of which to charge.
        /// </summary>
        [JsonProperty("on_behalf_of", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("on_behalf_of")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public string OnBehalfOf
        {
            get => this.onBehalfOf;
            set
            {
                this.onBehalfOf = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// A list of optional items the customer can add to their order at checkout. Use this
        /// parameter to pass one-time or recurring <a
        /// href="https://docs.stripe.com/api/prices">Prices</a>. There is a maximum of 10 optional
        /// items allowed on a payment link, and the existing limits on the number of line items
        /// allowed on a payment link apply to the combined number of line items and optional items.
        /// There is a maximum of 20 combined line items and optional items.
        /// </summary>
        [JsonProperty("optional_items", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("optional_items")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public List<PaymentLinkOptionalItemOptions> OptionalItems
        {
            get => this.optionalItems;
            set
            {
                this.optionalItems = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// A subset of parameters to be passed to PaymentIntent creation for Checkout Sessions in
        /// <c>payment</c> mode.
        /// </summary>
        [JsonProperty("payment_intent_data")]
        [STJS.JsonPropertyName("payment_intent_data")]
        public PaymentLinkPaymentIntentDataOptions PaymentIntentData { get; set; }

        /// <summary>
        /// Specify whether Checkout should collect a payment method. When set to
        /// <c>if_required</c>, Checkout will not collect a payment method when the total due for
        /// the session is 0.This may occur if the Checkout Session includes a free trial or a
        /// discount.
        ///
        /// Can only be set in <c>subscription</c> mode. Defaults to <c>always</c>.
        ///
        /// If you'd like information on how to collect a payment method outside of Checkout, read
        /// the guide on <a href="https://docs.stripe.com/payments/checkout/free-trials">configuring
        /// subscriptions with a free trial</a>.
        /// One of: <c>always</c>, or <c>if_required</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("payment_method_collection")]
        [STJS.JsonPropertyName("payment_method_collection")]
        public string PaymentMethodCollection { get; set; }

        /// <summary>
        /// Payment-method-specific configuration.
        /// </summary>
        [JsonProperty("payment_method_options", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("payment_method_options")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentLinkPaymentMethodOptionsOptions PaymentMethodOptions
        {
            get => this.paymentMethodOptions;
            set
            {
                this.paymentMethodOptions = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// The list of payment method types that customers can use. Pass an empty string to enable
        /// dynamic payment methods that use your <a
        /// href="https://dashboard.stripe.com/settings/payment_methods">payment method
        /// settings</a>.
        /// One of: <c>aeon_pay</c>, <c>affirm</c>, <c>afterpay_clearpay</c>, <c>alipay</c>,
        /// <c>alma</c>, <c>au_becs_debit</c>, <c>au_pay</c>, <c>bacs_debit</c>, <c>bancontact</c>,
        /// <c>billie</c>, <c>bizum</c>, <c>blik</c>, <c>boleto</c>, <c>card</c>, <c>carecredit</c>,
        /// <c>cashapp</c>, <c>dbarai</c>, <c>eps</c>, <c>fpx</c>, <c>getflex</c>, <c>giropay</c>,
        /// <c>gopay</c>, <c>grabpay</c>, <c>ideal</c>, <c>klarna</c>, <c>konbini</c>, <c>link</c>,
        /// <c>mb_way</c>, <c>merpay</c>, <c>mobilepay</c>, <c>multibanco</c>, <c>oxxo</c>,
        /// <c>p24</c>, <c>pay_by_bank</c>, <c>paynow</c>, <c>paypal</c>, <c>paypay</c>,
        /// <c>payto</c>, <c>pix</c>, <c>promptpay</c>, <c>qris</c>, <c>rakuten_pay</c>,
        /// <c>rechnung</c>, <c>satispay</c>, <c>scalapay</c>, <c>sepa_debit</c>, <c>sequra</c>,
        /// <c>sezzle</c>, <c>shopeepay</c>, <c>sofort</c>, <c>sunbit</c>, <c>swish</c>,
        /// <c>tamara</c>, <c>twint</c>, <c>upi</c>, <c>us_bank_account</c>, <c>vipps</c>,
        /// <c>wechat_pay</c>, or <c>zip</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("payment_method_types", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("payment_method_types")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public List<string> PaymentMethodTypes
        {
            get => this.paymentMethodTypes;
            set
            {
                this.paymentMethodTypes = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// Controls phone number collection settings during checkout.
        ///
        /// We recommend that you review your privacy policy and check with your legal contacts.
        /// </summary>
        [JsonProperty("phone_number_collection")]
        [STJS.JsonPropertyName("phone_number_collection")]
        public PaymentLinkPhoneNumberCollectionOptions PhoneNumberCollection { get; set; }

        /// <summary>
        /// Settings that restrict the usage of a payment link.
        /// </summary>
        [JsonProperty("restrictions", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("restrictions")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentLinkRestrictionsOptions Restrictions
        {
            get => this.restrictions;
            set
            {
                this.restrictions = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// Configuration for collecting the customer's shipping address.
        /// </summary>
        [JsonProperty("shipping_address_collection", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("shipping_address_collection")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentLinkShippingAddressCollectionOptions ShippingAddressCollection
        {
            get => this.shippingAddressCollection;
            set
            {
                this.shippingAddressCollection = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// The shipping rate options to apply to <a
        /// href="https://docs.stripe.com/api/checkout/sessions">checkout sessions</a> created by
        /// this payment link.
        /// </summary>
        [JsonProperty("shipping_options", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("shipping_options")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public List<PaymentLinkShippingOptionOptions> ShippingOptions
        {
            get => this.shippingOptions;
            set
            {
                this.shippingOptions = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// Describes the type of transaction being performed in order to customize relevant text on
        /// the page, such as the submit button. Changing this value will also affect the hostname
        /// in the <a
        /// href="https://docs.stripe.com/api/payment_links/payment_links/object#url">url</a>
        /// property (example: <c>donate.stripe.com</c>).
        /// One of: <c>auto</c>, <c>book</c>, <c>donate</c>, <c>pay</c>, or <c>subscribe</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("submit_type")]
        [STJS.JsonPropertyName("submit_type")]
        public string SubmitType { get; set; }

        /// <summary>
        /// When creating a subscription, the specified configuration data will be used. There must
        /// be at least one line item with a recurring price to use <c>subscription_data</c>.
        /// </summary>
        [JsonProperty("subscription_data")]
        [STJS.JsonPropertyName("subscription_data")]
        public PaymentLinkSubscriptionDataOptions SubscriptionData { get; set; }

        /// <summary>
        /// Controls tax ID collection during checkout.
        /// </summary>
        [JsonProperty("tax_id_collection")]
        [STJS.JsonPropertyName("tax_id_collection")]
        public PaymentLinkTaxIdCollectionOptions TaxIdCollection { get; set; }

        /// <summary>
        /// The account (if any) the payments will be attributed to for tax reporting, and where
        /// funds from each payment will be transferred to.
        /// </summary>
        [JsonProperty("transfer_data", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("transfer_data")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentLinkTransferDataOptions TransferData
        {
            get => this.transferData;
            set
            {
                this.transferData = value;
                this.SetTracker.Track();
            }
        }
    }
}
