// File generated from our OpenAPI spec
namespace Stripe.Terminal
{
    using System;
    using System.Collections.Generic;
    using System.Net;
    using System.Net.Http;
    using System.Threading;
    using System.Threading.Tasks;

    public class DeviceAssetService : Service,
        ICreatable<DeviceAsset, DeviceAssetCreateOptions>,
        IListable<DeviceAsset, DeviceAssetListOptions>,
        IRetrievable<DeviceAsset, DeviceAssetGetOptions>
    {
        public DeviceAssetService()
        {
        }

        internal DeviceAssetService(ApiRequestor requestor)
            : base(requestor)
        {
        }

        public DeviceAssetService(IStripeClient client)
            : base(client)
        {
        }

        /// <summary>
        /// <p>Archives a <c>DeviceAsset</c> object.</p>.
        /// </summary>
        public virtual DeviceAsset Archive(string id, DeviceAssetArchiveOptions options = null, RequestOptions requestOptions = null)
        {
            return this.Request<DeviceAsset>(BaseAddress.Api, HttpMethod.Post, $"/v1/terminal/device_assets/{WebUtility.UrlEncode(id)}/archive", options, requestOptions);
        }

        /// <summary>
        /// <p>Archives a <c>DeviceAsset</c> object.</p>.
        /// </summary>
        public virtual Task<DeviceAsset> ArchiveAsync(string id, DeviceAssetArchiveOptions options = null, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.RequestAsync<DeviceAsset>(BaseAddress.Api, HttpMethod.Post, $"/v1/terminal/device_assets/{WebUtility.UrlEncode(id)}/archive", options, requestOptions, cancellationToken);
        }

        /// <summary>
        /// <p>Creates a new <c>DeviceAsset</c> object.</p>.
        /// </summary>
        public virtual DeviceAsset Create(DeviceAssetCreateOptions options, RequestOptions requestOptions = null)
        {
            return this.Request<DeviceAsset>(BaseAddress.Api, HttpMethod.Post, $"/v1/terminal/device_assets", options, requestOptions);
        }

        /// <summary>
        /// <p>Creates a new <c>DeviceAsset</c> object.</p>.
        /// </summary>
        public virtual Task<DeviceAsset> CreateAsync(DeviceAssetCreateOptions options, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.RequestAsync<DeviceAsset>(BaseAddress.Api, HttpMethod.Post, $"/v1/terminal/device_assets", options, requestOptions, cancellationToken);
        }

        /// <summary>
        /// <p>Retrieve a <c>DeviceAsset</c> object.</p>.
        /// </summary>
        public virtual DeviceAsset Get(string id, DeviceAssetGetOptions options = null, RequestOptions requestOptions = null)
        {
            return this.Request<DeviceAsset>(BaseAddress.Api, HttpMethod.Get, $"/v1/terminal/device_assets/{WebUtility.UrlEncode(id)}", options, requestOptions);
        }

        /// <summary>
        /// <p>Retrieve a <c>DeviceAsset</c> object.</p>.
        /// </summary>
        public virtual Task<DeviceAsset> GetAsync(string id, DeviceAssetGetOptions options = null, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.RequestAsync<DeviceAsset>(BaseAddress.Api, HttpMethod.Get, $"/v1/terminal/device_assets/{WebUtility.UrlEncode(id)}", options, requestOptions, cancellationToken);
        }

        /// <summary>
        /// <p>Returns a list of <c>DeviceAsset</c> objects.</p>.
        /// </summary>
        public virtual StripeList<DeviceAsset> List(DeviceAssetListOptions options = null, RequestOptions requestOptions = null)
        {
            return this.Request<StripeList<DeviceAsset>>(BaseAddress.Api, HttpMethod.Get, $"/v1/terminal/device_assets", options, requestOptions);
        }

        /// <summary>
        /// <p>Returns a list of <c>DeviceAsset</c> objects.</p>.
        /// </summary>
        public virtual Task<StripeList<DeviceAsset>> ListAsync(DeviceAssetListOptions options = null, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.RequestAsync<StripeList<DeviceAsset>>(BaseAddress.Api, HttpMethod.Get, $"/v1/terminal/device_assets", options, requestOptions, cancellationToken);
        }

        /// <summary>
        /// <p>Returns a list of <c>DeviceAsset</c> objects.</p>.
        /// </summary>
        public virtual IEnumerable<DeviceAsset> ListAutoPaging(DeviceAssetListOptions options = null, RequestOptions requestOptions = null)
        {
            return this.ListRequestAutoPaging<DeviceAsset>($"/v1/terminal/device_assets", options, requestOptions);
        }

        /// <summary>
        /// <p>Returns a list of <c>DeviceAsset</c> objects.</p>.
        /// </summary>
        public virtual IAsyncEnumerable<DeviceAsset> ListAutoPagingAsync(DeviceAssetListOptions options = null, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.ListRequestAutoPagingAsync<DeviceAsset>($"/v1/terminal/device_assets", options, requestOptions, cancellationToken);
        }

        /// <summary>
        /// <p>Unarchives a <c>DeviceAsset</c> object.</p>.
        /// </summary>
        public virtual DeviceAsset Unarchive(string id, DeviceAssetUnarchiveOptions options = null, RequestOptions requestOptions = null)
        {
            return this.Request<DeviceAsset>(BaseAddress.Api, HttpMethod.Post, $"/v1/terminal/device_assets/{WebUtility.UrlEncode(id)}/unarchive", options, requestOptions);
        }

        /// <summary>
        /// <p>Unarchives a <c>DeviceAsset</c> object.</p>.
        /// </summary>
        public virtual Task<DeviceAsset> UnarchiveAsync(string id, DeviceAssetUnarchiveOptions options = null, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.RequestAsync<DeviceAsset>(BaseAddress.Api, HttpMethod.Post, $"/v1/terminal/device_assets/{WebUtility.UrlEncode(id)}/unarchive", options, requestOptions, cancellationToken);
        }
    }
}
