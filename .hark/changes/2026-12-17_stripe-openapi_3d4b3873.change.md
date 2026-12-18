---
title: Update generated code
pr_url: https://github.com/stripe/stripe-dotnet/pull/3513
semver_level: minor
is_stripe_api_change: true
released_in_version: 53.3.0
---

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
