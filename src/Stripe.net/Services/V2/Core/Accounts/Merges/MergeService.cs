// File generated from our OpenAPI spec
namespace Stripe.V2.Core.Accounts
{
    using System;
    using System.Net;
    using System.Net.Http;
    using System.Threading;
    using System.Threading.Tasks;

    public class MergeService : Service
    {
        internal MergeService(ApiRequestor requestor)
            : base(requestor)
        {
        }

        internal MergeService(IStripeClient client)
            : base(client)
        {
        }

        /// <summary>
        /// Submits a request to merge a source resource onto a target Account. The merge runs
        /// asynchronously. To resubmit a failed merge, call this endpoint again with the same
        /// source and target. Returns the Account Merge object, not the merged Account. The
        /// response includes any merge errors Stripe found during submission. If the merge is
        /// <c>pending</c>, later validation can add errors to the object.
        /// </summary>
        public virtual V2.Core.AccountMerge Create(string id, MergeCreateOptions options, RequestOptions requestOptions = null)
        {
            return this.Request<V2.Core.AccountMerge>(BaseAddress.Api, HttpMethod.Post, $"/v2/core/accounts/{WebUtility.UrlEncode(id)}/merges", options, requestOptions);
        }

        /// <summary>
        /// Submits a request to merge a source resource onto a target Account. The merge runs
        /// asynchronously. To resubmit a failed merge, call this endpoint again with the same
        /// source and target. Returns the Account Merge object, not the merged Account. The
        /// response includes any merge errors Stripe found during submission. If the merge is
        /// <c>pending</c>, later validation can add errors to the object.
        /// </summary>
        public virtual Task<V2.Core.AccountMerge> CreateAsync(string id, MergeCreateOptions options, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.RequestAsync<V2.Core.AccountMerge>(BaseAddress.Api, HttpMethod.Post, $"/v2/core/accounts/{WebUtility.UrlEncode(id)}/merges", options, requestOptions, cancellationToken);
        }

        /// <summary>
        /// Retrieves an Account Merge associated with an Account. Returns the Account Merge object
        /// with its current status and any recorded errors. Retrieving the merge doesn’t recompute
        /// its errors.
        /// </summary>
        public virtual V2.Core.AccountMerge Get(string parentId, string id, MergeGetOptions options = null, RequestOptions requestOptions = null)
        {
            return this.Request<V2.Core.AccountMerge>(BaseAddress.Api, HttpMethod.Get, $"/v2/core/accounts/{WebUtility.UrlEncode(parentId)}/merges/{WebUtility.UrlEncode(id)}", options, requestOptions);
        }

        /// <summary>
        /// Retrieves an Account Merge associated with an Account. Returns the Account Merge object
        /// with its current status and any recorded errors. Retrieving the merge doesn’t recompute
        /// its errors.
        /// </summary>
        public virtual Task<V2.Core.AccountMerge> GetAsync(string parentId, string id, MergeGetOptions options = null, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.RequestAsync<V2.Core.AccountMerge>(BaseAddress.Api, HttpMethod.Get, $"/v2/core/accounts/{WebUtility.UrlEncode(parentId)}/merges/{WebUtility.UrlEncode(id)}", options, requestOptions, cancellationToken);
        }
    }
}
