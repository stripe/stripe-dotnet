// File generated from our OpenAPI spec
namespace Stripe.V2.Payments
{
    using System;
    using System.Collections.Generic;
    using System.Net;
    using System.Net.Http;
    using System.Threading;
    using System.Threading.Tasks;

    public class OffSessionPaymentService : Service
    {
        internal OffSessionPaymentService(ApiRequestor requestor)
            : base(requestor)
        {
        }

        internal OffSessionPaymentService(IStripeClient client)
            : base(client)
        {
        }

        /// <summary>
        /// Cancels an OffSessionPayment in <c>pending_initial_attempt</c>, <c>pending_retry</c>, or
        /// <c>paused</c> status.
        /// </summary>
        public virtual OffSessionPayment Cancel(string id, OffSessionPaymentCancelOptions options = null, RequestOptions requestOptions = null)
        {
            return this.Request<OffSessionPayment>(BaseAddress.Api, HttpMethod.Post, $"/v2/payments/off_session_payments/{WebUtility.UrlEncode(id)}/cancel", options, requestOptions);
        }

        /// <summary>
        /// Cancels an OffSessionPayment in <c>pending_initial_attempt</c>, <c>pending_retry</c>, or
        /// <c>paused</c> status.
        /// </summary>
        public virtual Task<OffSessionPayment> CancelAsync(string id, OffSessionPaymentCancelOptions options = null, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.RequestAsync<OffSessionPayment>(BaseAddress.Api, HttpMethod.Post, $"/v2/payments/off_session_payments/{WebUtility.UrlEncode(id)}/cancel", options, requestOptions, cancellationToken);
        }

        /// <summary>
        /// Creates an OffSessionPayment object.
        /// </summary>
        public virtual OffSessionPayment Create(OffSessionPaymentCreateOptions options, RequestOptions requestOptions = null)
        {
            return this.Request<OffSessionPayment>(BaseAddress.Api, HttpMethod.Post, $"/v2/payments/off_session_payments", options, requestOptions);
        }

        /// <summary>
        /// Creates an OffSessionPayment object.
        /// </summary>
        public virtual Task<OffSessionPayment> CreateAsync(OffSessionPaymentCreateOptions options, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.RequestAsync<OffSessionPayment>(BaseAddress.Api, HttpMethod.Post, $"/v2/payments/off_session_payments", options, requestOptions, cancellationToken);
        }

        /// <summary>
        /// Retrieves the details of an OffSessionPayment that has previously been created.
        /// </summary>
        public virtual OffSessionPayment Get(string id, OffSessionPaymentGetOptions options = null, RequestOptions requestOptions = null)
        {
            return this.Request<OffSessionPayment>(BaseAddress.Api, HttpMethod.Get, $"/v2/payments/off_session_payments/{WebUtility.UrlEncode(id)}", options, requestOptions);
        }

        /// <summary>
        /// Retrieves the details of an OffSessionPayment that has previously been created.
        /// </summary>
        public virtual Task<OffSessionPayment> GetAsync(string id, OffSessionPaymentGetOptions options = null, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.RequestAsync<OffSessionPayment>(BaseAddress.Api, HttpMethod.Get, $"/v2/payments/off_session_payments/{WebUtility.UrlEncode(id)}", options, requestOptions, cancellationToken);
        }

        /// <summary>
        /// Returns a list of OffSessionPayments matching a filter.
        /// </summary>
        public virtual V2.StripeList<OffSessionPayment> List(OffSessionPaymentListOptions options = null, RequestOptions requestOptions = null)
        {
            return this.Request<V2.StripeList<OffSessionPayment>>(BaseAddress.Api, HttpMethod.Get, $"/v2/payments/off_session_payments", options, requestOptions);
        }

        /// <summary>
        /// Returns a list of OffSessionPayments matching a filter.
        /// </summary>
        public virtual Task<V2.StripeList<OffSessionPayment>> ListAsync(OffSessionPaymentListOptions options = null, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.RequestAsync<V2.StripeList<OffSessionPayment>>(BaseAddress.Api, HttpMethod.Get, $"/v2/payments/off_session_payments", options, requestOptions, cancellationToken);
        }

        /// <summary>
        /// Returns a list of OffSessionPayments matching a filter.
        /// </summary>
        public virtual IEnumerable<OffSessionPayment> ListAutoPaging(OffSessionPaymentListOptions options = null, RequestOptions requestOptions = null)
        {
            return this.ListRequestAutoPaging<OffSessionPayment>($"/v2/payments/off_session_payments", options, requestOptions);
        }

        /// <summary>
        /// Returns a list of OffSessionPayments matching a filter.
        /// </summary>
        public virtual IAsyncEnumerable<OffSessionPayment> ListAutoPagingAsync(OffSessionPaymentListOptions options = null, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.ListRequestAutoPagingAsync<OffSessionPayment>($"/v2/payments/off_session_payments", options, requestOptions, cancellationToken);
        }

        /// <summary>
        /// Pauses an OffSessionPayment that has previously been created.
        /// </summary>
        public virtual OffSessionPayment Pause(string id, OffSessionPaymentPauseOptions options = null, RequestOptions requestOptions = null)
        {
            return this.Request<OffSessionPayment>(BaseAddress.Api, HttpMethod.Post, $"/v2/payments/off_session_payments/{WebUtility.UrlEncode(id)}/pause", options, requestOptions);
        }

        /// <summary>
        /// Pauses an OffSessionPayment that has previously been created.
        /// </summary>
        public virtual Task<OffSessionPayment> PauseAsync(string id, OffSessionPaymentPauseOptions options = null, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.RequestAsync<OffSessionPayment>(BaseAddress.Api, HttpMethod.Post, $"/v2/payments/off_session_payments/{WebUtility.UrlEncode(id)}/pause", options, requestOptions, cancellationToken);
        }

        /// <summary>
        /// Resumes an OffSessionPayment that has previously been paused.
        /// </summary>
        public virtual OffSessionPayment Resume(string id, OffSessionPaymentResumeOptions options = null, RequestOptions requestOptions = null)
        {
            return this.Request<OffSessionPayment>(BaseAddress.Api, HttpMethod.Post, $"/v2/payments/off_session_payments/{WebUtility.UrlEncode(id)}/resume", options, requestOptions);
        }

        /// <summary>
        /// Resumes an OffSessionPayment that has previously been paused.
        /// </summary>
        public virtual Task<OffSessionPayment> ResumeAsync(string id, OffSessionPaymentResumeOptions options = null, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.RequestAsync<OffSessionPayment>(BaseAddress.Api, HttpMethod.Post, $"/v2/payments/off_session_payments/{WebUtility.UrlEncode(id)}/resume", options, requestOptions, cancellationToken);
        }

        /// <summary>
        /// Updates the metadata and description of an OffSessionPayment in any status.
        /// </summary>
        public virtual OffSessionPayment Update(string id, OffSessionPaymentUpdateOptions options, RequestOptions requestOptions = null)
        {
            return this.Request<OffSessionPayment>(BaseAddress.Api, HttpMethod.Post, $"/v2/payments/off_session_payments/{WebUtility.UrlEncode(id)}", options, requestOptions);
        }

        /// <summary>
        /// Updates the metadata and description of an OffSessionPayment in any status.
        /// </summary>
        public virtual Task<OffSessionPayment> UpdateAsync(string id, OffSessionPaymentUpdateOptions options, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.RequestAsync<OffSessionPayment>(BaseAddress.Api, HttpMethod.Post, $"/v2/payments/off_session_payments/{WebUtility.UrlEncode(id)}", options, requestOptions, cancellationToken);
        }
    }
}
