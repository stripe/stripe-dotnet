namespace Stripe
{
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.Reflection;

    public static class StripeTypeRegistry
    {
        /// <summary>
        /// Dictionary mapping the values contained in the `object` key of JSON payloads returned
        /// by Stripe's API to concrete types of model classes.
        /// </summary>
        public static readonly IReadOnlyDictionary<string, Type> ObjectsToTypes = new ReadOnlyDictionary<string, Type>(
            new Dictionary<string, Type>
            {
                // ObjectsToTypes: The beginning of the section generated from our OpenAPI spec
                { "account", typeof(Account) },
                { "account_link", typeof(AccountLink) },
                { "account_notice", typeof(AccountNotice) },
                { "account_session", typeof(AccountSession) },
                { "account_signals", typeof(AccountSignals) },
                { "apple_pay_domain", typeof(ApplePayDomain) },
                { "application", typeof(Application) },
                { "application_fee", typeof(ApplicationFee) },
                { "apps.install", typeof(Apps.Install) },
                { "apps.secret", typeof(Apps.Secret) },
                { "balance", typeof(Balance) },
                { "balance_settings", typeof(BalanceSettings) },
                { "balance_transaction", typeof(BalanceTransaction) },
                { "balance_transfer", typeof(BalanceTransfer) },
                { "bank_account", typeof(BankAccount) },
                { "billing.alert", typeof(Billing.Alert) },
                { "billing.alert_notification", typeof(Billing.AlertNotification) },
                { "billing.alert_recovered", typeof(Billing.AlertRecovered) },
                { "billing.alert_triggered", typeof(Billing.AlertTriggered) },
                { "billing.analytics.meter_usage", typeof(Billing.Analytics.MeterUsage) },
                { "billing.analytics.meter_usage_row", typeof(Billing.Analytics.MeterUsageRow) },
                { "billing.credit_balance_summary", typeof(Billing.CreditBalanceSummary) },
                {
                    "billing.credit_balance_transaction", typeof(
                    Billing.CreditBalanceTransaction)
                },
                { "billing.credit_grant", typeof(Billing.CreditGrant) },
                { "billing.feedback_option", typeof(Billing.FeedbackOption) },
                { "billing.meter", typeof(Billing.Meter) },
                { "billing.meter_event", typeof(Billing.MeterEvent) },
                { "billing.meter_event_adjustment", typeof(Billing.MeterEventAdjustment) },
                { "billing.meter_event_summary", typeof(Billing.MeterEventSummary) },
                { "billing_portal.configuration", typeof(BillingPortal.Configuration) },
                { "billing_portal.session", typeof(BillingPortal.Session) },
                { "capability", typeof(Capability) },
                { "capital.financing_offer", typeof(Capital.FinancingOffer) },
                { "capital.financing_summary", typeof(Capital.FinancingSummary) },
                { "capital.financing_transaction", typeof(Capital.FinancingTransaction) },
                { "card", typeof(Card) },
                { "cash_balance", typeof(CashBalance) },
                { "charge", typeof(Charge) },
                { "checkout.session", typeof(Checkout.Session) },
                { "climate.order", typeof(Climate.Order) },
                { "climate.product", typeof(Climate.Product) },
                { "climate.supplier", typeof(Climate.Supplier) },
                { "confirmation_token", typeof(ConfirmationToken) },
                { "connect_collection_transfer", typeof(ConnectCollectionTransfer) },
                { "country_spec", typeof(CountrySpec) },
                { "coupon", typeof(Coupon) },
                { "credit_note", typeof(CreditNote) },
                { "credit_note_line_item", typeof(CreditNoteLineItem) },
                { "crypto.consumer_wallet", typeof(Crypto.CustomerConsumerWallet) },
                { "crypto.customer", typeof(Crypto.Customer) },
                { "crypto.deposit_address", typeof(Crypto.DepositAddress) },
                { "crypto.onramp_session", typeof(Crypto.OnrampSession) },
                { "crypto.onramp_transaction_limits", typeof(Crypto.OnrampTransactionLimits) },
                { "crypto.payment_token", typeof(Crypto.CustomerPaymentToken) },
                { "customer", typeof(Customer) },
                { "customer_balance_transaction", typeof(CustomerBalanceTransaction) },
                { "customer_cash_balance_transaction", typeof(CustomerCashBalanceTransaction) },
                { "customer_session", typeof(CustomerSession) },
                { "customer_tax_exemption", typeof(CustomerTaxExemption) },
                { "delegated_checkout.order", typeof(DelegatedCheckout.Order) },
                { "delegated_checkout.order_event", typeof(DelegatedCheckout.OrderEvent) },
                {
                    "delegated_checkout.requested_session", typeof(
                    DelegatedCheckout.RequestedSession)
                },
                { "discount", typeof(Discount) },
                { "dispute", typeof(Dispute) },
                { "entitlements.active_entitlement", typeof(Entitlements.ActiveEntitlement) },
                {
                    "entitlements.active_entitlement_summary", typeof(
                    Entitlements.ActiveEntitlementSummary)
                },
                { "entitlements.feature", typeof(Entitlements.Feature) },
                { "ephemeral_key", typeof(EphemeralKey) },
                { "event", typeof(Event) },
                { "fee_refund", typeof(ApplicationFeeRefund) },
                { "file", typeof(File) },
                { "file_link", typeof(FileLink) },
                { "financial_connections.account", typeof(FinancialConnections.Account) },
                {
                    "financial_connections.account_inferred_balance", typeof(
                    FinancialConnections.AccountInferredBalance)
                },
                {
                    "financial_connections.account_owner", typeof(
                    FinancialConnections.AccountOwner)
                },
                {
                    "financial_connections.account_ownership", typeof(
                    FinancialConnections.AccountOwnership)
                },
                {
                    "financial_connections.authorization", typeof(
                    FinancialConnections.Authorization)
                },
                { "financial_connections.consent", typeof(FinancialConnections.Consent) },
                {
                    "financial_connections.institution", typeof(
                    FinancialConnections.Institution)
                },
                { "financial_connections.session", typeof(FinancialConnections.Session) },
                {
                    "financial_connections.transaction", typeof(
                    FinancialConnections.Transaction)
                },
                { "forwarding.request", typeof(Forwarding.Request) },
                { "funding_instructions", typeof(FundingInstructions) },
                { "fx_quote", typeof(FxQuote) },
                { "gift_card", typeof(GiftCard) },
                { "gift_card_operation", typeof(GiftCardOperation) },
                { "identity.blocklist_entry", typeof(Identity.BlocklistEntry) },
                { "identity.verification_report", typeof(Identity.VerificationReport) },
                { "identity.verification_session", typeof(Identity.VerificationSession) },
                { "invoice", typeof(Invoice) },
                { "invoice_payment", typeof(InvoicePayment) },
                { "invoice_rendering_template", typeof(InvoiceRenderingTemplate) },
                { "invoiceitem", typeof(InvoiceItem) },
                { "issuing.authorization", typeof(Issuing.Authorization) },
                { "issuing.card", typeof(Issuing.Card) },
                { "issuing.cardholder", typeof(Issuing.Cardholder) },
                {
                    "issuing.credit_underwriting_record", typeof(
                    Issuing.CreditUnderwritingRecord)
                },
                { "issuing.dispute", typeof(Issuing.Dispute) },
                { "issuing.dispute_settlement_detail", typeof(Issuing.DisputeSettlementDetail) },
                { "issuing.fraud_liability_debit", typeof(Issuing.FraudLiabilityDebit) },
                { "issuing.personalization_design", typeof(Issuing.PersonalizationDesign) },
                { "issuing.physical_bundle", typeof(Issuing.PhysicalBundle) },
                { "issuing.program", typeof(Issuing.Program) },
                { "issuing.settlement", typeof(Issuing.Settlement) },
                { "issuing.token", typeof(Issuing.Token) },
                { "issuing.transaction", typeof(Issuing.Transaction) },
                { "item", typeof(LineItem) },
                { "line_item", typeof(InvoiceLineItem) },
                { "login_link", typeof(LoginLink) },
                { "mandate", typeof(Mandate) },
                { "margin", typeof(Margin) },
                { "orchestration.payment_attempt", typeof(Orchestration.PaymentAttempt) },
                { "order", typeof(Order) },
                { "payment_attempt_record", typeof(PaymentAttemptRecord) },
                { "payment_intent", typeof(PaymentIntent) },
                {
                    "payment_intent_amount_details_line_item", typeof(
                    PaymentIntentAmountDetailsLineItem)
                },
                { "payment_link", typeof(PaymentLink) },
                { "payment_location", typeof(PaymentLocation) },
                { "payment_location_capability", typeof(PaymentLocationCapability) },
                { "payment_method", typeof(PaymentMethod) },
                { "payment_method_balance", typeof(PaymentMethodBalance) },
                { "payment_method_configuration", typeof(PaymentMethodConfiguration) },
                { "payment_method_domain", typeof(PaymentMethodDomain) },
                { "payment_plan", typeof(PaymentPlan) },
                { "payment_record", typeof(PaymentRecord) },
                { "payout", typeof(Payout) },
                { "person", typeof(Person) },
                { "plan", typeof(Plan) },
                { "price", typeof(Price) },
                { "pricing_experiment", typeof(PricingExperiment) },
                { "pricing_experiment_assignment", typeof(PricingExperimentAssignment) },
                { "pricing_group", typeof(PricingGroup) },
                { "pricing_group_membership", typeof(PricingGroupMembership) },
                { "privacy.redaction_job", typeof(Privacy.RedactionJob) },
                {
                    "privacy.redaction_job_validation_error", typeof(
                    Privacy.RedactionJobValidationError)
                },
                { "product", typeof(Product) },
                { "product_catalog.trial_offer", typeof(ProductCatalog.TrialOffer) },
                { "product_feature", typeof(ProductFeature) },
                { "profile", typeof(Profile) },
                { "promotion_code", typeof(PromotionCode) },
                { "quote", typeof(Quote) },
                { "quote_line", typeof(QuoteLine) },
                { "quote_preview_invoice", typeof(QuotePreviewInvoice) },
                {
                    "quote_preview_subscription_schedule", typeof(
                    QuotePreviewSubscriptionSchedule)
                },
                { "radar.account_evaluation", typeof(Radar.AccountEvaluation) },
                { "radar.billing_evaluation", typeof(Radar.BillingEvaluation) },
                { "radar.customer_evaluation", typeof(Radar.CustomerEvaluation) },
                { "radar.early_fraud_warning", typeof(Radar.EarlyFraudWarning) },
                {
                    "radar.issuing_authorization_evaluation", typeof(
                    Radar.IssuingAuthorizationEvaluation)
                },
                { "radar.payment_evaluation", typeof(Radar.PaymentEvaluation) },
                { "radar.rule", typeof(Radar.Rule) },
                { "radar.value_list", typeof(Radar.ValueList) },
                { "radar.value_list_item", typeof(Radar.ValueListItem) },
                { "refund", typeof(Refund) },
                { "reporting.report_run", typeof(Reporting.ReportRun) },
                { "reporting.report_type", typeof(Reporting.ReportType) },
                { "reserve.hold", typeof(Reserve.Hold) },
                { "reserve.plan", typeof(Reserve.Plan) },
                { "reserve.release", typeof(Reserve.Release) },
                { "reserve_transaction", typeof(ReserveTransaction) },
                { "review", typeof(Review) },
                { "risk.form", typeof(Risk.Form) },
                { "risk_signals", typeof(RiskSignals) },
                { "scheduled_query_run", typeof(Sigma.ScheduledQueryRun) },
                { "setup_attempt", typeof(SetupAttempt) },
                { "setup_intent", typeof(SetupIntent) },
                { "shared_payment.granted_token", typeof(SharedPayment.GrantedToken) },
                { "shared_payment.issued_token", typeof(SharedPayment.IssuedToken) },
                { "shipping_rate", typeof(ShippingRate) },
                { "source", typeof(Source) },
                { "source_mandate_notification", typeof(SourceMandateNotification) },
                { "source_transaction", typeof(SourceTransaction) },
                { "subscription", typeof(Subscription) },
                { "subscription_item", typeof(SubscriptionItem) },
                { "subscription_schedule", typeof(SubscriptionSchedule) },
                { "tax.association", typeof(Tax.Association) },
                { "tax.calculation", typeof(Tax.Calculation) },
                { "tax.calculation_line_item", typeof(Tax.CalculationLineItem) },
                { "tax.certificate", typeof(Tax.Certificate) },
                { "tax.form", typeof(Tax.Form) },
                { "tax.form_correction", typeof(Tax.FormCorrection) },
                { "tax.location", typeof(Tax.Location) },
                { "tax.registration", typeof(Tax.Registration) },
                { "tax.settings", typeof(Tax.Settings) },
                { "tax.transaction", typeof(Tax.Transaction) },
                { "tax.transaction_line_item", typeof(Tax.TransactionLineItem) },
                { "tax_code", typeof(TaxCode) },
                { "tax_deducted_at_source", typeof(TaxDeductedAtSource) },
                { "tax_fund", typeof(TaxFund) },
                { "tax_id", typeof(TaxId) },
                { "tax_rate", typeof(TaxRate) },
                { "terminal.configuration", typeof(Terminal.Configuration) },
                { "terminal.connection_token", typeof(Terminal.ConnectionToken) },
                { "terminal.deploy_plan", typeof(Terminal.DeployPlan) },
                { "terminal.device_asset", typeof(Terminal.DeviceAsset) },
                { "terminal.device_asset_version", typeof(Terminal.DeviceAssetVersion) },
                { "terminal.device_deploy_group", typeof(Terminal.DeviceDeployGroup) },
                { "terminal.location", typeof(Terminal.Location) },
                { "terminal.onboarding_link", typeof(Terminal.OnboardingLink) },
                { "terminal.reader", typeof(Terminal.Reader) },
                { "terminal.reader_collected_data", typeof(Terminal.ReaderCollectedData) },
                { "test_helpers.test_clock", typeof(TestHelpers.TestClock) },
                { "three_d_secure.authentication", typeof(ThreeDSecure.Authentication) },
                { "token", typeof(Token) },
                { "topup", typeof(Topup) },
                { "transfer", typeof(Transfer) },
                { "transfer_reversal", typeof(TransferReversal) },
                { "transit_balance", typeof(TransitBalance) },
                { "treasury.credit_reversal", typeof(Treasury.CreditReversal) },
                { "treasury.debit_reversal", typeof(Treasury.DebitReversal) },
                { "treasury.financial_account", typeof(Treasury.FinancialAccount) },
                {
                    "treasury.financial_account_features", typeof(
                    Treasury.FinancialAccountFeatures)
                },
                { "treasury.inbound_transfer", typeof(Treasury.InboundTransfer) },
                { "treasury.outbound_payment", typeof(Treasury.OutboundPayment) },
                { "treasury.outbound_transfer", typeof(Treasury.OutboundTransfer) },
                { "treasury.received_credit", typeof(Treasury.ReceivedCredit) },
                { "treasury.received_debit", typeof(Treasury.ReceivedDebit) },
                { "treasury.transaction", typeof(Treasury.Transaction) },
                { "treasury.transaction_entry", typeof(Treasury.TransactionEntry) },
                { "webhook_endpoint", typeof(WebhookEndpoint) },

                // ObjectsToTypes: The end of the section generated from our OpenAPI spec
            });

        internal static readonly IReadOnlyDictionary<string, Type> V2ObjectsToTypes = new ReadOnlyDictionary<string, Type>(
            new Dictionary<string, Type>
            {
                // V2ObjectsToTypes: The beginning of the section generated from our OpenAPI spec
                { "v2.billing.bill_setting", typeof(V2.Billing.BillSetting) },
                { "v2.billing.bill_setting_version", typeof(V2.Billing.BillSettingVersion) },
                { "v2.billing.collection_setting", typeof(V2.Billing.CollectionSetting) },
                {
                    "v2.billing.collection_setting_version", typeof(
                    V2.Billing.CollectionSettingVersion)
                },
                { "v2.billing.contract", typeof(V2.Billing.Contract) },
                { "v2.billing.contract_term", typeof(V2.Billing.ContractTerm) },
                {
                    "v2.billing.contract_term_quantity_change", typeof(
                    V2.Billing.ContractTermQuantityChange)
                },
                { "v2.billing.custom_pricing_unit", typeof(V2.Billing.CustomPricingUnit) },
                { "v2.billing.group", typeof(V2.Billing.Group) },
                { "v2.billing.group_invoice", typeof(V2.Billing.GroupInvoice) },
                { "v2.billing.group_spend_modifier", typeof(V2.Billing.GroupSpendModifier) },
                { "v2.billing.intent", typeof(V2.Billing.Intent) },
                { "v2.billing.intent_action", typeof(V2.Billing.IntentAction) },
                { "v2.billing.license_fee", typeof(V2.Billing.LicenseFee) },
                { "v2.billing.license_fee_version", typeof(V2.Billing.LicenseFeeVersion) },
                { "v2.billing.licensed_item", typeof(V2.Billing.LicensedItem) },
                { "v2.billing.meter_event", typeof(V2.Billing.MeterEvent) },
                { "v2.billing.meter_event_adjustment", typeof(V2.Billing.MeterEventAdjustment) },
                { "v2.billing.meter_event_session", typeof(V2.Billing.MeterEventSession) },
                { "v2.billing.metered_item", typeof(V2.Billing.MeteredItem) },
                { "v2.billing.one_time_item", typeof(V2.Billing.OneTimeItem) },
                { "v2.billing.pricing_plan", typeof(V2.Billing.PricingPlan) },
                { "v2.billing.pricing_plan_component", typeof(V2.Billing.PricingPlanComponent) },
                {
                    "v2.billing.pricing_plan_subscription", typeof(
                    V2.Billing.PricingPlanSubscription)
                },
                { "v2.billing.pricing_plan_version", typeof(V2.Billing.PricingPlanVersion) },
                { "v2.billing.profile", typeof(V2.Billing.Profile) },
                { "v2.billing.rate_card", typeof(V2.Billing.RateCard) },
                {
                    "v2.billing.rate_card_custom_pricing_unit_overage_rate", typeof(
                    V2.Billing.RateCardCustomPricingUnitOverageRate)
                },
                { "v2.billing.rate_card_rate", typeof(V2.Billing.RateCardRate) },
                { "v2.billing.rate_card_subscription", typeof(V2.Billing.RateCardSubscription) },
                { "v2.billing.rate_card_version", typeof(V2.Billing.RateCardVersion) },
                { "v2.billing.service_action", typeof(V2.Billing.ServiceAction) },
                {
                    "v2.commerce.product_catalog_import", typeof(
                    V2.Commerce.ProductCatalogImport)
                },
                { "v2.core.account", typeof(V2.Core.Account) },
                { "v2.core.account_evaluation", typeof(V2.Core.AccountEvaluation) },
                { "v2.core.account_link", typeof(V2.Core.AccountLink) },
                { "v2.core.account_merge", typeof(V2.Core.AccountMerge) },
                { "v2.core.account_person", typeof(V2.Core.AccountPerson) },
                { "v2.core.account_person_token", typeof(V2.Core.AccountPersonToken) },
                { "v2.core.account_session", typeof(V2.Core.AccountSession) },
                {
                    "v2.core.account_tax_information_requirements_update_result", typeof(
                    V2.Core.AccountTaxInformationRequirementsUpdateResult)
                },
                { "v2.core.account_token", typeof(V2.Core.AccountToken) },
                { "v2.core.approval_request", typeof(V2.Core.ApprovalRequest) },
                { "v2.core.batch_job", typeof(V2.Core.BatchJob) },
                { "v2.core.claimable_sandbox", typeof(V2.Core.ClaimableSandbox) },
                { "v2.core.connection_session", typeof(V2.Core.ConnectionSession) },
                { "v2.core.event", typeof(V2.Core.Event) },
                { "v2.core.event_destination", typeof(V2.Core.EventDestination) },
                { "v2.core.fee_batch", typeof(V2.Core.FeeBatch) },
                { "v2.core.fee_entry", typeof(V2.Core.FeeEntry) },
                { "v2.core.health.alert", typeof(V2.Core.Health.Alert) },
                {
                    "v2.core.health.alert_history_entry", typeof(
                    V2.Core.Health.AlertHistoryEntry)
                },
                { "v2.core.vault.gb_bank_account", typeof(V2.Core.Vault.GbBankAccount) },
                { "v2.core.vault.network_token", typeof(V2.Core.Vault.NetworkToken) },
                { "v2.core.vault.outbound_route", typeof(V2.Core.Vault.OutboundRoute) },
                { "v2.core.vault.us_bank_account", typeof(V2.Core.Vault.UsBankAccount) },
                {
                    "v2.data.analytics.metric_query_result", typeof(
                    V2.Data.Analytics.MetricQueryResult)
                },
                { "v2.data.query_run", typeof(V2.Data.QueryRun) },
                { "v2.data.report", typeof(V2.Data.Report) },
                { "v2.data.report_run", typeof(V2.Data.ReportRun) },
                { "v2.data.reporting.query_run", typeof(V2.Data.Reporting.QueryRun) },
                { "v2.data.schema", typeof(V2.Data.Schema) },
                { "v2.data.search_result_list", typeof(V2.Data.SearchResultList) },
                { "v2.extend.extension", typeof(V2.Extend.Extension) },
                { "v2.extend.extension_run", typeof(V2.Extend.ExtensionRun) },
                { "v2.extend.extension_version", typeof(V2.Extend.ExtensionVersion) },
                { "v2.extend.object_definition", typeof(V2.Extend.ObjectDefinition) },
                {
                    "v2.extend.object_definition_version", typeof(
                    V2.Extend.ObjectDefinitionVersion)
                },
                { "v2.extend.workflow", typeof(V2.Extend.Workflow) },
                { "v2.extend.workflow_run", typeof(V2.Extend.WorkflowRun) },
                { "v2.iam.activity_log", typeof(V2.Iam.ActivityLog) },
                { "v2.iam.api_key", typeof(V2.Iam.ApiKey) },
                { "v2.money_management.adjustment", typeof(V2.MoneyManagement.Adjustment) },
                {
                    "v2.money_management.currency_conversion", typeof(
                    V2.MoneyManagement.CurrencyConversion)
                },
                { "v2.money_management.debit_dispute", typeof(V2.MoneyManagement.DebitDispute) },
                { "v2.money_management.dispute", typeof(V2.MoneyManagement.Dispute) },
                {
                    "v2.money_management.dispute_adjustment", typeof(
                    V2.MoneyManagement.DisputeAdjustment)
                },
                { "v2.money_management.earned_credit", typeof(V2.MoneyManagement.EarnedCredit) },
                {
                    "v2.money_management.earned_credit_simulation", typeof(
                    V2.MoneyManagement.EarnedCreditSimulation)
                },
                {
                    "v2.money_management.financial_account", typeof(
                    V2.MoneyManagement.FinancialAccount)
                },
                {
                    "v2.money_management.financial_account_statement", typeof(
                    V2.MoneyManagement.FinancialAccountStatement)
                },
                {
                    "v2.money_management.financial_account_wallet_export", typeof(
                    V2.MoneyManagement.FinancialAccountWalletExport)
                },
                {
                    "v2.money_management.financial_account_wallet_export_credentials", typeof(
                    V2.MoneyManagement.FinancialAccountWalletExportCredentials)
                },
                {
                    "v2.money_management.financial_address", typeof(
                    V2.MoneyManagement.FinancialAddress)
                },
                {
                    "v2.money_management.financial_address_credit_simulation", typeof(
                    V2.MoneyManagement.FinancialAddressCreditSimulation)
                },
                {
                    "v2.money_management.financial_address_debit_simulation", typeof(
                    V2.MoneyManagement.FinancialAddressDebitSimulation)
                },
                {
                    "v2.money_management.financial_address_generated_microdeposits", typeof(
                    V2.MoneyManagement.FinancialAddressGeneratedMicrodeposits)
                },
                {
                    "v2.money_management.funding_intent", typeof(
                    V2.MoneyManagement.FundingIntent)
                },
                {
                    "v2.money_management.funding_session", typeof(
                    V2.MoneyManagement.FundingSession)
                },
                {
                    "v2.money_management.inbound_funding", typeof(
                    V2.MoneyManagement.InboundFunding)
                },
                {
                    "v2.money_management.inbound_transfer", typeof(
                    V2.MoneyManagement.InboundTransfer)
                },
                {
                    "v2.money_management.inbound_transfer_mandate", typeof(
                    V2.MoneyManagement.InboundTransferMandate)
                },
                {
                    "v2.money_management.outbound_payment", typeof(
                    V2.MoneyManagement.OutboundPayment)
                },
                {
                    "v2.money_management.outbound_payment_quote", typeof(
                    V2.MoneyManagement.OutboundPaymentQuote)
                },
                {
                    "v2.money_management.outbound_setup_intent", typeof(
                    V2.MoneyManagement.OutboundSetupIntent)
                },
                {
                    "v2.money_management.outbound_transfer", typeof(
                    V2.MoneyManagement.OutboundTransfer)
                },
                { "v2.money_management.payout_intent", typeof(V2.MoneyManagement.PayoutIntent) },
                { "v2.money_management.payout_method", typeof(V2.MoneyManagement.PayoutMethod) },
                {
                    "v2.money_management.payout_methods_bank_account_spec", typeof(
                    V2.MoneyManagement.PayoutMethodsBankAccountSpec)
                },
                {
                    "v2.money_management.received_credit", typeof(
                    V2.MoneyManagement.ReceivedCredit)
                },
                {
                    "v2.money_management.received_debit", typeof(
                    V2.MoneyManagement.ReceivedDebit)
                },
                {
                    "v2.money_management.received_debit_mandate", typeof(
                    V2.MoneyManagement.ReceivedDebitMandate)
                },
                {
                    "v2.money_management.recipient_verification", typeof(
                    V2.MoneyManagement.RecipientVerification)
                },
                {
                    "v2.money_management.reward_program", typeof(
                    V2.MoneyManagement.RewardProgram)
                },
                {
                    "v2.money_management.reward_program_enrollment", typeof(
                    V2.MoneyManagement.RewardProgramEnrollment)
                },
                {
                    "v2.money_management.reward_program_rule", typeof(
                    V2.MoneyManagement.RewardProgramRule)
                },
                {
                    "v2.money_management.spending_mandate", typeof(
                    V2.MoneyManagement.SpendingMandate)
                },
                { "v2.money_management.transaction", typeof(V2.MoneyManagement.Transaction) },
                {
                    "v2.money_management.transaction_entry", typeof(
                    V2.MoneyManagement.TransactionEntry)
                },
                { "v2.network.business_profile", typeof(V2.Network.BusinessProfile) },
                {
                    "v2.orchestrated_commerce.agreement", typeof(
                    V2.OrchestratedCommerce.Agreement)
                },
                { "v2.payments.off_session_payment", typeof(V2.Payments.OffSessionPayment) },
                {
                    "v2.payments.settlement_allocation_intent", typeof(
                    V2.Payments.SettlementAllocationIntent)
                },
                {
                    "v2.payments.settlement_allocation_intent_split", typeof(
                    V2.Payments.SettlementAllocationIntentSplit)
                },
                { "v2.provisioning.eligibility", typeof(V2.Provisioning.Eligibility) },
                {
                    "v2.provisioning.payment_method_request", typeof(
                    V2.Provisioning.PaymentMethodRequest)
                },
                { "v2.provisioning.payment_profile", typeof(V2.Provisioning.PaymentProfile) },
                { "v2.provisioning.project", typeof(V2.Provisioning.Project) },
                { "v2.provisioning.provider", typeof(V2.Provisioning.Provider) },
                {
                    "v2.provisioning.provider_connection", typeof(
                    V2.Provisioning.ProviderConnection)
                },
                {
                    "v2.provisioning.provider_connection_request", typeof(
                    V2.Provisioning.ProviderConnectionRequest)
                },
                {
                    "v2.provisioning.provider_service_detail", typeof(
                    V2.Provisioning.ProviderServiceDetail)
                },
                { "v2.provisioning.resource", typeof(V2.Provisioning.Resource) },
                {
                    "v2.provisioning.resource_access_configuration", typeof(
                    V2.Provisioning.ResourceAccessConfiguration)
                },
                { "v2.reporting.report", typeof(V2.Reporting.Report) },
                { "v2.reporting.report_run", typeof(V2.Reporting.ReportRun) },
                { "v2.risk.evaluation_outcome", typeof(V2.Risk.EvaluationOutcome) },
                { "v2.risk.form", typeof(V2.Risk.Form) },
                { "v2.signals.account_activity", typeof(V2.Signals.AccountActivity) },
                { "v2.signals.account_evaluation", typeof(V2.Signals.AccountEvaluation) },
                { "v2.signals.account_signal", typeof(V2.Signals.AccountSignal) },
                {
                    "v2.signals.payment_retry_evaluation", typeof(
                    V2.Signals.PaymentRetryEvaluation)
                },
                { "v2.signals.payment_retry_signal", typeof(V2.Signals.PaymentRetrySignal) },
                { "v2.tax.integration_configuration", typeof(V2.Tax.IntegrationConfiguration) },
                { "v2.tax.manual_rule", typeof(V2.Tax.ManualRule) },
                {
                    "v2.tax.operations_resolve_address_result", typeof(
                    V2.Tax.OperationsResolveAddressResult)
                },

                // V2ObjectsToTypes: The end of the section generated from our OpenAPI spec
            });

        internal static readonly IReadOnlyDictionary<string, Type> V2EventsToTypes = new ReadOnlyDictionary<string, Type>(
            new Dictionary<string, Type>
            {
                // V2EventsToTypes: The beginning of the section generated from our OpenAPI spec
                {
                    "v1.account.application.authorized", typeof(
                    Events.V1AccountApplicationAuthorizedEvent)
                },
                {
                    "v1.account.application.deauthorized", typeof(
                    Events.V1AccountApplicationDeauthorizedEvent)
                },
                {
                    "v1.account.business_type_changed", typeof(
                    Events.V1AccountBusinessTypeChangedEvent)
                },
                {
                    "v1.account.details_submitted", typeof(
                    Events.V1AccountDetailsSubmittedEvent)
                },
                {
                    "v1.account.external_account.created", typeof(
                    Events.V1AccountExternalAccountCreatedEvent)
                },
                {
                    "v1.account.external_account.default_for_currency_changed", typeof(
                    Events.V1AccountExternalAccountDefaultForCurrencyChangedEvent)
                },
                {
                    "v1.account.external_account.deleted", typeof(
                    Events.V1AccountExternalAccountDeletedEvent)
                },
                {
                    "v1.account.external_account.errored", typeof(
                    Events.V1AccountExternalAccountErroredEvent)
                },
                {
                    "v1.account.external_account.payout_method_added", typeof(
                    Events.V1AccountExternalAccountPayoutMethodAddedEvent)
                },
                {
                    "v1.account.external_account.payout_method_removed", typeof(
                    Events.V1AccountExternalAccountPayoutMethodRemovedEvent)
                },
                {
                    "v1.account.external_account.tokenized_account_number_deactivated", typeof(
                    Events.V1AccountExternalAccountTokenizedAccountNumberDeactivatedEvent)
                },
                {
                    "v1.account.external_account.updated", typeof(
                    Events.V1AccountExternalAccountUpdatedEvent)
                },
                {
                    "v1.account.external_account.verification_failed", typeof(
                    Events.V1AccountExternalAccountVerificationFailedEvent)
                },
                {
                    "v1.account.requirements_changed", typeof(
                    Events.V1AccountRequirementsChangedEvent)
                },
                {
                    "v1.account.tos_acceptance_changed", typeof(
                    Events.V1AccountTosAcceptanceChangedEvent)
                },
                { "v1.account.updated", typeof(Events.V1AccountUpdatedEvent) },
                {
                    "v1.account_signals[delinquency].created", typeof(
                    Events.V1AccountSignalsIncludingDelinquencyCreatedEvent)
                },
                { "v1.application_fee.created", typeof(Events.V1ApplicationFeeCreatedEvent) },
                {
                    "v1.application_fee.refund.updated", typeof(
                    Events.V1ApplicationFeeRefundUpdatedEvent)
                },
                { "v1.application_fee.refunded", typeof(Events.V1ApplicationFeeRefundedEvent) },
                { "v1.balance.available", typeof(Events.V1BalanceAvailableEvent) },
                { "v1.balance_settings.updated", typeof(Events.V1BalanceSettingsUpdatedEvent) },
                { "v1.billing.alert.triggered", typeof(Events.V1BillingAlertTriggeredEvent) },
                {
                    "v1.billing.credit_balance_transaction.created", typeof(
                    Events.V1BillingCreditBalanceTransactionCreatedEvent)
                },
                {
                    "v1.billing.credit_grant.created", typeof(
                    Events.V1BillingCreditGrantCreatedEvent)
                },
                {
                    "v1.billing.credit_grant.expires_at_changed", typeof(
                    Events.V1BillingCreditGrantExpiresAtChangedEvent)
                },
                {
                    "v1.billing.credit_grant.updated", typeof(
                    Events.V1BillingCreditGrantUpdatedEvent)
                },
                {
                    "v1.billing.credit_grant.voided", typeof(
                    Events.V1BillingCreditGrantVoidedEvent)
                },
                { "v1.billing.meter.created", typeof(Events.V1BillingMeterCreatedEvent) },
                {
                    "v1.billing.meter.deactivated", typeof(
                    Events.V1BillingMeterDeactivatedEvent)
                },
                {
                    "v1.billing.meter.error_report_triggered", typeof(
                    Events.V1BillingMeterErrorReportTriggeredEvent)
                },
                {
                    "v1.billing.meter.no_meter_found", typeof(
                    Events.V1BillingMeterNoMeterFoundEvent)
                },
                {
                    "v1.billing.meter.reactivated", typeof(
                    Events.V1BillingMeterReactivatedEvent)
                },
                { "v1.billing.meter.updated", typeof(Events.V1BillingMeterUpdatedEvent) },
                {
                    "v1.billing_portal.configuration.created", typeof(
                    Events.V1BillingPortalConfigurationCreatedEvent)
                },
                {
                    "v1.billing_portal.configuration.deactivated", typeof(
                    Events.V1BillingPortalConfigurationDeactivatedEvent)
                },
                {
                    "v1.billing_portal.configuration.features_changed", typeof(
                    Events.V1BillingPortalConfigurationFeaturesChangedEvent)
                },
                {
                    "v1.billing_portal.configuration.reactivated", typeof(
                    Events.V1BillingPortalConfigurationReactivatedEvent)
                },
                {
                    "v1.billing_portal.configuration.updated", typeof(
                    Events.V1BillingPortalConfigurationUpdatedEvent)
                },
                {
                    "v1.billing_portal.session.created", typeof(
                    Events.V1BillingPortalSessionCreatedEvent)
                },
                { "v1.capability.active", typeof(Events.V1CapabilityActiveEvent) },
                { "v1.capability.inactive", typeof(Events.V1CapabilityInactiveEvent) },
                {
                    "v1.capability.requirements_changed", typeof(
                    Events.V1CapabilityRequirementsChangedEvent)
                },
                { "v1.capability.unrequested", typeof(Events.V1CapabilityUnrequestedEvent) },
                { "v1.capability.updated", typeof(Events.V1CapabilityUpdatedEvent) },
                {
                    "v1.cash_balance.funds_available", typeof(
                    Events.V1CashBalanceFundsAvailableEvent)
                },
                {
                    "v1.charge.balance_transaction_created", typeof(
                    Events.V1ChargeBalanceTransactionCreatedEvent)
                },
                { "v1.charge.captured", typeof(Events.V1ChargeCapturedEvent) },
                {
                    "v1.charge.dispute.appeal_needs_response", typeof(
                    Events.V1ChargeDisputeAppealNeedsResponseEvent)
                },
                {
                    "v1.charge.dispute.appeal_under_review", typeof(
                    Events.V1ChargeDisputeAppealUnderReviewEvent)
                },
                { "v1.charge.dispute.closed", typeof(Events.V1ChargeDisputeClosedEvent) },
                { "v1.charge.dispute.created", typeof(Events.V1ChargeDisputeCreatedEvent) },
                {
                    "v1.charge.dispute.enhanced_eligibility_changed", typeof(
                    Events.V1ChargeDisputeEnhancedEligibilityChangedEvent)
                },
                {
                    "v1.charge.dispute.evidence_due_by_changed", typeof(
                    Events.V1ChargeDisputeEvidenceDueByChangedEvent)
                },
                {
                    "v1.charge.dispute.funds_reinstated", typeof(
                    Events.V1ChargeDisputeFundsReinstatedEvent)
                },
                {
                    "v1.charge.dispute.funds_withdrawn", typeof(
                    Events.V1ChargeDisputeFundsWithdrawnEvent)
                },
                { "v1.charge.dispute.lost", typeof(Events.V1ChargeDisputeLostEvent) },
                {
                    "v1.charge.dispute.needs_response", typeof(
                    Events.V1ChargeDisputeNeedsResponseEvent)
                },
                { "v1.charge.dispute.prevented", typeof(Events.V1ChargeDisputePreventedEvent) },
                {
                    "v1.charge.dispute.smart_disputes_available", typeof(
                    Events.V1ChargeDisputeSmartDisputesAvailableEvent)
                },
                {
                    "v1.charge.dispute.smart_disputes_requires_evidence", typeof(
                    Events.V1ChargeDisputeSmartDisputesRequiresEvidenceEvent)
                },
                {
                    "v1.charge.dispute.smart_disputes_unavailable", typeof(
                    Events.V1ChargeDisputeSmartDisputesUnavailableEvent)
                },
                {
                    "v1.charge.dispute.under_review", typeof(
                    Events.V1ChargeDisputeUnderReviewEvent)
                },
                { "v1.charge.dispute.updated", typeof(Events.V1ChargeDisputeUpdatedEvent) },
                {
                    "v1.charge.dispute.warning_closed", typeof(
                    Events.V1ChargeDisputeWarningClosedEvent)
                },
                {
                    "v1.charge.dispute.warning_needs_response", typeof(
                    Events.V1ChargeDisputeWarningNeedsResponseEvent)
                },
                {
                    "v1.charge.dispute.warning_under_review", typeof(
                    Events.V1ChargeDisputeWarningUnderReviewEvent)
                },
                { "v1.charge.dispute.won", typeof(Events.V1ChargeDisputeWonEvent) },
                { "v1.charge.disputed", typeof(Events.V1ChargeDisputedEvent) },
                { "v1.charge.expired", typeof(Events.V1ChargeExpiredEvent) },
                { "v1.charge.failed", typeof(Events.V1ChargeFailedEvent) },
                {
                    "v1.charge.fraud_details_updated", typeof(
                    Events.V1ChargeFraudDetailsUpdatedEvent)
                },
                { "v1.charge.pending", typeof(Events.V1ChargePendingEvent) },
                {
                    "v1.charge.reauthorization_failed", typeof(
                    Events.V1ChargeReauthorizationFailedEvent)
                },
                {
                    "v1.charge.reauthorization_succeeded", typeof(
                    Events.V1ChargeReauthorizationSucceededEvent)
                },
                { "v1.charge.refund.updated", typeof(Events.V1ChargeRefundUpdatedEvent) },
                { "v1.charge.refunded", typeof(Events.V1ChargeRefundedEvent) },
                { "v1.charge.succeeded", typeof(Events.V1ChargeSucceededEvent) },
                { "v1.charge.updated", typeof(Events.V1ChargeUpdatedEvent) },
                {
                    "v1.checkout.session.async_payment_failed", typeof(
                    Events.V1CheckoutSessionAsyncPaymentFailedEvent)
                },
                {
                    "v1.checkout.session.async_payment_succeeded", typeof(
                    Events.V1CheckoutSessionAsyncPaymentSucceededEvent)
                },
                {
                    "v1.checkout.session.completed", typeof(
                    Events.V1CheckoutSessionCompletedEvent)
                },
                { "v1.checkout.session.created", typeof(Events.V1CheckoutSessionCreatedEvent) },
                { "v1.checkout.session.expired", typeof(Events.V1CheckoutSessionExpiredEvent) },
                { "v1.climate.order.canceled", typeof(Events.V1ClimateOrderCanceledEvent) },
                { "v1.climate.order.created", typeof(Events.V1ClimateOrderCreatedEvent) },
                { "v1.climate.order.delayed", typeof(Events.V1ClimateOrderDelayedEvent) },
                { "v1.climate.order.delivered", typeof(Events.V1ClimateOrderDeliveredEvent) },
                {
                    "v1.climate.order.product_substituted", typeof(
                    Events.V1ClimateOrderProductSubstitutedEvent)
                },
                { "v1.climate.product.created", typeof(Events.V1ClimateProductCreatedEvent) },
                {
                    "v1.climate.product.pricing_updated", typeof(
                    Events.V1ClimateProductPricingUpdatedEvent)
                },
                { "v1.coupon.created", typeof(Events.V1CouponCreatedEvent) },
                { "v1.coupon.deleted", typeof(Events.V1CouponDeletedEvent) },
                { "v1.coupon.updated", typeof(Events.V1CouponUpdatedEvent) },
                { "v1.credit_note.created", typeof(Events.V1CreditNoteCreatedEvent) },
                { "v1.credit_note.updated", typeof(Events.V1CreditNoteUpdatedEvent) },
                { "v1.credit_note.voided", typeof(Events.V1CreditNoteVoidedEvent) },
                { "v1.customer.address_changed", typeof(Events.V1CustomerAddressChangedEvent) },
                { "v1.customer.created", typeof(Events.V1CustomerCreatedEvent) },
                {
                    "v1.customer.default_source_changed", typeof(
                    Events.V1CustomerDefaultSourceChangedEvent)
                },
                { "v1.customer.deleted", typeof(Events.V1CustomerDeletedEvent) },
                { "v1.customer.delinquent", typeof(Events.V1CustomerDelinquentEvent) },
                {
                    "v1.customer.discount.source_changed", typeof(
                    Events.V1CustomerDiscountSourceChangedEvent)
                },
                {
                    "v1.customer.invoice_settings_changed", typeof(
                    Events.V1CustomerInvoiceSettingsChangedEvent)
                },
                {
                    "v1.customer.no_longer_delinquent", typeof(
                    Events.V1CustomerNoLongerDelinquentEvent)
                },
                {
                    "v1.customer.no_longer_tax_exempt", typeof(
                    Events.V1CustomerNoLongerTaxExemptEvent)
                },
                { "v1.customer.source.errored", typeof(Events.V1CustomerSourceErroredEvent) },
                {
                    "v1.customer.source.expiration_changed", typeof(
                    Events.V1CustomerSourceExpirationChangedEvent)
                },
                {
                    "v1.customer.source.tokenized_account_number_deactivated", typeof(
                    Events.V1CustomerSourceTokenizedAccountNumberDeactivatedEvent)
                },
                {
                    "v1.customer.source.validated", typeof(
                    Events.V1CustomerSourceValidatedEvent)
                },
                {
                    "v1.customer.source.verification_failed", typeof(
                    Events.V1CustomerSourceVerificationFailedEvent)
                },
                { "v1.customer.source.verified", typeof(Events.V1CustomerSourceVerifiedEvent) },
                {
                    "v1.customer.subscription.active", typeof(
                    Events.V1CustomerSubscriptionActiveEvent)
                },
                {
                    "v1.customer.subscription.cancel_at_changed", typeof(
                    Events.V1CustomerSubscriptionCancelAtChangedEvent)
                },
                {
                    "v1.customer.subscription.created", typeof(
                    Events.V1CustomerSubscriptionCreatedEvent)
                },
                {
                    "v1.customer.subscription.default_payment_method_changed", typeof(
                    Events.V1CustomerSubscriptionDefaultPaymentMethodChangedEvent)
                },
                {
                    "v1.customer.subscription.deleted", typeof(
                    Events.V1CustomerSubscriptionDeletedEvent)
                },
                {
                    "v1.customer.subscription.incomplete", typeof(
                    Events.V1CustomerSubscriptionIncompleteEvent)
                },
                {
                    "v1.customer.subscription.incomplete_expired", typeof(
                    Events.V1CustomerSubscriptionIncompleteExpiredEvent)
                },
                {
                    "v1.customer.subscription.item_added", typeof(
                    Events.V1CustomerSubscriptionItemAddedEvent)
                },
                {
                    "v1.customer.subscription.item_price_changed", typeof(
                    Events.V1CustomerSubscriptionItemPriceChangedEvent)
                },
                {
                    "v1.customer.subscription.item_quantity_changed", typeof(
                    Events.V1CustomerSubscriptionItemQuantityChangedEvent)
                },
                {
                    "v1.customer.subscription.item_removed", typeof(
                    Events.V1CustomerSubscriptionItemRemovedEvent)
                },
                {
                    "v1.customer.subscription.item_tax_rates_changed", typeof(
                    Events.V1CustomerSubscriptionItemTaxRatesChangedEvent)
                },
                {
                    "v1.customer.subscription.past_due", typeof(
                    Events.V1CustomerSubscriptionPastDueEvent)
                },
                {
                    "v1.customer.subscription.paused", typeof(
                    Events.V1CustomerSubscriptionPausedEvent)
                },
                {
                    "v1.customer.subscription.pending_update_applied", typeof(
                    Events.V1CustomerSubscriptionPendingUpdateAppliedEvent)
                },
                {
                    "v1.customer.subscription.pending_update_expired", typeof(
                    Events.V1CustomerSubscriptionPendingUpdateExpiredEvent)
                },
                {
                    "v1.customer.subscription.resumed", typeof(
                    Events.V1CustomerSubscriptionResumedEvent)
                },
                {
                    "v1.customer.subscription.trial_end_changed", typeof(
                    Events.V1CustomerSubscriptionTrialEndChangedEvent)
                },
                {
                    "v1.customer.subscription.trial_will_end", typeof(
                    Events.V1CustomerSubscriptionTrialWillEndEvent)
                },
                {
                    "v1.customer.subscription.trialing", typeof(
                    Events.V1CustomerSubscriptionTrialingEvent)
                },
                {
                    "v1.customer.subscription.unpaid", typeof(
                    Events.V1CustomerSubscriptionUnpaidEvent)
                },
                {
                    "v1.customer.subscription.updated", typeof(
                    Events.V1CustomerSubscriptionUpdatedEvent)
                },
                { "v1.customer.tax_exempt", typeof(Events.V1CustomerTaxExemptEvent) },
                {
                    "v1.customer.tax_exempt_reverse", typeof(
                    Events.V1CustomerTaxExemptReverseEvent)
                },
                { "v1.customer.tax_id.created", typeof(Events.V1CustomerTaxIdCreatedEvent) },
                { "v1.customer.tax_id.deleted", typeof(Events.V1CustomerTaxIdDeletedEvent) },
                {
                    "v1.customer.tax_id.unavailable", typeof(
                    Events.V1CustomerTaxIdUnavailableEvent)
                },
                {
                    "v1.customer.tax_id.unverified", typeof(
                    Events.V1CustomerTaxIdUnverifiedEvent)
                },
                { "v1.customer.tax_id.updated", typeof(Events.V1CustomerTaxIdUpdatedEvent) },
                { "v1.customer.tax_id.verified", typeof(Events.V1CustomerTaxIdVerifiedEvent) },
                { "v1.customer.updated", typeof(Events.V1CustomerUpdatedEvent) },
                {
                    "v1.customer_cash_balance_transaction.created", typeof(
                    Events.V1CustomerCashBalanceTransactionCreatedEvent)
                },
                {
                    "v1.entitlements.active_entitlement_summary.entitlement_added", typeof(
                    Events.V1EntitlementsActiveEntitlementSummaryEntitlementAddedEvent)
                },
                {
                    "v1.entitlements.active_entitlement_summary.entitlement_removed", typeof(
                    Events.V1EntitlementsActiveEntitlementSummaryEntitlementRemovedEvent)
                },
                {
                    "v1.entitlements.active_entitlement_summary.updated", typeof(
                    Events.V1EntitlementsActiveEntitlementSummaryUpdatedEvent)
                },
                { "v1.file.created", typeof(Events.V1FileCreatedEvent) },
                {
                    "v1.financial_connections.account.account_numbers_updated", typeof(
                    Events.V1FinancialConnectionsAccountAccountNumbersUpdatedEvent)
                },
                {
                    "v1.financial_connections.account.balance_refresh_failed", typeof(
                    Events.V1FinancialConnectionsAccountBalanceRefreshFailedEvent)
                },
                {
                    "v1.financial_connections.account.balance_refresh_succeeded", typeof(
                    Events.V1FinancialConnectionsAccountBalanceRefreshSucceededEvent)
                },
                {
                    "v1.financial_connections.account.created", typeof(
                    Events.V1FinancialConnectionsAccountCreatedEvent)
                },
                {
                    "v1.financial_connections.account.deactivated", typeof(
                    Events.V1FinancialConnectionsAccountDeactivatedEvent)
                },
                {
                    "v1.financial_connections.account.disconnected", typeof(
                    Events.V1FinancialConnectionsAccountDisconnectedEvent)
                },
                {
                    "v1.financial_connections.account.expected_deactivation_date_updated", typeof(
                    Events.V1FinancialConnectionsAccountExpectedDeactivationDateUpdatedEvent)
                },
                {
                    "v1.financial_connections.account.inferred_balances_refresh_failed", typeof(
                    Events.V1FinancialConnectionsAccountInferredBalancesRefreshFailedEvent)
                },
                {
                    "v1.financial_connections.account.inferred_balances_refresh_succeeded", typeof(
                    Events.V1FinancialConnectionsAccountInferredBalancesRefreshSucceededEvent)
                },
                {
                    "v1.financial_connections.account.ownership_refresh_failed", typeof(
                    Events.V1FinancialConnectionsAccountOwnershipRefreshFailedEvent)
                },
                {
                    "v1.financial_connections.account.ownership_refresh_succeeded", typeof(
                    Events.V1FinancialConnectionsAccountOwnershipRefreshSucceededEvent)
                },
                {
                    "v1.financial_connections.account.reactivated", typeof(
                    Events.V1FinancialConnectionsAccountReactivatedEvent)
                },
                {
                    "v1.financial_connections.account.refreshed_balance", typeof(
                    Events.V1FinancialConnectionsAccountRefreshedBalanceEvent)
                },
                {
                    "v1.financial_connections.account.refreshed_ownership", typeof(
                    Events.V1FinancialConnectionsAccountRefreshedOwnershipEvent)
                },
                {
                    "v1.financial_connections.account.refreshed_transactions", typeof(
                    Events.V1FinancialConnectionsAccountRefreshedTransactionsEvent)
                },
                {
                    "v1.financial_connections.account.risk_intelligence_refresh_failed", typeof(
                    Events.V1FinancialConnectionsAccountRiskIntelligenceRefreshFailedEvent)
                },
                {
                    "v1.financial_connections.account.risk_intelligence_refresh_succeeded", typeof(
                    Events.V1FinancialConnectionsAccountRiskIntelligenceRefreshSucceededEvent)
                },
                {
                    "v1.financial_connections.account.supported_payment_method_types_updated", typeof(
                    Events.V1FinancialConnectionsAccountSupportedPaymentMethodTypesUpdatedEvent)
                },
                {
                    "v1.financial_connections.account.transactions_refresh_failed", typeof(
                    Events.V1FinancialConnectionsAccountTransactionsRefreshFailedEvent)
                },
                {
                    "v1.financial_connections.account.transactions_refresh_succeeded", typeof(
                    Events.V1FinancialConnectionsAccountTransactionsRefreshSucceededEvent)
                },
                {
                    "v1.financial_connections.account.upcoming_account_number_expiry", typeof(
                    Events.V1FinancialConnectionsAccountUpcomingAccountNumberExpiryEvent)
                },
                {
                    "v1.financial_connections.account.upcoming_deactivation", typeof(
                    Events.V1FinancialConnectionsAccountUpcomingDeactivationEvent)
                },
                {
                    "v1.identity.verification_session.canceled", typeof(
                    Events.V1IdentityVerificationSessionCanceledEvent)
                },
                {
                    "v1.identity.verification_session.created", typeof(
                    Events.V1IdentityVerificationSessionCreatedEvent)
                },
                {
                    "v1.identity.verification_session.processing", typeof(
                    Events.V1IdentityVerificationSessionProcessingEvent)
                },
                {
                    "v1.identity.verification_session.redacted", typeof(
                    Events.V1IdentityVerificationSessionRedactedEvent)
                },
                {
                    "v1.identity.verification_session.requires_input", typeof(
                    Events.V1IdentityVerificationSessionRequiresInputEvent)
                },
                {
                    "v1.identity.verification_session.verified", typeof(
                    Events.V1IdentityVerificationSessionVerifiedEvent)
                },
                { "v1.invoice.created", typeof(Events.V1InvoiceCreatedEvent) },
                { "v1.invoice.deleted", typeof(Events.V1InvoiceDeletedEvent) },
                { "v1.invoice.discount_added", typeof(Events.V1InvoiceDiscountAddedEvent) },
                { "v1.invoice.discount_removed", typeof(Events.V1InvoiceDiscountRemovedEvent) },
                {
                    "v1.invoice.finalization_failed", typeof(
                    Events.V1InvoiceFinalizationFailedEvent)
                },
                { "v1.invoice.finalized", typeof(Events.V1InvoiceFinalizedEvent) },
                { "v1.invoice.line_item_added", typeof(Events.V1InvoiceLineItemAddedEvent) },
                {
                    "v1.invoice.line_item_pricing_changed", typeof(
                    Events.V1InvoiceLineItemPricingChangedEvent)
                },
                {
                    "v1.invoice.line_item_quantity_changed", typeof(
                    Events.V1InvoiceLineItemQuantityChangedEvent)
                },
                { "v1.invoice.line_item_removed", typeof(Events.V1InvoiceLineItemRemovedEvent) },
                {
                    "v1.invoice.marked_uncollectible", typeof(
                    Events.V1InvoiceMarkedUncollectibleEvent)
                },
                { "v1.invoice.overdue", typeof(Events.V1InvoiceOverdueEvent) },
                { "v1.invoice.overpaid", typeof(Events.V1InvoiceOverpaidEvent) },
                { "v1.invoice.paid", typeof(Events.V1InvoicePaidEvent) },
                {
                    "v1.invoice.payment_action_required", typeof(
                    Events.V1InvoicePaymentActionRequiredEvent)
                },
                {
                    "v1.invoice.payment_attempt_required", typeof(
                    Events.V1InvoicePaymentAttemptRequiredEvent)
                },
                { "v1.invoice.payment_failed", typeof(Events.V1InvoicePaymentFailedEvent) },
                {
                    "v1.invoice.payment_succeeded", typeof(
                    Events.V1InvoicePaymentSucceededEvent)
                },
                { "v1.invoice.sent", typeof(Events.V1InvoiceSentEvent) },
                { "v1.invoice.upcoming", typeof(Events.V1InvoiceUpcomingEvent) },
                { "v1.invoice.updated", typeof(Events.V1InvoiceUpdatedEvent) },
                { "v1.invoice.voided", typeof(Events.V1InvoiceVoidedEvent) },
                { "v1.invoice.will_be_due", typeof(Events.V1InvoiceWillBeDueEvent) },
                { "v1.invoice_payment.canceled", typeof(Events.V1InvoicePaymentCanceledEvent) },
                { "v1.invoice_payment.open", typeof(Events.V1InvoicePaymentOpenEvent) },
                { "v1.invoice_payment.paid", typeof(Events.V1InvoicePaymentPaidEvent) },
                {
                    "v1.invoiceitem.amount_changed", typeof(
                    Events.V1InvoiceitemAmountChangedEvent)
                },
                { "v1.invoiceitem.created", typeof(Events.V1InvoiceitemCreatedEvent) },
                { "v1.invoiceitem.deleted", typeof(Events.V1InvoiceitemDeletedEvent) },
                {
                    "v1.invoiceitem.discount_added", typeof(
                    Events.V1InvoiceitemDiscountAddedEvent)
                },
                {
                    "v1.invoiceitem.discount_removed", typeof(
                    Events.V1InvoiceitemDiscountRemovedEvent)
                },
                {
                    "v1.issuing_authorization.closed", typeof(
                    Events.V1IssuingAuthorizationClosedEvent)
                },
                {
                    "v1.issuing_authorization.created", typeof(
                    Events.V1IssuingAuthorizationCreatedEvent)
                },
                {
                    "v1.issuing_authorization.expired", typeof(
                    Events.V1IssuingAuthorizationExpiredEvent)
                },
                {
                    "v1.issuing_authorization.request", typeof(
                    Events.V1IssuingAuthorizationRequestEvent)
                },
                {
                    "v1.issuing_authorization.reversed", typeof(
                    Events.V1IssuingAuthorizationReversedEvent)
                },
                {
                    "v1.issuing_authorization.updated", typeof(
                    Events.V1IssuingAuthorizationUpdatedEvent)
                },
                { "v1.issuing_card.activated", typeof(Events.V1IssuingCardActivatedEvent) },
                { "v1.issuing_card.canceled", typeof(Events.V1IssuingCardCanceledEvent) },
                {
                    "v1.issuing_card.card_delivered", typeof(
                    Events.V1IssuingCardCardDeliveredEvent)
                },
                {
                    "v1.issuing_card.card_delivery_failed", typeof(
                    Events.V1IssuingCardCardDeliveryFailedEvent)
                },
                {
                    "v1.issuing_card.card_returned", typeof(
                    Events.V1IssuingCardCardReturnedEvent)
                },
                { "v1.issuing_card.card_shipped", typeof(Events.V1IssuingCardCardShippedEvent) },
                { "v1.issuing_card.created", typeof(Events.V1IssuingCardCreatedEvent) },
                { "v1.issuing_card.deactivated", typeof(Events.V1IssuingCardDeactivatedEvent) },
                {
                    "v1.issuing_card.offline_pin_active", typeof(
                    Events.V1IssuingCardOfflinePinActiveEvent)
                },
                {
                    "v1.issuing_card.offline_pin_blocked", typeof(
                    Events.V1IssuingCardOfflinePinBlockedEvent)
                },
                {
                    "v1.issuing_card.offline_pin_updating", typeof(
                    Events.V1IssuingCardOfflinePinUpdatingEvent)
                },
                {
                    "v1.issuing_card.online_pin_active", typeof(
                    Events.V1IssuingCardOnlinePinActiveEvent)
                },
                {
                    "v1.issuing_card.online_pin_blocked", typeof(
                    Events.V1IssuingCardOnlinePinBlockedEvent)
                },
                { "v1.issuing_card.replaced", typeof(Events.V1IssuingCardReplacedEvent) },
                { "v1.issuing_card.updated", typeof(Events.V1IssuingCardUpdatedEvent) },
                {
                    "v1.issuing_cardholder.activated", typeof(
                    Events.V1IssuingCardholderActivatedEvent)
                },
                {
                    "v1.issuing_cardholder.billing_address_changed", typeof(
                    Events.V1IssuingCardholderBillingAddressChangedEvent)
                },
                {
                    "v1.issuing_cardholder.blocked", typeof(
                    Events.V1IssuingCardholderBlockedEvent)
                },
                {
                    "v1.issuing_cardholder.created", typeof(
                    Events.V1IssuingCardholderCreatedEvent)
                },
                {
                    "v1.issuing_cardholder.deactivated", typeof(
                    Events.V1IssuingCardholderDeactivatedEvent)
                },
                {
                    "v1.issuing_cardholder.requirements_changed", typeof(
                    Events.V1IssuingCardholderRequirementsChangedEvent)
                },
                {
                    "v1.issuing_cardholder.spending_controls_changed", typeof(
                    Events.V1IssuingCardholderSpendingControlsChangedEvent)
                },
                {
                    "v1.issuing_cardholder.updated", typeof(
                    Events.V1IssuingCardholderUpdatedEvent)
                },
                { "v1.issuing_dispute.closed", typeof(Events.V1IssuingDisputeClosedEvent) },
                { "v1.issuing_dispute.created", typeof(Events.V1IssuingDisputeCreatedEvent) },
                { "v1.issuing_dispute.expired", typeof(Events.V1IssuingDisputeExpiredEvent) },
                {
                    "v1.issuing_dispute.funds_reinstated", typeof(
                    Events.V1IssuingDisputeFundsReinstatedEvent)
                },
                {
                    "v1.issuing_dispute.funds_rescinded", typeof(
                    Events.V1IssuingDisputeFundsRescindedEvent)
                },
                { "v1.issuing_dispute.lost", typeof(Events.V1IssuingDisputeLostEvent) },
                {
                    "v1.issuing_dispute.submitted", typeof(
                    Events.V1IssuingDisputeSubmittedEvent)
                },
                { "v1.issuing_dispute.updated", typeof(Events.V1IssuingDisputeUpdatedEvent) },
                { "v1.issuing_dispute.won", typeof(Events.V1IssuingDisputeWonEvent) },
                {
                    "v1.issuing_personalization_design.activated", typeof(
                    Events.V1IssuingPersonalizationDesignActivatedEvent)
                },
                {
                    "v1.issuing_personalization_design.created", typeof(
                    Events.V1IssuingPersonalizationDesignCreatedEvent)
                },
                {
                    "v1.issuing_personalization_design.deactivated", typeof(
                    Events.V1IssuingPersonalizationDesignDeactivatedEvent)
                },
                {
                    "v1.issuing_personalization_design.rejected", typeof(
                    Events.V1IssuingPersonalizationDesignRejectedEvent)
                },
                {
                    "v1.issuing_personalization_design.updated", typeof(
                    Events.V1IssuingPersonalizationDesignUpdatedEvent)
                },
                { "v1.issuing_token.activated", typeof(Events.V1IssuingTokenActivatedEvent) },
                { "v1.issuing_token.created", typeof(Events.V1IssuingTokenCreatedEvent) },
                { "v1.issuing_token.deleted", typeof(Events.V1IssuingTokenDeletedEvent) },
                { "v1.issuing_token.migrated", typeof(Events.V1IssuingTokenMigratedEvent) },
                { "v1.issuing_token.suspended", typeof(Events.V1IssuingTokenSuspendedEvent) },
                { "v1.issuing_token.updated", typeof(Events.V1IssuingTokenUpdatedEvent) },
                {
                    "v1.issuing_transaction.created", typeof(
                    Events.V1IssuingTransactionCreatedEvent)
                },
                {
                    "v1.issuing_transaction.dispute_linked", typeof(
                    Events.V1IssuingTransactionDisputeLinkedEvent)
                },
                {
                    "v1.issuing_transaction.purchase_details_receipt_updated", typeof(
                    Events.V1IssuingTransactionPurchaseDetailsReceiptUpdatedEvent)
                },
                {
                    "v1.issuing_transaction.updated", typeof(
                    Events.V1IssuingTransactionUpdatedEvent)
                },
                { "v1.mandate.active", typeof(Events.V1MandateActiveEvent) },
                { "v1.mandate.inactive", typeof(Events.V1MandateInactiveEvent) },
                { "v1.mandate.pending", typeof(Events.V1MandatePendingEvent) },
                { "v1.mandate.updated", typeof(Events.V1MandateUpdatedEvent) },
                {
                    "v1.payment_attempt_record_entry.anomalous_guaranteed", typeof(
                    Events.V1PaymentAttemptRecordEntryAnomalousGuaranteedEvent)
                },
                {
                    "v1.payment_attempt_record_entry.authenticated", typeof(
                    Events.V1PaymentAttemptRecordEntryAuthenticatedEvent)
                },
                {
                    "v1.payment_attempt_record_entry.authorized", typeof(
                    Events.V1PaymentAttemptRecordEntryAuthorizedEvent)
                },
                {
                    "v1.payment_attempt_record_entry.canceled", typeof(
                    Events.V1PaymentAttemptRecordEntryCanceledEvent)
                },
                {
                    "v1.payment_attempt_record_entry.capture_initiated", typeof(
                    Events.V1PaymentAttemptRecordEntryCaptureInitiatedEvent)
                },
                {
                    "v1.payment_attempt_record_entry.capture_settled", typeof(
                    Events.V1PaymentAttemptRecordEntryCaptureSettledEvent)
                },
                {
                    "v1.payment_attempt_record_entry.failed", typeof(
                    Events.V1PaymentAttemptRecordEntryFailedEvent)
                },
                {
                    "v1.payment_attempt_record_entry.guaranteed", typeof(
                    Events.V1PaymentAttemptRecordEntryGuaranteedEvent)
                },
                {
                    "v1.payment_attempt_record_entry.initiated", typeof(
                    Events.V1PaymentAttemptRecordEntryInitiatedEvent)
                },
                {
                    "v1.payment_attempt_record_entry.refund_failed", typeof(
                    Events.V1PaymentAttemptRecordEntryRefundFailedEvent)
                },
                {
                    "v1.payment_attempt_record_entry.refund_initiated", typeof(
                    Events.V1PaymentAttemptRecordEntryRefundInitiatedEvent)
                },
                {
                    "v1.payment_attempt_record_entry.refunded", typeof(
                    Events.V1PaymentAttemptRecordEntryRefundedEvent)
                },
                {
                    "v1.payment_intent.amount_capturable_updated", typeof(
                    Events.V1PaymentIntentAmountCapturableUpdatedEvent)
                },
                { "v1.payment_intent.canceled", typeof(Events.V1PaymentIntentCanceledEvent) },
                { "v1.payment_intent.created", typeof(Events.V1PaymentIntentCreatedEvent) },
                {
                    "v1.payment_intent.partially_funded", typeof(
                    Events.V1PaymentIntentPartiallyFundedEvent)
                },
                {
                    "v1.payment_intent.payment_failed", typeof(
                    Events.V1PaymentIntentPaymentFailedEvent)
                },
                {
                    "v1.payment_intent.processing", typeof(
                    Events.V1PaymentIntentProcessingEvent)
                },
                {
                    "v1.payment_intent.requires_action", typeof(
                    Events.V1PaymentIntentRequiresActionEvent)
                },
                {
                    "v1.payment_intent.requires_capture", typeof(
                    Events.V1PaymentIntentRequiresCaptureEvent)
                },
                {
                    "v1.payment_intent.requires_reauthorization", typeof(
                    Events.V1PaymentIntentRequiresReauthorizationEvent)
                },
                { "v1.payment_intent.succeeded", typeof(Events.V1PaymentIntentSucceededEvent) },
                { "v1.payment_link.activated", typeof(Events.V1PaymentLinkActivatedEvent) },
                { "v1.payment_link.created", typeof(Events.V1PaymentLinkCreatedEvent) },
                { "v1.payment_link.deactivated", typeof(Events.V1PaymentLinkDeactivatedEvent) },
                { "v1.payment_link.updated", typeof(Events.V1PaymentLinkUpdatedEvent) },
                {
                    "v1.payment_method.allow_redisplay_changed", typeof(
                    Events.V1PaymentMethodAllowRedisplayChangedEvent)
                },
                { "v1.payment_method.attached", typeof(Events.V1PaymentMethodAttachedEvent) },
                {
                    "v1.payment_method.automatically_updated", typeof(
                    Events.V1PaymentMethodAutomaticallyUpdatedEvent)
                },
                { "v1.payment_method.created", typeof(Events.V1PaymentMethodCreatedEvent) },
                { "v1.payment_method.detached", typeof(Events.V1PaymentMethodDetachedEvent) },
                { "v1.payment_method.updated", typeof(Events.V1PaymentMethodUpdatedEvent) },
                { "v1.payout.canceled", typeof(Events.V1PayoutCanceledEvent) },
                { "v1.payout.created", typeof(Events.V1PayoutCreatedEvent) },
                { "v1.payout.failed", typeof(Events.V1PayoutFailedEvent) },
                { "v1.payout.in_transit", typeof(Events.V1PayoutInTransitEvent) },
                { "v1.payout.paid", typeof(Events.V1PayoutPaidEvent) },
                {
                    "v1.payout.reconciliation_completed", typeof(
                    Events.V1PayoutReconciliationCompletedEvent)
                },
                { "v1.payout.updated", typeof(Events.V1PayoutUpdatedEvent) },
                { "v1.person.address_changed", typeof(Events.V1PersonAddressChangedEvent) },
                { "v1.person.created", typeof(Events.V1PersonCreatedEvent) },
                { "v1.person.deleted", typeof(Events.V1PersonDeletedEvent) },
                { "v1.person.id_number_changed", typeof(Events.V1PersonIdNumberChangedEvent) },
                {
                    "v1.person.relationship_changed", typeof(
                    Events.V1PersonRelationshipChangedEvent)
                },
                {
                    "v1.person.requirements_changed", typeof(
                    Events.V1PersonRequirementsChangedEvent)
                },
                { "v1.person.updated", typeof(Events.V1PersonUpdatedEvent) },
                { "v1.plan.created", typeof(Events.V1PlanCreatedEvent) },
                { "v1.plan.deleted", typeof(Events.V1PlanDeletedEvent) },
                { "v1.plan.updated", typeof(Events.V1PlanUpdatedEvent) },
                { "v1.price.activated", typeof(Events.V1PriceActivatedEvent) },
                { "v1.price.created", typeof(Events.V1PriceCreatedEvent) },
                { "v1.price.deactivated", typeof(Events.V1PriceDeactivatedEvent) },
                { "v1.price.deleted", typeof(Events.V1PriceDeletedEvent) },
                { "v1.price.lookup_key_changed", typeof(Events.V1PriceLookupKeyChangedEvent) },
                {
                    "v1.price.tax_behavior_changed", typeof(
                    Events.V1PriceTaxBehaviorChangedEvent)
                },
                { "v1.price.updated", typeof(Events.V1PriceUpdatedEvent) },
                { "v1.product.activated", typeof(Events.V1ProductActivatedEvent) },
                { "v1.product.created", typeof(Events.V1ProductCreatedEvent) },
                { "v1.product.deactivated", typeof(Events.V1ProductDeactivatedEvent) },
                {
                    "v1.product.default_price_changed", typeof(
                    Events.V1ProductDefaultPriceChangedEvent)
                },
                { "v1.product.deleted", typeof(Events.V1ProductDeletedEvent) },
                { "v1.product.tax_code_changed", typeof(Events.V1ProductTaxCodeChangedEvent) },
                { "v1.product.updated", typeof(Events.V1ProductUpdatedEvent) },
                { "v1.promotion_code.created", typeof(Events.V1PromotionCodeCreatedEvent) },
                {
                    "v1.promotion_code.fully_redeemed", typeof(
                    Events.V1PromotionCodeFullyRedeemedEvent)
                },
                { "v1.promotion_code.updated", typeof(Events.V1PromotionCodeUpdatedEvent) },
                { "v1.quote.accepted", typeof(Events.V1QuoteAcceptedEvent) },
                { "v1.quote.canceled", typeof(Events.V1QuoteCanceledEvent) },
                { "v1.quote.created", typeof(Events.V1QuoteCreatedEvent) },
                { "v1.quote.finalized", typeof(Events.V1QuoteFinalizedEvent) },
                {
                    "v1.radar.early_fraud_warning.actionable_changed", typeof(
                    Events.V1RadarEarlyFraudWarningActionableChangedEvent)
                },
                {
                    "v1.radar.early_fraud_warning.created", typeof(
                    Events.V1RadarEarlyFraudWarningCreatedEvent)
                },
                {
                    "v1.radar.early_fraud_warning.updated", typeof(
                    Events.V1RadarEarlyFraudWarningUpdatedEvent)
                },
                { "v1.refund.canceled", typeof(Events.V1RefundCanceledEvent) },
                { "v1.refund.created", typeof(Events.V1RefundCreatedEvent) },
                { "v1.refund.failed", typeof(Events.V1RefundFailedEvent) },
                { "v1.refund.pending", typeof(Events.V1RefundPendingEvent) },
                { "v1.refund.requires_action", typeof(Events.V1RefundRequiresActionEvent) },
                { "v1.refund.succeeded", typeof(Events.V1RefundSucceededEvent) },
                { "v1.refund.updated", typeof(Events.V1RefundUpdatedEvent) },
                {
                    "v1.reporting.report_type.data_available", typeof(
                    Events.V1ReportingReportTypeDataAvailableEvent)
                },
                {
                    "v1.reserve.hold.release_schedule_changed", typeof(
                    Events.V1ReserveHoldReleaseScheduleChangedEvent)
                },
                {
                    "v1.reserve.plan.percent_changed", typeof(
                    Events.V1ReservePlanPercentChangedEvent)
                },
                { "v1.review.approved", typeof(Events.V1ReviewApprovedEvent) },
                { "v1.review.closed", typeof(Events.V1ReviewClosedEvent) },
                { "v1.review.opened", typeof(Events.V1ReviewOpenedEvent) },
                { "v1.setup_intent.canceled", typeof(Events.V1SetupIntentCanceledEvent) },
                { "v1.setup_intent.created", typeof(Events.V1SetupIntentCreatedEvent) },
                { "v1.setup_intent.processing", typeof(Events.V1SetupIntentProcessingEvent) },
                {
                    "v1.setup_intent.requires_action", typeof(
                    Events.V1SetupIntentRequiresActionEvent)
                },
                {
                    "v1.setup_intent.requires_confirmation", typeof(
                    Events.V1SetupIntentRequiresConfirmationEvent)
                },
                {
                    "v1.setup_intent.requires_payment_method", typeof(
                    Events.V1SetupIntentRequiresPaymentMethodEvent)
                },
                { "v1.setup_intent.setup_failed", typeof(Events.V1SetupIntentSetupFailedEvent) },
                { "v1.setup_intent.succeeded", typeof(Events.V1SetupIntentSucceededEvent) },
                {
                    "v1.sigma.scheduled_query_run.created", typeof(
                    Events.V1SigmaScheduledQueryRunCreatedEvent)
                },
                { "v1.source.canceled", typeof(Events.V1SourceCanceledEvent) },
                { "v1.source.chargeable", typeof(Events.V1SourceChargeableEvent) },
                { "v1.source.consumed", typeof(Events.V1SourceConsumedEvent) },
                { "v1.source.failed", typeof(Events.V1SourceFailedEvent) },
                {
                    "v1.source.mandate_notification.pending", typeof(
                    Events.V1SourceMandateNotificationPendingEvent)
                },
                {
                    "v1.source.mandate_notification.submitted", typeof(
                    Events.V1SourceMandateNotificationSubmittedEvent)
                },
                { "v1.source.mandate_revoked", typeof(Events.V1SourceMandateRevokedEvent) },
                { "v1.source.pending", typeof(Events.V1SourcePendingEvent) },
                {
                    "v1.source.refund_attributes_required", typeof(
                    Events.V1SourceRefundAttributesRequiredEvent)
                },
                {
                    "v1.source.transaction.failed", typeof(
                    Events.V1SourceTransactionFailedEvent)
                },
                {
                    "v1.source.transaction.pending", typeof(
                    Events.V1SourceTransactionPendingEvent)
                },
                {
                    "v1.source.transaction.succeeded", typeof(
                    Events.V1SourceTransactionSucceededEvent)
                },
                {
                    "v1.subscription_schedule.aborted", typeof(
                    Events.V1SubscriptionScheduleAbortedEvent)
                },
                {
                    "v1.subscription_schedule.canceled", typeof(
                    Events.V1SubscriptionScheduleCanceledEvent)
                },
                {
                    "v1.subscription_schedule.completed", typeof(
                    Events.V1SubscriptionScheduleCompletedEvent)
                },
                {
                    "v1.subscription_schedule.created", typeof(
                    Events.V1SubscriptionScheduleCreatedEvent)
                },
                {
                    "v1.subscription_schedule.expiring", typeof(
                    Events.V1SubscriptionScheduleExpiringEvent)
                },
                {
                    "v1.subscription_schedule.phase_added", typeof(
                    Events.V1SubscriptionSchedulePhaseAddedEvent)
                },
                {
                    "v1.subscription_schedule.phase_default_tax_rates_changed", typeof(
                    Events.V1SubscriptionSchedulePhaseDefaultTaxRatesChangedEvent)
                },
                {
                    "v1.subscription_schedule.phase_end_date_changed", typeof(
                    Events.V1SubscriptionSchedulePhaseEndDateChangedEvent)
                },
                {
                    "v1.subscription_schedule.phase_removed", typeof(
                    Events.V1SubscriptionSchedulePhaseRemovedEvent)
                },
                {
                    "v1.subscription_schedule.phase_started", typeof(
                    Events.V1SubscriptionSchedulePhaseStartedEvent)
                },
                {
                    "v1.subscription_schedule.phase_trial_end_changed", typeof(
                    Events.V1SubscriptionSchedulePhaseTrialEndChangedEvent)
                },
                {
                    "v1.subscription_schedule.released", typeof(
                    Events.V1SubscriptionScheduleReleasedEvent)
                },
                {
                    "v1.subscription_schedule.updated", typeof(
                    Events.V1SubscriptionScheduleUpdatedEvent)
                },
                { "v1.tax.settings.active", typeof(Events.V1TaxSettingsActiveEvent) },
                { "v1.tax.settings.pending", typeof(Events.V1TaxSettingsPendingEvent) },
                { "v1.tax.settings.updated", typeof(Events.V1TaxSettingsUpdatedEvent) },
                { "v1.tax_rate.activated", typeof(Events.V1TaxRateActivatedEvent) },
                { "v1.tax_rate.created", typeof(Events.V1TaxRateCreatedEvent) },
                { "v1.tax_rate.deactivated", typeof(Events.V1TaxRateDeactivatedEvent) },
                { "v1.tax_rate.updated", typeof(Events.V1TaxRateUpdatedEvent) },
                {
                    "v1.terminal.reader.action_failed", typeof(
                    Events.V1TerminalReaderActionFailedEvent)
                },
                {
                    "v1.terminal.reader.action_succeeded", typeof(
                    Events.V1TerminalReaderActionSucceededEvent)
                },
                {
                    "v1.terminal.reader.action_updated", typeof(
                    Events.V1TerminalReaderActionUpdatedEvent)
                },
                {
                    "v1.test_helpers.test_clock.advancing", typeof(
                    Events.V1TestHelpersTestClockAdvancingEvent)
                },
                {
                    "v1.test_helpers.test_clock.created", typeof(
                    Events.V1TestHelpersTestClockCreatedEvent)
                },
                {
                    "v1.test_helpers.test_clock.deleted", typeof(
                    Events.V1TestHelpersTestClockDeletedEvent)
                },
                {
                    "v1.test_helpers.test_clock.internal_failure", typeof(
                    Events.V1TestHelpersTestClockInternalFailureEvent)
                },
                {
                    "v1.test_helpers.test_clock.ready", typeof(
                    Events.V1TestHelpersTestClockReadyEvent)
                },
                { "v1.topup.canceled", typeof(Events.V1TopupCanceledEvent) },
                { "v1.topup.created", typeof(Events.V1TopupCreatedEvent) },
                { "v1.topup.failed", typeof(Events.V1TopupFailedEvent) },
                { "v1.topup.reversed", typeof(Events.V1TopupReversedEvent) },
                { "v1.topup.succeeded", typeof(Events.V1TopupSucceededEvent) },
                { "v1.transfer.created", typeof(Events.V1TransferCreatedEvent) },
                { "v1.transfer.reversed", typeof(Events.V1TransferReversedEvent) },
                { "v1.transfer.updated", typeof(Events.V1TransferUpdatedEvent) },
                {
                    "v1.treasury.received_debit.failed", typeof(
                    Events.V1TreasuryReceivedDebitFailedEvent)
                },
                {
                    "v1.treasury.received_debit.succeeded", typeof(
                    Events.V1TreasuryReceivedDebitSucceededEvent)
                },
                {
                    "v2.billing.contract.activated", typeof(
                    Events.V2BillingContractActivatedEvent)
                },
                {
                    "v2.billing.contract.canceled", typeof(
                    Events.V2BillingContractCanceledEvent)
                },
                {
                    "v2.billing.contract.collection_blocked", typeof(
                    Events.V2BillingContractCollectionBlockedEvent)
                },
                {
                    "v2.billing.contract.collection_current", typeof(
                    Events.V2BillingContractCollectionCurrentEvent)
                },
                {
                    "v2.billing.contract.collection_past_due", typeof(
                    Events.V2BillingContractCollectionPastDueEvent)
                },
                {
                    "v2.billing.contract.collection_unpaid", typeof(
                    Events.V2BillingContractCollectionUnpaidEvent)
                },
                { "v2.billing.contract.created", typeof(Events.V2BillingContractCreatedEvent) },
                { "v2.billing.contract.ended", typeof(Events.V2BillingContractEndedEvent) },
                { "v2.billing.contract.updated", typeof(Events.V2BillingContractUpdatedEvent) },
                {
                    "v2.billing.contract_term.created", typeof(
                    Events.V2BillingContractTermCreatedEvent)
                },
                {
                    "v2.billing.contract_term.deleted", typeof(
                    Events.V2BillingContractTermDeletedEvent)
                },
                {
                    "v2.billing.contract_term.pricing_override_ended", typeof(
                    Events.V2BillingContractTermPricingOverrideEndedEvent)
                },
                {
                    "v2.billing.contract_term.pricing_override_started", typeof(
                    Events.V2BillingContractTermPricingOverrideStartedEvent)
                },
                {
                    "v2.billing.contract_term.recurring_price_ended", typeof(
                    Events.V2BillingContractTermRecurringPriceEndedEvent)
                },
                {
                    "v2.billing.contract_term.recurring_price_started", typeof(
                    Events.V2BillingContractTermRecurringPriceStartedEvent)
                },
                {
                    "v2.billing.contract_term.scheduled_fee_service_period_ended", typeof(
                    Events.V2BillingContractTermScheduledFeeServicePeriodEndedEvent)
                },
                {
                    "v2.billing.contract_term.scheduled_fee_service_period_started", typeof(
                    Events.V2BillingContractTermScheduledFeeServicePeriodStartedEvent)
                },
                {
                    "v2.billing.contract_term.updated", typeof(
                    Events.V2BillingContractTermUpdatedEvent)
                },
                {
                    "v2.billing.license_fee.created", typeof(
                    Events.V2BillingLicenseFeeCreatedEvent)
                },
                {
                    "v2.billing.license_fee.updated", typeof(
                    Events.V2BillingLicenseFeeUpdatedEvent)
                },
                {
                    "v2.billing.license_fee_version.created", typeof(
                    Events.V2BillingLicenseFeeVersionCreatedEvent)
                },
                {
                    "v2.billing.licensed_item.created", typeof(
                    Events.V2BillingLicensedItemCreatedEvent)
                },
                {
                    "v2.billing.licensed_item.updated", typeof(
                    Events.V2BillingLicensedItemUpdatedEvent)
                },
                {
                    "v2.billing.metered_item.created", typeof(
                    Events.V2BillingMeteredItemCreatedEvent)
                },
                {
                    "v2.billing.metered_item.updated", typeof(
                    Events.V2BillingMeteredItemUpdatedEvent)
                },
                {
                    "v2.billing.pricing_plan.created", typeof(
                    Events.V2BillingPricingPlanCreatedEvent)
                },
                {
                    "v2.billing.pricing_plan.updated", typeof(
                    Events.V2BillingPricingPlanUpdatedEvent)
                },
                {
                    "v2.billing.pricing_plan_component.created", typeof(
                    Events.V2BillingPricingPlanComponentCreatedEvent)
                },
                {
                    "v2.billing.pricing_plan_component.updated", typeof(
                    Events.V2BillingPricingPlanComponentUpdatedEvent)
                },
                {
                    "v2.billing.pricing_plan_subscription.collection_awaiting_customer_action", typeof(
                    Events.V2BillingPricingPlanSubscriptionCollectionAwaitingCustomerActionEvent)
                },
                {
                    "v2.billing.pricing_plan_subscription.collection_current", typeof(
                    Events.V2BillingPricingPlanSubscriptionCollectionCurrentEvent)
                },
                {
                    "v2.billing.pricing_plan_subscription.collection_past_due", typeof(
                    Events.V2BillingPricingPlanSubscriptionCollectionPastDueEvent)
                },
                {
                    "v2.billing.pricing_plan_subscription.collection_paused", typeof(
                    Events.V2BillingPricingPlanSubscriptionCollectionPausedEvent)
                },
                {
                    "v2.billing.pricing_plan_subscription.collection_unpaid", typeof(
                    Events.V2BillingPricingPlanSubscriptionCollectionUnpaidEvent)
                },
                {
                    "v2.billing.pricing_plan_subscription.servicing_activated", typeof(
                    Events.V2BillingPricingPlanSubscriptionServicingActivatedEvent)
                },
                {
                    "v2.billing.pricing_plan_subscription.servicing_canceled", typeof(
                    Events.V2BillingPricingPlanSubscriptionServicingCanceledEvent)
                },
                {
                    "v2.billing.pricing_plan_subscription.servicing_paused", typeof(
                    Events.V2BillingPricingPlanSubscriptionServicingPausedEvent)
                },
                {
                    "v2.billing.pricing_plan_version.created", typeof(
                    Events.V2BillingPricingPlanVersionCreatedEvent)
                },
                { "v2.billing.rate_card.created", typeof(Events.V2BillingRateCardCreatedEvent) },
                { "v2.billing.rate_card.updated", typeof(Events.V2BillingRateCardUpdatedEvent) },
                {
                    "v2.billing.rate_card_custom_pricing_unit_overage_rate.created", typeof(
                    Events.V2BillingRateCardCustomPricingUnitOverageRateCreatedEvent)
                },
                {
                    "v2.billing.rate_card_rate.created", typeof(
                    Events.V2BillingRateCardRateCreatedEvent)
                },
                {
                    "v2.billing.rate_card_subscription.activated", typeof(
                    Events.V2BillingRateCardSubscriptionActivatedEvent)
                },
                {
                    "v2.billing.rate_card_subscription.canceled", typeof(
                    Events.V2BillingRateCardSubscriptionCanceledEvent)
                },
                {
                    "v2.billing.rate_card_subscription.collection_awaiting_customer_action", typeof(
                    Events.V2BillingRateCardSubscriptionCollectionAwaitingCustomerActionEvent)
                },
                {
                    "v2.billing.rate_card_subscription.collection_current", typeof(
                    Events.V2BillingRateCardSubscriptionCollectionCurrentEvent)
                },
                {
                    "v2.billing.rate_card_subscription.collection_past_due", typeof(
                    Events.V2BillingRateCardSubscriptionCollectionPastDueEvent)
                },
                {
                    "v2.billing.rate_card_subscription.collection_paused", typeof(
                    Events.V2BillingRateCardSubscriptionCollectionPausedEvent)
                },
                {
                    "v2.billing.rate_card_subscription.collection_unpaid", typeof(
                    Events.V2BillingRateCardSubscriptionCollectionUnpaidEvent)
                },
                {
                    "v2.billing.rate_card_subscription.servicing_activated", typeof(
                    Events.V2BillingRateCardSubscriptionServicingActivatedEvent)
                },
                {
                    "v2.billing.rate_card_subscription.servicing_canceled", typeof(
                    Events.V2BillingRateCardSubscriptionServicingCanceledEvent)
                },
                {
                    "v2.billing.rate_card_subscription.servicing_paused", typeof(
                    Events.V2BillingRateCardSubscriptionServicingPausedEvent)
                },
                {
                    "v2.billing.rate_card_version.created", typeof(
                    Events.V2BillingRateCardVersionCreatedEvent)
                },
                {
                    "v2.commerce.product_catalog.imports.failed", typeof(
                    Events.V2CommerceProductCatalogImportsFailedEvent)
                },
                {
                    "v2.commerce.product_catalog.imports.processing", typeof(
                    Events.V2CommerceProductCatalogImportsProcessingEvent)
                },
                {
                    "v2.commerce.product_catalog.imports.succeeded", typeof(
                    Events.V2CommerceProductCatalogImportsSucceededEvent)
                },
                {
                    "v2.commerce.product_catalog.imports.succeeded_with_errors", typeof(
                    Events.V2CommerceProductCatalogImportsSucceededWithErrorsEvent)
                },
                { "v2.core.account.closed", typeof(Events.V2CoreAccountClosedEvent) },
                { "v2.core.account.connected", typeof(Events.V2CoreAccountConnectedEvent) },
                { "v2.core.account.created", typeof(Events.V2CoreAccountCreatedEvent) },
                {
                    "v2.core.account.disconnected", typeof(
                    Events.V2CoreAccountDisconnectedEvent)
                },
                { "v2.core.account.updated", typeof(Events.V2CoreAccountUpdatedEvent) },
                {
                    "v2.core.account[configuration.card_creator].capability_status_updated", typeof(
                    Events.V2CoreAccountIncludingConfigurationCardCreatorCapabilityStatusUpdatedEvent)
                },
                {
                    "v2.core.account[configuration.card_creator].updated", typeof(
                    Events.V2CoreAccountIncludingConfigurationCardCreatorUpdatedEvent)
                },
                {
                    "v2.core.account[configuration.customer].capability_status_updated", typeof(
                    Events.V2CoreAccountIncludingConfigurationCustomerCapabilityStatusUpdatedEvent)
                },
                {
                    "v2.core.account[configuration.customer].updated", typeof(
                    Events.V2CoreAccountIncludingConfigurationCustomerUpdatedEvent)
                },
                {
                    "v2.core.account[configuration.merchant].capability_status_updated", typeof(
                    Events.V2CoreAccountIncludingConfigurationMerchantCapabilityStatusUpdatedEvent)
                },
                {
                    "v2.core.account[configuration.merchant].updated", typeof(
                    Events.V2CoreAccountIncludingConfigurationMerchantUpdatedEvent)
                },
                {
                    "v2.core.account[configuration.money_manager].capability_status_updated", typeof(
                    Events.V2CoreAccountIncludingConfigurationMoneyManagerCapabilityStatusUpdatedEvent)
                },
                {
                    "v2.core.account[configuration.money_manager].updated", typeof(
                    Events.V2CoreAccountIncludingConfigurationMoneyManagerUpdatedEvent)
                },
                {
                    "v2.core.account[configuration.recipient].capability_status_updated", typeof(
                    Events.V2CoreAccountIncludingConfigurationRecipientCapabilityStatusUpdatedEvent)
                },
                {
                    "v2.core.account[configuration.recipient].updated", typeof(
                    Events.V2CoreAccountIncludingConfigurationRecipientUpdatedEvent)
                },
                {
                    "v2.core.account[defaults].updated", typeof(
                    Events.V2CoreAccountIncludingDefaultsUpdatedEvent)
                },
                {
                    "v2.core.account[future_requirements].updated", typeof(
                    Events.V2CoreAccountIncludingFutureRequirementsUpdatedEvent)
                },
                {
                    "v2.core.account[identity].updated", typeof(
                    Events.V2CoreAccountIncludingIdentityUpdatedEvent)
                },
                {
                    "v2.core.account[requirements].updated", typeof(
                    Events.V2CoreAccountIncludingRequirementsUpdatedEvent)
                },
                {
                    "v2.core.account_link.returned", typeof(
                    Events.V2CoreAccountLinkReturnedEvent)
                },
                {
                    "v2.core.account_merge.created", typeof(
                    Events.V2CoreAccountMergeCreatedEvent)
                },
                { "v2.core.account_merge.failed", typeof(Events.V2CoreAccountMergeFailedEvent) },
                {
                    "v2.core.account_merge.pending", typeof(
                    Events.V2CoreAccountMergePendingEvent)
                },
                {
                    "v2.core.account_merge.reverted", typeof(
                    Events.V2CoreAccountMergeRevertedEvent)
                },
                {
                    "v2.core.account_merge.succeeded", typeof(
                    Events.V2CoreAccountMergeSucceededEvent)
                },
                {
                    "v2.core.account_merge.updated", typeof(
                    Events.V2CoreAccountMergeUpdatedEvent)
                },
                {
                    "v2.core.account_person.created", typeof(
                    Events.V2CoreAccountPersonCreatedEvent)
                },
                {
                    "v2.core.account_person.deleted", typeof(
                    Events.V2CoreAccountPersonDeletedEvent)
                },
                {
                    "v2.core.account_person.updated", typeof(
                    Events.V2CoreAccountPersonUpdatedEvent)
                },
                {
                    "v2.core.account_signals.fraudulent_website_ready", typeof(
                    Events.V2CoreAccountSignalsFraudulentWebsiteReadyEvent)
                },
                {
                    "v2.core.approval_request.approved", typeof(
                    Events.V2CoreApprovalRequestApprovedEvent)
                },
                {
                    "v2.core.approval_request.canceled", typeof(
                    Events.V2CoreApprovalRequestCanceledEvent)
                },
                {
                    "v2.core.approval_request.created", typeof(
                    Events.V2CoreApprovalRequestCreatedEvent)
                },
                {
                    "v2.core.approval_request.expired", typeof(
                    Events.V2CoreApprovalRequestExpiredEvent)
                },
                {
                    "v2.core.approval_request.failed", typeof(
                    Events.V2CoreApprovalRequestFailedEvent)
                },
                {
                    "v2.core.approval_request.rejected", typeof(
                    Events.V2CoreApprovalRequestRejectedEvent)
                },
                {
                    "v2.core.approval_request.succeeded", typeof(
                    Events.V2CoreApprovalRequestSucceededEvent)
                },
                {
                    "v2.core.batch_job.batch_failed", typeof(
                    Events.V2CoreBatchJobBatchFailedEvent)
                },
                { "v2.core.batch_job.canceled", typeof(Events.V2CoreBatchJobCanceledEvent) },
                { "v2.core.batch_job.completed", typeof(Events.V2CoreBatchJobCompletedEvent) },
                { "v2.core.batch_job.created", typeof(Events.V2CoreBatchJobCreatedEvent) },
                {
                    "v2.core.batch_job.ready_for_upload", typeof(
                    Events.V2CoreBatchJobReadyForUploadEvent)
                },
                { "v2.core.batch_job.timeout", typeof(Events.V2CoreBatchJobTimeoutEvent) },
                { "v2.core.batch_job.updated", typeof(Events.V2CoreBatchJobUpdatedEvent) },
                {
                    "v2.core.batch_job.upload_timeout", typeof(
                    Events.V2CoreBatchJobUploadTimeoutEvent)
                },
                { "v2.core.batch_job.validating", typeof(Events.V2CoreBatchJobValidatingEvent) },
                {
                    "v2.core.batch_job.validation_failed", typeof(
                    Events.V2CoreBatchJobValidationFailedEvent)
                },
                {
                    "v2.core.claimable_sandbox.claimed", typeof(
                    Events.V2CoreClaimableSandboxClaimedEvent)
                },
                {
                    "v2.core.claimable_sandbox.created", typeof(
                    Events.V2CoreClaimableSandboxCreatedEvent)
                },
                {
                    "v2.core.claimable_sandbox.expired", typeof(
                    Events.V2CoreClaimableSandboxExpiredEvent)
                },
                {
                    "v2.core.claimable_sandbox.expiring", typeof(
                    Events.V2CoreClaimableSandboxExpiringEvent)
                },
                {
                    "v2.core.claimable_sandbox.updated", typeof(
                    Events.V2CoreClaimableSandboxUpdatedEvent)
                },
                {
                    "v2.core.event_destination.ping", typeof(
                    Events.V2CoreEventDestinationPingEvent)
                },
                {
                    "v2.core.health.api_error.firing", typeof(
                    Events.V2CoreHealthApiErrorFiringEvent)
                },
                {
                    "v2.core.health.api_error.resolved", typeof(
                    Events.V2CoreHealthApiErrorResolvedEvent)
                },
                {
                    "v2.core.health.api_latency.firing", typeof(
                    Events.V2CoreHealthApiLatencyFiringEvent)
                },
                {
                    "v2.core.health.api_latency.resolved", typeof(
                    Events.V2CoreHealthApiLatencyResolvedEvent)
                },
                {
                    "v2.core.health.authorization_rate_drop.firing", typeof(
                    Events.V2CoreHealthAuthorizationRateDropFiringEvent)
                },
                {
                    "v2.core.health.authorization_rate_drop.resolved", typeof(
                    Events.V2CoreHealthAuthorizationRateDropResolvedEvent)
                },
                {
                    "v2.core.health.custom_payment_method_adapter_degraded.firing", typeof(
                    Events.V2CoreHealthCustomPaymentMethodAdapterDegradedFiringEvent)
                },
                {
                    "v2.core.health.custom_payment_method_adapter_degraded.resolved", typeof(
                    Events.V2CoreHealthCustomPaymentMethodAdapterDegradedResolvedEvent)
                },
                {
                    "v2.core.health.elements_error.firing", typeof(
                    Events.V2CoreHealthElementsErrorFiringEvent)
                },
                {
                    "v2.core.health.elements_error.resolved", typeof(
                    Events.V2CoreHealthElementsErrorResolvedEvent)
                },
                {
                    "v2.core.health.event_generation_failure.resolved", typeof(
                    Events.V2CoreHealthEventGenerationFailureResolvedEvent)
                },
                {
                    "v2.core.health.fraud_rate.increased", typeof(
                    Events.V2CoreHealthFraudRateIncreasedEvent)
                },
                {
                    "v2.core.health.invoice_count_dropped.firing", typeof(
                    Events.V2CoreHealthInvoiceCountDroppedFiringEvent)
                },
                {
                    "v2.core.health.invoice_count_dropped.resolved", typeof(
                    Events.V2CoreHealthInvoiceCountDroppedResolvedEvent)
                },
                {
                    "v2.core.health.issuing_authorization_request_errors.firing", typeof(
                    Events.V2CoreHealthIssuingAuthorizationRequestErrorsFiringEvent)
                },
                {
                    "v2.core.health.issuing_authorization_request_errors.resolved", typeof(
                    Events.V2CoreHealthIssuingAuthorizationRequestErrorsResolvedEvent)
                },
                {
                    "v2.core.health.issuing_authorization_request_timeout.firing", typeof(
                    Events.V2CoreHealthIssuingAuthorizationRequestTimeoutFiringEvent)
                },
                {
                    "v2.core.health.issuing_authorization_request_timeout.resolved", typeof(
                    Events.V2CoreHealthIssuingAuthorizationRequestTimeoutResolvedEvent)
                },
                {
                    "v2.core.health.meter_event_summaries_delayed.firing", typeof(
                    Events.V2CoreHealthMeterEventSummariesDelayedFiringEvent)
                },
                {
                    "v2.core.health.meter_event_summaries_delayed.resolved", typeof(
                    Events.V2CoreHealthMeterEventSummariesDelayedResolvedEvent)
                },
                {
                    "v2.core.health.metronome_notification_latency.firing", typeof(
                    Events.V2CoreHealthMetronomeNotificationLatencyFiringEvent)
                },
                {
                    "v2.core.health.metronome_notification_latency.resolved", typeof(
                    Events.V2CoreHealthMetronomeNotificationLatencyResolvedEvent)
                },
                {
                    "v2.core.health.payment_method_error.firing", typeof(
                    Events.V2CoreHealthPaymentMethodErrorFiringEvent)
                },
                {
                    "v2.core.health.payment_method_error.resolved", typeof(
                    Events.V2CoreHealthPaymentMethodErrorResolvedEvent)
                },
                {
                    "v2.core.health.payment_method_maintenance_window.rescheduled", typeof(
                    Events.V2CoreHealthPaymentMethodMaintenanceWindowRescheduledEvent)
                },
                {
                    "v2.core.health.payment_method_maintenance_window.scheduled", typeof(
                    Events.V2CoreHealthPaymentMethodMaintenanceWindowScheduledEvent)
                },
                {
                    "v2.core.health.sepa_debit_delayed.firing", typeof(
                    Events.V2CoreHealthSepaDebitDelayedFiringEvent)
                },
                {
                    "v2.core.health.sepa_debit_delayed.resolved", typeof(
                    Events.V2CoreHealthSepaDebitDelayedResolvedEvent)
                },
                {
                    "v2.core.health.traffic_volume_drop.firing", typeof(
                    Events.V2CoreHealthTrafficVolumeDropFiringEvent)
                },
                {
                    "v2.core.health.traffic_volume_drop.resolved", typeof(
                    Events.V2CoreHealthTrafficVolumeDropResolvedEvent)
                },
                {
                    "v2.core.health.webhook_latency.firing", typeof(
                    Events.V2CoreHealthWebhookLatencyFiringEvent)
                },
                {
                    "v2.core.health.webhook_latency.resolved", typeof(
                    Events.V2CoreHealthWebhookLatencyResolvedEvent)
                },
                {
                    "v2.core.vault.network_token.activated", typeof(
                    Events.V2CoreVaultNetworkTokenActivatedEvent)
                },
                {
                    "v2.core.vault.network_token.authorization_requirements_changed", typeof(
                    Events.V2CoreVaultNetworkTokenAuthorizationRequirementsChangedEvent)
                },
                {
                    "v2.core.vault.network_token.deactivated", typeof(
                    Events.V2CoreVaultNetworkTokenDeactivatedEvent)
                },
                {
                    "v2.core.vault.network_token.details_updated", typeof(
                    Events.V2CoreVaultNetworkTokenDetailsUpdatedEvent)
                },
                {
                    "v2.core.vault.network_token.suspended", typeof(
                    Events.V2CoreVaultNetworkTokenSuspendedEvent)
                },
                {
                    "v2.core.vault.network_token.underlying_card_updated", typeof(
                    Events.V2CoreVaultNetworkTokenUnderlyingCardUpdatedEvent)
                },
                {
                    "v2.core.vault.outbound_route.created", typeof(
                    Events.V2CoreVaultOutboundRouteCreatedEvent)
                },
                {
                    "v2.core.vault.outbound_route.deleted", typeof(
                    Events.V2CoreVaultOutboundRouteDeletedEvent)
                },
                {
                    "v2.core.vault.outbound_route.updated", typeof(
                    Events.V2CoreVaultOutboundRouteUpdatedEvent)
                },
                { "v2.data.query_run.created", typeof(Events.V2DataQueryRunCreatedEvent) },
                { "v2.data.query_run.failed", typeof(Events.V2DataQueryRunFailedEvent) },
                { "v2.data.query_run.succeeded", typeof(Events.V2DataQueryRunSucceededEvent) },
                { "v2.data.query_run.updated", typeof(Events.V2DataQueryRunUpdatedEvent) },
                { "v2.data.report_run.created", typeof(Events.V2DataReportRunCreatedEvent) },
                { "v2.data.report_run.failed", typeof(Events.V2DataReportRunFailedEvent) },
                { "v2.data.report_run.succeeded", typeof(Events.V2DataReportRunSucceededEvent) },
                { "v2.data.report_run.updated", typeof(Events.V2DataReportRunUpdatedEvent) },
                {
                    "v2.data.reporting.query_run.created", typeof(
                    Events.V2DataReportingQueryRunCreatedEvent)
                },
                {
                    "v2.data.reporting.query_run.failed", typeof(
                    Events.V2DataReportingQueryRunFailedEvent)
                },
                {
                    "v2.data.reporting.query_run.succeeded", typeof(
                    Events.V2DataReportingQueryRunSucceededEvent)
                },
                {
                    "v2.data.reporting.query_run.updated", typeof(
                    Events.V2DataReportingQueryRunUpdatedEvent)
                },
                {
                    "v2.extend.extension_run.failed", typeof(
                    Events.V2ExtendExtensionRunFailedEvent)
                },
                {
                    "v2.extend.object_definition.created", typeof(
                    Events.V2ExtendObjectDefinitionCreatedEvent)
                },
                {
                    "v2.extend.object_definition_version.created", typeof(
                    Events.V2ExtendObjectDefinitionVersionCreatedEvent)
                },
                {
                    "v2.extend.workflow_run.failed", typeof(
                    Events.V2ExtendWorkflowRunFailedEvent)
                },
                {
                    "v2.extend.workflow_run.started", typeof(
                    Events.V2ExtendWorkflowRunStartedEvent)
                },
                {
                    "v2.extend.workflow_run.succeeded", typeof(
                    Events.V2ExtendWorkflowRunSucceededEvent)
                },
                { "v2.iam.api_key.created", typeof(Events.V2IamApiKeyCreatedEvent) },
                {
                    "v2.iam.api_key.default_secret_revealed", typeof(
                    Events.V2IamApiKeyDefaultSecretRevealedEvent)
                },
                { "v2.iam.api_key.expired", typeof(Events.V2IamApiKeyExpiredEvent) },
                {
                    "v2.iam.api_key.permissions_updated", typeof(
                    Events.V2IamApiKeyPermissionsUpdatedEvent)
                },
                { "v2.iam.api_key.rotated", typeof(Events.V2IamApiKeyRotatedEvent) },
                { "v2.iam.api_key.updated", typeof(Events.V2IamApiKeyUpdatedEvent) },
                {
                    "v2.iam.stripe_access_grant.approved", typeof(
                    Events.V2IamStripeAccessGrantApprovedEvent)
                },
                {
                    "v2.iam.stripe_access_grant.canceled", typeof(
                    Events.V2IamStripeAccessGrantCanceledEvent)
                },
                {
                    "v2.iam.stripe_access_grant.denied", typeof(
                    Events.V2IamStripeAccessGrantDeniedEvent)
                },
                {
                    "v2.iam.stripe_access_grant.removed", typeof(
                    Events.V2IamStripeAccessGrantRemovedEvent)
                },
                {
                    "v2.iam.stripe_access_grant.requested", typeof(
                    Events.V2IamStripeAccessGrantRequestedEvent)
                },
                {
                    "v2.iam.stripe_access_grant.updated", typeof(
                    Events.V2IamStripeAccessGrantUpdatedEvent)
                },
                {
                    "v2.money_management.adjustment.created", typeof(
                    Events.V2MoneyManagementAdjustmentCreatedEvent)
                },
                {
                    "v2.money_management.debit_dispute.failed", typeof(
                    Events.V2MoneyManagementDebitDisputeFailedEvent)
                },
                {
                    "v2.money_management.debit_dispute.submitted", typeof(
                    Events.V2MoneyManagementDebitDisputeSubmittedEvent)
                },
                {
                    "v2.money_management.debit_dispute.succeeded", typeof(
                    Events.V2MoneyManagementDebitDisputeSucceededEvent)
                },
                {
                    "v2.money_management.dispute.created", typeof(
                    Events.V2MoneyManagementDisputeCreatedEvent)
                },
                {
                    "v2.money_management.dispute.lost", typeof(
                    Events.V2MoneyManagementDisputeLostEvent)
                },
                {
                    "v2.money_management.dispute.updated", typeof(
                    Events.V2MoneyManagementDisputeUpdatedEvent)
                },
                {
                    "v2.money_management.dispute.won", typeof(
                    Events.V2MoneyManagementDisputeWonEvent)
                },
                {
                    "v2.money_management.dispute_adjustment.created", typeof(
                    Events.V2MoneyManagementDisputeAdjustmentCreatedEvent)
                },
                {
                    "v2.money_management.earned_credit.succeeded", typeof(
                    Events.V2MoneyManagementEarnedCreditSucceededEvent)
                },
                {
                    "v2.money_management.financial_account.created", typeof(
                    Events.V2MoneyManagementFinancialAccountCreatedEvent)
                },
                {
                    "v2.money_management.financial_account.updated", typeof(
                    Events.V2MoneyManagementFinancialAccountUpdatedEvent)
                },
                {
                    "v2.money_management.financial_account.wallet_export.completed", typeof(
                    Events.V2MoneyManagementFinancialAccountWalletExportCompletedEvent)
                },
                {
                    "v2.money_management.financial_account.wallet_export.pending", typeof(
                    Events.V2MoneyManagementFinancialAccountWalletExportPendingEvent)
                },
                {
                    "v2.money_management.financial_account.wallet_export.ready", typeof(
                    Events.V2MoneyManagementFinancialAccountWalletExportReadyEvent)
                },
                {
                    "v2.money_management.financial_account_statement.created", typeof(
                    Events.V2MoneyManagementFinancialAccountStatementCreatedEvent)
                },
                {
                    "v2.money_management.financial_account_statement.restated", typeof(
                    Events.V2MoneyManagementFinancialAccountStatementRestatedEvent)
                },
                {
                    "v2.money_management.financial_address.activated", typeof(
                    Events.V2MoneyManagementFinancialAddressActivatedEvent)
                },
                {
                    "v2.money_management.financial_address.failed", typeof(
                    Events.V2MoneyManagementFinancialAddressFailedEvent)
                },
                {
                    "v2.money_management.funding_intent.canceled", typeof(
                    Events.V2MoneyManagementFundingIntentCanceledEvent)
                },
                {
                    "v2.money_management.funding_intent.created", typeof(
                    Events.V2MoneyManagementFundingIntentCreatedEvent)
                },
                {
                    "v2.money_management.funding_intent.processing", typeof(
                    Events.V2MoneyManagementFundingIntentProcessingEvent)
                },
                {
                    "v2.money_management.funding_intent.requires_action", typeof(
                    Events.V2MoneyManagementFundingIntentRequiresActionEvent)
                },
                {
                    "v2.money_management.funding_intent.requires_confirmation", typeof(
                    Events.V2MoneyManagementFundingIntentRequiresConfirmationEvent)
                },
                {
                    "v2.money_management.funding_intent.succeeded", typeof(
                    Events.V2MoneyManagementFundingIntentSucceededEvent)
                },
                {
                    "v2.money_management.funding_intent.updated", typeof(
                    Events.V2MoneyManagementFundingIntentUpdatedEvent)
                },
                {
                    "v2.money_management.funding_intent.validating", typeof(
                    Events.V2MoneyManagementFundingIntentValidatingEvent)
                },
                {
                    "v2.money_management.inbound_funding.available", typeof(
                    Events.V2MoneyManagementInboundFundingAvailableEvent)
                },
                {
                    "v2.money_management.inbound_funding.check_failed", typeof(
                    Events.V2MoneyManagementInboundFundingCheckFailedEvent)
                },
                {
                    "v2.money_management.inbound_funding.check_processing", typeof(
                    Events.V2MoneyManagementInboundFundingCheckProcessingEvent)
                },
                {
                    "v2.money_management.inbound_funding.check_queued", typeof(
                    Events.V2MoneyManagementInboundFundingCheckQueuedEvent)
                },
                {
                    "v2.money_management.inbound_funding.check_returned", typeof(
                    Events.V2MoneyManagementInboundFundingCheckReturnedEvent)
                },
                {
                    "v2.money_management.inbound_funding.check_succeeded", typeof(
                    Events.V2MoneyManagementInboundFundingCheckSucceededEvent)
                },
                {
                    "v2.money_management.inbound_funding.created", typeof(
                    Events.V2MoneyManagementInboundFundingCreatedEvent)
                },
                {
                    "v2.money_management.inbound_funding.updated", typeof(
                    Events.V2MoneyManagementInboundFundingUpdatedEvent)
                },
                {
                    "v2.money_management.inbound_transfer.available", typeof(
                    Events.V2MoneyManagementInboundTransferAvailableEvent)
                },
                {
                    "v2.money_management.inbound_transfer.bank_debit_failed", typeof(
                    Events.V2MoneyManagementInboundTransferBankDebitFailedEvent)
                },
                {
                    "v2.money_management.inbound_transfer.bank_debit_processing", typeof(
                    Events.V2MoneyManagementInboundTransferBankDebitProcessingEvent)
                },
                {
                    "v2.money_management.inbound_transfer.bank_debit_queued", typeof(
                    Events.V2MoneyManagementInboundTransferBankDebitQueuedEvent)
                },
                {
                    "v2.money_management.inbound_transfer.bank_debit_returned", typeof(
                    Events.V2MoneyManagementInboundTransferBankDebitReturnedEvent)
                },
                {
                    "v2.money_management.inbound_transfer.bank_debit_succeeded", typeof(
                    Events.V2MoneyManagementInboundTransferBankDebitSucceededEvent)
                },
                {
                    "v2.money_management.inbound_transfer_mandate.activated", typeof(
                    Events.V2MoneyManagementInboundTransferMandateActivatedEvent)
                },
                {
                    "v2.money_management.inbound_transfer_mandate.created", typeof(
                    Events.V2MoneyManagementInboundTransferMandateCreatedEvent)
                },
                {
                    "v2.money_management.inbound_transfer_mandate.expired", typeof(
                    Events.V2MoneyManagementInboundTransferMandateExpiredEvent)
                },
                {
                    "v2.money_management.inbound_transfer_mandate.refused", typeof(
                    Events.V2MoneyManagementInboundTransferMandateRefusedEvent)
                },
                {
                    "v2.money_management.inbound_transfer_mandate.revoked", typeof(
                    Events.V2MoneyManagementInboundTransferMandateRevokedEvent)
                },
                {
                    "v2.money_management.outbound_payment.canceled", typeof(
                    Events.V2MoneyManagementOutboundPaymentCanceledEvent)
                },
                {
                    "v2.money_management.outbound_payment.created", typeof(
                    Events.V2MoneyManagementOutboundPaymentCreatedEvent)
                },
                {
                    "v2.money_management.outbound_payment.failed", typeof(
                    Events.V2MoneyManagementOutboundPaymentFailedEvent)
                },
                {
                    "v2.money_management.outbound_payment.posted", typeof(
                    Events.V2MoneyManagementOutboundPaymentPostedEvent)
                },
                {
                    "v2.money_management.outbound_payment.returned", typeof(
                    Events.V2MoneyManagementOutboundPaymentReturnedEvent)
                },
                {
                    "v2.money_management.outbound_payment.under_review", typeof(
                    Events.V2MoneyManagementOutboundPaymentUnderReviewEvent)
                },
                {
                    "v2.money_management.outbound_payment.updated", typeof(
                    Events.V2MoneyManagementOutboundPaymentUpdatedEvent)
                },
                {
                    "v2.money_management.outbound_transfer.canceled", typeof(
                    Events.V2MoneyManagementOutboundTransferCanceledEvent)
                },
                {
                    "v2.money_management.outbound_transfer.created", typeof(
                    Events.V2MoneyManagementOutboundTransferCreatedEvent)
                },
                {
                    "v2.money_management.outbound_transfer.failed", typeof(
                    Events.V2MoneyManagementOutboundTransferFailedEvent)
                },
                {
                    "v2.money_management.outbound_transfer.posted", typeof(
                    Events.V2MoneyManagementOutboundTransferPostedEvent)
                },
                {
                    "v2.money_management.outbound_transfer.returned", typeof(
                    Events.V2MoneyManagementOutboundTransferReturnedEvent)
                },
                {
                    "v2.money_management.outbound_transfer.under_review", typeof(
                    Events.V2MoneyManagementOutboundTransferUnderReviewEvent)
                },
                {
                    "v2.money_management.outbound_transfer.updated", typeof(
                    Events.V2MoneyManagementOutboundTransferUpdatedEvent)
                },
                {
                    "v2.money_management.payout_intent.canceled", typeof(
                    Events.V2MoneyManagementPayoutIntentCanceledEvent)
                },
                {
                    "v2.money_management.payout_intent.created", typeof(
                    Events.V2MoneyManagementPayoutIntentCreatedEvent)
                },
                {
                    "v2.money_management.payout_intent.pending", typeof(
                    Events.V2MoneyManagementPayoutIntentPendingEvent)
                },
                {
                    "v2.money_management.payout_intent.posted", typeof(
                    Events.V2MoneyManagementPayoutIntentPostedEvent)
                },
                {
                    "v2.money_management.payout_intent.processing", typeof(
                    Events.V2MoneyManagementPayoutIntentProcessingEvent)
                },
                {
                    "v2.money_management.payout_intent.requires_action", typeof(
                    Events.V2MoneyManagementPayoutIntentRequiresActionEvent)
                },
                {
                    "v2.money_management.payout_intent.updated", typeof(
                    Events.V2MoneyManagementPayoutIntentUpdatedEvent)
                },
                {
                    "v2.money_management.payout_method.created", typeof(
                    Events.V2MoneyManagementPayoutMethodCreatedEvent)
                },
                {
                    "v2.money_management.payout_method.updated", typeof(
                    Events.V2MoneyManagementPayoutMethodUpdatedEvent)
                },
                {
                    "v2.money_management.received_credit.available", typeof(
                    Events.V2MoneyManagementReceivedCreditAvailableEvent)
                },
                {
                    "v2.money_management.received_credit.failed", typeof(
                    Events.V2MoneyManagementReceivedCreditFailedEvent)
                },
                {
                    "v2.money_management.received_credit.returned", typeof(
                    Events.V2MoneyManagementReceivedCreditReturnedEvent)
                },
                {
                    "v2.money_management.received_credit.succeeded", typeof(
                    Events.V2MoneyManagementReceivedCreditSucceededEvent)
                },
                {
                    "v2.money_management.received_debit.canceled", typeof(
                    Events.V2MoneyManagementReceivedDebitCanceledEvent)
                },
                {
                    "v2.money_management.received_debit.created", typeof(
                    Events.V2MoneyManagementReceivedDebitCreatedEvent)
                },
                {
                    "v2.money_management.received_debit.failed", typeof(
                    Events.V2MoneyManagementReceivedDebitFailedEvent)
                },
                {
                    "v2.money_management.received_debit.pending", typeof(
                    Events.V2MoneyManagementReceivedDebitPendingEvent)
                },
                {
                    "v2.money_management.received_debit.scheduled", typeof(
                    Events.V2MoneyManagementReceivedDebitScheduledEvent)
                },
                {
                    "v2.money_management.received_debit.succeeded", typeof(
                    Events.V2MoneyManagementReceivedDebitSucceededEvent)
                },
                {
                    "v2.money_management.received_debit.updated", typeof(
                    Events.V2MoneyManagementReceivedDebitUpdatedEvent)
                },
                {
                    "v2.money_management.received_debit_mandate.canceled", typeof(
                    Events.V2MoneyManagementReceivedDebitMandateCanceledEvent)
                },
                {
                    "v2.money_management.received_debit_mandate.created", typeof(
                    Events.V2MoneyManagementReceivedDebitMandateCreatedEvent)
                },
                {
                    "v2.money_management.received_debit_mandate.expired", typeof(
                    Events.V2MoneyManagementReceivedDebitMandateExpiredEvent)
                },
                {
                    "v2.money_management.received_debit_mandate.pending_cancellation", typeof(
                    Events.V2MoneyManagementReceivedDebitMandatePendingCancellationEvent)
                },
                {
                    "v2.money_management.received_debit_mandate.updated", typeof(
                    Events.V2MoneyManagementReceivedDebitMandateUpdatedEvent)
                },
                {
                    "v2.money_management.recipient_verification.created", typeof(
                    Events.V2MoneyManagementRecipientVerificationCreatedEvent)
                },
                {
                    "v2.money_management.recipient_verification.updated", typeof(
                    Events.V2MoneyManagementRecipientVerificationUpdatedEvent)
                },
                {
                    "v2.money_management.reward_program.reward_earned", typeof(
                    Events.V2MoneyManagementRewardProgramRewardEarnedEvent)
                },
                {
                    "v2.money_management.reward_program.reward_reversed", typeof(
                    Events.V2MoneyManagementRewardProgramRewardReversedEvent)
                },
                {
                    "v2.money_management.spending_mandate.canceled", typeof(
                    Events.V2MoneyManagementSpendingMandateCanceledEvent)
                },
                {
                    "v2.money_management.spending_mandate.created", typeof(
                    Events.V2MoneyManagementSpendingMandateCreatedEvent)
                },
                {
                    "v2.money_management.spending_mandate.expired", typeof(
                    Events.V2MoneyManagementSpendingMandateExpiredEvent)
                },
                {
                    "v2.money_management.spending_mandate.pending_cancellation", typeof(
                    Events.V2MoneyManagementSpendingMandatePendingCancellationEvent)
                },
                {
                    "v2.money_management.spending_mandate.updated", typeof(
                    Events.V2MoneyManagementSpendingMandateUpdatedEvent)
                },
                {
                    "v2.money_management.transaction.created", typeof(
                    Events.V2MoneyManagementTransactionCreatedEvent)
                },
                {
                    "v2.money_management.transaction.updated", typeof(
                    Events.V2MoneyManagementTransactionUpdatedEvent)
                },
                {
                    "v2.orchestrated_commerce.agreement.confirmed", typeof(
                    Events.V2OrchestratedCommerceAgreementConfirmedEvent)
                },
                {
                    "v2.orchestrated_commerce.agreement.created", typeof(
                    Events.V2OrchestratedCommerceAgreementCreatedEvent)
                },
                {
                    "v2.orchestrated_commerce.agreement.partially_confirmed", typeof(
                    Events.V2OrchestratedCommerceAgreementPartiallyConfirmedEvent)
                },
                {
                    "v2.orchestrated_commerce.agreement.terminated", typeof(
                    Events.V2OrchestratedCommerceAgreementTerminatedEvent)
                },
                {
                    "v2.payments.off_session_payment.attempt_failed", typeof(
                    Events.V2PaymentsOffSessionPaymentAttemptFailedEvent)
                },
                {
                    "v2.payments.off_session_payment.attempt_started", typeof(
                    Events.V2PaymentsOffSessionPaymentAttemptStartedEvent)
                },
                {
                    "v2.payments.off_session_payment.canceled", typeof(
                    Events.V2PaymentsOffSessionPaymentCanceledEvent)
                },
                {
                    "v2.payments.off_session_payment.created", typeof(
                    Events.V2PaymentsOffSessionPaymentCreatedEvent)
                },
                {
                    "v2.payments.off_session_payment.failed", typeof(
                    Events.V2PaymentsOffSessionPaymentFailedEvent)
                },
                {
                    "v2.payments.off_session_payment.paused", typeof(
                    Events.V2PaymentsOffSessionPaymentPausedEvent)
                },
                {
                    "v2.payments.off_session_payment.resumed", typeof(
                    Events.V2PaymentsOffSessionPaymentResumedEvent)
                },
                {
                    "v2.payments.off_session_payment.succeeded", typeof(
                    Events.V2PaymentsOffSessionPaymentSucceededEvent)
                },
                {
                    "v2.payments.settlement_allocation_intent.canceled", typeof(
                    Events.V2PaymentsSettlementAllocationIntentCanceledEvent)
                },
                {
                    "v2.payments.settlement_allocation_intent.created", typeof(
                    Events.V2PaymentsSettlementAllocationIntentCreatedEvent)
                },
                {
                    "v2.payments.settlement_allocation_intent.errored", typeof(
                    Events.V2PaymentsSettlementAllocationIntentErroredEvent)
                },
                {
                    "v2.payments.settlement_allocation_intent.funds_not_received", typeof(
                    Events.V2PaymentsSettlementAllocationIntentFundsNotReceivedEvent)
                },
                {
                    "v2.payments.settlement_allocation_intent.matched", typeof(
                    Events.V2PaymentsSettlementAllocationIntentMatchedEvent)
                },
                {
                    "v2.payments.settlement_allocation_intent.not_found", typeof(
                    Events.V2PaymentsSettlementAllocationIntentNotFoundEvent)
                },
                {
                    "v2.payments.settlement_allocation_intent.settled", typeof(
                    Events.V2PaymentsSettlementAllocationIntentSettledEvent)
                },
                {
                    "v2.payments.settlement_allocation_intent.submitted", typeof(
                    Events.V2PaymentsSettlementAllocationIntentSubmittedEvent)
                },
                {
                    "v2.payments.settlement_allocation_intent_split.canceled", typeof(
                    Events.V2PaymentsSettlementAllocationIntentSplitCanceledEvent)
                },
                {
                    "v2.payments.settlement_allocation_intent_split.created", typeof(
                    Events.V2PaymentsSettlementAllocationIntentSplitCreatedEvent)
                },
                {
                    "v2.payments.settlement_allocation_intent_split.settled", typeof(
                    Events.V2PaymentsSettlementAllocationIntentSplitSettledEvent)
                },
                {
                    "v2.reporting.report_run.created", typeof(
                    Events.V2ReportingReportRunCreatedEvent)
                },
                {
                    "v2.reporting.report_run.failed", typeof(
                    Events.V2ReportingReportRunFailedEvent)
                },
                {
                    "v2.reporting.report_run.succeeded", typeof(
                    Events.V2ReportingReportRunSucceededEvent)
                },
                {
                    "v2.reporting.report_run.updated", typeof(
                    Events.V2ReportingReportRunUpdatedEvent)
                },
                {
                    "v2.risk.evaluation_outcome.delinquency_ready", typeof(
                    Events.V2RiskEvaluationOutcomeDelinquencyReadyEvent)
                },
                {
                    "v2.signals.account_evaluation.complete", typeof(
                    Events.V2SignalsAccountEvaluationCompleteEvent)
                },
                {
                    "v2.signals.account_signal.customer_risk_ready", typeof(
                    Events.V2SignalsAccountSignalCustomerRiskReadyEvent)
                },
                {
                    "v2.signals.account_signal.fraudulent_merchant_ready", typeof(
                    Events.V2SignalsAccountSignalFraudulentMerchantReadyEvent)
                },
                {
                    "v2.signals.account_signal.fraudulent_website_ready", typeof(
                    Events.V2SignalsAccountSignalFraudulentWebsiteReadyEvent)
                },
                {
                    "v2.signals.account_signal.merchant_delinquency_ready", typeof(
                    Events.V2SignalsAccountSignalMerchantDelinquencyReadyEvent)
                },
                {
                    "v2.signals.account_signal.payment_delinquency_exposure_ready", typeof(
                    Events.V2SignalsAccountSignalPaymentDelinquencyExposureReadyEvent)
                },
                {
                    "v2.signals.payment_retry_evaluation.canceled", typeof(
                    Events.V2SignalsPaymentRetryEvaluationCanceledEvent)
                },
                {
                    "v2.signals.payment_retry_evaluation.completed", typeof(
                    Events.V2SignalsPaymentRetryEvaluationCompletedEvent)
                },
                {
                    "v2.signals.payment_retry_evaluation.created", typeof(
                    Events.V2SignalsPaymentRetryEvaluationCreatedEvent)
                },
                {
                    "v2.signals.payment_retry_evaluation.expired", typeof(
                    Events.V2SignalsPaymentRetryEvaluationExpiredEvent)
                },
                {
                    "v2.signals.payment_retry_evaluation.updated", typeof(
                    Events.V2SignalsPaymentRetryEvaluationUpdatedEvent)
                },
                {
                    "v2.signals.payment_retry_evaluations.retry_recommended", typeof(
                    Events.V2SignalsPaymentRetryEvaluationsRetryRecommendedEvent)
                },

                // V2EventsToTypes: The end of the section generated from our OpenAPI spec
            });

        internal static readonly IReadOnlyDictionary<string, Type> V2EventNotificationsToTypes = new ReadOnlyDictionary<string, Type>(
            new Dictionary<string, Type>
            {
                // V2EventNotificationsToTypes: The beginning of the section generated from our OpenAPI spec
                {
                    "v1.account.application.authorized", typeof(
                    Events.V1AccountApplicationAuthorizedEventNotification)
                },
                {
                    "v1.account.application.deauthorized", typeof(
                    Events.V1AccountApplicationDeauthorizedEventNotification)
                },
                {
                    "v1.account.business_type_changed", typeof(
                    Events.V1AccountBusinessTypeChangedEventNotification)
                },
                {
                    "v1.account.details_submitted", typeof(
                    Events.V1AccountDetailsSubmittedEventNotification)
                },
                {
                    "v1.account.external_account.created", typeof(
                    Events.V1AccountExternalAccountCreatedEventNotification)
                },
                {
                    "v1.account.external_account.default_for_currency_changed", typeof(
                    Events.V1AccountExternalAccountDefaultForCurrencyChangedEventNotification)
                },
                {
                    "v1.account.external_account.deleted", typeof(
                    Events.V1AccountExternalAccountDeletedEventNotification)
                },
                {
                    "v1.account.external_account.errored", typeof(
                    Events.V1AccountExternalAccountErroredEventNotification)
                },
                {
                    "v1.account.external_account.payout_method_added", typeof(
                    Events.V1AccountExternalAccountPayoutMethodAddedEventNotification)
                },
                {
                    "v1.account.external_account.payout_method_removed", typeof(
                    Events.V1AccountExternalAccountPayoutMethodRemovedEventNotification)
                },
                {
                    "v1.account.external_account.tokenized_account_number_deactivated", typeof(
                    Events.V1AccountExternalAccountTokenizedAccountNumberDeactivatedEventNotification)
                },
                {
                    "v1.account.external_account.updated", typeof(
                    Events.V1AccountExternalAccountUpdatedEventNotification)
                },
                {
                    "v1.account.external_account.verification_failed", typeof(
                    Events.V1AccountExternalAccountVerificationFailedEventNotification)
                },
                {
                    "v1.account.requirements_changed", typeof(
                    Events.V1AccountRequirementsChangedEventNotification)
                },
                {
                    "v1.account.tos_acceptance_changed", typeof(
                    Events.V1AccountTosAcceptanceChangedEventNotification)
                },
                { "v1.account.updated", typeof(Events.V1AccountUpdatedEventNotification) },
                {
                    "v1.account_signals[delinquency].created", typeof(
                    Events.V1AccountSignalsIncludingDelinquencyCreatedEventNotification)
                },
                {
                    "v1.application_fee.created", typeof(
                    Events.V1ApplicationFeeCreatedEventNotification)
                },
                {
                    "v1.application_fee.refund.updated", typeof(
                    Events.V1ApplicationFeeRefundUpdatedEventNotification)
                },
                {
                    "v1.application_fee.refunded", typeof(
                    Events.V1ApplicationFeeRefundedEventNotification)
                },
                { "v1.balance.available", typeof(Events.V1BalanceAvailableEventNotification) },
                {
                    "v1.balance_settings.updated", typeof(
                    Events.V1BalanceSettingsUpdatedEventNotification)
                },
                {
                    "v1.billing.alert.triggered", typeof(
                    Events.V1BillingAlertTriggeredEventNotification)
                },
                {
                    "v1.billing.credit_balance_transaction.created", typeof(
                    Events.V1BillingCreditBalanceTransactionCreatedEventNotification)
                },
                {
                    "v1.billing.credit_grant.created", typeof(
                    Events.V1BillingCreditGrantCreatedEventNotification)
                },
                {
                    "v1.billing.credit_grant.expires_at_changed", typeof(
                    Events.V1BillingCreditGrantExpiresAtChangedEventNotification)
                },
                {
                    "v1.billing.credit_grant.updated", typeof(
                    Events.V1BillingCreditGrantUpdatedEventNotification)
                },
                {
                    "v1.billing.credit_grant.voided", typeof(
                    Events.V1BillingCreditGrantVoidedEventNotification)
                },
                {
                    "v1.billing.meter.created", typeof(
                    Events.V1BillingMeterCreatedEventNotification)
                },
                {
                    "v1.billing.meter.deactivated", typeof(
                    Events.V1BillingMeterDeactivatedEventNotification)
                },
                {
                    "v1.billing.meter.error_report_triggered", typeof(
                    Events.V1BillingMeterErrorReportTriggeredEventNotification)
                },
                {
                    "v1.billing.meter.no_meter_found", typeof(
                    Events.V1BillingMeterNoMeterFoundEventNotification)
                },
                {
                    "v1.billing.meter.reactivated", typeof(
                    Events.V1BillingMeterReactivatedEventNotification)
                },
                {
                    "v1.billing.meter.updated", typeof(
                    Events.V1BillingMeterUpdatedEventNotification)
                },
                {
                    "v1.billing_portal.configuration.created", typeof(
                    Events.V1BillingPortalConfigurationCreatedEventNotification)
                },
                {
                    "v1.billing_portal.configuration.deactivated", typeof(
                    Events.V1BillingPortalConfigurationDeactivatedEventNotification)
                },
                {
                    "v1.billing_portal.configuration.features_changed", typeof(
                    Events.V1BillingPortalConfigurationFeaturesChangedEventNotification)
                },
                {
                    "v1.billing_portal.configuration.reactivated", typeof(
                    Events.V1BillingPortalConfigurationReactivatedEventNotification)
                },
                {
                    "v1.billing_portal.configuration.updated", typeof(
                    Events.V1BillingPortalConfigurationUpdatedEventNotification)
                },
                {
                    "v1.billing_portal.session.created", typeof(
                    Events.V1BillingPortalSessionCreatedEventNotification)
                },
                { "v1.capability.active", typeof(Events.V1CapabilityActiveEventNotification) },
                {
                    "v1.capability.inactive", typeof(
                    Events.V1CapabilityInactiveEventNotification)
                },
                {
                    "v1.capability.requirements_changed", typeof(
                    Events.V1CapabilityRequirementsChangedEventNotification)
                },
                {
                    "v1.capability.unrequested", typeof(
                    Events.V1CapabilityUnrequestedEventNotification)
                },
                { "v1.capability.updated", typeof(Events.V1CapabilityUpdatedEventNotification) },
                {
                    "v1.cash_balance.funds_available", typeof(
                    Events.V1CashBalanceFundsAvailableEventNotification)
                },
                {
                    "v1.charge.balance_transaction_created", typeof(
                    Events.V1ChargeBalanceTransactionCreatedEventNotification)
                },
                { "v1.charge.captured", typeof(Events.V1ChargeCapturedEventNotification) },
                {
                    "v1.charge.dispute.appeal_needs_response", typeof(
                    Events.V1ChargeDisputeAppealNeedsResponseEventNotification)
                },
                {
                    "v1.charge.dispute.appeal_under_review", typeof(
                    Events.V1ChargeDisputeAppealUnderReviewEventNotification)
                },
                {
                    "v1.charge.dispute.closed", typeof(
                    Events.V1ChargeDisputeClosedEventNotification)
                },
                {
                    "v1.charge.dispute.created", typeof(
                    Events.V1ChargeDisputeCreatedEventNotification)
                },
                {
                    "v1.charge.dispute.enhanced_eligibility_changed", typeof(
                    Events.V1ChargeDisputeEnhancedEligibilityChangedEventNotification)
                },
                {
                    "v1.charge.dispute.evidence_due_by_changed", typeof(
                    Events.V1ChargeDisputeEvidenceDueByChangedEventNotification)
                },
                {
                    "v1.charge.dispute.funds_reinstated", typeof(
                    Events.V1ChargeDisputeFundsReinstatedEventNotification)
                },
                {
                    "v1.charge.dispute.funds_withdrawn", typeof(
                    Events.V1ChargeDisputeFundsWithdrawnEventNotification)
                },
                {
                    "v1.charge.dispute.lost", typeof(
                    Events.V1ChargeDisputeLostEventNotification)
                },
                {
                    "v1.charge.dispute.needs_response", typeof(
                    Events.V1ChargeDisputeNeedsResponseEventNotification)
                },
                {
                    "v1.charge.dispute.prevented", typeof(
                    Events.V1ChargeDisputePreventedEventNotification)
                },
                {
                    "v1.charge.dispute.smart_disputes_available", typeof(
                    Events.V1ChargeDisputeSmartDisputesAvailableEventNotification)
                },
                {
                    "v1.charge.dispute.smart_disputes_requires_evidence", typeof(
                    Events.V1ChargeDisputeSmartDisputesRequiresEvidenceEventNotification)
                },
                {
                    "v1.charge.dispute.smart_disputes_unavailable", typeof(
                    Events.V1ChargeDisputeSmartDisputesUnavailableEventNotification)
                },
                {
                    "v1.charge.dispute.under_review", typeof(
                    Events.V1ChargeDisputeUnderReviewEventNotification)
                },
                {
                    "v1.charge.dispute.updated", typeof(
                    Events.V1ChargeDisputeUpdatedEventNotification)
                },
                {
                    "v1.charge.dispute.warning_closed", typeof(
                    Events.V1ChargeDisputeWarningClosedEventNotification)
                },
                {
                    "v1.charge.dispute.warning_needs_response", typeof(
                    Events.V1ChargeDisputeWarningNeedsResponseEventNotification)
                },
                {
                    "v1.charge.dispute.warning_under_review", typeof(
                    Events.V1ChargeDisputeWarningUnderReviewEventNotification)
                },
                { "v1.charge.dispute.won", typeof(Events.V1ChargeDisputeWonEventNotification) },
                { "v1.charge.disputed", typeof(Events.V1ChargeDisputedEventNotification) },
                { "v1.charge.expired", typeof(Events.V1ChargeExpiredEventNotification) },
                { "v1.charge.failed", typeof(Events.V1ChargeFailedEventNotification) },
                {
                    "v1.charge.fraud_details_updated", typeof(
                    Events.V1ChargeFraudDetailsUpdatedEventNotification)
                },
                { "v1.charge.pending", typeof(Events.V1ChargePendingEventNotification) },
                {
                    "v1.charge.reauthorization_failed", typeof(
                    Events.V1ChargeReauthorizationFailedEventNotification)
                },
                {
                    "v1.charge.reauthorization_succeeded", typeof(
                    Events.V1ChargeReauthorizationSucceededEventNotification)
                },
                {
                    "v1.charge.refund.updated", typeof(
                    Events.V1ChargeRefundUpdatedEventNotification)
                },
                { "v1.charge.refunded", typeof(Events.V1ChargeRefundedEventNotification) },
                { "v1.charge.succeeded", typeof(Events.V1ChargeSucceededEventNotification) },
                { "v1.charge.updated", typeof(Events.V1ChargeUpdatedEventNotification) },
                {
                    "v1.checkout.session.async_payment_failed", typeof(
                    Events.V1CheckoutSessionAsyncPaymentFailedEventNotification)
                },
                {
                    "v1.checkout.session.async_payment_succeeded", typeof(
                    Events.V1CheckoutSessionAsyncPaymentSucceededEventNotification)
                },
                {
                    "v1.checkout.session.completed", typeof(
                    Events.V1CheckoutSessionCompletedEventNotification)
                },
                {
                    "v1.checkout.session.created", typeof(
                    Events.V1CheckoutSessionCreatedEventNotification)
                },
                {
                    "v1.checkout.session.expired", typeof(
                    Events.V1CheckoutSessionExpiredEventNotification)
                },
                {
                    "v1.climate.order.canceled", typeof(
                    Events.V1ClimateOrderCanceledEventNotification)
                },
                {
                    "v1.climate.order.created", typeof(
                    Events.V1ClimateOrderCreatedEventNotification)
                },
                {
                    "v1.climate.order.delayed", typeof(
                    Events.V1ClimateOrderDelayedEventNotification)
                },
                {
                    "v1.climate.order.delivered", typeof(
                    Events.V1ClimateOrderDeliveredEventNotification)
                },
                {
                    "v1.climate.order.product_substituted", typeof(
                    Events.V1ClimateOrderProductSubstitutedEventNotification)
                },
                {
                    "v1.climate.product.created", typeof(
                    Events.V1ClimateProductCreatedEventNotification)
                },
                {
                    "v1.climate.product.pricing_updated", typeof(
                    Events.V1ClimateProductPricingUpdatedEventNotification)
                },
                { "v1.coupon.created", typeof(Events.V1CouponCreatedEventNotification) },
                { "v1.coupon.deleted", typeof(Events.V1CouponDeletedEventNotification) },
                { "v1.coupon.updated", typeof(Events.V1CouponUpdatedEventNotification) },
                {
                    "v1.credit_note.created", typeof(
                    Events.V1CreditNoteCreatedEventNotification)
                },
                {
                    "v1.credit_note.updated", typeof(
                    Events.V1CreditNoteUpdatedEventNotification)
                },
                { "v1.credit_note.voided", typeof(Events.V1CreditNoteVoidedEventNotification) },
                {
                    "v1.customer.address_changed", typeof(
                    Events.V1CustomerAddressChangedEventNotification)
                },
                { "v1.customer.created", typeof(Events.V1CustomerCreatedEventNotification) },
                {
                    "v1.customer.default_source_changed", typeof(
                    Events.V1CustomerDefaultSourceChangedEventNotification)
                },
                { "v1.customer.deleted", typeof(Events.V1CustomerDeletedEventNotification) },
                {
                    "v1.customer.delinquent", typeof(
                    Events.V1CustomerDelinquentEventNotification)
                },
                {
                    "v1.customer.discount.source_changed", typeof(
                    Events.V1CustomerDiscountSourceChangedEventNotification)
                },
                {
                    "v1.customer.invoice_settings_changed", typeof(
                    Events.V1CustomerInvoiceSettingsChangedEventNotification)
                },
                {
                    "v1.customer.no_longer_delinquent", typeof(
                    Events.V1CustomerNoLongerDelinquentEventNotification)
                },
                {
                    "v1.customer.no_longer_tax_exempt", typeof(
                    Events.V1CustomerNoLongerTaxExemptEventNotification)
                },
                {
                    "v1.customer.source.errored", typeof(
                    Events.V1CustomerSourceErroredEventNotification)
                },
                {
                    "v1.customer.source.expiration_changed", typeof(
                    Events.V1CustomerSourceExpirationChangedEventNotification)
                },
                {
                    "v1.customer.source.tokenized_account_number_deactivated", typeof(
                    Events.V1CustomerSourceTokenizedAccountNumberDeactivatedEventNotification)
                },
                {
                    "v1.customer.source.validated", typeof(
                    Events.V1CustomerSourceValidatedEventNotification)
                },
                {
                    "v1.customer.source.verification_failed", typeof(
                    Events.V1CustomerSourceVerificationFailedEventNotification)
                },
                {
                    "v1.customer.source.verified", typeof(
                    Events.V1CustomerSourceVerifiedEventNotification)
                },
                {
                    "v1.customer.subscription.active", typeof(
                    Events.V1CustomerSubscriptionActiveEventNotification)
                },
                {
                    "v1.customer.subscription.cancel_at_changed", typeof(
                    Events.V1CustomerSubscriptionCancelAtChangedEventNotification)
                },
                {
                    "v1.customer.subscription.created", typeof(
                    Events.V1CustomerSubscriptionCreatedEventNotification)
                },
                {
                    "v1.customer.subscription.default_payment_method_changed", typeof(
                    Events.V1CustomerSubscriptionDefaultPaymentMethodChangedEventNotification)
                },
                {
                    "v1.customer.subscription.deleted", typeof(
                    Events.V1CustomerSubscriptionDeletedEventNotification)
                },
                {
                    "v1.customer.subscription.incomplete", typeof(
                    Events.V1CustomerSubscriptionIncompleteEventNotification)
                },
                {
                    "v1.customer.subscription.incomplete_expired", typeof(
                    Events.V1CustomerSubscriptionIncompleteExpiredEventNotification)
                },
                {
                    "v1.customer.subscription.item_added", typeof(
                    Events.V1CustomerSubscriptionItemAddedEventNotification)
                },
                {
                    "v1.customer.subscription.item_price_changed", typeof(
                    Events.V1CustomerSubscriptionItemPriceChangedEventNotification)
                },
                {
                    "v1.customer.subscription.item_quantity_changed", typeof(
                    Events.V1CustomerSubscriptionItemQuantityChangedEventNotification)
                },
                {
                    "v1.customer.subscription.item_removed", typeof(
                    Events.V1CustomerSubscriptionItemRemovedEventNotification)
                },
                {
                    "v1.customer.subscription.item_tax_rates_changed", typeof(
                    Events.V1CustomerSubscriptionItemTaxRatesChangedEventNotification)
                },
                {
                    "v1.customer.subscription.past_due", typeof(
                    Events.V1CustomerSubscriptionPastDueEventNotification)
                },
                {
                    "v1.customer.subscription.paused", typeof(
                    Events.V1CustomerSubscriptionPausedEventNotification)
                },
                {
                    "v1.customer.subscription.pending_update_applied", typeof(
                    Events.V1CustomerSubscriptionPendingUpdateAppliedEventNotification)
                },
                {
                    "v1.customer.subscription.pending_update_expired", typeof(
                    Events.V1CustomerSubscriptionPendingUpdateExpiredEventNotification)
                },
                {
                    "v1.customer.subscription.resumed", typeof(
                    Events.V1CustomerSubscriptionResumedEventNotification)
                },
                {
                    "v1.customer.subscription.trial_end_changed", typeof(
                    Events.V1CustomerSubscriptionTrialEndChangedEventNotification)
                },
                {
                    "v1.customer.subscription.trial_will_end", typeof(
                    Events.V1CustomerSubscriptionTrialWillEndEventNotification)
                },
                {
                    "v1.customer.subscription.trialing", typeof(
                    Events.V1CustomerSubscriptionTrialingEventNotification)
                },
                {
                    "v1.customer.subscription.unpaid", typeof(
                    Events.V1CustomerSubscriptionUnpaidEventNotification)
                },
                {
                    "v1.customer.subscription.updated", typeof(
                    Events.V1CustomerSubscriptionUpdatedEventNotification)
                },
                {
                    "v1.customer.tax_exempt", typeof(
                    Events.V1CustomerTaxExemptEventNotification)
                },
                {
                    "v1.customer.tax_exempt_reverse", typeof(
                    Events.V1CustomerTaxExemptReverseEventNotification)
                },
                {
                    "v1.customer.tax_id.created", typeof(
                    Events.V1CustomerTaxIdCreatedEventNotification)
                },
                {
                    "v1.customer.tax_id.deleted", typeof(
                    Events.V1CustomerTaxIdDeletedEventNotification)
                },
                {
                    "v1.customer.tax_id.unavailable", typeof(
                    Events.V1CustomerTaxIdUnavailableEventNotification)
                },
                {
                    "v1.customer.tax_id.unverified", typeof(
                    Events.V1CustomerTaxIdUnverifiedEventNotification)
                },
                {
                    "v1.customer.tax_id.updated", typeof(
                    Events.V1CustomerTaxIdUpdatedEventNotification)
                },
                {
                    "v1.customer.tax_id.verified", typeof(
                    Events.V1CustomerTaxIdVerifiedEventNotification)
                },
                { "v1.customer.updated", typeof(Events.V1CustomerUpdatedEventNotification) },
                {
                    "v1.customer_cash_balance_transaction.created", typeof(
                    Events.V1CustomerCashBalanceTransactionCreatedEventNotification)
                },
                {
                    "v1.entitlements.active_entitlement_summary.entitlement_added", typeof(
                    Events.V1EntitlementsActiveEntitlementSummaryEntitlementAddedEventNotification)
                },
                {
                    "v1.entitlements.active_entitlement_summary.entitlement_removed", typeof(
                    Events.V1EntitlementsActiveEntitlementSummaryEntitlementRemovedEventNotification)
                },
                {
                    "v1.entitlements.active_entitlement_summary.updated", typeof(
                    Events.V1EntitlementsActiveEntitlementSummaryUpdatedEventNotification)
                },
                { "v1.file.created", typeof(Events.V1FileCreatedEventNotification) },
                {
                    "v1.financial_connections.account.account_numbers_updated", typeof(
                    Events.V1FinancialConnectionsAccountAccountNumbersUpdatedEventNotification)
                },
                {
                    "v1.financial_connections.account.balance_refresh_failed", typeof(
                    Events.V1FinancialConnectionsAccountBalanceRefreshFailedEventNotification)
                },
                {
                    "v1.financial_connections.account.balance_refresh_succeeded", typeof(
                    Events.V1FinancialConnectionsAccountBalanceRefreshSucceededEventNotification)
                },
                {
                    "v1.financial_connections.account.created", typeof(
                    Events.V1FinancialConnectionsAccountCreatedEventNotification)
                },
                {
                    "v1.financial_connections.account.deactivated", typeof(
                    Events.V1FinancialConnectionsAccountDeactivatedEventNotification)
                },
                {
                    "v1.financial_connections.account.disconnected", typeof(
                    Events.V1FinancialConnectionsAccountDisconnectedEventNotification)
                },
                {
                    "v1.financial_connections.account.expected_deactivation_date_updated", typeof(
                    Events.V1FinancialConnectionsAccountExpectedDeactivationDateUpdatedEventNotification)
                },
                {
                    "v1.financial_connections.account.inferred_balances_refresh_failed", typeof(
                    Events.V1FinancialConnectionsAccountInferredBalancesRefreshFailedEventNotification)
                },
                {
                    "v1.financial_connections.account.inferred_balances_refresh_succeeded", typeof(
                    Events.V1FinancialConnectionsAccountInferredBalancesRefreshSucceededEventNotification)
                },
                {
                    "v1.financial_connections.account.ownership_refresh_failed", typeof(
                    Events.V1FinancialConnectionsAccountOwnershipRefreshFailedEventNotification)
                },
                {
                    "v1.financial_connections.account.ownership_refresh_succeeded", typeof(
                    Events.V1FinancialConnectionsAccountOwnershipRefreshSucceededEventNotification)
                },
                {
                    "v1.financial_connections.account.reactivated", typeof(
                    Events.V1FinancialConnectionsAccountReactivatedEventNotification)
                },
                {
                    "v1.financial_connections.account.refreshed_balance", typeof(
                    Events.V1FinancialConnectionsAccountRefreshedBalanceEventNotification)
                },
                {
                    "v1.financial_connections.account.refreshed_ownership", typeof(
                    Events.V1FinancialConnectionsAccountRefreshedOwnershipEventNotification)
                },
                {
                    "v1.financial_connections.account.refreshed_transactions", typeof(
                    Events.V1FinancialConnectionsAccountRefreshedTransactionsEventNotification)
                },
                {
                    "v1.financial_connections.account.risk_intelligence_refresh_failed", typeof(
                    Events.V1FinancialConnectionsAccountRiskIntelligenceRefreshFailedEventNotification)
                },
                {
                    "v1.financial_connections.account.risk_intelligence_refresh_succeeded", typeof(
                    Events.V1FinancialConnectionsAccountRiskIntelligenceRefreshSucceededEventNotification)
                },
                {
                    "v1.financial_connections.account.supported_payment_method_types_updated", typeof(
                    Events.V1FinancialConnectionsAccountSupportedPaymentMethodTypesUpdatedEventNotification)
                },
                {
                    "v1.financial_connections.account.transactions_refresh_failed", typeof(
                    Events.V1FinancialConnectionsAccountTransactionsRefreshFailedEventNotification)
                },
                {
                    "v1.financial_connections.account.transactions_refresh_succeeded", typeof(
                    Events.V1FinancialConnectionsAccountTransactionsRefreshSucceededEventNotification)
                },
                {
                    "v1.financial_connections.account.upcoming_account_number_expiry", typeof(
                    Events.V1FinancialConnectionsAccountUpcomingAccountNumberExpiryEventNotification)
                },
                {
                    "v1.financial_connections.account.upcoming_deactivation", typeof(
                    Events.V1FinancialConnectionsAccountUpcomingDeactivationEventNotification)
                },
                {
                    "v1.identity.verification_session.canceled", typeof(
                    Events.V1IdentityVerificationSessionCanceledEventNotification)
                },
                {
                    "v1.identity.verification_session.created", typeof(
                    Events.V1IdentityVerificationSessionCreatedEventNotification)
                },
                {
                    "v1.identity.verification_session.processing", typeof(
                    Events.V1IdentityVerificationSessionProcessingEventNotification)
                },
                {
                    "v1.identity.verification_session.redacted", typeof(
                    Events.V1IdentityVerificationSessionRedactedEventNotification)
                },
                {
                    "v1.identity.verification_session.requires_input", typeof(
                    Events.V1IdentityVerificationSessionRequiresInputEventNotification)
                },
                {
                    "v1.identity.verification_session.verified", typeof(
                    Events.V1IdentityVerificationSessionVerifiedEventNotification)
                },
                { "v1.invoice.created", typeof(Events.V1InvoiceCreatedEventNotification) },
                { "v1.invoice.deleted", typeof(Events.V1InvoiceDeletedEventNotification) },
                {
                    "v1.invoice.discount_added", typeof(
                    Events.V1InvoiceDiscountAddedEventNotification)
                },
                {
                    "v1.invoice.discount_removed", typeof(
                    Events.V1InvoiceDiscountRemovedEventNotification)
                },
                {
                    "v1.invoice.finalization_failed", typeof(
                    Events.V1InvoiceFinalizationFailedEventNotification)
                },
                { "v1.invoice.finalized", typeof(Events.V1InvoiceFinalizedEventNotification) },
                {
                    "v1.invoice.line_item_added", typeof(
                    Events.V1InvoiceLineItemAddedEventNotification)
                },
                {
                    "v1.invoice.line_item_pricing_changed", typeof(
                    Events.V1InvoiceLineItemPricingChangedEventNotification)
                },
                {
                    "v1.invoice.line_item_quantity_changed", typeof(
                    Events.V1InvoiceLineItemQuantityChangedEventNotification)
                },
                {
                    "v1.invoice.line_item_removed", typeof(
                    Events.V1InvoiceLineItemRemovedEventNotification)
                },
                {
                    "v1.invoice.marked_uncollectible", typeof(
                    Events.V1InvoiceMarkedUncollectibleEventNotification)
                },
                { "v1.invoice.overdue", typeof(Events.V1InvoiceOverdueEventNotification) },
                { "v1.invoice.overpaid", typeof(Events.V1InvoiceOverpaidEventNotification) },
                { "v1.invoice.paid", typeof(Events.V1InvoicePaidEventNotification) },
                {
                    "v1.invoice.payment_action_required", typeof(
                    Events.V1InvoicePaymentActionRequiredEventNotification)
                },
                {
                    "v1.invoice.payment_attempt_required", typeof(
                    Events.V1InvoicePaymentAttemptRequiredEventNotification)
                },
                {
                    "v1.invoice.payment_failed", typeof(
                    Events.V1InvoicePaymentFailedEventNotification)
                },
                {
                    "v1.invoice.payment_succeeded", typeof(
                    Events.V1InvoicePaymentSucceededEventNotification)
                },
                { "v1.invoice.sent", typeof(Events.V1InvoiceSentEventNotification) },
                { "v1.invoice.upcoming", typeof(Events.V1InvoiceUpcomingEventNotification) },
                { "v1.invoice.updated", typeof(Events.V1InvoiceUpdatedEventNotification) },
                { "v1.invoice.voided", typeof(Events.V1InvoiceVoidedEventNotification) },
                { "v1.invoice.will_be_due", typeof(Events.V1InvoiceWillBeDueEventNotification) },
                {
                    "v1.invoice_payment.canceled", typeof(
                    Events.V1InvoicePaymentCanceledEventNotification)
                },
                {
                    "v1.invoice_payment.open", typeof(
                    Events.V1InvoicePaymentOpenEventNotification)
                },
                {
                    "v1.invoice_payment.paid", typeof(
                    Events.V1InvoicePaymentPaidEventNotification)
                },
                {
                    "v1.invoiceitem.amount_changed", typeof(
                    Events.V1InvoiceitemAmountChangedEventNotification)
                },
                {
                    "v1.invoiceitem.created", typeof(
                    Events.V1InvoiceitemCreatedEventNotification)
                },
                {
                    "v1.invoiceitem.deleted", typeof(
                    Events.V1InvoiceitemDeletedEventNotification)
                },
                {
                    "v1.invoiceitem.discount_added", typeof(
                    Events.V1InvoiceitemDiscountAddedEventNotification)
                },
                {
                    "v1.invoiceitem.discount_removed", typeof(
                    Events.V1InvoiceitemDiscountRemovedEventNotification)
                },
                {
                    "v1.issuing_authorization.closed", typeof(
                    Events.V1IssuingAuthorizationClosedEventNotification)
                },
                {
                    "v1.issuing_authorization.created", typeof(
                    Events.V1IssuingAuthorizationCreatedEventNotification)
                },
                {
                    "v1.issuing_authorization.expired", typeof(
                    Events.V1IssuingAuthorizationExpiredEventNotification)
                },
                {
                    "v1.issuing_authorization.request", typeof(
                    Events.V1IssuingAuthorizationRequestEventNotification)
                },
                {
                    "v1.issuing_authorization.reversed", typeof(
                    Events.V1IssuingAuthorizationReversedEventNotification)
                },
                {
                    "v1.issuing_authorization.updated", typeof(
                    Events.V1IssuingAuthorizationUpdatedEventNotification)
                },
                {
                    "v1.issuing_card.activated", typeof(
                    Events.V1IssuingCardActivatedEventNotification)
                },
                {
                    "v1.issuing_card.canceled", typeof(
                    Events.V1IssuingCardCanceledEventNotification)
                },
                {
                    "v1.issuing_card.card_delivered", typeof(
                    Events.V1IssuingCardCardDeliveredEventNotification)
                },
                {
                    "v1.issuing_card.card_delivery_failed", typeof(
                    Events.V1IssuingCardCardDeliveryFailedEventNotification)
                },
                {
                    "v1.issuing_card.card_returned", typeof(
                    Events.V1IssuingCardCardReturnedEventNotification)
                },
                {
                    "v1.issuing_card.card_shipped", typeof(
                    Events.V1IssuingCardCardShippedEventNotification)
                },
                {
                    "v1.issuing_card.created", typeof(
                    Events.V1IssuingCardCreatedEventNotification)
                },
                {
                    "v1.issuing_card.deactivated", typeof(
                    Events.V1IssuingCardDeactivatedEventNotification)
                },
                {
                    "v1.issuing_card.offline_pin_active", typeof(
                    Events.V1IssuingCardOfflinePinActiveEventNotification)
                },
                {
                    "v1.issuing_card.offline_pin_blocked", typeof(
                    Events.V1IssuingCardOfflinePinBlockedEventNotification)
                },
                {
                    "v1.issuing_card.offline_pin_updating", typeof(
                    Events.V1IssuingCardOfflinePinUpdatingEventNotification)
                },
                {
                    "v1.issuing_card.online_pin_active", typeof(
                    Events.V1IssuingCardOnlinePinActiveEventNotification)
                },
                {
                    "v1.issuing_card.online_pin_blocked", typeof(
                    Events.V1IssuingCardOnlinePinBlockedEventNotification)
                },
                {
                    "v1.issuing_card.replaced", typeof(
                    Events.V1IssuingCardReplacedEventNotification)
                },
                {
                    "v1.issuing_card.updated", typeof(
                    Events.V1IssuingCardUpdatedEventNotification)
                },
                {
                    "v1.issuing_cardholder.activated", typeof(
                    Events.V1IssuingCardholderActivatedEventNotification)
                },
                {
                    "v1.issuing_cardholder.billing_address_changed", typeof(
                    Events.V1IssuingCardholderBillingAddressChangedEventNotification)
                },
                {
                    "v1.issuing_cardholder.blocked", typeof(
                    Events.V1IssuingCardholderBlockedEventNotification)
                },
                {
                    "v1.issuing_cardholder.created", typeof(
                    Events.V1IssuingCardholderCreatedEventNotification)
                },
                {
                    "v1.issuing_cardholder.deactivated", typeof(
                    Events.V1IssuingCardholderDeactivatedEventNotification)
                },
                {
                    "v1.issuing_cardholder.requirements_changed", typeof(
                    Events.V1IssuingCardholderRequirementsChangedEventNotification)
                },
                {
                    "v1.issuing_cardholder.spending_controls_changed", typeof(
                    Events.V1IssuingCardholderSpendingControlsChangedEventNotification)
                },
                {
                    "v1.issuing_cardholder.updated", typeof(
                    Events.V1IssuingCardholderUpdatedEventNotification)
                },
                {
                    "v1.issuing_dispute.closed", typeof(
                    Events.V1IssuingDisputeClosedEventNotification)
                },
                {
                    "v1.issuing_dispute.created", typeof(
                    Events.V1IssuingDisputeCreatedEventNotification)
                },
                {
                    "v1.issuing_dispute.expired", typeof(
                    Events.V1IssuingDisputeExpiredEventNotification)
                },
                {
                    "v1.issuing_dispute.funds_reinstated", typeof(
                    Events.V1IssuingDisputeFundsReinstatedEventNotification)
                },
                {
                    "v1.issuing_dispute.funds_rescinded", typeof(
                    Events.V1IssuingDisputeFundsRescindedEventNotification)
                },
                {
                    "v1.issuing_dispute.lost", typeof(
                    Events.V1IssuingDisputeLostEventNotification)
                },
                {
                    "v1.issuing_dispute.submitted", typeof(
                    Events.V1IssuingDisputeSubmittedEventNotification)
                },
                {
                    "v1.issuing_dispute.updated", typeof(
                    Events.V1IssuingDisputeUpdatedEventNotification)
                },
                {
                    "v1.issuing_dispute.won", typeof(
                    Events.V1IssuingDisputeWonEventNotification)
                },
                {
                    "v1.issuing_personalization_design.activated", typeof(
                    Events.V1IssuingPersonalizationDesignActivatedEventNotification)
                },
                {
                    "v1.issuing_personalization_design.created", typeof(
                    Events.V1IssuingPersonalizationDesignCreatedEventNotification)
                },
                {
                    "v1.issuing_personalization_design.deactivated", typeof(
                    Events.V1IssuingPersonalizationDesignDeactivatedEventNotification)
                },
                {
                    "v1.issuing_personalization_design.rejected", typeof(
                    Events.V1IssuingPersonalizationDesignRejectedEventNotification)
                },
                {
                    "v1.issuing_personalization_design.updated", typeof(
                    Events.V1IssuingPersonalizationDesignUpdatedEventNotification)
                },
                {
                    "v1.issuing_token.activated", typeof(
                    Events.V1IssuingTokenActivatedEventNotification)
                },
                {
                    "v1.issuing_token.created", typeof(
                    Events.V1IssuingTokenCreatedEventNotification)
                },
                {
                    "v1.issuing_token.deleted", typeof(
                    Events.V1IssuingTokenDeletedEventNotification)
                },
                {
                    "v1.issuing_token.migrated", typeof(
                    Events.V1IssuingTokenMigratedEventNotification)
                },
                {
                    "v1.issuing_token.suspended", typeof(
                    Events.V1IssuingTokenSuspendedEventNotification)
                },
                {
                    "v1.issuing_token.updated", typeof(
                    Events.V1IssuingTokenUpdatedEventNotification)
                },
                {
                    "v1.issuing_transaction.created", typeof(
                    Events.V1IssuingTransactionCreatedEventNotification)
                },
                {
                    "v1.issuing_transaction.dispute_linked", typeof(
                    Events.V1IssuingTransactionDisputeLinkedEventNotification)
                },
                {
                    "v1.issuing_transaction.purchase_details_receipt_updated", typeof(
                    Events.V1IssuingTransactionPurchaseDetailsReceiptUpdatedEventNotification)
                },
                {
                    "v1.issuing_transaction.updated", typeof(
                    Events.V1IssuingTransactionUpdatedEventNotification)
                },
                { "v1.mandate.active", typeof(Events.V1MandateActiveEventNotification) },
                { "v1.mandate.inactive", typeof(Events.V1MandateInactiveEventNotification) },
                { "v1.mandate.pending", typeof(Events.V1MandatePendingEventNotification) },
                { "v1.mandate.updated", typeof(Events.V1MandateUpdatedEventNotification) },
                {
                    "v1.payment_attempt_record_entry.anomalous_guaranteed", typeof(
                    Events.V1PaymentAttemptRecordEntryAnomalousGuaranteedEventNotification)
                },
                {
                    "v1.payment_attempt_record_entry.authenticated", typeof(
                    Events.V1PaymentAttemptRecordEntryAuthenticatedEventNotification)
                },
                {
                    "v1.payment_attempt_record_entry.authorized", typeof(
                    Events.V1PaymentAttemptRecordEntryAuthorizedEventNotification)
                },
                {
                    "v1.payment_attempt_record_entry.canceled", typeof(
                    Events.V1PaymentAttemptRecordEntryCanceledEventNotification)
                },
                {
                    "v1.payment_attempt_record_entry.capture_initiated", typeof(
                    Events.V1PaymentAttemptRecordEntryCaptureInitiatedEventNotification)
                },
                {
                    "v1.payment_attempt_record_entry.capture_settled", typeof(
                    Events.V1PaymentAttemptRecordEntryCaptureSettledEventNotification)
                },
                {
                    "v1.payment_attempt_record_entry.failed", typeof(
                    Events.V1PaymentAttemptRecordEntryFailedEventNotification)
                },
                {
                    "v1.payment_attempt_record_entry.guaranteed", typeof(
                    Events.V1PaymentAttemptRecordEntryGuaranteedEventNotification)
                },
                {
                    "v1.payment_attempt_record_entry.initiated", typeof(
                    Events.V1PaymentAttemptRecordEntryInitiatedEventNotification)
                },
                {
                    "v1.payment_attempt_record_entry.refund_failed", typeof(
                    Events.V1PaymentAttemptRecordEntryRefundFailedEventNotification)
                },
                {
                    "v1.payment_attempt_record_entry.refund_initiated", typeof(
                    Events.V1PaymentAttemptRecordEntryRefundInitiatedEventNotification)
                },
                {
                    "v1.payment_attempt_record_entry.refunded", typeof(
                    Events.V1PaymentAttemptRecordEntryRefundedEventNotification)
                },
                {
                    "v1.payment_intent.amount_capturable_updated", typeof(
                    Events.V1PaymentIntentAmountCapturableUpdatedEventNotification)
                },
                {
                    "v1.payment_intent.canceled", typeof(
                    Events.V1PaymentIntentCanceledEventNotification)
                },
                {
                    "v1.payment_intent.created", typeof(
                    Events.V1PaymentIntentCreatedEventNotification)
                },
                {
                    "v1.payment_intent.partially_funded", typeof(
                    Events.V1PaymentIntentPartiallyFundedEventNotification)
                },
                {
                    "v1.payment_intent.payment_failed", typeof(
                    Events.V1PaymentIntentPaymentFailedEventNotification)
                },
                {
                    "v1.payment_intent.processing", typeof(
                    Events.V1PaymentIntentProcessingEventNotification)
                },
                {
                    "v1.payment_intent.requires_action", typeof(
                    Events.V1PaymentIntentRequiresActionEventNotification)
                },
                {
                    "v1.payment_intent.requires_capture", typeof(
                    Events.V1PaymentIntentRequiresCaptureEventNotification)
                },
                {
                    "v1.payment_intent.requires_reauthorization", typeof(
                    Events.V1PaymentIntentRequiresReauthorizationEventNotification)
                },
                {
                    "v1.payment_intent.succeeded", typeof(
                    Events.V1PaymentIntentSucceededEventNotification)
                },
                {
                    "v1.payment_link.activated", typeof(
                    Events.V1PaymentLinkActivatedEventNotification)
                },
                {
                    "v1.payment_link.created", typeof(
                    Events.V1PaymentLinkCreatedEventNotification)
                },
                {
                    "v1.payment_link.deactivated", typeof(
                    Events.V1PaymentLinkDeactivatedEventNotification)
                },
                {
                    "v1.payment_link.updated", typeof(
                    Events.V1PaymentLinkUpdatedEventNotification)
                },
                {
                    "v1.payment_method.allow_redisplay_changed", typeof(
                    Events.V1PaymentMethodAllowRedisplayChangedEventNotification)
                },
                {
                    "v1.payment_method.attached", typeof(
                    Events.V1PaymentMethodAttachedEventNotification)
                },
                {
                    "v1.payment_method.automatically_updated", typeof(
                    Events.V1PaymentMethodAutomaticallyUpdatedEventNotification)
                },
                {
                    "v1.payment_method.created", typeof(
                    Events.V1PaymentMethodCreatedEventNotification)
                },
                {
                    "v1.payment_method.detached", typeof(
                    Events.V1PaymentMethodDetachedEventNotification)
                },
                {
                    "v1.payment_method.updated", typeof(
                    Events.V1PaymentMethodUpdatedEventNotification)
                },
                { "v1.payout.canceled", typeof(Events.V1PayoutCanceledEventNotification) },
                { "v1.payout.created", typeof(Events.V1PayoutCreatedEventNotification) },
                { "v1.payout.failed", typeof(Events.V1PayoutFailedEventNotification) },
                { "v1.payout.in_transit", typeof(Events.V1PayoutInTransitEventNotification) },
                { "v1.payout.paid", typeof(Events.V1PayoutPaidEventNotification) },
                {
                    "v1.payout.reconciliation_completed", typeof(
                    Events.V1PayoutReconciliationCompletedEventNotification)
                },
                { "v1.payout.updated", typeof(Events.V1PayoutUpdatedEventNotification) },
                {
                    "v1.person.address_changed", typeof(
                    Events.V1PersonAddressChangedEventNotification)
                },
                { "v1.person.created", typeof(Events.V1PersonCreatedEventNotification) },
                { "v1.person.deleted", typeof(Events.V1PersonDeletedEventNotification) },
                {
                    "v1.person.id_number_changed", typeof(
                    Events.V1PersonIdNumberChangedEventNotification)
                },
                {
                    "v1.person.relationship_changed", typeof(
                    Events.V1PersonRelationshipChangedEventNotification)
                },
                {
                    "v1.person.requirements_changed", typeof(
                    Events.V1PersonRequirementsChangedEventNotification)
                },
                { "v1.person.updated", typeof(Events.V1PersonUpdatedEventNotification) },
                { "v1.plan.created", typeof(Events.V1PlanCreatedEventNotification) },
                { "v1.plan.deleted", typeof(Events.V1PlanDeletedEventNotification) },
                { "v1.plan.updated", typeof(Events.V1PlanUpdatedEventNotification) },
                { "v1.price.activated", typeof(Events.V1PriceActivatedEventNotification) },
                { "v1.price.created", typeof(Events.V1PriceCreatedEventNotification) },
                { "v1.price.deactivated", typeof(Events.V1PriceDeactivatedEventNotification) },
                { "v1.price.deleted", typeof(Events.V1PriceDeletedEventNotification) },
                {
                    "v1.price.lookup_key_changed", typeof(
                    Events.V1PriceLookupKeyChangedEventNotification)
                },
                {
                    "v1.price.tax_behavior_changed", typeof(
                    Events.V1PriceTaxBehaviorChangedEventNotification)
                },
                { "v1.price.updated", typeof(Events.V1PriceUpdatedEventNotification) },
                { "v1.product.activated", typeof(Events.V1ProductActivatedEventNotification) },
                { "v1.product.created", typeof(Events.V1ProductCreatedEventNotification) },
                {
                    "v1.product.deactivated", typeof(
                    Events.V1ProductDeactivatedEventNotification)
                },
                {
                    "v1.product.default_price_changed", typeof(
                    Events.V1ProductDefaultPriceChangedEventNotification)
                },
                { "v1.product.deleted", typeof(Events.V1ProductDeletedEventNotification) },
                {
                    "v1.product.tax_code_changed", typeof(
                    Events.V1ProductTaxCodeChangedEventNotification)
                },
                { "v1.product.updated", typeof(Events.V1ProductUpdatedEventNotification) },
                {
                    "v1.promotion_code.created", typeof(
                    Events.V1PromotionCodeCreatedEventNotification)
                },
                {
                    "v1.promotion_code.fully_redeemed", typeof(
                    Events.V1PromotionCodeFullyRedeemedEventNotification)
                },
                {
                    "v1.promotion_code.updated", typeof(
                    Events.V1PromotionCodeUpdatedEventNotification)
                },
                { "v1.quote.accepted", typeof(Events.V1QuoteAcceptedEventNotification) },
                { "v1.quote.canceled", typeof(Events.V1QuoteCanceledEventNotification) },
                { "v1.quote.created", typeof(Events.V1QuoteCreatedEventNotification) },
                { "v1.quote.finalized", typeof(Events.V1QuoteFinalizedEventNotification) },
                {
                    "v1.radar.early_fraud_warning.actionable_changed", typeof(
                    Events.V1RadarEarlyFraudWarningActionableChangedEventNotification)
                },
                {
                    "v1.radar.early_fraud_warning.created", typeof(
                    Events.V1RadarEarlyFraudWarningCreatedEventNotification)
                },
                {
                    "v1.radar.early_fraud_warning.updated", typeof(
                    Events.V1RadarEarlyFraudWarningUpdatedEventNotification)
                },
                { "v1.refund.canceled", typeof(Events.V1RefundCanceledEventNotification) },
                { "v1.refund.created", typeof(Events.V1RefundCreatedEventNotification) },
                { "v1.refund.failed", typeof(Events.V1RefundFailedEventNotification) },
                { "v1.refund.pending", typeof(Events.V1RefundPendingEventNotification) },
                {
                    "v1.refund.requires_action", typeof(
                    Events.V1RefundRequiresActionEventNotification)
                },
                { "v1.refund.succeeded", typeof(Events.V1RefundSucceededEventNotification) },
                { "v1.refund.updated", typeof(Events.V1RefundUpdatedEventNotification) },
                {
                    "v1.reporting.report_type.data_available", typeof(
                    Events.V1ReportingReportTypeDataAvailableEventNotification)
                },
                {
                    "v1.reserve.hold.release_schedule_changed", typeof(
                    Events.V1ReserveHoldReleaseScheduleChangedEventNotification)
                },
                {
                    "v1.reserve.plan.percent_changed", typeof(
                    Events.V1ReservePlanPercentChangedEventNotification)
                },
                { "v1.review.approved", typeof(Events.V1ReviewApprovedEventNotification) },
                { "v1.review.closed", typeof(Events.V1ReviewClosedEventNotification) },
                { "v1.review.opened", typeof(Events.V1ReviewOpenedEventNotification) },
                {
                    "v1.setup_intent.canceled", typeof(
                    Events.V1SetupIntentCanceledEventNotification)
                },
                {
                    "v1.setup_intent.created", typeof(
                    Events.V1SetupIntentCreatedEventNotification)
                },
                {
                    "v1.setup_intent.processing", typeof(
                    Events.V1SetupIntentProcessingEventNotification)
                },
                {
                    "v1.setup_intent.requires_action", typeof(
                    Events.V1SetupIntentRequiresActionEventNotification)
                },
                {
                    "v1.setup_intent.requires_confirmation", typeof(
                    Events.V1SetupIntentRequiresConfirmationEventNotification)
                },
                {
                    "v1.setup_intent.requires_payment_method", typeof(
                    Events.V1SetupIntentRequiresPaymentMethodEventNotification)
                },
                {
                    "v1.setup_intent.setup_failed", typeof(
                    Events.V1SetupIntentSetupFailedEventNotification)
                },
                {
                    "v1.setup_intent.succeeded", typeof(
                    Events.V1SetupIntentSucceededEventNotification)
                },
                {
                    "v1.sigma.scheduled_query_run.created", typeof(
                    Events.V1SigmaScheduledQueryRunCreatedEventNotification)
                },
                { "v1.source.canceled", typeof(Events.V1SourceCanceledEventNotification) },
                { "v1.source.chargeable", typeof(Events.V1SourceChargeableEventNotification) },
                { "v1.source.consumed", typeof(Events.V1SourceConsumedEventNotification) },
                { "v1.source.failed", typeof(Events.V1SourceFailedEventNotification) },
                {
                    "v1.source.mandate_notification.pending", typeof(
                    Events.V1SourceMandateNotificationPendingEventNotification)
                },
                {
                    "v1.source.mandate_notification.submitted", typeof(
                    Events.V1SourceMandateNotificationSubmittedEventNotification)
                },
                {
                    "v1.source.mandate_revoked", typeof(
                    Events.V1SourceMandateRevokedEventNotification)
                },
                { "v1.source.pending", typeof(Events.V1SourcePendingEventNotification) },
                {
                    "v1.source.refund_attributes_required", typeof(
                    Events.V1SourceRefundAttributesRequiredEventNotification)
                },
                {
                    "v1.source.transaction.failed", typeof(
                    Events.V1SourceTransactionFailedEventNotification)
                },
                {
                    "v1.source.transaction.pending", typeof(
                    Events.V1SourceTransactionPendingEventNotification)
                },
                {
                    "v1.source.transaction.succeeded", typeof(
                    Events.V1SourceTransactionSucceededEventNotification)
                },
                {
                    "v1.subscription_schedule.aborted", typeof(
                    Events.V1SubscriptionScheduleAbortedEventNotification)
                },
                {
                    "v1.subscription_schedule.canceled", typeof(
                    Events.V1SubscriptionScheduleCanceledEventNotification)
                },
                {
                    "v1.subscription_schedule.completed", typeof(
                    Events.V1SubscriptionScheduleCompletedEventNotification)
                },
                {
                    "v1.subscription_schedule.created", typeof(
                    Events.V1SubscriptionScheduleCreatedEventNotification)
                },
                {
                    "v1.subscription_schedule.expiring", typeof(
                    Events.V1SubscriptionScheduleExpiringEventNotification)
                },
                {
                    "v1.subscription_schedule.phase_added", typeof(
                    Events.V1SubscriptionSchedulePhaseAddedEventNotification)
                },
                {
                    "v1.subscription_schedule.phase_default_tax_rates_changed", typeof(
                    Events.V1SubscriptionSchedulePhaseDefaultTaxRatesChangedEventNotification)
                },
                {
                    "v1.subscription_schedule.phase_end_date_changed", typeof(
                    Events.V1SubscriptionSchedulePhaseEndDateChangedEventNotification)
                },
                {
                    "v1.subscription_schedule.phase_removed", typeof(
                    Events.V1SubscriptionSchedulePhaseRemovedEventNotification)
                },
                {
                    "v1.subscription_schedule.phase_started", typeof(
                    Events.V1SubscriptionSchedulePhaseStartedEventNotification)
                },
                {
                    "v1.subscription_schedule.phase_trial_end_changed", typeof(
                    Events.V1SubscriptionSchedulePhaseTrialEndChangedEventNotification)
                },
                {
                    "v1.subscription_schedule.released", typeof(
                    Events.V1SubscriptionScheduleReleasedEventNotification)
                },
                {
                    "v1.subscription_schedule.updated", typeof(
                    Events.V1SubscriptionScheduleUpdatedEventNotification)
                },
                {
                    "v1.tax.settings.active", typeof(
                    Events.V1TaxSettingsActiveEventNotification)
                },
                {
                    "v1.tax.settings.pending", typeof(
                    Events.V1TaxSettingsPendingEventNotification)
                },
                {
                    "v1.tax.settings.updated", typeof(
                    Events.V1TaxSettingsUpdatedEventNotification)
                },
                { "v1.tax_rate.activated", typeof(Events.V1TaxRateActivatedEventNotification) },
                { "v1.tax_rate.created", typeof(Events.V1TaxRateCreatedEventNotification) },
                {
                    "v1.tax_rate.deactivated", typeof(
                    Events.V1TaxRateDeactivatedEventNotification)
                },
                { "v1.tax_rate.updated", typeof(Events.V1TaxRateUpdatedEventNotification) },
                {
                    "v1.terminal.reader.action_failed", typeof(
                    Events.V1TerminalReaderActionFailedEventNotification)
                },
                {
                    "v1.terminal.reader.action_succeeded", typeof(
                    Events.V1TerminalReaderActionSucceededEventNotification)
                },
                {
                    "v1.terminal.reader.action_updated", typeof(
                    Events.V1TerminalReaderActionUpdatedEventNotification)
                },
                {
                    "v1.test_helpers.test_clock.advancing", typeof(
                    Events.V1TestHelpersTestClockAdvancingEventNotification)
                },
                {
                    "v1.test_helpers.test_clock.created", typeof(
                    Events.V1TestHelpersTestClockCreatedEventNotification)
                },
                {
                    "v1.test_helpers.test_clock.deleted", typeof(
                    Events.V1TestHelpersTestClockDeletedEventNotification)
                },
                {
                    "v1.test_helpers.test_clock.internal_failure", typeof(
                    Events.V1TestHelpersTestClockInternalFailureEventNotification)
                },
                {
                    "v1.test_helpers.test_clock.ready", typeof(
                    Events.V1TestHelpersTestClockReadyEventNotification)
                },
                { "v1.topup.canceled", typeof(Events.V1TopupCanceledEventNotification) },
                { "v1.topup.created", typeof(Events.V1TopupCreatedEventNotification) },
                { "v1.topup.failed", typeof(Events.V1TopupFailedEventNotification) },
                { "v1.topup.reversed", typeof(Events.V1TopupReversedEventNotification) },
                { "v1.topup.succeeded", typeof(Events.V1TopupSucceededEventNotification) },
                { "v1.transfer.created", typeof(Events.V1TransferCreatedEventNotification) },
                { "v1.transfer.reversed", typeof(Events.V1TransferReversedEventNotification) },
                { "v1.transfer.updated", typeof(Events.V1TransferUpdatedEventNotification) },
                {
                    "v1.treasury.received_debit.failed", typeof(
                    Events.V1TreasuryReceivedDebitFailedEventNotification)
                },
                {
                    "v1.treasury.received_debit.succeeded", typeof(
                    Events.V1TreasuryReceivedDebitSucceededEventNotification)
                },
                {
                    "v2.billing.contract.activated", typeof(
                    Events.V2BillingContractActivatedEventNotification)
                },
                {
                    "v2.billing.contract.canceled", typeof(
                    Events.V2BillingContractCanceledEventNotification)
                },
                {
                    "v2.billing.contract.collection_blocked", typeof(
                    Events.V2BillingContractCollectionBlockedEventNotification)
                },
                {
                    "v2.billing.contract.collection_current", typeof(
                    Events.V2BillingContractCollectionCurrentEventNotification)
                },
                {
                    "v2.billing.contract.collection_past_due", typeof(
                    Events.V2BillingContractCollectionPastDueEventNotification)
                },
                {
                    "v2.billing.contract.collection_unpaid", typeof(
                    Events.V2BillingContractCollectionUnpaidEventNotification)
                },
                {
                    "v2.billing.contract.created", typeof(
                    Events.V2BillingContractCreatedEventNotification)
                },
                {
                    "v2.billing.contract.ended", typeof(
                    Events.V2BillingContractEndedEventNotification)
                },
                {
                    "v2.billing.contract.updated", typeof(
                    Events.V2BillingContractUpdatedEventNotification)
                },
                {
                    "v2.billing.contract_term.created", typeof(
                    Events.V2BillingContractTermCreatedEventNotification)
                },
                {
                    "v2.billing.contract_term.deleted", typeof(
                    Events.V2BillingContractTermDeletedEventNotification)
                },
                {
                    "v2.billing.contract_term.pricing_override_ended", typeof(
                    Events.V2BillingContractTermPricingOverrideEndedEventNotification)
                },
                {
                    "v2.billing.contract_term.pricing_override_started", typeof(
                    Events.V2BillingContractTermPricingOverrideStartedEventNotification)
                },
                {
                    "v2.billing.contract_term.recurring_price_ended", typeof(
                    Events.V2BillingContractTermRecurringPriceEndedEventNotification)
                },
                {
                    "v2.billing.contract_term.recurring_price_started", typeof(
                    Events.V2BillingContractTermRecurringPriceStartedEventNotification)
                },
                {
                    "v2.billing.contract_term.scheduled_fee_service_period_ended", typeof(
                    Events.V2BillingContractTermScheduledFeeServicePeriodEndedEventNotification)
                },
                {
                    "v2.billing.contract_term.scheduled_fee_service_period_started", typeof(
                    Events.V2BillingContractTermScheduledFeeServicePeriodStartedEventNotification)
                },
                {
                    "v2.billing.contract_term.updated", typeof(
                    Events.V2BillingContractTermUpdatedEventNotification)
                },
                {
                    "v2.billing.license_fee.created", typeof(
                    Events.V2BillingLicenseFeeCreatedEventNotification)
                },
                {
                    "v2.billing.license_fee.updated", typeof(
                    Events.V2BillingLicenseFeeUpdatedEventNotification)
                },
                {
                    "v2.billing.license_fee_version.created", typeof(
                    Events.V2BillingLicenseFeeVersionCreatedEventNotification)
                },
                {
                    "v2.billing.licensed_item.created", typeof(
                    Events.V2BillingLicensedItemCreatedEventNotification)
                },
                {
                    "v2.billing.licensed_item.updated", typeof(
                    Events.V2BillingLicensedItemUpdatedEventNotification)
                },
                {
                    "v2.billing.metered_item.created", typeof(
                    Events.V2BillingMeteredItemCreatedEventNotification)
                },
                {
                    "v2.billing.metered_item.updated", typeof(
                    Events.V2BillingMeteredItemUpdatedEventNotification)
                },
                {
                    "v2.billing.pricing_plan.created", typeof(
                    Events.V2BillingPricingPlanCreatedEventNotification)
                },
                {
                    "v2.billing.pricing_plan.updated", typeof(
                    Events.V2BillingPricingPlanUpdatedEventNotification)
                },
                {
                    "v2.billing.pricing_plan_component.created", typeof(
                    Events.V2BillingPricingPlanComponentCreatedEventNotification)
                },
                {
                    "v2.billing.pricing_plan_component.updated", typeof(
                    Events.V2BillingPricingPlanComponentUpdatedEventNotification)
                },
                {
                    "v2.billing.pricing_plan_subscription.collection_awaiting_customer_action", typeof(
                    Events.V2BillingPricingPlanSubscriptionCollectionAwaitingCustomerActionEventNotification)
                },
                {
                    "v2.billing.pricing_plan_subscription.collection_current", typeof(
                    Events.V2BillingPricingPlanSubscriptionCollectionCurrentEventNotification)
                },
                {
                    "v2.billing.pricing_plan_subscription.collection_past_due", typeof(
                    Events.V2BillingPricingPlanSubscriptionCollectionPastDueEventNotification)
                },
                {
                    "v2.billing.pricing_plan_subscription.collection_paused", typeof(
                    Events.V2BillingPricingPlanSubscriptionCollectionPausedEventNotification)
                },
                {
                    "v2.billing.pricing_plan_subscription.collection_unpaid", typeof(
                    Events.V2BillingPricingPlanSubscriptionCollectionUnpaidEventNotification)
                },
                {
                    "v2.billing.pricing_plan_subscription.servicing_activated", typeof(
                    Events.V2BillingPricingPlanSubscriptionServicingActivatedEventNotification)
                },
                {
                    "v2.billing.pricing_plan_subscription.servicing_canceled", typeof(
                    Events.V2BillingPricingPlanSubscriptionServicingCanceledEventNotification)
                },
                {
                    "v2.billing.pricing_plan_subscription.servicing_paused", typeof(
                    Events.V2BillingPricingPlanSubscriptionServicingPausedEventNotification)
                },
                {
                    "v2.billing.pricing_plan_version.created", typeof(
                    Events.V2BillingPricingPlanVersionCreatedEventNotification)
                },
                {
                    "v2.billing.rate_card.created", typeof(
                    Events.V2BillingRateCardCreatedEventNotification)
                },
                {
                    "v2.billing.rate_card.updated", typeof(
                    Events.V2BillingRateCardUpdatedEventNotification)
                },
                {
                    "v2.billing.rate_card_custom_pricing_unit_overage_rate.created", typeof(
                    Events.V2BillingRateCardCustomPricingUnitOverageRateCreatedEventNotification)
                },
                {
                    "v2.billing.rate_card_rate.created", typeof(
                    Events.V2BillingRateCardRateCreatedEventNotification)
                },
                {
                    "v2.billing.rate_card_subscription.activated", typeof(
                    Events.V2BillingRateCardSubscriptionActivatedEventNotification)
                },
                {
                    "v2.billing.rate_card_subscription.canceled", typeof(
                    Events.V2BillingRateCardSubscriptionCanceledEventNotification)
                },
                {
                    "v2.billing.rate_card_subscription.collection_awaiting_customer_action", typeof(
                    Events.V2BillingRateCardSubscriptionCollectionAwaitingCustomerActionEventNotification)
                },
                {
                    "v2.billing.rate_card_subscription.collection_current", typeof(
                    Events.V2BillingRateCardSubscriptionCollectionCurrentEventNotification)
                },
                {
                    "v2.billing.rate_card_subscription.collection_past_due", typeof(
                    Events.V2BillingRateCardSubscriptionCollectionPastDueEventNotification)
                },
                {
                    "v2.billing.rate_card_subscription.collection_paused", typeof(
                    Events.V2BillingRateCardSubscriptionCollectionPausedEventNotification)
                },
                {
                    "v2.billing.rate_card_subscription.collection_unpaid", typeof(
                    Events.V2BillingRateCardSubscriptionCollectionUnpaidEventNotification)
                },
                {
                    "v2.billing.rate_card_subscription.servicing_activated", typeof(
                    Events.V2BillingRateCardSubscriptionServicingActivatedEventNotification)
                },
                {
                    "v2.billing.rate_card_subscription.servicing_canceled", typeof(
                    Events.V2BillingRateCardSubscriptionServicingCanceledEventNotification)
                },
                {
                    "v2.billing.rate_card_subscription.servicing_paused", typeof(
                    Events.V2BillingRateCardSubscriptionServicingPausedEventNotification)
                },
                {
                    "v2.billing.rate_card_version.created", typeof(
                    Events.V2BillingRateCardVersionCreatedEventNotification)
                },
                {
                    "v2.commerce.product_catalog.imports.failed", typeof(
                    Events.V2CommerceProductCatalogImportsFailedEventNotification)
                },
                {
                    "v2.commerce.product_catalog.imports.processing", typeof(
                    Events.V2CommerceProductCatalogImportsProcessingEventNotification)
                },
                {
                    "v2.commerce.product_catalog.imports.succeeded", typeof(
                    Events.V2CommerceProductCatalogImportsSucceededEventNotification)
                },
                {
                    "v2.commerce.product_catalog.imports.succeeded_with_errors", typeof(
                    Events.V2CommerceProductCatalogImportsSucceededWithErrorsEventNotification)
                },
                {
                    "v2.core.account.closed", typeof(
                    Events.V2CoreAccountClosedEventNotification)
                },
                {
                    "v2.core.account.connected", typeof(
                    Events.V2CoreAccountConnectedEventNotification)
                },
                {
                    "v2.core.account.created", typeof(
                    Events.V2CoreAccountCreatedEventNotification)
                },
                {
                    "v2.core.account.disconnected", typeof(
                    Events.V2CoreAccountDisconnectedEventNotification)
                },
                {
                    "v2.core.account.updated", typeof(
                    Events.V2CoreAccountUpdatedEventNotification)
                },
                {
                    "v2.core.account[configuration.card_creator].capability_status_updated", typeof(
                    Events.V2CoreAccountIncludingConfigurationCardCreatorCapabilityStatusUpdatedEventNotification)
                },
                {
                    "v2.core.account[configuration.card_creator].updated", typeof(
                    Events.V2CoreAccountIncludingConfigurationCardCreatorUpdatedEventNotification)
                },
                {
                    "v2.core.account[configuration.customer].capability_status_updated", typeof(
                    Events.V2CoreAccountIncludingConfigurationCustomerCapabilityStatusUpdatedEventNotification)
                },
                {
                    "v2.core.account[configuration.customer].updated", typeof(
                    Events.V2CoreAccountIncludingConfigurationCustomerUpdatedEventNotification)
                },
                {
                    "v2.core.account[configuration.merchant].capability_status_updated", typeof(
                    Events.V2CoreAccountIncludingConfigurationMerchantCapabilityStatusUpdatedEventNotification)
                },
                {
                    "v2.core.account[configuration.merchant].updated", typeof(
                    Events.V2CoreAccountIncludingConfigurationMerchantUpdatedEventNotification)
                },
                {
                    "v2.core.account[configuration.money_manager].capability_status_updated", typeof(
                    Events.V2CoreAccountIncludingConfigurationMoneyManagerCapabilityStatusUpdatedEventNotification)
                },
                {
                    "v2.core.account[configuration.money_manager].updated", typeof(
                    Events.V2CoreAccountIncludingConfigurationMoneyManagerUpdatedEventNotification)
                },
                {
                    "v2.core.account[configuration.recipient].capability_status_updated", typeof(
                    Events.V2CoreAccountIncludingConfigurationRecipientCapabilityStatusUpdatedEventNotification)
                },
                {
                    "v2.core.account[configuration.recipient].updated", typeof(
                    Events.V2CoreAccountIncludingConfigurationRecipientUpdatedEventNotification)
                },
                {
                    "v2.core.account[defaults].updated", typeof(
                    Events.V2CoreAccountIncludingDefaultsUpdatedEventNotification)
                },
                {
                    "v2.core.account[future_requirements].updated", typeof(
                    Events.V2CoreAccountIncludingFutureRequirementsUpdatedEventNotification)
                },
                {
                    "v2.core.account[identity].updated", typeof(
                    Events.V2CoreAccountIncludingIdentityUpdatedEventNotification)
                },
                {
                    "v2.core.account[requirements].updated", typeof(
                    Events.V2CoreAccountIncludingRequirementsUpdatedEventNotification)
                },
                {
                    "v2.core.account_link.returned", typeof(
                    Events.V2CoreAccountLinkReturnedEventNotification)
                },
                {
                    "v2.core.account_merge.created", typeof(
                    Events.V2CoreAccountMergeCreatedEventNotification)
                },
                {
                    "v2.core.account_merge.failed", typeof(
                    Events.V2CoreAccountMergeFailedEventNotification)
                },
                {
                    "v2.core.account_merge.pending", typeof(
                    Events.V2CoreAccountMergePendingEventNotification)
                },
                {
                    "v2.core.account_merge.reverted", typeof(
                    Events.V2CoreAccountMergeRevertedEventNotification)
                },
                {
                    "v2.core.account_merge.succeeded", typeof(
                    Events.V2CoreAccountMergeSucceededEventNotification)
                },
                {
                    "v2.core.account_merge.updated", typeof(
                    Events.V2CoreAccountMergeUpdatedEventNotification)
                },
                {
                    "v2.core.account_person.created", typeof(
                    Events.V2CoreAccountPersonCreatedEventNotification)
                },
                {
                    "v2.core.account_person.deleted", typeof(
                    Events.V2CoreAccountPersonDeletedEventNotification)
                },
                {
                    "v2.core.account_person.updated", typeof(
                    Events.V2CoreAccountPersonUpdatedEventNotification)
                },
                {
                    "v2.core.account_signals.fraudulent_website_ready", typeof(
                    Events.V2CoreAccountSignalsFraudulentWebsiteReadyEventNotification)
                },
                {
                    "v2.core.approval_request.approved", typeof(
                    Events.V2CoreApprovalRequestApprovedEventNotification)
                },
                {
                    "v2.core.approval_request.canceled", typeof(
                    Events.V2CoreApprovalRequestCanceledEventNotification)
                },
                {
                    "v2.core.approval_request.created", typeof(
                    Events.V2CoreApprovalRequestCreatedEventNotification)
                },
                {
                    "v2.core.approval_request.expired", typeof(
                    Events.V2CoreApprovalRequestExpiredEventNotification)
                },
                {
                    "v2.core.approval_request.failed", typeof(
                    Events.V2CoreApprovalRequestFailedEventNotification)
                },
                {
                    "v2.core.approval_request.rejected", typeof(
                    Events.V2CoreApprovalRequestRejectedEventNotification)
                },
                {
                    "v2.core.approval_request.succeeded", typeof(
                    Events.V2CoreApprovalRequestSucceededEventNotification)
                },
                {
                    "v2.core.batch_job.batch_failed", typeof(
                    Events.V2CoreBatchJobBatchFailedEventNotification)
                },
                {
                    "v2.core.batch_job.canceled", typeof(
                    Events.V2CoreBatchJobCanceledEventNotification)
                },
                {
                    "v2.core.batch_job.completed", typeof(
                    Events.V2CoreBatchJobCompletedEventNotification)
                },
                {
                    "v2.core.batch_job.created", typeof(
                    Events.V2CoreBatchJobCreatedEventNotification)
                },
                {
                    "v2.core.batch_job.ready_for_upload", typeof(
                    Events.V2CoreBatchJobReadyForUploadEventNotification)
                },
                {
                    "v2.core.batch_job.timeout", typeof(
                    Events.V2CoreBatchJobTimeoutEventNotification)
                },
                {
                    "v2.core.batch_job.updated", typeof(
                    Events.V2CoreBatchJobUpdatedEventNotification)
                },
                {
                    "v2.core.batch_job.upload_timeout", typeof(
                    Events.V2CoreBatchJobUploadTimeoutEventNotification)
                },
                {
                    "v2.core.batch_job.validating", typeof(
                    Events.V2CoreBatchJobValidatingEventNotification)
                },
                {
                    "v2.core.batch_job.validation_failed", typeof(
                    Events.V2CoreBatchJobValidationFailedEventNotification)
                },
                {
                    "v2.core.claimable_sandbox.claimed", typeof(
                    Events.V2CoreClaimableSandboxClaimedEventNotification)
                },
                {
                    "v2.core.claimable_sandbox.created", typeof(
                    Events.V2CoreClaimableSandboxCreatedEventNotification)
                },
                {
                    "v2.core.claimable_sandbox.expired", typeof(
                    Events.V2CoreClaimableSandboxExpiredEventNotification)
                },
                {
                    "v2.core.claimable_sandbox.expiring", typeof(
                    Events.V2CoreClaimableSandboxExpiringEventNotification)
                },
                {
                    "v2.core.claimable_sandbox.updated", typeof(
                    Events.V2CoreClaimableSandboxUpdatedEventNotification)
                },
                {
                    "v2.core.event_destination.ping", typeof(
                    Events.V2CoreEventDestinationPingEventNotification)
                },
                {
                    "v2.core.health.api_error.firing", typeof(
                    Events.V2CoreHealthApiErrorFiringEventNotification)
                },
                {
                    "v2.core.health.api_error.resolved", typeof(
                    Events.V2CoreHealthApiErrorResolvedEventNotification)
                },
                {
                    "v2.core.health.api_latency.firing", typeof(
                    Events.V2CoreHealthApiLatencyFiringEventNotification)
                },
                {
                    "v2.core.health.api_latency.resolved", typeof(
                    Events.V2CoreHealthApiLatencyResolvedEventNotification)
                },
                {
                    "v2.core.health.authorization_rate_drop.firing", typeof(
                    Events.V2CoreHealthAuthorizationRateDropFiringEventNotification)
                },
                {
                    "v2.core.health.authorization_rate_drop.resolved", typeof(
                    Events.V2CoreHealthAuthorizationRateDropResolvedEventNotification)
                },
                {
                    "v2.core.health.custom_payment_method_adapter_degraded.firing", typeof(
                    Events.V2CoreHealthCustomPaymentMethodAdapterDegradedFiringEventNotification)
                },
                {
                    "v2.core.health.custom_payment_method_adapter_degraded.resolved", typeof(
                    Events.V2CoreHealthCustomPaymentMethodAdapterDegradedResolvedEventNotification)
                },
                {
                    "v2.core.health.elements_error.firing", typeof(
                    Events.V2CoreHealthElementsErrorFiringEventNotification)
                },
                {
                    "v2.core.health.elements_error.resolved", typeof(
                    Events.V2CoreHealthElementsErrorResolvedEventNotification)
                },
                {
                    "v2.core.health.event_generation_failure.resolved", typeof(
                    Events.V2CoreHealthEventGenerationFailureResolvedEventNotification)
                },
                {
                    "v2.core.health.fraud_rate.increased", typeof(
                    Events.V2CoreHealthFraudRateIncreasedEventNotification)
                },
                {
                    "v2.core.health.invoice_count_dropped.firing", typeof(
                    Events.V2CoreHealthInvoiceCountDroppedFiringEventNotification)
                },
                {
                    "v2.core.health.invoice_count_dropped.resolved", typeof(
                    Events.V2CoreHealthInvoiceCountDroppedResolvedEventNotification)
                },
                {
                    "v2.core.health.issuing_authorization_request_errors.firing", typeof(
                    Events.V2CoreHealthIssuingAuthorizationRequestErrorsFiringEventNotification)
                },
                {
                    "v2.core.health.issuing_authorization_request_errors.resolved", typeof(
                    Events.V2CoreHealthIssuingAuthorizationRequestErrorsResolvedEventNotification)
                },
                {
                    "v2.core.health.issuing_authorization_request_timeout.firing", typeof(
                    Events.V2CoreHealthIssuingAuthorizationRequestTimeoutFiringEventNotification)
                },
                {
                    "v2.core.health.issuing_authorization_request_timeout.resolved", typeof(
                    Events.V2CoreHealthIssuingAuthorizationRequestTimeoutResolvedEventNotification)
                },
                {
                    "v2.core.health.meter_event_summaries_delayed.firing", typeof(
                    Events.V2CoreHealthMeterEventSummariesDelayedFiringEventNotification)
                },
                {
                    "v2.core.health.meter_event_summaries_delayed.resolved", typeof(
                    Events.V2CoreHealthMeterEventSummariesDelayedResolvedEventNotification)
                },
                {
                    "v2.core.health.metronome_notification_latency.firing", typeof(
                    Events.V2CoreHealthMetronomeNotificationLatencyFiringEventNotification)
                },
                {
                    "v2.core.health.metronome_notification_latency.resolved", typeof(
                    Events.V2CoreHealthMetronomeNotificationLatencyResolvedEventNotification)
                },
                {
                    "v2.core.health.payment_method_error.firing", typeof(
                    Events.V2CoreHealthPaymentMethodErrorFiringEventNotification)
                },
                {
                    "v2.core.health.payment_method_error.resolved", typeof(
                    Events.V2CoreHealthPaymentMethodErrorResolvedEventNotification)
                },
                {
                    "v2.core.health.payment_method_maintenance_window.rescheduled", typeof(
                    Events.V2CoreHealthPaymentMethodMaintenanceWindowRescheduledEventNotification)
                },
                {
                    "v2.core.health.payment_method_maintenance_window.scheduled", typeof(
                    Events.V2CoreHealthPaymentMethodMaintenanceWindowScheduledEventNotification)
                },
                {
                    "v2.core.health.sepa_debit_delayed.firing", typeof(
                    Events.V2CoreHealthSepaDebitDelayedFiringEventNotification)
                },
                {
                    "v2.core.health.sepa_debit_delayed.resolved", typeof(
                    Events.V2CoreHealthSepaDebitDelayedResolvedEventNotification)
                },
                {
                    "v2.core.health.traffic_volume_drop.firing", typeof(
                    Events.V2CoreHealthTrafficVolumeDropFiringEventNotification)
                },
                {
                    "v2.core.health.traffic_volume_drop.resolved", typeof(
                    Events.V2CoreHealthTrafficVolumeDropResolvedEventNotification)
                },
                {
                    "v2.core.health.webhook_latency.firing", typeof(
                    Events.V2CoreHealthWebhookLatencyFiringEventNotification)
                },
                {
                    "v2.core.health.webhook_latency.resolved", typeof(
                    Events.V2CoreHealthWebhookLatencyResolvedEventNotification)
                },
                {
                    "v2.core.vault.network_token.activated", typeof(
                    Events.V2CoreVaultNetworkTokenActivatedEventNotification)
                },
                {
                    "v2.core.vault.network_token.authorization_requirements_changed", typeof(
                    Events.V2CoreVaultNetworkTokenAuthorizationRequirementsChangedEventNotification)
                },
                {
                    "v2.core.vault.network_token.deactivated", typeof(
                    Events.V2CoreVaultNetworkTokenDeactivatedEventNotification)
                },
                {
                    "v2.core.vault.network_token.details_updated", typeof(
                    Events.V2CoreVaultNetworkTokenDetailsUpdatedEventNotification)
                },
                {
                    "v2.core.vault.network_token.suspended", typeof(
                    Events.V2CoreVaultNetworkTokenSuspendedEventNotification)
                },
                {
                    "v2.core.vault.network_token.underlying_card_updated", typeof(
                    Events.V2CoreVaultNetworkTokenUnderlyingCardUpdatedEventNotification)
                },
                {
                    "v2.core.vault.outbound_route.created", typeof(
                    Events.V2CoreVaultOutboundRouteCreatedEventNotification)
                },
                {
                    "v2.core.vault.outbound_route.deleted", typeof(
                    Events.V2CoreVaultOutboundRouteDeletedEventNotification)
                },
                {
                    "v2.core.vault.outbound_route.updated", typeof(
                    Events.V2CoreVaultOutboundRouteUpdatedEventNotification)
                },
                {
                    "v2.data.query_run.created", typeof(
                    Events.V2DataQueryRunCreatedEventNotification)
                },
                {
                    "v2.data.query_run.failed", typeof(
                    Events.V2DataQueryRunFailedEventNotification)
                },
                {
                    "v2.data.query_run.succeeded", typeof(
                    Events.V2DataQueryRunSucceededEventNotification)
                },
                {
                    "v2.data.query_run.updated", typeof(
                    Events.V2DataQueryRunUpdatedEventNotification)
                },
                {
                    "v2.data.report_run.created", typeof(
                    Events.V2DataReportRunCreatedEventNotification)
                },
                {
                    "v2.data.report_run.failed", typeof(
                    Events.V2DataReportRunFailedEventNotification)
                },
                {
                    "v2.data.report_run.succeeded", typeof(
                    Events.V2DataReportRunSucceededEventNotification)
                },
                {
                    "v2.data.report_run.updated", typeof(
                    Events.V2DataReportRunUpdatedEventNotification)
                },
                {
                    "v2.data.reporting.query_run.created", typeof(
                    Events.V2DataReportingQueryRunCreatedEventNotification)
                },
                {
                    "v2.data.reporting.query_run.failed", typeof(
                    Events.V2DataReportingQueryRunFailedEventNotification)
                },
                {
                    "v2.data.reporting.query_run.succeeded", typeof(
                    Events.V2DataReportingQueryRunSucceededEventNotification)
                },
                {
                    "v2.data.reporting.query_run.updated", typeof(
                    Events.V2DataReportingQueryRunUpdatedEventNotification)
                },
                {
                    "v2.extend.extension_run.failed", typeof(
                    Events.V2ExtendExtensionRunFailedEventNotification)
                },
                {
                    "v2.extend.object_definition.created", typeof(
                    Events.V2ExtendObjectDefinitionCreatedEventNotification)
                },
                {
                    "v2.extend.object_definition_version.created", typeof(
                    Events.V2ExtendObjectDefinitionVersionCreatedEventNotification)
                },
                {
                    "v2.extend.workflow_run.failed", typeof(
                    Events.V2ExtendWorkflowRunFailedEventNotification)
                },
                {
                    "v2.extend.workflow_run.started", typeof(
                    Events.V2ExtendWorkflowRunStartedEventNotification)
                },
                {
                    "v2.extend.workflow_run.succeeded", typeof(
                    Events.V2ExtendWorkflowRunSucceededEventNotification)
                },
                { "v2.iam.api_key.created", typeof(Events.V2IamApiKeyCreatedEventNotification) },
                {
                    "v2.iam.api_key.default_secret_revealed", typeof(
                    Events.V2IamApiKeyDefaultSecretRevealedEventNotification)
                },
                { "v2.iam.api_key.expired", typeof(Events.V2IamApiKeyExpiredEventNotification) },
                {
                    "v2.iam.api_key.permissions_updated", typeof(
                    Events.V2IamApiKeyPermissionsUpdatedEventNotification)
                },
                { "v2.iam.api_key.rotated", typeof(Events.V2IamApiKeyRotatedEventNotification) },
                { "v2.iam.api_key.updated", typeof(Events.V2IamApiKeyUpdatedEventNotification) },
                {
                    "v2.iam.stripe_access_grant.approved", typeof(
                    Events.V2IamStripeAccessGrantApprovedEventNotification)
                },
                {
                    "v2.iam.stripe_access_grant.canceled", typeof(
                    Events.V2IamStripeAccessGrantCanceledEventNotification)
                },
                {
                    "v2.iam.stripe_access_grant.denied", typeof(
                    Events.V2IamStripeAccessGrantDeniedEventNotification)
                },
                {
                    "v2.iam.stripe_access_grant.removed", typeof(
                    Events.V2IamStripeAccessGrantRemovedEventNotification)
                },
                {
                    "v2.iam.stripe_access_grant.requested", typeof(
                    Events.V2IamStripeAccessGrantRequestedEventNotification)
                },
                {
                    "v2.iam.stripe_access_grant.updated", typeof(
                    Events.V2IamStripeAccessGrantUpdatedEventNotification)
                },
                {
                    "v2.money_management.adjustment.created", typeof(
                    Events.V2MoneyManagementAdjustmentCreatedEventNotification)
                },
                {
                    "v2.money_management.debit_dispute.failed", typeof(
                    Events.V2MoneyManagementDebitDisputeFailedEventNotification)
                },
                {
                    "v2.money_management.debit_dispute.submitted", typeof(
                    Events.V2MoneyManagementDebitDisputeSubmittedEventNotification)
                },
                {
                    "v2.money_management.debit_dispute.succeeded", typeof(
                    Events.V2MoneyManagementDebitDisputeSucceededEventNotification)
                },
                {
                    "v2.money_management.dispute.created", typeof(
                    Events.V2MoneyManagementDisputeCreatedEventNotification)
                },
                {
                    "v2.money_management.dispute.lost", typeof(
                    Events.V2MoneyManagementDisputeLostEventNotification)
                },
                {
                    "v2.money_management.dispute.updated", typeof(
                    Events.V2MoneyManagementDisputeUpdatedEventNotification)
                },
                {
                    "v2.money_management.dispute.won", typeof(
                    Events.V2MoneyManagementDisputeWonEventNotification)
                },
                {
                    "v2.money_management.dispute_adjustment.created", typeof(
                    Events.V2MoneyManagementDisputeAdjustmentCreatedEventNotification)
                },
                {
                    "v2.money_management.earned_credit.succeeded", typeof(
                    Events.V2MoneyManagementEarnedCreditSucceededEventNotification)
                },
                {
                    "v2.money_management.financial_account.created", typeof(
                    Events.V2MoneyManagementFinancialAccountCreatedEventNotification)
                },
                {
                    "v2.money_management.financial_account.updated", typeof(
                    Events.V2MoneyManagementFinancialAccountUpdatedEventNotification)
                },
                {
                    "v2.money_management.financial_account.wallet_export.completed", typeof(
                    Events.V2MoneyManagementFinancialAccountWalletExportCompletedEventNotification)
                },
                {
                    "v2.money_management.financial_account.wallet_export.pending", typeof(
                    Events.V2MoneyManagementFinancialAccountWalletExportPendingEventNotification)
                },
                {
                    "v2.money_management.financial_account.wallet_export.ready", typeof(
                    Events.V2MoneyManagementFinancialAccountWalletExportReadyEventNotification)
                },
                {
                    "v2.money_management.financial_account_statement.created", typeof(
                    Events.V2MoneyManagementFinancialAccountStatementCreatedEventNotification)
                },
                {
                    "v2.money_management.financial_account_statement.restated", typeof(
                    Events.V2MoneyManagementFinancialAccountStatementRestatedEventNotification)
                },
                {
                    "v2.money_management.financial_address.activated", typeof(
                    Events.V2MoneyManagementFinancialAddressActivatedEventNotification)
                },
                {
                    "v2.money_management.financial_address.failed", typeof(
                    Events.V2MoneyManagementFinancialAddressFailedEventNotification)
                },
                {
                    "v2.money_management.funding_intent.canceled", typeof(
                    Events.V2MoneyManagementFundingIntentCanceledEventNotification)
                },
                {
                    "v2.money_management.funding_intent.created", typeof(
                    Events.V2MoneyManagementFundingIntentCreatedEventNotification)
                },
                {
                    "v2.money_management.funding_intent.processing", typeof(
                    Events.V2MoneyManagementFundingIntentProcessingEventNotification)
                },
                {
                    "v2.money_management.funding_intent.requires_action", typeof(
                    Events.V2MoneyManagementFundingIntentRequiresActionEventNotification)
                },
                {
                    "v2.money_management.funding_intent.requires_confirmation", typeof(
                    Events.V2MoneyManagementFundingIntentRequiresConfirmationEventNotification)
                },
                {
                    "v2.money_management.funding_intent.succeeded", typeof(
                    Events.V2MoneyManagementFundingIntentSucceededEventNotification)
                },
                {
                    "v2.money_management.funding_intent.updated", typeof(
                    Events.V2MoneyManagementFundingIntentUpdatedEventNotification)
                },
                {
                    "v2.money_management.funding_intent.validating", typeof(
                    Events.V2MoneyManagementFundingIntentValidatingEventNotification)
                },
                {
                    "v2.money_management.inbound_funding.available", typeof(
                    Events.V2MoneyManagementInboundFundingAvailableEventNotification)
                },
                {
                    "v2.money_management.inbound_funding.check_failed", typeof(
                    Events.V2MoneyManagementInboundFundingCheckFailedEventNotification)
                },
                {
                    "v2.money_management.inbound_funding.check_processing", typeof(
                    Events.V2MoneyManagementInboundFundingCheckProcessingEventNotification)
                },
                {
                    "v2.money_management.inbound_funding.check_queued", typeof(
                    Events.V2MoneyManagementInboundFundingCheckQueuedEventNotification)
                },
                {
                    "v2.money_management.inbound_funding.check_returned", typeof(
                    Events.V2MoneyManagementInboundFundingCheckReturnedEventNotification)
                },
                {
                    "v2.money_management.inbound_funding.check_succeeded", typeof(
                    Events.V2MoneyManagementInboundFundingCheckSucceededEventNotification)
                },
                {
                    "v2.money_management.inbound_funding.created", typeof(
                    Events.V2MoneyManagementInboundFundingCreatedEventNotification)
                },
                {
                    "v2.money_management.inbound_funding.updated", typeof(
                    Events.V2MoneyManagementInboundFundingUpdatedEventNotification)
                },
                {
                    "v2.money_management.inbound_transfer.available", typeof(
                    Events.V2MoneyManagementInboundTransferAvailableEventNotification)
                },
                {
                    "v2.money_management.inbound_transfer.bank_debit_failed", typeof(
                    Events.V2MoneyManagementInboundTransferBankDebitFailedEventNotification)
                },
                {
                    "v2.money_management.inbound_transfer.bank_debit_processing", typeof(
                    Events.V2MoneyManagementInboundTransferBankDebitProcessingEventNotification)
                },
                {
                    "v2.money_management.inbound_transfer.bank_debit_queued", typeof(
                    Events.V2MoneyManagementInboundTransferBankDebitQueuedEventNotification)
                },
                {
                    "v2.money_management.inbound_transfer.bank_debit_returned", typeof(
                    Events.V2MoneyManagementInboundTransferBankDebitReturnedEventNotification)
                },
                {
                    "v2.money_management.inbound_transfer.bank_debit_succeeded", typeof(
                    Events.V2MoneyManagementInboundTransferBankDebitSucceededEventNotification)
                },
                {
                    "v2.money_management.inbound_transfer_mandate.activated", typeof(
                    Events.V2MoneyManagementInboundTransferMandateActivatedEventNotification)
                },
                {
                    "v2.money_management.inbound_transfer_mandate.created", typeof(
                    Events.V2MoneyManagementInboundTransferMandateCreatedEventNotification)
                },
                {
                    "v2.money_management.inbound_transfer_mandate.expired", typeof(
                    Events.V2MoneyManagementInboundTransferMandateExpiredEventNotification)
                },
                {
                    "v2.money_management.inbound_transfer_mandate.refused", typeof(
                    Events.V2MoneyManagementInboundTransferMandateRefusedEventNotification)
                },
                {
                    "v2.money_management.inbound_transfer_mandate.revoked", typeof(
                    Events.V2MoneyManagementInboundTransferMandateRevokedEventNotification)
                },
                {
                    "v2.money_management.outbound_payment.canceled", typeof(
                    Events.V2MoneyManagementOutboundPaymentCanceledEventNotification)
                },
                {
                    "v2.money_management.outbound_payment.created", typeof(
                    Events.V2MoneyManagementOutboundPaymentCreatedEventNotification)
                },
                {
                    "v2.money_management.outbound_payment.failed", typeof(
                    Events.V2MoneyManagementOutboundPaymentFailedEventNotification)
                },
                {
                    "v2.money_management.outbound_payment.posted", typeof(
                    Events.V2MoneyManagementOutboundPaymentPostedEventNotification)
                },
                {
                    "v2.money_management.outbound_payment.returned", typeof(
                    Events.V2MoneyManagementOutboundPaymentReturnedEventNotification)
                },
                {
                    "v2.money_management.outbound_payment.under_review", typeof(
                    Events.V2MoneyManagementOutboundPaymentUnderReviewEventNotification)
                },
                {
                    "v2.money_management.outbound_payment.updated", typeof(
                    Events.V2MoneyManagementOutboundPaymentUpdatedEventNotification)
                },
                {
                    "v2.money_management.outbound_transfer.canceled", typeof(
                    Events.V2MoneyManagementOutboundTransferCanceledEventNotification)
                },
                {
                    "v2.money_management.outbound_transfer.created", typeof(
                    Events.V2MoneyManagementOutboundTransferCreatedEventNotification)
                },
                {
                    "v2.money_management.outbound_transfer.failed", typeof(
                    Events.V2MoneyManagementOutboundTransferFailedEventNotification)
                },
                {
                    "v2.money_management.outbound_transfer.posted", typeof(
                    Events.V2MoneyManagementOutboundTransferPostedEventNotification)
                },
                {
                    "v2.money_management.outbound_transfer.returned", typeof(
                    Events.V2MoneyManagementOutboundTransferReturnedEventNotification)
                },
                {
                    "v2.money_management.outbound_transfer.under_review", typeof(
                    Events.V2MoneyManagementOutboundTransferUnderReviewEventNotification)
                },
                {
                    "v2.money_management.outbound_transfer.updated", typeof(
                    Events.V2MoneyManagementOutboundTransferUpdatedEventNotification)
                },
                {
                    "v2.money_management.payout_intent.canceled", typeof(
                    Events.V2MoneyManagementPayoutIntentCanceledEventNotification)
                },
                {
                    "v2.money_management.payout_intent.created", typeof(
                    Events.V2MoneyManagementPayoutIntentCreatedEventNotification)
                },
                {
                    "v2.money_management.payout_intent.pending", typeof(
                    Events.V2MoneyManagementPayoutIntentPendingEventNotification)
                },
                {
                    "v2.money_management.payout_intent.posted", typeof(
                    Events.V2MoneyManagementPayoutIntentPostedEventNotification)
                },
                {
                    "v2.money_management.payout_intent.processing", typeof(
                    Events.V2MoneyManagementPayoutIntentProcessingEventNotification)
                },
                {
                    "v2.money_management.payout_intent.requires_action", typeof(
                    Events.V2MoneyManagementPayoutIntentRequiresActionEventNotification)
                },
                {
                    "v2.money_management.payout_intent.updated", typeof(
                    Events.V2MoneyManagementPayoutIntentUpdatedEventNotification)
                },
                {
                    "v2.money_management.payout_method.created", typeof(
                    Events.V2MoneyManagementPayoutMethodCreatedEventNotification)
                },
                {
                    "v2.money_management.payout_method.updated", typeof(
                    Events.V2MoneyManagementPayoutMethodUpdatedEventNotification)
                },
                {
                    "v2.money_management.received_credit.available", typeof(
                    Events.V2MoneyManagementReceivedCreditAvailableEventNotification)
                },
                {
                    "v2.money_management.received_credit.failed", typeof(
                    Events.V2MoneyManagementReceivedCreditFailedEventNotification)
                },
                {
                    "v2.money_management.received_credit.returned", typeof(
                    Events.V2MoneyManagementReceivedCreditReturnedEventNotification)
                },
                {
                    "v2.money_management.received_credit.succeeded", typeof(
                    Events.V2MoneyManagementReceivedCreditSucceededEventNotification)
                },
                {
                    "v2.money_management.received_debit.canceled", typeof(
                    Events.V2MoneyManagementReceivedDebitCanceledEventNotification)
                },
                {
                    "v2.money_management.received_debit.created", typeof(
                    Events.V2MoneyManagementReceivedDebitCreatedEventNotification)
                },
                {
                    "v2.money_management.received_debit.failed", typeof(
                    Events.V2MoneyManagementReceivedDebitFailedEventNotification)
                },
                {
                    "v2.money_management.received_debit.pending", typeof(
                    Events.V2MoneyManagementReceivedDebitPendingEventNotification)
                },
                {
                    "v2.money_management.received_debit.scheduled", typeof(
                    Events.V2MoneyManagementReceivedDebitScheduledEventNotification)
                },
                {
                    "v2.money_management.received_debit.succeeded", typeof(
                    Events.V2MoneyManagementReceivedDebitSucceededEventNotification)
                },
                {
                    "v2.money_management.received_debit.updated", typeof(
                    Events.V2MoneyManagementReceivedDebitUpdatedEventNotification)
                },
                {
                    "v2.money_management.received_debit_mandate.canceled", typeof(
                    Events.V2MoneyManagementReceivedDebitMandateCanceledEventNotification)
                },
                {
                    "v2.money_management.received_debit_mandate.created", typeof(
                    Events.V2MoneyManagementReceivedDebitMandateCreatedEventNotification)
                },
                {
                    "v2.money_management.received_debit_mandate.expired", typeof(
                    Events.V2MoneyManagementReceivedDebitMandateExpiredEventNotification)
                },
                {
                    "v2.money_management.received_debit_mandate.pending_cancellation", typeof(
                    Events.V2MoneyManagementReceivedDebitMandatePendingCancellationEventNotification)
                },
                {
                    "v2.money_management.received_debit_mandate.updated", typeof(
                    Events.V2MoneyManagementReceivedDebitMandateUpdatedEventNotification)
                },
                {
                    "v2.money_management.recipient_verification.created", typeof(
                    Events.V2MoneyManagementRecipientVerificationCreatedEventNotification)
                },
                {
                    "v2.money_management.recipient_verification.updated", typeof(
                    Events.V2MoneyManagementRecipientVerificationUpdatedEventNotification)
                },
                {
                    "v2.money_management.reward_program.reward_earned", typeof(
                    Events.V2MoneyManagementRewardProgramRewardEarnedEventNotification)
                },
                {
                    "v2.money_management.reward_program.reward_reversed", typeof(
                    Events.V2MoneyManagementRewardProgramRewardReversedEventNotification)
                },
                {
                    "v2.money_management.spending_mandate.canceled", typeof(
                    Events.V2MoneyManagementSpendingMandateCanceledEventNotification)
                },
                {
                    "v2.money_management.spending_mandate.created", typeof(
                    Events.V2MoneyManagementSpendingMandateCreatedEventNotification)
                },
                {
                    "v2.money_management.spending_mandate.expired", typeof(
                    Events.V2MoneyManagementSpendingMandateExpiredEventNotification)
                },
                {
                    "v2.money_management.spending_mandate.pending_cancellation", typeof(
                    Events.V2MoneyManagementSpendingMandatePendingCancellationEventNotification)
                },
                {
                    "v2.money_management.spending_mandate.updated", typeof(
                    Events.V2MoneyManagementSpendingMandateUpdatedEventNotification)
                },
                {
                    "v2.money_management.transaction.created", typeof(
                    Events.V2MoneyManagementTransactionCreatedEventNotification)
                },
                {
                    "v2.money_management.transaction.updated", typeof(
                    Events.V2MoneyManagementTransactionUpdatedEventNotification)
                },
                {
                    "v2.orchestrated_commerce.agreement.confirmed", typeof(
                    Events.V2OrchestratedCommerceAgreementConfirmedEventNotification)
                },
                {
                    "v2.orchestrated_commerce.agreement.created", typeof(
                    Events.V2OrchestratedCommerceAgreementCreatedEventNotification)
                },
                {
                    "v2.orchestrated_commerce.agreement.partially_confirmed", typeof(
                    Events.V2OrchestratedCommerceAgreementPartiallyConfirmedEventNotification)
                },
                {
                    "v2.orchestrated_commerce.agreement.terminated", typeof(
                    Events.V2OrchestratedCommerceAgreementTerminatedEventNotification)
                },
                {
                    "v2.payments.off_session_payment.attempt_failed", typeof(
                    Events.V2PaymentsOffSessionPaymentAttemptFailedEventNotification)
                },
                {
                    "v2.payments.off_session_payment.attempt_started", typeof(
                    Events.V2PaymentsOffSessionPaymentAttemptStartedEventNotification)
                },
                {
                    "v2.payments.off_session_payment.canceled", typeof(
                    Events.V2PaymentsOffSessionPaymentCanceledEventNotification)
                },
                {
                    "v2.payments.off_session_payment.created", typeof(
                    Events.V2PaymentsOffSessionPaymentCreatedEventNotification)
                },
                {
                    "v2.payments.off_session_payment.failed", typeof(
                    Events.V2PaymentsOffSessionPaymentFailedEventNotification)
                },
                {
                    "v2.payments.off_session_payment.paused", typeof(
                    Events.V2PaymentsOffSessionPaymentPausedEventNotification)
                },
                {
                    "v2.payments.off_session_payment.resumed", typeof(
                    Events.V2PaymentsOffSessionPaymentResumedEventNotification)
                },
                {
                    "v2.payments.off_session_payment.succeeded", typeof(
                    Events.V2PaymentsOffSessionPaymentSucceededEventNotification)
                },
                {
                    "v2.payments.settlement_allocation_intent.canceled", typeof(
                    Events.V2PaymentsSettlementAllocationIntentCanceledEventNotification)
                },
                {
                    "v2.payments.settlement_allocation_intent.created", typeof(
                    Events.V2PaymentsSettlementAllocationIntentCreatedEventNotification)
                },
                {
                    "v2.payments.settlement_allocation_intent.errored", typeof(
                    Events.V2PaymentsSettlementAllocationIntentErroredEventNotification)
                },
                {
                    "v2.payments.settlement_allocation_intent.funds_not_received", typeof(
                    Events.V2PaymentsSettlementAllocationIntentFundsNotReceivedEventNotification)
                },
                {
                    "v2.payments.settlement_allocation_intent.matched", typeof(
                    Events.V2PaymentsSettlementAllocationIntentMatchedEventNotification)
                },
                {
                    "v2.payments.settlement_allocation_intent.not_found", typeof(
                    Events.V2PaymentsSettlementAllocationIntentNotFoundEventNotification)
                },
                {
                    "v2.payments.settlement_allocation_intent.settled", typeof(
                    Events.V2PaymentsSettlementAllocationIntentSettledEventNotification)
                },
                {
                    "v2.payments.settlement_allocation_intent.submitted", typeof(
                    Events.V2PaymentsSettlementAllocationIntentSubmittedEventNotification)
                },
                {
                    "v2.payments.settlement_allocation_intent_split.canceled", typeof(
                    Events.V2PaymentsSettlementAllocationIntentSplitCanceledEventNotification)
                },
                {
                    "v2.payments.settlement_allocation_intent_split.created", typeof(
                    Events.V2PaymentsSettlementAllocationIntentSplitCreatedEventNotification)
                },
                {
                    "v2.payments.settlement_allocation_intent_split.settled", typeof(
                    Events.V2PaymentsSettlementAllocationIntentSplitSettledEventNotification)
                },
                {
                    "v2.reporting.report_run.created", typeof(
                    Events.V2ReportingReportRunCreatedEventNotification)
                },
                {
                    "v2.reporting.report_run.failed", typeof(
                    Events.V2ReportingReportRunFailedEventNotification)
                },
                {
                    "v2.reporting.report_run.succeeded", typeof(
                    Events.V2ReportingReportRunSucceededEventNotification)
                },
                {
                    "v2.reporting.report_run.updated", typeof(
                    Events.V2ReportingReportRunUpdatedEventNotification)
                },
                {
                    "v2.risk.evaluation_outcome.delinquency_ready", typeof(
                    Events.V2RiskEvaluationOutcomeDelinquencyReadyEventNotification)
                },
                {
                    "v2.signals.account_evaluation.complete", typeof(
                    Events.V2SignalsAccountEvaluationCompleteEventNotification)
                },
                {
                    "v2.signals.account_signal.customer_risk_ready", typeof(
                    Events.V2SignalsAccountSignalCustomerRiskReadyEventNotification)
                },
                {
                    "v2.signals.account_signal.fraudulent_merchant_ready", typeof(
                    Events.V2SignalsAccountSignalFraudulentMerchantReadyEventNotification)
                },
                {
                    "v2.signals.account_signal.fraudulent_website_ready", typeof(
                    Events.V2SignalsAccountSignalFraudulentWebsiteReadyEventNotification)
                },
                {
                    "v2.signals.account_signal.merchant_delinquency_ready", typeof(
                    Events.V2SignalsAccountSignalMerchantDelinquencyReadyEventNotification)
                },
                {
                    "v2.signals.account_signal.payment_delinquency_exposure_ready", typeof(
                    Events.V2SignalsAccountSignalPaymentDelinquencyExposureReadyEventNotification)
                },
                {
                    "v2.signals.payment_retry_evaluation.canceled", typeof(
                    Events.V2SignalsPaymentRetryEvaluationCanceledEventNotification)
                },
                {
                    "v2.signals.payment_retry_evaluation.completed", typeof(
                    Events.V2SignalsPaymentRetryEvaluationCompletedEventNotification)
                },
                {
                    "v2.signals.payment_retry_evaluation.created", typeof(
                    Events.V2SignalsPaymentRetryEvaluationCreatedEventNotification)
                },
                {
                    "v2.signals.payment_retry_evaluation.expired", typeof(
                    Events.V2SignalsPaymentRetryEvaluationExpiredEventNotification)
                },
                {
                    "v2.signals.payment_retry_evaluation.updated", typeof(
                    Events.V2SignalsPaymentRetryEvaluationUpdatedEventNotification)
                },
                {
                    "v2.signals.payment_retry_evaluations.retry_recommended", typeof(
                    Events.V2SignalsPaymentRetryEvaluationsRetryRecommendedEventNotification)
                },

                // V2EventNotificationsToTypes: The end of the section generated from our OpenAPI spec
            });

        /// <summary>
        /// Returns the concrete type to use, given a potential type and the value of the `object`
        /// key in a JSON payload.
        /// </summary>
        /// <param name="potentialType">Potential type. Can be a concrete type or an interface.</param>
        /// <param name="objectValue">Value of the `object` key in the JSON payload.</param>
        /// <returns>The concrete type to use, or `null`.</returns>
        public static Type GetConcreteType(Type potentialType, string objectValue)
        {
            if (potentialType != null && !potentialType.GetTypeInfo().IsInterface)
            {
                // Potential type is already a concrete type, return it.
                return potentialType;
            }

            Type concreteType = null;

            if (!string.IsNullOrEmpty(objectValue) &&
                ObjectsToTypes.TryGetValue(objectValue, out concreteType))
            {
                // Found a concrete type matching the value of the `object` key, check if it's
                // compatible with the interface.
                if (potentialType.GetTypeInfo().IsAssignableFrom(concreteType.GetTypeInfo()))
                {
                    return concreteType;
                }
            }

            return null;
        }

        public static Type GetConcreteV2EventType(string typeValue)
        {
            Type concreteType = null;
            if (!string.IsNullOrEmpty(typeValue))
            {
                V2EventsToTypes.TryGetValue(typeValue, out concreteType);
            }

            return concreteType;
        }

        public static Type GetConcreteV2EventNotificationType(string typeValue)
        {
            Type concreteType = null;
            if (!string.IsNullOrEmpty(typeValue))
            {
                V2EventNotificationsToTypes.TryGetValue(typeValue, out concreteType);
            }

            return concreteType;
        }
    }
}
