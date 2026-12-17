---
title: Improve webhook signature verification error messages
pr_url: https://github.com/stripe/stripe-dotnet/pull/3488
semver_level: patch
released_in_version: 53.2.0
---

- When diagnostic metadata is present in the `Stripe-Signature` header, error messages help identify an incorrect signing secret or altered request body.
