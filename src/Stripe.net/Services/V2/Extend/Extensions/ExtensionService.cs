// File generated from our OpenAPI spec
namespace Stripe.V2.Extend
{
    using System;
    using System.Collections.Generic;
    using System.Net;
    using System.Net.Http;
    using System.Threading;
    using System.Threading.Tasks;

    public class ExtensionService : Service
    {
        private V2.Extend.Extensions.VersionService versions;

        internal ExtensionService(ApiRequestor requestor)
            : base(requestor)
        {
        }

        internal ExtensionService(IStripeClient client)
            : base(client)
        {
        }

        public virtual V2.Extend.Extensions.VersionService Versions => this.versions ??= new V2.Extend.Extensions.VersionService(
            this.Requestor);

        /// <summary>
        /// Retrieve the current details of an Extension visible to the target account.
        /// </summary>
        public virtual Extension Get(string id, ExtensionGetOptions options = null, RequestOptions requestOptions = null)
        {
            return this.Request<Extension>(BaseAddress.Api, HttpMethod.Get, $"/v2/extend/extensions/{WebUtility.UrlEncode(id)}", options, requestOptions);
        }

        /// <summary>
        /// Retrieve the current details of an Extension visible to the target account.
        /// </summary>
        public virtual Task<Extension> GetAsync(string id, ExtensionGetOptions options = null, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.RequestAsync<Extension>(BaseAddress.Api, HttpMethod.Get, $"/v2/extend/extensions/{WebUtility.UrlEncode(id)}", options, requestOptions, cancellationToken);
        }

        /// <summary>
        /// List Extensions visible to the target account. Optionally filter by interface.
        /// </summary>
        public virtual V2.StripeList<Extension> List(ExtensionListOptions options = null, RequestOptions requestOptions = null)
        {
            return this.Request<V2.StripeList<Extension>>(BaseAddress.Api, HttpMethod.Get, $"/v2/extend/extensions", options, requestOptions);
        }

        /// <summary>
        /// List Extensions visible to the target account. Optionally filter by interface.
        /// </summary>
        public virtual Task<V2.StripeList<Extension>> ListAsync(ExtensionListOptions options = null, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.RequestAsync<V2.StripeList<Extension>>(BaseAddress.Api, HttpMethod.Get, $"/v2/extend/extensions", options, requestOptions, cancellationToken);
        }

        /// <summary>
        /// List Extensions visible to the target account. Optionally filter by interface.
        /// </summary>
        public virtual IEnumerable<Extension> ListAutoPaging(ExtensionListOptions options = null, RequestOptions requestOptions = null)
        {
            return this.ListRequestAutoPaging<Extension>($"/v2/extend/extensions", options, requestOptions);
        }

        /// <summary>
        /// List Extensions visible to the target account. Optionally filter by interface.
        /// </summary>
        public virtual IAsyncEnumerable<Extension> ListAutoPagingAsync(ExtensionListOptions options = null, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.ListRequestAutoPagingAsync<Extension>($"/v2/extend/extensions", options, requestOptions, cancellationToken);
        }
    }
}
