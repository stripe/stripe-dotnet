// File generated from our OpenAPI spec
namespace Stripe.V2.Data
{
    using System;
    using System.Collections.Generic;
    using System.Net;
    using System.Net.Http;
    using System.Threading;
    using System.Threading.Tasks;

    public class ReportRunService : Service
    {
        internal ReportRunService(ApiRequestor requestor)
            : base(requestor)
        {
        }

        internal ReportRunService(IStripeClient client)
            : base(client)
        {
        }

        /// <summary>
        /// Initiates the generation of a <c>ReportRun</c> based on the specified <c>Report</c> and
        /// caller-provided parameters. Returns a <c>ReportRun</c> object which can be used to track
        /// the progress and retrieve the results of the report.
        /// </summary>
        public virtual ReportRun Create(ReportRunCreateOptions options, RequestOptions requestOptions = null)
        {
            return this.Request<ReportRun>(BaseAddress.Api, HttpMethod.Post, $"/v2/data/report_runs", options, requestOptions);
        }

        /// <summary>
        /// Initiates the generation of a <c>ReportRun</c> based on the specified <c>Report</c> and
        /// caller-provided parameters. Returns a <c>ReportRun</c> object which can be used to track
        /// the progress and retrieve the results of the report.
        /// </summary>
        public virtual Task<ReportRun> CreateAsync(ReportRunCreateOptions options, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.RequestAsync<ReportRun>(BaseAddress.Api, HttpMethod.Post, $"/v2/data/report_runs", options, requestOptions, cancellationToken);
        }

        /// <summary>
        /// Fetches the current state and details of a previously created <c>ReportRun</c>. If the
        /// <c>ReportRun</c> has succeeded, the endpoint provides details for how to retrieve the
        /// results. Returns a <c>404</c> error if the <c>ReportRun</c> doesn't exist or its
        /// retention period has ended.
        /// </summary>
        public virtual ReportRun Get(string id, ReportRunGetOptions options = null, RequestOptions requestOptions = null)
        {
            return this.Request<ReportRun>(BaseAddress.Api, HttpMethod.Get, $"/v2/data/report_runs/{WebUtility.UrlEncode(id)}", options, requestOptions);
        }

        /// <summary>
        /// Fetches the current state and details of a previously created <c>ReportRun</c>. If the
        /// <c>ReportRun</c> has succeeded, the endpoint provides details for how to retrieve the
        /// results. Returns a <c>404</c> error if the <c>ReportRun</c> doesn't exist or its
        /// retention period has ended.
        /// </summary>
        public virtual Task<ReportRun> GetAsync(string id, ReportRunGetOptions options = null, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.RequestAsync<ReportRun>(BaseAddress.Api, HttpMethod.Get, $"/v2/data/report_runs/{WebUtility.UrlEncode(id)}", options, requestOptions, cancellationToken);
        }

        /// <summary>
        /// Returns a list of <c>ReportRun</c> objects created through the API, most recent first.
        /// Listed <c>ReportRun</c> objects don't include <c>result</c> or <c>sql</c>. Retrieve a
        /// <c>ReportRun</c> to access them. Returns a <c>404</c> error if <c>report</c> doesn't
        /// match an existing <c>Report</c>.
        /// </summary>
        public virtual V2.StripeList<ReportRun> List(ReportRunListOptions options = null, RequestOptions requestOptions = null)
        {
            return this.Request<V2.StripeList<ReportRun>>(BaseAddress.Api, HttpMethod.Get, $"/v2/data/report_runs", options, requestOptions);
        }

        /// <summary>
        /// Returns a list of <c>ReportRun</c> objects created through the API, most recent first.
        /// Listed <c>ReportRun</c> objects don't include <c>result</c> or <c>sql</c>. Retrieve a
        /// <c>ReportRun</c> to access them. Returns a <c>404</c> error if <c>report</c> doesn't
        /// match an existing <c>Report</c>.
        /// </summary>
        public virtual Task<V2.StripeList<ReportRun>> ListAsync(ReportRunListOptions options = null, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.RequestAsync<V2.StripeList<ReportRun>>(BaseAddress.Api, HttpMethod.Get, $"/v2/data/report_runs", options, requestOptions, cancellationToken);
        }

        /// <summary>
        /// Returns a list of <c>ReportRun</c> objects created through the API, most recent first.
        /// Listed <c>ReportRun</c> objects don't include <c>result</c> or <c>sql</c>. Retrieve a
        /// <c>ReportRun</c> to access them. Returns a <c>404</c> error if <c>report</c> doesn't
        /// match an existing <c>Report</c>.
        /// </summary>
        public virtual IEnumerable<ReportRun> ListAutoPaging(ReportRunListOptions options = null, RequestOptions requestOptions = null)
        {
            return this.ListRequestAutoPaging<ReportRun>($"/v2/data/report_runs", options, requestOptions);
        }

        /// <summary>
        /// Returns a list of <c>ReportRun</c> objects created through the API, most recent first.
        /// Listed <c>ReportRun</c> objects don't include <c>result</c> or <c>sql</c>. Retrieve a
        /// <c>ReportRun</c> to access them. Returns a <c>404</c> error if <c>report</c> doesn't
        /// match an existing <c>Report</c>.
        /// </summary>
        public virtual IAsyncEnumerable<ReportRun> ListAutoPagingAsync(ReportRunListOptions options = null, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.ListRequestAutoPagingAsync<ReportRun>($"/v2/data/report_runs", options, requestOptions, cancellationToken);
        }
    }
}
