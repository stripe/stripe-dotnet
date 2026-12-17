namespace Stripe
{
    using System;
    using System.Collections.Generic;
    using Stripe.Events;

    /// <summary>
    /// Shared registration and dispatch machinery for <see cref="StripeEventNotificationHandler"/>
    /// and <see cref="StripeEventNotificationHandlerWithoutVerification"/>.
    ///
    /// Deliberately declares no Handle method. C# resolves overloads by signature rather than
    /// replacing them, so if either handler derived from the other it would inherit — and publicly
    /// expose — the other's Handle. As siblings, each declares only its own.
    ///
    /// This type has to be public (CS0060 forbids a less-accessible base for a public class), but
    /// its constructor is internal, so it cannot be derived from outside this assembly.
    /// </summary>
    public abstract class StripeEventNotificationHandlerBase
    {
#pragma warning disable SA1401 // Fields should be private
        protected readonly StripeClient client;
#pragma warning restore SA1401 // Fields should be private
        private readonly HashSet<string> handledEventTypes = new HashSet<string>();

        // A private EventHandler for each EventNotification. We'll route notifications to the correct handler.
        // private-event-handlers: The beginning of the section generated from our OpenAPI spec
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1AccountApplicationAuthorizedEventNotification>> v1AccountApplicationAuthorized;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1AccountApplicationDeauthorizedEventNotification>> v1AccountApplicationDeauthorized;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1AccountBusinessTypeChangedEventNotification>> v1AccountBusinessTypeChanged;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1AccountDetailsSubmittedEventNotification>> v1AccountDetailsSubmitted;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1AccountExternalAccountCreatedEventNotification>> v1AccountExternalAccountCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1AccountExternalAccountDefaultForCurrencyChangedEventNotification>> v1AccountExternalAccountDefaultForCurrencyChanged;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1AccountExternalAccountDeletedEventNotification>> v1AccountExternalAccountDeleted;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1AccountExternalAccountErroredEventNotification>> v1AccountExternalAccountErrored;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1AccountExternalAccountPayoutMethodAddedEventNotification>> v1AccountExternalAccountPayoutMethodAdded;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1AccountExternalAccountPayoutMethodRemovedEventNotification>> v1AccountExternalAccountPayoutMethodRemoved;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1AccountExternalAccountTokenizedAccountNumberDeactivatedEventNotification>> v1AccountExternalAccountTokenizedAccountNumberDeactivated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1AccountExternalAccountUpdatedEventNotification>> v1AccountExternalAccountUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1AccountExternalAccountVerificationFailedEventNotification>> v1AccountExternalAccountVerificationFailed;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1AccountRequirementsChangedEventNotification>> v1AccountRequirementsChanged;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1AccountTosAcceptanceChangedEventNotification>> v1AccountTosAcceptanceChanged;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1AccountUpdatedEventNotification>> v1AccountUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1AccountSignalsIncludingDelinquencyCreatedEventNotification>> v1AccountSignalsIncludingDelinquencyCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ApplicationFeeCreatedEventNotification>> v1ApplicationFeeCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ApplicationFeeRefundUpdatedEventNotification>> v1ApplicationFeeRefundUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ApplicationFeeRefundedEventNotification>> v1ApplicationFeeRefunded;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1BalanceAvailableEventNotification>> v1BalanceAvailable;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1BalanceSettingsUpdatedEventNotification>> v1BalanceSettingsUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1BillingAlertTriggeredEventNotification>> v1BillingAlertTriggered;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1BillingCreditBalanceTransactionCreatedEventNotification>> v1BillingCreditBalanceTransactionCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1BillingCreditGrantCreatedEventNotification>> v1BillingCreditGrantCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1BillingCreditGrantExpiresAtChangedEventNotification>> v1BillingCreditGrantExpiresAtChanged;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1BillingCreditGrantUpdatedEventNotification>> v1BillingCreditGrantUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1BillingCreditGrantVoidedEventNotification>> v1BillingCreditGrantVoided;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1BillingMeterCreatedEventNotification>> v1BillingMeterCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1BillingMeterDeactivatedEventNotification>> v1BillingMeterDeactivated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1BillingMeterErrorReportTriggeredEventNotification>> v1BillingMeterErrorReportTriggered;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1BillingMeterNoMeterFoundEventNotification>> v1BillingMeterNoMeterFound;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1BillingMeterReactivatedEventNotification>> v1BillingMeterReactivated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1BillingMeterUpdatedEventNotification>> v1BillingMeterUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1BillingPortalConfigurationCreatedEventNotification>> v1BillingPortalConfigurationCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1BillingPortalConfigurationDeactivatedEventNotification>> v1BillingPortalConfigurationDeactivated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1BillingPortalConfigurationFeaturesChangedEventNotification>> v1BillingPortalConfigurationFeaturesChanged;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1BillingPortalConfigurationReactivatedEventNotification>> v1BillingPortalConfigurationReactivated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1BillingPortalConfigurationUpdatedEventNotification>> v1BillingPortalConfigurationUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1BillingPortalSessionCreatedEventNotification>> v1BillingPortalSessionCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CapabilityActiveEventNotification>> v1CapabilityActive;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CapabilityInactiveEventNotification>> v1CapabilityInactive;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CapabilityRequirementsChangedEventNotification>> v1CapabilityRequirementsChanged;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CapabilityUnrequestedEventNotification>> v1CapabilityUnrequested;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CapabilityUpdatedEventNotification>> v1CapabilityUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CashBalanceFundsAvailableEventNotification>> v1CashBalanceFundsAvailable;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ChargeBalanceTransactionCreatedEventNotification>> v1ChargeBalanceTransactionCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ChargeCapturedEventNotification>> v1ChargeCaptured;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ChargeDisputeAppealNeedsResponseEventNotification>> v1ChargeDisputeAppealNeedsResponse;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ChargeDisputeAppealUnderReviewEventNotification>> v1ChargeDisputeAppealUnderReview;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ChargeDisputeClosedEventNotification>> v1ChargeDisputeClosed;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ChargeDisputeCreatedEventNotification>> v1ChargeDisputeCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ChargeDisputeEnhancedEligibilityChangedEventNotification>> v1ChargeDisputeEnhancedEligibilityChanged;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ChargeDisputeEvidenceDueByChangedEventNotification>> v1ChargeDisputeEvidenceDueByChanged;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ChargeDisputeFundsReinstatedEventNotification>> v1ChargeDisputeFundsReinstated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ChargeDisputeFundsWithdrawnEventNotification>> v1ChargeDisputeFundsWithdrawn;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ChargeDisputeLostEventNotification>> v1ChargeDisputeLost;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ChargeDisputeNeedsResponseEventNotification>> v1ChargeDisputeNeedsResponse;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ChargeDisputePreventedEventNotification>> v1ChargeDisputePrevented;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ChargeDisputeSmartDisputesAvailableEventNotification>> v1ChargeDisputeSmartDisputesAvailable;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ChargeDisputeSmartDisputesRequiresEvidenceEventNotification>> v1ChargeDisputeSmartDisputesRequiresEvidence;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ChargeDisputeSmartDisputesUnavailableEventNotification>> v1ChargeDisputeSmartDisputesUnavailable;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ChargeDisputeUnderReviewEventNotification>> v1ChargeDisputeUnderReview;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ChargeDisputeUpdatedEventNotification>> v1ChargeDisputeUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ChargeDisputeWarningClosedEventNotification>> v1ChargeDisputeWarningClosed;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ChargeDisputeWarningNeedsResponseEventNotification>> v1ChargeDisputeWarningNeedsResponse;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ChargeDisputeWarningUnderReviewEventNotification>> v1ChargeDisputeWarningUnderReview;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ChargeDisputeWonEventNotification>> v1ChargeDisputeWon;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ChargeDisputedEventNotification>> v1ChargeDisputed;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ChargeExpiredEventNotification>> v1ChargeExpired;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ChargeFailedEventNotification>> v1ChargeFailed;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ChargeFraudDetailsUpdatedEventNotification>> v1ChargeFraudDetailsUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ChargePendingEventNotification>> v1ChargePending;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ChargeReauthorizationFailedEventNotification>> v1ChargeReauthorizationFailed;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ChargeReauthorizationSucceededEventNotification>> v1ChargeReauthorizationSucceeded;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ChargeRefundUpdatedEventNotification>> v1ChargeRefundUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ChargeRefundedEventNotification>> v1ChargeRefunded;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ChargeSucceededEventNotification>> v1ChargeSucceeded;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ChargeUpdatedEventNotification>> v1ChargeUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CheckoutSessionAsyncPaymentFailedEventNotification>> v1CheckoutSessionAsyncPaymentFailed;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CheckoutSessionAsyncPaymentSucceededEventNotification>> v1CheckoutSessionAsyncPaymentSucceeded;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CheckoutSessionCompletedEventNotification>> v1CheckoutSessionCompleted;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CheckoutSessionCreatedEventNotification>> v1CheckoutSessionCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CheckoutSessionExpiredEventNotification>> v1CheckoutSessionExpired;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ClimateOrderCanceledEventNotification>> v1ClimateOrderCanceled;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ClimateOrderCreatedEventNotification>> v1ClimateOrderCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ClimateOrderDelayedEventNotification>> v1ClimateOrderDelayed;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ClimateOrderDeliveredEventNotification>> v1ClimateOrderDelivered;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ClimateOrderProductSubstitutedEventNotification>> v1ClimateOrderProductSubstituted;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ClimateProductCreatedEventNotification>> v1ClimateProductCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ClimateProductPricingUpdatedEventNotification>> v1ClimateProductPricingUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CouponCreatedEventNotification>> v1CouponCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CouponDeletedEventNotification>> v1CouponDeleted;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CouponUpdatedEventNotification>> v1CouponUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CreditNoteCreatedEventNotification>> v1CreditNoteCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CreditNoteUpdatedEventNotification>> v1CreditNoteUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CreditNoteVoidedEventNotification>> v1CreditNoteVoided;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerAddressChangedEventNotification>> v1CustomerAddressChanged;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerCreatedEventNotification>> v1CustomerCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerDefaultSourceChangedEventNotification>> v1CustomerDefaultSourceChanged;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerDeletedEventNotification>> v1CustomerDeleted;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerDelinquentEventNotification>> v1CustomerDelinquent;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerDiscountSourceChangedEventNotification>> v1CustomerDiscountSourceChanged;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerInvoiceSettingsChangedEventNotification>> v1CustomerInvoiceSettingsChanged;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerNoLongerDelinquentEventNotification>> v1CustomerNoLongerDelinquent;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerNoLongerTaxExemptEventNotification>> v1CustomerNoLongerTaxExempt;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSourceErroredEventNotification>> v1CustomerSourceErrored;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSourceExpirationChangedEventNotification>> v1CustomerSourceExpirationChanged;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSourceTokenizedAccountNumberDeactivatedEventNotification>> v1CustomerSourceTokenizedAccountNumberDeactivated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSourceValidatedEventNotification>> v1CustomerSourceValidated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSourceVerificationFailedEventNotification>> v1CustomerSourceVerificationFailed;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSourceVerifiedEventNotification>> v1CustomerSourceVerified;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSubscriptionActiveEventNotification>> v1CustomerSubscriptionActive;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSubscriptionCancelAtChangedEventNotification>> v1CustomerSubscriptionCancelAtChanged;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSubscriptionCreatedEventNotification>> v1CustomerSubscriptionCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSubscriptionDefaultPaymentMethodChangedEventNotification>> v1CustomerSubscriptionDefaultPaymentMethodChanged;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSubscriptionDeletedEventNotification>> v1CustomerSubscriptionDeleted;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSubscriptionIncompleteEventNotification>> v1CustomerSubscriptionIncomplete;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSubscriptionIncompleteExpiredEventNotification>> v1CustomerSubscriptionIncompleteExpired;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSubscriptionItemAddedEventNotification>> v1CustomerSubscriptionItemAdded;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSubscriptionItemPriceChangedEventNotification>> v1CustomerSubscriptionItemPriceChanged;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSubscriptionItemQuantityChangedEventNotification>> v1CustomerSubscriptionItemQuantityChanged;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSubscriptionItemRemovedEventNotification>> v1CustomerSubscriptionItemRemoved;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSubscriptionItemTaxRatesChangedEventNotification>> v1CustomerSubscriptionItemTaxRatesChanged;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSubscriptionPastDueEventNotification>> v1CustomerSubscriptionPastDue;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSubscriptionPausedEventNotification>> v1CustomerSubscriptionPaused;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSubscriptionPendingUpdateAppliedEventNotification>> v1CustomerSubscriptionPendingUpdateApplied;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSubscriptionPendingUpdateExpiredEventNotification>> v1CustomerSubscriptionPendingUpdateExpired;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSubscriptionResumedEventNotification>> v1CustomerSubscriptionResumed;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSubscriptionTrialEndChangedEventNotification>> v1CustomerSubscriptionTrialEndChanged;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSubscriptionTrialWillEndEventNotification>> v1CustomerSubscriptionTrialWillEnd;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSubscriptionTrialingEventNotification>> v1CustomerSubscriptionTrialing;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSubscriptionUnpaidEventNotification>> v1CustomerSubscriptionUnpaid;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSubscriptionUpdatedEventNotification>> v1CustomerSubscriptionUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerTaxExemptEventNotification>> v1CustomerTaxExempt;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerTaxExemptReverseEventNotification>> v1CustomerTaxExemptReverse;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerTaxIdCreatedEventNotification>> v1CustomerTaxIdCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerTaxIdDeletedEventNotification>> v1CustomerTaxIdDeleted;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerTaxIdUnavailableEventNotification>> v1CustomerTaxIdUnavailable;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerTaxIdUnverifiedEventNotification>> v1CustomerTaxIdUnverified;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerTaxIdUpdatedEventNotification>> v1CustomerTaxIdUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerTaxIdVerifiedEventNotification>> v1CustomerTaxIdVerified;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerUpdatedEventNotification>> v1CustomerUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerCashBalanceTransactionCreatedEventNotification>> v1CustomerCashBalanceTransactionCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1EntitlementsActiveEntitlementSummaryEntitlementAddedEventNotification>> v1EntitlementsActiveEntitlementSummaryEntitlementAdded;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1EntitlementsActiveEntitlementSummaryEntitlementRemovedEventNotification>> v1EntitlementsActiveEntitlementSummaryEntitlementRemoved;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1EntitlementsActiveEntitlementSummaryUpdatedEventNotification>> v1EntitlementsActiveEntitlementSummaryUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1FileCreatedEventNotification>> v1FileCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1FinancialConnectionsAccountAccountNumbersUpdatedEventNotification>> v1FinancialConnectionsAccountAccountNumbersUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1FinancialConnectionsAccountBalanceRefreshFailedEventNotification>> v1FinancialConnectionsAccountBalanceRefreshFailed;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1FinancialConnectionsAccountBalanceRefreshSucceededEventNotification>> v1FinancialConnectionsAccountBalanceRefreshSucceeded;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1FinancialConnectionsAccountCreatedEventNotification>> v1FinancialConnectionsAccountCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1FinancialConnectionsAccountDeactivatedEventNotification>> v1FinancialConnectionsAccountDeactivated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1FinancialConnectionsAccountDisconnectedEventNotification>> v1FinancialConnectionsAccountDisconnected;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1FinancialConnectionsAccountExpectedDeactivationDateUpdatedEventNotification>> v1FinancialConnectionsAccountExpectedDeactivationDateUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1FinancialConnectionsAccountInferredBalancesRefreshFailedEventNotification>> v1FinancialConnectionsAccountInferredBalancesRefreshFailed;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1FinancialConnectionsAccountInferredBalancesRefreshSucceededEventNotification>> v1FinancialConnectionsAccountInferredBalancesRefreshSucceeded;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1FinancialConnectionsAccountOwnershipRefreshFailedEventNotification>> v1FinancialConnectionsAccountOwnershipRefreshFailed;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1FinancialConnectionsAccountOwnershipRefreshSucceededEventNotification>> v1FinancialConnectionsAccountOwnershipRefreshSucceeded;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1FinancialConnectionsAccountReactivatedEventNotification>> v1FinancialConnectionsAccountReactivated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1FinancialConnectionsAccountRefreshedBalanceEventNotification>> v1FinancialConnectionsAccountRefreshedBalance;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1FinancialConnectionsAccountRefreshedOwnershipEventNotification>> v1FinancialConnectionsAccountRefreshedOwnership;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1FinancialConnectionsAccountRefreshedTransactionsEventNotification>> v1FinancialConnectionsAccountRefreshedTransactions;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1FinancialConnectionsAccountRiskIntelligenceRefreshFailedEventNotification>> v1FinancialConnectionsAccountRiskIntelligenceRefreshFailed;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1FinancialConnectionsAccountRiskIntelligenceRefreshSucceededEventNotification>> v1FinancialConnectionsAccountRiskIntelligenceRefreshSucceeded;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1FinancialConnectionsAccountSupportedPaymentMethodTypesUpdatedEventNotification>> v1FinancialConnectionsAccountSupportedPaymentMethodTypesUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1FinancialConnectionsAccountTransactionsRefreshFailedEventNotification>> v1FinancialConnectionsAccountTransactionsRefreshFailed;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1FinancialConnectionsAccountTransactionsRefreshSucceededEventNotification>> v1FinancialConnectionsAccountTransactionsRefreshSucceeded;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1FinancialConnectionsAccountUpcomingAccountNumberExpiryEventNotification>> v1FinancialConnectionsAccountUpcomingAccountNumberExpiry;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1FinancialConnectionsAccountUpcomingDeactivationEventNotification>> v1FinancialConnectionsAccountUpcomingDeactivation;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IdentityVerificationSessionCanceledEventNotification>> v1IdentityVerificationSessionCanceled;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IdentityVerificationSessionCreatedEventNotification>> v1IdentityVerificationSessionCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IdentityVerificationSessionProcessingEventNotification>> v1IdentityVerificationSessionProcessing;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IdentityVerificationSessionRedactedEventNotification>> v1IdentityVerificationSessionRedacted;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IdentityVerificationSessionRequiresInputEventNotification>> v1IdentityVerificationSessionRequiresInput;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IdentityVerificationSessionVerifiedEventNotification>> v1IdentityVerificationSessionVerified;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceCreatedEventNotification>> v1InvoiceCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceDeletedEventNotification>> v1InvoiceDeleted;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceDiscountAddedEventNotification>> v1InvoiceDiscountAdded;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceDiscountRemovedEventNotification>> v1InvoiceDiscountRemoved;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceFinalizationFailedEventNotification>> v1InvoiceFinalizationFailed;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceFinalizedEventNotification>> v1InvoiceFinalized;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceLineItemAddedEventNotification>> v1InvoiceLineItemAdded;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceLineItemPricingChangedEventNotification>> v1InvoiceLineItemPricingChanged;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceLineItemQuantityChangedEventNotification>> v1InvoiceLineItemQuantityChanged;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceLineItemRemovedEventNotification>> v1InvoiceLineItemRemoved;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceMarkedUncollectibleEventNotification>> v1InvoiceMarkedUncollectible;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceOverdueEventNotification>> v1InvoiceOverdue;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceOverpaidEventNotification>> v1InvoiceOverpaid;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1InvoicePaidEventNotification>> v1InvoicePaid;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1InvoicePaymentActionRequiredEventNotification>> v1InvoicePaymentActionRequired;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1InvoicePaymentAttemptRequiredEventNotification>> v1InvoicePaymentAttemptRequired;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1InvoicePaymentFailedEventNotification>> v1InvoicePaymentFailed;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1InvoicePaymentSucceededEventNotification>> v1InvoicePaymentSucceeded;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceSentEventNotification>> v1InvoiceSent;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceUpcomingEventNotification>> v1InvoiceUpcoming;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceUpdatedEventNotification>> v1InvoiceUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceVoidedEventNotification>> v1InvoiceVoided;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceWillBeDueEventNotification>> v1InvoiceWillBeDue;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1InvoicePaymentCanceledEventNotification>> v1InvoicePaymentCanceled;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1InvoicePaymentOpenEventNotification>> v1InvoicePaymentOpen;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1InvoicePaymentPaidEventNotification>> v1InvoicePaymentPaid;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceitemAmountChangedEventNotification>> v1InvoiceitemAmountChanged;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceitemCreatedEventNotification>> v1InvoiceitemCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceitemDeletedEventNotification>> v1InvoiceitemDeleted;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceitemDiscountAddedEventNotification>> v1InvoiceitemDiscountAdded;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceitemDiscountRemovedEventNotification>> v1InvoiceitemDiscountRemoved;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingAuthorizationClosedEventNotification>> v1IssuingAuthorizationClosed;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingAuthorizationCreatedEventNotification>> v1IssuingAuthorizationCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingAuthorizationExpiredEventNotification>> v1IssuingAuthorizationExpired;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingAuthorizationRequestEventNotification>> v1IssuingAuthorizationRequest;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingAuthorizationReversedEventNotification>> v1IssuingAuthorizationReversed;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingAuthorizationUpdatedEventNotification>> v1IssuingAuthorizationUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardActivatedEventNotification>> v1IssuingCardActivated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardCanceledEventNotification>> v1IssuingCardCanceled;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardCardDeliveredEventNotification>> v1IssuingCardCardDelivered;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardCardDeliveryFailedEventNotification>> v1IssuingCardCardDeliveryFailed;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardCardReturnedEventNotification>> v1IssuingCardCardReturned;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardCardShippedEventNotification>> v1IssuingCardCardShipped;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardCreatedEventNotification>> v1IssuingCardCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardDeactivatedEventNotification>> v1IssuingCardDeactivated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardOfflinePinActiveEventNotification>> v1IssuingCardOfflinePinActive;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardOfflinePinBlockedEventNotification>> v1IssuingCardOfflinePinBlocked;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardOfflinePinUpdatingEventNotification>> v1IssuingCardOfflinePinUpdating;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardOnlinePinActiveEventNotification>> v1IssuingCardOnlinePinActive;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardOnlinePinBlockedEventNotification>> v1IssuingCardOnlinePinBlocked;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardReplacedEventNotification>> v1IssuingCardReplaced;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardUpdatedEventNotification>> v1IssuingCardUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardholderActivatedEventNotification>> v1IssuingCardholderActivated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardholderBillingAddressChangedEventNotification>> v1IssuingCardholderBillingAddressChanged;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardholderBlockedEventNotification>> v1IssuingCardholderBlocked;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardholderCreatedEventNotification>> v1IssuingCardholderCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardholderDeactivatedEventNotification>> v1IssuingCardholderDeactivated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardholderRequirementsChangedEventNotification>> v1IssuingCardholderRequirementsChanged;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardholderSpendingControlsChangedEventNotification>> v1IssuingCardholderSpendingControlsChanged;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardholderUpdatedEventNotification>> v1IssuingCardholderUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingDisputeClosedEventNotification>> v1IssuingDisputeClosed;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingDisputeCreatedEventNotification>> v1IssuingDisputeCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingDisputeExpiredEventNotification>> v1IssuingDisputeExpired;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingDisputeFundsReinstatedEventNotification>> v1IssuingDisputeFundsReinstated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingDisputeFundsRescindedEventNotification>> v1IssuingDisputeFundsRescinded;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingDisputeLostEventNotification>> v1IssuingDisputeLost;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingDisputeSubmittedEventNotification>> v1IssuingDisputeSubmitted;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingDisputeUpdatedEventNotification>> v1IssuingDisputeUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingDisputeWonEventNotification>> v1IssuingDisputeWon;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingPersonalizationDesignActivatedEventNotification>> v1IssuingPersonalizationDesignActivated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingPersonalizationDesignCreatedEventNotification>> v1IssuingPersonalizationDesignCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingPersonalizationDesignDeactivatedEventNotification>> v1IssuingPersonalizationDesignDeactivated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingPersonalizationDesignRejectedEventNotification>> v1IssuingPersonalizationDesignRejected;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingPersonalizationDesignUpdatedEventNotification>> v1IssuingPersonalizationDesignUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingTokenActivatedEventNotification>> v1IssuingTokenActivated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingTokenCreatedEventNotification>> v1IssuingTokenCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingTokenDeletedEventNotification>> v1IssuingTokenDeleted;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingTokenMigratedEventNotification>> v1IssuingTokenMigrated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingTokenSuspendedEventNotification>> v1IssuingTokenSuspended;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingTokenUpdatedEventNotification>> v1IssuingTokenUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingTransactionCreatedEventNotification>> v1IssuingTransactionCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingTransactionDisputeLinkedEventNotification>> v1IssuingTransactionDisputeLinked;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingTransactionPurchaseDetailsReceiptUpdatedEventNotification>> v1IssuingTransactionPurchaseDetailsReceiptUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingTransactionUpdatedEventNotification>> v1IssuingTransactionUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1MandateActiveEventNotification>> v1MandateActive;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1MandateInactiveEventNotification>> v1MandateInactive;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1MandatePendingEventNotification>> v1MandatePending;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1MandateUpdatedEventNotification>> v1MandateUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PaymentAttemptRecordEntryAnomalousGuaranteedEventNotification>> v1PaymentAttemptRecordEntryAnomalousGuaranteed;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PaymentAttemptRecordEntryAuthenticatedEventNotification>> v1PaymentAttemptRecordEntryAuthenticated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PaymentAttemptRecordEntryAuthorizedEventNotification>> v1PaymentAttemptRecordEntryAuthorized;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PaymentAttemptRecordEntryCanceledEventNotification>> v1PaymentAttemptRecordEntryCanceled;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PaymentAttemptRecordEntryCaptureInitiatedEventNotification>> v1PaymentAttemptRecordEntryCaptureInitiated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PaymentAttemptRecordEntryCaptureSettledEventNotification>> v1PaymentAttemptRecordEntryCaptureSettled;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PaymentAttemptRecordEntryFailedEventNotification>> v1PaymentAttemptRecordEntryFailed;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PaymentAttemptRecordEntryGuaranteedEventNotification>> v1PaymentAttemptRecordEntryGuaranteed;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PaymentAttemptRecordEntryInitiatedEventNotification>> v1PaymentAttemptRecordEntryInitiated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PaymentAttemptRecordEntryRefundFailedEventNotification>> v1PaymentAttemptRecordEntryRefundFailed;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PaymentAttemptRecordEntryRefundInitiatedEventNotification>> v1PaymentAttemptRecordEntryRefundInitiated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PaymentAttemptRecordEntryRefundedEventNotification>> v1PaymentAttemptRecordEntryRefunded;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PaymentIntentAmountCapturableUpdatedEventNotification>> v1PaymentIntentAmountCapturableUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PaymentIntentCanceledEventNotification>> v1PaymentIntentCanceled;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PaymentIntentCreatedEventNotification>> v1PaymentIntentCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PaymentIntentPartiallyFundedEventNotification>> v1PaymentIntentPartiallyFunded;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PaymentIntentPaymentFailedEventNotification>> v1PaymentIntentPaymentFailed;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PaymentIntentProcessingEventNotification>> v1PaymentIntentProcessing;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PaymentIntentRequiresActionEventNotification>> v1PaymentIntentRequiresAction;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PaymentIntentRequiresCaptureEventNotification>> v1PaymentIntentRequiresCapture;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PaymentIntentRequiresReauthorizationEventNotification>> v1PaymentIntentRequiresReauthorization;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PaymentIntentSucceededEventNotification>> v1PaymentIntentSucceeded;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PaymentLinkActivatedEventNotification>> v1PaymentLinkActivated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PaymentLinkCreatedEventNotification>> v1PaymentLinkCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PaymentLinkDeactivatedEventNotification>> v1PaymentLinkDeactivated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PaymentLinkUpdatedEventNotification>> v1PaymentLinkUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PaymentMethodAllowRedisplayChangedEventNotification>> v1PaymentMethodAllowRedisplayChanged;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PaymentMethodAttachedEventNotification>> v1PaymentMethodAttached;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PaymentMethodAutomaticallyUpdatedEventNotification>> v1PaymentMethodAutomaticallyUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PaymentMethodCreatedEventNotification>> v1PaymentMethodCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PaymentMethodDetachedEventNotification>> v1PaymentMethodDetached;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PaymentMethodUpdatedEventNotification>> v1PaymentMethodUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PayoutCanceledEventNotification>> v1PayoutCanceled;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PayoutCreatedEventNotification>> v1PayoutCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PayoutFailedEventNotification>> v1PayoutFailed;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PayoutInTransitEventNotification>> v1PayoutInTransit;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PayoutPaidEventNotification>> v1PayoutPaid;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PayoutReconciliationCompletedEventNotification>> v1PayoutReconciliationCompleted;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PayoutUpdatedEventNotification>> v1PayoutUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PersonAddressChangedEventNotification>> v1PersonAddressChanged;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PersonCreatedEventNotification>> v1PersonCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PersonDeletedEventNotification>> v1PersonDeleted;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PersonIdNumberChangedEventNotification>> v1PersonIdNumberChanged;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PersonRelationshipChangedEventNotification>> v1PersonRelationshipChanged;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PersonRequirementsChangedEventNotification>> v1PersonRequirementsChanged;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PersonUpdatedEventNotification>> v1PersonUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PlanCreatedEventNotification>> v1PlanCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PlanDeletedEventNotification>> v1PlanDeleted;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PlanUpdatedEventNotification>> v1PlanUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PriceActivatedEventNotification>> v1PriceActivated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PriceCreatedEventNotification>> v1PriceCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PriceDeactivatedEventNotification>> v1PriceDeactivated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PriceDeletedEventNotification>> v1PriceDeleted;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PriceLookupKeyChangedEventNotification>> v1PriceLookupKeyChanged;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PriceTaxBehaviorChangedEventNotification>> v1PriceTaxBehaviorChanged;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PriceUpdatedEventNotification>> v1PriceUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ProductActivatedEventNotification>> v1ProductActivated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ProductCreatedEventNotification>> v1ProductCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ProductDeactivatedEventNotification>> v1ProductDeactivated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ProductDefaultPriceChangedEventNotification>> v1ProductDefaultPriceChanged;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ProductDeletedEventNotification>> v1ProductDeleted;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ProductTaxCodeChangedEventNotification>> v1ProductTaxCodeChanged;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ProductUpdatedEventNotification>> v1ProductUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PromotionCodeCreatedEventNotification>> v1PromotionCodeCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PromotionCodeFullyRedeemedEventNotification>> v1PromotionCodeFullyRedeemed;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PromotionCodeUpdatedEventNotification>> v1PromotionCodeUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1QuoteAcceptedEventNotification>> v1QuoteAccepted;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1QuoteCanceledEventNotification>> v1QuoteCanceled;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1QuoteCreatedEventNotification>> v1QuoteCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1QuoteFinalizedEventNotification>> v1QuoteFinalized;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1RadarEarlyFraudWarningActionableChangedEventNotification>> v1RadarEarlyFraudWarningActionableChanged;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1RadarEarlyFraudWarningCreatedEventNotification>> v1RadarEarlyFraudWarningCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1RadarEarlyFraudWarningUpdatedEventNotification>> v1RadarEarlyFraudWarningUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1RefundCanceledEventNotification>> v1RefundCanceled;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1RefundCreatedEventNotification>> v1RefundCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1RefundFailedEventNotification>> v1RefundFailed;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1RefundPendingEventNotification>> v1RefundPending;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1RefundRequiresActionEventNotification>> v1RefundRequiresAction;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1RefundSucceededEventNotification>> v1RefundSucceeded;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1RefundUpdatedEventNotification>> v1RefundUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ReportingReportTypeDataAvailableEventNotification>> v1ReportingReportTypeDataAvailable;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ReserveHoldReleaseScheduleChangedEventNotification>> v1ReserveHoldReleaseScheduleChanged;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ReservePlanPercentChangedEventNotification>> v1ReservePlanPercentChanged;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ReviewApprovedEventNotification>> v1ReviewApproved;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ReviewClosedEventNotification>> v1ReviewClosed;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ReviewOpenedEventNotification>> v1ReviewOpened;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SetupIntentCanceledEventNotification>> v1SetupIntentCanceled;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SetupIntentCreatedEventNotification>> v1SetupIntentCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SetupIntentProcessingEventNotification>> v1SetupIntentProcessing;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SetupIntentRequiresActionEventNotification>> v1SetupIntentRequiresAction;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SetupIntentRequiresConfirmationEventNotification>> v1SetupIntentRequiresConfirmation;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SetupIntentRequiresPaymentMethodEventNotification>> v1SetupIntentRequiresPaymentMethod;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SetupIntentSetupFailedEventNotification>> v1SetupIntentSetupFailed;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SetupIntentSucceededEventNotification>> v1SetupIntentSucceeded;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SigmaScheduledQueryRunCreatedEventNotification>> v1SigmaScheduledQueryRunCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SourceCanceledEventNotification>> v1SourceCanceled;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SourceChargeableEventNotification>> v1SourceChargeable;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SourceConsumedEventNotification>> v1SourceConsumed;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SourceFailedEventNotification>> v1SourceFailed;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SourceMandateNotificationPendingEventNotification>> v1SourceMandateNotificationPending;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SourceMandateNotificationSubmittedEventNotification>> v1SourceMandateNotificationSubmitted;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SourceMandateRevokedEventNotification>> v1SourceMandateRevoked;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SourcePendingEventNotification>> v1SourcePending;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SourceRefundAttributesRequiredEventNotification>> v1SourceRefundAttributesRequired;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SourceTransactionFailedEventNotification>> v1SourceTransactionFailed;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SourceTransactionPendingEventNotification>> v1SourceTransactionPending;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SourceTransactionSucceededEventNotification>> v1SourceTransactionSucceeded;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SubscriptionScheduleAbortedEventNotification>> v1SubscriptionScheduleAborted;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SubscriptionScheduleCanceledEventNotification>> v1SubscriptionScheduleCanceled;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SubscriptionScheduleCompletedEventNotification>> v1SubscriptionScheduleCompleted;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SubscriptionScheduleCreatedEventNotification>> v1SubscriptionScheduleCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SubscriptionScheduleExpiringEventNotification>> v1SubscriptionScheduleExpiring;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SubscriptionSchedulePhaseAddedEventNotification>> v1SubscriptionSchedulePhaseAdded;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SubscriptionSchedulePhaseDefaultTaxRatesChangedEventNotification>> v1SubscriptionSchedulePhaseDefaultTaxRatesChanged;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SubscriptionSchedulePhaseEndDateChangedEventNotification>> v1SubscriptionSchedulePhaseEndDateChanged;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SubscriptionSchedulePhaseRemovedEventNotification>> v1SubscriptionSchedulePhaseRemoved;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SubscriptionSchedulePhaseStartedEventNotification>> v1SubscriptionSchedulePhaseStarted;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SubscriptionSchedulePhaseTrialEndChangedEventNotification>> v1SubscriptionSchedulePhaseTrialEndChanged;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SubscriptionScheduleReleasedEventNotification>> v1SubscriptionScheduleReleased;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SubscriptionScheduleUpdatedEventNotification>> v1SubscriptionScheduleUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1TaxSettingsActiveEventNotification>> v1TaxSettingsActive;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1TaxSettingsPendingEventNotification>> v1TaxSettingsPending;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1TaxSettingsUpdatedEventNotification>> v1TaxSettingsUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1TaxRateActivatedEventNotification>> v1TaxRateActivated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1TaxRateCreatedEventNotification>> v1TaxRateCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1TaxRateDeactivatedEventNotification>> v1TaxRateDeactivated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1TaxRateUpdatedEventNotification>> v1TaxRateUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1TerminalReaderActionFailedEventNotification>> v1TerminalReaderActionFailed;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1TerminalReaderActionSucceededEventNotification>> v1TerminalReaderActionSucceeded;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1TerminalReaderActionUpdatedEventNotification>> v1TerminalReaderActionUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1TestHelpersTestClockAdvancingEventNotification>> v1TestHelpersTestClockAdvancing;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1TestHelpersTestClockCreatedEventNotification>> v1TestHelpersTestClockCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1TestHelpersTestClockDeletedEventNotification>> v1TestHelpersTestClockDeleted;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1TestHelpersTestClockInternalFailureEventNotification>> v1TestHelpersTestClockInternalFailure;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1TestHelpersTestClockReadyEventNotification>> v1TestHelpersTestClockReady;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1TopupCanceledEventNotification>> v1TopupCanceled;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1TopupCreatedEventNotification>> v1TopupCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1TopupFailedEventNotification>> v1TopupFailed;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1TopupReversedEventNotification>> v1TopupReversed;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1TopupSucceededEventNotification>> v1TopupSucceeded;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1TransferCreatedEventNotification>> v1TransferCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1TransferReversedEventNotification>> v1TransferReversed;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1TransferUpdatedEventNotification>> v1TransferUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1TreasuryReceivedDebitFailedEventNotification>> v1TreasuryReceivedDebitFailed;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1TreasuryReceivedDebitSucceededEventNotification>> v1TreasuryReceivedDebitSucceeded;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingContractActivatedEventNotification>> v2BillingContractActivated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingContractCanceledEventNotification>> v2BillingContractCanceled;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingContractCollectionBlockedEventNotification>> v2BillingContractCollectionBlocked;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingContractCollectionCurrentEventNotification>> v2BillingContractCollectionCurrent;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingContractCollectionPastDueEventNotification>> v2BillingContractCollectionPastDue;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingContractCollectionUnpaidEventNotification>> v2BillingContractCollectionUnpaid;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingContractCreatedEventNotification>> v2BillingContractCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingContractEndedEventNotification>> v2BillingContractEnded;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingContractUpdatedEventNotification>> v2BillingContractUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingContractTermCreatedEventNotification>> v2BillingContractTermCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingContractTermDeletedEventNotification>> v2BillingContractTermDeleted;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingContractTermPricingOverrideEndedEventNotification>> v2BillingContractTermPricingOverrideEnded;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingContractTermPricingOverrideStartedEventNotification>> v2BillingContractTermPricingOverrideStarted;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingContractTermRecurringPriceEndedEventNotification>> v2BillingContractTermRecurringPriceEnded;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingContractTermRecurringPriceStartedEventNotification>> v2BillingContractTermRecurringPriceStarted;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingContractTermScheduledFeeServicePeriodEndedEventNotification>> v2BillingContractTermScheduledFeeServicePeriodEnded;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingContractTermScheduledFeeServicePeriodStartedEventNotification>> v2BillingContractTermScheduledFeeServicePeriodStarted;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingContractTermUpdatedEventNotification>> v2BillingContractTermUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingLicenseFeeCreatedEventNotification>> v2BillingLicenseFeeCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingLicenseFeeUpdatedEventNotification>> v2BillingLicenseFeeUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingLicenseFeeVersionCreatedEventNotification>> v2BillingLicenseFeeVersionCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingLicensedItemCreatedEventNotification>> v2BillingLicensedItemCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingLicensedItemUpdatedEventNotification>> v2BillingLicensedItemUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingMeteredItemCreatedEventNotification>> v2BillingMeteredItemCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingMeteredItemUpdatedEventNotification>> v2BillingMeteredItemUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingPricingPlanCreatedEventNotification>> v2BillingPricingPlanCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingPricingPlanUpdatedEventNotification>> v2BillingPricingPlanUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingPricingPlanComponentCreatedEventNotification>> v2BillingPricingPlanComponentCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingPricingPlanComponentUpdatedEventNotification>> v2BillingPricingPlanComponentUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingPricingPlanSubscriptionCollectionAwaitingCustomerActionEventNotification>> v2BillingPricingPlanSubscriptionCollectionAwaitingCustomerAction;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingPricingPlanSubscriptionCollectionCurrentEventNotification>> v2BillingPricingPlanSubscriptionCollectionCurrent;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingPricingPlanSubscriptionCollectionPastDueEventNotification>> v2BillingPricingPlanSubscriptionCollectionPastDue;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingPricingPlanSubscriptionCollectionPausedEventNotification>> v2BillingPricingPlanSubscriptionCollectionPaused;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingPricingPlanSubscriptionCollectionUnpaidEventNotification>> v2BillingPricingPlanSubscriptionCollectionUnpaid;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingPricingPlanSubscriptionServicingActivatedEventNotification>> v2BillingPricingPlanSubscriptionServicingActivated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingPricingPlanSubscriptionServicingCanceledEventNotification>> v2BillingPricingPlanSubscriptionServicingCanceled;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingPricingPlanSubscriptionServicingPausedEventNotification>> v2BillingPricingPlanSubscriptionServicingPaused;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingPricingPlanVersionCreatedEventNotification>> v2BillingPricingPlanVersionCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingRateCardCreatedEventNotification>> v2BillingRateCardCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingRateCardUpdatedEventNotification>> v2BillingRateCardUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingRateCardCustomPricingUnitOverageRateCreatedEventNotification>> v2BillingRateCardCustomPricingUnitOverageRateCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingRateCardRateCreatedEventNotification>> v2BillingRateCardRateCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingRateCardSubscriptionActivatedEventNotification>> v2BillingRateCardSubscriptionActivated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingRateCardSubscriptionCanceledEventNotification>> v2BillingRateCardSubscriptionCanceled;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingRateCardSubscriptionCollectionAwaitingCustomerActionEventNotification>> v2BillingRateCardSubscriptionCollectionAwaitingCustomerAction;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingRateCardSubscriptionCollectionCurrentEventNotification>> v2BillingRateCardSubscriptionCollectionCurrent;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingRateCardSubscriptionCollectionPastDueEventNotification>> v2BillingRateCardSubscriptionCollectionPastDue;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingRateCardSubscriptionCollectionPausedEventNotification>> v2BillingRateCardSubscriptionCollectionPaused;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingRateCardSubscriptionCollectionUnpaidEventNotification>> v2BillingRateCardSubscriptionCollectionUnpaid;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingRateCardSubscriptionServicingActivatedEventNotification>> v2BillingRateCardSubscriptionServicingActivated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingRateCardSubscriptionServicingCanceledEventNotification>> v2BillingRateCardSubscriptionServicingCanceled;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingRateCardSubscriptionServicingPausedEventNotification>> v2BillingRateCardSubscriptionServicingPaused;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingRateCardVersionCreatedEventNotification>> v2BillingRateCardVersionCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CommerceProductCatalogImportsFailedEventNotification>> v2CommerceProductCatalogImportsFailed;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CommerceProductCatalogImportsProcessingEventNotification>> v2CommerceProductCatalogImportsProcessing;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CommerceProductCatalogImportsSucceededEventNotification>> v2CommerceProductCatalogImportsSucceeded;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CommerceProductCatalogImportsSucceededWithErrorsEventNotification>> v2CommerceProductCatalogImportsSucceededWithErrors;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountClosedEventNotification>> v2CoreAccountClosed;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountConnectedEventNotification>> v2CoreAccountConnected;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountCreatedEventNotification>> v2CoreAccountCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountDisconnectedEventNotification>> v2CoreAccountDisconnected;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountUpdatedEventNotification>> v2CoreAccountUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountIncludingConfigurationCardCreatorCapabilityStatusUpdatedEventNotification>> v2CoreAccountIncludingConfigurationCardCreatorCapabilityStatusUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountIncludingConfigurationCardCreatorUpdatedEventNotification>> v2CoreAccountIncludingConfigurationCardCreatorUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountIncludingConfigurationCustomerCapabilityStatusUpdatedEventNotification>> v2CoreAccountIncludingConfigurationCustomerCapabilityStatusUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountIncludingConfigurationCustomerUpdatedEventNotification>> v2CoreAccountIncludingConfigurationCustomerUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountIncludingConfigurationMerchantCapabilityStatusUpdatedEventNotification>> v2CoreAccountIncludingConfigurationMerchantCapabilityStatusUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountIncludingConfigurationMerchantUpdatedEventNotification>> v2CoreAccountIncludingConfigurationMerchantUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountIncludingConfigurationMoneyManagerCapabilityStatusUpdatedEventNotification>> v2CoreAccountIncludingConfigurationMoneyManagerCapabilityStatusUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountIncludingConfigurationMoneyManagerUpdatedEventNotification>> v2CoreAccountIncludingConfigurationMoneyManagerUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountIncludingConfigurationRecipientCapabilityStatusUpdatedEventNotification>> v2CoreAccountIncludingConfigurationRecipientCapabilityStatusUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountIncludingConfigurationRecipientUpdatedEventNotification>> v2CoreAccountIncludingConfigurationRecipientUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountIncludingDefaultsUpdatedEventNotification>> v2CoreAccountIncludingDefaultsUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountIncludingFutureRequirementsUpdatedEventNotification>> v2CoreAccountIncludingFutureRequirementsUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountIncludingIdentityUpdatedEventNotification>> v2CoreAccountIncludingIdentityUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountIncludingRequirementsUpdatedEventNotification>> v2CoreAccountIncludingRequirementsUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountLinkReturnedEventNotification>> v2CoreAccountLinkReturned;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountMergeCreatedEventNotification>> v2CoreAccountMergeCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountMergeFailedEventNotification>> v2CoreAccountMergeFailed;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountMergePendingEventNotification>> v2CoreAccountMergePending;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountMergeRevertedEventNotification>> v2CoreAccountMergeReverted;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountMergeSucceededEventNotification>> v2CoreAccountMergeSucceeded;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountMergeUpdatedEventNotification>> v2CoreAccountMergeUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountPersonCreatedEventNotification>> v2CoreAccountPersonCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountPersonDeletedEventNotification>> v2CoreAccountPersonDeleted;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountPersonUpdatedEventNotification>> v2CoreAccountPersonUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountSignalsFraudulentWebsiteReadyEventNotification>> v2CoreAccountSignalsFraudulentWebsiteReady;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreApprovalRequestApprovedEventNotification>> v2CoreApprovalRequestApproved;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreApprovalRequestCanceledEventNotification>> v2CoreApprovalRequestCanceled;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreApprovalRequestCreatedEventNotification>> v2CoreApprovalRequestCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreApprovalRequestExpiredEventNotification>> v2CoreApprovalRequestExpired;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreApprovalRequestFailedEventNotification>> v2CoreApprovalRequestFailed;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreApprovalRequestRejectedEventNotification>> v2CoreApprovalRequestRejected;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreApprovalRequestSucceededEventNotification>> v2CoreApprovalRequestSucceeded;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreBatchJobBatchFailedEventNotification>> v2CoreBatchJobBatchFailed;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreBatchJobCanceledEventNotification>> v2CoreBatchJobCanceled;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreBatchJobCompletedEventNotification>> v2CoreBatchJobCompleted;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreBatchJobCreatedEventNotification>> v2CoreBatchJobCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreBatchJobReadyForUploadEventNotification>> v2CoreBatchJobReadyForUpload;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreBatchJobTimeoutEventNotification>> v2CoreBatchJobTimeout;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreBatchJobUpdatedEventNotification>> v2CoreBatchJobUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreBatchJobUploadTimeoutEventNotification>> v2CoreBatchJobUploadTimeout;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreBatchJobValidatingEventNotification>> v2CoreBatchJobValidating;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreBatchJobValidationFailedEventNotification>> v2CoreBatchJobValidationFailed;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreClaimableSandboxClaimedEventNotification>> v2CoreClaimableSandboxClaimed;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreClaimableSandboxCreatedEventNotification>> v2CoreClaimableSandboxCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreClaimableSandboxExpiredEventNotification>> v2CoreClaimableSandboxExpired;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreClaimableSandboxExpiringEventNotification>> v2CoreClaimableSandboxExpiring;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreClaimableSandboxUpdatedEventNotification>> v2CoreClaimableSandboxUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreEventDestinationPingEventNotification>> v2CoreEventDestinationPing;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthApiErrorFiringEventNotification>> v2CoreHealthApiErrorFiring;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthApiErrorResolvedEventNotification>> v2CoreHealthApiErrorResolved;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthApiLatencyFiringEventNotification>> v2CoreHealthApiLatencyFiring;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthApiLatencyResolvedEventNotification>> v2CoreHealthApiLatencyResolved;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthAuthorizationRateDropFiringEventNotification>> v2CoreHealthAuthorizationRateDropFiring;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthAuthorizationRateDropResolvedEventNotification>> v2CoreHealthAuthorizationRateDropResolved;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthCustomPaymentMethodAdapterDegradedFiringEventNotification>> v2CoreHealthCustomPaymentMethodAdapterDegradedFiring;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthCustomPaymentMethodAdapterDegradedResolvedEventNotification>> v2CoreHealthCustomPaymentMethodAdapterDegradedResolved;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthElementsErrorFiringEventNotification>> v2CoreHealthElementsErrorFiring;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthElementsErrorResolvedEventNotification>> v2CoreHealthElementsErrorResolved;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthEventGenerationFailureResolvedEventNotification>> v2CoreHealthEventGenerationFailureResolved;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthFraudRateIncreasedEventNotification>> v2CoreHealthFraudRateIncreased;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthInvoiceCountDroppedFiringEventNotification>> v2CoreHealthInvoiceCountDroppedFiring;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthInvoiceCountDroppedResolvedEventNotification>> v2CoreHealthInvoiceCountDroppedResolved;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthIssuingAuthorizationRequestErrorsFiringEventNotification>> v2CoreHealthIssuingAuthorizationRequestErrorsFiring;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthIssuingAuthorizationRequestErrorsResolvedEventNotification>> v2CoreHealthIssuingAuthorizationRequestErrorsResolved;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthIssuingAuthorizationRequestTimeoutFiringEventNotification>> v2CoreHealthIssuingAuthorizationRequestTimeoutFiring;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthIssuingAuthorizationRequestTimeoutResolvedEventNotification>> v2CoreHealthIssuingAuthorizationRequestTimeoutResolved;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthMeterEventSummariesDelayedFiringEventNotification>> v2CoreHealthMeterEventSummariesDelayedFiring;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthMeterEventSummariesDelayedResolvedEventNotification>> v2CoreHealthMeterEventSummariesDelayedResolved;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthMetronomeNotificationLatencyFiringEventNotification>> v2CoreHealthMetronomeNotificationLatencyFiring;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthMetronomeNotificationLatencyResolvedEventNotification>> v2CoreHealthMetronomeNotificationLatencyResolved;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthPaymentMethodErrorFiringEventNotification>> v2CoreHealthPaymentMethodErrorFiring;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthPaymentMethodErrorResolvedEventNotification>> v2CoreHealthPaymentMethodErrorResolved;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthPaymentMethodMaintenanceWindowRescheduledEventNotification>> v2CoreHealthPaymentMethodMaintenanceWindowRescheduled;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthPaymentMethodMaintenanceWindowScheduledEventNotification>> v2CoreHealthPaymentMethodMaintenanceWindowScheduled;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthSepaDebitDelayedFiringEventNotification>> v2CoreHealthSepaDebitDelayedFiring;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthSepaDebitDelayedResolvedEventNotification>> v2CoreHealthSepaDebitDelayedResolved;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthTrafficVolumeDropFiringEventNotification>> v2CoreHealthTrafficVolumeDropFiring;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthTrafficVolumeDropResolvedEventNotification>> v2CoreHealthTrafficVolumeDropResolved;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthWebhookLatencyFiringEventNotification>> v2CoreHealthWebhookLatencyFiring;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthWebhookLatencyResolvedEventNotification>> v2CoreHealthWebhookLatencyResolved;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreVaultNetworkTokenActivatedEventNotification>> v2CoreVaultNetworkTokenActivated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreVaultNetworkTokenAuthorizationRequirementsChangedEventNotification>> v2CoreVaultNetworkTokenAuthorizationRequirementsChanged;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreVaultNetworkTokenDeactivatedEventNotification>> v2CoreVaultNetworkTokenDeactivated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreVaultNetworkTokenDetailsUpdatedEventNotification>> v2CoreVaultNetworkTokenDetailsUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreVaultNetworkTokenSuspendedEventNotification>> v2CoreVaultNetworkTokenSuspended;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreVaultNetworkTokenUnderlyingCardUpdatedEventNotification>> v2CoreVaultNetworkTokenUnderlyingCardUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreVaultOutboundRouteCreatedEventNotification>> v2CoreVaultOutboundRouteCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreVaultOutboundRouteDeletedEventNotification>> v2CoreVaultOutboundRouteDeleted;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreVaultOutboundRouteUpdatedEventNotification>> v2CoreVaultOutboundRouteUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2DataQueryRunCreatedEventNotification>> v2DataQueryRunCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2DataQueryRunFailedEventNotification>> v2DataQueryRunFailed;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2DataQueryRunSucceededEventNotification>> v2DataQueryRunSucceeded;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2DataQueryRunUpdatedEventNotification>> v2DataQueryRunUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2DataReportRunCreatedEventNotification>> v2DataReportRunCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2DataReportRunFailedEventNotification>> v2DataReportRunFailed;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2DataReportRunSucceededEventNotification>> v2DataReportRunSucceeded;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2DataReportRunUpdatedEventNotification>> v2DataReportRunUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2DataReportingQueryRunCreatedEventNotification>> v2DataReportingQueryRunCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2DataReportingQueryRunFailedEventNotification>> v2DataReportingQueryRunFailed;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2DataReportingQueryRunSucceededEventNotification>> v2DataReportingQueryRunSucceeded;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2DataReportingQueryRunUpdatedEventNotification>> v2DataReportingQueryRunUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2ExtendExtensionRunFailedEventNotification>> v2ExtendExtensionRunFailed;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2ExtendObjectDefinitionCreatedEventNotification>> v2ExtendObjectDefinitionCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2ExtendObjectDefinitionVersionCreatedEventNotification>> v2ExtendObjectDefinitionVersionCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2ExtendWorkflowRunFailedEventNotification>> v2ExtendWorkflowRunFailed;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2ExtendWorkflowRunStartedEventNotification>> v2ExtendWorkflowRunStarted;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2ExtendWorkflowRunSucceededEventNotification>> v2ExtendWorkflowRunSucceeded;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2IamApiKeyCreatedEventNotification>> v2IamApiKeyCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2IamApiKeyDefaultSecretRevealedEventNotification>> v2IamApiKeyDefaultSecretRevealed;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2IamApiKeyExpiredEventNotification>> v2IamApiKeyExpired;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2IamApiKeyPermissionsUpdatedEventNotification>> v2IamApiKeyPermissionsUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2IamApiKeyRotatedEventNotification>> v2IamApiKeyRotated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2IamApiKeyUpdatedEventNotification>> v2IamApiKeyUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2IamStripeAccessGrantApprovedEventNotification>> v2IamStripeAccessGrantApproved;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2IamStripeAccessGrantCanceledEventNotification>> v2IamStripeAccessGrantCanceled;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2IamStripeAccessGrantDeniedEventNotification>> v2IamStripeAccessGrantDenied;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2IamStripeAccessGrantRemovedEventNotification>> v2IamStripeAccessGrantRemoved;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2IamStripeAccessGrantRequestedEventNotification>> v2IamStripeAccessGrantRequested;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2IamStripeAccessGrantUpdatedEventNotification>> v2IamStripeAccessGrantUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementAdjustmentCreatedEventNotification>> v2MoneyManagementAdjustmentCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementDebitDisputeFailedEventNotification>> v2MoneyManagementDebitDisputeFailed;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementDebitDisputeSubmittedEventNotification>> v2MoneyManagementDebitDisputeSubmitted;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementDebitDisputeSucceededEventNotification>> v2MoneyManagementDebitDisputeSucceeded;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementDisputeCreatedEventNotification>> v2MoneyManagementDisputeCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementDisputeLostEventNotification>> v2MoneyManagementDisputeLost;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementDisputeUpdatedEventNotification>> v2MoneyManagementDisputeUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementDisputeWonEventNotification>> v2MoneyManagementDisputeWon;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementDisputeAdjustmentCreatedEventNotification>> v2MoneyManagementDisputeAdjustmentCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementEarnedCreditSucceededEventNotification>> v2MoneyManagementEarnedCreditSucceeded;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementFinancialAccountCreatedEventNotification>> v2MoneyManagementFinancialAccountCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementFinancialAccountUpdatedEventNotification>> v2MoneyManagementFinancialAccountUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementFinancialAccountWalletExportCompletedEventNotification>> v2MoneyManagementFinancialAccountWalletExportCompleted;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementFinancialAccountWalletExportPendingEventNotification>> v2MoneyManagementFinancialAccountWalletExportPending;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementFinancialAccountWalletExportReadyEventNotification>> v2MoneyManagementFinancialAccountWalletExportReady;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementFinancialAccountStatementCreatedEventNotification>> v2MoneyManagementFinancialAccountStatementCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementFinancialAccountStatementRestatedEventNotification>> v2MoneyManagementFinancialAccountStatementRestated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementFinancialAddressActivatedEventNotification>> v2MoneyManagementFinancialAddressActivated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementFinancialAddressFailedEventNotification>> v2MoneyManagementFinancialAddressFailed;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementFundingIntentCanceledEventNotification>> v2MoneyManagementFundingIntentCanceled;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementFundingIntentCreatedEventNotification>> v2MoneyManagementFundingIntentCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementFundingIntentProcessingEventNotification>> v2MoneyManagementFundingIntentProcessing;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementFundingIntentRequiresActionEventNotification>> v2MoneyManagementFundingIntentRequiresAction;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementFundingIntentRequiresConfirmationEventNotification>> v2MoneyManagementFundingIntentRequiresConfirmation;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementFundingIntentSucceededEventNotification>> v2MoneyManagementFundingIntentSucceeded;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementFundingIntentUpdatedEventNotification>> v2MoneyManagementFundingIntentUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementFundingIntentValidatingEventNotification>> v2MoneyManagementFundingIntentValidating;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementInboundFundingAvailableEventNotification>> v2MoneyManagementInboundFundingAvailable;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementInboundFundingCheckFailedEventNotification>> v2MoneyManagementInboundFundingCheckFailed;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementInboundFundingCheckProcessingEventNotification>> v2MoneyManagementInboundFundingCheckProcessing;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementInboundFundingCheckQueuedEventNotification>> v2MoneyManagementInboundFundingCheckQueued;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementInboundFundingCheckReturnedEventNotification>> v2MoneyManagementInboundFundingCheckReturned;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementInboundFundingCheckSucceededEventNotification>> v2MoneyManagementInboundFundingCheckSucceeded;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementInboundFundingCreatedEventNotification>> v2MoneyManagementInboundFundingCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementInboundFundingUpdatedEventNotification>> v2MoneyManagementInboundFundingUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementInboundTransferAvailableEventNotification>> v2MoneyManagementInboundTransferAvailable;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementInboundTransferBankDebitFailedEventNotification>> v2MoneyManagementInboundTransferBankDebitFailed;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementInboundTransferBankDebitProcessingEventNotification>> v2MoneyManagementInboundTransferBankDebitProcessing;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementInboundTransferBankDebitQueuedEventNotification>> v2MoneyManagementInboundTransferBankDebitQueued;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementInboundTransferBankDebitReturnedEventNotification>> v2MoneyManagementInboundTransferBankDebitReturned;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementInboundTransferBankDebitSucceededEventNotification>> v2MoneyManagementInboundTransferBankDebitSucceeded;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementInboundTransferMandateActivatedEventNotification>> v2MoneyManagementInboundTransferMandateActivated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementInboundTransferMandateCreatedEventNotification>> v2MoneyManagementInboundTransferMandateCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementInboundTransferMandateExpiredEventNotification>> v2MoneyManagementInboundTransferMandateExpired;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementInboundTransferMandateRefusedEventNotification>> v2MoneyManagementInboundTransferMandateRefused;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementInboundTransferMandateRevokedEventNotification>> v2MoneyManagementInboundTransferMandateRevoked;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementOutboundPaymentCanceledEventNotification>> v2MoneyManagementOutboundPaymentCanceled;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementOutboundPaymentCreatedEventNotification>> v2MoneyManagementOutboundPaymentCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementOutboundPaymentFailedEventNotification>> v2MoneyManagementOutboundPaymentFailed;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementOutboundPaymentPostedEventNotification>> v2MoneyManagementOutboundPaymentPosted;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementOutboundPaymentReturnedEventNotification>> v2MoneyManagementOutboundPaymentReturned;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementOutboundPaymentUnderReviewEventNotification>> v2MoneyManagementOutboundPaymentUnderReview;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementOutboundPaymentUpdatedEventNotification>> v2MoneyManagementOutboundPaymentUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementOutboundTransferCanceledEventNotification>> v2MoneyManagementOutboundTransferCanceled;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementOutboundTransferCreatedEventNotification>> v2MoneyManagementOutboundTransferCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementOutboundTransferFailedEventNotification>> v2MoneyManagementOutboundTransferFailed;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementOutboundTransferPostedEventNotification>> v2MoneyManagementOutboundTransferPosted;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementOutboundTransferReturnedEventNotification>> v2MoneyManagementOutboundTransferReturned;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementOutboundTransferUnderReviewEventNotification>> v2MoneyManagementOutboundTransferUnderReview;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementOutboundTransferUpdatedEventNotification>> v2MoneyManagementOutboundTransferUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementPayoutIntentCanceledEventNotification>> v2MoneyManagementPayoutIntentCanceled;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementPayoutIntentCreatedEventNotification>> v2MoneyManagementPayoutIntentCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementPayoutIntentPendingEventNotification>> v2MoneyManagementPayoutIntentPending;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementPayoutIntentPostedEventNotification>> v2MoneyManagementPayoutIntentPosted;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementPayoutIntentProcessingEventNotification>> v2MoneyManagementPayoutIntentProcessing;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementPayoutIntentRequiresActionEventNotification>> v2MoneyManagementPayoutIntentRequiresAction;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementPayoutIntentUpdatedEventNotification>> v2MoneyManagementPayoutIntentUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementPayoutMethodCreatedEventNotification>> v2MoneyManagementPayoutMethodCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementPayoutMethodUpdatedEventNotification>> v2MoneyManagementPayoutMethodUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementReceivedCreditAvailableEventNotification>> v2MoneyManagementReceivedCreditAvailable;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementReceivedCreditFailedEventNotification>> v2MoneyManagementReceivedCreditFailed;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementReceivedCreditReturnedEventNotification>> v2MoneyManagementReceivedCreditReturned;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementReceivedCreditSucceededEventNotification>> v2MoneyManagementReceivedCreditSucceeded;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementReceivedDebitCanceledEventNotification>> v2MoneyManagementReceivedDebitCanceled;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementReceivedDebitCreatedEventNotification>> v2MoneyManagementReceivedDebitCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementReceivedDebitFailedEventNotification>> v2MoneyManagementReceivedDebitFailed;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementReceivedDebitPendingEventNotification>> v2MoneyManagementReceivedDebitPending;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementReceivedDebitScheduledEventNotification>> v2MoneyManagementReceivedDebitScheduled;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementReceivedDebitSucceededEventNotification>> v2MoneyManagementReceivedDebitSucceeded;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementReceivedDebitUpdatedEventNotification>> v2MoneyManagementReceivedDebitUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementReceivedDebitMandateCanceledEventNotification>> v2MoneyManagementReceivedDebitMandateCanceled;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementReceivedDebitMandateCreatedEventNotification>> v2MoneyManagementReceivedDebitMandateCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementReceivedDebitMandateExpiredEventNotification>> v2MoneyManagementReceivedDebitMandateExpired;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementReceivedDebitMandatePendingCancellationEventNotification>> v2MoneyManagementReceivedDebitMandatePendingCancellation;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementReceivedDebitMandateUpdatedEventNotification>> v2MoneyManagementReceivedDebitMandateUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementRecipientVerificationCreatedEventNotification>> v2MoneyManagementRecipientVerificationCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementRecipientVerificationUpdatedEventNotification>> v2MoneyManagementRecipientVerificationUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementRewardProgramRewardEarnedEventNotification>> v2MoneyManagementRewardProgramRewardEarned;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementRewardProgramRewardReversedEventNotification>> v2MoneyManagementRewardProgramRewardReversed;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementSpendingMandateCanceledEventNotification>> v2MoneyManagementSpendingMandateCanceled;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementSpendingMandateCreatedEventNotification>> v2MoneyManagementSpendingMandateCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementSpendingMandateExpiredEventNotification>> v2MoneyManagementSpendingMandateExpired;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementSpendingMandatePendingCancellationEventNotification>> v2MoneyManagementSpendingMandatePendingCancellation;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementSpendingMandateUpdatedEventNotification>> v2MoneyManagementSpendingMandateUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementTransactionCreatedEventNotification>> v2MoneyManagementTransactionCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementTransactionUpdatedEventNotification>> v2MoneyManagementTransactionUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2OrchestratedCommerceAgreementConfirmedEventNotification>> v2OrchestratedCommerceAgreementConfirmed;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2OrchestratedCommerceAgreementCreatedEventNotification>> v2OrchestratedCommerceAgreementCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2OrchestratedCommerceAgreementPartiallyConfirmedEventNotification>> v2OrchestratedCommerceAgreementPartiallyConfirmed;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2OrchestratedCommerceAgreementTerminatedEventNotification>> v2OrchestratedCommerceAgreementTerminated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2PaymentsOffSessionPaymentAttemptFailedEventNotification>> v2PaymentsOffSessionPaymentAttemptFailed;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2PaymentsOffSessionPaymentAttemptStartedEventNotification>> v2PaymentsOffSessionPaymentAttemptStarted;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2PaymentsOffSessionPaymentCanceledEventNotification>> v2PaymentsOffSessionPaymentCanceled;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2PaymentsOffSessionPaymentCreatedEventNotification>> v2PaymentsOffSessionPaymentCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2PaymentsOffSessionPaymentFailedEventNotification>> v2PaymentsOffSessionPaymentFailed;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2PaymentsOffSessionPaymentPausedEventNotification>> v2PaymentsOffSessionPaymentPaused;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2PaymentsOffSessionPaymentResumedEventNotification>> v2PaymentsOffSessionPaymentResumed;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2PaymentsOffSessionPaymentSucceededEventNotification>> v2PaymentsOffSessionPaymentSucceeded;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2PaymentsSettlementAllocationIntentCanceledEventNotification>> v2PaymentsSettlementAllocationIntentCanceled;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2PaymentsSettlementAllocationIntentCreatedEventNotification>> v2PaymentsSettlementAllocationIntentCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2PaymentsSettlementAllocationIntentErroredEventNotification>> v2PaymentsSettlementAllocationIntentErrored;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2PaymentsSettlementAllocationIntentFundsNotReceivedEventNotification>> v2PaymentsSettlementAllocationIntentFundsNotReceived;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2PaymentsSettlementAllocationIntentMatchedEventNotification>> v2PaymentsSettlementAllocationIntentMatched;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2PaymentsSettlementAllocationIntentNotFoundEventNotification>> v2PaymentsSettlementAllocationIntentNotFound;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2PaymentsSettlementAllocationIntentSettledEventNotification>> v2PaymentsSettlementAllocationIntentSettled;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2PaymentsSettlementAllocationIntentSubmittedEventNotification>> v2PaymentsSettlementAllocationIntentSubmitted;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2PaymentsSettlementAllocationIntentSplitCanceledEventNotification>> v2PaymentsSettlementAllocationIntentSplitCanceled;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2PaymentsSettlementAllocationIntentSplitCreatedEventNotification>> v2PaymentsSettlementAllocationIntentSplitCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2PaymentsSettlementAllocationIntentSplitSettledEventNotification>> v2PaymentsSettlementAllocationIntentSplitSettled;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2ReportingReportRunCreatedEventNotification>> v2ReportingReportRunCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2ReportingReportRunFailedEventNotification>> v2ReportingReportRunFailed;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2ReportingReportRunSucceededEventNotification>> v2ReportingReportRunSucceeded;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2ReportingReportRunUpdatedEventNotification>> v2ReportingReportRunUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2RiskEvaluationOutcomeDelinquencyReadyEventNotification>> v2RiskEvaluationOutcomeDelinquencyReady;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2SignalsAccountEvaluationCompleteEventNotification>> v2SignalsAccountEvaluationComplete;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2SignalsAccountSignalCustomerRiskReadyEventNotification>> v2SignalsAccountSignalCustomerRiskReady;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2SignalsAccountSignalFraudulentMerchantReadyEventNotification>> v2SignalsAccountSignalFraudulentMerchantReady;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2SignalsAccountSignalFraudulentWebsiteReadyEventNotification>> v2SignalsAccountSignalFraudulentWebsiteReady;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2SignalsAccountSignalMerchantDelinquencyReadyEventNotification>> v2SignalsAccountSignalMerchantDelinquencyReady;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2SignalsAccountSignalPaymentDelinquencyExposureReadyEventNotification>> v2SignalsAccountSignalPaymentDelinquencyExposureReady;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2SignalsPaymentRetryEvaluationCanceledEventNotification>> v2SignalsPaymentRetryEvaluationCanceled;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2SignalsPaymentRetryEvaluationCompletedEventNotification>> v2SignalsPaymentRetryEvaluationCompleted;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2SignalsPaymentRetryEvaluationCreatedEventNotification>> v2SignalsPaymentRetryEvaluationCreated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2SignalsPaymentRetryEvaluationExpiredEventNotification>> v2SignalsPaymentRetryEvaluationExpired;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2SignalsPaymentRetryEvaluationUpdatedEventNotification>> v2SignalsPaymentRetryEvaluationUpdated;
        private EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2SignalsPaymentRetryEvaluationsRetryRecommendedEventNotification>> v2SignalsPaymentRetryEvaluationsRetryRecommended;

        // private-event-handlers: The end of the section generated from our OpenAPI spec
        private EventHandler<StripePreHandleEventNotificationEventArgs> preHandleCallback;

        /// <summary>
        /// Initializes a new instance of the <see cref="StripeEventNotificationHandlerBase"/> class.
        /// </summary>
        /// <param name="client">The StripeClient instance to use for parsing and API requests.</param>
        /// <param name="fallbackCallback">The function to call when handing an event for whom there's no callback registered.</param>
        internal StripeEventNotificationHandlerBase(StripeClient client, Action<object, StripeUnhandledEventNotificationEventArgs> fallbackCallback)
        {
            if (client == null)
            {
                throw new ArgumentNullException(nameof(client));
            }

            this.client = client;

            this.FallbackCallback += new EventHandler<StripeUnhandledEventNotificationEventArgs>(fallbackCallback);

            // Fail fast if this client can't back a context-scoped client later (see
            // DispatchEventWithContext/StripeClient.WithStripeContext), rather than only
            // discovering it on first dispatch.
            if (!(client.Requestor is LiveApiRequestor))
            {
                throw new InvalidOperationException("StripeEventNotificationHandler requires a StripeClient with a LiveApiRequestor.");
            }
        }

        private event EventHandler<StripeUnhandledEventNotificationEventArgs> FallbackCallback;

        // public facing EventHandler
        // public-event-handlers: The beginning of the section generated from our OpenAPI spec
        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1AccountApplicationAuthorizedEventNotification>> V1AccountApplicationAuthorized
        {
            add { this.AddEventHandler(ref this.v1AccountApplicationAuthorized, value, "v1.account.application.authorized"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1AccountApplicationDeauthorizedEventNotification>> V1AccountApplicationDeauthorized
        {
            add { this.AddEventHandler(ref this.v1AccountApplicationDeauthorized, value, "v1.account.application.deauthorized"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1AccountBusinessTypeChangedEventNotification>> V1AccountBusinessTypeChanged
        {
            add { this.AddEventHandler(ref this.v1AccountBusinessTypeChanged, value, "v1.account.business_type_changed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1AccountDetailsSubmittedEventNotification>> V1AccountDetailsSubmitted
        {
            add { this.AddEventHandler(ref this.v1AccountDetailsSubmitted, value, "v1.account.details_submitted"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1AccountExternalAccountCreatedEventNotification>> V1AccountExternalAccountCreated
        {
            add { this.AddEventHandler(ref this.v1AccountExternalAccountCreated, value, "v1.account.external_account.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1AccountExternalAccountDefaultForCurrencyChangedEventNotification>> V1AccountExternalAccountDefaultForCurrencyChanged
        {
            add { this.AddEventHandler(ref this.v1AccountExternalAccountDefaultForCurrencyChanged, value, "v1.account.external_account.default_for_currency_changed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1AccountExternalAccountDeletedEventNotification>> V1AccountExternalAccountDeleted
        {
            add { this.AddEventHandler(ref this.v1AccountExternalAccountDeleted, value, "v1.account.external_account.deleted"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1AccountExternalAccountErroredEventNotification>> V1AccountExternalAccountErrored
        {
            add { this.AddEventHandler(ref this.v1AccountExternalAccountErrored, value, "v1.account.external_account.errored"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1AccountExternalAccountPayoutMethodAddedEventNotification>> V1AccountExternalAccountPayoutMethodAdded
        {
            add { this.AddEventHandler(ref this.v1AccountExternalAccountPayoutMethodAdded, value, "v1.account.external_account.payout_method_added"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1AccountExternalAccountPayoutMethodRemovedEventNotification>> V1AccountExternalAccountPayoutMethodRemoved
        {
            add { this.AddEventHandler(ref this.v1AccountExternalAccountPayoutMethodRemoved, value, "v1.account.external_account.payout_method_removed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1AccountExternalAccountTokenizedAccountNumberDeactivatedEventNotification>> V1AccountExternalAccountTokenizedAccountNumberDeactivated
        {
            add { this.AddEventHandler(ref this.v1AccountExternalAccountTokenizedAccountNumberDeactivated, value, "v1.account.external_account.tokenized_account_number_deactivated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1AccountExternalAccountUpdatedEventNotification>> V1AccountExternalAccountUpdated
        {
            add { this.AddEventHandler(ref this.v1AccountExternalAccountUpdated, value, "v1.account.external_account.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1AccountExternalAccountVerificationFailedEventNotification>> V1AccountExternalAccountVerificationFailed
        {
            add { this.AddEventHandler(ref this.v1AccountExternalAccountVerificationFailed, value, "v1.account.external_account.verification_failed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1AccountRequirementsChangedEventNotification>> V1AccountRequirementsChanged
        {
            add { this.AddEventHandler(ref this.v1AccountRequirementsChanged, value, "v1.account.requirements_changed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1AccountTosAcceptanceChangedEventNotification>> V1AccountTosAcceptanceChanged
        {
            add { this.AddEventHandler(ref this.v1AccountTosAcceptanceChanged, value, "v1.account.tos_acceptance_changed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1AccountUpdatedEventNotification>> V1AccountUpdated
        {
            add { this.AddEventHandler(ref this.v1AccountUpdated, value, "v1.account.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1AccountSignalsIncludingDelinquencyCreatedEventNotification>> V1AccountSignalsIncludingDelinquencyCreated
        {
            add { this.AddEventHandler(ref this.v1AccountSignalsIncludingDelinquencyCreated, value, "v1.account_signals[delinquency].created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ApplicationFeeCreatedEventNotification>> V1ApplicationFeeCreated
        {
            add { this.AddEventHandler(ref this.v1ApplicationFeeCreated, value, "v1.application_fee.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ApplicationFeeRefundUpdatedEventNotification>> V1ApplicationFeeRefundUpdated
        {
            add { this.AddEventHandler(ref this.v1ApplicationFeeRefundUpdated, value, "v1.application_fee.refund.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ApplicationFeeRefundedEventNotification>> V1ApplicationFeeRefunded
        {
            add { this.AddEventHandler(ref this.v1ApplicationFeeRefunded, value, "v1.application_fee.refunded"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1BalanceAvailableEventNotification>> V1BalanceAvailable
        {
            add { this.AddEventHandler(ref this.v1BalanceAvailable, value, "v1.balance.available"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1BalanceSettingsUpdatedEventNotification>> V1BalanceSettingsUpdated
        {
            add { this.AddEventHandler(ref this.v1BalanceSettingsUpdated, value, "v1.balance_settings.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1BillingAlertTriggeredEventNotification>> V1BillingAlertTriggered
        {
            add { this.AddEventHandler(ref this.v1BillingAlertTriggered, value, "v1.billing.alert.triggered"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1BillingCreditBalanceTransactionCreatedEventNotification>> V1BillingCreditBalanceTransactionCreated
        {
            add { this.AddEventHandler(ref this.v1BillingCreditBalanceTransactionCreated, value, "v1.billing.credit_balance_transaction.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1BillingCreditGrantCreatedEventNotification>> V1BillingCreditGrantCreated
        {
            add { this.AddEventHandler(ref this.v1BillingCreditGrantCreated, value, "v1.billing.credit_grant.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1BillingCreditGrantExpiresAtChangedEventNotification>> V1BillingCreditGrantExpiresAtChanged
        {
            add { this.AddEventHandler(ref this.v1BillingCreditGrantExpiresAtChanged, value, "v1.billing.credit_grant.expires_at_changed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1BillingCreditGrantUpdatedEventNotification>> V1BillingCreditGrantUpdated
        {
            add { this.AddEventHandler(ref this.v1BillingCreditGrantUpdated, value, "v1.billing.credit_grant.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1BillingCreditGrantVoidedEventNotification>> V1BillingCreditGrantVoided
        {
            add { this.AddEventHandler(ref this.v1BillingCreditGrantVoided, value, "v1.billing.credit_grant.voided"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1BillingMeterCreatedEventNotification>> V1BillingMeterCreated
        {
            add { this.AddEventHandler(ref this.v1BillingMeterCreated, value, "v1.billing.meter.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1BillingMeterDeactivatedEventNotification>> V1BillingMeterDeactivated
        {
            add { this.AddEventHandler(ref this.v1BillingMeterDeactivated, value, "v1.billing.meter.deactivated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1BillingMeterErrorReportTriggeredEventNotification>> V1BillingMeterErrorReportTriggered
        {
            add { this.AddEventHandler(ref this.v1BillingMeterErrorReportTriggered, value, "v1.billing.meter.error_report_triggered"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1BillingMeterNoMeterFoundEventNotification>> V1BillingMeterNoMeterFound
        {
            add { this.AddEventHandler(ref this.v1BillingMeterNoMeterFound, value, "v1.billing.meter.no_meter_found"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1BillingMeterReactivatedEventNotification>> V1BillingMeterReactivated
        {
            add { this.AddEventHandler(ref this.v1BillingMeterReactivated, value, "v1.billing.meter.reactivated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1BillingMeterUpdatedEventNotification>> V1BillingMeterUpdated
        {
            add { this.AddEventHandler(ref this.v1BillingMeterUpdated, value, "v1.billing.meter.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1BillingPortalConfigurationCreatedEventNotification>> V1BillingPortalConfigurationCreated
        {
            add { this.AddEventHandler(ref this.v1BillingPortalConfigurationCreated, value, "v1.billing_portal.configuration.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1BillingPortalConfigurationDeactivatedEventNotification>> V1BillingPortalConfigurationDeactivated
        {
            add { this.AddEventHandler(ref this.v1BillingPortalConfigurationDeactivated, value, "v1.billing_portal.configuration.deactivated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1BillingPortalConfigurationFeaturesChangedEventNotification>> V1BillingPortalConfigurationFeaturesChanged
        {
            add { this.AddEventHandler(ref this.v1BillingPortalConfigurationFeaturesChanged, value, "v1.billing_portal.configuration.features_changed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1BillingPortalConfigurationReactivatedEventNotification>> V1BillingPortalConfigurationReactivated
        {
            add { this.AddEventHandler(ref this.v1BillingPortalConfigurationReactivated, value, "v1.billing_portal.configuration.reactivated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1BillingPortalConfigurationUpdatedEventNotification>> V1BillingPortalConfigurationUpdated
        {
            add { this.AddEventHandler(ref this.v1BillingPortalConfigurationUpdated, value, "v1.billing_portal.configuration.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1BillingPortalSessionCreatedEventNotification>> V1BillingPortalSessionCreated
        {
            add { this.AddEventHandler(ref this.v1BillingPortalSessionCreated, value, "v1.billing_portal.session.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CapabilityActiveEventNotification>> V1CapabilityActive
        {
            add { this.AddEventHandler(ref this.v1CapabilityActive, value, "v1.capability.active"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CapabilityInactiveEventNotification>> V1CapabilityInactive
        {
            add { this.AddEventHandler(ref this.v1CapabilityInactive, value, "v1.capability.inactive"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CapabilityRequirementsChangedEventNotification>> V1CapabilityRequirementsChanged
        {
            add { this.AddEventHandler(ref this.v1CapabilityRequirementsChanged, value, "v1.capability.requirements_changed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CapabilityUnrequestedEventNotification>> V1CapabilityUnrequested
        {
            add { this.AddEventHandler(ref this.v1CapabilityUnrequested, value, "v1.capability.unrequested"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CapabilityUpdatedEventNotification>> V1CapabilityUpdated
        {
            add { this.AddEventHandler(ref this.v1CapabilityUpdated, value, "v1.capability.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CashBalanceFundsAvailableEventNotification>> V1CashBalanceFundsAvailable
        {
            add { this.AddEventHandler(ref this.v1CashBalanceFundsAvailable, value, "v1.cash_balance.funds_available"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ChargeBalanceTransactionCreatedEventNotification>> V1ChargeBalanceTransactionCreated
        {
            add { this.AddEventHandler(ref this.v1ChargeBalanceTransactionCreated, value, "v1.charge.balance_transaction_created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ChargeCapturedEventNotification>> V1ChargeCaptured
        {
            add { this.AddEventHandler(ref this.v1ChargeCaptured, value, "v1.charge.captured"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ChargeDisputeAppealNeedsResponseEventNotification>> V1ChargeDisputeAppealNeedsResponse
        {
            add { this.AddEventHandler(ref this.v1ChargeDisputeAppealNeedsResponse, value, "v1.charge.dispute.appeal_needs_response"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ChargeDisputeAppealUnderReviewEventNotification>> V1ChargeDisputeAppealUnderReview
        {
            add { this.AddEventHandler(ref this.v1ChargeDisputeAppealUnderReview, value, "v1.charge.dispute.appeal_under_review"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ChargeDisputeClosedEventNotification>> V1ChargeDisputeClosed
        {
            add { this.AddEventHandler(ref this.v1ChargeDisputeClosed, value, "v1.charge.dispute.closed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ChargeDisputeCreatedEventNotification>> V1ChargeDisputeCreated
        {
            add { this.AddEventHandler(ref this.v1ChargeDisputeCreated, value, "v1.charge.dispute.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ChargeDisputeEnhancedEligibilityChangedEventNotification>> V1ChargeDisputeEnhancedEligibilityChanged
        {
            add { this.AddEventHandler(ref this.v1ChargeDisputeEnhancedEligibilityChanged, value, "v1.charge.dispute.enhanced_eligibility_changed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ChargeDisputeEvidenceDueByChangedEventNotification>> V1ChargeDisputeEvidenceDueByChanged
        {
            add { this.AddEventHandler(ref this.v1ChargeDisputeEvidenceDueByChanged, value, "v1.charge.dispute.evidence_due_by_changed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ChargeDisputeFundsReinstatedEventNotification>> V1ChargeDisputeFundsReinstated
        {
            add { this.AddEventHandler(ref this.v1ChargeDisputeFundsReinstated, value, "v1.charge.dispute.funds_reinstated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ChargeDisputeFundsWithdrawnEventNotification>> V1ChargeDisputeFundsWithdrawn
        {
            add { this.AddEventHandler(ref this.v1ChargeDisputeFundsWithdrawn, value, "v1.charge.dispute.funds_withdrawn"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ChargeDisputeLostEventNotification>> V1ChargeDisputeLost
        {
            add { this.AddEventHandler(ref this.v1ChargeDisputeLost, value, "v1.charge.dispute.lost"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ChargeDisputeNeedsResponseEventNotification>> V1ChargeDisputeNeedsResponse
        {
            add { this.AddEventHandler(ref this.v1ChargeDisputeNeedsResponse, value, "v1.charge.dispute.needs_response"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ChargeDisputePreventedEventNotification>> V1ChargeDisputePrevented
        {
            add { this.AddEventHandler(ref this.v1ChargeDisputePrevented, value, "v1.charge.dispute.prevented"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ChargeDisputeSmartDisputesAvailableEventNotification>> V1ChargeDisputeSmartDisputesAvailable
        {
            add { this.AddEventHandler(ref this.v1ChargeDisputeSmartDisputesAvailable, value, "v1.charge.dispute.smart_disputes_available"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ChargeDisputeSmartDisputesRequiresEvidenceEventNotification>> V1ChargeDisputeSmartDisputesRequiresEvidence
        {
            add { this.AddEventHandler(ref this.v1ChargeDisputeSmartDisputesRequiresEvidence, value, "v1.charge.dispute.smart_disputes_requires_evidence"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ChargeDisputeSmartDisputesUnavailableEventNotification>> V1ChargeDisputeSmartDisputesUnavailable
        {
            add { this.AddEventHandler(ref this.v1ChargeDisputeSmartDisputesUnavailable, value, "v1.charge.dispute.smart_disputes_unavailable"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ChargeDisputeUnderReviewEventNotification>> V1ChargeDisputeUnderReview
        {
            add { this.AddEventHandler(ref this.v1ChargeDisputeUnderReview, value, "v1.charge.dispute.under_review"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ChargeDisputeUpdatedEventNotification>> V1ChargeDisputeUpdated
        {
            add { this.AddEventHandler(ref this.v1ChargeDisputeUpdated, value, "v1.charge.dispute.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ChargeDisputeWarningClosedEventNotification>> V1ChargeDisputeWarningClosed
        {
            add { this.AddEventHandler(ref this.v1ChargeDisputeWarningClosed, value, "v1.charge.dispute.warning_closed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ChargeDisputeWarningNeedsResponseEventNotification>> V1ChargeDisputeWarningNeedsResponse
        {
            add { this.AddEventHandler(ref this.v1ChargeDisputeWarningNeedsResponse, value, "v1.charge.dispute.warning_needs_response"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ChargeDisputeWarningUnderReviewEventNotification>> V1ChargeDisputeWarningUnderReview
        {
            add { this.AddEventHandler(ref this.v1ChargeDisputeWarningUnderReview, value, "v1.charge.dispute.warning_under_review"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ChargeDisputeWonEventNotification>> V1ChargeDisputeWon
        {
            add { this.AddEventHandler(ref this.v1ChargeDisputeWon, value, "v1.charge.dispute.won"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ChargeDisputedEventNotification>> V1ChargeDisputed
        {
            add { this.AddEventHandler(ref this.v1ChargeDisputed, value, "v1.charge.disputed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ChargeExpiredEventNotification>> V1ChargeExpired
        {
            add { this.AddEventHandler(ref this.v1ChargeExpired, value, "v1.charge.expired"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ChargeFailedEventNotification>> V1ChargeFailed
        {
            add { this.AddEventHandler(ref this.v1ChargeFailed, value, "v1.charge.failed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ChargeFraudDetailsUpdatedEventNotification>> V1ChargeFraudDetailsUpdated
        {
            add { this.AddEventHandler(ref this.v1ChargeFraudDetailsUpdated, value, "v1.charge.fraud_details_updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ChargePendingEventNotification>> V1ChargePending
        {
            add { this.AddEventHandler(ref this.v1ChargePending, value, "v1.charge.pending"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ChargeReauthorizationFailedEventNotification>> V1ChargeReauthorizationFailed
        {
            add { this.AddEventHandler(ref this.v1ChargeReauthorizationFailed, value, "v1.charge.reauthorization_failed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ChargeReauthorizationSucceededEventNotification>> V1ChargeReauthorizationSucceeded
        {
            add { this.AddEventHandler(ref this.v1ChargeReauthorizationSucceeded, value, "v1.charge.reauthorization_succeeded"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ChargeRefundUpdatedEventNotification>> V1ChargeRefundUpdated
        {
            add { this.AddEventHandler(ref this.v1ChargeRefundUpdated, value, "v1.charge.refund.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ChargeRefundedEventNotification>> V1ChargeRefunded
        {
            add { this.AddEventHandler(ref this.v1ChargeRefunded, value, "v1.charge.refunded"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ChargeSucceededEventNotification>> V1ChargeSucceeded
        {
            add { this.AddEventHandler(ref this.v1ChargeSucceeded, value, "v1.charge.succeeded"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ChargeUpdatedEventNotification>> V1ChargeUpdated
        {
            add { this.AddEventHandler(ref this.v1ChargeUpdated, value, "v1.charge.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CheckoutSessionAsyncPaymentFailedEventNotification>> V1CheckoutSessionAsyncPaymentFailed
        {
            add { this.AddEventHandler(ref this.v1CheckoutSessionAsyncPaymentFailed, value, "v1.checkout.session.async_payment_failed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CheckoutSessionAsyncPaymentSucceededEventNotification>> V1CheckoutSessionAsyncPaymentSucceeded
        {
            add { this.AddEventHandler(ref this.v1CheckoutSessionAsyncPaymentSucceeded, value, "v1.checkout.session.async_payment_succeeded"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CheckoutSessionCompletedEventNotification>> V1CheckoutSessionCompleted
        {
            add { this.AddEventHandler(ref this.v1CheckoutSessionCompleted, value, "v1.checkout.session.completed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CheckoutSessionCreatedEventNotification>> V1CheckoutSessionCreated
        {
            add { this.AddEventHandler(ref this.v1CheckoutSessionCreated, value, "v1.checkout.session.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CheckoutSessionExpiredEventNotification>> V1CheckoutSessionExpired
        {
            add { this.AddEventHandler(ref this.v1CheckoutSessionExpired, value, "v1.checkout.session.expired"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ClimateOrderCanceledEventNotification>> V1ClimateOrderCanceled
        {
            add { this.AddEventHandler(ref this.v1ClimateOrderCanceled, value, "v1.climate.order.canceled"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ClimateOrderCreatedEventNotification>> V1ClimateOrderCreated
        {
            add { this.AddEventHandler(ref this.v1ClimateOrderCreated, value, "v1.climate.order.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ClimateOrderDelayedEventNotification>> V1ClimateOrderDelayed
        {
            add { this.AddEventHandler(ref this.v1ClimateOrderDelayed, value, "v1.climate.order.delayed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ClimateOrderDeliveredEventNotification>> V1ClimateOrderDelivered
        {
            add { this.AddEventHandler(ref this.v1ClimateOrderDelivered, value, "v1.climate.order.delivered"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ClimateOrderProductSubstitutedEventNotification>> V1ClimateOrderProductSubstituted
        {
            add { this.AddEventHandler(ref this.v1ClimateOrderProductSubstituted, value, "v1.climate.order.product_substituted"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ClimateProductCreatedEventNotification>> V1ClimateProductCreated
        {
            add { this.AddEventHandler(ref this.v1ClimateProductCreated, value, "v1.climate.product.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ClimateProductPricingUpdatedEventNotification>> V1ClimateProductPricingUpdated
        {
            add { this.AddEventHandler(ref this.v1ClimateProductPricingUpdated, value, "v1.climate.product.pricing_updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CouponCreatedEventNotification>> V1CouponCreated
        {
            add { this.AddEventHandler(ref this.v1CouponCreated, value, "v1.coupon.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CouponDeletedEventNotification>> V1CouponDeleted
        {
            add { this.AddEventHandler(ref this.v1CouponDeleted, value, "v1.coupon.deleted"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CouponUpdatedEventNotification>> V1CouponUpdated
        {
            add { this.AddEventHandler(ref this.v1CouponUpdated, value, "v1.coupon.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CreditNoteCreatedEventNotification>> V1CreditNoteCreated
        {
            add { this.AddEventHandler(ref this.v1CreditNoteCreated, value, "v1.credit_note.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CreditNoteUpdatedEventNotification>> V1CreditNoteUpdated
        {
            add { this.AddEventHandler(ref this.v1CreditNoteUpdated, value, "v1.credit_note.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CreditNoteVoidedEventNotification>> V1CreditNoteVoided
        {
            add { this.AddEventHandler(ref this.v1CreditNoteVoided, value, "v1.credit_note.voided"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerAddressChangedEventNotification>> V1CustomerAddressChanged
        {
            add { this.AddEventHandler(ref this.v1CustomerAddressChanged, value, "v1.customer.address_changed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerCreatedEventNotification>> V1CustomerCreated
        {
            add { this.AddEventHandler(ref this.v1CustomerCreated, value, "v1.customer.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerDefaultSourceChangedEventNotification>> V1CustomerDefaultSourceChanged
        {
            add { this.AddEventHandler(ref this.v1CustomerDefaultSourceChanged, value, "v1.customer.default_source_changed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerDeletedEventNotification>> V1CustomerDeleted
        {
            add { this.AddEventHandler(ref this.v1CustomerDeleted, value, "v1.customer.deleted"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerDelinquentEventNotification>> V1CustomerDelinquent
        {
            add { this.AddEventHandler(ref this.v1CustomerDelinquent, value, "v1.customer.delinquent"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerDiscountSourceChangedEventNotification>> V1CustomerDiscountSourceChanged
        {
            add { this.AddEventHandler(ref this.v1CustomerDiscountSourceChanged, value, "v1.customer.discount.source_changed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerInvoiceSettingsChangedEventNotification>> V1CustomerInvoiceSettingsChanged
        {
            add { this.AddEventHandler(ref this.v1CustomerInvoiceSettingsChanged, value, "v1.customer.invoice_settings_changed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerNoLongerDelinquentEventNotification>> V1CustomerNoLongerDelinquent
        {
            add { this.AddEventHandler(ref this.v1CustomerNoLongerDelinquent, value, "v1.customer.no_longer_delinquent"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerNoLongerTaxExemptEventNotification>> V1CustomerNoLongerTaxExempt
        {
            add { this.AddEventHandler(ref this.v1CustomerNoLongerTaxExempt, value, "v1.customer.no_longer_tax_exempt"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSourceErroredEventNotification>> V1CustomerSourceErrored
        {
            add { this.AddEventHandler(ref this.v1CustomerSourceErrored, value, "v1.customer.source.errored"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSourceExpirationChangedEventNotification>> V1CustomerSourceExpirationChanged
        {
            add { this.AddEventHandler(ref this.v1CustomerSourceExpirationChanged, value, "v1.customer.source.expiration_changed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSourceTokenizedAccountNumberDeactivatedEventNotification>> V1CustomerSourceTokenizedAccountNumberDeactivated
        {
            add { this.AddEventHandler(ref this.v1CustomerSourceTokenizedAccountNumberDeactivated, value, "v1.customer.source.tokenized_account_number_deactivated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSourceValidatedEventNotification>> V1CustomerSourceValidated
        {
            add { this.AddEventHandler(ref this.v1CustomerSourceValidated, value, "v1.customer.source.validated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSourceVerificationFailedEventNotification>> V1CustomerSourceVerificationFailed
        {
            add { this.AddEventHandler(ref this.v1CustomerSourceVerificationFailed, value, "v1.customer.source.verification_failed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSourceVerifiedEventNotification>> V1CustomerSourceVerified
        {
            add { this.AddEventHandler(ref this.v1CustomerSourceVerified, value, "v1.customer.source.verified"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSubscriptionActiveEventNotification>> V1CustomerSubscriptionActive
        {
            add { this.AddEventHandler(ref this.v1CustomerSubscriptionActive, value, "v1.customer.subscription.active"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSubscriptionCancelAtChangedEventNotification>> V1CustomerSubscriptionCancelAtChanged
        {
            add { this.AddEventHandler(ref this.v1CustomerSubscriptionCancelAtChanged, value, "v1.customer.subscription.cancel_at_changed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSubscriptionCreatedEventNotification>> V1CustomerSubscriptionCreated
        {
            add { this.AddEventHandler(ref this.v1CustomerSubscriptionCreated, value, "v1.customer.subscription.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSubscriptionDefaultPaymentMethodChangedEventNotification>> V1CustomerSubscriptionDefaultPaymentMethodChanged
        {
            add { this.AddEventHandler(ref this.v1CustomerSubscriptionDefaultPaymentMethodChanged, value, "v1.customer.subscription.default_payment_method_changed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSubscriptionDeletedEventNotification>> V1CustomerSubscriptionDeleted
        {
            add { this.AddEventHandler(ref this.v1CustomerSubscriptionDeleted, value, "v1.customer.subscription.deleted"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSubscriptionIncompleteEventNotification>> V1CustomerSubscriptionIncomplete
        {
            add { this.AddEventHandler(ref this.v1CustomerSubscriptionIncomplete, value, "v1.customer.subscription.incomplete"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSubscriptionIncompleteExpiredEventNotification>> V1CustomerSubscriptionIncompleteExpired
        {
            add { this.AddEventHandler(ref this.v1CustomerSubscriptionIncompleteExpired, value, "v1.customer.subscription.incomplete_expired"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSubscriptionItemAddedEventNotification>> V1CustomerSubscriptionItemAdded
        {
            add { this.AddEventHandler(ref this.v1CustomerSubscriptionItemAdded, value, "v1.customer.subscription.item_added"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSubscriptionItemPriceChangedEventNotification>> V1CustomerSubscriptionItemPriceChanged
        {
            add { this.AddEventHandler(ref this.v1CustomerSubscriptionItemPriceChanged, value, "v1.customer.subscription.item_price_changed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSubscriptionItemQuantityChangedEventNotification>> V1CustomerSubscriptionItemQuantityChanged
        {
            add { this.AddEventHandler(ref this.v1CustomerSubscriptionItemQuantityChanged, value, "v1.customer.subscription.item_quantity_changed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSubscriptionItemRemovedEventNotification>> V1CustomerSubscriptionItemRemoved
        {
            add { this.AddEventHandler(ref this.v1CustomerSubscriptionItemRemoved, value, "v1.customer.subscription.item_removed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSubscriptionItemTaxRatesChangedEventNotification>> V1CustomerSubscriptionItemTaxRatesChanged
        {
            add { this.AddEventHandler(ref this.v1CustomerSubscriptionItemTaxRatesChanged, value, "v1.customer.subscription.item_tax_rates_changed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSubscriptionPastDueEventNotification>> V1CustomerSubscriptionPastDue
        {
            add { this.AddEventHandler(ref this.v1CustomerSubscriptionPastDue, value, "v1.customer.subscription.past_due"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSubscriptionPausedEventNotification>> V1CustomerSubscriptionPaused
        {
            add { this.AddEventHandler(ref this.v1CustomerSubscriptionPaused, value, "v1.customer.subscription.paused"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSubscriptionPendingUpdateAppliedEventNotification>> V1CustomerSubscriptionPendingUpdateApplied
        {
            add { this.AddEventHandler(ref this.v1CustomerSubscriptionPendingUpdateApplied, value, "v1.customer.subscription.pending_update_applied"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSubscriptionPendingUpdateExpiredEventNotification>> V1CustomerSubscriptionPendingUpdateExpired
        {
            add { this.AddEventHandler(ref this.v1CustomerSubscriptionPendingUpdateExpired, value, "v1.customer.subscription.pending_update_expired"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSubscriptionResumedEventNotification>> V1CustomerSubscriptionResumed
        {
            add { this.AddEventHandler(ref this.v1CustomerSubscriptionResumed, value, "v1.customer.subscription.resumed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSubscriptionTrialEndChangedEventNotification>> V1CustomerSubscriptionTrialEndChanged
        {
            add { this.AddEventHandler(ref this.v1CustomerSubscriptionTrialEndChanged, value, "v1.customer.subscription.trial_end_changed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSubscriptionTrialWillEndEventNotification>> V1CustomerSubscriptionTrialWillEnd
        {
            add { this.AddEventHandler(ref this.v1CustomerSubscriptionTrialWillEnd, value, "v1.customer.subscription.trial_will_end"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSubscriptionTrialingEventNotification>> V1CustomerSubscriptionTrialing
        {
            add { this.AddEventHandler(ref this.v1CustomerSubscriptionTrialing, value, "v1.customer.subscription.trialing"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSubscriptionUnpaidEventNotification>> V1CustomerSubscriptionUnpaid
        {
            add { this.AddEventHandler(ref this.v1CustomerSubscriptionUnpaid, value, "v1.customer.subscription.unpaid"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSubscriptionUpdatedEventNotification>> V1CustomerSubscriptionUpdated
        {
            add { this.AddEventHandler(ref this.v1CustomerSubscriptionUpdated, value, "v1.customer.subscription.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerTaxExemptEventNotification>> V1CustomerTaxExempt
        {
            add { this.AddEventHandler(ref this.v1CustomerTaxExempt, value, "v1.customer.tax_exempt"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerTaxExemptReverseEventNotification>> V1CustomerTaxExemptReverse
        {
            add { this.AddEventHandler(ref this.v1CustomerTaxExemptReverse, value, "v1.customer.tax_exempt_reverse"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerTaxIdCreatedEventNotification>> V1CustomerTaxIdCreated
        {
            add { this.AddEventHandler(ref this.v1CustomerTaxIdCreated, value, "v1.customer.tax_id.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerTaxIdDeletedEventNotification>> V1CustomerTaxIdDeleted
        {
            add { this.AddEventHandler(ref this.v1CustomerTaxIdDeleted, value, "v1.customer.tax_id.deleted"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerTaxIdUnavailableEventNotification>> V1CustomerTaxIdUnavailable
        {
            add { this.AddEventHandler(ref this.v1CustomerTaxIdUnavailable, value, "v1.customer.tax_id.unavailable"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerTaxIdUnverifiedEventNotification>> V1CustomerTaxIdUnverified
        {
            add { this.AddEventHandler(ref this.v1CustomerTaxIdUnverified, value, "v1.customer.tax_id.unverified"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerTaxIdUpdatedEventNotification>> V1CustomerTaxIdUpdated
        {
            add { this.AddEventHandler(ref this.v1CustomerTaxIdUpdated, value, "v1.customer.tax_id.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerTaxIdVerifiedEventNotification>> V1CustomerTaxIdVerified
        {
            add { this.AddEventHandler(ref this.v1CustomerTaxIdVerified, value, "v1.customer.tax_id.verified"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerUpdatedEventNotification>> V1CustomerUpdated
        {
            add { this.AddEventHandler(ref this.v1CustomerUpdated, value, "v1.customer.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1CustomerCashBalanceTransactionCreatedEventNotification>> V1CustomerCashBalanceTransactionCreated
        {
            add { this.AddEventHandler(ref this.v1CustomerCashBalanceTransactionCreated, value, "v1.customer_cash_balance_transaction.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1EntitlementsActiveEntitlementSummaryEntitlementAddedEventNotification>> V1EntitlementsActiveEntitlementSummaryEntitlementAdded
        {
            add { this.AddEventHandler(ref this.v1EntitlementsActiveEntitlementSummaryEntitlementAdded, value, "v1.entitlements.active_entitlement_summary.entitlement_added"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1EntitlementsActiveEntitlementSummaryEntitlementRemovedEventNotification>> V1EntitlementsActiveEntitlementSummaryEntitlementRemoved
        {
            add { this.AddEventHandler(ref this.v1EntitlementsActiveEntitlementSummaryEntitlementRemoved, value, "v1.entitlements.active_entitlement_summary.entitlement_removed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1EntitlementsActiveEntitlementSummaryUpdatedEventNotification>> V1EntitlementsActiveEntitlementSummaryUpdated
        {
            add { this.AddEventHandler(ref this.v1EntitlementsActiveEntitlementSummaryUpdated, value, "v1.entitlements.active_entitlement_summary.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1FileCreatedEventNotification>> V1FileCreated
        {
            add { this.AddEventHandler(ref this.v1FileCreated, value, "v1.file.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1FinancialConnectionsAccountAccountNumbersUpdatedEventNotification>> V1FinancialConnectionsAccountAccountNumbersUpdated
        {
            add { this.AddEventHandler(ref this.v1FinancialConnectionsAccountAccountNumbersUpdated, value, "v1.financial_connections.account.account_numbers_updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1FinancialConnectionsAccountBalanceRefreshFailedEventNotification>> V1FinancialConnectionsAccountBalanceRefreshFailed
        {
            add { this.AddEventHandler(ref this.v1FinancialConnectionsAccountBalanceRefreshFailed, value, "v1.financial_connections.account.balance_refresh_failed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1FinancialConnectionsAccountBalanceRefreshSucceededEventNotification>> V1FinancialConnectionsAccountBalanceRefreshSucceeded
        {
            add { this.AddEventHandler(ref this.v1FinancialConnectionsAccountBalanceRefreshSucceeded, value, "v1.financial_connections.account.balance_refresh_succeeded"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1FinancialConnectionsAccountCreatedEventNotification>> V1FinancialConnectionsAccountCreated
        {
            add { this.AddEventHandler(ref this.v1FinancialConnectionsAccountCreated, value, "v1.financial_connections.account.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1FinancialConnectionsAccountDeactivatedEventNotification>> V1FinancialConnectionsAccountDeactivated
        {
            add { this.AddEventHandler(ref this.v1FinancialConnectionsAccountDeactivated, value, "v1.financial_connections.account.deactivated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1FinancialConnectionsAccountDisconnectedEventNotification>> V1FinancialConnectionsAccountDisconnected
        {
            add { this.AddEventHandler(ref this.v1FinancialConnectionsAccountDisconnected, value, "v1.financial_connections.account.disconnected"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1FinancialConnectionsAccountExpectedDeactivationDateUpdatedEventNotification>> V1FinancialConnectionsAccountExpectedDeactivationDateUpdated
        {
            add { this.AddEventHandler(ref this.v1FinancialConnectionsAccountExpectedDeactivationDateUpdated, value, "v1.financial_connections.account.expected_deactivation_date_updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1FinancialConnectionsAccountInferredBalancesRefreshFailedEventNotification>> V1FinancialConnectionsAccountInferredBalancesRefreshFailed
        {
            add { this.AddEventHandler(ref this.v1FinancialConnectionsAccountInferredBalancesRefreshFailed, value, "v1.financial_connections.account.inferred_balances_refresh_failed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1FinancialConnectionsAccountInferredBalancesRefreshSucceededEventNotification>> V1FinancialConnectionsAccountInferredBalancesRefreshSucceeded
        {
            add { this.AddEventHandler(ref this.v1FinancialConnectionsAccountInferredBalancesRefreshSucceeded, value, "v1.financial_connections.account.inferred_balances_refresh_succeeded"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1FinancialConnectionsAccountOwnershipRefreshFailedEventNotification>> V1FinancialConnectionsAccountOwnershipRefreshFailed
        {
            add { this.AddEventHandler(ref this.v1FinancialConnectionsAccountOwnershipRefreshFailed, value, "v1.financial_connections.account.ownership_refresh_failed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1FinancialConnectionsAccountOwnershipRefreshSucceededEventNotification>> V1FinancialConnectionsAccountOwnershipRefreshSucceeded
        {
            add { this.AddEventHandler(ref this.v1FinancialConnectionsAccountOwnershipRefreshSucceeded, value, "v1.financial_connections.account.ownership_refresh_succeeded"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1FinancialConnectionsAccountReactivatedEventNotification>> V1FinancialConnectionsAccountReactivated
        {
            add { this.AddEventHandler(ref this.v1FinancialConnectionsAccountReactivated, value, "v1.financial_connections.account.reactivated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1FinancialConnectionsAccountRefreshedBalanceEventNotification>> V1FinancialConnectionsAccountRefreshedBalance
        {
            add { this.AddEventHandler(ref this.v1FinancialConnectionsAccountRefreshedBalance, value, "v1.financial_connections.account.refreshed_balance"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1FinancialConnectionsAccountRefreshedOwnershipEventNotification>> V1FinancialConnectionsAccountRefreshedOwnership
        {
            add { this.AddEventHandler(ref this.v1FinancialConnectionsAccountRefreshedOwnership, value, "v1.financial_connections.account.refreshed_ownership"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1FinancialConnectionsAccountRefreshedTransactionsEventNotification>> V1FinancialConnectionsAccountRefreshedTransactions
        {
            add { this.AddEventHandler(ref this.v1FinancialConnectionsAccountRefreshedTransactions, value, "v1.financial_connections.account.refreshed_transactions"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1FinancialConnectionsAccountRiskIntelligenceRefreshFailedEventNotification>> V1FinancialConnectionsAccountRiskIntelligenceRefreshFailed
        {
            add { this.AddEventHandler(ref this.v1FinancialConnectionsAccountRiskIntelligenceRefreshFailed, value, "v1.financial_connections.account.risk_intelligence_refresh_failed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1FinancialConnectionsAccountRiskIntelligenceRefreshSucceededEventNotification>> V1FinancialConnectionsAccountRiskIntelligenceRefreshSucceeded
        {
            add { this.AddEventHandler(ref this.v1FinancialConnectionsAccountRiskIntelligenceRefreshSucceeded, value, "v1.financial_connections.account.risk_intelligence_refresh_succeeded"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1FinancialConnectionsAccountSupportedPaymentMethodTypesUpdatedEventNotification>> V1FinancialConnectionsAccountSupportedPaymentMethodTypesUpdated
        {
            add { this.AddEventHandler(ref this.v1FinancialConnectionsAccountSupportedPaymentMethodTypesUpdated, value, "v1.financial_connections.account.supported_payment_method_types_updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1FinancialConnectionsAccountTransactionsRefreshFailedEventNotification>> V1FinancialConnectionsAccountTransactionsRefreshFailed
        {
            add { this.AddEventHandler(ref this.v1FinancialConnectionsAccountTransactionsRefreshFailed, value, "v1.financial_connections.account.transactions_refresh_failed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1FinancialConnectionsAccountTransactionsRefreshSucceededEventNotification>> V1FinancialConnectionsAccountTransactionsRefreshSucceeded
        {
            add { this.AddEventHandler(ref this.v1FinancialConnectionsAccountTransactionsRefreshSucceeded, value, "v1.financial_connections.account.transactions_refresh_succeeded"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1FinancialConnectionsAccountUpcomingAccountNumberExpiryEventNotification>> V1FinancialConnectionsAccountUpcomingAccountNumberExpiry
        {
            add { this.AddEventHandler(ref this.v1FinancialConnectionsAccountUpcomingAccountNumberExpiry, value, "v1.financial_connections.account.upcoming_account_number_expiry"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1FinancialConnectionsAccountUpcomingDeactivationEventNotification>> V1FinancialConnectionsAccountUpcomingDeactivation
        {
            add { this.AddEventHandler(ref this.v1FinancialConnectionsAccountUpcomingDeactivation, value, "v1.financial_connections.account.upcoming_deactivation"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IdentityVerificationSessionCanceledEventNotification>> V1IdentityVerificationSessionCanceled
        {
            add { this.AddEventHandler(ref this.v1IdentityVerificationSessionCanceled, value, "v1.identity.verification_session.canceled"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IdentityVerificationSessionCreatedEventNotification>> V1IdentityVerificationSessionCreated
        {
            add { this.AddEventHandler(ref this.v1IdentityVerificationSessionCreated, value, "v1.identity.verification_session.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IdentityVerificationSessionProcessingEventNotification>> V1IdentityVerificationSessionProcessing
        {
            add { this.AddEventHandler(ref this.v1IdentityVerificationSessionProcessing, value, "v1.identity.verification_session.processing"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IdentityVerificationSessionRedactedEventNotification>> V1IdentityVerificationSessionRedacted
        {
            add { this.AddEventHandler(ref this.v1IdentityVerificationSessionRedacted, value, "v1.identity.verification_session.redacted"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IdentityVerificationSessionRequiresInputEventNotification>> V1IdentityVerificationSessionRequiresInput
        {
            add { this.AddEventHandler(ref this.v1IdentityVerificationSessionRequiresInput, value, "v1.identity.verification_session.requires_input"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IdentityVerificationSessionVerifiedEventNotification>> V1IdentityVerificationSessionVerified
        {
            add { this.AddEventHandler(ref this.v1IdentityVerificationSessionVerified, value, "v1.identity.verification_session.verified"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceCreatedEventNotification>> V1InvoiceCreated
        {
            add { this.AddEventHandler(ref this.v1InvoiceCreated, value, "v1.invoice.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceDeletedEventNotification>> V1InvoiceDeleted
        {
            add { this.AddEventHandler(ref this.v1InvoiceDeleted, value, "v1.invoice.deleted"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceDiscountAddedEventNotification>> V1InvoiceDiscountAdded
        {
            add { this.AddEventHandler(ref this.v1InvoiceDiscountAdded, value, "v1.invoice.discount_added"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceDiscountRemovedEventNotification>> V1InvoiceDiscountRemoved
        {
            add { this.AddEventHandler(ref this.v1InvoiceDiscountRemoved, value, "v1.invoice.discount_removed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceFinalizationFailedEventNotification>> V1InvoiceFinalizationFailed
        {
            add { this.AddEventHandler(ref this.v1InvoiceFinalizationFailed, value, "v1.invoice.finalization_failed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceFinalizedEventNotification>> V1InvoiceFinalized
        {
            add { this.AddEventHandler(ref this.v1InvoiceFinalized, value, "v1.invoice.finalized"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceLineItemAddedEventNotification>> V1InvoiceLineItemAdded
        {
            add { this.AddEventHandler(ref this.v1InvoiceLineItemAdded, value, "v1.invoice.line_item_added"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceLineItemPricingChangedEventNotification>> V1InvoiceLineItemPricingChanged
        {
            add { this.AddEventHandler(ref this.v1InvoiceLineItemPricingChanged, value, "v1.invoice.line_item_pricing_changed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceLineItemQuantityChangedEventNotification>> V1InvoiceLineItemQuantityChanged
        {
            add { this.AddEventHandler(ref this.v1InvoiceLineItemQuantityChanged, value, "v1.invoice.line_item_quantity_changed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceLineItemRemovedEventNotification>> V1InvoiceLineItemRemoved
        {
            add { this.AddEventHandler(ref this.v1InvoiceLineItemRemoved, value, "v1.invoice.line_item_removed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceMarkedUncollectibleEventNotification>> V1InvoiceMarkedUncollectible
        {
            add { this.AddEventHandler(ref this.v1InvoiceMarkedUncollectible, value, "v1.invoice.marked_uncollectible"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceOverdueEventNotification>> V1InvoiceOverdue
        {
            add { this.AddEventHandler(ref this.v1InvoiceOverdue, value, "v1.invoice.overdue"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceOverpaidEventNotification>> V1InvoiceOverpaid
        {
            add { this.AddEventHandler(ref this.v1InvoiceOverpaid, value, "v1.invoice.overpaid"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1InvoicePaidEventNotification>> V1InvoicePaid
        {
            add { this.AddEventHandler(ref this.v1InvoicePaid, value, "v1.invoice.paid"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1InvoicePaymentActionRequiredEventNotification>> V1InvoicePaymentActionRequired
        {
            add { this.AddEventHandler(ref this.v1InvoicePaymentActionRequired, value, "v1.invoice.payment_action_required"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1InvoicePaymentAttemptRequiredEventNotification>> V1InvoicePaymentAttemptRequired
        {
            add { this.AddEventHandler(ref this.v1InvoicePaymentAttemptRequired, value, "v1.invoice.payment_attempt_required"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1InvoicePaymentFailedEventNotification>> V1InvoicePaymentFailed
        {
            add { this.AddEventHandler(ref this.v1InvoicePaymentFailed, value, "v1.invoice.payment_failed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1InvoicePaymentSucceededEventNotification>> V1InvoicePaymentSucceeded
        {
            add { this.AddEventHandler(ref this.v1InvoicePaymentSucceeded, value, "v1.invoice.payment_succeeded"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceSentEventNotification>> V1InvoiceSent
        {
            add { this.AddEventHandler(ref this.v1InvoiceSent, value, "v1.invoice.sent"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceUpcomingEventNotification>> V1InvoiceUpcoming
        {
            add { this.AddEventHandler(ref this.v1InvoiceUpcoming, value, "v1.invoice.upcoming"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceUpdatedEventNotification>> V1InvoiceUpdated
        {
            add { this.AddEventHandler(ref this.v1InvoiceUpdated, value, "v1.invoice.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceVoidedEventNotification>> V1InvoiceVoided
        {
            add { this.AddEventHandler(ref this.v1InvoiceVoided, value, "v1.invoice.voided"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceWillBeDueEventNotification>> V1InvoiceWillBeDue
        {
            add { this.AddEventHandler(ref this.v1InvoiceWillBeDue, value, "v1.invoice.will_be_due"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1InvoicePaymentCanceledEventNotification>> V1InvoicePaymentCanceled
        {
            add { this.AddEventHandler(ref this.v1InvoicePaymentCanceled, value, "v1.invoice_payment.canceled"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1InvoicePaymentOpenEventNotification>> V1InvoicePaymentOpen
        {
            add { this.AddEventHandler(ref this.v1InvoicePaymentOpen, value, "v1.invoice_payment.open"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1InvoicePaymentPaidEventNotification>> V1InvoicePaymentPaid
        {
            add { this.AddEventHandler(ref this.v1InvoicePaymentPaid, value, "v1.invoice_payment.paid"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceitemAmountChangedEventNotification>> V1InvoiceitemAmountChanged
        {
            add { this.AddEventHandler(ref this.v1InvoiceitemAmountChanged, value, "v1.invoiceitem.amount_changed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceitemCreatedEventNotification>> V1InvoiceitemCreated
        {
            add { this.AddEventHandler(ref this.v1InvoiceitemCreated, value, "v1.invoiceitem.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceitemDeletedEventNotification>> V1InvoiceitemDeleted
        {
            add { this.AddEventHandler(ref this.v1InvoiceitemDeleted, value, "v1.invoiceitem.deleted"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceitemDiscountAddedEventNotification>> V1InvoiceitemDiscountAdded
        {
            add { this.AddEventHandler(ref this.v1InvoiceitemDiscountAdded, value, "v1.invoiceitem.discount_added"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceitemDiscountRemovedEventNotification>> V1InvoiceitemDiscountRemoved
        {
            add { this.AddEventHandler(ref this.v1InvoiceitemDiscountRemoved, value, "v1.invoiceitem.discount_removed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingAuthorizationClosedEventNotification>> V1IssuingAuthorizationClosed
        {
            add { this.AddEventHandler(ref this.v1IssuingAuthorizationClosed, value, "v1.issuing_authorization.closed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingAuthorizationCreatedEventNotification>> V1IssuingAuthorizationCreated
        {
            add { this.AddEventHandler(ref this.v1IssuingAuthorizationCreated, value, "v1.issuing_authorization.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingAuthorizationExpiredEventNotification>> V1IssuingAuthorizationExpired
        {
            add { this.AddEventHandler(ref this.v1IssuingAuthorizationExpired, value, "v1.issuing_authorization.expired"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingAuthorizationRequestEventNotification>> V1IssuingAuthorizationRequest
        {
            add { this.AddEventHandler(ref this.v1IssuingAuthorizationRequest, value, "v1.issuing_authorization.request"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingAuthorizationReversedEventNotification>> V1IssuingAuthorizationReversed
        {
            add { this.AddEventHandler(ref this.v1IssuingAuthorizationReversed, value, "v1.issuing_authorization.reversed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingAuthorizationUpdatedEventNotification>> V1IssuingAuthorizationUpdated
        {
            add { this.AddEventHandler(ref this.v1IssuingAuthorizationUpdated, value, "v1.issuing_authorization.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardActivatedEventNotification>> V1IssuingCardActivated
        {
            add { this.AddEventHandler(ref this.v1IssuingCardActivated, value, "v1.issuing_card.activated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardCanceledEventNotification>> V1IssuingCardCanceled
        {
            add { this.AddEventHandler(ref this.v1IssuingCardCanceled, value, "v1.issuing_card.canceled"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardCardDeliveredEventNotification>> V1IssuingCardCardDelivered
        {
            add { this.AddEventHandler(ref this.v1IssuingCardCardDelivered, value, "v1.issuing_card.card_delivered"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardCardDeliveryFailedEventNotification>> V1IssuingCardCardDeliveryFailed
        {
            add { this.AddEventHandler(ref this.v1IssuingCardCardDeliveryFailed, value, "v1.issuing_card.card_delivery_failed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardCardReturnedEventNotification>> V1IssuingCardCardReturned
        {
            add { this.AddEventHandler(ref this.v1IssuingCardCardReturned, value, "v1.issuing_card.card_returned"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardCardShippedEventNotification>> V1IssuingCardCardShipped
        {
            add { this.AddEventHandler(ref this.v1IssuingCardCardShipped, value, "v1.issuing_card.card_shipped"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardCreatedEventNotification>> V1IssuingCardCreated
        {
            add { this.AddEventHandler(ref this.v1IssuingCardCreated, value, "v1.issuing_card.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardDeactivatedEventNotification>> V1IssuingCardDeactivated
        {
            add { this.AddEventHandler(ref this.v1IssuingCardDeactivated, value, "v1.issuing_card.deactivated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardOfflinePinActiveEventNotification>> V1IssuingCardOfflinePinActive
        {
            add { this.AddEventHandler(ref this.v1IssuingCardOfflinePinActive, value, "v1.issuing_card.offline_pin_active"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardOfflinePinBlockedEventNotification>> V1IssuingCardOfflinePinBlocked
        {
            add { this.AddEventHandler(ref this.v1IssuingCardOfflinePinBlocked, value, "v1.issuing_card.offline_pin_blocked"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardOfflinePinUpdatingEventNotification>> V1IssuingCardOfflinePinUpdating
        {
            add { this.AddEventHandler(ref this.v1IssuingCardOfflinePinUpdating, value, "v1.issuing_card.offline_pin_updating"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardOnlinePinActiveEventNotification>> V1IssuingCardOnlinePinActive
        {
            add { this.AddEventHandler(ref this.v1IssuingCardOnlinePinActive, value, "v1.issuing_card.online_pin_active"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardOnlinePinBlockedEventNotification>> V1IssuingCardOnlinePinBlocked
        {
            add { this.AddEventHandler(ref this.v1IssuingCardOnlinePinBlocked, value, "v1.issuing_card.online_pin_blocked"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardReplacedEventNotification>> V1IssuingCardReplaced
        {
            add { this.AddEventHandler(ref this.v1IssuingCardReplaced, value, "v1.issuing_card.replaced"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardUpdatedEventNotification>> V1IssuingCardUpdated
        {
            add { this.AddEventHandler(ref this.v1IssuingCardUpdated, value, "v1.issuing_card.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardholderActivatedEventNotification>> V1IssuingCardholderActivated
        {
            add { this.AddEventHandler(ref this.v1IssuingCardholderActivated, value, "v1.issuing_cardholder.activated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardholderBillingAddressChangedEventNotification>> V1IssuingCardholderBillingAddressChanged
        {
            add { this.AddEventHandler(ref this.v1IssuingCardholderBillingAddressChanged, value, "v1.issuing_cardholder.billing_address_changed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardholderBlockedEventNotification>> V1IssuingCardholderBlocked
        {
            add { this.AddEventHandler(ref this.v1IssuingCardholderBlocked, value, "v1.issuing_cardholder.blocked"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardholderCreatedEventNotification>> V1IssuingCardholderCreated
        {
            add { this.AddEventHandler(ref this.v1IssuingCardholderCreated, value, "v1.issuing_cardholder.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardholderDeactivatedEventNotification>> V1IssuingCardholderDeactivated
        {
            add { this.AddEventHandler(ref this.v1IssuingCardholderDeactivated, value, "v1.issuing_cardholder.deactivated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardholderRequirementsChangedEventNotification>> V1IssuingCardholderRequirementsChanged
        {
            add { this.AddEventHandler(ref this.v1IssuingCardholderRequirementsChanged, value, "v1.issuing_cardholder.requirements_changed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardholderSpendingControlsChangedEventNotification>> V1IssuingCardholderSpendingControlsChanged
        {
            add { this.AddEventHandler(ref this.v1IssuingCardholderSpendingControlsChanged, value, "v1.issuing_cardholder.spending_controls_changed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardholderUpdatedEventNotification>> V1IssuingCardholderUpdated
        {
            add { this.AddEventHandler(ref this.v1IssuingCardholderUpdated, value, "v1.issuing_cardholder.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingDisputeClosedEventNotification>> V1IssuingDisputeClosed
        {
            add { this.AddEventHandler(ref this.v1IssuingDisputeClosed, value, "v1.issuing_dispute.closed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingDisputeCreatedEventNotification>> V1IssuingDisputeCreated
        {
            add { this.AddEventHandler(ref this.v1IssuingDisputeCreated, value, "v1.issuing_dispute.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingDisputeExpiredEventNotification>> V1IssuingDisputeExpired
        {
            add { this.AddEventHandler(ref this.v1IssuingDisputeExpired, value, "v1.issuing_dispute.expired"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingDisputeFundsReinstatedEventNotification>> V1IssuingDisputeFundsReinstated
        {
            add { this.AddEventHandler(ref this.v1IssuingDisputeFundsReinstated, value, "v1.issuing_dispute.funds_reinstated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingDisputeFundsRescindedEventNotification>> V1IssuingDisputeFundsRescinded
        {
            add { this.AddEventHandler(ref this.v1IssuingDisputeFundsRescinded, value, "v1.issuing_dispute.funds_rescinded"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingDisputeLostEventNotification>> V1IssuingDisputeLost
        {
            add { this.AddEventHandler(ref this.v1IssuingDisputeLost, value, "v1.issuing_dispute.lost"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingDisputeSubmittedEventNotification>> V1IssuingDisputeSubmitted
        {
            add { this.AddEventHandler(ref this.v1IssuingDisputeSubmitted, value, "v1.issuing_dispute.submitted"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingDisputeUpdatedEventNotification>> V1IssuingDisputeUpdated
        {
            add { this.AddEventHandler(ref this.v1IssuingDisputeUpdated, value, "v1.issuing_dispute.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingDisputeWonEventNotification>> V1IssuingDisputeWon
        {
            add { this.AddEventHandler(ref this.v1IssuingDisputeWon, value, "v1.issuing_dispute.won"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingPersonalizationDesignActivatedEventNotification>> V1IssuingPersonalizationDesignActivated
        {
            add { this.AddEventHandler(ref this.v1IssuingPersonalizationDesignActivated, value, "v1.issuing_personalization_design.activated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingPersonalizationDesignCreatedEventNotification>> V1IssuingPersonalizationDesignCreated
        {
            add { this.AddEventHandler(ref this.v1IssuingPersonalizationDesignCreated, value, "v1.issuing_personalization_design.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingPersonalizationDesignDeactivatedEventNotification>> V1IssuingPersonalizationDesignDeactivated
        {
            add { this.AddEventHandler(ref this.v1IssuingPersonalizationDesignDeactivated, value, "v1.issuing_personalization_design.deactivated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingPersonalizationDesignRejectedEventNotification>> V1IssuingPersonalizationDesignRejected
        {
            add { this.AddEventHandler(ref this.v1IssuingPersonalizationDesignRejected, value, "v1.issuing_personalization_design.rejected"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingPersonalizationDesignUpdatedEventNotification>> V1IssuingPersonalizationDesignUpdated
        {
            add { this.AddEventHandler(ref this.v1IssuingPersonalizationDesignUpdated, value, "v1.issuing_personalization_design.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingTokenActivatedEventNotification>> V1IssuingTokenActivated
        {
            add { this.AddEventHandler(ref this.v1IssuingTokenActivated, value, "v1.issuing_token.activated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingTokenCreatedEventNotification>> V1IssuingTokenCreated
        {
            add { this.AddEventHandler(ref this.v1IssuingTokenCreated, value, "v1.issuing_token.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingTokenDeletedEventNotification>> V1IssuingTokenDeleted
        {
            add { this.AddEventHandler(ref this.v1IssuingTokenDeleted, value, "v1.issuing_token.deleted"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingTokenMigratedEventNotification>> V1IssuingTokenMigrated
        {
            add { this.AddEventHandler(ref this.v1IssuingTokenMigrated, value, "v1.issuing_token.migrated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingTokenSuspendedEventNotification>> V1IssuingTokenSuspended
        {
            add { this.AddEventHandler(ref this.v1IssuingTokenSuspended, value, "v1.issuing_token.suspended"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingTokenUpdatedEventNotification>> V1IssuingTokenUpdated
        {
            add { this.AddEventHandler(ref this.v1IssuingTokenUpdated, value, "v1.issuing_token.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingTransactionCreatedEventNotification>> V1IssuingTransactionCreated
        {
            add { this.AddEventHandler(ref this.v1IssuingTransactionCreated, value, "v1.issuing_transaction.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingTransactionDisputeLinkedEventNotification>> V1IssuingTransactionDisputeLinked
        {
            add { this.AddEventHandler(ref this.v1IssuingTransactionDisputeLinked, value, "v1.issuing_transaction.dispute_linked"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingTransactionPurchaseDetailsReceiptUpdatedEventNotification>> V1IssuingTransactionPurchaseDetailsReceiptUpdated
        {
            add { this.AddEventHandler(ref this.v1IssuingTransactionPurchaseDetailsReceiptUpdated, value, "v1.issuing_transaction.purchase_details_receipt_updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1IssuingTransactionUpdatedEventNotification>> V1IssuingTransactionUpdated
        {
            add { this.AddEventHandler(ref this.v1IssuingTransactionUpdated, value, "v1.issuing_transaction.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1MandateActiveEventNotification>> V1MandateActive
        {
            add { this.AddEventHandler(ref this.v1MandateActive, value, "v1.mandate.active"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1MandateInactiveEventNotification>> V1MandateInactive
        {
            add { this.AddEventHandler(ref this.v1MandateInactive, value, "v1.mandate.inactive"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1MandatePendingEventNotification>> V1MandatePending
        {
            add { this.AddEventHandler(ref this.v1MandatePending, value, "v1.mandate.pending"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1MandateUpdatedEventNotification>> V1MandateUpdated
        {
            add { this.AddEventHandler(ref this.v1MandateUpdated, value, "v1.mandate.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PaymentAttemptRecordEntryAnomalousGuaranteedEventNotification>> V1PaymentAttemptRecordEntryAnomalousGuaranteed
        {
            add { this.AddEventHandler(ref this.v1PaymentAttemptRecordEntryAnomalousGuaranteed, value, "v1.payment_attempt_record_entry.anomalous_guaranteed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PaymentAttemptRecordEntryAuthenticatedEventNotification>> V1PaymentAttemptRecordEntryAuthenticated
        {
            add { this.AddEventHandler(ref this.v1PaymentAttemptRecordEntryAuthenticated, value, "v1.payment_attempt_record_entry.authenticated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PaymentAttemptRecordEntryAuthorizedEventNotification>> V1PaymentAttemptRecordEntryAuthorized
        {
            add { this.AddEventHandler(ref this.v1PaymentAttemptRecordEntryAuthorized, value, "v1.payment_attempt_record_entry.authorized"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PaymentAttemptRecordEntryCanceledEventNotification>> V1PaymentAttemptRecordEntryCanceled
        {
            add { this.AddEventHandler(ref this.v1PaymentAttemptRecordEntryCanceled, value, "v1.payment_attempt_record_entry.canceled"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PaymentAttemptRecordEntryCaptureInitiatedEventNotification>> V1PaymentAttemptRecordEntryCaptureInitiated
        {
            add { this.AddEventHandler(ref this.v1PaymentAttemptRecordEntryCaptureInitiated, value, "v1.payment_attempt_record_entry.capture_initiated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PaymentAttemptRecordEntryCaptureSettledEventNotification>> V1PaymentAttemptRecordEntryCaptureSettled
        {
            add { this.AddEventHandler(ref this.v1PaymentAttemptRecordEntryCaptureSettled, value, "v1.payment_attempt_record_entry.capture_settled"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PaymentAttemptRecordEntryFailedEventNotification>> V1PaymentAttemptRecordEntryFailed
        {
            add { this.AddEventHandler(ref this.v1PaymentAttemptRecordEntryFailed, value, "v1.payment_attempt_record_entry.failed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PaymentAttemptRecordEntryGuaranteedEventNotification>> V1PaymentAttemptRecordEntryGuaranteed
        {
            add { this.AddEventHandler(ref this.v1PaymentAttemptRecordEntryGuaranteed, value, "v1.payment_attempt_record_entry.guaranteed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PaymentAttemptRecordEntryInitiatedEventNotification>> V1PaymentAttemptRecordEntryInitiated
        {
            add { this.AddEventHandler(ref this.v1PaymentAttemptRecordEntryInitiated, value, "v1.payment_attempt_record_entry.initiated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PaymentAttemptRecordEntryRefundFailedEventNotification>> V1PaymentAttemptRecordEntryRefundFailed
        {
            add { this.AddEventHandler(ref this.v1PaymentAttemptRecordEntryRefundFailed, value, "v1.payment_attempt_record_entry.refund_failed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PaymentAttemptRecordEntryRefundInitiatedEventNotification>> V1PaymentAttemptRecordEntryRefundInitiated
        {
            add { this.AddEventHandler(ref this.v1PaymentAttemptRecordEntryRefundInitiated, value, "v1.payment_attempt_record_entry.refund_initiated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PaymentAttemptRecordEntryRefundedEventNotification>> V1PaymentAttemptRecordEntryRefunded
        {
            add { this.AddEventHandler(ref this.v1PaymentAttemptRecordEntryRefunded, value, "v1.payment_attempt_record_entry.refunded"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PaymentIntentAmountCapturableUpdatedEventNotification>> V1PaymentIntentAmountCapturableUpdated
        {
            add { this.AddEventHandler(ref this.v1PaymentIntentAmountCapturableUpdated, value, "v1.payment_intent.amount_capturable_updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PaymentIntentCanceledEventNotification>> V1PaymentIntentCanceled
        {
            add { this.AddEventHandler(ref this.v1PaymentIntentCanceled, value, "v1.payment_intent.canceled"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PaymentIntentCreatedEventNotification>> V1PaymentIntentCreated
        {
            add { this.AddEventHandler(ref this.v1PaymentIntentCreated, value, "v1.payment_intent.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PaymentIntentPartiallyFundedEventNotification>> V1PaymentIntentPartiallyFunded
        {
            add { this.AddEventHandler(ref this.v1PaymentIntentPartiallyFunded, value, "v1.payment_intent.partially_funded"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PaymentIntentPaymentFailedEventNotification>> V1PaymentIntentPaymentFailed
        {
            add { this.AddEventHandler(ref this.v1PaymentIntentPaymentFailed, value, "v1.payment_intent.payment_failed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PaymentIntentProcessingEventNotification>> V1PaymentIntentProcessing
        {
            add { this.AddEventHandler(ref this.v1PaymentIntentProcessing, value, "v1.payment_intent.processing"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PaymentIntentRequiresActionEventNotification>> V1PaymentIntentRequiresAction
        {
            add { this.AddEventHandler(ref this.v1PaymentIntentRequiresAction, value, "v1.payment_intent.requires_action"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PaymentIntentRequiresCaptureEventNotification>> V1PaymentIntentRequiresCapture
        {
            add { this.AddEventHandler(ref this.v1PaymentIntentRequiresCapture, value, "v1.payment_intent.requires_capture"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PaymentIntentRequiresReauthorizationEventNotification>> V1PaymentIntentRequiresReauthorization
        {
            add { this.AddEventHandler(ref this.v1PaymentIntentRequiresReauthorization, value, "v1.payment_intent.requires_reauthorization"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PaymentIntentSucceededEventNotification>> V1PaymentIntentSucceeded
        {
            add { this.AddEventHandler(ref this.v1PaymentIntentSucceeded, value, "v1.payment_intent.succeeded"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PaymentLinkActivatedEventNotification>> V1PaymentLinkActivated
        {
            add { this.AddEventHandler(ref this.v1PaymentLinkActivated, value, "v1.payment_link.activated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PaymentLinkCreatedEventNotification>> V1PaymentLinkCreated
        {
            add { this.AddEventHandler(ref this.v1PaymentLinkCreated, value, "v1.payment_link.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PaymentLinkDeactivatedEventNotification>> V1PaymentLinkDeactivated
        {
            add { this.AddEventHandler(ref this.v1PaymentLinkDeactivated, value, "v1.payment_link.deactivated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PaymentLinkUpdatedEventNotification>> V1PaymentLinkUpdated
        {
            add { this.AddEventHandler(ref this.v1PaymentLinkUpdated, value, "v1.payment_link.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PaymentMethodAllowRedisplayChangedEventNotification>> V1PaymentMethodAllowRedisplayChanged
        {
            add { this.AddEventHandler(ref this.v1PaymentMethodAllowRedisplayChanged, value, "v1.payment_method.allow_redisplay_changed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PaymentMethodAttachedEventNotification>> V1PaymentMethodAttached
        {
            add { this.AddEventHandler(ref this.v1PaymentMethodAttached, value, "v1.payment_method.attached"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PaymentMethodAutomaticallyUpdatedEventNotification>> V1PaymentMethodAutomaticallyUpdated
        {
            add { this.AddEventHandler(ref this.v1PaymentMethodAutomaticallyUpdated, value, "v1.payment_method.automatically_updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PaymentMethodCreatedEventNotification>> V1PaymentMethodCreated
        {
            add { this.AddEventHandler(ref this.v1PaymentMethodCreated, value, "v1.payment_method.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PaymentMethodDetachedEventNotification>> V1PaymentMethodDetached
        {
            add { this.AddEventHandler(ref this.v1PaymentMethodDetached, value, "v1.payment_method.detached"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PaymentMethodUpdatedEventNotification>> V1PaymentMethodUpdated
        {
            add { this.AddEventHandler(ref this.v1PaymentMethodUpdated, value, "v1.payment_method.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PayoutCanceledEventNotification>> V1PayoutCanceled
        {
            add { this.AddEventHandler(ref this.v1PayoutCanceled, value, "v1.payout.canceled"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PayoutCreatedEventNotification>> V1PayoutCreated
        {
            add { this.AddEventHandler(ref this.v1PayoutCreated, value, "v1.payout.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PayoutFailedEventNotification>> V1PayoutFailed
        {
            add { this.AddEventHandler(ref this.v1PayoutFailed, value, "v1.payout.failed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PayoutInTransitEventNotification>> V1PayoutInTransit
        {
            add { this.AddEventHandler(ref this.v1PayoutInTransit, value, "v1.payout.in_transit"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PayoutPaidEventNotification>> V1PayoutPaid
        {
            add { this.AddEventHandler(ref this.v1PayoutPaid, value, "v1.payout.paid"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PayoutReconciliationCompletedEventNotification>> V1PayoutReconciliationCompleted
        {
            add { this.AddEventHandler(ref this.v1PayoutReconciliationCompleted, value, "v1.payout.reconciliation_completed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PayoutUpdatedEventNotification>> V1PayoutUpdated
        {
            add { this.AddEventHandler(ref this.v1PayoutUpdated, value, "v1.payout.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PersonAddressChangedEventNotification>> V1PersonAddressChanged
        {
            add { this.AddEventHandler(ref this.v1PersonAddressChanged, value, "v1.person.address_changed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PersonCreatedEventNotification>> V1PersonCreated
        {
            add { this.AddEventHandler(ref this.v1PersonCreated, value, "v1.person.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PersonDeletedEventNotification>> V1PersonDeleted
        {
            add { this.AddEventHandler(ref this.v1PersonDeleted, value, "v1.person.deleted"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PersonIdNumberChangedEventNotification>> V1PersonIdNumberChanged
        {
            add { this.AddEventHandler(ref this.v1PersonIdNumberChanged, value, "v1.person.id_number_changed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PersonRelationshipChangedEventNotification>> V1PersonRelationshipChanged
        {
            add { this.AddEventHandler(ref this.v1PersonRelationshipChanged, value, "v1.person.relationship_changed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PersonRequirementsChangedEventNotification>> V1PersonRequirementsChanged
        {
            add { this.AddEventHandler(ref this.v1PersonRequirementsChanged, value, "v1.person.requirements_changed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PersonUpdatedEventNotification>> V1PersonUpdated
        {
            add { this.AddEventHandler(ref this.v1PersonUpdated, value, "v1.person.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PlanCreatedEventNotification>> V1PlanCreated
        {
            add { this.AddEventHandler(ref this.v1PlanCreated, value, "v1.plan.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PlanDeletedEventNotification>> V1PlanDeleted
        {
            add { this.AddEventHandler(ref this.v1PlanDeleted, value, "v1.plan.deleted"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PlanUpdatedEventNotification>> V1PlanUpdated
        {
            add { this.AddEventHandler(ref this.v1PlanUpdated, value, "v1.plan.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PriceActivatedEventNotification>> V1PriceActivated
        {
            add { this.AddEventHandler(ref this.v1PriceActivated, value, "v1.price.activated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PriceCreatedEventNotification>> V1PriceCreated
        {
            add { this.AddEventHandler(ref this.v1PriceCreated, value, "v1.price.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PriceDeactivatedEventNotification>> V1PriceDeactivated
        {
            add { this.AddEventHandler(ref this.v1PriceDeactivated, value, "v1.price.deactivated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PriceDeletedEventNotification>> V1PriceDeleted
        {
            add { this.AddEventHandler(ref this.v1PriceDeleted, value, "v1.price.deleted"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PriceLookupKeyChangedEventNotification>> V1PriceLookupKeyChanged
        {
            add { this.AddEventHandler(ref this.v1PriceLookupKeyChanged, value, "v1.price.lookup_key_changed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PriceTaxBehaviorChangedEventNotification>> V1PriceTaxBehaviorChanged
        {
            add { this.AddEventHandler(ref this.v1PriceTaxBehaviorChanged, value, "v1.price.tax_behavior_changed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PriceUpdatedEventNotification>> V1PriceUpdated
        {
            add { this.AddEventHandler(ref this.v1PriceUpdated, value, "v1.price.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ProductActivatedEventNotification>> V1ProductActivated
        {
            add { this.AddEventHandler(ref this.v1ProductActivated, value, "v1.product.activated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ProductCreatedEventNotification>> V1ProductCreated
        {
            add { this.AddEventHandler(ref this.v1ProductCreated, value, "v1.product.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ProductDeactivatedEventNotification>> V1ProductDeactivated
        {
            add { this.AddEventHandler(ref this.v1ProductDeactivated, value, "v1.product.deactivated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ProductDefaultPriceChangedEventNotification>> V1ProductDefaultPriceChanged
        {
            add { this.AddEventHandler(ref this.v1ProductDefaultPriceChanged, value, "v1.product.default_price_changed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ProductDeletedEventNotification>> V1ProductDeleted
        {
            add { this.AddEventHandler(ref this.v1ProductDeleted, value, "v1.product.deleted"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ProductTaxCodeChangedEventNotification>> V1ProductTaxCodeChanged
        {
            add { this.AddEventHandler(ref this.v1ProductTaxCodeChanged, value, "v1.product.tax_code_changed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ProductUpdatedEventNotification>> V1ProductUpdated
        {
            add { this.AddEventHandler(ref this.v1ProductUpdated, value, "v1.product.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PromotionCodeCreatedEventNotification>> V1PromotionCodeCreated
        {
            add { this.AddEventHandler(ref this.v1PromotionCodeCreated, value, "v1.promotion_code.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PromotionCodeFullyRedeemedEventNotification>> V1PromotionCodeFullyRedeemed
        {
            add { this.AddEventHandler(ref this.v1PromotionCodeFullyRedeemed, value, "v1.promotion_code.fully_redeemed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1PromotionCodeUpdatedEventNotification>> V1PromotionCodeUpdated
        {
            add { this.AddEventHandler(ref this.v1PromotionCodeUpdated, value, "v1.promotion_code.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1QuoteAcceptedEventNotification>> V1QuoteAccepted
        {
            add { this.AddEventHandler(ref this.v1QuoteAccepted, value, "v1.quote.accepted"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1QuoteCanceledEventNotification>> V1QuoteCanceled
        {
            add { this.AddEventHandler(ref this.v1QuoteCanceled, value, "v1.quote.canceled"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1QuoteCreatedEventNotification>> V1QuoteCreated
        {
            add { this.AddEventHandler(ref this.v1QuoteCreated, value, "v1.quote.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1QuoteFinalizedEventNotification>> V1QuoteFinalized
        {
            add { this.AddEventHandler(ref this.v1QuoteFinalized, value, "v1.quote.finalized"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1RadarEarlyFraudWarningActionableChangedEventNotification>> V1RadarEarlyFraudWarningActionableChanged
        {
            add { this.AddEventHandler(ref this.v1RadarEarlyFraudWarningActionableChanged, value, "v1.radar.early_fraud_warning.actionable_changed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1RadarEarlyFraudWarningCreatedEventNotification>> V1RadarEarlyFraudWarningCreated
        {
            add { this.AddEventHandler(ref this.v1RadarEarlyFraudWarningCreated, value, "v1.radar.early_fraud_warning.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1RadarEarlyFraudWarningUpdatedEventNotification>> V1RadarEarlyFraudWarningUpdated
        {
            add { this.AddEventHandler(ref this.v1RadarEarlyFraudWarningUpdated, value, "v1.radar.early_fraud_warning.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1RefundCanceledEventNotification>> V1RefundCanceled
        {
            add { this.AddEventHandler(ref this.v1RefundCanceled, value, "v1.refund.canceled"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1RefundCreatedEventNotification>> V1RefundCreated
        {
            add { this.AddEventHandler(ref this.v1RefundCreated, value, "v1.refund.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1RefundFailedEventNotification>> V1RefundFailed
        {
            add { this.AddEventHandler(ref this.v1RefundFailed, value, "v1.refund.failed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1RefundPendingEventNotification>> V1RefundPending
        {
            add { this.AddEventHandler(ref this.v1RefundPending, value, "v1.refund.pending"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1RefundRequiresActionEventNotification>> V1RefundRequiresAction
        {
            add { this.AddEventHandler(ref this.v1RefundRequiresAction, value, "v1.refund.requires_action"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1RefundSucceededEventNotification>> V1RefundSucceeded
        {
            add { this.AddEventHandler(ref this.v1RefundSucceeded, value, "v1.refund.succeeded"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1RefundUpdatedEventNotification>> V1RefundUpdated
        {
            add { this.AddEventHandler(ref this.v1RefundUpdated, value, "v1.refund.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ReportingReportTypeDataAvailableEventNotification>> V1ReportingReportTypeDataAvailable
        {
            add { this.AddEventHandler(ref this.v1ReportingReportTypeDataAvailable, value, "v1.reporting.report_type.data_available"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ReserveHoldReleaseScheduleChangedEventNotification>> V1ReserveHoldReleaseScheduleChanged
        {
            add { this.AddEventHandler(ref this.v1ReserveHoldReleaseScheduleChanged, value, "v1.reserve.hold.release_schedule_changed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ReservePlanPercentChangedEventNotification>> V1ReservePlanPercentChanged
        {
            add { this.AddEventHandler(ref this.v1ReservePlanPercentChanged, value, "v1.reserve.plan.percent_changed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ReviewApprovedEventNotification>> V1ReviewApproved
        {
            add { this.AddEventHandler(ref this.v1ReviewApproved, value, "v1.review.approved"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ReviewClosedEventNotification>> V1ReviewClosed
        {
            add { this.AddEventHandler(ref this.v1ReviewClosed, value, "v1.review.closed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1ReviewOpenedEventNotification>> V1ReviewOpened
        {
            add { this.AddEventHandler(ref this.v1ReviewOpened, value, "v1.review.opened"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SetupIntentCanceledEventNotification>> V1SetupIntentCanceled
        {
            add { this.AddEventHandler(ref this.v1SetupIntentCanceled, value, "v1.setup_intent.canceled"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SetupIntentCreatedEventNotification>> V1SetupIntentCreated
        {
            add { this.AddEventHandler(ref this.v1SetupIntentCreated, value, "v1.setup_intent.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SetupIntentProcessingEventNotification>> V1SetupIntentProcessing
        {
            add { this.AddEventHandler(ref this.v1SetupIntentProcessing, value, "v1.setup_intent.processing"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SetupIntentRequiresActionEventNotification>> V1SetupIntentRequiresAction
        {
            add { this.AddEventHandler(ref this.v1SetupIntentRequiresAction, value, "v1.setup_intent.requires_action"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SetupIntentRequiresConfirmationEventNotification>> V1SetupIntentRequiresConfirmation
        {
            add { this.AddEventHandler(ref this.v1SetupIntentRequiresConfirmation, value, "v1.setup_intent.requires_confirmation"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SetupIntentRequiresPaymentMethodEventNotification>> V1SetupIntentRequiresPaymentMethod
        {
            add { this.AddEventHandler(ref this.v1SetupIntentRequiresPaymentMethod, value, "v1.setup_intent.requires_payment_method"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SetupIntentSetupFailedEventNotification>> V1SetupIntentSetupFailed
        {
            add { this.AddEventHandler(ref this.v1SetupIntentSetupFailed, value, "v1.setup_intent.setup_failed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SetupIntentSucceededEventNotification>> V1SetupIntentSucceeded
        {
            add { this.AddEventHandler(ref this.v1SetupIntentSucceeded, value, "v1.setup_intent.succeeded"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SigmaScheduledQueryRunCreatedEventNotification>> V1SigmaScheduledQueryRunCreated
        {
            add { this.AddEventHandler(ref this.v1SigmaScheduledQueryRunCreated, value, "v1.sigma.scheduled_query_run.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SourceCanceledEventNotification>> V1SourceCanceled
        {
            add { this.AddEventHandler(ref this.v1SourceCanceled, value, "v1.source.canceled"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SourceChargeableEventNotification>> V1SourceChargeable
        {
            add { this.AddEventHandler(ref this.v1SourceChargeable, value, "v1.source.chargeable"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SourceConsumedEventNotification>> V1SourceConsumed
        {
            add { this.AddEventHandler(ref this.v1SourceConsumed, value, "v1.source.consumed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SourceFailedEventNotification>> V1SourceFailed
        {
            add { this.AddEventHandler(ref this.v1SourceFailed, value, "v1.source.failed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SourceMandateNotificationPendingEventNotification>> V1SourceMandateNotificationPending
        {
            add { this.AddEventHandler(ref this.v1SourceMandateNotificationPending, value, "v1.source.mandate_notification.pending"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SourceMandateNotificationSubmittedEventNotification>> V1SourceMandateNotificationSubmitted
        {
            add { this.AddEventHandler(ref this.v1SourceMandateNotificationSubmitted, value, "v1.source.mandate_notification.submitted"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SourceMandateRevokedEventNotification>> V1SourceMandateRevoked
        {
            add { this.AddEventHandler(ref this.v1SourceMandateRevoked, value, "v1.source.mandate_revoked"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SourcePendingEventNotification>> V1SourcePending
        {
            add { this.AddEventHandler(ref this.v1SourcePending, value, "v1.source.pending"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SourceRefundAttributesRequiredEventNotification>> V1SourceRefundAttributesRequired
        {
            add { this.AddEventHandler(ref this.v1SourceRefundAttributesRequired, value, "v1.source.refund_attributes_required"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SourceTransactionFailedEventNotification>> V1SourceTransactionFailed
        {
            add { this.AddEventHandler(ref this.v1SourceTransactionFailed, value, "v1.source.transaction.failed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SourceTransactionPendingEventNotification>> V1SourceTransactionPending
        {
            add { this.AddEventHandler(ref this.v1SourceTransactionPending, value, "v1.source.transaction.pending"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SourceTransactionSucceededEventNotification>> V1SourceTransactionSucceeded
        {
            add { this.AddEventHandler(ref this.v1SourceTransactionSucceeded, value, "v1.source.transaction.succeeded"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SubscriptionScheduleAbortedEventNotification>> V1SubscriptionScheduleAborted
        {
            add { this.AddEventHandler(ref this.v1SubscriptionScheduleAborted, value, "v1.subscription_schedule.aborted"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SubscriptionScheduleCanceledEventNotification>> V1SubscriptionScheduleCanceled
        {
            add { this.AddEventHandler(ref this.v1SubscriptionScheduleCanceled, value, "v1.subscription_schedule.canceled"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SubscriptionScheduleCompletedEventNotification>> V1SubscriptionScheduleCompleted
        {
            add { this.AddEventHandler(ref this.v1SubscriptionScheduleCompleted, value, "v1.subscription_schedule.completed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SubscriptionScheduleCreatedEventNotification>> V1SubscriptionScheduleCreated
        {
            add { this.AddEventHandler(ref this.v1SubscriptionScheduleCreated, value, "v1.subscription_schedule.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SubscriptionScheduleExpiringEventNotification>> V1SubscriptionScheduleExpiring
        {
            add { this.AddEventHandler(ref this.v1SubscriptionScheduleExpiring, value, "v1.subscription_schedule.expiring"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SubscriptionSchedulePhaseAddedEventNotification>> V1SubscriptionSchedulePhaseAdded
        {
            add { this.AddEventHandler(ref this.v1SubscriptionSchedulePhaseAdded, value, "v1.subscription_schedule.phase_added"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SubscriptionSchedulePhaseDefaultTaxRatesChangedEventNotification>> V1SubscriptionSchedulePhaseDefaultTaxRatesChanged
        {
            add { this.AddEventHandler(ref this.v1SubscriptionSchedulePhaseDefaultTaxRatesChanged, value, "v1.subscription_schedule.phase_default_tax_rates_changed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SubscriptionSchedulePhaseEndDateChangedEventNotification>> V1SubscriptionSchedulePhaseEndDateChanged
        {
            add { this.AddEventHandler(ref this.v1SubscriptionSchedulePhaseEndDateChanged, value, "v1.subscription_schedule.phase_end_date_changed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SubscriptionSchedulePhaseRemovedEventNotification>> V1SubscriptionSchedulePhaseRemoved
        {
            add { this.AddEventHandler(ref this.v1SubscriptionSchedulePhaseRemoved, value, "v1.subscription_schedule.phase_removed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SubscriptionSchedulePhaseStartedEventNotification>> V1SubscriptionSchedulePhaseStarted
        {
            add { this.AddEventHandler(ref this.v1SubscriptionSchedulePhaseStarted, value, "v1.subscription_schedule.phase_started"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SubscriptionSchedulePhaseTrialEndChangedEventNotification>> V1SubscriptionSchedulePhaseTrialEndChanged
        {
            add { this.AddEventHandler(ref this.v1SubscriptionSchedulePhaseTrialEndChanged, value, "v1.subscription_schedule.phase_trial_end_changed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SubscriptionScheduleReleasedEventNotification>> V1SubscriptionScheduleReleased
        {
            add { this.AddEventHandler(ref this.v1SubscriptionScheduleReleased, value, "v1.subscription_schedule.released"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1SubscriptionScheduleUpdatedEventNotification>> V1SubscriptionScheduleUpdated
        {
            add { this.AddEventHandler(ref this.v1SubscriptionScheduleUpdated, value, "v1.subscription_schedule.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1TaxSettingsActiveEventNotification>> V1TaxSettingsActive
        {
            add { this.AddEventHandler(ref this.v1TaxSettingsActive, value, "v1.tax.settings.active"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1TaxSettingsPendingEventNotification>> V1TaxSettingsPending
        {
            add { this.AddEventHandler(ref this.v1TaxSettingsPending, value, "v1.tax.settings.pending"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1TaxSettingsUpdatedEventNotification>> V1TaxSettingsUpdated
        {
            add { this.AddEventHandler(ref this.v1TaxSettingsUpdated, value, "v1.tax.settings.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1TaxRateActivatedEventNotification>> V1TaxRateActivated
        {
            add { this.AddEventHandler(ref this.v1TaxRateActivated, value, "v1.tax_rate.activated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1TaxRateCreatedEventNotification>> V1TaxRateCreated
        {
            add { this.AddEventHandler(ref this.v1TaxRateCreated, value, "v1.tax_rate.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1TaxRateDeactivatedEventNotification>> V1TaxRateDeactivated
        {
            add { this.AddEventHandler(ref this.v1TaxRateDeactivated, value, "v1.tax_rate.deactivated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1TaxRateUpdatedEventNotification>> V1TaxRateUpdated
        {
            add { this.AddEventHandler(ref this.v1TaxRateUpdated, value, "v1.tax_rate.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1TerminalReaderActionFailedEventNotification>> V1TerminalReaderActionFailed
        {
            add { this.AddEventHandler(ref this.v1TerminalReaderActionFailed, value, "v1.terminal.reader.action_failed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1TerminalReaderActionSucceededEventNotification>> V1TerminalReaderActionSucceeded
        {
            add { this.AddEventHandler(ref this.v1TerminalReaderActionSucceeded, value, "v1.terminal.reader.action_succeeded"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1TerminalReaderActionUpdatedEventNotification>> V1TerminalReaderActionUpdated
        {
            add { this.AddEventHandler(ref this.v1TerminalReaderActionUpdated, value, "v1.terminal.reader.action_updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1TestHelpersTestClockAdvancingEventNotification>> V1TestHelpersTestClockAdvancing
        {
            add { this.AddEventHandler(ref this.v1TestHelpersTestClockAdvancing, value, "v1.test_helpers.test_clock.advancing"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1TestHelpersTestClockCreatedEventNotification>> V1TestHelpersTestClockCreated
        {
            add { this.AddEventHandler(ref this.v1TestHelpersTestClockCreated, value, "v1.test_helpers.test_clock.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1TestHelpersTestClockDeletedEventNotification>> V1TestHelpersTestClockDeleted
        {
            add { this.AddEventHandler(ref this.v1TestHelpersTestClockDeleted, value, "v1.test_helpers.test_clock.deleted"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1TestHelpersTestClockInternalFailureEventNotification>> V1TestHelpersTestClockInternalFailure
        {
            add { this.AddEventHandler(ref this.v1TestHelpersTestClockInternalFailure, value, "v1.test_helpers.test_clock.internal_failure"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1TestHelpersTestClockReadyEventNotification>> V1TestHelpersTestClockReady
        {
            add { this.AddEventHandler(ref this.v1TestHelpersTestClockReady, value, "v1.test_helpers.test_clock.ready"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1TopupCanceledEventNotification>> V1TopupCanceled
        {
            add { this.AddEventHandler(ref this.v1TopupCanceled, value, "v1.topup.canceled"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1TopupCreatedEventNotification>> V1TopupCreated
        {
            add { this.AddEventHandler(ref this.v1TopupCreated, value, "v1.topup.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1TopupFailedEventNotification>> V1TopupFailed
        {
            add { this.AddEventHandler(ref this.v1TopupFailed, value, "v1.topup.failed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1TopupReversedEventNotification>> V1TopupReversed
        {
            add { this.AddEventHandler(ref this.v1TopupReversed, value, "v1.topup.reversed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1TopupSucceededEventNotification>> V1TopupSucceeded
        {
            add { this.AddEventHandler(ref this.v1TopupSucceeded, value, "v1.topup.succeeded"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1TransferCreatedEventNotification>> V1TransferCreated
        {
            add { this.AddEventHandler(ref this.v1TransferCreated, value, "v1.transfer.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1TransferReversedEventNotification>> V1TransferReversed
        {
            add { this.AddEventHandler(ref this.v1TransferReversed, value, "v1.transfer.reversed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1TransferUpdatedEventNotification>> V1TransferUpdated
        {
            add { this.AddEventHandler(ref this.v1TransferUpdated, value, "v1.transfer.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1TreasuryReceivedDebitFailedEventNotification>> V1TreasuryReceivedDebitFailed
        {
            add { this.AddEventHandler(ref this.v1TreasuryReceivedDebitFailed, value, "v1.treasury.received_debit.failed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V1TreasuryReceivedDebitSucceededEventNotification>> V1TreasuryReceivedDebitSucceeded
        {
            add { this.AddEventHandler(ref this.v1TreasuryReceivedDebitSucceeded, value, "v1.treasury.received_debit.succeeded"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingContractActivatedEventNotification>> V2BillingContractActivated
        {
            add { this.AddEventHandler(ref this.v2BillingContractActivated, value, "v2.billing.contract.activated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingContractCanceledEventNotification>> V2BillingContractCanceled
        {
            add { this.AddEventHandler(ref this.v2BillingContractCanceled, value, "v2.billing.contract.canceled"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingContractCollectionBlockedEventNotification>> V2BillingContractCollectionBlocked
        {
            add { this.AddEventHandler(ref this.v2BillingContractCollectionBlocked, value, "v2.billing.contract.collection_blocked"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingContractCollectionCurrentEventNotification>> V2BillingContractCollectionCurrent
        {
            add { this.AddEventHandler(ref this.v2BillingContractCollectionCurrent, value, "v2.billing.contract.collection_current"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingContractCollectionPastDueEventNotification>> V2BillingContractCollectionPastDue
        {
            add { this.AddEventHandler(ref this.v2BillingContractCollectionPastDue, value, "v2.billing.contract.collection_past_due"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingContractCollectionUnpaidEventNotification>> V2BillingContractCollectionUnpaid
        {
            add { this.AddEventHandler(ref this.v2BillingContractCollectionUnpaid, value, "v2.billing.contract.collection_unpaid"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingContractCreatedEventNotification>> V2BillingContractCreated
        {
            add { this.AddEventHandler(ref this.v2BillingContractCreated, value, "v2.billing.contract.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingContractEndedEventNotification>> V2BillingContractEnded
        {
            add { this.AddEventHandler(ref this.v2BillingContractEnded, value, "v2.billing.contract.ended"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingContractUpdatedEventNotification>> V2BillingContractUpdated
        {
            add { this.AddEventHandler(ref this.v2BillingContractUpdated, value, "v2.billing.contract.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingContractTermCreatedEventNotification>> V2BillingContractTermCreated
        {
            add { this.AddEventHandler(ref this.v2BillingContractTermCreated, value, "v2.billing.contract_term.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingContractTermDeletedEventNotification>> V2BillingContractTermDeleted
        {
            add { this.AddEventHandler(ref this.v2BillingContractTermDeleted, value, "v2.billing.contract_term.deleted"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingContractTermPricingOverrideEndedEventNotification>> V2BillingContractTermPricingOverrideEnded
        {
            add { this.AddEventHandler(ref this.v2BillingContractTermPricingOverrideEnded, value, "v2.billing.contract_term.pricing_override_ended"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingContractTermPricingOverrideStartedEventNotification>> V2BillingContractTermPricingOverrideStarted
        {
            add { this.AddEventHandler(ref this.v2BillingContractTermPricingOverrideStarted, value, "v2.billing.contract_term.pricing_override_started"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingContractTermRecurringPriceEndedEventNotification>> V2BillingContractTermRecurringPriceEnded
        {
            add { this.AddEventHandler(ref this.v2BillingContractTermRecurringPriceEnded, value, "v2.billing.contract_term.recurring_price_ended"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingContractTermRecurringPriceStartedEventNotification>> V2BillingContractTermRecurringPriceStarted
        {
            add { this.AddEventHandler(ref this.v2BillingContractTermRecurringPriceStarted, value, "v2.billing.contract_term.recurring_price_started"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingContractTermScheduledFeeServicePeriodEndedEventNotification>> V2BillingContractTermScheduledFeeServicePeriodEnded
        {
            add { this.AddEventHandler(ref this.v2BillingContractTermScheduledFeeServicePeriodEnded, value, "v2.billing.contract_term.scheduled_fee_service_period_ended"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingContractTermScheduledFeeServicePeriodStartedEventNotification>> V2BillingContractTermScheduledFeeServicePeriodStarted
        {
            add { this.AddEventHandler(ref this.v2BillingContractTermScheduledFeeServicePeriodStarted, value, "v2.billing.contract_term.scheduled_fee_service_period_started"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingContractTermUpdatedEventNotification>> V2BillingContractTermUpdated
        {
            add { this.AddEventHandler(ref this.v2BillingContractTermUpdated, value, "v2.billing.contract_term.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingLicenseFeeCreatedEventNotification>> V2BillingLicenseFeeCreated
        {
            add { this.AddEventHandler(ref this.v2BillingLicenseFeeCreated, value, "v2.billing.license_fee.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingLicenseFeeUpdatedEventNotification>> V2BillingLicenseFeeUpdated
        {
            add { this.AddEventHandler(ref this.v2BillingLicenseFeeUpdated, value, "v2.billing.license_fee.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingLicenseFeeVersionCreatedEventNotification>> V2BillingLicenseFeeVersionCreated
        {
            add { this.AddEventHandler(ref this.v2BillingLicenseFeeVersionCreated, value, "v2.billing.license_fee_version.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingLicensedItemCreatedEventNotification>> V2BillingLicensedItemCreated
        {
            add { this.AddEventHandler(ref this.v2BillingLicensedItemCreated, value, "v2.billing.licensed_item.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingLicensedItemUpdatedEventNotification>> V2BillingLicensedItemUpdated
        {
            add { this.AddEventHandler(ref this.v2BillingLicensedItemUpdated, value, "v2.billing.licensed_item.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingMeteredItemCreatedEventNotification>> V2BillingMeteredItemCreated
        {
            add { this.AddEventHandler(ref this.v2BillingMeteredItemCreated, value, "v2.billing.metered_item.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingMeteredItemUpdatedEventNotification>> V2BillingMeteredItemUpdated
        {
            add { this.AddEventHandler(ref this.v2BillingMeteredItemUpdated, value, "v2.billing.metered_item.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingPricingPlanCreatedEventNotification>> V2BillingPricingPlanCreated
        {
            add { this.AddEventHandler(ref this.v2BillingPricingPlanCreated, value, "v2.billing.pricing_plan.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingPricingPlanUpdatedEventNotification>> V2BillingPricingPlanUpdated
        {
            add { this.AddEventHandler(ref this.v2BillingPricingPlanUpdated, value, "v2.billing.pricing_plan.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingPricingPlanComponentCreatedEventNotification>> V2BillingPricingPlanComponentCreated
        {
            add { this.AddEventHandler(ref this.v2BillingPricingPlanComponentCreated, value, "v2.billing.pricing_plan_component.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingPricingPlanComponentUpdatedEventNotification>> V2BillingPricingPlanComponentUpdated
        {
            add { this.AddEventHandler(ref this.v2BillingPricingPlanComponentUpdated, value, "v2.billing.pricing_plan_component.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingPricingPlanSubscriptionCollectionAwaitingCustomerActionEventNotification>> V2BillingPricingPlanSubscriptionCollectionAwaitingCustomerAction
        {
            add { this.AddEventHandler(ref this.v2BillingPricingPlanSubscriptionCollectionAwaitingCustomerAction, value, "v2.billing.pricing_plan_subscription.collection_awaiting_customer_action"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingPricingPlanSubscriptionCollectionCurrentEventNotification>> V2BillingPricingPlanSubscriptionCollectionCurrent
        {
            add { this.AddEventHandler(ref this.v2BillingPricingPlanSubscriptionCollectionCurrent, value, "v2.billing.pricing_plan_subscription.collection_current"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingPricingPlanSubscriptionCollectionPastDueEventNotification>> V2BillingPricingPlanSubscriptionCollectionPastDue
        {
            add { this.AddEventHandler(ref this.v2BillingPricingPlanSubscriptionCollectionPastDue, value, "v2.billing.pricing_plan_subscription.collection_past_due"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingPricingPlanSubscriptionCollectionPausedEventNotification>> V2BillingPricingPlanSubscriptionCollectionPaused
        {
            add { this.AddEventHandler(ref this.v2BillingPricingPlanSubscriptionCollectionPaused, value, "v2.billing.pricing_plan_subscription.collection_paused"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingPricingPlanSubscriptionCollectionUnpaidEventNotification>> V2BillingPricingPlanSubscriptionCollectionUnpaid
        {
            add { this.AddEventHandler(ref this.v2BillingPricingPlanSubscriptionCollectionUnpaid, value, "v2.billing.pricing_plan_subscription.collection_unpaid"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingPricingPlanSubscriptionServicingActivatedEventNotification>> V2BillingPricingPlanSubscriptionServicingActivated
        {
            add { this.AddEventHandler(ref this.v2BillingPricingPlanSubscriptionServicingActivated, value, "v2.billing.pricing_plan_subscription.servicing_activated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingPricingPlanSubscriptionServicingCanceledEventNotification>> V2BillingPricingPlanSubscriptionServicingCanceled
        {
            add { this.AddEventHandler(ref this.v2BillingPricingPlanSubscriptionServicingCanceled, value, "v2.billing.pricing_plan_subscription.servicing_canceled"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingPricingPlanSubscriptionServicingPausedEventNotification>> V2BillingPricingPlanSubscriptionServicingPaused
        {
            add { this.AddEventHandler(ref this.v2BillingPricingPlanSubscriptionServicingPaused, value, "v2.billing.pricing_plan_subscription.servicing_paused"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingPricingPlanVersionCreatedEventNotification>> V2BillingPricingPlanVersionCreated
        {
            add { this.AddEventHandler(ref this.v2BillingPricingPlanVersionCreated, value, "v2.billing.pricing_plan_version.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingRateCardCreatedEventNotification>> V2BillingRateCardCreated
        {
            add { this.AddEventHandler(ref this.v2BillingRateCardCreated, value, "v2.billing.rate_card.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingRateCardUpdatedEventNotification>> V2BillingRateCardUpdated
        {
            add { this.AddEventHandler(ref this.v2BillingRateCardUpdated, value, "v2.billing.rate_card.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingRateCardCustomPricingUnitOverageRateCreatedEventNotification>> V2BillingRateCardCustomPricingUnitOverageRateCreated
        {
            add { this.AddEventHandler(ref this.v2BillingRateCardCustomPricingUnitOverageRateCreated, value, "v2.billing.rate_card_custom_pricing_unit_overage_rate.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingRateCardRateCreatedEventNotification>> V2BillingRateCardRateCreated
        {
            add { this.AddEventHandler(ref this.v2BillingRateCardRateCreated, value, "v2.billing.rate_card_rate.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingRateCardSubscriptionActivatedEventNotification>> V2BillingRateCardSubscriptionActivated
        {
            add { this.AddEventHandler(ref this.v2BillingRateCardSubscriptionActivated, value, "v2.billing.rate_card_subscription.activated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingRateCardSubscriptionCanceledEventNotification>> V2BillingRateCardSubscriptionCanceled
        {
            add { this.AddEventHandler(ref this.v2BillingRateCardSubscriptionCanceled, value, "v2.billing.rate_card_subscription.canceled"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingRateCardSubscriptionCollectionAwaitingCustomerActionEventNotification>> V2BillingRateCardSubscriptionCollectionAwaitingCustomerAction
        {
            add { this.AddEventHandler(ref this.v2BillingRateCardSubscriptionCollectionAwaitingCustomerAction, value, "v2.billing.rate_card_subscription.collection_awaiting_customer_action"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingRateCardSubscriptionCollectionCurrentEventNotification>> V2BillingRateCardSubscriptionCollectionCurrent
        {
            add { this.AddEventHandler(ref this.v2BillingRateCardSubscriptionCollectionCurrent, value, "v2.billing.rate_card_subscription.collection_current"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingRateCardSubscriptionCollectionPastDueEventNotification>> V2BillingRateCardSubscriptionCollectionPastDue
        {
            add { this.AddEventHandler(ref this.v2BillingRateCardSubscriptionCollectionPastDue, value, "v2.billing.rate_card_subscription.collection_past_due"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingRateCardSubscriptionCollectionPausedEventNotification>> V2BillingRateCardSubscriptionCollectionPaused
        {
            add { this.AddEventHandler(ref this.v2BillingRateCardSubscriptionCollectionPaused, value, "v2.billing.rate_card_subscription.collection_paused"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingRateCardSubscriptionCollectionUnpaidEventNotification>> V2BillingRateCardSubscriptionCollectionUnpaid
        {
            add { this.AddEventHandler(ref this.v2BillingRateCardSubscriptionCollectionUnpaid, value, "v2.billing.rate_card_subscription.collection_unpaid"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingRateCardSubscriptionServicingActivatedEventNotification>> V2BillingRateCardSubscriptionServicingActivated
        {
            add { this.AddEventHandler(ref this.v2BillingRateCardSubscriptionServicingActivated, value, "v2.billing.rate_card_subscription.servicing_activated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingRateCardSubscriptionServicingCanceledEventNotification>> V2BillingRateCardSubscriptionServicingCanceled
        {
            add { this.AddEventHandler(ref this.v2BillingRateCardSubscriptionServicingCanceled, value, "v2.billing.rate_card_subscription.servicing_canceled"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingRateCardSubscriptionServicingPausedEventNotification>> V2BillingRateCardSubscriptionServicingPaused
        {
            add { this.AddEventHandler(ref this.v2BillingRateCardSubscriptionServicingPaused, value, "v2.billing.rate_card_subscription.servicing_paused"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2BillingRateCardVersionCreatedEventNotification>> V2BillingRateCardVersionCreated
        {
            add { this.AddEventHandler(ref this.v2BillingRateCardVersionCreated, value, "v2.billing.rate_card_version.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CommerceProductCatalogImportsFailedEventNotification>> V2CommerceProductCatalogImportsFailed
        {
            add { this.AddEventHandler(ref this.v2CommerceProductCatalogImportsFailed, value, "v2.commerce.product_catalog.imports.failed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CommerceProductCatalogImportsProcessingEventNotification>> V2CommerceProductCatalogImportsProcessing
        {
            add { this.AddEventHandler(ref this.v2CommerceProductCatalogImportsProcessing, value, "v2.commerce.product_catalog.imports.processing"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CommerceProductCatalogImportsSucceededEventNotification>> V2CommerceProductCatalogImportsSucceeded
        {
            add { this.AddEventHandler(ref this.v2CommerceProductCatalogImportsSucceeded, value, "v2.commerce.product_catalog.imports.succeeded"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CommerceProductCatalogImportsSucceededWithErrorsEventNotification>> V2CommerceProductCatalogImportsSucceededWithErrors
        {
            add { this.AddEventHandler(ref this.v2CommerceProductCatalogImportsSucceededWithErrors, value, "v2.commerce.product_catalog.imports.succeeded_with_errors"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountClosedEventNotification>> V2CoreAccountClosed
        {
            add { this.AddEventHandler(ref this.v2CoreAccountClosed, value, "v2.core.account.closed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountConnectedEventNotification>> V2CoreAccountConnected
        {
            add { this.AddEventHandler(ref this.v2CoreAccountConnected, value, "v2.core.account.connected"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountCreatedEventNotification>> V2CoreAccountCreated
        {
            add { this.AddEventHandler(ref this.v2CoreAccountCreated, value, "v2.core.account.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountDisconnectedEventNotification>> V2CoreAccountDisconnected
        {
            add { this.AddEventHandler(ref this.v2CoreAccountDisconnected, value, "v2.core.account.disconnected"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountUpdatedEventNotification>> V2CoreAccountUpdated
        {
            add { this.AddEventHandler(ref this.v2CoreAccountUpdated, value, "v2.core.account.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountIncludingConfigurationCardCreatorCapabilityStatusUpdatedEventNotification>> V2CoreAccountIncludingConfigurationCardCreatorCapabilityStatusUpdated
        {
            add { this.AddEventHandler(ref this.v2CoreAccountIncludingConfigurationCardCreatorCapabilityStatusUpdated, value, "v2.core.account[configuration.card_creator].capability_status_updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountIncludingConfigurationCardCreatorUpdatedEventNotification>> V2CoreAccountIncludingConfigurationCardCreatorUpdated
        {
            add { this.AddEventHandler(ref this.v2CoreAccountIncludingConfigurationCardCreatorUpdated, value, "v2.core.account[configuration.card_creator].updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountIncludingConfigurationCustomerCapabilityStatusUpdatedEventNotification>> V2CoreAccountIncludingConfigurationCustomerCapabilityStatusUpdated
        {
            add { this.AddEventHandler(ref this.v2CoreAccountIncludingConfigurationCustomerCapabilityStatusUpdated, value, "v2.core.account[configuration.customer].capability_status_updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountIncludingConfigurationCustomerUpdatedEventNotification>> V2CoreAccountIncludingConfigurationCustomerUpdated
        {
            add { this.AddEventHandler(ref this.v2CoreAccountIncludingConfigurationCustomerUpdated, value, "v2.core.account[configuration.customer].updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountIncludingConfigurationMerchantCapabilityStatusUpdatedEventNotification>> V2CoreAccountIncludingConfigurationMerchantCapabilityStatusUpdated
        {
            add { this.AddEventHandler(ref this.v2CoreAccountIncludingConfigurationMerchantCapabilityStatusUpdated, value, "v2.core.account[configuration.merchant].capability_status_updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountIncludingConfigurationMerchantUpdatedEventNotification>> V2CoreAccountIncludingConfigurationMerchantUpdated
        {
            add { this.AddEventHandler(ref this.v2CoreAccountIncludingConfigurationMerchantUpdated, value, "v2.core.account[configuration.merchant].updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountIncludingConfigurationMoneyManagerCapabilityStatusUpdatedEventNotification>> V2CoreAccountIncludingConfigurationMoneyManagerCapabilityStatusUpdated
        {
            add { this.AddEventHandler(ref this.v2CoreAccountIncludingConfigurationMoneyManagerCapabilityStatusUpdated, value, "v2.core.account[configuration.money_manager].capability_status_updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountIncludingConfigurationMoneyManagerUpdatedEventNotification>> V2CoreAccountIncludingConfigurationMoneyManagerUpdated
        {
            add { this.AddEventHandler(ref this.v2CoreAccountIncludingConfigurationMoneyManagerUpdated, value, "v2.core.account[configuration.money_manager].updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountIncludingConfigurationRecipientCapabilityStatusUpdatedEventNotification>> V2CoreAccountIncludingConfigurationRecipientCapabilityStatusUpdated
        {
            add { this.AddEventHandler(ref this.v2CoreAccountIncludingConfigurationRecipientCapabilityStatusUpdated, value, "v2.core.account[configuration.recipient].capability_status_updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountIncludingConfigurationRecipientUpdatedEventNotification>> V2CoreAccountIncludingConfigurationRecipientUpdated
        {
            add { this.AddEventHandler(ref this.v2CoreAccountIncludingConfigurationRecipientUpdated, value, "v2.core.account[configuration.recipient].updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountIncludingDefaultsUpdatedEventNotification>> V2CoreAccountIncludingDefaultsUpdated
        {
            add { this.AddEventHandler(ref this.v2CoreAccountIncludingDefaultsUpdated, value, "v2.core.account[defaults].updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountIncludingFutureRequirementsUpdatedEventNotification>> V2CoreAccountIncludingFutureRequirementsUpdated
        {
            add { this.AddEventHandler(ref this.v2CoreAccountIncludingFutureRequirementsUpdated, value, "v2.core.account[future_requirements].updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountIncludingIdentityUpdatedEventNotification>> V2CoreAccountIncludingIdentityUpdated
        {
            add { this.AddEventHandler(ref this.v2CoreAccountIncludingIdentityUpdated, value, "v2.core.account[identity].updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountIncludingRequirementsUpdatedEventNotification>> V2CoreAccountIncludingRequirementsUpdated
        {
            add { this.AddEventHandler(ref this.v2CoreAccountIncludingRequirementsUpdated, value, "v2.core.account[requirements].updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountLinkReturnedEventNotification>> V2CoreAccountLinkReturned
        {
            add { this.AddEventHandler(ref this.v2CoreAccountLinkReturned, value, "v2.core.account_link.returned"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountMergeCreatedEventNotification>> V2CoreAccountMergeCreated
        {
            add { this.AddEventHandler(ref this.v2CoreAccountMergeCreated, value, "v2.core.account_merge.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountMergeFailedEventNotification>> V2CoreAccountMergeFailed
        {
            add { this.AddEventHandler(ref this.v2CoreAccountMergeFailed, value, "v2.core.account_merge.failed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountMergePendingEventNotification>> V2CoreAccountMergePending
        {
            add { this.AddEventHandler(ref this.v2CoreAccountMergePending, value, "v2.core.account_merge.pending"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountMergeRevertedEventNotification>> V2CoreAccountMergeReverted
        {
            add { this.AddEventHandler(ref this.v2CoreAccountMergeReverted, value, "v2.core.account_merge.reverted"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountMergeSucceededEventNotification>> V2CoreAccountMergeSucceeded
        {
            add { this.AddEventHandler(ref this.v2CoreAccountMergeSucceeded, value, "v2.core.account_merge.succeeded"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountMergeUpdatedEventNotification>> V2CoreAccountMergeUpdated
        {
            add { this.AddEventHandler(ref this.v2CoreAccountMergeUpdated, value, "v2.core.account_merge.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountPersonCreatedEventNotification>> V2CoreAccountPersonCreated
        {
            add { this.AddEventHandler(ref this.v2CoreAccountPersonCreated, value, "v2.core.account_person.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountPersonDeletedEventNotification>> V2CoreAccountPersonDeleted
        {
            add { this.AddEventHandler(ref this.v2CoreAccountPersonDeleted, value, "v2.core.account_person.deleted"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountPersonUpdatedEventNotification>> V2CoreAccountPersonUpdated
        {
            add { this.AddEventHandler(ref this.v2CoreAccountPersonUpdated, value, "v2.core.account_person.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountSignalsFraudulentWebsiteReadyEventNotification>> V2CoreAccountSignalsFraudulentWebsiteReady
        {
            add { this.AddEventHandler(ref this.v2CoreAccountSignalsFraudulentWebsiteReady, value, "v2.core.account_signals.fraudulent_website_ready"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreApprovalRequestApprovedEventNotification>> V2CoreApprovalRequestApproved
        {
            add { this.AddEventHandler(ref this.v2CoreApprovalRequestApproved, value, "v2.core.approval_request.approved"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreApprovalRequestCanceledEventNotification>> V2CoreApprovalRequestCanceled
        {
            add { this.AddEventHandler(ref this.v2CoreApprovalRequestCanceled, value, "v2.core.approval_request.canceled"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreApprovalRequestCreatedEventNotification>> V2CoreApprovalRequestCreated
        {
            add { this.AddEventHandler(ref this.v2CoreApprovalRequestCreated, value, "v2.core.approval_request.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreApprovalRequestExpiredEventNotification>> V2CoreApprovalRequestExpired
        {
            add { this.AddEventHandler(ref this.v2CoreApprovalRequestExpired, value, "v2.core.approval_request.expired"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreApprovalRequestFailedEventNotification>> V2CoreApprovalRequestFailed
        {
            add { this.AddEventHandler(ref this.v2CoreApprovalRequestFailed, value, "v2.core.approval_request.failed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreApprovalRequestRejectedEventNotification>> V2CoreApprovalRequestRejected
        {
            add { this.AddEventHandler(ref this.v2CoreApprovalRequestRejected, value, "v2.core.approval_request.rejected"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreApprovalRequestSucceededEventNotification>> V2CoreApprovalRequestSucceeded
        {
            add { this.AddEventHandler(ref this.v2CoreApprovalRequestSucceeded, value, "v2.core.approval_request.succeeded"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreBatchJobBatchFailedEventNotification>> V2CoreBatchJobBatchFailed
        {
            add { this.AddEventHandler(ref this.v2CoreBatchJobBatchFailed, value, "v2.core.batch_job.batch_failed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreBatchJobCanceledEventNotification>> V2CoreBatchJobCanceled
        {
            add { this.AddEventHandler(ref this.v2CoreBatchJobCanceled, value, "v2.core.batch_job.canceled"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreBatchJobCompletedEventNotification>> V2CoreBatchJobCompleted
        {
            add { this.AddEventHandler(ref this.v2CoreBatchJobCompleted, value, "v2.core.batch_job.completed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreBatchJobCreatedEventNotification>> V2CoreBatchJobCreated
        {
            add { this.AddEventHandler(ref this.v2CoreBatchJobCreated, value, "v2.core.batch_job.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreBatchJobReadyForUploadEventNotification>> V2CoreBatchJobReadyForUpload
        {
            add { this.AddEventHandler(ref this.v2CoreBatchJobReadyForUpload, value, "v2.core.batch_job.ready_for_upload"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreBatchJobTimeoutEventNotification>> V2CoreBatchJobTimeout
        {
            add { this.AddEventHandler(ref this.v2CoreBatchJobTimeout, value, "v2.core.batch_job.timeout"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreBatchJobUpdatedEventNotification>> V2CoreBatchJobUpdated
        {
            add { this.AddEventHandler(ref this.v2CoreBatchJobUpdated, value, "v2.core.batch_job.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreBatchJobUploadTimeoutEventNotification>> V2CoreBatchJobUploadTimeout
        {
            add { this.AddEventHandler(ref this.v2CoreBatchJobUploadTimeout, value, "v2.core.batch_job.upload_timeout"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreBatchJobValidatingEventNotification>> V2CoreBatchJobValidating
        {
            add { this.AddEventHandler(ref this.v2CoreBatchJobValidating, value, "v2.core.batch_job.validating"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreBatchJobValidationFailedEventNotification>> V2CoreBatchJobValidationFailed
        {
            add { this.AddEventHandler(ref this.v2CoreBatchJobValidationFailed, value, "v2.core.batch_job.validation_failed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreClaimableSandboxClaimedEventNotification>> V2CoreClaimableSandboxClaimed
        {
            add { this.AddEventHandler(ref this.v2CoreClaimableSandboxClaimed, value, "v2.core.claimable_sandbox.claimed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreClaimableSandboxCreatedEventNotification>> V2CoreClaimableSandboxCreated
        {
            add { this.AddEventHandler(ref this.v2CoreClaimableSandboxCreated, value, "v2.core.claimable_sandbox.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreClaimableSandboxExpiredEventNotification>> V2CoreClaimableSandboxExpired
        {
            add { this.AddEventHandler(ref this.v2CoreClaimableSandboxExpired, value, "v2.core.claimable_sandbox.expired"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreClaimableSandboxExpiringEventNotification>> V2CoreClaimableSandboxExpiring
        {
            add { this.AddEventHandler(ref this.v2CoreClaimableSandboxExpiring, value, "v2.core.claimable_sandbox.expiring"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreClaimableSandboxUpdatedEventNotification>> V2CoreClaimableSandboxUpdated
        {
            add { this.AddEventHandler(ref this.v2CoreClaimableSandboxUpdated, value, "v2.core.claimable_sandbox.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreEventDestinationPingEventNotification>> V2CoreEventDestinationPing
        {
            add { this.AddEventHandler(ref this.v2CoreEventDestinationPing, value, "v2.core.event_destination.ping"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthApiErrorFiringEventNotification>> V2CoreHealthApiErrorFiring
        {
            add { this.AddEventHandler(ref this.v2CoreHealthApiErrorFiring, value, "v2.core.health.api_error.firing"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthApiErrorResolvedEventNotification>> V2CoreHealthApiErrorResolved
        {
            add { this.AddEventHandler(ref this.v2CoreHealthApiErrorResolved, value, "v2.core.health.api_error.resolved"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthApiLatencyFiringEventNotification>> V2CoreHealthApiLatencyFiring
        {
            add { this.AddEventHandler(ref this.v2CoreHealthApiLatencyFiring, value, "v2.core.health.api_latency.firing"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthApiLatencyResolvedEventNotification>> V2CoreHealthApiLatencyResolved
        {
            add { this.AddEventHandler(ref this.v2CoreHealthApiLatencyResolved, value, "v2.core.health.api_latency.resolved"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthAuthorizationRateDropFiringEventNotification>> V2CoreHealthAuthorizationRateDropFiring
        {
            add { this.AddEventHandler(ref this.v2CoreHealthAuthorizationRateDropFiring, value, "v2.core.health.authorization_rate_drop.firing"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthAuthorizationRateDropResolvedEventNotification>> V2CoreHealthAuthorizationRateDropResolved
        {
            add { this.AddEventHandler(ref this.v2CoreHealthAuthorizationRateDropResolved, value, "v2.core.health.authorization_rate_drop.resolved"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthCustomPaymentMethodAdapterDegradedFiringEventNotification>> V2CoreHealthCustomPaymentMethodAdapterDegradedFiring
        {
            add { this.AddEventHandler(ref this.v2CoreHealthCustomPaymentMethodAdapterDegradedFiring, value, "v2.core.health.custom_payment_method_adapter_degraded.firing"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthCustomPaymentMethodAdapterDegradedResolvedEventNotification>> V2CoreHealthCustomPaymentMethodAdapterDegradedResolved
        {
            add { this.AddEventHandler(ref this.v2CoreHealthCustomPaymentMethodAdapterDegradedResolved, value, "v2.core.health.custom_payment_method_adapter_degraded.resolved"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthElementsErrorFiringEventNotification>> V2CoreHealthElementsErrorFiring
        {
            add { this.AddEventHandler(ref this.v2CoreHealthElementsErrorFiring, value, "v2.core.health.elements_error.firing"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthElementsErrorResolvedEventNotification>> V2CoreHealthElementsErrorResolved
        {
            add { this.AddEventHandler(ref this.v2CoreHealthElementsErrorResolved, value, "v2.core.health.elements_error.resolved"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthEventGenerationFailureResolvedEventNotification>> V2CoreHealthEventGenerationFailureResolved
        {
            add { this.AddEventHandler(ref this.v2CoreHealthEventGenerationFailureResolved, value, "v2.core.health.event_generation_failure.resolved"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthFraudRateIncreasedEventNotification>> V2CoreHealthFraudRateIncreased
        {
            add { this.AddEventHandler(ref this.v2CoreHealthFraudRateIncreased, value, "v2.core.health.fraud_rate.increased"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthInvoiceCountDroppedFiringEventNotification>> V2CoreHealthInvoiceCountDroppedFiring
        {
            add { this.AddEventHandler(ref this.v2CoreHealthInvoiceCountDroppedFiring, value, "v2.core.health.invoice_count_dropped.firing"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthInvoiceCountDroppedResolvedEventNotification>> V2CoreHealthInvoiceCountDroppedResolved
        {
            add { this.AddEventHandler(ref this.v2CoreHealthInvoiceCountDroppedResolved, value, "v2.core.health.invoice_count_dropped.resolved"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthIssuingAuthorizationRequestErrorsFiringEventNotification>> V2CoreHealthIssuingAuthorizationRequestErrorsFiring
        {
            add { this.AddEventHandler(ref this.v2CoreHealthIssuingAuthorizationRequestErrorsFiring, value, "v2.core.health.issuing_authorization_request_errors.firing"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthIssuingAuthorizationRequestErrorsResolvedEventNotification>> V2CoreHealthIssuingAuthorizationRequestErrorsResolved
        {
            add { this.AddEventHandler(ref this.v2CoreHealthIssuingAuthorizationRequestErrorsResolved, value, "v2.core.health.issuing_authorization_request_errors.resolved"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthIssuingAuthorizationRequestTimeoutFiringEventNotification>> V2CoreHealthIssuingAuthorizationRequestTimeoutFiring
        {
            add { this.AddEventHandler(ref this.v2CoreHealthIssuingAuthorizationRequestTimeoutFiring, value, "v2.core.health.issuing_authorization_request_timeout.firing"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthIssuingAuthorizationRequestTimeoutResolvedEventNotification>> V2CoreHealthIssuingAuthorizationRequestTimeoutResolved
        {
            add { this.AddEventHandler(ref this.v2CoreHealthIssuingAuthorizationRequestTimeoutResolved, value, "v2.core.health.issuing_authorization_request_timeout.resolved"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthMeterEventSummariesDelayedFiringEventNotification>> V2CoreHealthMeterEventSummariesDelayedFiring
        {
            add { this.AddEventHandler(ref this.v2CoreHealthMeterEventSummariesDelayedFiring, value, "v2.core.health.meter_event_summaries_delayed.firing"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthMeterEventSummariesDelayedResolvedEventNotification>> V2CoreHealthMeterEventSummariesDelayedResolved
        {
            add { this.AddEventHandler(ref this.v2CoreHealthMeterEventSummariesDelayedResolved, value, "v2.core.health.meter_event_summaries_delayed.resolved"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthMetronomeNotificationLatencyFiringEventNotification>> V2CoreHealthMetronomeNotificationLatencyFiring
        {
            add { this.AddEventHandler(ref this.v2CoreHealthMetronomeNotificationLatencyFiring, value, "v2.core.health.metronome_notification_latency.firing"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthMetronomeNotificationLatencyResolvedEventNotification>> V2CoreHealthMetronomeNotificationLatencyResolved
        {
            add { this.AddEventHandler(ref this.v2CoreHealthMetronomeNotificationLatencyResolved, value, "v2.core.health.metronome_notification_latency.resolved"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthPaymentMethodErrorFiringEventNotification>> V2CoreHealthPaymentMethodErrorFiring
        {
            add { this.AddEventHandler(ref this.v2CoreHealthPaymentMethodErrorFiring, value, "v2.core.health.payment_method_error.firing"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthPaymentMethodErrorResolvedEventNotification>> V2CoreHealthPaymentMethodErrorResolved
        {
            add { this.AddEventHandler(ref this.v2CoreHealthPaymentMethodErrorResolved, value, "v2.core.health.payment_method_error.resolved"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthPaymentMethodMaintenanceWindowRescheduledEventNotification>> V2CoreHealthPaymentMethodMaintenanceWindowRescheduled
        {
            add { this.AddEventHandler(ref this.v2CoreHealthPaymentMethodMaintenanceWindowRescheduled, value, "v2.core.health.payment_method_maintenance_window.rescheduled"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthPaymentMethodMaintenanceWindowScheduledEventNotification>> V2CoreHealthPaymentMethodMaintenanceWindowScheduled
        {
            add { this.AddEventHandler(ref this.v2CoreHealthPaymentMethodMaintenanceWindowScheduled, value, "v2.core.health.payment_method_maintenance_window.scheduled"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthSepaDebitDelayedFiringEventNotification>> V2CoreHealthSepaDebitDelayedFiring
        {
            add { this.AddEventHandler(ref this.v2CoreHealthSepaDebitDelayedFiring, value, "v2.core.health.sepa_debit_delayed.firing"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthSepaDebitDelayedResolvedEventNotification>> V2CoreHealthSepaDebitDelayedResolved
        {
            add { this.AddEventHandler(ref this.v2CoreHealthSepaDebitDelayedResolved, value, "v2.core.health.sepa_debit_delayed.resolved"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthTrafficVolumeDropFiringEventNotification>> V2CoreHealthTrafficVolumeDropFiring
        {
            add { this.AddEventHandler(ref this.v2CoreHealthTrafficVolumeDropFiring, value, "v2.core.health.traffic_volume_drop.firing"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthTrafficVolumeDropResolvedEventNotification>> V2CoreHealthTrafficVolumeDropResolved
        {
            add { this.AddEventHandler(ref this.v2CoreHealthTrafficVolumeDropResolved, value, "v2.core.health.traffic_volume_drop.resolved"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthWebhookLatencyFiringEventNotification>> V2CoreHealthWebhookLatencyFiring
        {
            add { this.AddEventHandler(ref this.v2CoreHealthWebhookLatencyFiring, value, "v2.core.health.webhook_latency.firing"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthWebhookLatencyResolvedEventNotification>> V2CoreHealthWebhookLatencyResolved
        {
            add { this.AddEventHandler(ref this.v2CoreHealthWebhookLatencyResolved, value, "v2.core.health.webhook_latency.resolved"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreVaultNetworkTokenActivatedEventNotification>> V2CoreVaultNetworkTokenActivated
        {
            add { this.AddEventHandler(ref this.v2CoreVaultNetworkTokenActivated, value, "v2.core.vault.network_token.activated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreVaultNetworkTokenAuthorizationRequirementsChangedEventNotification>> V2CoreVaultNetworkTokenAuthorizationRequirementsChanged
        {
            add { this.AddEventHandler(ref this.v2CoreVaultNetworkTokenAuthorizationRequirementsChanged, value, "v2.core.vault.network_token.authorization_requirements_changed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreVaultNetworkTokenDeactivatedEventNotification>> V2CoreVaultNetworkTokenDeactivated
        {
            add { this.AddEventHandler(ref this.v2CoreVaultNetworkTokenDeactivated, value, "v2.core.vault.network_token.deactivated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreVaultNetworkTokenDetailsUpdatedEventNotification>> V2CoreVaultNetworkTokenDetailsUpdated
        {
            add { this.AddEventHandler(ref this.v2CoreVaultNetworkTokenDetailsUpdated, value, "v2.core.vault.network_token.details_updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreVaultNetworkTokenSuspendedEventNotification>> V2CoreVaultNetworkTokenSuspended
        {
            add { this.AddEventHandler(ref this.v2CoreVaultNetworkTokenSuspended, value, "v2.core.vault.network_token.suspended"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreVaultNetworkTokenUnderlyingCardUpdatedEventNotification>> V2CoreVaultNetworkTokenUnderlyingCardUpdated
        {
            add { this.AddEventHandler(ref this.v2CoreVaultNetworkTokenUnderlyingCardUpdated, value, "v2.core.vault.network_token.underlying_card_updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreVaultOutboundRouteCreatedEventNotification>> V2CoreVaultOutboundRouteCreated
        {
            add { this.AddEventHandler(ref this.v2CoreVaultOutboundRouteCreated, value, "v2.core.vault.outbound_route.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreVaultOutboundRouteDeletedEventNotification>> V2CoreVaultOutboundRouteDeleted
        {
            add { this.AddEventHandler(ref this.v2CoreVaultOutboundRouteDeleted, value, "v2.core.vault.outbound_route.deleted"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2CoreVaultOutboundRouteUpdatedEventNotification>> V2CoreVaultOutboundRouteUpdated
        {
            add { this.AddEventHandler(ref this.v2CoreVaultOutboundRouteUpdated, value, "v2.core.vault.outbound_route.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2DataQueryRunCreatedEventNotification>> V2DataQueryRunCreated
        {
            add { this.AddEventHandler(ref this.v2DataQueryRunCreated, value, "v2.data.query_run.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2DataQueryRunFailedEventNotification>> V2DataQueryRunFailed
        {
            add { this.AddEventHandler(ref this.v2DataQueryRunFailed, value, "v2.data.query_run.failed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2DataQueryRunSucceededEventNotification>> V2DataQueryRunSucceeded
        {
            add { this.AddEventHandler(ref this.v2DataQueryRunSucceeded, value, "v2.data.query_run.succeeded"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2DataQueryRunUpdatedEventNotification>> V2DataQueryRunUpdated
        {
            add { this.AddEventHandler(ref this.v2DataQueryRunUpdated, value, "v2.data.query_run.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2DataReportRunCreatedEventNotification>> V2DataReportRunCreated
        {
            add { this.AddEventHandler(ref this.v2DataReportRunCreated, value, "v2.data.report_run.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2DataReportRunFailedEventNotification>> V2DataReportRunFailed
        {
            add { this.AddEventHandler(ref this.v2DataReportRunFailed, value, "v2.data.report_run.failed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2DataReportRunSucceededEventNotification>> V2DataReportRunSucceeded
        {
            add { this.AddEventHandler(ref this.v2DataReportRunSucceeded, value, "v2.data.report_run.succeeded"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2DataReportRunUpdatedEventNotification>> V2DataReportRunUpdated
        {
            add { this.AddEventHandler(ref this.v2DataReportRunUpdated, value, "v2.data.report_run.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2DataReportingQueryRunCreatedEventNotification>> V2DataReportingQueryRunCreated
        {
            add { this.AddEventHandler(ref this.v2DataReportingQueryRunCreated, value, "v2.data.reporting.query_run.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2DataReportingQueryRunFailedEventNotification>> V2DataReportingQueryRunFailed
        {
            add { this.AddEventHandler(ref this.v2DataReportingQueryRunFailed, value, "v2.data.reporting.query_run.failed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2DataReportingQueryRunSucceededEventNotification>> V2DataReportingQueryRunSucceeded
        {
            add { this.AddEventHandler(ref this.v2DataReportingQueryRunSucceeded, value, "v2.data.reporting.query_run.succeeded"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2DataReportingQueryRunUpdatedEventNotification>> V2DataReportingQueryRunUpdated
        {
            add { this.AddEventHandler(ref this.v2DataReportingQueryRunUpdated, value, "v2.data.reporting.query_run.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2ExtendExtensionRunFailedEventNotification>> V2ExtendExtensionRunFailed
        {
            add { this.AddEventHandler(ref this.v2ExtendExtensionRunFailed, value, "v2.extend.extension_run.failed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2ExtendObjectDefinitionCreatedEventNotification>> V2ExtendObjectDefinitionCreated
        {
            add { this.AddEventHandler(ref this.v2ExtendObjectDefinitionCreated, value, "v2.extend.object_definition.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2ExtendObjectDefinitionVersionCreatedEventNotification>> V2ExtendObjectDefinitionVersionCreated
        {
            add { this.AddEventHandler(ref this.v2ExtendObjectDefinitionVersionCreated, value, "v2.extend.object_definition_version.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2ExtendWorkflowRunFailedEventNotification>> V2ExtendWorkflowRunFailed
        {
            add { this.AddEventHandler(ref this.v2ExtendWorkflowRunFailed, value, "v2.extend.workflow_run.failed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2ExtendWorkflowRunStartedEventNotification>> V2ExtendWorkflowRunStarted
        {
            add { this.AddEventHandler(ref this.v2ExtendWorkflowRunStarted, value, "v2.extend.workflow_run.started"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2ExtendWorkflowRunSucceededEventNotification>> V2ExtendWorkflowRunSucceeded
        {
            add { this.AddEventHandler(ref this.v2ExtendWorkflowRunSucceeded, value, "v2.extend.workflow_run.succeeded"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2IamApiKeyCreatedEventNotification>> V2IamApiKeyCreated
        {
            add { this.AddEventHandler(ref this.v2IamApiKeyCreated, value, "v2.iam.api_key.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2IamApiKeyDefaultSecretRevealedEventNotification>> V2IamApiKeyDefaultSecretRevealed
        {
            add { this.AddEventHandler(ref this.v2IamApiKeyDefaultSecretRevealed, value, "v2.iam.api_key.default_secret_revealed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2IamApiKeyExpiredEventNotification>> V2IamApiKeyExpired
        {
            add { this.AddEventHandler(ref this.v2IamApiKeyExpired, value, "v2.iam.api_key.expired"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2IamApiKeyPermissionsUpdatedEventNotification>> V2IamApiKeyPermissionsUpdated
        {
            add { this.AddEventHandler(ref this.v2IamApiKeyPermissionsUpdated, value, "v2.iam.api_key.permissions_updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2IamApiKeyRotatedEventNotification>> V2IamApiKeyRotated
        {
            add { this.AddEventHandler(ref this.v2IamApiKeyRotated, value, "v2.iam.api_key.rotated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2IamApiKeyUpdatedEventNotification>> V2IamApiKeyUpdated
        {
            add { this.AddEventHandler(ref this.v2IamApiKeyUpdated, value, "v2.iam.api_key.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2IamStripeAccessGrantApprovedEventNotification>> V2IamStripeAccessGrantApproved
        {
            add { this.AddEventHandler(ref this.v2IamStripeAccessGrantApproved, value, "v2.iam.stripe_access_grant.approved"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2IamStripeAccessGrantCanceledEventNotification>> V2IamStripeAccessGrantCanceled
        {
            add { this.AddEventHandler(ref this.v2IamStripeAccessGrantCanceled, value, "v2.iam.stripe_access_grant.canceled"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2IamStripeAccessGrantDeniedEventNotification>> V2IamStripeAccessGrantDenied
        {
            add { this.AddEventHandler(ref this.v2IamStripeAccessGrantDenied, value, "v2.iam.stripe_access_grant.denied"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2IamStripeAccessGrantRemovedEventNotification>> V2IamStripeAccessGrantRemoved
        {
            add { this.AddEventHandler(ref this.v2IamStripeAccessGrantRemoved, value, "v2.iam.stripe_access_grant.removed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2IamStripeAccessGrantRequestedEventNotification>> V2IamStripeAccessGrantRequested
        {
            add { this.AddEventHandler(ref this.v2IamStripeAccessGrantRequested, value, "v2.iam.stripe_access_grant.requested"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2IamStripeAccessGrantUpdatedEventNotification>> V2IamStripeAccessGrantUpdated
        {
            add { this.AddEventHandler(ref this.v2IamStripeAccessGrantUpdated, value, "v2.iam.stripe_access_grant.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementAdjustmentCreatedEventNotification>> V2MoneyManagementAdjustmentCreated
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementAdjustmentCreated, value, "v2.money_management.adjustment.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementDebitDisputeFailedEventNotification>> V2MoneyManagementDebitDisputeFailed
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementDebitDisputeFailed, value, "v2.money_management.debit_dispute.failed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementDebitDisputeSubmittedEventNotification>> V2MoneyManagementDebitDisputeSubmitted
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementDebitDisputeSubmitted, value, "v2.money_management.debit_dispute.submitted"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementDebitDisputeSucceededEventNotification>> V2MoneyManagementDebitDisputeSucceeded
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementDebitDisputeSucceeded, value, "v2.money_management.debit_dispute.succeeded"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementDisputeCreatedEventNotification>> V2MoneyManagementDisputeCreated
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementDisputeCreated, value, "v2.money_management.dispute.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementDisputeLostEventNotification>> V2MoneyManagementDisputeLost
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementDisputeLost, value, "v2.money_management.dispute.lost"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementDisputeUpdatedEventNotification>> V2MoneyManagementDisputeUpdated
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementDisputeUpdated, value, "v2.money_management.dispute.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementDisputeWonEventNotification>> V2MoneyManagementDisputeWon
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementDisputeWon, value, "v2.money_management.dispute.won"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementDisputeAdjustmentCreatedEventNotification>> V2MoneyManagementDisputeAdjustmentCreated
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementDisputeAdjustmentCreated, value, "v2.money_management.dispute_adjustment.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementEarnedCreditSucceededEventNotification>> V2MoneyManagementEarnedCreditSucceeded
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementEarnedCreditSucceeded, value, "v2.money_management.earned_credit.succeeded"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementFinancialAccountCreatedEventNotification>> V2MoneyManagementFinancialAccountCreated
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementFinancialAccountCreated, value, "v2.money_management.financial_account.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementFinancialAccountUpdatedEventNotification>> V2MoneyManagementFinancialAccountUpdated
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementFinancialAccountUpdated, value, "v2.money_management.financial_account.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementFinancialAccountWalletExportCompletedEventNotification>> V2MoneyManagementFinancialAccountWalletExportCompleted
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementFinancialAccountWalletExportCompleted, value, "v2.money_management.financial_account.wallet_export.completed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementFinancialAccountWalletExportPendingEventNotification>> V2MoneyManagementFinancialAccountWalletExportPending
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementFinancialAccountWalletExportPending, value, "v2.money_management.financial_account.wallet_export.pending"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementFinancialAccountWalletExportReadyEventNotification>> V2MoneyManagementFinancialAccountWalletExportReady
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementFinancialAccountWalletExportReady, value, "v2.money_management.financial_account.wallet_export.ready"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementFinancialAccountStatementCreatedEventNotification>> V2MoneyManagementFinancialAccountStatementCreated
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementFinancialAccountStatementCreated, value, "v2.money_management.financial_account_statement.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementFinancialAccountStatementRestatedEventNotification>> V2MoneyManagementFinancialAccountStatementRestated
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementFinancialAccountStatementRestated, value, "v2.money_management.financial_account_statement.restated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementFinancialAddressActivatedEventNotification>> V2MoneyManagementFinancialAddressActivated
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementFinancialAddressActivated, value, "v2.money_management.financial_address.activated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementFinancialAddressFailedEventNotification>> V2MoneyManagementFinancialAddressFailed
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementFinancialAddressFailed, value, "v2.money_management.financial_address.failed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementFundingIntentCanceledEventNotification>> V2MoneyManagementFundingIntentCanceled
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementFundingIntentCanceled, value, "v2.money_management.funding_intent.canceled"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementFundingIntentCreatedEventNotification>> V2MoneyManagementFundingIntentCreated
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementFundingIntentCreated, value, "v2.money_management.funding_intent.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementFundingIntentProcessingEventNotification>> V2MoneyManagementFundingIntentProcessing
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementFundingIntentProcessing, value, "v2.money_management.funding_intent.processing"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementFundingIntentRequiresActionEventNotification>> V2MoneyManagementFundingIntentRequiresAction
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementFundingIntentRequiresAction, value, "v2.money_management.funding_intent.requires_action"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementFundingIntentRequiresConfirmationEventNotification>> V2MoneyManagementFundingIntentRequiresConfirmation
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementFundingIntentRequiresConfirmation, value, "v2.money_management.funding_intent.requires_confirmation"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementFundingIntentSucceededEventNotification>> V2MoneyManagementFundingIntentSucceeded
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementFundingIntentSucceeded, value, "v2.money_management.funding_intent.succeeded"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementFundingIntentUpdatedEventNotification>> V2MoneyManagementFundingIntentUpdated
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementFundingIntentUpdated, value, "v2.money_management.funding_intent.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementFundingIntentValidatingEventNotification>> V2MoneyManagementFundingIntentValidating
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementFundingIntentValidating, value, "v2.money_management.funding_intent.validating"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementInboundFundingAvailableEventNotification>> V2MoneyManagementInboundFundingAvailable
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementInboundFundingAvailable, value, "v2.money_management.inbound_funding.available"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementInboundFundingCheckFailedEventNotification>> V2MoneyManagementInboundFundingCheckFailed
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementInboundFundingCheckFailed, value, "v2.money_management.inbound_funding.check_failed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementInboundFundingCheckProcessingEventNotification>> V2MoneyManagementInboundFundingCheckProcessing
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementInboundFundingCheckProcessing, value, "v2.money_management.inbound_funding.check_processing"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementInboundFundingCheckQueuedEventNotification>> V2MoneyManagementInboundFundingCheckQueued
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementInboundFundingCheckQueued, value, "v2.money_management.inbound_funding.check_queued"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementInboundFundingCheckReturnedEventNotification>> V2MoneyManagementInboundFundingCheckReturned
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementInboundFundingCheckReturned, value, "v2.money_management.inbound_funding.check_returned"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementInboundFundingCheckSucceededEventNotification>> V2MoneyManagementInboundFundingCheckSucceeded
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementInboundFundingCheckSucceeded, value, "v2.money_management.inbound_funding.check_succeeded"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementInboundFundingCreatedEventNotification>> V2MoneyManagementInboundFundingCreated
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementInboundFundingCreated, value, "v2.money_management.inbound_funding.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementInboundFundingUpdatedEventNotification>> V2MoneyManagementInboundFundingUpdated
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementInboundFundingUpdated, value, "v2.money_management.inbound_funding.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementInboundTransferAvailableEventNotification>> V2MoneyManagementInboundTransferAvailable
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementInboundTransferAvailable, value, "v2.money_management.inbound_transfer.available"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementInboundTransferBankDebitFailedEventNotification>> V2MoneyManagementInboundTransferBankDebitFailed
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementInboundTransferBankDebitFailed, value, "v2.money_management.inbound_transfer.bank_debit_failed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementInboundTransferBankDebitProcessingEventNotification>> V2MoneyManagementInboundTransferBankDebitProcessing
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementInboundTransferBankDebitProcessing, value, "v2.money_management.inbound_transfer.bank_debit_processing"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementInboundTransferBankDebitQueuedEventNotification>> V2MoneyManagementInboundTransferBankDebitQueued
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementInboundTransferBankDebitQueued, value, "v2.money_management.inbound_transfer.bank_debit_queued"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementInboundTransferBankDebitReturnedEventNotification>> V2MoneyManagementInboundTransferBankDebitReturned
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementInboundTransferBankDebitReturned, value, "v2.money_management.inbound_transfer.bank_debit_returned"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementInboundTransferBankDebitSucceededEventNotification>> V2MoneyManagementInboundTransferBankDebitSucceeded
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementInboundTransferBankDebitSucceeded, value, "v2.money_management.inbound_transfer.bank_debit_succeeded"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementInboundTransferMandateActivatedEventNotification>> V2MoneyManagementInboundTransferMandateActivated
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementInboundTransferMandateActivated, value, "v2.money_management.inbound_transfer_mandate.activated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementInboundTransferMandateCreatedEventNotification>> V2MoneyManagementInboundTransferMandateCreated
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementInboundTransferMandateCreated, value, "v2.money_management.inbound_transfer_mandate.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementInboundTransferMandateExpiredEventNotification>> V2MoneyManagementInboundTransferMandateExpired
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementInboundTransferMandateExpired, value, "v2.money_management.inbound_transfer_mandate.expired"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementInboundTransferMandateRefusedEventNotification>> V2MoneyManagementInboundTransferMandateRefused
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementInboundTransferMandateRefused, value, "v2.money_management.inbound_transfer_mandate.refused"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementInboundTransferMandateRevokedEventNotification>> V2MoneyManagementInboundTransferMandateRevoked
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementInboundTransferMandateRevoked, value, "v2.money_management.inbound_transfer_mandate.revoked"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementOutboundPaymentCanceledEventNotification>> V2MoneyManagementOutboundPaymentCanceled
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementOutboundPaymentCanceled, value, "v2.money_management.outbound_payment.canceled"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementOutboundPaymentCreatedEventNotification>> V2MoneyManagementOutboundPaymentCreated
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementOutboundPaymentCreated, value, "v2.money_management.outbound_payment.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementOutboundPaymentFailedEventNotification>> V2MoneyManagementOutboundPaymentFailed
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementOutboundPaymentFailed, value, "v2.money_management.outbound_payment.failed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementOutboundPaymentPostedEventNotification>> V2MoneyManagementOutboundPaymentPosted
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementOutboundPaymentPosted, value, "v2.money_management.outbound_payment.posted"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementOutboundPaymentReturnedEventNotification>> V2MoneyManagementOutboundPaymentReturned
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementOutboundPaymentReturned, value, "v2.money_management.outbound_payment.returned"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementOutboundPaymentUnderReviewEventNotification>> V2MoneyManagementOutboundPaymentUnderReview
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementOutboundPaymentUnderReview, value, "v2.money_management.outbound_payment.under_review"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementOutboundPaymentUpdatedEventNotification>> V2MoneyManagementOutboundPaymentUpdated
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementOutboundPaymentUpdated, value, "v2.money_management.outbound_payment.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementOutboundTransferCanceledEventNotification>> V2MoneyManagementOutboundTransferCanceled
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementOutboundTransferCanceled, value, "v2.money_management.outbound_transfer.canceled"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementOutboundTransferCreatedEventNotification>> V2MoneyManagementOutboundTransferCreated
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementOutboundTransferCreated, value, "v2.money_management.outbound_transfer.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementOutboundTransferFailedEventNotification>> V2MoneyManagementOutboundTransferFailed
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementOutboundTransferFailed, value, "v2.money_management.outbound_transfer.failed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementOutboundTransferPostedEventNotification>> V2MoneyManagementOutboundTransferPosted
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementOutboundTransferPosted, value, "v2.money_management.outbound_transfer.posted"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementOutboundTransferReturnedEventNotification>> V2MoneyManagementOutboundTransferReturned
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementOutboundTransferReturned, value, "v2.money_management.outbound_transfer.returned"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementOutboundTransferUnderReviewEventNotification>> V2MoneyManagementOutboundTransferUnderReview
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementOutboundTransferUnderReview, value, "v2.money_management.outbound_transfer.under_review"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementOutboundTransferUpdatedEventNotification>> V2MoneyManagementOutboundTransferUpdated
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementOutboundTransferUpdated, value, "v2.money_management.outbound_transfer.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementPayoutIntentCanceledEventNotification>> V2MoneyManagementPayoutIntentCanceled
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementPayoutIntentCanceled, value, "v2.money_management.payout_intent.canceled"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementPayoutIntentCreatedEventNotification>> V2MoneyManagementPayoutIntentCreated
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementPayoutIntentCreated, value, "v2.money_management.payout_intent.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementPayoutIntentPendingEventNotification>> V2MoneyManagementPayoutIntentPending
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementPayoutIntentPending, value, "v2.money_management.payout_intent.pending"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementPayoutIntentPostedEventNotification>> V2MoneyManagementPayoutIntentPosted
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementPayoutIntentPosted, value, "v2.money_management.payout_intent.posted"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementPayoutIntentProcessingEventNotification>> V2MoneyManagementPayoutIntentProcessing
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementPayoutIntentProcessing, value, "v2.money_management.payout_intent.processing"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementPayoutIntentRequiresActionEventNotification>> V2MoneyManagementPayoutIntentRequiresAction
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementPayoutIntentRequiresAction, value, "v2.money_management.payout_intent.requires_action"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementPayoutIntentUpdatedEventNotification>> V2MoneyManagementPayoutIntentUpdated
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementPayoutIntentUpdated, value, "v2.money_management.payout_intent.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementPayoutMethodCreatedEventNotification>> V2MoneyManagementPayoutMethodCreated
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementPayoutMethodCreated, value, "v2.money_management.payout_method.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementPayoutMethodUpdatedEventNotification>> V2MoneyManagementPayoutMethodUpdated
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementPayoutMethodUpdated, value, "v2.money_management.payout_method.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementReceivedCreditAvailableEventNotification>> V2MoneyManagementReceivedCreditAvailable
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementReceivedCreditAvailable, value, "v2.money_management.received_credit.available"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementReceivedCreditFailedEventNotification>> V2MoneyManagementReceivedCreditFailed
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementReceivedCreditFailed, value, "v2.money_management.received_credit.failed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementReceivedCreditReturnedEventNotification>> V2MoneyManagementReceivedCreditReturned
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementReceivedCreditReturned, value, "v2.money_management.received_credit.returned"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementReceivedCreditSucceededEventNotification>> V2MoneyManagementReceivedCreditSucceeded
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementReceivedCreditSucceeded, value, "v2.money_management.received_credit.succeeded"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementReceivedDebitCanceledEventNotification>> V2MoneyManagementReceivedDebitCanceled
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementReceivedDebitCanceled, value, "v2.money_management.received_debit.canceled"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementReceivedDebitCreatedEventNotification>> V2MoneyManagementReceivedDebitCreated
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementReceivedDebitCreated, value, "v2.money_management.received_debit.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementReceivedDebitFailedEventNotification>> V2MoneyManagementReceivedDebitFailed
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementReceivedDebitFailed, value, "v2.money_management.received_debit.failed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementReceivedDebitPendingEventNotification>> V2MoneyManagementReceivedDebitPending
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementReceivedDebitPending, value, "v2.money_management.received_debit.pending"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementReceivedDebitScheduledEventNotification>> V2MoneyManagementReceivedDebitScheduled
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementReceivedDebitScheduled, value, "v2.money_management.received_debit.scheduled"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementReceivedDebitSucceededEventNotification>> V2MoneyManagementReceivedDebitSucceeded
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementReceivedDebitSucceeded, value, "v2.money_management.received_debit.succeeded"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementReceivedDebitUpdatedEventNotification>> V2MoneyManagementReceivedDebitUpdated
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementReceivedDebitUpdated, value, "v2.money_management.received_debit.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementReceivedDebitMandateCanceledEventNotification>> V2MoneyManagementReceivedDebitMandateCanceled
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementReceivedDebitMandateCanceled, value, "v2.money_management.received_debit_mandate.canceled"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementReceivedDebitMandateCreatedEventNotification>> V2MoneyManagementReceivedDebitMandateCreated
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementReceivedDebitMandateCreated, value, "v2.money_management.received_debit_mandate.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementReceivedDebitMandateExpiredEventNotification>> V2MoneyManagementReceivedDebitMandateExpired
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementReceivedDebitMandateExpired, value, "v2.money_management.received_debit_mandate.expired"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementReceivedDebitMandatePendingCancellationEventNotification>> V2MoneyManagementReceivedDebitMandatePendingCancellation
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementReceivedDebitMandatePendingCancellation, value, "v2.money_management.received_debit_mandate.pending_cancellation"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementReceivedDebitMandateUpdatedEventNotification>> V2MoneyManagementReceivedDebitMandateUpdated
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementReceivedDebitMandateUpdated, value, "v2.money_management.received_debit_mandate.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementRecipientVerificationCreatedEventNotification>> V2MoneyManagementRecipientVerificationCreated
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementRecipientVerificationCreated, value, "v2.money_management.recipient_verification.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementRecipientVerificationUpdatedEventNotification>> V2MoneyManagementRecipientVerificationUpdated
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementRecipientVerificationUpdated, value, "v2.money_management.recipient_verification.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementRewardProgramRewardEarnedEventNotification>> V2MoneyManagementRewardProgramRewardEarned
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementRewardProgramRewardEarned, value, "v2.money_management.reward_program.reward_earned"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementRewardProgramRewardReversedEventNotification>> V2MoneyManagementRewardProgramRewardReversed
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementRewardProgramRewardReversed, value, "v2.money_management.reward_program.reward_reversed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementSpendingMandateCanceledEventNotification>> V2MoneyManagementSpendingMandateCanceled
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementSpendingMandateCanceled, value, "v2.money_management.spending_mandate.canceled"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementSpendingMandateCreatedEventNotification>> V2MoneyManagementSpendingMandateCreated
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementSpendingMandateCreated, value, "v2.money_management.spending_mandate.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementSpendingMandateExpiredEventNotification>> V2MoneyManagementSpendingMandateExpired
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementSpendingMandateExpired, value, "v2.money_management.spending_mandate.expired"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementSpendingMandatePendingCancellationEventNotification>> V2MoneyManagementSpendingMandatePendingCancellation
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementSpendingMandatePendingCancellation, value, "v2.money_management.spending_mandate.pending_cancellation"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementSpendingMandateUpdatedEventNotification>> V2MoneyManagementSpendingMandateUpdated
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementSpendingMandateUpdated, value, "v2.money_management.spending_mandate.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementTransactionCreatedEventNotification>> V2MoneyManagementTransactionCreated
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementTransactionCreated, value, "v2.money_management.transaction.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementTransactionUpdatedEventNotification>> V2MoneyManagementTransactionUpdated
        {
            add { this.AddEventHandler(ref this.v2MoneyManagementTransactionUpdated, value, "v2.money_management.transaction.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2OrchestratedCommerceAgreementConfirmedEventNotification>> V2OrchestratedCommerceAgreementConfirmed
        {
            add { this.AddEventHandler(ref this.v2OrchestratedCommerceAgreementConfirmed, value, "v2.orchestrated_commerce.agreement.confirmed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2OrchestratedCommerceAgreementCreatedEventNotification>> V2OrchestratedCommerceAgreementCreated
        {
            add { this.AddEventHandler(ref this.v2OrchestratedCommerceAgreementCreated, value, "v2.orchestrated_commerce.agreement.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2OrchestratedCommerceAgreementPartiallyConfirmedEventNotification>> V2OrchestratedCommerceAgreementPartiallyConfirmed
        {
            add { this.AddEventHandler(ref this.v2OrchestratedCommerceAgreementPartiallyConfirmed, value, "v2.orchestrated_commerce.agreement.partially_confirmed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2OrchestratedCommerceAgreementTerminatedEventNotification>> V2OrchestratedCommerceAgreementTerminated
        {
            add { this.AddEventHandler(ref this.v2OrchestratedCommerceAgreementTerminated, value, "v2.orchestrated_commerce.agreement.terminated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2PaymentsOffSessionPaymentAttemptFailedEventNotification>> V2PaymentsOffSessionPaymentAttemptFailed
        {
            add { this.AddEventHandler(ref this.v2PaymentsOffSessionPaymentAttemptFailed, value, "v2.payments.off_session_payment.attempt_failed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2PaymentsOffSessionPaymentAttemptStartedEventNotification>> V2PaymentsOffSessionPaymentAttemptStarted
        {
            add { this.AddEventHandler(ref this.v2PaymentsOffSessionPaymentAttemptStarted, value, "v2.payments.off_session_payment.attempt_started"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2PaymentsOffSessionPaymentCanceledEventNotification>> V2PaymentsOffSessionPaymentCanceled
        {
            add { this.AddEventHandler(ref this.v2PaymentsOffSessionPaymentCanceled, value, "v2.payments.off_session_payment.canceled"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2PaymentsOffSessionPaymentCreatedEventNotification>> V2PaymentsOffSessionPaymentCreated
        {
            add { this.AddEventHandler(ref this.v2PaymentsOffSessionPaymentCreated, value, "v2.payments.off_session_payment.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2PaymentsOffSessionPaymentFailedEventNotification>> V2PaymentsOffSessionPaymentFailed
        {
            add { this.AddEventHandler(ref this.v2PaymentsOffSessionPaymentFailed, value, "v2.payments.off_session_payment.failed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2PaymentsOffSessionPaymentPausedEventNotification>> V2PaymentsOffSessionPaymentPaused
        {
            add { this.AddEventHandler(ref this.v2PaymentsOffSessionPaymentPaused, value, "v2.payments.off_session_payment.paused"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2PaymentsOffSessionPaymentResumedEventNotification>> V2PaymentsOffSessionPaymentResumed
        {
            add { this.AddEventHandler(ref this.v2PaymentsOffSessionPaymentResumed, value, "v2.payments.off_session_payment.resumed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2PaymentsOffSessionPaymentSucceededEventNotification>> V2PaymentsOffSessionPaymentSucceeded
        {
            add { this.AddEventHandler(ref this.v2PaymentsOffSessionPaymentSucceeded, value, "v2.payments.off_session_payment.succeeded"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2PaymentsSettlementAllocationIntentCanceledEventNotification>> V2PaymentsSettlementAllocationIntentCanceled
        {
            add { this.AddEventHandler(ref this.v2PaymentsSettlementAllocationIntentCanceled, value, "v2.payments.settlement_allocation_intent.canceled"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2PaymentsSettlementAllocationIntentCreatedEventNotification>> V2PaymentsSettlementAllocationIntentCreated
        {
            add { this.AddEventHandler(ref this.v2PaymentsSettlementAllocationIntentCreated, value, "v2.payments.settlement_allocation_intent.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2PaymentsSettlementAllocationIntentErroredEventNotification>> V2PaymentsSettlementAllocationIntentErrored
        {
            add { this.AddEventHandler(ref this.v2PaymentsSettlementAllocationIntentErrored, value, "v2.payments.settlement_allocation_intent.errored"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2PaymentsSettlementAllocationIntentFundsNotReceivedEventNotification>> V2PaymentsSettlementAllocationIntentFundsNotReceived
        {
            add { this.AddEventHandler(ref this.v2PaymentsSettlementAllocationIntentFundsNotReceived, value, "v2.payments.settlement_allocation_intent.funds_not_received"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2PaymentsSettlementAllocationIntentMatchedEventNotification>> V2PaymentsSettlementAllocationIntentMatched
        {
            add { this.AddEventHandler(ref this.v2PaymentsSettlementAllocationIntentMatched, value, "v2.payments.settlement_allocation_intent.matched"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2PaymentsSettlementAllocationIntentNotFoundEventNotification>> V2PaymentsSettlementAllocationIntentNotFound
        {
            add { this.AddEventHandler(ref this.v2PaymentsSettlementAllocationIntentNotFound, value, "v2.payments.settlement_allocation_intent.not_found"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2PaymentsSettlementAllocationIntentSettledEventNotification>> V2PaymentsSettlementAllocationIntentSettled
        {
            add { this.AddEventHandler(ref this.v2PaymentsSettlementAllocationIntentSettled, value, "v2.payments.settlement_allocation_intent.settled"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2PaymentsSettlementAllocationIntentSubmittedEventNotification>> V2PaymentsSettlementAllocationIntentSubmitted
        {
            add { this.AddEventHandler(ref this.v2PaymentsSettlementAllocationIntentSubmitted, value, "v2.payments.settlement_allocation_intent.submitted"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2PaymentsSettlementAllocationIntentSplitCanceledEventNotification>> V2PaymentsSettlementAllocationIntentSplitCanceled
        {
            add { this.AddEventHandler(ref this.v2PaymentsSettlementAllocationIntentSplitCanceled, value, "v2.payments.settlement_allocation_intent_split.canceled"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2PaymentsSettlementAllocationIntentSplitCreatedEventNotification>> V2PaymentsSettlementAllocationIntentSplitCreated
        {
            add { this.AddEventHandler(ref this.v2PaymentsSettlementAllocationIntentSplitCreated, value, "v2.payments.settlement_allocation_intent_split.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2PaymentsSettlementAllocationIntentSplitSettledEventNotification>> V2PaymentsSettlementAllocationIntentSplitSettled
        {
            add { this.AddEventHandler(ref this.v2PaymentsSettlementAllocationIntentSplitSettled, value, "v2.payments.settlement_allocation_intent_split.settled"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2ReportingReportRunCreatedEventNotification>> V2ReportingReportRunCreated
        {
            add { this.AddEventHandler(ref this.v2ReportingReportRunCreated, value, "v2.reporting.report_run.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2ReportingReportRunFailedEventNotification>> V2ReportingReportRunFailed
        {
            add { this.AddEventHandler(ref this.v2ReportingReportRunFailed, value, "v2.reporting.report_run.failed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2ReportingReportRunSucceededEventNotification>> V2ReportingReportRunSucceeded
        {
            add { this.AddEventHandler(ref this.v2ReportingReportRunSucceeded, value, "v2.reporting.report_run.succeeded"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2ReportingReportRunUpdatedEventNotification>> V2ReportingReportRunUpdated
        {
            add { this.AddEventHandler(ref this.v2ReportingReportRunUpdated, value, "v2.reporting.report_run.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2RiskEvaluationOutcomeDelinquencyReadyEventNotification>> V2RiskEvaluationOutcomeDelinquencyReady
        {
            add { this.AddEventHandler(ref this.v2RiskEvaluationOutcomeDelinquencyReady, value, "v2.risk.evaluation_outcome.delinquency_ready"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2SignalsAccountEvaluationCompleteEventNotification>> V2SignalsAccountEvaluationComplete
        {
            add { this.AddEventHandler(ref this.v2SignalsAccountEvaluationComplete, value, "v2.signals.account_evaluation.complete"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2SignalsAccountSignalCustomerRiskReadyEventNotification>> V2SignalsAccountSignalCustomerRiskReady
        {
            add { this.AddEventHandler(ref this.v2SignalsAccountSignalCustomerRiskReady, value, "v2.signals.account_signal.customer_risk_ready"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2SignalsAccountSignalFraudulentMerchantReadyEventNotification>> V2SignalsAccountSignalFraudulentMerchantReady
        {
            add { this.AddEventHandler(ref this.v2SignalsAccountSignalFraudulentMerchantReady, value, "v2.signals.account_signal.fraudulent_merchant_ready"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2SignalsAccountSignalFraudulentWebsiteReadyEventNotification>> V2SignalsAccountSignalFraudulentWebsiteReady
        {
            add { this.AddEventHandler(ref this.v2SignalsAccountSignalFraudulentWebsiteReady, value, "v2.signals.account_signal.fraudulent_website_ready"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2SignalsAccountSignalMerchantDelinquencyReadyEventNotification>> V2SignalsAccountSignalMerchantDelinquencyReady
        {
            add { this.AddEventHandler(ref this.v2SignalsAccountSignalMerchantDelinquencyReady, value, "v2.signals.account_signal.merchant_delinquency_ready"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2SignalsAccountSignalPaymentDelinquencyExposureReadyEventNotification>> V2SignalsAccountSignalPaymentDelinquencyExposureReady
        {
            add { this.AddEventHandler(ref this.v2SignalsAccountSignalPaymentDelinquencyExposureReady, value, "v2.signals.account_signal.payment_delinquency_exposure_ready"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2SignalsPaymentRetryEvaluationCanceledEventNotification>> V2SignalsPaymentRetryEvaluationCanceled
        {
            add { this.AddEventHandler(ref this.v2SignalsPaymentRetryEvaluationCanceled, value, "v2.signals.payment_retry_evaluation.canceled"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2SignalsPaymentRetryEvaluationCompletedEventNotification>> V2SignalsPaymentRetryEvaluationCompleted
        {
            add { this.AddEventHandler(ref this.v2SignalsPaymentRetryEvaluationCompleted, value, "v2.signals.payment_retry_evaluation.completed"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2SignalsPaymentRetryEvaluationCreatedEventNotification>> V2SignalsPaymentRetryEvaluationCreated
        {
            add { this.AddEventHandler(ref this.v2SignalsPaymentRetryEvaluationCreated, value, "v2.signals.payment_retry_evaluation.created"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2SignalsPaymentRetryEvaluationExpiredEventNotification>> V2SignalsPaymentRetryEvaluationExpired
        {
            add { this.AddEventHandler(ref this.v2SignalsPaymentRetryEvaluationExpired, value, "v2.signals.payment_retry_evaluation.expired"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2SignalsPaymentRetryEvaluationUpdatedEventNotification>> V2SignalsPaymentRetryEvaluationUpdated
        {
            add { this.AddEventHandler(ref this.v2SignalsPaymentRetryEvaluationUpdated, value, "v2.signals.payment_retry_evaluation.updated"); }
            remove { this.RemoveEventHandler(); }
        }

        public event EventHandler<StripeEventNotificationEventArgs<Stripe.Events.V2SignalsPaymentRetryEvaluationsRetryRecommendedEventNotification>> V2SignalsPaymentRetryEvaluationsRetryRecommended
        {
            add { this.AddEventHandler(ref this.v2SignalsPaymentRetryEvaluationsRetryRecommended, value, "v2.signals.payment_retry_evaluations.retry_recommended"); }
            remove { this.RemoveEventHandler(); }
        }

        // public-event-handlers: The end of the section generated from our OpenAPI spec

        /// <summary>
        /// A callback that runs before any event-specific callbacks. A useful place for
        /// event-agnostic logic, such as logging or checking for
        /// <see href="https://docs.stripe.com/webhooks#handle-duplicate-events">duplicate event deliveries</see>.
        ///
        /// The callback receives the parsed event notification and the context-scoped client.
        /// Setting <see cref="StripePreHandleEventNotificationEventArgs.Cancel"/> to <c>true</c>
        /// returns from <c>Handle</c> once the preHandle callback finishes, so further callbacks are called.
        /// </summary>
        public event EventHandler<StripePreHandleEventNotificationEventArgs> PreHandle
        {
            add
            {
                if (value == null)
                {
                    throw new ArgumentNullException(nameof(value));
                }

                this.AssertHasntHandled();

                if (this.preHandleCallback != null)
                {
                    throw new InvalidOperationException("A PreHandle callback is already registered");
                }

                this.preHandleCallback = value;
            }

            remove
            {
                this.RemoveEventHandler();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether this handler has already handled an event.
        /// Registering a callback afterwards is refused, since callbacks are expected to be
        /// registered once at startup; doing so later indicates a bug.
        ///
        /// Set naiively rather than with a lock: we expect registration to happen synchronously
        /// at startup and handling to happen afterwards, so a race here is not a real concern.
        /// </summary>
        protected bool HasHandledEvent { get; set; }

        /// <summary>
        /// Returns a sorted list of event types that have registered handlers.
        /// </summary>
        /// <returns></returns>
        public List<string> HandledEventTypes()
        {
            var events = new List<string>(this.handledEventTypes);
            events.Sort();
            return events;
        }

        /// <summary>
        /// Throws if callbacks can no longer be registered. Callbacks are expected to be
        /// registered once at startup, so registering anything after handling has begun
        /// indicates a bug.
        /// </summary>
        /// <exception cref="InvalidOperationException">
        /// Thrown if <c>Handle</c> has already been called.
        /// </exception>
        private void AssertHasntHandled()
        {
            if (this.HasHandledEvent)
            {
                throw new InvalidOperationException("Cannot register new callbacks after an event has been handled. This is indicative of a bug.");
            }
        }

        /// <summary>
        /// Dispatches the event with the event's StripeContext by creating a new client instance.
        /// </summary>
        /// <param name="eventNotification">The event notification to dispatch.</param>
        protected void DispatchEventWithContext(V2.Core.EventNotification eventNotification)
        {
            if (eventNotification == null)
            {
                throw new ArgumentNullException(nameof(eventNotification));
            }

            // Build a client scoped to this event's own context, with Stripe-Account cleared
            // (see StripeClient.WithStripeContext). Rebind the notification's own Client to it
            // too, so that callbacks can call eventNotification.FetchEvent()/FetchRelatedObject()
            // directly and still get the same context-scoped behavior as the separate Client
            // passed alongside it in the event args.
            var eventClient = this.client.WithStripeContext(eventNotification.Context);
            eventNotification.Client = eventClient;

            this.DispatchEvent(eventNotification, eventClient);
        }

        /// <summary>
        /// Centralizes the logic for adding event handlers.
        ///
        /// Rejects a null callback rather than storing it. C# permits <c>SomeEvent += null</c>,
        /// which would otherwise record the event type as handled while leaving the backing
        /// delegate null — dispatch would then take the registered branch (bypassing the
        /// fallback) and throw a NullReferenceException far from the offending registration.
        /// </summary>
        private void AddEventHandler<T>(ref EventHandler<T> handler, EventHandler<T> value, string eventType)
        where T : EventArgs
        {
            if (value == null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            this.AssertHasntHandled();

            if (this.handledEventTypes.Add(eventType))
            {
                handler = value;
            }
            else
            {
                throw new InvalidOperationException($"Callback for event type '{eventType}' is already registered");
            }
        }

        /// <summary>
        /// Centralizes the logic for removing event handlers.
        /// </summary>
        private void RemoveEventHandler()
        {
            throw new InvalidOperationException("Removing callbacks is not supported.");
        }

        private void DispatchEvent(V2.Core.EventNotification eventNotification, StripeClient client)
        {
            if (eventNotification == null)
            {
                throw new ArgumentNullException(nameof(eventNotification));
            }

            if (this.preHandleCallback != null)
            {
                var preHandleArgs = new StripePreHandleEventNotificationEventArgs(eventNotification, client);
                this.preHandleCallback.Invoke(this, preHandleArgs);

                if (preHandleArgs.Cancel)
                {
                    return;
                }
            }

            if (this.handledEventTypes.Contains(eventNotification.Type))
            {
                // Known event type; dispatch to the appropriate handler
                if (false)
                {
                    // so all of our generated handlers can be `else if`s
                }

                // event-handler-dispatch: The beginning of the section generated from our OpenAPI spec
                else if (eventNotification is Stripe.Events.V1AccountApplicationAuthorizedEventNotification)
                {
                    this.v1AccountApplicationAuthorized.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1AccountApplicationAuthorizedEventNotification>((Stripe.Events.V1AccountApplicationAuthorizedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1AccountApplicationDeauthorizedEventNotification)
                {
                    this.v1AccountApplicationDeauthorized.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1AccountApplicationDeauthorizedEventNotification>((Stripe.Events.V1AccountApplicationDeauthorizedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1AccountBusinessTypeChangedEventNotification)
                {
                    this.v1AccountBusinessTypeChanged.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1AccountBusinessTypeChangedEventNotification>((Stripe.Events.V1AccountBusinessTypeChangedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1AccountDetailsSubmittedEventNotification)
                {
                    this.v1AccountDetailsSubmitted.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1AccountDetailsSubmittedEventNotification>((Stripe.Events.V1AccountDetailsSubmittedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1AccountExternalAccountCreatedEventNotification)
                {
                    this.v1AccountExternalAccountCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1AccountExternalAccountCreatedEventNotification>((Stripe.Events.V1AccountExternalAccountCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1AccountExternalAccountDefaultForCurrencyChangedEventNotification)
                {
                    this.v1AccountExternalAccountDefaultForCurrencyChanged.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1AccountExternalAccountDefaultForCurrencyChangedEventNotification>((Stripe.Events.V1AccountExternalAccountDefaultForCurrencyChangedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1AccountExternalAccountDeletedEventNotification)
                {
                    this.v1AccountExternalAccountDeleted.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1AccountExternalAccountDeletedEventNotification>((Stripe.Events.V1AccountExternalAccountDeletedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1AccountExternalAccountErroredEventNotification)
                {
                    this.v1AccountExternalAccountErrored.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1AccountExternalAccountErroredEventNotification>((Stripe.Events.V1AccountExternalAccountErroredEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1AccountExternalAccountPayoutMethodAddedEventNotification)
                {
                    this.v1AccountExternalAccountPayoutMethodAdded.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1AccountExternalAccountPayoutMethodAddedEventNotification>((Stripe.Events.V1AccountExternalAccountPayoutMethodAddedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1AccountExternalAccountPayoutMethodRemovedEventNotification)
                {
                    this.v1AccountExternalAccountPayoutMethodRemoved.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1AccountExternalAccountPayoutMethodRemovedEventNotification>((Stripe.Events.V1AccountExternalAccountPayoutMethodRemovedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1AccountExternalAccountTokenizedAccountNumberDeactivatedEventNotification)
                {
                    this.v1AccountExternalAccountTokenizedAccountNumberDeactivated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1AccountExternalAccountTokenizedAccountNumberDeactivatedEventNotification>((Stripe.Events.V1AccountExternalAccountTokenizedAccountNumberDeactivatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1AccountExternalAccountUpdatedEventNotification)
                {
                    this.v1AccountExternalAccountUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1AccountExternalAccountUpdatedEventNotification>((Stripe.Events.V1AccountExternalAccountUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1AccountExternalAccountVerificationFailedEventNotification)
                {
                    this.v1AccountExternalAccountVerificationFailed.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1AccountExternalAccountVerificationFailedEventNotification>((Stripe.Events.V1AccountExternalAccountVerificationFailedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1AccountRequirementsChangedEventNotification)
                {
                    this.v1AccountRequirementsChanged.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1AccountRequirementsChangedEventNotification>((Stripe.Events.V1AccountRequirementsChangedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1AccountTosAcceptanceChangedEventNotification)
                {
                    this.v1AccountTosAcceptanceChanged.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1AccountTosAcceptanceChangedEventNotification>((Stripe.Events.V1AccountTosAcceptanceChangedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1AccountUpdatedEventNotification)
                {
                    this.v1AccountUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1AccountUpdatedEventNotification>((Stripe.Events.V1AccountUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1AccountSignalsIncludingDelinquencyCreatedEventNotification)
                {
                    this.v1AccountSignalsIncludingDelinquencyCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1AccountSignalsIncludingDelinquencyCreatedEventNotification>((Stripe.Events.V1AccountSignalsIncludingDelinquencyCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1ApplicationFeeCreatedEventNotification)
                {
                    this.v1ApplicationFeeCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1ApplicationFeeCreatedEventNotification>((Stripe.Events.V1ApplicationFeeCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1ApplicationFeeRefundUpdatedEventNotification)
                {
                    this.v1ApplicationFeeRefundUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1ApplicationFeeRefundUpdatedEventNotification>((Stripe.Events.V1ApplicationFeeRefundUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1ApplicationFeeRefundedEventNotification)
                {
                    this.v1ApplicationFeeRefunded.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1ApplicationFeeRefundedEventNotification>((Stripe.Events.V1ApplicationFeeRefundedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1BalanceAvailableEventNotification)
                {
                    this.v1BalanceAvailable.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1BalanceAvailableEventNotification>((Stripe.Events.V1BalanceAvailableEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1BalanceSettingsUpdatedEventNotification)
                {
                    this.v1BalanceSettingsUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1BalanceSettingsUpdatedEventNotification>((Stripe.Events.V1BalanceSettingsUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1BillingAlertTriggeredEventNotification)
                {
                    this.v1BillingAlertTriggered.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1BillingAlertTriggeredEventNotification>((Stripe.Events.V1BillingAlertTriggeredEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1BillingCreditBalanceTransactionCreatedEventNotification)
                {
                    this.v1BillingCreditBalanceTransactionCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1BillingCreditBalanceTransactionCreatedEventNotification>((Stripe.Events.V1BillingCreditBalanceTransactionCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1BillingCreditGrantCreatedEventNotification)
                {
                    this.v1BillingCreditGrantCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1BillingCreditGrantCreatedEventNotification>((Stripe.Events.V1BillingCreditGrantCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1BillingCreditGrantExpiresAtChangedEventNotification)
                {
                    this.v1BillingCreditGrantExpiresAtChanged.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1BillingCreditGrantExpiresAtChangedEventNotification>((Stripe.Events.V1BillingCreditGrantExpiresAtChangedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1BillingCreditGrantUpdatedEventNotification)
                {
                    this.v1BillingCreditGrantUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1BillingCreditGrantUpdatedEventNotification>((Stripe.Events.V1BillingCreditGrantUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1BillingCreditGrantVoidedEventNotification)
                {
                    this.v1BillingCreditGrantVoided.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1BillingCreditGrantVoidedEventNotification>((Stripe.Events.V1BillingCreditGrantVoidedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1BillingMeterCreatedEventNotification)
                {
                    this.v1BillingMeterCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1BillingMeterCreatedEventNotification>((Stripe.Events.V1BillingMeterCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1BillingMeterDeactivatedEventNotification)
                {
                    this.v1BillingMeterDeactivated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1BillingMeterDeactivatedEventNotification>((Stripe.Events.V1BillingMeterDeactivatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1BillingMeterErrorReportTriggeredEventNotification)
                {
                    this.v1BillingMeterErrorReportTriggered.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1BillingMeterErrorReportTriggeredEventNotification>((Stripe.Events.V1BillingMeterErrorReportTriggeredEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1BillingMeterNoMeterFoundEventNotification)
                {
                    this.v1BillingMeterNoMeterFound.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1BillingMeterNoMeterFoundEventNotification>((Stripe.Events.V1BillingMeterNoMeterFoundEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1BillingMeterReactivatedEventNotification)
                {
                    this.v1BillingMeterReactivated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1BillingMeterReactivatedEventNotification>((Stripe.Events.V1BillingMeterReactivatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1BillingMeterUpdatedEventNotification)
                {
                    this.v1BillingMeterUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1BillingMeterUpdatedEventNotification>((Stripe.Events.V1BillingMeterUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1BillingPortalConfigurationCreatedEventNotification)
                {
                    this.v1BillingPortalConfigurationCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1BillingPortalConfigurationCreatedEventNotification>((Stripe.Events.V1BillingPortalConfigurationCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1BillingPortalConfigurationDeactivatedEventNotification)
                {
                    this.v1BillingPortalConfigurationDeactivated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1BillingPortalConfigurationDeactivatedEventNotification>((Stripe.Events.V1BillingPortalConfigurationDeactivatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1BillingPortalConfigurationFeaturesChangedEventNotification)
                {
                    this.v1BillingPortalConfigurationFeaturesChanged.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1BillingPortalConfigurationFeaturesChangedEventNotification>((Stripe.Events.V1BillingPortalConfigurationFeaturesChangedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1BillingPortalConfigurationReactivatedEventNotification)
                {
                    this.v1BillingPortalConfigurationReactivated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1BillingPortalConfigurationReactivatedEventNotification>((Stripe.Events.V1BillingPortalConfigurationReactivatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1BillingPortalConfigurationUpdatedEventNotification)
                {
                    this.v1BillingPortalConfigurationUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1BillingPortalConfigurationUpdatedEventNotification>((Stripe.Events.V1BillingPortalConfigurationUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1BillingPortalSessionCreatedEventNotification)
                {
                    this.v1BillingPortalSessionCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1BillingPortalSessionCreatedEventNotification>((Stripe.Events.V1BillingPortalSessionCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1CapabilityActiveEventNotification)
                {
                    this.v1CapabilityActive.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1CapabilityActiveEventNotification>((Stripe.Events.V1CapabilityActiveEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1CapabilityInactiveEventNotification)
                {
                    this.v1CapabilityInactive.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1CapabilityInactiveEventNotification>((Stripe.Events.V1CapabilityInactiveEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1CapabilityRequirementsChangedEventNotification)
                {
                    this.v1CapabilityRequirementsChanged.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1CapabilityRequirementsChangedEventNotification>((Stripe.Events.V1CapabilityRequirementsChangedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1CapabilityUnrequestedEventNotification)
                {
                    this.v1CapabilityUnrequested.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1CapabilityUnrequestedEventNotification>((Stripe.Events.V1CapabilityUnrequestedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1CapabilityUpdatedEventNotification)
                {
                    this.v1CapabilityUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1CapabilityUpdatedEventNotification>((Stripe.Events.V1CapabilityUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1CashBalanceFundsAvailableEventNotification)
                {
                    this.v1CashBalanceFundsAvailable.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1CashBalanceFundsAvailableEventNotification>((Stripe.Events.V1CashBalanceFundsAvailableEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1ChargeBalanceTransactionCreatedEventNotification)
                {
                    this.v1ChargeBalanceTransactionCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1ChargeBalanceTransactionCreatedEventNotification>((Stripe.Events.V1ChargeBalanceTransactionCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1ChargeCapturedEventNotification)
                {
                    this.v1ChargeCaptured.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1ChargeCapturedEventNotification>((Stripe.Events.V1ChargeCapturedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1ChargeDisputeAppealNeedsResponseEventNotification)
                {
                    this.v1ChargeDisputeAppealNeedsResponse.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1ChargeDisputeAppealNeedsResponseEventNotification>((Stripe.Events.V1ChargeDisputeAppealNeedsResponseEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1ChargeDisputeAppealUnderReviewEventNotification)
                {
                    this.v1ChargeDisputeAppealUnderReview.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1ChargeDisputeAppealUnderReviewEventNotification>((Stripe.Events.V1ChargeDisputeAppealUnderReviewEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1ChargeDisputeClosedEventNotification)
                {
                    this.v1ChargeDisputeClosed.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1ChargeDisputeClosedEventNotification>((Stripe.Events.V1ChargeDisputeClosedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1ChargeDisputeCreatedEventNotification)
                {
                    this.v1ChargeDisputeCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1ChargeDisputeCreatedEventNotification>((Stripe.Events.V1ChargeDisputeCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1ChargeDisputeEnhancedEligibilityChangedEventNotification)
                {
                    this.v1ChargeDisputeEnhancedEligibilityChanged.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1ChargeDisputeEnhancedEligibilityChangedEventNotification>((Stripe.Events.V1ChargeDisputeEnhancedEligibilityChangedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1ChargeDisputeEvidenceDueByChangedEventNotification)
                {
                    this.v1ChargeDisputeEvidenceDueByChanged.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1ChargeDisputeEvidenceDueByChangedEventNotification>((Stripe.Events.V1ChargeDisputeEvidenceDueByChangedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1ChargeDisputeFundsReinstatedEventNotification)
                {
                    this.v1ChargeDisputeFundsReinstated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1ChargeDisputeFundsReinstatedEventNotification>((Stripe.Events.V1ChargeDisputeFundsReinstatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1ChargeDisputeFundsWithdrawnEventNotification)
                {
                    this.v1ChargeDisputeFundsWithdrawn.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1ChargeDisputeFundsWithdrawnEventNotification>((Stripe.Events.V1ChargeDisputeFundsWithdrawnEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1ChargeDisputeLostEventNotification)
                {
                    this.v1ChargeDisputeLost.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1ChargeDisputeLostEventNotification>((Stripe.Events.V1ChargeDisputeLostEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1ChargeDisputeNeedsResponseEventNotification)
                {
                    this.v1ChargeDisputeNeedsResponse.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1ChargeDisputeNeedsResponseEventNotification>((Stripe.Events.V1ChargeDisputeNeedsResponseEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1ChargeDisputePreventedEventNotification)
                {
                    this.v1ChargeDisputePrevented.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1ChargeDisputePreventedEventNotification>((Stripe.Events.V1ChargeDisputePreventedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1ChargeDisputeSmartDisputesAvailableEventNotification)
                {
                    this.v1ChargeDisputeSmartDisputesAvailable.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1ChargeDisputeSmartDisputesAvailableEventNotification>((Stripe.Events.V1ChargeDisputeSmartDisputesAvailableEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1ChargeDisputeSmartDisputesRequiresEvidenceEventNotification)
                {
                    this.v1ChargeDisputeSmartDisputesRequiresEvidence.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1ChargeDisputeSmartDisputesRequiresEvidenceEventNotification>((Stripe.Events.V1ChargeDisputeSmartDisputesRequiresEvidenceEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1ChargeDisputeSmartDisputesUnavailableEventNotification)
                {
                    this.v1ChargeDisputeSmartDisputesUnavailable.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1ChargeDisputeSmartDisputesUnavailableEventNotification>((Stripe.Events.V1ChargeDisputeSmartDisputesUnavailableEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1ChargeDisputeUnderReviewEventNotification)
                {
                    this.v1ChargeDisputeUnderReview.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1ChargeDisputeUnderReviewEventNotification>((Stripe.Events.V1ChargeDisputeUnderReviewEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1ChargeDisputeUpdatedEventNotification)
                {
                    this.v1ChargeDisputeUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1ChargeDisputeUpdatedEventNotification>((Stripe.Events.V1ChargeDisputeUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1ChargeDisputeWarningClosedEventNotification)
                {
                    this.v1ChargeDisputeWarningClosed.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1ChargeDisputeWarningClosedEventNotification>((Stripe.Events.V1ChargeDisputeWarningClosedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1ChargeDisputeWarningNeedsResponseEventNotification)
                {
                    this.v1ChargeDisputeWarningNeedsResponse.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1ChargeDisputeWarningNeedsResponseEventNotification>((Stripe.Events.V1ChargeDisputeWarningNeedsResponseEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1ChargeDisputeWarningUnderReviewEventNotification)
                {
                    this.v1ChargeDisputeWarningUnderReview.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1ChargeDisputeWarningUnderReviewEventNotification>((Stripe.Events.V1ChargeDisputeWarningUnderReviewEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1ChargeDisputeWonEventNotification)
                {
                    this.v1ChargeDisputeWon.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1ChargeDisputeWonEventNotification>((Stripe.Events.V1ChargeDisputeWonEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1ChargeDisputedEventNotification)
                {
                    this.v1ChargeDisputed.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1ChargeDisputedEventNotification>((Stripe.Events.V1ChargeDisputedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1ChargeExpiredEventNotification)
                {
                    this.v1ChargeExpired.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1ChargeExpiredEventNotification>((Stripe.Events.V1ChargeExpiredEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1ChargeFailedEventNotification)
                {
                    this.v1ChargeFailed.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1ChargeFailedEventNotification>((Stripe.Events.V1ChargeFailedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1ChargeFraudDetailsUpdatedEventNotification)
                {
                    this.v1ChargeFraudDetailsUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1ChargeFraudDetailsUpdatedEventNotification>((Stripe.Events.V1ChargeFraudDetailsUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1ChargePendingEventNotification)
                {
                    this.v1ChargePending.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1ChargePendingEventNotification>((Stripe.Events.V1ChargePendingEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1ChargeReauthorizationFailedEventNotification)
                {
                    this.v1ChargeReauthorizationFailed.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1ChargeReauthorizationFailedEventNotification>((Stripe.Events.V1ChargeReauthorizationFailedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1ChargeReauthorizationSucceededEventNotification)
                {
                    this.v1ChargeReauthorizationSucceeded.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1ChargeReauthorizationSucceededEventNotification>((Stripe.Events.V1ChargeReauthorizationSucceededEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1ChargeRefundUpdatedEventNotification)
                {
                    this.v1ChargeRefundUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1ChargeRefundUpdatedEventNotification>((Stripe.Events.V1ChargeRefundUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1ChargeRefundedEventNotification)
                {
                    this.v1ChargeRefunded.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1ChargeRefundedEventNotification>((Stripe.Events.V1ChargeRefundedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1ChargeSucceededEventNotification)
                {
                    this.v1ChargeSucceeded.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1ChargeSucceededEventNotification>((Stripe.Events.V1ChargeSucceededEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1ChargeUpdatedEventNotification)
                {
                    this.v1ChargeUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1ChargeUpdatedEventNotification>((Stripe.Events.V1ChargeUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1CheckoutSessionAsyncPaymentFailedEventNotification)
                {
                    this.v1CheckoutSessionAsyncPaymentFailed.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1CheckoutSessionAsyncPaymentFailedEventNotification>((Stripe.Events.V1CheckoutSessionAsyncPaymentFailedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1CheckoutSessionAsyncPaymentSucceededEventNotification)
                {
                    this.v1CheckoutSessionAsyncPaymentSucceeded.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1CheckoutSessionAsyncPaymentSucceededEventNotification>((Stripe.Events.V1CheckoutSessionAsyncPaymentSucceededEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1CheckoutSessionCompletedEventNotification)
                {
                    this.v1CheckoutSessionCompleted.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1CheckoutSessionCompletedEventNotification>((Stripe.Events.V1CheckoutSessionCompletedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1CheckoutSessionCreatedEventNotification)
                {
                    this.v1CheckoutSessionCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1CheckoutSessionCreatedEventNotification>((Stripe.Events.V1CheckoutSessionCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1CheckoutSessionExpiredEventNotification)
                {
                    this.v1CheckoutSessionExpired.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1CheckoutSessionExpiredEventNotification>((Stripe.Events.V1CheckoutSessionExpiredEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1ClimateOrderCanceledEventNotification)
                {
                    this.v1ClimateOrderCanceled.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1ClimateOrderCanceledEventNotification>((Stripe.Events.V1ClimateOrderCanceledEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1ClimateOrderCreatedEventNotification)
                {
                    this.v1ClimateOrderCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1ClimateOrderCreatedEventNotification>((Stripe.Events.V1ClimateOrderCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1ClimateOrderDelayedEventNotification)
                {
                    this.v1ClimateOrderDelayed.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1ClimateOrderDelayedEventNotification>((Stripe.Events.V1ClimateOrderDelayedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1ClimateOrderDeliveredEventNotification)
                {
                    this.v1ClimateOrderDelivered.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1ClimateOrderDeliveredEventNotification>((Stripe.Events.V1ClimateOrderDeliveredEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1ClimateOrderProductSubstitutedEventNotification)
                {
                    this.v1ClimateOrderProductSubstituted.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1ClimateOrderProductSubstitutedEventNotification>((Stripe.Events.V1ClimateOrderProductSubstitutedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1ClimateProductCreatedEventNotification)
                {
                    this.v1ClimateProductCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1ClimateProductCreatedEventNotification>((Stripe.Events.V1ClimateProductCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1ClimateProductPricingUpdatedEventNotification)
                {
                    this.v1ClimateProductPricingUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1ClimateProductPricingUpdatedEventNotification>((Stripe.Events.V1ClimateProductPricingUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1CouponCreatedEventNotification)
                {
                    this.v1CouponCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1CouponCreatedEventNotification>((Stripe.Events.V1CouponCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1CouponDeletedEventNotification)
                {
                    this.v1CouponDeleted.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1CouponDeletedEventNotification>((Stripe.Events.V1CouponDeletedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1CouponUpdatedEventNotification)
                {
                    this.v1CouponUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1CouponUpdatedEventNotification>((Stripe.Events.V1CouponUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1CreditNoteCreatedEventNotification)
                {
                    this.v1CreditNoteCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1CreditNoteCreatedEventNotification>((Stripe.Events.V1CreditNoteCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1CreditNoteUpdatedEventNotification)
                {
                    this.v1CreditNoteUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1CreditNoteUpdatedEventNotification>((Stripe.Events.V1CreditNoteUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1CreditNoteVoidedEventNotification)
                {
                    this.v1CreditNoteVoided.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1CreditNoteVoidedEventNotification>((Stripe.Events.V1CreditNoteVoidedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1CustomerAddressChangedEventNotification)
                {
                    this.v1CustomerAddressChanged.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1CustomerAddressChangedEventNotification>((Stripe.Events.V1CustomerAddressChangedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1CustomerCreatedEventNotification)
                {
                    this.v1CustomerCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1CustomerCreatedEventNotification>((Stripe.Events.V1CustomerCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1CustomerDefaultSourceChangedEventNotification)
                {
                    this.v1CustomerDefaultSourceChanged.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1CustomerDefaultSourceChangedEventNotification>((Stripe.Events.V1CustomerDefaultSourceChangedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1CustomerDeletedEventNotification)
                {
                    this.v1CustomerDeleted.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1CustomerDeletedEventNotification>((Stripe.Events.V1CustomerDeletedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1CustomerDelinquentEventNotification)
                {
                    this.v1CustomerDelinquent.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1CustomerDelinquentEventNotification>((Stripe.Events.V1CustomerDelinquentEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1CustomerDiscountSourceChangedEventNotification)
                {
                    this.v1CustomerDiscountSourceChanged.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1CustomerDiscountSourceChangedEventNotification>((Stripe.Events.V1CustomerDiscountSourceChangedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1CustomerInvoiceSettingsChangedEventNotification)
                {
                    this.v1CustomerInvoiceSettingsChanged.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1CustomerInvoiceSettingsChangedEventNotification>((Stripe.Events.V1CustomerInvoiceSettingsChangedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1CustomerNoLongerDelinquentEventNotification)
                {
                    this.v1CustomerNoLongerDelinquent.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1CustomerNoLongerDelinquentEventNotification>((Stripe.Events.V1CustomerNoLongerDelinquentEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1CustomerNoLongerTaxExemptEventNotification)
                {
                    this.v1CustomerNoLongerTaxExempt.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1CustomerNoLongerTaxExemptEventNotification>((Stripe.Events.V1CustomerNoLongerTaxExemptEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1CustomerSourceErroredEventNotification)
                {
                    this.v1CustomerSourceErrored.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSourceErroredEventNotification>((Stripe.Events.V1CustomerSourceErroredEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1CustomerSourceExpirationChangedEventNotification)
                {
                    this.v1CustomerSourceExpirationChanged.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSourceExpirationChangedEventNotification>((Stripe.Events.V1CustomerSourceExpirationChangedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1CustomerSourceTokenizedAccountNumberDeactivatedEventNotification)
                {
                    this.v1CustomerSourceTokenizedAccountNumberDeactivated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSourceTokenizedAccountNumberDeactivatedEventNotification>((Stripe.Events.V1CustomerSourceTokenizedAccountNumberDeactivatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1CustomerSourceValidatedEventNotification)
                {
                    this.v1CustomerSourceValidated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSourceValidatedEventNotification>((Stripe.Events.V1CustomerSourceValidatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1CustomerSourceVerificationFailedEventNotification)
                {
                    this.v1CustomerSourceVerificationFailed.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSourceVerificationFailedEventNotification>((Stripe.Events.V1CustomerSourceVerificationFailedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1CustomerSourceVerifiedEventNotification)
                {
                    this.v1CustomerSourceVerified.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSourceVerifiedEventNotification>((Stripe.Events.V1CustomerSourceVerifiedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1CustomerSubscriptionActiveEventNotification)
                {
                    this.v1CustomerSubscriptionActive.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSubscriptionActiveEventNotification>((Stripe.Events.V1CustomerSubscriptionActiveEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1CustomerSubscriptionCancelAtChangedEventNotification)
                {
                    this.v1CustomerSubscriptionCancelAtChanged.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSubscriptionCancelAtChangedEventNotification>((Stripe.Events.V1CustomerSubscriptionCancelAtChangedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1CustomerSubscriptionCreatedEventNotification)
                {
                    this.v1CustomerSubscriptionCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSubscriptionCreatedEventNotification>((Stripe.Events.V1CustomerSubscriptionCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1CustomerSubscriptionDefaultPaymentMethodChangedEventNotification)
                {
                    this.v1CustomerSubscriptionDefaultPaymentMethodChanged.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSubscriptionDefaultPaymentMethodChangedEventNotification>((Stripe.Events.V1CustomerSubscriptionDefaultPaymentMethodChangedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1CustomerSubscriptionDeletedEventNotification)
                {
                    this.v1CustomerSubscriptionDeleted.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSubscriptionDeletedEventNotification>((Stripe.Events.V1CustomerSubscriptionDeletedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1CustomerSubscriptionIncompleteEventNotification)
                {
                    this.v1CustomerSubscriptionIncomplete.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSubscriptionIncompleteEventNotification>((Stripe.Events.V1CustomerSubscriptionIncompleteEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1CustomerSubscriptionIncompleteExpiredEventNotification)
                {
                    this.v1CustomerSubscriptionIncompleteExpired.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSubscriptionIncompleteExpiredEventNotification>((Stripe.Events.V1CustomerSubscriptionIncompleteExpiredEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1CustomerSubscriptionItemAddedEventNotification)
                {
                    this.v1CustomerSubscriptionItemAdded.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSubscriptionItemAddedEventNotification>((Stripe.Events.V1CustomerSubscriptionItemAddedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1CustomerSubscriptionItemPriceChangedEventNotification)
                {
                    this.v1CustomerSubscriptionItemPriceChanged.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSubscriptionItemPriceChangedEventNotification>((Stripe.Events.V1CustomerSubscriptionItemPriceChangedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1CustomerSubscriptionItemQuantityChangedEventNotification)
                {
                    this.v1CustomerSubscriptionItemQuantityChanged.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSubscriptionItemQuantityChangedEventNotification>((Stripe.Events.V1CustomerSubscriptionItemQuantityChangedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1CustomerSubscriptionItemRemovedEventNotification)
                {
                    this.v1CustomerSubscriptionItemRemoved.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSubscriptionItemRemovedEventNotification>((Stripe.Events.V1CustomerSubscriptionItemRemovedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1CustomerSubscriptionItemTaxRatesChangedEventNotification)
                {
                    this.v1CustomerSubscriptionItemTaxRatesChanged.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSubscriptionItemTaxRatesChangedEventNotification>((Stripe.Events.V1CustomerSubscriptionItemTaxRatesChangedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1CustomerSubscriptionPastDueEventNotification)
                {
                    this.v1CustomerSubscriptionPastDue.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSubscriptionPastDueEventNotification>((Stripe.Events.V1CustomerSubscriptionPastDueEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1CustomerSubscriptionPausedEventNotification)
                {
                    this.v1CustomerSubscriptionPaused.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSubscriptionPausedEventNotification>((Stripe.Events.V1CustomerSubscriptionPausedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1CustomerSubscriptionPendingUpdateAppliedEventNotification)
                {
                    this.v1CustomerSubscriptionPendingUpdateApplied.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSubscriptionPendingUpdateAppliedEventNotification>((Stripe.Events.V1CustomerSubscriptionPendingUpdateAppliedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1CustomerSubscriptionPendingUpdateExpiredEventNotification)
                {
                    this.v1CustomerSubscriptionPendingUpdateExpired.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSubscriptionPendingUpdateExpiredEventNotification>((Stripe.Events.V1CustomerSubscriptionPendingUpdateExpiredEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1CustomerSubscriptionResumedEventNotification)
                {
                    this.v1CustomerSubscriptionResumed.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSubscriptionResumedEventNotification>((Stripe.Events.V1CustomerSubscriptionResumedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1CustomerSubscriptionTrialEndChangedEventNotification)
                {
                    this.v1CustomerSubscriptionTrialEndChanged.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSubscriptionTrialEndChangedEventNotification>((Stripe.Events.V1CustomerSubscriptionTrialEndChangedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1CustomerSubscriptionTrialWillEndEventNotification)
                {
                    this.v1CustomerSubscriptionTrialWillEnd.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSubscriptionTrialWillEndEventNotification>((Stripe.Events.V1CustomerSubscriptionTrialWillEndEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1CustomerSubscriptionTrialingEventNotification)
                {
                    this.v1CustomerSubscriptionTrialing.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSubscriptionTrialingEventNotification>((Stripe.Events.V1CustomerSubscriptionTrialingEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1CustomerSubscriptionUnpaidEventNotification)
                {
                    this.v1CustomerSubscriptionUnpaid.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSubscriptionUnpaidEventNotification>((Stripe.Events.V1CustomerSubscriptionUnpaidEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1CustomerSubscriptionUpdatedEventNotification)
                {
                    this.v1CustomerSubscriptionUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1CustomerSubscriptionUpdatedEventNotification>((Stripe.Events.V1CustomerSubscriptionUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1CustomerTaxExemptEventNotification)
                {
                    this.v1CustomerTaxExempt.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1CustomerTaxExemptEventNotification>((Stripe.Events.V1CustomerTaxExemptEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1CustomerTaxExemptReverseEventNotification)
                {
                    this.v1CustomerTaxExemptReverse.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1CustomerTaxExemptReverseEventNotification>((Stripe.Events.V1CustomerTaxExemptReverseEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1CustomerTaxIdCreatedEventNotification)
                {
                    this.v1CustomerTaxIdCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1CustomerTaxIdCreatedEventNotification>((Stripe.Events.V1CustomerTaxIdCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1CustomerTaxIdDeletedEventNotification)
                {
                    this.v1CustomerTaxIdDeleted.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1CustomerTaxIdDeletedEventNotification>((Stripe.Events.V1CustomerTaxIdDeletedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1CustomerTaxIdUnavailableEventNotification)
                {
                    this.v1CustomerTaxIdUnavailable.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1CustomerTaxIdUnavailableEventNotification>((Stripe.Events.V1CustomerTaxIdUnavailableEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1CustomerTaxIdUnverifiedEventNotification)
                {
                    this.v1CustomerTaxIdUnverified.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1CustomerTaxIdUnverifiedEventNotification>((Stripe.Events.V1CustomerTaxIdUnverifiedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1CustomerTaxIdUpdatedEventNotification)
                {
                    this.v1CustomerTaxIdUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1CustomerTaxIdUpdatedEventNotification>((Stripe.Events.V1CustomerTaxIdUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1CustomerTaxIdVerifiedEventNotification)
                {
                    this.v1CustomerTaxIdVerified.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1CustomerTaxIdVerifiedEventNotification>((Stripe.Events.V1CustomerTaxIdVerifiedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1CustomerUpdatedEventNotification)
                {
                    this.v1CustomerUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1CustomerUpdatedEventNotification>((Stripe.Events.V1CustomerUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1CustomerCashBalanceTransactionCreatedEventNotification)
                {
                    this.v1CustomerCashBalanceTransactionCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1CustomerCashBalanceTransactionCreatedEventNotification>((Stripe.Events.V1CustomerCashBalanceTransactionCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1EntitlementsActiveEntitlementSummaryEntitlementAddedEventNotification)
                {
                    this.v1EntitlementsActiveEntitlementSummaryEntitlementAdded.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1EntitlementsActiveEntitlementSummaryEntitlementAddedEventNotification>((Stripe.Events.V1EntitlementsActiveEntitlementSummaryEntitlementAddedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1EntitlementsActiveEntitlementSummaryEntitlementRemovedEventNotification)
                {
                    this.v1EntitlementsActiveEntitlementSummaryEntitlementRemoved.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1EntitlementsActiveEntitlementSummaryEntitlementRemovedEventNotification>((Stripe.Events.V1EntitlementsActiveEntitlementSummaryEntitlementRemovedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1EntitlementsActiveEntitlementSummaryUpdatedEventNotification)
                {
                    this.v1EntitlementsActiveEntitlementSummaryUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1EntitlementsActiveEntitlementSummaryUpdatedEventNotification>((Stripe.Events.V1EntitlementsActiveEntitlementSummaryUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1FileCreatedEventNotification)
                {
                    this.v1FileCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1FileCreatedEventNotification>((Stripe.Events.V1FileCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1FinancialConnectionsAccountAccountNumbersUpdatedEventNotification)
                {
                    this.v1FinancialConnectionsAccountAccountNumbersUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1FinancialConnectionsAccountAccountNumbersUpdatedEventNotification>((Stripe.Events.V1FinancialConnectionsAccountAccountNumbersUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1FinancialConnectionsAccountBalanceRefreshFailedEventNotification)
                {
                    this.v1FinancialConnectionsAccountBalanceRefreshFailed.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1FinancialConnectionsAccountBalanceRefreshFailedEventNotification>((Stripe.Events.V1FinancialConnectionsAccountBalanceRefreshFailedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1FinancialConnectionsAccountBalanceRefreshSucceededEventNotification)
                {
                    this.v1FinancialConnectionsAccountBalanceRefreshSucceeded.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1FinancialConnectionsAccountBalanceRefreshSucceededEventNotification>((Stripe.Events.V1FinancialConnectionsAccountBalanceRefreshSucceededEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1FinancialConnectionsAccountCreatedEventNotification)
                {
                    this.v1FinancialConnectionsAccountCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1FinancialConnectionsAccountCreatedEventNotification>((Stripe.Events.V1FinancialConnectionsAccountCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1FinancialConnectionsAccountDeactivatedEventNotification)
                {
                    this.v1FinancialConnectionsAccountDeactivated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1FinancialConnectionsAccountDeactivatedEventNotification>((Stripe.Events.V1FinancialConnectionsAccountDeactivatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1FinancialConnectionsAccountDisconnectedEventNotification)
                {
                    this.v1FinancialConnectionsAccountDisconnected.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1FinancialConnectionsAccountDisconnectedEventNotification>((Stripe.Events.V1FinancialConnectionsAccountDisconnectedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1FinancialConnectionsAccountExpectedDeactivationDateUpdatedEventNotification)
                {
                    this.v1FinancialConnectionsAccountExpectedDeactivationDateUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1FinancialConnectionsAccountExpectedDeactivationDateUpdatedEventNotification>((Stripe.Events.V1FinancialConnectionsAccountExpectedDeactivationDateUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1FinancialConnectionsAccountInferredBalancesRefreshFailedEventNotification)
                {
                    this.v1FinancialConnectionsAccountInferredBalancesRefreshFailed.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1FinancialConnectionsAccountInferredBalancesRefreshFailedEventNotification>((Stripe.Events.V1FinancialConnectionsAccountInferredBalancesRefreshFailedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1FinancialConnectionsAccountInferredBalancesRefreshSucceededEventNotification)
                {
                    this.v1FinancialConnectionsAccountInferredBalancesRefreshSucceeded.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1FinancialConnectionsAccountInferredBalancesRefreshSucceededEventNotification>((Stripe.Events.V1FinancialConnectionsAccountInferredBalancesRefreshSucceededEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1FinancialConnectionsAccountOwnershipRefreshFailedEventNotification)
                {
                    this.v1FinancialConnectionsAccountOwnershipRefreshFailed.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1FinancialConnectionsAccountOwnershipRefreshFailedEventNotification>((Stripe.Events.V1FinancialConnectionsAccountOwnershipRefreshFailedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1FinancialConnectionsAccountOwnershipRefreshSucceededEventNotification)
                {
                    this.v1FinancialConnectionsAccountOwnershipRefreshSucceeded.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1FinancialConnectionsAccountOwnershipRefreshSucceededEventNotification>((Stripe.Events.V1FinancialConnectionsAccountOwnershipRefreshSucceededEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1FinancialConnectionsAccountReactivatedEventNotification)
                {
                    this.v1FinancialConnectionsAccountReactivated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1FinancialConnectionsAccountReactivatedEventNotification>((Stripe.Events.V1FinancialConnectionsAccountReactivatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1FinancialConnectionsAccountRefreshedBalanceEventNotification)
                {
                    this.v1FinancialConnectionsAccountRefreshedBalance.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1FinancialConnectionsAccountRefreshedBalanceEventNotification>((Stripe.Events.V1FinancialConnectionsAccountRefreshedBalanceEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1FinancialConnectionsAccountRefreshedOwnershipEventNotification)
                {
                    this.v1FinancialConnectionsAccountRefreshedOwnership.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1FinancialConnectionsAccountRefreshedOwnershipEventNotification>((Stripe.Events.V1FinancialConnectionsAccountRefreshedOwnershipEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1FinancialConnectionsAccountRefreshedTransactionsEventNotification)
                {
                    this.v1FinancialConnectionsAccountRefreshedTransactions.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1FinancialConnectionsAccountRefreshedTransactionsEventNotification>((Stripe.Events.V1FinancialConnectionsAccountRefreshedTransactionsEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1FinancialConnectionsAccountRiskIntelligenceRefreshFailedEventNotification)
                {
                    this.v1FinancialConnectionsAccountRiskIntelligenceRefreshFailed.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1FinancialConnectionsAccountRiskIntelligenceRefreshFailedEventNotification>((Stripe.Events.V1FinancialConnectionsAccountRiskIntelligenceRefreshFailedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1FinancialConnectionsAccountRiskIntelligenceRefreshSucceededEventNotification)
                {
                    this.v1FinancialConnectionsAccountRiskIntelligenceRefreshSucceeded.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1FinancialConnectionsAccountRiskIntelligenceRefreshSucceededEventNotification>((Stripe.Events.V1FinancialConnectionsAccountRiskIntelligenceRefreshSucceededEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1FinancialConnectionsAccountSupportedPaymentMethodTypesUpdatedEventNotification)
                {
                    this.v1FinancialConnectionsAccountSupportedPaymentMethodTypesUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1FinancialConnectionsAccountSupportedPaymentMethodTypesUpdatedEventNotification>((Stripe.Events.V1FinancialConnectionsAccountSupportedPaymentMethodTypesUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1FinancialConnectionsAccountTransactionsRefreshFailedEventNotification)
                {
                    this.v1FinancialConnectionsAccountTransactionsRefreshFailed.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1FinancialConnectionsAccountTransactionsRefreshFailedEventNotification>((Stripe.Events.V1FinancialConnectionsAccountTransactionsRefreshFailedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1FinancialConnectionsAccountTransactionsRefreshSucceededEventNotification)
                {
                    this.v1FinancialConnectionsAccountTransactionsRefreshSucceeded.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1FinancialConnectionsAccountTransactionsRefreshSucceededEventNotification>((Stripe.Events.V1FinancialConnectionsAccountTransactionsRefreshSucceededEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1FinancialConnectionsAccountUpcomingAccountNumberExpiryEventNotification)
                {
                    this.v1FinancialConnectionsAccountUpcomingAccountNumberExpiry.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1FinancialConnectionsAccountUpcomingAccountNumberExpiryEventNotification>((Stripe.Events.V1FinancialConnectionsAccountUpcomingAccountNumberExpiryEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1FinancialConnectionsAccountUpcomingDeactivationEventNotification)
                {
                    this.v1FinancialConnectionsAccountUpcomingDeactivation.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1FinancialConnectionsAccountUpcomingDeactivationEventNotification>((Stripe.Events.V1FinancialConnectionsAccountUpcomingDeactivationEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1IdentityVerificationSessionCanceledEventNotification)
                {
                    this.v1IdentityVerificationSessionCanceled.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1IdentityVerificationSessionCanceledEventNotification>((Stripe.Events.V1IdentityVerificationSessionCanceledEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1IdentityVerificationSessionCreatedEventNotification)
                {
                    this.v1IdentityVerificationSessionCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1IdentityVerificationSessionCreatedEventNotification>((Stripe.Events.V1IdentityVerificationSessionCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1IdentityVerificationSessionProcessingEventNotification)
                {
                    this.v1IdentityVerificationSessionProcessing.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1IdentityVerificationSessionProcessingEventNotification>((Stripe.Events.V1IdentityVerificationSessionProcessingEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1IdentityVerificationSessionRedactedEventNotification)
                {
                    this.v1IdentityVerificationSessionRedacted.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1IdentityVerificationSessionRedactedEventNotification>((Stripe.Events.V1IdentityVerificationSessionRedactedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1IdentityVerificationSessionRequiresInputEventNotification)
                {
                    this.v1IdentityVerificationSessionRequiresInput.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1IdentityVerificationSessionRequiresInputEventNotification>((Stripe.Events.V1IdentityVerificationSessionRequiresInputEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1IdentityVerificationSessionVerifiedEventNotification)
                {
                    this.v1IdentityVerificationSessionVerified.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1IdentityVerificationSessionVerifiedEventNotification>((Stripe.Events.V1IdentityVerificationSessionVerifiedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1InvoiceCreatedEventNotification)
                {
                    this.v1InvoiceCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceCreatedEventNotification>((Stripe.Events.V1InvoiceCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1InvoiceDeletedEventNotification)
                {
                    this.v1InvoiceDeleted.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceDeletedEventNotification>((Stripe.Events.V1InvoiceDeletedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1InvoiceDiscountAddedEventNotification)
                {
                    this.v1InvoiceDiscountAdded.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceDiscountAddedEventNotification>((Stripe.Events.V1InvoiceDiscountAddedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1InvoiceDiscountRemovedEventNotification)
                {
                    this.v1InvoiceDiscountRemoved.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceDiscountRemovedEventNotification>((Stripe.Events.V1InvoiceDiscountRemovedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1InvoiceFinalizationFailedEventNotification)
                {
                    this.v1InvoiceFinalizationFailed.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceFinalizationFailedEventNotification>((Stripe.Events.V1InvoiceFinalizationFailedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1InvoiceFinalizedEventNotification)
                {
                    this.v1InvoiceFinalized.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceFinalizedEventNotification>((Stripe.Events.V1InvoiceFinalizedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1InvoiceLineItemAddedEventNotification)
                {
                    this.v1InvoiceLineItemAdded.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceLineItemAddedEventNotification>((Stripe.Events.V1InvoiceLineItemAddedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1InvoiceLineItemPricingChangedEventNotification)
                {
                    this.v1InvoiceLineItemPricingChanged.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceLineItemPricingChangedEventNotification>((Stripe.Events.V1InvoiceLineItemPricingChangedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1InvoiceLineItemQuantityChangedEventNotification)
                {
                    this.v1InvoiceLineItemQuantityChanged.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceLineItemQuantityChangedEventNotification>((Stripe.Events.V1InvoiceLineItemQuantityChangedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1InvoiceLineItemRemovedEventNotification)
                {
                    this.v1InvoiceLineItemRemoved.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceLineItemRemovedEventNotification>((Stripe.Events.V1InvoiceLineItemRemovedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1InvoiceMarkedUncollectibleEventNotification)
                {
                    this.v1InvoiceMarkedUncollectible.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceMarkedUncollectibleEventNotification>((Stripe.Events.V1InvoiceMarkedUncollectibleEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1InvoiceOverdueEventNotification)
                {
                    this.v1InvoiceOverdue.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceOverdueEventNotification>((Stripe.Events.V1InvoiceOverdueEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1InvoiceOverpaidEventNotification)
                {
                    this.v1InvoiceOverpaid.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceOverpaidEventNotification>((Stripe.Events.V1InvoiceOverpaidEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1InvoicePaidEventNotification)
                {
                    this.v1InvoicePaid.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1InvoicePaidEventNotification>((Stripe.Events.V1InvoicePaidEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1InvoicePaymentActionRequiredEventNotification)
                {
                    this.v1InvoicePaymentActionRequired.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1InvoicePaymentActionRequiredEventNotification>((Stripe.Events.V1InvoicePaymentActionRequiredEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1InvoicePaymentAttemptRequiredEventNotification)
                {
                    this.v1InvoicePaymentAttemptRequired.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1InvoicePaymentAttemptRequiredEventNotification>((Stripe.Events.V1InvoicePaymentAttemptRequiredEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1InvoicePaymentFailedEventNotification)
                {
                    this.v1InvoicePaymentFailed.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1InvoicePaymentFailedEventNotification>((Stripe.Events.V1InvoicePaymentFailedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1InvoicePaymentSucceededEventNotification)
                {
                    this.v1InvoicePaymentSucceeded.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1InvoicePaymentSucceededEventNotification>((Stripe.Events.V1InvoicePaymentSucceededEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1InvoiceSentEventNotification)
                {
                    this.v1InvoiceSent.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceSentEventNotification>((Stripe.Events.V1InvoiceSentEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1InvoiceUpcomingEventNotification)
                {
                    this.v1InvoiceUpcoming.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceUpcomingEventNotification>((Stripe.Events.V1InvoiceUpcomingEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1InvoiceUpdatedEventNotification)
                {
                    this.v1InvoiceUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceUpdatedEventNotification>((Stripe.Events.V1InvoiceUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1InvoiceVoidedEventNotification)
                {
                    this.v1InvoiceVoided.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceVoidedEventNotification>((Stripe.Events.V1InvoiceVoidedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1InvoiceWillBeDueEventNotification)
                {
                    this.v1InvoiceWillBeDue.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceWillBeDueEventNotification>((Stripe.Events.V1InvoiceWillBeDueEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1InvoicePaymentCanceledEventNotification)
                {
                    this.v1InvoicePaymentCanceled.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1InvoicePaymentCanceledEventNotification>((Stripe.Events.V1InvoicePaymentCanceledEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1InvoicePaymentOpenEventNotification)
                {
                    this.v1InvoicePaymentOpen.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1InvoicePaymentOpenEventNotification>((Stripe.Events.V1InvoicePaymentOpenEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1InvoicePaymentPaidEventNotification)
                {
                    this.v1InvoicePaymentPaid.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1InvoicePaymentPaidEventNotification>((Stripe.Events.V1InvoicePaymentPaidEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1InvoiceitemAmountChangedEventNotification)
                {
                    this.v1InvoiceitemAmountChanged.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceitemAmountChangedEventNotification>((Stripe.Events.V1InvoiceitemAmountChangedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1InvoiceitemCreatedEventNotification)
                {
                    this.v1InvoiceitemCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceitemCreatedEventNotification>((Stripe.Events.V1InvoiceitemCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1InvoiceitemDeletedEventNotification)
                {
                    this.v1InvoiceitemDeleted.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceitemDeletedEventNotification>((Stripe.Events.V1InvoiceitemDeletedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1InvoiceitemDiscountAddedEventNotification)
                {
                    this.v1InvoiceitemDiscountAdded.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceitemDiscountAddedEventNotification>((Stripe.Events.V1InvoiceitemDiscountAddedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1InvoiceitemDiscountRemovedEventNotification)
                {
                    this.v1InvoiceitemDiscountRemoved.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1InvoiceitemDiscountRemovedEventNotification>((Stripe.Events.V1InvoiceitemDiscountRemovedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1IssuingAuthorizationClosedEventNotification)
                {
                    this.v1IssuingAuthorizationClosed.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1IssuingAuthorizationClosedEventNotification>((Stripe.Events.V1IssuingAuthorizationClosedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1IssuingAuthorizationCreatedEventNotification)
                {
                    this.v1IssuingAuthorizationCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1IssuingAuthorizationCreatedEventNotification>((Stripe.Events.V1IssuingAuthorizationCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1IssuingAuthorizationExpiredEventNotification)
                {
                    this.v1IssuingAuthorizationExpired.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1IssuingAuthorizationExpiredEventNotification>((Stripe.Events.V1IssuingAuthorizationExpiredEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1IssuingAuthorizationRequestEventNotification)
                {
                    this.v1IssuingAuthorizationRequest.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1IssuingAuthorizationRequestEventNotification>((Stripe.Events.V1IssuingAuthorizationRequestEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1IssuingAuthorizationReversedEventNotification)
                {
                    this.v1IssuingAuthorizationReversed.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1IssuingAuthorizationReversedEventNotification>((Stripe.Events.V1IssuingAuthorizationReversedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1IssuingAuthorizationUpdatedEventNotification)
                {
                    this.v1IssuingAuthorizationUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1IssuingAuthorizationUpdatedEventNotification>((Stripe.Events.V1IssuingAuthorizationUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1IssuingCardActivatedEventNotification)
                {
                    this.v1IssuingCardActivated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardActivatedEventNotification>((Stripe.Events.V1IssuingCardActivatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1IssuingCardCanceledEventNotification)
                {
                    this.v1IssuingCardCanceled.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardCanceledEventNotification>((Stripe.Events.V1IssuingCardCanceledEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1IssuingCardCardDeliveredEventNotification)
                {
                    this.v1IssuingCardCardDelivered.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardCardDeliveredEventNotification>((Stripe.Events.V1IssuingCardCardDeliveredEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1IssuingCardCardDeliveryFailedEventNotification)
                {
                    this.v1IssuingCardCardDeliveryFailed.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardCardDeliveryFailedEventNotification>((Stripe.Events.V1IssuingCardCardDeliveryFailedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1IssuingCardCardReturnedEventNotification)
                {
                    this.v1IssuingCardCardReturned.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardCardReturnedEventNotification>((Stripe.Events.V1IssuingCardCardReturnedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1IssuingCardCardShippedEventNotification)
                {
                    this.v1IssuingCardCardShipped.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardCardShippedEventNotification>((Stripe.Events.V1IssuingCardCardShippedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1IssuingCardCreatedEventNotification)
                {
                    this.v1IssuingCardCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardCreatedEventNotification>((Stripe.Events.V1IssuingCardCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1IssuingCardDeactivatedEventNotification)
                {
                    this.v1IssuingCardDeactivated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardDeactivatedEventNotification>((Stripe.Events.V1IssuingCardDeactivatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1IssuingCardOfflinePinActiveEventNotification)
                {
                    this.v1IssuingCardOfflinePinActive.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardOfflinePinActiveEventNotification>((Stripe.Events.V1IssuingCardOfflinePinActiveEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1IssuingCardOfflinePinBlockedEventNotification)
                {
                    this.v1IssuingCardOfflinePinBlocked.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardOfflinePinBlockedEventNotification>((Stripe.Events.V1IssuingCardOfflinePinBlockedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1IssuingCardOfflinePinUpdatingEventNotification)
                {
                    this.v1IssuingCardOfflinePinUpdating.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardOfflinePinUpdatingEventNotification>((Stripe.Events.V1IssuingCardOfflinePinUpdatingEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1IssuingCardOnlinePinActiveEventNotification)
                {
                    this.v1IssuingCardOnlinePinActive.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardOnlinePinActiveEventNotification>((Stripe.Events.V1IssuingCardOnlinePinActiveEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1IssuingCardOnlinePinBlockedEventNotification)
                {
                    this.v1IssuingCardOnlinePinBlocked.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardOnlinePinBlockedEventNotification>((Stripe.Events.V1IssuingCardOnlinePinBlockedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1IssuingCardReplacedEventNotification)
                {
                    this.v1IssuingCardReplaced.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardReplacedEventNotification>((Stripe.Events.V1IssuingCardReplacedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1IssuingCardUpdatedEventNotification)
                {
                    this.v1IssuingCardUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardUpdatedEventNotification>((Stripe.Events.V1IssuingCardUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1IssuingCardholderActivatedEventNotification)
                {
                    this.v1IssuingCardholderActivated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardholderActivatedEventNotification>((Stripe.Events.V1IssuingCardholderActivatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1IssuingCardholderBillingAddressChangedEventNotification)
                {
                    this.v1IssuingCardholderBillingAddressChanged.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardholderBillingAddressChangedEventNotification>((Stripe.Events.V1IssuingCardholderBillingAddressChangedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1IssuingCardholderBlockedEventNotification)
                {
                    this.v1IssuingCardholderBlocked.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardholderBlockedEventNotification>((Stripe.Events.V1IssuingCardholderBlockedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1IssuingCardholderCreatedEventNotification)
                {
                    this.v1IssuingCardholderCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardholderCreatedEventNotification>((Stripe.Events.V1IssuingCardholderCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1IssuingCardholderDeactivatedEventNotification)
                {
                    this.v1IssuingCardholderDeactivated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardholderDeactivatedEventNotification>((Stripe.Events.V1IssuingCardholderDeactivatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1IssuingCardholderRequirementsChangedEventNotification)
                {
                    this.v1IssuingCardholderRequirementsChanged.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardholderRequirementsChangedEventNotification>((Stripe.Events.V1IssuingCardholderRequirementsChangedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1IssuingCardholderSpendingControlsChangedEventNotification)
                {
                    this.v1IssuingCardholderSpendingControlsChanged.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardholderSpendingControlsChangedEventNotification>((Stripe.Events.V1IssuingCardholderSpendingControlsChangedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1IssuingCardholderUpdatedEventNotification)
                {
                    this.v1IssuingCardholderUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1IssuingCardholderUpdatedEventNotification>((Stripe.Events.V1IssuingCardholderUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1IssuingDisputeClosedEventNotification)
                {
                    this.v1IssuingDisputeClosed.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1IssuingDisputeClosedEventNotification>((Stripe.Events.V1IssuingDisputeClosedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1IssuingDisputeCreatedEventNotification)
                {
                    this.v1IssuingDisputeCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1IssuingDisputeCreatedEventNotification>((Stripe.Events.V1IssuingDisputeCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1IssuingDisputeExpiredEventNotification)
                {
                    this.v1IssuingDisputeExpired.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1IssuingDisputeExpiredEventNotification>((Stripe.Events.V1IssuingDisputeExpiredEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1IssuingDisputeFundsReinstatedEventNotification)
                {
                    this.v1IssuingDisputeFundsReinstated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1IssuingDisputeFundsReinstatedEventNotification>((Stripe.Events.V1IssuingDisputeFundsReinstatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1IssuingDisputeFundsRescindedEventNotification)
                {
                    this.v1IssuingDisputeFundsRescinded.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1IssuingDisputeFundsRescindedEventNotification>((Stripe.Events.V1IssuingDisputeFundsRescindedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1IssuingDisputeLostEventNotification)
                {
                    this.v1IssuingDisputeLost.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1IssuingDisputeLostEventNotification>((Stripe.Events.V1IssuingDisputeLostEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1IssuingDisputeSubmittedEventNotification)
                {
                    this.v1IssuingDisputeSubmitted.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1IssuingDisputeSubmittedEventNotification>((Stripe.Events.V1IssuingDisputeSubmittedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1IssuingDisputeUpdatedEventNotification)
                {
                    this.v1IssuingDisputeUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1IssuingDisputeUpdatedEventNotification>((Stripe.Events.V1IssuingDisputeUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1IssuingDisputeWonEventNotification)
                {
                    this.v1IssuingDisputeWon.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1IssuingDisputeWonEventNotification>((Stripe.Events.V1IssuingDisputeWonEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1IssuingPersonalizationDesignActivatedEventNotification)
                {
                    this.v1IssuingPersonalizationDesignActivated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1IssuingPersonalizationDesignActivatedEventNotification>((Stripe.Events.V1IssuingPersonalizationDesignActivatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1IssuingPersonalizationDesignCreatedEventNotification)
                {
                    this.v1IssuingPersonalizationDesignCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1IssuingPersonalizationDesignCreatedEventNotification>((Stripe.Events.V1IssuingPersonalizationDesignCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1IssuingPersonalizationDesignDeactivatedEventNotification)
                {
                    this.v1IssuingPersonalizationDesignDeactivated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1IssuingPersonalizationDesignDeactivatedEventNotification>((Stripe.Events.V1IssuingPersonalizationDesignDeactivatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1IssuingPersonalizationDesignRejectedEventNotification)
                {
                    this.v1IssuingPersonalizationDesignRejected.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1IssuingPersonalizationDesignRejectedEventNotification>((Stripe.Events.V1IssuingPersonalizationDesignRejectedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1IssuingPersonalizationDesignUpdatedEventNotification)
                {
                    this.v1IssuingPersonalizationDesignUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1IssuingPersonalizationDesignUpdatedEventNotification>((Stripe.Events.V1IssuingPersonalizationDesignUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1IssuingTokenActivatedEventNotification)
                {
                    this.v1IssuingTokenActivated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1IssuingTokenActivatedEventNotification>((Stripe.Events.V1IssuingTokenActivatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1IssuingTokenCreatedEventNotification)
                {
                    this.v1IssuingTokenCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1IssuingTokenCreatedEventNotification>((Stripe.Events.V1IssuingTokenCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1IssuingTokenDeletedEventNotification)
                {
                    this.v1IssuingTokenDeleted.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1IssuingTokenDeletedEventNotification>((Stripe.Events.V1IssuingTokenDeletedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1IssuingTokenMigratedEventNotification)
                {
                    this.v1IssuingTokenMigrated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1IssuingTokenMigratedEventNotification>((Stripe.Events.V1IssuingTokenMigratedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1IssuingTokenSuspendedEventNotification)
                {
                    this.v1IssuingTokenSuspended.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1IssuingTokenSuspendedEventNotification>((Stripe.Events.V1IssuingTokenSuspendedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1IssuingTokenUpdatedEventNotification)
                {
                    this.v1IssuingTokenUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1IssuingTokenUpdatedEventNotification>((Stripe.Events.V1IssuingTokenUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1IssuingTransactionCreatedEventNotification)
                {
                    this.v1IssuingTransactionCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1IssuingTransactionCreatedEventNotification>((Stripe.Events.V1IssuingTransactionCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1IssuingTransactionDisputeLinkedEventNotification)
                {
                    this.v1IssuingTransactionDisputeLinked.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1IssuingTransactionDisputeLinkedEventNotification>((Stripe.Events.V1IssuingTransactionDisputeLinkedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1IssuingTransactionPurchaseDetailsReceiptUpdatedEventNotification)
                {
                    this.v1IssuingTransactionPurchaseDetailsReceiptUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1IssuingTransactionPurchaseDetailsReceiptUpdatedEventNotification>((Stripe.Events.V1IssuingTransactionPurchaseDetailsReceiptUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1IssuingTransactionUpdatedEventNotification)
                {
                    this.v1IssuingTransactionUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1IssuingTransactionUpdatedEventNotification>((Stripe.Events.V1IssuingTransactionUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1MandateActiveEventNotification)
                {
                    this.v1MandateActive.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1MandateActiveEventNotification>((Stripe.Events.V1MandateActiveEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1MandateInactiveEventNotification)
                {
                    this.v1MandateInactive.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1MandateInactiveEventNotification>((Stripe.Events.V1MandateInactiveEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1MandatePendingEventNotification)
                {
                    this.v1MandatePending.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1MandatePendingEventNotification>((Stripe.Events.V1MandatePendingEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1MandateUpdatedEventNotification)
                {
                    this.v1MandateUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1MandateUpdatedEventNotification>((Stripe.Events.V1MandateUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1PaymentAttemptRecordEntryAnomalousGuaranteedEventNotification)
                {
                    this.v1PaymentAttemptRecordEntryAnomalousGuaranteed.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1PaymentAttemptRecordEntryAnomalousGuaranteedEventNotification>((Stripe.Events.V1PaymentAttemptRecordEntryAnomalousGuaranteedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1PaymentAttemptRecordEntryAuthenticatedEventNotification)
                {
                    this.v1PaymentAttemptRecordEntryAuthenticated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1PaymentAttemptRecordEntryAuthenticatedEventNotification>((Stripe.Events.V1PaymentAttemptRecordEntryAuthenticatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1PaymentAttemptRecordEntryAuthorizedEventNotification)
                {
                    this.v1PaymentAttemptRecordEntryAuthorized.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1PaymentAttemptRecordEntryAuthorizedEventNotification>((Stripe.Events.V1PaymentAttemptRecordEntryAuthorizedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1PaymentAttemptRecordEntryCanceledEventNotification)
                {
                    this.v1PaymentAttemptRecordEntryCanceled.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1PaymentAttemptRecordEntryCanceledEventNotification>((Stripe.Events.V1PaymentAttemptRecordEntryCanceledEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1PaymentAttemptRecordEntryCaptureInitiatedEventNotification)
                {
                    this.v1PaymentAttemptRecordEntryCaptureInitiated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1PaymentAttemptRecordEntryCaptureInitiatedEventNotification>((Stripe.Events.V1PaymentAttemptRecordEntryCaptureInitiatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1PaymentAttemptRecordEntryCaptureSettledEventNotification)
                {
                    this.v1PaymentAttemptRecordEntryCaptureSettled.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1PaymentAttemptRecordEntryCaptureSettledEventNotification>((Stripe.Events.V1PaymentAttemptRecordEntryCaptureSettledEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1PaymentAttemptRecordEntryFailedEventNotification)
                {
                    this.v1PaymentAttemptRecordEntryFailed.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1PaymentAttemptRecordEntryFailedEventNotification>((Stripe.Events.V1PaymentAttemptRecordEntryFailedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1PaymentAttemptRecordEntryGuaranteedEventNotification)
                {
                    this.v1PaymentAttemptRecordEntryGuaranteed.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1PaymentAttemptRecordEntryGuaranteedEventNotification>((Stripe.Events.V1PaymentAttemptRecordEntryGuaranteedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1PaymentAttemptRecordEntryInitiatedEventNotification)
                {
                    this.v1PaymentAttemptRecordEntryInitiated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1PaymentAttemptRecordEntryInitiatedEventNotification>((Stripe.Events.V1PaymentAttemptRecordEntryInitiatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1PaymentAttemptRecordEntryRefundFailedEventNotification)
                {
                    this.v1PaymentAttemptRecordEntryRefundFailed.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1PaymentAttemptRecordEntryRefundFailedEventNotification>((Stripe.Events.V1PaymentAttemptRecordEntryRefundFailedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1PaymentAttemptRecordEntryRefundInitiatedEventNotification)
                {
                    this.v1PaymentAttemptRecordEntryRefundInitiated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1PaymentAttemptRecordEntryRefundInitiatedEventNotification>((Stripe.Events.V1PaymentAttemptRecordEntryRefundInitiatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1PaymentAttemptRecordEntryRefundedEventNotification)
                {
                    this.v1PaymentAttemptRecordEntryRefunded.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1PaymentAttemptRecordEntryRefundedEventNotification>((Stripe.Events.V1PaymentAttemptRecordEntryRefundedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1PaymentIntentAmountCapturableUpdatedEventNotification)
                {
                    this.v1PaymentIntentAmountCapturableUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1PaymentIntentAmountCapturableUpdatedEventNotification>((Stripe.Events.V1PaymentIntentAmountCapturableUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1PaymentIntentCanceledEventNotification)
                {
                    this.v1PaymentIntentCanceled.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1PaymentIntentCanceledEventNotification>((Stripe.Events.V1PaymentIntentCanceledEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1PaymentIntentCreatedEventNotification)
                {
                    this.v1PaymentIntentCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1PaymentIntentCreatedEventNotification>((Stripe.Events.V1PaymentIntentCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1PaymentIntentPartiallyFundedEventNotification)
                {
                    this.v1PaymentIntentPartiallyFunded.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1PaymentIntentPartiallyFundedEventNotification>((Stripe.Events.V1PaymentIntentPartiallyFundedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1PaymentIntentPaymentFailedEventNotification)
                {
                    this.v1PaymentIntentPaymentFailed.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1PaymentIntentPaymentFailedEventNotification>((Stripe.Events.V1PaymentIntentPaymentFailedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1PaymentIntentProcessingEventNotification)
                {
                    this.v1PaymentIntentProcessing.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1PaymentIntentProcessingEventNotification>((Stripe.Events.V1PaymentIntentProcessingEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1PaymentIntentRequiresActionEventNotification)
                {
                    this.v1PaymentIntentRequiresAction.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1PaymentIntentRequiresActionEventNotification>((Stripe.Events.V1PaymentIntentRequiresActionEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1PaymentIntentRequiresCaptureEventNotification)
                {
                    this.v1PaymentIntentRequiresCapture.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1PaymentIntentRequiresCaptureEventNotification>((Stripe.Events.V1PaymentIntentRequiresCaptureEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1PaymentIntentRequiresReauthorizationEventNotification)
                {
                    this.v1PaymentIntentRequiresReauthorization.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1PaymentIntentRequiresReauthorizationEventNotification>((Stripe.Events.V1PaymentIntentRequiresReauthorizationEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1PaymentIntentSucceededEventNotification)
                {
                    this.v1PaymentIntentSucceeded.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1PaymentIntentSucceededEventNotification>((Stripe.Events.V1PaymentIntentSucceededEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1PaymentLinkActivatedEventNotification)
                {
                    this.v1PaymentLinkActivated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1PaymentLinkActivatedEventNotification>((Stripe.Events.V1PaymentLinkActivatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1PaymentLinkCreatedEventNotification)
                {
                    this.v1PaymentLinkCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1PaymentLinkCreatedEventNotification>((Stripe.Events.V1PaymentLinkCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1PaymentLinkDeactivatedEventNotification)
                {
                    this.v1PaymentLinkDeactivated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1PaymentLinkDeactivatedEventNotification>((Stripe.Events.V1PaymentLinkDeactivatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1PaymentLinkUpdatedEventNotification)
                {
                    this.v1PaymentLinkUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1PaymentLinkUpdatedEventNotification>((Stripe.Events.V1PaymentLinkUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1PaymentMethodAllowRedisplayChangedEventNotification)
                {
                    this.v1PaymentMethodAllowRedisplayChanged.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1PaymentMethodAllowRedisplayChangedEventNotification>((Stripe.Events.V1PaymentMethodAllowRedisplayChangedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1PaymentMethodAttachedEventNotification)
                {
                    this.v1PaymentMethodAttached.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1PaymentMethodAttachedEventNotification>((Stripe.Events.V1PaymentMethodAttachedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1PaymentMethodAutomaticallyUpdatedEventNotification)
                {
                    this.v1PaymentMethodAutomaticallyUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1PaymentMethodAutomaticallyUpdatedEventNotification>((Stripe.Events.V1PaymentMethodAutomaticallyUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1PaymentMethodCreatedEventNotification)
                {
                    this.v1PaymentMethodCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1PaymentMethodCreatedEventNotification>((Stripe.Events.V1PaymentMethodCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1PaymentMethodDetachedEventNotification)
                {
                    this.v1PaymentMethodDetached.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1PaymentMethodDetachedEventNotification>((Stripe.Events.V1PaymentMethodDetachedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1PaymentMethodUpdatedEventNotification)
                {
                    this.v1PaymentMethodUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1PaymentMethodUpdatedEventNotification>((Stripe.Events.V1PaymentMethodUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1PayoutCanceledEventNotification)
                {
                    this.v1PayoutCanceled.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1PayoutCanceledEventNotification>((Stripe.Events.V1PayoutCanceledEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1PayoutCreatedEventNotification)
                {
                    this.v1PayoutCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1PayoutCreatedEventNotification>((Stripe.Events.V1PayoutCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1PayoutFailedEventNotification)
                {
                    this.v1PayoutFailed.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1PayoutFailedEventNotification>((Stripe.Events.V1PayoutFailedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1PayoutInTransitEventNotification)
                {
                    this.v1PayoutInTransit.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1PayoutInTransitEventNotification>((Stripe.Events.V1PayoutInTransitEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1PayoutPaidEventNotification)
                {
                    this.v1PayoutPaid.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1PayoutPaidEventNotification>((Stripe.Events.V1PayoutPaidEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1PayoutReconciliationCompletedEventNotification)
                {
                    this.v1PayoutReconciliationCompleted.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1PayoutReconciliationCompletedEventNotification>((Stripe.Events.V1PayoutReconciliationCompletedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1PayoutUpdatedEventNotification)
                {
                    this.v1PayoutUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1PayoutUpdatedEventNotification>((Stripe.Events.V1PayoutUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1PersonAddressChangedEventNotification)
                {
                    this.v1PersonAddressChanged.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1PersonAddressChangedEventNotification>((Stripe.Events.V1PersonAddressChangedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1PersonCreatedEventNotification)
                {
                    this.v1PersonCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1PersonCreatedEventNotification>((Stripe.Events.V1PersonCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1PersonDeletedEventNotification)
                {
                    this.v1PersonDeleted.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1PersonDeletedEventNotification>((Stripe.Events.V1PersonDeletedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1PersonIdNumberChangedEventNotification)
                {
                    this.v1PersonIdNumberChanged.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1PersonIdNumberChangedEventNotification>((Stripe.Events.V1PersonIdNumberChangedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1PersonRelationshipChangedEventNotification)
                {
                    this.v1PersonRelationshipChanged.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1PersonRelationshipChangedEventNotification>((Stripe.Events.V1PersonRelationshipChangedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1PersonRequirementsChangedEventNotification)
                {
                    this.v1PersonRequirementsChanged.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1PersonRequirementsChangedEventNotification>((Stripe.Events.V1PersonRequirementsChangedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1PersonUpdatedEventNotification)
                {
                    this.v1PersonUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1PersonUpdatedEventNotification>((Stripe.Events.V1PersonUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1PlanCreatedEventNotification)
                {
                    this.v1PlanCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1PlanCreatedEventNotification>((Stripe.Events.V1PlanCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1PlanDeletedEventNotification)
                {
                    this.v1PlanDeleted.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1PlanDeletedEventNotification>((Stripe.Events.V1PlanDeletedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1PlanUpdatedEventNotification)
                {
                    this.v1PlanUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1PlanUpdatedEventNotification>((Stripe.Events.V1PlanUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1PriceActivatedEventNotification)
                {
                    this.v1PriceActivated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1PriceActivatedEventNotification>((Stripe.Events.V1PriceActivatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1PriceCreatedEventNotification)
                {
                    this.v1PriceCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1PriceCreatedEventNotification>((Stripe.Events.V1PriceCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1PriceDeactivatedEventNotification)
                {
                    this.v1PriceDeactivated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1PriceDeactivatedEventNotification>((Stripe.Events.V1PriceDeactivatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1PriceDeletedEventNotification)
                {
                    this.v1PriceDeleted.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1PriceDeletedEventNotification>((Stripe.Events.V1PriceDeletedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1PriceLookupKeyChangedEventNotification)
                {
                    this.v1PriceLookupKeyChanged.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1PriceLookupKeyChangedEventNotification>((Stripe.Events.V1PriceLookupKeyChangedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1PriceTaxBehaviorChangedEventNotification)
                {
                    this.v1PriceTaxBehaviorChanged.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1PriceTaxBehaviorChangedEventNotification>((Stripe.Events.V1PriceTaxBehaviorChangedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1PriceUpdatedEventNotification)
                {
                    this.v1PriceUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1PriceUpdatedEventNotification>((Stripe.Events.V1PriceUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1ProductActivatedEventNotification)
                {
                    this.v1ProductActivated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1ProductActivatedEventNotification>((Stripe.Events.V1ProductActivatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1ProductCreatedEventNotification)
                {
                    this.v1ProductCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1ProductCreatedEventNotification>((Stripe.Events.V1ProductCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1ProductDeactivatedEventNotification)
                {
                    this.v1ProductDeactivated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1ProductDeactivatedEventNotification>((Stripe.Events.V1ProductDeactivatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1ProductDefaultPriceChangedEventNotification)
                {
                    this.v1ProductDefaultPriceChanged.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1ProductDefaultPriceChangedEventNotification>((Stripe.Events.V1ProductDefaultPriceChangedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1ProductDeletedEventNotification)
                {
                    this.v1ProductDeleted.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1ProductDeletedEventNotification>((Stripe.Events.V1ProductDeletedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1ProductTaxCodeChangedEventNotification)
                {
                    this.v1ProductTaxCodeChanged.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1ProductTaxCodeChangedEventNotification>((Stripe.Events.V1ProductTaxCodeChangedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1ProductUpdatedEventNotification)
                {
                    this.v1ProductUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1ProductUpdatedEventNotification>((Stripe.Events.V1ProductUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1PromotionCodeCreatedEventNotification)
                {
                    this.v1PromotionCodeCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1PromotionCodeCreatedEventNotification>((Stripe.Events.V1PromotionCodeCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1PromotionCodeFullyRedeemedEventNotification)
                {
                    this.v1PromotionCodeFullyRedeemed.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1PromotionCodeFullyRedeemedEventNotification>((Stripe.Events.V1PromotionCodeFullyRedeemedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1PromotionCodeUpdatedEventNotification)
                {
                    this.v1PromotionCodeUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1PromotionCodeUpdatedEventNotification>((Stripe.Events.V1PromotionCodeUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1QuoteAcceptedEventNotification)
                {
                    this.v1QuoteAccepted.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1QuoteAcceptedEventNotification>((Stripe.Events.V1QuoteAcceptedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1QuoteCanceledEventNotification)
                {
                    this.v1QuoteCanceled.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1QuoteCanceledEventNotification>((Stripe.Events.V1QuoteCanceledEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1QuoteCreatedEventNotification)
                {
                    this.v1QuoteCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1QuoteCreatedEventNotification>((Stripe.Events.V1QuoteCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1QuoteFinalizedEventNotification)
                {
                    this.v1QuoteFinalized.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1QuoteFinalizedEventNotification>((Stripe.Events.V1QuoteFinalizedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1RadarEarlyFraudWarningActionableChangedEventNotification)
                {
                    this.v1RadarEarlyFraudWarningActionableChanged.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1RadarEarlyFraudWarningActionableChangedEventNotification>((Stripe.Events.V1RadarEarlyFraudWarningActionableChangedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1RadarEarlyFraudWarningCreatedEventNotification)
                {
                    this.v1RadarEarlyFraudWarningCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1RadarEarlyFraudWarningCreatedEventNotification>((Stripe.Events.V1RadarEarlyFraudWarningCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1RadarEarlyFraudWarningUpdatedEventNotification)
                {
                    this.v1RadarEarlyFraudWarningUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1RadarEarlyFraudWarningUpdatedEventNotification>((Stripe.Events.V1RadarEarlyFraudWarningUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1RefundCanceledEventNotification)
                {
                    this.v1RefundCanceled.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1RefundCanceledEventNotification>((Stripe.Events.V1RefundCanceledEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1RefundCreatedEventNotification)
                {
                    this.v1RefundCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1RefundCreatedEventNotification>((Stripe.Events.V1RefundCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1RefundFailedEventNotification)
                {
                    this.v1RefundFailed.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1RefundFailedEventNotification>((Stripe.Events.V1RefundFailedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1RefundPendingEventNotification)
                {
                    this.v1RefundPending.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1RefundPendingEventNotification>((Stripe.Events.V1RefundPendingEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1RefundRequiresActionEventNotification)
                {
                    this.v1RefundRequiresAction.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1RefundRequiresActionEventNotification>((Stripe.Events.V1RefundRequiresActionEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1RefundSucceededEventNotification)
                {
                    this.v1RefundSucceeded.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1RefundSucceededEventNotification>((Stripe.Events.V1RefundSucceededEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1RefundUpdatedEventNotification)
                {
                    this.v1RefundUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1RefundUpdatedEventNotification>((Stripe.Events.V1RefundUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1ReportingReportTypeDataAvailableEventNotification)
                {
                    this.v1ReportingReportTypeDataAvailable.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1ReportingReportTypeDataAvailableEventNotification>((Stripe.Events.V1ReportingReportTypeDataAvailableEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1ReserveHoldReleaseScheduleChangedEventNotification)
                {
                    this.v1ReserveHoldReleaseScheduleChanged.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1ReserveHoldReleaseScheduleChangedEventNotification>((Stripe.Events.V1ReserveHoldReleaseScheduleChangedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1ReservePlanPercentChangedEventNotification)
                {
                    this.v1ReservePlanPercentChanged.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1ReservePlanPercentChangedEventNotification>((Stripe.Events.V1ReservePlanPercentChangedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1ReviewApprovedEventNotification)
                {
                    this.v1ReviewApproved.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1ReviewApprovedEventNotification>((Stripe.Events.V1ReviewApprovedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1ReviewClosedEventNotification)
                {
                    this.v1ReviewClosed.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1ReviewClosedEventNotification>((Stripe.Events.V1ReviewClosedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1ReviewOpenedEventNotification)
                {
                    this.v1ReviewOpened.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1ReviewOpenedEventNotification>((Stripe.Events.V1ReviewOpenedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1SetupIntentCanceledEventNotification)
                {
                    this.v1SetupIntentCanceled.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1SetupIntentCanceledEventNotification>((Stripe.Events.V1SetupIntentCanceledEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1SetupIntentCreatedEventNotification)
                {
                    this.v1SetupIntentCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1SetupIntentCreatedEventNotification>((Stripe.Events.V1SetupIntentCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1SetupIntentProcessingEventNotification)
                {
                    this.v1SetupIntentProcessing.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1SetupIntentProcessingEventNotification>((Stripe.Events.V1SetupIntentProcessingEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1SetupIntentRequiresActionEventNotification)
                {
                    this.v1SetupIntentRequiresAction.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1SetupIntentRequiresActionEventNotification>((Stripe.Events.V1SetupIntentRequiresActionEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1SetupIntentRequiresConfirmationEventNotification)
                {
                    this.v1SetupIntentRequiresConfirmation.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1SetupIntentRequiresConfirmationEventNotification>((Stripe.Events.V1SetupIntentRequiresConfirmationEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1SetupIntentRequiresPaymentMethodEventNotification)
                {
                    this.v1SetupIntentRequiresPaymentMethod.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1SetupIntentRequiresPaymentMethodEventNotification>((Stripe.Events.V1SetupIntentRequiresPaymentMethodEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1SetupIntentSetupFailedEventNotification)
                {
                    this.v1SetupIntentSetupFailed.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1SetupIntentSetupFailedEventNotification>((Stripe.Events.V1SetupIntentSetupFailedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1SetupIntentSucceededEventNotification)
                {
                    this.v1SetupIntentSucceeded.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1SetupIntentSucceededEventNotification>((Stripe.Events.V1SetupIntentSucceededEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1SigmaScheduledQueryRunCreatedEventNotification)
                {
                    this.v1SigmaScheduledQueryRunCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1SigmaScheduledQueryRunCreatedEventNotification>((Stripe.Events.V1SigmaScheduledQueryRunCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1SourceCanceledEventNotification)
                {
                    this.v1SourceCanceled.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1SourceCanceledEventNotification>((Stripe.Events.V1SourceCanceledEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1SourceChargeableEventNotification)
                {
                    this.v1SourceChargeable.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1SourceChargeableEventNotification>((Stripe.Events.V1SourceChargeableEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1SourceConsumedEventNotification)
                {
                    this.v1SourceConsumed.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1SourceConsumedEventNotification>((Stripe.Events.V1SourceConsumedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1SourceFailedEventNotification)
                {
                    this.v1SourceFailed.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1SourceFailedEventNotification>((Stripe.Events.V1SourceFailedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1SourceMandateNotificationPendingEventNotification)
                {
                    this.v1SourceMandateNotificationPending.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1SourceMandateNotificationPendingEventNotification>((Stripe.Events.V1SourceMandateNotificationPendingEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1SourceMandateNotificationSubmittedEventNotification)
                {
                    this.v1SourceMandateNotificationSubmitted.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1SourceMandateNotificationSubmittedEventNotification>((Stripe.Events.V1SourceMandateNotificationSubmittedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1SourceMandateRevokedEventNotification)
                {
                    this.v1SourceMandateRevoked.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1SourceMandateRevokedEventNotification>((Stripe.Events.V1SourceMandateRevokedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1SourcePendingEventNotification)
                {
                    this.v1SourcePending.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1SourcePendingEventNotification>((Stripe.Events.V1SourcePendingEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1SourceRefundAttributesRequiredEventNotification)
                {
                    this.v1SourceRefundAttributesRequired.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1SourceRefundAttributesRequiredEventNotification>((Stripe.Events.V1SourceRefundAttributesRequiredEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1SourceTransactionFailedEventNotification)
                {
                    this.v1SourceTransactionFailed.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1SourceTransactionFailedEventNotification>((Stripe.Events.V1SourceTransactionFailedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1SourceTransactionPendingEventNotification)
                {
                    this.v1SourceTransactionPending.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1SourceTransactionPendingEventNotification>((Stripe.Events.V1SourceTransactionPendingEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1SourceTransactionSucceededEventNotification)
                {
                    this.v1SourceTransactionSucceeded.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1SourceTransactionSucceededEventNotification>((Stripe.Events.V1SourceTransactionSucceededEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1SubscriptionScheduleAbortedEventNotification)
                {
                    this.v1SubscriptionScheduleAborted.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1SubscriptionScheduleAbortedEventNotification>((Stripe.Events.V1SubscriptionScheduleAbortedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1SubscriptionScheduleCanceledEventNotification)
                {
                    this.v1SubscriptionScheduleCanceled.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1SubscriptionScheduleCanceledEventNotification>((Stripe.Events.V1SubscriptionScheduleCanceledEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1SubscriptionScheduleCompletedEventNotification)
                {
                    this.v1SubscriptionScheduleCompleted.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1SubscriptionScheduleCompletedEventNotification>((Stripe.Events.V1SubscriptionScheduleCompletedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1SubscriptionScheduleCreatedEventNotification)
                {
                    this.v1SubscriptionScheduleCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1SubscriptionScheduleCreatedEventNotification>((Stripe.Events.V1SubscriptionScheduleCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1SubscriptionScheduleExpiringEventNotification)
                {
                    this.v1SubscriptionScheduleExpiring.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1SubscriptionScheduleExpiringEventNotification>((Stripe.Events.V1SubscriptionScheduleExpiringEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1SubscriptionSchedulePhaseAddedEventNotification)
                {
                    this.v1SubscriptionSchedulePhaseAdded.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1SubscriptionSchedulePhaseAddedEventNotification>((Stripe.Events.V1SubscriptionSchedulePhaseAddedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1SubscriptionSchedulePhaseDefaultTaxRatesChangedEventNotification)
                {
                    this.v1SubscriptionSchedulePhaseDefaultTaxRatesChanged.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1SubscriptionSchedulePhaseDefaultTaxRatesChangedEventNotification>((Stripe.Events.V1SubscriptionSchedulePhaseDefaultTaxRatesChangedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1SubscriptionSchedulePhaseEndDateChangedEventNotification)
                {
                    this.v1SubscriptionSchedulePhaseEndDateChanged.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1SubscriptionSchedulePhaseEndDateChangedEventNotification>((Stripe.Events.V1SubscriptionSchedulePhaseEndDateChangedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1SubscriptionSchedulePhaseRemovedEventNotification)
                {
                    this.v1SubscriptionSchedulePhaseRemoved.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1SubscriptionSchedulePhaseRemovedEventNotification>((Stripe.Events.V1SubscriptionSchedulePhaseRemovedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1SubscriptionSchedulePhaseStartedEventNotification)
                {
                    this.v1SubscriptionSchedulePhaseStarted.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1SubscriptionSchedulePhaseStartedEventNotification>((Stripe.Events.V1SubscriptionSchedulePhaseStartedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1SubscriptionSchedulePhaseTrialEndChangedEventNotification)
                {
                    this.v1SubscriptionSchedulePhaseTrialEndChanged.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1SubscriptionSchedulePhaseTrialEndChangedEventNotification>((Stripe.Events.V1SubscriptionSchedulePhaseTrialEndChangedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1SubscriptionScheduleReleasedEventNotification)
                {
                    this.v1SubscriptionScheduleReleased.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1SubscriptionScheduleReleasedEventNotification>((Stripe.Events.V1SubscriptionScheduleReleasedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1SubscriptionScheduleUpdatedEventNotification)
                {
                    this.v1SubscriptionScheduleUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1SubscriptionScheduleUpdatedEventNotification>((Stripe.Events.V1SubscriptionScheduleUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1TaxSettingsActiveEventNotification)
                {
                    this.v1TaxSettingsActive.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1TaxSettingsActiveEventNotification>((Stripe.Events.V1TaxSettingsActiveEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1TaxSettingsPendingEventNotification)
                {
                    this.v1TaxSettingsPending.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1TaxSettingsPendingEventNotification>((Stripe.Events.V1TaxSettingsPendingEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1TaxSettingsUpdatedEventNotification)
                {
                    this.v1TaxSettingsUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1TaxSettingsUpdatedEventNotification>((Stripe.Events.V1TaxSettingsUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1TaxRateActivatedEventNotification)
                {
                    this.v1TaxRateActivated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1TaxRateActivatedEventNotification>((Stripe.Events.V1TaxRateActivatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1TaxRateCreatedEventNotification)
                {
                    this.v1TaxRateCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1TaxRateCreatedEventNotification>((Stripe.Events.V1TaxRateCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1TaxRateDeactivatedEventNotification)
                {
                    this.v1TaxRateDeactivated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1TaxRateDeactivatedEventNotification>((Stripe.Events.V1TaxRateDeactivatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1TaxRateUpdatedEventNotification)
                {
                    this.v1TaxRateUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1TaxRateUpdatedEventNotification>((Stripe.Events.V1TaxRateUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1TerminalReaderActionFailedEventNotification)
                {
                    this.v1TerminalReaderActionFailed.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1TerminalReaderActionFailedEventNotification>((Stripe.Events.V1TerminalReaderActionFailedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1TerminalReaderActionSucceededEventNotification)
                {
                    this.v1TerminalReaderActionSucceeded.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1TerminalReaderActionSucceededEventNotification>((Stripe.Events.V1TerminalReaderActionSucceededEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1TerminalReaderActionUpdatedEventNotification)
                {
                    this.v1TerminalReaderActionUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1TerminalReaderActionUpdatedEventNotification>((Stripe.Events.V1TerminalReaderActionUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1TestHelpersTestClockAdvancingEventNotification)
                {
                    this.v1TestHelpersTestClockAdvancing.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1TestHelpersTestClockAdvancingEventNotification>((Stripe.Events.V1TestHelpersTestClockAdvancingEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1TestHelpersTestClockCreatedEventNotification)
                {
                    this.v1TestHelpersTestClockCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1TestHelpersTestClockCreatedEventNotification>((Stripe.Events.V1TestHelpersTestClockCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1TestHelpersTestClockDeletedEventNotification)
                {
                    this.v1TestHelpersTestClockDeleted.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1TestHelpersTestClockDeletedEventNotification>((Stripe.Events.V1TestHelpersTestClockDeletedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1TestHelpersTestClockInternalFailureEventNotification)
                {
                    this.v1TestHelpersTestClockInternalFailure.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1TestHelpersTestClockInternalFailureEventNotification>((Stripe.Events.V1TestHelpersTestClockInternalFailureEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1TestHelpersTestClockReadyEventNotification)
                {
                    this.v1TestHelpersTestClockReady.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1TestHelpersTestClockReadyEventNotification>((Stripe.Events.V1TestHelpersTestClockReadyEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1TopupCanceledEventNotification)
                {
                    this.v1TopupCanceled.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1TopupCanceledEventNotification>((Stripe.Events.V1TopupCanceledEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1TopupCreatedEventNotification)
                {
                    this.v1TopupCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1TopupCreatedEventNotification>((Stripe.Events.V1TopupCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1TopupFailedEventNotification)
                {
                    this.v1TopupFailed.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1TopupFailedEventNotification>((Stripe.Events.V1TopupFailedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1TopupReversedEventNotification)
                {
                    this.v1TopupReversed.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1TopupReversedEventNotification>((Stripe.Events.V1TopupReversedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1TopupSucceededEventNotification)
                {
                    this.v1TopupSucceeded.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1TopupSucceededEventNotification>((Stripe.Events.V1TopupSucceededEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1TransferCreatedEventNotification)
                {
                    this.v1TransferCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1TransferCreatedEventNotification>((Stripe.Events.V1TransferCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1TransferReversedEventNotification)
                {
                    this.v1TransferReversed.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1TransferReversedEventNotification>((Stripe.Events.V1TransferReversedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1TransferUpdatedEventNotification)
                {
                    this.v1TransferUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1TransferUpdatedEventNotification>((Stripe.Events.V1TransferUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1TreasuryReceivedDebitFailedEventNotification)
                {
                    this.v1TreasuryReceivedDebitFailed.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1TreasuryReceivedDebitFailedEventNotification>((Stripe.Events.V1TreasuryReceivedDebitFailedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V1TreasuryReceivedDebitSucceededEventNotification)
                {
                    this.v1TreasuryReceivedDebitSucceeded.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V1TreasuryReceivedDebitSucceededEventNotification>((Stripe.Events.V1TreasuryReceivedDebitSucceededEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2BillingContractActivatedEventNotification)
                {
                    this.v2BillingContractActivated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2BillingContractActivatedEventNotification>((Stripe.Events.V2BillingContractActivatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2BillingContractCanceledEventNotification)
                {
                    this.v2BillingContractCanceled.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2BillingContractCanceledEventNotification>((Stripe.Events.V2BillingContractCanceledEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2BillingContractCollectionBlockedEventNotification)
                {
                    this.v2BillingContractCollectionBlocked.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2BillingContractCollectionBlockedEventNotification>((Stripe.Events.V2BillingContractCollectionBlockedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2BillingContractCollectionCurrentEventNotification)
                {
                    this.v2BillingContractCollectionCurrent.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2BillingContractCollectionCurrentEventNotification>((Stripe.Events.V2BillingContractCollectionCurrentEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2BillingContractCollectionPastDueEventNotification)
                {
                    this.v2BillingContractCollectionPastDue.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2BillingContractCollectionPastDueEventNotification>((Stripe.Events.V2BillingContractCollectionPastDueEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2BillingContractCollectionUnpaidEventNotification)
                {
                    this.v2BillingContractCollectionUnpaid.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2BillingContractCollectionUnpaidEventNotification>((Stripe.Events.V2BillingContractCollectionUnpaidEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2BillingContractCreatedEventNotification)
                {
                    this.v2BillingContractCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2BillingContractCreatedEventNotification>((Stripe.Events.V2BillingContractCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2BillingContractEndedEventNotification)
                {
                    this.v2BillingContractEnded.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2BillingContractEndedEventNotification>((Stripe.Events.V2BillingContractEndedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2BillingContractUpdatedEventNotification)
                {
                    this.v2BillingContractUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2BillingContractUpdatedEventNotification>((Stripe.Events.V2BillingContractUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2BillingContractTermCreatedEventNotification)
                {
                    this.v2BillingContractTermCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2BillingContractTermCreatedEventNotification>((Stripe.Events.V2BillingContractTermCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2BillingContractTermDeletedEventNotification)
                {
                    this.v2BillingContractTermDeleted.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2BillingContractTermDeletedEventNotification>((Stripe.Events.V2BillingContractTermDeletedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2BillingContractTermPricingOverrideEndedEventNotification)
                {
                    this.v2BillingContractTermPricingOverrideEnded.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2BillingContractTermPricingOverrideEndedEventNotification>((Stripe.Events.V2BillingContractTermPricingOverrideEndedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2BillingContractTermPricingOverrideStartedEventNotification)
                {
                    this.v2BillingContractTermPricingOverrideStarted.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2BillingContractTermPricingOverrideStartedEventNotification>((Stripe.Events.V2BillingContractTermPricingOverrideStartedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2BillingContractTermRecurringPriceEndedEventNotification)
                {
                    this.v2BillingContractTermRecurringPriceEnded.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2BillingContractTermRecurringPriceEndedEventNotification>((Stripe.Events.V2BillingContractTermRecurringPriceEndedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2BillingContractTermRecurringPriceStartedEventNotification)
                {
                    this.v2BillingContractTermRecurringPriceStarted.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2BillingContractTermRecurringPriceStartedEventNotification>((Stripe.Events.V2BillingContractTermRecurringPriceStartedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2BillingContractTermScheduledFeeServicePeriodEndedEventNotification)
                {
                    this.v2BillingContractTermScheduledFeeServicePeriodEnded.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2BillingContractTermScheduledFeeServicePeriodEndedEventNotification>((Stripe.Events.V2BillingContractTermScheduledFeeServicePeriodEndedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2BillingContractTermScheduledFeeServicePeriodStartedEventNotification)
                {
                    this.v2BillingContractTermScheduledFeeServicePeriodStarted.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2BillingContractTermScheduledFeeServicePeriodStartedEventNotification>((Stripe.Events.V2BillingContractTermScheduledFeeServicePeriodStartedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2BillingContractTermUpdatedEventNotification)
                {
                    this.v2BillingContractTermUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2BillingContractTermUpdatedEventNotification>((Stripe.Events.V2BillingContractTermUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2BillingLicenseFeeCreatedEventNotification)
                {
                    this.v2BillingLicenseFeeCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2BillingLicenseFeeCreatedEventNotification>((Stripe.Events.V2BillingLicenseFeeCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2BillingLicenseFeeUpdatedEventNotification)
                {
                    this.v2BillingLicenseFeeUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2BillingLicenseFeeUpdatedEventNotification>((Stripe.Events.V2BillingLicenseFeeUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2BillingLicenseFeeVersionCreatedEventNotification)
                {
                    this.v2BillingLicenseFeeVersionCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2BillingLicenseFeeVersionCreatedEventNotification>((Stripe.Events.V2BillingLicenseFeeVersionCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2BillingLicensedItemCreatedEventNotification)
                {
                    this.v2BillingLicensedItemCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2BillingLicensedItemCreatedEventNotification>((Stripe.Events.V2BillingLicensedItemCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2BillingLicensedItemUpdatedEventNotification)
                {
                    this.v2BillingLicensedItemUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2BillingLicensedItemUpdatedEventNotification>((Stripe.Events.V2BillingLicensedItemUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2BillingMeteredItemCreatedEventNotification)
                {
                    this.v2BillingMeteredItemCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2BillingMeteredItemCreatedEventNotification>((Stripe.Events.V2BillingMeteredItemCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2BillingMeteredItemUpdatedEventNotification)
                {
                    this.v2BillingMeteredItemUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2BillingMeteredItemUpdatedEventNotification>((Stripe.Events.V2BillingMeteredItemUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2BillingPricingPlanCreatedEventNotification)
                {
                    this.v2BillingPricingPlanCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2BillingPricingPlanCreatedEventNotification>((Stripe.Events.V2BillingPricingPlanCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2BillingPricingPlanUpdatedEventNotification)
                {
                    this.v2BillingPricingPlanUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2BillingPricingPlanUpdatedEventNotification>((Stripe.Events.V2BillingPricingPlanUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2BillingPricingPlanComponentCreatedEventNotification)
                {
                    this.v2BillingPricingPlanComponentCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2BillingPricingPlanComponentCreatedEventNotification>((Stripe.Events.V2BillingPricingPlanComponentCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2BillingPricingPlanComponentUpdatedEventNotification)
                {
                    this.v2BillingPricingPlanComponentUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2BillingPricingPlanComponentUpdatedEventNotification>((Stripe.Events.V2BillingPricingPlanComponentUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2BillingPricingPlanSubscriptionCollectionAwaitingCustomerActionEventNotification)
                {
                    this.v2BillingPricingPlanSubscriptionCollectionAwaitingCustomerAction.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2BillingPricingPlanSubscriptionCollectionAwaitingCustomerActionEventNotification>((Stripe.Events.V2BillingPricingPlanSubscriptionCollectionAwaitingCustomerActionEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2BillingPricingPlanSubscriptionCollectionCurrentEventNotification)
                {
                    this.v2BillingPricingPlanSubscriptionCollectionCurrent.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2BillingPricingPlanSubscriptionCollectionCurrentEventNotification>((Stripe.Events.V2BillingPricingPlanSubscriptionCollectionCurrentEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2BillingPricingPlanSubscriptionCollectionPastDueEventNotification)
                {
                    this.v2BillingPricingPlanSubscriptionCollectionPastDue.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2BillingPricingPlanSubscriptionCollectionPastDueEventNotification>((Stripe.Events.V2BillingPricingPlanSubscriptionCollectionPastDueEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2BillingPricingPlanSubscriptionCollectionPausedEventNotification)
                {
                    this.v2BillingPricingPlanSubscriptionCollectionPaused.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2BillingPricingPlanSubscriptionCollectionPausedEventNotification>((Stripe.Events.V2BillingPricingPlanSubscriptionCollectionPausedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2BillingPricingPlanSubscriptionCollectionUnpaidEventNotification)
                {
                    this.v2BillingPricingPlanSubscriptionCollectionUnpaid.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2BillingPricingPlanSubscriptionCollectionUnpaidEventNotification>((Stripe.Events.V2BillingPricingPlanSubscriptionCollectionUnpaidEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2BillingPricingPlanSubscriptionServicingActivatedEventNotification)
                {
                    this.v2BillingPricingPlanSubscriptionServicingActivated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2BillingPricingPlanSubscriptionServicingActivatedEventNotification>((Stripe.Events.V2BillingPricingPlanSubscriptionServicingActivatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2BillingPricingPlanSubscriptionServicingCanceledEventNotification)
                {
                    this.v2BillingPricingPlanSubscriptionServicingCanceled.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2BillingPricingPlanSubscriptionServicingCanceledEventNotification>((Stripe.Events.V2BillingPricingPlanSubscriptionServicingCanceledEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2BillingPricingPlanSubscriptionServicingPausedEventNotification)
                {
                    this.v2BillingPricingPlanSubscriptionServicingPaused.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2BillingPricingPlanSubscriptionServicingPausedEventNotification>((Stripe.Events.V2BillingPricingPlanSubscriptionServicingPausedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2BillingPricingPlanVersionCreatedEventNotification)
                {
                    this.v2BillingPricingPlanVersionCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2BillingPricingPlanVersionCreatedEventNotification>((Stripe.Events.V2BillingPricingPlanVersionCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2BillingRateCardCreatedEventNotification)
                {
                    this.v2BillingRateCardCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2BillingRateCardCreatedEventNotification>((Stripe.Events.V2BillingRateCardCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2BillingRateCardUpdatedEventNotification)
                {
                    this.v2BillingRateCardUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2BillingRateCardUpdatedEventNotification>((Stripe.Events.V2BillingRateCardUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2BillingRateCardCustomPricingUnitOverageRateCreatedEventNotification)
                {
                    this.v2BillingRateCardCustomPricingUnitOverageRateCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2BillingRateCardCustomPricingUnitOverageRateCreatedEventNotification>((Stripe.Events.V2BillingRateCardCustomPricingUnitOverageRateCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2BillingRateCardRateCreatedEventNotification)
                {
                    this.v2BillingRateCardRateCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2BillingRateCardRateCreatedEventNotification>((Stripe.Events.V2BillingRateCardRateCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2BillingRateCardSubscriptionActivatedEventNotification)
                {
                    this.v2BillingRateCardSubscriptionActivated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2BillingRateCardSubscriptionActivatedEventNotification>((Stripe.Events.V2BillingRateCardSubscriptionActivatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2BillingRateCardSubscriptionCanceledEventNotification)
                {
                    this.v2BillingRateCardSubscriptionCanceled.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2BillingRateCardSubscriptionCanceledEventNotification>((Stripe.Events.V2BillingRateCardSubscriptionCanceledEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2BillingRateCardSubscriptionCollectionAwaitingCustomerActionEventNotification)
                {
                    this.v2BillingRateCardSubscriptionCollectionAwaitingCustomerAction.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2BillingRateCardSubscriptionCollectionAwaitingCustomerActionEventNotification>((Stripe.Events.V2BillingRateCardSubscriptionCollectionAwaitingCustomerActionEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2BillingRateCardSubscriptionCollectionCurrentEventNotification)
                {
                    this.v2BillingRateCardSubscriptionCollectionCurrent.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2BillingRateCardSubscriptionCollectionCurrentEventNotification>((Stripe.Events.V2BillingRateCardSubscriptionCollectionCurrentEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2BillingRateCardSubscriptionCollectionPastDueEventNotification)
                {
                    this.v2BillingRateCardSubscriptionCollectionPastDue.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2BillingRateCardSubscriptionCollectionPastDueEventNotification>((Stripe.Events.V2BillingRateCardSubscriptionCollectionPastDueEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2BillingRateCardSubscriptionCollectionPausedEventNotification)
                {
                    this.v2BillingRateCardSubscriptionCollectionPaused.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2BillingRateCardSubscriptionCollectionPausedEventNotification>((Stripe.Events.V2BillingRateCardSubscriptionCollectionPausedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2BillingRateCardSubscriptionCollectionUnpaidEventNotification)
                {
                    this.v2BillingRateCardSubscriptionCollectionUnpaid.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2BillingRateCardSubscriptionCollectionUnpaidEventNotification>((Stripe.Events.V2BillingRateCardSubscriptionCollectionUnpaidEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2BillingRateCardSubscriptionServicingActivatedEventNotification)
                {
                    this.v2BillingRateCardSubscriptionServicingActivated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2BillingRateCardSubscriptionServicingActivatedEventNotification>((Stripe.Events.V2BillingRateCardSubscriptionServicingActivatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2BillingRateCardSubscriptionServicingCanceledEventNotification)
                {
                    this.v2BillingRateCardSubscriptionServicingCanceled.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2BillingRateCardSubscriptionServicingCanceledEventNotification>((Stripe.Events.V2BillingRateCardSubscriptionServicingCanceledEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2BillingRateCardSubscriptionServicingPausedEventNotification)
                {
                    this.v2BillingRateCardSubscriptionServicingPaused.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2BillingRateCardSubscriptionServicingPausedEventNotification>((Stripe.Events.V2BillingRateCardSubscriptionServicingPausedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2BillingRateCardVersionCreatedEventNotification)
                {
                    this.v2BillingRateCardVersionCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2BillingRateCardVersionCreatedEventNotification>((Stripe.Events.V2BillingRateCardVersionCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CommerceProductCatalogImportsFailedEventNotification)
                {
                    this.v2CommerceProductCatalogImportsFailed.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CommerceProductCatalogImportsFailedEventNotification>((Stripe.Events.V2CommerceProductCatalogImportsFailedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CommerceProductCatalogImportsProcessingEventNotification)
                {
                    this.v2CommerceProductCatalogImportsProcessing.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CommerceProductCatalogImportsProcessingEventNotification>((Stripe.Events.V2CommerceProductCatalogImportsProcessingEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CommerceProductCatalogImportsSucceededEventNotification)
                {
                    this.v2CommerceProductCatalogImportsSucceeded.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CommerceProductCatalogImportsSucceededEventNotification>((Stripe.Events.V2CommerceProductCatalogImportsSucceededEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CommerceProductCatalogImportsSucceededWithErrorsEventNotification)
                {
                    this.v2CommerceProductCatalogImportsSucceededWithErrors.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CommerceProductCatalogImportsSucceededWithErrorsEventNotification>((Stripe.Events.V2CommerceProductCatalogImportsSucceededWithErrorsEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreAccountClosedEventNotification)
                {
                    this.v2CoreAccountClosed.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountClosedEventNotification>((Stripe.Events.V2CoreAccountClosedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreAccountConnectedEventNotification)
                {
                    this.v2CoreAccountConnected.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountConnectedEventNotification>((Stripe.Events.V2CoreAccountConnectedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreAccountCreatedEventNotification)
                {
                    this.v2CoreAccountCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountCreatedEventNotification>((Stripe.Events.V2CoreAccountCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreAccountDisconnectedEventNotification)
                {
                    this.v2CoreAccountDisconnected.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountDisconnectedEventNotification>((Stripe.Events.V2CoreAccountDisconnectedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreAccountUpdatedEventNotification)
                {
                    this.v2CoreAccountUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountUpdatedEventNotification>((Stripe.Events.V2CoreAccountUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreAccountIncludingConfigurationCardCreatorCapabilityStatusUpdatedEventNotification)
                {
                    this.v2CoreAccountIncludingConfigurationCardCreatorCapabilityStatusUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountIncludingConfigurationCardCreatorCapabilityStatusUpdatedEventNotification>((Stripe.Events.V2CoreAccountIncludingConfigurationCardCreatorCapabilityStatusUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreAccountIncludingConfigurationCardCreatorUpdatedEventNotification)
                {
                    this.v2CoreAccountIncludingConfigurationCardCreatorUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountIncludingConfigurationCardCreatorUpdatedEventNotification>((Stripe.Events.V2CoreAccountIncludingConfigurationCardCreatorUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreAccountIncludingConfigurationCustomerCapabilityStatusUpdatedEventNotification)
                {
                    this.v2CoreAccountIncludingConfigurationCustomerCapabilityStatusUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountIncludingConfigurationCustomerCapabilityStatusUpdatedEventNotification>((Stripe.Events.V2CoreAccountIncludingConfigurationCustomerCapabilityStatusUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreAccountIncludingConfigurationCustomerUpdatedEventNotification)
                {
                    this.v2CoreAccountIncludingConfigurationCustomerUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountIncludingConfigurationCustomerUpdatedEventNotification>((Stripe.Events.V2CoreAccountIncludingConfigurationCustomerUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreAccountIncludingConfigurationMerchantCapabilityStatusUpdatedEventNotification)
                {
                    this.v2CoreAccountIncludingConfigurationMerchantCapabilityStatusUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountIncludingConfigurationMerchantCapabilityStatusUpdatedEventNotification>((Stripe.Events.V2CoreAccountIncludingConfigurationMerchantCapabilityStatusUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreAccountIncludingConfigurationMerchantUpdatedEventNotification)
                {
                    this.v2CoreAccountIncludingConfigurationMerchantUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountIncludingConfigurationMerchantUpdatedEventNotification>((Stripe.Events.V2CoreAccountIncludingConfigurationMerchantUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreAccountIncludingConfigurationMoneyManagerCapabilityStatusUpdatedEventNotification)
                {
                    this.v2CoreAccountIncludingConfigurationMoneyManagerCapabilityStatusUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountIncludingConfigurationMoneyManagerCapabilityStatusUpdatedEventNotification>((Stripe.Events.V2CoreAccountIncludingConfigurationMoneyManagerCapabilityStatusUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreAccountIncludingConfigurationMoneyManagerUpdatedEventNotification)
                {
                    this.v2CoreAccountIncludingConfigurationMoneyManagerUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountIncludingConfigurationMoneyManagerUpdatedEventNotification>((Stripe.Events.V2CoreAccountIncludingConfigurationMoneyManagerUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreAccountIncludingConfigurationRecipientCapabilityStatusUpdatedEventNotification)
                {
                    this.v2CoreAccountIncludingConfigurationRecipientCapabilityStatusUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountIncludingConfigurationRecipientCapabilityStatusUpdatedEventNotification>((Stripe.Events.V2CoreAccountIncludingConfigurationRecipientCapabilityStatusUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreAccountIncludingConfigurationRecipientUpdatedEventNotification)
                {
                    this.v2CoreAccountIncludingConfigurationRecipientUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountIncludingConfigurationRecipientUpdatedEventNotification>((Stripe.Events.V2CoreAccountIncludingConfigurationRecipientUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreAccountIncludingDefaultsUpdatedEventNotification)
                {
                    this.v2CoreAccountIncludingDefaultsUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountIncludingDefaultsUpdatedEventNotification>((Stripe.Events.V2CoreAccountIncludingDefaultsUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreAccountIncludingFutureRequirementsUpdatedEventNotification)
                {
                    this.v2CoreAccountIncludingFutureRequirementsUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountIncludingFutureRequirementsUpdatedEventNotification>((Stripe.Events.V2CoreAccountIncludingFutureRequirementsUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreAccountIncludingIdentityUpdatedEventNotification)
                {
                    this.v2CoreAccountIncludingIdentityUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountIncludingIdentityUpdatedEventNotification>((Stripe.Events.V2CoreAccountIncludingIdentityUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreAccountIncludingRequirementsUpdatedEventNotification)
                {
                    this.v2CoreAccountIncludingRequirementsUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountIncludingRequirementsUpdatedEventNotification>((Stripe.Events.V2CoreAccountIncludingRequirementsUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreAccountLinkReturnedEventNotification)
                {
                    this.v2CoreAccountLinkReturned.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountLinkReturnedEventNotification>((Stripe.Events.V2CoreAccountLinkReturnedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreAccountMergeCreatedEventNotification)
                {
                    this.v2CoreAccountMergeCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountMergeCreatedEventNotification>((Stripe.Events.V2CoreAccountMergeCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreAccountMergeFailedEventNotification)
                {
                    this.v2CoreAccountMergeFailed.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountMergeFailedEventNotification>((Stripe.Events.V2CoreAccountMergeFailedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreAccountMergePendingEventNotification)
                {
                    this.v2CoreAccountMergePending.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountMergePendingEventNotification>((Stripe.Events.V2CoreAccountMergePendingEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreAccountMergeRevertedEventNotification)
                {
                    this.v2CoreAccountMergeReverted.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountMergeRevertedEventNotification>((Stripe.Events.V2CoreAccountMergeRevertedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreAccountMergeSucceededEventNotification)
                {
                    this.v2CoreAccountMergeSucceeded.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountMergeSucceededEventNotification>((Stripe.Events.V2CoreAccountMergeSucceededEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreAccountMergeUpdatedEventNotification)
                {
                    this.v2CoreAccountMergeUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountMergeUpdatedEventNotification>((Stripe.Events.V2CoreAccountMergeUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreAccountPersonCreatedEventNotification)
                {
                    this.v2CoreAccountPersonCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountPersonCreatedEventNotification>((Stripe.Events.V2CoreAccountPersonCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreAccountPersonDeletedEventNotification)
                {
                    this.v2CoreAccountPersonDeleted.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountPersonDeletedEventNotification>((Stripe.Events.V2CoreAccountPersonDeletedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreAccountPersonUpdatedEventNotification)
                {
                    this.v2CoreAccountPersonUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountPersonUpdatedEventNotification>((Stripe.Events.V2CoreAccountPersonUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreAccountSignalsFraudulentWebsiteReadyEventNotification)
                {
                    this.v2CoreAccountSignalsFraudulentWebsiteReady.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreAccountSignalsFraudulentWebsiteReadyEventNotification>((Stripe.Events.V2CoreAccountSignalsFraudulentWebsiteReadyEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreApprovalRequestApprovedEventNotification)
                {
                    this.v2CoreApprovalRequestApproved.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreApprovalRequestApprovedEventNotification>((Stripe.Events.V2CoreApprovalRequestApprovedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreApprovalRequestCanceledEventNotification)
                {
                    this.v2CoreApprovalRequestCanceled.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreApprovalRequestCanceledEventNotification>((Stripe.Events.V2CoreApprovalRequestCanceledEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreApprovalRequestCreatedEventNotification)
                {
                    this.v2CoreApprovalRequestCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreApprovalRequestCreatedEventNotification>((Stripe.Events.V2CoreApprovalRequestCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreApprovalRequestExpiredEventNotification)
                {
                    this.v2CoreApprovalRequestExpired.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreApprovalRequestExpiredEventNotification>((Stripe.Events.V2CoreApprovalRequestExpiredEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreApprovalRequestFailedEventNotification)
                {
                    this.v2CoreApprovalRequestFailed.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreApprovalRequestFailedEventNotification>((Stripe.Events.V2CoreApprovalRequestFailedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreApprovalRequestRejectedEventNotification)
                {
                    this.v2CoreApprovalRequestRejected.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreApprovalRequestRejectedEventNotification>((Stripe.Events.V2CoreApprovalRequestRejectedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreApprovalRequestSucceededEventNotification)
                {
                    this.v2CoreApprovalRequestSucceeded.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreApprovalRequestSucceededEventNotification>((Stripe.Events.V2CoreApprovalRequestSucceededEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreBatchJobBatchFailedEventNotification)
                {
                    this.v2CoreBatchJobBatchFailed.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreBatchJobBatchFailedEventNotification>((Stripe.Events.V2CoreBatchJobBatchFailedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreBatchJobCanceledEventNotification)
                {
                    this.v2CoreBatchJobCanceled.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreBatchJobCanceledEventNotification>((Stripe.Events.V2CoreBatchJobCanceledEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreBatchJobCompletedEventNotification)
                {
                    this.v2CoreBatchJobCompleted.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreBatchJobCompletedEventNotification>((Stripe.Events.V2CoreBatchJobCompletedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreBatchJobCreatedEventNotification)
                {
                    this.v2CoreBatchJobCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreBatchJobCreatedEventNotification>((Stripe.Events.V2CoreBatchJobCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreBatchJobReadyForUploadEventNotification)
                {
                    this.v2CoreBatchJobReadyForUpload.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreBatchJobReadyForUploadEventNotification>((Stripe.Events.V2CoreBatchJobReadyForUploadEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreBatchJobTimeoutEventNotification)
                {
                    this.v2CoreBatchJobTimeout.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreBatchJobTimeoutEventNotification>((Stripe.Events.V2CoreBatchJobTimeoutEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreBatchJobUpdatedEventNotification)
                {
                    this.v2CoreBatchJobUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreBatchJobUpdatedEventNotification>((Stripe.Events.V2CoreBatchJobUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreBatchJobUploadTimeoutEventNotification)
                {
                    this.v2CoreBatchJobUploadTimeout.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreBatchJobUploadTimeoutEventNotification>((Stripe.Events.V2CoreBatchJobUploadTimeoutEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreBatchJobValidatingEventNotification)
                {
                    this.v2CoreBatchJobValidating.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreBatchJobValidatingEventNotification>((Stripe.Events.V2CoreBatchJobValidatingEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreBatchJobValidationFailedEventNotification)
                {
                    this.v2CoreBatchJobValidationFailed.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreBatchJobValidationFailedEventNotification>((Stripe.Events.V2CoreBatchJobValidationFailedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreClaimableSandboxClaimedEventNotification)
                {
                    this.v2CoreClaimableSandboxClaimed.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreClaimableSandboxClaimedEventNotification>((Stripe.Events.V2CoreClaimableSandboxClaimedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreClaimableSandboxCreatedEventNotification)
                {
                    this.v2CoreClaimableSandboxCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreClaimableSandboxCreatedEventNotification>((Stripe.Events.V2CoreClaimableSandboxCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreClaimableSandboxExpiredEventNotification)
                {
                    this.v2CoreClaimableSandboxExpired.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreClaimableSandboxExpiredEventNotification>((Stripe.Events.V2CoreClaimableSandboxExpiredEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreClaimableSandboxExpiringEventNotification)
                {
                    this.v2CoreClaimableSandboxExpiring.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreClaimableSandboxExpiringEventNotification>((Stripe.Events.V2CoreClaimableSandboxExpiringEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreClaimableSandboxUpdatedEventNotification)
                {
                    this.v2CoreClaimableSandboxUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreClaimableSandboxUpdatedEventNotification>((Stripe.Events.V2CoreClaimableSandboxUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreEventDestinationPingEventNotification)
                {
                    this.v2CoreEventDestinationPing.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreEventDestinationPingEventNotification>((Stripe.Events.V2CoreEventDestinationPingEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreHealthApiErrorFiringEventNotification)
                {
                    this.v2CoreHealthApiErrorFiring.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthApiErrorFiringEventNotification>((Stripe.Events.V2CoreHealthApiErrorFiringEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreHealthApiErrorResolvedEventNotification)
                {
                    this.v2CoreHealthApiErrorResolved.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthApiErrorResolvedEventNotification>((Stripe.Events.V2CoreHealthApiErrorResolvedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreHealthApiLatencyFiringEventNotification)
                {
                    this.v2CoreHealthApiLatencyFiring.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthApiLatencyFiringEventNotification>((Stripe.Events.V2CoreHealthApiLatencyFiringEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreHealthApiLatencyResolvedEventNotification)
                {
                    this.v2CoreHealthApiLatencyResolved.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthApiLatencyResolvedEventNotification>((Stripe.Events.V2CoreHealthApiLatencyResolvedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreHealthAuthorizationRateDropFiringEventNotification)
                {
                    this.v2CoreHealthAuthorizationRateDropFiring.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthAuthorizationRateDropFiringEventNotification>((Stripe.Events.V2CoreHealthAuthorizationRateDropFiringEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreHealthAuthorizationRateDropResolvedEventNotification)
                {
                    this.v2CoreHealthAuthorizationRateDropResolved.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthAuthorizationRateDropResolvedEventNotification>((Stripe.Events.V2CoreHealthAuthorizationRateDropResolvedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreHealthCustomPaymentMethodAdapterDegradedFiringEventNotification)
                {
                    this.v2CoreHealthCustomPaymentMethodAdapterDegradedFiring.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthCustomPaymentMethodAdapterDegradedFiringEventNotification>((Stripe.Events.V2CoreHealthCustomPaymentMethodAdapterDegradedFiringEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreHealthCustomPaymentMethodAdapterDegradedResolvedEventNotification)
                {
                    this.v2CoreHealthCustomPaymentMethodAdapterDegradedResolved.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthCustomPaymentMethodAdapterDegradedResolvedEventNotification>((Stripe.Events.V2CoreHealthCustomPaymentMethodAdapterDegradedResolvedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreHealthElementsErrorFiringEventNotification)
                {
                    this.v2CoreHealthElementsErrorFiring.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthElementsErrorFiringEventNotification>((Stripe.Events.V2CoreHealthElementsErrorFiringEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreHealthElementsErrorResolvedEventNotification)
                {
                    this.v2CoreHealthElementsErrorResolved.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthElementsErrorResolvedEventNotification>((Stripe.Events.V2CoreHealthElementsErrorResolvedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreHealthEventGenerationFailureResolvedEventNotification)
                {
                    this.v2CoreHealthEventGenerationFailureResolved.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthEventGenerationFailureResolvedEventNotification>((Stripe.Events.V2CoreHealthEventGenerationFailureResolvedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreHealthFraudRateIncreasedEventNotification)
                {
                    this.v2CoreHealthFraudRateIncreased.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthFraudRateIncreasedEventNotification>((Stripe.Events.V2CoreHealthFraudRateIncreasedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreHealthInvoiceCountDroppedFiringEventNotification)
                {
                    this.v2CoreHealthInvoiceCountDroppedFiring.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthInvoiceCountDroppedFiringEventNotification>((Stripe.Events.V2CoreHealthInvoiceCountDroppedFiringEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreHealthInvoiceCountDroppedResolvedEventNotification)
                {
                    this.v2CoreHealthInvoiceCountDroppedResolved.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthInvoiceCountDroppedResolvedEventNotification>((Stripe.Events.V2CoreHealthInvoiceCountDroppedResolvedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreHealthIssuingAuthorizationRequestErrorsFiringEventNotification)
                {
                    this.v2CoreHealthIssuingAuthorizationRequestErrorsFiring.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthIssuingAuthorizationRequestErrorsFiringEventNotification>((Stripe.Events.V2CoreHealthIssuingAuthorizationRequestErrorsFiringEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreHealthIssuingAuthorizationRequestErrorsResolvedEventNotification)
                {
                    this.v2CoreHealthIssuingAuthorizationRequestErrorsResolved.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthIssuingAuthorizationRequestErrorsResolvedEventNotification>((Stripe.Events.V2CoreHealthIssuingAuthorizationRequestErrorsResolvedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreHealthIssuingAuthorizationRequestTimeoutFiringEventNotification)
                {
                    this.v2CoreHealthIssuingAuthorizationRequestTimeoutFiring.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthIssuingAuthorizationRequestTimeoutFiringEventNotification>((Stripe.Events.V2CoreHealthIssuingAuthorizationRequestTimeoutFiringEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreHealthIssuingAuthorizationRequestTimeoutResolvedEventNotification)
                {
                    this.v2CoreHealthIssuingAuthorizationRequestTimeoutResolved.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthIssuingAuthorizationRequestTimeoutResolvedEventNotification>((Stripe.Events.V2CoreHealthIssuingAuthorizationRequestTimeoutResolvedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreHealthMeterEventSummariesDelayedFiringEventNotification)
                {
                    this.v2CoreHealthMeterEventSummariesDelayedFiring.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthMeterEventSummariesDelayedFiringEventNotification>((Stripe.Events.V2CoreHealthMeterEventSummariesDelayedFiringEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreHealthMeterEventSummariesDelayedResolvedEventNotification)
                {
                    this.v2CoreHealthMeterEventSummariesDelayedResolved.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthMeterEventSummariesDelayedResolvedEventNotification>((Stripe.Events.V2CoreHealthMeterEventSummariesDelayedResolvedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreHealthMetronomeNotificationLatencyFiringEventNotification)
                {
                    this.v2CoreHealthMetronomeNotificationLatencyFiring.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthMetronomeNotificationLatencyFiringEventNotification>((Stripe.Events.V2CoreHealthMetronomeNotificationLatencyFiringEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreHealthMetronomeNotificationLatencyResolvedEventNotification)
                {
                    this.v2CoreHealthMetronomeNotificationLatencyResolved.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthMetronomeNotificationLatencyResolvedEventNotification>((Stripe.Events.V2CoreHealthMetronomeNotificationLatencyResolvedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreHealthPaymentMethodErrorFiringEventNotification)
                {
                    this.v2CoreHealthPaymentMethodErrorFiring.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthPaymentMethodErrorFiringEventNotification>((Stripe.Events.V2CoreHealthPaymentMethodErrorFiringEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreHealthPaymentMethodErrorResolvedEventNotification)
                {
                    this.v2CoreHealthPaymentMethodErrorResolved.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthPaymentMethodErrorResolvedEventNotification>((Stripe.Events.V2CoreHealthPaymentMethodErrorResolvedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreHealthPaymentMethodMaintenanceWindowRescheduledEventNotification)
                {
                    this.v2CoreHealthPaymentMethodMaintenanceWindowRescheduled.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthPaymentMethodMaintenanceWindowRescheduledEventNotification>((Stripe.Events.V2CoreHealthPaymentMethodMaintenanceWindowRescheduledEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreHealthPaymentMethodMaintenanceWindowScheduledEventNotification)
                {
                    this.v2CoreHealthPaymentMethodMaintenanceWindowScheduled.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthPaymentMethodMaintenanceWindowScheduledEventNotification>((Stripe.Events.V2CoreHealthPaymentMethodMaintenanceWindowScheduledEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreHealthSepaDebitDelayedFiringEventNotification)
                {
                    this.v2CoreHealthSepaDebitDelayedFiring.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthSepaDebitDelayedFiringEventNotification>((Stripe.Events.V2CoreHealthSepaDebitDelayedFiringEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreHealthSepaDebitDelayedResolvedEventNotification)
                {
                    this.v2CoreHealthSepaDebitDelayedResolved.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthSepaDebitDelayedResolvedEventNotification>((Stripe.Events.V2CoreHealthSepaDebitDelayedResolvedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreHealthTrafficVolumeDropFiringEventNotification)
                {
                    this.v2CoreHealthTrafficVolumeDropFiring.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthTrafficVolumeDropFiringEventNotification>((Stripe.Events.V2CoreHealthTrafficVolumeDropFiringEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreHealthTrafficVolumeDropResolvedEventNotification)
                {
                    this.v2CoreHealthTrafficVolumeDropResolved.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthTrafficVolumeDropResolvedEventNotification>((Stripe.Events.V2CoreHealthTrafficVolumeDropResolvedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreHealthWebhookLatencyFiringEventNotification)
                {
                    this.v2CoreHealthWebhookLatencyFiring.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthWebhookLatencyFiringEventNotification>((Stripe.Events.V2CoreHealthWebhookLatencyFiringEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreHealthWebhookLatencyResolvedEventNotification)
                {
                    this.v2CoreHealthWebhookLatencyResolved.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreHealthWebhookLatencyResolvedEventNotification>((Stripe.Events.V2CoreHealthWebhookLatencyResolvedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreVaultNetworkTokenActivatedEventNotification)
                {
                    this.v2CoreVaultNetworkTokenActivated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreVaultNetworkTokenActivatedEventNotification>((Stripe.Events.V2CoreVaultNetworkTokenActivatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreVaultNetworkTokenAuthorizationRequirementsChangedEventNotification)
                {
                    this.v2CoreVaultNetworkTokenAuthorizationRequirementsChanged.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreVaultNetworkTokenAuthorizationRequirementsChangedEventNotification>((Stripe.Events.V2CoreVaultNetworkTokenAuthorizationRequirementsChangedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreVaultNetworkTokenDeactivatedEventNotification)
                {
                    this.v2CoreVaultNetworkTokenDeactivated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreVaultNetworkTokenDeactivatedEventNotification>((Stripe.Events.V2CoreVaultNetworkTokenDeactivatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreVaultNetworkTokenDetailsUpdatedEventNotification)
                {
                    this.v2CoreVaultNetworkTokenDetailsUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreVaultNetworkTokenDetailsUpdatedEventNotification>((Stripe.Events.V2CoreVaultNetworkTokenDetailsUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreVaultNetworkTokenSuspendedEventNotification)
                {
                    this.v2CoreVaultNetworkTokenSuspended.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreVaultNetworkTokenSuspendedEventNotification>((Stripe.Events.V2CoreVaultNetworkTokenSuspendedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreVaultNetworkTokenUnderlyingCardUpdatedEventNotification)
                {
                    this.v2CoreVaultNetworkTokenUnderlyingCardUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreVaultNetworkTokenUnderlyingCardUpdatedEventNotification>((Stripe.Events.V2CoreVaultNetworkTokenUnderlyingCardUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreVaultOutboundRouteCreatedEventNotification)
                {
                    this.v2CoreVaultOutboundRouteCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreVaultOutboundRouteCreatedEventNotification>((Stripe.Events.V2CoreVaultOutboundRouteCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreVaultOutboundRouteDeletedEventNotification)
                {
                    this.v2CoreVaultOutboundRouteDeleted.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreVaultOutboundRouteDeletedEventNotification>((Stripe.Events.V2CoreVaultOutboundRouteDeletedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2CoreVaultOutboundRouteUpdatedEventNotification)
                {
                    this.v2CoreVaultOutboundRouteUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2CoreVaultOutboundRouteUpdatedEventNotification>((Stripe.Events.V2CoreVaultOutboundRouteUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2DataQueryRunCreatedEventNotification)
                {
                    this.v2DataQueryRunCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2DataQueryRunCreatedEventNotification>((Stripe.Events.V2DataQueryRunCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2DataQueryRunFailedEventNotification)
                {
                    this.v2DataQueryRunFailed.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2DataQueryRunFailedEventNotification>((Stripe.Events.V2DataQueryRunFailedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2DataQueryRunSucceededEventNotification)
                {
                    this.v2DataQueryRunSucceeded.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2DataQueryRunSucceededEventNotification>((Stripe.Events.V2DataQueryRunSucceededEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2DataQueryRunUpdatedEventNotification)
                {
                    this.v2DataQueryRunUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2DataQueryRunUpdatedEventNotification>((Stripe.Events.V2DataQueryRunUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2DataReportRunCreatedEventNotification)
                {
                    this.v2DataReportRunCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2DataReportRunCreatedEventNotification>((Stripe.Events.V2DataReportRunCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2DataReportRunFailedEventNotification)
                {
                    this.v2DataReportRunFailed.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2DataReportRunFailedEventNotification>((Stripe.Events.V2DataReportRunFailedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2DataReportRunSucceededEventNotification)
                {
                    this.v2DataReportRunSucceeded.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2DataReportRunSucceededEventNotification>((Stripe.Events.V2DataReportRunSucceededEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2DataReportRunUpdatedEventNotification)
                {
                    this.v2DataReportRunUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2DataReportRunUpdatedEventNotification>((Stripe.Events.V2DataReportRunUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2DataReportingQueryRunCreatedEventNotification)
                {
                    this.v2DataReportingQueryRunCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2DataReportingQueryRunCreatedEventNotification>((Stripe.Events.V2DataReportingQueryRunCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2DataReportingQueryRunFailedEventNotification)
                {
                    this.v2DataReportingQueryRunFailed.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2DataReportingQueryRunFailedEventNotification>((Stripe.Events.V2DataReportingQueryRunFailedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2DataReportingQueryRunSucceededEventNotification)
                {
                    this.v2DataReportingQueryRunSucceeded.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2DataReportingQueryRunSucceededEventNotification>((Stripe.Events.V2DataReportingQueryRunSucceededEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2DataReportingQueryRunUpdatedEventNotification)
                {
                    this.v2DataReportingQueryRunUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2DataReportingQueryRunUpdatedEventNotification>((Stripe.Events.V2DataReportingQueryRunUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2ExtendExtensionRunFailedEventNotification)
                {
                    this.v2ExtendExtensionRunFailed.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2ExtendExtensionRunFailedEventNotification>((Stripe.Events.V2ExtendExtensionRunFailedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2ExtendObjectDefinitionCreatedEventNotification)
                {
                    this.v2ExtendObjectDefinitionCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2ExtendObjectDefinitionCreatedEventNotification>((Stripe.Events.V2ExtendObjectDefinitionCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2ExtendObjectDefinitionVersionCreatedEventNotification)
                {
                    this.v2ExtendObjectDefinitionVersionCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2ExtendObjectDefinitionVersionCreatedEventNotification>((Stripe.Events.V2ExtendObjectDefinitionVersionCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2ExtendWorkflowRunFailedEventNotification)
                {
                    this.v2ExtendWorkflowRunFailed.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2ExtendWorkflowRunFailedEventNotification>((Stripe.Events.V2ExtendWorkflowRunFailedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2ExtendWorkflowRunStartedEventNotification)
                {
                    this.v2ExtendWorkflowRunStarted.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2ExtendWorkflowRunStartedEventNotification>((Stripe.Events.V2ExtendWorkflowRunStartedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2ExtendWorkflowRunSucceededEventNotification)
                {
                    this.v2ExtendWorkflowRunSucceeded.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2ExtendWorkflowRunSucceededEventNotification>((Stripe.Events.V2ExtendWorkflowRunSucceededEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2IamApiKeyCreatedEventNotification)
                {
                    this.v2IamApiKeyCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2IamApiKeyCreatedEventNotification>((Stripe.Events.V2IamApiKeyCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2IamApiKeyDefaultSecretRevealedEventNotification)
                {
                    this.v2IamApiKeyDefaultSecretRevealed.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2IamApiKeyDefaultSecretRevealedEventNotification>((Stripe.Events.V2IamApiKeyDefaultSecretRevealedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2IamApiKeyExpiredEventNotification)
                {
                    this.v2IamApiKeyExpired.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2IamApiKeyExpiredEventNotification>((Stripe.Events.V2IamApiKeyExpiredEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2IamApiKeyPermissionsUpdatedEventNotification)
                {
                    this.v2IamApiKeyPermissionsUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2IamApiKeyPermissionsUpdatedEventNotification>((Stripe.Events.V2IamApiKeyPermissionsUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2IamApiKeyRotatedEventNotification)
                {
                    this.v2IamApiKeyRotated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2IamApiKeyRotatedEventNotification>((Stripe.Events.V2IamApiKeyRotatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2IamApiKeyUpdatedEventNotification)
                {
                    this.v2IamApiKeyUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2IamApiKeyUpdatedEventNotification>((Stripe.Events.V2IamApiKeyUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2IamStripeAccessGrantApprovedEventNotification)
                {
                    this.v2IamStripeAccessGrantApproved.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2IamStripeAccessGrantApprovedEventNotification>((Stripe.Events.V2IamStripeAccessGrantApprovedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2IamStripeAccessGrantCanceledEventNotification)
                {
                    this.v2IamStripeAccessGrantCanceled.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2IamStripeAccessGrantCanceledEventNotification>((Stripe.Events.V2IamStripeAccessGrantCanceledEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2IamStripeAccessGrantDeniedEventNotification)
                {
                    this.v2IamStripeAccessGrantDenied.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2IamStripeAccessGrantDeniedEventNotification>((Stripe.Events.V2IamStripeAccessGrantDeniedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2IamStripeAccessGrantRemovedEventNotification)
                {
                    this.v2IamStripeAccessGrantRemoved.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2IamStripeAccessGrantRemovedEventNotification>((Stripe.Events.V2IamStripeAccessGrantRemovedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2IamStripeAccessGrantRequestedEventNotification)
                {
                    this.v2IamStripeAccessGrantRequested.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2IamStripeAccessGrantRequestedEventNotification>((Stripe.Events.V2IamStripeAccessGrantRequestedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2IamStripeAccessGrantUpdatedEventNotification)
                {
                    this.v2IamStripeAccessGrantUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2IamStripeAccessGrantUpdatedEventNotification>((Stripe.Events.V2IamStripeAccessGrantUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementAdjustmentCreatedEventNotification)
                {
                    this.v2MoneyManagementAdjustmentCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementAdjustmentCreatedEventNotification>((Stripe.Events.V2MoneyManagementAdjustmentCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementDebitDisputeFailedEventNotification)
                {
                    this.v2MoneyManagementDebitDisputeFailed.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementDebitDisputeFailedEventNotification>((Stripe.Events.V2MoneyManagementDebitDisputeFailedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementDebitDisputeSubmittedEventNotification)
                {
                    this.v2MoneyManagementDebitDisputeSubmitted.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementDebitDisputeSubmittedEventNotification>((Stripe.Events.V2MoneyManagementDebitDisputeSubmittedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementDebitDisputeSucceededEventNotification)
                {
                    this.v2MoneyManagementDebitDisputeSucceeded.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementDebitDisputeSucceededEventNotification>((Stripe.Events.V2MoneyManagementDebitDisputeSucceededEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementDisputeCreatedEventNotification)
                {
                    this.v2MoneyManagementDisputeCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementDisputeCreatedEventNotification>((Stripe.Events.V2MoneyManagementDisputeCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementDisputeLostEventNotification)
                {
                    this.v2MoneyManagementDisputeLost.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementDisputeLostEventNotification>((Stripe.Events.V2MoneyManagementDisputeLostEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementDisputeUpdatedEventNotification)
                {
                    this.v2MoneyManagementDisputeUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementDisputeUpdatedEventNotification>((Stripe.Events.V2MoneyManagementDisputeUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementDisputeWonEventNotification)
                {
                    this.v2MoneyManagementDisputeWon.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementDisputeWonEventNotification>((Stripe.Events.V2MoneyManagementDisputeWonEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementDisputeAdjustmentCreatedEventNotification)
                {
                    this.v2MoneyManagementDisputeAdjustmentCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementDisputeAdjustmentCreatedEventNotification>((Stripe.Events.V2MoneyManagementDisputeAdjustmentCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementEarnedCreditSucceededEventNotification)
                {
                    this.v2MoneyManagementEarnedCreditSucceeded.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementEarnedCreditSucceededEventNotification>((Stripe.Events.V2MoneyManagementEarnedCreditSucceededEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementFinancialAccountCreatedEventNotification)
                {
                    this.v2MoneyManagementFinancialAccountCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementFinancialAccountCreatedEventNotification>((Stripe.Events.V2MoneyManagementFinancialAccountCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementFinancialAccountUpdatedEventNotification)
                {
                    this.v2MoneyManagementFinancialAccountUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementFinancialAccountUpdatedEventNotification>((Stripe.Events.V2MoneyManagementFinancialAccountUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementFinancialAccountWalletExportCompletedEventNotification)
                {
                    this.v2MoneyManagementFinancialAccountWalletExportCompleted.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementFinancialAccountWalletExportCompletedEventNotification>((Stripe.Events.V2MoneyManagementFinancialAccountWalletExportCompletedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementFinancialAccountWalletExportPendingEventNotification)
                {
                    this.v2MoneyManagementFinancialAccountWalletExportPending.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementFinancialAccountWalletExportPendingEventNotification>((Stripe.Events.V2MoneyManagementFinancialAccountWalletExportPendingEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementFinancialAccountWalletExportReadyEventNotification)
                {
                    this.v2MoneyManagementFinancialAccountWalletExportReady.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementFinancialAccountWalletExportReadyEventNotification>((Stripe.Events.V2MoneyManagementFinancialAccountWalletExportReadyEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementFinancialAccountStatementCreatedEventNotification)
                {
                    this.v2MoneyManagementFinancialAccountStatementCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementFinancialAccountStatementCreatedEventNotification>((Stripe.Events.V2MoneyManagementFinancialAccountStatementCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementFinancialAccountStatementRestatedEventNotification)
                {
                    this.v2MoneyManagementFinancialAccountStatementRestated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementFinancialAccountStatementRestatedEventNotification>((Stripe.Events.V2MoneyManagementFinancialAccountStatementRestatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementFinancialAddressActivatedEventNotification)
                {
                    this.v2MoneyManagementFinancialAddressActivated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementFinancialAddressActivatedEventNotification>((Stripe.Events.V2MoneyManagementFinancialAddressActivatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementFinancialAddressFailedEventNotification)
                {
                    this.v2MoneyManagementFinancialAddressFailed.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementFinancialAddressFailedEventNotification>((Stripe.Events.V2MoneyManagementFinancialAddressFailedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementFundingIntentCanceledEventNotification)
                {
                    this.v2MoneyManagementFundingIntentCanceled.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementFundingIntentCanceledEventNotification>((Stripe.Events.V2MoneyManagementFundingIntentCanceledEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementFundingIntentCreatedEventNotification)
                {
                    this.v2MoneyManagementFundingIntentCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementFundingIntentCreatedEventNotification>((Stripe.Events.V2MoneyManagementFundingIntentCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementFundingIntentProcessingEventNotification)
                {
                    this.v2MoneyManagementFundingIntentProcessing.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementFundingIntentProcessingEventNotification>((Stripe.Events.V2MoneyManagementFundingIntentProcessingEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementFundingIntentRequiresActionEventNotification)
                {
                    this.v2MoneyManagementFundingIntentRequiresAction.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementFundingIntentRequiresActionEventNotification>((Stripe.Events.V2MoneyManagementFundingIntentRequiresActionEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementFundingIntentRequiresConfirmationEventNotification)
                {
                    this.v2MoneyManagementFundingIntentRequiresConfirmation.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementFundingIntentRequiresConfirmationEventNotification>((Stripe.Events.V2MoneyManagementFundingIntentRequiresConfirmationEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementFundingIntentSucceededEventNotification)
                {
                    this.v2MoneyManagementFundingIntentSucceeded.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementFundingIntentSucceededEventNotification>((Stripe.Events.V2MoneyManagementFundingIntentSucceededEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementFundingIntentUpdatedEventNotification)
                {
                    this.v2MoneyManagementFundingIntentUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementFundingIntentUpdatedEventNotification>((Stripe.Events.V2MoneyManagementFundingIntentUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementFundingIntentValidatingEventNotification)
                {
                    this.v2MoneyManagementFundingIntentValidating.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementFundingIntentValidatingEventNotification>((Stripe.Events.V2MoneyManagementFundingIntentValidatingEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementInboundFundingAvailableEventNotification)
                {
                    this.v2MoneyManagementInboundFundingAvailable.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementInboundFundingAvailableEventNotification>((Stripe.Events.V2MoneyManagementInboundFundingAvailableEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementInboundFundingCheckFailedEventNotification)
                {
                    this.v2MoneyManagementInboundFundingCheckFailed.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementInboundFundingCheckFailedEventNotification>((Stripe.Events.V2MoneyManagementInboundFundingCheckFailedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementInboundFundingCheckProcessingEventNotification)
                {
                    this.v2MoneyManagementInboundFundingCheckProcessing.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementInboundFundingCheckProcessingEventNotification>((Stripe.Events.V2MoneyManagementInboundFundingCheckProcessingEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementInboundFundingCheckQueuedEventNotification)
                {
                    this.v2MoneyManagementInboundFundingCheckQueued.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementInboundFundingCheckQueuedEventNotification>((Stripe.Events.V2MoneyManagementInboundFundingCheckQueuedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementInboundFundingCheckReturnedEventNotification)
                {
                    this.v2MoneyManagementInboundFundingCheckReturned.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementInboundFundingCheckReturnedEventNotification>((Stripe.Events.V2MoneyManagementInboundFundingCheckReturnedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementInboundFundingCheckSucceededEventNotification)
                {
                    this.v2MoneyManagementInboundFundingCheckSucceeded.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementInboundFundingCheckSucceededEventNotification>((Stripe.Events.V2MoneyManagementInboundFundingCheckSucceededEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementInboundFundingCreatedEventNotification)
                {
                    this.v2MoneyManagementInboundFundingCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementInboundFundingCreatedEventNotification>((Stripe.Events.V2MoneyManagementInboundFundingCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementInboundFundingUpdatedEventNotification)
                {
                    this.v2MoneyManagementInboundFundingUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementInboundFundingUpdatedEventNotification>((Stripe.Events.V2MoneyManagementInboundFundingUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementInboundTransferAvailableEventNotification)
                {
                    this.v2MoneyManagementInboundTransferAvailable.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementInboundTransferAvailableEventNotification>((Stripe.Events.V2MoneyManagementInboundTransferAvailableEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementInboundTransferBankDebitFailedEventNotification)
                {
                    this.v2MoneyManagementInboundTransferBankDebitFailed.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementInboundTransferBankDebitFailedEventNotification>((Stripe.Events.V2MoneyManagementInboundTransferBankDebitFailedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementInboundTransferBankDebitProcessingEventNotification)
                {
                    this.v2MoneyManagementInboundTransferBankDebitProcessing.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementInboundTransferBankDebitProcessingEventNotification>((Stripe.Events.V2MoneyManagementInboundTransferBankDebitProcessingEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementInboundTransferBankDebitQueuedEventNotification)
                {
                    this.v2MoneyManagementInboundTransferBankDebitQueued.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementInboundTransferBankDebitQueuedEventNotification>((Stripe.Events.V2MoneyManagementInboundTransferBankDebitQueuedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementInboundTransferBankDebitReturnedEventNotification)
                {
                    this.v2MoneyManagementInboundTransferBankDebitReturned.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementInboundTransferBankDebitReturnedEventNotification>((Stripe.Events.V2MoneyManagementInboundTransferBankDebitReturnedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementInboundTransferBankDebitSucceededEventNotification)
                {
                    this.v2MoneyManagementInboundTransferBankDebitSucceeded.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementInboundTransferBankDebitSucceededEventNotification>((Stripe.Events.V2MoneyManagementInboundTransferBankDebitSucceededEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementInboundTransferMandateActivatedEventNotification)
                {
                    this.v2MoneyManagementInboundTransferMandateActivated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementInboundTransferMandateActivatedEventNotification>((Stripe.Events.V2MoneyManagementInboundTransferMandateActivatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementInboundTransferMandateCreatedEventNotification)
                {
                    this.v2MoneyManagementInboundTransferMandateCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementInboundTransferMandateCreatedEventNotification>((Stripe.Events.V2MoneyManagementInboundTransferMandateCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementInboundTransferMandateExpiredEventNotification)
                {
                    this.v2MoneyManagementInboundTransferMandateExpired.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementInboundTransferMandateExpiredEventNotification>((Stripe.Events.V2MoneyManagementInboundTransferMandateExpiredEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementInboundTransferMandateRefusedEventNotification)
                {
                    this.v2MoneyManagementInboundTransferMandateRefused.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementInboundTransferMandateRefusedEventNotification>((Stripe.Events.V2MoneyManagementInboundTransferMandateRefusedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementInboundTransferMandateRevokedEventNotification)
                {
                    this.v2MoneyManagementInboundTransferMandateRevoked.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementInboundTransferMandateRevokedEventNotification>((Stripe.Events.V2MoneyManagementInboundTransferMandateRevokedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementOutboundPaymentCanceledEventNotification)
                {
                    this.v2MoneyManagementOutboundPaymentCanceled.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementOutboundPaymentCanceledEventNotification>((Stripe.Events.V2MoneyManagementOutboundPaymentCanceledEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementOutboundPaymentCreatedEventNotification)
                {
                    this.v2MoneyManagementOutboundPaymentCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementOutboundPaymentCreatedEventNotification>((Stripe.Events.V2MoneyManagementOutboundPaymentCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementOutboundPaymentFailedEventNotification)
                {
                    this.v2MoneyManagementOutboundPaymentFailed.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementOutboundPaymentFailedEventNotification>((Stripe.Events.V2MoneyManagementOutboundPaymentFailedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementOutboundPaymentPostedEventNotification)
                {
                    this.v2MoneyManagementOutboundPaymentPosted.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementOutboundPaymentPostedEventNotification>((Stripe.Events.V2MoneyManagementOutboundPaymentPostedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementOutboundPaymentReturnedEventNotification)
                {
                    this.v2MoneyManagementOutboundPaymentReturned.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementOutboundPaymentReturnedEventNotification>((Stripe.Events.V2MoneyManagementOutboundPaymentReturnedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementOutboundPaymentUnderReviewEventNotification)
                {
                    this.v2MoneyManagementOutboundPaymentUnderReview.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementOutboundPaymentUnderReviewEventNotification>((Stripe.Events.V2MoneyManagementOutboundPaymentUnderReviewEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementOutboundPaymentUpdatedEventNotification)
                {
                    this.v2MoneyManagementOutboundPaymentUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementOutboundPaymentUpdatedEventNotification>((Stripe.Events.V2MoneyManagementOutboundPaymentUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementOutboundTransferCanceledEventNotification)
                {
                    this.v2MoneyManagementOutboundTransferCanceled.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementOutboundTransferCanceledEventNotification>((Stripe.Events.V2MoneyManagementOutboundTransferCanceledEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementOutboundTransferCreatedEventNotification)
                {
                    this.v2MoneyManagementOutboundTransferCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementOutboundTransferCreatedEventNotification>((Stripe.Events.V2MoneyManagementOutboundTransferCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementOutboundTransferFailedEventNotification)
                {
                    this.v2MoneyManagementOutboundTransferFailed.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementOutboundTransferFailedEventNotification>((Stripe.Events.V2MoneyManagementOutboundTransferFailedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementOutboundTransferPostedEventNotification)
                {
                    this.v2MoneyManagementOutboundTransferPosted.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementOutboundTransferPostedEventNotification>((Stripe.Events.V2MoneyManagementOutboundTransferPostedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementOutboundTransferReturnedEventNotification)
                {
                    this.v2MoneyManagementOutboundTransferReturned.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementOutboundTransferReturnedEventNotification>((Stripe.Events.V2MoneyManagementOutboundTransferReturnedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementOutboundTransferUnderReviewEventNotification)
                {
                    this.v2MoneyManagementOutboundTransferUnderReview.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementOutboundTransferUnderReviewEventNotification>((Stripe.Events.V2MoneyManagementOutboundTransferUnderReviewEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementOutboundTransferUpdatedEventNotification)
                {
                    this.v2MoneyManagementOutboundTransferUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementOutboundTransferUpdatedEventNotification>((Stripe.Events.V2MoneyManagementOutboundTransferUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementPayoutIntentCanceledEventNotification)
                {
                    this.v2MoneyManagementPayoutIntentCanceled.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementPayoutIntentCanceledEventNotification>((Stripe.Events.V2MoneyManagementPayoutIntentCanceledEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementPayoutIntentCreatedEventNotification)
                {
                    this.v2MoneyManagementPayoutIntentCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementPayoutIntentCreatedEventNotification>((Stripe.Events.V2MoneyManagementPayoutIntentCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementPayoutIntentPendingEventNotification)
                {
                    this.v2MoneyManagementPayoutIntentPending.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementPayoutIntentPendingEventNotification>((Stripe.Events.V2MoneyManagementPayoutIntentPendingEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementPayoutIntentPostedEventNotification)
                {
                    this.v2MoneyManagementPayoutIntentPosted.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementPayoutIntentPostedEventNotification>((Stripe.Events.V2MoneyManagementPayoutIntentPostedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementPayoutIntentProcessingEventNotification)
                {
                    this.v2MoneyManagementPayoutIntentProcessing.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementPayoutIntentProcessingEventNotification>((Stripe.Events.V2MoneyManagementPayoutIntentProcessingEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementPayoutIntentRequiresActionEventNotification)
                {
                    this.v2MoneyManagementPayoutIntentRequiresAction.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementPayoutIntentRequiresActionEventNotification>((Stripe.Events.V2MoneyManagementPayoutIntentRequiresActionEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementPayoutIntentUpdatedEventNotification)
                {
                    this.v2MoneyManagementPayoutIntentUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementPayoutIntentUpdatedEventNotification>((Stripe.Events.V2MoneyManagementPayoutIntentUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementPayoutMethodCreatedEventNotification)
                {
                    this.v2MoneyManagementPayoutMethodCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementPayoutMethodCreatedEventNotification>((Stripe.Events.V2MoneyManagementPayoutMethodCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementPayoutMethodUpdatedEventNotification)
                {
                    this.v2MoneyManagementPayoutMethodUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementPayoutMethodUpdatedEventNotification>((Stripe.Events.V2MoneyManagementPayoutMethodUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementReceivedCreditAvailableEventNotification)
                {
                    this.v2MoneyManagementReceivedCreditAvailable.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementReceivedCreditAvailableEventNotification>((Stripe.Events.V2MoneyManagementReceivedCreditAvailableEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementReceivedCreditFailedEventNotification)
                {
                    this.v2MoneyManagementReceivedCreditFailed.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementReceivedCreditFailedEventNotification>((Stripe.Events.V2MoneyManagementReceivedCreditFailedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementReceivedCreditReturnedEventNotification)
                {
                    this.v2MoneyManagementReceivedCreditReturned.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementReceivedCreditReturnedEventNotification>((Stripe.Events.V2MoneyManagementReceivedCreditReturnedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementReceivedCreditSucceededEventNotification)
                {
                    this.v2MoneyManagementReceivedCreditSucceeded.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementReceivedCreditSucceededEventNotification>((Stripe.Events.V2MoneyManagementReceivedCreditSucceededEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementReceivedDebitCanceledEventNotification)
                {
                    this.v2MoneyManagementReceivedDebitCanceled.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementReceivedDebitCanceledEventNotification>((Stripe.Events.V2MoneyManagementReceivedDebitCanceledEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementReceivedDebitCreatedEventNotification)
                {
                    this.v2MoneyManagementReceivedDebitCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementReceivedDebitCreatedEventNotification>((Stripe.Events.V2MoneyManagementReceivedDebitCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementReceivedDebitFailedEventNotification)
                {
                    this.v2MoneyManagementReceivedDebitFailed.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementReceivedDebitFailedEventNotification>((Stripe.Events.V2MoneyManagementReceivedDebitFailedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementReceivedDebitPendingEventNotification)
                {
                    this.v2MoneyManagementReceivedDebitPending.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementReceivedDebitPendingEventNotification>((Stripe.Events.V2MoneyManagementReceivedDebitPendingEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementReceivedDebitScheduledEventNotification)
                {
                    this.v2MoneyManagementReceivedDebitScheduled.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementReceivedDebitScheduledEventNotification>((Stripe.Events.V2MoneyManagementReceivedDebitScheduledEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementReceivedDebitSucceededEventNotification)
                {
                    this.v2MoneyManagementReceivedDebitSucceeded.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementReceivedDebitSucceededEventNotification>((Stripe.Events.V2MoneyManagementReceivedDebitSucceededEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementReceivedDebitUpdatedEventNotification)
                {
                    this.v2MoneyManagementReceivedDebitUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementReceivedDebitUpdatedEventNotification>((Stripe.Events.V2MoneyManagementReceivedDebitUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementReceivedDebitMandateCanceledEventNotification)
                {
                    this.v2MoneyManagementReceivedDebitMandateCanceled.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementReceivedDebitMandateCanceledEventNotification>((Stripe.Events.V2MoneyManagementReceivedDebitMandateCanceledEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementReceivedDebitMandateCreatedEventNotification)
                {
                    this.v2MoneyManagementReceivedDebitMandateCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementReceivedDebitMandateCreatedEventNotification>((Stripe.Events.V2MoneyManagementReceivedDebitMandateCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementReceivedDebitMandateExpiredEventNotification)
                {
                    this.v2MoneyManagementReceivedDebitMandateExpired.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementReceivedDebitMandateExpiredEventNotification>((Stripe.Events.V2MoneyManagementReceivedDebitMandateExpiredEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementReceivedDebitMandatePendingCancellationEventNotification)
                {
                    this.v2MoneyManagementReceivedDebitMandatePendingCancellation.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementReceivedDebitMandatePendingCancellationEventNotification>((Stripe.Events.V2MoneyManagementReceivedDebitMandatePendingCancellationEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementReceivedDebitMandateUpdatedEventNotification)
                {
                    this.v2MoneyManagementReceivedDebitMandateUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementReceivedDebitMandateUpdatedEventNotification>((Stripe.Events.V2MoneyManagementReceivedDebitMandateUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementRecipientVerificationCreatedEventNotification)
                {
                    this.v2MoneyManagementRecipientVerificationCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementRecipientVerificationCreatedEventNotification>((Stripe.Events.V2MoneyManagementRecipientVerificationCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementRecipientVerificationUpdatedEventNotification)
                {
                    this.v2MoneyManagementRecipientVerificationUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementRecipientVerificationUpdatedEventNotification>((Stripe.Events.V2MoneyManagementRecipientVerificationUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementRewardProgramRewardEarnedEventNotification)
                {
                    this.v2MoneyManagementRewardProgramRewardEarned.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementRewardProgramRewardEarnedEventNotification>((Stripe.Events.V2MoneyManagementRewardProgramRewardEarnedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementRewardProgramRewardReversedEventNotification)
                {
                    this.v2MoneyManagementRewardProgramRewardReversed.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementRewardProgramRewardReversedEventNotification>((Stripe.Events.V2MoneyManagementRewardProgramRewardReversedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementSpendingMandateCanceledEventNotification)
                {
                    this.v2MoneyManagementSpendingMandateCanceled.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementSpendingMandateCanceledEventNotification>((Stripe.Events.V2MoneyManagementSpendingMandateCanceledEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementSpendingMandateCreatedEventNotification)
                {
                    this.v2MoneyManagementSpendingMandateCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementSpendingMandateCreatedEventNotification>((Stripe.Events.V2MoneyManagementSpendingMandateCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementSpendingMandateExpiredEventNotification)
                {
                    this.v2MoneyManagementSpendingMandateExpired.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementSpendingMandateExpiredEventNotification>((Stripe.Events.V2MoneyManagementSpendingMandateExpiredEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementSpendingMandatePendingCancellationEventNotification)
                {
                    this.v2MoneyManagementSpendingMandatePendingCancellation.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementSpendingMandatePendingCancellationEventNotification>((Stripe.Events.V2MoneyManagementSpendingMandatePendingCancellationEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementSpendingMandateUpdatedEventNotification)
                {
                    this.v2MoneyManagementSpendingMandateUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementSpendingMandateUpdatedEventNotification>((Stripe.Events.V2MoneyManagementSpendingMandateUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementTransactionCreatedEventNotification)
                {
                    this.v2MoneyManagementTransactionCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementTransactionCreatedEventNotification>((Stripe.Events.V2MoneyManagementTransactionCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2MoneyManagementTransactionUpdatedEventNotification)
                {
                    this.v2MoneyManagementTransactionUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2MoneyManagementTransactionUpdatedEventNotification>((Stripe.Events.V2MoneyManagementTransactionUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2OrchestratedCommerceAgreementConfirmedEventNotification)
                {
                    this.v2OrchestratedCommerceAgreementConfirmed.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2OrchestratedCommerceAgreementConfirmedEventNotification>((Stripe.Events.V2OrchestratedCommerceAgreementConfirmedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2OrchestratedCommerceAgreementCreatedEventNotification)
                {
                    this.v2OrchestratedCommerceAgreementCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2OrchestratedCommerceAgreementCreatedEventNotification>((Stripe.Events.V2OrchestratedCommerceAgreementCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2OrchestratedCommerceAgreementPartiallyConfirmedEventNotification)
                {
                    this.v2OrchestratedCommerceAgreementPartiallyConfirmed.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2OrchestratedCommerceAgreementPartiallyConfirmedEventNotification>((Stripe.Events.V2OrchestratedCommerceAgreementPartiallyConfirmedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2OrchestratedCommerceAgreementTerminatedEventNotification)
                {
                    this.v2OrchestratedCommerceAgreementTerminated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2OrchestratedCommerceAgreementTerminatedEventNotification>((Stripe.Events.V2OrchestratedCommerceAgreementTerminatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2PaymentsOffSessionPaymentAttemptFailedEventNotification)
                {
                    this.v2PaymentsOffSessionPaymentAttemptFailed.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2PaymentsOffSessionPaymentAttemptFailedEventNotification>((Stripe.Events.V2PaymentsOffSessionPaymentAttemptFailedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2PaymentsOffSessionPaymentAttemptStartedEventNotification)
                {
                    this.v2PaymentsOffSessionPaymentAttemptStarted.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2PaymentsOffSessionPaymentAttemptStartedEventNotification>((Stripe.Events.V2PaymentsOffSessionPaymentAttemptStartedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2PaymentsOffSessionPaymentCanceledEventNotification)
                {
                    this.v2PaymentsOffSessionPaymentCanceled.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2PaymentsOffSessionPaymentCanceledEventNotification>((Stripe.Events.V2PaymentsOffSessionPaymentCanceledEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2PaymentsOffSessionPaymentCreatedEventNotification)
                {
                    this.v2PaymentsOffSessionPaymentCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2PaymentsOffSessionPaymentCreatedEventNotification>((Stripe.Events.V2PaymentsOffSessionPaymentCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2PaymentsOffSessionPaymentFailedEventNotification)
                {
                    this.v2PaymentsOffSessionPaymentFailed.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2PaymentsOffSessionPaymentFailedEventNotification>((Stripe.Events.V2PaymentsOffSessionPaymentFailedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2PaymentsOffSessionPaymentPausedEventNotification)
                {
                    this.v2PaymentsOffSessionPaymentPaused.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2PaymentsOffSessionPaymentPausedEventNotification>((Stripe.Events.V2PaymentsOffSessionPaymentPausedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2PaymentsOffSessionPaymentResumedEventNotification)
                {
                    this.v2PaymentsOffSessionPaymentResumed.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2PaymentsOffSessionPaymentResumedEventNotification>((Stripe.Events.V2PaymentsOffSessionPaymentResumedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2PaymentsOffSessionPaymentSucceededEventNotification)
                {
                    this.v2PaymentsOffSessionPaymentSucceeded.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2PaymentsOffSessionPaymentSucceededEventNotification>((Stripe.Events.V2PaymentsOffSessionPaymentSucceededEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2PaymentsSettlementAllocationIntentCanceledEventNotification)
                {
                    this.v2PaymentsSettlementAllocationIntentCanceled.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2PaymentsSettlementAllocationIntentCanceledEventNotification>((Stripe.Events.V2PaymentsSettlementAllocationIntentCanceledEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2PaymentsSettlementAllocationIntentCreatedEventNotification)
                {
                    this.v2PaymentsSettlementAllocationIntentCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2PaymentsSettlementAllocationIntentCreatedEventNotification>((Stripe.Events.V2PaymentsSettlementAllocationIntentCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2PaymentsSettlementAllocationIntentErroredEventNotification)
                {
                    this.v2PaymentsSettlementAllocationIntentErrored.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2PaymentsSettlementAllocationIntentErroredEventNotification>((Stripe.Events.V2PaymentsSettlementAllocationIntentErroredEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2PaymentsSettlementAllocationIntentFundsNotReceivedEventNotification)
                {
                    this.v2PaymentsSettlementAllocationIntentFundsNotReceived.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2PaymentsSettlementAllocationIntentFundsNotReceivedEventNotification>((Stripe.Events.V2PaymentsSettlementAllocationIntentFundsNotReceivedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2PaymentsSettlementAllocationIntentMatchedEventNotification)
                {
                    this.v2PaymentsSettlementAllocationIntentMatched.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2PaymentsSettlementAllocationIntentMatchedEventNotification>((Stripe.Events.V2PaymentsSettlementAllocationIntentMatchedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2PaymentsSettlementAllocationIntentNotFoundEventNotification)
                {
                    this.v2PaymentsSettlementAllocationIntentNotFound.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2PaymentsSettlementAllocationIntentNotFoundEventNotification>((Stripe.Events.V2PaymentsSettlementAllocationIntentNotFoundEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2PaymentsSettlementAllocationIntentSettledEventNotification)
                {
                    this.v2PaymentsSettlementAllocationIntentSettled.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2PaymentsSettlementAllocationIntentSettledEventNotification>((Stripe.Events.V2PaymentsSettlementAllocationIntentSettledEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2PaymentsSettlementAllocationIntentSubmittedEventNotification)
                {
                    this.v2PaymentsSettlementAllocationIntentSubmitted.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2PaymentsSettlementAllocationIntentSubmittedEventNotification>((Stripe.Events.V2PaymentsSettlementAllocationIntentSubmittedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2PaymentsSettlementAllocationIntentSplitCanceledEventNotification)
                {
                    this.v2PaymentsSettlementAllocationIntentSplitCanceled.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2PaymentsSettlementAllocationIntentSplitCanceledEventNotification>((Stripe.Events.V2PaymentsSettlementAllocationIntentSplitCanceledEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2PaymentsSettlementAllocationIntentSplitCreatedEventNotification)
                {
                    this.v2PaymentsSettlementAllocationIntentSplitCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2PaymentsSettlementAllocationIntentSplitCreatedEventNotification>((Stripe.Events.V2PaymentsSettlementAllocationIntentSplitCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2PaymentsSettlementAllocationIntentSplitSettledEventNotification)
                {
                    this.v2PaymentsSettlementAllocationIntentSplitSettled.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2PaymentsSettlementAllocationIntentSplitSettledEventNotification>((Stripe.Events.V2PaymentsSettlementAllocationIntentSplitSettledEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2ReportingReportRunCreatedEventNotification)
                {
                    this.v2ReportingReportRunCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2ReportingReportRunCreatedEventNotification>((Stripe.Events.V2ReportingReportRunCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2ReportingReportRunFailedEventNotification)
                {
                    this.v2ReportingReportRunFailed.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2ReportingReportRunFailedEventNotification>((Stripe.Events.V2ReportingReportRunFailedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2ReportingReportRunSucceededEventNotification)
                {
                    this.v2ReportingReportRunSucceeded.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2ReportingReportRunSucceededEventNotification>((Stripe.Events.V2ReportingReportRunSucceededEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2ReportingReportRunUpdatedEventNotification)
                {
                    this.v2ReportingReportRunUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2ReportingReportRunUpdatedEventNotification>((Stripe.Events.V2ReportingReportRunUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2RiskEvaluationOutcomeDelinquencyReadyEventNotification)
                {
                    this.v2RiskEvaluationOutcomeDelinquencyReady.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2RiskEvaluationOutcomeDelinquencyReadyEventNotification>((Stripe.Events.V2RiskEvaluationOutcomeDelinquencyReadyEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2SignalsAccountEvaluationCompleteEventNotification)
                {
                    this.v2SignalsAccountEvaluationComplete.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2SignalsAccountEvaluationCompleteEventNotification>((Stripe.Events.V2SignalsAccountEvaluationCompleteEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2SignalsAccountSignalCustomerRiskReadyEventNotification)
                {
                    this.v2SignalsAccountSignalCustomerRiskReady.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2SignalsAccountSignalCustomerRiskReadyEventNotification>((Stripe.Events.V2SignalsAccountSignalCustomerRiskReadyEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2SignalsAccountSignalFraudulentMerchantReadyEventNotification)
                {
                    this.v2SignalsAccountSignalFraudulentMerchantReady.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2SignalsAccountSignalFraudulentMerchantReadyEventNotification>((Stripe.Events.V2SignalsAccountSignalFraudulentMerchantReadyEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2SignalsAccountSignalFraudulentWebsiteReadyEventNotification)
                {
                    this.v2SignalsAccountSignalFraudulentWebsiteReady.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2SignalsAccountSignalFraudulentWebsiteReadyEventNotification>((Stripe.Events.V2SignalsAccountSignalFraudulentWebsiteReadyEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2SignalsAccountSignalMerchantDelinquencyReadyEventNotification)
                {
                    this.v2SignalsAccountSignalMerchantDelinquencyReady.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2SignalsAccountSignalMerchantDelinquencyReadyEventNotification>((Stripe.Events.V2SignalsAccountSignalMerchantDelinquencyReadyEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2SignalsAccountSignalPaymentDelinquencyExposureReadyEventNotification)
                {
                    this.v2SignalsAccountSignalPaymentDelinquencyExposureReady.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2SignalsAccountSignalPaymentDelinquencyExposureReadyEventNotification>((Stripe.Events.V2SignalsAccountSignalPaymentDelinquencyExposureReadyEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2SignalsPaymentRetryEvaluationCanceledEventNotification)
                {
                    this.v2SignalsPaymentRetryEvaluationCanceled.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2SignalsPaymentRetryEvaluationCanceledEventNotification>((Stripe.Events.V2SignalsPaymentRetryEvaluationCanceledEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2SignalsPaymentRetryEvaluationCompletedEventNotification)
                {
                    this.v2SignalsPaymentRetryEvaluationCompleted.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2SignalsPaymentRetryEvaluationCompletedEventNotification>((Stripe.Events.V2SignalsPaymentRetryEvaluationCompletedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2SignalsPaymentRetryEvaluationCreatedEventNotification)
                {
                    this.v2SignalsPaymentRetryEvaluationCreated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2SignalsPaymentRetryEvaluationCreatedEventNotification>((Stripe.Events.V2SignalsPaymentRetryEvaluationCreatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2SignalsPaymentRetryEvaluationExpiredEventNotification)
                {
                    this.v2SignalsPaymentRetryEvaluationExpired.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2SignalsPaymentRetryEvaluationExpiredEventNotification>((Stripe.Events.V2SignalsPaymentRetryEvaluationExpiredEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2SignalsPaymentRetryEvaluationUpdatedEventNotification)
                {
                    this.v2SignalsPaymentRetryEvaluationUpdated.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2SignalsPaymentRetryEvaluationUpdatedEventNotification>((Stripe.Events.V2SignalsPaymentRetryEvaluationUpdatedEventNotification)eventNotification, client));
                }
                else if (eventNotification is Stripe.Events.V2SignalsPaymentRetryEvaluationsRetryRecommendedEventNotification)
                {
                    this.v2SignalsPaymentRetryEvaluationsRetryRecommended.Invoke(this, new StripeEventNotificationEventArgs<Stripe.Events.V2SignalsPaymentRetryEvaluationsRetryRecommendedEventNotification>((Stripe.Events.V2SignalsPaymentRetryEvaluationsRetryRecommendedEventNotification)eventNotification, client));
                }

                // event-handler-dispatch: The end of the section generated from our OpenAPI spec
                else
                {
                    throw new Exception("Unexpected state, please file a bug.");
                }
            }
            else
            {
                // Unknown event type; invoke the unhandled event handler
                this.FallbackCallback.Invoke(
                    this,
                    new StripeUnhandledEventNotificationEventArgs(eventNotification, client, new UnhandledNotificationDetails(!(eventNotification is UnknownEventNotification))));
            }
        }
    }
}
