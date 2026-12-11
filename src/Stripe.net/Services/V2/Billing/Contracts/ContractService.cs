// File generated from our OpenAPI spec
namespace Stripe.V2.Billing
{
    using System;
    using System.Collections.Generic;
    using System.Net;
    using System.Net.Http;
    using System.Threading;
    using System.Threading.Tasks;

    public class ContractService : Service
    {
        private V2.Billing.Contracts.TermService terms;

        internal ContractService(ApiRequestor requestor)
            : base(requestor)
        {
        }

        internal ContractService(IStripeClient client)
            : base(client)
        {
        }

        public virtual V2.Billing.Contracts.TermService Terms => this.terms ??= new V2.Billing.Contracts.TermService(
            this.Requestor);

        /// <summary>
        /// Activates a <c>draft</c> contract so that it starts billing the customer. After
        /// activation, the contract status changes to <c>active</c> and Stripe creates invoices on
        /// the schedule that the contract's terms define. You can only activate a contract in
        /// <c>draft</c> status, and the contract must have at least one <c>recurring_price</c> or
        /// <c>scheduled_fee</c> term.
        /// </summary>
        public virtual Contract Activate(string id, ContractActivateOptions options = null, RequestOptions requestOptions = null)
        {
            return this.Request<Contract>(BaseAddress.Api, HttpMethod.Post, $"/v2/billing/contracts/{WebUtility.UrlEncode(id)}/activate", options, requestOptions);
        }

        /// <summary>
        /// Activates a <c>draft</c> contract so that it starts billing the customer. After
        /// activation, the contract status changes to <c>active</c> and Stripe creates invoices on
        /// the schedule that the contract's terms define. You can only activate a contract in
        /// <c>draft</c> status, and the contract must have at least one <c>recurring_price</c> or
        /// <c>scheduled_fee</c> term.
        /// </summary>
        public virtual Task<Contract> ActivateAsync(string id, ContractActivateOptions options = null, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.RequestAsync<Contract>(BaseAddress.Api, HttpMethod.Post, $"/v2/billing/contracts/{WebUtility.UrlEncode(id)}/activate", options, requestOptions, cancellationToken);
        }

        /// <summary>
        /// Cancels an <c>active</c> contract. The contract status changes to <c>canceled</c>, and
        /// the contract stops billing. By default, Stripe prorates partial service periods when the
        /// cancellation takes effect. For example, it credits the unused part of a period that the
        /// customer already paid for. Use <c>proration_behavior</c> to turn off proration for the
        /// whole contract or for specific terms.
        /// </summary>
        public virtual Contract Cancel(string id, ContractCancelOptions options = null, RequestOptions requestOptions = null)
        {
            return this.Request<Contract>(BaseAddress.Api, HttpMethod.Post, $"/v2/billing/contracts/{WebUtility.UrlEncode(id)}/cancel", options, requestOptions);
        }

        /// <summary>
        /// Cancels an <c>active</c> contract. The contract status changes to <c>canceled</c>, and
        /// the contract stops billing. By default, Stripe prorates partial service periods when the
        /// cancellation takes effect. For example, it credits the unused part of a period that the
        /// customer already paid for. Use <c>proration_behavior</c> to turn off proration for the
        /// whole contract or for specific terms.
        /// </summary>
        public virtual Task<Contract> CancelAsync(string id, ContractCancelOptions options = null, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.RequestAsync<Contract>(BaseAddress.Api, HttpMethod.Post, $"/v2/billing/contracts/{WebUtility.UrlEncode(id)}/cancel", options, requestOptions, cancellationToken);
        }

        /// <summary>
        /// Creates a contract in <c>draft</c> status. A contract records what you agreed to sell a
        /// customer: which prices they pay, how much, and for how long. You describe the agreement
        /// with <c>terms</c>, and each term is one part of the deal. For example, a contract can
        /// have three terms: a <c>recurring_price</c> term that bills 50 seats of a monthly price
        /// for one year, a <c>scheduled_fee</c> term that bills a one-time setup fee, and a
        /// <c>pricing_override</c> term of type <c>multiply</c> that gives the customer 20% off for
        /// the first three months. A draft contract doesn't bill the customer. You can review it,
        /// change it, or delete it. When it's ready, activate it to start billing.
        /// </summary>
        public virtual Contract Create(ContractCreateOptions options, RequestOptions requestOptions = null)
        {
            return this.Request<Contract>(BaseAddress.Api, HttpMethod.Post, $"/v2/billing/contracts", options, requestOptions);
        }

