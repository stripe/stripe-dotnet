// File generated from our OpenAPI spec
namespace Stripe
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    /// <summary>
    /// Subscriptions allow you to charge a customer on a recurring basis.
    ///
    /// Related guide: <a href="https://docs.stripe.com/billing/subscriptions/creating">Creating
    /// subscriptions</a>.
    /// </summary>
    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class Subscription : StripeEntity<Subscription>, IHasId, IHasMetadata, IHasObject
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

        #region Expandable Application

        /// <summary>
        /// (ID of the Application)
        /// ID of the Connect Application that created the subscription.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public string ApplicationId
        {
            get => this.InternalApplication?.Id;
            set => this.InternalApplication = SetExpandableFieldId(value, this.InternalApplication);
        }

        /// <summary>
        /// (Expanded)
        /// ID of the Connect Application that created the subscription.
        ///
        /// For more information, see the <a href="https://stripe.com/docs/expand">expand documentation</a>.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public Application Application
        {
            get => this.InternalApplication?.ExpandedObject;
            set => this.InternalApplication = SetExpandableFieldObject(value, this.InternalApplication);
        }

        [JsonProperty("application")]
        [JsonConverter(typeof(ExpandableFieldConverter<Application>))]
        [STJS.JsonPropertyName("application")]
        [STJS.JsonConverter(typeof(STJExpandableFieldConverter<Application>))]
        internal ExpandableField<Application> InternalApplication { get; set; }
        #endregion

        /// <summary>
        /// A non-negative decimal between 0 and 100, with at most two decimal places. This
        /// represents the percentage of the subscription invoice total that will be transferred to
        /// the application owner's Stripe account.
        /// </summary>
        [JsonProperty("application_fee_percent")]
        [STJS.JsonPropertyName("application_fee_percent")]
        public decimal? ApplicationFeePercent { get; set; }

        [JsonProperty("automatic_tax")]
        [STJS.JsonPropertyName("automatic_tax")]
        public SubscriptionAutomaticTax AutomaticTax { get; set; }

        /// <summary>
        /// The reference point that aligns future <a
        /// href="https://docs.stripe.com/subscriptions/billing-cycle">billing cycle</a> dates. It
        /// sets the day of week for <c>week</c> intervals, the day of month for <c>month</c> and
        /// <c>year</c> intervals, and the month of year for <c>year</c> intervals. The timestamp is
        /// in UTC format.
        /// </summary>
        [JsonProperty("billing_cycle_anchor")]
        [JsonConverter(typeof(UnixDateTimeConverter))]
        [STJS.JsonPropertyName("billing_cycle_anchor")]
        [STJS.JsonConverter(typeof(STJUnixDateTimeConverter))]
        public DateTime BillingCycleAnchor { get; set; } = Stripe.Infrastructure.DateTimeUtils.UnixEpoch;

        /// <summary>
        /// The fixed values used to calculate the <c>billing_cycle_anchor</c>.
        /// </summary>
        [JsonProperty("billing_cycle_anchor_config")]
        [STJS.JsonPropertyName("billing_cycle_anchor_config")]
        public SubscriptionBillingCycleAnchorConfig BillingCycleAnchorConfig { get; set; }

        /// <summary>
        /// The Billing Group which controls the timing of recurring invoice generation for this
        /// subscription.If unset, the subscription will bill according to its own configured
        /// schedule and create its own invoices.If set, this subscription will be billed by the
        /// cadence instead, potentially sharing invoices with the other subscriptions linked to
        /// that Cadence.
        /// </summary>
        [JsonProperty("billing_group")]
        [STJS.JsonPropertyName("billing_group")]
        public string BillingGroup { get; set; }

        /// <summary>
        /// The billing mode of the subscription.
        /// </summary>
        [JsonProperty("billing_mode")]
        [STJS.JsonPropertyName("billing_mode")]
        public SubscriptionBillingMode BillingMode { get; set; }

        /// <summary>
        /// Billing schedules for this subscription.
        /// </summary>
        [JsonProperty("billing_schedules")]
        [STJS.JsonPropertyName("billing_schedules")]
        public List<SubscriptionBillingSchedule> BillingSchedules { get; set; }

        /// <summary>
        /// Define thresholds at which an invoice will be sent, and the subscription advanced to a
        /// new billing period.
        /// </summary>
        [JsonProperty("billing_thresholds")]
        [STJS.JsonPropertyName("billing_thresholds")]
        public SubscriptionBillingThresholds BillingThresholds { get; set; }

        /// <summary>
        /// A date in the future at which the subscription will automatically get canceled.
        /// </summary>
        [JsonProperty("cancel_at")]
        [JsonConverter(typeof(UnixDateTimeConverter))]
        [STJS.JsonPropertyName("cancel_at")]
        [STJS.JsonConverter(typeof(STJUnixDateTimeConverter))]
        public DateTime? CancelAt { get; set; }

        /// <summary>
        /// Whether this subscription will (if <c>status=active</c>) or did (if
        /// <c>status=canceled</c>) cancel at the end of the current billing period.
        /// </summary>
        [JsonProperty("cancel_at_period_end")]
        [STJS.JsonPropertyName("cancel_at_period_end")]
        public bool CancelAtPeriodEnd { get; set; }

        /// <summary>
        /// If the subscription has been canceled, the date of that cancellation. If the
        /// subscription was canceled with <c>cancel_at_period_end</c>, <c>canceled_at</c> will
        /// reflect the time of the most recent update request, not the end of the subscription
        /// period when the subscription is automatically moved to a canceled state.
        /// </summary>
        [JsonProperty("canceled_at")]
        [JsonConverter(typeof(UnixDateTimeConverter))]
        [STJS.JsonPropertyName("canceled_at")]
        [STJS.JsonConverter(typeof(STJUnixDateTimeConverter))]
        public DateTime? CanceledAt { get; set; }

        /// <summary>
        /// Details about why this subscription was cancelled.
        /// </summary>
        [JsonProperty("cancellation_details")]
        [STJS.JsonPropertyName("cancellation_details")]
        public SubscriptionCancellationDetails CancellationDetails { get; set; }

        /// <summary>
        /// Details about collection issues that require attention on this subscription.
        /// </summary>
        [JsonProperty("collection_details")]
        [STJS.JsonPropertyName("collection_details")]
        public SubscriptionCollectionDetails CollectionDetails { get; set; }

        /// <summary>
        /// Either <c>charge_automatically</c>, or <c>send_invoice</c>. When charging automatically,
        /// Stripe will attempt to pay this subscription at the end of the cycle using the default
        /// source attached to the customer. When sending an invoice, Stripe will email your
        /// customer an invoice with payment instructions and mark the subscription as
        /// <c>active</c>.
        /// One of: <c>charge_automatically</c>, or <c>send_invoice</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("collection_method")]
        [STJS.JsonPropertyName("collection_method")]
        public string CollectionMethod { get; set; }

        /// <summary>
        /// Time at which the object was created. Measured in seconds since the Unix epoch.
        /// </summary>
        [JsonProperty("created")]
        [JsonConverter(typeof(UnixDateTimeConverter))]
        [STJS.JsonPropertyName("created")]
        [STJS.JsonConverter(typeof(STJUnixDateTimeConverter))]
        public DateTime Created { get; set; } = Stripe.Infrastructure.DateTimeUtils.UnixEpoch;

        /// <summary>
        /// Three-letter <a href="https://www.iso.org/iso-4217-currency-codes.html">ISO currency
        /// code</a>, in lowercase. Must be a <a href="https://stripe.com/docs/currencies">supported
        /// currency</a>.
        /// </summary>
        [JsonProperty("currency")]
        [STJS.JsonPropertyName("currency")]
        public string Currency { get; set; }

        #region Expandable Customer

        /// <summary>
        /// (ID of the Customer)
        /// ID of the customer who owns the subscription.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public string CustomerId
        {
            get => this.InternalCustomer?.Id;
            set => this.InternalCustomer = SetExpandableFieldId(value, this.InternalCustomer);
        }

        /// <summary>
        /// (Expanded)
        /// ID of the customer who owns the subscription.
        ///
        /// For more information, see the <a href="https://stripe.com/docs/expand">expand documentation</a>.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public Customer Customer
        {
            get => this.InternalCustomer?.ExpandedObject;
            set => this.InternalCustomer = SetExpandableFieldObject(value, this.InternalCustomer);
        }

        [JsonProperty("customer")]
        [JsonConverter(typeof(ExpandableFieldConverter<Customer>))]
        [STJS.JsonPropertyName("customer")]
        [STJS.JsonConverter(typeof(STJExpandableFieldConverter<Customer>))]
        internal ExpandableField<Customer> InternalCustomer { get; set; }
        #endregion

        /// <summary>
        /// ID of the account representing the customer who owns the subscription.
        /// </summary>
        [JsonProperty("customer_account")]
        [STJS.JsonPropertyName("customer_account")]
        public string CustomerAccount { get; set; }

        /// <summary>
        /// Number of days a customer has to pay invoices generated by this subscription. This value
        /// will be <c>null</c> for subscriptions where
        /// <c>collection_method=charge_automatically</c>.
        /// </summary>
        [JsonProperty("days_until_due")]
        [STJS.JsonPropertyName("days_until_due")]
        public long? DaysUntilDue { get; set; }

        #region Expandable DefaultPaymentMethod

        /// <summary>
        /// (ID of the PaymentMethod)
        /// ID of the default payment method for the subscription. It must belong to the customer
        /// associated with the subscription. This takes precedence over <c>default_source</c>. If
        /// neither are set, invoices will use the customer's <a
        /// href="https://docs.stripe.com/api/customers/object#customer_object-invoice_settings-default_payment_method">invoice_settings.default_payment_method</a>
        /// or <a
        /// href="https://docs.stripe.com/api/customers/object#customer_object-default_source">default_source</a>.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public string DefaultPaymentMethodId
        {
            get => this.InternalDefaultPaymentMethod?.Id;
            set => this.InternalDefaultPaymentMethod = SetExpandableFieldId(value, this.InternalDefaultPaymentMethod);
        }

        /// <summary>
        /// (Expanded)
        /// ID of the default payment method for the subscription. It must belong to the customer
        /// associated with the subscription. This takes precedence over <c>default_source</c>. If
        /// neither are set, invoices will use the customer's <a
        /// href="https://docs.stripe.com/api/customers/object#customer_object-invoice_settings-default_payment_method">invoice_settings.default_payment_method</a>
        /// or <a
        /// href="https://docs.stripe.com/api/customers/object#customer_object-default_source">default_source</a>.
        ///
        /// For more information, see the <a href="https://stripe.com/docs/expand">expand documentation</a>.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public PaymentMethod DefaultPaymentMethod
        {
            get => this.InternalDefaultPaymentMethod?.ExpandedObject;
            set => this.InternalDefaultPaymentMethod = SetExpandableFieldObject(value, this.InternalDefaultPaymentMethod);
        }

        [JsonProperty("default_payment_method")]
        [JsonConverter(typeof(ExpandableFieldConverter<PaymentMethod>))]
        [STJS.JsonPropertyName("default_payment_method")]
        [STJS.JsonConverter(typeof(STJExpandableFieldConverter<PaymentMethod>))]
        internal ExpandableField<PaymentMethod> InternalDefaultPaymentMethod { get; set; }
        #endregion

        #region Expandable DefaultSource

        /// <summary>
        /// (ID of the IPaymentSource)
        /// ID of the default payment source for the subscription. It must belong to the customer
        /// associated with the subscription and be in a chargeable state. If
        /// <c>default_payment_method</c> is also set, <c>default_payment_method</c> will take
        /// precedence. If neither are set, invoices will use the customer's <a
        /// href="https://docs.stripe.com/api/customers/object#customer_object-invoice_settings-default_payment_method">invoice_settings.default_payment_method</a>
        /// or <a
        /// href="https://docs.stripe.com/api/customers/object#customer_object-default_source">default_source</a>.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public string DefaultSourceId
        {
            get => this.InternalDefaultSource?.Id;
            set => this.InternalDefaultSource = SetExpandableFieldId(value, this.InternalDefaultSource);
        }

        /// <summary>
        /// (Expanded)
        /// ID of the default payment source for the subscription. It must belong to the customer
        /// associated with the subscription and be in a chargeable state. If
        /// <c>default_payment_method</c> is also set, <c>default_payment_method</c> will take
        /// precedence. If neither are set, invoices will use the customer's <a
        /// href="https://docs.stripe.com/api/customers/object#customer_object-invoice_settings-default_payment_method">invoice_settings.default_payment_method</a>
        /// or <a
        /// href="https://docs.stripe.com/api/customers/object#customer_object-default_source">default_source</a>.
        ///
        /// For more information, see the <a href="https://stripe.com/docs/expand">expand documentation</a>.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public IPaymentSource DefaultSource
        {
            get => this.InternalDefaultSource?.ExpandedObject;
            set => this.InternalDefaultSource = SetExpandableFieldObject(value, this.InternalDefaultSource);
        }

        [JsonProperty("default_source")]
        [JsonConverter(typeof(ExpandableFieldConverter<IPaymentSource>))]
        [STJS.JsonPropertyName("default_source")]
        [STJS.JsonConverter(typeof(STJExpandableFieldConverter<IPaymentSource>))]
        internal ExpandableField<IPaymentSource> InternalDefaultSource { get; set; }
        #endregion

        /// <summary>
        /// The tax rates that will apply to any subscription item that does not have
        /// <c>tax_rates</c> set. Invoices created will have their <c>default_tax_rates</c>
        /// populated from the subscription.
        /// </summary>
        [JsonProperty("default_tax_rates")]
        [STJS.JsonPropertyName("default_tax_rates")]
        public List<TaxRate> DefaultTaxRates { get; set; }

        /// <summary>
        /// The subscription's description, meant to be displayable to the customer. Use this field
        /// to optionally store an explanation of the subscription for rendering in Stripe surfaces
        /// and certain local payment methods UIs.
        /// </summary>
        [JsonProperty("description")]
        [STJS.JsonPropertyName("description")]
        public string Description { get; set; }

        #region Expandable Discounts

        /// <summary>
        /// (IDs of the Discounts)
        /// The discounts applied to the subscription. Subscription item discounts are applied
        /// before subscription discounts. Use <c>expand[]=discounts</c> to expand each discount.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public List<string> DiscountIds
        {
            get => this.InternalDiscounts?.Select((x) => x.Id).ToList();
            set => this.InternalDiscounts = SetExpandableArrayIds<Discount>(value);
        }

        /// <summary>
        /// (Expanded)
        /// The discounts applied to the subscription. Subscription item discounts are applied
        /// before subscription discounts. Use <c>expand[]=discounts</c> to expand each discount.
        ///
        /// For more information, see the <a href="https://stripe.com/docs/expand">expand documentation</a>.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public List<Discount> Discounts
        {
            get => this.InternalDiscounts?.Select((x) => x.ExpandedObject).ToList();
            set => this.InternalDiscounts = SetExpandableArrayObjects(value);
        }

        [JsonProperty("discounts", ItemConverterType = typeof(ExpandableFieldConverter<Discount>))]
        [STJS.JsonPropertyName("discounts")]
        internal List<ExpandableField<Discount>> InternalDiscounts { get; set; }
        #endregion

        /// <summary>
        /// If the subscription has ended, the date the subscription ended.
        /// </summary>
        [JsonProperty("ended_at")]
        [JsonConverter(typeof(UnixDateTimeConverter))]
        [STJS.JsonPropertyName("ended_at")]
        [STJS.JsonConverter(typeof(STJUnixDateTimeConverter))]
        public DateTime? EndedAt { get; set; }

        [JsonProperty("invoice_settings")]
        [STJS.JsonPropertyName("invoice_settings")]
        public SubscriptionInvoiceSettings InvoiceSettings { get; set; }

        /// <summary>
        /// List of subscription items, each with an attached price.
        /// </summary>
        [JsonProperty("items")]
        [STJS.JsonPropertyName("items")]
        public StripeList<SubscriptionItem> Items { get; set; }

        /// <summary>
        /// Details of the most recent price migration that failed for the subscription.
        /// </summary>
        [JsonProperty("last_price_migration_error")]
        [STJS.JsonPropertyName("last_price_migration_error")]
        public SubscriptionLastPriceMigrationError LastPriceMigrationError { get; set; }

        #region Expandable LatestInvoice

        /// <summary>
        /// (ID of the Invoice)
        /// The most recent invoice this subscription has generated over its lifecycle (for example,
        /// when it cycles or is updated).
        ///
        /// If the latest invoice is revised using invoice revisions, then the revised invoice will
        /// be attached as the latest invoice when it is finalized.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public string LatestInvoiceId
        {
            get => this.InternalLatestInvoice?.Id;
            set => this.InternalLatestInvoice = SetExpandableFieldId(value, this.InternalLatestInvoice);
        }

        /// <summary>
        /// (Expanded)
        /// The most recent invoice this subscription has generated over its lifecycle (for example,
        /// when it cycles or is updated).
        ///
        /// If the latest invoice is revised using invoice revisions, then the revised invoice will
        /// be attached as the latest invoice when it is finalized.
        ///
        /// For more information, see the <a href="https://stripe.com/docs/expand">expand documentation</a>.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public Invoice LatestInvoice
        {
            get => this.InternalLatestInvoice?.ExpandedObject;
            set => this.InternalLatestInvoice = SetExpandableFieldObject(value, this.InternalLatestInvoice);
        }

        [JsonProperty("latest_invoice")]
        [JsonConverter(typeof(ExpandableFieldConverter<Invoice>))]
        [STJS.JsonPropertyName("latest_invoice")]
        [STJS.JsonConverter(typeof(STJExpandableFieldConverter<Invoice>))]
        internal ExpandableField<Invoice> InternalLatestInvoice { get; set; }
        #endregion

        /// <summary>
        /// If the object exists in live mode, the value is <c>true</c>. Otherwise, the value is
        /// <c>false</c>, including for objects in a sandbox.
        /// </summary>
        [JsonProperty("livemode")]
        [STJS.JsonPropertyName("livemode")]
        public bool Livemode { get; set; }

        /// <summary>
        /// Settings for Managed Payments for this Subscription and resulting <a
        /// href="https://stripe.com/api/invoices/object">Invoices</a> and <a
        /// href="https://stripe.com/api/payment_intents/object">PaymentIntents</a>.
        /// </summary>
        [JsonProperty("managed_payments")]
        [STJS.JsonPropertyName("managed_payments")]
        public SubscriptionManagedPayments ManagedPayments { get; set; }

        /// <summary>
        /// Set of <a href="https://docs.stripe.com/api/metadata">key-value pairs</a> that you can
        /// attach to an object. This can be useful for storing additional information about the
        /// object in a structured format.
        /// </summary>
        [JsonProperty("metadata")]
        [STJS.JsonPropertyName("metadata")]
        public Dictionary<string, string> Metadata { get; set; }

        /// <summary>
        /// Specifies the approximate timestamp on which any pending invoice items will be billed
        /// according to the schedule provided at <c>pending_invoice_item_interval</c>.
        /// </summary>
        [JsonProperty("next_pending_invoice_item_invoice")]
        [JsonConverter(typeof(UnixDateTimeConverter))]
        [STJS.JsonPropertyName("next_pending_invoice_item_invoice")]
        [STJS.JsonConverter(typeof(STJUnixDateTimeConverter))]
        public DateTime? NextPendingInvoiceItemInvoice { get; set; }

        #region Expandable OnBehalfOf

        /// <summary>
        /// (ID of the Account)
        /// The account (if any) the charge was made on behalf of for charges associated with this
        /// subscription. See the <a
        /// href="https://docs.stripe.com/connect/subscriptions#on-behalf-of">Connect
        /// documentation</a> for details.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public string OnBehalfOfId
        {
            get => this.InternalOnBehalfOf?.Id;
            set => this.InternalOnBehalfOf = SetExpandableFieldId(value, this.InternalOnBehalfOf);
        }

        /// <summary>
        /// (Expanded)
        /// The account (if any) the charge was made on behalf of for charges associated with this
        /// subscription. See the <a
        /// href="https://docs.stripe.com/connect/subscriptions#on-behalf-of">Connect
        /// documentation</a> for details.
        ///
        /// For more information, see the <a href="https://stripe.com/docs/expand">expand documentation</a>.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public Account OnBehalfOf
        {
            get => this.InternalOnBehalfOf?.ExpandedObject;
            set => this.InternalOnBehalfOf = SetExpandableFieldObject(value, this.InternalOnBehalfOf);
        }

        [JsonProperty("on_behalf_of")]
        [JsonConverter(typeof(ExpandableFieldConverter<Account>))]
        [STJS.JsonPropertyName("on_behalf_of")]
        [STJS.JsonConverter(typeof(STJExpandableFieldConverter<Account>))]
        internal ExpandableField<Account> InternalOnBehalfOf { get; set; }
        #endregion

        /// <summary>
        /// If specified, payment collection for this subscription will be paused. Note that the
        /// subscription status will be unchanged and will not be updated to <c>paused</c>. Learn
        /// more about <a href="https://docs.stripe.com/billing/subscriptions/pause-payment">pausing
        /// collection</a>.
        /// </summary>
        [JsonProperty("pause_collection")]
        [STJS.JsonPropertyName("pause_collection")]
        public SubscriptionPauseCollection PauseCollection { get; set; }

        /// <summary>
        /// Payment settings passed on to invoices created by the subscription.
        /// </summary>
        [JsonProperty("payment_settings")]
        [STJS.JsonPropertyName("payment_settings")]
        public SubscriptionPaymentSettings PaymentSettings { get; set; }

        /// <summary>
        /// Specifies an interval for how often to bill for any pending invoice items. It is
        /// analogous to calling <a href="https://stripe.com/api/invoices/create">Create an
        /// invoice</a> for the given subscription at the specified interval.
        /// </summary>
        [JsonProperty("pending_invoice_item_interval")]
        [STJS.JsonPropertyName("pending_invoice_item_interval")]
        public SubscriptionPendingInvoiceItemInterval PendingInvoiceItemInterval { get; set; }

        #region Expandable PendingSetupIntent

        /// <summary>
        /// (ID of the SetupIntent)
        /// You can use this <a href="https://docs.stripe.com/api/setup_intents">SetupIntent</a> to
        /// collect user authentication when creating a subscription without immediate payment or
        /// updating a subscription's payment method, allowing you to optimize for off-session
        /// payments. Learn more in the <a
        /// href="https://docs.stripe.com/billing/migration/strong-customer-authentication#scenario-2">SCA
        /// Migration Guide</a>.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public string PendingSetupIntentId
        {
            get => this.InternalPendingSetupIntent?.Id;
            set => this.InternalPendingSetupIntent = SetExpandableFieldId(value, this.InternalPendingSetupIntent);
        }

        /// <summary>
        /// (Expanded)
        /// You can use this <a href="https://docs.stripe.com/api/setup_intents">SetupIntent</a> to
        /// collect user authentication when creating a subscription without immediate payment or
        /// updating a subscription's payment method, allowing you to optimize for off-session
        /// payments. Learn more in the <a
        /// href="https://docs.stripe.com/billing/migration/strong-customer-authentication#scenario-2">SCA
        /// Migration Guide</a>.
        ///
        /// For more information, see the <a href="https://stripe.com/docs/expand">expand documentation</a>.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public SetupIntent PendingSetupIntent
        {
            get => this.InternalPendingSetupIntent?.ExpandedObject;
            set => this.InternalPendingSetupIntent = SetExpandableFieldObject(value, this.InternalPendingSetupIntent);
        }

        [JsonProperty("pending_setup_intent")]
        [JsonConverter(typeof(ExpandableFieldConverter<SetupIntent>))]
        [STJS.JsonPropertyName("pending_setup_intent")]
        [STJS.JsonConverter(typeof(STJExpandableFieldConverter<SetupIntent>))]
        internal ExpandableField<SetupIntent> InternalPendingSetupIntent { get; set; }
        #endregion

        /// <summary>
        /// If specified, <a
        /// href="https://docs.stripe.com/billing/subscriptions/pending-updates">pending updates</a>
        /// that will be applied to the subscription once the <c>latest_invoice</c> has been paid.
        /// </summary>
        [JsonProperty("pending_update")]
        [STJS.JsonPropertyName("pending_update")]
        public SubscriptionPendingUpdate PendingUpdate { get; set; }

        /// <summary>
        /// Time period and invoice for a Subscription billed in advance.
        /// </summary>
        [JsonProperty("prebilling")]
        [STJS.JsonPropertyName("prebilling")]
        public SubscriptionPrebilling Prebilling { get; set; }

        [JsonProperty("presentment_details")]
        [STJS.JsonPropertyName("presentment_details")]
        public SubscriptionPresentmentDetails PresentmentDetails { get; set; }

        #region Expandable Schedule

        /// <summary>
        /// (ID of the SubscriptionSchedule)
        /// The schedule attached to the subscription.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public string ScheduleId
        {
            get => this.InternalSchedule?.Id;
            set => this.InternalSchedule = SetExpandableFieldId(value, this.InternalSchedule);
        }

        /// <summary>
        /// (Expanded)
        /// The schedule attached to the subscription.
        ///
        /// For more information, see the <a href="https://stripe.com/docs/expand">expand documentation</a>.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public SubscriptionSchedule Schedule
        {
            get => this.InternalSchedule?.ExpandedObject;
            set => this.InternalSchedule = SetExpandableFieldObject(value, this.InternalSchedule);
        }

        [JsonProperty("schedule")]
        [JsonConverter(typeof(ExpandableFieldConverter<SubscriptionSchedule>))]
        [STJS.JsonPropertyName("schedule")]
        [STJS.JsonConverter(typeof(STJExpandableFieldConverter<SubscriptionSchedule>))]
        internal ExpandableField<SubscriptionSchedule> InternalSchedule { get; set; }
        #endregion

        /// <summary>
        /// Date when the subscription was first created. The date might differ from the
        /// <c>created</c> date due to backdating.
        /// </summary>
        [JsonProperty("start_date")]
        [JsonConverter(typeof(UnixDateTimeConverter))]
        [STJS.JsonPropertyName("start_date")]
        [STJS.JsonConverter(typeof(STJUnixDateTimeConverter))]
        public DateTime StartDate { get; set; } = Stripe.Infrastructure.DateTimeUtils.UnixEpoch;

        /// <summary>
        /// Possible values are <c>incomplete</c>, <c>incomplete_expired</c>, <c>trialing</c>,
        /// <c>active</c>, <c>past_due</c>, <c>canceled</c>, <c>unpaid</c>, or <c>paused</c>.
        ///
        /// For <c>collection_method=charge_automatically</c> a subscription moves into
        /// <c>incomplete</c> if the initial payment attempt fails. A subscription in this status
        /// can only have metadata and default_source updated. Once the first invoice is paid, the
        /// subscription moves into an <c>active</c> status. If the first invoice is not paid within
        /// 23 hours, the subscription transitions to <c>incomplete_expired</c>. This is a terminal
        /// status, the open invoice will be voided and no further invoices will be generated.
        ///
        /// A subscription that is currently in a trial period is <c>trialing</c> and moves to
        /// <c>active</c> when the trial period is over.
        ///
        /// A subscription can enter a <c>paused</c> status in several ways, including <a
        /// href="https://docs.stripe.com/billing/subscriptions/trials/free-trials#create-free-trials-without-payment">when
        /// a trial ends without a payment method</a> or when you pause it using the <a
        /// href="https://docs.stripe.com/api/subscriptions/pause">pause endpoint</a>. A
        /// <c>paused</c> subscription doesn't advance to a new billing period or generate invoices
        /// until it resumes. The <c>paused</c> status is different from <a
        /// href="https://docs.stripe.com/billing/subscriptions/pause-payment">pausing
        /// collection</a>, which still generates invoices and leaves the subscription's status
        /// unchanged.
        ///
        /// If subscription <c>collection_method=charge_automatically</c>, it becomes
        /// <c>past_due</c> when payment is required but cannot be paid (due to failed payment or
        /// awaiting additional user actions). Once Stripe has exhausted all payment retry attempts,
        /// the subscription will become <c>canceled</c> or <c>unpaid</c> (depending on your
        /// subscriptions settings).
        ///
        /// If subscription <c>collection_method=send_invoice</c> it becomes <c>past_due</c> when
        /// its invoice is not paid by the due date, and <c>canceled</c> or <c>unpaid</c> if it is
        /// still not paid by an additional deadline after that. Note that when a subscription has a
        /// status of <c>unpaid</c>, no subsequent invoices will be attempted (invoices will be
        /// created, but then immediately automatically closed). After receiving updated payment
        /// information from a customer, you may choose to reopen and pay their closed invoices.
        /// One of: <c>active</c>, <c>canceled</c>, <c>incomplete</c>, <c>incomplete_expired</c>,
        /// <c>past_due</c>, <c>paused</c>, <c>trialing</c>, or <c>unpaid</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("status")]
        [STJS.JsonPropertyName("status")]
        public string Status { get; set; }

        /// <summary>
        /// Describes changes to the subscription's status.
        /// </summary>
        [JsonProperty("status_details")]
        [STJS.JsonPropertyName("status_details")]
        public SubscriptionStatusDetails StatusDetails { get; set; }

        #region Expandable TestClock

        /// <summary>
        /// (ID of the TestHelpers.TestClock)
        /// ID of the test clock this subscription belongs to.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public string TestClockId
        {
            get => this.InternalTestClock?.Id;
            set => this.InternalTestClock = SetExpandableFieldId(value, this.InternalTestClock);
        }

        /// <summary>
        /// (Expanded)
        /// ID of the test clock this subscription belongs to.
        ///
        /// For more information, see the <a href="https://stripe.com/docs/expand">expand documentation</a>.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public TestHelpers.TestClock TestClock
        {
            get => this.InternalTestClock?.ExpandedObject;
            set => this.InternalTestClock = SetExpandableFieldObject(value, this.InternalTestClock);
        }

        [JsonProperty("test_clock")]
        [JsonConverter(typeof(ExpandableFieldConverter<TestHelpers.TestClock>))]
        [STJS.JsonPropertyName("test_clock")]
        [STJS.JsonConverter(typeof(STJExpandableFieldConverter<TestHelpers.TestClock>))]
        internal ExpandableField<TestHelpers.TestClock> InternalTestClock { get; set; }
        #endregion

        /// <summary>
        /// The account (if any) the subscription's payments will be attributed to for tax
        /// reporting, and where funds from each payment will be transferred to for each of the
        /// subscription's invoices.
        /// </summary>
        [JsonProperty("transfer_data")]
        [STJS.JsonPropertyName("transfer_data")]
        public SubscriptionTransferData TransferData { get; set; }

        /// <summary>
        /// If the subscription has a trial, the end of that trial.
        /// </summary>
        [JsonProperty("trial_end")]
        [JsonConverter(typeof(UnixDateTimeConverter))]
        [STJS.JsonPropertyName("trial_end")]
        [STJS.JsonConverter(typeof(STJUnixDateTimeConverter))]
        public DateTime? TrialEnd { get; set; }

        /// <summary>
        /// Settings related to subscription trials.
        /// </summary>
        [JsonProperty("trial_settings")]
        [STJS.JsonPropertyName("trial_settings")]
        public SubscriptionTrialSettings TrialSettings { get; set; }

        /// <summary>
        /// If the subscription has a trial, the beginning of that trial.
        /// </summary>
        [JsonProperty("trial_start")]
        [JsonConverter(typeof(UnixDateTimeConverter))]
        [STJS.JsonPropertyName("trial_start")]
        [STJS.JsonConverter(typeof(STJUnixDateTimeConverter))]
        public DateTime? TrialStart { get; set; }
    }
}
