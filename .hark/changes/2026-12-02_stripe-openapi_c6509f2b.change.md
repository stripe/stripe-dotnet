---
title: Update generated code
pr_url: https://github.com/stripe/stripe-dotnet/pull/3503
semver_level: major
is_stripe_api_change: true
released_in_version: 53.3.0-alpha.2
---

* Add support for new resources `V2.MoneyManagement.DisputeAdjustment`, `V2.MoneyManagement.Dispute`, and `V2.Risk.EvaluationOutcome`
* ⚠️ Remove support for `UpdateCryptoRefundAddress` method on resource `PaymentIntent`
* ⚠️ Remove support for `AttachCadence` method on resource `Subscription`
* Add support for `Fail` and `Succeed` methods on resource `V2.MoneyManagement.InboundTransfer`
* Add support for `Get` and `List` methods on resources `V2.MoneyManagement.DisputeAdjustment` and `V2.Risk.EvaluationOutcome`
* Add support for `Create`, `Get`, and `List` methods on resource `V2.MoneyManagement.Dispute`
* Add support for `Create` and `Update` methods on resource `V2.MoneyManagement.SpendingMandate`
* Add support for `BillingScheme`, `TiersMode`, and `Tiers` on `V2.Billing.Contract.PricingLines.Data.Pricing.PriceDetails.PricingOverrides.Data.OverwritePrice`, `V2.Billing.ContractTerm.PricingOverride.Overwrite`, `V2BillingContractActionAddTermPricingOverrideOverwriteOptions`, and `V2BillingContractTermPricingOverrideOverwriteOptions`
* Add support for `Quantity` on `V2.Billing.ContractTerm.ScheduledFee.BillSchedule.Custom`, `V2BillingContractActionAddTermScheduledFeeBillScheduleCustomOptions`, `V2BillingContractActionUpdateTermScheduledFeeBillScheduleCustomOptions`, and `V2BillingContractTermScheduledFeeBillScheduleCustomOptions`
* Add support for `UnitAmountDecimal` on `V2.Billing.ContractTerm.ScheduledFee.BillSchedule.Custom`
* ⚠️ Remove support for `Amount` on `V2.Billing.ContractTerm.ScheduledFee.BillSchedule.Custom`, `V2BillingContractActionAddTermScheduledFeeBillScheduleCustomOptions`, `V2BillingContractActionUpdateTermScheduledFeeBillScheduleCustomOptions`, and `V2BillingContractTermScheduledFeeBillScheduleCustomOptions`
* Add support for `PaymentMethodUpdate` on `BillingPortal.Session.Flow` and `BillingPortalSessionFlowDataOptions`
* Add support for `Benefits` on `Charge.PaymentMethodDetails.CardPresent`, `ConfirmationToken.PaymentMethodPreview.Card.GeneratedFrom.PaymentMethodDetails.CardPresent`, `ConfirmationToken.PaymentMethodPreview.CardPresent`, `PaymentAttemptRecord.PaymentMethodDetails.CardPresent`, `PaymentMethod.Card.GeneratedFrom.PaymentMethodDetails.CardPresent`, `PaymentMethod.CardPresent`, and `PaymentRecord.PaymentMethodDetails.CardPresent`
* Add support for `Mandate` on `Charge.PaymentMethodDetails.TossPay`
* Add support for `TemplateVersion` on `Checkout.Session.InvoiceCreation.InvoiceData.RenderingOptions`, `CheckoutSessionInvoiceCreationInvoiceDataRenderingOptionsOptions`, and `PaymentLink.InvoiceCreation.InvoiceData.RenderingOptions`
* Add support for `OneTimePrice` on `Checkout.Session.Item` and `CheckoutSessionItemOptions`
* Add support for `SourceUrl` and `UserAgent` on `Checkout.Session.MarketingAttributions.AdConversion`, `CheckoutSessionMarketingAttributionAdConversionOptions`, `Customer.MarketingAttribution.AdConversion`, and `CustomerMarketingAttributionAdConversionOptions`
* ⚠️ Change type of `Crypto.DepositAddress.SupportedToken.TokenCurrency` from `literal('usdc')` to `enum('ousd'|'phantom_cash'|'usdc')`
* Add support for `PaymentMethod` on `Crypto.OnrampSessionCreateOptions`
* Add support for `PaymentMethodOptions` on `Crypto.OnrampSessionCheckoutOptions`
* Add support for `CreationSource` on `CustomerTaxExemption`
* Add support for `AppealMethod` on `Dispute.EvidenceDetails`
* Add support for `DisputeId` on `Dispute.PaymentMethodDetails.Klarna`
* Add support for `SuspiciousBehavior` on `Identity.VerificationReport.Signals`
* Add support for `CustomPlainText` on `InvoiceRenderingTemplate.RenderingSettings.InvoicePdf.Block` and `InvoiceRenderingTemplateRenderingSettingsInvoicePdfBlocksOptions`
* ⚠️ Remove support for `AppliedCreditMemos` on `Invoice` and `QuotePreviewInvoice`
* Add support for `AtmData` on `Issuing.Authorization` and `Issuing.Transaction`
* Add support for `FlexibleCredential` on `Issuing.Card`
* Add support for `AeonPay`, `AuPay`, `Dbarai`, `Merpay`, and `RakutenPay` on `Mandate.PaymentMethodDetails`, `PaymentIntent.PaymentMethodOptions`, `PaymentIntentPaymentMethodOptionsOptions`, and `SetupAttempt.PaymentMethodDetails`
* Add support for `Stripe` on `PaymentAttemptRecord.ProcessorDetails` and `PaymentRecord.ProcessorDetails`
* ⚠️ Remove support for `StaticAddress` on `PaymentIntent.PaymentMethodOptions.Crypto.DepositOptions` and `PaymentIntentPaymentMethodOptionsCryptoDepositOptionsOptions`
* ⚠️ Remove support for `Ethereum` and `Polygon` on `PaymentIntent.NextAction.CryptoDisplayDetails.DepositAddresses`
* ⚠️ Remove support for `RefundAddress` on `PaymentIntent.NextAction.CryptoDisplayDetails.DepositAddresses.Base`, `PaymentIntent.NextAction.CryptoDisplayDetails.DepositAddresses.Solana`, and `PaymentIntent.NextAction.CryptoDisplayDetails.DepositAddresses.Tempo`
* Change type of `PaymentIntent.RadarOptions.IsFreeTrialTransaction` and `SetupIntent.RadarOptions.IsFreeTrialTransaction` from `nullable(boolean)` to `boolean`
* Add support for `Carecredit` and `Getflex` on `PaymentMethodConfigurationCreateOptions`, `PaymentMethodConfigurationUpdateOptions`, `PaymentMethodConfiguration`, and `SetupAttempt.PaymentMethodDetails`
* Add support for `Sezzle` on `PaymentMethodConfigurationCreateOptions`, `PaymentMethodConfigurationUpdateOptions`, and `PaymentMethodConfiguration`
* Add support for `AdditionalDetails` on `Radar.AccountEvaluation.Signals.AccountSharing` and `Radar.AccountEvaluation.Signals.MultiAccounting`
* ⚠️ Change type of `RefundPaymentMethodDataOptions.Type` from `enum` to `literal('gift_card')`
* Add support for `TreasuryTippedOccupationCode` on `Tax.Form.Us1099K`, `Tax.Form.Us1099Misc`, and `Tax.Form.Us1099Nec`
* Add support for `GiftCard` on `Terminal.Reader.Action.RefundPayment.RefundPaymentConfig` and `TerminalReaderRefundPaymentConfigOptions`
* Add support for `TieringMode` on `V2.Billing.Contract.PricingLines.Data.Pricing.PriceDetails.PricingOverrides.Data.OverwritePrice`
* Add support for `Chf`, `Hkd`, `Huf`, `Jpy`, `Ron`, and `Zar` on `V2.Core.Account.Configuration.MoneyManager.Capabilities.BusinessStorage.Inbound`, `V2.Core.Account.Configuration.MoneyManager.Capabilities.BusinessStorage.Outbound`, `V2CoreAccountConfigurationMoneyManagerCapabilitiesBusinessStorageInboundOptions`, and `V2CoreAccountConfigurationMoneyManagerCapabilitiesBusinessStorageOutboundOptions`
* Add support for `ReservesFunds` on `V2.Core.Account.FutureRequirements.Entry.Impact` and `V2.Core.Account.Requirements.Entry.Impact`
* Add support for `SelfCustodialWallet` on `V2.Core.Account.Identity.Attestations.TermsOfService` and `V2CoreAccountIdentityAttestationsTermsOfServiceOptions`
* Add support for `CanceledAt` on `V2.Core.FeeBatch.StatusTransitions`
* Add support for `Status` on `V2.Core.FeeEntry`
* Add support for `SharedPaymentTokenIssuer` on `V2.Core.FeeEntry.ChargedBy`
* Add support for `FlowSettings` on `V2.MoneyManagement.FinancialAccountUpdateOptions` and `V2.MoneyManagement.FinancialAccount`
* Add support for `Disputed` on `V2.MoneyManagement.ReceivedDebit`
* Add support for `Iban` on `V2.MoneyManagement.ReceivedDebit.BankTransfer.OriginatingBankAccount`
* Add support for `Ach` on `V2.MoneyManagement.SpendingMandate.BankTransfer`
* Add support for `DisputeAdjustment` on `V2.MoneyManagement.Transaction.Flow` and `V2.MoneyManagement.TransactionEntry.TransactionDetails.Flow`
* Add support for `UserBuyerClassification` on `V2.Signals.AccountEvaluation.EvaluatedSignals` and `V2.Signals.AccountSignal`
* Add support for `NetworkDetails` on `V2.MoneyManagement.FinancialAddressDebitSimulationDebitOptions`
* Add support for `Network` on `V2.MoneyManagement.SpendingMandateListOptions`
* Add support for `Statuses` on `V2.Core.FeeBatchListOptions`
* ⚠️ Add support for `UnitAmountDecimal` on `V2BillingContractActionAddTermScheduledFeeBillScheduleCustomOptions`, `V2BillingContractActionUpdateTermScheduledFeeBillScheduleCustomOptions`, and `V2BillingContractTermScheduledFeeBillScheduleCustomOptions`
* Add support for event notifications `V2MoneyManagementDisputeCreatedEvent`, `V2MoneyManagementDisputeLostEvent`, `V2MoneyManagementDisputeUpdatedEvent`, and `V2MoneyManagementDisputeWonEvent` with related object `V2.MoneyManagement.Dispute`
* Add support for event notification `V2MoneyManagementDisputeAdjustmentCreatedEvent` with related object `V2.MoneyManagement.DisputeAdjustment`
* Add support for event notification `V2RiskEvaluationOutcomeDelinquencyReadyEvent` with related object `V2.Risk.EvaluationOutcome`
