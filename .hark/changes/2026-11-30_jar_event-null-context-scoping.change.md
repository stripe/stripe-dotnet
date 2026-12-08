---
title: Stop sending the client's default `StripeAccount` and `StripeContext` when fetching a platform-owned event or its related object
semver_level: patch
released_in_version: 53.2.1
---

For an `EventNotification` or `V2.Core.Event` with no `Context`, `FetchEvent` and `FetchRelatedObject` now send neither `Stripe-Account` nor `Stripe-Context`, matching the other Stripe SDKs.
