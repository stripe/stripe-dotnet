---
title: Update generated code
pr_url: https://github.com/stripe/stripe-dotnet/pull/3514
semver_level: major
is_stripe_api_change: true
released_in_version: 53.4.0-alpha.1
---

* Add support for new resources `V2.Extend.ExtensionRun`, `V2.Extend.ExtensionVersion`, and `V2.Extend.Extension`
* Add support for `Get` and `List` methods on resource `V2.Extend.Extension`
* Add support for `Get`, `Invoke`, and `List` methods on resource `V2.Extend.ExtensionVersion`
* Add support for `CreateFromToken` method on resource `V2.MoneyManagement.OutboundSetupIntent`
* Add support for `CollectionOptions` on `AccountLink`
* Add support for `Mandate` on `Charge.PaymentMethodDetails.Swish`
* Add support for `PaymentMethod` on `Checkout.Session.CollectedInformation`
* Add support for `LineItems` on `InvoiceRenderingTemplate.RenderingSettings` and `InvoiceRenderingTemplateRenderingSettingsOptions`
* Add support for `AtmData` on `Issuing.TestHelpersAuthorizationCaptureOptions`, `Issuing.TestHelpersTransactionCreateForceCaptureOptions`, `Issuing.TestHelpersTransactionCreateUnlinkedRefundOptions`, and `Issuing.TestHelpersTransactionRefundOptions`
* Add support for `Address` and `Chain` on `IssuingCardCryptoWalletOptions`
* Add support for `TrackingEvents` on `Issuing.Card.Shipping`
* Add support for `Swish` on `Mandate.PaymentMethodDetails` and `SetupAttempt.PaymentMethodDetails`
* Add support for `Vipps` on `Mandate.PaymentMethodDetails`, `SetupAttempt.PaymentMethodDetails`, `SetupIntent.PaymentMethodOptions`, and `SetupIntentPaymentMethodOptionsOptions`
* Add support for `Mcc` on `PaymentAttemptRecord.PaymentMethodDetails.Card`, `PaymentRecord.PaymentMethodDetails.Card`, and `PaymentRecordPaymentMethodDetailsCardOptions`
* Add support for `MandateOptions` on `PaymentIntent.PaymentMethodOptions.Vipps` and `PaymentIntentPaymentMethodOptionsVippsOptions`
* Change type of `PaymentIntentPaymentMethodOptionsVippsOptions.SetupFutureUsage` from `literal('none')` to `enum('none'|'off_session')`
* ⚠️ Remove support for `RadarOptions` on `PaymentIntent` and `SetupIntent`
* Add support for `SwishAwaitAuthorization` on `PaymentIntent.NextAction` and `SetupIntent.NextAction`
* ⚠️ Change type of `PaymentIntent.PaymentMethodOptions.Vipps.SetupFutureUsage` from `literal('none')` to `enum('none'|'off_session')`
* Add support for `CustomerPresence` on `PaymentRecordReportPaymentAttemptOptions`
* Add support for `NetworkAdviceCode`, `NetworkDeclineCode`, and `Network` on `PaymentRecordPaymentMethodDetailsCardOptions`
* Add support for `Cashapp`, `Paypal`, and `Type` on `Radar.PaymentEvaluation.PaymentDetails.PaymentMethodDetails` and `RadarPaymentEvaluationPaymentDetailsPaymentMethodDetailsOptions`
* Add support for `Dependencies`, `Pending`, and `Status` on `Radar.PaymentEvaluation.Rules`
* ⚠️ Change type of `Refund.PaymentRecord` from `string` to `nullable(expandable($PaymentRecord))`
* Add support for `IsFreeTrial` on `SetupIntentRadarOptionsOptions`
* ⚠️ Remove support for `Session` on `SetupIntentRadarOptionsOptions`
* Add support for `SwishHandleRedirectOrDisplayQrCode` on `SetupIntent.NextAction`
* Add support for `TestClock` on `V2.Billing.Contract`
* ⚠️ Remove support for `OneTimeFees`, `PricingLines`, and `PricingOverrides` on `V2.Billing.Contract`
* Add support for `CollectionMethod`, `DefaultPaymentMethod`, `InvoiceTimeUntilDue`, `PaymentMethodConfiguration`, and `Tax` on `V2.Billing.Contract.BillingSettings` and `V2BillingContractBillingSettingsOptions`
* ⚠️ Remove support for `BillSettingsDetails`, `BillingProfileDetails`, and `CollectionSettingsDetails` on `V2.Billing.Contract.BillingSettings` and `V2BillingContractBillingSettingsOptions`
* Add support for `HasMore` on `V2.Billing.Contract.Terms`
* Add support for `SubscriptionDetails` on `V2.Billing.IntentAction.Subscribe` and `V2BillingIntentActionSubscribeOptions`
* ⚠️ Remove support for `V1SubscriptionDetails` on `V2.Billing.IntentAction.Subscribe` and `V2BillingIntentActionSubscribeOptions`
* Add support for `MomoPayments` on `V2.Core.Account.Configuration.Merchant.Capabilities` and `V2CoreAccountConfigurationMerchantCapabilitiesOptions`
* Add support for `EventFiltersApiVersion` and `EventFilters` on `V2.Core.EventDestinationCreateOptions`, `V2.Core.EventDestinationUpdateOptions`, and `V2.Core.EventDestination`
* Add support for `UnderlyingCard` on `V2.Core.Vault.NetworkToken`
* Add support for `BalanceType` on `V2.MoneyManagement.CurrencyConversionCreateOptions` and `V2.MoneyManagement.CurrencyConversion`
* Add support for `BaseRate` on `V2.MoneyManagement.CurrencyConversion`
* ⚠️ Remove support for `ExchangeRate` on `V2.MoneyManagement.CurrencyConversion`
* Add support for `ReturnCode` on `V2.MoneyManagement.InboundTransfer.TransferHistory.BankDebitFailed`, `V2.MoneyManagement.InboundTransfer.TransferHistory.BankDebitReturned`, and `V2.MoneyManagement.InboundTransferFailOptions`
* Add support for `AmountTotal`, `PresentmentDetails`, `Retries`, and `TotalDetails` on `V2.Payments.OffSessionPayment`
* Add support for `AutomaticTax`, `Currency`, `CustomerAccount`, `FuturePaymentContext`, and `Items` on `V2.Payments.OffSessionPaymentCreateOptions` and `V2.Payments.OffSessionPayment`
* ⚠️ Remove support for `AmountRequested` and `LastAuthorizationAttemptError` on `V2.Payments.OffSessionPayment`
* ⚠️ Remove support for `Cadence` and `RetryDetails` on `V2.Payments.OffSessionPaymentCreateOptions` and `V2.Payments.OffSessionPayment`
* Add support for `RawAmount` on `V2.Payments.OffSessionPaymentCreateOptions`
* ⚠️ Add support for `Retries` on `V2.Payments.OffSessionPaymentCreateOptions`
* ⚠️ Remove support for `Amount` on `V2.Payments.OffSessionPaymentCreateOptions`
* Add support for `Last4` and `NetworkToken` on `V2PaymentsOffSessionPaymentPaymentMethodDataCardOptions`
* ⚠️ Add support for `StoredCredentialUsage` on `V2PaymentsOffSessionPaymentPaymentMethodOptionsCardOptions`
* ⚠️ Add support for `Customer` on `V2.Billing.ContractCreateOptions`
* ⚠️ Remove support for `LastAttemptError` on `EventsV2PaymentsOffSessionPaymentAttemptFailedEvent` and `EventsV2PaymentsOffSessionPaymentFailedEvent`
* Add support for event notifications `V2CoreHealthPaymentMethodMaintenanceWindowRescheduledEvent` and `V2CoreHealthPaymentMethodMaintenanceWindowScheduledEvent`
* Add support for event notification `V2CoreVaultNetworkTokenUnderlyingCardUpdatedEvent` with related object `V2.Core.Vault.NetworkToken`
* ⚠️ Remove error type `FeatureNotEnabledException` on `V2.MoneyManagement.CurrencyConversion#Create`
* ⚠️ Add error type `ServiceUnavailableException` on `V2.Core.Vault.NetworkToken#CreateFromCredential`, `V2.Core.Vault.NetworkToken#Create`, and `V2.Core.Vault.NetworkToken#GenerateCryptogram`
* ⚠️ Add error type `CannotProceedException` on `V2.Billing.Contract#Activate`, `V2.Billing.Contract#Cancel`, and `V2.Billing.Contract#Delete`
