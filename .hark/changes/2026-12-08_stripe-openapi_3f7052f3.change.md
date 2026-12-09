---
title: Update generated code
pr_url: https://github.com/stripe/stripe-dotnet/pull/3509
semver_level: minor
is_stripe_api_change: true
released_in_version: 53.3.0-alpha.3
---

* Add support for new resources `PricingExperimentAssignment`, `PricingExperiment`, `V2.Core.AccountMerge`, `V2.Core.AccountTaxInformationRequirementsUpdateResult`, and `V2.Core.Vault.OutboundRoute`
* Add support for `Get` and `Resolve` methods on resource `PricingExperiment`
* Add support for `Create`, `Delete`, `Get`, `List`, and `Update` methods on resource `V2.Core.Vault.OutboundRoute`
* Add support for `Create` and `Get` methods on resource `V2.Core.AccountMerge`
* Add support for `UpdateTaxInformationRequirements` method on resource `V2.Core.Account`
* Add support for `Country` on `Capital.FinancingOffer`
* Add support for `PricingExperimentAssignment` on `Checkout.SessionCreateOptions` and `Checkout.Session`
* Add support for `TaxRates` on `Checkout.Session.Item.Subscription.Item` and `CheckoutSessionItemSubscriptionItemOptions`
* Add support for `PaymentRecord` on `Dispute` and `Review`
* Add support for `OwnershipVerified` on `Identity.VerificationReport.Email` and `Identity.VerificationReport.Phone`
* Add support for `ContractDetails` on `Invoice.Parent`, `InvoiceItem.Parent`, `InvoiceLineItem.Parent`, and `QuotePreviewInvoice.Parent`
* Add support for `Contract` on `InvoiceListOptions`
* Add support for `AtmData` on `Issuing.TestHelpersAuthorizationCreateOptions`
* Add support for `LatestTrackingEvent` on `Issuing.Card.Shipping`
* Add support for `FundingSourceGroup` on `PaymentAttemptRecord.PaymentMethodDetails.Card.Wallet.Link` and `PaymentRecord.PaymentMethodDetails.Card.Wallet.Link`
* Add support for `FundingSources` on `PaymentAttemptRecord.PaymentMethodDetails.Link` and `PaymentRecord.PaymentMethodDetails.Link`
* Add support for `DerivedTransfers` on `PaymentAttemptRecord.ProcessorDetails.Stripe` and `PaymentRecord.ProcessorDetails.Stripe`
* Add support for `AdditionalDetails` on `Radar.CustomerEvaluation.Signals.AccountSharing`, `Radar.CustomerEvaluation.Signals.MultiAccounting`, and `Radar.PaymentEvaluation`
* Add support for `Bot` on `Radar.PaymentEvaluation.Signals`
* Add support for `IssuingCard` on `SharedPayment.IssuedTokenCreateOptions`
* Add support for `PaymentInstruction` on `V2.Core.Account.Configuration.Merchant.Capabilities` and `V2CoreAccountConfigurationMerchantCapabilitiesOptions`
* Add support for `Eur` and `Gbp` on `V2.Core.Account.Configuration.MoneyManager.Capabilities.ConsumerStorage.Inbound`, `V2.Core.Account.Configuration.MoneyManager.Capabilities.ConsumerStorage.Outbound`, `V2CoreAccountConfigurationMoneyManagerCapabilitiesConsumerStorageInboundOptions`, and `V2CoreAccountConfigurationMoneyManagerCapabilitiesConsumerStorageOutboundOptions`
* Add support for `Metadata` on `V2.MoneyManagement.InboundTransferCreateOptions` and `V2.MoneyManagement.InboundTransfer`
* Add support for event notifications `V2CoreAccountMergeCreatedEvent`, `V2CoreAccountMergeFailedEvent`, `V2CoreAccountMergePendingEvent`, `V2CoreAccountMergeRevertedEvent`, `V2CoreAccountMergeSucceededEvent`, and `V2CoreAccountMergeUpdatedEvent` with related object `V2.Core.AccountMerge`
* Add support for event notifications `V2CoreVaultOutboundRouteCreatedEvent`, `V2CoreVaultOutboundRouteDeletedEvent`, and `V2CoreVaultOutboundRouteUpdatedEvent` with related object `V2.Core.Vault.OutboundRoute`