        /// <summary>
        /// Creates a contract in <c>draft</c> status. A contract records what you agreed to sell a
        /// customer: which prices they pay, how much, and for how long. You describe the agreement
        /// with <c>terms</c>, and each term is one part of the deal. For example, a contract can
        /// have three terms: a <c>recurring_price</c> term that bills 50 seats of a monthly price
        /// for one year, a <c>scheduled_fee</c> term that bills a one-time setup fee, and a
        /// <c>pricing_override</c> term of type <c>multiply</c> that gives the customer 20% off for
        /// the first three months. A draft contract doesn't bill the customer. You can review it,
        /// change it, or delete it. When it's ready, activate it to start billing.
        /// </summary>
        public virtual Task<Contract> CreateAsync(ContractCreateOptions options, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.RequestAsync<Contract>(BaseAddress.Api, HttpMethod.Post, $"/v2/billing/contracts", options, requestOptions, cancellationToken);
        }

        /// <summary>
        /// Permanently deletes a contract. You can delete a contract only when its status is
        /// <c>draft</c>. You can't undo this. To stop billing an <c>active</c> contract, cancel it
        /// instead.
        /// </summary>
        public virtual V2.DeletedObject Delete(string id, ContractDeleteOptions options = null, RequestOptions requestOptions = null)
        {
            return this.Request<V2.DeletedObject>(BaseAddress.Api, HttpMethod.Delete, $"/v2/billing/contracts/{WebUtility.UrlEncode(id)}", options, requestOptions);
        }

        /// <summary>
        /// Permanently deletes a contract. You can delete a contract only when its status is
        /// <c>draft</c>. You can't undo this. To stop billing an <c>active</c> contract, cancel it
        /// instead.
        /// </summary>
        public virtual Task<V2.DeletedObject> DeleteAsync(string id, ContractDeleteOptions options = null, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.RequestAsync<V2.DeletedObject>(BaseAddress.Api, HttpMethod.Delete, $"/v2/billing/contracts/{WebUtility.UrlEncode(id)}", options, requestOptions, cancellationToken);
        }

        /// <summary>
        /// Retrieves a contract by its ID. By default, the response doesn't contain the contract's
        /// terms. To get them, pass <c>terms</c> in the <c>include</c> parameter.
        /// </summary>
        public virtual Contract Get(string id, ContractGetOptions options = null, RequestOptions requestOptions = null)
        {
            return this.Request<Contract>(BaseAddress.Api, HttpMethod.Get, $"/v2/billing/contracts/{WebUtility.UrlEncode(id)}", options, requestOptions);
        }

        /// <summary>
        /// Retrieves a contract by its ID. By default, the response doesn't contain the contract's
        /// terms. To get them, pass <c>terms</c> in the <c>include</c> parameter.
        /// </summary>
        public virtual Task<Contract> GetAsync(string id, ContractGetOptions options = null, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.RequestAsync<Contract>(BaseAddress.Api, HttpMethod.Get, $"/v2/billing/contracts/{WebUtility.UrlEncode(id)}", options, requestOptions, cancellationToken);
        }

        /// <summary>
        /// Returns a list of your contracts, with the most recently created contracts first. To get
        /// the contracts of one customer, pass the customer's ID in <c>customer</c>. By default,
        /// the response doesn't contain the terms or billing settings of the contracts. To get
        /// them, pass <c>terms</c> or <c>billing_settings</c> in the <c>include</c> parameter.
        /// </summary>
        public virtual V2.StripeList<Contract> List(ContractListOptions options = null, RequestOptions requestOptions = null)
        {
            return this.Request<V2.StripeList<Contract>>(BaseAddress.Api, HttpMethod.Get, $"/v2/billing/contracts", options, requestOptions);
        }

