// File generated from our OpenAPI spec
namespace Stripe
{
    using System;
    using System.Collections.Generic;
    using System.Net;
    using System.Net.Http;
    using System.Text.Json;
    using System.Threading;
    using System.Threading.Tasks;

    public class AccountService : Service,
        ICreatable<Account, AccountCreateOptions>,
        IDeletable<Account, AccountDeleteOptions>,
        IListable<Account, AccountListOptions>,
        IRetrievable<Account, AccountGetOptions>,
        IUpdatable<Account, AccountUpdateOptions>
    {
        private AccountCapabilityService capabilities;
        private AccountExternalAccountService externalAccounts;
        private AccountLoginLinkService loginLinks;
        private AccountPersonService persons;
        private AccountSignalsService signals;

        public AccountService()
        {
        }

        internal AccountService(ApiRequestor requestor)
            : base(requestor)
        {
        }

        public AccountService(IStripeClient client)
            : base(client)
        {
        }

        public virtual AccountCapabilityService Capabilities => this.capabilities ??= new AccountCapabilityService(
            this.Requestor);

        public virtual AccountExternalAccountService ExternalAccounts => this.externalAccounts ??= new AccountExternalAccountService(
            this.Requestor);

        public virtual AccountLoginLinkService LoginLinks => this.loginLinks ??= new AccountLoginLinkService(
            this.Requestor);

        public virtual AccountPersonService Persons => this.persons ??= new AccountPersonService(
            this.Requestor);

        public virtual AccountSignalsService Signals => this.signals ??= new AccountSignalsService(
            this.Requestor);

        /// <summary>
        /// <p>With <a href="https://stripe.com/docs/connect">Connect</a>, you can create Stripe
        /// accounts for your users. To do this, you’ll first need to <a
        /// href="https://dashboard.stripe.com/account/applications/settings">register your
        /// platform</a>.</p>.
        ///
        /// <p>If you’ve already collected information for your connected accounts, you <a
        /// href="https://stripe.com/connect/marketplace/tasks/create#prefill-account-information">can
        /// prefill that information</a> when creating the account. Connect Onboarding won’t ask for
        /// the prefilled information during account onboarding. You can prefill any information on
        /// the account.</p>.
        /// </summary>
        public virtual Account Create(AccountCreateOptions options, RequestOptions requestOptions = null)
        {
            return this.Request<Account>(BaseAddress.Api, HttpMethod.Post, $"/v1/accounts", options, requestOptions);
        }

        /// <summary>
        /// <p>With <a href="https://stripe.com/docs/connect">Connect</a>, you can create Stripe
        /// accounts for your users. To do this, you’ll first need to <a
        /// href="https://dashboard.stripe.com/account/applications/settings">register your
        /// platform</a>.</p>.
        ///
        /// <p>If you’ve already collected information for your connected accounts, you <a
        /// href="https://stripe.com/connect/marketplace/tasks/create#prefill-account-information">can
        /// prefill that information</a> when creating the account. Connect Onboarding won’t ask for
        /// the prefilled information during account onboarding. You can prefill any information on
        /// the account.</p>.
        /// </summary>
        public virtual Task<Account> CreateAsync(AccountCreateOptions options, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.RequestAsync<Account>(BaseAddress.Api, HttpMethod.Post, $"/v1/accounts", options, requestOptions, cancellationToken);
        }

        /// <summary>
        /// <p>With <a href="https://stripe.com/connect">Connect</a>, you can delete accounts you
        /// manage.</p>.
        ///
        /// <p>Sandbox accounts can be deleted at any time.</p>.
        ///
        /// <p>Live-mode accounts that have access to the standard dashboard and Stripe is
        /// responsible for negative account balances cannot be deleted, which includes Standard
        /// accounts. All other Live-mode accounts, can be deleted when all <a
        /// href="https://stripe.com/api/balance/balance_object">balances</a> are zero.</p>.
        ///
        /// <p>If you want to delete your own account, use the <a
        /// href="https://dashboard.stripe.com/settings/account">account information tab in your
        /// account settings</a> instead.</p>.
        /// </summary>
        public virtual Account Delete(string id, AccountDeleteOptions options = null, RequestOptions requestOptions = null)
        {
            return this.Request<Account>(BaseAddress.Api, HttpMethod.Delete, $"/v1/accounts/{WebUtility.UrlEncode(id)}", options, requestOptions);
        }

        /// <summary>
        /// <p>With <a href="https://stripe.com/connect">Connect</a>, you can delete accounts you
        /// manage.</p>.
        ///
        /// <p>Sandbox accounts can be deleted at any time.</p>.
        ///
        /// <p>Live-mode accounts that have access to the standard dashboard and Stripe is
        /// responsible for negative account balances cannot be deleted, which includes Standard
        /// accounts. All other Live-mode accounts, can be deleted when all <a
        /// href="https://stripe.com/api/balance/balance_object">balances</a> are zero.</p>.
        ///
        /// <p>If you want to delete your own account, use the <a
        /// href="https://dashboard.stripe.com/settings/account">account information tab in your
        /// account settings</a> instead.</p>.
        /// </summary>
        public virtual Task<Account> DeleteAsync(string id, AccountDeleteOptions options = null, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.RequestAsync<Account>(BaseAddress.Api, HttpMethod.Delete, $"/v1/accounts/{WebUtility.UrlEncode(id)}", options, requestOptions, cancellationToken);
        }

        /// <summary>
        /// <p>Retrieves the details of an account.</p>.
        /// </summary>
        public virtual Account Get(string id, AccountGetOptions options = null, RequestOptions requestOptions = null)
        {
            return this.Request<Account>(BaseAddress.Api, HttpMethod.Get, $"/v1/accounts/{WebUtility.UrlEncode(id)}", options, requestOptions);
        }

        /// <summary>
        /// <p>Retrieves the details of an account.</p>.
        /// </summary>
        public virtual Task<Account> GetAsync(string id, AccountGetOptions options = null, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.RequestAsync<Account>(BaseAddress.Api, HttpMethod.Get, $"/v1/accounts/{WebUtility.UrlEncode(id)}", options, requestOptions, cancellationToken);
        }

        /// <summary>
        /// <p>Retrieves the details of an account.</p>.
        /// </summary>
        public virtual Account GetSelf(RequestOptions requestOptions = null)
        {
            return this.Request<Account>(BaseAddress.Api, HttpMethod.Get, $"/v1/account", null, requestOptions);
        }

        /// <summary>
        /// <p>Retrieves the details of an account.</p>.
        /// </summary>
        public virtual Task<Account> GetSelfAsync(RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.RequestAsync<Account>(BaseAddress.Api, HttpMethod.Get, $"/v1/account", null, requestOptions, cancellationToken);
        }

        /// <summary>
        /// <p>Retrieves the details of an account.</p>.
        /// </summary>
        public virtual Account GetSelf(AccountGetSelfOptions options, RequestOptions requestOptions = null)
        {
            return this.Request<Account>(BaseAddress.Api, HttpMethod.Get, $"/v1/account", options, requestOptions);
        }

        /// <summary>
        /// <p>Retrieves the details of an account.</p>.
        /// </summary>
        public virtual Task<Account> GetSelfAsync(AccountGetSelfOptions options, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.RequestAsync<Account>(BaseAddress.Api, HttpMethod.Get, $"/v1/account", options, requestOptions, cancellationToken);
        }

        /// <summary>
        /// <p>Returns a list of accounts connected to your platform via <a
        /// href="https://stripe.com/docs/connect">Connect</a>. If you’re not a platform, the list
        /// is empty.</p>.
        /// </summary>
        public virtual StripeList<Account> List(AccountListOptions options = null, RequestOptions requestOptions = null)
        {
            return this.Request<StripeList<Account>>(BaseAddress.Api, HttpMethod.Get, $"/v1/accounts", options, requestOptions);
        }

        /// <summary>
        /// <p>Returns a list of accounts connected to your platform via <a
        /// href="https://stripe.com/docs/connect">Connect</a>. If you’re not a platform, the list
        /// is empty.</p>.
        /// </summary>
        public virtual Task<StripeList<Account>> ListAsync(AccountListOptions options = null, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.RequestAsync<StripeList<Account>>(BaseAddress.Api, HttpMethod.Get, $"/v1/accounts", options, requestOptions, cancellationToken);
        }

        /// <summary>
        /// <p>Returns a list of accounts connected to your platform via <a
        /// href="https://stripe.com/docs/connect">Connect</a>. If you’re not a platform, the list
        /// is empty.</p>.
        /// </summary>
        public virtual IEnumerable<Account> ListAutoPaging(AccountListOptions options = null, RequestOptions requestOptions = null)
        {
            return this.ListRequestAutoPaging<Account>($"/v1/accounts", options, requestOptions);
        }

        /// <summary>
        /// <p>Returns a list of accounts connected to your platform via <a
        /// href="https://stripe.com/docs/connect">Connect</a>. If you’re not a platform, the list
        /// is empty.</p>.
        /// </summary>
        public virtual IAsyncEnumerable<Account> ListAutoPagingAsync(AccountListOptions options = null, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.ListRequestAutoPagingAsync<Account>($"/v1/accounts", options, requestOptions, cancellationToken);
        }

        /// <summary>
        /// <p>With <a href="https://stripe.com/connect">Connect</a>, you can reject accounts that
        /// you have flagged as suspicious.</p>.
        ///
        /// <p>Only accounts where your platform is liable for negative account balances, which
        /// includes Custom and Express accounts, can be rejected.</p>.
        /// </summary>
        public virtual Account Reject(string id, AccountRejectOptions options = null, RequestOptions requestOptions = null)
        {
            return this.Request<Account>(BaseAddress.Api, HttpMethod.Post, $"/v1/accounts/{WebUtility.UrlEncode(id)}/reject", options, requestOptions);
        }

        /// <summary>
        /// <p>With <a href="https://stripe.com/connect">Connect</a>, you can reject accounts that
        /// you have flagged as suspicious.</p>.
        ///
        /// <p>Only accounts where your platform is liable for negative account balances, which
        /// includes Custom and Express accounts, can be rejected.</p>.
        /// </summary>
        public virtual Task<Account> RejectAsync(string id, AccountRejectOptions options = null, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.RequestAsync<Account>(BaseAddress.Api, HttpMethod.Post, $"/v1/accounts/{WebUtility.UrlEncode(id)}/reject", options, requestOptions, cancellationToken);
        }

        /// <summary>
        /// Serializes an Account create request into a batch job JSONL line.
        /// </summary>
        public virtual string SerializeBatchCreate(AccountCreateOptions options = null, RequestOptions requestOptions = null)
        {
            var requestId = Guid.NewGuid().ToString();
            var stripeVersion = StripeConfiguration.ApiVersion;
            var stripeContext = requestOptions?.StripeContext;

            var requestBody = new Dictionary<string, object>
            {
                { "id", requestId },
                { "path_params", null },
                { "params", options },
                { "stripe_version", stripeVersion },
            };
            if (stripeContext != null)
            {
                requestBody["context"] = stripeContext;
            }

            return JsonSerializer.Serialize(requestBody, new JsonSerializerOptions(StripeConfiguration.SerializerOptions) { DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull });
        }

        /// <summary>
        /// Serializes an Account delete request into a batch job JSONL line.
        /// </summary>
        public virtual string SerializeBatchDelete(string account, AccountDeleteOptions options = null, RequestOptions requestOptions = null)
        {
            var requestId = Guid.NewGuid().ToString();
            var stripeVersion = StripeConfiguration.ApiVersion;
            var stripeContext = requestOptions?.StripeContext;

            var requestBody = new Dictionary<string, object>
            {
                { "id", requestId },
                { "path_params", new Dictionary<string, string> { { "account", account } } },
                { "params", options },
                { "stripe_version", stripeVersion },
            };
            if (stripeContext != null)
            {
                requestBody["context"] = stripeContext;
            }

            return JsonSerializer.Serialize(requestBody, new JsonSerializerOptions(StripeConfiguration.SerializerOptions) { DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull });
        }

        /// <summary>
        /// Serializes an Account update request into a batch job JSONL line.
        /// </summary>
        public virtual string SerializeBatchUpdate(string account, AccountUpdateOptions options = null, RequestOptions requestOptions = null)
        {
            var requestId = Guid.NewGuid().ToString();
            var stripeVersion = StripeConfiguration.ApiVersion;
            var stripeContext = requestOptions?.StripeContext;

            var requestBody = new Dictionary<string, object>
            {
                { "id", requestId },
                { "path_params", new Dictionary<string, string> { { "account", account } } },
                { "params", options },
                { "stripe_version", stripeVersion },
            };
            if (stripeContext != null)
            {
                requestBody["context"] = stripeContext;
            }

            return JsonSerializer.Serialize(requestBody, new JsonSerializerOptions(StripeConfiguration.SerializerOptions) { DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull });
        }

        /// <summary>
        /// <p>With Connect, you can unreject accounts that you have previously rejected.</p>.
        ///
        /// <p>Only accounts that were rejected by your platform can be unrejected. This API cannot
        /// be used to unreject accounts that were rejected by Stripe.</p>.
        ///
        /// <p>Unreject will only enable charges and/or payouts if there are no other restrictions
        /// other than those placed by a previous rejection. If you have separately paused charges
        /// and/or payouts outside of rejection, those pauses will remain in place after
        /// unrejection.</p>.
        /// </summary>
        public virtual Account Unreject(string id, AccountUnrejectOptions options = null, RequestOptions requestOptions = null)
        {
            return this.Request<Account>(BaseAddress.Api, HttpMethod.Post, $"/v1/accounts/{WebUtility.UrlEncode(id)}/unreject", options, requestOptions);
        }

        /// <summary>
        /// <p>With Connect, you can unreject accounts that you have previously rejected.</p>.
        ///
        /// <p>Only accounts that were rejected by your platform can be unrejected. This API cannot
        /// be used to unreject accounts that were rejected by Stripe.</p>.
        ///
        /// <p>Unreject will only enable charges and/or payouts if there are no other restrictions
        /// other than those placed by a previous rejection. If you have separately paused charges
        /// and/or payouts outside of rejection, those pauses will remain in place after
        /// unrejection.</p>.
        /// </summary>
        public virtual Task<Account> UnrejectAsync(string id, AccountUnrejectOptions options = null, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.RequestAsync<Account>(BaseAddress.Api, HttpMethod.Post, $"/v1/accounts/{WebUtility.UrlEncode(id)}/unreject", options, requestOptions, cancellationToken);
        }

        /// <summary>
        /// <p>Updates a <a href="https://stripe.com/connect/accounts">connected account</a> by
        /// setting the values of the parameters passed. Any parameters not provided are left
        /// unchanged.</p>.
        ///
        /// <p>For accounts where <a
        /// href="https://stripe.com/api/accounts/object#account_object-controller-requirement_collection">controller.requirement_collection</a>
        /// is <c>application</c>, which includes Custom accounts, you can update any information on
        /// the account.</p>.
        ///
        /// <p>For accounts where <a
        /// href="https://stripe.com/api/accounts/object#account_object-controller-requirement_collection">controller.requirement_collection</a>
        /// is <c>stripe</c>, which includes Standard and Express accounts, you can update all
        /// information until you create an <a href="https://stripe.com/api/account_links">Account
        /// Link</a> or <a href="https://stripe.com/api/account_sessions">Account Session</a> to
        /// start Connect onboarding, after which some properties can no longer be updated.</p>.
        ///
        /// <p>To update your own account, use the <a
        /// href="https://dashboard.stripe.com/settings/account">Dashboard</a>. Refer to our <a
        /// href="https://stripe.com/docs/connect/updating-accounts">Connect</a> documentation to
        /// learn more about updating accounts.</p>.
        /// </summary>
        public virtual Account Update(string id, AccountUpdateOptions options, RequestOptions requestOptions = null)
        {
            return this.Request<Account>(BaseAddress.Api, HttpMethod.Post, $"/v1/accounts/{WebUtility.UrlEncode(id)}", options, requestOptions);
        }

        /// <summary>
        /// <p>Updates a <a href="https://stripe.com/connect/accounts">connected account</a> by
        /// setting the values of the parameters passed. Any parameters not provided are left
        /// unchanged.</p>.
        ///
        /// <p>For accounts where <a
        /// href="https://stripe.com/api/accounts/object#account_object-controller-requirement_collection">controller.requirement_collection</a>
        /// is <c>application</c>, which includes Custom accounts, you can update any information on
        /// the account.</p>.
        ///
        /// <p>For accounts where <a
        /// href="https://stripe.com/api/accounts/object#account_object-controller-requirement_collection">controller.requirement_collection</a>
        /// is <c>stripe</c>, which includes Standard and Express accounts, you can update all
        /// information until you create an <a href="https://stripe.com/api/account_links">Account
        /// Link</a> or <a href="https://stripe.com/api/account_sessions">Account Session</a> to
        /// start Connect onboarding, after which some properties can no longer be updated.</p>.
        ///
        /// <p>To update your own account, use the <a
        /// href="https://dashboard.stripe.com/settings/account">Dashboard</a>. Refer to our <a
        /// href="https://stripe.com/docs/connect/updating-accounts">Connect</a> documentation to
        /// learn more about updating accounts.</p>.
        /// </summary>
        public virtual Task<Account> UpdateAsync(string id, AccountUpdateOptions options, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.RequestAsync<Account>(BaseAddress.Api, HttpMethod.Post, $"/v1/accounts/{WebUtility.UrlEncode(id)}", options, requestOptions, cancellationToken);
        }
    }
}
