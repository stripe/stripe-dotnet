<!--
THIS IS A GENERATED FILE. Any changes you make to it directly will be blown away.
Instead, edit a corresponding `.change.md` file and run `hark build`.
-->

# Changelog

## <a id="53-3-0"></a>53.3.0 - 2026-12-17
This release changes the pinned API version to `2026-12-16.endive`.

* [#3512](https://github.com/stripe/stripe-dotnet/pull/3512) Generate overloads for `Account.GetSelf` <!-- .hark/changes/2026-12-09_xavdid_generate-account-get-self-overload.change.md -->
* [#3513](https://github.com/stripe/stripe-dotnet/pull/3513) Update generated code <!-- .hark/changes/2026-12-17_stripe-openapi_3d4b3873.change.md -->
  * Add support for new resources `Terminal.DeployPlan`, `Terminal.DeviceAssetVersion`, `Terminal.DeviceAsset`, `Terminal.DeviceDeployGroup`, `V2.Signals.AccountActivity`, `V2.Signals.AccountEvaluation`, and `V2.Signals.AccountSignal`
  * Add support for `Activate`, `Advance`, `Create`, `Get`, `List`, and `Pause` methods on resource `Terminal.DeployPlan`
  * Add support for `Archive`, `Create`, `Get`, `List`, `Unarchive`, and `Update` methods on resource `Terminal.DeviceAssetVersion`
  * Add support for `Archive`, `Create`, `Get`, `List`, and `Unarchive` methods on resource `Terminal.DeviceAsset`
  * Add support for `Create`, `Delete`, `Get`, `List`, and `Update` methods on resource `Terminal.DeviceDeployGroup`
  * Add support for `Get` and `List` methods on resource `V2.Signals.AccountSignal`
  * Add support for `Create` and `Get` methods on resource `V2.Signals.AccountEvaluation`
  * Add support for `Create`, `Delete`, and `Get` methods on resource `V2.Signals.AccountActivity`
  * Add support for `Reject` and `Unreject` methods on resource `V2.Core.Account`
  * Add support for `CollectionThreshold` on `Reserve.Plan`
  * Add support for `VippsPayments` on `Account.Capabilities` and `AccountCapabilitiesOptions`
  * Add support for `ProofOfRegistration` on `AccountDocumentsOptions`
  * Add support for `SettlementCurrencies` on `BalanceSettings.Payments` and `BalanceSettingsPaymentsOptions`
  * Add support for `DefaultSettlementCurrency` on `BalanceSettings.Payments`
  * Add support for `BrowserBinding` on `BillingPortal.Configuration.Features` and `BillingPortalConfigurationFeaturesOptions`
  * Add support for `Wero` on `Charge.PaymentMethodDetails`, `ConfirmationToken.PaymentMethodPreview`, `ConfirmationTokenPaymentMethodDataOptions`, `PaymentAttemptRecord.PaymentMethodDetails`, `PaymentIntent.PaymentMethodOptions`, `PaymentIntentPaymentMethodDataOptions`, `PaymentIntentPaymentMethodOptionsOptions`, `PaymentMethodConfigurationCreateOptions`, `PaymentMethodConfigurationUpdateOptions`, `PaymentMethodConfiguration`, `PaymentMethodCreateOptions`, `PaymentMethod`, `PaymentRecord.PaymentMethodDetails`, and `SetupIntentPaymentMethodDataOptions`
  * Add support for `Token` on `ConfirmationTokenPaymentMethodDataUsBankAccountOptions`, `PaymentIntentPaymentMethodDataUsBankAccountOptions`, `PaymentMethodUsBankAccountOptions`, `SetupIntentPaymentMethodDataUsBankAccountOptions`, and `TreasuryOutboundPaymentDestinationPaymentMethodDataUsBankAccountOptions`
  * Add support for `AppealMethod` on `Dispute.EvidenceDetails`
  * Add support for `DisputeId` on `Dispute.PaymentMethodDetails.Klarna`
  * Add support for `FundingSourceGroup` on `PaymentAttemptRecord.PaymentMethodDetails.Card.Wallet.Link` and `PaymentRecord.PaymentMethodDetails.Card.Wallet.Link`
  * Add support for `FundingSources` on `PaymentAttemptRecord.PaymentMethodDetails.Link` and `PaymentRecord.PaymentMethodDetails.Link`
  * Add support for `IsFreeTrial` on `PaymentIntentRadarOptionsOptions`
  * Add support for `RequestedSignals` on `Radar.PaymentEvaluationCreateOptions`
  * Add support for `AdditionalDetails` on `Radar.PaymentEvaluation`
  * Add support for `Bot` and `CardTesting` on `Radar.PaymentEvaluation.Signals`
  * Add support for `RadarOptions` on `SetupIntentConfirmOptions` and `SetupIntentCreateOptions`
  * Add support for `CollectionDetails` on `Subscription`
  * Add support for `DeviceDeployGroups` on `Terminal.LocationUpdateOptions` and `Terminal.Location`
  * Add support for `DeviceDeployGroup` on `Terminal.LocationListOptions`, `Terminal.ReaderListOptions`, and `Terminal.Reader`
  * Add support for `DeviceDeployGroupDetails` on `Terminal.Location`
  * Add support for `DeploymentDetails` on `Terminal.ReaderListOptions` and `Terminal.Reader`
  * Add support for `LastReportedAt` and `Software` on `Terminal.Reader`
  * Add support for `Rejection` on `V2.Core.Account`
  * Add support for `WeroPayments` on `V2.Core.Account.Configuration.Merchant.Capabilities` and `V2CoreAccountConfigurationMerchantCapabilitiesOptions`
  * Add support for `SepaInstant` on `V2.Core.Account.Configuration.Recipient.Capabilities.BankAccounts` and `V2CoreAccountConfigurationRecipientCapabilitiesBankAccountsOptions`
  * Add support for `ApplicationController` on `V2.Core.Account.Defaults.Responsibilities`
  * Add support for `Metadata` on `V2.MoneyManagement.InboundTransferCreateOptions` and `V2.MoneyManagement.InboundTransfer`
  * Add support for `FailureMessage` on `V2.MoneyManagement.PayoutIntent.NextAction.HandleFailure`
  * Add support for `Card` on `V2MoneyManagementOutboundSetupIntentPayoutMethodDataOptions`
  * Add support for `Status` on `V2.Core.EventDestinationCreateOptions`
  * Add support for snapshot events `TerminalDeviceAssetVersionAppReviewApproved` and `TerminalDeviceAssetVersionAppReviewRejected` with resource `Terminal.DeviceAssetVersion`
  * Add support for snapshot events `TerminalReaderDeploymentDeferred`, `TerminalReaderDeploymentFailed`, and `TerminalReaderDeploymentSucceeded` with resource `Terminal.Reader`
  * Add support for event notifications `V1AccountBusinessTypeChangedEvent`, `V1AccountDetailsSubmittedEvent`, `V1AccountRequirementsChangedEvent`, and `V1AccountTosAcceptanceChangedEvent` with related object `Account`
  * Add support for event notifications `V1AccountExternalAccountDefaultForCurrencyChangedEvent`, `V1AccountExternalAccountErroredEvent`, `V1AccountExternalAccountPayoutMethodAddedEvent`, `V1AccountExternalAccountPayoutMethodRemovedEvent`, `V1AccountExternalAccountTokenizedAccountNumberDeactivatedEvent`, `V1AccountExternalAccountVerificationFailedEvent`, `V1CustomerSourceErroredEvent`, `V1CustomerSourceExpirationChangedEvent`, `V1CustomerSourceTokenizedAccountNumberDeactivatedEvent`, `V1CustomerSourceValidatedEvent`, `V1CustomerSourceVerificationFailedEvent`, `V1CustomerSourceVerifiedEvent`, `V1PaymentAttemptRecordEntryAnomalousGuaranteedEvent`, `V1PaymentAttemptRecordEntryAuthenticatedEvent`, `V1PaymentAttemptRecordEntryAuthorizedEvent`, `V1PaymentAttemptRecordEntryCanceledEvent`, `V1PaymentAttemptRecordEntryCaptureInitiatedEvent`, `V1PaymentAttemptRecordEntryCaptureSettledEvent`, `V1PaymentAttemptRecordEntryFailedEvent`, `V1PaymentAttemptRecordEntryGuaranteedEvent`, `V1PaymentAttemptRecordEntryInitiatedEvent`, `V1PaymentAttemptRecordEntryRefundFailedEvent`, `V1PaymentAttemptRecordEntryRefundInitiatedEvent`, `V1PaymentAttemptRecordEntryRefundedEvent`, `V1ReserveHoldReleaseScheduleChangedEvent`, `V1ReservePlanPercentChangedEvent`, `V1SourceMandateNotificationPendingEvent`, `V1SourceMandateNotificationSubmittedEvent`, `V1SourceTransactionFailedEvent`, `V1SourceTransactionPendingEvent`, and `V1SourceTransactionSucceededEvent`
  * Add support for event notifications `V1BillingCreditGrantExpiresAtChangedEvent` and `V1BillingCreditGrantVoidedEvent` with related object `Billing.CreditGrant`
  * Add support for event notifications `V1BillingPortalConfigurationDeactivatedEvent`, `V1BillingPortalConfigurationFeaturesChangedEvent`, and `V1BillingPortalConfigurationReactivatedEvent` with related object `BillingPortal.Configuration`
  * Add support for event notifications `V1CapabilityActiveEvent`, `V1CapabilityInactiveEvent`, `V1CapabilityRequirementsChangedEvent`, and `V1CapabilityUnrequestedEvent` with related object `Capability`
  * Add support for event notifications `V1ChargeBalanceTransactionCreatedEvent`, `V1ChargeDisputedEvent`, `V1ChargeFraudDetailsUpdatedEvent`, `V1ChargeReauthorizationFailedEvent`, and `V1ChargeReauthorizationSucceededEvent` with related object `Charge`
  * Add support for event notifications `V1ChargeDisputeAppealNeedsResponseEvent`, `V1ChargeDisputeAppealUnderReviewEvent`, `V1ChargeDisputeEnhancedEligibilityChangedEvent`, `V1ChargeDisputeEvidenceDueByChangedEvent`, `V1ChargeDisputeLostEvent`, `V1ChargeDisputeNeedsResponseEvent`, `V1ChargeDisputePreventedEvent`, `V1ChargeDisputeSmartDisputesAvailableEvent`, `V1ChargeDisputeSmartDisputesRequiresEvidenceEvent`, `V1ChargeDisputeSmartDisputesUnavailableEvent`, `V1ChargeDisputeUnderReviewEvent`, `V1ChargeDisputeWarningClosedEvent`, `V1ChargeDisputeWarningNeedsResponseEvent`, `V1ChargeDisputeWarningUnderReviewEvent`, and `V1ChargeDisputeWonEvent` with related object `Dispute`
  * Add support for event notification `V1CheckoutSessionCreatedEvent` with related object `Checkout.Session`
  * Add support for event notifications `V1CustomerAddressChangedEvent`, `V1CustomerDefaultSourceChangedEvent`, `V1CustomerDelinquentEvent`, `V1CustomerInvoiceSettingsChangedEvent`, `V1CustomerNoLongerDelinquentEvent`, `V1CustomerNoLongerTaxExemptEvent`, `V1CustomerTaxExemptEvent`, and `V1CustomerTaxExemptReverseEvent` with related object `Customer`
  * Add support for event notification `V1CustomerSubscriptionTrialEndChangedEvent` with related object `Subscription`
  * Add support for event notifications `V1CustomerTaxIdUnavailableEvent`, `V1CustomerTaxIdUnverifiedEvent`, and `V1CustomerTaxIdVerifiedEvent` with related object `TaxId`
  * Add support for event notifications `V1IssuingAuthorizationClosedEvent`, `V1IssuingAuthorizationExpiredEvent`, and `V1IssuingAuthorizationReversedEvent` with related object `Issuing.Authorization`
  * Add support for event notifications `V1IssuingCardActivatedEvent`, `V1IssuingCardCanceledEvent`, `V1IssuingCardCardDeliveredEvent`, `V1IssuingCardCardDeliveryFailedEvent`, `V1IssuingCardCardReturnedEvent`, `V1IssuingCardCardShippedEvent`, `V1IssuingCardDeactivatedEvent`, `V1IssuingCardOfflinePinActiveEvent`, `V1IssuingCardOfflinePinBlockedEvent`, `V1IssuingCardOfflinePinUpdatingEvent`, `V1IssuingCardOnlinePinActiveEvent`, `V1IssuingCardOnlinePinBlockedEvent`, and `V1IssuingCardReplacedEvent` with related object `Issuing.Card`
  * Add support for event notifications `V1IssuingCardholderActivatedEvent`, `V1IssuingCardholderBillingAddressChangedEvent`, `V1IssuingCardholderBlockedEvent`, `V1IssuingCardholderDeactivatedEvent`, `V1IssuingCardholderRequirementsChangedEvent`, and `V1IssuingCardholderSpendingControlsChangedEvent` with related object `Issuing.Cardholder`
  * Add support for event notifications `V1IssuingDisputeExpiredEvent`, `V1IssuingDisputeLostEvent`, and `V1IssuingDisputeWonEvent` with related object `Issuing.Dispute`
  * Add support for event notification `V1IssuingPersonalizationDesignCreatedEvent` with related object `Issuing.PersonalizationDesign`
  * Add support for event notifications `V1IssuingTokenActivatedEvent`, `V1IssuingTokenDeletedEvent`, `V1IssuingTokenMigratedEvent`, and `V1IssuingTokenSuspendedEvent` with related object `Issuing.Token`
  * Add support for event notification `V1IssuingTransactionDisputeLinkedEvent` with related object `Issuing.Transaction`
  * Add support for event notifications `V1MandateActiveEvent`, `V1MandateInactiveEvent`, and `V1MandatePendingEvent` with related object `Mandate`
  * Add support for event notifications `V1PaymentIntentRequiresCaptureEvent` and `V1PaymentIntentRequiresReauthorizationEvent` with related object `PaymentIntent`
  * Add support for event notifications `V1PaymentLinkActivatedEvent` and `V1PaymentLinkDeactivatedEvent` with related object `PaymentLink`
  * Add support for event notifications `V1PaymentMethodAllowRedisplayChangedEvent` and `V1PaymentMethodCreatedEvent` with related object `PaymentMethod`
  * Add support for event notification `V1PayoutInTransitEvent` with related object `Payout`
  * Add support for event notifications `V1PersonAddressChangedEvent`, `V1PersonIdNumberChangedEvent`, `V1PersonRelationshipChangedEvent`, and `V1PersonRequirementsChangedEvent` with related object `Person`
  * Add support for event notification `V1RadarEarlyFraudWarningActionableChangedEvent` with related object `Radar.EarlyFraudWarning`
  * Add support for event notifications `V1RefundCanceledEvent`, `V1RefundPendingEvent`, `V1RefundRequiresActionEvent`, and `V1RefundSucceededEvent` with related object `Refund`
  * Add support for event notification `V1ReportingReportTypeDataAvailableEvent` with related object `Reporting.ReportType`
  * Add support for event notification `V1ReviewApprovedEvent` with related object `Review`
  * Add support for event notifications `V1SetupIntentProcessingEvent`, `V1SetupIntentRequiresConfirmationEvent`, and `V1SetupIntentRequiresPaymentMethodEvent` with related object `SetupIntent`
  * Add support for event notifications `V1SourceConsumedEvent`, `V1SourceMandateRevokedEvent`, and `V1SourcePendingEvent` with related object `Source`
  * Add support for event notification `V1SubscriptionSchedulePhaseStartedEvent` with related object `SubscriptionSchedule`
  * Add support for event notifications `V1TaxSettingsActiveEvent` and `V1TaxSettingsPendingEvent` with related object `Tax.Settings`
  * Add support for event notifications `V1TaxRateActivatedEvent` and `V1TaxRateDeactivatedEvent` with related object `TaxRate`
  * Add support for event notifications `V1TreasuryReceivedDebitFailedEvent` and `V1TreasuryReceivedDebitSucceededEvent` with related object `Treasury.ReceivedDebit`
  * Add support for event notifications `V2CoreAccountConnectedEvent` and `V2CoreAccountDisconnectedEvent` with related object `V2.Core.Account`
  * Add support for event notification `V2SignalsAccountEvaluationCompleteEvent` with related object `V2.Signals.AccountEvaluation`
  * Add support for event notifications `V2SignalsAccountSignalFraudulentMerchantReadyEvent` and `V2SignalsAccountSignalFraudulentWebsiteReadyEvent` with related object `V2.Signals.AccountSignal`

## <a id="53-2-1"></a>53.2.1 - 2026-12-07
* Reject request paths with a "." or ".." segment, such as an ID of ".", instead of letting System.Uri send the request to a different endpoint <!-- .hark/changes/2026-11-20_zacchua_reject-dot-segments.change.md -->
* Annotate `BaseOptions.Expand` as nullable and document how to initialize it. <!-- .hark/changes/2026-11-23_jar_document-expand-initialization.change.md -->
* Stop sending the client's default `StripeAccount` and `StripeContext` when fetching a platform-owned event or its related object <!-- .hark/changes/2026-11-30_jar_event-null-context-scoping.change.md -->

  For an `EventNotification` or `V2.Core.Event` with no `Context`, `FetchEvent` and `FetchRelatedObject` now send neither `Stripe-Account` nor `Stripe-Context`, matching the other Stripe SDKs.
* Preserve per-request API keys when fetching related objects from retrieved and listed events <!-- .hark/changes/2026-12-03_jar_preserve-event-fetch-authentication.change.md -->
* [#3508](https://github.com/stripe/stripe-dotnet/pull/3508) Don't cap TLS on old .NET Framework versions <!-- .hark/changes/2026-12-03_xavdid_remove-tls-cap.change.md -->
  - On .NET Framework 4.7+, preserve the system-default TLS setting instead of replacing it with `Tls12`. Explicit protocol selections still have TLS 1.2 added.

## <a id="53-2-0"></a>53.2.0 - 2026-11-18
This release changes the pinned API version to `2026-11-18.endive`.

* Improve webhook signature verification error messages <!-- .hark/changes/2026-10-12_orrc_webhook-signature-diagnostics.change.md -->
  - When diagnostic metadata is present in the `Stripe-Signature` header, error messages help identify an incorrect signing secret or altered request body.
* Fix forward-compatible deserialization of unknown discriminated-union variants <!-- .hark/changes/2026-10-28_sdk_unknown-discriminated-union-fallback.change.md -->

  Preserve unknown string discriminators on concrete union bases with both Newtonsoft.Json and System.Text.Json, including safe serialization of fallback values.
* [#3491](https://github.com/stripe/stripe-dotnet/pull/3491) Prefix request_id (if available) in exception Message property <!-- .hark/changes/2026-11-05_markisaackogan_req-id-prefix-in-exception-messages.change.md -->
* [#3494](https://github.com/stripe/stripe-dotnet/pull/3494) Stop leaking a stale Stripe-Account when fetching an event's related object <!-- .hark/changes/2026-11-06_jar_event-context-account-scoping.change.md -->

  Adds `StripeClient.WithStripeContext()` to construct a `StripeClient` with the supplied `StripeContext` with `Stripe-Account` cleared.  Adds calls to `WithStripeClient` from `EventNotification.FromJson` and when processing a `V2.Core.Event` API response.
* Keep `StripeContext` segments when serializing it with Newtonsoft.Json or System.Text.Json <!-- .hark/changes/2026-11-16_zacchua_stripecontext-json-roundtrip.change.md -->

  `StripeContext` now serializes as its `Stripe-Context` string (e.g. `"acct_123/acct_456"`), matching the API's wire format, instead of `{"Segments": [...]}`, which didn't deserialize correctly. Payloads previously serialized as `{"Segments": [...]}` still deserialize correctly.
* [#3493](https://github.com/stripe/stripe-dotnet/pull/3493) Update generated code <!-- .hark/changes/2026-11-19_stripe-openapi_53fae5d3.change.md -->
  * Add support for new resource `V2.Core.ClaimableSandbox`
  * Add support for `Create`, `Get`, and `RenewOnboardingLink` methods on resource `V2.Core.ClaimableSandbox`
  * Add support for `FundingSources` on `Charge.PaymentMethodDetails.Card.Wallet.Link` and `Charge.PaymentMethodDetails.Link`
  * Add support for `Fingerprint` on `Charge.PaymentMethodDetails.Paypay`, `PaymentAttemptRecord.PaymentMethodDetails.Paypay`, and `PaymentRecord.PaymentMethodDetails.Paypay`
  * Add support for `AddressCollectionPrecision` on `Checkout.Session.AutomaticTax` and `CheckoutSessionAutomaticTaxOptions`
  * Add support for `CarRentalData` and `LodgingData` on `PaymentIntent.PaymentDetails` and `PaymentIntentPaymentDetailsOptions`
  * Change type of `PaymentLinkPaymentIntentDataOptions.CaptureMethod` from `enum('automatic'|'automatic_async'|'manual')` to `emptyable(enum('automatic'|'automatic_async'|'manual'))`
  * Add support for `CaptureMethod` on `PaymentLinkPaymentIntentDataOptions`
  * Add support for `LossMessage` on `Product.MarketingFeature`, `ProductMarketingFeatureOptions`, and `ProductMarketingFeaturesOptions`
  * Add support for `Application` on `Refund`
  * Add support for `Bizum` and `Upi` on `Refund.DestinationDetails`
  * Add support for `TaxInvoiceMonth` on `Reporting.ReportRun.Parameters` and `ReportingReportRunParametersOptions`
  * Add support for `Igic` on `Tax.Registration.CountryOptions.Es` and `TaxRegistrationCountryOptionsEsOptions`
  * Add support for `NetworkDetails` on `Treasury.InboundTransfer.FailureDetails`, `Treasury.OutboundPayment.ReturnedDetails`, `Treasury.OutboundTransfer.ReturnedDetails`, and `TreasuryInboundTransferFailureDetailsOptions`
  * Add support for `FailureDetails` on `Treasury.TestHelpersInboundTransferReturnInboundTransferOptions`
  * Add support for `AccountDashboard` on `V2.Core.AccountLink.UseCase` and `V2CoreAccountLinkUseCaseOptions`
  * Add support for `PaypayPayments` on `V2.Core.Account.Configuration.Merchant.Capabilities`, `V2.Core.Account.Configuration.Merchant`, `V2CoreAccountConfigurationMerchantCapabilitiesOptions`, and `V2CoreAccountConfigurationMerchantOptions`
  * Add support for `BilliePayments`, `MbWayPayments`, `NzBankAccountBecsDebitPayments`, and `PixPayments` on `V2.Core.Account.Configuration.Merchant.Capabilities` and `V2CoreAccountConfigurationMerchantCapabilitiesOptions`
  * Add support for `AdditionalMaterial` on `V2.Core.Account.Configuration.Merchant.KonbiniPayments` and `V2CoreAccountConfigurationMerchantKonbiniPaymentsOptions`
  * Add support for event notifications `V2CoreClaimableSandboxClaimedEvent`, `V2CoreClaimableSandboxCreatedEvent`, `V2CoreClaimableSandboxExpiredEvent`, `V2CoreClaimableSandboxExpiringEvent`, and `V2CoreClaimableSandboxUpdatedEvent` with related object `V2.Core.ClaimableSandbox`

## <a id="53-1-0"></a>53.1.0 - 2026-10-29
This release changes the pinned API version to `2026-10-28.endive`.

* [#3477](https://github.com/stripe/stripe-dotnet/pull/3477) Reject ASCII-whitespace-only webhook secrets <!-- .hark/changes/2026-10-02_zacchua_reject-blank-webhook-secrets.change.md -->
  - Reject webhook signing secrets made entirely of ASCII whitespace instead of using them as HMAC keys.
* [#3476](https://github.com/stripe/stripe-dotnet/pull/3476) Add API v2 Search support <!-- .hark/changes/2026-10-08_jar_v2-search-support.change.md -->

  Adds `Stripe.V2.StripeSearchResult<T>` and support for auto pagination of search results.
* [#3486](https://github.com/stripe/stripe-dotnet/pull/3486) Update generated code <!-- .hark/changes/2026-10-29_stripe-openapi_902831d5.change.md -->
  * Add support for new resources `V2.Core.Vault.GbBankAccount`, `V2.Core.Vault.UsBankAccount`, `V2.MoneyManagement.Adjustment`, `V2.MoneyManagement.FinancialAccount`, `V2.MoneyManagement.FinancialAddressCreditSimulation`, `V2.MoneyManagement.FinancialAddress`, `V2.MoneyManagement.InboundTransfer`, `V2.MoneyManagement.OutboundPayment`, `V2.MoneyManagement.OutboundSetupIntent`, `V2.MoneyManagement.PayoutIntent`, `V2.MoneyManagement.PayoutMethod`, `V2.MoneyManagement.PayoutMethodsBankAccountSpec`, `V2.MoneyManagement.ReceivedCredit`, `V2.MoneyManagement.RecipientVerification`, `V2.MoneyManagement.TransactionEntry`, and `V2.MoneyManagement.Transaction`
  * Add support for `Acknowledge`, `Create`, `Get`, and `RecipientVerifications` methods on resource `V2.MoneyManagement.RecipientVerification`
  * Add support for `Get` and `List` methods on resources `V2.MoneyManagement.Adjustment`, `V2.MoneyManagement.ReceivedCredit`, and `V2.MoneyManagement.TransactionEntry`
  * Add support for `Get`, `List`, `RefreshRegulatoryReceipt`, and `Update` methods on resource `V2.MoneyManagement.Transaction`
  * Add support for `Credit` method on resource `V2.MoneyManagement.FinancialAddressCreditSimulation`
  * Add support for `Get` method on resource `V2.MoneyManagement.PayoutMethodsBankAccountSpec`
  * Add support for `Archive`, `Get`, `List`, and `Unarchive` methods on resource `V2.MoneyManagement.PayoutMethod`
  * Add support for `Cancel`, `Confirm`, `Create`, `Get`, `List`, `RefreshFxQuote`, `RefreshRecipientVerification`, and `Update` methods on resource `V2.MoneyManagement.PayoutIntent`
  * Add support for `Cancel`, `Create`, `Get`, `List`, and `Update` methods on resource `V2.MoneyManagement.OutboundSetupIntent`
  * Add support for `Cancel`, `Create`, `Get`, and `List` methods on resource `V2.MoneyManagement.OutboundPayment`
  * Add support for `Create`, `Get`, and `List` methods on resources `V2.MoneyManagement.FinancialAddress` and `V2.MoneyManagement.InboundTransfer`
  * Add support for `Get`, `List`, and `Update` methods on resource `V2.MoneyManagement.FinancialAccount`
  * Add support for `Archive`, `ConfirmMicrodeposits`, `Create`, `Get`, `List`, `SendMicrodeposits`, `Unarchive`, and `Update` methods on resource `V2.Core.Vault.UsBankAccount`
  * Add support for `Archive`, `Create`, `Get`, `List`, and `Unarchive` methods on resource `V2.Core.Vault.GbBankAccount`
  * Add support for `ReportingChart`, `TerminalHardwareOrders`, and `TerminalHardwareShop` on `AccountSession.Components` and `AccountSessionComponentsOptions`
  * Add support for `WeroPayments` on `Account.Capabilities` and `AccountCapabilitiesOptions`
  * Add support for `PhysicalAddress` on `Account.Company`, `AccountCompanyOptions`, and `TokenAccountCompanyOptions`
  * Add support for `ProofOfBusinessPresence` on `AccountDocumentsOptions`
  * Add support for `SubscriptionPause` on `BillingPortal.Configuration.Features`, `BillingPortal.Session.Flow`, `BillingPortalConfigurationFeaturesOptions`, and `BillingPortalSessionFlowDataOptions`
  * Add support for `AfterExpiration` on `BillingPortal.SessionCreateOptions` and `BillingPortal.Session`
  * Add support for `SetupCredentialUsage` on `Charge.PaymentMethodDetails.Card`, `PaymentIntent.PaymentMethodOptions.Card`, `PaymentIntentPaymentMethodOptionsCardOptions`, `SetupIntent.PaymentMethodOptions.Card`, and `SetupIntentPaymentMethodOptionsCardOptions`
  * Add support for `StoredCredentialUsage` on `Charge.PaymentMethodDetails.Card`, `PaymentAttemptRecord.PaymentMethodDetails.Card`, `PaymentIntent.PaymentMethodOptions.Card`, `PaymentIntentPaymentMethodOptionsCardOptions`, and `PaymentRecord.PaymentMethodDetails.Card`
  * Add support for `AccountTaxIds`, `CustomFields`, `Description`, and `Footer` on `CheckoutSessionSubscriptionDataInvoiceSettingsOptions`, `PaymentLink.SubscriptionData.InvoiceSettings`, and `PaymentLinkSubscriptionDataInvoiceSettingsOptions`
  * Add support for `PaymentIntentData` on `Checkout.SessionUpdateOptions`
  * Add support for `IntendedSubmissionMethod` on `DisputeUpdateOptions` and `Dispute`
  * Add support for `Appeal` on `Dispute.Evidence` and `DisputeEvidenceOptions`
  * Add support for `SubmissionMethod` on `Dispute.EvidenceDetails`
  * Add support for `PauseSchedules` on `InvoiceScheduleDetailsOptions`
  * Add support for `FinancialAccount` on `Issuing.CardUpdateOptions`
  * Add support for `DeliveredAt` and `ShippedAt` on `Issuing.Card.Shipping`
  * Add support for `ReferenceStatus` and `Reference` on `Refund.DestinationDetails.AfterpayClearpay`, `Refund.DestinationDetails.Klarna`, and `Refund.DestinationDetails.Paypal`
  * Add support for `Bw`, `Ci`, `Gh`, and `Mu` on `Tax.Registration.CountryOptions` and `TaxRegistrationCountryOptionsOptions`
  * Add support for `UtilityUsersTax` on `Tax.Registration.CountryOptions.Us` and `TaxRegistrationCountryOptionsUsOptions`
  * Add support for `ReaderSecurity` and `StripeT600` on `Terminal.ConfigurationCreateOptions`, `Terminal.ConfigurationUpdateOptions`, and `Terminal.Configuration`
  * Add support for `BankAccounts` and `Cards` on `V2.Core.Account.Configuration.Recipient.Capabilities` and `V2CoreAccountConfigurationRecipientCapabilitiesOptions`
  * Add support for `PayoutMethods` on `V2.Core.Account.Defaults` and `V2CoreAccountDefaultsOptions`
  * Add support for `Alternatives` on `V2.Core.Account.FutureRequirements` and `V2.Core.Account.Requirements`
  * Add support for `Customer` and `Subscription` on `EventsV1InvoiceUpcomingEvent`
  * Add support for snapshot events `ThreeDSecureAuthenticationCanceled`, `ThreeDSecureAuthenticationChallengeStarted`, `ThreeDSecureAuthenticationErrored`, `ThreeDSecureAuthenticationFailed`, `ThreeDSecureAuthenticationRequiresChallenge`, `ThreeDSecureAuthenticationRequiresSubmission`, and `ThreeDSecureAuthenticationSucceeded` with resource `ThreeDSecure.Authentication`
  * Add support for event notifications `V1CustomerDiscountSourceChangedEvent`, `V1EntitlementsActiveEntitlementSummaryEntitlementAddedEvent`, and `V1EntitlementsActiveEntitlementSummaryEntitlementRemovedEvent`
  * Add support for event notifications `V1CustomerSubscriptionActiveEvent`, `V1CustomerSubscriptionCancelAtChangedEvent`, `V1CustomerSubscriptionDefaultPaymentMethodChangedEvent`, `V1CustomerSubscriptionIncompleteEvent`, `V1CustomerSubscriptionIncompleteExpiredEvent`, `V1CustomerSubscriptionItemAddedEvent`, `V1CustomerSubscriptionItemPriceChangedEvent`, `V1CustomerSubscriptionItemQuantityChangedEvent`, `V1CustomerSubscriptionItemRemovedEvent`, `V1CustomerSubscriptionItemTaxRatesChangedEvent`, `V1CustomerSubscriptionPastDueEvent`, `V1CustomerSubscriptionTrialingEvent`, and `V1CustomerSubscriptionUnpaidEvent` with related object `Subscription`
  * Add support for event notifications `V1FinancialConnectionsAccountBalanceRefreshFailedEvent`, `V1FinancialConnectionsAccountBalanceRefreshSucceededEvent`, `V1FinancialConnectionsAccountInferredBalancesRefreshFailedEvent`, `V1FinancialConnectionsAccountInferredBalancesRefreshSucceededEvent`, `V1FinancialConnectionsAccountOwnershipRefreshFailedEvent`, `V1FinancialConnectionsAccountOwnershipRefreshSucceededEvent`, `V1FinancialConnectionsAccountRiskIntelligenceRefreshFailedEvent`, `V1FinancialConnectionsAccountRiskIntelligenceRefreshSucceededEvent`, `V1FinancialConnectionsAccountTransactionsRefreshFailedEvent`, and `V1FinancialConnectionsAccountTransactionsRefreshSucceededEvent` with related object `FinancialConnections.Account`
  * Add support for event notifications `V1InvoiceDiscountAddedEvent`, `V1InvoiceDiscountRemovedEvent`, `V1InvoiceLineItemAddedEvent`, `V1InvoiceLineItemPricingChangedEvent`, `V1InvoiceLineItemQuantityChangedEvent`, and `V1InvoiceLineItemRemovedEvent` with related object `Invoice`
  * Add support for event notifications `V1InvoicePaymentCanceledEvent` and `V1InvoicePaymentOpenEvent` with related object `InvoicePayment`
  * Add support for event notifications `V1InvoiceitemAmountChangedEvent`, `V1InvoiceitemDiscountAddedEvent`, and `V1InvoiceitemDiscountRemovedEvent` with related object `InvoiceItem`
  * Add support for event notifications `V1PriceActivatedEvent`, `V1PriceDeactivatedEvent`, `V1PriceLookupKeyChangedEvent`, and `V1PriceTaxBehaviorChangedEvent` with related object `Price`
  * Add support for event notifications `V1ProductActivatedEvent`, `V1ProductDeactivatedEvent`, `V1ProductDefaultPriceChangedEvent`, and `V1ProductTaxCodeChangedEvent` with related object `Product`
  * Add support for event notification `V1PromotionCodeFullyRedeemedEvent` with related object `PromotionCode`
  * Add support for event notifications `V1SubscriptionSchedulePhaseAddedEvent`, `V1SubscriptionSchedulePhaseDefaultTaxRatesChangedEvent`, `V1SubscriptionSchedulePhaseEndDateChangedEvent`, `V1SubscriptionSchedulePhaseRemovedEvent`, and `V1SubscriptionSchedulePhaseTrialEndChangedEvent` with related object `SubscriptionSchedule`
  * Add support for event notification `V2MoneyManagementAdjustmentCreatedEvent` with related object `V2.MoneyManagement.Adjustment`
  * Add support for event notifications `V2MoneyManagementFinancialAccountCreatedEvent` and `V2MoneyManagementFinancialAccountUpdatedEvent` with related object `V2.MoneyManagement.FinancialAccount`
  * Add support for event notifications `V2MoneyManagementFinancialAddressActivatedEvent` and `V2MoneyManagementFinancialAddressFailedEvent` with related object `V2.MoneyManagement.FinancialAddress`
  * Add support for event notifications `V2MoneyManagementInboundTransferAvailableEvent`, `V2MoneyManagementInboundTransferBankDebitFailedEvent`, `V2MoneyManagementInboundTransferBankDebitProcessingEvent`, `V2MoneyManagementInboundTransferBankDebitQueuedEvent`, `V2MoneyManagementInboundTransferBankDebitReturnedEvent`, and `V2MoneyManagementInboundTransferBankDebitSucceededEvent` with related object `V2.MoneyManagement.InboundTransfer`
  * Add support for event notifications `V2MoneyManagementOutboundPaymentCanceledEvent`, `V2MoneyManagementOutboundPaymentCreatedEvent`, `V2MoneyManagementOutboundPaymentFailedEvent`, `V2MoneyManagementOutboundPaymentPostedEvent`, `V2MoneyManagementOutboundPaymentReturnedEvent`, `V2MoneyManagementOutboundPaymentUnderReviewEvent`, and `V2MoneyManagementOutboundPaymentUpdatedEvent` with related object `V2.MoneyManagement.OutboundPayment`
  * Add support for event notifications `V2MoneyManagementPayoutIntentCanceledEvent`, `V2MoneyManagementPayoutIntentCreatedEvent`, `V2MoneyManagementPayoutIntentPendingEvent`, `V2MoneyManagementPayoutIntentPostedEvent`, `V2MoneyManagementPayoutIntentProcessingEvent`, `V2MoneyManagementPayoutIntentRequiresActionEvent`, and `V2MoneyManagementPayoutIntentUpdatedEvent` with related object `V2.MoneyManagement.PayoutIntent`
  * Add support for event notifications `V2MoneyManagementPayoutMethodCreatedEvent` and `V2MoneyManagementPayoutMethodUpdatedEvent` with related object `V2.MoneyManagement.PayoutMethod`
  * Add support for event notifications `V2MoneyManagementReceivedCreditAvailableEvent`, `V2MoneyManagementReceivedCreditFailedEvent`, `V2MoneyManagementReceivedCreditReturnedEvent`, and `V2MoneyManagementReceivedCreditSucceededEvent` with related object `V2.MoneyManagement.ReceivedCredit`
  * Add support for event notifications `V2MoneyManagementRecipientVerificationCreatedEvent` and `V2MoneyManagementRecipientVerificationUpdatedEvent` with related object `V2.MoneyManagement.RecipientVerification`
  * Add support for event notifications `V2MoneyManagementTransactionCreatedEvent` and `V2MoneyManagementTransactionUpdatedEvent` with related object `V2.MoneyManagement.Transaction`
  * Add support for error types `AlreadyCanceledException`, `BlockedByStripeException`, `CannotProceedException`, `CapabilityNotEnabledException`, `ControlledByAlternateResourceException`, `FeatureNotEnabledException`, `FinancialAccountNotOpenException`, `FxQuoteNeedsRefreshException`, `InsufficientFundsException`, `InvalidPaymentMethodException`, `InvalidPayoutMethodException`, `InvalidVaultedCredentialException`, `NotCancelableException`, `QuotaExceededException`, `RecipientNotNotifiableException`, `VerificationAttemptFailedException`, `VerificationExpiredException`, and `VerificationNotInitiatedException`

## <a id="53-0-0"></a>53.0.0 - 2026-09-30
This release changes the pinned API version to `2026-09-30.endive`.

* [#3447](https://github.com/stripe/stripe-dotnet/pull/3447) Support `EventNotification`s with singleton related objects <!-- .hark/changes/2026-09-11_xavdid_singleton-related-object.change.md -->
* [#3451](https://github.com/stripe/stripe-dotnet/pull/3451) Allow suppressing Stripe notices <!-- .hark/changes/2026-09-15_zacchua_add-stripe-suppress-notices.change.md -->

  Set the `STRIPE_SUPPRESS_NOTICES` environment variable to `true` to suppress Stripe notices in test and sandbox environments when not running under a detected AI agent. Notices remain enabled by default and continue to be shown to AI agents.
* ⚠️ Generate operation-specific address options for V2 requests <!-- .hark/changes/2026-09-23_stripe_fix-v2-address-options.change.md -->
  * Change V2 request address properties from shared V1 address option types to operation-specific V2 address option types.
* Add support for .NET 10 <!-- .hark/changes/2026-09-25_jar_add-dotnet10-support.change.md -->

  Adds support for `net10.0` as a target framework in Stripe.net.
* ⚠️ ⚠️ Drop support for .NET 6 <!-- .hark/changes/2026-09-25_unknown_drop-dotnet-6-support.change.md -->

  Per our [language runtime support policy](https://docs.stripe.com/sdks/versioning#language-policies), Stripe.net now requires .NET Core 8 or later. .NET Standard 2.0 and .NET Framework 4.6.2 remain supported.
* [#3466](https://github.com/stripe/stripe-dotnet/pull/3466) Use ordinal comparisons for request path validation <!-- .hark/changes/2026-09-28_zacchua_use-ordinal-path-comparisons.change.md -->
* ⚠️ [#3443](https://github.com/stripe/stripe-dotnet/pull/3443) Update generated code <!-- .hark/changes/2026-09-30_stripe-openapi_6d28aedc.change.md -->
  * Add support for new resources `Apps.Install`, `ProductCatalog.TrialOffer`, `Tax.Location`, and `ThreeDSecure.Authentication`
  * Add support for `Create`, `Get`, `List`, `Uninstall`, and `Update` methods on resource `Apps.Install`
  * Add support for `Create`, `Get`, `List`, and `Update` methods on resource `ProductCatalog.TrialOffer`
  * Add support for `Create`, `Get`, and `List` methods on resource `Tax.Location`
  * Add support for `Cancel`, `Create`, `Get`, `List`, and `Submit` methods on resource `ThreeDSecure.Authentication`
  * Add support for `Pause` method on resource `Subscription`
  * Add support for `PerformanceLocation` on `Tax.CalculationLineItem` and `TaxCalculationLineItemOptions`
  * Add support for `Destination` on `Reserve.Hold`, `Reserve.Plan`, and `Reserve.Release`
  * Add support for `ManualRelease` on `Reserve.Plan`
  * Add support for `SpecifiedCommercialTransactionsActUrl` on `Account.BusinessProfile` and `AccountBusinessProfileOptions`
  * Add support for `BlikRecurringPayments` and `SequraPayments` on `Account.Capabilities`, `AccountCapabilitiesOptions`, `V2.Core.Account.Configuration.Merchant.Capabilities`, and `V2CoreAccountConfigurationMerchantCapabilitiesOptions`
  * Add support for `PaypayPayments` on `Account.Capabilities`, `Account.Settings`, `AccountCapabilitiesOptions`, and `AccountSettingsOptions`
  * Add support for `SepaDebitPayments` on `AccountSettingsOptions` and `V2CoreAccountConfigurationMerchantOptions`
  * Add support for `Paypay` on `Charge.PaymentMethodDetails`, `ConfirmationToken.PaymentMethodPreview`, `ConfirmationTokenPaymentMethodDataOptions`, `PaymentAttemptRecord.PaymentMethodDetails`, `PaymentIntent.PaymentMethodOptions`, `PaymentIntentPaymentMethodDataOptions`, `PaymentIntentPaymentMethodOptionsOptions`, `PaymentMethodConfigurationCreateOptions`, `PaymentMethodConfigurationUpdateOptions`, `PaymentMethodConfiguration`, `PaymentMethodCreateOptions`, `PaymentMethod`, `PaymentRecord.PaymentMethodDetails`, and `SetupIntentPaymentMethodDataOptions`
  * Add support for `Sequra` on `Charge.PaymentMethodDetails`, `Checkout.Session.PaymentMethodOptions`, `CheckoutSessionPaymentMethodOptionsOptions`, `ConfirmationToken.PaymentMethodPreview`, `ConfirmationTokenPaymentMethodDataOptions`, `PaymentAttemptRecord.PaymentMethodDetails`, `PaymentIntent.PaymentMethodOptions`, `PaymentIntentPaymentMethodDataOptions`, `PaymentIntentPaymentMethodOptionsOptions`, `PaymentMethodConfigurationCreateOptions`, `PaymentMethodConfigurationUpdateOptions`, `PaymentMethodConfiguration`, `PaymentMethodCreateOptions`, `PaymentMethod`, `PaymentRecord.PaymentMethodDetails`, and `SetupIntentPaymentMethodDataOptions`
  * Add support for `ElectronicCommerceIndicator` on `Charge.PaymentMethodDetails.Card`
  * ⚠️ Change type of `Charge.PaymentMethodDetails.Card.Mandate` from `string` to `expandable($Mandate)`
  * Add support for `AllowedPaymentMethodTypes` on `Checkout.SessionCreateOptions` and `Checkout.Session`
  * ⚠️ Remove support for `PaymentMethodTypes` on `Checkout.SessionCreateOptions`, `PaymentIntentConfirmOptions`, `PaymentIntentCreateOptions`, `PaymentIntentUpdateOptions`, `SetupIntentCreateOptions`, and `SetupIntentUpdateOptions`
  * Add support for `TaxDetails` on `CheckoutSessionLineItemPriceDataProductDataOptions`, `InvoiceLineItemPriceDataProductDataOptions`, `InvoiceLinePriceDataProductDataOptions`, `PaymentLinkLineItemPriceDataProductDataOptions`, `PlanProductOptions`, `PriceProductDataOptions`, `ProductCreateOptions`, `ProductUpdateOptions`, and `Product`
  * Add support for `Blik` on `CheckoutSessionPaymentMethodOptionsOptions`, `Invoice.PaymentSettings.PaymentMethodOptions`, `InvoicePaymentSettingsPaymentMethodOptionsOptions`, `Mandate.PaymentMethodDetails`, `SetupAttempt.PaymentMethodDetails`, `SetupIntent.PaymentMethodOptions`, `SetupIntentPaymentMethodOptionsOptions`, `Subscription.PaymentSettings.PaymentMethodOptions`, and `SubscriptionPaymentSettingsPaymentMethodOptionsOptions`
  * Change type of `CheckoutSessionPaymentMethodOptionsBancontactOptions.SetupFutureUsage` and `PaymentIntentPaymentMethodOptionsBlikOptions.SetupFutureUsage` from `literal('none')` to `enum('none'|'off_session')`
  * ⚠️ Change type of `Checkout.Session.PaymentMethodOptions.Bancontact.SetupFutureUsage` and `PaymentIntent.PaymentMethodOptions.Blik.SetupFutureUsage` from `literal('none')` to `enum('none'|'off_session')`
  * Add support for `Country` on `FinancialConnectionsSessionFiltersOptions`
  * ⚠️ Remove support for `Countries` on `FinancialConnections.Session.Filters` and `FinancialConnectionsSessionFiltersOptions`
  * Add support for `InvoicingRules` on `InvoiceItemUpdateOptions` and `InvoiceItem`
  * Add support for `CompanyDetails` on `Invoice.PaymentSettings.PaymentMethodOptions.Billie`, `InvoicePaymentSettingsPaymentMethodOptionsBillieOptions`, `PaymentIntent.PaymentMethodOptions.Billie`, `PaymentIntentPaymentMethodOptionsBillieOptions`, `Subscription.PaymentSettings.PaymentMethodOptions.Billie`, and `SubscriptionPaymentSettingsPaymentMethodOptionsBillieOptions`
  * Add support for `Reference` on `Invoice.PaymentSettings.PaymentMethodOptions.Billie`, `InvoicePaymentSettingsPaymentMethodOptionsBillieOptions`, `PaymentIntent.PaymentMethodOptions.Billie`, and `PaymentIntentPaymentMethodOptionsBillieOptions`
  * Add support for `Pause` on `InvoiceSubscriptionDetailsOptions`
  * ⚠️ Change type of `InvoiceSubscriptionDetailsOptions.BillingCycleAnchor` from `enum('now'|'unchanged') | DateTime` to `billing_cycle_anchor_param`
  * Add support for `CurrentTrial` on `InvoiceSubscriptionDetailsItemOptions`, `SubscriptionItemCreateOptions`, `SubscriptionItemOptions`, `SubscriptionItemUpdateOptions`, and `SubscriptionItem`
  * Add support for `StatusDetails` on `Invoice` and `Subscription`
  * Add support for `India` on `Mandate.PaymentMethodDetails.Card`
  * Add support for `Momo` on `PaymentAttemptRecord.PaymentMethodDetails` and `PaymentRecord.PaymentMethodDetails`
  * Add support for `Link` on `PaymentAttemptRecord.PaymentMethodDetails.Card.Wallet` and `PaymentRecord.PaymentMethodDetails.Card.Wallet`
  * Add support for `FundingSourceGroup` on `PaymentAttemptRecord.PaymentMethodDetails.Link` and `PaymentRecord.PaymentMethodDetails.Link`
  * Add support for `MandateOptions` on `PaymentIntent.PaymentMethodOptions.Blik` and `PaymentIntentPaymentMethodOptionsBlikOptions`
  * Add support for `PaymentRecord` on `PaymentIntent`
  * Add support for `ExpiresAt` on `PaymentIntent.NextAction.SwishHandleRedirectOrDisplayQrCode.QrCode`
  * ⚠️ Remove support for `Payto` on `PaymentMethodUpdateOptions`
  * Add support for `Canceled` on `PaymentRecordReportPaymentAttemptOptions` and `PaymentRecordReportPaymentOptions`
  * Add support for `EarlyFraudWarning` and `FraudulentDispute` on `Radar.PaymentEvaluation.Signals`
  * ⚠️ Change type of `Radar.PaymentEvaluation.Signals.FraudulentPayment.Score` from `number` to `nullable(number)`
  * Add support for `PauseSchedules` on `SubscriptionScheduleCreateOptions`, `SubscriptionScheduleUpdateOptions`, and `SubscriptionSchedule`
  * ⚠️ Change type of `SubscriptionResumeOptions.BillingCycleAnchor` and `SubscriptionUpdateOptions.BillingCycleAnchor` from `enum('now'|'unchanged')` to `billing_cycle_anchor_param`
  * Add support for `BillingCycleAnchor` on `Subscription.TrialSettings.EndBehavior` and `SubscriptionTrialSettingsEndBehaviorOptions`
  * Add support for `PaymentBehavior` on `SubscriptionResumeOptions`
  * Add support for `CancelAtPeriodEnd` on `Subscription.PendingUpdate`
  * ⚠️ Remove support for `Igic` on `Tax.Registration.CountryOptions.At`, `Tax.Registration.CountryOptions.Be`, `Tax.Registration.CountryOptions.Bg`, `Tax.Registration.CountryOptions.Cy`, `Tax.Registration.CountryOptions.Cz`, `Tax.Registration.CountryOptions.De`, `Tax.Registration.CountryOptions.Dk`, `Tax.Registration.CountryOptions.Ee`, `Tax.Registration.CountryOptions.Es`, `Tax.Registration.CountryOptions.Fi`, `Tax.Registration.CountryOptions.Fr`, `Tax.Registration.CountryOptions.Gr`, `Tax.Registration.CountryOptions.Hr`, `Tax.Registration.CountryOptions.Hu`, `Tax.Registration.CountryOptions.Ie`, `Tax.Registration.CountryOptions.It`, `Tax.Registration.CountryOptions.Lt`, `Tax.Registration.CountryOptions.Lu`, `Tax.Registration.CountryOptions.Lv`, `Tax.Registration.CountryOptions.Mt`, `Tax.Registration.CountryOptions.Nl`, `Tax.Registration.CountryOptions.Pl`, `Tax.Registration.CountryOptions.Pt`, `Tax.Registration.CountryOptions.Ro`, `Tax.Registration.CountryOptions.Se`, `Tax.Registration.CountryOptions.Si`, `Tax.Registration.CountryOptions.Sk`, `TaxRegistrationCountryOptionsAtOptions`, `TaxRegistrationCountryOptionsBeOptions`, `TaxRegistrationCountryOptionsBgOptions`, `TaxRegistrationCountryOptionsCyOptions`, `TaxRegistrationCountryOptionsCzOptions`, `TaxRegistrationCountryOptionsDeOptions`, `TaxRegistrationCountryOptionsDkOptions`, `TaxRegistrationCountryOptionsEeOptions`, `TaxRegistrationCountryOptionsEsOptions`, `TaxRegistrationCountryOptionsFiOptions`, `TaxRegistrationCountryOptionsFrOptions`, `TaxRegistrationCountryOptionsGrOptions`, `TaxRegistrationCountryOptionsHrOptions`, `TaxRegistrationCountryOptionsHuOptions`, `TaxRegistrationCountryOptionsIeOptions`, `TaxRegistrationCountryOptionsItOptions`, `TaxRegistrationCountryOptionsLtOptions`, `TaxRegistrationCountryOptionsLuOptions`, `TaxRegistrationCountryOptionsLvOptions`, `TaxRegistrationCountryOptionsMtOptions`, `TaxRegistrationCountryOptionsNlOptions`, `TaxRegistrationCountryOptionsPlOptions`, `TaxRegistrationCountryOptionsPtOptions`, `TaxRegistrationCountryOptionsRoOptions`, `TaxRegistrationCountryOptionsSeOptions`, `TaxRegistrationCountryOptionsSiOptions`, and `TaxRegistrationCountryOptionsSkOptions`
  * Add support for `AdmissionsTax`, `AttendanceTax`, `EntertainmentTax`, `GrossReceiptsTax`, `HospitalityTax`, `LuxuryTax`, `ResortTax`, and `TourismTax` on `Tax.Registration.CountryOptions.Us` and `TaxRegistrationCountryOptionsUsOptions`
  * Add support for `Requirements` on `TaxCode`
  * ⚠️ Remove support for `Configurations` on `V2.Core.AccountLink.UseCase.AccountOnboarding`, `V2.Core.AccountLink.UseCase.AccountUpdate`, `V2CoreAccountLinkUseCaseAccountOnboardingOptions`, and `V2CoreAccountLinkUseCaseAccountUpdateOptions`
  * Add support for `SatispayPayments` on `V2.Core.Account.Configuration.Merchant.Capabilities` and `V2CoreAccountConfigurationMerchantCapabilitiesOptions`
  * Add support for `SnapshotEvent` on `V2.Core.Event`
  * Add support for snapshot events `AppsInstallCreated`, `AppsInstallDeleted`, and `AppsInstallUpdated` with resource `Apps.Install`
  * Add support for event notifications `V1AccountApplicationAuthorizedEvent`, `V1AccountApplicationDeauthorizedEvent`, `V1AccountExternalAccountCreatedEvent`, `V1AccountExternalAccountDeletedEvent`, `V1AccountExternalAccountUpdatedEvent`, `V1BillingPortalSessionCreatedEvent`, and `V1EntitlementsActiveEntitlementSummaryUpdatedEvent`
  * Add support for event notification `V1AccountUpdatedEvent` with related object `Account`
  * Add support for event notifications `V1ApplicationFeeCreatedEvent` and `V1ApplicationFeeRefundedEvent` with related object `ApplicationFee`
  * Add support for event notification `V1ApplicationFeeRefundUpdatedEvent` with related object `ApplicationFeeRefund`
  * Add support for event notification `V1BalanceAvailableEvent` with related object `Balance`
  * Add support for event notification `V1BalanceSettingsUpdatedEvent` with related object `BalanceSettings`
  * Add support for event notification `V1BillingAlertTriggeredEvent` with related object `Billing.Alert`
  * Add support for event notification `V1BillingCreditBalanceTransactionCreatedEvent` with related object `Billing.CreditBalanceTransaction`
  * Add support for event notifications `V1BillingCreditGrantCreatedEvent` and `V1BillingCreditGrantUpdatedEvent` with related object `Billing.CreditGrant`
  * Add support for event notifications `V1BillingMeterCreatedEvent`, `V1BillingMeterDeactivatedEvent`, `V1BillingMeterReactivatedEvent`, and `V1BillingMeterUpdatedEvent` with related object `Billing.Meter`
  * Add support for event notifications `V1BillingPortalConfigurationCreatedEvent` and `V1BillingPortalConfigurationUpdatedEvent` with related object `BillingPortal.Configuration`
  * Add support for event notification `V1CapabilityUpdatedEvent` with related object `Capability`
  * Add support for event notification `V1CashBalanceFundsAvailableEvent` with related object `CashBalance`
  * Add support for event notifications `V1ChargeCapturedEvent`, `V1ChargeExpiredEvent`, `V1ChargeFailedEvent`, `V1ChargePendingEvent`, `V1ChargeRefundedEvent`, `V1ChargeSucceededEvent`, and `V1ChargeUpdatedEvent` with related object `Charge`
  * Add support for event notifications `V1ChargeDisputeClosedEvent`, `V1ChargeDisputeCreatedEvent`, `V1ChargeDisputeFundsReinstatedEvent`, `V1ChargeDisputeFundsWithdrawnEvent`, and `V1ChargeDisputeUpdatedEvent` with related object `Dispute`
  * Add support for event notifications `V1ChargeRefundUpdatedEvent`, `V1RefundCreatedEvent`, `V1RefundFailedEvent`, and `V1RefundUpdatedEvent` with related object `Refund`
  * Add support for event notifications `V1CheckoutSessionAsyncPaymentFailedEvent`, `V1CheckoutSessionAsyncPaymentSucceededEvent`, `V1CheckoutSessionCompletedEvent`, and `V1CheckoutSessionExpiredEvent` with related object `Checkout.Session`
  * Add support for event notifications `V1ClimateOrderCanceledEvent`, `V1ClimateOrderCreatedEvent`, `V1ClimateOrderDelayedEvent`, `V1ClimateOrderDeliveredEvent`, and `V1ClimateOrderProductSubstitutedEvent` with related object `Climate.Order`
  * Add support for event notifications `V1ClimateProductCreatedEvent` and `V1ClimateProductPricingUpdatedEvent` with related object `Climate.Product`
  * Add support for event notifications `V1CouponCreatedEvent`, `V1CouponDeletedEvent`, and `V1CouponUpdatedEvent` with related object `Coupon`
  * Add support for event notifications `V1CreditNoteCreatedEvent`, `V1CreditNoteUpdatedEvent`, and `V1CreditNoteVoidedEvent` with related object `CreditNote`
  * Add support for event notifications `V1CustomerCreatedEvent`, `V1CustomerDeletedEvent`, and `V1CustomerUpdatedEvent` with related object `Customer`
  * Add support for event notifications `V1CustomerDiscountCreatedEvent`, `V1CustomerDiscountDeletedEvent`, and `V1CustomerDiscountUpdatedEvent` with related object `Discount`
  * Add support for event notifications `V1CustomerSubscriptionCreatedEvent`, `V1CustomerSubscriptionDeletedEvent`, `V1CustomerSubscriptionPausedEvent`, `V1CustomerSubscriptionPendingUpdateAppliedEvent`, `V1CustomerSubscriptionPendingUpdateExpiredEvent`, `V1CustomerSubscriptionResumedEvent`, `V1CustomerSubscriptionTrialWillEndEvent`, and `V1CustomerSubscriptionUpdatedEvent` with related object `Subscription`
  * Add support for event notifications `V1CustomerTaxIdCreatedEvent`, `V1CustomerTaxIdDeletedEvent`, and `V1CustomerTaxIdUpdatedEvent` with related object `TaxId`
  * Add support for event notification `V1CustomerCashBalanceTransactionCreatedEvent` with related object `CustomerCashBalanceTransaction`
  * Add support for event notification `V1FileCreatedEvent` with related object `File`
  * Add support for event notifications `V1FinancialConnectionsAccountAccountNumbersUpdatedEvent`, `V1FinancialConnectionsAccountCreatedEvent`, `V1FinancialConnectionsAccountDeactivatedEvent`, `V1FinancialConnectionsAccountDisconnectedEvent`, `V1FinancialConnectionsAccountExpectedDeactivationDateUpdatedEvent`, `V1FinancialConnectionsAccountReactivatedEvent`, `V1FinancialConnectionsAccountRefreshedBalanceEvent`, `V1FinancialConnectionsAccountRefreshedOwnershipEvent`, `V1FinancialConnectionsAccountRefreshedTransactionsEvent`, `V1FinancialConnectionsAccountSupportedPaymentMethodTypesUpdatedEvent`, `V1FinancialConnectionsAccountUpcomingAccountNumberExpiryEvent`, and `V1FinancialConnectionsAccountUpcomingDeactivationEvent` with related object `FinancialConnections.Account`
  * Add support for event notifications `V1IdentityVerificationSessionCanceledEvent`, `V1IdentityVerificationSessionCreatedEvent`, `V1IdentityVerificationSessionProcessingEvent`, `V1IdentityVerificationSessionRedactedEvent`, `V1IdentityVerificationSessionRequiresInputEvent`, and `V1IdentityVerificationSessionVerifiedEvent` with related object `Identity.VerificationSession`
  * Add support for event notifications `V1InvoiceCreatedEvent`, `V1InvoiceDeletedEvent`, `V1InvoiceFinalizationFailedEvent`, `V1InvoiceFinalizedEvent`, `V1InvoiceMarkedUncollectibleEvent`, `V1InvoiceOverdueEvent`, `V1InvoiceOverpaidEvent`, `V1InvoicePaidEvent`, `V1InvoicePaymentActionRequiredEvent`, `V1InvoicePaymentAttemptRequiredEvent`, `V1InvoicePaymentFailedEvent`, `V1InvoicePaymentSucceededEvent`, `V1InvoiceSentEvent`, `V1InvoiceUpcomingEvent`, `V1InvoiceUpdatedEvent`, `V1InvoiceVoidedEvent`, and `V1InvoiceWillBeDueEvent` with related object `Invoice`
  * Add support for event notification `V1InvoicePaymentPaidEvent` with related object `InvoicePayment`
  * Add support for event notifications `V1InvoiceitemCreatedEvent` and `V1InvoiceitemDeletedEvent` with related object `InvoiceItem`
  * Add support for event notifications `V1IssuingAuthorizationCreatedEvent`, `V1IssuingAuthorizationRequestEvent`, and `V1IssuingAuthorizationUpdatedEvent` with related object `Issuing.Authorization`
  * Add support for event notifications `V1IssuingCardCreatedEvent` and `V1IssuingCardUpdatedEvent` with related object `Issuing.Card`
  * Add support for event notifications `V1IssuingCardholderCreatedEvent` and `V1IssuingCardholderUpdatedEvent` with related object `Issuing.Cardholder`
  * Add support for event notifications `V1IssuingDisputeClosedEvent`, `V1IssuingDisputeCreatedEvent`, `V1IssuingDisputeFundsReinstatedEvent`, `V1IssuingDisputeFundsRescindedEvent`, `V1IssuingDisputeSubmittedEvent`, and `V1IssuingDisputeUpdatedEvent` with related object `Issuing.Dispute`
  * Add support for event notifications `V1IssuingPersonalizationDesignActivatedEvent`, `V1IssuingPersonalizationDesignDeactivatedEvent`, `V1IssuingPersonalizationDesignRejectedEvent`, and `V1IssuingPersonalizationDesignUpdatedEvent` with related object `Issuing.PersonalizationDesign`
  * Add support for event notifications `V1IssuingTokenCreatedEvent` and `V1IssuingTokenUpdatedEvent` with related object `Issuing.Token`
  * Add support for event notifications `V1IssuingTransactionCreatedEvent`, `V1IssuingTransactionPurchaseDetailsReceiptUpdatedEvent`, and `V1IssuingTransactionUpdatedEvent` with related object `Issuing.Transaction`
  * Add support for event notification `V1MandateUpdatedEvent` with related object `Mandate`
  * Add support for event notifications `V1PaymentIntentAmountCapturableUpdatedEvent`, `V1PaymentIntentCanceledEvent`, `V1PaymentIntentCreatedEvent`, `V1PaymentIntentPartiallyFundedEvent`, `V1PaymentIntentPaymentFailedEvent`, `V1PaymentIntentProcessingEvent`, `V1PaymentIntentRequiresActionEvent`, and `V1PaymentIntentSucceededEvent` with related object `PaymentIntent`
  * Add support for event notifications `V1PaymentLinkCreatedEvent` and `V1PaymentLinkUpdatedEvent` with related object `PaymentLink`
  * Add support for event notifications `V1PaymentMethodAttachedEvent`, `V1PaymentMethodAutomaticallyUpdatedEvent`, `V1PaymentMethodDetachedEvent`, and `V1PaymentMethodUpdatedEvent` with related object `PaymentMethod`
  * Add support for event notifications `V1PayoutCanceledEvent`, `V1PayoutCreatedEvent`, `V1PayoutFailedEvent`, `V1PayoutPaidEvent`, `V1PayoutReconciliationCompletedEvent`, and `V1PayoutUpdatedEvent` with related object `Payout`
  * Add support for event notifications `V1PersonCreatedEvent`, `V1PersonDeletedEvent`, and `V1PersonUpdatedEvent` with related object `Person`
  * Add support for event notifications `V1PlanCreatedEvent`, `V1PlanDeletedEvent`, and `V1PlanUpdatedEvent` with related object `Plan`
  * Add support for event notifications `V1PriceCreatedEvent`, `V1PriceDeletedEvent`, and `V1PriceUpdatedEvent` with related object `Price`
  * Add support for event notifications `V1ProductCreatedEvent`, `V1ProductDeletedEvent`, and `V1ProductUpdatedEvent` with related object `Product`
  * Add support for event notifications `V1PromotionCodeCreatedEvent` and `V1PromotionCodeUpdatedEvent` with related object `PromotionCode`
  * Add support for event notifications `V1QuoteAcceptedEvent`, `V1QuoteCanceledEvent`, `V1QuoteCreatedEvent`, and `V1QuoteFinalizedEvent` with related object `Quote`
  * Add support for event notifications `V1RadarEarlyFraudWarningCreatedEvent` and `V1RadarEarlyFraudWarningUpdatedEvent` with related object `Radar.EarlyFraudWarning`
  * Add support for event notifications `V1ReviewClosedEvent` and `V1ReviewOpenedEvent` with related object `Review`
  * Add support for event notifications `V1SetupIntentCanceledEvent`, `V1SetupIntentCreatedEvent`, `V1SetupIntentRequiresActionEvent`, `V1SetupIntentSetupFailedEvent`, and `V1SetupIntentSucceededEvent` with related object `SetupIntent`
  * Add support for event notification `V1SigmaScheduledQueryRunCreatedEvent` with related object `Sigma.ScheduledQueryRun`
  * Add support for event notifications `V1SourceCanceledEvent`, `V1SourceChargeableEvent`, `V1SourceFailedEvent`, and `V1SourceRefundAttributesRequiredEvent` with related object `Source`
  * Add support for event notifications `V1SubscriptionScheduleAbortedEvent`, `V1SubscriptionScheduleCanceledEvent`, `V1SubscriptionScheduleCompletedEvent`, `V1SubscriptionScheduleCreatedEvent`, `V1SubscriptionScheduleExpiringEvent`, `V1SubscriptionScheduleReleasedEvent`, and `V1SubscriptionScheduleUpdatedEvent` with related object `SubscriptionSchedule`
  * Add support for event notification `V1TaxSettingsUpdatedEvent` with related object `Tax.Settings`
  * Add support for event notifications `V1TaxRateCreatedEvent` and `V1TaxRateUpdatedEvent` with related object `TaxRate`
  * Add support for event notifications `V1TerminalReaderActionFailedEvent`, `V1TerminalReaderActionSucceededEvent`, and `V1TerminalReaderActionUpdatedEvent` with related object `Terminal.Reader`
  * Add support for event notifications `V1TestHelpersTestClockAdvancingEvent`, `V1TestHelpersTestClockCreatedEvent`, `V1TestHelpersTestClockDeletedEvent`, `V1TestHelpersTestClockInternalFailureEvent`, and `V1TestHelpersTestClockReadyEvent` with related object `TestHelpers.TestClock`
  * Add support for event notifications `V1TopupCanceledEvent`, `V1TopupCreatedEvent`, `V1TopupFailedEvent`, `V1TopupReversedEvent`, and `V1TopupSucceededEvent` with related object `Topup`
  * Add support for event notifications `V1TransferCreatedEvent`, `V1TransferReversedEvent`, and `V1TransferUpdatedEvent` with related object `Transfer`
* [#3468](https://github.com/stripe/stripe-dotnet/pull/3468) Update generated code <!-- .hark/changes/2026-09-30_stripe-openapi_a0dbd7a0.change.md -->
  * Release specs are identical.

## <a id="52-4-2"></a>52.4.2 - 2026-09-09
* [#3445](https://github.com/stripe/stripe-dotnet/pull/3445) Validate that webhook secrets are non-empty <!-- .hark/changes/2026-09-09_xavdid_validate-webhook-secrets.change.md -->

## <a id="52-4-1"></a>52.4.1 - 2026-09-01
* [#3441](https://github.com/stripe/stripe-dotnet/pull/3441) Harden API requestor code against malicious URLs <!-- .hark/changes/2026-08-31_xavdid_harden-api-requestor.change.md -->

## <a id="52-4-0"></a>52.4.0 - 2026-08-26
This release changes the pinned API version to `2026-08-26.dahlia`.

* [#3426](https://github.com/stripe/stripe-dotnet/pull/3426) Add new `EventNotificationHandler` class for better thin event management <!-- .hark/changes/2026-08-19_xavdid_add-new-eventnotific.change.md -->
  - We've been putting a lot of time into rethinking the event handling experience in the SDKs. This new class is the culmination [of that effort](https://stripe.dev/blog/event-notification-handlers-thin-events).
  - They're designed for a tight coupling with both `StripeClient` and the fully-typed nature of [thin events](https://docs.stripe.com/event-destinations#thin-events). This delivers painless event destination upgrades, in-editor checks for common mistakes, and better code modularity.
  - Now that we've released [thin event notifications for v1 objects](https://docs.stripe.com/changelog#2026-08-26.dahlia), these new handlers are our recommended path for all integrations using thin event notifications.
  - See more detailed docs here: https://docs.stripe.com/webhooks/event-notification-handlers
* ⚠️ [#3436](https://github.com/stripe/stripe-dotnet/pull/3436) Update generated code <!-- .hark/changes/2026-08-26_stripe-openapi_update-generated-code.change.md -->
  * Add support for new resource `Billing.FeedbackOption`
  * Add support for `Create`, `Deactivate`, `Get`, `List`, and `Update` methods on resource `Billing.FeedbackOption`
  * Add support for `PaymentMethodSettings` on `AccountSession.Components` and `AccountSessionComponentsOptions`
  * Add support for `FeedbackOptions` on `BillingPortal.Configuration.Features.SubscriptionCancel.CancellationReason` and `BillingPortalConfigurationFeaturesSubscriptionCancelCancellationReasonOptions`
  * Add support for `CustomerUpdate` on `BillingPortal.Session.Flow`
  * Add support for `FundingSourceGroup` on `Charge.PaymentMethodDetails.Card.Wallet.Link` and `Charge.PaymentMethodDetails.Link`
  * Add support for `FundingTypesBlocked` on `Checkout.Session.PaymentMethodOptions.Card.Restrictions` and `CheckoutSessionPaymentMethodOptionsCardRestrictionsOptions`
  * Add support for `Metadata` on `ConfirmationToken`
  * Add support for `ActiveEntitlements` and `CustomerPortal` on `CustomerSession.Components` and `CustomerSessionComponentsOptions`
  * Add support for `Country` on `FinancialConnections.Session.Filters`
  * Add support for `FrozenFields` on `InvoiceItem`
  * Add support for `Billie` on `Invoice.PaymentSettings.PaymentMethodOptions`, `InvoicePaymentSettingsPaymentMethodOptionsOptions`, `Subscription.PaymentSettings.PaymentMethodOptions`, and `SubscriptionPaymentSettingsPaymentMethodOptionsOptions`
  * ⚠️ Remove support for `Cryptogram` on `PaymentAttemptRecord.PaymentMethodDetails.Card.ThreeDSecure` and `PaymentRecord.PaymentMethodDetails.Card.ThreeDSecure`
  * Add support for `ApplicationFeeAmount`, `ApplicationFeePercent`, `OnBehalfOf`, and `TransferData` on `PaymentLinkUpdateOptions`
  * Add support for `FeedbackOption` on `Subscription.CancellationDetails` and `SubscriptionCancellationDetailsOptions`
  * Add support for `Igic` on `Tax.Registration.CountryOptions.At`, `Tax.Registration.CountryOptions.Be`, `Tax.Registration.CountryOptions.Bg`, `Tax.Registration.CountryOptions.Cy`, `Tax.Registration.CountryOptions.Cz`, `Tax.Registration.CountryOptions.De`, `Tax.Registration.CountryOptions.Dk`, `Tax.Registration.CountryOptions.Ee`, `Tax.Registration.CountryOptions.Es`, `Tax.Registration.CountryOptions.Fi`, `Tax.Registration.CountryOptions.Fr`, `Tax.Registration.CountryOptions.Gr`, `Tax.Registration.CountryOptions.Hr`, `Tax.Registration.CountryOptions.Hu`, `Tax.Registration.CountryOptions.Ie`, `Tax.Registration.CountryOptions.It`, `Tax.Registration.CountryOptions.Lt`, `Tax.Registration.CountryOptions.Lu`, `Tax.Registration.CountryOptions.Lv`, `Tax.Registration.CountryOptions.Mt`, `Tax.Registration.CountryOptions.Nl`, `Tax.Registration.CountryOptions.Pl`, `Tax.Registration.CountryOptions.Pt`, `Tax.Registration.CountryOptions.Ro`, `Tax.Registration.CountryOptions.Se`, `Tax.Registration.CountryOptions.Si`, `Tax.Registration.CountryOptions.Sk`, `TaxRegistrationCountryOptionsAtOptions`, `TaxRegistrationCountryOptionsBeOptions`, `TaxRegistrationCountryOptionsBgOptions`, `TaxRegistrationCountryOptionsCyOptions`, `TaxRegistrationCountryOptionsCzOptions`, `TaxRegistrationCountryOptionsDeOptions`, `TaxRegistrationCountryOptionsDkOptions`, `TaxRegistrationCountryOptionsEeOptions`, `TaxRegistrationCountryOptionsEsOptions`, `TaxRegistrationCountryOptionsFiOptions`, `TaxRegistrationCountryOptionsFrOptions`, `TaxRegistrationCountryOptionsGrOptions`, `TaxRegistrationCountryOptionsHrOptions`, `TaxRegistrationCountryOptionsHuOptions`, `TaxRegistrationCountryOptionsIeOptions`, `TaxRegistrationCountryOptionsItOptions`, `TaxRegistrationCountryOptionsLtOptions`, `TaxRegistrationCountryOptionsLuOptions`, `TaxRegistrationCountryOptionsLvOptions`, `TaxRegistrationCountryOptionsMtOptions`, `TaxRegistrationCountryOptionsNlOptions`, `TaxRegistrationCountryOptionsPlOptions`, `TaxRegistrationCountryOptionsPtOptions`, `TaxRegistrationCountryOptionsRoOptions`, `TaxRegistrationCountryOptionsSeOptions`, `TaxRegistrationCountryOptionsSiOptions`, and `TaxRegistrationCountryOptionsSkOptions`

## <a id="52-3-0"></a>52.3.0 - 2026-08-10
* [#3420](https://github.com/stripe/stripe-dotnet/pull/3420) Add `stripe.major_api_version` constant <!-- .hark/changes/2026-08-06_xavdid_add-stripe-majorapivers.change.md -->
* [#3416](https://github.com/stripe/stripe-dotnet/pull/3416) add/adjust event parsing helpers <!-- .hark/changes/2026-08-07_xavdid_add-adjust-event.change.md -->
  - Added methods that return which return their respective `Event`/`EventNotification` class instances without verifying authenticity. Use them when you've previously verified an event (e.g. you verified, put the event in a queue, and are now processing). Supports events from [AWS EventBridge](https://docs.stripe.com/event-destinations/eventbridge) and [Azure Event Grid](https://docs.stripe.com/event-destinations/eventgrid) natively.
    - `EventUtility.ConstructEventWithoutVerification(json)`
    - `StripeClient.ParseEventNotificationWithoutVerification(json)`
  - Added `EventUtility.GenerateSignatureHeader(payload, secret)`, which computes a full `Stripe-Signature` header for the given payload. Useful for unit tests!
* [#3422](https://github.com/stripe/stripe-dotnet/pull/3422) Surface `object` property on `EventNotification` <!-- .hark/changes/2026-08-07_xavdid_surface-object-property.change.md -->

## <a id="52-2-0"></a>52.2.0 - 2026-07-29
This release changes the pinned API version to `2026-07-29.dahlia`.

* [#3417](https://github.com/stripe/stripe-dotnet/pull/3417) Update generated code <!-- .hark/changes/2026-07-29_stripe-openapi_update-generated-code.change.md -->
  * Add support for new resource `FinancialConnections.Authorization`
  * Add support for `Unreject` method on resource `Account`
  * Add support for `List` method on resource `PaymentRecord`
  * Add support for `SmartDisputesManagement` on `AccountSession.Components.DisputesList.Features`, `AccountSession.Components.PaymentDetails.Features`, `AccountSession.Components.PaymentDisputes.Features`, `AccountSession.Components.Payments.Features`, `AccountSessionComponentsDisputesListFeaturesOptions`, `AccountSessionComponentsPaymentDetailsFeaturesOptions`, `AccountSessionComponentsPaymentDisputesFeaturesOptions`, and `AccountSessionComponentsPaymentsFeaturesOptions`
  * Add support for `AdministrativeAddress` and `PrincipalPlaceOfBusiness` on `Account.Company`, `AccountCompanyOptions`, and `TokenAccountCompanyOptions`
  * Add support for `SepaDebitPayments` on `AccountSettingsOptions`
  * Remove support for `ProofOfRegistration` on `AccountDocumentsOptions`.  This field was limited-use and is being deprecated.
  * Add support for `PayoutsAction` on `AccountRejectOptions`
  * Remove support for `DynamicTaxRates` on `CheckoutSessionLineItemOptions`.  This field was limited-use and is being deprecated.
  * Add support for `SetupFutureUsage` on `Checkout.Session.PaymentMethodOptions.Payco`, `Checkout.Session.PaymentMethodOptions.SamsungPay`, `CheckoutSessionPaymentMethodOptionsPaycoOptions`, `CheckoutSessionPaymentMethodOptionsSamsungPayOptions`, `PaymentIntent.PaymentMethodOptions.Payco`, `PaymentIntent.PaymentMethodOptions.SamsungPay`, `PaymentIntentPaymentMethodOptionsPaycoOptions`, `PaymentIntentPaymentMethodOptionsSamsungPayOptions`, and `PaymentLinkPaymentIntentDataOptions`
  * Add support for `Network` on `Dispute.PaymentMethodDetails.Card`
  * Add support for `Limits` and `ManualEntry` on `FinancialConnections.SessionCreateOptions` and `FinancialConnections.Session`
  * Add support for `RequirePaymentMethodSupport` on `FinancialConnections.Session.Filters` and `FinancialConnectionsSessionFiltersOptions`
  * Add support for `BankAccountToken` on `FinancialConnections.Session`
  * Add support for `Metadata` on `InvoiceSubscriptionDetailsOptions`
  * Add support for `BusinessName` on `Issuing.Card.Shipping` and `IssuingCardShippingOptions`
  * Add support for `AllowedPaymentMethodTypes` on `PaymentIntentConfirmOptions`, `PaymentIntentCreateOptions`, `PaymentIntentUpdateOptions`, `PaymentIntent`, `SetupIntentConfirmOptions`, `SetupIntentCreateOptions`, `SetupIntentUpdateOptions`, and `SetupIntent`
  * Add support for `Referrer` on `PaymentIntentRadarOptionsOptions`
  * Add support for `ConsentCollection` and `ShippingOptions` on `PaymentLinkUpdateOptions`
  * Add support for `CustomFields`, `Description`, and `Footer` on `Quote.InvoiceSettings`, `QuoteInvoiceSettingsOptions`, `SubscriptionSchedule.DefaultSettings.InvoiceSettings`, `SubscriptionSchedule.Phase.InvoiceSettings`, `SubscriptionScheduleDefaultSettingsInvoiceSettingsOptions`, and `SubscriptionSchedulePhaseInvoiceSettingsOptions`
  * Add support for `CustomerAccount` and `Customer` on `Refund`
  * Add support for `PaymentMethod` on `Refund` and `Topup`
  * Add support for `Trial` on `SubscriptionSchedule.Phase`
  * Add support for `MassTransitParkingTax` and `ParkingTax` on `Tax.Registration.CountryOptions.Us` and `TaxRegistrationCountryOptionsUsOptions`
  * Add support for `InitiatedBy` and `PaymentMethodOptions` on `Topup`
  * Add support for `AdditionalAddresses` on `V2.Core.Account.Identity.BusinessDetails`, `V2CoreAccountIdentityBusinessDetailsOptions`, and `V2CoreAccountTokenIdentityBusinessDetailsOptions`
  * Add support for snapshot events `FinancialConnectionsAccountExpectedDeactivationDateUpdated`, `FinancialConnectionsAccountSupportedPaymentMethodTypesUpdated`, and `FinancialConnectionsAccountUpcomingDeactivation` with resource `FinancialConnections.Account`
  * Add support for snapshot events `FinancialConnectionsAuthorizationExpectedDeactivationDateUpdated` and `FinancialConnectionsAuthorizationUpcomingDeactivation` with resource `FinancialConnections.Authorization`

## <a id="52-1-1"></a>52.1.1 - 2026-07-15
* [#3408](https://github.com/stripe/stripe-dotnet/pull/3408) Make Error fields generated <!-- .hark/changes/2026-07-10_xavdid_make-error-fields.change.md -->
* [#3409](https://github.com/stripe/stripe-dotnet/pull/3409) Replace source hash with Telemetry UUID <!-- .hark/changes/2026-07-16_xavdid_replace-source-hash.change.md -->

## <a id="52-1-0"></a>52.1.0 - 2026-06-24
This release changes the pinned API version to `2026-06-24.dahlia`.

* ⚠️ [#3399](https://github.com/stripe/stripe-dotnet/pull/3399) Update generated code <!-- .hark/changes/2026-06-24_xavdid_update-generated-code.change.md -->
  * Add support for `ReleaseDetails` on `Reserve.Hold`
  * Add support for `BuyerId` on `Charge.PaymentMethodDetails.Bizum`, `ConfirmationToken.PaymentMethodPreview.Bizum`, `ConfirmationToken.PaymentMethodPreview.Blik`, `PaymentAttemptRecord.PaymentMethodDetails.Bizum`, `PaymentMethod.Bizum`, `PaymentMethod.Blik`, and `PaymentRecord.PaymentMethodDetails.Bizum`
  * Add support for `TransactionLinkId` on `Charge.PaymentMethodDetails.Card`
  * Add support for `Fingerprint` on `Charge.PaymentMethodDetails.Pix`, `ConfirmationToken.PaymentMethodPreview.Pix`, `PaymentMethod.Pix`, and `SetupAttempt.PaymentMethodDetails.Pix`
  * Add support for `Sunbit` on `Checkout.Session.PaymentMethodOptions`, `CheckoutSessionPaymentMethodOptionsOptions`, `PaymentIntent.PaymentMethodOptions`, and `PaymentIntentPaymentMethodOptionsOptions`
  * Add support for `BillingCycleAnchorConfig` on `CheckoutSessionSubscriptionDataOptions`
  * Add support for `WechatPay` on `Checkout.Session.PaymentMethodOptions`
  * Add support for `MastercardCompliance` on `Dispute.Evidence.EnhancedEvidence`, `Dispute.EvidenceDetails.EnhancedEligibility`, and `DisputeEvidenceEnhancedEvidenceOptions`
  * Add support for `StatusDetails` on `FinancialConnections.Account`
  * ⚠️ Remove support for `StoredCredentialUsage` on `PaymentAttemptRecord.PaymentMethodDetails.Card` and `PaymentRecord.PaymentMethodDetails.Card`
  * Add support for `SetupFutureUsage` on `PaymentIntent.PaymentMethodOptions.Satispay` and `PaymentIntentPaymentMethodOptionsSatispayOptions`
  * Add support for `Satispay` on `SetupAttempt.PaymentMethodDetails`
  * Add support for `CustomFields`, `Description`, and `Footer` on `Subscription.InvoiceSettings` and `SubscriptionInvoiceSettingsOptions`
  * Add support for `PaymentMethodOptions` and `PaymentMethod` on `TopupCreateOptions`
  * Add support for `Mode` on `V2.Commerce.ProductCatalogImport`
  * Add support for `SunbitPayments` on `V2.Core.Account.Configuration.Merchant.Capabilities` and `V2CoreAccountConfigurationMerchantCapabilitiesOptions`
  * Add support for `CryptoMoneyManager` and `MoneyManager` on `V2CoreAccountIdentityAttestationsTermsOfServiceOptions`
  * ⚠️ Remove support for `CryptoStorer` and `Storer` on `V2CoreAccountIdentityAttestationsTermsOfServiceOptions`

## <a id="52-0-0"></a>52.0.0 - 2026-06-05
This release **doesn't** change the pinned API version; it still uses `2026-05-27.dahlia`.

We're doing an out-of-band-major to update a field type that changed. If you're not using `tax_details`, this is a no-op release when compared with the last one. If you _are_ using `tax_details` its type has changed slightly and you'll have to update your code when upgrading.

* [#3394](https://github.com/stripe/stripe-dotnet/pull/3394) Add "source" field to user-agent header <!-- .hark/changes/2026-06-04_xavdid_add-source-field.change.md -->
* ⚠️ [#3396](https://github.com/stripe/stripe-dotnet/pull/3396) Make `tax_rate.tax_details` expandable <!-- .hark/changes/2026-06-05_xavdid_make-taxrate-taxdetails.change.md -->

## <a id="51-2-0"></a>51.2.0 - 2026-05-27
This release changes the pinned API version to `2026-05-27.dahlia`.

* [#3385](https://github.com/stripe/stripe-dotnet/pull/3385) Emit warning when `stripe-notify` header is present in response <!-- .hark/changes/2026-05-27_xavdid_emit-warning-stripe.change.md -->
* ⚠️ [#3386](https://github.com/stripe/stripe-dotnet/pull/3386) Update generated code <!-- .hark/changes/2026-05-27_stripe-openapi_update-generated-code.change.md -->
  * Add support for new resource `V2.Commerce.ProductCatalogImport`
  * Add support for `Create` and `Get` methods on resource `V2.Commerce.ProductCatalogImport`
  * Add support for `BizumPayments` and `ScalapayPayments` on `Account.Capabilities` and `AccountCapabilitiesOptions`
  * Add support for `AutomaticTransferRulesByCurrency` on `BalanceSettings.Payments.Payouts` and `BalanceSettingsPaymentsPayoutsOptions`
  * Add support for `StartOfDay` on `BalanceSettings.Payments.SettlementTiming` and `BalanceSettingsPaymentsSettlementTimingOptions`
  * Add support for `Description` on `ChargeTransferDataOptions`, `PaymentIntent.TransferData`, and `PaymentIntentTransferDataOptions`
  * Add support for `Bizum` on `Charge.PaymentMethodDetails`, `ConfirmationToken.PaymentMethodPreview`, `ConfirmationTokenPaymentMethodDataOptions`, `PaymentAttemptRecord.PaymentMethodDetails`, `PaymentIntent.PaymentMethodOptions`, `PaymentIntentPaymentMethodDataOptions`, `PaymentIntentPaymentMethodOptionsOptions`, `PaymentMethodConfigurationCreateOptions`, `PaymentMethodConfigurationUpdateOptions`, `PaymentMethodConfiguration`, `PaymentMethodCreateOptions`, `PaymentMethod`, `PaymentRecord.PaymentMethodDetails`, `SetupIntent.PaymentMethodOptions`, `SetupIntentPaymentMethodDataOptions`, and `SetupIntentPaymentMethodOptionsOptions`
  * Add support for `Scalapay` on `Charge.PaymentMethodDetails`, `Checkout.Session.PaymentMethodOptions`, `CheckoutSessionPaymentMethodOptionsOptions`, `ConfirmationToken.PaymentMethodPreview`, `ConfirmationTokenPaymentMethodDataOptions`, `PaymentAttemptRecord.PaymentMethodDetails`, `PaymentIntent.PaymentMethodOptions`, `PaymentIntentPaymentMethodDataOptions`, `PaymentIntentPaymentMethodOptionsOptions`, `PaymentMethodConfigurationCreateOptions`, `PaymentMethodConfigurationUpdateOptions`, `PaymentMethodConfiguration`, `PaymentMethodCreateOptions`, `PaymentMethod`, `PaymentRecord.PaymentMethodDetails`, `Refund.DestinationDetails`, and `SetupIntentPaymentMethodDataOptions`
  * Add support for `Mandate` on `Charge.PaymentMethodDetails.Twint`, `PaymentAttemptRecord.PaymentMethodDetails.Twint`, and `PaymentRecord.PaymentMethodDetails.Twint`
  * Change type of `CheckoutSessionPaymentMethodOptionsTwintOptions.SetupFutureUsage` and `PaymentIntentPaymentMethodOptionsTwintOptions.SetupFutureUsage` from `literal('none')` to `enum('none'|'off_session')`
  * ⚠️ Change type of `Checkout.Session.PaymentMethodOptions.Twint.SetupFutureUsage` and `PaymentIntent.PaymentMethodOptions.Twint.SetupFutureUsage` from `literal('none')` to `enum('none'|'off_session')`
  * Add support for `CreditedItems` on `InvoiceItem.ProrationDetails`
  * Add support for `Discountable` on `InvoiceScheduleDetailsPhaseAddInvoiceItemOptions`, `SubscriptionAddInvoiceItemOptions`, `SubscriptionSchedule.Phase.AddInvoiceItem`, and `SubscriptionSchedulePhaseAddInvoiceItemOptions`
  * Add support for `BillingSchedules` on `InvoiceSubscriptionDetailsOptions`, `SubscriptionCreateOptions`, `SubscriptionUpdateOptions`, and `Subscription`
  * Add support for `AmountPaidOffStripe` on `Invoice`
  * Add support for `Twint` on `Mandate.PaymentMethodDetails` and `SetupAttempt.PaymentMethodDetails`
  * Add support for `Metadata` on `PaymentIntent.TransferData`, `PaymentIntentTransferDataOptions`, and `Subscription.PendingUpdate`
  * Add support for `PaymentData` on `PaymentIntent.TransferData` and `PaymentIntentTransferDataOptions`
  * Add support for `BlikAuthorize` on `PaymentIntent.NextAction` and `SetupIntent.NextAction`
  * Add support for `PaymentMethodOptions` on `PaymentLinkCreateOptions`, `PaymentLinkUpdateOptions`, and `PaymentLink`
  * Add support for `Active` on `PaymentMethodConfigurationListOptions`
  * Add support for `BilledUntil` on `SubscriptionItem`
  * Add support for `Discount` and `Discounts` on `Subscription.PendingUpdate`
  * Add support for `VerifoneM425`, `VerifoneP630`, `VerifoneUx700`, and `VerifoneV660p` on `Terminal.ConfigurationCreateOptions`, `Terminal.ConfigurationUpdateOptions`, and `Terminal.Configuration`
  * Add support for `ApiError` and `PrintContent` on `Terminal.Reader.Action`
  * Add support for `Customer` on `TestHelpers.TestClockCreateOptions`
  * Add support for `Signer` on `V2.Core.Account.Identity.BusinessDetails.Documents.ProofOfRegistration`, `V2.Core.Account.Identity.BusinessDetails.Documents.ProofOfUltimateBeneficialOwnership`, `V2CoreAccountIdentityBusinessDetailsDocumentsProofOfRegistrationOptions`, `V2CoreAccountIdentityBusinessDetailsDocumentsProofOfUltimateBeneficialOwnershipOptions`, `V2CoreAccountTokenIdentityBusinessDetailsDocumentsProofOfRegistrationOptions`, and `V2CoreAccountTokenIdentityBusinessDetailsDocumentsProofOfUltimateBeneficialOwnershipOptions`
  * Add support for `AzureEventGrid` on `V2.Core.EventDestinationCreateOptions` and `V2.Core.EventDestination`
  * Add support for event notifications `V2CommerceProductCatalogImportsFailedEvent`, `V2CommerceProductCatalogImportsProcessingEvent`, `V2CommerceProductCatalogImportsSucceededEvent`, and `V2CommerceProductCatalogImportsSucceededWithErrorsEvent` with related object `V2.Commerce.ProductCatalogImport`

## <a id="51-1-0"></a>51.1.0 - 2026-04-23
This release changes the pinned API version to `2026-04-22.dahlia`.

* ⚠️ [#3365](https://github.com/stripe/stripe-dotnet/pull/3365) Update generated code <!-- .hark/changes/2026-04-23_stripe-openapi_update-generated-code.change.md -->
  * Add support for `BalanceReport` and `PayoutReconciliationReport` on `AccountSession.Components` and `AccountSessionComponentsOptions`
  * Add support for `AppDistribution` and `SunbitPayments` on `Account.Capabilities` and `AccountCapabilitiesOptions`
  * Add support for `Sunbit` on `Charge.PaymentMethodDetails`, `ConfirmationToken.PaymentMethodPreview`, `ConfirmationTokenPaymentMethodDataOptions`, `PaymentAttemptRecord.PaymentMethodDetails`, `PaymentIntentPaymentMethodDataOptions`, `PaymentMethodConfigurationCreateOptions`, `PaymentMethodConfigurationUpdateOptions`, `PaymentMethodConfiguration`, `PaymentMethodCreateOptions`, `PaymentMethod`, `PaymentRecord.PaymentMethodDetails`, and `SetupIntentPaymentMethodDataOptions`
  * Add support for `Location` and `Reader` on `Charge.PaymentMethodDetails.Klarna`, `PaymentAttemptRecord.PaymentMethodDetails.Klarna`, and `PaymentRecord.PaymentMethodDetails.Klarna`
  * Add support for `Mandate` on `Charge.PaymentMethodDetails.Pix`, `PaymentAttemptRecord.PaymentMethodDetails.Pix`, and `PaymentRecord.PaymentMethodDetails.Pix`
  * Add support for `ManagedPayments` on `Checkout.SessionCreateOptions`, `Checkout.Session`, `PaymentIntent`, `PaymentLinkCreateOptions`, `PaymentLink`, `SetupIntent`, and `Subscription`
  * Add support for `MandateOptions` on `Checkout.Session.PaymentMethodOptions.Pix`, `CheckoutSessionPaymentMethodOptionsPixOptions`, `PaymentIntent.PaymentMethodOptions.Pix`, and `PaymentIntentPaymentMethodOptionsPixOptions`
  * Change type of `CheckoutSessionPaymentMethodOptionsPixOptions.SetupFutureUsage` and `PaymentIntentPaymentMethodOptionsPixOptions.SetupFutureUsage` from `literal('none')` to `enum('none'|'off_session')`
  * ⚠️ Change type of `Checkout.Session.PaymentMethodOptions.Pix.SetupFutureUsage` and `PaymentIntent.PaymentMethodOptions.Pix.SetupFutureUsage` from `literal('none')` to `enum('none'|'off_session')`
  * Add support for `Pix` on `Invoice.PaymentSettings.PaymentMethodOptions`, `InvoicePaymentSettingsPaymentMethodOptionsOptions`, `Mandate.PaymentMethodDetails`, `SetupAttempt.PaymentMethodDetails`, `SetupIntent.PaymentMethodOptions`, `SetupIntentPaymentMethodOptionsOptions`, `Subscription.PaymentSettings.PaymentMethodOptions`, and `SubscriptionPaymentSettingsPaymentMethodOptionsOptions`
  * Add support for `Upi` on `Invoice.PaymentSettings.PaymentMethodOptions`, `InvoicePaymentSettingsPaymentMethodOptionsOptions`, `Subscription.PaymentSettings.PaymentMethodOptions`, and `SubscriptionPaymentSettingsPaymentMethodOptionsOptions`
  * Add support for `CardPresence` on `Issuing.Authorization`
  * Add support for `AllowedCardPresences` and `BlockedCardPresences` on `Issuing.Card.SpendingControls`, `Issuing.Cardholder.SpendingControls`, `IssuingCardSpendingControlsOptions`, and `IssuingCardholderSpendingControlsOptions`
  * Add support for `Amount` and `Currency` on `Mandate.MultiUse`
  * Add support for `AmountToConfirm` on `PaymentIntentConfirmOptions`
  * Add support for `KlarnaDisplayQrCode` on `PaymentIntent.NextAction`
  * Add support for `Moto` on `SetupAttempt.PaymentMethodDetails.Card`
  * Add support for `PixDisplayQrCode` on `SetupIntent.NextAction`

## <a id="51-0-1"></a>51.0.1 - 2026-04-17
* [#3366](https://github.com/stripe/stripe-dotnet/pull/3366) Fix emptyable property serialization for third-party serializers <!-- .hark/changes/2026-04-15_jar_fix-emptyable-property.change.md -->
  * Fixes a bug where serializing Options objects through a third-party serializer (e.g. AWS Lambda) could cause the SDK to unintentionally clear fields on the API. Emptyable properties now have null-skipping annotations so third-party serializers omit unset properties during round-trips.

## <a id="51-0-0"></a>51.0.0 - 2026-03-25
This release changes the pinned API version to `2026-03-25.dahlia`.

This release contains breaking changes (prefixed with ⚠️ below). There's also a [detailed migration guide](https://github.com/stripe/stripe-dotnet/wiki/Migration-guide-for-v51) to simplify your upgrade process.

Please review details for the breaking changes and alternatives in the [Stripe API changelog](https://docs.stripe.com/changelog/dahlia) before upgrading.

* [#3321](https://github.com/stripe/stripe-dotnet/pull/3321) Add runtime support for V2 int64 string-encoded fields <!-- .hark/changes/2026-03-18_mbroshi_add-runtime-support.change.md -->
* [#3330](https://github.com/stripe/stripe-dotnet/pull/3330) Bump System.Text.Json from 6.0.0 to 6.0.10 <!-- .hark/changes/2026-03-19_jar_bump-system-text.change.md -->
* ⚠️ [#3327](https://github.com/stripe/stripe-dotnet/pull/3327) Migrate core deserialization and default JSON library to System.Text.Json <!-- .hark/changes/2026-03-19_jar_migrate-core-deserializat.change.md -->
  - System.Text.Json replaces Newtonsoft Json.NET as the default JSON library used in serialization and deserialization of Stripe.net objects.  This is most likely non-breaking for most users.
  - Serializing Stripe objects using either System.Text.Json or Newtonsoft Json.NET now represents decimal-format strings as JSON string values to match the Stripe API format.
* ⚠️ [#3328](https://github.com/stripe/stripe-dotnet/pull/3328) Drop support for .NET 5 & 7 <!-- .hark/changes/2026-03-19_xavdid_drop-support-net.change.md -->
* ⚠️ [#3329](https://github.com/stripe/stripe-dotnet/pull/3329) Regenerate with decimal_string enabled for v2 APIs <!-- .hark/changes/2026-03-20_jar_regenerate-decimalstrin-enabled.change.md -->
  - V2 API decimal fields changed type from `string` to `decimal?`. Code that reads or writes these fields as `string` will need to use `decimal?` instead. Affected fields:
    - **AccountPersonRelationship**: `PercentOwnership`
    - **AccountIdentityIndividualRelationship**: `PercentOwnership`
    - Options: `AccountCreateIdentityIndividualRelationshipOptions`, `AccountUpdateIdentityIndividualRelationshipOptions`, `AccountTokenCreateIdentityIndividualRelationshipOptions`, `PersonCreateRelationshipOptions`, `PersonUpdateRelationshipOptions`, `PersonTokenCreateRelationshipOptions`
* ⚠️ [#3342](https://github.com/stripe/stripe-dotnet/pull/3342) Replace Emptyable<T> with SetTracker pattern for explicit null support <!-- .hark/changes/2026-03-24_jar_replace-emptyable-t.change.md -->
  - ⚠️  Full support for unsetting metadata entries and certain Options properties.  Set the metadata entry or nullable property to `null` and the SDK will send an empty string for V1 APIs and a null value for V2 APIs.
    - ⚠️  This changes the meaning of setting a property to `null` if that property is defined as nullable in our API Ref.  If you currently pre-initialize your Options values to null this could have unintended consequences.
  - ⚠️  Removed `IEmptyable`, `IEmptyable<T>`, `Emptyable<T>`, `EmptyableConverter<T>`, and `STJEmptyableConverter<T>` - replaced by SetTracker pattern on Options properties.
* [#3300](https://github.com/stripe/stripe-dotnet/pull/3300) Add StringEnum JSON converters for batch jobs <!-- .hark/changes/2026-03-24_mbroshi_add-stringenum-json.change.md -->
* ⚠️ [#3338](https://github.com/stripe/stripe-dotnet/pull/3338) Throw an error when using the wrong webhook parsing method <!-- .hark/changes/2026-03-24_xavdid_throw-error-using.change.md -->

### ⚠️ Breaking changes due to changes in the Stripe API
* ⚠️ Generated changes from [#3333](https://github.com/stripe/stripe-dotnet/pull/3333), [#3341](https://github.com/stripe/stripe-dotnet/pull/3341), [#3350](https://github.com/stripe/stripe-dotnet/pull/3350), [#3343](https://github.com/stripe/stripe-dotnet/pull/3343) <!-- .hark/changes/2026-03-25_unknown_generated-changes-3333.change.md -->
  * Add support for `UpiPayments` on `Account.Capabilities` and `AccountCapabilitiesOptions`
  * Add support for `Upi` on `Charge.PaymentMethodDetails`, `Checkout.Session.PaymentMethodOptions`, `CheckoutSessionPaymentMethodOptionsOptions`, `ConfirmationToken.PaymentMethodPreview`, `ConfirmationTokenPaymentMethodDataOptions`, `Mandate.PaymentMethodDetails`, `PaymentAttemptRecord.PaymentMethodDetails`, `PaymentIntent.PaymentMethodOptions`, `PaymentIntentPaymentMethodDataOptions`, `PaymentIntentPaymentMethodOptionsOptions`, `PaymentMethodConfigurationCreateOptions`, `PaymentMethodConfigurationUpdateOptions`, `PaymentMethodConfiguration`, `PaymentMethodCreateOptions`, `PaymentMethod`, `PaymentRecord.PaymentMethodDetails`, `SetupAttempt.PaymentMethodDetails`, `SetupIntent.PaymentMethodOptions`, `SetupIntentPaymentMethodDataOptions`, and `SetupIntentPaymentMethodOptionsOptions`
  * Add support for `IntegrationIdentifier` on `Checkout.SessionCreateOptions` and `Checkout.Session`
  * Add support for `Crypto` on `CheckoutSessionPaymentMethodOptionsOptions`
  * Add support for `PendingInvoiceItemInterval` on `CheckoutSessionSubscriptionDataOptions`
  * Add support for `Metadata` on `CreditNoteLineItem` and `CreditNoteLineOptions`
  * Add support for `QuantityDecimal` on `InvoiceInvoiceItemOptions`, `InvoiceItemCreateOptions`, `InvoiceItemUpdateOptions`, `InvoiceItem`, `InvoiceLineItemUpdateOptions`, `InvoiceLineItem`, and `InvoiceLineOptions`
  * ⚠️ Add support for `Level` on `IssuingAuthorizationRiskAssessmentCardTestingRiskOptions` and `IssuingAuthorizationRiskAssessmentMerchantDisputeRiskOptions`
  * ⚠️ Remove support for `RiskLevel` on `IssuingAuthorizationRiskAssessmentCardTestingRiskOptions` and `IssuingAuthorizationRiskAssessmentMerchantDisputeRiskOptions`
  * Add support for `LifecycleControls` on `Issuing.CardCreateOptions` and `Issuing.Card`
  * ⚠️ Change type of `PaymentAttemptRecord.PaymentMethodDetails.Card.ExpMonth` and `PaymentRecord.PaymentMethodDetails.Card.ExpMonth` from `longInteger` to `nullable(longInteger)`
  * ⚠️ Change type of `PaymentAttemptRecord.PaymentMethodDetails.Card.ExpYear` and `PaymentRecord.PaymentMethodDetails.Card.ExpYear` from `longInteger` to `nullable(longInteger)`
  * ⚠️ Change type of `PaymentAttemptRecord.PaymentMethodDetails.Card.Moto` and `PaymentRecord.PaymentMethodDetails.Card.Moto` from `boolean` to `nullable(boolean)`
  * Add support for `Cryptogram`, `ElectronicCommerceIndicator`, `ExemptionIndicatorApplied`, and `ExemptionIndicator` on `PaymentAttemptRecord.PaymentMethodDetails.Card.ThreeDSecure` and `PaymentRecord.PaymentMethodDetails.Card.ThreeDSecure`
  * Add support for `UpiHandleRedirectOrDisplayQrCode` on `PaymentIntent.NextAction` and `SetupIntent.NextAction`
  * Add support for `RecommendedAction` and `Signals` on `Radar.PaymentEvaluation`
  * ⚠️ Remove support for `Insights` on `Radar.PaymentEvaluation`

## <a id="50-4-1"></a>50.4.1 - 2026-03-06
* [#3310](https://github.com/stripe/stripe-dotnet/pull/3310) Add agent information to UserAgent <!-- .hark/changes/2026-03-03_xavdid_add-agent-information.change.md -->
* [#3313](https://github.com/stripe/stripe-dotnet/pull/3313) Add Stripe-Request-Trigger header <!-- .hark/changes/2026-03-05_xavdid_add-stripe-request.change.md -->

## <a id="50-4-0"></a>50.4.0 - 2026-02-25
This release changes the pinned API version to `2026-02-25.clover`.

* [#3304](https://github.com/stripe/stripe-dotnet/pull/3304) Update generated code <!-- .hark/changes/2026-02-23_stripe-openapi_update-generated-code.change.md -->
  * Add support for new resources `Reserve.Hold`, `Reserve.Plan`, and `Reserve.Release`
  * Add support for `Location` and `Reader` on `Charge.PaymentMethodDetails.CardPresent`, `Charge.PaymentMethodDetails.InteracPresent`, `ConfirmationToken.PaymentMethodPreview.Card.GeneratedFrom.PaymentMethodDetails.CardPresent`, `PaymentAttemptRecord.PaymentMethodDetails.CardPresent`, `PaymentAttemptRecord.PaymentMethodDetails.InteracPresent`, `PaymentMethod.Card.GeneratedFrom.PaymentMethodDetails.CardPresent`, `PaymentRecord.PaymentMethodDetails.CardPresent`, and `PaymentRecord.PaymentMethodDetails.InteracPresent`
  * Add support for `DisplayName` and `ServiceUserNumber` on `Mandate.PaymentMethodDetails.BacsDebit`
  * Add support for `TransactionPurpose` on `PaymentIntent.PaymentMethodOptions.UsBankAccount` and `PaymentIntentPaymentMethodOptionsUsBankAccountOptions`
  * Add support for `OptionalItems` on `PaymentLinkUpdateOptions`
  * Remove support for unused `CardIssuerDecline` on `Radar.PaymentEvaluation.Insights`
  * Add support for `PaymentBehavior` on `SubscriptionItemDeleteOptions`
  * Add support for `Lk` on `Tax.Registration.CountryOptions` and `TaxRegistrationCountryOptionsOptions`
  * Add support for `Cellular` and `StripeS710` on `Terminal.ConfigurationCreateOptions`, `Terminal.ConfigurationUpdateOptions`, and `Terminal.Configuration`
  * Add support for snapshot events `ReserveHoldCreated` and `ReserveHoldUpdated` with resource `Reserve.Hold`
  * Add support for snapshot events `ReservePlanCreated`, `ReservePlanDisabled`, `ReservePlanExpired`, and `ReservePlanUpdated` with resource `Reserve.Plan`
  * Add support for snapshot event `ReserveReleaseCreated` with resource `Reserve.Release`

## <a id="50-3-0"></a>50.3.0 - 2026-01-28
This release changes the pinned API version to `2026-01-28.clover`.

* [#3296](https://github.com/stripe/stripe-dotnet/pull/3296) Update generated code <!-- .hark/changes/2026-01-28_stripe-openapi_update-generated-code.change.md -->
  * Add support for new resource `Radar.PaymentEvaluation`
  * Add support for `Create` method on resource `Radar.PaymentEvaluation`
  * Add support for `AdjustableQuantity` on `LineItem`
  * Add support for `EnforceArithmeticValidation` on `PaymentIntentAmountDetailsOptions`
  * Add support for `Error` on `PaymentIntent.AmountDetails`
  * Remove support for `Bgn` on `Terminal.Configuration.Tipping` and `TerminalConfigurationTippingOptions`
  * Add support for `Topup` on `Treasury.ReceivedDebit.LinkedFlows`
  * Add support for `ContactPhone` on `V2.Core.AccountCreateOptions`, `V2.Core.AccountTokenCreateOptions`, `V2.Core.AccountUpdateOptions`, and `V2.Core.Account`
  * Add support for `RegistrationDate` on `V2.Core.Account.Identity.BusinessDetails`, `V2CoreAccountIdentityBusinessDetailsOptions`, and `V2CoreAccountTokenIdentityBusinessDetailsOptions`

## <a id="50-2-0"></a>50.2.0 - 2026-01-16
* [#3292](https://github.com/stripe/stripe-dotnet/pull/3292) Update generated code <!-- .hark/changes/2026-01-15_stripe-openapi_update-generated-code.change.md -->
  * Add support for event notifications `V2CoreAccountClosedEvent`, `V2CoreAccountCreatedEvent`, `V2CoreAccountIncludingConfigurationCustomerCapabilityStatusUpdatedEvent`, `V2CoreAccountIncludingConfigurationCustomerUpdatedEvent`, `V2CoreAccountIncludingConfigurationMerchantCapabilityStatusUpdatedEvent`, `V2CoreAccountIncludingConfigurationMerchantUpdatedEvent`, `V2CoreAccountIncludingConfigurationRecipientCapabilityStatusUpdatedEvent`, `V2CoreAccountIncludingConfigurationRecipientUpdatedEvent`, `V2CoreAccountIncludingDefaultsUpdatedEvent`, `V2CoreAccountIncludingFutureRequirementsUpdatedEvent`, `V2CoreAccountIncludingIdentityUpdatedEvent`, `V2CoreAccountIncludingRequirementsUpdatedEvent`, and `V2CoreAccountUpdatedEvent` with related object `V2.Core.Account`
  * Add support for event notification `V2CoreAccountLinkReturnedEvent`
  * Add support for event notifications `V2CoreAccountPersonCreatedEvent`, `V2CoreAccountPersonDeletedEvent`, and `V2CoreAccountPersonUpdatedEvent` with related object `V2.Core.AccountPerson`

## <a id="50-1-0"></a>50.1.0 - 2025-12-16
This release changes the pinned API version to `2025-12-15.clover`.

* [#3270](https://github.com/stripe/stripe-dotnet/pull/3270) Make `EventUtility.ComputeSignature` public <!-- .hark/changes/2025-12-01_prathmesh_make-eventutility-computesigna.change.md -->
* [#3271](https://github.com/stripe/stripe-dotnet/pull/3271) Update generated code <!-- .hark/changes/2025-12-16_ramya_update-generated-code.change.md -->
  * Add support for new resources `V2.Core.AccountLink`, `V2.Core.AccountPersonToken`, `V2.Core.AccountPerson`, `V2.Core.AccountToken`, and `V2.Core.Account`
  * Add support for `Create` and `Get` methods on resources `V2.Core.AccountPersonToken` and `V2.Core.AccountToken`
  * Add support for `Create` method on resource `V2.Core.AccountLink`
  * Add support for `Close`, `Create`, `Get`, `List`, and `Update` methods on resource `V2.Core.Account`
  * Add support for `Create`, `Delete`, `Get`, `List`, and `Update` methods on resource `V2.Core.AccountPerson`
  * Add support for `CustomerAccount` on `Billing.CreditBalanceSummaryGetOptions`, `Billing.CreditBalanceSummary`, `Billing.CreditBalanceTransactionListOptions`, `Billing.CreditGrantCreateOptions`, `Billing.CreditGrantListOptions`, `Billing.CreditGrant`, `BillingPortal.SessionCreateOptions`, `BillingPortal.Session`, `CashBalance`, `Checkout.SessionCreateOptions`, `Checkout.SessionListOptions`, `Checkout.Session`, `ConfirmationToken.PaymentMethodPreview`, `CreditNoteListOptions`, `CreditNote`, `CustomerBalanceTransaction`, `CustomerCashBalanceTransaction`, `CustomerSessionCreateOptions`, `CustomerSession`, `Customer`, `Discount`, `FinancialConnections.Account.AccountHolder`, `FinancialConnections.Session.AccountHolder`, `FinancialConnectionsAccountAccountHolderOptions`, `FinancialConnectionsSessionAccountHolderOptions`, `InvoiceCreateOptions`, `InvoiceCreatePreviewOptions`, `InvoiceItemCreateOptions`, `InvoiceItemListOptions`, `InvoiceItem`, `InvoiceListOptions`, `Invoice`, `PaymentIntentCreateOptions`, `PaymentIntentListOptions`, `PaymentIntentUpdateOptions`, `PaymentIntent`, `PaymentMethodAttachOptions`, `PaymentMethodListOptions`, `PaymentMethod`, `PromotionCodeCreateOptions`, `PromotionCodeListOptions`, `PromotionCode`, `QuoteCreateOptions`, `QuoteListOptions`, `QuoteUpdateOptions`, `Quote`, `SetupAttempt`, `SetupIntentCreateOptions`, `SetupIntentListOptions`, `SetupIntentUpdateOptions`, `SetupIntent`, `SubscriptionCreateOptions`, `SubscriptionListOptions`, `SubscriptionScheduleCreateOptions`, `SubscriptionScheduleListOptions`, `SubscriptionSchedule`, `Subscription`, `TaxId.Owner`, `TaxIdOwnerOptions`, and `TaxId`
  * Add support for `Metadata` on `CheckoutSessionLineItemOptions` and `LineItem`
  * Add support for `PaytoPayments` on `Account.Capabilities` and `AccountCapabilitiesOptions`
  * Add support for `Signer` on `AccountDocumentsProofOfRegistrationOptions` and `AccountDocumentsProofOfUltimateBeneficialOwnershipOptions`
  * Add support for `BillingCycleAnchor` on `BillingPortal.Configuration.Features.SubscriptionUpdate` and `BillingPortalConfigurationFeaturesSubscriptionUpdateOptions`
  * Add support for `Payto` on `Charge.PaymentMethodDetails`, `Checkout.Session.PaymentMethodOptions`, `CheckoutSessionPaymentMethodOptionsOptions`, `ConfirmationToken.PaymentMethodPreview`, `ConfirmationTokenPaymentMethodDataOptions`, `Invoice.PaymentSettings.PaymentMethodOptions`, `InvoicePaymentSettingsPaymentMethodOptionsOptions`, `Mandate.PaymentMethodDetails`, `PaymentAttemptRecord.PaymentMethodDetails`, `PaymentIntent.PaymentMethodOptions`, `PaymentIntentPaymentMethodDataOptions`, `PaymentIntentPaymentMethodOptionsOptions`, `PaymentMethodConfigurationCreateOptions`, `PaymentMethodConfigurationUpdateOptions`, `PaymentMethodConfiguration`, `PaymentMethodCreateOptions`, `PaymentMethodUpdateOptions`, `PaymentMethod`, `PaymentRecord.PaymentMethodDetails`, `SetupAttempt.PaymentMethodDetails`, `SetupIntent.PaymentMethodOptions`, `SetupIntentPaymentMethodDataOptions`, `SetupIntentPaymentMethodOptionsOptions`, `Subscription.PaymentSettings.PaymentMethodOptions`, and `SubscriptionPaymentSettingsPaymentMethodOptionsOptions`
  * Add support for `ExpectedDebitDate` on `Charge.PaymentMethodDetails.AcssDebit`, `Charge.PaymentMethodDetails.AuBecsDebit`, `Charge.PaymentMethodDetails.BacsDebit`, `Charge.PaymentMethodDetails.NzBankAccount`, `Charge.PaymentMethodDetails.SepaDebit`, `Charge.PaymentMethodDetails.UsBankAccount`, `PaymentAttemptRecord.PaymentMethodDetails.AcssDebit`, `PaymentAttemptRecord.PaymentMethodDetails.AuBecsDebit`, `PaymentAttemptRecord.PaymentMethodDetails.BacsDebit`, `PaymentAttemptRecord.PaymentMethodDetails.NzBankAccount`, `PaymentAttemptRecord.PaymentMethodDetails.SepaDebit`, `PaymentAttemptRecord.PaymentMethodDetails.UsBankAccount`, `PaymentRecord.PaymentMethodDetails.AcssDebit`, `PaymentRecord.PaymentMethodDetails.AuBecsDebit`, `PaymentRecord.PaymentMethodDetails.BacsDebit`, `PaymentRecord.PaymentMethodDetails.NzBankAccount`, `PaymentRecord.PaymentMethodDetails.SepaDebit`, and `PaymentRecord.PaymentMethodDetails.UsBankAccount`
  * Add support for `LineItems` on `Checkout.SessionUpdateOptions`
  * Add support for `Invoice` on `CustomerCustomerBalanceTransactionListOptions`
  * Add support for `RelatedCustomerAccount` on `Identity.VerificationSessionCreateOptions`, `Identity.VerificationSessionListOptions`, and `Identity.VerificationSession`
  * Add support for `Subtotal` on `InvoiceLineItem`
  * Add support for `AuthorizationCode`, `Description`, `Iin`, `Installments`, `Issuer`, `NetworkAdviceCode`, `NetworkDeclineCode`, and `StoredCredentialUsage` on `PaymentAttemptRecord.PaymentMethodDetails.Card` and `PaymentRecord.PaymentMethodDetails.Card`
  * Add support for `AllowRedisplay` on `PaymentMethodListOptions`
  * Add support for `ReportedBy` on `PaymentRecord`
  * Add support for `Changes` on `V2.Core.Event`

## <a id="50-0-0"></a>50.0.0 - 2025-11-18
This release changes the pinned API version to `2025-11-17.clover`.

* [#3249](https://github.com/stripe/stripe-dotnet/pull/3249) Update v2 array parameter serialization to use indexed format <!-- .hark/changes/2025-11-17_mbroshi_update-v2-array.change.md -->
  - `Retrieve` and `List` calls for `/v2` endpoints now use indexed format (e.g., `?include[0]=foo&include[1]=bar`) instead of repeated parameter format (e.g., `?include=foo&include=bar`) when communicating with the Stripe API. This may break any unit tests that expect the latter behavior when setting up a mock server. Instead, they should now expect the former.
* [#3254](https://github.com/stripe/stripe-dotnet/pull/3254) Check if a datetime is in millis <!-- .hark/changes/2025-11-18_prathmesh_check-datetime-millis.change.md -->
  * Bug fix for [#3253](https://github.com/stripe/stripe-dotnet/issues/3253). UnixDateTimeConverter now handles timestamps in milliseconds.
* [#3246](https://github.com/stripe/stripe-dotnet/pull/3246) Update generated code <!-- .hark/changes/2025-11-15_stripe-openapi_update-generated-code.change.md -->
  * Add support for new resources `Tax.Association` and `Terminal.OnboardingLink`
  * Add support for `Find` method on resource `Tax.Association`
  * Add support for `Create` method on resource `Terminal.OnboardingLink`
  * Add support for `PaymentMethodConfiguration` on `BillingPortal.Configuration.Features.PaymentMethodUpdate`
  * Add support for `TransactionId` on `Charge.PaymentMethodDetails.Ideal`, `PaymentAttemptRecord.PaymentMethodDetails.Ideal`, and `PaymentRecord.PaymentMethodDetails.Ideal`
  * Add support for `Created` on `CustomerCustomerBalanceTransactionListOptions` and `InvoicePaymentListOptions`
  * Add support for `AccountNumbers` on `FinancialConnections.Account`
  * Add support for `FraudRisk` on `IssuingAuthorizationRiskAssessmentOptions`
  * Add support for `LatestFraudWarning` on `Issuing.Card`
  * Add support for `Hooks` on `PaymentIntentCaptureOptions`, `PaymentIntentConfirmOptions`, `PaymentIntentCreateOptions`, `PaymentIntentIncrementAuthorizationOptions`, `PaymentIntentUpdateOptions`, and `PaymentIntent`
  * Add support for `MbWay` and `Twint` on `Refund.DestinationDetails`
  * Add support for snapshot events `FinancialConnectionsAccountAccountNumbersUpdated` and `FinancialConnectionsAccountUpcomingAccountNumberExpiry` with resource `FinancialConnections.Account`
* ⚠️ [#3256](https://github.com/stripe/stripe-dotnet/pull/3256) Update generated code <!-- .hark/changes/2025-11-17_stripe-openapi_update-generated-code.change.md -->
  * ⚠️ Remove support for `Gt`, `Gte`, `Lt`, and `Lte` on `V2.Core.EventListOptions` in favor of `Created`.

## <a id="49-2-0"></a>49.2.0 - 2025-11-05
* [#3244](https://github.com/stripe/stripe-dotnet/pull/3244) Update generated code <!-- .hark/changes/2025-11-05_stripe-openapi_update-generated-code.change.md -->
  * Add support for `CaptureMethod` on `PaymentIntent.PaymentMethodOptions.CardPresent` and `PaymentIntentPaymentMethodOptionsCardPresentOptions`

## <a id="49-1-0"></a>49.1.0 - 2025-10-29
This release changes the pinned API version to `2025-10-29.clover`.

* [#3223](https://github.com/stripe/stripe-dotnet/pull/3223) Fixes STJDefaultConverter to safely ignore unknown properties <!-- .hark/changes/2025-10-15_jar_fixes-stjdefaultco-safely.change.md -->
  * Fixes a bug when using System.Text.Json to deserialize JSON that has properties not present in the target object.
* [#3230](https://github.com/stripe/stripe-dotnet/pull/3230) Update generated code <!-- .hark/changes/2025-10-27_stripe-openapi_update-generated-code.change.md -->
  * Add support for new resources `PaymentAttemptRecord`, `PaymentIntentAmountDetailsLineItem`, and `PaymentRecord`
  * Add support for `Get` and `List` methods on resource `PaymentAttemptRecord`
  * Add support for `Get`, `ReportPaymentAttemptCanceled`, `ReportPaymentAttemptFailed`, `ReportPaymentAttemptGuaranteed`, `ReportPaymentAttemptInformational`, `ReportPaymentAttempt`, `ReportPayment`, and `ReportRefund` methods on resource `PaymentRecord`
  * Add support for `List` method on resource `PaymentIntentAmountDetailsLineItem`
  * Add support for `RepresentativeDeclaration` on `Account.Company`, `AccountCompanyOptions`, and `TokenAccountCompanyOptions`
  * Add support for `PaymentMethodConfiguration` on `BillingPortalConfigurationFeaturesPaymentMethodUpdateOptions`
  * Add support for `Twint` on `Checkout.Session.PaymentMethodOptions` and `CheckoutSessionPaymentMethodOptionsOptions`
  * Add support for `PaymentRecordRefund` and `Type` on `CreditNote.Refund` and `CreditNoteRefundOptions`
  * Add support for `CustomerSheet` and `MobilePaymentElement` on `CustomerSession.Components` and `CustomerSessionComponentsOptions`
  * Add support for `Provider` on `Customer.Tax`
  * Add support for `PaymentRecord` on `InvoiceAttachPaymentOptions`, `InvoicePayment.Payment`, and `InvoicePaymentPaymentOptions`
  * Change type of `InvoicePaymentPaymentOptions.Type` from `literal('payment_intent')` to `enum('payment_intent'|'payment_record')`
  * Add support for `AmountDetails` on `PaymentIntentCaptureOptions`, `PaymentIntentConfirmOptions`, `PaymentIntentCreateOptions`, `PaymentIntentIncrementAuthorizationOptions`, and `PaymentIntentUpdateOptions`
  * Add support for `PaymentDetails` on `PaymentIntentCaptureOptions`, `PaymentIntentConfirmOptions`, `PaymentIntentCreateOptions`, `PaymentIntentIncrementAuthorizationOptions`, `PaymentIntentUpdateOptions`, and `PaymentIntent`
  * Add support for `DiscountAmount`, `LineItems`, `Shipping`, and `Tax` on `PaymentIntent.AmountDetails`
  * Add support for `NameCollection` on `PaymentLinkCreateOptions`, `PaymentLinkUpdateOptions`, and `PaymentLink`
  * Add support for `Crypto` on `PaymentMethodConfigurationCreateOptions`, `PaymentMethodConfigurationUpdateOptions`, `PaymentMethodConfiguration`, and `Refund.DestinationDetails`
  * Add support for `MbWay` on `PaymentMethodConfigurationCreateOptions`, `PaymentMethodConfigurationUpdateOptions`, and `PaymentMethodConfiguration`
  * Add support for `Custom` on `PaymentMethodCreateOptions` and `PaymentMethod`
  * Add support for `ExcludedPaymentMethodTypes` on `SetupIntentCreateOptions`, `SetupIntentUpdateOptions`, and `SetupIntent`
  * Add support for `Tw` on `Tax.Registration.CountryOptions` and `TaxRegistrationCountryOptionsOptions`
  * Add support for `Gip` on `Terminal.Configuration.Tipping` and `TerminalConfigurationTippingOptions`
  * Add support for `LastSeenAt` on `Terminal.Reader`
  * Add support for `Gt`, `Gte`, `Lt`, `Lte`, and `Types` on `V2.Core.EventListOptions`
  * Add support for snapshot event `BalanceSettingsUpdated` with resource `BalanceSettings`
  * Add support for snapshot event `InvoicePaymentAttemptRequired` with resource `Invoice`
* [#3236](https://github.com/stripe/stripe-dotnet/pull/3236) Update generated code <!-- .hark/changes/2025-10-28_stripe-openapi_update-generated-code.change.md -->
  * Improve docs for PaymentIntent related endpoints

## <a id="49-0-0"></a>49.0.0 - 2025-09-30
This release changes the pinned API version to `2025-09-30.clover`.

This release contains breaking changes (prefixed with ⚠️ below)

* ⚠️ [#3167](https://github.com/stripe/stripe-dotnet/pull/3167) Build SDK w/ V2 OpenAPI spec <!-- .hark/changes/2025-09-09_xavdid_build-sdk-w.change.md -->
  - ⚠️ The delete methods for v2 APIs (the ones in the `StripeClient.v2` namespace) now return a `V2DeletedObject` which has the id of the object that has been deleted and a string representing the type of the object that has been deleted.
* [#3170](https://github.com/stripe/stripe-dotnet/pull/3170) Adds public BaseUrl to RawRequestOptions <!-- .hark/changes/2025-09-11_jar_adds-public-baseurl.change.md -->
  * Adds `BaseUrl` to `RawRequestOptions` for raw request calls to endpoints at hosts other than `api.stripe.com`
* ⚠️ [#3171](https://github.com/stripe/stripe-dotnet/pull/3171) Adds ability to specify file name and type when calling FileService.Create <!-- .hark/changes/2025-09-19_jar_adds-ability-specify.change.md -->
  * ⚠️ Changes `FileCreateOptions`.`File` from a `Stream` to a `MultipartFileContent` type.  This type lets you optionally specify a `Name` and `Type` to use when creating the file.
* [#3174](https://github.com/stripe/stripe-dotnet/pull/3174) `just format` formats entire solution <!-- .hark/changes/2025-09-19_jar_just-format-formats.change.md -->
* ⚠️ [#3168](https://github.com/stripe/stripe-dotnet/pull/3168) Add strongly typed EventNotifications <!-- .hark/changes/2025-09-25_xavdid_add-strongly-typed.change.md -->

  We've overhauled how V2 Events are handled in the SDK! This approach should provide a lot more information at authoring and compile time, leading to more robust integrations. As part of this process, there are a number of changes to be aware of.
  - Added matching `EventNotification` classes to every v2 `Event`. For example, there's now a `V1BillingMeterErrorReportTriggeredEventNotification` to match the existing `V1BillingMeterErrorReportTriggeredEvent`. Each notification class defines a `fetchEvent()` method to retrieve its corresponding event. For events with related objects, there's a `fetchRelatedObject()` method that performs the API call and casts the response to the correct type.
  - ⚠️ Rename function `StripeClient.parseThinEvent` to `StripeClient.parseEventNotification` and remove the `Stripe.ThinEvent` class.
      - This function now returns a `Stripe.V2.Core.EventNotification` (which is the shared base class that all of the more specific `Stripe..Events.*EventNotification` classes  share) instead of `Stripe.ThinEvent`. When applicable, these event notifications will have the `relatedObject` property and a `fetchRelatedObject()` function. They also have a `fetchEvent()` method to retrieve their corresponding `Stripe.Event.*Event` instance.
      - If you parse an event the SDK doesn't have types for (e.g. it's newer than the SDK you're using), you'll get an instance of `Stripe.Events.UnknownEventNotification` instead of a more specific type. It has both the `relatedObject` property and the `FetchRelatedObject()` function (but they may be/return `null`)
* ⚠️ [#3197](https://github.com/stripe/stripe-dotnet/pull/3197) Remove unused obsolete classes SourceTransactionsListOptions and SourceTransactionsGetOptions <!-- .hark/changes/2025-09-26_ramya_remove-unused-obsolete.change.md -->
  * ⚠️ Removed class `SourceTransactionsListOptions` in favor of `SourceTransactionListOptions`
  * ⚠️ Removed unused class `SourceTransactionsGetOptions`
* ⚠️ [#3194](https://github.com/stripe/stripe-dotnet/pull/3194) Add `StripeContext` object <!-- .hark/changes/2025-09-26_xavdid_add-stripecontex-object.change.md -->
  - Add the `StripeContext` class. Previously, one could only pass a string for `StripeContext` property of the `RequestOptions` class. You can now use the new class as well.
  - ⚠️ Change `EventNotification` (formerly known as `ThinEvent`)'s `context` property from `string` to `StripeContext`
* ⚠️ [#3200](https://github.com/stripe/stripe-dotnet/pull/3200) Move `V2.Event` API resources to `V2.Core.Events` <!-- .hark/changes/2025-09-29_xavdid_move-v2-event.change.md -->
  - ⚠️ Move all V2 Event-related classes (`Event`, `EventDestination`,`EventReason` etc) from `Stripe.V2` to `Stripe.V2.Core`. They now correctly match their API path and are in line with all other resources. To update your code:
     - `Stripe.V2.Event` -> `Stripe.V2.Core.Event`
     - `Stripe.V2.EventDestination` -> `Stripe.V2.Core.EventDestination`
     - `Stripe.V2.EventReason` -> `Stripe.V2.Core.EventReason`
     - `Stripe.V2.EventReasonRequest` -> `Stripe.V2.Core.EventReasonRequest`
     - `Stripe.V2.EventRelatedObject` -> `Stripe.V2.Core.EventRelatedObject`
* ⚠️ [#3206](https://github.com/stripe/stripe-dotnet/pull/3206) Drop support for .NET Core 3.1 & clarify policy <!-- .hark/changes/2025-09-30_xavdid_drop-support-net.change.md -->
  -  Read our new [language version support policy](https://docs.stripe.com/sdks/versioning?lang=dotnet#stripe-sdk-language-version-support-policy)
       - ⚠️ In this release, we drop support for .NET Core 3.1.
       - Support for .NET Core versions 5 & 7 are deprecated and will be removed in the next major version scheduled for March 2026
* ⚠️ [#3172](https://github.com/stripe/stripe-dotnet/pull/3172) Update generated code <!-- .hark/changes/2025-09-19_stripe-openapi_update-generated-code.change.md -->
  * ⚠️ Changes type of `UseStripeSdk` in `PaymentIntentNextAction` and `SetupIntentNextAction` to be `Dictionary<string, object>`
  * ⚠️ Removes `PaymentIntentNextActionUseStripeSdk` and `SetupIntentNextActionUseStripeSdk`
* ⚠️ [#3175](https://github.com/stripe/stripe-dotnet/pull/3175) , [#3190](https://github.com/stripe/stripe-dotnet/pull/3190), [#3205](https://github.com/stripe/stripe-dotnet/pull/3205) Update generated code based on incoming API changes in the `2025-09-30.clover` API version. <!-- .hark/changes/2025-09-23_stripe-openapi_3190-3205-update.change.md -->
  * ⚠️ Remove support for `BalanceReport` and `PayoutReconciliationReport` on `AccountSession.Components` and `AccountSessionComponentsOptions`
  * ⚠️ Change type of `InvoiceSubscriptionDetailsOptions.CancelAt`, `SubscriptionCreateOptions.CancelAt` and `SubscriptionUpdateOptions.CancelAt` from `DateTime` to `DateTime | enum('max_period_end'|'min_period_end')`
  * ⚠️ Remove support for `Coupon` on `Discount`, `PromotionCodeCreateOptions`, and `PromotionCode`. Use `Discount.Source.Coupon`, `PromotionCodeCreateOptions.Promotion.Coupon`, and `PromotionCode.Promotion.Coupon` instead.
  * ⚠️ Remove support for `Link` and `PayByBank` on `PaymentMethodUpdateOptions`
  * Add support for new resource `BalanceSettings`
  * Add support for `Get` and `Update` methods on resource `BalanceSettings`
  * Add support for `Source` on `Discount`
  * Add support for `MbWayPayments` on `Account.Capabilities` and `AccountCapabilitiesOptions`
  * Add support for `TrialUpdateBehavior` on `BillingPortal.Configuration.Features.SubscriptionUpdate` and `BillingPortalConfigurationFeaturesSubscriptionUpdateOptions`
  * Add support for `MbWay` on `Charge.PaymentMethodDetails`, `ConfirmationToken.PaymentMethodPreview`, `ConfirmationTokenPaymentMethodDataOptions`, `PaymentIntent.PaymentMethodOptions`, `PaymentIntentPaymentMethodDataOptions`, `PaymentIntentPaymentMethodOptionsOptions`, `PaymentMethodCreateOptions`, `PaymentMethod`, and `SetupIntentPaymentMethodDataOptions`
  * Add support for `BrandingSettings` and `NameCollection` on `Checkout.SessionCreateOptions` and `Checkout.Session`
  * Add support for `ExcludedPaymentMethodTypes` on `Checkout.SessionCreateOptions`, `Checkout.Session`, `PaymentIntentConfirmOptions`, and `PaymentIntentUpdateOptions`
  * Add support for `UnitLabel` on `CheckoutSessionLineItemPriceDataProductDataOptions`, `InvoiceLineItemPriceDataProductDataOptions`, `InvoiceLinePriceDataProductDataOptions`, and `PaymentLinkLineItemPriceDataProductDataOptions`
  * Add support for `Alma`, `Billie`, and `Satispay` on `Checkout.Session.PaymentMethodOptions` and `CheckoutSessionPaymentMethodOptionsOptions`
  * Add support for `DemoPay` on `CheckoutSessionPaymentMethodOptionsOptions`
  * Add support for `CaptureMethod` on `Checkout.Session.PaymentMethodOptions.Affirm`, `Checkout.Session.PaymentMethodOptions.AfterpayClearpay`, `Checkout.Session.PaymentMethodOptions.AmazonPay`, `Checkout.Session.PaymentMethodOptions.Card`, `Checkout.Session.PaymentMethodOptions.Cashapp`, `Checkout.Session.PaymentMethodOptions.Klarna`, `Checkout.Session.PaymentMethodOptions.Link`, `Checkout.Session.PaymentMethodOptions.Mobilepay`, `Checkout.Session.PaymentMethodOptions.RevolutPay`, `CheckoutSessionPaymentMethodOptionsAffirmOptions`, `CheckoutSessionPaymentMethodOptionsAfterpayClearpayOptions`, `CheckoutSessionPaymentMethodOptionsAmazonPayOptions`, `CheckoutSessionPaymentMethodOptionsCardOptions`, `CheckoutSessionPaymentMethodOptionsCashappOptions`, `CheckoutSessionPaymentMethodOptionsKlarnaOptions`, `CheckoutSessionPaymentMethodOptionsLinkOptions`, `CheckoutSessionPaymentMethodOptionsMobilepayOptions`, and `CheckoutSessionPaymentMethodOptionsRevolutPayOptions`
  * Add support for `Flexible` on `CheckoutSessionSubscriptionDataBillingModeOptions`, `InvoiceScheduleDetailsBillingModeOptions`, `InvoiceSubscriptionDetailsBillingModeOptions`, `Quote.SubscriptionData.BillingMode`, `QuoteSubscriptionDataBillingModeOptions`, `Subscription.BillingMode`, `SubscriptionBillingModeOptions`, `SubscriptionSchedule.BillingMode`, and `SubscriptionScheduleBillingModeOptions`
  * Add support for `BusinessName` and `IndividualName` on `Checkout.Session.CollectedInformation`, `Checkout.Session.CustomerDetails`, `CustomerCreateOptions`, `CustomerUpdateOptions`, and `Customer`
  * Add support for `ChargebackLossReasonCode` on `Dispute.PaymentMethodDetails.Klarna`
  * Add support for `NetAmount` and `ProrationDetails` on `InvoiceItem`
  * Remove support for `Iterations` on `InvoiceScheduleDetailsPhaseOptions` and `SubscriptionSchedulePhaseOptions`
  * Add support for `FraudDisputabilityLikelihood` and `RiskAssessment` on `Issuing.TestHelpersAuthorizationCreateOptions`
  * Add support for `SecondLine` on `Issuing.Card`
  * Add support for `FrMealVoucherConecs` on `PaymentMethodConfigurationCreateOptions` and `PaymentMethodConfigurationUpdateOptions`
  * Add support for `Promotion` on `PromotionCodeCreateOptions` and `PromotionCode`
  * Add support for `Provider` on `Tax.Settings.Defaults`
  * Add support for `BbposWisepad3` on `Terminal.ConfigurationCreateOptions`, `Terminal.ConfigurationUpdateOptions`, and `Terminal.Configuration`
  * Add support for `AddressKana`, `AddressKanji`, `DisplayNameKana`, `DisplayNameKanji`, and `Phone` on `Terminal.LocationCreateOptions`, `Terminal.LocationUpdateOptions`, and `Terminal.Location`

## <a id="48-5-0"></a>48.5.0 - 2025-08-27
This release changes the pinned API version to `2025-08-27.basil`.

* [#3164](https://github.com/stripe/stripe-dotnet/pull/3164) Add section on private preview SDKs in readme <!-- .hark/changes/2025-08-27_ramya_add-section-private.change.md -->
* [#3159](https://github.com/stripe/stripe-dotnet/pull/3159) Update generated code. <!-- .hark/changes/2025-08-27_stripe-openapi_update-generated-code.change.md -->
  * Add support for `BalanceReport`, `PayoutDetails`, and `PayoutReconciliationReport` on `AccountSession.Components` and `AccountSessionComponentsOptions`
  * Add support for `Name` on `BillingPortal.ConfigurationCreateOptions`, `BillingPortal.ConfigurationUpdateOptions`, and `BillingPortal.Configuration`
  * Add support for `Installments` on `Charge.PaymentMethodDetails.Alma`
  * Add support for `TransactionId` on `Charge.PaymentMethodDetails.Alma`, `Charge.PaymentMethodDetails.AmazonPay`, `Charge.PaymentMethodDetails.Billie`, `Charge.PaymentMethodDetails.KakaoPay`, `Charge.PaymentMethodDetails.KrCard`, `Charge.PaymentMethodDetails.NaverPay`, `Charge.PaymentMethodDetails.Payco`, `Charge.PaymentMethodDetails.RevolutPay`, `Charge.PaymentMethodDetails.SamsungPay`, and `Charge.PaymentMethodDetails.Satispay`
  * Add support for `Location` and `Reader` on `Charge.PaymentMethodDetails.Paynow`
  * Add support for `AmountIncludesIof` on `Checkout.Session.PaymentMethodOptions.Pix`, `CheckoutSessionPaymentMethodOptionsPixOptions`, `PaymentIntent.PaymentMethodOptions.Pix`, and `PaymentIntentPaymentMethodOptionsPixOptions`
  * Add support for `Metadata` and `Period` on `InvoiceScheduleDetailsPhaseAddInvoiceItemOptions`, `SubscriptionAddInvoiceItemOptions`, `SubscriptionSchedule.Phase.AddInvoiceItem`, and `SubscriptionSchedulePhaseAddInvoiceItemOptions`
  * Add support for `ExpMonth` and `ExpYear` on `Issuing.CardCreateOptions`
  * Add support for `ExcludedPaymentMethodTypes` on `PaymentIntentCreateOptions` and `PaymentIntent`
  * Add support for `PayoutMethod` on `PayoutCreateOptions` and `Payout`
  * Add support for `Mxn` on `Terminal.Configuration.Tipping` and `TerminalConfigurationTippingOptions`
  * Add support for `Card` on `Terminal.TestHelpersReaderPresentPaymentMethodOptions`

## <a id="48-4-0"></a>48.4.0 - 2025-07-30
This release changes the pinned API version to `2025-07-30.basil`.

* [#3150](https://github.com/stripe/stripe-dotnet/pull/3150) Adds usage string to telemetry on API calls made through `StripeClient` service accessors <!-- .hark/changes/2025-07-23_jar_adds-usage-string.change.md -->
* [#3152](https://github.com/stripe/stripe-dotnet/pull/3152) Mark StripeConfiguration as partial so we can add configuration in beta branch <!-- .hark/changes/2025-07-24_jar_mark-stripeconfig-partial.change.md -->
* [#3151](https://github.com/stripe/stripe-dotnet/pull/3151) Update generated code <!-- .hark/changes/2025-07-30_stripe-openapi_update-generated-code.change.md -->
  * Add support for `InstantPayoutsPromotion` on `AccountSession.Components` and `AccountSessionComponentsOptions`
  * Add support for `AdjustableQuantity` on `BillingPortal.Configuration.Features.SubscriptionUpdate.Products` and `BillingPortalConfigurationFeaturesSubscriptionUpdateProductsOptions`
  * Add support for `TransactionId` on `Charge.PaymentMethodDetails.Cashapp`
  * Add support for `OriginContext` on `Checkout.SessionCreateOptions` and `Checkout.Session`
  * Add support for `Template` on `Checkout.Session.InvoiceCreation.InvoiceData.RenderingOptions`, `CheckoutSessionInvoiceCreationInvoiceDataRenderingOptionsOptions`, `PaymentLink.InvoiceCreation.InvoiceData.RenderingOptions`, and `PaymentLinkInvoiceCreationInvoiceDataRenderingOptionsOptions`
  * Add support for `SetupFutureUsage` on `Checkout.Session.PaymentMethodOptions.Pix` and `CheckoutSessionPaymentMethodOptionsPixOptions`
  * Add support for `Duration` on `InvoiceScheduleDetailsPhaseOptions` and `SubscriptionSchedulePhaseOptions`
  * Add support for `PriceData` on `PaymentLinkLineItemOptions`
  * Add support for `Standard` on `Tax.Registration.CountryOptions.Ae`, `Tax.Registration.CountryOptions.Au`, `Tax.Registration.CountryOptions.Ch`, `Tax.Registration.CountryOptions.Gb`, `Tax.Registration.CountryOptions.Jp`, `Tax.Registration.CountryOptions.No`, `Tax.Registration.CountryOptions.Nz`, `Tax.Registration.CountryOptions.Sg`, `TaxRegistrationCountryOptionsAeOptions`, `TaxRegistrationCountryOptionsAlOptions`, `TaxRegistrationCountryOptionsAoOptions`, `TaxRegistrationCountryOptionsAuOptions`, `TaxRegistrationCountryOptionsAwOptions`, `TaxRegistrationCountryOptionsBaOptions`, `TaxRegistrationCountryOptionsBbOptions`, `TaxRegistrationCountryOptionsBdOptions`, `TaxRegistrationCountryOptionsBfOptions`, `TaxRegistrationCountryOptionsBhOptions`, `TaxRegistrationCountryOptionsBsOptions`, `TaxRegistrationCountryOptionsCdOptions`, `TaxRegistrationCountryOptionsChOptions`, `TaxRegistrationCountryOptionsEtOptions`, `TaxRegistrationCountryOptionsGbOptions`, `TaxRegistrationCountryOptionsGnOptions`, `TaxRegistrationCountryOptionsIsOptions`, `TaxRegistrationCountryOptionsJpOptions`, `TaxRegistrationCountryOptionsMeOptions`, `TaxRegistrationCountryOptionsMkOptions`, `TaxRegistrationCountryOptionsMrOptions`, `TaxRegistrationCountryOptionsNoOptions`, `TaxRegistrationCountryOptionsNzOptions`, `TaxRegistrationCountryOptionsOmOptions`, `TaxRegistrationCountryOptionsRsOptions`, `TaxRegistrationCountryOptionsSgOptions`, `TaxRegistrationCountryOptionsSrOptions`, `TaxRegistrationCountryOptionsUyOptions`, `TaxRegistrationCountryOptionsZaOptions`, and `TaxRegistrationCountryOptionsZwOptions`
  * Add support for `Aed`, `Bgn`, `Huf`, and `Ron` on `Terminal.Configuration.Tipping` and `TerminalConfigurationTippingOptions`

## <a id="48-3-0"></a>48.3.0 - 2025-07-01
This release changes the pinned API version to `2025-06-30.basil`.

* [#3137](https://github.com/stripe/stripe-dotnet/pull/3137) Updated stripeclient snippets in Readme.md <!-- .hark/changes/2025-06-23_prathmesh_updated-stripeclient-snippets.change.md -->
* [#3139](https://github.com/stripe/stripe-dotnet/pull/3139) Update generated code <!-- .hark/changes/2025-07-01_stripe-openapi_update-generated-code.change.md -->
  * Add support for `Migrate` method on resource `Subscription`
  * Add support for `CollectPaymentMethod` and `ConfirmPaymentIntent` methods on resource `Terminal.Reader`
  * Add support for `CryptoPayments` on `Account.Capabilities` and `AccountCapabilitiesOptions`
  * Add support for `ProofOfAddress` on `AccountDocumentsOptions`
  * Add support for `MonthlyPayoutDays` and `WeeklyPayoutDays` on `Account.Settings.Payouts.Schedule` and `AccountSettingsPayoutsScheduleOptions`
  * Add support for `Crypto` on `Charge.PaymentMethodDetails`, `ConfirmationToken.PaymentMethodPreview`, `ConfirmationTokenPaymentMethodDataOptions`, `PaymentIntent.PaymentMethodOptions`, `PaymentIntentPaymentMethodDataOptions`, `PaymentIntentPaymentMethodOptionsOptions`, `PaymentMethodCreateOptions`, `PaymentMethod`, and `SetupIntentPaymentMethodDataOptions`
  * Change type of `Charge.PaymentMethodDetails.Card.Installments.Plan.Type`, `ConfirmationToken.PaymentMethodOptions.Card.Installments.Plan.Type`, `ConfirmationTokenPaymentMethodOptionsCardInstallmentsPlanOptions.Type`, `InvoicePaymentSettingsPaymentMethodOptionsCardInstallmentsPlanOptions.Type`, `PaymentIntent.PaymentMethodOptions.Card.Installments.AvailablePlans.Type`, `PaymentIntent.PaymentMethodOptions.Card.Installments.Plan.Type`, and `PaymentIntentPaymentMethodOptionsCardInstallmentsPlanOptions.Type` from `literal('fixed_count')` to `enum('bonus'|'fixed_count'|'revolving')`
  * Add support for `Subscriptions` on `CheckoutSessionPaymentMethodOptionsKlarnaOptions` and `PaymentIntentPaymentMethodOptionsKlarnaOptions`
  * Add support for `BillingMode` on `CheckoutSessionSubscriptionDataOptions`, `InvoiceScheduleDetailsOptions`, `InvoiceSubscriptionDetailsOptions`, `Quote.SubscriptionData`, `QuoteSubscriptionDataOptions`, `SubscriptionCreateOptions`, `SubscriptionScheduleCreateOptions`, `SubscriptionSchedule`, and `Subscription`
  * Change type of `Dispute.EnhancedEligibilityTypes` from `literal('visa_compelling_evidence_3')` to `enum('visa_compelling_evidence_3'|'visa_compliance')`
  * Add support for `RelatedPerson` on `Identity.VerificationSessionCreateOptions` and `Identity.VerificationSession`
  * Add support for `Matching` on `Identity.VerificationSession.Options`
  * Add support for `Klarna` on `Mandate.PaymentMethodDetails`, `SetupIntent.PaymentMethodOptions`, and `SetupIntentPaymentMethodOptionsOptions`
  * Add support for `OnDemand` on `PaymentIntentPaymentMethodOptionsKlarnaOptions`
  * Change type of `PaymentIntent.PaymentMethodOptions.Klarna.SetupFutureUsage` and `PaymentIntentPaymentMethodOptionsKlarnaOptions.SetupFutureUsage` from `literal('none')` to `enum('none'|'off_session'|'on_session')`
  * Add support for `Ua` on `Tax.Registration.CountryOptions` and `TaxRegistrationCountryOptionsOptions`
  * Change type of `Terminal.LocationUpdateOptions.DisplayName` from `string` to `emptyable(string)`
  * Add support for `CollectPaymentMethod` and `ConfirmPaymentIntent` on `Terminal.Reader.Action`
  * Add support for `Status` on `Treasury.FinancialAccountListOptions`
  * Add support for snapshot event `TerminalReaderActionUpdated` with resource `Terminal.Reader`

## <a id="48-2-0"></a>48.2.0 - 2025-05-29
This release changes the pinned API version to `2025-05-28.basil`.

* [#3124](https://github.com/stripe/stripe-dotnet/pull/3124) Adds CONTRIBUTING.md <!-- .hark/changes/2025-05-02_jar_adds-contributing-md.change.md -->
* [#3128](https://github.com/stripe/stripe-dotnet/pull/3128) Update generated code. <!-- .hark/changes/2025-05-27_stripe-openapi_update-generated-code.change.md -->
  * Add support for `AttachPayment` method on resource `Invoice`
  * Add support for `CollectInputs` method on resource `Terminal.Reader`
  * Add support for `SucceedInputCollection` and `TimeoutInputCollection` test helper methods on resource `Terminal.Reader`
  * Add support for `PixPayments` on `Account.Capabilities` and `AccountCapabilitiesOptions`
  * Add support for `DisputesList` and `PaymentDisputes` on `AccountSession.Components` and `AccountSessionComponentsOptions`
  * Add support for `RefundAndDisputePrefunding` on `Balance`
  * Add support for `BalanceType` on `BalanceTransaction`
  * Add support for `Location` and `Reader` on `Charge.PaymentMethodDetails.Affirm` and `Charge.PaymentMethodDetails.WechatPay`
  * Add support for `PaymentMethodRemove` on `CheckoutSessionSavedPaymentMethodOptionsOptions`
  * Add support for `SetupFutureUsage` on `Checkout.Session.PaymentMethodOptions.NaverPay`
  * Add support for `PostPaymentAmount` and `PrePaymentAmount` on `CreditNote`
  * Add support for `Sex`, `UnparsedPlaceOfBirth`, and `UnparsedSex` on `Identity.VerificationReport.Document` and `Identity.VerificationSession.VerifiedOutputs`
  * Add support for `BillingThresholds` on `InvoiceScheduleDetailsPhaseItemOptions`, `InvoiceScheduleDetailsPhaseOptions`, `InvoiceSubscriptionDetailsItemOptions`, `SubscriptionCreateOptions`, `SubscriptionItemCreateOptions`, `SubscriptionItemOptions`, `SubscriptionItemUpdateOptions`, `SubscriptionItem`, `SubscriptionSchedule.DefaultSettings`, `SubscriptionSchedule.Phase.Item`, `SubscriptionSchedule.Phase`, `SubscriptionScheduleDefaultSettingsOptions`, `SubscriptionSchedulePhaseItemOptions`, `SubscriptionSchedulePhaseOptions`, `SubscriptionUpdateOptions`, and `Subscription`
  * Add support for `Satispay` on `PaymentIntent.PaymentMethodOptions` and `PaymentIntentPaymentMethodOptionsOptions`
  * Add support for `CaptureMethod` on `PaymentIntent.PaymentMethodOptions.Billie`
  * Add support for `KakaoPay`, `KrCard`, `NaverPay`, `Payco`, and `SamsungPay` on `PaymentMethodConfigurationCreateOptions`, `PaymentMethodConfigurationUpdateOptions`, and `PaymentMethodConfiguration`
  * Add support for `NetworkDeclineCode` on `Refund.DestinationDetails.Paypal`
  * Add support for `Metadata` on `Tax.CalculationLineItem` and `TaxCalculationLineItemOptions`
  * Add support for `ReturnUrl` on `Terminal.Reader.Action.ProcessPaymentIntent.ProcessConfig` and `TerminalReaderProcessConfigOptions`
  * Add support for `CollectInputs` on `Terminal.Reader.Action`
  * Add support for snapshot event `InvoicePaymentPaid` with resource `InvoicePayment`

## <a id="48-1-0"></a>48.1.0 - 2025-04-30
This release changes the pinned API version to `2025-04-30.basil`.

* [#3102](https://github.com/stripe/stripe-dotnet/pull/3102) Update generated code <!-- .hark/changes/2025-04-29_stripe-openapi_update-generated-code.change.md -->
  * Add support for `MinorityOwnedBusinessDesignation` on `Account.BusinessProfile` and `AccountBusinessProfileOptions`
  * Add support for `RegistrationDate` on `Account.Company`, `AccountCompanyOptions`, and `TokenAccountCompanyOptions`
  * Add support for `UsCfpbData` on `AccountCreateOptions`, `AccountUpdateOptions`, `Person`, and `TokenPersonOptions`
  * Add support for `TaxId` on `Charge.BillingDetails`, `ConfirmationToken.PaymentMethodPreview.BillingDetails`, `ConfirmationTokenPaymentMethodDataBillingDetailsOptions`, `PaymentIntentPaymentMethodDataBillingDetailsOptions`, `PaymentMethod.BillingDetails`, `PaymentMethodBillingDetailsOptions`, and `SetupIntentPaymentMethodDataBillingDetailsOptions`
  * Add support for `WalletOptions` on `Checkout.SessionCreateOptions` and `Checkout.Session`
  * Add support for `Provider` on `Checkout.Session.AutomaticTax`, `Invoice.AutomaticTax`, and `Quote.AutomaticTax`
  * Add support for `PaymentMethodOptions` on `TestHelpersConfirmationTokenCreateOptions`
  * Add support for `Installments` on `ConfirmationToken.PaymentMethodOptions.Card`
  * Add support for `Context` on `Event`
  * Add support for `Billie` on `PaymentIntent.PaymentMethodOptions` and `PaymentIntentPaymentMethodOptionsOptions`
  * Add support for `Pix` on `PaymentMethodConfigurationCreateOptions`, `PaymentMethodConfigurationUpdateOptions`, and `PaymentMethodConfiguration`
  * Add support for `Klarna` on `PaymentMethodDomain`
  * Add support for `PendingReason` on `Refund`
  * Add support for `Aw`, `Az`, `Bd`, `Bf`, `Bj`, `Cm`, `Cv`, `Et`, `In`, `Kg`, `La`, and `Ph` on `Tax.Registration.CountryOptions` and `TaxRegistrationCountryOptionsOptions`

## <a id="48-0-3"></a>48.0.3 - 2025-04-17

## <a id="48-0-2"></a>48.0.2 - 2025-04-15
* [#3101](https://github.com/stripe/stripe-dotnet/pull/3101) Replace Dictionary with ConcurrentDictionary in SerializablePropertyCache to fix a concurrency related error reported in [#3100](https://github.com/stripe/stripe-dotnet/issues/3100) <!-- .hark/changes/2025-04-15_jar_replace-dictionary-concurrentdi.change.md -->

## <a id="48-0-1"></a>48.0.1 - 2025-04-14
* [#3090](https://github.com/stripe/stripe-dotnet/pull/3090) Disable Json.NET metadata special handling. Fixes issue [#3068](https://github.com/stripe/stripe-dotnet/issues/3068) <!-- .hark/changes/2025-04-04_jar_disable-json-net.change.md -->

## <a id="48-0-0"></a>48.0.0 - 2025-04-01
This release changes the pinned API version to `2025-03-31.basil`.

* [#3074](https://github.com/stripe/stripe-dotnet/pull/3074) System.Text.Json Serialization Support release to GA <!-- .hark/changes/2025-03-27_jar_system-text-json.change.md -->
  * Add System.Text.Json support for serializing Stripe.net entities and objects for applications running on .NET 6 and above. Now you can pass a Stripe.net object or collection of objects to the System.Text.Json serializer and it will produce the correct JSON string.
* [#3078](https://github.com/stripe/stripe-dotnet/pull/3078) and [#3085](https://github.com/stripe/stripe-dotnet/pull/3085) Remove `ListOptionsWithCreated` and clean up services that incorrectly extend `ListOptions` <!-- .hark/changes/2025-03-31_mbroshi_3085-remove-listoptionsw.change.md -->
  * Remove `ListOptionsWithCreated` base class. The classes that use to extend it now extend `ListOptions` and have the the `created` field defined explicitly.
  * Classes`ReportTypeService` and `AccountCapabilityService` no longer implement the `IListable` interface, and the `ListAutoPaging` and `ListAutoPagingAsync` methods are removed. This is because the list APIs here are not pageable. See #2227 for more details.
     * As a consequence, the classes `ReportTypeOptions` and `AccountCapabilityOptions` no longer extend `ListOptions` as well
* [#3065](https://github.com/stripe/stripe-dotnet/pull/3065) Merge breaking changes from sdk-release/next-major branch to master <!-- .hark/changes/2025-03-31_ramya_merge-breaking-changes.change.md -->
  * Adds `StripeAccount` and `StripeContext` to `StripeClientOptions`, so you can specify the Stripe-Account or Stripe-Context header at the client (instead of the individual request) level. See [PR #3058](https://github.com/stripe/stripe-dotnet/pull/3058)
  * Removes `ApiMode` from `RawRequestOptions`.  ApiMode is automatically determined from the path passed to RawRequest. See [PR #3052](https://github.com/stripe/stripe-dotnet/pull/3052)
  * Deprecates `ServiceNested` and `Service<T>` classes.  To implement custom services, use the request methods defined on `StripeClient`. See [PR #3051](https://github.com/stripe/stripe-dotnet/pull/3051)
  * Fixes `ListAutoPaging` and `ListAutoPagingAsync` to not mutate options object passed in. See [PR #2899](https://github.com/stripe/stripe-dotnet/pull/2899)
* [#3056](https://github.com/stripe/stripe-dotnet/pull/3056) Support for APIs in the new API version 2025-03-31.basil <!-- .hark/changes/2025-03-31_stripe-openapi_support-apis-new.change.md -->

  This release changes the pinned API version to `2025-03-31.basil`.

  ### ⚠️ Breaking changes  due to changes in the Stripe API

  Please review details for the breaking changes and alternatives in the [Stripe API changelog](https://docs.stripe.com/changelog/basil) before upgrading.

  * Remove support for resources `SubscriptionItemUsageRecordSummary` and `SubscriptionItemUsageRecord`
  * Remove support for `Create` method on resource `SubscriptionItemUsageRecord`
  * Remove support for `List`, `ListAsync`, `ListAutoPaginating`, and `ListAutoPaginatingAsync` methods on resource `SubscriptionItemUsageRecordSummary`
  * Remove support for `Upcoming` and `UpcomingAsync` methods on resource `Invoice`
  * Remove support for `Invoice` on `Charge` and `PaymentIntent`
  * Remove support for `ShippingDetails` on `CheckoutSession`
  * Remove support for `Carrier`, `Phone`, and `TrackingNumber` on `SessionCollectedInformationShippingDetails`
  * Remove support for `Refund` on `CreditNoteCreateOptions`, `CreditNotePreviewLinesListOptions`, `CreditNotePreviewOptions`, and `CreditNote`
  * Remove support for `TaxAmounts` on `CreditNoteLineItem`, `CreditNote`, and `InvoiceLineItem`
  * Remove support for `AmountExcludingTax` and `UnitAmountExcludingTax` on `CreditNoteLineItem` and `InvoiceLineItem`
  * Remove support for `Coupon` on `CustomerCreateOptions`, `CustomerUpdateOptions`, `InvoiceCreatePreviewOptions`, `InvoiceScheduleDetailsPhasesOptions`, `SubscriptionCreateOptions`, `SubscriptionSchedulePhasesOptions`, `SubscriptionSchedulePhases`, and `SubscriptionUpdateOptions`
  * Remove support for `PromotionCode` on `CustomerCreateOptions`, `CustomerUpdateOptions`, `SubscriptionCreateOptions`, and `SubscriptionUpdateOptions`
  * Remove support for `Price` on `InvoiceItemCreateOptions`, `InvoiceItemUpdateOptions`, `InvoiceItem`, `InvoiceLineItemUpdateOptions`, `InvoiceLineItem`, and `InvoiceLinesOptions`
  * Remove support for `BillingThresholds` on `InvoiceScheduleDetailsPhaseItemOptions`, `InvoiceScheduleDetailsPhaseOptions`, `InvoiceSubscriptionDetailsItemOptions`, `SubscriptionCreateOptions`, `SubscriptionItemCreateOptions`, `SubscriptionItemUpdateOptions`, `SubscriptionItem`, `SubscriptionItemsOptions`, `SubscriptionScheduleDefaultSettingsOptions`, `SubscriptionScheduleDefaultSettings`, `SubscriptionSchedulePhaseItemOptions`, `SubscriptionSchedulePhaseItem`, `SubscriptionSchedulePhaseOptions`, `SubscriptionSchedulePhase`, `SubscriptionUpdateOptions`, and `Subscription`
  * Remove support for `ApplicationFeeAmount`, `Charge`, `PaidOutOfBand`, `Paid`, `PaymentIntent`, `Quote`, `Subscription`, `SubscriptionDetails`, `SubscriptionProrationDate`, `Tax`, `TotalTaxAmounts`, and `TransferData` on `Invoice`
  * Remove support for `Discount` on `Invoice` and `Subscription`
  * Remove support for `InvoiceItem`, `ProrationDetails`, `Proration`, `TaxRates`, and `Type` on `InvoiceLineItem`
  * Remove support for `Plan` and `SubscriptionItem` on `InvoiceItem` and `InvoiceLineItem`
  * Remove support for `UnitAmount` on `InvoiceItemCreateOptions`, `InvoiceItemUpdateOptions`, and `InvoiceItem`
  * Remove support for `SubscriptionItems` on `InvoiceLineItemListOptions` and `InvoiceLineItemsListOptions`
  * Remove support for `Subscription` and `UnitAmountDecimal` on `InvoiceItem`
  * Remove support for `NaverPay` on `PaymentMethodUpdateOptions`
  * Remove support for `AggregateUsage` on `PlanCreateOptions`, `Plan`, `PriceRecurringOptions`, and `PriceRecurring`
  * Remove support for `CurrentPeriodEnd` and `CurrentPeriodStart` on `Subscription`
  * Remove support for Page on `V2.EventDestinationListOptions` and `V2.EventListOptions`

  ### Additions

  * Add support for new resource `InvoicePayment`
  * Add support for `Get` and `List` methods on resource `InvoicePayment`
  * Add support for `BilliePayments`, `NzBankAccountBecsDebitPayments`, and `SatispayPayments` on `AccountCapabilitiesOptions` and `AccountCapabilities`
  * Add support for `HostedPaymentMethodSave` on `AccountSettingsInvoicesOptions` and `AccountSettingsInvoices`
  * Add support for `Invoices` on `AccountSettingsOptions`
  * Add support for `PresentmentDetails` on `Charge`, `CheckoutSession`, `PaymentIntent`, and `Refund`
  * Add support for `Billie` and `Satispay` on `ChargePaymentMethodDetails`, `ConfirmationTokenPaymentMethodDataOptions`, `ConfirmationTokenPaymentMethodPreview`, `CustomerPaymentMethod`, `PaymentIntentPaymentMethodDataOptions`, `PaymentMethodConfigurationCreateOptions`, `PaymentMethodConfigurationUpdateOptions`, `PaymentMethodConfiguration`, `PaymentMethodCreateOptions`, `PaymentMethod`, and `SetupIntentPaymentMethodDataOptions`
  * Add support for `NzBankAccount` on `ChargePaymentMethodDetails`, `ConfirmationTokenPaymentMethodDataOptions`, `ConfirmationTokenPaymentMethodPreview`, `CustomerPaymentMethod`, `MandatePaymentMethodDetails`, `PaymentIntentPaymentMethodDataOptions`, `PaymentIntentPaymentMethodOptionsOptions`, `PaymentIntentPaymentMethodOptions`, `PaymentMethodConfigurationCreateOptions`, `PaymentMethodConfigurationUpdateOptions`, `PaymentMethodConfiguration`, `PaymentMethodCreateOptions`, `PaymentMethod`, `SetupAttemptPaymentMethodDetails`, and `SetupIntentPaymentMethodDataOptions`
  * Add support for `OptionalItems` on `Checkout.SessionCreateOptions`, `CheckoutSession`, `PaymentLinkCreateOptions`, and `PaymentLink`
  * Add support for `Permissions` on `Checkout.SessionCreateOptions` and `CheckoutSession`
  * Add support for `ShippingOptions` on `Checkout.SessionUpdateOptions`
  * Add support for `BuyerId` on `ConfirmationTokenPaymentMethodPreviewNaverPay`, `CustomerPaymentMethodNaverPay`, and `PaymentMethodNaverPay`
  * Add support for `Refunds` on `CreditNoteCreateOptions`, `CreditNotePreviewLinesListOptions`, `CreditNotePreviewOptions`, and `CreditNote`
  * Add support for `TotalTaxes` on `CreditNote` and `Invoice`
  * Add support for `Taxes` on `CreditNoteLineItem` and `InvoiceLineItem`
  * Add support for `TaxabilityReason` on `InvoiceLineItemTaxAmountsOptions` and `InvoiceLinesTaxAmountsOptions`
  * Add support for `JurisdictionLevel` on `InvoiceLineItemTaxAmountsTaxRateDataOptions` and `InvoiceLinesTaxAmountsTaxRateDataOptions`
  * Add support for `AmountOverpaid`, `ConfirmationSecret`, and `Payments` on `Invoice`
  * Add support for `Parent` on `InvoiceItem`, `InvoiceLineItem`, and `Invoice`
  * Add support for `NaverPay` on `MandatePaymentMethodDetails` and `SetupAttemptPaymentMethodDetails`
  * Add support for `SetupFutureUsage` on `PaymentIntentPaymentMethodOptionsNaverPayOptions` and `PaymentIntentPaymentMethodOptionsNaverPay`
  * Add support for `DefaultValue` on `PaymentLinkCustomFieldsDropdownOptions`, `PaymentLinkCustomFieldsDropdown`, `PaymentLinkCustomFieldsNumericOptions`, `PaymentLinkCustomFieldsNumeric`, `PaymentLinkCustomFieldsTextOptions`, and `PaymentLinkCustomFieldsText`
  * Add support for `NzBankTransfer` on `RefundDestinationDetails`
  * Add support for `CurrentPeriodEnd` and `CurrentPeriodStart` on `SubscriptionItem`
  * Add support for `Wifi` on `Terminal.ConfigurationCreateOptions`, `Terminal.ConfigurationUpdateOptions`, and `TerminalConfiguration`

  ### ⚠️ Other Breaking changes in the SDK

## <a id="47-4-0"></a>47.4.0 - 2025-02-24
This release changes the pinned API version to `2025-02-24.acacia`.

* [#3055](https://github.com/stripe/stripe-dotnet/pull/3055) add codeowners file <!-- .hark/changes/2025-02-13_xavdid_add-codeowners-file.change.md -->
* [#3054](https://github.com/stripe/stripe-dotnet/pull/3054) Improved examples <!-- .hark/changes/2025-02-20_jar_improved-examples.change.md -->
* [#3050](https://github.com/stripe/stripe-dotnet/pull/3050) Update generated code <!-- .hark/changes/2025-02-24_stripe-openapi_update-generated-code.change.md -->
  * Add support for `Prices` on `BillingCreditBalanceSummaryFilterApplicabilityScopeOptions`, `BillingCreditGrantApplicabilityConfigScopeOptions`, and `BillingCreditGrantApplicabilityConfigScope`
  * Add support for `Priority` on `Billing.CreditGrantCreateOptions` and `BillingCreditGrant`
  * Add support for `TargetDate` on `CheckoutSessionPaymentMethodOptionsAcssDebitOptions`, `CheckoutSessionPaymentMethodOptionsAcssDebit`, `CheckoutSessionPaymentMethodOptionsAuBecsDebitOptions`, `CheckoutSessionPaymentMethodOptionsAuBecsDebit`, `CheckoutSessionPaymentMethodOptionsBacsDebitOptions`, `CheckoutSessionPaymentMethodOptionsBacsDebit`, `CheckoutSessionPaymentMethodOptionsSepaDebitOptions`, `CheckoutSessionPaymentMethodOptionsSepaDebit`, `CheckoutSessionPaymentMethodOptionsUsBankAccountOptions`, `CheckoutSessionPaymentMethodOptionsUsBankAccount`, `PaymentIntentPaymentMethodOptionsAcssDebitOptions`, `PaymentIntentPaymentMethodOptionsAcssDebit`, `PaymentIntentPaymentMethodOptionsAuBecsDebitOptions`, `PaymentIntentPaymentMethodOptionsAuBecsDebit`, `PaymentIntentPaymentMethodOptionsBacsDebitOptions`, `PaymentIntentPaymentMethodOptionsBacsDebit`, `PaymentIntentPaymentMethodOptionsSepaDebitOptions`, `PaymentIntentPaymentMethodOptionsSepaDebit`, `PaymentIntentPaymentMethodOptionsUsBankAccountOptions`, and `PaymentIntentPaymentMethodOptionsUsBankAccount`
  * Add support for `Restrictions` on `CheckoutSessionPaymentMethodOptionsCardOptions` and `CheckoutSessionPaymentMethodOptionsCard`
  * Add support for `CollectedInformation` on `Checkout.SessionUpdateOptions` and `CheckoutSession`
  * Add support for `Metadata` on `ProductDefaultPriceDataOptions`

## <a id="47-3-0"></a>47.3.0 - 2025-01-27
This release changes the pinned API version to `2025-01-27.acacia`.

* [#3038](https://github.com/stripe/stripe-dotnet/pull/3038) Added pull request template <!-- .hark/changes/2024-12-19_jar_added-pull-request.change.md -->
* [#3039](https://github.com/stripe/stripe-dotnet/pull/3039) Fixed supported frameworks in project description and readme <!-- .hark/changes/2024-12-19_jar_fixed-supported-frameworks.change.md -->
* [#3042](https://github.com/stripe/stripe-dotnet/pull/3042) Remove debug build and test from CI <!-- .hark/changes/2025-01-06_jar_remove-debug-build.change.md -->
* [#3040](https://github.com/stripe/stripe-dotnet/pull/3040) Add justfile, remove coveralls <!-- .hark/changes/2025-01-09_xavdid_add-justfile-remove.change.md -->
* [#3045](https://github.com/stripe/stripe-dotnet/pull/3045) Added CONTRIBUTING.md file <!-- .hark/changes/2025-01-16_jar_added-contributing-md.change.md -->
* [#3047](https://github.com/stripe/stripe-dotnet/pull/3047) Pin ubuntu version in ci <!-- .hark/changes/2025-01-16_jar_pin-ubuntu-version.change.md -->
* [#3046](https://github.com/stripe/stripe-dotnet/pull/3046) update justfile import <!-- .hark/changes/2025-01-16_xavdid_update-justfile-import.change.md -->
* [#3044](https://github.com/stripe/stripe-dotnet/pull/3044) Update generated code <!-- .hark/changes/2025-01-27_stripe-openapi_update-generated-code.change.md -->
  * Add support for `Close` method on resource `Treasury.FinancialAccount`
  * Add support for `PayByBankPayments` on `AccountCapabilitiesOptions` and `AccountCapabilities`
  * Add support for `DirectorshipDeclaration` and `OwnershipExemptionReason` on `AccountCompanyOptions`, `AccountCompany`, and `TokenAccountCompanyOptions`
  * Add support for `ProofOfUltimateBeneficialOwnership` on `AccountDocumentsOptions`
  * Add support for `FinancialAccount` on `AccountSessionComponentsOptions`, `AccountSessionComponents`, and `TreasuryOutboundTransferDestinationPaymentMethodDetails`
  * Add support for `FinancialAccountTransactions`, `IssuingCard`, and `IssuingCardsList` on `AccountSessionComponentsOptions` and `AccountSessionComponents`
  * Add support for `AdviceCode` on `ChargeOutcome`, `InvoiceLastFinalizationError`, `PaymentIntentLastPaymentError`, `SetupAttemptSetupError`, `SetupIntentLastSetupError`, and `StripeError`
  * Add support for `PayByBank` on `ChargePaymentMethodDetails`, `CheckoutSessionPaymentMethodOptionsOptions`, `ConfirmationTokenPaymentMethodDataOptions`, `ConfirmationTokenPaymentMethodPreview`, `PaymentIntentPaymentMethodDataOptions`, `PaymentIntentPaymentMethodOptionsOptions`, `PaymentIntentPaymentMethodOptions`, `PaymentMethodConfigurationCreateOptions`, `PaymentMethodConfigurationUpdateOptions`, `PaymentMethodConfiguration`, `PaymentMethodCreateOptions`, `PaymentMethodUpdateOptions`, `PaymentMethod`, and `SetupIntentPaymentMethodDataOptions`
  * Add support for `Country` on `ChargePaymentMethodDetailsPaypal`, `ConfirmationTokenPaymentMethodPreviewPaypal`, and `PaymentMethodPaypal`
  * Add support for `Discounts` on `CheckoutSession`
  * Add support for `PhoneNumberCollection` on `PaymentLinkUpdateOptions`
  * Add support for `Jpy` on `TerminalConfigurationTippingOptions` and `TerminalConfigurationTipping`
  * Add support for `Nickname` on `Treasury.FinancialAccountCreateOptions`, `Treasury.FinancialAccountUpdateOptions`, and `TreasuryFinancialAccount`
  * Add support for `ForwardingSettings` on `Treasury.FinancialAccountUpdateOptions`
  * Add support for `IsDefault` on `TreasuryFinancialAccount`
  * Add support for `DestinationPaymentMethodData` on `Treasury.OutboundTransferCreateOptions`
  * Change type of `TreasuryOutboundTransferDestinationPaymentMethodDetailsType` from `literal('us_bank_account')` to `enum('financial_account'|'us_bank_account')`
  * Add support for `OutboundTransfer` on `TreasuryReceivedCreditLinkedFlowsSourceFlowDetails`

## <a id="47-2-0"></a>47.2.0 - 2024-12-18
This release changes the pinned API version to `2024-12-18.acacia`.

* [#3036](https://github.com/stripe/stripe-dotnet/pull/3036) Update generated code <!-- .hark/changes/2024-12-18_stripe-openapi_update-generated-code.change.md -->
  * Add support for `NetworkAdviceCode` and `NetworkDeclineCode` on `ChargeOutcome`, `InvoiceLastFinalizationError`, `PaymentIntentLastPaymentError`, `SetupAttemptSetupError`, `SetupIntentLastSetupError`, and `StripeError`
  * Add support for `CreditsApplicationInvoiceVoided` on `BillingCreditBalanceTransactionCredit`
  * Change type of `BillingCreditBalanceTransactionCreditType` from `literal('credits_granted')` to `enum('credits_application_invoice_voided'|'credits_granted')`
  * Add support for `AllowRedisplay` on `Card` and `Source`
  * Add support for `RegulatedStatus` on `Card`, `ChargePaymentMethodDetailsCard`, `ConfirmationTokenPaymentMethodPreviewCard`, and `PaymentMethodCard`
  * Add support for `Funding` on `ChargePaymentMethodDetailsAmazonPay` and `ChargePaymentMethodDetailsRevolutPay`
  * Add support for `NetworkTransactionId` on `ChargePaymentMethodDetailsCard`
  * Add support for `ReferencePrefix` on `CheckoutSessionPaymentMethodOptionsBacsDebitMandateOptionsOptions`, `CheckoutSessionPaymentMethodOptionsBacsDebitMandateOptions`, `CheckoutSessionPaymentMethodOptionsSepaDebitMandateOptionsOptions`, `CheckoutSessionPaymentMethodOptionsSepaDebitMandateOptions`, `PaymentIntentPaymentMethodOptionsBacsDebitMandateOptionsOptions`, `PaymentIntentPaymentMethodOptionsBacsDebitMandateOptions`, `PaymentIntentPaymentMethodOptionsSepaDebitMandateOptionsOptions`, `PaymentIntentPaymentMethodOptionsSepaDebitMandateOptions`, `SetupIntentPaymentMethodOptionsBacsDebitMandateOptionsOptions`, `SetupIntentPaymentMethodOptionsBacsDebitMandateOptions`, `SetupIntentPaymentMethodOptionsSepaDebitMandateOptionsOptions`, and `SetupIntentPaymentMethodOptionsSepaDebitMandateOptions`
  * Add support for `VisaCompliance` on `DisputeEvidenceDetailsEnhancedEligibility`, `DisputeEvidenceEnhancedEvidenceOptions`, and `DisputeEvidenceEnhancedEvidence`
  * Add support for `AccountHolderAddress` and `BankAddress` on `FundingInstructionsBankTransferFinancialAddressesIban`, `FundingInstructionsBankTransferFinancialAddressesSortCode`, `FundingInstructionsBankTransferFinancialAddressesSpei`, `FundingInstructionsBankTransferFinancialAddressesZengin`, `PaymentIntentNextActionDisplayBankTransferInstructionsFinancialAddressesIban`, `PaymentIntentNextActionDisplayBankTransferInstructionsFinancialAddressesSortCode`, `PaymentIntentNextActionDisplayBankTransferInstructionsFinancialAddressesSpei`, and `PaymentIntentNextActionDisplayBankTransferInstructionsFinancialAddressesZengin`
  * Add support for `AccountHolderName` on `FundingInstructionsBankTransferFinancialAddressesSpei` and `PaymentIntentNextActionDisplayBankTransferInstructionsFinancialAddressesSpei`
  * Add support for `DisabledReason` on `InvoiceAutomaticTax`, `SubscriptionAutomaticTax`, `SubscriptionScheduleDefaultSettingsAutomaticTax`, and `SubscriptionSchedulePhasesAutomaticTax`
  * Add support for `TaxId` on `IssuingAuthorizationMerchantData` and `IssuingTransactionMerchantData`
  * Add support for `TrialPeriodDays` on `PaymentLinkSubscriptionDataOptions`
  * Add support for `Al`, `Am`, `Ao`, `Ba`, `Bb`, `Bs`, `Cd`, `Gn`, `Kh`, `Me`, `Mk`, `Mr`, `Np`, `Pe`, `Sn`, `Sr`, `Tj`, `Ug`, `Uy`, `Zm`, and `Zw` on `TaxRegistrationCountryOptionsOptions` and `TaxRegistrationCountryOptions`

## <a id="47-1-0"></a>47.1.0 - 2024-11-20
This release changes the pinned API version to `2024-11-20.acacia`.

* [#3021](https://github.com/stripe/stripe-dotnet/pull/3021) Fix URL encoding of id strings passed to service methods <!-- .hark/changes/2024-10-31_jar_fix-url-encoding.change.md -->
* [#3026](https://github.com/stripe/stripe-dotnet/pull/3026) Fix V2 list options base class <!-- .hark/changes/2024-11-06_jar_fix-v2-list.change.md -->
  * Remove `StartingAfter` and `EndingBefore` properties from `Stripe.V2.EventListOptions` and `Stripe.V2.EventDestinationListOptions`.  These properties are not supported on V2 List APIs and would result in a HTTP 400 error if provided.
* [#3025](https://github.com/stripe/stripe-dotnet/pull/3025) Update generated code <!-- .hark/changes/2024-11-20_stripe-openapi_update-generated-code.change.md -->
  * Add support for `Respond` test helper method on resource `Issuing.Authorization`
  * Add support for `Authorizer` on `AccountRelationshipOptions` and `TokenPersonRelationshipOptions`
  * Add support for `AdaptivePricing` on `Checkout.SessionCreateOptions` and `CheckoutSession`
  * Add support for `MandateOptions` on `CheckoutSessionPaymentMethodOptionsBacsDebitOptions`, `CheckoutSessionPaymentMethodOptionsBacsDebit`, `CheckoutSessionPaymentMethodOptionsSepaDebitOptions`, and `CheckoutSessionPaymentMethodOptionsSepaDebit`
  * Add support for `RequestExtendedAuthorization`, `RequestIncrementalAuthorization`, `RequestMulticapture`, and `RequestOvercapture` on `CheckoutSessionPaymentMethodOptionsCardOptions` and `CheckoutSessionPaymentMethodOptionsCard`
  * Add support for `CaptureMethod` on `CheckoutSessionPaymentMethodOptionsKakaoPayOptions`, `CheckoutSessionPaymentMethodOptionsKrCardOptions`, `CheckoutSessionPaymentMethodOptionsNaverPayOptions`, `CheckoutSessionPaymentMethodOptionsPaycoOptions`, and `CheckoutSessionPaymentMethodOptionsSamsungPayOptions`
  * Add support for `AccountHolderAddress`, `AccountHolderName`, `AccountType`, and `BankAddress` on `FundingInstructionsBankTransferFinancialAddressesAba`, `FundingInstructionsBankTransferFinancialAddressesSwift`, `PaymentIntentNextActionDisplayBankTransferInstructionsFinancialAddressesAba`, and `PaymentIntentNextActionDisplayBankTransferInstructionsFinancialAddressesSwift`
  * Add support for `MerchantAmount` and `MerchantCurrency` on `Issuing.TestHelpersAuthorizationCreateOptions`
  * Add support for `FraudChallenges` and `VerifiedByFraudChallenge` on `IssuingAuthorization`
  * Add support for `SubmitType` on `PaymentLinkUpdateOptions`
  * Add support for `TraceId` on `Payout`
  * Add support for `NetworkDeclineCode` on `RefundDestinationDetailsBlik` and `RefundDestinationDetailsSwish`

## <a id="47-0-0"></a>47.0.0 - 2024-10-29
This release changes the pinned API version to `2024-10-28.acacia`.

Historically, when upgrading webhooks to a new API version, you also had to upgrade your SDK version. Your webhook's API version needed to match the API version pinned by the SDK you were using to ensure successful deserialization of events. With the `2024-09-30.acacia` release, Stripe follows a [new API release process](https://stripe.com/blog/introducing-stripes-new-api-release-process). As a result, you can safely upgrade your webhook endpoints to any API version within a biannual release (like `acacia`) without upgrading the SDK.

However, [a bug](https://github.com/stripe/stripe-dotnet/pull/3010) in the `46.x.y` SDK releases meant that webhook version upgrades from the SDK's pinned `2024-09-30.acacia` version to the new `2024-10-28.acacia` version would fail. Therefore, we are shipping SDK support for `2024-10-28.acacia` as a major version to enforce the idea that an SDK upgrade is also required. Future API versions in the `acacia` line will be released as minor versions.

* [#2997](https://github.com/stripe/stripe-dotnet/pull/2997) Update generated code <!-- .hark/changes/2024-10-29_stripe-openapi_update-generated-code.change.md -->
  * Add support for new resource `V2.EventDestinations`
  * Add support for `Create`, `Get`, `Update`, `List`, `Delete`, `Disable`, `Enable` and `Ping` methods on resource `V2.EventDestinations`
  * Add support for `SubmitCard` test helper method on resource `Issuing.Card`
  * Add support for `Groups` on `AccountCreateOptions`, `AccountUpdateOptions`, and `Account`
  * Add support for `AlmaPayments`, `KakaoPayPayments`, `KrCardPayments`, `NaverPayPayments`, `PaycoPayments`, and `SamsungPayPayments` on `AccountCapabilitiesOptions` and `AccountCapabilities`
  * Add support for `DisableStripeUserAuthentication` on `AccountSessionComponentsAccountManagementFeaturesOptions`, `AccountSessionComponentsAccountManagementFeatures`, `AccountSessionComponentsAccountOnboardingFeaturesOptions`, `AccountSessionComponentsAccountOnboardingFeatures`, `AccountSessionComponentsBalancesFeaturesOptions`, `AccountSessionComponentsBalancesFeatures`, `AccountSessionComponentsNotificationBannerFeaturesOptions`, `AccountSessionComponentsNotificationBannerFeatures`, `AccountSessionComponentsPayoutsFeaturesOptions`, and `AccountSessionComponentsPayoutsFeatures`
  * Add support for `ScheduleAtPeriodEnd` on `BillingPortalConfigurationFeaturesSubscriptionUpdateOptions` and `BillingPortalConfigurationFeaturesSubscriptionUpdate`
  * Add support for `Alma` on `ChargePaymentMethodDetails`, `ConfirmationTokenPaymentMethodDataOptions`, `ConfirmationTokenPaymentMethodPreview`, `PaymentIntentPaymentMethodDataOptions`, `PaymentIntentPaymentMethodOptionsOptions`, `PaymentIntentPaymentMethodOptions`, `PaymentMethodConfigurationCreateOptions`, `PaymentMethodConfigurationUpdateOptions`, `PaymentMethodConfiguration`, `PaymentMethodCreateOptions`, `PaymentMethod`, `RefundDestinationDetails`, and `SetupIntentPaymentMethodDataOptions`
  * Add support for `KakaoPay` and `KrCard` on `ChargePaymentMethodDetails`, `CheckoutSessionPaymentMethodOptionsOptions`, `CheckoutSessionPaymentMethodOptions`, `ConfirmationTokenPaymentMethodDataOptions`, `ConfirmationTokenPaymentMethodPreview`, `MandatePaymentMethodDetails`, `PaymentIntentPaymentMethodDataOptions`, `PaymentIntentPaymentMethodOptionsOptions`, `PaymentIntentPaymentMethodOptions`, `PaymentMethodCreateOptions`, `PaymentMethod`, `SetupAttemptPaymentMethodDetails`, and `SetupIntentPaymentMethodDataOptions`
  * Add support for `NaverPay` on `ChargePaymentMethodDetails`, `CheckoutSessionPaymentMethodOptionsOptions`, `CheckoutSessionPaymentMethodOptions`, `ConfirmationTokenPaymentMethodDataOptions`, `ConfirmationTokenPaymentMethodPreview`, `PaymentIntentPaymentMethodDataOptions`, `PaymentIntentPaymentMethodOptionsOptions`, `PaymentIntentPaymentMethodOptions`, `PaymentMethodCreateOptions`, `PaymentMethodUpdateOptions`, `PaymentMethod`, and `SetupIntentPaymentMethodDataOptions`
  * Add support for `Payco` and `SamsungPay` on `ChargePaymentMethodDetails`, `CheckoutSessionPaymentMethodOptionsOptions`, `CheckoutSessionPaymentMethodOptions`, `ConfirmationTokenPaymentMethodDataOptions`, `ConfirmationTokenPaymentMethodPreview`, `PaymentIntentPaymentMethodDataOptions`, `PaymentIntentPaymentMethodOptionsOptions`, `PaymentIntentPaymentMethodOptions`, `PaymentMethodCreateOptions`, `PaymentMethod`, and `SetupIntentPaymentMethodDataOptions`
  * Add support for `EnhancedEvidence` on `DisputeEvidenceOptions` and `DisputeEvidence`
  * Add support for `EnhancedEligibilityTypes` on `Dispute`
  * Add support for `EnhancedEligibility` on `DisputeEvidenceDetails`
  * Add support for `Metadata` on `Forwarding.RequestCreateOptions` and `ForwardingRequest`
  * Add support for `AutomaticallyFinalizesAt` on `InvoiceCreateOptions` and `InvoiceUpdateOptions`
  * Add support for `AmazonPay` on `PaymentMethodDomain`
  * Add support for `FlatAmount` and `RateType` on `TaxCalculationTaxBreakdownTaxRateDetails` and `TaxRate`
  * Add support for `By`, `Cr`, `Ec`, `Ma`, `Md`, `Rs`, `Ru`, `Tz`, and `Uz` on `TaxRegistrationCountryOptionsOptions` and `TaxRegistrationCountryOptions`
  * Add support for `Pln` on `TerminalConfigurationTippingOptions` and `TerminalConfigurationTipping`

## <a id="46-2-2"></a>46.2.2 - 2024-10-29
* [#3010](https://github.com/stripe/stripe-dotnet/pull/3010) Update webhook API version validation <!-- .hark/changes/2024-10-24_jar_update-webhook-api.change.md -->
  - Update webhook event processing to accept events from any API version within the supported major release

## <a id="46-2-1"></a>46.2.1 - 2024-10-18
* [#3003](https://github.com/stripe/stripe-dotnet/pull/3003) Cleaned up examples and added documentation <!-- .hark/changes/2024-10-11_jar_cleaned-up-examples.change.md -->
* [#3007](https://github.com/stripe/stripe-dotnet/pull/3007) Fixes ApiRequestorAdapter requests with BaseAddress other than Api <!-- .hark/changes/2024-10-17_jar_fixes-apirequestor-requests.change.md -->
  - fixes bug where OAuthTokenService created without an explicit StripeClient accesses the wrong base url
* [#3008](https://github.com/stripe/stripe-dotnet/pull/3008) update object tags for meter-related classes <!-- .hark/changes/2024-10-18_xavdid_update-object-tags.change.md -->
  - fixes a bug where the `object` property of the `MeterEvent`, `MeterEventAdjustment`, and `MeterEventSession` didn't match the server.

## <a id="46-2-0"></a>46.2.0 - 2024-10-09
* [#3002](https://github.com/stripe/stripe-dotnet/pull/3002) Add ConfigureAwait calls to async calls that are awaited <!-- .hark/changes/2024-10-09_jar_add-configureawa-calls.change.md -->
  * Fixes issue [#2998](https://github.com/stripe/stripe-dotnet/issues/2998) that was introduced in v46

## <a id="46-1-0"></a>46.1.0 - 2024-10-03
* [#2992](https://github.com/stripe/stripe-dotnet/pull/2992) Remove special case Newtonsoft v12 for .net8.0 <!-- .hark/changes/2024-10-03_jar_remove-special-case.change.md -->
* [#2995](https://github.com/stripe/stripe-dotnet/pull/2995) Update the class for `ThinEvent` to include `Livemode ` and `Reason` <!-- .hark/changes/2024-10-03_jar_update-class-thinevent.change.md -->
* [#2993](https://github.com/stripe/stripe-dotnet/pull/2993) Update generated code <!-- .hark/changes/2024-10-03_stripe-openapi_update-generated-code.change.md -->
  * Remove the support for resource `Margin` that was accidentally made public in the last release

## <a id="46-0-0"></a>46.0.0 - 2024-10-01
* [#2980](https://github.com/stripe/stripe-dotnet/pull/2980) Support for APIs in the new API version 2024-09-30.acacia <!-- .hark/changes/2024-10-01_ramya_support-apis-new.change.md -->

  This release changes the pinned API version to `2024-09-30.acacia`. Please read the [API Changelog](https://docs.stripe.com/changelog/acacia#2024-09-30.acacia) and carefully review the API changes before upgrading.

  ### ⚠️ Breaking changes due to changes in the API

  * Rename `UsageThresholdConfig` to `UsageThreshold` on `Billing.Alert` and `Billing.AlertCreateOptions`
  * Remove support for `Filter` on `Billing.Alert` and `BillingAlert.AlertCreateOptions `. Use the filters on the `UsageThreshold` instead
  * Remove support for `CustomerConsentCollected` on `Terminal.ReaderProcessSetupIntentOptions`

  ### ⚠️ Other Breaking changes in the SDK

  Refer to our [migration guide for v46](https://github.com/stripe/stripe-dotnet/wiki/Migration-guide-for-v46) for a list of backwards incompatible changes in this release.  Here is a summary of things to watch out for:

  * [Remove obsolete properties and methods](https://github.com/stripe/stripe-dotnet/wiki/Migration-guide-for-v46#removals) from `Service` and `ServiceNested` base classes including `CreateEntity` and other `*Entity` and `*EntityAsync` methods, `BasePath`, and `BaseUrl`
  * [Rename `Stripe.Event` to `Stripe.EventTypes`](https://github.com/stripe/stripe-dotnet/wiki/Migration-guide-for-v46#renaming-stripeevents-to-stripeeventtypes). This class contains constants for event type strings.
  * For more predictable naming of child services and their corresponding Options classes:
      * [Rename child service classes](https://github.com/stripe/stripe-dotnet/wiki/Migration-guide-for-v46#renaming-child-services) to have the parent service's name as a prefix, e.g. `CapabilityService` is now `AccountCapabilityService`, and rename associated Options classes to match. This makes the classes more discoverable and the relationship between parent and child more clear
      * [Rename Options classes for child services](https://github.com/stripe/stripe-dotnet/wiki/Migration-guide-for-v46#renaming-options-classes) so that the name of the service or resource (e.g. `CustomerFundingInstructions`) comes before the verb (e.g. `Create`, `List`).
  * [Nested child service methods have been separated into separate services](https://github.com/stripe/stripe-dotnet/wiki/Migration-guide-for-v46#separating-child-service-methods-into-new-services). These child services were previously represented as special methods within a parent service.
  * `Newtonsoft.Json` dependency has been upgraded for all .NET target runtimes. This is potentially a breaking change if you also depend on `Newtonsoft.Json` directly from your application. To migrate, please upgrade the version of Newtonsoft.Json your application depends on.  If you have runtime conflicts with another library dependency, you can use `<bindingRedirect>` to specify which version .NET should load (see https://stackoverflow.com/a/51053646 and https://learn.microsoft.com/en-us/dotnet/framework/configure-apps/file-schema/runtime/bindingredirect-element)

  ### Additions

  * Add support for `UsageThreshold` on `Billing.AlertCreateOptions` and `BillingAlert`
  * Add support for `CustomUnitAmount` on `ProductDefaultPriceDataOptions`
  * Add support for `AllowRedisplay` on `Terminal.ReaderProcessSetupIntentOptions` and `TerminalReaderProcessConfigOptions`
  * Add support for new Usage Billing APIs `Billing.MeterEvent`, `Billing.MeterEventAdjustments`, `Billing.MeterEventSession`, `Billing.MeterEventStream` and the new Events API `Core.Events` under the [v2 namespace ](https://docs.corp.stripe.com/api-v2-overview)
  * Add method `ParseThinEvent()` on the `StripeClient` class to parse [thin events](https://docs.corp.stripe.com/event-destinations#events-overview).
  * Add methods [RawRequestAsync()](https://github.com/stripe/stripe-dotnet/tree/master?tab=readme-ov-file#custom-requests) on the `StripeClient` class that takes a HTTP method type, url and relevant parameters to make requests to the Stripe API that are not yet supported in the SDK.

  #### StripeClient

  Add access to services to StripeClient under `V1` and `V2` property accessors, so that instead of
  ```csharp
  StripeConfiguration.ApiKey = apiKey;
  var svc = new CustomerService();
  svc.Get(customerId);
  ```
  you can write:
  ```csharp
  var client = new StripeClient(apiKey);
  client.V1.Customers.Get(customerId)
  ```
  This supports a move towards a services-based client pattern where a `StripeClient` instance consolidates configuration and service access. This enables you simultaneously use multiple clients with different configuration options (such as API keys), and makes it much easier to discover what services are available by inspecting the V1 and V2 properties (either manually or via your code editors auto-completion).

## <a id="45-15-0"></a>45.15.0 - 2024-10-01
This release changes the pinned API version to `2024-09-30.acacia`.

## <a id="45-14-0"></a>45.14.0 - 2024-09-18
* [#2969](https://github.com/stripe/stripe-dotnet/pull/2969) Update generated code <!-- .hark/changes/2024-09-18_stripe-openapi_update-generated-code.change.md -->
  * Add support for `PayerDetails` on `ChargePaymentMethodDetailsKlarna`
  * Add support for `AmazonPay` on `DisputePaymentMethodDetails`
  * Add support for `AutomaticallyFinalizesAt` on `Invoice`
  * Add support for `StateSalesTax` on `TaxRegistrationCountryOptionsUsOptions` and `TaxRegistrationCountryOptionsUs`

## <a id="45-13-0"></a>45.13.0 - 2024-09-13
* [#2962](https://github.com/stripe/stripe-dotnet/pull/2962) Update generated code <!-- .hark/changes/2024-09-13_stripe-openapi_update-generated-code.change.md -->
  * Add support for new resource `InvoiceRenderingTemplate`
  * Add support for `Archive`, `Get`, `List`, and `Unarchive` methods on resource `InvoiceRenderingTemplate`
  * Add support for `Required` on `CheckoutSessionTaxIdCollectionOptions`, `CheckoutSessionTaxIdCollection`, `PaymentLinkTaxIdCollectionOptions`, and `PaymentLinkTaxIdCollection`
  * Add support for `Template` on `CustomerInvoiceSettingsRenderingOptionsOptions`, `CustomerInvoiceSettingsRenderingOptions`, `InvoiceRenderingOptions`, and `InvoiceRendering`
  * Add support for `TemplateVersion` on `InvoiceRenderingOptions` and `InvoiceRendering`

## <a id="45-12-0"></a>45.12.0 - 2024-09-13
* [#2963](https://github.com/stripe/stripe-dotnet/pull/2963) Add .editorconfig file with minimal change to align with StypeCopAnalyzer <!-- .hark/changes/2024-09-06_jar_add-editorconfig-file.change.md -->
* [#2965](https://github.com/stripe/stripe-dotnet/pull/2965) Stop using deprecated versions of actions <!-- .hark/changes/2024-09-13_helenye_stop-using-deprecated.change.md -->
* [#2968](https://github.com/stripe/stripe-dotnet/pull/2968) Update upload artifact version in GH actions <!-- .hark/changes/2024-09-13_helenye_update-upload-artifact.change.md -->

## <a id="45-11-0"></a>45.11.0 - 2024-09-05
* [#2952](https://github.com/stripe/stripe-dotnet/pull/2952) Update generated code <!-- .hark/changes/2024-09-05_stripe-openapi_update-generated-code.change.md -->
  * Add support for `SubscriptionItem` and `Subscription` on `BillingAlertFilterOptions`

## <a id="45-10-0"></a>45.10.0 - 2024-08-29
* [#2957](https://github.com/stripe/stripe-dotnet/pull/2957) Generate SDK for OpenAPI spec version 1230 <!-- .hark/changes/2024-08-29_ramya_generate-sdk-openapi.change.md -->
  * Add support for `StatusDetails` on `TestHelpersTestClock`
  * Added new const `IssuingRegulatoryReporting` with value `issuing_regulatory_reporting` to be used as a FilePurpose

## <a id="45-9-0"></a>45.9.0 - 2024-08-23
* [#2955](https://github.com/stripe/stripe-dotnet/pull/2955) urlencode ids in url paths <!-- .hark/changes/2024-08-23_xavdid_urlencode-ids-url.change.md -->
  - id strings passed to service methods (like `PaymentMethodService.Get("...")`) are now correctly URL Encoded. This is an important update if you pass user inupt into any of those methods

## <a id="45-8-0"></a>45.8.0 - 2024-08-15
* [#2950](https://github.com/stripe/stripe-dotnet/pull/2950) Update beta readme to not use a concrete version <!-- .hark/changes/2024-08-15_helenye_update-beta-readme.change.md -->
* [#2949](https://github.com/stripe/stripe-dotnet/pull/2949) Update generated code <!-- .hark/changes/2024-08-15_stripe-openapi_update-generated-code.change.md -->
  * Add support for `AuthorizationCode` on `ChargePaymentMethodDetailsCard`
  * Add support for `Wallet` on `ChargePaymentMethodDetailsCardPresent`, `ConfirmationTokenPaymentMethodPreviewCardGeneratedFromPaymentMethodDetailsCardPresent`, `ConfirmationTokenPaymentMethodPreviewCardPresent`, `PaymentMethodCardGeneratedFromPaymentMethodDetailsCardPresent`, and `PaymentMethodCardPresent`
  * Add support for `MandateOptions` on `PaymentIntentPaymentMethodOptionsBacsDebitOptions` and `PaymentIntentPaymentMethodOptionsBacsDebit`
  * Add support for `BacsDebit` on `SetupIntentPaymentMethodOptionsOptions` and `SetupIntentPaymentMethodOptions`
  * Add support for `Chips` on `TreasuryOutboundPaymentTrackingDetailsUsDomesticWireOptions`, `TreasuryOutboundPaymentTrackingDetailsUsDomesticWire`, `TreasuryOutboundTransferTrackingDetailsUsDomesticWireOptions`, and `TreasuryOutboundTransferTrackingDetailsUsDomesticWire`

## <a id="45-7-0"></a>45.7.0 - 2024-08-08
* [#2946](https://github.com/stripe/stripe-dotnet/pull/2946) Update generated code <!-- .hark/changes/2024-08-08_stripe-openapi_update-generated-code.change.md -->
  * Add support for `Activate`, `Archive`, `Create`, `Deactivate`, `Get`, and `List` methods on resource `Billing.Alert`
  * Add support for `Get` method on resource `Tax.Calculation`
  * Add support for `Type` on `ChargePaymentMethodDetailsCardPresentOffline`, `ConfirmationTokenPaymentMethodPreviewCardGeneratedFromPaymentMethodDetailsCardPresentOffline`, `PaymentMethodCardGeneratedFromPaymentMethodDetailsCardPresentOffline`, and `SetupAttemptPaymentMethodDetailsCardPresentOffline`
  * Add support for `Offline` on `ConfirmationTokenPaymentMethodPreviewCardPresent` and `PaymentMethodCardPresent`
  * Add support for `RelatedCustomer` on `Identity.VerificationSessionCreateOptions`, `Identity.VerificationSessionListOptions`, and `IdentityVerificationSession`

## <a id="45-6-0"></a>45.6.0 - 2024-08-01
* ⚠️ [#2944](https://github.com/stripe/stripe-dotnet/pull/2944) Update generated code <!-- .hark/changes/2024-08-01_stripe-openapi_update-generated-code.change.md -->
  * Add support for new resources `Billing.AlertTriggered` and `Billing.Alert`
  * ⚠️ Remove support for `AuthorizationCode` on `ChargePaymentMethodDetailsCard`. This was accidentally released last week.

## <a id="45-5-0"></a>45.5.0 - 2024-07-25
* [#2943](https://github.com/stripe/stripe-dotnet/pull/2943) Update generated code <!-- .hark/changes/2024-07-25_stripe-openapi_update-generated-code.change.md -->
  * Add support for `TaxRegistrations` and `TaxSettings` on `AccountSessionComponentsOptions` and `AccountSessionComponents`
* [#2942](https://github.com/stripe/stripe-dotnet/pull/2942) Update generated code <!-- .hark/changes/2024-07-25_stripe-openapi_update-generated-code2.change.md -->
  * Add support for `Update` method on resource `Checkout.Session`
  * Add support for `TransactionId` on `ChargePaymentMethodDetailsAffirm`
  * Add support for `BuyerId` on `ChargePaymentMethodDetailsBlik`
  * Add support for `AuthorizationCode` on `ChargePaymentMethodDetailsCard`
  * Add support for `BrandProduct` on `ChargePaymentMethodDetailsCardPresent`, `ConfirmationTokenPaymentMethodPreviewCardGeneratedFromPaymentMethodDetailsCardPresent`, `ConfirmationTokenPaymentMethodPreviewCardPresent`, `PaymentMethodCardGeneratedFromPaymentMethodDetailsCardPresent`, and `PaymentMethodCardPresent`
  * Add support for `NetworkTransactionId` on `ChargePaymentMethodDetailsCardPresent`, `ChargePaymentMethodDetailsInteracPresent`, `ConfirmationTokenPaymentMethodPreviewCardGeneratedFromPaymentMethodDetailsCardPresent`, and `PaymentMethodCardGeneratedFromPaymentMethodDetailsCardPresent`
  * Add support for `CaseType` on `DisputePaymentMethodDetailsCard`
  * Add support for `Twint` on `PaymentMethodConfigurationCreateOptions`, `PaymentMethodConfigurationUpdateOptions`, and `PaymentMethodConfiguration`

## <a id="45-4-0"></a>45.4.0 - 2024-07-18
* [#2940](https://github.com/stripe/stripe-dotnet/pull/2940) Update generated code <!-- .hark/changes/2024-07-18_stripe-openapi_update-generated-code.change.md -->
  * Add support for `Customer` on `ConfirmationTokenPaymentMethodPreview`

## <a id="45-3-0"></a>45.3.0 - 2024-07-11
* [#2939](https://github.com/stripe/stripe-dotnet/pull/2939) Update generated code <!-- .hark/changes/2024-07-11_stripe-openapi_update-generated-code.change.md -->
  * Add support for `PaymentMethodOptions` on `ConfirmationToken`
  * Add support for `PaymentElement` on `CustomerSessionComponentsOptions` and `CustomerSessionComponents`
  * Add support for `AddressValidation` on `IssuingCardShippingOptions` and `IssuingCardShipping`
  * Add support for `Shipping` on `Issuing.CardUpdateOptions`

## <a id="45-2-0"></a>45.2.0 - 2024-07-05
* [#2932](https://github.com/stripe/stripe-dotnet/pull/2932) Update generated code <!-- .hark/changes/2024-07-05_stripe-openapi_update-generated-code.change.md -->
  * Add support for `AddLines`, `RemoveLines`, and `UpdateLines` methods on resource `Invoice`
  * Add support for `PostedAt` on `Tax.TransactionCreateFromCalculationOptions` and `TaxTransaction`

## <a id="45-1-0"></a>45.1.0 - 2024-06-27
* [#2931](https://github.com/stripe/stripe-dotnet/pull/2931) Update generated code <!-- .hark/changes/2024-06-27_stripe-openapi_update-generated-code.change.md -->
  * Add support for `Filters` on `CheckoutSessionPaymentMethodOptionsUsBankAccountFinancialConnections`, `InvoicePaymentSettingsPaymentMethodOptionsUsBankAccountFinancialConnectionsOptions`, `InvoicePaymentSettingsPaymentMethodOptionsUsBankAccountFinancialConnections`, `PaymentIntentPaymentMethodOptionsUsBankAccountFinancialConnectionsOptions`, `PaymentIntentPaymentMethodOptionsUsBankAccountFinancialConnections`, `SetupIntentPaymentMethodOptionsUsBankAccountFinancialConnectionsOptions`, `SetupIntentPaymentMethodOptionsUsBankAccountFinancialConnections`, `SubscriptionPaymentSettingsPaymentMethodOptionsUsBankAccountFinancialConnectionsOptions`, and `SubscriptionPaymentSettingsPaymentMethodOptionsUsBankAccountFinancialConnections`
  * Add support for `EmailType` on `CreditNoteCreateOptions`, `CreditNotePreviewLinesOptions`, and `CreditNotePreviewOptions`
  * Add support for `AccountSubcategories` on `FinancialConnectionsSessionFiltersOptions` and `FinancialConnectionsSessionFilters`
  * Add support for `RebootWindow` on `Terminal.ConfigurationCreateOptions`, `Terminal.ConfigurationUpdateOptions`, and `TerminalConfiguration`

## <a id="45-0-0"></a>45.0.0 - 2024-06-24
This release changes the pinned API version to `2024-06-20`.

* [#2929](https://github.com/stripe/stripe-dotnet/pull/2929) Update generated code <!-- .hark/changes/2024-06-24_stripe-openapi_update-generated-code.change.md -->

  This release changes the pinned API version to 2024-06-20. Please read the [API Changelog](https://docs.stripe.com/changelog/2024-06-20) and carefully review the API changes before upgrading.

  ### ⚠️ Breaking changes

    * Remove the unused resource `PlatformTaxFee`
    * Rename `VolumeDecimal` to `QuantityDecimal` on `IssuingAuthorizationPurchaseDetailsFuelOptions`, `IssuingTransactionPurchaseDetailsFuelOptions`, and `IssuingTransactionPurchaseDetailsFuel`

  ### Additions

  * Add support for `FinalizeAmount` test helper method on resource `Issuing.Authorization`
  * Add support for new values `platform_disabled`, `paused.inactivity` and `other` on enums `CapabilityRequirements.DisabledReason` and `CapabilityFutureRequirements.DisabledReason`
  * Add support for `Fleet` on `Issuing.TestHelpersAuthorizationCreateOptions`, `IssuingAuthorizationPurchaseDetailsOptions`, `IssuingAuthorization`, `IssuingTransactionPurchaseDetailsOptions`, and `IssuingTransactionPurchaseDetails`
  * Add support for `Fuel` on `Issuing.TestHelpersAuthorizationCreateOptions` and `IssuingAuthorization`
  * Add support for `IndustryProductCode` and `QuantityDecimal` on `IssuingAuthorizationPurchaseDetailsFuelOptions`, `IssuingTransactionPurchaseDetailsFuelOptions`, and `IssuingTransactionPurchaseDetailsFuel`

## <a id="44-13-0"></a>44.13.0 - 2024-06-17
* [#2927](https://github.com/stripe/stripe-dotnet/pull/2927) Update generated code <!-- .hark/changes/2024-06-17_stripe-openapi_update-generated-code.change.md -->
  * Add support for `TaxIdCollection` on `PaymentLinkUpdateOptions`

## <a id="44-12-0"></a>44.12.0 - 2024-06-13
* [#2922](https://github.com/stripe/stripe-dotnet/pull/2922) Update generated code <!-- .hark/changes/2024-06-13_stripe-openapi_update-generated-code.change.md -->
  * Add support for `MultibancoPayments` and `TwintPayments` on `AccountCapabilitiesOptions` and `AccountCapabilities`
  * Add support for `Twint` on `ChargePaymentMethodDetails`, `ConfirmationTokenPaymentMethodDataOptions`, `ConfirmationTokenPaymentMethodPreview`, `PaymentIntentPaymentMethodDataOptions`, `PaymentIntentPaymentMethodOptionsOptions`, `PaymentIntentPaymentMethodOptions`, `PaymentMethodCreateOptions`, `PaymentMethod`, and `SetupIntentPaymentMethodDataOptions`
  * Add support for `Multibanco` on `CheckoutSessionPaymentMethodOptionsOptions`, `CheckoutSessionPaymentMethodOptions`, `ConfirmationTokenPaymentMethodDataOptions`, `ConfirmationTokenPaymentMethodPreview`, `PaymentIntentPaymentMethodDataOptions`, `PaymentIntentPaymentMethodOptionsOptions`, `PaymentIntentPaymentMethodOptions`, `PaymentMethodConfigurationCreateOptions`, `PaymentMethodConfigurationUpdateOptions`, `PaymentMethodConfiguration`, `PaymentMethodCreateOptions`, `PaymentMethod`, `RefundDestinationDetails`, and `SetupIntentPaymentMethodDataOptions`
  * Add support for `MultibancoDisplayDetails` on `PaymentIntentNextAction`
  * Add support for `InvoiceSettings` on `Subscription`

## <a id="44-11-0"></a>44.11.0 - 2024-06-06
* [#2921](https://github.com/stripe/stripe-dotnet/pull/2921) Update generated code <!-- .hark/changes/2024-06-06_stripe-openapi_update-generated-code.change.md -->
  * Add support for `GbBankTransferPayments`, `JpBankTransferPayments`, `MxBankTransferPayments`, `SepaBankTransferPayments`, and `UsBankTransferPayments` on `AccountCapabilitiesOptions` and `AccountCapabilities`

## <a id="44-10-0"></a>44.10.0 - 2024-05-30
* [#2919](https://github.com/stripe/stripe-dotnet/pull/2919) Add missing information for InvoiceTaxAmount <!-- .hark/changes/2024-05-29_ramya_add-missing-information.change.md -->
  * Add missing information for `TaxableAmount` and `TaxabilityReason` on `InvoiceTaxAmount`. Fixes [#2918](https://github.com/stripe/stripe-dotnet/issues/2918)
* [#2916](https://github.com/stripe/stripe-dotnet/pull/2916) Update generated code <!-- .hark/changes/2024-05-30_stripe-openapi_update-generated-code.change.md -->
  * Add support for `DefaultValue` on `CheckoutSessionCustomFieldsDropdownOptions`, `CheckoutSessionCustomFieldsDropdown`, `CheckoutSessionCustomFieldsNumericOptions`, `CheckoutSessionCustomFieldsNumeric`, `CheckoutSessionCustomFieldsTextOptions`, and `CheckoutSessionCustomFieldsText`
  * Add support for `GeneratedFrom` on `ConfirmationTokenPaymentMethodPreviewCard` and `PaymentMethodCard`

## <a id="44-9-0"></a>44.9.0 - 2024-05-23
* [#2913](https://github.com/stripe/stripe-dotnet/pull/2913) Update generated code <!-- .hark/changes/2024-05-23_stripe-openapi_update-generated-code.change.md -->
  * Add support for `ExternalAccountCollection` on `AccountSessionComponentsBalancesFeaturesOptions`, `AccountSessionComponentsBalancesFeatures`, `AccountSessionComponentsPayoutsFeaturesOptions`, and `AccountSessionComponentsPayoutsFeatures`
  * Add support for `PaymentMethodRemove` on `CheckoutSessionSavedPaymentMethodOptions`

## <a id="44-8-0"></a>44.8.0 - 2024-05-16
* [#2909](https://github.com/stripe/stripe-dotnet/pull/2909) Update generated code <!-- .hark/changes/2024-05-16_stripe-openapi_update-generated-code.change.md -->
  * Add support for `FeeSource` on `ApplicationFee`
  * Add support for `NetAvailable` on `BalanceInstantAvailable`
  * Add support for `PreferredLocales` on `ChargePaymentMethodDetailsCardPresent`, `ConfirmationTokenPaymentMethodPreviewCardPresent`, and `PaymentMethodCardPresent`
  * Add support for `Klarna` on `DisputePaymentMethodDetails`
  * Add support for `Archived` and `LookupKey` on `Entitlements.FeatureListOptions`
  * Add support for `NoValidAuthorization` on `IssuingDisputeEvidenceOptions` and `IssuingDisputeEvidence`
  * Add support for `LossReason` on `IssuingDispute`
  * Add support for `Routing` on `PaymentIntentPaymentMethodOptionsCardPresentOptions` and `PaymentIntentPaymentMethodOptionsCardPresent`
  * Add support for `ApplicationFeeAmount` and `ApplicationFee` on `Payout`
  * Add support for `StripeS700` on `Terminal.ConfigurationCreateOptions`, `Terminal.ConfigurationUpdateOptions`, and `TerminalConfiguration`

## <a id="44-7-0"></a>44.7.0 - 2024-05-09
* [#2907](https://github.com/stripe/stripe-dotnet/pull/2907) Update generated code <!-- .hark/changes/2024-05-09_stripe-openapi_update-generated-code.change.md -->
  * Remove support for `PendingInvoiceItemsBehavior` on `SubscriptionCreateOptions` that was prematurely added in the previous release on the same day

## <a id="44-6-0"></a>44.6.0 - 2024-05-09
* [#2906](https://github.com/stripe/stripe-dotnet/pull/2906) Update generated code <!-- .hark/changes/2024-05-09_stripe-openapi_update-generated-code2.change.md -->
  * Add support for `Update` test helper method on resources `Treasury.OutboundPayment` and `Treasury.OutboundTransfer`
  * Add support for `AllowRedisplay` on `ConfirmationTokenPaymentMethodPreview` and `PaymentMethod`
  * Change type of `EntitlementsFeatureMetadataOptions` from `map(string: string)` to `emptyable(map(string: string))`
  * Add support for `PreviewMode` on `InvoiceCreatePreviewOptions`, `InvoiceUpcomingLinesOptions`, and `InvoiceUpcomingOptions`
  * Add support for `TrackingDetails` on `TreasuryOutboundPayment` and `TreasuryOutboundTransfer`

## <a id="44-5-0"></a>44.5.0 - 2024-05-02
* [#2904](https://github.com/stripe/stripe-dotnet/pull/2904) Add config for dotnet8.0 <!-- .hark/changes/2024-05-02_helenye_add-config-dotnet8.change.md -->
* [#2903](https://github.com/stripe/stripe-dotnet/pull/2903) Fix clientId getter <!-- .hark/changes/2024-05-02_helenye_fix-clientid-getter.change.md -->
* [#2900](https://github.com/stripe/stripe-dotnet/pull/2900) Update generated code <!-- .hark/changes/2024-05-02_stripe-openapi_update-generated-code.change.md -->
  * Add support for `Paypal` on `DisputePaymentMethodDetails`
  * Change type of `DisputePaymentMethodDetailsType` from `literal('card')` to `enum('card'|'paypal')`
  * Add support for `PaymentMethodTypes` on `PaymentIntentConfirmOptions`
  * Add support for `ShipFromDetails` on `Tax.CalculationCreateOptions`, `TaxCalculation`, and `TaxTransaction`
  * Add support for `Bh`, `Eg`, `Ge`, `Ke`, `Kz`, `Ng`, and `Om` on `TaxRegistrationCountryOptionsOptions` and `TaxRegistrationCountryOptions`

## <a id="44-4-0"></a>44.4.0 - 2024-04-25
* [#2897](https://github.com/stripe/stripe-dotnet/pull/2897) Update generated code <!-- .hark/changes/2024-04-25_stripe-openapi_update-generated-code.change.md -->
  * Add support for `SetupFutureUsage` on `CheckoutSessionPaymentMethodOptionsAmazonPay`, `CheckoutSessionPaymentMethodOptionsRevolutPay`, `PaymentIntentPaymentMethodOptionsAmazonPay`, and `PaymentIntentPaymentMethodOptionsRevolutPay`
  * Change type of `EntitlementsActiveEntitlementFeature` from `string` to `expandable($Entitlements.Feature)`
  * Remove support for inadvertently released identity verification features `Email` and `Phone` on `IdentityVerificationSessionOptionsOptions`
  * Add support for `AmazonPay` and `RevolutPay` on `MandatePaymentMethodDetails` and `SetupAttemptPaymentMethodDetails`
  * Add support for `EndingBefore`, `Limit`, and `StartingAfter` on `PaymentMethodConfigurationListOptions`
  * Add support for `Mobilepay` on `PaymentMethodConfigurationCreateOptions`, `PaymentMethodConfigurationUpdateOptions`, and `PaymentMethodConfiguration`

## <a id="44-3-0"></a>44.3.0 - 2024-04-18
* [#2894](https://github.com/stripe/stripe-dotnet/pull/2894) Update generated code <!-- .hark/changes/2024-04-18_stripe-openapi_update-generated-code.change.md -->
  * Add support for `CreatePreview` method on resource `Invoice`
  * Add support for `PaymentMethodData` on `Checkout.SessionCreateOptions`
  * Add support for `SavedPaymentMethodOptions` on `Checkout.SessionCreateOptions` and `CheckoutSession`
  * Add support for `Mobilepay` on `CheckoutSessionPaymentMethodOptionsOptions` and `CheckoutSessionPaymentMethodOptions`
  * Add support for `AllowRedisplay` on `ConfirmationTokenPaymentMethodDataOptions`, `CustomerListPaymentMethodsOptions`, `PaymentIntentPaymentMethodDataOptions`, `PaymentMethodCreateOptions`, `PaymentMethodUpdateOptions`, and `SetupIntentPaymentMethodDataOptions`
  * Add support for `ScheduleDetails` and `SubscriptionDetails` on `InvoiceUpcomingLinesOptions` and `InvoiceUpcomingOptions`

## <a id="44-2-0"></a>44.2.0 - 2024-04-16
* [#2892](https://github.com/stripe/stripe-dotnet/pull/2892) Add sections to StripeTypeRegistry <!-- .hark/changes/2024-04-12_richardm_add-sections-stripetypere.change.md -->
* [#2891](https://github.com/stripe/stripe-dotnet/pull/2891) Update generated code <!-- .hark/changes/2024-04-16_stripe-openapi_update-generated-code.change.md -->
  * Add support for new resource `Entitlements.ActiveEntitlementSummary`
  * Add support for `Balances` and `PayoutsList` on `AccountSessionComponentsOptions` and `AccountSessionComponents`
  * Remove support for `Config` on `Forwarding.RequestCreateOptions` and `ForwardingRequest`. This field is no longer used by the Forwarding Request API.
  * Add support for `CaptureMethod` on `PaymentIntentPaymentMethodOptionsRevolutPayOptions` and `PaymentIntentPaymentMethodOptionsRevolutPay`
  * Add support for `Swish` on `PaymentMethodConfigurationCreateOptions`, `PaymentMethodConfigurationUpdateOptions`, and `PaymentMethodConfiguration`

## <a id="44-1-0"></a>44.1.0 - 2024-04-11
* [#2889](https://github.com/stripe/stripe-dotnet/pull/2889) Update generated code <!-- .hark/changes/2024-04-11_stripe-openapi_update-generated-code.change.md -->
  * Add support for `AccountManagement` and `NotificationBanner` on `AccountSessionComponentsOptions` and `AccountSessionComponents`
  * Add support for `ExternalAccountCollection` on `AccountSessionComponentsAccountOnboardingFeaturesOptions` and `AccountSessionComponentsAccountOnboardingFeatures`
  * Change type of `BillingMeterEventAdjustmentCancel` from `BillingMeterResourceBillingMeterEventAdjustmentCancel` to `nullable(BillingMeterResourceBillingMeterEventAdjustmentCancel)`
  * Add support for `AmazonPay` on `ChargePaymentMethodDetails`, `CheckoutSessionPaymentMethodOptionsOptions`, `CheckoutSessionPaymentMethodOptions`, `ConfirmationTokenPaymentMethodDataOptions`, `ConfirmationTokenPaymentMethodPreview`, `PaymentIntentPaymentMethodDataOptions`, `PaymentIntentPaymentMethodOptionsOptions`, `PaymentIntentPaymentMethodOptions`, `PaymentMethodConfigurationCreateOptions`, `PaymentMethodConfigurationUpdateOptions`, `PaymentMethodConfiguration`, `PaymentMethodCreateOptions`, `PaymentMethod`, `RefundDestinationDetails`, `SetupIntentPaymentMethodDataOptions`, `SetupIntentPaymentMethodOptionsOptions`, and `SetupIntentPaymentMethodOptions`
  * Add support for `NextRefreshAvailableAt` on `FinancialConnectionsAccountOwnershipRefresh`

## <a id="44-0-0"></a>44.0.0 - 2024-04-10
This release changes the pinned API version to `2024-04-10`.

* [#2884](https://github.com/stripe/stripe-dotnet/pull/2884) Update generated code <!-- .hark/changes/2024-04-10_ramya_update-generated-code.change.md -->
  * This release changes the pinned API version to `2024-04-10`. Please read the [API Changelog](https://docs.stripe.com/changelog/2024-04-10) and carefully review the API changes before upgrading.

  ### ⚠️ Breaking changes

  * Change the property `Amount` on `SourceTransaction` to not be nullable
  * Remove the below unused classes
      * `InvoiceLineItemAutomaticTaxOptions`
      * `InvoiceLineItemCustomerDetailsOptions`
      * `InvoiceLineItemCustomerDetailsTaxIdOptions`
      * `InvoiceLineItemCustomerDetailsTaxOptions`
  * Change the type of the below date fields from `long` to `DateTime`
      * `AccountSettingsCardIssuingTosAcceptance.Date`
      * `AccountSettingsTreasuryTosAcceptance.Date`
      * `PaymentIntentNextActionPixDisplayQrCode.ExpiresAt`
      * `PaymentIntentPaymentMethodOptionsPix.ExpiresAt`
      * `CalculationCreateOptions.TaxDate`
  * Rename `Features` to `MarketingFeatures` on `ProductCreateOptions`, `ProductUpdateOptions`, and `Product`.

  #### ⚠️ Removal of enum values, properties and events that are no longer part of the publicly documented Stripe API
   * Remove `BillingPortal.ConfigurationFeatures.SubscriptionPause` and `BillingPortal.ConfigurationFeaturesOptions.SubscriptionPause` as the feature to pause subscription on the portal has been deprecated.
   * Remove the below deprecated events from `Event.Type`, `WebhookEndpointCreateOptions.EnabledEvents`, `WebhookEndpointUpdateOptions.EnabledEvents` and the constants in `Events`
     * `invoiceitem.updated`
     * `order.created`
     * `recipient.created`
     * `recipient.deleted`
     * `recipient.updated`
     * `sku.created`
     * `sku.deleted`
     * `sku.updated`
   * Remove the support for the below deprecated values in `BalanceTransaction.Type`
      * `obligation_inbound`
      * `obligation_payout`
      * `obligation_payout_failure`
      * `obligation_reversal_outbound`
   * Remove the support for `various` in `Climate.Supplier.RemovalPathway`
   * Remove support for `id_bank_transfer`, `multibanco`, `netbanking`, `pay_by_bank`, and `upi` on `PaymentMethodConfiguration` by removing the below classes
     * `PaymentMethodConfigurationIdBankTransfer`
     * `PaymentMethodConfigurationMultibanco`
     * `PaymentMethodConfigurationNetbanking`
     * `PaymentMethodConfigurationPayByBank`
     * `PaymentMethodConfigurationUpi`
   * Remove the support for `challenge_only` in `SetupIntentPaymentMethodOptionsCard.RequestThreeDSecure`
   * Remove deprecated property `CustomerData` on `SourceTransaction`
   * Remove the support for deprecated value `service_tax` in `TaxRate.TaxType`, `TaxRateCreateParams.TaxType`, `TaxRateUpdateParams.TaxType`
   * Remove the deprecated value `include_and_require` in `InvoiceCreateParams.PendingInvoiceItemsBehavior`
   * Remove the deprecated property `SubscriptionProrate` on `UpcomingInvoiceListLineItemsOptions`. Use `SubscriptionProrationBehavior` instead.
   * Remove the property `RequestIncrementalAuthorization` on `PaymentIntentPaymentMethodOptionsCardPresentOptions`. This was shipped by mistake.
   * Remove the support for deprecated value `obligation` on `ReportRunParameterOptions.ReportingCategory`
   * Remove the legacy field `RenderingOptions` in `Invoice`, `InvoiceCreateOptions` and `InvoiceUpdateOptions`.
   * Rename the type of field `Rendering` in `InvoiceCreateOptions` and `InvoiceUpdateOptions` from `InvoiceRenderingOptionsOptions` to `InvoiceRenderingOptions`

## <a id="43-23-0"></a>43.23.0 - 2024-04-09
* [#2887](https://github.com/stripe/stripe-dotnet/pull/2887) Update generated code <!-- .hark/changes/2024-04-09_stripe-openapi_update-generated-code.change.md -->
  * Add support for new resources `Entitlements.ActiveEntitlement` and `Entitlements.Feature`
  * Add support for `Get` and `List` methods on resource `ActiveEntitlement`
  * Add support for `Create`, `Get`, `List`, and `Update` methods on resource `Feature`
  * Add support for `Controller` on `AccountCreateOptions`
  * Add support for `Fees`, `Losses`, `RequirementCollection`, and `StripeDashboard` on `AccountController`
  * Add support for `EventName` on `Billing.MeterEventAdjustmentCreateOptions` and `BillingMeterEventAdjustment`
  * Add support for `Cancel` and `Type` on `BillingMeterEventAdjustment`

## <a id="43-22-0"></a>43.22.0 - 2024-04-04
* [#2881](https://github.com/stripe/stripe-dotnet/pull/2881) Update generated code <!-- .hark/changes/2024-04-04_stripe-openapi_update-generated-code.change.md -->
  * Change type of `CheckoutSessionPaymentMethodOptionsSwishReferenceOptions` from `emptyable(string)` to `string`
  * Add support for `SubscriptionItem` on `Discount`
  * Add support for `Email` and `Phone` on `IdentityVerificationReport`, `IdentityVerificationSessionOptionsOptions`, `IdentityVerificationSessionOptions`, and `IdentityVerificationSessionVerifiedOutputs`
  * Add support for `VerificationFlow` on `Identity.VerificationSessionCreateOptions`, `IdentityVerificationReport`, and `IdentityVerificationSession`
  * Add support for `ProvidedDetails` on `Identity.VerificationSessionCreateOptions`, `Identity.VerificationSessionUpdateOptions`, and `IdentityVerificationSession`
  * Add support for `PromotionCode` on `InvoiceDiscountsOptions`, `InvoiceItemDiscountsOptions`, and `QuoteDiscountsOptions`
  * Add support for `Discounts` on `InvoiceSubscriptionItemsOptions`, `QuoteLineItemsOptions`, `SubscriptionAddInvoiceItemsOptions`, `SubscriptionCreateOptions`, `SubscriptionItemCreateOptions`, `SubscriptionItemUpdateOptions`, `SubscriptionItem`, `SubscriptionItemsOptions`, `SubscriptionSchedulePhasesAddInvoiceItemsOptions`, `SubscriptionSchedulePhasesAddInvoiceItems`, `SubscriptionSchedulePhasesItemsOptions`, `SubscriptionSchedulePhasesItems`, `SubscriptionSchedulePhasesOptions`, `SubscriptionSchedulePhases`, `SubscriptionUpdateOptions`, and `Subscription`
  * Add support for `AllowedMerchantCountries` and `BlockedMerchantCountries` on `IssuingCardSpendingControlsOptions`, `IssuingCardSpendingControls`, `IssuingCardholderSpendingControlsOptions`, and `IssuingCardholderSpendingControls`
  * Add support for `Zip` on `PaymentMethodConfigurationCreateOptions`, `PaymentMethodConfigurationUpdateOptions`, and `PaymentMethodConfiguration`
  * Add support for `Offline` on `SetupAttemptPaymentMethodDetailsCardPresent`
  * Add support for `CardPresent` on `SetupIntentPaymentMethodOptionsOptions` and `SetupIntentPaymentMethodOptions`

## <a id="43-21-0"></a>43.21.0 - 2024-03-28
* [#2876](https://github.com/stripe/stripe-dotnet/pull/2876) Generate assertions in generated tests <!-- .hark/changes/2024-03-22_pakrym_generate-assertions-generated.change.md -->
* [#2877](https://github.com/stripe/stripe-dotnet/pull/2877) Update generated code <!-- .hark/changes/2024-03-28_stripe-openapi_update-generated-code.change.md -->
  * Add support for new resources `Billing.MeterEventAdjustment`, `Billing.MeterEvent`, and `Billing.Meter`
  * Add support for `Create`, `Deactivate`, `Get`, `List`, `Reactivate`, and `Update` methods on resource `Meter`
  * Add support for `Create` method on resources `MeterEventAdjustment` and `MeterEvent`
  * Add support for `AmazonPayPayments` on `AccountCapabilitiesOptions` and `AccountCapabilities`
  * Add support for `DestinationOnBehalfOfChargeManagement` on `AccountSessionComponentsPaymentDetailsFeaturesOptions`, `AccountSessionComponentsPaymentDetailsFeatures`, `AccountSessionComponentsPaymentsFeaturesOptions`, and `AccountSessionComponentsPaymentsFeatures`
  * Add support for `Mandate` on `ChargePaymentMethodDetailsUsBankAccount`, `TreasuryInboundTransferOriginPaymentMethodDetailsUsBankAccount`, `TreasuryOutboundPaymentDestinationPaymentMethodDetailsUsBankAccount`, and `TreasuryOutboundTransferDestinationPaymentMethodDetailsUsBankAccount`
  * Add support for `SecondLine` on `Issuing.CardCreateOptions`
  * Add support for `Meter` on `PlanCreateOptions`, `Plan`, `PriceRecurringOptions`, and `PriceRecurring`

## <a id="43-20-0"></a>43.20.0 - 2024-03-21
* [#2869](https://github.com/stripe/stripe-dotnet/pull/2869) Add obsolete attributes to deprecated APIs and doc comments to methods <!-- .hark/changes/2024-03-15_pakrym_add-obsolete-attributes.change.md -->
* [#2868](https://github.com/stripe/stripe-dotnet/pull/2868) Autogenerate more files <!-- .hark/changes/2024-03-15_pakrym_autogenerate-more-files.change.md -->
* [#2874](https://github.com/stripe/stripe-dotnet/pull/2874) Update generated code <!-- .hark/changes/2024-03-21_stripe-openapi_update-generated-code.change.md -->
  * Add support for new resources `ConfirmationToken` and `Forwarding.Request`
  * Add support for `Get` method on resource `ConfirmationToken`
  * Add support for `Create`, `Get`, and `List` methods on resource `Request`
  * Add support for `MobilepayPayments` on `AccountCapabilitiesOptions` and `AccountCapabilities`
  * Add support for `Mobilepay` on `ChargePaymentMethodDetails`, `PaymentIntentPaymentMethodDataOptions`, `PaymentIntentPaymentMethodOptionsOptions`, `PaymentIntentPaymentMethodOptions`, `PaymentMethodCreateOptions`, `PaymentMethod`, and `SetupIntentPaymentMethodDataOptions`
  * Add support for `PaymentReference` on `ChargePaymentMethodDetailsUsBankAccount`
  * Add support for `ConfirmationToken` on `PaymentIntentConfirmOptions`, `PaymentIntentCreateOptions`, `SetupIntentConfirmOptions`, and `SetupIntentCreateOptions`
  * Add support for `Name` on `Terminal.ConfigurationCreateOptions`, `Terminal.ConfigurationUpdateOptions`, and `TerminalConfiguration`
  * Add support for `Payout` on `TreasuryReceivedDebitLinkedFlows`

## <a id="43-19-0"></a>43.19.0 - 2024-03-14
* [#2865](https://github.com/stripe/stripe-dotnet/pull/2865) Update generated code <!-- .hark/changes/2024-03-14_ramya_update-generated-code.change.md -->
  * Add support for new resources `Issuing.PersonalizationDesign` and `Issuing.PhysicalBundle`
  * Add support for `Create`, `Get`, `List`, and `Update` methods on resource `PersonalizationDesign`
  * Add support for `Get` and `List` methods on resource `PhysicalBundle`
  * Add support for `PersonalizationDesign` on `Issuing.CardCreateOptions`, `Issuing.CardListOptions`, `Issuing.CardUpdateOptions`, and `IssuingCard`
  * Change type of `SubscriptionApplicationFeePercentOptions` from `number` to `emptyStringable(number)`
  * Add support for `SepaDebit` on `SubscriptionPaymentSettingsPaymentMethodOptionsOptions` and `SubscriptionPaymentSettingsPaymentMethodOptions`

## <a id="43-18-0"></a>43.18.0 - 2024-03-07
* [#2862](https://github.com/stripe/stripe-dotnet/pull/2862) Explicitly define paths in manually maintained services <!-- .hark/changes/2024-03-01_richardm_explicitly-define-paths.change.md -->
* [#2864](https://github.com/stripe/stripe-dotnet/pull/2864) Update development section of readme <!-- .hark/changes/2024-03-05_pakrym_update-development-section.change.md -->
* [#2863](https://github.com/stripe/stripe-dotnet/pull/2863) Update generated code <!-- .hark/changes/2024-03-07_stripe-openapi_update-generated-code.change.md -->
  * Add support for `Documents` on `AccountSessionComponentsOptions` and `AccountSessionComponents`
  * Add support for `RequestThreeDSecure` on `CheckoutSessionPaymentMethodOptionsCardOptions` and `CheckoutSessionPaymentMethodOptionsCard`
  * Add support for `Created` on `CreditNoteListOptions`
  * Add support for `SepaDebit` on `InvoicePaymentSettingsPaymentMethodOptionsOptions` and `InvoicePaymentSettingsPaymentMethodOptions`

## <a id="43-17-0"></a>43.17.0 - 2024-02-29
* [#2856](https://github.com/stripe/stripe-dotnet/pull/2856) Obsolete BasePath, InstanceUrl, and ClassUrl <!-- .hark/changes/2024-02-27_pakrym_obsolete-basepath-instanceurl.change.md -->
* [#2858](https://github.com/stripe/stripe-dotnet/pull/2858) Update README to use AddBetaVersion <!-- .hark/changes/2024-02-28_helenye_update-readme-use.change.md -->
* [#2859](https://github.com/stripe/stripe-dotnet/pull/2859) Use make CI test <!-- .hark/changes/2024-02-28_richardm_use-make-ci.change.md -->
* [#2854](https://github.com/stripe/stripe-dotnet/pull/2854) Update generated code <!-- .hark/changes/2024-02-29_stripe-openapi_update-generated-code.change.md -->
  * Add support for `Number` on `InvoiceCreateOptions` and `InvoiceUpdateOptions`
  * Add support for `EnableCustomerCancellation` on `TerminalReaderActionProcessPaymentIntentProcessConfig`, `TerminalReaderActionProcessSetupIntentProcessConfig`, and `TerminalReaderProcessConfigOptions`
  * Add support for `RefundPaymentConfig` on `Terminal.ReaderRefundPaymentOptions` and `TerminalReaderActionRefundPayment`
  * Add support for `PaymentMethod` on `TokenBankAccountOptions`

## <a id="43-16-0"></a>43.16.0 - 2024-02-22
* [#2850](https://github.com/stripe/stripe-dotnet/pull/2850) Update generated code <!-- .hark/changes/2024-02-22_stripe-openapi_update-generated-code.change.md -->
  * Add support for `ClientReferenceId` on `Identity.VerificationReportListOptions`, `Identity.VerificationSessionCreateOptions`, `Identity.VerificationSessionListOptions`, `IdentityVerificationReport`, and `IdentityVerificationSession`
  * Add support for `Created` on `Treasury.OutboundPaymentListOptions`

## <a id="43-15-0"></a>43.15.0 - 2024-02-15
* [#2849](https://github.com/stripe/stripe-dotnet/pull/2849) Add README to NuGet package <!-- .hark/changes/2024-02-10_anniel_add-readme-nuget.change.md -->
* [#2847](https://github.com/stripe/stripe-dotnet/pull/2847) Update generated code <!-- .hark/changes/2024-02-15_stripe-openapi_update-generated-code.change.md -->
  * Add support for `Networks` on `Card`, `PaymentMethodCardOptions`, and `TokenCardOptions`
  * Add support for `DisplayBrand` on `PaymentMethodCard`

## <a id="43-14-0"></a>43.14.0 - 2024-02-08
* [#2843](https://github.com/stripe/stripe-dotnet/pull/2843) Update generated code <!-- .hark/changes/2024-02-08_stripe-openapi_update-generated-code.change.md -->
  * Add support for `Invoices` on `AccountSettingsOptions` and `AccountSettings`
  * Add support for `SetupFutureUsage` on `PaymentIntentPaymentMethodOptionsBlikOptions` and `PaymentIntentPaymentMethodOptionsBlik`
  * Add support for `RequireCvcRecollection` on `PaymentIntentPaymentMethodOptionsCardOptions` and `PaymentIntentPaymentMethodOptionsCard`
  * Add support for `AccountTaxIds` on `SubscriptionInvoiceSettingsOptions`, `SubscriptionScheduleDefaultSettingsInvoiceSettingsOptions`, `SubscriptionScheduleDefaultSettingsInvoiceSettings`, `SubscriptionSchedulePhasesInvoiceSettingsOptions`, and `SubscriptionSchedulePhasesInvoiceSettings`

## <a id="43-13-0"></a>43.13.0 - 2024-02-01
* [#2840](https://github.com/stripe/stripe-dotnet/pull/2840) Update generated code <!-- .hark/changes/2024-02-01_stripe-openapi_update-generated-code.change.md -->
  * Add support for `SwishPayments` on `AccountCapabilitiesOptions` and `AccountCapabilities`
  * Add support for `Relationship` on `AccountIndividualOptions` and `TokenAccountIndividualOptions`
  * Add support for `Swish` on `ChargePaymentMethodDetails`, `CheckoutSessionPaymentMethodOptionsOptions`, `CheckoutSessionPaymentMethodOptions`, `PaymentIntentPaymentMethodDataOptions`, `PaymentIntentPaymentMethodOptionsOptions`, `PaymentIntentPaymentMethodOptions`, `PaymentMethodCreateOptions`, `PaymentMethod`, `RefundDestinationDetails`, and `SetupIntentPaymentMethodDataOptions`
  * Add support for `SwishHandleRedirectOrDisplayQrCode` on `PaymentIntentNextAction`
  * Add support for `JurisdictionLevel` on `TaxRate`

## <a id="43-12-0"></a>43.12.0 - 2024-01-25
* [#2831](https://github.com/stripe/stripe-dotnet/pull/2831) Update generated code <!-- .hark/changes/2024-01-18_stripe-openapi_update-generated-code.change.md -->
  * Add support for `Issuer` on `InvoiceCreateOptions`, `InvoiceUpcomingLinesOptions`, `InvoiceUpcomingOptions`, `InvoiceUpdateOptions`, and `Invoice`
  * Add support for `Liability` on `InvoiceAutomaticTaxOptions`, `InvoiceAutomaticTax`, `SubscriptionAutomaticTaxOptions`, and `SubscriptionAutomaticTax`
  * Add support for `Pin` on `Issuing.CardCreateOptions`
  * Add support for `RevocationReason` on `MandatePaymentMethodDetailsBacsDebit`
  * Add support for `CustomerBalance` on `PaymentMethodConfigurationCreateOptions`, `PaymentMethodConfigurationUpdateOptions`, and `PaymentMethodConfiguration`
  * Add support for `InvoiceSettings` on `SubscriptionCreateOptions` and `SubscriptionUpdateOptions`
* [#2837](https://github.com/stripe/stripe-dotnet/pull/2837) Update generated code <!-- .hark/changes/2024-01-25_stripe-openapi_update-generated-code.change.md -->
  * Add support for `AnnualRevenue` and `EstimatedWorkerCount` on `AccountBusinessProfileOptions` and `AccountBusinessProfile`
  * Add support for `CollectionOptions` on `AccountLinkCreateOptions`
  * Add support for `Liability` on `CheckoutSessionAutomaticTaxOptions`, `CheckoutSessionAutomaticTax`, `PaymentLinkAutomaticTaxOptions`, `PaymentLinkAutomaticTax`, `QuoteAutomaticTaxOptions`, `QuoteAutomaticTax`, `SubscriptionScheduleDefaultSettingsAutomaticTaxOptions`, `SubscriptionScheduleDefaultSettingsAutomaticTax`, `SubscriptionSchedulePhasesAutomaticTaxOptions`, and `SubscriptionSchedulePhasesAutomaticTax`
  * Add support for `Issuer` on `CheckoutSessionInvoiceCreationInvoiceDataOptions`, `CheckoutSessionInvoiceCreationInvoiceData`, `PaymentLinkInvoiceCreationInvoiceDataOptions`, `PaymentLinkInvoiceCreationInvoiceData`, `QuoteInvoiceSettingsOptions`, `QuoteInvoiceSettings`, `SubscriptionScheduleDefaultSettingsInvoiceSettingsOptions`, `SubscriptionScheduleDefaultSettingsInvoiceSettings`, `SubscriptionSchedulePhasesInvoiceSettingsOptions`, and `SubscriptionSchedulePhasesInvoiceSettings`
  * Add support for `InvoiceSettings` on `CheckoutSessionSubscriptionDataOptions`, `PaymentLinkSubscriptionDataOptions`, and `PaymentLinkSubscriptionData`
  * Add support for `PromotionCode` on `InvoiceDiscountsOptions` and `InvoiceInvoiceItemsDiscountsOptions`
  * Add support for `AccountType` on `PaymentMethodUsBankAccountOptions`

## <a id="43-11-0"></a>43.11.0 - 2024-01-18
* [#2831](https://github.com/stripe/stripe-dotnet/pull/2831) Update generated code <!-- .hark/changes/2024-01-18_stripe-openapi_update-generated-code2.change.md -->
  * Add support for `Issuer` on `InvoiceCreateOptions`, `InvoiceUpcomingLinesOptions`, `InvoiceUpcomingOptions`, `InvoiceUpdateOptions`, and `Invoice`
  * Add support for `Liability` on `InvoiceAutomaticTaxOptions`, `InvoiceAutomaticTax`, `SubscriptionAutomaticTaxOptions`, and `SubscriptionAutomaticTax`
  * Add support for `Pin` on `Issuing.CardCreateOptions`
  * Add support for `RevocationReason` on `MandatePaymentMethodDetailsBacsDebit`
  * Add support for `CustomerBalance` on `PaymentMethodConfigurationCreateOptions`, `PaymentMethodConfigurationUpdateOptions`, and `PaymentMethodConfiguration`
  * Add support for `InvoiceSettings` on `SubscriptionCreateOptions` and `SubscriptionUpdateOptions`

## <a id="43-10-0"></a>43.10.0 - 2024-01-12
* [#2807](https://github.com/stripe/stripe-dotnet/pull/2807) Add 'Usage' to RequestTelemetry <!-- .hark/changes/2024-01-04_richardm_add-usage-requesttelem.change.md -->
* [#2827](https://github.com/stripe/stripe-dotnet/pull/2827) Update generated code <!-- .hark/changes/2024-01-12_stripe-openapi_update-generated-code.change.md -->
  * Add support for new resource `CustomerSession`
  * Add support for `Create` method on resource `CustomerSession`
  * Remove support for `Expand` on `BankAccountDeleteOptions` and `CardDeleteOptions`
  * Add support for `AccountType`, `DefaultForCurrency`, and `Documents` on `BankAccountUpdateOptions` and `CardUpdateOptions`
  * Remove support for `Owner` on `BankAccountUpdateOptions` and `CardUpdateOptions`
  * Change type of `BankAccountAccountHolderTypeOptions` and `CardAccountHolderTypeOptions` from `enum('company'|'individual')` to `emptyStringable(enum('company'|'individual'))`
  * Add support for `BillingCycleAnchorConfig` on `SubscriptionCreateOptions` and `Subscription`

## <a id="43-9-0"></a>43.9.0 - 2024-01-04
* [#2822](https://github.com/stripe/stripe-dotnet/pull/2822) Update generated code <!-- .hark/changes/2024-01-04_stripe-openapi_update-generated-code.change.md -->
  * Add support for `Get` method on resource `Tax.Registration`

## <a id="43-8-0"></a>43.8.0 - 2023-12-22
* [#2814](https://github.com/stripe/stripe-dotnet/pull/2814) Update generated code <!-- .hark/changes/2023-12-21_stripe-openapi_update-generated-code.change.md -->
  * Add support for new resource `FinancialConnections.Transaction`
  * Add support for `Get` and `List` methods on resource `Transaction`
  * Add support for `Subscribe` and `Unsubscribe` methods on resource `FinancialConnections.Account`
  * Add support for `Features` on `AccountSessionComponentsPayoutsOptions`
  * Add support for `EditPayoutSchedule`, `InstantPayouts`, and `StandardPayouts` on `AccountSessionComponentsPayoutsFeatures`
  * Change type of `CheckoutSessionPaymentMethodOptionsUsBankAccountFinancialConnectionsPrefetchOptions`, `CheckoutSessionPaymentMethodOptionsUsBankAccountFinancialConnectionsPrefetch`, `InvoicePaymentSettingsPaymentMethodOptionsUsBankAccountFinancialConnectionsPrefetchOptions`, `InvoicePaymentSettingsPaymentMethodOptionsUsBankAccountFinancialConnectionsPrefetch`, `PaymentIntentPaymentMethodOptionsUsBankAccountFinancialConnectionsPrefetchOptions`, `PaymentIntentPaymentMethodOptionsUsBankAccountFinancialConnectionsPrefetch`, `SetupIntentPaymentMethodOptionsUsBankAccountFinancialConnectionsPrefetchOptions`, `SetupIntentPaymentMethodOptionsUsBankAccountFinancialConnectionsPrefetch`, `SubscriptionPaymentSettingsPaymentMethodOptionsUsBankAccountFinancialConnectionsPrefetchOptions`, and `SubscriptionPaymentSettingsPaymentMethodOptionsUsBankAccountFinancialConnectionsPrefetch` from `literal('balances')` to `enum('balances'|'transactions')`
  * Add support for `Subscriptions` and `TransactionRefresh` on `FinancialConnectionsAccount`
  * Add support for `NextRefreshAvailableAt` on `FinancialConnectionsAccountBalanceRefresh`
  * Add support for `RevolutPay` on `PaymentMethodConfigurationCreateOptions`, `PaymentMethodConfigurationUpdateOptions`, and `PaymentMethodConfiguration`
  * Add support for `DestinationDetails` on `Refund`
* [#2818](https://github.com/stripe/stripe-dotnet/pull/2818) Update generated code <!-- .hark/changes/2023-12-22_stripe-openapi_update-generated-code.change.md -->
  * Add support for `CollectionMethod` on `MandatePaymentMethodDetailsUsBankAccount`
  * Add support for `MandateOptions` on `PaymentIntentPaymentMethodOptionsUsBankAccountOptions`, `PaymentIntentPaymentMethodOptionsUsBankAccount`, `SetupIntentPaymentMethodOptionsUsBankAccountOptions`, and `SetupIntentPaymentMethodOptionsUsBankAccount`

## <a id="43-7-0"></a>43.7.0 - 2023-12-14
* [#2804](https://github.com/stripe/stripe-dotnet/pull/2804) Support passing in options to singleton retrieve methods <!-- .hark/changes/2023-12-11_anniel_support-passing-options.change.md -->
  * Add support for passing request parameters to `Get` on `Balance` and `Tax.Settings`.
* [#2809](https://github.com/stripe/stripe-dotnet/pull/2809) Add backcompat check <!-- .hark/changes/2023-12-11_pakrym_add-backcompat-check.change.md -->
* [#2813](https://github.com/stripe/stripe-dotnet/pull/2813) Update generated code <!-- .hark/changes/2023-12-14_stripe-openapi_update-generated-code.change.md -->
  * Add support for `PaymentMethodReuseAgreement` on `CheckoutSessionConsentCollectionOptions`, `CheckoutSessionConsentCollection`, `PaymentLinkConsentCollectionOptions`, and `PaymentLinkConsentCollection`
  * Add support for `AfterSubmit` on `CheckoutSessionCustomTextOptions`, `CheckoutSessionCustomText`, `PaymentLinkCustomTextOptions`, and `PaymentLinkCustomText`
  * Add support for `Created` on `Radar.EarlyFraudWarningListOptions`

## <a id="43-6-0"></a>43.6.0 - 2023-12-07
* [#2805](https://github.com/stripe/stripe-dotnet/pull/2805) Update generated code <!-- .hark/changes/2023-12-07_stripe-openapi_update-generated-code.change.md -->
  * Add support for `PaymentDetails`, `Payments`, and `Payouts` on `AccountSessionComponentsOptions` and `AccountSessionComponents`
  * Add support for `Features` on `AccountSessionComponentsAccountOnboardingOptions` and `AccountSessionComponentsAccountOnboarding`
  * Add support for `InactiveMessage` and `Restrictions` on `PaymentLinkCreateOptions`, `PaymentLinkUpdateOptions`, and `PaymentLink`
  * Add support for `TransferGroup` on `PaymentLinkPaymentIntentDataOptions` and `PaymentLinkPaymentIntentData`
  * Add support for `TrialSettings` on `PaymentLinkSubscriptionDataOptions` and `PaymentLinkSubscriptionData`

## <a id="43-5-0"></a>43.5.0 - 2023-11-30
* [#2801](https://github.com/stripe/stripe-dotnet/pull/2801) Update generated code <!-- .hark/changes/2023-11-30_stripe-openapi_update-generated-code.change.md -->
  * Add support for new resources `Climate.Order`, `Climate.Product`, and `Climate.Supplier`
  * Add support for `Cancel`, `Create`, `Get`, `List`, and `Update` methods on resource `Order`
  * Add support for `Get` and `List` methods on resources `Product` and `Supplier`
  * Add support for `Created` on `Checkout.SessionListOptions`
  * Add support for `ValidateLocation` on `CustomerTaxOptions`

## <a id="43-4-0"></a>43.4.0 - 2023-11-21
* [#2797](https://github.com/stripe/stripe-dotnet/pull/2797) Update generated code <!-- .hark/changes/2023-11-21_stripe-openapi_update-generated-code.change.md -->
  * Add support for `ElectronicCommerceIndicator` on `ChargePaymentMethodDetailsCardThreeDSecure` and `SetupAttemptPaymentMethodDetailsCardThreeDSecure`
  * Add support for `ExemptionIndicatorApplied` and `ExemptionIndicator` on `ChargePaymentMethodDetailsCardThreeDSecure`
  * Add support for `TransactionId` on `ChargePaymentMethodDetailsCardThreeDSecure`, `IssuingAuthorizationNetworkData`, `IssuingTransactionNetworkData`, and `SetupAttemptPaymentMethodDetailsCardThreeDSecure`
  * Add support for `Offline` on `ChargePaymentMethodDetailsCardPresent`
  * Add support for `SystemTraceAuditNumber` on `IssuingAuthorizationNetworkData`
  * Add support for `NetworkRiskScore` on `IssuingAuthorizationPendingRequest` and `IssuingAuthorizationRequestHistory`
  * Add support for `RequestedAt` on `IssuingAuthorizationRequestHistory`
  * Add support for `AuthorizationCode` on `IssuingTransactionNetworkData`
  * Add support for `ThreeDSecure` on `PaymentIntentPaymentMethodOptionsCardOptions` and `SetupIntentPaymentMethodOptionsCardOptions`

## <a id="43-3-0"></a>43.3.0 - 2023-11-16
* [#2796](https://github.com/stripe/stripe-dotnet/pull/2796) Update generated code <!-- .hark/changes/2023-11-16_stripe-openapi_update-generated-code.change.md -->
  * Add support for `BacsDebitPayments` on `AccountSettingsOptions`
  * Add support for `ServiceUserNumber` on `AccountSettingsBacsDebitPayments`
  * Add support for `CaptureBefore` on `ChargePaymentMethodDetailsCard`
  * Add support for `Status` on `Checkout.SessionListOptions`
  * Add support for `Paypal` on `CheckoutSessionPaymentMethodOptions`
  * Add support for `TaxAmounts` on `CreditNoteLinesOptions`
  * Add support for `NetworkData` on `IssuingTransaction`

## <a id="43-2-0"></a>43.2.0 - 2023-11-09
* [#2794](https://github.com/stripe/stripe-dotnet/pull/2794) Generate CardCreateNestedOptions <!-- .hark/changes/2023-11-07_pakrym_generate-cardcreatene.change.md -->
* [#2793](https://github.com/stripe/stripe-dotnet/pull/2793) Update generated code <!-- .hark/changes/2023-11-09_stripe-openapi_update-generated-code.change.md -->
  * Add support for `Metadata` on `QuoteSubscriptionDataOptions` and `QuoteSubscriptionData`

## <a id="43-1-0"></a>43.1.0 - 2023-11-02
* [#2789](https://github.com/stripe/stripe-dotnet/pull/2789) Add list enum comments and autogenerate more options <!-- .hark/changes/2023-10-30_pakrym_add-list-enum.change.md -->
* [#2790](https://github.com/stripe/stripe-dotnet/pull/2790) Generate all resource classes <!-- .hark/changes/2023-11-02_pakrym_generate-all-resource.change.md -->
* [#2791](https://github.com/stripe/stripe-dotnet/pull/2791) Use RequestAsync directly <!-- .hark/changes/2023-11-02_pakrym_use-requestasync-directly.change.md -->
* [#2787](https://github.com/stripe/stripe-dotnet/pull/2787) Update generated code <!-- .hark/changes/2023-11-02_richardm_update-generated-code.change.md -->
  * Add support for new resource `Tax.Registration`
  * Add support for `Create`, `List`, and `Update` methods on resource `Registration`
  * Add support for `RevolutPay` throughout the API.
  * Add support for `Aba` and `Swift` on `FundingInstructionsBankTransferFinancialAddresses` and `PaymentIntentNextActionDisplayBankTransferInstructionsFinancialAddresses`
  * Add support for `Url` on `IssuingAuthorizationMerchantDataOptions`, `IssuingAuthorizationMerchantData`, `IssuingTransactionMerchantDataOptions`, and `IssuingTransactionMerchantData`
  * Add support for `AuthenticationExemption` and `ThreeDSecure` on `IssuingAuthorizationVerificationDataOptions` and `IssuingAuthorizationVerificationData`
  * Add support for `Description` on `PaymentLinkPaymentIntentDataOptions` and `PaymentLinkPaymentIntentData`

## <a id="43-0-0"></a>43.0.0 - 2023-10-16
This release changes the pinned API version to `2023-10-16`.

* Please read the [API Changelog](https://docs.stripe.com/changelog/2023-10-16) and carefully review the API changes before upgrading `Stripe.net`. <!-- .hark/changes/2023-10-16_unknown_please-read-api.change.md -->
* [#2781](https://github.com/stripe/stripe-dotnet/pull/2781) Update generated code <!-- .hark/changes/2023-10-16_stripe-openapi_update-generated-code.change.md -->
  * Add support for `LegalGuardian` on `AccountRelationshipOptions` and `TokenPersonRelationshipOptions`
  * Add support for `AdditionalTosAcceptances` on `TokenPersonOptions`

## <a id="42-10-0"></a>42.10.0 - 2023-10-16
* [#2780](https://github.com/stripe/stripe-dotnet/pull/2780) Update generated code <!-- .hark/changes/2023-10-16_stripe-openapi_update-generated-code2.change.md -->
  * Add support for `issuing_token.created` and `issuing_token.updated` event types.

## <a id="42-9-0"></a>42.9.0 - 2023-10-11
* [#2778](https://github.com/stripe/stripe-dotnet/pull/2778) Update generated code <!-- .hark/changes/2023-10-11_pakrym_update-generated-code.change.md -->
  * Add support for `RedirectOnCompletion`, `ReturnUrl`, and `UiMode` on `Checkout.SessionCreateOptions` and `CheckoutSession`
  * Add support for `ClientSecret` on `CheckoutSession`
  * Add support for `PostalCode` on `IssuingAuthorizationVerificationData`
  * Add support for `Offline` on `Terminal.ConfigurationCreateOptions`, `Terminal.ConfigurationUpdateOptions`, and `TerminalConfiguration`

## <a id="42-8-0"></a>42.8.0 - 2023-10-05
* [#2776](https://github.com/stripe/stripe-dotnet/pull/2776) Update generated code <!-- .hark/changes/2023-10-05_stripe-openapi_update-generated-code.change.md -->
  * Add support for new resource `Issuing.Token`
  * Add support for `Get`, `List`, and `Update` methods on resource `Token`
  * Add support for `AmountAuthorized`, `ExtendedAuthorization`, `IncrementalAuthorization`, `Multicapture`, and `Overcapture` on `ChargePaymentMethodDetailsCard`
  * Add support for `Token` on `IssuingAuthorization` and `IssuingTransaction`
  * Add support for `AuthorizationCode` on `IssuingAuthorizationRequestHistory`
  * Add support for `RequestExtendedAuthorization`, `RequestMulticapture`, and `RequestOvercapture` on `PaymentIntentPaymentMethodOptionsCardOptions` and `PaymentIntentPaymentMethodOptionsCard`
  * Add support for `RequestIncrementalAuthorization` on `PaymentIntentPaymentMethodOptionsCardOptions`, `PaymentIntentPaymentMethodOptionsCardPresentOptions`, and `PaymentIntentPaymentMethodOptionsCard`
  * Add support for `FinalCapture` on `PaymentIntentCaptureOptions`
  * Add support for `Metadata` on `PaymentLinkPaymentIntentDataOptions`, `PaymentLinkPaymentIntentData`, `PaymentLinkSubscriptionDataOptions`, and `PaymentLinkSubscriptionData`
  * Add support for `StatementDescriptorSuffix` and `StatementDescriptor` on `PaymentLinkPaymentIntentDataOptions` and `PaymentLinkPaymentIntentData`
  * Add support for `PaymentIntentData` and `SubscriptionData` on `PaymentLinkUpdateOptions`

## <a id="42-7-0"></a>42.7.0 - 2023-09-28
* [#2772](https://github.com/stripe/stripe-dotnet/pull/2772) Update generated code <!-- .hark/changes/2023-09-28_stripe-openapi_update-generated-code.change.md -->
  * Add support for `Rendering` on `InvoiceCreateOptions`, `InvoiceUpdateOptions`, and `Invoice`

## <a id="42-6-0"></a>42.6.0 - 2023-09-21
* [#2770](https://github.com/stripe/stripe-dotnet/pull/2770) Add comments for query parameters <!-- .hark/changes/2023-09-18_pakrym_add-comments-query.change.md -->
* [#2769](https://github.com/stripe/stripe-dotnet/pull/2769) Update generated code <!-- .hark/changes/2023-09-21_stripe-openapi_update-generated-code.change.md -->
  * Add support for `TermsOfServiceAcceptance` on `CheckoutSessionCustomTextOptions`, `CheckoutSessionCustomText`, `PaymentLinkCustomTextOptions`, and `PaymentLinkCustomText`

## <a id="42-5-0"></a>42.5.0 - 2023-09-14
* [#2764](https://github.com/stripe/stripe-dotnet/pull/2764) Update generated code <!-- .hark/changes/2023-09-14_stripe-openapi_update-generated-code.change.md -->
  * Add support for `Capture`, `Create`, `Expire`, `Increment`, and `Reverse` test helper methods on resource `Issuing.Authorization`
  * Add support for `CreateForceCapture`, `CreateUnlinkedRefund`, and `Refund` test helper methods on resource `Issuing.Transaction`
  * Add support for `Nonce` on `EphemeralKeyCreateOptions`
  * Add support for `CashbackAmount` on `IssuingAuthorizationAmountDetails`, `IssuingAuthorizationPendingRequestAmountDetails`, `IssuingAuthorizationRequestHistoryAmountDetails`, and `IssuingTransactionAmountDetails`
  * Add support for `SerialNumber` on `Terminal.ReaderListOptions`
* [#2767](https://github.com/stripe/stripe-dotnet/pull/2767) Update generated code <!-- .hark/changes/2023-09-15_stripe-openapi_update-generated-code.change.md -->
  * Add support for new resource `PaymentMethodConfiguration`
  * Add support for `Create`, `Get`, `List`, and `Update` methods on resource `PaymentMethodConfiguration`
  * Add support for `PaymentMethodConfiguration` on `Checkout.SessionCreateOptions`, `PaymentIntentCreateOptions`, `PaymentIntentUpdateOptions`, `SetupIntentCreateOptions`, and `SetupIntentUpdateOptions`
  * Add support for `PaymentMethodConfigurationDetails` on `CheckoutSession`, `PaymentIntent`, and `SetupIntent`

## <a id="42-4-0"></a>42.4.0 - 2023-09-07
* [#2753](https://github.com/stripe/stripe-dotnet/pull/2753) Update generated code <!-- .hark/changes/2023-08-24_stripe-openapi_update-generated-code.change.md -->
  * Add support for `Retention` on `BillingPortalSessionFlowDataSubscriptionCancelOptions` and `BillingPortalSessionFlowSubscriptionCancel`
  * Add support for `Prefetch` on `CheckoutSessionPaymentMethodOptionsUsBankAccountFinancialConnectionsOptions`, `CheckoutSessionPaymentMethodOptionsUsBankAccountFinancialConnections`, `FinancialConnections.SessionCreateOptions`, `FinancialConnectionsSession`, `InvoicePaymentSettingsPaymentMethodOptionsUsBankAccountFinancialConnectionsOptions`, `InvoicePaymentSettingsPaymentMethodOptionsUsBankAccountFinancialConnections`, `PaymentIntentPaymentMethodOptionsUsBankAccountFinancialConnectionsOptions`, `PaymentIntentPaymentMethodOptionsUsBankAccountFinancialConnections`, `SetupIntentPaymentMethodOptionsUsBankAccountFinancialConnectionsOptions`, `SetupIntentPaymentMethodOptionsUsBankAccountFinancialConnections`, `SubscriptionPaymentSettingsPaymentMethodOptionsUsBankAccountFinancialConnectionsOptions`, and `SubscriptionPaymentSettingsPaymentMethodOptionsUsBankAccountFinancialConnections`
  * Add support for `PaymentMethodDetails` on `Dispute`
  * Add support for `BalanceTransaction` on `CustomerCashBalanceTransactionAdjustedForOverdraft`
* [#2755](https://github.com/stripe/stripe-dotnet/pull/2755) Update generated code <!-- .hark/changes/2023-08-31_stripe-openapi_update-generated-code.change.md -->
  * Add support for new resource `AccountSession`
  * Add support for `Create` method on resource `AccountSession`
  * Add support for `Application` on `PaymentLink`
* [#2760](https://github.com/stripe/stripe-dotnet/pull/2760) Update generated code <!-- .hark/changes/2023-09-07_stripe-openapi_update-generated-code.change.md -->
  * Add support for new resource `PaymentMethodDomain`
  * Add support for `Create`, `Get`, `List`, `Update`, and `Validate` methods on resource `PaymentMethodDomain`
  * Add support for `Features` on `ProductCreateOptions`, `ProductUpdateOptions`, and `Product`

## <a id="42-3-0"></a>42.3.0 - 2023-08-31
* [#2755](https://github.com/stripe/stripe-dotnet/pull/2755) Update generated code <!-- .hark/changes/2023-08-31_stripe-openapi_update-generated-code2.change.md -->
  * Add support for new resource `AccountSession`
  * Add support for `Create` method on resource `AccountSession`
  * Add support for `Application` on `PaymentLink`

## <a id="42-2-0"></a>42.2.0 - 2023-08-24
* [#2753](https://github.com/stripe/stripe-dotnet/pull/2753) Update generated code <!-- .hark/changes/2023-08-24_stripe-openapi_update-generated-code2.change.md -->
  * Add support for `Retention` on `BillingPortalSessionFlowDataSubscriptionCancelOptions` and `BillingPortalSessionFlowSubscriptionCancel`
  * Add support for `Prefetch` on `CheckoutSessionPaymentMethodOptionsUsBankAccountFinancialConnectionsOptions`, `CheckoutSessionPaymentMethodOptionsUsBankAccountFinancialConnections`, `FinancialConnections.SessionCreateOptions`, `FinancialConnectionsSession`, `InvoicePaymentSettingsPaymentMethodOptionsUsBankAccountFinancialConnectionsOptions`, `InvoicePaymentSettingsPaymentMethodOptionsUsBankAccountFinancialConnections`, `PaymentIntentPaymentMethodOptionsUsBankAccountFinancialConnectionsOptions`, `PaymentIntentPaymentMethodOptionsUsBankAccountFinancialConnections`, `SetupIntentPaymentMethodOptionsUsBankAccountFinancialConnectionsOptions`, `SetupIntentPaymentMethodOptionsUsBankAccountFinancialConnections`, `SubscriptionPaymentSettingsPaymentMethodOptionsUsBankAccountFinancialConnectionsOptions`, and `SubscriptionPaymentSettingsPaymentMethodOptionsUsBankAccountFinancialConnections`
  * Add support for `PaymentMethodDetails` on `Dispute`
  * Add support for `BalanceTransaction` on `CustomerCashBalanceTransactionAdjustedForOverdraft`

## <a id="42-1-0"></a>42.1.0 - 2023-08-17
* [#2752](https://github.com/stripe/stripe-dotnet/pull/2752) Update generated code <!-- .hark/changes/2023-08-17_stripe-openapi_update-generated-code.change.md -->
  * Add support for `FlatAmount` on `Tax.TransactionCreateReversalOptions`

## <a id="42-0-0"></a>42.0.0 - 2023-08-16
This release changes the pinned API version to `2023-08-16`.

* ⚠️ [#2744](https://github.com/stripe/stripe-dotnet/pull/2744) Type changes <!-- .hark/changes/2023-08-08_richardm_type-changes-more-accurate-types.change.md -->
  * ⚠️ Generate more accurate types for `AccountSettingsPayoutsScheduleOptions.DelayDays`, `SubscriptionSchedulePhaseOptions.EndDate`, `SubscriptionSchedulePhaseOptions.StartDate`, and
  `SubscriptionSchedulePhaseOptions.TrialEnd`. These fields are dates or numbers that also support special signifier strings like "now". They have been changed to use `AnyOf<...>`.
* ⚠️ [#2746](http://github.com/stripe/stripe-dotnet/pull/2746) Type changes <!-- .hark/changes/2023-08-10_richardm_type-changes-monthly-anchor-long.change.md -->
  * ⚠️ Change type of `AccountSettingsPayoutsScheduleOptions.MonthlyAnchor` from string to long.
* ⚠️ [#2751](https://github.com/stripe/stripe-dotnet/pull/2751) Update generated code <!-- .hark/changes/2023-08-16_richardm_update-generated-code.change.md -->
  * ⚠️ Remove several deprecated constants from `Event`
  * ⚠️ Make `Discount.Start` non-nullable
  * ⚠️ Reflect that `Discount.Subscription` is not expandable
  * ⚠️ Reflect that several fields on `InvoiceLineItem` are expandable.
* More information is available in the [stripe-dotnet v42 migration guide](https://github.com/stripe/stripe-dotnet/wiki/Migration-guide-for-v42) <!-- .hark/changes/2023-08-16_unknown_more-information-available.change.md -->
* Please read the [API Changelog](https://docs.stripe.com/changelog/2023-08-16) and carefully review the API changes before upgrading `stripe-dotnet`. <!-- .hark/changes/2023-08-16_unknown_please-read-api.change.md -->
* ⚠️ [#2750](https://github.com/stripe/stripe-dotnet/pull/2750) Update generated code <!-- .hark/changes/2023-08-16_stripe-openapi_update-generated-code.change.md -->

  "⚠️" symbol highlights breaking changes.
  * ⚠️Remove support for `AvailableOn` on `BalanceTransactionListOptions`
    * Use of this parameter is discouraged. You may use [`.AddExtraParam`](https://github.com/stripe/stripe-dotnet/#parameters) if sending the parameter is still required.
  * ⚠️Remove support for `Destination` on `Charge`
    * Please use `TransferData` or `OnBehalfOf` instead.
  * ⚠️Remove support for `ShippingRates` on `Checkout.SessionCreateOptions`
    * Please use `ShippingOptions` instead.
  * ⚠️Remove support for `Coupon` and `TrialFromPlan` on `CheckoutSessionSubscriptionDataOptions`
    * Please [migrate to the Prices API](https://stripe.com/docs/billing/migration/migrating-prices), or use [`.AddExtraParam`](https://github.com/stripe/stripe-dotnet/#parameters) if sending the parameter is still required.
  * ⚠️Remove support for `Blik` on `MandatePaymentMethodDetails`, `PaymentMethodUpdateOptions`, `SetupAttemptPaymentMethodDetails`, `SetupIntentPaymentMethodOptionsOptions`, and `SetupIntentPaymentMethodOptions`
      * These fields were mistakenly released.
  * ⚠️Remove support for `AcssDebit`, `Affirm`, `AuBecsDebit`, `BacsDebit`, `Cashapp`, `SepaDebit`, and `Zip` on `PaymentMethodUpdateOptions`
      * These fields were empty hashes.
  * ⚠️Remove support for `Country` on `PaymentMethodLink`
      * This field was not fully operational.
  * ⚠️Remove support for `Recurring` on `PriceUpdateOptions`
      * This property should be set on create only.
  * ⚠️Remove support for `Attributes`, `Caption`, and `DeactivateOn` on `ProductCreateOptions`, `ProductUpdateOptions`, and `Product`
    * These fields are not fully operational.
  * ⚠️Remove support for `AlternateStatementDescriptors` and `Dispute` on `Charge`
    * Use of these parameters is discouraged.

## <a id="41-28-0"></a>41.28.0 - 2023-08-10
* [#2742](https://github.com/stripe/stripe-dotnet/pull/2742) Update generated code <!-- .hark/changes/2023-08-11_stripe-openapi_update-generated-code.change.md -->
  * Add support for `AdjustedForOverdraft` to `CustomerCashBalanceTransaction`

## <a id="41-27-0"></a>41.27.0 - 2023-08-03
* [#2741](https://github.com/stripe/stripe-dotnet/pull/2741) Update generated code <!-- .hark/changes/2023-08-03_stripe-openapi_update-generated-code.change.md -->
  * Add support for `PreferredSettlementSpeed` on `PaymentIntentPaymentMethodOptionsUsBankAccountOptions` and `PaymentIntentPaymentMethodOptionsUsBankAccount`
* [#2738](https://github.com/stripe/stripe-dotnet/pull/2738) Update generated code <!-- .hark/changes/2023-08-03_stripe-openapi_update-generated-code2.change.md -->
  * Add support for `SubscriptionDetails` on `Invoice`

## <a id="41-26-0"></a>41.26.0 - 2023-07-27
* [#2735](https://github.com/stripe/stripe-dotnet/pull/2735) Auto-generate event constants <!-- .hark/changes/2023-07-26_pakrym_auto-generate-event.change.md -->
  * Add support for `BillingPortalSessionCreated`, `FinancialConnectionsAccountCreated`, `FinancialConnectionsAccountDeactivated`, `FinancialConnectionsAccountDisconnected`, `FinancialConnectionsAccountReactivated`, `FinancialConnectionsAccountRefreshedBalance`, and `TaxSettingsUpdated` on `Event`
* [#2733](https://github.com/stripe/stripe-dotnet/pull/2733) Update generated code <!-- .hark/changes/2023-07-27_stripe-openapi_update-generated-code.change.md -->
  * Add support for `MonthlyEstimatedRevenue` on `AccountBusinessProfileOptions` and `AccountBusinessProfile`

## <a id="41-25-0"></a>41.25.0 - 2023-07-20
* [#2730](https://github.com/stripe/stripe-dotnet/pull/2730) changelog: fixed namespace param names <!-- .hark/changes/2023-07-18_richardm_changelog-fixed-namespace.change.md -->
* [#2732](https://github.com/stripe/stripe-dotnet/pull/2732) Update generated code <!-- .hark/changes/2023-07-20_stripe-openapi_update-generated-code.change.md -->
  * Add support for `UseStripeSdk` on `SetupIntentConfirmOptions` and `SetupIntentCreateOptions`
* [#2728](https://github.com/stripe/stripe-dotnet/pull/2728) Update generated code <!-- .hark/changes/2023-07-20_stripe-openapi_update-generated-code2.change.md -->

## <a id="41-24-0"></a>41.24.0 - 2023-07-13
* [#2725](https://github.com/stripe/stripe-dotnet/pull/2725) Update generated code <!-- .hark/changes/2023-07-13_stripe-openapi_update-generated-code.change.md -->
  * Add support for new resource `Tax.Settings`
  * Add support for `Get` and `Update` methods on resource `Settings`
  * Add support for `OrderId` on `ChargePaymentMethodDetailsAfterpayClearpay`
  * Add support for `AllowRedirects` on `PaymentIntentAutomaticPaymentMethodsOptions`, `PaymentIntentAutomaticPaymentMethods`, `SetupIntentAutomaticPaymentMethodsOptions`, and `SetupIntentAutomaticPaymentMethods`
  * Add support for `Product` on `TaxTransactionLineItem`

## <a id="41-23-0"></a>41.23.0 - 2023-07-06
* [#2720](https://github.com/stripe/stripe-dotnet/pull/2720) Update generated code <!-- .hark/changes/2023-07-06_stripe-openapi_update-generated-code.change.md -->
  * Add support for `Numeric` and `Text` on `PaymentLinkCustomFields`
  * Add support for `AutomaticTax` on `SubscriptionListOptions`

## <a id="41-22-0"></a>41.22.0 - 2023-06-29
* [#2717](https://github.com/stripe/stripe-dotnet/pull/2717) Update generated code <!-- .hark/changes/2023-06-29_stripe-openapi_update-generated-code.change.md -->
  * Add support for `EffectiveAt` on `CreditNoteCreateOptions`, `CreditNotePreviewLinesOptions`, `CreditNotePreviewOptions`, `CreditNote`, `InvoiceCreateOptions`, `InvoiceUpdateOptions`, and `Invoice`

## <a id="41-21-0"></a>41.21.0 - 2023-06-22
* [#2716](https://github.com/stripe/stripe-dotnet/pull/2716) Deserialization test <!-- .hark/changes/2023-06-21_richardm_deserializat-test.change.md -->
* [#2710](https://github.com/stripe/stripe-dotnet/pull/2710) Update generated code <!-- .hark/changes/2023-06-13_stripe-openapi_update-generated-code.change.md -->
  * Change type of `FileFileOptions` from `string` to `file`
* [#2713](https://github.com/stripe/stripe-dotnet/pull/2713) Update generated code <!-- .hark/changes/2023-06-15_stripe-openapi_update-generated-code.change.md -->
  * Release specs are identical.
* [#2714](https://github.com/stripe/stripe-dotnet/pull/2714) Update generated code <!-- .hark/changes/2023-06-22_stripe-openapi_update-generated-code.change.md -->
  * Add support for `OnBehalfOf` on `Mandate`

## <a id="41-20-0"></a>41.20.0 - 2023-06-08
* [#2703](https://github.com/stripe/stripe-dotnet/pull/2703) Fix stripe_net_target_framework telemetry <!-- .hark/changes/2023-06-02_pakrym_fix-stripenettar-telemetry.change.md -->
* [#2707](https://github.com/stripe/stripe-dotnet/pull/2707) Move ShippingOptions <!-- .hark/changes/2023-06-07_richardm_move-shippingopti.change.md -->
* [#2709](https://github.com/stripe/stripe-dotnet/pull/2709) Revert "Move ShippingOptions" <!-- .hark/changes/2023-06-08_richardm_revert-move-shippingopti.change.md -->
* [#2705](https://github.com/stripe/stripe-dotnet/pull/2705) Update generated code <!-- .hark/changes/2023-06-08_stripe-openapi_update-generated-code.change.md -->
  * Add support for `TaxabilityReason` on `Tax.CalculationTaxBreakdown`

## <a id="41-19-0"></a>41.19.0 - 2023-06-01
* [#2701](https://github.com/stripe/stripe-dotnet/pull/2701) Update generated code <!-- .hark/changes/2023-06-01_stripe-openapi_update-generated-code.change.md -->
  * Add support for `Numeric` and `Text` on `Checkout.SessionCustomFieldsOptions` and `PaymentLinkCustomFieldsOptions`
  * Add support for `MaximumLength` and `MinimumLength` on `Checkout.SessionCustomFieldsNumeric` and `Checkout.SessionCustomFieldsText`
  * Add support for `PreferredLocales` on `Issuing.CardholderCreateOptions`, `Issuing.CardholderUpdateOptions`, and `Issuing.Cardholder`
  * Add support for `Description`, `Iin`, and `Issuer` on `PaymentMethodCardPresent` and `PaymentMethodInteracPresent`
  * Add support for `PayerEmail` on `PaymentMethodPaypal`

## <a id="41-18-0"></a>41.18.0 - 2023-05-25
* [#2699](https://github.com/stripe/stripe-dotnet/pull/2699) Update generated code <!-- .hark/changes/2023-05-25_stripe-openapi_update-generated-code.change.md -->
  * Add support for `ZipPayments` on `AccountCapabilitiesOptions` and `AccountCapabilities`
  * Add support for `Zip` on `ChargePaymentMethodDetails`, `PaymentIntentPaymentMethodDataOptions`, `PaymentIntentPaymentMethodOptionsOptions`, `PaymentIntentPaymentMethodOptions`, `PaymentMethodCreateOptions`, `PaymentMethodUpdateOptions`, `PaymentMethod`, and `SetupIntentPaymentMethodDataOptions`

## <a id="41-17-0"></a>41.17.0 - 2023-05-19
* [#2696](https://github.com/stripe/stripe-dotnet/pull/2696) Update generated code <!-- .hark/changes/2023-05-19_stripe-openapi_update-generated-code.change.md -->
  * Add support for `SubscriptionUpdateConfirm` and `SubscriptionUpdate` on `BillingPortal.SessionFlowDataOptions` and `BillingPortal.SessionFlow`
  * Add support for `Link` on `ChargePaymentMethodDetailsCardWallet` and `PaymentMethodCardWallet`
  * Add support for `BuyerId` and `Cashtag` on `ChargePaymentMethodDetailsCashapp` and `PaymentMethodCashapp`

## <a id="41-16-0"></a>41.16.0 - 2023-05-11
* [#2692](https://github.com/stripe/stripe-dotnet/pull/2692) Update generated code <!-- .hark/changes/2023-05-11_richardm_update-generated-code.change.md -->
  * Add support for `Paypal` on `ChargePaymentMethodDetails`, `Checkout.SessionPaymentMethodOptionsOptions`, `MandatePaymentMethodDetails`, `PaymentIntentPaymentMethodDataOptions`, `PaymentIntentPaymentMethodOptionsOptions`, `PaymentIntentPaymentMethodOptions`, `PaymentMethodCreateOptions`, `PaymentMethod`, `SetupAttemptPaymentMethodDetails`, `SetupIntentPaymentMethodDataOptions`, `SetupIntentPaymentMethodOptionsOptions`, and `SetupIntentPaymentMethodOptions`
  * Add support for `NetworkToken` on `ChargePaymentMethodDetailsCard`
  * Add support for `TaxabilityReason` and `TaxableAmount` on `Checkout.SessionShippingCostTaxes`, `Checkout.SessionTotalDetailsBreakdownTaxes`, `CreditNoteShippingCostTaxes`, `CreditNoteTaxAmounts`, `InvoiceShippingCostTaxes`, `InvoiceTotalTaxAmounts`, `LineItemTaxes`, `QuoteComputedRecurringTotalDetailsBreakdownTaxes`, `QuoteComputedUpfrontTotalDetailsBreakdownTaxes`, and `QuoteTotalDetailsBreakdownTaxes`
  * Add support for `Brand`, `CardholderName`, `Country`, `ExpMonth`, `ExpYear`, `Fingerprint`, `Funding`, `Last4`, `Networks`, and `ReadMethod` on `PaymentMethodCardPresent` and `PaymentMethodInteracPresent`
  * Add support for `PreferredLocales` on `PaymentMethodInteracPresent`
  * Add support for `EffectivePercentage` on `TaxRate`
  * Add support for `GbBankTransfer ` and `JpBankTransfer ` on `CustomerCashBalanceTransactionFundedBankTransfer`

## <a id="41-15-0"></a>41.15.0 - 2023-05-04
* [#2687](https://github.com/stripe/stripe-dotnet/pull/2687) Update generated code <!-- .hark/changes/2023-05-04_stripe-openapi_update-generated-code.change.md -->
  * Add support for `Link` on `Checkout.SessionPaymentMethodOptionsOptions` and `Checkout.SessionPaymentMethodOptions`
  * Add support for `Brand`, `Country`, `Description`, `ExpMonth`, `ExpYear`, `Fingerprint`, `Funding`, `Iin`, `Issuer`, `Last4`, `Network`, and `Wallet` on `SetupAttemptPaymentMethodDetailsCard`

## <a id="41-14-0"></a>41.14.0 - 2023-04-27
* [#2673](https://github.com/stripe/stripe-dotnet/pull/2673) Added Events.CustomerSubscriptionPaused/Resumed. <!-- .hark/changes/2023-04-07_anniel_added-events-customersubs.change.md -->
* [#2685](https://github.com/stripe/stripe-dotnet/pull/2685) Fix incorrect ApiKey snippet in README <!-- .hark/changes/2023-04-24_pakrym_fix-incorrect-apikey.change.md -->
* [#2676](https://github.com/stripe/stripe-dotnet/pull/2676) Update generated code <!-- .hark/changes/2023-04-13_stripe-openapi_update-generated-code.change.md -->
* [#2679](https://github.com/stripe/stripe-dotnet/pull/2679) Update generated code <!-- .hark/changes/2023-04-20_stripe-openapi_update-generated-code.change.md -->
* [#2682](https://github.com/stripe/stripe-dotnet/pull/2682) Update generated code <!-- .hark/changes/2023-04-27_stripe-openapi_update-generated-code.change.md -->
  * Add support for `BillingCycleAnchor` and `ProrationBehavior` on `Checkout.SessionSubscriptionDataOptions`
  * Add support for `TerminalId` on `Issuing.AuthorizationMerchantData` and `Issuing.TransactionMerchantData`
  * Add support for `Metadata` on `PaymentIntentCaptureOptions`
  * Add support for `Checks` on `SetupAttemptPaymentMethodDetailsCard`
  * Add support for `TaxBreakdown` on `Tax.CalculationShippingCost` and `Tax.TransactionShippingCost`

## <a id="41-13-0"></a>41.13.0 - 2023-04-06
* [#2672](https://github.com/stripe/stripe-dotnet/pull/2672) Update generated code <!-- .hark/changes/2023-04-06_richardm_update-generated-code.change.md -->
  * Add support for `Country` on `PaymentMethodLink`
  * Add support for `StatusDetails` on `PaymentMethodUsBankAccount`

## <a id="41-12-0"></a>41.12.0 - 2023-03-30
* [#2669](https://github.com/stripe/stripe-dotnet/pull/2669) Update .gitattributes <!-- .hark/changes/2023-03-29_pakrym_update-gitattribute.change.md -->
* [#2667](https://github.com/stripe/stripe-dotnet/pull/2667) Update generated code <!-- .hark/changes/2023-03-30_anniel_update-generated-code.change.md -->
  * Remove support for `Create` method on resource `Tax.Transaction`
    * This is not a breaking change, as this method was deprecated before the Tax Transactions API was released in favor of the `CreateFromCalculation ` method.
  * Add support for `ExportLicenseId` and `ExportPurposeCode` on `AccountCompanyOptions`, `AccountCompany`, and `TokenAccountCompanyOptions`
  * Add support for `AmountTip` on `TestHelpersTerminal.ReaderPresentPaymentMethodOptions`

## <a id="41-11-0"></a>41.11.0 - 2023-03-23
* [#2661](https://github.com/stripe/stripe-dotnet/pull/2661) Update generated code <!-- .hark/changes/2023-03-23_pakrym_update-generated-code.change.md -->
  * Add support for new resources `Tax.CalculationLineItem`, `Tax.Calculation`, `Tax.TransactionLineItem`, and `Tax.Transaction`
  * Add support for `Create` and `ListLineItems` methods on resource `Calculation`
  * Add support for `CreateFromCalculation`, `CreateReversal`, `Create`, `Get`, and `ListLineItems` methods on resource `Transaction`
  * Add support for `CurrencyConversion` on `Checkout.Session`
  * Add support for `AutomaticPaymentMethods` on `SetupIntentCreateOptions` and `SetupIntent`

## <a id="41-10-0"></a>41.10.0 - 2023-03-16
* [#2657](https://github.com/stripe/stripe-dotnet/pull/2657) Update generated code (new) <!-- .hark/changes/2023-03-15_stripe-openapi_update-generated-code.change.md -->
  * Add support for `CashappPayments` on `AccountCapabilitiesOptions` and `AccountCapabilities`
  * Add support for `Cashapp` on `ChargePaymentMethodDetails`, `Checkout.SessionPaymentMethodOptionsOptions`, `Checkout.SessionPaymentMethodOptions`, `MandatePaymentMethodDetails`, `PaymentIntentPaymentMethodDataOptions`, `PaymentIntentPaymentMethodOptionsOptions`, `PaymentIntentPaymentMethodOptions`, `PaymentMethodCreateOptions`, `PaymentMethodUpdateOptions`, `PaymentMethod`, `SetupAttemptPaymentMethodDetails`, and `SetupIntentPaymentMethodDataOptions`
  * Add support for `PreferredLocale` on `PaymentIntentPaymentMethodOptionsAffirmOptions` and `PaymentIntentPaymentMethodOptionsAffirm`
  * Add support for `CashappHandleRedirectOrDisplayQrCode` on `PaymentIntentNextAction` and `SetupIntentNextAction`
* [#2659](https://github.com/stripe/stripe-dotnet/pull/2659) API Updates <!-- .hark/changes/2023-03-17_richardm_api-updates.change.md -->
  * Add support for `CashappPayments` on `AccountCapabilitiesOptions` and `AccountCapabilities`
  * Add support for `FutureRequirements` and `Requirements` on `BankAccount`
  * Add support for `Cashapp` on `ChargePaymentMethodDetails`, `Checkout.SessionPaymentMethodOptionsOptions`, `Checkout.SessionPaymentMethodOptions`, `MandatePaymentMethodDetails`, `PaymentIntentPaymentMethodDataOptions`, `PaymentIntentPaymentMethodOptionsOptions`, `PaymentIntentPaymentMethodOptions`, `PaymentMethodCreateOptions`, `PaymentMethodUpdateOptions`, `PaymentMethod`, `SetupAttemptPaymentMethodDetails`, and `SetupIntentPaymentMethodDataOptions`
  * Add support for `Country` on `ChargePaymentMethodDetailsLink`
  * Add support for `PreferredLocale` on `PaymentIntentPaymentMethodOptionsAffirmOptions` and `PaymentIntentPaymentMethodOptionsAffirm`
  * Add support for `CashappHandleRedirectOrDisplayQrCode` on `PaymentIntentNextAction` and `SetupIntentNextAction`

## <a id="41-9-0"></a>41.9.0 - 2023-03-09
* [#2652](https://github.com/stripe/stripe-dotnet/pull/2652) Improve webhook error <!-- .hark/changes/2023-03-03_pakrym_improve-webhook-error.change.md -->
* [#2654](https://github.com/stripe/stripe-dotnet/pull/2654) API Updates <!-- .hark/changes/2023-03-09_anniel_api-updates.change.md -->
  * Add support for `CardIssuing` on `Issuing.CardholderIndividualOptions`
  * Add support for `CancellationDetails` on `SubscriptionCancelOptions`, `SubscriptionUpdateOptions`, and `Subscription`

## <a id="41-8-0"></a>41.8.0 - 2023-03-02
* [#2648](https://github.com/stripe/stripe-dotnet/pull/2648) API Updates <!-- .hark/changes/2023-02-23_richardm_api-updates.change.md -->
* [#2651](https://github.com/stripe/stripe-dotnet/pull/2651) API Updates <!-- .hark/changes/2023-03-02_pakrym_api-updates.change.md -->
  * Add support for `ReconciliationStatus` on `Payout`

## <a id="41-7-0"></a>41.7.0 - 2023-02-16
* [#2646](https://github.com/stripe/stripe-dotnet/pull/2646) Add missing parameters to the Upcoming Invoice API <!-- .hark/changes/2023-02-13_pakrym_add-missing-parameters.change.md -->
* [#2643](https://github.com/stripe/stripe-dotnet/pull/2643) API Updates <!-- .hark/changes/2023-02-16_anniel_api-updates.change.md -->
  * Add support for `RefundPayment` method on resource `Terminal.Reader`
  * Add support for `CustomFields` on `Checkout.SessionCreateOptions`, `Checkout.Session`, `PaymentLinkCreateOptions`, `PaymentLinkUpdateOptions`, and `PaymentLink`
  * Add support for `InteracPresent` on `TestHelpersTerminal.ReaderPresentPaymentMethodOptions`
  * Change type of `Terminal.ReaderTypeOptions` from `literal('card_present')` to `enum('card_present'|'interac_present')`
  * Add support for `RefundPayment` on `Terminal.ReaderAction`
  * Update `ShippingAddress` on `SessionCustomTextOptions` and `PaymentLinkCustomTextOptions` to use `SessionCustomTextShippingAddressOptions` and `PaymentLinkCustomTextShippingAddressOptions` instead of shared `AddressOptions`. This did not work before and did not align with the API definitions (extension of https://github.com/stripe/stripe-dotnet/pull/2644).

## <a id="41-6-0"></a>41.6.0 - 2023-02-02
* [#2640](https://github.com/stripe/stripe-dotnet/pull/2640) API Updates <!-- .hark/changes/2023-02-02_richardm_api-updates.change.md -->
  * Add support for `Resume` method on resource `Subscription`
  * Add support for `PaymentLink` on `Checkout.SessionListOptions`
  * Add support for `TrialSettings` on `Checkout.SessionSubscriptionDataOptions`, `SubscriptionCreateOptions`, `SubscriptionUpdateOptions`, and `Subscription`
  * Add support for `ShippingCost` on `CreditNoteCreateOptions`, `CreditNotePreviewLinesOptions`, `CreditNotePreviewOptions`, `CreditNote`, `InvoiceCreateOptions`, `InvoiceUpdateOptions`, and `Invoice`
  * Add support for `AmountShipping` on `CreditNote` and `Invoice`
  * Add support for `ShippingDetails` on `InvoiceCreateOptions`, `InvoiceUpdateOptions`, and `Invoice`
  * Add support for `SubscriptionResumeAt` on `InvoiceUpcomingLinesOptions` and `InvoiceUpcomingOptions`
  * Add support for `InvoiceCreation` on `PaymentLinkCreateOptions`, `PaymentLinkUpdateOptions`, and `PaymentLink`

## <a id="41-5-0"></a>41.5.0 - 2023-01-19
* [#2622](https://github.com/stripe/stripe-dotnet/pull/2622) Fix missing IDisposable using <!-- .hark/changes/2023-01-10_richardm_fix-missing-idisposable.change.md -->
* [#2633](https://github.com/stripe/stripe-dotnet/pull/2633) API Updates <!-- .hark/changes/2023-01-19_pakrym_api-updates.change.md -->
  * Add support for `VerificationSession` on `EphemeralKeyCreateOptions`

## <a id="41-4-0"></a>41.4.0 - 2023-01-05
* [#2629](https://github.com/stripe/stripe-dotnet/pull/2629) API Updates <!-- .hark/changes/2023-01-05_anniel_api-updates.change.md -->
  * Add support for `CardIssuing` on `Issuing.CardholderIndividual`

## <a id="41-3-0"></a>41.3.0 - 2022-12-22
* [#2625](https://github.com/stripe/stripe-dotnet/pull/2625) Stop `FileService` from mutating its `RequestOptions` argument <!-- .hark/changes/2022-12-21_richardm_stop-fileservice-mutating.change.md -->
* [#2626](https://github.com/stripe/stripe-dotnet/pull/2626) API Updates <!-- .hark/changes/2022-12-22_richardm_api-updates.change.md -->
  * Add support for `UsingMerchantDefault` on `CashBalanceSettings`

## <a id="41-2-0"></a>41.2.0 - 2022-12-06
* [#2614](https://github.com/stripe/stripe-dotnet/pull/2614) API Updates <!-- .hark/changes/2022-12-06_richardm_api-updates.change.md -->
  * Add support for `FlowData` on `BillingPortal.SessionCreateOptions`
  * Add support for `Flow` on `BillingPortal.Session`
* [#2613](https://github.com/stripe/stripe-dotnet/pull/2613) API Updates <!-- .hark/changes/2022-12-06_richardm_api-updates2.change.md -->
  * Add support for `IndiaInternationalPayments` on `AccountCapabilitiesOptions` and `AccountCapabilities`
  * Add support for `InvoiceCreation` on `Checkout.SessionCreateOptions` and `Checkout.Session`
  * Add support for `Invoice` on `Checkout.Session`
  * Add support for `Metadata` on `SubscriptionSchedulePhasesItemsOptions` and `SubscriptionSchedulePhasesItems`

## <a id="41-1-0"></a>41.1.0 - 2022-11-17
* [#2610](https://github.com/stripe/stripe-dotnet/pull/2610) API Updates <!-- .hark/changes/2022-11-17_pakrym_api-updates.change.md -->
  * Add support for `HostedInstructionsUrl` on `PaymentIntentNextActionWechatPayDisplayQrCode`
* [#2609](https://github.com/stripe/stripe-dotnet/pull/2609) API Updates <!-- .hark/changes/2022-11-17_pakrym_api-updates2.change.md -->
  * Add support for `CustomText` on `Checkout.SessionCreateOptions`, `Checkout.Session`, `PaymentLinkCreateOptions`, `PaymentLinkUpdateOptions`, and `PaymentLink`
  * Add support for `HostedInstructionsUrl` on `PaymentIntentNextActionPaynowDisplayQrCode`

## <a id="41-0-0"></a>41.0.0 - 2022-11-16
This release changes the pinned API version to `2022-11-15`.

Breaking changes that arose during code generation of the library that we postponed for the next major version. For changes to the Stripe products, read more at https://docs.stripe.com/changelog/2022-11-15.

"⚠️" symbol highlights breaking changes.

⚠️ Removed

⚠️ Changed

* [#2587](https://github.com/stripe/stripe-dotnet/pull/2587) Removed deprecated `SessionSubscriptionDataOptions.Items` property. <!-- .hark/changes/2022-10-12_anniel_removed-deprecated-sessionsubsc.change.md -->
* [#2587](https://github.com/stripe/stripe-dotnet/pull/2587) Removed `LineItem.Product` property that was released by mistake. <!-- .hark/changes/2022-10-12_anniel_removed-lineitem-product.change.md -->
* [#2588](https://github.com/stripe/stripe-dotnet/pull/2588) Removed deprecated `Sku` resource <!-- .hark/changes/2022-10-17_anniel_removed-deprecated-sku.change.md -->
* [#2588](https://github.com/stripe/stripe-dotnet/pull/2588) Removed unused `SessionDisplayItem` class. <!-- .hark/changes/2022-10-17_anniel_removed-unused-sessiondispl.change.md -->
* [#2588](https://github.com/stripe/stripe-dotnet/pull/2588) Removed unused `SessionDisplayItemCustom` class. <!-- .hark/changes/2022-10-17_anniel_removed-unused-sessiondispl2.change.md -->
* [#2605](https://github.com/stripe/stripe-dotnet/pull/2605) Remove support for `TosShownAndAccepted` on `Checkout.SessionPaymentMethodOptionsPaynowOptions`. The property was mistakenly released and never worked. <!-- .hark/changes/2022-11-10_anniel_remove-support-tosshownanda.change.md -->
* `IncrementalAuthorizationSupported` and `OvercaptureSupported` become non-nullable in `ChargePaymentMethodDetailsCardPresent`. <!-- .hark/changes/2022-11-16_unknown_incrementala-overcaptures-become.change.md -->
* Removed `Charges` field on `PaymentIntent` and replace it with `LatestCharge`. (https://github.com/stripe/stripe-dotnet/pull/2604) <!-- .hark/changes/2022-11-16_unknown_removed-charges-field.change.md -->
* Removed deprecated `Amount`, `Currency`, `Description`, `Images`, `Name` properties from `SessionLineItemOptions` (https://github.com/stripe/stripe-dotnet/pull/2604) <!-- .hark/changes/2022-11-16_unknown_removed-deprecated-amount.change.md -->

## <a id="40-16-0"></a>40.16.0 - 2022-11-08
* [#2598](https://github.com/stripe/stripe-dotnet/pull/2598) Next major release changes <!-- .hark/changes/2022-11-04_pakrym_next-major-release.change.md -->
* [#2602](https://github.com/stripe/stripe-dotnet/pull/2602) API Updates <!-- .hark/changes/2022-11-07_pakrym_api-updates.change.md -->
  * Add support for `ReasonMessage` on `Issuing.AuthorizationRequestHistory`

## <a id="40-15-0"></a>40.15.0 - 2022-11-03
* [#2596](https://github.com/stripe/stripe-dotnet/pull/2596) API Updates <!-- .hark/changes/2022-11-02_kamil_api-updates.change.md -->
  * Add support for `OnBehalfOf` on `Checkout.SessionSubscriptionDataOptions`, `SubscriptionCreateOptions`, `SubscriptionScheduleDefaultSettingsOptions`, `SubscriptionScheduleDefaultSettings`, `SubscriptionSchedulePhasesOptions`, `SubscriptionSchedulePhases`, `SubscriptionUpdateOptions`, and `Subscription`
  * Add support for `TaxBehavior` and `TaxCode` on `InvoiceInvoiceItemsOptions`, `InvoiceItemCreateOptions`, and `InvoiceItemUpdateOptions`

## <a id="40-14-0"></a>40.14.0 - 2022-10-20
* [#2591](https://github.com/stripe/stripe-dotnet/pull/2591) API Updates <!-- .hark/changes/2022-10-20_richardm_api-updates.change.md -->
  * Add support for `Tipping` on `Terminal.ReaderActionProcessPaymentIntentProcessConfig` and `Terminal.ReaderProcessConfigOptions`

## <a id="40-13-0"></a>40.13.0 - 2022-10-13
* [#2586](https://github.com/stripe/stripe-dotnet/pull/2586) Add request_log_url on StripeError <!-- .hark/changes/2022-10-10_richardm_add-requestlogur-stripeerror.change.md -->
* [#2589](https://github.com/stripe/stripe-dotnet/pull/2589) API Updates <!-- .hark/changes/2022-10-13_richardm_api-updates.change.md -->
  * Add support for `NetworkData` on `Issuing.Authorization`

## <a id="40-12-0"></a>40.12.0 - 2022-10-06
* [#2584](https://github.com/stripe/stripe-dotnet/pull/2584) API Updates <!-- .hark/changes/2022-10-06_kamil_api-updates.change.md -->
  * Add support for `Klarna` on `SetupAttemptPaymentMethodDetails`

## <a id="40-11-0"></a>40.11.0 - 2022-09-29
* [#2580](https://github.com/stripe/stripe-dotnet/pull/2580) API Updates <!-- .hark/changes/2022-09-29_yejia_api-updates.change.md -->
  * Change type of `ChargePaymentMethodDetailsCardPresentIncrementalAuthorizationSupported` and `ChargePaymentMethodDetailsCardPresentOvercaptureSupported` from `nullable(boolean)` to `boolean`
  * Add support for `Created` on `Checkout.Session`
  * Add support for `SetupFutureUsage` on `PaymentIntentPaymentMethodOptionsPixOptions` and `PaymentIntentPaymentMethodOptionsPix`
  * Deprecate `SessionSubscriptionDataOptions.items` (use the `line_items` param instead). This will be removed in the next major version.

## <a id="40-10-0"></a>40.10.0 - 2022-09-22
* ⚠️ [#2578](https://github.com/stripe/stripe-dotnet/pull/2578) API Updates <!-- .hark/changes/2022-09-22_pakrym_api-updates.change.md -->
  * Add support for `TermsOfService` on `Checkout.SessionConsentCollectionOptions`, `Checkout.SessionConsentCollection`, `Checkout.SessionConsent`, `PaymentLinkConsentCollectionOptions`, and `PaymentLinkConsentCollection`
  * ⚠️  Remove support for `Plan` on `Checkout.SessionPaymentMethodOptionsCardInstallmentsOptions`. The property was mistakenly released and never worked.
  * Add support for `StatementDescriptor` on `PaymentIntentIncrementAuthorizationOptions`

## <a id="40-9-0"></a>40.9.0 - 2022-09-15
* [#2577](https://github.com/stripe/stripe-dotnet/pull/2577) API Updates <!-- .hark/changes/2022-09-15_kamil_api-updates.change.md -->
  * Add support for `Pix` on `ChargePaymentMethodDetails`, `Checkout.SessionPaymentMethodOptionsOptions`, `Checkout.SessionPaymentMethodOptions`, `PaymentIntentPaymentMethodDataOptions`, `PaymentIntentPaymentMethodOptionsOptions`, `PaymentIntentPaymentMethodOptions`, `PaymentMethodCreateOptions`, `PaymentMethod`, and `SetupIntentPaymentMethodDataOptions`
  * Add support for `FromInvoice` on `InvoiceCreateOptions` and `Invoice`
  * Add support for `LatestRevision` on `Invoice`
  * Add support for `Amount` on `Issuing.DisputeCreateOptions` and `Issuing.DisputeUpdateOptions`
  * Add support for `PixDisplayQrCode` on `PaymentIntentNextAction`
  * Add support for `Created` on `Treasury.CreditReversal` and `Treasury.DebitReversal`

## <a id="40-8-0"></a>40.8.0 - 2022-09-09
* [#2575](https://github.com/stripe/stripe-dotnet/pull/2575) API Updates <!-- .hark/changes/2022-09-09_yejia_api-updates.change.md -->
  * Add support for `RequireSignature` on `Issuing.CardShippingOptions` and `Issuing.CardShipping`

## <a id="40-7-0"></a>40.7.0 - 2022-09-06
* [#2574](https://github.com/stripe/stripe-dotnet/pull/2574) API Updates <!-- .hark/changes/2022-09-06_yejia_api-updates.change.md -->
  * Add support for new value `terminal_reader_splashscreen` on `FilePurpose`

## <a id="40-6-0"></a>40.6.0 - 2022-08-31
* [#2569](https://github.com/stripe/stripe-dotnet/pull/2569) Add test coverage using Coveralls <!-- .hark/changes/2022-08-29_anniel_add-test-coverage.change.md -->
* [#2570](https://github.com/stripe/stripe-dotnet/pull/2570) Update Coveralls command line arguments <!-- .hark/changes/2022-08-29_anniel_update-coveralls-command.change.md -->
* [#2573](https://github.com/stripe/stripe-dotnet/pull/2573) API Updates <!-- .hark/changes/2022-08-31_pakrym_api-updates.change.md -->
  * Add support for `Description` on `PaymentLinkSubscriptionDataOptions` and `PaymentLinkSubscriptionData`

## <a id="40-5-0"></a>40.5.0 - 2022-08-26
* [#2568](https://github.com/stripe/stripe-dotnet/pull/2568) API Updates <!-- .hark/changes/2022-08-26_dcr_api-updates.change.md -->
  * Add support for `LoginPage` on `BillingPortal.ConfigurationCreateOptions`, `BillingPortal.ConfigurationUpdateOptions`, and `BillingPortal.Configuration`
  * Add support for `Customs` and `PhoneNumber` on `Issuing.CardShippingOptions` and `Issuing.CardShipping`
  * Add support for `Description` on `QuoteSubscriptionDataOptions`, `QuoteSubscriptionData`, `SubscriptionScheduleDefaultSettingsOptions`, `SubscriptionScheduleDefaultSettings`, `SubscriptionSchedulePhasesOptions`, and `SubscriptionSchedulePhases`

## <a id="40-4-0"></a>40.4.0 - 2022-08-23
* [#2562](https://github.com/stripe/stripe-dotnet/pull/2562) Add beta README.md section <!-- .hark/changes/2022-08-23_pakrym_add-beta-readme.change.md -->
* [#2564](https://github.com/stripe/stripe-dotnet/pull/2564) API Updates <!-- .hark/changes/2022-08-23_dcr_api-updates.change.md -->
  * Change the return type of `CustomerService.FundCashBalance` test helper from `CustomerBalanceTransaction` to `CustomerCashBalanceTransaction`.
    * This would generally be considered a breaking change, but we've worked with all existing users to migrate and are comfortable releasing this as a minor as it is solely a test helper method. This was essentially broken prior to this change.

## <a id="40-3-0"></a>40.3.0 - 2022-08-19
* [#2558](https://github.com/stripe/stripe-dotnet/pull/2558) Update README.md <!-- .hark/changes/2022-08-16_remi_update-readme-md.change.md -->
* [#2559](https://github.com/stripe/stripe-dotnet/pull/2559) Add a support section to the readme <!-- .hark/changes/2022-08-17_ramya_add-support-section.change.md -->
* [#2560](https://github.com/stripe/stripe-dotnet/pull/2560) API Updates <!-- .hark/changes/2022-08-19_kamil_api-updates.change.md -->
  * Add support for new resource `CustomerCashBalanceTransaction`
  * Add support for `Currency` on `PaymentLink`
  * Add support for `Network` on `SetupIntentPaymentMethodOptionsCardOptions`, `SubscriptionPaymentSettingsPaymentMethodOptionsCardOptions`, and `SubscriptionPaymentSettingsPaymentMethodOptionsCard`

## <a id="40-2-0"></a>40.2.0 - 2022-08-11
* [#2554](https://github.com/stripe/stripe-dotnet/pull/2554) Add test for FileCreation from base64 in memory <!-- .hark/changes/2022-08-09_pakrym_add-test-filecreation.change.md -->
* [#2555](https://github.com/stripe/stripe-dotnet/pull/2555) Set MaxDepth for serialization and deserialization <!-- .hark/changes/2022-08-10_pakrym_set-maxdepth-serializatio.change.md -->
* [#2556](https://github.com/stripe/stripe-dotnet/pull/2556) API Updates <!-- .hark/changes/2022-08-11_anniel_api-updates.change.md -->
  * Add support for `PaymentMethodCollection` on `Checkout.SessionCreateOptions`, `Checkout.Session`, `PaymentLinkCreateOptions`, `PaymentLinkUpdateOptions`, and `PaymentLink`

## <a id="40-1-0"></a>40.1.0 - 2022-08-09
* [#2551](https://github.com/stripe/stripe-dotnet/pull/2551) API Updates <!-- .hark/changes/2022-08-05_pakrym_api-updates.change.md -->
  * Add support for `ExpiresAt` on `Apps.SecretCreateOptions` and `Apps.Secret`
* [#2553](https://github.com/stripe/stripe-dotnet/pull/2553) API Updates <!-- .hark/changes/2022-08-09_yejia_api-updates.change.md -->
  * Add support for `ProcessConfig` on `Terminal.ReaderActionProcessPaymentIntent`

## <a id="40-0-0"></a>40.0.0 - 2022-08-02
This release changes the pinned API version to `2022-08-01`.

This release includes breaking changes resulting from:

"⚠️" symbol highlights breaking changes.

* Cleaning up the SDK to remove deprecated/unused APIs and rename classes/methods/properties to sync with product APIs. Read more detailed description at https://github.com/stripe/stripe-dotnet/wiki/Migration-guide-for-v40. <!-- .hark/changes/2022-08-02_unknown_cleaning-up-sdk.change.md -->
* Moving to use the new API version "2022-08-01". To learn more about these changes to Stripe products, see https://docs.stripe.com/changelog/2022-08-01 <!-- .hark/changes/2022-08-02_unknown_moving-use-new.change.md -->
* [#2547](https://github.com/stripe/stripe-dotnet/pull/2547) Next major release changes <!-- .hark/changes/2022-08-01_pakrym_next-major-release.change.md -->
* [#2549](https://github.com/stripe/stripe-dotnet/pull/2549) API Updates <!-- .hark/changes/2022-08-02_pakrym_api-updates.change.md -->

### Added
* Add `DataString`, `NativeUrl`, and `StatementDescriptor` properties to `SourceAlipay` entity. <!-- .hark/changes/2022-08-02_unknown_add-datastring-nativeurl.change.md -->
* Add `Description`, `Iin`, and `Issuer` properties to `SourceCard` and `SourceCardPresent` entities. <!-- .hark/changes/2022-08-02_unknown_add-description-iin.change.md -->
* Add `Name` property to `SourceThreeDSecure` entity. <!-- .hark/changes/2022-08-02_unknown_add-name-property.change.md -->
* Add `Reference` and `StatementDescriptor` properties to `SourceEps` entity. <!-- .hark/changes/2022-08-02_unknown_add-reference-statementdes.change.md -->
* Add `RefundAccountHolderName`, `RefundAccountHolderType`, and `RefundRoutingNumber` properties to `SourceAchCreditTransfer` entity. <!-- .hark/changes/2022-08-02_unknown_add-refundaccoun-refundaccoun.change.md -->
* Add `RefundAccountHolderAddressCity`, `RefundAccountHolderAddressCountry`, `RefundAccountHolderAddressLine1`, `RefundAccountHolderAddressLine2`, `RefundAccountHolderAddressPostalCode`, `RefundAccountHolderAddressState`, `RefundAccountHolderName` and `RefundIban` properties to `SourceMultibanco` and `SourceSepaCreditTransfer` entities. <!-- .hark/changes/2022-08-02_unknown_add-refundaccoun-refundaccoun2.change.md -->
* Add `StatementDescriptor` property to `SourceBancontact`,`SourceGiropay`, `SourceIdeal`, and `SourceSofort` entities. <!-- .hark/changes/2022-08-02_unknown_add-statementdes-property.change.md -->
* Add support for `ShippingCost` and `ShippingDetails` on `Checkout.Session` <!-- .hark/changes/2022-08-02_unknown_add-support-shippingcost.change.md -->

### ⚠️ Changed
* Change `Amount` property in `Dispute` and `PaymentIntentAmountDetailsTip` entities to be non-nullable. The field is required. <!-- .hark/changes/2022-08-02_unknown_change-amount-property.change.md -->
* Change `AmountSubtotal` and `AmountTotal` properties in `LineItem` entity to be non-nullable. The fields are required. <!-- .hark/changes/2022-08-02_unknown_change-amountsubtot-amounttotal.change.md -->
* ⚠️ Change `Application` property in `BillingPortal.Configuration` entity to be expandable. <!-- .hark/changes/2022-08-02_unknown_change-application-property.change.md -->
* Change `Delinquent` property in `Customer` entity to be nullable. <!-- .hark/changes/2022-08-02_unknown_change-delinquent-property.change.md -->
* Change `Director`, `Executive`, `Owner`, and `Representative` properties in `PersonRelationship` to be nullable. <!-- .hark/changes/2022-08-02_unknown_change-director-executive.change.md -->
* ⚠️ Change `Location` property in `Reader` and `Terminal.Reader` entities to be expandable. <!-- .hark/changes/2022-08-02_unknown_change-location-property.change.md -->
* ⚠️ Change type of `ExpMonth` and `ExpYear` properties in `ExternalAccountUpdateOptions` and `TokenCardOptions` to `string`. <!-- .hark/changes/2022-08-02_unknown_change-type-expmonth.change.md -->
* ⚠️ Change type of `Start` and `End` property in `InvoiceItemPeriod` and `InvoiceLineItemPeriod` entities to `DateTime`. <!-- .hark/changes/2022-08-02_unknown_change-type-start.change.md -->
* ⚠️ Change type of `StartDate` property in `SubscriptionSchedulePhaseOptions` to union of date and string. This supports `"now"` as a valid value. <!-- .hark/changes/2022-08-02_unknown_change-type-startdate.change.md -->
* ⚠️ Change type of `Timestamp` property in `UsageRecordCreateOptions` to union of date and string. This supports `"now"` as a valid value. <!-- .hark/changes/2022-08-02_unknown_change-type-timestamp.change.md -->
* ⚠️ Rename `BalanceDetails` to `BalanceIssuing`. Rename type of `Balance.Issuing` property. <!-- .hark/changes/2022-08-02_unknown_rename-balancedetai-balanceissui.change.md -->

### ⚠️ Removed
* ⚠️ Remove `AssociatedObjects` array property from `EphemeralKey` entity. The field was undocumented and unsupported. <!-- .hark/changes/2022-08-02_unknown_remove-associatedob-array.change.md -->
* ⚠️ Remove `CustomerPaymentSettingsOptions`, `CustomerPaymentSettingsPaymentMethodOptionsBancontactOptions`, `CustomerPaymentSettingsPaymentMethodOptionsCardOptions`, and `CustomerPaymentSettingsPaymentMethodOptionsOptions`. <!-- .hark/changes/2022-08-02_unknown_remove-customerpaym-customerpaym.change.md -->
* ⚠️ Remove `DefaultSourceType` property from `Customer` entity. The field was undocumented and unsupported. <!-- .hark/changes/2022-08-02_unknown_remove-defaultsourc-property.change.md -->
* ⚠️ Remove `EphemeralKeyAssociatedObject` entity. <!-- .hark/changes/2022-08-02_unknown_remove-ephemeralkey-entity.change.md -->
* ⚠️ Remove `IncorporationArticle`,  `IncorporationDocument`, `PaymentProviderTransfer`, and `ProductFeed` from `FilePurpose` constants. The values are no longer in use. <!-- .hark/changes/2022-08-02_unknown_remove-incorporatio-incorporatio.change.md -->
* ⚠️ Remove `Order` and `OrderItem` resources and APIs as those have been deprecated for multiple years. <!-- .hark/changes/2022-08-02_unknown_remove-order-orderitem.change.md -->
  * Remove `OrderPaymentSucceeded`, `OrderUpdated`, and `OrderReturnCreated` event constants. These events are deprecated.
  * Remove `Order` and `OrderId` properties in `Charge` entity. The property was deprecated.
* ⚠️ Remove `Quantity` and `TrialEnd` properties in `CustomerCreateOptions`. The fields are not supported in the operation. <!-- .hark/changes/2022-08-02_unknown_remove-quantity-trialend.change.md -->
* ⚠️ Remove `QuoteFinalizeQuoteOptions`. The options weren't used anymore. <!-- .hark/changes/2022-08-02_unknown_remove-quotefinaliz-options.change.md -->
* ⚠️ Remove `RedirectUrl` from `LoginLinkCreateOptions`. The property was deprecated. <!-- .hark/changes/2022-08-02_unknown_remove-redirecturl-loginlinkcre.change.md -->
* ⚠️ Remove `TrialEnd` property in `CustomerUpdateOptions`. The property was not supported in the operation. <!-- .hark/changes/2022-08-02_unknown_remove-trialend-property.change.md -->

## <a id="39-126-0"></a>39.126.0 - 2022-07-26
* [#2544](https://github.com/stripe/stripe-dotnet/pull/2544) API Updates <!-- .hark/changes/2022-07-26_dcr_api-updates.change.md -->
  * Add support for `CustomerBalance` on `Checkout.SessionPaymentMethodOptionsOptions` and `Checkout.SessionPaymentMethodOptions`

## <a id="39-125-0"></a>39.125.0 - 2022-07-25
* [#2543](https://github.com/stripe/stripe-dotnet/pull/2543) API Updates <!-- .hark/changes/2022-07-25_dcr_api-updates.change.md -->
  * Add support for `Installments` on `Checkout.SessionPaymentMethodOptionsCardOptions`, `Checkout.SessionPaymentMethodOptionsCard`, `InvoicePaymentSettingsPaymentMethodOptionsCardOptions`, and `InvoicePaymentSettingsPaymentMethodOptionsCard`
  * Add support for `DefaultCurrency` and `InvoiceCreditBalance` on `Customer`
  * Add support for `Currency` on `InvoiceCreateOptions`
  * Add support for `DefaultMandate` on `InvoicePaymentSettingsOptions` and `InvoicePaymentSettings`
  * Add support for `Mandate` on `InvoicePayOptions`

## <a id="39-124-0"></a>39.124.0 - 2022-07-18
* [#2534](https://github.com/stripe/stripe-dotnet/pull/2534) API Updates <!-- .hark/changes/2022-07-18_pakrym_api-updates.change.md -->
  * Add support for `BlikPayments` on `AccountCapabilitiesOptions` and `AccountCapabilities`
  * Add support for `Blik` on `ChargePaymentMethodDetails`, `MandatePaymentMethodDetails`, `PaymentIntentPaymentMethodDataOptions`, `PaymentIntentPaymentMethodOptionsOptions`, `PaymentIntentPaymentMethodOptions`, `PaymentMethodCreateOptions`, `PaymentMethodUpdateOptions`, `PaymentMethod`, `SetupAttemptPaymentMethodDetails`, `SetupIntentPaymentMethodDataOptions`, `SetupIntentPaymentMethodOptionsOptions`, and `SetupIntentPaymentMethodOptions`
  * Change type of `Checkout.SessionConsentCollectionPromotionsOptions`, `Checkout.SessionConsentCollectionPromotions`, `PaymentLinkConsentCollectionPromotionsOptions`, and `PaymentLinkConsentCollectionPromotions` from `literal('auto')` to `enum('auto'|'none')`

## <a id="39-123-0"></a>39.123.0 - 2022-07-12
* [#2530](https://github.com/stripe/stripe-dotnet/pull/2530) API Updates <!-- .hark/changes/2022-07-12_yejia_api-updates.change.md -->
  * Add support for `CustomerDetails` on `Checkout.SessionListOptions`

## <a id="39-122-0"></a>39.122.0 - 2022-07-07
* [#2526](https://github.com/stripe/stripe-dotnet/pull/2526) API Updates <!-- .hark/changes/2022-07-06_pakrym_api-updates.change.md -->
  * Add support for `Customer` on `Checkout.SessionListOptions` and `RefundCreateOptions`
  * Add support for `Currency` and `Origin` on `RefundCreateOptions`
* [#2528](https://github.com/stripe/stripe-dotnet/pull/2528) API Updates <!-- .hark/changes/2022-07-07_pakrym_api-updates.change.md -->
  * Add support for `Currency` on `Checkout.SessionCreateOptions`, `InvoiceUpcomingLinesOptions`, `InvoiceUpcomingOptions`, `PaymentLinkCreateOptions`, `SubscriptionCreateOptions`, `SubscriptionSchedulePhasesOptions`, `SubscriptionSchedulePhases`, and `Subscription`
  * Add support for `CurrencyOptions` on `Checkout.SessionShippingOptionsShippingRateDataFixedAmountOptions`, `CouponCreateOptions`, `CouponUpdateOptions`, `Coupon`, `OrderShippingCostShippingRateDataFixedAmountOptions`, `PriceCreateOptions`, `PriceUpdateOptions`, `Price`, `ProductDefaultPriceDataOptions`, `PromotionCodeRestrictionsOptions`, `PromotionCodeRestrictions`, `ShippingRateFixedAmountOptions`, and `ShippingRateFixedAmount`
  * Add support for `Restrictions` on `PromotionCodeUpdateOptions`
  * Add support for `FixedAmount` and `TaxBehavior` on `ShippingRateUpdateOptions`

## <a id="39-121-0"></a>39.121.0 - 2022-06-29
* [#2524](https://github.com/stripe/stripe-dotnet/pull/2524) API Updates <!-- .hark/changes/2022-06-29_dcr_api-updates.change.md -->
  * Add support for `DeliverCard`, `FailCard`, `ReturnCard`, and `ShipCard` test helper methods on resource `Issuing.Card`
  * Change type of `PaymentLinkPaymentMethodTypesOptions` and `PaymentLinkPaymentMethodTypes` from `literal('card')` to `enum`
  * Add support for `HostedRegulatoryReceiptUrl` on `Treasury.ReceivedCredit` and `Treasury.ReceivedDebit`

## <a id="39-120-0"></a>39.120.0 - 2022-06-23
* [#2509](https://github.com/stripe/stripe-dotnet/pull/2509) Document how to access unsupported parameters and properties <!-- .hark/changes/2022-06-21_remi_document-how-access.change.md -->
* [#2516](https://github.com/stripe/stripe-dotnet/pull/2516) chore: Remove empty file. <!-- .hark/changes/2022-06-22_dcr_chore-remove-empty.change.md -->
* [#2517](https://github.com/stripe/stripe-dotnet/pull/2517) Use the generated API version <!-- .hark/changes/2022-06-22_pakrym_use-generated-api.change.md -->
* [#2518](https://github.com/stripe/stripe-dotnet/pull/2518) API Updates <!-- .hark/changes/2022-06-23_dcr_api-updates.change.md -->
  * Add support for `CaptureMethod` on `PaymentIntentConfirmOptions` and `PaymentIntentUpdateOptions`
* [#2513](https://github.com/stripe/stripe-dotnet/pull/2513) API Updates <!-- .hark/changes/2022-06-23_dcr_api-updates2.change.md -->
  * Add support for `PromptpayPayments` on `AccountCapabilitiesOptions` and `AccountCapabilities`
  * Add support for `Promptpay` on `ChargePaymentMethodDetails`, `PaymentIntentPaymentMethodDataOptions`, `PaymentIntentPaymentMethodOptionsOptions`, `PaymentIntentPaymentMethodOptions`, `PaymentMethodCreateOptions`, `PaymentMethod`, and `SetupIntentPaymentMethodDataOptions`
  * Add support for `SubtotalExcludingTax` on `CreditNote` and `Invoice`
  * Add support for `AmountExcludingTax` and `UnitAmountExcludingTax` on `CreditNoteLineItem` and `InvoiceLineItem`
  * Add support for `RenderingOptions` on `InvoiceCreateOptions` and `InvoiceUpdateOptions`
  * Add support for `TotalExcludingTax` on `Invoice`
  * Add support for `AutomaticPaymentMethods` on `OrderPaymentSettings`
  * Add support for `PromptpayDisplayQrCode` on `PaymentIntentNextAction`

## <a id="39-119-0"></a>39.119.0 - 2022-06-17
* [#2506](https://github.com/stripe/stripe-dotnet/pull/2506) Support updating pre-release versions <!-- .hark/changes/2022-06-14_pakrym_support-updating-pre.change.md -->
* [#2507](https://github.com/stripe/stripe-dotnet/pull/2507) Trigger workflows on beta branches <!-- .hark/changes/2022-06-14_pakrym_trigger-workflows-beta.change.md -->
* [#2508](https://github.com/stripe/stripe-dotnet/pull/2508) API Updates <!-- .hark/changes/2022-06-17_kamil_api-updates.change.md -->
  * Add support for `FundCashBalance` test helper method on resource `Customer`
  * Add support for `StatementDescriptorPrefixKana` and `StatementDescriptorPrefixKanji` on `AccountSettingsCardPaymentsOptions`, `AccountSettingsCardPayments`, and `AccountSettingsPayments`
  * Add support for `StatementDescriptorSuffixKana` and `StatementDescriptorSuffixKanji` on `Checkout.SessionPaymentMethodOptionsCardOptions`, `Checkout.SessionPaymentMethodOptionsCard`, `PaymentIntentPaymentMethodOptionsCardOptions`, and `PaymentIntentPaymentMethodOptionsCard`
  * Add support for `TotalExcludingTax` on `CreditNote`
  * Change type of `CustomerInvoiceSettingsRenderingOptionsOptions` from `rendering_options_param` to `emptyStringable(rendering_options_param)`
  * Add support for `RenderingOptions` on `CustomerInvoiceSettings` and `Invoice`

## <a id="39-118-0"></a>39.118.0 - 2022-06-09
* [#2503](https://github.com/stripe/stripe-dotnet/pull/2503) API Updates <!-- .hark/changes/2022-06-09_pakrym_api-updates.change.md -->
  * Add support for `Treasury` on `AccountSettingsOptions` and `AccountSettings`
  * Add support for `RenderingOptions` on `CustomerInvoiceSettingsOptions`
  * Add support for `EuBankTransfer` on `CustomerBankTransferOptions`, `InvoicePaymentSettingsPaymentMethodOptionsCustomerBalanceBankTransferOptions`, `InvoicePaymentSettingsPaymentMethodOptionsCustomerBalanceBankTransfer`, `OrderPaymentSettingsPaymentMethodOptionsCustomerBalanceBankTransferOptions`, `OrderPaymentSettingsPaymentMethodOptionsCustomerBalanceBankTransfer`, `PaymentIntentPaymentMethodOptionsCustomerBalanceBankTransferOptions`, `PaymentIntentPaymentMethodOptionsCustomerBalanceBankTransfer`, `SubscriptionPaymentSettingsPaymentMethodOptionsCustomerBalanceBankTransferOptions`, and `SubscriptionPaymentSettingsPaymentMethodOptionsCustomerBalanceBankTransfer`
  * Change type of `CustomerBankTransferRequestedAddressTypesOptions` from `literal('zengin')` to `enum('iban'|'sort_code'|'spei'|'zengin')`
  * Change type of `CustomerBankTransferTypeOptions`, `OrderPaymentSettingsPaymentMethodOptionsCustomerBalanceBankTransferTypeOptions`, `OrderPaymentSettingsPaymentMethodOptionsCustomerBalanceBankTransferType`, `PaymentIntentNextActionDisplayBankTransferInstructionsType`, `PaymentIntentPaymentMethodOptionsCustomerBalanceBankTransferTypeOptions`, and `PaymentIntentPaymentMethodOptionsCustomerBalanceBankTransferType` from `literal('jp_bank_transfer')` to `enum('eu_bank_transfer'|'gb_bank_transfer'|'jp_bank_transfer'|'mx_bank_transfer')`
  * Add support for `Iban`, `SortCode`, and `Spei` on `FundingInstructionsBankTransferFinancialAddresses` and `PaymentIntentNextActionDisplayBankTransferInstructionsFinancialAddresses`
  * Change type of `OrderPaymentSettingsPaymentMethodOptionsCustomerBalanceBankTransferRequestedAddressTypesOptions`, `OrderPaymentSettingsPaymentMethodOptionsCustomerBalanceBankTransferRequestedAddressTypes`, `PaymentIntentPaymentMethodOptionsCustomerBalanceBankTransferRequestedAddressTypesOptions`, and `PaymentIntentPaymentMethodOptionsCustomerBalanceBankTransferRequestedAddressTypes` from `literal('zengin')` to `enum`
  * Add support for `CustomUnitAmount` on `PriceCreateOptions` and `Price`

## <a id="39-117-0"></a>39.117.0 - 2022-06-08
* [#2502](https://github.com/stripe/stripe-dotnet/pull/2502) API Updates <!-- .hark/changes/2022-06-08_pakrym_api-updates.change.md -->
  * Add support for `Affirm`, `Bancontact`, `Card`, `Ideal`, `P24`, and `Sofort` on `Checkout.SessionPaymentMethodOptionsOptions` and `Checkout.SessionPaymentMethodOptions`
  * Add support for `AfterpayClearpay`, `AuBecsDebit`, `BacsDebit`, `Eps`, `Fpx`, `Giropay`, `Grabpay`, `Klarna`, `Paynow`, and `SepaDebit` on `Checkout.SessionPaymentMethodOptionsOptions`
  * Add support for `SetupFutureUsage` on `Checkout.SessionPaymentMethodOptionsAcssDebitOptions`, `Checkout.SessionPaymentMethodOptionsAcssDebit`, `Checkout.SessionPaymentMethodOptionsAfterpayClearpay`, `Checkout.SessionPaymentMethodOptionsAlipayOptions`, `Checkout.SessionPaymentMethodOptionsAlipay`, `Checkout.SessionPaymentMethodOptionsAuBecsDebit`, `Checkout.SessionPaymentMethodOptionsBacsDebit`, `Checkout.SessionPaymentMethodOptionsBoletoOptions`, `Checkout.SessionPaymentMethodOptionsBoleto`, `Checkout.SessionPaymentMethodOptionsEps`, `Checkout.SessionPaymentMethodOptionsFpx`, `Checkout.SessionPaymentMethodOptionsGiropay`, `Checkout.SessionPaymentMethodOptionsGrabpay`, `Checkout.SessionPaymentMethodOptionsKlarna`, `Checkout.SessionPaymentMethodOptionsKonbiniOptions`, `Checkout.SessionPaymentMethodOptionsKonbini`, `Checkout.SessionPaymentMethodOptionsOxxoOptions`, `Checkout.SessionPaymentMethodOptionsOxxo`, `Checkout.SessionPaymentMethodOptionsPaynow`, `Checkout.SessionPaymentMethodOptionsSepaDebit`, `Checkout.SessionPaymentMethodOptionsUsBankAccountOptions`, `Checkout.SessionPaymentMethodOptionsUsBankAccount`, and `Checkout.SessionPaymentMethodOptionsWechatPayOptions`
  * Add support for `AttachToSelf` on `SetupAttempt`, `SetupIntentCreateOptions`, `SetupIntentListOptions`, and `SetupIntentUpdateOptions`
  * Add support for `FlowDirections` on `SetupAttempt`, `SetupIntentCreateOptions`, and `SetupIntentUpdateOptions`

## <a id="39-116-0"></a>39.116.0 - 2022-06-01
* [#2498](https://github.com/stripe/stripe-dotnet/pull/2498) API Updates <!-- .hark/changes/2022-06-01_dcr_api-updates.change.md -->
  * Add support for `RadarOptions` on `ChargeCreateOptions`, `Charge`, `PaymentIntentConfirmOptions`, `PaymentIntentCreateOptions`, `PaymentIntentPaymentMethodDataOptions`, `PaymentMethodCreateOptions`, `PaymentMethod`, and `SetupIntentPaymentMethodDataOptions`
  * Add support for `AccountHolderName`, `AccountNumber`, `AccountType`, `BankCode`, `BankName`, `BranchCode`, and `BranchName` on `FundingInstructionsBankTransferFinancialAddressesZengin` and `PaymentIntentNextActionDisplayBankTransferInstructionsFinancialAddressesZengin`
  * Change type of `OrderPaymentSettingsPaymentMethodOptionsCustomerBalanceBankTransferType` and `PaymentIntentPaymentMethodOptionsCustomerBalanceBankTransferType` from `enum` to `literal('jp_bank_transfer')`
  * Add support for `Network` on `SetupIntentPaymentMethodOptionsCard`

## <a id="39-115-0"></a>39.115.0 - 2022-05-26
* [#2494](https://github.com/stripe/stripe-dotnet/pull/2494) API Updates <!-- .hark/changes/2022-05-26_pakrym_api-updates.change.md -->
  * Add support for `AffirmPayments` and `LinkPayments` on `AccountCapabilitiesOptions` and `AccountCapabilities`
  * Add support for `IdNumberSecondary` on `AccountIndividualOptions`, `PersonCreateOptions`, `PersonUpdateOptions`, `TokenAccountIndividualOptions`, and `TokenPersonOptions`
  * Add support for `HostedInstructionsUrl` on `PaymentIntentNextActionDisplayBankTransferInstructions`
  * Add support for `IdNumberSecondaryProvided` on `Person`
  * Add support for `CardIssuing` on `Treasury.FinancialAccountFeaturesOptions` and `Treasury.FinancialAccountUpdateFeaturesOptions`

## <a id="39-114-0"></a>39.114.0 - 2022-05-23
* [#2492](https://github.com/stripe/stripe-dotnet/pull/2492) API Updates <!-- .hark/changes/2022-05-23_pakrym_api-updates.change.md -->
  * Add support for `Treasury` on `AccountCapabilitiesOptions` and `AccountCapabilities`

## <a id="39-113-0"></a>39.113.0 - 2022-05-23
* [#2490](https://github.com/stripe/stripe-dotnet/pull/2490) Do not create a symbol package now that symbols are embedded <!-- .hark/changes/2022-05-20_pakrym_do-create-symbol.change.md -->
* [#2491](https://github.com/stripe/stripe-dotnet/pull/2491) API Updates <!-- .hark/changes/2022-05-23_pakrym_api-updates2.change.md -->
  * Add support for new resource `Apps.Secret`
  * Add support for `Affirm` on `ChargePaymentMethodDetails`, `PaymentIntentPaymentMethodDataOptions`, `PaymentIntentPaymentMethodOptionsOptions`, `PaymentIntentPaymentMethodOptions`, `PaymentMethodCreateOptions`, `PaymentMethodUpdateOptions`, `PaymentMethod`, and `SetupIntentPaymentMethodDataOptions`
  * Add support for `Link` on `ChargePaymentMethodDetails`, `MandatePaymentMethodDetails`, `OrderPaymentSettingsPaymentMethodOptionsOptions`, `PaymentIntentPaymentMethodDataOptions`, `PaymentIntentPaymentMethodOptionsOptions`, `PaymentIntentPaymentMethodOptions`, `PaymentMethodCreateOptions`, `PaymentMethodUpdateOptions`, `PaymentMethod`, `SetupAttemptPaymentMethodDetails`, `SetupIntentPaymentMethodDataOptions`, `SetupIntentPaymentMethodOptionsOptions`, and `SetupIntentPaymentMethodOptions`

## <a id="39-112-0"></a>39.112.0 - 2022-05-19
* [#2485](https://github.com/stripe/stripe-dotnet/pull/2485) Add search methods to InvoiceService <!-- .hark/changes/2022-05-18_pakrym_add-search-methods.change.md -->
* [#2484](https://github.com/stripe/stripe-dotnet/pull/2484) Enable embedded symbols <!-- .hark/changes/2022-05-18_pakrym_enable-embedded-symbols.change.md -->
* [#2486](https://github.com/stripe/stripe-dotnet/pull/2486) Revert dotnet format changes <!-- .hark/changes/2022-05-18_pakrym_revert-dotnet-format.change.md -->
* [#2488](https://github.com/stripe/stripe-dotnet/pull/2488) Add Treasury webhook endpoints. <!-- .hark/changes/2022-05-19_dcr_add-treasury-webhook.change.md -->
  * Add event constants `TreasuryCheckDepositCanceled`, `TreasuryCheckDepositCreated`, `TreasuryCheckDepositProcessing`, `TreasuryCheckDepositReceived`, `TreasuryCheckDepositRequiresAction`, `TreasuryCheckDepositRequiresConfirmation`, `TreasuryCheckDepositReversed`, `Treasury.CreditReversalCreated`, `Treasury.CreditReversalPosted`, `Treasury.DebitReversalCompleted`, `Treasury.DebitReversalCreated`, `Treasury.DebitReversalInitialCreditGranted`, `Treasury.FinancialAccountClosed`, `Treasury.FinancialAccountCreated`, `Treasury.FinancialAccountFeaturesStatusUpdated`, `Treasury.InboundTransferCanceled`, `Treasury.InboundTransferCreated`, `Treasury.InboundTransferFailed`, `Treasury.InboundTransferSucceeded`, `Treasury.OutboundPaymentCanceled`, `Treasury.OutboundPaymentCreated`, `Treasury.OutboundPaymentExpectedArrivalDateUpdated`, `Treasury.OutboundPaymentFailed`, `Treasury.OutboundPaymentPosted`, `Treasury.OutboundPaymentReturned`, `Treasury.OutboundTransferCanceled`, `Treasury.OutboundTransferCreated`, `Treasury.OutboundTransferExpectedArrivalDateUpdated`, `Treasury.OutboundTransferFailed`, `Treasury.OutboundTransferPosted`, `Treasury.OutboundTransferReturned`, `Treasury.ReceivedCreditCreated`, `Treasury.ReceivedCreditFailed`, `Treasury.ReceivedCreditReversed`, `Treasury.ReceivedCreditSucceeded`, and `Treasury.ReceivedDebitCreated`.
* [#2487](https://github.com/stripe/stripe-dotnet/pull/2487) Set CheckEolTargetFramework to false <!-- .hark/changes/2022-05-19_pakrym_set-checkeoltarg-false.change.md -->
* [#2489](https://github.com/stripe/stripe-dotnet/pull/2489) API Updates <!-- .hark/changes/2022-05-19_pakrym_api-updates.change.md -->
  * Add support for new resources `Treasury.CreditReversal`, `Treasury.DebitReversal`, `Treasury.FinancialAccountFeatures`, `Treasury.FinancialAccount`, `Treasury.FlowDetails`, `Treasury.InboundTransfer`, `Treasury.OutboundPayment`, `Treasury.OutboundTransfer`, `Treasury.ReceivedCredit`, `Treasury.ReceivedDebit`, `Treasury.TransactionEntry`, and `Treasury.Transaction`
  * Add support for `RetrievePaymentMethod` method on resource `Customer`
  * Add support for `ListOwners` and `List` methods on resource `FinancialConnections.Account`
  * Change type of `BillingPortal.SessionReturnUrl` from `string` to `nullable(string)`
  * Add support for `AfterpayClearpay`, `AuBecsDebit`, `BacsDebit`, `Eps`, `Fpx`, `Giropay`, `Grabpay`, `Klarna`, `Paynow`, and `SepaDebit` on `Checkout.SessionPaymentMethodOptions`
  * Add support for `Treasury` on `Issuing.Authorization`, `Issuing.DisputeCreateOptions`, `Issuing.Dispute`, and `Issuing.Transaction`
  * Add support for `FinancialAccount` on `Issuing.CardCreateOptions` and `Issuing.Card`
  * Add support for `ClientSecret` on `Order`
  * Add support for `Networks` on `PaymentIntentPaymentMethodOptionsUsBankAccountOptions`, `PaymentMethodUsBankAccount`, and `SetupIntentPaymentMethodOptionsUsBankAccountOptions`
  * Add support for `AttachToSelf` and `FlowDirections` on `SetupIntent`
  * Add support for `SaveDefaultPaymentMethod` on `SubscriptionPaymentSettingsOptions` and `SubscriptionPaymentSettings`
  * Add support for `Czk` on `Terminal.ConfigurationTippingOptions` and `Terminal.ConfigurationTipping`

## <a id="39-111-0"></a>39.111.0 - 2022-05-11
* [#2478](https://github.com/stripe/stripe-dotnet/pull/2478) Make dotnet formatting faster <!-- .hark/changes/2022-05-11_pakrym_make-dotnet-formatting.change.md -->
* [#2479](https://github.com/stripe/stripe-dotnet/pull/2479) API Updates <!-- .hark/changes/2022-05-10_richardm_api-updates.change.md -->
  * Add support for `AmountDiscount`, `AmountTax`, and `Product` on `LineItem`
* [#2480](https://github.com/stripe/stripe-dotnet/pull/2480) API Updates <!-- .hark/changes/2022-05-11_richardm_api-updates.change.md -->
  * Add support for `Description` on `Checkout.SessionSubscriptionDataOptions`, `SubscriptionCreateOptions`, `SubscriptionUpdateOptions`, and `Subscription`
  * Add support for `ConsentCollection`, `PaymentIntentData`, `ShippingOptions`, `SubmitType`, and `TaxIdCollection` on `PaymentLinkCreateOptions` and `PaymentLink`
  * Add support for `CustomerCreation` on `PaymentLinkCreateOptions`, `PaymentLinkUpdateOptions`, and `PaymentLink`
  * Add support for `Metadata` on `SubscriptionSchedulePhasesOptions` and `SubscriptionSchedulePhases`

## <a id="39-110-0"></a>39.110.0 - 2022-05-05
* [#2475](https://github.com/stripe/stripe-dotnet/pull/2475) API Updates <!-- .hark/changes/2022-05-05_dcr_api-updates.change.md -->
  * Add support for `DefaultPriceData` on `ProductCreateOptions`
  * Add support for `DefaultPrice` on `ProductUpdateOptions` and `Product`
  * Add support for `InstructionsEmail` on `RefundCreateOptions` and `Refund`

## <a id="39-109-0"></a>39.109.0 - 2022-05-05
* [#2473](https://github.com/stripe/stripe-dotnet/pull/2473) API Updates <!-- .hark/changes/2022-05-04_dcr_api-updates.change.md -->
  * Add support for `RegisteredAddress` on `AccountIndividualOptions`, `PersonCreateOptions`, `PersonUpdateOptions`, `Person`, `TokenAccountIndividualOptions`, and `TokenPersonOptions`
  * Change type of `PaymentIntentAmountDetailsTipAmount` from `nullable(integer)` to `integer`
  * Add support for `PaymentMethodData` on `SetupIntentConfirmOptions`, `SetupIntentCreateOptions`, and `SetupIntentUpdateOptions`
* [#2474](https://github.com/stripe/stripe-dotnet/pull/2474) API Updates <!-- .hark/changes/2022-05-05_dcr_api-updates2.change.md -->
  * Add support for new resources `FinancialConnections.AccountOwner`, `FinancialConnections.AccountOwnership`, `FinancialConnections.Account`, and `FinancialConnections.Session`
  * Add support for `FinancialConnections` on `Checkout.SessionPaymentMethodOptionsUsBankAccountOptions`, `Checkout.SessionPaymentMethodOptionsUsBankAccount`, `InvoicePaymentSettingsPaymentMethodOptionsUsBankAccountOptions`, `InvoicePaymentSettingsPaymentMethodOptionsUsBankAccount`, `PaymentIntentPaymentMethodOptionsUsBankAccountOptions`, `PaymentIntentPaymentMethodOptionsUsBankAccount`, `SetupIntentPaymentMethodOptionsUsBankAccountOptions`, `SetupIntentPaymentMethodOptionsUsBankAccount`, `SubscriptionPaymentSettingsPaymentMethodOptionsUsBankAccountOptions`, and `SubscriptionPaymentSettingsPaymentMethodOptionsUsBankAccount`
  * Add support for `FinancialConnections.Account` on `PaymentIntentPaymentMethodDataUsBankAccountOptions`, `PaymentMethodUsBankAccountOptions`, `PaymentMethodUsBankAccount`, and `SetupIntentPaymentMethodDataUsBankAccountOptions`

## <a id="39-108-0"></a>39.108.0 - 2022-05-03
* [#2467](https://github.com/stripe/stripe-dotnet/pull/2467) Cleanup .NET project files <!-- .hark/changes/2022-04-25_pakrym_cleanup-net-project.change.md -->
* [#2468](https://github.com/stripe/stripe-dotnet/pull/2468) Harden ValidateSignature against invalid input <!-- .hark/changes/2022-04-25_pakrym_harden-validatesign-against.change.md -->
* [#2470](https://github.com/stripe/stripe-dotnet/pull/2470) Add missing payment links events <!-- .hark/changes/2022-04-27_dcr_add-missing-payment.change.md -->
* [#2472](https://github.com/stripe/stripe-dotnet/pull/2472) API Updates <!-- .hark/changes/2022-05-03_dcr_api-updates.change.md -->
  * Add support for new resource `CashBalance`
  * Change type of `BillingPortal.ConfigurationApplication` from `$Application` to `deletable($Application)`
  * Add support for `Alipay` on `Checkout.SessionPaymentMethodOptionsOptions` and `Checkout.SessionPaymentMethodOptions`
  * Add support for `CashBalance` on `Customer`
  * Add support for `Application` on `Invoice`, `Quote`, `SubscriptionSchedule`, and `Subscription`

## <a id="39-107-0"></a>39.107.0 - 2022-04-21
* [#2463](https://github.com/stripe/stripe-dotnet/pull/2463) API Updates <!-- .hark/changes/2022-04-21_richardm_api-updates.change.md -->
  * Add support for `Expire` test helper method on resource `Refund`

## <a id="39-106-0"></a>39.106.0 - 2022-04-20
* [#2459](https://github.com/stripe/stripe-dotnet/pull/2459) Auto-generate constant files for resource properties. <!-- .hark/changes/2022-04-19_richardm_auto-generate-constant.change.md -->
* [#2455](https://github.com/stripe/stripe-dotnet/pull/2455) API Updates <!-- .hark/changes/2022-04-19_richardm_api-updates.change.md -->
  * Add support for new resources `FundingInstructions` and `Terminal.Configuration`
  * Add support for `CreateFundingInstructions` method on resource `Customer`
  * Add support for `CustomerBalance` on `ChargePaymentMethodDetails`, `PaymentIntentPaymentMethodDataOptions`, `PaymentIntentPaymentMethodOptionsOptions`, `PaymentIntentPaymentMethodOptions`, `PaymentMethodCreateOptions`, and `PaymentMethod`
  * Add support for `CashBalance` on `CustomerCreateOptions` and `CustomerUpdateOptions`
  * Add support for `AmountDetails` on `PaymentIntent`
  * Add support for `DisplayBankTransferInstructions` on `PaymentIntentNextAction`
  * Add support for `ConfigurationOverrides` on `Terminal.LocationCreateOptions`, `Terminal.LocationUpdateOptions`, and `Terminal.Location`

## <a id="39-105-0"></a>39.105.0 - 2022-04-13
* [#2453](https://github.com/stripe/stripe-dotnet/pull/2453) API Updates <!-- .hark/changes/2022-04-13_richardm_api-updates.change.md -->
  * Add support for `IncrementAuthorization` method on resource `PaymentIntent`
  * Add support for `IncrementalAuthorizationSupported` on `ChargePaymentMethodDetailsCardPresent`
  * Add support for `RequestIncrementalAuthorizationSupport` on `PaymentIntentPaymentMethodOptionsCardPresentOptions` and `PaymentIntentPaymentMethodOptionsCardPresent`

## <a id="39-104-0"></a>39.104.0 - 2022-04-08
* [#2450](https://github.com/stripe/stripe-dotnet/pull/2450) API Updates <!-- .hark/changes/2022-04-08_kamil_api-updates.change.md -->
  * Add support for `ApplyCustomerBalance` method on resource `PaymentIntent`
  * Add `cash_balance.funds_available` event constant.

## <a id="39-103-0"></a>39.103.0 - 2022-04-01
* [#2446](https://github.com/stripe/stripe-dotnet/pull/2446) API Updates <!-- .hark/changes/2022-04-01_kamil_api-updates.change.md -->
  * Add support for `BankTransferPayments` on `AccountCapabilitiesOptions` and `AccountCapabilities`
  * Add support for `CaptureBefore` on `ChargePaymentMethodDetailsCardPresent`
  * Add support for `Address` and `Name` on `Checkout.SessionCustomerDetails`
  * Add support for `CustomerBalance` on `InvoicePaymentSettingsPaymentMethodOptionsOptions`, `InvoicePaymentSettingsPaymentMethodOptions`, `SubscriptionPaymentSettingsPaymentMethodOptionsOptions`, and `SubscriptionPaymentSettingsPaymentMethodOptions`
  * Add support for `RequestExtendedAuthorization` on `PaymentIntentPaymentMethodOptionsCardPresentOptions` and `PaymentIntentPaymentMethodOptionsCardPresent`
  * Add `payment_intent.partially_funded`, `terminal.reader.action_failed`, and `terminal.reader.action_succeeded` event constants.

## <a id="39-102-0"></a>39.102.0 - 2022-03-30
* [#2444](https://github.com/stripe/stripe-dotnet/pull/2444) API Updates <!-- .hark/changes/2022-03-29_pakrym_api-updates.change.md -->
  * Add support for `CancelAction`, `ProcessPaymentIntent`, `ProcessSetupIntent`, and `SetReaderDisplay` methods on resource `Terminal.Reader`
  * Add support for `Action` on `Terminal.Reader`

## <a id="39-101-0"></a>39.101.0 - 2022-03-29
* [#2443](https://github.com/stripe/stripe-dotnet/pull/2443) API Updates <!-- .hark/changes/2022-03-29_pakrym_api-updates2.change.md -->
  * Add support for Search API
     * Add support for `Search` method on resources `Charge`, `Customer`, `Invoice`, `PaymentIntent`, `Price`, `Product`, and `Subscription`

## <a id="39-100-0"></a>39.100.0 - 2022-03-25
* [#2442](https://github.com/stripe/stripe-dotnet/pull/2442) API Updates <!-- .hark/changes/2022-03-25_yejia_api-updates.change.md -->
  * Add support for PayNow and US Bank Accounts Debits payments
      * **Charge** ([API ref](https://stripe.com/docs/api/charges/object#charge_object-payment_method_details))
          * Add support for `Paynow` and `UsBankAccount` on `ChargePaymentMethodDetails`
      * **Mandate** ([API ref](https://stripe.com/docs/api/mandates/object#mandate_object-payment_method_details))
          * Add support for `UsBankAccount` on `MandatePaymentMethodDetails`
      * **Payment Intent** ([API ref](https://stripe.com/docs/api/payment_intents/object#payment_intent_object-payment_method_options))
          * Add support for `Paynow` and `UsBankAccount` on `PaymentIntentPaymentMethodOptions`, `PaymentIntentPaymentMethodOptionsOptions`, `PaymentIntentPaymentMethodDataOptions`
          * Add support for `PaynowDisplayQrCode` on `PaymentIntentNextAction`
      * **Setup Intent** ([API ref](https://stripe.com/docs/api/setup_intents/object#setup_intent_object-payment_method_options))
          * Add support for `UsBankAccount` on `SetupIntentPaymentMethodOptionsOptions` and `SetupIntentPaymentMethodOptions`
      * **Setup Attempt** ([API ref](https://stripe.com/docs/api/setup_attempts/object#setup_attempt_object-payment_method_details))
          * Add support for `UsBankAccount` on `SetupAttemptPaymentMethodDetails`
      * **Payment Method** ([API ref](https://stripe.com/docs/api/payment_methods/object#payment_method_object-paynow))
          * Add support for `Paynow` and `UsBankAccount` on `PaymentMethod` and `PaymentMethodCreateOptions`
          * Add support for `UsBankAccount` on `PaymentMethodUpdateOptions`
      * **Checkout Session** ([API ref](https://stripe.com/docs/api/checkout/sessions/create#create_checkout_session-payment_method_types))
          * Add support for `UsBankAccount` on `Checkout.SessionPaymentMethodOptions` and `Checkout.SessionPaymentMethodOptionsOptions`
      * **Invoice** ([API ref](https://stripe.com/docs/api/invoices/object#invoice_object-payment_settings-payment_method_types))
          * Add support for `UsBankAccount` on `InvoicePaymentSettingsPaymentMethodOptions` and `InvoicePaymentSettingsPaymentMethodOptionsOptions`
      * **Subscription** ([API ref](https://stripe.com/docs/api/subscriptions/object#subscription_object-payment_settings-payment_method_types))
          * Add support for `UsBankAccount` on `SubscriptionPaymentSettingsPaymentMethodOptions` and `SubscriptionPaymentSettingsPaymentMethodOptionsOptions`
      * **Account capabilities** ([API ref](https://stripe.com/docs/api/accounts/object#account_object-capabilities))
      * Add support for `PaynowPayments` and `UsBankAccountAchPayments` on `AccountCapabilities` and `AccountCapabilitiesParams`
  * Add support for `FailureBalanceTransaction` on `Charge`
  * Add support for `TestClock` on `SubscriptionListOptions`
  * Add support for `CaptureMethod` on `PaymentIntentPaymentMethodOptionsAfterpayClearpayOptions`, `PaymentIntentPaymentMethodOptionsAfterpayClearpay`, `PaymentIntentPaymentMethodOptionsCardOptions`, `PaymentIntentPaymentMethodOptionsCard`, `PaymentIntentPaymentMethodOptionsKlarnaOptions`, `PaymentIntentPaymentMethodOptionsKlarna`, and `PaymentIntentTypeSpecificPaymentMethodOptionsClient`
  * Add additional support for verify microdeposits on Payment Intent and Setup Intent ([API ref](https://stripe.com/docs/api/payment_intents/verify_microdeposits))
      * Add support for `DescriptorCode` on `PaymentIntentVerifyMicrodepositsOptions` and `SetupIntentVerifyMicrodepositsOptions`
      * Add support for `MicrodepositType` on `PaymentIntentNextActionVerifyWithMicrodeposits` and `SetupIntentNextActionVerifyWithMicrodeposits`

## <a id="39-99-0"></a>39.99.0 - 2022-03-23
* [#2441](https://github.com/stripe/stripe-dotnet/pull/2441) Add new TestClock webhook event constants. <!-- .hark/changes/2022-03-23_dcr_add-new-testclock.change.md -->
  * Add  `test_helpers.test_clock.advancing`, `test_helpers.test_clock.created`, `test_helpers.test_clock.deleted`, `test_helpers.test_clock.internal_failure`, and `test_helpers.test_clock.ready` events.
* [#2440](https://github.com/stripe/stripe-dotnet/pull/2440) API Updates <!-- .hark/changes/2022-03-23_dcr_api-updates.change.md -->
  * Add support for `Cancel` method on resource `Refund`
  * Add support for `TestClock` on `QuoteListOptions`

## <a id="39-98-0"></a>39.98.0 - 2022-03-18
* [#2437](https://github.com/stripe/stripe-dotnet/pull/2437) Add support for SearchResult objects <!-- .hark/changes/2022-03-15_pakrym_add-support-searchresult.change.md -->
* [#2438](https://github.com/stripe/stripe-dotnet/pull/2438) Add missing enums for File purpose <!-- .hark/changes/2022-03-18_richardm_add-missing-enums.change.md -->
* [#2439](https://github.com/stripe/stripe-dotnet/pull/2439) API Updates <!-- .hark/changes/2022-03-18_dcr_api-updates.change.md -->
  * Add support for `Status` on `Card`

## <a id="39-97-0"></a>39.97.0 - 2022-03-11
* [#2436](https://github.com/stripe/stripe-dotnet/pull/2436) API Updates <!-- .hark/changes/2022-03-11_kamil_api-updates.change.md -->
  * Add support for `Mandate` on `ChargePaymentMethodDetailsCard`
  * Add support for `MandateOptions` on `PaymentIntentPaymentMethodOptionsCardOptions`, `PaymentIntentPaymentMethodOptionsCard`, `SetupIntentPaymentMethodOptionsCardOptions`, and `SetupIntentPaymentMethodOptionsCard`
  * Add support for `CardAwaitNotification` on `PaymentIntentNextAction`
  * Add support for `CustomerNotification` on `PaymentIntentProcessingCard`

## <a id="39-96-0"></a>39.96.0 - 2022-03-09
* [#2435](https://github.com/stripe/stripe-dotnet/pull/2435) API Updates <!-- .hark/changes/2022-03-09_dcr_api-updates.change.md -->
  * Add support for `TestClock` on `CustomerListOptions`

## <a id="39-95-0"></a>39.95.0 - 2022-03-02
* [#2432](https://github.com/stripe/stripe-dotnet/pull/2432) API Updates <!-- .hark/changes/2022-03-02_dcr_api-updates.change.md -->
  * Add support for new resources `InvoiceLineItemProrationDetails` and `InvoiceLineItemProrationDetailsCreditedItems`
  * Add support for `ProrationDetails` on `InvoiceLineItem`

## <a id="39-94-0"></a>39.94.0 - 2022-03-01
* [#2430](https://github.com/stripe/stripe-dotnet/pull/2430) [#2431](https://github.com/stripe/stripe-dotnet/pull/2431) API Updates <!-- .hark/changes/2022-03-01_richardm_2431-api-updates.change.md -->
  * Add support for new resource `TestHelpers.TestClock`
  * Add support for `TestClock` on `CustomerCreateOptions`, `Customer`, `Invoice`, `InvoiceItem`, `QuoteCreateOptions`, `Quote`, `Subscription`, and `SubscriptionSchedule`
  * Add support for `PendingInvoiceItemsBehavior` on `InvoiceCreateOptions`
  * Change type of `ProductUrlOptions` from `string` to `emptyStringable(string)`
  * Add support for `NextAction` on `Refund`

## <a id="39-93-0"></a>39.93.0 - 2022-02-25
* [#2426](https://github.com/stripe/stripe-dotnet/pull/2426) API Updates <!-- .hark/changes/2022-02-26_richardm_api-updates.change.md -->
  * Add support for `KonbiniPayments` on `AccountCapabilitiesOptions`, `AccountCapabilitiesOptions`, and `AccountCapabilities`
  * Add support for `Konbini` on `ChargePaymentMethodDetails`, `Checkout.SessionPaymentMethodOptionsOptions`, `Checkout.SessionPaymentMethodOptions`, `InvoicePaymentSettingsPaymentMethodOptionsOptions`, `PaymentIntentPaymentMethodDataOptions`, `PaymentIntentPaymentMethodOptions`, `PaymentMethodCreateOptions`, `PaymentMethod`, `SubscriptionPaymentSettingsPaymentMethodOptionsOptions`, and `SubscriptionPaymentSettingsPaymentMethodOptions`
  * Add support for `KonbiniDisplayDetails` on `PaymentIntentNextAction`

## <a id="39-92-0"></a>39.92.0 - 2022-02-23
* [#2425](https://github.com/stripe/stripe-dotnet/pull/2425) API Updates <!-- .hark/changes/2022-02-23_yejia_api-updates.change.md -->
  * Add support for `SetupFutureUsage` on `PaymentIntentPaymentMethodOptions.*`

## <a id="39-91-0"></a>39.91.0 - 2022-02-16
* [#2421](https://github.com/stripe/stripe-dotnet/pull/2421) API Updates <!-- .hark/changes/2022-02-09_richardm_api-updates.change.md -->
  * Add support for `Pin` on `Issuing.CardUpdateOptions`
* [#2422](https://github.com/stripe/stripe-dotnet/pull/2422) API Updates <!-- .hark/changes/2022-02-16_yejia_api-updates.change.md -->
  * Add support for `VerifyMicrodeposits` method on resources `PaymentIntent` and `SetupIntent`

## <a id="39-90-0"></a>39.90.0 - 2022-02-06
* [#2411](https://github.com/stripe/stripe-dotnet/pull/2411) Add net60 and netcoreapp3.1 targets <!-- .hark/changes/2022-02-06_richardm_add-net60-netcoreapp3.change.md -->

## <a id="39-89-0"></a>39.89.0 - 2022-01-25
* [#2416](https://github.com/stripe/stripe-dotnet/pull/2416) API Updates <!-- .hark/changes/2022-01-25_yejia_api-updates.change.md -->
  * Add support for `PhoneNumberCollection` on `PaymentLinkCreateOptions` and `PaymentLink`

## <a id="39-88-0"></a>39.88.0 - 2022-01-20
* [#2415](https://github.com/stripe/stripe-dotnet/pull/2415) API Updates <!-- .hark/changes/2022-01-20_richardm_api-updates.change.md -->
  * Add support for new resource `PaymentLink`
  * Add support for `PaymentLink` on `Checkout.Session`

## <a id="39-87-0"></a>39.87.0 - 2022-01-19
* [#2414](https://github.com/stripe/stripe-dotnet/pull/2414) API Updates <!-- .hark/changes/2022-01-19_dcr_api-updates.change.md -->
  * Add support for `BacsDebit` and `Eps` on `PaymentIntentPaymentMethodOptionsOptions`, `PaymentIntentPaymentMethodOptionsOptions`, `PaymentIntentPaymentMethodOptionsOptions`, and `PaymentIntentPaymentMethodOptions`
  * Add support for `ImageUrlPng` and `ImageUrlSvg` on `PaymentIntentNextActionWechatPayDisplayQrCode`

## <a id="39-86-0"></a>39.86.0 - 2022-01-13
* [#2413](https://github.com/stripe/stripe-dotnet/pull/2413) API Updates <!-- .hark/changes/2022-01-13_dcr_api-updates.change.md -->
  * Add support for `PaidOutOfBand` on `Invoice`

## <a id="39-85-0"></a>39.85.0 - 2022-01-12
* [#2412](https://github.com/stripe/stripe-dotnet/pull/2412) API Updates <!-- .hark/changes/2022-01-12_dcr_api-updates.change.md -->
  * Add support for `CustomerCreation` on `Checkout.SessionCreateOptions` and `Checkout.Session`
  * Add support for `Fpx` and `Grabpay` on `PaymentIntentPaymentMethodOptionsOptions`,  and `PaymentIntentPaymentMethodOptions`
* [#2408](https://github.com/stripe/stripe-dotnet/pull/2408) API Updates <!-- .hark/changes/2022-01-12_richardm_api-updates.change.md -->
  * Add support for `MandateOptions` on `SubscriptionPaymentSettingsPaymentMethodOptionsCardOptions`, `SubscriptionPaymentSettingsPaymentMethodOptionsCardOptions`, and `SubscriptionPaymentSettingsPaymentMethodOptionsCard`

## <a id="39-84-0"></a>39.84.0 - 2021-12-22
* [#2404](https://github.com/stripe/stripe-dotnet/pull/2404) API Updates <!-- .hark/changes/2021-12-17_dcr_api-updates.change.md -->
  * Add support for `Processing` on `PaymentIntent`
* [#2406](https://github.com/stripe/stripe-dotnet/pull/2406) API Updates <!-- .hark/changes/2021-12-22_dcr_api-updates.change.md -->
  * Add support for `AuBecsDebit` on `PaymentIntentPaymentMethodOptionsOptions`, `PaymentIntentPaymentMethodOptionsOptions`, `PaymentIntentPaymentMethodOptionsOptions`, and `PaymentIntentPaymentMethodOptions`
* [#2405](https://github.com/stripe/stripe-dotnet/pull/2405) API Updates <!-- .hark/changes/2021-12-22_dcr_api-updates2.change.md -->
  * Add support for `Boleto` on `SetupAttemptPaymentMethodDetails`

## <a id="39-83-0"></a>39.83.0 - 2021-12-15
* [#2403](https://github.com/stripe/stripe-dotnet/pull/2403) API Updates <!-- .hark/changes/2021-12-15_yejia_api-updates.change.md -->
  * Add support for `SetupFutureUsage` on `PaymentIntentPaymentMethodOptionsCardOptions` and `PaymentIntentPaymentMethodOptionsCard`
  * Update comments for `Coupon`, `Customer`, `PersonRelationship`, and `PromotionCode` resources, and `PersonRelationshipOptions` and `TokenPersonRelationshipOptions` options

## <a id="39-82-0"></a>39.82.0 - 2021-12-09
* [#2402](https://github.com/stripe/stripe-dotnet/pull/2402) API Updates <!-- .hark/changes/2021-12-09_yejia_api-updates.change.md -->
  * Add support for `Metadata` on `BillingPortal.ConfigurationCreateOptions`, `BillingPortal.ConfigurationUpdateOptions`, and `BillingPortal.Configuration`

## <a id="39-81-0"></a>39.81.0 - 2021-12-09
* [#2401](https://github.com/stripe/stripe-dotnet/pull/2401) API Updates <!-- .hark/changes/2021-12-09_dcr_api-updates.change.md -->
  * Add support for `Giropay` on `PaymentIntentPaymentMethodOptionsOptions` and `PaymentIntentPaymentMethodOptions`
  * Update comment for `TaxId.Type` with new possible types

## <a id="39-80-0"></a>39.80.0 - 2021-11-19
* [#2398](https://github.com/stripe/stripe-dotnet/pull/2398) API Updates <!-- .hark/changes/2021-11-19_richardm_api-updates.change.md -->
  * Add support for `Wallets` on `Issuing.Card`

## <a id="39-79-0"></a>39.79.0 - 2021-11-17
* [#2397](https://github.com/stripe/stripe-dotnet/pull/2397) API Updates <!-- .hark/changes/2021-11-17_dcr_api-updates.change.md -->
  * Add support for `AutomaticPaymentMethods` on `PaymentIntentCreateOptions` and `PaymentIntent`

## <a id="39-78-1"></a>39.78.1 - 2021-11-16
* [#2395](https://github.com/stripe/stripe-dotnet/pull/2395) Update StripeTypeRegistry to be generated. <!-- .hark/changes/2021-11-16_dcr_update-stripetypere-generated.change.md -->
  * Fixes `ShippingRate` entry in `StripeTypeRegistry` to use `shipping_rate` object name.

## <a id="39-78-0"></a>39.78.0 - 2021-11-16
* [#2394](https://github.com/stripe/stripe-dotnet/pull/2394) API Updates <!-- .hark/changes/2021-11-16_dcr_api-updates.change.md -->
  * Add support for new resource `ShippingRate`
  * Add support for `ShippingOptions` on `Checkout.SessionCreateOptions` and `Checkout.Session`
  * Add support for `ShippingRate` on `Checkout.Session`

## <a id="39-77-0"></a>39.77.0 - 2021-11-11
* [#2393](https://github.com/stripe/stripe-dotnet/pull/2393) API Updates <!-- .hark/changes/2021-11-11_richardm_api-updates.change.md -->
  * Add support for `Expire` method on resource `Checkout.Session`
  * Add support for `Status` on `Checkout.Session`

## <a id="39-76-0"></a>39.76.0 - 2021-11-04
* [#2390](https://github.com/stripe/stripe-dotnet/pull/2390) Add missing events to Events.cs <!-- .hark/changes/2021-11-04_richardm_add-missing-events.change.md -->
  * Add support for `BillingPortalConfigurationCreated`, `BillingPortalConfigurationUpdated`, `CheckoutSessionExpired`, `InvoiceFinalizationFailed`, `QuoteAccepted`, `QuoteCanceled`, `QuoteCreated`, `QuoteFinalized`, `TransferFailed`, and `TransferPaid` on `Events`
  * Marks `InvoiceFinalizationError` as deprecated. This has been `InvoiceFinalizationFailed` in recent versions of the Stripe API.

## <a id="39-75-1"></a>39.75.1 - 2021-11-04
* [#2391](https://github.com/stripe/stripe-dotnet/pull/2391) API Updates <!-- .hark/changes/2021-11-04_dcr_api-updates.change.md -->
  * Remove support for `OwnershipDeclarationShownAndSigned` on `TokenAccountOptions`. This API was unused.
  * Add support for `OwnershipDeclarationShownAndSigned` on `TokenAccountCompanyOptions`

## <a id="39-75-0"></a>39.75.0 - 2021-11-01
* [#2388](https://github.com/stripe/stripe-dotnet/pull/2388) API Updates <!-- .hark/changes/2021-11-01_dcr_api-updates.change.md -->
  * Add support for `OwnershipDeclaration` on `AccountCompanyOptions`, `AccountCompanyOptions`, `AccountCompany`, and `TokenAccountCompanyOptions`
  * Add support for `ProofOfRegistration` on `AccountDocumentsOptions` and `AccountDocumentsOptions`
  * Add support for `OwnershipDeclarationShownAndSigned` on `TokenAccountOptions`
  * Add top-level documentation for resource classes

## <a id="39-74-0"></a>39.74.0 - 2021-10-20
* [#2386](https://github.com/stripe/stripe-dotnet/pull/2386) API Updates <!-- .hark/changes/2021-10-20_richardm_api-updates.change.md -->
  * Add support for `BuyerId` on `ChargePaymentMethodDetailsAlipay`

## <a id="39-73-0"></a>39.73.0 - 2021-10-11
* [#2378](https://github.com/stripe/stripe-dotnet/pull/2378) API Updates <!-- .hark/changes/2021-10-11_richardm_api-updates.change.md -->
  * Add support for `PaymentMethodCategory` and `PreferredLocale` on `ChargePaymentMethodDetailsKlarna`
  * Add support for `Klarna` on `PaymentIntentPaymentMethodDataOptions`, `PaymentIntentPaymentMethodOptionsOptions`, `PaymentIntentPaymentMethodDataOptions`, `PaymentIntentPaymentMethodOptionsOptions`, `PaymentIntentPaymentMethodDataOptions`, `PaymentIntentPaymentMethodOptionsOptions`, `PaymentIntentPaymentMethodOptions`, `PaymentMethodCreateOptions`, and `PaymentMethod`

## <a id="39-72-0"></a>39.72.0 - 2021-10-11
* [#2376](https://github.com/stripe/stripe-dotnet/pull/2376) API Updates <!-- .hark/changes/2021-10-11_richardm_api-updates2.change.md -->
  * Add support for `ListPaymentMethods` method on resource `Customer`

## <a id="39-71-0"></a>39.71.0 - 2021-10-07
* [#2375](https://github.com/stripe/stripe-dotnet/pull/2375) API Updates <!-- .hark/changes/2021-10-07_richardm_api-updates.change.md -->
  * Add support for `PhoneNumberCollection` on `Checkout.SessionCreateOptions` and `Checkout.Session`
  * Add support for `Phone` on `Checkout.SessionCustomerDetails`

## <a id="39-70-0"></a>39.70.0 - 2021-09-29
* [#2373](https://github.com/stripe/stripe-dotnet/pull/2373) API Updates <!-- .hark/changes/2021-09-29_dcr_api-updates.change.md -->
  * Add support for `KlarnaPayments` on `AccountCapabilitiesOptions`, `AccountCapabilitiesOptions`, and `AccountCapabilities`

## <a id="39-69-0"></a>39.69.0 - 2021-09-24
* [#2372](https://github.com/stripe/stripe-dotnet/pull/2372) API Updates <!-- .hark/changes/2021-09-24_richardm_api-updates.change.md -->
  * Add support for `AmountAuthorized` and `OvercaptureSupported` on `ChargePaymentMethodDetailsCardPresent`

## <a id="39-68-0"></a>39.68.0 - 2021-09-16
* [#2371](https://github.com/stripe/stripe-dotnet/pull/2371) API Updates <!-- .hark/changes/2021-09-16_dcr_api-updates.change.md -->
  * Add support for `FullNameAliases` on `AccountIndividualOptions`,  `PersonCreateOptions`, `PersonUpdateOptions`, `Person`, `TokenAccountIndividualOptions`, and `TokenPersonOptions`

## <a id="39-67-0"></a>39.67.0 - 2021-09-15
* [#2370](https://github.com/stripe/stripe-dotnet/pull/2370) API Updates <!-- .hark/changes/2021-09-15_richardm_api-updates.change.md -->
  * Add support for `DefaultFor` on `Checkout.SessionPaymentMethodOptionsAcssDebitMandateOptionsOptions`, `Checkout.SessionPaymentMethodOptionsAcssDebitMandateOptions`, `MandatePaymentMethodDetailsAcssDebit`, `SetupIntentPaymentMethodOptionsAcssDebitMandateOptionsOptions`, and `SetupIntentPaymentMethodOptionsAcssDebitMandateOptions`
  * Add support for `AcssDebit` on `InvoicePaymentSettingsPaymentMethodOptionsOptions`, `InvoicePaymentSettingsPaymentMethodOptions`, `SubscriptionPaymentSettingsPaymentMethodOptionsOptions`, and `SubscriptionPaymentSettingsPaymentMethodOptions`
  * Add support for `Livemode` on `Reporting.ReportType`

## <a id="39-66-0"></a>39.66.0 - 2021-09-01
* [#2367](https://github.com/stripe/stripe-dotnet/pull/2367) API Updates <!-- .hark/changes/2021-09-01_richardm_api-updates.change.md -->
  * Add support for `FutureRequirements` on `Account`, `Capability`, and `Person`
  * Add support for `Alternatives` on `AccountRequirements`, `CapabilityRequirements`, and `PersonRequirements`

## <a id="39-65-0"></a>39.65.0 - 2021-09-01
* [#2366](https://github.com/stripe/stripe-dotnet/pull/2366) API Updates <!-- .hark/changes/2021-09-01_richardm_api-updates2.change.md -->
  * Add support for `AfterExpiration`, `ConsentCollection`, and `ExpiresAt` on `Checkout.SessionCreateOptions` and `Checkout.Session`
  * Add support for `Consent` and `RecoveredFrom` on `Checkout.Session`

## <a id="39-64-0"></a>39.64.0 - 2021-08-27
* [#2365](https://github.com/stripe/stripe-dotnet/pull/2365) API Updates <!-- .hark/changes/2021-08-27_richardm_api-updates.change.md -->
  * Add support for `CancellationReason` on `BillingPortal.ConfigurationFeaturesSubscriptionCancelOptions` and `BillingPortal.ConfigurationFeaturesSubscriptionCancel`
  * Add support for `Sofort` to `ChargePaymentMethodDetails`
  * Add support for `GeneratedSepaDebit` and `PreferredLanguage` to `ChargePaymentMethodDetailsSofort`

## <a id="39-63-0"></a>39.63.0 - 2021-08-11
* [#2358](https://github.com/stripe/stripe-dotnet/pull/2358) API Updates <!-- .hark/changes/2021-08-11_dcr_api-updates.change.md -->
  * Add support for `Locale` on `BillingPortal.SessionCreateOptions` and `BillingPortal.Session`

## <a id="39-62-0"></a>39.62.0 - 2021-07-28
* [#2354](https://github.com/stripe/stripe-dotnet/pull/2354) Adding automatic tax to Upcoming Invoice Options <!-- .hark/changes/2021-07-27_richardm_adding-automatic-tax.change.md -->
* [#2355](https://github.com/stripe/stripe-dotnet/pull/2355) Adding customer details to Upcoming Invoice Options <!-- .hark/changes/2021-07-27_richardm_adding-customer-details.change.md -->
* [#2351](https://github.com/stripe/stripe-dotnet/pull/2351) API Updates <!-- .hark/changes/2021-07-27_richardm_api-updates.change.md -->
  * Add support for `CategoryCode` on `Issuing` `AuthorizationMerchantData` and `Issuing` `TransactionMerchantData`
* [#2356](https://github.com/stripe/stripe-dotnet/pull/2356) API Updates <!-- .hark/changes/2021-07-28_dcr_api-updates.change.md -->
  * Add support for `AccountType` on `BankAccount`, `ExternalAccountUpdateOptions`, and `TokenBankAccountOptions`

## <a id="39-61-0"></a>39.61.0 - 2021-07-22
* [#2350](https://github.com/stripe/stripe-dotnet/pull/2350) API Updates <!-- .hark/changes/2021-07-22_dcr_api-updates.change.md -->
  * Add support for `PaymentSettings` on `SubscriptionCreateOptions`, `SubscriptionUpdateOptions`, and `Subscription`

## <a id="39-60-0"></a>39.60.0 - 2021-07-20
* [#2348](https://github.com/stripe/stripe-dotnet/pull/2348) Remove unused API error types from docs. <!-- .hark/changes/2021-07-15_dcr_remove-unused-api.change.md -->
* [#2349](https://github.com/stripe/stripe-dotnet/pull/2349) API Updates <!-- .hark/changes/2021-07-21_richardm_api-updates.change.md -->
  * Add support for `Wallet` on `Issuing.Transaction`
  * Add support for `Ideal` on `PaymentIntentPaymentMethodOptionsOptions`

## <a id="39-59-0"></a>39.59.0 - 2021-07-14
* [#2346](https://github.com/stripe/stripe-dotnet/pull/2346) API Updates <!-- .hark/changes/2021-07-14_dcr_api-updates.change.md -->
  * Add support for `ListComputedUpfrontLineItems` method on resource `Quote`

## <a id="39-58-0"></a>39.58.0 - 2021-07-09
* [#2345](https://github.com/stripe/stripe-dotnet/pull/2345) API Updates <!-- .hark/changes/2021-07-09_richardm_api-updates.change.md -->
  * Add support for new resource `Quote`
  * Add support for `Quote` on `Invoice`

## <a id="39-57-0"></a>39.57.0 - 2021-06-30
* [#2340](https://github.com/stripe/stripe-dotnet/pull/2340) API Updates <!-- .hark/changes/2021-06-30_dcr_api-updates.change.md -->
  * Add support for `WechatPay` on `ChargePaymentMethodDetails`, `Checkout.SessionPaymentMethodOptionsOptions`, `PaymentIntentPaymentMethodDataOptions`, `PaymentIntentPaymentMethodOptions`, `PaymentMethodCreateOptions`, and `PaymentMethod`
  * Add support for `WechatPayDisplayQrCode`, `WechatPayRedirectToAndroidApp`, and `WechatPayRedirectToIosApp` on `PaymentIntentNextAction`

## <a id="39-56-1"></a>39.56.1 - 2021-06-30
* [#2342](https://github.com/stripe/stripe-dotnet/pull/2342) Add missing `ConfigureAwait` call to `SystemNetHttpClient.SendHttpRequest` <!-- .hark/changes/2021-06-30_ramon_add-missing-configureawa.change.md -->
* [#2343](https://github.com/stripe/stripe-dotnet/pull/2343) Fix another missing `ConfigureAwait` call <!-- .hark/changes/2021-06-30_ramon_fix-another-missing.change.md -->

## <a id="39-56-0"></a>39.56.0 - 2021-06-29
* [#2333](https://github.com/stripe/stripe-dotnet/pull/2333) Add infrastructure for handling streaming binary responses <!-- .hark/changes/2021-06-29_ramon_add-infrastructu-handling.change.md -->
* [#2339](https://github.com/stripe/stripe-dotnet/pull/2339) API Updates <!-- .hark/changes/2021-06-29_dcr_api-updates.change.md -->
  * Added support for `boleto_payments` on `AccountCapabilities`
  * Added support for `boleto` and `oxxo` on `Checkout.SessionPaymentMethodOptions`

## <a id="39-55-0"></a>39.55.0 - 2021-06-25
* [#2336](https://github.com/stripe/stripe-dotnet/pull/2336) API Updates <!-- .hark/changes/2021-06-25_richardm_api-updates.change.md -->
  * Added support for `boleto` on `ChargePaymentMethodDetails`, `PaymentIntentPaymentMethodOptions`, `PaymentMethod`, `PaymentIntentPaymentMethodDataOptions`, `PaymentIntentPaymentMethodOptionsOptions`, and `PaymentMethodCreateOptions`.
  * Added support for `boleto_display_details` on `PaymentIntentNextAction`

## <a id="39-54-0"></a>39.54.0 - 2021-06-16
* [#2330](https://github.com/stripe/stripe-dotnet/pull/2330) API Updates <!-- .hark/changes/2021-06-16_richardm_api-updates.change.md -->
  * Add support for `url` on Checkout `Session`

## <a id="39-53-0"></a>39.53.0 - 2021-06-07
* [#2327](https://github.com/stripe/stripe-dotnet/pull/2327) API Updates <!-- .hark/changes/2021-06-07_dcr_api-updates.change.md -->
  * Added support for `tax_id_collection` on `Session#create` and `Checkout.Session`
  * Added `Secret` property to `EphemeralKey`

## <a id="39-52-0"></a>39.52.0 - 2021-06-04
* [#2326](https://github.com/stripe/stripe-dotnet/pull/2326) API Updates <!-- .hark/changes/2021-06-04_richardm_api-updates.change.md -->
  * Add support for `Controller` on `Account`

## <a id="39-51-0"></a>39.51.0 - 2021-06-04
* [#2325](https://github.com/stripe/stripe-dotnet/pull/2325) API Updates <!-- .hark/changes/2021-06-04_richardm_api-updates2.change.md -->
  * Add support for new `TaxCode` API.
  * Add support for `TaxCode` on `Product` API, and `PriceProductDataOptions`
  * Add support for `Tax` on `Customer` API
  * Add support for `AutomaticTax` on Checkout `Session` API, `Invoice` API, `SubscriptionScheduleDefaultSettings` API, `SubscriptionSchedulePhase` API, `SubscriptionCreateOptions`, and `SubscriptionUpdateOptions`
  * Add support for `TaxBehavior` on `Price` API, Checkout `SessionLineItemPriceDataOptions`, `InvoiceSubscriptionItemPriceDataOptions`, `SubscriptionSchedulePhaseAddInvoiceItemPriceDataOptions`, `SubscriptionSchedulePhaseItemPriceDataOptions`, and `SubscriptionAddInvoiceItemPriceDataOptions`
  * Add support for `TaxType` on `TaxRate` API
  * Add support for `CustomerUpdate` on Checkout `SessionCreateOptions`

## <a id="39-50-0"></a>39.50.0 - 2021-05-26
* [#2323](https://github.com/stripe/stripe-dotnet/pull/2323) API Updates <!-- .hark/changes/2021-05-26_dcr_api-updates.change.md -->
  * Added support for `documents` on `PersonUpdateOptions`, `PersonCreateOptions` and `TokenPersonOptions`

## <a id="39-49-0"></a>39.49.0 - 2021-05-19
* [#2319](https://github.com/stripe/stripe-dotnet/pull/2319) API Updates <!-- .hark/changes/2021-05-20_richardm_api-updates.change.md -->
  * Add support for Identity VerificationSession and VerificationReport APIs

## <a id="39-48-0"></a>39.48.0 - 2021-05-06
* [#2315](https://github.com/stripe/stripe-dotnet/pull/2315) API Updates <!-- .hark/changes/2021-05-07_richardm_api-updates.change.md -->
  * Add support for `reference` on `ChargePaymentMethodDetailsAfterpayClearpay`
  * Add support for `afterpay_clearpay` on `PaymentIntentPaymentMethodOptions` and `PaymentIntentPaymentMethodOptionsOptions`.

## <a id="39-47-0"></a>39.47.0 - 2021-05-05
* [#2314](https://github.com/stripe/stripe-dotnet/pull/2314) API Updates <!-- .hark/changes/2021-05-05_richardm_api-updates.change.md -->
  * Add support for `payment_intent` on `Radar.EarlyFraudWarning`

## <a id="39-46-0"></a>39.46.0 - 2021-05-05
* [#2312](https://github.com/stripe/stripe-dotnet/pull/2312) API Updates <!-- .hark/changes/2021-05-05_richardm_api-updates2.change.md -->
  * Add support for `card_present` on `PaymentIntentPaymentMethodOptionsOptions`, and `PaymentIntentMethodOptions`
  * Add `default_incomplete` as a new `payment_behavior` of `SubscriptionOptions` and `SubscriptionItemOptions`.

## <a id="39-45-0"></a>39.45.0 - 2021-04-16
* [#2307](https://github.com/stripe/stripe-dotnet/pull/2307) API Updates <!-- .hark/changes/2021-04-16_richardm_api-updates.change.md -->
  * Add support for `currency` on `SessionPaymentMethodOptionsAcssDebit`.

## <a id="39-44-0"></a>39.44.0 - 2021-04-12
* [#2303](https://github.com/stripe/stripe-dotnet/pull/2303) API Updates <!-- .hark/changes/2021-04-12_richardm_api-updates.change.md -->
  * Add support for `acss_debit_payments` on `AccountCapabilities`
  * Add support for `acss_debit` on `SetupIntentPaymentMethodOptionsOptions`, `SetupAttemptPaymentMethodDetailsOptions`, `PaymentMethod`, `PaymentMethodOptions`, `PaymentIntentPaymentMethodOptionsOptions`, `PaymentIntentPaymentMethodDataOptions`, and `MandatePaymentMethodDetails`, and `Checkout.SessionPaymentMethodOptions`.
  * Add `acss_debit` to the `type` enum of `PaymentMethod`, `PaymentIntent` and `Checkout.SessionCreateOptions.payment_method_types`.
  * Add support for `verify_with_microdeposits` on `PaymentIntentNextAction` and `SetupIntentNextAction`

## <a id="39-43-0"></a>39.43.0 - 2021-04-02
* [#2302](https://github.com/stripe/stripe-dotnet/pull/2302) API Updates <!-- .hark/changes/2021-04-02_richardm_api-updates.change.md -->
  * Add support for `subscription_pause` on `BillingPortal.ConfigurationFeaturesOptions` and `BillingPortal.ConfigurationFeatures`

## <a id="39-42-0"></a>39.42.0 - 2021-03-31
* [#2299](https://github.com/stripe/stripe-dotnet/pull/2299) API Updates <!-- .hark/changes/2021-03-31_richardm_api-updates.change.md -->
  * Add support for `transfer_data` on `Checkout.SessionSubscriptionDataOptions`

## <a id="39-41-0"></a>39.41.0 - 2021-03-26
* [#2297](https://github.com/stripe/stripe-dotnet/pull/2297) API Updates <!-- .hark/changes/2021-03-26_richardm_api-updates.change.md -->
  * Add support for `AccountSettings.CardIssuing`, `AccountSettingsCardIssuing.TosAcceptance`
  * Add support for `AccountSettingsOptions.CardIssuing`, `AccountSettingsCardIssuingOptions.TosAcceptance`

## <a id="39-40-0"></a>39.40.0 - 2021-03-22
* [#2295](https://github.com/stripe/stripe-dotnet/pull/2295) API Updates <!-- .hark/changes/2021-03-22_richardm_api-updates.change.md -->
  * Add support for `shipping_rates` on `SessionCreateOptions`
  * Add support for `amount_shipping` on `Checkout.SessionTotalDetails`

## <a id="39-39-0"></a>39.39.0 - 2021-03-01
* [#2287](https://github.com/stripe/stripe-dotnet/pull/2287) Add enum support for SubscriptionTrialEnd on the Upcoming Invoice API <!-- .hark/changes/2021-03-01_richardm_add-enum-support.change.md -->

## <a id="39-38-0"></a>39.38.0 - 2021-02-22
* [#2290](https://github.com/stripe/stripe-dotnet/pull/2290) Add support for billing portal configuration API <!-- .hark/changes/2021-02-22_richardm_add-support-billing.change.md -->

## <a id="39-37-0"></a>39.37.0 - 2021-02-17
* [#2289](https://github.com/stripe/stripe-dotnet/pull/2289) API Updates <!-- .hark/changes/2021-02-17_richardm_api-updates.change.md -->
  * Add support for on_behalf_of to Invoice

## <a id="39-36-0"></a>39.36.0 - 2021-02-16
* [#2288](https://github.com/stripe/stripe-dotnet/pull/2288) API Updates <!-- .hark/changes/2021-02-17_richardm_api-updates2.change.md -->
  * Add support for `afterpay_clearpay` on `PaymentMethod`, `PaymentIntentPaymentMethodData`, and `ChargePaymentMethodDetails`.
  * Add support for `adjustable_quantity` on `SessionLineItemOptions`
  * Add support for `bacs_debit`, `au_becs_debit` and `sepa_debit` on `SetupAttempt.payment_method_details`

## <a id="39-35-0"></a>39.35.0 - 2021-02-08
* [#2282](https://github.com/stripe/stripe-dotnet/pull/2282) API Updates <!-- .hark/changes/2021-02-09_richardm_api-updates.change.md -->
  * Add support for `afterpay_clearpay_payments` on `Account.capabilities`
  * Add support for `payment_settings` on `Invoice`

## <a id="39-34-0"></a>39.34.0 - 2021-02-03
* [#2278](https://github.com/stripe/stripe-dotnet/pull/2278) Add link to playlist from README <!-- .hark/changes/2021-01-23_remi_add-link-playlist.change.md -->
* [#2279](https://github.com/stripe/stripe-dotnet/pull/2279) Add `nationality` to Person <!-- .hark/changes/2021-02-02_richardm_add-nationality-person.change.md -->
* [#2277](https://github.com/stripe/stripe-dotnet/pull/2277) API Updates <!-- .hark/changes/2021-01-22_richardm_api-updates.change.md -->
  * Add support for `nationality` on `Person`, `PersonUpdateOptions`, `PersonCreateOptions` and `TokenCreateParams.person`

## <a id="39-33-0"></a>39.33.0 - 2021-01-21
* [#2274](https://github.com/stripe/stripe-dotnet/pull/2274) API Updates <!-- .hark/changes/2021-01-15_richardm_api-updates.change.md -->
  * Add support for `dynamic_tax_rates` on `SessionLineItemOptions`
  * Add support for `customer_details` on `Checkout.Session`
  * Add support for `type` on `TransactionListOptions`
  * Add support for `country` and `state` on `TaxRateCreateOptions`, `TaxRateUpdateOptions` and `TaxRate`

## <a id="39-32-0"></a>39.32.0 - 2021-01-07
* [#2266](https://github.com/stripe/stripe-dotnet/pull/2266) Improve the changelog to cover the issue with 37.X and 38.X not being released <!-- .hark/changes/2020-12-24_remi_improve-changelog-cover.change.md -->
* [#2271](https://github.com/stripe/stripe-dotnet/pull/2271) API Updates <!-- .hark/changes/2021-01-07_ctrudeau_api-updates.change.md -->
  * Add support for `company_registration_verification`, `company_ministerial_decree`, `company_memorandum_of_association`, `company_license` and `company_tax_id_verification` on `Account#update.documents` and `Account#create.documents`

## <a id="39-31-0"></a>39.31.0 - 2020-12-15
* [#2263](https://github.com/stripe/stripe-dotnet/pull/2263) API Updates <!-- .hark/changes/2020-12-16_ctrudeau_api-updates.change.md -->
  * Add support for card_present on SetupAttempt.payment_method_details

## <a id="39-30-0"></a>39.30.0 - 2020-12-10
* [#2261](https://github.com/stripe/stripe-dotnet/pull/2261) Update the package description <!-- .hark/changes/2020-12-07_ctrudeau_update-package-description.change.md -->
* [#2246](https://github.com/stripe/stripe-dotnet/pull/2246) Add .NET 5.0 target <!-- .hark/changes/2020-12-09_ob_add-net-5.change.md -->
* [#2262](https://github.com/stripe/stripe-dotnet/pull/2262) Multiple API Changes <!-- .hark/changes/2020-12-11_ctrudeau_multiple-api-changes.change.md -->
  * Add support for passing `Bank` for eps on `PaymentIntent` or `PaymentMethod`.
  * Add support for passing `tos_shown_and_accepted` on `PaymentIntent`.

## <a id="39-29-0"></a>39.29.0 - 2020-12-03
* [#2260](https://github.com/stripe/stripe-dotnet/pull/2260) Add support for `Documents` on `Account` create and update <!-- .hark/changes/2020-12-04_remi_add-support-documents.change.md -->

## <a id="39-28-0"></a>39.28.0 - 2020-11-24
* [#2257](https://github.com/stripe/stripe-dotnet/pull/2257) Multiple API changes <!-- .hark/changes/2020-11-24_remi_multiple-api-changes.change.md -->
  * Add support for `AccountTaxIds` on `Invoice`
  * Add support for `SepaDebit` in `PaymentMethodOptions` on `PaymentIntent`

## <a id="39-27-0"></a>39.27.0 - 2020-11-20
* [#2255](https://github.com/stripe/stripe-dotnet/pull/2255) Add support for `GrabpayPayments` as a capability on `Account` <!-- .hark/changes/2020-11-20_remi_add-support-grabpaypayme.change.md -->

## <a id="39-26-0"></a>39.26.0 - 2020-11-19
* [#2254](https://github.com/stripe/stripe-dotnet/pull/2254) Add support for mandate_options on SetupIntent.payment_method_options.sepa_debit. <!-- .hark/changes/2020-11-19_richardm_add-support-mandateoptio.change.md -->

## <a id="39-25-0"></a>39.25.0 - 2020-11-18
* [#2252](https://github.com/stripe/stripe-dotnet/pull/2252) Add support for `grabpay` on `PaymentMethod` <!-- .hark/changes/2020-11-18_richardm_add-support-grabpay.change.md -->

## <a id="39-24-0"></a>39.24.0 - 2020-11-17
* [#2248](https://github.com/stripe/stripe-dotnet/pull/2248) Mark `SubscriptionProrate` as obsolete on `UpcomingInvoiceOptions` <!-- .hark/changes/2020-11-17_remi_mark-subscription-obsolete.change.md -->
* [#2250](https://github.com/stripe/stripe-dotnet/pull/2250) Multiple API changes <!-- .hark/changes/2020-11-17_ctrudeau_multiple-api-changes.change.md -->
  * Add support for sepa_debit on SetupIntentPaymentMethodOptions

## <a id="7-63-0"></a>7.63.0 - 2020-11-17

## <a id="39-23-0"></a>39.23.0 - 2020-11-09
* [#2245](https://github.com/stripe/stripe-dotnet/pull/2245) Add constant for `invoice.finalizaton_error` as an `Event` <!-- .hark/changes/2020-11-09_remi_add-constant-invoice.change.md -->
* [#2244](https://github.com/stripe/stripe-dotnet/pull/2244) Multiple API changes <!-- .hark/changes/2020-11-09_remi_multiple-api-changes.change.md -->
  * Add support for `LastFinalizationError` on `Invoice`
  * Add support for Issuing `Dispute` to `IBalanceTransactionSource` to support proper deserialization on the `BalanceTransaction.Source`
  * Add support for `PaymentMethodType` on `StripeError`

## <a id="39-22-0"></a>39.22.0 - 2020-11-04
* [#2243](https://github.com/stripe/stripe-dotnet/pull/2243) Add support for `RegistrationNumber` in `AccountCompany` on `Account` <!-- .hark/changes/2020-11-04_remi_add-support-registration.change.md -->

## <a id="39-21-0"></a>39.21.0 - 2020-10-29
* [#2239](https://github.com/stripe/stripe-dotnet/pull/2239) Avoid async in autopagination when NET461 <!-- .hark/changes/2020-10-29_richardm_avoid-async-autopaginati.change.md -->

## <a id="39-20-0"></a>39.20.0 - 2020-10-27
* [#2233](https://github.com/stripe/stripe-dotnet/pull/2233) Add `PreferredLocales` on `Charge` for payments made via Interac Present transactions <!-- .hark/changes/2020-10-27_remi_add-preferredloc-charge.change.md -->

## <a id="39-19-0"></a>39.19.0 - 2020-10-26
* [#2232](https://github.com/stripe/stripe-dotnet/pull/2232) Multiple API changes <!-- .hark/changes/2020-10-26_remi_multiple-api-changes.change.md -->
  * Add support for passing `CvcToken` in `PaymentIntentPaymentMethodOptionsCardOptions ` on `PaymentIntent`
  * Add support for creating a CVC Token on `Token`.

## <a id="39-18-0"></a>39.18.0 - 2020-10-23
* [#2231](https://github.com/stripe/stripe-dotnet/pull/2231) Add support for passing `Bank` for P24 on `PaymentIntent` or `PaymentMethod` <!-- .hark/changes/2020-10-23_remi_add-support-passing.change.md -->

## <a id="39-17-0"></a>39.17.0 - 2020-10-22
* [#2225](https://github.com/stripe/stripe-dotnet/pull/2225) Add support for `discounts` to `SessionCreateOptions` <!-- .hark/changes/2020-10-14_richardm_add-support-discounts.change.md -->
* [#2230](https://github.com/stripe/stripe-dotnet/pull/2230) Support passing `TaxRates` when creating invoice items through `Subscription` or `SubscriptionSchedule` <!-- .hark/changes/2020-10-23_remi_support-passing-taxrates.change.md -->

## <a id="39-16-0"></a>39.16.0 - 2020-10-14
* [#2224](https://github.com/stripe/stripe-dotnet/pull/2224) Add support for the Payout Reverse API <!-- .hark/changes/2020-10-14_remi_add-support-payout.change.md -->

## <a id="39-15-0"></a>39.15.0 - 2020-10-12
* [#2222](https://github.com/stripe/stripe-dotnet/pull/2222) Add support for `Description`, `Iin` and `Issuer` in `PaymentMethodDetails` for `CardPresent` and `InteracPresent` on `Charge` <!-- .hark/changes/2020-10-13_remi_add-support-description.change.md -->

## <a id="39-14-0"></a>39.14.0 - 2020-10-12
* [#2221](https://github.com/stripe/stripe-dotnet/pull/2221) Add support for `setup_intent.requires_action` on Event <!-- .hark/changes/2020-10-12_remi_add-support-setupintent.change.md -->

## <a id="39-13-0"></a>39.13.0 - 2020-10-09
* [#999](https://github.com/stripe/stripe-dotnet/pull/999) Add support for internal-only properties `description`, `iin`, and `issuer` on `ChargePaymentMethodDetailsCardPresent` and `ChargePaymentMethodDetailsInteracPresent`. <!-- .hark/changes/2020-10-09_unknown_add-support-internal.change.md -->

## <a id="39-12-0"></a>39.12.0 - 2020-10-08
* [#2216](https://github.com/stripe/stripe-dotnet/pull/2216) Support `Bancontact/iDEAL/Sofort -> SEPA DD` <!-- .hark/changes/2020-10-09_richardm_support-bancontact-ideal.change.md -->
  * Add support for generated_sepa_debit and generated_sepa_debit_mandate to ChargePaymentMethodDetailsBancontact, ChargePaymentMethodDetailsIdeal, and ChargePaymentMethodDetailsSofort.
  * Add support for generated_from to PaymentMethodSepaDebit
  * Add support for bancontact, ideal, and sofort to SetupAttemptPaymentMethodDetails

## <a id="39-11-0"></a>39.11.0 - 2020-10-02
* [#2214](https://github.com/stripe/stripe-dotnet/pull/2214) Add support for new payments capabilities on `Account` <!-- .hark/changes/2020-10-02_remi_add-support-new.change.md -->
* [#2215](https://github.com/stripe/stripe-dotnet/pull/2215) Add support for `TosAcceptance.ServiceAgreement` on `Account` <!-- .hark/changes/2020-10-02_remi_add-support-tosacceptanc.change.md -->

## <a id="39-10-0"></a>39.10.0 - 2020-09-30
* [#2212](https://github.com/stripe/stripe-dotnet/pull/2212) Add support for `SubscriptionProrationBehavior` on `UpcomingInvoiceListLineItemsOptions` <!-- .hark/changes/2020-09-30_remi_add-support-subscription.change.md -->

## <a id="39-9-0"></a>39.9.0 - 2020-09-29
* [#2211](https://github.com/stripe/stripe-dotnet/pull/2211) Add support for the `SetupAttempt` resource and List API <!-- .hark/changes/2020-09-30_remi_add-support-setupattempt.change.md -->

## <a id="39-8-0"></a>39.8.0 - 2020-09-28
* [#2210](https://github.com/stripe/stripe-dotnet/pull/2210) Add support for `oxxo_payments` capability on `Account` <!-- .hark/changes/2020-09-29_remi_add-support-oxxopayments.change.md -->

## <a id="39-7-0"></a>39.7.0 - 2020-09-24
* [#2209](https://github.com/stripe/stripe-dotnet/pull/2209) Add support for OXXO on `PaymentMethod` and `PaymentIntent` <!-- .hark/changes/2020-09-24_ctrudeau_add-support-oxxo.change.md -->

## <a id="39-6-0"></a>39.6.0 - 2020-09-23
* [#2207](https://github.com/stripe/stripe-dotnet/pull/2207) Add support for `InstantAvailable` on `Balance` <!-- .hark/changes/2020-09-23_remi_add-support-instantavail.change.md -->
* [#2208](https://github.com/stripe/stripe-dotnet/pull/2208) Add support for `IssuingDisputeClosed` and `IssuingDisputeSubmitted` on `Event` <!-- .hark/changes/2020-09-23_remi_add-support-issuingdispu.change.md -->

## <a id="39-5-0"></a>39.5.0 - 2020-09-21
* [#2205](https://github.com/stripe/stripe-dotnet/pull/2205) Add support for `Checkout.Session` on `Discount` <!-- .hark/changes/2020-09-21_remi_add-support-checkout.change.md -->
* [#2204](https://github.com/stripe/stripe-dotnet/pull/2204) Add support for `AmountCaptured` on `Charge` <!-- .hark/changes/2020-09-22_remi_add-support-amountcaptur.change.md -->

## <a id="39-4-0"></a>39.4.0 - 2020-09-13
* [#2203](https://github.com/stripe/stripe-dotnet/pull/2203) Add support for `promotion_code.created` and `promotion_code.updated` on `Event` <!-- .hark/changes/2020-09-13_remi_add-support-promotioncod.change.md -->

## <a id="39-3-0"></a>39.3.0 - 2020-09-08
* [#2199](https://github.com/stripe/stripe-dotnet/pull/2199) Add support for Sofort on `PaymentMethod` and `PaymentIntent` <!-- .hark/changes/2020-09-08_remi_add-support-sofort.change.md -->

## <a id="39-2-0"></a>39.2.0 - 2020-09-03
* [#2198](https://github.com/stripe/stripe-dotnet/pull/2198) Multiple API changes <!-- .hark/changes/2020-09-03_remi_multiple-api-changes.change.md -->
  * Improve support for the Issuing `Dispute` APIs. Added the Submit API, missing parameters on creation, update and list and returned evidence details
  * Add support for `dispute` on Issuing `Transaction`
  * Add `AvailablePayoutMethods` on `BankAccount`
  * Add `PaymentStatus` on Checkout `Session`

## <a id="39-1-2"></a>39.1.2 - 2020-09-01
Major version release for API version 2020-08-27.

Pull requests included in this release (⚠️ = breaking changes):

* ⚠️ [#2102](https://github.com/stripe/stripe-dotnet/pull/2102) Update Newtonsoft.Json for netstandard2.0 target <!-- .hark/changes/2020-07-01_ob_update-newtonsoft-json.change.md -->
* ⚠️ [#2099](https://github.com/stripe/stripe-dotnet/pull/2099) and [#2036](https://github.com/stripe/stripe-dotnet/pull/2036) Rename all arguments names for services methods to use `id` and `parentId` and be consistent <!-- .hark/changes/2020-07-01_remi_2036-rename-all.change.md -->
* [#2097](https://github.com/stripe/stripe-dotnet/pull/2097) Correct namespaces for Issuing and Checkout <!-- .hark/changes/2020-07-01_remi_correct-namespaces-issuing.change.md -->
* [#2006](https://github.com/stripe/stripe-dotnet/pull/2006) Default the number of network retries to 2 <!-- .hark/changes/2020-07-01_remi_default-number-network.change.md -->
* ⚠️ [#2101](https://github.com/stripe/stripe-dotnet/pull/2101) Drop support for .NET Framework 4.5 and require .NET Framework 4.6.1 at a minimum <!-- .hark/changes/2020-07-01_remi_drop-support-net.change.md -->
* ⚠️ [#2110](https://github.com/stripe/stripe-dotnet/pull/2110) Add missing interface to a few services and fix some options inheritance to match the API <!-- .hark/changes/2020-07-07_remi_add-missing-interface.change.md -->
* ⚠️ [#2109](https://github.com/stripe/stripe-dotnet/pull/2109) Fix various properties to be explicitly nullable or not nullable <!-- .hark/changes/2020-07-07_remi_fix-various-properties.change.md -->
* ⚠️ [#2113](https://github.com/stripe/stripe-dotnet/pull/2113) Moves `notification_method` from `SourceMandateAcceptanceOptions` to `SourceMandateOptions` <!-- .hark/changes/2020-07-14_cjavilla_moves-notification-sourcemandat.change.md -->
* ⚠️ [#2113](https://github.com/stripe/stripe-dotnet/pull/2113) Removes metadata from `DisputeEvidenceOptions` <!-- .hark/changes/2020-07-14_cjavilla_removes-metadata-disputeevide.change.md -->
* ⚠️ [#2113](https://github.com/stripe/stripe-dotnet/pull/2113) Removes `paid` from `InvoiceListOptions` <!-- .hark/changes/2020-07-14_cjavilla_removes-paid-invoicelisto.change.md -->
* ⚠️ [#2113](https://github.com/stripe/stripe-dotnet/pull/2113) Updates `InvoiceListOptions` to use `ListOptionsWithCreated` base class <!-- .hark/changes/2020-07-14_cjavilla_updates-invoicelisto-use.change.md -->
* ⚠️ [#2118](https://github.com/stripe/stripe-dotnet/pull/2118) Remove deprecated tax_percent field from Customer, Invoice, Subscription, and SubscriptionSchedule <!-- .hark/changes/2020-07-16_cjavilla_remove-deprecated-taxpercent.change.md -->
* ⚠️ [#2128](https://github.com/stripe/stripe-dotnet/pull/2128) Removes `Destination` from `ChargeCaptureOptions` <!-- .hark/changes/2020-07-21_cjavilla_removes-destination-chargecaptur.change.md -->
* ⚠️ [#2124](https://github.com/stripe/stripe-dotnet/pull/2124) Set service method options parameter defaults to `null` <!-- .hark/changes/2020-07-21_cjavilla_set-service-method.change.md -->
* ⚠️ [#2131](https://github.com/stripe/stripe-dotnet/pull/2131) Changes SSNLast4 to SsnLast4 to match all other naming <!-- .hark/changes/2020-07-22_cjavilla_changes-ssnlast4-ssnlast4.change.md -->
* ⚠️ [#2104](https://github.com/stripe/stripe-dotnet/pull/2104) Prepare future migration to Newtonsoft.Json's `UnixDateTimeConverter` <!-- .hark/changes/2020-07-22_ob_prepare-future-migration.change.md -->
* ⚠️ [#2136](https://github.com/stripe/stripe-dotnet/pull/2136) Makes `Price` and `Rate` included by default on `LineItem` and `LineItemTax` respectively <!-- .hark/changes/2020-07-24_cjavilla_makes-price-rate.change.md -->
* ⚠️ [#2140](https://github.com/stripe/stripe-dotnet/pull/2140) Removes `Recipient` <!-- .hark/changes/2020-07-25_cjavilla_removes-recipient.change.md -->
* ⚠️ [#2144](https://github.com/stripe/stripe-dotnet/pull/2144) Rename nested `PlanProductCreateOptions` to `PlanProductOptions` <!-- .hark/changes/2020-07-25_cjavilla_rename-nested-planproductc.change.md -->
* ⚠️ [#2142](https://github.com/stripe/stripe-dotnet/pull/2142) Stop sharing from `PaymentIntentPaymentMethodDataOptions` <!-- .hark/changes/2020-07-25_cjavilla_stop-sharing-paymentinten.change.md -->
* ⚠️ [#2142](https://github.com/stripe/stripe-dotnet/pull/2142) Stop sharing sub hashes from `PaymentMethodCreateOptions` and `PaymentMethodUpdateOptions` <!-- .hark/changes/2020-07-25_cjavilla_stop-sharing-sub.change.md -->
* ⚠️ [#2156](https://github.com/stripe/stripe-dotnet/pull/2156) Unshare `SubscriptionSchedule` objects <!-- .hark/changes/2020-08-06_cjavilla_unshare-subscription-objects.change.md -->
* ⚠️ [#2165](https://github.com/stripe/stripe-dotnet/pull/2165) Removes `date` from `InvoiceLineItem` <!-- .hark/changes/2020-08-07_cjavilla_removes-date-invoicelinei.change.md -->
* ⚠️ [#2167](https://github.com/stripe/stripe-dotnet/pull/2167) Rename `FileLinkData` to `FileFileLinkData` <!-- .hark/changes/2020-08-07_cjavilla_rename-filelinkdata-filefilelink.change.md -->
* ⚠️ [#2165](https://github.com/stripe/stripe-dotnet/pull/2165) Renames `InvoiceTaxAmount` to `InvoiceLineItemTaxAmount` on `InvoiceLineItem` <!-- .hark/changes/2020-08-07_cjavilla_renames-invoicetaxam-invoicelinei.change.md -->
* ⚠️ [#2159](https://github.com/stripe/stripe-dotnet/pull/2159) Unshare `Account` objects <!-- .hark/changes/2020-08-07_cjavilla_unshare-account-objects.change.md -->
* ⚠️ [#2163](https://github.com/stripe/stripe-dotnet/pull/2163) Unshare `CustomerInvoiceSettings` objects <!-- .hark/changes/2020-08-07_cjavilla_unshare-customerinvo-objects.change.md -->
* ⚠️ [#2165](https://github.com/stripe/stripe-dotnet/pull/2165) Unshare `Period` Objects <!-- .hark/changes/2020-08-07_cjavilla_unshare-period-objects.change.md -->
* ⚠️ [#2164](https://github.com/stripe/stripe-dotnet/pull/2164) Unshare `Sku` and `Product` objects <!-- .hark/changes/2020-08-07_cjavilla_unshare-sku-product.change.md -->
* ⚠️ [#2160](https://github.com/stripe/stripe-dotnet/pull/2160) Unshare `TokenAccountIndividual` objects <!-- .hark/changes/2020-08-07_cjavilla_unshare-tokenaccount-objects.change.md -->
* ⚠️ [#2165](https://github.com/stripe/stripe-dotnet/pull/2165) Unshared `CreditNoteLineItemDiscountAmount` and uses a new `InvoiceLineItemDiscountAmount` on `InvoiceLineItem` <!-- .hark/changes/2020-08-07_cjavilla_unshared-creditnoteli-uses.change.md -->
* ⚠️ [#2166](https://github.com/stripe/stripe-dotnet/pull/2166) Update `LoginLinkService` to use new `parentId` pattern <!-- .hark/changes/2020-08-07_cjavilla_update-loginlinkser-use.change.md -->
* ⚠️ [#2170](https://github.com/stripe/stripe-dotnet/pull/2170) Merge nested `SourceCardUpdateOptions` to `SourceCardOptions` <!-- .hark/changes/2020-08-08_cjavilla_merge-nested-sourcecardup.change.md -->
* ⚠️ [#2171](https://github.com/stripe/stripe-dotnet/pull/2171) Move `SessionLineItemPriceDataProductDataOptions` into the `Checkout` namespace <!-- .hark/changes/2020-08-08_cjavilla_move-sessionlinei-checkout.change.md -->
* ⚠️ [#2171](https://github.com/stripe/stripe-dotnet/pull/2171) Rename `SessionPaymentIntentTransferDataOptions` to `SessionPaymentIntentDataTransferDataOptions` <!-- .hark/changes/2020-08-08_cjavilla_rename-sessionpayme-sessionpayme.change.md -->
* ⚠️ [#2168](https://github.com/stripe/stripe-dotnet/pull/2168) Unshare `BillingDetails` objects <!-- .hark/changes/2020-08-08_cjavilla_unshare-billingdetai-objects.change.md -->
* ⚠️ [#2169](https://github.com/stripe/stripe-dotnet/pull/2169) Unshare `SubscriptionItem` objects <!-- .hark/changes/2020-08-08_cjavilla_unshare-subscription-objects.change.md -->
* ⚠️ [#2178](https://github.com/stripe/stripe-dotnet/pull/2178) Unshare `ChargeDestinationOptions` <!-- .hark/changes/2020-08-10_cjavilla_unshare-chargedestin.change.md -->
* ⚠️ [#2176](https://github.com/stripe/stripe-dotnet/pull/2176) Use new `parentId` pattern in the `ApplicationFeeRefundService` <!-- .hark/changes/2020-08-10_cjavilla_use-new-parentid.change.md -->
* ⚠️ [#2181](https://github.com/stripe/stripe-dotnet/pull/2181) Updates doc strings to match the OpenAPI spec <!-- .hark/changes/2020-08-15_cjavilla_updates-doc-strings.change.md -->
* ⚠️ [#2098](https://github.com/stripe/stripe-dotnet/pull/2098) Remove `ThreeDSecure` and `Bitcoin` resources <!-- .hark/changes/2020-08-31_cjavilla_remove-threedsecure-bitcoin.change.md -->
* ⚠️ [#2189](https://github.com/stripe/stripe-dotnet/pull/2189) Removes `Bitcoin` from `ChargePaymentMethodDetails` <!-- .hark/changes/2020-08-31_cjavilla_removes-bitcoin-chargepaymen.change.md -->
* ⚠️ [#2189](https://github.com/stripe/stripe-dotnet/pull/2189) Removes `FailureUrl` and `SuccessUrl` from `AccountLinkCreateOptions` <!-- .hark/changes/2020-08-31_cjavilla_removes-failureurl-successurl.change.md -->
* ⚠️ [#2189](https://github.com/stripe/stripe-dotnet/pull/2189) Removes `Plan` from `Quantity` from `Subscription` <!-- .hark/changes/2020-08-31_cjavilla_removes-plan-quantity.change.md -->
* ⚠️ [#2189](https://github.com/stripe/stripe-dotnet/pull/2189) Removes `RequestedCapabilities` from `AccountCreateOptions` and `AccountUpdateOptions` <!-- .hark/changes/2020-08-31_cjavilla_removes-requestedcap-accountcreat.change.md -->
* ⚠️ [#2189](https://github.com/stripe/stripe-dotnet/pull/2189) Removes `SavePaymentMethod` and `Source` from `PaymentIntentConfirmOptions`, `PaymentIntentCreateOptions`, and `PaymentIntentUpdateOptions` <!-- .hark/changes/2020-08-31_cjavilla_removes-savepaymentm-source.change.md -->
* ⚠️ [#2189](https://github.com/stripe/stripe-dotnet/pull/2189) Removes `UnifiedProration` from `InvoiceItem` and `InvoiceLineItem` <!-- .hark/changes/2020-08-31_cjavilla_removes-unifiedprora-invoiceitem.change.md -->
* [#2190](https://github.com/stripe/stripe-dotnet/pull/2190) Add support for `PaymentMethodAutomaticallyUpdated` on `Event` <!-- .hark/changes/2020-08-31_remi_add-support-paymentmetho.change.md -->
* [#2193](https://github.com/stripe/stripe-dotnet/pull/2193) Configure license and icon within repo <!-- .hark/changes/2020-09-01_richardm_configure-license-icon.change.md -->
* Set default value on non-nullable `DateTime` properties for deserializing with `UnixDateTimeConverter` <!-- .hark/changes/2020-09-01_unknown_set-default-value.change.md -->

## <a id="39-1-1"></a>39.1.1 - 2020-08-31

## <a id="39-1-0"></a>39.1.0 - 2020-08-31

## <a id="39-0-0"></a>39.0.0 - 2020-08-31

## <a id="38-0-0"></a>38.0.0 - 2020-08-31
We experienced multiple errors during the release of 38.0.0 and 39.0.0 that could not be reverted. The next major version after 37.X is the version 39.1.2 above.

## <a id="37-35-0"></a>37.35.0 - 2020-08-27
* [#2186](https://github.com/stripe/stripe-dotnet/pull/2186) Add support for `SepaCreditTransfer` in `SourceTransaction` <!-- .hark/changes/2020-08-27_remi_add-support-sepacredittr.change.md -->

## <a id="37-34-0"></a>37.34.0 - 2020-08-19
* [#2185](https://github.com/stripe/stripe-dotnet/pull/2185) Add support for `ExpiresAt` on `File` <!-- .hark/changes/2020-08-19_remi_add-support-expiresat.change.md -->

## <a id="37-33-0"></a>37.33.0 - 2020-08-17
* [#2184](https://github.com/stripe/stripe-dotnet/pull/2184) Add support for `AmountDetails` on Issuing `Authorization` and `Transaction` <!-- .hark/changes/2020-08-18_remi_add-support-amountdetail.change.md -->

## <a id="37-32-0"></a>37.32.0 - 2020-08-17
* [#2182](https://github.com/stripe/stripe-dotnet/pull/2182) Add support for `PaymentIntentRequiresAction` on `Event` <!-- .hark/changes/2020-08-17_remi_add-support-paymentinten.change.md -->

## <a id="37-31-0"></a>37.31.0 - 2020-08-13
* [#2179](https://github.com/stripe/stripe-dotnet/pull/2179) Add support for `BankName` on `ChargePaymentMethodDetailsAcssDebit` <!-- .hark/changes/2020-08-13_richardm_add-support-bankname.change.md -->

## <a id="37-30-0"></a>37.30.0 - 2020-08-07
* [#2162](https://github.com/stripe/stripe-dotnet/pull/2162) Adds support for `Alipay` on `PaymentIntent` and `PaymentMethod` <!-- .hark/changes/2020-08-07_remi_adds-support-alipay.change.md -->

## <a id="37-29-0"></a>37.29.0 - 2020-08-05
* [#2153](https://github.com/stripe/stripe-dotnet/pull/2153) Multiple API Changes <!-- .hark/changes/2020-08-05_remi_multiple-api-changes.change.md -->
  * Add the `PromotionCode` resource and APIs
  * Add support for `AllowPromotionCodes` on Checkout `Session`
  * Add support for `AppliesTo` on `Coupon`
  * Add support for `PromotionCode` on `Customer` and `Subscription` creation or update

## <a id="37-28-0"></a>37.28.0 - 2020-08-04
* [#2152](https://github.com/stripe/stripe-dotnet/pull/2152) Add support for `AccountType` in `ChargePaymentMethodDetailsCardPresentReceipt` <!-- .hark/changes/2020-08-04_remi_add-support-accounttype.change.md -->

## <a id="37-27-0"></a>37.27.0 - 2020-07-29
* [#2145](https://github.com/stripe/stripe-dotnet/pull/2145) Add support for `BillingThresholds` on `SubscriptionItemOptions` <!-- .hark/changes/2020-07-25_remi_add-support-billingthres.change.md -->
* [#2121](https://github.com/stripe/stripe-dotnet/pull/2121) Add support for multiple coupons on Billing APIs <!-- .hark/changes/2020-07-29_remi_add-support-multiple.change.md -->
  * Add support for arrays of expandable API resources otherwise returning an array of strings by default
  * Add support for `Id`, `Invoice` and `InvoiceItem` on `Discount`.
  * Add support for `Discounts` on `Invoice`, `InvoiceItem`, `InvoiceLineItem`
  * Add support for `DiscountAmounts` on `CreditNote`, `CreditNoteLineItem`, `InvoiceLineItem`
  * Add support for `TotalDiscountAmounts` on `Invoice`

## <a id="37-26-0"></a>37.26.0 - 2020-07-25
* [#2143](https://github.com/stripe/stripe-dotnet/pull/2143) Add `FpxPayments` to `AccountCapabilities` on `Account` <!-- .hark/changes/2020-07-25_remi_add-fpxpayments-accountcapab.change.md -->

## <a id="37-25-0"></a>37.25.0 - 2020-07-24
* [#2141](https://github.com/stripe/stripe-dotnet/pull/2141) Add support for `FPXPayments` as a `Capability` on `Account` create and update <!-- .hark/changes/2020-07-25_remi_add-support-fpxpayments.change.md -->

## <a id="37-24-0"></a>37.24.0 - 2020-07-22
* [#2129](https://github.com/stripe/stripe-dotnet/pull/2129) Add `CarteBancairesPayments` as a `Capability` <!-- .hark/changes/2020-07-22_remi_add-cartebancair-capability.change.md -->

## <a id="37-23-0"></a>37.23.0 - 2020-07-21
* [#2127](https://github.com/stripe/stripe-dotnet/pull/2127) Adds `TransferData` and `TransferGroup` to `Charge` capture <!-- .hark/changes/2020-07-21_remi_adds-transferdata-transfergrou.change.md -->

## <a id="37-22-0"></a>37.22.0 - 2020-07-21
* [#2125](https://github.com/stripe/stripe-dotnet/pull/2125) Add `Pii` on `Token` creation <!-- .hark/changes/2020-07-21_remi_add-pii-token.change.md -->

## <a id="37-21-0"></a>37.21.0 - 2020-07-20
* [#2123](https://github.com/stripe/stripe-dotnet/pull/2123) Add `Capabilities` to `Account` create and update <!-- .hark/changes/2020-07-20_remi_add-capabilities-account.change.md -->

## <a id="37-20-0"></a>37.20.0 - 2020-07-17
* [#2120](https://github.com/stripe/stripe-dotnet/pull/2120) Add support for `PoliticalExposure` on `Person` <!-- .hark/changes/2020-07-18_remi_add-support-politicalexp.change.md -->

## <a id="37-19-0"></a>37.19.0 - 2020-07-16
* [#2119](https://github.com/stripe/stripe-dotnet/pull/2119) Add support for `Deleted` on `LineItem` <!-- .hark/changes/2020-07-17_remi_add-support-deleted.change.md -->

## <a id="37-18-0"></a>37.18.0 - 2020-07-15
* [#2117](https://github.com/stripe/stripe-dotnet/pull/2117) Add support for `AmountTotal`, `AmountSubtotal`, `Currency` and `TotalDetails` on Checkout `Session` <!-- .hark/changes/2020-07-15_remi_add-support-amounttotal.change.md -->

## <a id="37-17-0"></a>37.17.0 - 2020-07-13
* [#2111](https://github.com/stripe/stripe-dotnet/pull/2111) Add support for `Metadata` on Issuing `Dispute` <!-- .hark/changes/2020-07-07_remi_add-support-metadata.change.md -->
* [#2114](https://github.com/stripe/stripe-dotnet/pull/2114) Adds `BillingCycleAnchor` to default_settings and phases for `SubscriptionSchedules` <!-- .hark/changes/2020-07-13_cjavilla_adds-billingcycle-defaultsetti.change.md -->
* [#2112](https://github.com/stripe/stripe-dotnet/pull/2112) Removes unused imports, alphabetizes, and removes some comments <!-- .hark/changes/2020-07-13_remi_removes-unused-imports.change.md -->

## <a id="37-16-0"></a>37.16.0 - 2020-07-06
* [#2108](https://github.com/stripe/stripe-dotnet/pull/2108) Multiple API changes <!-- .hark/changes/2020-07-06_remi_multiple-api-changes.change.md -->
  * Add `Network` on `PaymentMethodCardOptions`
  * Add `RefundAttributesMethod` and `RefundAttributesStatus` on `SourceReceiver`

## <a id="37-15-1"></a>37.15.1 - 2020-07-03
* [#2103](https://github.com/stripe/stripe-dotnet/pull/2103) Add Newtonsoft.Json version to X-Stripe-Client-User-Agent <!-- .hark/changes/2020-07-01_ob_add-newtonsoft-json.change.md -->
* [#2106](https://github.com/stripe/stripe-dotnet/pull/2106) Fix `Mandate` deserialization for BACS Debit where `NetworkStatus` is now a string <!-- .hark/changes/2020-07-03_remi_fix-mandate-deserializat.change.md -->

## <a id="37-15-0"></a>37.15.0 - 2020-07-01
* [#2091](https://github.com/stripe/stripe-dotnet/pull/2091) Fix incorrect documentation on the Upcoming Invoice parameters <!-- .hark/changes/2020-06-25_remi_fix-incorrect-documentatio.change.md -->
* [#2100](https://github.com/stripe/stripe-dotnet/pull/2100) Adds misc missing fields across resources <!-- .hark/changes/2020-07-01_remi_adds-misc-missing.change.md -->

## <a id="37-14-0"></a>37.14.0 - 2020-06-24
* [#2090](https://github.com/stripe/stripe-dotnet/pull/2090) Add support for `invoice.paid` event <!-- .hark/changes/2020-06-25_remi_add-support-invoice.change.md -->

## <a id="37-13-0"></a>37.13.0 - 2020-06-23
* [#2088](https://github.com/stripe/stripe-dotnet/pull/2088) Add missing values in `FilePurpose` <!-- .hark/changes/2020-06-23_remi_add-missing-values.change.md -->
* [#2086](https://github.com/stripe/stripe-dotnet/pull/2086) Add support for `Discounts` on `LineItem` <!-- .hark/changes/2020-06-23_remi_add-support-discounts.change.md -->
* [#2087](https://github.com/stripe/stripe-dotnet/pull/2087) Add support for `ShippingDelay` on `Source` for Klarna <!-- .hark/changes/2020-06-23_remi_add-support-shippingdela.change.md -->
* [#2085](https://github.com/stripe/stripe-dotnet/pull/2085) Fixed typo in `SessionSubscriptionDataOptions` <!-- .hark/changes/2020-06-23_remi_fixed-typo-sessionsubsc.change.md -->

## <a id="37-12-0"></a>37.12.0 - 2020-06-22
* [#2083](https://github.com/stripe/stripe-dotnet/pull/2083) Add `SubscriptionStartDate` to the Upcoming Invoice API <!-- .hark/changes/2020-06-22_remi_add-subscription-upcoming.change.md -->
* [#2082](https://github.com/stripe/stripe-dotnet/pull/2082) Add support for `Price` on Upcoming Invoice API <!-- .hark/changes/2020-06-22_remi_add-support-price.change.md -->

## <a id="37-11-0"></a>37.11.0 - 2020-06-18
* [#2077](https://github.com/stripe/stripe-dotnet/pull/2077) Add support for `Issuing.DisputeFundsReinstated` event type. <!-- .hark/changes/2020-06-18_remi_add-support-issuing.change.md -->
* [#2074](https://github.com/stripe/stripe-dotnet/pull/2074) Add support for `RefreshURL` and `ReturnURL` on `AccountLink` <!-- .hark/changes/2020-06-18_remi_add-support-refreshurl.change.md -->

## <a id="37-10-0"></a>37.10.0 - 2020-06-11
* [#2072](https://github.com/stripe/stripe-dotnet/pull/2072) Add support for `Mandate` in `ChargePaymentMethodDetailsAcssDebit` <!-- .hark/changes/2020-06-11_remi_add-support-mandate.change.md -->
* [#2073](https://github.com/stripe/stripe-dotnet/pull/2073) Add support for `Transaction` on Issuing `Dispute` <!-- .hark/changes/2020-06-11_remi_add-support-transaction.change.md -->

## <a id="37-9-0"></a>37.9.0 - 2020-06-10
* [#2069](https://github.com/stripe/stripe-dotnet/pull/2069) Add support for Cartes Bancaires payments on `PaymentIntent` and `PaymentMethod` <!-- .hark/changes/2020-06-11_remi_add-support-cartes.change.md -->

## <a id="37-8-0"></a>37.8.0 - 2020-06-03
* [#2065](https://github.com/stripe/stripe-dotnet/pull/2065) Add support for `TransferGroup` on Checkout `Session` <!-- .hark/changes/2020-06-03_remi_add-support-transfergrou.change.md -->

## <a id="37-7-0"></a>37.7.0 - 2020-06-03
* [#2063](https://github.com/stripe/stripe-dotnet/pull/2063) Add support for BACS Debit as a `Capability` on `Account` <!-- .hark/changes/2020-06-03_remi_add-support-bacs.change.md -->
* [#2062](https://github.com/stripe/stripe-dotnet/pull/2062) Add support for Bancontact, EPS, Giropay and P24 on `PaymentMethod` <!-- .hark/changes/2020-06-03_remi_add-support-bancontact.change.md -->
* [#2064](https://github.com/stripe/stripe-dotnet/pull/2064) Add support for `CheckoutSessionAsyncPaymentFailed` and `CheckoutSessionAsyncPaymentSucceeded` on `Event` <!-- .hark/changes/2020-06-03_remi_add-support-checkoutsess.change.md -->
* [#2061](https://github.com/stripe/stripe-dotnet/pull/2061) Add support for `Settings.SepaDebitPayments.CreditorId` on `Account` <!-- .hark/changes/2020-06-03_remi_add-support-settings.change.md -->

## <a id="37-6-0"></a>37.6.0 - 2020-05-29
* [#2058](https://github.com/stripe/stripe-dotnet/pull/2058) Add support for BACS Debit as a `PaymentMethod`. Also fixed `AcssDebit` on `ChargePaymentMethodDetails` to be `ChargePaymentMethodDetailsAcssDebit`. <!-- .hark/changes/2020-05-29_remi_add-support-bacs.change.md -->

## <a id="37-5-0"></a>37.5.0 - 2020-05-28
* [#2056](https://github.com/stripe/stripe-dotnet/pull/2056) Add `AuthenticationFlow` in `ChargePaymentMethodDetailsCardThreeDSecure` <!-- .hark/changes/2020-05-28_remi_add-authenticati-chargepaymen.change.md -->
* [#2057](https://github.com/stripe/stripe-dotnet/pull/2057) Add support for `ProductData` on `SessionLineItemPriceDataOptions` <!-- .hark/changes/2020-05-28_remi_add-support-productdata.change.md -->

## <a id="37-4-0"></a>37.4.0 - 2020-05-22
* [#2055](https://github.com/stripe/stripe-dotnet/pull/2055) Add support for `Result` and `ResultReason` in `ChargePaymentMethodDetailsCardThreeDSecure` <!-- .hark/changes/2020-05-22_remi_add-support-result.change.md -->

## <a id="37-3-0"></a>37.3.0 - 2020-05-20
* [#2054](https://github.com/stripe/stripe-dotnet/pull/2054) Multiple API changes <!-- .hark/changes/2020-05-21_remi_multiple-api-changes.change.md -->
  * Add `PaymentMethodTypeInteracPresent` as a `Type` on `PaymentMethod`
  * Add `ChargePaymentMethodDetailsInteracPresent` on `Charge`
  * Add `TransferData ` on `SubscriptionSchedule`

## <a id="37-2-0"></a>37.2.0 - 2020-05-20
* [#2053](https://github.com/stripe/stripe-dotnet/pull/2053) Add multiple missing features and better docs <!-- .hark/changes/2020-05-20_remi_add-multiple-missing.change.md -->
  * Add `NetworkReasonCode` on `Dispute` which is a gated feature
  * Fix `RefundId` on `OrderReturn`, `CustomerId` on `Order` and `BalanceTransactionId` on `Topup` to be deserialized properly
  * Add `Deleted` on `ValueList` and `ValueListItem`
  * Add `BillingThresholds` on `SubscriptionItem`
* [#2051](https://github.com/stripe/stripe-dotnet/pull/2051) Enable TLS 1.2 on all runtimes <!-- .hark/changes/2020-05-20_remi_enable-tls-1.change.md -->

## <a id="37-1-0"></a>37.1.0 - 2020-05-18
* [#2047](https://github.com/stripe/stripe-dotnet/pull/2047) Multiple API changes <!-- .hark/changes/2020-05-19_remi_multiple-api-changes.change.md -->
  * Add `BalanceTransactions` as a a list of `BalanceTransaction` on Issuing `Dispute`
  * Add `Fingerprint` and `TransactionId` in `ChargePaymentMethodDetailsAlipay` on `Charge`
  * Add `Amount` in `InvoiceTransferData` and `InvoiceTransferDataOptions` on `Invoice`
  * Add `AmountPercent` in `SubscriptionTransferData` and `SubscriptionTransferDataOptions` on `Subscription`

## <a id="37-0-0"></a>37.0.0 - 2020-05-18
* [#2039](https://github.com/stripe/stripe-dotnet/pull/2039) Major version released with the following breaking changes in it: <!-- .hark/changes/2020-05-18_remi_major-version-released.change.md -->
  * [#2036](https://github.com/stripe/stripe-dotnet/pull/2036) Fix `Quantity` to be nullable on `CreditNoteLineItem`
  * [#2037](https://github.com/stripe/stripe-dotnet/pull/2037) Removed deprecated `ExchangeRate` resource and APIs
    * The `ExchangeRate` APIs have been in a small private beta for a few years and have never been used in stripe-dotnet this year. We are considering this API mostly deprecated as we're working on re-building the feature. This will require large changes to the resource and APIs once we are ready to ship it.
  * [#2038](https://github.com/stripe/stripe-dotnet/pull/2038) Removed deprecated parameters
    * Removed `PrimaryColor` in `AccountBusinessProfileOptions`. Use `PrimaryColor` in `AccountSettingsBrandingOptions` instead.
    * Removed `metadata` on `CreditNoteLineOptions` as it was never supported
  * [#2043](https://github.com/stripe/stripe-dotnet/pull/2043) Multiple properties renamed
    * Properties lost their `Id` suffix such as `PaymentMethodId` renamed to `PaymentMethod` on `Charge`
    * `IIN` is now `Iin` on `Card`
    * `AmountReceivd` is now `AmountReceived` on `ChargePaymentMethodDetailsBitcoin`
    * `BankCode` is now `Bank` on `ChargePaymentMethodDetailsIdeal`.
    * `CustomerPurchaseIP` is now `CustomerPurchaseIp` on `DisputeEvidence` and `DisputeEvidenceOptions`
    * `OrderItems` is now `Items` on `Order` and `OrderReturn`
    * `CardList` is now `Cards` on `Recipient`
    * `BankAddressLinePostalCode` is now `BankAddressPostalCode` on `SourceAcssDebit`
    * Properties on `StripeError` have been renamed, `ChargeId` is `Charge`, `ErrorType` is `Type` and `Parameter` is `Param`

## <a id="36-12-2"></a>36.12.2 - 2020-05-13
* [#2043](https://github.com/stripe/stripe-dotnet/pull/2043) Fix parameter classes to pass `Product` or `ProductData` on `Price` <!-- .hark/changes/2020-05-14_remi_fix-parameter-classes.change.md -->
* [#2044](https://github.com/stripe/stripe-dotnet/pull/2044) Fix `Taxes` on `LineItem` to be de-serialized properly <!-- .hark/changes/2020-05-14_remi_fix-taxes-lineitem.change.md -->

## <a id="36-12-1"></a>36.12.1 - 2020-05-13
* [#2041](https://github.com/stripe/stripe-dotnet/pull/2041) Fix `LineItems` on Checkout `Session` to be a `StripeList` <!-- .hark/changes/2020-05-14_remi_fix-lineitems-checkout.change.md -->

## <a id="36-12-0"></a>36.12.0 - 2020-05-13
* [#2019](https://github.com/stripe/stripe-dotnet/pull/2019) Add support for `PaymentMethodData` on `PaymentIntent` <!-- .hark/changes/2020-05-13_remi_add-support-paymentmetho.change.md -->
* [#2033](https://github.com/stripe/stripe-dotnet/pull/2033) Add support for `PurchaseDetails` on Issuing `Transaction` <!-- .hark/changes/2020-05-13_remi_add-support-purchasedeta.change.md -->

## <a id="36-11-0"></a>36.11.0 - 2020-05-12
* [#2020](https://github.com/stripe/stripe-dotnet/pull/2020) Add support for the `LineItem` resource and APIs <!-- .hark/changes/2020-05-12_remi_add-support-lineitem.change.md -->

## <a id="36-10-0"></a>36.10.0 - 2020-05-11
* [#2031](https://github.com/stripe/stripe-dotnet/pull/2031) Add support for `Product` for Klarna `Source` <!-- .hark/changes/2020-05-11_remi_add-support-product.change.md -->

## <a id="36-9-0"></a>36.9.0 - 2020-05-07
* [#2028](https://github.com/stripe/stripe-dotnet/pull/2028) Add support for `SupportAddress` on `Account` create and update <!-- .hark/changes/2020-05-07_remi_add-support-supportaddre.change.md -->
* [#2026](https://github.com/stripe/stripe-dotnet/pull/2026) Fix parameters supported in `Recurring` for `PriceData` across the API <!-- .hark/changes/2020-05-07_remi_fix-parameters-supported.change.md -->

## <a id="36-8-1"></a>36.8.1 - 2020-05-05
* [#2025](https://github.com/stripe/stripe-dotnet/pull/2025) Mark `Metadata` on `CreditNoteLineOptions` as obsolete <!-- .hark/changes/2020-05-05_remi_mark-metadata-creditnoteli.change.md -->

## <a id="36-8-0"></a>36.8.0 - 2020-05-01
* [#2018](https://github.com/stripe/stripe-dotnet/pull/2018) Add support for `Issuing` on `Balance` <!-- .hark/changes/2020-05-01_remi_add-support-issuing.change.md -->

## <a id="36-7-0"></a>36.7.0 - 2020-04-29
* [#2010](https://github.com/stripe/stripe-dotnet/pull/2010) Add support for the `Price` resource and APIs <!-- .hark/changes/2020-04-29_remi_add-support-price.change.md -->

## <a id="36-6-0"></a>36.6.0 - 2020-04-23
* [#2017](https://github.com/stripe/stripe-dotnet/pull/2017) Add `CardIssuing` and `JcbPayments` as capabilities on `Account` <!-- .hark/changes/2020-04-24_remi_add-cardissuing-jcbpayments.change.md -->

## <a id="36-5-0"></a>36.5.0 - 2020-04-22
* [#2014](https://github.com/stripe/stripe-dotnet/pull/2014) Add support for `Coupon` for subscriptions on Checkout <!-- .hark/changes/2020-04-22_remi_add-support-coupon.change.md -->

## <a id="36-4-0"></a>36.4.0 - 2020-04-22
* [#1998](https://github.com/stripe/stripe-dotnet/pull/1998) Add support for the `BillingPortal` namespace and the `Session` API and resource <!-- .hark/changes/2020-04-22_remi_add-support-billingporta.change.md -->

## <a id="36-3-0"></a>36.3.0 - 2020-04-21
* [#2011](https://github.com/stripe/stripe-dotnet/pull/2011) Add `Deleted` on `Invoice` and all missing docstrings <!-- .hark/changes/2020-04-21_remi_add-deleted-invoice.change.md -->
* [#2005](https://github.com/stripe/stripe-dotnet/pull/2005) Swallow exceptions when gathering runtime information to avoid raising an error when generating the user agent details for a request <!-- .hark/changes/2020-04-21_remi_swallow-exceptions-gathering.change.md -->

## <a id="36-2-0"></a>36.2.0 - 2020-04-17
* [#2007](https://github.com/stripe/stripe-dotnet/pull/2007) Add `CardholderName` to `ChargePaymentMethodDetailsCardPresent` <!-- .hark/changes/2020-04-18_remi_add-cardholderna-chargepaymen.change.md -->

## <a id="36-1-0"></a>36.1.0 - 2020-04-16
* [#2000](https://github.com/stripe/stripe-dotnet/pull/2000) Ability to inspect the configuration of SystemNetHttpClient <!-- .hark/changes/2020-04-17_remi_ability-inspect-configuratio.change.md -->
* [#2004](https://github.com/stripe/stripe-dotnet/pull/2004) Add `InstitutionNumber` and `TransitNumber` on `ChargePaymentMethodDetailsAcssDebit` <!-- .hark/changes/2020-04-17_remi_add-institutionn-transitnumbe.change.md -->
* [#2003](https://github.com/stripe/stripe-dotnet/pull/2003) Add support for `Cvc` and `Number` on Issuing `Card` <!-- .hark/changes/2020-04-17_remi_add-support-cvc.change.md -->

## <a id="36-0-0"></a>36.0.0 - 2020-04-16
* [#1993](https://github.com/stripe/stripe-dotnet/pull/1993) Multiple breaking API changes while removing deprecated Issuing features <!-- .hark/changes/2020-04-16_richardm_multiple-breaking-api.change.md -->
  * [#1992](https://github.com/stripe/stripe-dotnet/pull/1992), [#1994](https://github.com/stripe/stripe-dotnet/pull/1994) Change `Error` on `ScheduledQueryRun` from `string` to `ScheduledQueryRunError`
  * [#1961](https://github.com/stripe/stripe-dotnet/pull/1961) Multiple renames of classes and related fixes
    * Renamed  the class `Fee` to `BalanceTransactionFee` on `BalanceTransaction`
    * Renamed the class `Outcome` to `ChargeOutcome` on `Charge`
    * Renamed the classes `Evidence` to `DisputeEvidence` and `EvidenceDetails` to `DisputeEvidenceDetails` on `Dispute`
    * Renamed the class `OutcomeRule` to `Rule` and moved it to the `Radar` namespace
    * Renamed the classes `ShippingMethod` to `OrderShippingMethod`, `StatusTransitions` to `OrderStatusTransitions` and `DeliveryEstimate` to `OrderShippingMethodDeliveryEstimate` on `Order`
    * Renamed the class `Inventory` to `SkuInventory` on `Sku`
    * Fixed the type of `NextPendingInvoiceItemInvoice` on `Subscription` to be a `DateTime?`
    * `FraudDetails` on `Charge` is now a class `ChargeFraudDetails` instead of a dictionary
    * Removed `Connect` on the `WebhookEndpoint` resource as it is not supported
  - [#2001](https://github.com/stripe/stripe-dotnet/pull/2001) Remove deprecated API features
    * Remove `Percentage` filter when listing `TaxRate` as this does not work
    * Remove `Country` and `RoutingNumber` from `ChargePaymentMethodDetailsAcssDebit`
    * Remove `RenewalInterval` on `SubscriptionSchedule`
    * Rename `Parameters` to `ReportRunParameters` on `ReportRun`
    * Fix all Checkout classes to be in the `Stripe.Checkout` namespace
  * [#1968](https://github.com/stripe/stripe-dotnet/pull/1968) Remove all deprecated features associated with the Issuing API and resources

## <a id="35-17-0"></a>35.17.0 - 2020-04-14
* [#1999](https://github.com/stripe/stripe-dotnet/pull/1999) Add support for `SecondaryColor` on `Account` <!-- .hark/changes/2020-04-14_remi_add-support-secondarycol.change.md -->

## <a id="35-16-0"></a>35.16.0 - 2020-04-13
* [#1997](https://github.com/stripe/stripe-dotnet/pull/1997) Add `Description` on `WebhookEndpoint` <!-- .hark/changes/2020-04-13_remi_add-description-webhookendpo.change.md -->

## <a id="35-15-0"></a>35.15.0 - 2020-04-13
* [#1996](https://github.com/stripe/stripe-dotnet/pull/1996) Add missing events for `TaxId` and `Capability` <!-- .hark/changes/2020-04-13_remi_add-missing-events.change.md -->

## <a id="35-14-0"></a>35.14.0 - 2020-04-10
* [#1988](https://github.com/stripe/stripe-dotnet/pull/1988) Add support for `CancellationReason` on Issuing `Card` <!-- .hark/changes/2020-04-10_remi_add-support-cancellation.change.md -->

## <a id="35-13-0"></a>35.13.0 - 2020-04-09
* [#1987](https://github.com/stripe/stripe-dotnet/pull/1987) Add missing properties on `Review` <!-- .hark/changes/2020-04-09_remi_add-missing-properties.change.md -->

## <a id="35-12-1"></a>35.12.1 - 2020-04-08
* [#1982](https://github.com/stripe/stripe-dotnet/pull/1982) Fix deadlock in `AsyncUtils.ToEnumerable()` <!-- .hark/changes/2020-04-08_ob_fix-deadlock-asyncutils.change.md -->

## <a id="35-12-0"></a>35.12.0 - 2020-04-03
* [#1978](https://github.com/stripe/stripe-dotnet/pull/1978) Add `CalculatedStatementDescriptor` on `Charge` <!-- .hark/changes/2020-04-03_remi_add-calculatedst-charge.change.md -->

## <a id="35-11-1"></a>35.11.1 - 2020-03-31
* [#1976](https://github.com/stripe/stripe-dotnet/pull/1976) Remove System.Linq.Async dependency <!-- .hark/changes/2020-03-31_ob_remove-system-linq.change.md -->

## <a id="35-11-0"></a>35.11.0 - 2020-03-30
* [#1972](https://github.com/stripe/stripe-dotnet/pull/1972) Add `net461` as a target framework <!-- .hark/changes/2020-03-31_ob_add-net461-target.change.md -->
* [#1970](https://github.com/stripe/stripe-dotnet/pull/1970) Add `RawJObject` getter to `StripeEntity` <!-- .hark/changes/2020-03-31_ob_add-rawjobject-getter.change.md -->
* [#1973](https://github.com/stripe/stripe-dotnet/pull/1973) Support for asynchronous autopagination <!-- .hark/changes/2020-03-31_ob_support-asynchronous-autopaginati.change.md -->

## <a id="35-10-0"></a>35.10.0 - 2020-03-26
* [#1966](https://github.com/stripe/stripe-dotnet/pull/1966) Add support for `SpendingControls` on Issuing `Card` and `Cardholder` <!-- .hark/changes/2020-03-26_remi_add-support-spendingcont.change.md -->

## <a id="35-9-0"></a>35.9.0 - 2020-03-24
* [#1965](https://github.com/stripe/stripe-dotnet/pull/1965) Add support for `PauseCollection` on `Subscription` <!-- .hark/changes/2020-03-24_remi_add-support-pausecollect.change.md -->

## <a id="35-8-0"></a>35.8.0 - 2020-03-23
* [#1964](https://github.com/stripe/stripe-dotnet/pull/1964) Add new capabilities for AU Becs Debit and tax reporting <!-- .hark/changes/2020-03-24_remi_add-new-capabilities.change.md -->

## <a id="35-7-1"></a>35.7.1 - 2020-03-23
* [#1963](https://github.com/stripe/stripe-dotnet/pull/1963) Support RequestedAt being nullable <!-- .hark/changes/2020-03-23_remi_support-requestedat-being.change.md -->
  * This is technically a breaking change, but we're releasing as a patch version as the non-nullable type made it impossible to deserialize `Capability` objects in many cases.

## <a id="35-7-0"></a>35.7.0 - 2020-03-20
* [#1960](https://github.com/stripe/stripe-dotnet/pull/1960) Add new fields to Issuing `Card` and `Authorization` <!-- .hark/changes/2020-03-20_remi_add-new-fields.change.md -->
  * Add `Amount` and `AmountCurrency` to `Authorization`
  * Add `MerchantAmount` and `MerchantCurrency` to `Authorization`
  * Add `PendingRequest` to `Authorization`
  * Add `ReplacedBy` to `Card`
  * Add `Amount` and `Metadata` to `AuthorizationApproveOptions`
  * Add `Metadata` to `AuthorizationDeclineOptions`

## <a id="35-6-0"></a>35.6.0 - 2020-03-13
* [#1955](https://github.com/stripe/stripe-dotnet/pull/1955) Multiple changes for Issuing APIs <!-- .hark/changes/2020-03-13_remi_multiple-changes-issuing.change.md -->
  * Rename `Speed` to `Service` on Issuing `Card`
  * Rename `WalletProvider` to `Wallet` and `AddressZipCheck` to `AddressPostalCodeCheck` on Issuing `Authorization`
  * Mark `IsDefault` as deprecated on Issuing `Cardholder`

## <a id="35-5-0"></a>35.5.0 - 2020-03-12
* [#1953](https://github.com/stripe/stripe-dotnet/pull/1953) Add support for `Shipping` and `ShippingAddressCollection` on Checkout `Session` <!-- .hark/changes/2020-03-12_remi_add-support-shipping.change.md -->

## <a id="35-4-0"></a>35.4.0 - 2020-03-12
* [#1951](https://github.com/stripe/stripe-dotnet/pull/1951) Add multiple missing features <!-- .hark/changes/2020-03-12_remi_add-multiple-missing.change.md -->
  * `DomainName` filter when listing `ApplePayDomain`
  * `Name` filter when listing Issuing `Card`
  * `Amount` on `Source` Update
  * `TransferGroup` on `Topup` creation
  * `Description` on `Topup` update
  * `Status` filter when listing `Topup`
* [#1952](https://github.com/stripe/stripe-dotnet/pull/1952) Add support for `ThreeDSecure` on Issuing `Authorization` <!-- .hark/changes/2020-03-12_remi_add-support-threedsecure.change.md -->

## <a id="35-3-0"></a>35.3.0 - 2020-03-04
* [#1945](https://github.com/stripe/stripe-dotnet/pull/1945) Add support for `Description`, `Iin` and `Issuer` on `PaymentMethod` <!-- .hark/changes/2020-03-05_remi_add-support-description.change.md -->
* [#1944](https://github.com/stripe/stripe-dotnet/pull/1944) Add support for `Metadata` on `WebhookEndpoint` <!-- .hark/changes/2020-03-05_remi_add-support-metadata.change.md -->

## <a id="35-2-0"></a>35.2.0 - 2020-03-04
* [#1942](https://github.com/stripe/stripe-dotnet/pull/1942) Add support for `ExpiryCheck` on Issuing `Authorization` <!-- .hark/changes/2020-03-04_remi_add-support-expirycheck.change.md -->

## <a id="35-1-0"></a>35.1.0 - 2020-03-04
* [#1940](https://github.com/stripe/stripe-dotnet/pull/1940) Add support for `Errors` in `Requirements` on `Account`, `Capability` and `Person` <!-- .hark/changes/2020-03-04_remi_add-support-errors.change.md -->
* [#1941](https://github.com/stripe/stripe-dotnet/pull/1941) Add support for `payment_intent.processing` <!-- .hark/changes/2020-03-04_remi_add-support-paymentinten.change.md -->

## <a id="35-0-0"></a>35.0.0 - 2020-03-03
Major version release for new API version `2020-03-02`.

Pull requests included in this release (cf. [#1934](https://github.com/stripe/stripe-dotnet/pull/1934)) (⚠️ = breaking changes):

* ⚠️ [#1933](https://github.com/stripe/stripe-dotnet/pull/1933) Drop support for .NET Standard 1.2 <!-- .hark/changes/2020-02-28_ob_drop-support-net.change.md -->
* [#1935](https://github.com/stripe/stripe-dotnet/pull/1935) Remove conditional compilation macros in tests <!-- .hark/changes/2020-03-02_ob_remove-conditional-compilation.change.md -->
* [#1936](https://github.com/stripe/stripe-dotnet/pull/1936) Get accurate runtime version <!-- .hark/changes/2020-03-03_ob_get-accurate-runtime.change.md -->
* [#1938](https://github.com/stripe/stripe-dotnet/pull/1938) Add support for `NextInvoiceSequence` on `Customer` <!-- .hark/changes/2020-03-03_remi_add-support-nextinvoices.change.md -->
* ⚠️ [#1932](https://github.com/stripe/stripe-dotnet/pull/1932) Add support for passing parameters when deleting a Subscription Item <!-- .hark/changes/2020-03-03_remi_add-support-passing.change.md -->
* ⚠️ [#1937](https://github.com/stripe/stripe-dotnet/pull/1937) Move to API version `2020-03-02` and remove deprecated properties <!-- .hark/changes/2020-03-03_remi_move-api-version.change.md -->
  * Removed `GeneratedCardId`, use `GeneratedCard` instead.
  * Removed `ApplicationId`, use `Application` instead.
  * Removed `Source` parameter when listing charges as this is deprecated.
  * Removed `MaxAmount` in `AuthorizationControlsOptions` as this is deprecated.

## <a id="34-26-0"></a>34.26.0 - 2020-02-24
* [#1928](https://github.com/stripe/stripe-dotnet/pull/1928) Add support for listing Checkout `Session` and passing tax rate information <!-- .hark/changes/2020-02-24_remi_add-support-listing.change.md -->

## <a id="34-25-0"></a>34.25.0 - 2020-02-21
* [#1926](https://github.com/stripe/stripe-dotnet/pull/1926) Add support for `ProrationBehavior` on `SubscriptionSchedule` <!-- .hark/changes/2020-02-21_remi_add-support-prorationbeh.change.md -->
* [#1927](https://github.com/stripe/stripe-dotnet/pull/1927) Add support for `Timezone` on `ReportRun` <!-- .hark/changes/2020-02-21_remi_add-support-timezone.change.md -->
* [#1910](https://github.com/stripe/stripe-dotnet/pull/1910) Add support for Wechat on `Source` <!-- .hark/changes/2020-02-21_remi_add-support-wechat.change.md -->

## <a id="34-24-0"></a>34.24.0 - 2020-02-20
* [#1925](https://github.com/stripe/stripe-dotnet/pull/1925) Add `stripe_net_target_framework` key to extended user agent <!-- .hark/changes/2020-02-21_ob_add-stripenettar-key.change.md -->
* [#1924](https://github.com/stripe/stripe-dotnet/pull/1924) Bump dependencies <!-- .hark/changes/2020-02-21_ob_bump-dependencies.change.md -->

## <a id="34-23-0"></a>34.23.0 - 2020-02-17
* [#1923](https://github.com/stripe/stripe-dotnet/pull/1923) Add support for `additional_verification` as a valid `purpose` on `File` <!-- .hark/changes/2020-02-17_remi_add-support-additionalve.change.md -->

## <a id="34-22-0"></a>34.22.0 - 2020-02-12
* [#1921](https://github.com/stripe/stripe-dotnet/pull/1921) Add support for `Amount` on `SessionPaymentIntentTransferDataOptions` <!-- .hark/changes/2020-02-12_remi_add-support-amount.change.md -->

## <a id="34-21-0"></a>34.21.0 - 2020-02-12
* [#1920](https://github.com/stripe/stripe-dotnet/pull/1920) Add `PaymentMethodOptions` when updating a `PaymentIntent` and a `SetupIntent` <!-- .hark/changes/2020-02-12_remi_add-paymentmetho-updating.change.md -->

## <a id="34-20-1"></a>34.20.1 - 2020-02-11
* [#1911](https://github.com/stripe/stripe-dotnet/pull/1911) Rename a couple directories and files to follow convention <!-- .hark/changes/2020-02-07_ob_rename-couple-directories.change.md -->
* [#1914](https://github.com/stripe/stripe-dotnet/pull/1914) Remove specialize private setter on `Coupon` <!-- .hark/changes/2020-02-08_remi_remove-specialize-private.change.md -->
* [#1919](https://github.com/stripe/stripe-dotnet/pull/1919) Use a static instance for default `HttpClient` <!-- .hark/changes/2020-02-12_ob_use-static-instance.change.md -->

## <a id="34-20-0"></a>34.20.0 - 2020-02-05
* [#1908](https://github.com/stripe/stripe-dotnet/pull/1908) Add support for returning orders <!-- .hark/changes/2020-02-06_remi_add-support-returning.change.md -->

## <a id="34-19-0"></a>34.19.0 - 2020-02-03
* [#1903](https://github.com/stripe/stripe-dotnet/pull/1903) Adds support for `ErrorOnRequiresAction` on `PaymentIntent` <!-- .hark/changes/2020-02-03_remi_adds-support-erroronrequi.change.md -->

## <a id="34-18-0"></a>34.18.0 - 2020-01-30
* [#1906](https://github.com/stripe/stripe-dotnet/pull/1906) Add support for `Structure` on `Account` <!-- .hark/changes/2020-01-31_remi_add-support-structure.change.md -->

## <a id="34-17-0"></a>34.17.0 - 2020-01-24
* [#1905](https://github.com/stripe/stripe-dotnet/pull/1905) Add support for `Shipping.Speed` and `Shipping.TrackingURL` on Issuing `Card` <!-- .hark/changes/2020-01-24_remi_add-support-shipping.change.md -->

## <a id="34-16-1"></a>34.16.1 - 2020-01-22
* [#1902](https://github.com/stripe/stripe-dotnet/pull/1902) Make `OutOfBandAmount` nullable on  `CreditNote` <!-- .hark/changes/2020-01-22_remi_make-outofbandamo-nullable.change.md -->
  * This is technically a breaking change, but we're releasing as a patch version as the non-nullable type made it impossible to deserialize `credit_note` objects in many cases.

## <a id="34-16-0"></a>34.16.0 - 2020-01-17
* [#1899](https://github.com/stripe/stripe-dotnet/pull/1899) Add support for `Metadata` on Checkout `Session` <!-- .hark/changes/2020-01-17_remi_add-support-metadata.change.md -->

## <a id="34-15-0"></a>34.15.0 - 2020-01-15
* [#1895](https://github.com/stripe/stripe-dotnet/pull/1895) Add support for `PendingUpdate` and `ProrationBehavior` on `Subscription` APIs. <!-- .hark/changes/2020-01-15_remi_add-support-pendingupdat.change.md -->

## <a id="34-14-0"></a>34.14.0 - 2020-01-14
* [#1896](https://github.com/stripe/stripe-dotnet/pull/1896) Add support for `CreditNoteLineItem` <!-- .hark/changes/2020-01-14_remi_add-support-creditnoteli.change.md -->

## <a id="34-13-0"></a>34.13.0 - 2020-01-10
* [#1894](https://github.com/stripe/stripe-dotnet/pull/1894) Fix sepa debit deserialization on MandatePaymentMethodDetails <!-- .hark/changes/2020-01-10_remi_fix-sepa-debit.change.md -->

## <a id="34-12-0"></a>34.12.0 - 2020-01-06
* [#1893](https://github.com/stripe/stripe-dotnet/pull/1893) Add `ReportingCategory` to `BalanceTransaction` <!-- .hark/changes/2020-01-06_remi_add-reportingcat-balancetrans.change.md -->

## <a id="34-11-0"></a>34.11.0 - 2020-01-03
* [#1892](https://github.com/stripe/stripe-dotnet/pull/1892) Improve support for `SpendingLimits` on Issuing `Card` <!-- .hark/changes/2020-01-04_remi_improve-support-spendinglimi.change.md -->

## <a id="34-10-1"></a>34.10.1 - 2020-01-03
* [#1891](https://github.com/stripe/stripe-dotnet/pull/1891) Internal cleanup of the library to remove SharedOptions classes and define parameters in their respective Create or Update options classes. <!-- .hark/changes/2020-01-03_remi_internal-cleanup-library.change.md -->

## <a id="34-10-0"></a>34.10.0 - 2019-12-30
* [#1885](https://github.com/stripe/stripe-dotnet/pull/1885) Add public `Service.Client` setter <!-- .hark/changes/2019-12-31_ob_add-public-service.change.md -->

## <a id="34-9-0"></a>34.9.0 - 2019-12-24
* [#1890](https://github.com/stripe/stripe-dotnet/pull/1890) Add `new()` constraint to options generic types <!-- .hark/changes/2019-12-24_ob_add-new-constraint.change.md -->

## <a id="34-8-0"></a>34.8.0 - 2019-12-21
* [#1888](https://github.com/stripe/stripe-dotnet/pull/1888) Adds `ExecutivesProvided` to `Account` <!-- .hark/changes/2019-12-21_remi_adds-executivespr-account.change.md -->

## <a id="34-7-0"></a>34.7.0 - 2019-12-19
* [#1887](https://github.com/stripe/stripe-dotnet/pull/1887) Add support for `Metadata` and `Livemode` to Terminal `Reader` and `Location` <!-- .hark/changes/2019-12-19_remi_add-support-metadata.change.md -->

## <a id="34-6-0"></a>34.6.0 - 2019-12-17
* [#1881](https://github.com/stripe/stripe-dotnet/pull/1881) Make `StripeTypeRegistry.ObjectsToTypes` dictionary public <!-- .hark/changes/2019-12-17_ob_make-stripetypere-objectstotyp.change.md -->

## <a id="34-5-0"></a>34.5.0 - 2019-12-13
* [#1878](https://github.com/stripe/stripe-dotnet/pull/1878) Mark `Connect` as obsolete on `WebhookEndpoint` and add documentation <!-- .hark/changes/2019-12-13_remi_mark-connect-obsolete.change.md -->

## <a id="34-4-0"></a>34.4.0 - 2019-12-12
* [#1877](https://github.com/stripe/stripe-dotnet/pull/1877) Add support for `AuthorizationControls` on Issuing `Cardholder` <!-- .hark/changes/2019-12-12_remi_add-support-authorizatio.change.md -->

## <a id="34-3-0"></a>34.3.0 - 2019-12-09
* [#1872](https://github.com/stripe/stripe-dotnet/pull/1872) Add support for AU BECS Debit on PaymentMethod <!-- .hark/changes/2019-12-09_remi_add-support-au.change.md -->

## <a id="34-2-0"></a>34.2.0 - 2019-12-09
* [#1869](https://github.com/stripe/stripe-dotnet/pull/1869) Add `EventUtility.ValidateSignature` method <!-- .hark/changes/2019-12-09_ob_add-eventutility-validatesign.change.md -->

## <a id="34-1-0"></a>34.1.0 - 2019-12-04
* [#1866](https://github.com/stripe/stripe-dotnet/pull/1866) Add `Network` and `GeneratedCard` on `Charge` for card and card-present transactions <!-- .hark/changes/2019-12-04_remi_add-network-generatedcar.change.md -->

## <a id="34-0-0"></a>34.0.0 - 2019-12-03
* [#1838](https://github.com/stripe/stripe-dotnet/pull/1838) Major version released with the following breaking changes in it: <!-- .hark/changes/2019-12-04_remi_major-version-released.change.md -->
  * [#1863](https://github.com/stripe/stripe-dotnet/pull/1863) ⚠️  Pin to API version `2019-12-03`
  * [#1837](https://github.com/stripe/stripe-dotnet/pull/1837) ⚠️  Renamed `ParametersOptions` to `ReportRunParametersOptions` on `ReportRun`
  * [#1841](https://github.com/stripe/stripe-dotnet/pull/1841) ⚠️  `Created` is not be nullable anymore on any resource
  * [#1852](https://github.com/stripe/stripe-dotnet/pull/1852) ⚠️  Removed `PhonNumber` on Issuing `Cardholder` in favour of `PhoneNumber` and `PersonalIdNumber` on Person creation and update in favour of `IdNumber`
  * [#1850](https://github.com/stripe/stripe-dotnet/pull/1850) ⚠️  Rename a few options classes to have Options in the name instead of Option
    * `InvoiceUpcomingInvoiceItemOption` is now `InvoiceUpcomingInvoiceItemOptions`.
    * `SubscriptionItemOption` is now `SubscriptionItemOptions`.
    * `SubscriptionItemUpdateOption` is now merged into `SubscriptionItemOptions`.
  * [#1851](https://github.com/stripe/stripe-dotnet/pull/1851) Fix multiple TODOs in tests

## <a id="33-9-0"></a>33.9.0 - 2019-12-02
* [#1861](https://github.com/stripe/stripe-dotnet/pull/1861) Allow filtering Invoices by `Status` <!-- .hark/changes/2019-12-02_remi_allow-filtering-invoices.change.md -->

## <a id="33-8-0"></a>33.8.0 - 2019-11-26
* [#1856](https://github.com/stripe/stripe-dotnet/pull/1856) Add support for `CreditNote` preview <!-- .hark/changes/2019-11-26_remi_add-support-creditnote.change.md -->
* [#1854](https://github.com/stripe/stripe-dotnet/pull/1854) Add support for reverse auto-pagination passing `EndingBefore` <!-- .hark/changes/2019-11-26_remi_add-support-reverse.change.md -->
* [#1855](https://github.com/stripe/stripe-dotnet/pull/1855) Default optional options for custom actions to null <!-- .hark/changes/2019-11-26_remi_default-optional-options.change.md -->

## <a id="33-7-0"></a>33.7.0 - 2019-11-25
* [#1849](https://github.com/stripe/stripe-dotnet/pull/1849) Add support for `OutOfBandAmount` on `CreditNote` creation <!-- .hark/changes/2019-11-25_remi_add-support-outofbandamo.change.md -->

## <a id="33-6-0"></a>33.6.0 - 2019-11-22
* [#1847](https://github.com/stripe/stripe-dotnet/pull/1847) Add support for `SubscriptionScheduleStartDate.Now` <!-- .hark/changes/2019-11-22_ob_add-support-subscription.change.md -->

## <a id="33-5-0"></a>33.5.0 - 2019-11-21
* [#1845](https://github.com/stripe/stripe-dotnet/pull/1845) Add `PaymentIntent` filter when listing `Dispute`s <!-- .hark/changes/2019-11-21_remi_add-paymentinten-filter.change.md -->

## <a id="33-4-0"></a>33.4.0 - 2019-11-19
* [#1842](https://github.com/stripe/stripe-dotnet/pull/1842) Add support for `ViolatedAuthorizationControls` on Issuing `Authorization` <!-- .hark/changes/2019-11-19_remi_add-support-violatedauth.change.md -->

## <a id="33-3-0"></a>33.3.0 - 2019-11-07
* [#1836](https://github.com/stripe/stripe-dotnet/pull/1836) stripe-mock Windows binary is now a ZIP <!-- .hark/changes/2019-11-08_ob_stripe-mock-windows.change.md -->
* [#1835](https://github.com/stripe/stripe-dotnet/pull/1835) Add support for Issuing Cardholder verification <!-- .hark/changes/2019-11-08_remi_add-support-issuing.change.md -->

## <a id="33-2-0"></a>33.2.0 - 2019-11-06
* [#1831](https://github.com/stripe/stripe-dotnet/pull/1831) Multiple API changes <!-- .hark/changes/2019-11-07_remi_multiple-api-changes.change.md -->
  * Add `Disputed` to `Charge`
  * Add `PaymentIntent` to `Refund` and `Dispute`
  * Add `Charge` to `DisputeListParams`
  * Add `PaymentIntent` to `RefundListParams` and `RefundParams`

## <a id="33-1-0"></a>33.1.0 - 2019-11-06
* [#1830](https://github.com/stripe/stripe-dotnet/pull/1830) Add support for iDEAL and SEPA debit on `PaymentMethod` <!-- .hark/changes/2019-11-06_ob_add-support-ideal.change.md -->

## <a id="33-0-0"></a>33.0.0 - 2019-11-05
* [#1826](https://github.com/stripe/stripe-dotnet/pull/1826) Move to the latest API version and add new changes <!-- .hark/changes/2019-11-06_remi_move-latest-api.change.md -->
  * Move to API version `2019-11-05`
  * Add `DefaultSettings` on `SubscriptionSchedule`
  * Remove `BillingThresholds`, `CollectionMethod`, `DefaultPaymentMethod` and `DefaultSource` and `invoice_settings` from `SubscriptionSchedule`
  * `OffSession` on `PaymentIntent` is now always a boolean
  * Disabling using global settings when serializing or deserializing JSON.

## <a id="32-2-0"></a>32.2.0 - 2019-11-04
* [#1829](https://github.com/stripe/stripe-dotnet/pull/1829) Add support for `UseStripeSdk` on `PaymentIntent` create and confirm <!-- .hark/changes/2019-11-04_remi_add-support-usestripesdk.change.md -->

## <a id="32-1-3"></a>32.1.3 - 2019-10-28
* [#1824](https://github.com/stripe/stripe-dotnet/pull/1824) Fix `SucceededAt` on `ReportRun` to be nullable <!-- .hark/changes/2019-10-28_ob_fix-succeededat-reportrun.change.md -->
  * This is technically a breaking change, but we're releasing as a patch version as the non-nullable type made it impossible to deserialize `report_run` objects in many cases.

## <a id="32-1-2"></a>32.1.2 - 2019-10-24
* [#1822](https://github.com/stripe/stripe-dotnet/pull/1822) Add missing `Installments` option in `PaymentIntentPaymentMethodOptionsCardOptions` <!-- .hark/changes/2019-10-25_remi_add-missing-installments.change.md -->

## <a id="32-1-1"></a>32.1.1 - 2019-10-24
* [#1820](https://github.com/stripe/stripe-dotnet/pull/1820) Contributor Convenant <!-- .hark/changes/2019-10-24_ob_contributor-convenant.change.md -->
* [#1821](https://github.com/stripe/stripe-dotnet/pull/1821) Fix installments to use the correct type <!-- .hark/changes/2019-10-24_remi_fix-installments-use.change.md -->

## <a id="32-1-0"></a>32.1.0 - 2019-10-23
* [#1818](https://github.com/stripe/stripe-dotnet/pull/1818) Add support for installments for MX accounts <!-- .hark/changes/2019-10-24_remi_add-support-installments.change.md -->
* [#1819](https://github.com/stripe/stripe-dotnet/pull/1819) Add support for `PendingInvoiceItemInterval` on `Subscription` <!-- .hark/changes/2019-10-24_remi_add-support-pendinginvoi.change.md -->

## <a id="32-0-0"></a>32.0.0 - 2019-10-18
* [#1815](https://github.com/stripe/stripe-dotnet/pull/1815) Multiple breaking changes: <!-- .hark/changes/2019-10-19_remi_multiple-breaking-changes.change.md -->
  * Pin to the latest API version `2019-10-17`
  * Remove `RenewalBehavior` on `SubscriptionSchedule`
  * Remove `RenewalInterval` as a parameter on `SubscriptionSchedule`

## <a id="31-2-0"></a>31.2.0 - 2019-10-17
* [#1814](https://github.com/stripe/stripe-dotnet/pull/1814) Add various API changes <!-- .hark/changes/2019-10-18_remi_add-various-api.change.md -->
  * `Requirements` and `IsDefault` on Issuing `Cardholder`.
  * Fix the name of `PhoneNumber` on Issuing `Cardholder`.
  * `PaymentMethodDetails.AuBecsDebit` on `Charge`.
  * `PaymentBehavior` on `SubscriptionItem` creation is now supported.
  * `SubscriptionData.TrialFromPlan` is now supported on Checkout `Session` creation.

## <a id="31-1-0"></a>31.1.0 - 2019-10-10
* [#1813](https://github.com/stripe/stripe-dotnet/pull/1813) Add support for Account and Person `Token` creation <!-- .hark/changes/2019-10-11_remi_add-support-account.change.md -->

## <a id="31-0-0"></a>31.0.0 - 2019-10-10
* [#1812](https://github.com/stripe/stripe-dotnet/pull/1812) Remove the `Card.ThreeDSecure` property <!-- .hark/changes/2019-10-10_ob_remove-card-threedsecure.change.md -->

## <a id="30-1-0"></a>30.1.0 - 2019-10-09
* [#1810](https://github.com/stripe/stripe-dotnet/pull/1810) Add `DeviceType` filter when listing Terminal `Reader`s <!-- .hark/changes/2019-10-10_remi_add-devicetype-filter.change.md -->

## <a id="30-0-1"></a>30.0.1 - 2019-10-09
* [#1809](https://github.com/stripe/stripe-dotnet/pull/1809) Fix `Quantity` to be nullable on `SubscriptionSchedulePhaseItem` <!-- .hark/changes/2019-10-09_remi_fix-quantity-nullable.change.md -->

## <a id="30-0-0"></a>30.0.0 - 2019-10-08
Pull requests included in this release (cf. [#1694](https://github.com/stripe/stripe-dotnet/pull/1694)) (⚠️ = breaking changes):

* ⚠️ [#1675](https://github.com/stripe/stripe-dotnet/pull/1675) Better string enums <!-- .hark/changes/2019-07-05_ob_better-string-enums.change.md -->
* ⚠️ [#1699](https://github.com/stripe/stripe-dotnet/pull/1699) Init options with forced parameter values <!-- .hark/changes/2019-07-18_ob_init-options-forced.change.md -->
* ⚠️ [#1715](https://github.com/stripe/stripe-dotnet/pull/1715) Remove support for `ExpandXXX` on each service <!-- .hark/changes/2019-07-19_ob_remove-support-expandxxx.change.md -->
* ⚠️ [#1713](https://github.com/stripe/stripe-dotnet/pull/1713) Remove various deprecated parameters and properties <!-- .hark/changes/2019-07-19_ob_remove-various-deprecated.change.md -->
* ⚠️ [#1736](https://github.com/stripe/stripe-dotnet/pull/1736) Properly use `SetupIntentPaymentMethodOptionsCardOptions` in `SetupIntentPaymentMethodOptionsOptions` <!-- .hark/changes/2019-08-12_remi_properly-use-setupintentp.change.md -->
* ⚠️ [#1738](https://github.com/stripe/stripe-dotnet/pull/1738) Removed `Id` and `FileId` suffixes to stay as close to the API as possible <!-- .hark/changes/2019-08-13_ob_removed-id-fileid.change.md -->
* [#1744](https://github.com/stripe/stripe-dotnet/pull/1744) Add a test to ensure that JSON names match property names <!-- .hark/changes/2019-08-14_ob_add-test-ensure.change.md -->
* ⚠️ [#1739](https://github.com/stripe/stripe-dotnet/pull/1739) Renaming a few more fields for consistency <!-- .hark/changes/2019-08-14_ob_renaming-few-more.change.md -->
* [#1751](https://github.com/stripe/stripe-dotnet/pull/1751) Remove dead code for service expansions <!-- .hark/changes/2019-08-16_ob_remove-dead-code.change.md -->
* [#1752](https://github.com/stripe/stripe-dotnet/pull/1752) Bump Stylecop.Analyzers to latest version <!-- .hark/changes/2019-08-19_ob_bump-stylecop-analyzers.change.md -->
* [#1755](https://github.com/stripe/stripe-dotnet/pull/1755) Bump SourceLink and create symbol package <!-- .hark/changes/2019-08-20_ob_bump-sourcelink-create.change.md -->
* ⚠️ [#1761](https://github.com/stripe/stripe-dotnet/pull/1761) Add a wholesome test to ensure proper JSON converters are applied <!-- .hark/changes/2019-09-20_ob_add-wholesome-test.change.md -->
* [#1788](https://github.com/stripe/stripe-dotnet/pull/1788) Add a test to ensure all resources inherit from `StripeEntity<>` and fix all the ones not doing it yet <!-- .hark/changes/2019-09-20_remi_add-test-ensure.change.md -->
* ⚠️ [#1802](https://github.com/stripe/stripe-dotnet/pull/1802) Remove more deprecated stuff <!-- .hark/changes/2019-10-07_ob_remove-more-deprecated.change.md -->
* ⚠️ [#1803](https://github.com/stripe/stripe-dotnet/pull/1803) Remove more `Id`/`FileId` suffixes <!-- .hark/changes/2019-10-07_ob_remove-more-id.change.md -->
* [#1804](https://github.com/stripe/stripe-dotnet/pull/1804) Enable test for JSON<->property name consistency <!-- .hark/changes/2019-10-08_ob_enable-test-json.change.md -->
* ⚠️ [#1806](https://github.com/stripe/stripe-dotnet/pull/1806) Fix `ExternalAccountUpdateOptions` <!-- .hark/changes/2019-10-08_ob_fix-externalacco.change.md -->
* ⚠️ [#1805](https://github.com/stripe/stripe-dotnet/pull/1805) Rename `SourceThreeDSecureCreateOptions.CardId` to `SourceThreeDSecureCreateOptions.Card` <!-- .hark/changes/2019-10-08_ob_rename-sourcethreed-cardid.change.md -->
* ⚠️ [#1807](https://github.com/stripe/stripe-dotnet/pull/1807) Rename `AccountOpener` to `Representative` and move to latest API version `2019-10-08` <!-- .hark/changes/2019-10-08_remi_rename-accountopene-representati.change.md -->
* [#1694](https://github.com/stripe/stripe-dotnet/pull/1694) Major version release. Refer to our [migration guide for v30](https://github.com/stripe/stripe-dotnet/wiki/Migration-guide-for-v30) for a list of backwards incompatible changes to watch out for. <!-- .hark/changes/2019-10-09_ob_major-version-release.change.md -->

## <a id="29-6-0"></a>29.6.0 - 2019-10-03
* [#1798](https://github.com/stripe/stripe-dotnet/pull/1798) Exclude auto-implemented properties from code coverage <!-- .hark/changes/2019-09-30_ob_exclude-auto-implemented.change.md -->
* [#1799](https://github.com/stripe/stripe-dotnet/pull/1799) Start testing .NET Core 3.0 <!-- .hark/changes/2019-09-30_ob_start-testing-net.change.md -->
* [#1800](https://github.com/stripe/stripe-dotnet/pull/1800) Add `PaymentIntentCanceled` and `SetupIntentCanceled` constants <!-- .hark/changes/2019-10-03_remi_add-paymentinten-setupintentc.change.md -->

## <a id="29-5-0"></a>29.5.0 - 2019-09-27
* [#1797](https://github.com/stripe/stripe-dotnet/pull/1797) Support `Status` filter when listing Terminal `Reader`s <!-- .hark/changes/2019-09-27_remi_support-status-filter.change.md -->

## <a id="29-4-0"></a>29.4.0 - 2019-09-26
* [#1794](https://github.com/stripe/stripe-dotnet/pull/1794) Add support for FPX payment method <!-- .hark/changes/2019-09-26_ob_add-support-fpx.change.md -->

## <a id="29-3-0"></a>29.3.0 - 2019-09-25
* [#1789](https://github.com/stripe/stripe-dotnet/pull/1789) Add `Last4` in AU BECS `Source` <!-- .hark/changes/2019-09-26_remi_add-last4-au.change.md -->

## <a id="29-2-1"></a>29.2.1 - 2019-09-23
* [#1791](https://github.com/stripe/stripe-dotnet/pull/1791) Add support for `Stripe-Should-Retry` header <!-- .hark/changes/2019-09-23_ob_add-support-stripe.change.md -->

## <a id="29-2-0"></a>29.2.0 - 2019-09-19
* [#1786](https://github.com/stripe/stripe-dotnet/pull/1786) Properly pass the type in `StripeEntity` <!-- .hark/changes/2019-09-19_remi_properly-pass-type.change.md -->

## <a id="29-1-0"></a>29.1.0 - 2019-09-13
* [#1785](https://github.com/stripe/stripe-dotnet/pull/1785) Properly name `UnitAmountDecimal` on `PlanTier` <!-- .hark/changes/2019-09-13_remi_properly-name-unitamountde.change.md -->

## <a id="29-0-1"></a>29.0.1 - 2019-09-12
* [#1783](https://github.com/stripe/stripe-dotnet/pull/1783) Allow `VoidedAt` on `CreditNote` to be nullable <!-- .hark/changes/2019-09-12_ob_allow-voidedat-creditnote.change.md -->
  * This is technically a breaking change, but we're releasing as a patch version as the non-nullable type made it impossible to deserialize `credit_note` objects in most cases.

## <a id="29-0-0"></a>29.0.0 - 2019-09-10
* [#1780](https://github.com/stripe/stripe-dotnet/pull/1780) Bump API version to [`2019-09-09`](https://docs.stripe.com/changelog/2019-09-09) <!-- .hark/changes/2019-09-10_ob_bump-api-version.change.md -->

## <a id="28-11-0"></a>28.11.0 - 2019-09-09
* [#1778](https://github.com/stripe/stripe-dotnet/pull/1778) Changes to `Account` and `Person` for identity verification <!-- .hark/changes/2019-09-09_ob_changes-account-person.change.md -->

## <a id="28-10-0"></a>28.10.0 - 2019-09-04
* [#1775](https://github.com/stripe/stripe-dotnet/pull/1775) Add support for `Authentication` and `Url` on Issuing `Authorization` <!-- .hark/changes/2019-09-04_ob_add-support-authenticati.change.md -->

## <a id="28-9-0"></a>28.9.0 - 2019-09-03
* [#1774](https://github.com/stripe/stripe-dotnet/pull/1774) Add decimal properties to `PlanTierOptions` <!-- .hark/changes/2019-09-03_ob_add-decimal-properties.change.md -->

## <a id="28-8-0"></a>28.8.0 - 2019-08-29
* [#1770](https://github.com/stripe/stripe-dotnet/pull/1770) Add support for `EndBehavior` on `SubscriptionSchedule` <!-- .hark/changes/2019-08-30_remi_add-support-endbehavior.change.md -->

## <a id="28-7-0"></a>28.7.0 - 2019-08-29
* [#1771](https://github.com/stripe/stripe-dotnet/pull/1771) Add `StripeConfiguration.EnableTelemetry` flag <!-- .hark/changes/2019-08-29_ob_add-stripeconfig-enableteleme.change.md -->

## <a id="28-6-0"></a>28.6.0 - 2019-08-26
* [#1767](https://github.com/stripe/stripe-dotnet/pull/1767) Add `PendingVerification` on `Account`, `Person` and `Capability` <!-- .hark/changes/2019-08-26_remi_add-pendingverif-account.change.md -->

## <a id="28-5-0"></a>28.5.0 - 2019-08-22
* [#1763](https://github.com/stripe/stripe-dotnet/pull/1763) Add support for decimal amounts on `InvoiceItem` and `Plan` and missing `Period` <!-- .hark/changes/2019-08-23_remi_add-support-decimal.change.md -->

## <a id="28-4-0"></a>28.4.0 - 2019-08-21
* [#1760](https://github.com/stripe/stripe-dotnet/pull/1760) Add support for `Mode` and `SetupIntent` on Checkout `Session` <!-- .hark/changes/2019-08-21_remi_add-support-mode.change.md -->
* [#1758](https://github.com/stripe/stripe-dotnet/pull/1758) A few Billing changes <!-- .hark/changes/2019-08-21_remi_few-billing-changes.change.md -->
  * Add support for `Schedule` to `Subscription`
  * Add missing parameters to `UpcomingInvoiceOptions` and `UpcomingInvoiceListLineItemsOptions`: `Schedule`, `SubscriptionCancelAt` and `SubscriptionCancelNow`
  * Add missing properties and parameters for a `SubscriptionSchedule` phase: `BillingThresholds`, `CollectionMethod`, `DefaultPaymentMethod` and `InvoiceSettings`

## <a id="28-3-0"></a>28.3.0 - 2019-08-20
* [#1756](https://github.com/stripe/stripe-dotnet/pull/1756) Add missing `StartDate` parameter for `SubscriptionSchedule` Update <!-- .hark/changes/2019-08-20_remi_add-missing-startdate.change.md -->

## <a id="28-2-0"></a>28.2.0 - 2019-08-16
* [#1750](https://github.com/stripe/stripe-dotnet/pull/1750) Make `ChargePaymentMethodDetailsCard.Moto` nullable <!-- .hark/changes/2019-08-16_ob_make-chargepaymen-moto.change.md -->

## <a id="28-1-0"></a>28.1.0 - 2019-08-15
* [#1748](https://github.com/stripe/stripe-dotnet/pull/1748) Update generated code <!-- .hark/changes/2019-08-15_remi_update-generated-code.change.md -->
  * Add support for `PIN` on Issuing `Card` to reflect the status of a card's PIN
  * Add support for `Executive` on Person create, update and list

## <a id="28-0-0"></a>28.0.0 - 2019-08-14
* [#1746](https://github.com/stripe/stripe-dotnet/pull/1746) Fix argument names in `SetupIntentService` methods <!-- .hark/changes/2019-08-14_ob_fix-argument-names.change.md -->
* [#1747](https://github.com/stripe/stripe-dotnet/pull/1747) Move to API version [`2019-08-14`](https://docs.stripe.com/changelog/2019-08-14) <!-- .hark/changes/2019-08-14_ob_move-api-version.change.md -->
  * Rename `platform_payments` to `transfers` in `Account`
  * Introduce `executive` as a relationship on `Person`

## <a id="27-25-1"></a>27.25.1 - 2019-08-14
* [#1745](https://github.com/stripe/stripe-dotnet/pull/1745) Fix duplicate expand values issue <!-- .hark/changes/2019-08-14_ob_fix-duplicate-expand.change.md -->

## <a id="27-25-0"></a>27.25.0 - 2019-08-14
* [#1742](https://github.com/stripe/stripe-dotnet/pull/1742) Support passing `Metadata` on `BankAccount` creation <!-- .hark/changes/2019-08-14_remi_support-passing-metadata.change.md -->

## <a id="27-24-0"></a>27.24.0 - 2019-08-09
* [#1734](https://github.com/stripe/stripe-dotnet/pull/1734) Remove `SubscriptionScheduleRevision`. <!-- .hark/changes/2019-08-09_ob_remove-subscription.change.md -->
  * Note that this is technically a breaking change, however we've chosen to release it as a minor version in light of the fact that this resource and its API methods were virtually unused.

## <a id="27-23-0"></a>27.23.0 - 2019-08-08
* [#1732](https://github.com/stripe/stripe-dotnet/pull/1732) Update generated code <!-- .hark/changes/2019-08-08_remi_update-generated-code.change.md -->
  * Add support for `PaymentMethodDetails.Card.Moto` on `Charge`
  * Add support `StatementDescriptorSuffix` on `Charge` and `PaymentIntent`
  * Add support `SubscriptionData.ApplicationFeePercent` on Checkout `Session`

## <a id="27-22-0"></a>27.22.0 - 2019-08-08
* [#1733](https://github.com/stripe/stripe-dotnet/pull/1733) Add missing `IHas*` interfaces everywhere <!-- .hark/changes/2019-08-08_ob_add-missing-ihas.change.md -->

## <a id="27-21-0"></a>27.21.0 - 2019-08-01
* [#1723](https://github.com/stripe/stripe-dotnet/pull/1723) Add support for Klarna on Sources <!-- .hark/changes/2019-08-02_remi_add-support-klarna.change.md -->

## <a id="27-20-0"></a>27.20.0 - 2019-07-31
* [#1727](https://github.com/stripe/stripe-dotnet/pull/1727) Add missing Radar events <!-- .hark/changes/2019-08-01_remi_add-missing-radar.change.md -->

## <a id="27-19-0"></a>27.19.0 - 2019-07-30
* [#1724](https://github.com/stripe/stripe-dotnet/pull/1724) Move the List `BalanceTransaction` API to `/v1/balance_transactions` <!-- .hark/changes/2019-07-31_remi_move-list-balancetrans.change.md -->

## <a id="27-18-0"></a>27.18.0 - 2019-07-26
* [#1722](https://github.com/stripe/stripe-dotnet/pull/1722) Add support for `Metadata` on `SubscriptionItemOption` <!-- .hark/changes/2019-07-26_remi_add-support-metadata.change.md -->

## <a id="27-17-0"></a>27.17.0 - 2019-07-25
* [#1719](https://github.com/stripe/stripe-dotnet/pull/1719) Add support for `Authenticated` on Charge for 3DS results in `ChargePaymentMethodDetailsCardThreeDSecure` <!-- .hark/changes/2019-07-25_remi_add-support-authenticate.change.md -->

## <a id="27-16-1"></a>27.16.1 - 2019-07-23
* [#1718](https://github.com/stripe/stripe-dotnet/pull/1718) Fix `NullReferenceException` when auto-paginating without parameters <!-- .hark/changes/2019-07-23_ob_fix-nullreferenc-auto.change.md -->

## <a id="27-16-0"></a>27.16.0 - 2019-07-22
* [#1716](https://github.com/stripe/stripe-dotnet/pull/1716) Add support for `StatementDescriptor` on `PaymentIntent` capture <!-- .hark/changes/2019-07-22_ob_add-support-statementdes.change.md -->

## <a id="27-15-0"></a>27.15.0 - 2019-07-19
* [#1711](https://github.com/stripe/stripe-dotnet/pull/1711) Add `Customer` filter when listing `CreditNote` <!-- .hark/changes/2019-07-19_remi_add-customer-filter.change.md -->
* [#1712](https://github.com/stripe/stripe-dotnet/pull/1712) Add `OffSession` parameter when updating `SubscriptionItem` <!-- .hark/changes/2019-07-19_remi_add-offsession-parameter.change.md -->

## <a id="27-14-1"></a>27.14.1 - 2019-07-18
* [#1703](https://github.com/stripe/stripe-dotnet/pull/1703) Ignore null elements when autopaginating <!-- .hark/changes/2019-07-18_ob_ignore-null-elements.change.md -->

## <a id="27-14-0"></a>27.14.0 - 2019-07-17
* [#1710](https://github.com/stripe/stripe-dotnet/pull/1710) Add support for `VoidedAt` on `CreditNote` <!-- .hark/changes/2019-07-17_remi_add-support-voidedat.change.md -->

## <a id="27-13-0"></a>27.13.0 - 2019-07-15
* [#1708](https://github.com/stripe/stripe-dotnet/pull/1708) Add support for `PaymentMethodOptions` on `PaymentIntent` and `SetupIntent` <!-- .hark/changes/2019-07-16_remi_add-support-paymentmetho.change.md -->

## <a id="27-12-0"></a>27.12.0 - 2019-07-15
* [#1706](https://github.com/stripe/stripe-dotnet/pull/1706) Various changes relaed to SCA for Billing <!-- .hark/changes/2019-07-15_remi_various-changes-relaed.change.md -->
  * Add support for `PendingSetupIntent` on `Subscription`
  * Add support for `PaymentBehavior` on `Subscription` creation and update
  * Add support for `PaymentBehavior` on `SubscriptionItem` update
  * Add support for `OffSession` when paying an `Invoice`
  * Add support for `OffSession` on `Subscription` creation and update

## <a id="27-11-0"></a>27.11.0 - 2019-07-11
* [#1705](https://github.com/stripe/stripe-dotnet/pull/1705) Fix missing interfaces <!-- .hark/changes/2019-07-11_ob_fix-missing-interfaces.change.md -->

## <a id="27-10-0"></a>27.10.0 - 2019-07-09
* [#1696](https://github.com/stripe/stripe-dotnet/pull/1696) Add support for `Confirm` and `ReturnUrl` on `SetupIntent` creation <!-- .hark/changes/2019-07-10_remi_add-support-confirm.change.md -->

## <a id="27-9-1"></a>27.9.1 - 2019-07-09
* [#1702](https://github.com/stripe/stripe-dotnet/pull/1702) Don't create `AnyOf` instances with null values <!-- .hark/changes/2019-07-10_ob_don-t-create.change.md -->

## <a id="27-9-0"></a>27.9.0 - 2019-07-05
* [#1687](https://github.com/stripe/stripe-dotnet/pull/1687) Add support for `SetupFutureUsage` on `PaymentIntent` update and confirm <!-- .hark/changes/2019-07-05_remi_add-support-setupfutureu.change.md -->
* [#1693](https://github.com/stripe/stripe-dotnet/pull/1693) Add support for `SetupFutureUsage` on Checkout `Session` <!-- .hark/changes/2019-07-05_remi_add-support-setupfutureu2.change.md -->

## <a id="27-8-1"></a>27.8.1 - 2019-07-03
* [#1689](https://github.com/stripe/stripe-dotnet/pull/1689) Add documentation for the `PaymentIntent` resource and APIs <!-- .hark/changes/2019-07-03_remi_add-documentatio-paymentinten.change.md -->

## <a id="27-8-0"></a>27.8.0 - 2019-07-02
* [#1688](https://github.com/stripe/stripe-dotnet/pull/1688) Remove `Equals` and `GetHashCode` methods from `AnyOf` <!-- .hark/changes/2019-07-02_ob_remove-equals-gethashcode.change.md -->

## <a id="27-7-0"></a>27.7.0 - 2019-07-02
* [#1679](https://github.com/stripe/stripe-dotnet/pull/1679) Add `CollectionMethod` for `Invoice` and `Subscription` <!-- .hark/changes/2019-07-02_remi_add-collectionme-invoice.change.md -->

## <a id="27-6-0"></a>27.6.0 - 2019-07-01
* [#1686](https://github.com/stripe/stripe-dotnet/pull/1686) Allow `OffSession` to be a bool or a string on `PaymentIntent` creation and confirmation <!-- .hark/changes/2019-07-01_remi_allow-offsession-bool.change.md -->

## <a id="27-5-0"></a>27.5.0 - 2019-07-01
* [#1684](https://github.com/stripe/stripe-dotnet/pull/1684) Add `DefaultSource` and `DefaultPaymentMethod` on `SubscriptionSchedule` <!-- .hark/changes/2019-07-01_remi_add-defaultsourc-defaultpayme.change.md -->
* [#1682](https://github.com/stripe/stripe-dotnet/pull/1682) Add support for the `SetupIntent` resource and APIs <!-- .hark/changes/2019-07-01_remi_add-support-setupintent.change.md -->

## <a id="27-4-0"></a>27.4.0 - 2019-06-26
* [#1680](https://github.com/stripe/stripe-dotnet/pull/1680) Allow null API key in `StripeClient` <!-- .hark/changes/2019-06-26_ob_allow-null-api.change.md -->

## <a id="27-3-2"></a>27.3.2 - 2019-06-20
* [#1671](https://github.com/stripe/stripe-dotnet/pull/1671) Use own JSON encoding options for telemetry data <!-- .hark/changes/2019-06-20_brandur_use-own-json.change.md -->

## <a id="27-3-1"></a>27.3.1 - 2019-06-17
* [#1668](https://github.com/stripe/stripe-dotnet/pull/1668) Manually enable TLS 1.2 for .NET Framework 4.5 <!-- .hark/changes/2019-06-18_ob_manually-enable-tls.change.md -->

## <a id="27-3-0"></a>27.3.0 - 2019-06-17
* [#1606](https://github.com/stripe/stripe-dotnet/pull/1606) Add support for `CustomerBalanceTransaction` resource and APIs <!-- .hark/changes/2019-06-17_remi_add-support-customerbala.change.md -->

## <a id="27-2-0"></a>27.2.0 - 2019-06-14
* [#1664](https://github.com/stripe/stripe-dotnet/pull/1664) Add support for `MerchantAmount` `MerchantCurrency` to Issuing `Transaction` <!-- .hark/changes/2019-06-14_remi_add-support-merchantamou.change.md -->
* [#1665](https://github.com/stripe/stripe-dotnet/pull/1665) Add support for `SubmitType` to Checkout `Session` <!-- .hark/changes/2019-06-14_remi_add-support-submittype.change.md -->

## <a id="27-1-3"></a>27.1.3 - 2019-06-12
* [#1661](https://github.com/stripe/stripe-dotnet/pull/1661) Fix handling of null values with `AnyOf` <!-- .hark/changes/2019-06-12_ob_fix-handling-null.change.md -->
* [#1660](https://github.com/stripe/stripe-dotnet/pull/1660) Fix possible NRE in expandable field accessors <!-- .hark/changes/2019-06-12_ob_fix-possible-nre.change.md -->

## <a id="27-1-2"></a>27.1.2 - 2019-06-10
* [#1658](https://github.com/stripe/stripe-dotnet/pull/1658) Add `ConfigureAwait(false)` to all async calls <!-- .hark/changes/2019-06-10_ob_add-configureawa-false.change.md -->

## <a id="27-1-1"></a>27.1.1 - 2019-06-10
* [#1657](https://github.com/stripe/stripe-dotnet/pull/1657) Fix file creation requests <!-- .hark/changes/2019-06-10_ob_fix-file-creation.change.md -->
* [#1656](https://github.com/stripe/stripe-dotnet/pull/1656) Fix JSON property name for `Person.IdNumberProvided` <!-- .hark/changes/2019-06-10_ob_fix-json-property.change.md -->

## <a id="27-1-0"></a>27.1.0 - 2019-06-10
* [#1655](https://github.com/stripe/stripe-dotnet/pull/1655) Add setters for expandable fields properties <!-- .hark/changes/2019-06-10_ob_add-setters-expandable.change.md -->

## <a id="27-0-0"></a>27.0.0 - 2019-06-07
Major version release. Refer to our [migration guide for v27](https://github.com/stripe/stripe-dotnet/wiki/Migration-guide-for-v27) for a list of backwards incompatible changes to watch out for.

Pull requests included in this release (cf. [#1482](https://github.com/stripe/stripe-dotnet/pull/1482)):

* [#1480](https://github.com/stripe/stripe-dotnet/pull/1480) Remove unnecessary uses of `Mapper` <!-- .hark/changes/2019-01-21_ob_remove-unnecessary-uses.change.md -->
* [#1478](https://github.com/stripe/stripe-dotnet/pull/1478) Better serialization <!-- .hark/changes/2019-01-22_ob_better-serializatio.change.md -->
* [#1483](https://github.com/stripe/stripe-dotnet/pull/1483) Standardize signature of `OAuthTokenService.Deauthorize` <!-- .hark/changes/2019-01-23_ob_standardize-signature-oauthtokense.change.md -->
* [#1485](https://github.com/stripe/stripe-dotnet/pull/1485) Modernize `StripeConfiguration` <!-- .hark/changes/2019-01-24_ob_modernize-stripeconfig.change.md -->
* [#1484](https://github.com/stripe/stripe-dotnet/pull/1484) New `FromJson` method <!-- .hark/changes/2019-01-24_ob_new-fromjson-method.change.md -->
* [#1490](https://github.com/stripe/stripe-dotnet/pull/1490) Move base URLs out of resource services where possible <!-- .hark/changes/2019-01-28_ob_move-base-urls.change.md -->
* [#1489](https://github.com/stripe/stripe-dotnet/pull/1489) Replace `Parameter` custom class with `KeyValuePair<string, string>` <!-- .hark/changes/2019-01-28_ob_replace-parameter-custom.change.md -->
* [#1481](https://github.com/stripe/stripe-dotnet/pull/1481) Rewrite expandable field handling <!-- .hark/changes/2019-01-28_ob_rewrite-expandable-field.change.md -->
* [#1488](https://github.com/stripe/stripe-dotnet/pull/1488) Simplify `Service` request methods <!-- .hark/changes/2019-01-28_ob_simplify-service-request.change.md -->
* [#1494](https://github.com/stripe/stripe-dotnet/pull/1494) Minor code fixes <!-- .hark/changes/2019-01-29_ob_minor-code-fixes.change.md -->
* [#1493](https://github.com/stripe/stripe-dotnet/pull/1493) Refactor `Client` class <!-- .hark/changes/2019-01-29_ob_refactor-client-class.change.md -->
* [#1496](https://github.com/stripe/stripe-dotnet/pull/1496) Remove `Mapper` class <!-- .hark/changes/2019-02-01_ob_remove-mapper-class.change.md -->
* [#1500](https://github.com/stripe/stripe-dotnet/pull/1500) Minor improvements in `EventUtility` <!-- .hark/changes/2019-02-03_ob_minor-improvements-eventutility.change.md -->
* [#1499](https://github.com/stripe/stripe-dotnet/pull/1499) Simplify handling of `Expand` and `ExtraParams` <!-- .hark/changes/2019-02-04_ob_simplify-handling-expand.change.md -->
* [#1504](https://github.com/stripe/stripe-dotnet/pull/1504) More request encoding refactoring <!-- .hark/changes/2019-02-08_ob_more-request-encoding.change.md -->
* [#1508](https://github.com/stripe/stripe-dotnet/pull/1508) Introduce new `Request` class to represent requests to Stripe's API <!-- .hark/changes/2019-02-09_ob_introduce-new-request.change.md -->
* [#1509](https://github.com/stripe/stripe-dotnet/pull/1509) Fixes to `FileService` and `OAuthTokenService` <!-- .hark/changes/2019-02-10_ob_fixes-fileservice-oauthtokense.change.md -->
* [#1487](https://github.com/stripe/stripe-dotnet/pull/1487) Replace `Requestor` with `StripeClient` and `HttpClient` <!-- .hark/changes/2019-02-11_ob_replace-requestor-stripeclient.change.md -->
* [#1511](https://github.com/stripe/stripe-dotnet/pull/1511) Remove extension methods <!-- .hark/changes/2019-02-12_ob_remove-extension-methods.change.md -->
* [#1513](https://github.com/stripe/stripe-dotnet/pull/1513) Add support for telemetry <!-- .hark/changes/2019-02-13_ob_add-support-telemetry.change.md -->
* [#1516](https://github.com/stripe/stripe-dotnet/pull/1516) Make `parent` on `OrderItem` expandable <!-- .hark/changes/2019-02-14_ob_make-parent-orderitem.change.md -->
* [#1519](https://github.com/stripe/stripe-dotnet/pull/1519) Add missing attributes to `StripeError` <!-- .hark/changes/2019-02-15_ob_add-missing-attributes.change.md -->
* [#1518](https://github.com/stripe/stripe-dotnet/pull/1518) Automatic request retries <!-- .hark/changes/2019-02-16_ob_automatic-request-retries.change.md -->
* [#1534](https://github.com/stripe/stripe-dotnet/pull/1534) Remove parameters are internal only on `PaymentIntent` <!-- .hark/changes/2019-02-21_ob_remove-parameters-internal.change.md -->
* [#1537](https://github.com/stripe/stripe-dotnet/pull/1537) Various minor cleanups <!-- .hark/changes/2019-02-21_ob_various-minor-cleanups.change.md -->
* [#1520](https://github.com/stripe/stripe-dotnet/pull/1520) API key validation <!-- .hark/changes/2019-02-22_ob_api-key-validation.change.md -->
* [#1536](https://github.com/stripe/stripe-dotnet/pull/1536) Check validity of JSON in OK responses <!-- .hark/changes/2019-02-22_ob_check-validity-json.change.md -->
* [#1538](https://github.com/stripe/stripe-dotnet/pull/1538) Enforce that all properties have a Json attribute <!-- .hark/changes/2019-02-22_ob_enforce-all-properties.change.md -->
* [#1542](https://github.com/stripe/stripe-dotnet/pull/1542) Improved OAuth support <!-- .hark/changes/2019-03-28_ob_improved-oauth-support.change.md -->
* [#1563](https://github.com/stripe/stripe-dotnet/pull/1563) Rename `DuplicateChargeDocumentation` to be more consistent with `FileId` <!-- .hark/changes/2019-03-30_ob_rename-duplicatecha-more.change.md -->
* [#1495](https://github.com/stripe/stripe-dotnet/pull/1495) `AnyOf<>` generic class to handle polymorphic parameters <!-- .hark/changes/2019-04-30_ob_anyof-generic-class.change.md -->
* [#1598](https://github.com/stripe/stripe-dotnet/pull/1598) Add support for `file_link_data` <!-- .hark/changes/2019-05-01_ob_add-support-filelinkdata.change.md -->
* [#1596](https://github.com/stripe/stripe-dotnet/pull/1596) Add support for passing application information <!-- .hark/changes/2019-05-02_ob_add-support-passing.change.md -->
* [#1603](https://github.com/stripe/stripe-dotnet/pull/1603) Rename `StripeConnectAccountId` to `StripeAccount` <!-- .hark/changes/2019-05-02_ob_rename-stripeconnec-stripeaccoun.change.md -->
* [#1602](https://github.com/stripe/stripe-dotnet/pull/1602) Update README <!-- .hark/changes/2019-05-02_ob_update-readme.change.md -->
* [#1609](https://github.com/stripe/stripe-dotnet/pull/1609) Add wholesome test to check JSON names <!-- .hark/changes/2019-05-06_ob_add-wholesome-test.change.md -->
* [#1616](https://github.com/stripe/stripe-dotnet/pull/1616) Raise `ArgumentException` on null or empty IDs <!-- .hark/changes/2019-05-13_ob_raise-argumentexce-null.change.md -->
* [#1615](https://github.com/stripe/stripe-dotnet/pull/1615) Remove `System.Collections.Immutable` dependency <!-- .hark/changes/2019-05-13_ob_remove-system-collections.change.md -->
* [#1623](https://github.com/stripe/stripe-dotnet/pull/1623) Move default values for `SystemNetHttpClient` <!-- .hark/changes/2019-05-21_ob_move-default-values.change.md -->
* [#1622](https://github.com/stripe/stripe-dotnet/pull/1622) Remove `StripeConfiguration.EnableTelemetry` flag <!-- .hark/changes/2019-05-21_ob_remove-stripeconfig-enableteleme.change.md -->
* [#1631](https://github.com/stripe/stripe-dotnet/pull/1631) Refactor `StripeClient` setup in tests <!-- .hark/changes/2019-05-28_ob_refactor-stripeclient-setup.change.md -->
* [#1632](https://github.com/stripe/stripe-dotnet/pull/1632) Set base URLs in StripeClient instead of StripeConfiguration <!-- .hark/changes/2019-05-28_ob_set-base-urls.change.md -->
* [#1633](https://github.com/stripe/stripe-dotnet/pull/1633) Add support for setting API key and client ID in `StripeClient` <!-- .hark/changes/2019-05-30_ob_add-support-setting.change.md -->
* [#1635](https://github.com/stripe/stripe-dotnet/pull/1635) Add support for setting `MaxNetworkRetries` and `AppInfo` in `SystemNetHttpClient` <!-- .hark/changes/2019-05-30_ob_add-support-setting2.change.md -->
* [#1634](https://github.com/stripe/stripe-dotnet/pull/1634) Use `StripeClient` instance in tests <!-- .hark/changes/2019-05-30_ob_use-stripeclient-instance.change.md -->
* [#1640](https://github.com/stripe/stripe-dotnet/pull/1640) Make base URLs in `StripeClient` readonly <!-- .hark/changes/2019-05-31_ob_make-base-urls.change.md -->
* [#1639](https://github.com/stripe/stripe-dotnet/pull/1639) Make client in services readonly <!-- .hark/changes/2019-05-31_ob_make-client-services.change.md -->
* [#1643](https://github.com/stripe/stripe-dotnet/pull/1643) Add `AddRangeExpand` method to `BaseOptions` <!-- .hark/changes/2019-06-06_ob_add-addrangeexpa-method.change.md -->
* [#1644](https://github.com/stripe/stripe-dotnet/pull/1644) Add options classes for `Get`/`GetAsync` methods <!-- .hark/changes/2019-06-06_ob_add-options-classes.change.md -->
* [#1646](https://github.com/stripe/stripe-dotnet/pull/1646) Deprecate `Expand` properties on services <!-- .hark/changes/2019-06-06_ob_deprecate-expand-properties.change.md -->
* [#1647](https://github.com/stripe/stripe-dotnet/pull/1647) Use constants instead of static strings <!-- .hark/changes/2019-06-06_ob_use-constants-instead.change.md -->
* [#1648](https://github.com/stripe/stripe-dotnet/pull/1648) Update `README.md` <!-- .hark/changes/2019-06-07_ob_update-readme-md.change.md -->

## <a id="26-1-0"></a>26.1.0 - 2019-06-06
* [#1638](https://github.com/stripe/stripe-dotnet/pull/1638) Add support for `Balance` and deprecate `AccountBalance` on Customer <!-- .hark/changes/2019-06-06_remi_add-support-balance.change.md -->
* [#1637](https://github.com/stripe/stripe-dotnet/pull/1637) Add support for `Location` on Terminal `ConnectionToken` <!-- .hark/changes/2019-06-06_remi_add-support-location.change.md -->

## <a id="26-0-0"></a>26.0.0 - 2019-05-24
* [#1628](https://github.com/stripe/stripe-dotnet/pull/1628) Pin library to API version `2019-05-16` <!-- .hark/changes/2019-05-24_ob_pin-library-api.change.md -->

## <a id="25-20-0"></a>25.20.0 - 2019-05-24
* [#1629](https://github.com/stripe/stripe-dotnet/pull/1629) Add missing `description` parameter to `PayoutCreateOptions` <!-- .hark/changes/2019-05-24_ob_add-missing-description.change.md -->
* [#1626](https://github.com/stripe/stripe-dotnet/pull/1626) Add support for `radar.early_warning_fraud` resource <!-- .hark/changes/2019-05-24_ob_add-support-radar.change.md -->

## <a id="25-19-1"></a>25.19.1 - 2019-05-22
* [#1624](https://github.com/stripe/stripe-dotnet/pull/1624) Update comment for `TaxId.Type` with new possible types <!-- .hark/changes/2019-05-22_ob_update-comment-taxid.change.md -->

## <a id="25-19-0"></a>25.19.0 - 2019-05-16
* [#1617](https://github.com/stripe/stripe-dotnet/pull/1617) Add `OffSession` parameter to `PaymentIntent` <!-- .hark/changes/2019-05-17_ob_add-offsession-parameter.change.md -->
* [#1618](https://github.com/stripe/stripe-dotnet/pull/1618) Add support for kana and kanji variations of statement descriptors <!-- .hark/changes/2019-05-17_ob_add-support-kana.change.md -->

## <a id="25-18-0"></a>25.18.0 - 2019-05-14
* [#1612](https://github.com/stripe/stripe-dotnet/pull/1612) Add support for the `Capability` resource and APIs <!-- .hark/changes/2019-05-14_ob_add-support-capability.change.md -->

## <a id="25-17-0"></a>25.17.0 - 2019-05-10
* [#1613](https://github.com/stripe/stripe-dotnet/pull/1613) Add `StartDate` to `Subscription` <!-- .hark/changes/2019-05-10_remi_add-startdate-subscription.change.md -->

## <a id="25-16-1"></a>25.16.1 - 2019-05-07
* [#1610](https://github.com/stripe/stripe-dotnet/pull/1610) Mark `OperatorAccount` as deprecated across all Terminal APIs <!-- .hark/changes/2019-05-08_remi_mark-operatoracco-deprecated.change.md -->

## <a id="25-16-0"></a>25.16.0 - 2019-05-06
* [#1608](https://github.com/stripe/stripe-dotnet/pull/1608) Add missing constants for known Events <!-- .hark/changes/2019-05-06_remi_add-missing-constants.change.md -->
* [#1607](https://github.com/stripe/stripe-dotnet/pull/1607) Support listing Charges by PaymentIntent id <!-- .hark/changes/2019-05-06_remi_support-listing-charges.change.md -->

## <a id="25-15-0"></a>25.15.0 - 2019-05-03
* [#1601](https://github.com/stripe/stripe-dotnet/pull/1601) Add support for `ReplacementFor` and `ReplacementReason` on Issuing `Card` creation <!-- .hark/changes/2019-05-04_remi_add-support-replacementf.change.md -->
* [#1605](https://github.com/stripe/stripe-dotnet/pull/1605) Fix multiple properties to have the right JSON name. <!-- .hark/changes/2019-05-04_remi_fix-multiple-properties.change.md -->

## <a id="25-14-0"></a>25.14.0 - 2019-05-02
* [#1600](https://github.com/stripe/stripe-dotnet/pull/1600) Add support for `CustomerId` on `PaymentIntentListOptions` <!-- .hark/changes/2019-05-03_remi_add-support-customerid.change.md -->

## <a id="25-13-0"></a>25.13.0 - 2019-04-29
* [#1595](https://github.com/stripe/stripe-dotnet/pull/1595) Add support for ACSS debit Sources <!-- .hark/changes/2019-04-30_remi_add-support-acss.change.md -->

## <a id="25-12-0"></a>25.12.0 - 2019-04-24
* [#1593](https://github.com/stripe/stripe-dotnet/pull/1593) Add missing event types <!-- .hark/changes/2019-04-25_remi_add-missing-event.change.md -->

## <a id="25-11-0"></a>25.11.0 - 2019-04-24
* [#1572](https://github.com/stripe/stripe-dotnet/pull/1572) Add support for the `TaxRate` resource and APIs <!-- .hark/changes/2019-04-24_remi_add-support-taxrate.change.md -->

## <a id="25-10-0"></a>25.10.0 - 2019-04-22
* [#1588](https://github.com/stripe/stripe-dotnet/pull/1588) Add `CustomerEmail` to `Invoice` <!-- .hark/changes/2019-04-23_remi_add-customeremai-invoice.change.md -->
* [#1587](https://github.com/stripe/stripe-dotnet/pull/1587) Add missing `person.*` events <!-- .hark/changes/2019-04-23_remi_add-missing-person.change.md -->
* [#1578](https://github.com/stripe/stripe-dotnet/pull/1578) Add support for the `TaxId` resource and APIs <!-- .hark/changes/2019-04-23_remi_add-support-taxid.change.md -->

## <a id="25-9-0"></a>25.9.0 - 2019-04-18
* [#1574](https://github.com/stripe/stripe-dotnet/pull/1574) Add support for `Address`, `Name`, `Phone` and `PreferredLocales` on `Customer` and related fields on `Invoice` <!-- .hark/changes/2019-04-18_remi_add-support-address.change.md -->
* [#1564](https://github.com/stripe/stripe-dotnet/pull/1564) Add support for the `CreditNote` resource and APIs <!-- .hark/changes/2019-04-18_remi_add-support-creditnote.change.md -->

## <a id="25-8-0"></a>25.8.0 - 2019-04-16
* [#1440](https://github.com/stripe/stripe-dotnet/pull/1440) Add support for the Checkout `Session` resource and APIs <!-- .hark/changes/2019-04-17_remi_add-support-checkout.change.md -->
* [#1581](https://github.com/stripe/stripe-dotnet/pull/1581) Add support for passing `PaymentMethodId` on `Customer` creation <!-- .hark/changes/2019-04-17_remi_add-support-passing.change.md -->
* [#1577](https://github.com/stripe/stripe-dotnet/pull/1577) Add support for `Version` and `Succeeded` properties in `ChargePaymentMethodDetailsCardThreeDSecure` <!-- .hark/changes/2019-04-17_remi_add-support-version.change.md -->

## <a id="25-7-1"></a>25.7.1 - 2019-04-16
* [#1582](https://github.com/stripe/stripe-dotnet/pull/1582) Fix `AuthorizationResponseCode` and `CardholderVerificationMethod` on `ChargePaymentMethodDetailsCardPresentReceipt` to be `string` instead of `long` <!-- .hark/changes/2019-04-16_remi_fix-authorizatio-cardholderve.change.md -->
* [#1583](https://github.com/stripe/stripe-dotnet/pull/1583) Fix `BillingDetailsOptions` to support `Email`, `Name` and `Phone` and remove the other invalid properties for `PaymentMethod` create and update <!-- .hark/changes/2019-04-16_remi_fix-billingdetai-support.change.md -->

## <a id="25-7-0"></a>25.7.0 - 2019-04-15
* [#1580](https://github.com/stripe/stripe-dotnet/pull/1580) Make `payment_intent` on `Invoice` expandable instead of being auto-expanded <!-- .hark/changes/2019-04-15_remi_make-paymentinten-invoice.change.md -->

## <a id="25-6-0"></a>25.6.0 - 2019-04-09
* [#1573](https://github.com/stripe/stripe-dotnet/pull/1573) Add support for the `confirmation_method` parameter on `PaymentIntent` creation <!-- .hark/changes/2019-04-10_remi_add-support-confirmation.change.md -->

## <a id="25-5-0"></a>25.5.0 - 2019-04-09
* [#1567](https://github.com/stripe/stripe-dotnet/pull/1567) Add support for `PaymentIntent` and `PaymentMethod` on `Customer`, `Invoice` and `Subscription` <!-- .hark/changes/2019-04-09_remi_add-support-paymentinten.change.md -->

## <a id="25-4-0"></a>25.4.0 - 2019-04-05
* [#1568](https://github.com/stripe/stripe-dotnet/pull/1568) Add BECS Source Type <!-- .hark/changes/2019-04-05_ob_add-becs-source.change.md -->

## <a id="25-3-0"></a>25.3.0 - 2019-03-29
* [#1562](https://github.com/stripe/stripe-dotnet/pull/1562) Add support for `submit` when updating a `Dispute` <!-- .hark/changes/2019-03-29_ob_add-support-submit.change.md -->

## <a id="25-2-0"></a>25.2.0 - 2019-03-25
* [#1559](https://github.com/stripe/stripe-dotnet/pull/1559) Added `Incomplete` and `IncompleteExpired` subscription statuses <!-- .hark/changes/2019-03-25_ob_added-incomplete-incompleteex.change.md -->

## <a id="25-1-0"></a>25.1.0 - 2019-03-22
* [#1557](https://github.com/stripe/stripe-dotnet/pull/1557) Add support for `person_token` on `Person` creation <!-- .hark/changes/2019-03-22_remi_add-support-persontoken.change.md -->

## <a id="25-0-0"></a>25.0.0 - 2019-03-19
* [#1552](https://github.com/stripe/stripe-dotnet/pull/1552) Add support for API version [2019-03-14](https://docs.stripe.com/changelog/2019-03-14): <!-- .hark/changes/2019-03-19_remi_add-support-api.change.md -->
  * The library is now pinned to API version `2019-03-14`.
  * Subscriptions are now created with `status: "incomplete"` if the first payment fails.
  * `PaymentIntentLastPaymentError` was removed in favour of `StripeError`.

## <a id="24-7-0"></a>24.7.0 - 2019-03-19

## <a id="24-6-0"></a>24.6.0 - 2019-03-18
* [#1554](https://github.com/stripe/stripe-dotnet/pull/1554) Add support for deleting a Terminal `Location` and `Reader` <!-- .hark/changes/2019-03-19_remi_add-support-deleting.change.md -->
* [#1541](https://github.com/stripe/stripe-dotnet/pull/1541) Add support for the `PaymentMethod` resource and APIs <!-- .hark/changes/2019-03-19_remi_add-support-paymentmetho.change.md -->

## <a id="24-5-0"></a>24.5.0 - 2019-03-13
* [#1551](https://github.com/stripe/stripe-dotnet/pull/1551) Add support for `columns` on `ReportRun` and `default_columns` on `ReportType` <!-- .hark/changes/2019-03-14_remi_add-support-columns.change.md -->

## <a id="24-4-1"></a>24.4.1 - 2019-03-11
* Fix 24.4.0 release. The version that was pushed to NuGet did not include the changes from 24.4.0. <!-- .hark/changes/2019-03-11_unknown_fix-24-4.change.md -->

## <a id="24-4-0"></a>24.4.0 - 2019-03-11
* [#1550](https://github.com/stripe/stripe-dotnet/pull/1550) Add support for `amount` on `Issuing.Transaction` <!-- .hark/changes/2019-03-11_ob_add-support-amount.change.md -->

## <a id="24-3-0"></a>24.3.0 - 2019-03-06
* [#1548](https://github.com/stripe/stripe-dotnet/pull/1548) Add support for `backdate_start_date` and `cancel_at` on `Subscription` <!-- .hark/changes/2019-03-07_remi_add-support-backdatestar.change.md -->

## <a id="24-2-0"></a>24.2.0 - 2019-03-05
* [#1547](https://github.com/stripe/stripe-dotnet/pull/1547) Add support for `current_period_end` and `current_period_start` when listing `Invoice`s <!-- .hark/changes/2019-03-06_remi_add-support-currentperio.change.md -->

## <a id="24-1-0"></a>24.1.0 - 2019-02-28
* [#1546](https://github.com/stripe/stripe-dotnet/pull/1546) Add support for `api_version` on `WebhookEndpoint` <!-- .hark/changes/2019-02-28_remi_add-support-apiversion.change.md -->
* [#1533](https://github.com/stripe/stripe-dotnet/pull/1533) Add support for `client_secret` and `shipping` on `PaymentIntent` confirmation <!-- .hark/changes/2019-02-28_remi_add-support-clientsecret.change.md -->
* [#1545](https://github.com/stripe/stripe-dotnet/pull/1545) Add support for `latest_invoice` on `Subscription` <!-- .hark/changes/2019-02-28_remi_add-support-latestinvoic.change.md -->
* [#1539](https://github.com/stripe/stripe-dotnet/pull/1539) Add support for `status_transitions` and `created` on `Invoice` <!-- .hark/changes/2019-02-28_remi_add-support-statustransi.change.md -->

## <a id="24-0-2"></a>24.0.2 - 2019-02-20
* [#1531](https://github.com/stripe/stripe-dotnet/pull/1531) Fix deserialization of `ChargeTransferData.Amount` when it is `null` <!-- .hark/changes/2019-02-20_ob_fix-deserializat-chargetransf.change.md -->

## <a id="24-0-1"></a>24.0.1 - 2019-02-20
* [#1527](https://github.com/stripe/stripe-dotnet/pull/1527) Fix encoding for `SubscriptionScheduleInvoiceSettingsOptions` and `SubscriptionScheduleRenewalIntervalOptions` <!-- .hark/changes/2019-02-20_ob_fix-encoding-subscription.change.md -->
* [#1530](https://github.com/stripe/stripe-dotnet/pull/1530) Fix pinned API version to `2019-02-19` <!-- .hark/changes/2019-02-20_ob_fix-pinned-api.change.md -->

## <a id="24-0-0"></a>24.0.0 - 2019-02-19
**Important:** This version is non-functional and has been yanked in favor of 24.0.1.

* [#1492](https://github.com/stripe/stripe-dotnet/pull/1492) Changes related to the new API version `2019-02-19`: <!-- .hark/changes/2019-02-19_remi_changes-related-new.change.md -->
  * The library is now pinned to API version `2019-02-19`
  * Numerous changes to the `Account` resource and APIs:
    * The `legal_entity` property on the Account API resource has been replaced with `individual`, `company`, and `business_type`.
    * The `verification` hash has been replaced with a `requirements` hash.
    * Multiple top-level properties were moved to the `settings` hash.
    * The `keys` property on `Account` has been removed. Platforms should authenticate as their connected accounts with their own key via the `Stripe-Account` [header](https://stripe.com/docs/connect/authentication#authentication-via-the-stripe-account-header).
  * The `Birthday` class is now named `Dob`.
  * The `TermsOfServiceAcceptance` class is now named `AccountTosAcceptance`.
  * The `requested_capabilities` property on `Account` creation is now required for accounts in the US.
  * The deprecated parameter `save_source_to_customer` on `PaymentIntent` has now been removed. Use `save_payment_method` instead.

## <a id="23-2-0"></a>23.2.0 - 2019-02-19
* [#1526](https://github.com/stripe/stripe-dotnet/pull/1526) Add support for `card_present` sources <!-- .hark/changes/2019-02-19_ob_add-support-cardpresent.change.md -->

## <a id="23-1-0"></a>23.1.0 - 2019-02-18
* [#1524](https://github.com/stripe/stripe-dotnet/pull/1524) Add support for `requested_capabilities` when creating or updating an `Account` and `capabilities` on the `Account` resource <!-- .hark/changes/2019-02-18_remi_add-support-requestedcap.change.md -->
* [#1523](https://github.com/stripe/stripe-dotnet/pull/1523) Add support for `save_payment_method` when creating, updating and confirming a `PaymentIntent` <!-- .hark/changes/2019-02-18_remi_add-support-savepaymentm.change.md -->

## <a id="23-0-0"></a>23.0.0 - 2019-02-12
* [#1501](https://github.com/stripe/stripe-dotnet/pull/1501) Add support for API version `2019-02-11` with changes to Payment Intents <!-- .hark/changes/2019-02-13_remi_add-support-api.change.md -->
  * The library is now pinned to API version `2019-02-11`.
  * `PaymentIntentSourceAction`, `PaymentIntentSourceActionValueAuthorizeWithUrl` and `NextSourceAction` are now replaced by `PaymentIntentNextAction`, `PaymentIntentNextActionRedirectToUrl` and `NextAction` instead.
  * `AllowedSourceTypes` is now replaced by `PaymentMethodTypes` instead.
* [#1469](https://github.com/stripe/stripe-dotnet/pull/1469) Add support for `transfer_data[destination]` on `Subscription`. <!-- .hark/changes/2019-02-13_remi_add-support-transferdata.change.md -->

## <a id="22-9-0"></a>22.9.0 - 2019-02-12
* [#1491](https://github.com/stripe/stripe-dotnet/pull/1491) Add support for `SubscriptionSchedule` and `SubscriptionScheduleRevision`. Also add support for `InvoiceSettings` on `Customer <!-- .hark/changes/2019-02-12_remi_add-support-subscription.change.md -->
* [#1512](https://github.com/stripe/stripe-dotnet/pull/1512) Add support for `TransferData.Amount` on `Charge` <!-- .hark/changes/2019-02-12_remi_add-support-transferdata.change.md -->

## <a id="22-8-1"></a>22.8.1 - 2019-02-04
* [#1498](https://github.com/stripe/stripe-dotnet/pull/1498) Handle OAuth error messages in `StripeException` <!-- .hark/changes/2019-02-04_ob_handle-oauth-error.change.md -->

## <a id="22-8-0"></a>22.8.0 - 2019-01-25
* [#1470](https://github.com/stripe/stripe-dotnet/pull/1470) Add support for OAuth methods <!-- .hark/changes/2019-01-25_remi_add-support-oauth.change.md -->

## <a id="22-7-0"></a>22.7.0 - 2019-01-19
* [#1438](https://github.com/stripe/stripe-dotnet/pull/1438) Revert license change <!-- .hark/changes/2018-12-17_ob_revert-license-change.change.md -->

## <a id="22-6-0"></a>22.6.0 - 2019-01-17
* [#1475](https://github.com/stripe/stripe-dotnet/pull/1475) Add `OperatorAccount` to Terminal options <!-- .hark/changes/2019-01-18_remi_add-operatoracco-terminal.change.md -->
* [#1477](https://github.com/stripe/stripe-dotnet/pull/1477) Added `paid_out_of_band` to `Invoice` <!-- .hark/changes/2019-01-18_remi_added-paidoutofban-invoice.change.md -->
* [#1476](https://github.com/stripe/stripe-dotnet/pull/1476) Added `receipt_url` property to `Charge` <!-- .hark/changes/2019-01-18_remi_added-receipturl-property.change.md -->

## <a id="22-5-0"></a>22.5.0 - 2019-01-17
* [#1472](https://github.com/stripe/stripe-dotnet/pull/1472) Add support for billing thresholds <!-- .hark/changes/2019-01-17_remi_add-support-billing.change.md -->
* [#1471](https://github.com/stripe/stripe-dotnet/pull/1471) Add support for `custom_fields` and `footer` on `Invoice` <!-- .hark/changes/2019-01-17_remi_add-support-customfields.change.md -->

## <a id="22-4-0"></a>22.4.0 - 2019-01-10
* [#1456](https://github.com/stripe/stripe-dotnet/pull/1456) Add support for `transfer_data` and `application_fee_amount` on `Charge` <!-- .hark/changes/2019-01-10_remi_add-support-transferdata.change.md -->
* [#1468](https://github.com/stripe/stripe-dotnet/pull/1468) Add support for `validate` on `Customer` update and `Card` update and creation <!-- .hark/changes/2019-01-10_remi_add-support-validate.change.md -->

## <a id="22-3-0"></a>22.3.0 - 2019-01-09
* [#1415](https://github.com/stripe/stripe-dotnet/pull/1415) Add support for the `AccountLink` resource <!-- .hark/changes/2019-01-09_remi_add-support-accountlink.change.md -->

## <a id="22-2-0"></a>22.2.0 - 2019-01-09
* [#1467](https://github.com/stripe/stripe-dotnet/pull/1467) Add support for new parameters under `invoice_items[]` for the Upcoming Invoice API <!-- .hark/changes/2019-01-09_remi_add-support-new.change.md -->

## <a id="22-1-0"></a>22.1.0 - 2019-01-08
* [#1457](https://github.com/stripe/stripe-dotnet/pull/1457) Add support for `invoice` and `pending` when listing invoice items <!-- .hark/changes/2019-01-08_remi_add-support-invoice.change.md -->
* [#1458](https://github.com/stripe/stripe-dotnet/pull/1458) Add support for `wallet_provider` on `Issuing.Authorization` <!-- .hark/changes/2019-01-08_remi_add-support-walletprovid.change.md -->

## <a id="22-0-0"></a>22.0.0 - 2019-01-07
Major version release. Refer to our [migration guide for v22](https://github.com/stripe/stripe-dotnet/wiki/Migration-guide-for-v22) for a list of backwards incompatible changes to watch out for.

Pull requests included in this release (cf. [#1416](https://github.com/stripe/stripe-dotnet/pull/1416)):

* [#1413](https://github.com/stripe/stripe-dotnet/pull/1413) Allow paging on upcoming invoice line items <!-- .hark/changes/2018-12-08_ob_allow-paging-upcoming.change.md -->
* [#1417](https://github.com/stripe/stripe-dotnet/pull/1417) Add support for verifying sources <!-- .hark/changes/2018-12-10_ob_add-support-verifying.change.md -->
* [#1396](https://github.com/stripe/stripe-dotnet/pull/1396) Fix deserialization logic for polymorphic types <!-- .hark/changes/2018-12-11_ob_fix-deserializat-logic.change.md -->
* [#1419](https://github.com/stripe/stripe-dotnet/pull/1419) Replace public fields with properties <!-- .hark/changes/2018-12-11_ob_replace-public-fields.change.md -->
* [#1418](https://github.com/stripe/stripe-dotnet/pull/1418) Replace `RecipientActiveAccount` with `BankAccount` <!-- .hark/changes/2018-12-11_ob_replace-recipientact-bankaccount.change.md -->
* [#1425](https://github.com/stripe/stripe-dotnet/pull/1425) Move `SerializerSettings` to `StripeConfiguration` <!-- .hark/changes/2018-12-12_ob_move-serializerse-stripeconfig.change.md -->
* [#1424](https://github.com/stripe/stripe-dotnet/pull/1424) Remove overlapping method overloads <!-- .hark/changes/2018-12-12_ob_remove-overlapping-method.change.md -->
* [#1422](https://github.com/stripe/stripe-dotnet/pull/1422) Specify culture for string operations <!-- .hark/changes/2018-12-12_ob_specify-culture-string.change.md -->
* [#1427](https://github.com/stripe/stripe-dotnet/pull/1427) Fix compiler warnings <!-- .hark/changes/2018-12-13_ob_fix-compiler-warnings.change.md -->
* [#1428](https://github.com/stripe/stripe-dotnet/pull/1428) Make `ObjectsToTypes` dictionary immutable <!-- .hark/changes/2018-12-13_ob_make-objectstotyp-dictionary.change.md -->
* [#1429](https://github.com/stripe/stripe-dotnet/pull/1429) Remove `StripeList.TotalCount` <!-- .hark/changes/2018-12-13_ob_remove-stripelist-totalcount.change.md -->
* [#1426](https://github.com/stripe/stripe-dotnet/pull/1426) Remove UTF-8 BOMs <!-- .hark/changes/2018-12-13_ob_remove-utf-8.change.md -->
* [#1430](https://github.com/stripe/stripe-dotnet/pull/1430) Rename some properties for consistency <!-- .hark/changes/2018-12-13_ob_rename-some-properties.change.md -->
* [#1423](https://github.com/stripe/stripe-dotnet/pull/1423) Replace constants with static read-only properties <!-- .hark/changes/2018-12-13_ob_replace-constants-static.change.md -->
* [#1435](https://github.com/stripe/stripe-dotnet/pull/1435) Enable SourceLink <!-- .hark/changes/2018-12-14_ob_enable-sourcelink.change.md -->
* [#1434](https://github.com/stripe/stripe-dotnet/pull/1434) Make `Deleted` nullable on all Stripe objects <!-- .hark/changes/2018-12-14_ob_make-deleted-nullable.change.md -->
* [#1436](https://github.com/stripe/stripe-dotnet/pull/1436) Make object instances in tests readonly <!-- .hark/changes/2018-12-14_ob_make-object-instances.change.md -->
* [#1431](https://github.com/stripe/stripe-dotnet/pull/1431) Rename `StripeDefaultCard` to `DefaultCard` on Recipient <!-- .hark/changes/2018-12-14_ob_rename-stripedefaul-defaultcard.change.md -->
* [#1437](https://github.com/stripe/stripe-dotnet/pull/1437) Use Mono for .NET Framework targets on UNIX systems <!-- .hark/changes/2018-12-16_ob_use-mono-net.change.md -->
* [#1438](https://github.com/stripe/stripe-dotnet/pull/1438) Fix license packaging <!-- .hark/changes/2018-12-17_ob_fix-license-packaging.change.md -->
* [#1439](https://github.com/stripe/stripe-dotnet/pull/1439) Fix some remaining StyleCop rules violations <!-- .hark/changes/2018-12-17_ob_fix-some-remaining.change.md -->
* [#1433](https://github.com/stripe/stripe-dotnet/pull/1433) Fix JSON serialization of Stripe objects <!-- .hark/changes/2018-12-18_ob_fix-json-serializatio.change.md -->
* [#1444](https://github.com/stripe/stripe-dotnet/pull/1444) Refactor test infrastructure <!-- .hark/changes/2018-12-21_ob_refactor-test-infrastructu.change.md -->
* [#1447](https://github.com/stripe/stripe-dotnet/pull/1447) Minor fixes <!-- .hark/changes/2018-12-22_ob_minor-fixes.change.md -->
* [#1446](https://github.com/stripe/stripe-dotnet/pull/1446) Force the use of lists over arrays <!-- .hark/changes/2018-12-23_ob_force-use-lists.change.md -->
* [#1451](https://github.com/stripe/stripe-dotnet/pull/1451) Remove `Updated` and `UpdatedBy` from `ValueList` <!-- .hark/changes/2019-01-03_ob_remove-updated-updatedby.change.md -->
* [#1414](https://github.com/stripe/stripe-dotnet/pull/1414) Add support for auto-pagination <!-- .hark/changes/2019-01-04_ob_add-support-auto.change.md -->
* [#1450](https://github.com/stripe/stripe-dotnet/pull/1450) Better handling of API version mismatch when deserializing events <!-- .hark/changes/2019-01-04_ob_better-handling-api.change.md -->
* [#1442](https://github.com/stripe/stripe-dotnet/pull/1442) Disable optimizations in `SecureCompare` <!-- .hark/changes/2019-01-07_unknown_disable-optimization-securecompar.change.md -->

## <a id="21-9-0"></a>21.9.0 - 2019-01-03
* [#1455](https://github.com/stripe/stripe-dotnet/pull/1455) Add support for deserializing `account.application.*` events <!-- .hark/changes/2019-01-03_remi_add-support-deserializin.change.md -->

## <a id="21-8-1"></a>21.8.1 - 2019-01-03
* [#1453](https://github.com/stripe/stripe-dotnet/pull/1453) Fix an issue where a `System.ArgumentNullException` exception would be thrown when deserializing some events <!-- .hark/changes/2019-01-03_ob_fix-issue-where.change.md -->

## <a id="21-8-0"></a>21.8.0 - 2018-12-27
* [#1449](https://github.com/stripe/stripe-dotnet/pull/1449) Add support for `invoice_now` and `prorate` option on Subscription cancelation <!-- .hark/changes/2018-12-27_remi_add-support-invoicenow.change.md -->

## <a id="21-7-1"></a>21.7.1 - 2018-12-21
* [#1443](https://github.com/stripe/stripe-dotnet/pull/1443) Fix properties on `AuthorizationControls` to be nullable. This should be a breaking change but since Issuing is in beta and the code does not work, we released it as a patch <!-- .hark/changes/2018-12-21_remi_fix-properties-authorizatio.change.md -->

## <a id="21-7-0"></a>21.7.0 - 2018-11-28
* [#1408](https://github.com/stripe/stripe-dotnet/pull/1408) Add missing properties to the `Refund` resource <!-- .hark/changes/2018-11-28_remi_add-missing-properties.change.md -->
* [#1407](https://github.com/stripe/stripe-dotnet/pull/1407) Add support for the `Review` APIs <!-- .hark/changes/2018-11-28_remi_add-support-review.change.md -->

## <a id="21-6-0"></a>21.6.0 - 2018-11-27
* [#1386](https://github.com/stripe/stripe-dotnet/pull/1386) Add support for `ValueList` and `ValueListItem` for Radar <!-- .hark/changes/2018-11-27_remi_add-support-valuelist.change.md -->

## <a id="21-5-0"></a>21.5.0 - 2018-11-25
* [#1405](https://github.com/stripe/stripe-dotnet/pull/1405) Add support for `issuing_card` when creating an `EphemeralKey` <!-- .hark/changes/2018-11-26_remi_add-support-issuingcard.change.md -->

## <a id="21-4-1"></a>21.4.1 - 2018-11-16
* [#1395](https://github.com/stripe/stripe-dotnet/pull/1395) Fix deserialization of objects with `DateTime` properties <!-- .hark/changes/2018-11-16_ob_fix-deserializat-objects.change.md -->

## <a id="21-4-0"></a>21.4.0 - 2018-11-14
* [#1394](https://github.com/stripe/stripe-dotnet/pull/1394) Add support for `type` when listing `Products` <!-- .hark/changes/2018-11-14_remi_add-support-type.change.md -->

## <a id="21-3-0"></a>21.3.0 - 2018-11-14
* [#1393](https://github.com/stripe/stripe-dotnet/pull/1393) Add `last_payment_error` on `PaymentIntent` <!-- .hark/changes/2018-11-14_remi_add-lastpaymente-paymentinten.change.md -->

## <a id="21-2-0"></a>21.2.0 - 2018-11-12
* [#1390](https://github.com/stripe/stripe-dotnet/pull/1390) Rename files to fix warnings <!-- .hark/changes/2018-11-12_ob_rename-files-fix.change.md -->
* [#1389](https://github.com/stripe/stripe-dotnet/pull/1389) Add support for providing `client_secret` when retrieving sources and payment intents <!-- .hark/changes/2018-11-12_remi_add-support-providing.change.md -->
* [#1388](https://github.com/stripe/stripe-dotnet/pull/1388) Add support for Terminal resources <!-- .hark/changes/2018-11-12_remi_add-support-terminal.change.md -->
* [#1387](https://github.com/stripe/stripe-dotnet/pull/1387) Add XML comments to `IBalanceTransactionSource`, `IExternalAccount` and `IPaymentSource` <!-- .hark/changes/2018-11-12_remi_add-xml-comments.change.md -->

## <a id="21-1-0"></a>21.1.0 - 2018-11-09
* [#1383](https://github.com/stripe/stripe-dotnet/pull/1383) Add `Created` and `CreatedRange` to `CouponListOptions`, `ProductListOptions` and `RefundListOptions` <!-- .hark/changes/2018-11-09_ob_add-created-createdrange.change.md -->
* [#1385](https://github.com/stripe/stripe-dotnet/pull/1385) Add `Source` to `ChargeListOptions` <!-- .hark/changes/2018-11-09_ob_add-source-chargelistop.change.md -->

## <a id="21-0-0"></a>21.0.0 - 2018-11-08
* [#1343](https://github.com/stripe/stripe-dotnet/pull/1343) Add new API endpoints for the `Invoice` resource. <!-- .hark/changes/2018-11-08_remi_add-new-api.change.md -->
* [#1373](https://github.com/stripe/stripe-dotnet/pull/1373) Add support for `flat_amount` on `Plan`. <!-- .hark/changes/2018-11-08_remi_add-support-flatamount.change.md -->
* [#1372](https://github.com/stripe/stripe-dotnet/pull/1372) Support new properties and parameters for PaymentIntent: #1372 <!-- .hark/changes/2018-11-08_remi_support-new-properties.change.md -->

## <a id="20-4-1"></a>20.4.1 - 2018-11-08
* [#1377](https://github.com/stripe/stripe-dotnet/pull/1377) Fix an issue where dictionary keys (such as `Metadata` keys) weren't URL-encoded <!-- .hark/changes/2018-11-08_ob_fix-issue-where.change.md -->

## <a id="20-4-0"></a>20.4.0 - 2018-11-05
* [#1366](https://github.com/stripe/stripe-dotnet/pull/1366) Add `TrialPeriodDays` to `PlanUpdateOptions` <!-- .hark/changes/2018-11-05_ob_add-trialperiodd-planupdateop.change.md -->

## <a id="20-3-0"></a>20.3.0 - 2018-10-31
* [#1332](https://github.com/stripe/stripe-dotnet/pull/1332) Add support for the `Person` resource <!-- .hark/changes/2018-10-31_remi_add-support-person.change.md -->
* [#1364](https://github.com/stripe/stripe-dotnet/pull/1364) Add support for `unit_label` on Product creation and `active` on Plan creation <!-- .hark/changes/2018-10-31_remi_add-support-unitlabel.change.md -->
* [#1342](https://github.com/stripe/stripe-dotnet/pull/1342) Add support for the `WebhookEndpoint` resource <!-- .hark/changes/2018-10-31_remi_add-support-webhookendpo.change.md -->

## <a id="20-2-0"></a>20.2.0 - 2018-10-25
* [#1356](https://github.com/stripe/stripe-dotnet/pull/1356) Add `AuthorizationControls` to `Issuing.CardCreateOptions` and `Issuing.CardUpdateOptions` <!-- .hark/changes/2018-10-25_ob_add-authorizatio-issuing.change.md -->
* [#1353](https://github.com/stripe/stripe-dotnet/pull/1353) Fix encoder to handle null values in dictionaries <!-- .hark/changes/2018-10-25_ob_fix-encoder-handle.change.md -->
* [#1355](https://github.com/stripe/stripe-dotnet/pull/1355) Fix handling of `Expand*` properties in list requests <!-- .hark/changes/2018-10-25_ob_fix-handling-expand.change.md -->
* [#1358](https://github.com/stripe/stripe-dotnet/pull/1358) Ignore culture when encoding parameters <!-- .hark/changes/2018-10-25_ob_ignore-culture-encoding.change.md -->

## <a id="20-1-0"></a>20.1.0 - 2018-10-23
* [#1348](https://github.com/stripe/stripe-dotnet/pull/1348) Add `CardId` and `BankAccountId` to `TokenCreateOptions` <!-- .hark/changes/2018-10-23_ob_add-cardid-bankaccounti.change.md -->
* [#1347](https://github.com/stripe/stripe-dotnet/pull/1347) Add `IHasMetadata` interface to all resource classes that support metadata <!-- .hark/changes/2018-10-23_ob_add-ihasmetadata-interface.change.md -->

## <a id="20-0-0"></a>20.0.0 - 2018-10-22
Major version release. Refer to our [migration guide for v20](https://github.com/stripe/stripe-dotnet/wiki/Migration-guide-for-v20) for a list of backwards incompatible changes to watch out for.

Pull requests included in this release (cf. [#1293](https://github.com/stripe/stripe-dotnet/pull/1293)):

* [#1275](https://github.com/stripe/stripe-dotnet/pull/1275) Properly re-architecture the library to handle various source abstractions <!-- .hark/changes/2018-09-10_remi_properly-re-architecture.change.md -->
* [#1282](https://github.com/stripe/stripe-dotnet/pull/1282) Rename `SourceTransactionCanceled` constant to `SourceTransactionCreated`, add `SourceTransactionUpdated` constant <!-- .hark/changes/2018-09-12_remi_rename-sourcetransa-constant.change.md -->
* [#1283](https://github.com/stripe/stripe-dotnet/pull/1283) Handle `DateTime`s directly in the encoder <!-- .hark/changes/2018-09-13_ob_handle-datetimes-directly.change.md -->
* [#1276](https://github.com/stripe/stripe-dotnet/pull/1276) Rewrite parameter encoding logic <!-- .hark/changes/2018-09-13_ob_rewrite-parameter-encoding.change.md -->
* [#1284](https://github.com/stripe/stripe-dotnet/pull/1284) Remove `StripeDeleted` class, add `Deleted` property to deletable resource classes <!-- .hark/changes/2018-09-13_remi_remove-stripedelete-class.change.md -->
* [#1285](https://github.com/stripe/stripe-dotnet/pull/1285) Rename `image` property to `Image` in `StripeSku` and `StripeSkuSharedOptions` classes <!-- .hark/changes/2018-09-13_remi_rename-image-property.change.md -->
* [#1252](https://github.com/stripe/stripe-dotnet/pull/1252) Remove the `Stripe` prefix from all classes <!-- .hark/changes/2018-09-14_remi_remove-stripe-prefix.change.md -->
* [#1286](https://github.com/stripe/stripe-dotnet/pull/1286) Rename `ScheduledQuery*` to `ScheduledQueryRun*`, move `ScheduledQueryRun` classes in `Stripe.Sigma` namespace <!-- .hark/changes/2018-09-19_ob_rename-scheduledque-scheduledque.change.md -->
* [#1287](https://github.com/stripe/stripe-dotnet/pull/1287) Standardize method signatures in `InvoiceService` and `RefundService` <!-- .hark/changes/2018-09-19_ob_standardize-method-signatures.change.md -->
* [#1288](https://github.com/stripe/stripe-dotnet/pull/1288) Standardize method signatures in `FileUploadService` <!-- .hark/changes/2018-09-19_ob_standardize-method-signatures2.change.md -->
* [#1291](https://github.com/stripe/stripe-dotnet/pull/1291) Move balance transaction methods out of `BalanceService` and into new `BalanceTransactionService` class <!-- .hark/changes/2018-09-21_ob_move-balance-transaction.change.md -->
* [#1269](https://github.com/stripe/stripe-dotnet/pull/1269) Add interfaces to all services for standard CRUD methods <!-- .hark/changes/2018-09-24_ob_add-interfaces-all.change.md -->
* [#1298](https://github.com/stripe/stripe-dotnet/pull/1298) Make all value types in options classes nullable <!-- .hark/changes/2018-09-26_ob_make-all-value.change.md -->
* [#1302](https://github.com/stripe/stripe-dotnet/pull/1302) Upgrade to API version 2018-09-24 <!-- .hark/changes/2018-09-27_ob_upgrade-api-version.change.md -->
* [#1304](https://github.com/stripe/stripe-dotnet/pull/1304) Sanitize source files <!-- .hark/changes/2018-09-28_ob_sanitize-source-files.change.md -->
* [#1303](https://github.com/stripe/stripe-dotnet/pull/1303) Rename `LiveMode` property to `Livemode` everywhere <!-- .hark/changes/2018-09-28_remi_rename-livemode-property.change.md -->
* [#1301](https://github.com/stripe/stripe-dotnet/pull/1301) Update all options classes to match the API's nesting structure <!-- .hark/changes/2018-09-28_remi_update-all-options.change.md -->
* [#1306](https://github.com/stripe/stripe-dotnet/pull/1306) Remove +x flag from source files <!-- .hark/changes/2018-09-29_ob_remove-x-flag.change.md -->
* [#1307](https://github.com/stripe/stripe-dotnet/pull/1307) Sort service methods alphabetically <!-- .hark/changes/2018-09-29_ob_sort-service-methods.change.md -->
* [#1305](https://github.com/stripe/stripe-dotnet/pull/1305) Use `BasicService` as the parent class for all services <!-- .hark/changes/2018-09-29_ob_use-basicservice-parent.change.md -->
* [#1312](https://github.com/stripe/stripe-dotnet/pull/1312) Group test files in folders to match main project's structure <!-- .hark/changes/2018-10-01_ob_group-test-files.change.md -->
* [#1308](https://github.com/stripe/stripe-dotnet/pull/1308) Standardize request method implementations in services <!-- .hark/changes/2018-10-01_ob_standardize-request-method.change.md -->
* [#1310](https://github.com/stripe/stripe-dotnet/pull/1310) Verify requests in tests <!-- .hark/changes/2018-10-01_ob_verify-requests-tests.change.md -->
* [#1311](https://github.com/stripe/stripe-dotnet/pull/1311) Add missing properties on resource and options class, rename a few properties <!-- .hark/changes/2018-10-01_remi_add-missing-properties.change.md -->
* [#1309](https://github.com/stripe/stripe-dotnet/pull/1309) Group resource class files in folders <!-- .hark/changes/2018-10-01_remi_group-resource-class.change.md -->
* [#1316](https://github.com/stripe/stripe-dotnet/pull/1316) Automatically convert Unix timestamps to `DateTime`s <!-- .hark/changes/2018-10-02_ob_automaticall-convert-unix.change.md -->
* [#1315](https://github.com/stripe/stripe-dotnet/pull/1315) Add `InvoiceItem` class, distinct from `InvoiceLineItem` <!-- .hark/changes/2018-10-02_remi_add-invoiceitem-class.change.md -->
* [#1318](https://github.com/stripe/stripe-dotnet/pull/1318) Create coverage report and upload to coveralls.io <!-- .hark/changes/2018-10-04_ob_create-coverage-report.change.md -->
* [#1319](https://github.com/stripe/stripe-dotnet/pull/1319) Fix artifacts path in `appveyor.yml` <!-- .hark/changes/2018-10-04_ob_fix-artifacts-path.change.md -->
* [#1320](https://github.com/stripe/stripe-dotnet/pull/1320) Replace `ExternalAccount` and `PaymentSource` classes by `IExternalAccount`  and `IPaymentSource` interfaces <!-- .hark/changes/2018-10-04_ob_replace-externalacco-paymentsourc.change.md -->
* [#1317](https://github.com/stripe/stripe-dotnet/pull/1317) Revamp interfaces on Stripe resource classes <!-- .hark/changes/2018-10-04_ob_revamp-interfaces-stripe.change.md -->
* [#1323](https://github.com/stripe/stripe-dotnet/pull/1323) Fix remaining warnings in .NET Framework specific code <!-- .hark/changes/2018-10-05_ob_fix-remaining-warnings.change.md -->
* [#1321](https://github.com/stripe/stripe-dotnet/pull/1321) Replace `BalanceTransactionSource` class by `IBalanceTransactionSource` interface <!-- .hark/changes/2018-10-05_ob_replace-balancetrans-class.change.md -->
* [#1322](https://github.com/stripe/stripe-dotnet/pull/1322) Use `IHasObject` interface instead of `dynamic` for `data.object` attribute of event objects <!-- .hark/changes/2018-10-05_ob_use-ihasobject-interface.change.md -->
* [#1328](https://github.com/stripe/stripe-dotnet/pull/1328) Add some missing tests <!-- .hark/changes/2018-10-09_ob_add-some-missing.change.md -->
* [#1329](https://github.com/stripe/stripe-dotnet/pull/1329) Use an interface for `PaymentIntentSourceAction` <!-- .hark/changes/2018-10-10_ob_use-interface-paymentinten.change.md -->
* [#1331](https://github.com/stripe/stripe-dotnet/pull/1331) Use `long` instead of `int` for all integer numeric types <!-- .hark/changes/2018-10-11_ob_use-long-instead.change.md -->
* [#1340](https://github.com/stripe/stripe-dotnet/pull/1340) Change the signature of request methods on `UsageRecordService` to accept a subscription item ID <!-- .hark/changes/2018-10-18_remi_change-signature-request.change.md -->
* [#1337](https://github.com/stripe/stripe-dotnet/pull/1337) Rename `SourceTokenOrExistingSourceId` to `SourceId` in `ChargeCreationOptions` class <!-- .hark/changes/2018-10-18_remi_rename-sourcetokeno-sourceid.change.md -->
* [#1345](https://github.com/stripe/stripe-dotnet/pull/1345) Add `ChargeExpired` constant <!-- .hark/changes/2018-10-20_ob_add-chargeexpire-constant.change.md -->

## <a id="19-10-0"></a>19.10.0 - 2018-10-09
* [#1327](https://github.com/stripe/stripe-dotnet/pull/1327) Add `TransferGroup` to `StripeChargeUpdateOptions` <!-- .hark/changes/2018-10-09_ob_add-transfergrou-stripecharge.change.md -->

## <a id="19-9-2"></a>19.9.2 - 2018-09-28
* [#1297](https://github.com/stripe/stripe-dotnet/pull/1297) Add .NET Standard 2.0 target <!-- .hark/changes/2018-09-28_ob_add-net-standard.change.md -->

## <a id="19-9-1"></a>19.9.1 - 2018-09-27
* [#1300](https://github.com/stripe/stripe-dotnet/pull/1300) Make internals visible to Newtonsoft.Json <!-- .hark/changes/2018-09-27_ob_make-internals-visible.change.md -->

## <a id="19-9-0"></a>19.9.0 - 2018-09-26
* [#1296](https://github.com/stripe/stripe-dotnet/pull/1296) Add `Description` on `StripeTransfer`, `StripeTransferCreateOptions` and `StripeTransferUpdateOptions` <!-- .hark/changes/2018-09-26_ob_add-description-stripetransf.change.md -->

## <a id="19-8-0"></a>19.8.0 - 2018-09-24
* [#1222](https://github.com/stripe/stripe-dotnet/pull/1222) Add support for Payment Intent resource. <!-- .hark/changes/2018-09-24_remi_add-support-payment.change.md -->

## <a id="19-7-0"></a>19.7.0 - 2018-09-20
* [#1290](https://github.com/stripe/stripe-dotnet/pull/1290) Add `AccountToken` to `StripeAccountCreateOptions` and `StripeAccountUpdateOptions` <!-- .hark/changes/2018-09-20_ob_add-accounttoken-stripeaccoun.change.md -->

## <a id="19-6-0"></a>19.6.0 - 2018-09-11
* [#1279](https://github.com/stripe/stripe-dotnet/pull/1279) Add missing attributes to `StripeThreeDSecure` <!-- .hark/changes/2018-09-11_ob_add-missing-attributes.change.md -->
* [#1280](https://github.com/stripe/stripe-dotnet/pull/1280) Enable XML documentation <!-- .hark/changes/2018-09-11_ob_enable-xml-documentatio.change.md -->

## <a id="19-5-0"></a>19.5.0 - 2018-09-06
* [#1273](https://github.com/stripe/stripe-dotnet/pull/1273) Add `ExchangeRate` to `StripeBalanceTransaction` <!-- .hark/changes/2018-09-06_ob_add-exchangerate-stripebalanc.change.md -->
* [#1270](https://github.com/stripe/stripe-dotnet/pull/1270) Add `StatusTransitions` to `StripeOrderListOptions` <!-- .hark/changes/2018-09-06_ob_add-statustransi-stripeorderl.change.md -->

## <a id="19-4-0"></a>19.4.0 - 2018-09-05
* [#1272](https://github.com/stripe/stripe-dotnet/pull/1272) Add support for reporting resources <!-- .hark/changes/2018-09-06_ob_add-support-reporting.change.md -->

## <a id="19-3-0"></a>19.3.0 - 2018-09-04
* [#1268](https://github.com/stripe/stripe-dotnet/pull/1268) Add `Mandate` and `Receiver` to `StripeSourceCreateOptions` <!-- .hark/changes/2018-09-04_ob_add-mandate-receiver.change.md -->

## <a id="19-2-0"></a>19.2.0 - 2018-08-29
* [#1266](https://github.com/stripe/stripe-dotnet/pull/1266) Fix type of `PercentOff` on `StripeCoupon` (this is technically breaking, but the previous implementation didn't work, so we're releasing as a minor) <!-- .hark/changes/2018-08-29_brandur_fix-type-percentoff.change.md -->

## <a id="19-1-0"></a>19.1.0 - 2018-08-28
* [#1262](https://github.com/stripe/stripe-dotnet/pull/1262) Add `AuthorizationCode` to `StripeCharge` <!-- .hark/changes/2018-08-28_ob_add-authorizatio-stripecharge.change.md -->

## <a id="19-0-1"></a>19.0.1 - 2018-08-27
* Fix 19.0.0 release. The version that was pushed to NuGet did not include the changes from 19.0.0. <!-- .hark/changes/2018-08-27_unknown_fix-19-0.change.md -->

## <a id="19-0-0"></a>19.0.0 - 2018-08-27
List of backwards incompatible changes:

* [#1259](https://github.com/stripe/stripe-dotnet/pull/1259) Upgrade to API version [2018-08-23](https://docs.stripe.com/changelog/2018-08-23) <!-- .hark/changes/2018-08-27_ob_upgrade-api-version.change.md -->
* `Amount` on `StripePlanTier` / `StripePlanTierOptions` is replaced with `UnitAmount` <!-- .hark/changes/2018-08-27_unknown_amount-stripeplanti-stripeplanti.change.md -->
* `BusinessVatId` on `StripeCustomer` / `StripeCustomerCreateOptions` / `StripeCustomerUpdateOptions` is replaced with `TaxInfo` <!-- .hark/changes/2018-08-27_unknown_businessvati-stripecustom-stripecustom.change.md -->
* `PercentOff` on `StripeCouponCreateOptions` is now a `decimal` (used to be an `int`) <!-- .hark/changes/2018-08-27_unknown_percentoff-stripecoupon-now.change.md -->
* Request methods on `StripeSubscriptionService` no longer accept a `string customerId` argument. Instead, the customer ID should be provided in the appropriate options class (`StripeSubscriptionCreateOptions`, etc.) <!-- .hark/changes/2018-08-27_unknown_request-methods-stripesubscr.change.md -->
* `StripeProduct` no longer has a `Skus` property <!-- .hark/changes/2018-08-27_unknown_stripeproduc-longer-skus.change.md -->
* `StripeSubscriptionService.Cancel` & `CancelAsync` no longer accept a `bool cancelAtPeriodEnd` argument. If you want to delete a subscription at the end of the period, you can _update_ the subscription with `CancelAtPeriodEnd` <!-- .hark/changes/2018-08-27_unknown_stripesubscr-cancel-cancelasync.change.md -->

## <a id="18-0-0"></a>18.0.0 - 2018-08-23
* [#1257](https://github.com/stripe/stripe-dotnet/pull/1257) Add support for passing options to `StripeInvoiceService.Pay` / `PayAsync` <!-- .hark/changes/2018-08-23_ob_add-support-passing.change.md -->

## <a id="17-11-0"></a>17.11.0 - 2018-08-23
* [#1255](https://github.com/stripe/stripe-dotnet/pull/1255) Make `StripeInvoiceItemCreateOptions.Amount` optional <!-- .hark/changes/2018-08-23_ob_make-stripeinvoic-amount.change.md -->

## <a id="17-10-0"></a>17.10.0 - 2018-08-21
* [#1251](https://github.com/stripe/stripe-dotnet/pull/1251) Add support for usage record summaries <!-- .hark/changes/2018-08-21_ob_add-support-usage.change.md -->

## <a id="17-9-0"></a>17.9.0 - 2018-08-16
* [#1250](https://github.com/stripe/stripe-dotnet/pull/1250) Add `UnitLabel` to `StripeProduct` and fix deserialization of `BillingReason` on `StripeInvoice` <!-- .hark/changes/2018-08-16_brandur_add-unitlabel-stripeproduc.change.md -->

## <a id="17-8-0"></a>17.8.0 - 2018-08-03
* [#1245](https://github.com/stripe/stripe-dotnet/pull/1245) Add cancel support for topups <!-- .hark/changes/2018-08-03_ob_add-cancel-support.change.md -->
* [#1244](https://github.com/stripe/stripe-dotnet/pull/1244) Add support for file links <!-- .hark/changes/2018-08-03_ob_add-support-file.change.md -->

## <a id="17-7-0"></a>17.7.0 - 2018-07-31
* [#1242](https://github.com/stripe/stripe-dotnet/pull/1242) Add `Created` to `StripeAccount` <!-- .hark/changes/2018-07-31_ob_add-created-stripeaccoun.change.md -->

## <a id="17-6-0"></a>17.6.0 - 2018-07-27
* [#1239](https://github.com/stripe/stripe-dotnet/pull/1239) Add `RiskScore` to `StripeOutcome` <!-- .hark/changes/2018-07-27_ob_add-riskscore-stripeoutcom.change.md -->

## <a id="17-5-0"></a>17.5.0 - 2018-07-26
* [#1237](https://github.com/stripe/stripe-dotnet/pull/1237) Add support for Stripe Issuing <!-- .hark/changes/2018-07-26_ob_add-support-stripe.change.md -->

## <a id="17-4-0"></a>17.4.0 - 2018-07-23
* [#1165](https://github.com/stripe/stripe-dotnet/pull/1165) Add support for expanding `Source` on `StripeBalanceTransaction` <!-- .hark/changes/2018-07-23_ob_add-support-expanding.change.md -->

## <a id="17-3-1"></a>17.3.1 - 2018-07-16
* [#1232](https://github.com/stripe/stripe-dotnet/pull/1232) Fix some code style issues reported by [StyleCop.Analyzers](https://github.com/DotNetAnalyzers/StyleCopAnalyzers). This should have no functional impact on the library. <!-- .hark/changes/2018-07-16_ob_fix-some-code.change.md -->

## <a id="17-3-0"></a>17.3.0 - 2018-07-13
* [#1234](https://github.com/stripe/stripe-dotnet/pull/1234) Add `Customer` to `StripeSourceCreateOptions` <!-- .hark/changes/2018-07-13_ob_add-customer-stripesource.change.md -->

## <a id="17-2-0"></a>17.2.0 - 2018-07-13
* [#1233](https://github.com/stripe/stripe-dotnet/pull/1233) Add `OriginalSource` to `StripeSourceCreateOptions` <!-- .hark/changes/2018-07-13_ob_add-originalsour-stripesource.change.md -->

## <a id="17-1-0"></a>17.1.0 - 2018-07-12
* [#1228](https://github.com/stripe/stripe-dotnet/pull/1228) Add `AutoAdvance` to `StripeInvoice` <!-- .hark/changes/2018-07-12_ob_add-autoadvance-stripeinvoic.change.md -->

## <a id="17-0-0"></a>17.0.0 - 2018-07-11
* [#1214](https://github.com/stripe/stripe-dotnet/pull/1214) Add `InvoiceItems` and `SubscriptionBillingCycleAnchor` to `StripeUpcomingInvoiceOptions` <!-- .hark/changes/2018-07-11_ob_add-invoiceitems-subscription.change.md -->
* [#1224](https://github.com/stripe/stripe-dotnet/pull/1224) Change webhook signature verification to allow for future timestamps (within the tolerance) <!-- .hark/changes/2018-07-11_ob_change-webhook-signature.change.md -->
* [#1210](https://github.com/stripe/stripe-dotnet/pull/1210) Fix `CustomerSourcedDeleted` typo to `CustomerSourceDeleted`, add `CustomerSourceExpiring` <!-- .hark/changes/2018-07-11_ob_fix-customersour-typo.change.md -->

## <a id="16-16-1"></a>16.16.1 - 2018-07-11
* [#1218](https://github.com/stripe/stripe-dotnet/pull/1218) Generic plugin for encoding lists <!-- .hark/changes/2018-07-11_ob_generic-plugin-encoding.change.md -->

## <a id="16-16-0"></a>16.16.0 - 2018-07-06
* [#1223](https://github.com/stripe/stripe-dotnet/pull/1223) Add missing properties to invoice item objects and creation/update requests <!-- .hark/changes/2018-07-06_ob_add-missing-properties.change.md -->

## <a id="16-15-0"></a>16.15.0 - 2018-07-03
* [#1221](https://github.com/stripe/stripe-dotnet/pull/1221) Add support for expanding `Outcome.Rule` on `StripeCharge` <!-- .hark/changes/2018-07-03_ob_add-support-expanding.change.md -->

## <a id="16-14-0"></a>16.14.0 - 2018-06-29
* [#1216](https://github.com/stripe/stripe-dotnet/pull/1216) Add support for Level 3 Data on charge creation <!-- .hark/changes/2018-06-29_ob_add-support-level.change.md -->

## <a id="16-13-0"></a>16.13.0 - 2018-06-28
* [#1219](https://github.com/stripe/stripe-dotnet/pull/1219) Add `Name` to `StripeCouponUpdateOptions` <!-- .hark/changes/2018-06-28_ob_add-name-stripecoupon.change.md -->

## <a id="16-12-0"></a>16.12.0 - 2018-06-20
* [#1213](https://github.com/stripe/stripe-dotnet/pull/1213) Add `AggregateUsage` to `StripePlanCreateOptions` <!-- .hark/changes/2018-06-20_ob_add-aggregateusa-stripeplancr.change.md -->

## <a id="16-11-0"></a>16.11.0 - 2018-06-20
* [#1207](https://github.com/stripe/stripe-dotnet/pull/1207) Add `AmountRemaining` and `BillingReason` to `StripeInvoice` <!-- .hark/changes/2018-06-20_ob_add-amountremain-billingreaso.change.md -->
* [#1211](https://github.com/stripe/stripe-dotnet/pull/1211) Add `Name` to `StripeCoupon` and `StripeCouponCreateOptions` <!-- .hark/changes/2018-06-20_ob_add-name-stripecoupon.change.md -->
* [#1208](https://github.com/stripe/stripe-dotnet/pull/1208) Fix namespace of `StripeListOptionsWithCreated` <!-- .hark/changes/2018-06-20_ob_fix-namespace-stripelistop.change.md -->

## <a id="16-10-0"></a>16.10.0 - 2018-06-13
* [#1205](https://github.com/stripe/stripe-dotnet/pull/1205) Add `Action` to `StripeUsageRecordCreateOptions` <!-- .hark/changes/2018-06-13_ob_add-action-stripeusager.change.md -->

## <a id="16-9-0"></a>16.9.0 - 2018-06-12
* [#1201](https://github.com/stripe/stripe-dotnet/pull/1201) Add support for `document_back` on account objects and creation/update requests <!-- .hark/changes/2018-06-12_ob_add-support-documentback.change.md -->

## <a id="16-8-0"></a>16.8.0 - 2018-06-12
* [#1203](https://github.com/stripe/stripe-dotnet/pull/1203) Add `ProductId` to `StripePlanUpdateOptions` <!-- .hark/changes/2018-06-12_ob_add-productid-stripeplanup.change.md -->

## <a id="16-7-0"></a>16.7.0 - 2018-06-06
* [#1200](https://github.com/stripe/stripe-dotnet/pull/1200) Add `Active` to plan parameter and response classes <!-- .hark/changes/2018-06-06_brandur_add-active-plan.change.md -->

## <a id="16-6-0"></a>16.6.0 - 2018-06-06
* [#1199](https://github.com/stripe/stripe-dotnet/pull/1199) Add `HostedInvoiceUrl` and `InvoicePdf` to invoices <!-- .hark/changes/2018-06-06_brandur_add-hostedinvoic-invoicepdf.change.md -->

## <a id="16-5-0"></a>16.5.0 - 2018-06-06
* [#1198](https://github.com/stripe/stripe-dotnet/pull/1198) Add `Subscription` to `StripeSubscriptionItem` <!-- .hark/changes/2018-06-06_ob_add-subscription-stripesubscr.change.md -->

## <a id="16-4-0"></a>16.4.0 - 2018-06-01
* [#1195](https://github.com/stripe/stripe-dotnet/pull/1195) Add `Email` to `StripeCustomerListOptions` (for real this time) <!-- .hark/changes/2018-06-01_ob_add-email-stripecustom.change.md -->

## <a id="16-3-0"></a>16.3.0 - 2018-05-23
* [#1191](https://github.com/stripe/stripe-dotnet/pull/1191) Move `BankAccountOptions` to the `Stripe` namespace <!-- .hark/changes/2018-05-23_brandur_move-bankaccounto-stripe.change.md -->
  * This change is technically breaking, but it won't break most code because it's like to already have a `using Stripe` in the same file, so we've released it as a minor release

## <a id="16-2-0"></a>16.2.0 - 2018-05-21
* [#1189](https://github.com/stripe/stripe-dotnet/pull/1189) Add support for SEPA credit transfer sources <!-- .hark/changes/2018-05-21_brandur_add-support-sepa.change.md -->
* [#1110](https://github.com/stripe/stripe-dotnet/pull/1110) Add support for topups <!-- .hark/changes/2018-05-21_brandur_add-support-topups.change.md -->

## <a id="16-1-0"></a>16.1.0 - 2018-05-10
* [#1182](https://github.com/stripe/stripe-dotnet/pull/1182) Add support `SubscriptionTaxPercent` and `SubscriptionTrialFromPlan` parameters for fetching upcoming invoices <!-- .hark/changes/2018-05-10_brandur_add-support-subscription.change.md -->

## <a id="16-0-0"></a>16.0.0 - 2018-05-09
* [#1176](https://github.com/stripe/stripe-dotnet/pull/1176) Properly handle bank account token deserialization <!-- .hark/changes/2018-05-10_brandur_properly-handle-bank.change.md -->

## <a id="15-8-0"></a>15.8.0 - 2018-05-07
* [#1174](https://github.com/stripe/stripe-dotnet/pull/1174) Add support for Sigma scheduled queries <!-- .hark/changes/2018-05-07_brandur_add-support-sigma.change.md -->

## <a id="15-7-0"></a>15.7.0 - 2018-05-03
* [#1172](https://github.com/stripe/stripe-dotnet/pull/1172) Add support for `invoice_prefix` attribute on customer objects and creation/update requests <!-- .hark/changes/2018-05-03_ob_add-support-invoiceprefi.change.md -->

## <a id="15-6-2"></a>15.6.2 - 2018-04-24
* [#1163](https://github.com/stripe/stripe-dotnet/pull/1163) Fix encoding of `BillingCycleAnchor` property in `StripeSubscriptionCreateOptions` <!-- .hark/changes/2018-04-24_ob_fix-encoding-billingcycle.change.md -->

## <a id="15-6-1"></a>15.6.1 - 2018-04-19
* [#1160](https://github.com/stripe/stripe-dotnet/pull/1160) Add internal properties to `StripeCard` <!-- .hark/changes/2018-04-19_ob_add-internal-properties.change.md -->

## <a id="15-6-0"></a>15.6.0 - 2018-04-18
* [#1159](https://github.com/stripe/stripe-dotnet/pull/1159) Add `AmountPaid` property to `StripeInvoice` and `TrialFromPlan` property to `SubscriptionSharedOptions` <!-- .hark/changes/2018-04-18_ob_add-amountpaid-property.change.md -->

## <a id="15-5-0"></a>15.5.0 - 2018-04-16
* [#1157](https://github.com/stripe/stripe-dotnet/pull/1157) Add `Email` to `StripeCustomerListOptions` <!-- .hark/changes/2018-04-16_ob_add-email-stripecustom.change.md -->
* [#1146](https://github.com/stripe/stripe-dotnet/pull/1146) Fix `BillingCycleAnchor` in `StripeSubscriptionCreateOptions` to only accept timestamps <!-- .hark/changes/2018-04-16_ob_fix-billingcycle-stripesubscr.change.md -->

## <a id="15-4-0"></a>15.4.0 - 2018-04-16
* [#1154](https://github.com/stripe/stripe-dotnet/pull/1154) Add `SepaDebitIdealSourceId` property to `StripeSourceCreateOptions` (for creating SEPA Direct Debit sources from iDEAL sources) <!-- .hark/changes/2018-04-16_ob_add-sepadebitide-property.change.md -->

## <a id="15-3-2"></a>15.3.2 - 2018-04-09
* [#1152](https://github.com/stripe/stripe-dotnet/pull/1152) Fix an issue where user-settable IDs would not be URL-encoded <!-- .hark/changes/2018-04-09_ob_fix-issue-where.change.md -->

## <a id="15-3-1"></a>15.3.1 - 2018-04-06
* [#1151](https://github.com/stripe/stripe-dotnet/pull/1151) Fix an issue when running the library with .NET Framework 4.5+ in non-Windows environments <!-- .hark/changes/2018-04-06_ob_fix-issue-running.change.md -->

## <a id="15-3-0"></a>15.3.0 - 2018-04-04
* [#1150](https://github.com/stripe/stripe-dotnet/pull/1150) Flexible/Metered Billing API support <!-- .hark/changes/2018-04-04_alexander_flexible-metered-billing.change.md -->

## <a id="15-2-1"></a>15.2.1 - 2018-03-27
* [#1147](https://github.com/stripe/stripe-dotnet/pull/1147) Fix `CancelAtPeriodEnd` parameter in `StripeSubscriptionUpdateOptions` <!-- .hark/changes/2018-03-27_ob_fix-cancelatperi-parameter.change.md -->

## <a id="15-2-0"></a>15.2.0 - 2018-03-26
* [#999](https://github.com/stripe/stripe-dotnet/pull/999) Use `ConfigureAwait(false)` for all async invocations <!-- .hark/changes/2018-03-26_unknown_use-configureawa-false.change.md -->

## <a id="15-1-0"></a>15.1.0 - 2018-03-23
* [#1144](https://github.com/stripe/stripe-dotnet/pull/1144) Modify `StripeDateTimeConverter` so that it writes timestamps as standard epochs instead of in Microsoft's custom `Date` format <!-- .hark/changes/2018-03-23_brandur_modify-stripedateti-writes.change.md -->

## <a id="15-0-0"></a>15.0.0 - 2018-03-21
* [#1140](https://github.com/stripe/stripe-dotnet/pull/1140) Add support for arbitrary attribute expansion <!-- .hark/changes/2018-03-21_ob_add-support-arbitrary.change.md -->
* [#1139](https://github.com/stripe/stripe-dotnet/pull/1139) Add support for expanding more attributes and change `Charge.Outcome` to be auto-expanded <!-- .hark/changes/2018-03-21_ob_add-support-expanding.change.md -->
* [#1143](https://github.com/stripe/stripe-dotnet/pull/1143) Fix `Metadata` encoding on `StripeSubscriptionItem` <!-- .hark/changes/2018-03-21_ob_fix-metadata-encoding.change.md -->

## <a id="14-0-0"></a>14.0.0 - 2018-03-16
* [#1138](https://github.com/stripe/stripe-dotnet/pull/1138) Add support for `redirect_url` in login link creation requests <!-- .hark/changes/2018-03-16_ob_add-support-redirecturl.change.md -->

## <a id="13-5-0"></a>13.5.0 - 2018-03-15
* [#1135](https://github.com/stripe/stripe-dotnet/pull/1135) Add support for `Created` and `ProductId` parameters in plan listing requests <!-- .hark/changes/2018-03-15_ob_add-support-created.change.md -->

## <a id="13-4-0"></a>13.4.0 - 2018-03-13
* [#1128](https://github.com/stripe/stripe-dotnet/pull/1128) Add support for custom URL bases <!-- .hark/changes/2018-03-13_ob_add-support-custom.change.md -->

## <a id="13-3-1"></a>13.3.1 - 2018-03-05
* [#1126](https://github.com/stripe/stripe-dotnet/pull/1126) Revert Newtonsoft.Json dependency back to 9.0.1 <!-- .hark/changes/2018-03-05_ob_revert-newtonsoft-json.change.md -->

## <a id="13-3-0"></a>13.3.0 - 2018-03-01
* [#1119](https://github.com/stripe/stripe-dotnet/pull/1119) Add `FailureReason` property to `StripeRedirect` <!-- .hark/changes/2018-03-01_ob_add-failurereaso-property.change.md -->
* [#1117](https://github.com/stripe/stripe-dotnet/pull/1117) Add `ISupportMetadata` interface to all Stripe entities that support metadata <!-- .hark/changes/2018-03-01_ob_add-isupportmeta-interface.change.md -->
* [#1123](https://github.com/stripe/stripe-dotnet/pull/1123) Upgrade Newtonsoft.Json dependency to 11.0.1 <!-- .hark/changes/2018-03-01_ob_upgrade-newtonsoft-json.change.md -->

## <a id="13-2-0"></a>13.2.0 - 2018-02-27
* [#1115](https://github.com/stripe/stripe-dotnet/pull/1115) Remove unneeded parameters in `SourceCard` <!-- .hark/changes/2018-02-27_ob_remove-unneeded-parameters.change.md -->
* [#1114](https://github.com/stripe/stripe-dotnet/pull/1114) Update subscription request parameters <!-- .hark/changes/2018-02-27_ob_update-subscription-request.change.md -->

## <a id="13-1-0"></a>13.1.0 - 2018-02-22
* [#1105](https://github.com/stripe/stripe-dotnet/pull/1105) Add parameterless constructors to all services <!-- .hark/changes/2018-02-22_ob_add-parameterles-constructors.change.md -->

## <a id="13-0-2"></a>13.0.2 - 2018-02-22
* [#1107](https://github.com/stripe/stripe-dotnet/pull/1107) Minor webhook signing improvements <!-- .hark/changes/2018-02-21_fred_minor-webhook-signing.change.md -->

## <a id="13-0-1"></a>13.0.1 - 2018-02-19
* [#1103](https://github.com/stripe/stripe-dotnet/pull/1103) Add support for expanding `product` on plan objects <!-- .hark/changes/2018-02-19_ob_add-support-expanding.change.md -->

## <a id="13-0-0"></a>13.0.0 - 2018-02-13
* [#1097](https://github.com/stripe/stripe-dotnet/pull/1097) Add support for deserializing `source_mandate_notification` objects <!-- .hark/changes/2018-02-13_ob_add-support-deserializin.change.md -->
* [#1099](https://github.com/stripe/stripe-dotnet/pull/1099) Upgrade API version to 2018-02-06 and add support for Product & Plan API <!-- .hark/changes/2018-02-13_ob_upgrade-api-version.change.md -->

## <a id="12-1-0"></a>12.1.0 - 2018-01-19
* [#1096](https://github.com/stripe/stripe-dotnet/pull/1096) Add support for `StripeSource` class in `Source` wrapper <!-- .hark/changes/2018-01-19_ob_add-support-stripesource.change.md -->

## <a id="12-0-0"></a>12.0.0 - 2018-01-16
* [#1083](https://github.com/stripe/stripe-dotnet/pull/1083) Add specialized `ListOptions` classes for all API resources <!-- .hark/changes/2018-01-16_ob_add-specialized-listoptions.change.md -->
* [#1072](https://github.com/stripe/stripe-dotnet/pull/1072) Add support for managing external accounts <!-- .hark/changes/2018-01-16_ob_add-support-managing.change.md -->
* [#1080](https://github.com/stripe/stripe-dotnet/pull/1080) Fix card listing <!-- .hark/changes/2018-01-16_ob_fix-card-listing.change.md -->
* [#1086](https://github.com/stripe/stripe-dotnet/pull/1086) Fix `fulfiled` attribute <!-- .hark/changes/2018-01-16_ob_fix-fulfiled-attribute.change.md -->
* [#1084](https://github.com/stripe/stripe-dotnet/pull/1084) Fix `single_use` string constant <!-- .hark/changes/2018-01-16_ob_fix-singleuse-string.change.md -->
* [#1091](https://github.com/stripe/stripe-dotnet/pull/1091) Fix synchronous `login_link` creation <!-- .hark/changes/2018-01-16_ob_fix-synchronous-loginlink.change.md -->
* [#967](https://github.com/stripe/stripe-dotnet/pull/967) Remove the `TotalCount` property of list objects <!-- .hark/changes/2018-01-16_ob_remove-totalcount-property.change.md -->
* [#1093](https://github.com/stripe/stripe-dotnet/pull/1093) Upgrade to API version 2017-12-14 <!-- .hark/changes/2018-01-16_ob_upgrade-api-version.change.md -->
* [#1089](https://github.com/stripe/stripe-dotnet/pull/1089) Use top-level `statement_descriptor` attribute on source objects <!-- .hark/changes/2018-01-16_ob_use-top-level.change.md -->

## <a id="11-10-0"></a>11.10.0 - 2017-12-26
* [#1071](https://github.com/stripe/stripe-dotnet/pull/1071) Add support for account debits <!-- .hark/changes/2017-12-26_ob_add-support-account.change.md -->
* [#1074](https://github.com/stripe/stripe-dotnet/pull/1074) Add support for expanding `application` on charge objects <!-- .hark/changes/2017-12-26_ob_add-support-expanding.change.md -->
* [#1069](https://github.com/stripe/stripe-dotnet/pull/1069) Allow setting `three_d_secure[customer]` when creating 3DS sources <!-- .hark/changes/2017-12-26_ob_allow-setting-threedsecure.change.md -->
* [#1077](https://github.com/stripe/stripe-dotnet/pull/1077) Fix parameters being sent twice when creating subscriptions <!-- .hark/changes/2017-12-26_ob_fix-parameters-being.change.md -->

## <a id="11-9-0"></a>11.9.0 - 2017-11-29
* [#1064](https://github.com/stripe/stripe-dotnet/pull/1064) Support for listing sources on customers <!-- .hark/changes/2017-11-29_ob_support-listing-sources.change.md -->

## <a id="11-8-2"></a>11.8.2 - 2017-11-23
* [#1055](https://github.com/stripe/stripe-dotnet/pull/1055) Fix `DueDate` encoding for `StripeInvoiceCreateOptions` <!-- .hark/changes/2017-11-23_ob_fix-duedate-encoding.change.md -->
* [#1054](https://github.com/stripe/stripe-dotnet/pull/1054) Fix file uploading when the extension is not known <!-- .hark/changes/2017-11-23_ob_fix-file-uploading.change.md -->

## <a id="11-8-1"></a>11.8.1 - 2017-11-23
* [#1060](https://github.com/stripe/stripe-dotnet/pull/1060) Fix invoice listing <!-- .hark/changes/2017-11-23_ob_fix-invoice-listing.change.md -->

## <a id="11-8-0"></a>11.8.0 - 2017-11-21
* [#1056](https://github.com/stripe/stripe-dotnet/pull/1056) Add `Automatic` for `StripePayout` <!-- .hark/changes/2017-11-21_ob_add-automatic-stripepayout.change.md -->
* [#1058](https://github.com/stripe/stripe-dotnet/pull/1058) Add `Paid` for `StripeInvoiceListOptions` <!-- .hark/changes/2017-11-21_ob_add-paid-stripeinvoic.change.md -->
* [#1057](https://github.com/stripe/stripe-dotnet/pull/1057) Support for passing extra parameters <!-- .hark/changes/2017-11-21_ob_support-passing-extra.change.md -->

## <a id="11-7-1"></a>11.7.1 - 2017-10-31
* [#1050](https://github.com/stripe/stripe-dotnet/pull/1050) Make exchange rate APIs singular (released as patch because these APIs are brand new and because 11.7.0 never made it to Nuget anyway) <!-- .hark/changes/2017-10-31_brandur_make-exchange-rate.change.md -->

## <a id="11-7-0"></a>11.7.0 - 2017-10-30
* [#1049](https://github.com/stripe/stripe-dotnet/pull/1049) Support for listing and retrieving exchange rates <!-- .hark/changes/2017-10-30_brandur_support-listing-retrieving.change.md -->
* [#1047](https://github.com/stripe/stripe-dotnet/pull/1047) Support for listing source transactions <!-- .hark/changes/2017-10-30_brandur_support-listing-source.change.md -->

## <a id="11-6-1"></a>11.6.1 - 2017-10-24
* [#1044](https://github.com/stripe/stripe-dotnet/pull/1044) Improvements to parameter encoding <!-- .hark/changes/2017-10-24_brandur_improvements-parameter-encoding.change.md -->
  * Main user-facing fix is that dictionary keys are now URL-encoded correctly (in case they contained characters incompatible with URLs)

## <a id="11-6-0"></a>11.6.0 - 2017-10-19
* [#1040](https://github.com/stripe/stripe-dotnet/pull/1040) Add a few field definitions that were missing from API resources <!-- .hark/changes/2017-10-18_brandur_add-few-field.change.md -->
* [#1035](https://github.com/stripe/stripe-dotnet/pull/1035) Signature fixes for webhook signature verification <!-- .hark/changes/2017-10-19_brandur_signature-fixes-webhook.change.md -->
  * Explicitly dispose of `HMACSHA256` after use so that its buffer cannot be inadvertently leaked
  * Use `SafeUTF8.GetBytes` so that unrecognized codepoints are not silently replaced with "?"

## <a id="11-5-0"></a>11.5.0 - 2017-10-16
* [#1034](https://github.com/stripe/stripe-dotnet/pull/1034) Add `Customer` to `StripeBankAccount` <!-- .hark/changes/2017-10-16_brandur_add-customer-stripebankac.change.md -->

## <a id="11-4-0"></a>11.4.0 - 2017-10-13
* [#1031](https://github.com/stripe/stripe-dotnet/pull/1031) Support for manual subscription payments <!-- .hark/changes/2017-10-13_brandur_support-manual-subscription.change.md -->

## <a id="11-3-0"></a>11.3.0 - 2017-10-11
* [#1029](https://github.com/stripe/stripe-dotnet/pull/1029) Correctly encode custom coupon and plan IDs in API URLs <!-- .hark/changes/2017-10-11_brandur_correctly-encode-custom.change.md -->
* [#1028](https://github.com/stripe/stripe-dotnet/pull/1028) Support for attaching/detaching sources to/from customers <!-- .hark/changes/2017-10-11_brandur_support-attaching-detaching.change.md -->

## <a id="11-2-0"></a>11.2.0 - 2017-10-10
* [#997](https://github.com/stripe/stripe-dotnet/pull/997) Add support for the Ephmeral Key API resource <!-- .hark/changes/2017-10-10_brandur_add-support-ephmeral.change.md -->
* [#986](https://github.com/stripe/stripe-dotnet/pull/986) Add support for shipping on customer create and update <!-- .hark/changes/2017-10-10_brandur_add-support-shipping.change.md -->

## <a id="11-1-0"></a>11.1.0 - 2017-10-10
* [#1021](https://github.com/stripe/stripe-dotnet/pull/1021) Add `PreferredLanguage` for Bancontact sources <!-- .hark/changes/2017-10-10_brandur_add-preferredlan-bancontact.change.md -->
* [#1005](https://github.com/stripe/stripe-dotnet/pull/1005) Add support for updating card source expiration date <!-- .hark/changes/2017-10-10_brandur_add-support-updating.change.md -->
* [#1008](https://github.com/stripe/stripe-dotnet/pull/1008) Use bearer authorization everywhere and by default <!-- .hark/changes/2017-10-10_brandur_use-bearer-authorizatio.change.md -->
* [#1002](https://github.com/stripe/stripe-dotnet/pull/1002) Add access for `StripeResponse` on `StripeException` <!-- .hark/changes/2017-10-10_unknown_add-access-striperespon.change.md -->

## <a id="11-0-0"></a>11.0.0 - 2017-10-10
* [#1018](https://github.com/stripe/stripe-dotnet/pull/1018) Add event constants `ChargeRefundUpdated` and `InvoiceUpcoming` <!-- .hark/changes/2017-10-09_brandur_add-event-constants.change.md -->
* [#1019](https://github.com/stripe/stripe-dotnet/pull/1019) Add `StripeChargeCaptureOptions` and use it for charge capture <!-- .hark/changes/2017-10-09_brandur_add-stripecharge-use.change.md -->
* [#1022](https://github.com/stripe/stripe-dotnet/pull/1022) Add support for SKUs <!-- .hark/changes/2017-10-09_brandur_add-support-skus.change.md -->
* [#1025](https://github.com/stripe/stripe-dotnet/pull/1025) Add `Discountable` for `StripeInvoiceLineItem` <!-- .hark/changes/2017-10-10_brandur_add-discountable-stripeinvoic.change.md -->
* [#1007](https://github.com/stripe/stripe-dotnet/pull/1007) Add support for Apple Pay Domain resource <!-- .hark/changes/2017-10-10_brandur_add-support-apple.change.md -->

## <a id="10-4-0"></a>10.4.0 - 2017-08-07

## <a id="10-3-0"></a>10.3.0 - 2017-07-13

## <a id="10-2-0"></a>10.2.0 - 2017-06-28

## <a id="10-1-0"></a>10.1.0 - 2017-06-23

## <a id="10-0-0"></a>10.0.0 - 2017-06-06

## <a id="9-1-0"></a>9.1.0 - 2017-06-01

## <a id="9-0-0"></a>9.0.0 - 2017-05-13

## <a id="8-4-0"></a>8.4.0 - 2017-05-05

## <a id="8-3-0"></a>8.3.0 - 2017-05-01

## <a id="8-2-0"></a>8.2.0 - 2017-04-26

## <a id="8-1-1"></a>8.1.1 - 2017-04-19

## <a id="8-1-0"></a>8.1.0 - 2017-04-19

## <a id="8-0-0"></a>8.0.0 - 2017-04-12

## <a id="7-8-0"></a>7.8.0 - 2017-04-06

## <a id="7-7-0"></a>7.7.0 - 2017-03-31

## <a id="7-6-1"></a>7.6.1 - 2017-03-27

## <a id="7-6-0"></a>7.6.0 - 2017-03-17

## <a id="7-5-0"></a>7.5.0 - 2017-03-16

## <a id="7-4-0"></a>7.4.0 - 2017-03-07

## <a id="7-3-0"></a>7.3.0 - 2017-03-03

## <a id="7-2-0"></a>7.2.0 - 2017-02-28

## <a id="7-1-2"></a>7.1.2 - 2017-02-24

## <a id="7-1-1"></a>7.1.1 - 2017-02-23

## <a id="7-1-0"></a>7.1.0 - 2017-02-21

## <a id="7-0-5"></a>7.0.5 - 2017-02-21

## <a id="7-0-4"></a>7.0.4 - 2017-02-11

## <a id="7-0-3"></a>7.0.3 - 2017-01-18

## <a id="7-0-1"></a>7.0.1 - 2016-12-24

## <a id="7-0-0"></a>7.0.0 - 2016-12-18

## <a id="6-13-0"></a>6.13.0 - 2016-12-16

## <a id="6-12-1"></a>6.12.1 - 2016-12-16

## <a id="6-12-0"></a>6.12.0 - 2016-11-29

## <a id="6-11-1"></a>6.11.1 - 2016-11-21

## <a id="6-11-0"></a>6.11.0 - 2016-11-08

## <a id="6-10-0"></a>6.10.0 - 2016-10-26

## <a id="6-9-1"></a>6.9.1 - 2016-10-18

## <a id="6-9-0"></a>6.9.0 - 2016-10-12

## <a id="6-8-1"></a>6.8.1 - 2016-10-11

## <a id="6-8-0"></a>6.8.0 - 2016-10-04

## <a id="6-7-0"></a>6.7.0 - 2016-09-26

## <a id="6-6-1"></a>6.6.1 - 2016-09-13

## <a id="6-6-0"></a>6.6.0 - 2016-09-09

## <a id="6-5-1"></a>6.5.1 - 2016-09-06

## <a id="6-5-0"></a>6.5.0 - 2016-09-01

## <a id="6-4-0"></a>6.4.0 - 2016-08-06

## <a id="6-3-6"></a>6.3.6 - 2016-07-29

## <a id="6-3-5"></a>6.3.5 - 2016-07-06

## <a id="6-3-4"></a>6.3.4 - 2016-06-25

## <a id="6-3-3"></a>6.3.3 - 2016-05-13

## <a id="6-3-2"></a>6.3.2 - 2016-04-25

## <a id="6-3-0"></a>6.3.0 - 2016-04-17

## <a id="6-2-2"></a>6.2.2 - 2016-04-11

## <a id="6-2-1"></a>6.2.1 - 2016-04-04

## <a id="6-2-0"></a>6.2.0 - 2016-04-03

## <a id="6-1-1"></a>6.1.1 - 2016-04-01

## <a id="6-1-0"></a>6.1.0 - 2016-03-25

## <a id="6-0-1"></a>6.0.1 - 2016-03-14

## <a id="6-0-0"></a>6.0.0 - 2016-03-10

## <a id="5-3-0"></a>5.3.0 - 2016-02-14

## <a id="5-2-0"></a>5.2.0 - 2016-01-24

## <a id="5-1-3"></a>5.1.3 - 2016-01-07

## <a id="5-1-2"></a>5.1.2 - 2015-12-02

## <a id="5-1-1"></a>5.1.1 - 2015-11-29

## <a id="5-1-0"></a>5.1.0 - 2015-11-28

## <a id="5-0-1"></a>5.0.1 - 2015-11-18

## <a id="5-0-0"></a>5.0.0 - 2015-10-23

## <a id="4-2-1"></a>4.2.1 - 2015-09-13

## <a id="4-2-0"></a>4.2.0 - 2015-07-26

## <a id="4-1-0"></a>4.1.0 - 2015-07-11

## <a id="4-0-2"></a>4.0.2 - 2015-07-03

## <a id="4-0-1"></a>4.0.1 - 2015-07-02

## <a id="4-0-0"></a>4.0.0 - 2015-07-01

## <a id="3-0-2"></a>3.0.2 - 2015-06-16

## <a id="3-0-1"></a>3.0.1 - 2015-06-16

## <a id="3-0-0"></a>3.0.0 - 2015-04-12

## <a id="2-9-0"></a>2.9.0 - 2015-04-12

## <a id="2-8-0"></a>2.8.0 - 2015-03-13

## <a id="2-7-2"></a>2.7.2 - 2015-02-17

## <a id="2-7-1"></a>2.7.1 - 2015-02-16

## <a id="2-7-0"></a>2.7.0 - 2015-02-16

## <a id="2-6-0"></a>2.6.0 - 2015-02-14

## <a id="2-5-1"></a>2.5.1 - 2015-02-07

## <a id="2-5-0"></a>2.5.0 - 2015-01-31

## <a id="2-4-1"></a>2.4.1 - 2015-01-30

## <a id="2-4-0"></a>2.4.0 - 2015-01-25

## <a id="2-3-5"></a>2.3.5 - 2015-01-21

## <a id="2-3-4"></a>2.3.4 - 2014-12-03

## <a id="2-3-3"></a>2.3.3 - 2014-11-02

## <a id="2-3-2"></a>2.3.2 - 2014-10-26

## <a id="2-3-1"></a>2.3.1 - 2014-10-26

## <a id="2-3-0"></a>2.3.0 - 2014-09-04

## <a id="2-2-6"></a>2.2.6 - 2014-07-14