        /// <summary>
        /// Returns a list of your contracts, with the most recently created contracts first. To get
        /// the contracts of one customer, pass the customer's ID in <c>customer</c>. By default,
        /// the response doesn't contain the terms or billing settings of the contracts. To get
        /// them, pass <c>terms</c> or <c>billing_settings</c> in the <c>include</c> parameter.
        /// </summary>
        public virtual Task<V2.StripeList<Contract>> ListAsync(ContractListOptions options = null, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.RequestAsync<V2.StripeList<Contract>>(BaseAddress.Api, HttpMethod.Get, $"/v2/billing/contracts", options, requestOptions, cancellationToken);
        }

        /// <summary>
        /// Returns a list of your contracts, with the most recently created contracts first. To get
        /// the contracts of one customer, pass the customer's ID in <c>customer</c>. By default,
        /// the response doesn't contain the terms or billing settings of the contracts. To get
        /// them, pass <c>terms</c> or <c>billing_settings</c> in the <c>include</c> parameter.
        /// </summary>
        public virtual IEnumerable<Contract> ListAutoPaging(ContractListOptions options = null, RequestOptions requestOptions = null)
        {
            return this.ListRequestAutoPaging<Contract>($"/v2/billing/contracts", options, requestOptions);
        }

        /// <summary>
        /// Returns a list of your contracts, with the most recently created contracts first. To get
        /// the contracts of one customer, pass the customer's ID in <c>customer</c>. By default,
        /// the response doesn't contain the terms or billing settings of the contracts. To get
        /// them, pass <c>terms</c> or <c>billing_settings</c> in the <c>include</c> parameter.
        /// </summary>
        public virtual IAsyncEnumerable<Contract> ListAutoPagingAsync(ContractListOptions options = null, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.ListRequestAutoPagingAsync<Contract>($"/v2/billing/contracts", options, requestOptions, cancellationToken);
        }

        /// <summary>
        /// Updates a <c>draft</c> or <c>active</c> contract. You can change the contract's details
        /// (such as <c>metadata</c> or <c>billing_settings</c>) and change its terms with
        /// <c>actions</c>. For example, you can add a recurring price term, change a seat quantity,
        /// or end a pricing override term early. Stripe applies all actions in one request
        /// together: if one action fails, Stripe applies none of them. Updating a term is more
        /// limited than adding one. You can change some attributes of a term but not others. For
        /// example, you can change the <c>quantity</c> of a <c>recurring_price</c> term, but not
        /// its <c>price</c>. For details, see <c>update_term</c>. Stripe prorates changes to an
        /// <c>active</c> contract. You can't update a contract that is <c>ended</c> or
        /// <c>canceled</c>.
        /// </summary>
        public virtual Contract Update(string id, ContractUpdateOptions options, RequestOptions requestOptions = null)
        {
            return this.Request<Contract>(BaseAddress.Api, HttpMethod.Post, $"/v2/billing/contracts/{WebUtility.UrlEncode(id)}", options, requestOptions);
        }

        /// <summary>
        /// Updates a <c>draft</c> or <c>active</c> contract. You can change the contract's details
        /// (such as <c>metadata</c> or <c>billing_settings</c>) and change its terms with
        /// <c>actions</c>. For example, you can add a recurring price term, change a seat quantity,
        /// or end a pricing override term early. Stripe applies all actions in one request
        /// together: if one action fails, Stripe applies none of them. Updating a term is more
        /// limited than adding one. You can change some attributes of a term but not others. For
        /// example, you can change the <c>quantity</c> of a <c>recurring_price</c> term, but not
        /// its <c>price</c>. For details, see <c>update_term</c>. Stripe prorates changes to an
        /// <c>active</c> contract. You can't update a contract that is <c>ended</c> or
        /// <c>canceled</c>.
        /// </summary>
        public virtual Task<Contract> UpdateAsync(string id, ContractUpdateOptions options, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.RequestAsync<Contract>(BaseAddress.Api, HttpMethod.Post, $"/v2/billing/contracts/{WebUtility.UrlEncode(id)}", options, requestOptions, cancellationToken);
        }
    }
}
