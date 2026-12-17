---
title: Update generated code
pr_url: https://github.com/stripe/stripe-dotnet/pull/3502
semver_level: major
is_stripe_api_change: true
released_in_version: 53.4.0-beta.2
---

* Add support for new resources `V2.Billing.ContractTermQuantityChange`, `V2.Billing.ContractTerm`, `V2.Billing.Contract`, `V2.MoneyManagement.CurrencyConversion`, `V2.MoneyManagement.FinancialAddressDebitSimulation`, `V2.MoneyManagement.SpendingMandate`, and `V2.Payments.OffSessionPayment`
* ⚠️ Remove support for resources `V2.Billing.BillSettingVersion`, `V2.Billing.BillSetting`, `V2.Billing.CollectionSettingVersion`, `V2.Billing.CollectionSetting`, and `V2.Billing.Profile`
* Add support for `Cancel`, `Create`, `Get`, `List`, `Pause`, `Resume`, and `Update` methods on resource `V2.Payments.OffSessionPayment`
* Add support for `Cancel`, `Create`, `Get`, `List`, and `Update` methods on resource `V2.MoneyManagement.SpendingMandate`
* Add support for `Create`, `Get`, and `List` methods on resource `V2.MoneyManagement.CurrencyConversion`
* Add support for `Activate`, `Cancel`, `Create`, `Delete`, `Get`, `List`, and `Update` methods on resource `V2.Billing.Contract`
* Add support for `ListContractTerms` and `RetrieveContractTerm` methods on resource `V2.Billing.ContractTerm`
* ⚠️ Remove support for `Create`, `Get`, `List`, and `Update` methods on resources `V2.Billing.BillSetting`, `V2.Billing.CollectionSetting`, and `V2.Billing.Profile`
* ⚠️ Remove support for `Get` and `List` methods on resources `V2.Billing.BillSettingVersion` and `V2.Billing.CollectionSettingVersion`
* Add support for `Debit` method on resource `V2.MoneyManagement.FinancialAddressDebitSimulation`
* Add support for `CreateFromFinancialConnections` method on resource `V2.MoneyManagement.OutboundSetupIntent`
* Add support for `ForCurrencyConversion` on `Balance.Available`
* Add support for `Vipps` on `Charge.PaymentMethodDetails`, `ConfirmationToken.PaymentMethodPreview`, `ConfirmationTokenPaymentMethodDataOptions`, `PaymentAttemptRecord.PaymentMethodDetails`, `PaymentIntent.PaymentMethodOptions`, `PaymentIntentPaymentMethodDataOptions`, `PaymentIntentPaymentMethodOptionsOptions`, `PaymentMethodConfigurationCreateOptions`, `PaymentMethodConfigurationUpdateOptions`, `PaymentMethodConfiguration`, `PaymentMethodCreateOptions`, `PaymentMethod`, `PaymentRecord.PaymentMethodDetails`, and `SetupIntentPaymentMethodDataOptions`
* Add support for `AccountFunding` on `Charge.PaymentMethodDetails.Card`
* Add support for `ExpMonth`, `ExpYear`, and `Fingerprint` on `Charge.PaymentMethodDetails.Card.NetworkToken`, `Charge.PaymentMethodDetails.Card.Wallet.Link.FundingSource.Card.NetworkToken`, and `Charge.PaymentMethodDetails.Link.FundingSource.Card.NetworkToken`
* Add support for `Last4` on `Charge.PaymentMethodDetails.Card.NetworkToken`, `Charge.PaymentMethodDetails.Card.Wallet.Link.FundingSource.Card.NetworkToken`, `Charge.PaymentMethodDetails.Link.FundingSource.Card.NetworkToken`, and `PaymentMethodCardOptions`
* Add support for `NetworkToken` on `ConfirmationToken.PaymentMethodPreview.Card`, `PaymentIntentPaymentMethodOptionsCardOptions`, `PaymentMethod.Card`, `PaymentMethodCardOptions`, `SetupAttempt.PaymentMethodDetails.Card`, and `SetupIntentPaymentMethodOptionsCardOptions`
* Add support for `ContractDetails` on `Invoice.Parent`, `InvoiceItem.Parent`, `InvoiceLineItem.Parent`, and `QuotePreviewInvoice.Parent`
* ⚠️ Change type of `InvoiceItem.Parent.Type` from `literal('subscription_details')` to `enum('contract_details'|'subscription_details')`
* Add support for `Contract` on `InvoiceCreatePreviewOptions` and `InvoiceListOptions`
* Add support for `FailureDetails` on `PaymentAttemptRecord` and `PaymentRecord`
* Add support for `Stripe` on `PaymentAttemptRecord.ProcessorDetails` and `PaymentRecord.ProcessorDetails`
* ⚠️ Change type of `PaymentAttemptRecord.ProcessorDetails.Type` and `PaymentRecord.ProcessorDetails.Type` from `literal('custom')` to `enum('custom'|'stripe')`
* Add support for `MoneyServices` on `PaymentIntent.PaymentDetails` and `PaymentIntentPaymentDetailsOptions`
* Add support for `PaymentDetails` on `PaymentIntent.PaymentMethodOptions.CardPresent`, `PaymentIntent.PaymentMethodOptions.Card`, `PaymentIntentPaymentMethodOptionsCardOptions`, and `PaymentIntentPaymentMethodOptionsCardPresentOptions`
* Add support for `PaymentRecord` on `RefundCreateOptions`, `RefundListOptions`, and `Refund`
* Add support for `CollectionThreshold` on `Reserve.Plan`
* Add support for `Timestamp` on `SubscriptionBillingCycleAnchorOptions`
* Add support for `DeviceHealthDetails` and `DeviceHealth` on `Terminal.ReaderListOptions` and `Terminal.Reader`
* Add support for `SurchargeNotice` on `Terminal.Reader.Action.CollectPaymentMethod.CollectConfig` and `TerminalReaderCollectConfigOptions`
* Add support for `AmountSurcharge` on `Terminal.Reader.Action.ConfirmPaymentIntent.ConfirmConfig` and `TerminalReaderConfirmConfigOptions`
* Add support for `Surcharge` on `Terminal.Reader.Action.CollectPaymentMethod`, `Terminal.Reader.Action.ConfirmPaymentIntent.ConfirmConfig`, and `TerminalReaderConfirmConfigOptions`
* Add support for `Currency` on `Terminal.Reader.Action.CollectPaymentMethod` and `Terminal.Reader.Action.ConfirmPaymentIntent`
* ⚠️ Remove support for `ReceiptUrl` on `V2.MoneyManagement.Adjustment`, `V2.MoneyManagement.InboundTransfer`, `V2.MoneyManagement.OutboundPayment`, `V2.MoneyManagement.OutboundTransfer`, `V2.MoneyManagement.ReceivedCredit`, and `V2.MoneyManagement.ReceivedDebit`
* Add support for `FlowSettings` on `V2.MoneyManagement.FinancialAccountUpdateOptions` and `V2.MoneyManagement.FinancialAccount`
* Add support for `SpendingMandate` on `V2.MoneyManagement.ReceivedDebit.BankTransfer` and `V2.MoneyManagement.ReceivedDebitListOptions`
* ⚠️ Remove support for `Identity` on `V2.Signals.AccountActivity.AccountDetails.Data` and `V2SignalsAccountActivityAccountDetailsDataOptions`
* Add support for `AdditionalDetails` on `V2.Signals.AccountEvaluation.EvaluatedSignals.FraudulentWebsite` and `V2.Signals.AccountSignal.FraudulentWebsite`
* ⚠️ Remove support for `Details` on `V2.Signals.AccountEvaluation.EvaluatedSignals.FraudulentWebsite` and `V2.Signals.AccountSignal.FraudulentWebsite`
* Add support for `Created` and `LatestPerType` on `V2.Signals.AccountSignalListOptions`
* Add support for `TestClock` on `CannotProceedException`
* Add support for event notifications `V2BillingContractActivatedEvent`, `V2BillingContractCanceledEvent`, `V2BillingContractCollectionBlockedEvent`, `V2BillingContractCollectionCurrentEvent`, `V2BillingContractCollectionPastDueEvent`, `V2BillingContractCollectionUnpaidEvent`, `V2BillingContractCreatedEvent`, `V2BillingContractEndedEvent`, and `V2BillingContractUpdatedEvent` with related object `V2.Billing.Contract`
* Add support for event notifications `V2BillingContractTermCreatedEvent`, `V2BillingContractTermDeletedEvent`, `V2BillingContractTermPricingOverrideEndedEvent`, `V2BillingContractTermPricingOverrideStartedEvent`, `V2BillingContractTermRecurringPriceEndedEvent`, `V2BillingContractTermRecurringPriceStartedEvent`, `V2BillingContractTermScheduledFeeServicePeriodEndedEvent`, `V2BillingContractTermScheduledFeeServicePeriodStartedEvent`, and `V2BillingContractTermUpdatedEvent` with related object `V2.Billing.ContractTerm`
* Add support for event notifications `V2MoneyManagementSpendingMandateCanceledEvent`, `V2MoneyManagementSpendingMandateCreatedEvent`, and `V2MoneyManagementSpendingMandateUpdatedEvent` with related object `V2.MoneyManagement.SpendingMandate`
* Add support for event notifications `V2PaymentsOffSessionPaymentAttemptFailedEvent`, `V2PaymentsOffSessionPaymentAttemptStartedEvent`, `V2PaymentsOffSessionPaymentCanceledEvent`, `V2PaymentsOffSessionPaymentCreatedEvent`, `V2PaymentsOffSessionPaymentFailedEvent`, `V2PaymentsOffSessionPaymentPausedEvent`, `V2PaymentsOffSessionPaymentResumedEvent`, and `V2PaymentsOffSessionPaymentSucceededEvent` with related object `V2.Payments.OffSessionPayment`
* Add support for error type `FxQuoteExpiredException`
