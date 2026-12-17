// File generated from our OpenAPI spec
namespace Stripe.Terminal
{
    using System;
    using System.Collections.Generic;
    using System.Net;
    using System.Net.Http;
    using System.Threading;
    using System.Threading.Tasks;

    public class DeviceAssetVersionService : Service,
        ICreatable<DeviceAssetVersion, DeviceAssetVersionCreateOptions>,
        IListable<DeviceAssetVersion, DeviceAssetVersionListOptions>,
        IRetrievable<DeviceAssetVersion, DeviceAssetVersionGetOptions>,
        IUpdatable<DeviceAssetVersion, DeviceAssetVersionUpdateOptions>
    {
        public DeviceAssetVersionService()
        {
        }

        internal DeviceAssetVersionService(ApiRequestor requestor)
            : base(requestor)
        {
        }

        public DeviceAssetVersionService(IStripeClient client)
            : base(client)
        {
        }

        /// <summary>
        /// <p>Archives a <c>DeviceAssetVersion</c> object.</p>.
        /// </summary>
        public virtual DeviceAssetVersion Archive(string id, DeviceAssetVersionArchiveOptions options = null, RequestOptions requestOptions = null)
        {
            return this.Request<DeviceAssetVersion>(BaseAddress.Api, HttpMethod.Post, $"/v1/terminal/device_asset_versions/{WebUtility.UrlEncode(id)}/archive", options, requestOptions);
        }

        /// <summary>
        /// <p>Archives a <c>DeviceAssetVersion</c> object.</p>.
        /// </summary>
        public virtual Task<DeviceAssetVersion> ArchiveAsync(string id, DeviceAssetVersionArchiveOptions options = null, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.RequestAsync<DeviceAssetVersion>(BaseAddress.Api, HttpMethod.Post, $"/v1/terminal/device_asset_versions/{WebUtility.UrlEncode(id)}/archive", options, requestOptions, cancellationToken);
        }

        /// <summary>
        /// <p>Creates a new <c>DeviceAssetVersion</c> object.</p>.
        /// </summary>
        public virtual DeviceAssetVersion Create(DeviceAssetVersionCreateOptions options, RequestOptions requestOptions = null)
        {
            return this.Request<DeviceAssetVersion>(BaseAddress.Api, HttpMethod.Post, $"/v1/terminal/device_asset_versions", options, requestOptions);
        }

        /// <summary>
        /// <p>Creates a new <c>DeviceAssetVersion</c> object.</p>.
        /// </summary>
        public virtual Task<DeviceAssetVersion> CreateAsync(DeviceAssetVersionCreateOptions options, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.RequestAsync<DeviceAssetVersion>(BaseAddress.Api, HttpMethod.Post, $"/v1/terminal/device_asset_versions", options, requestOptions, cancellationToken);
        }

        /// <summary>
        /// <p>Retrieve a <c>DeviceAssetVersion</c> object.</p>.
        /// </summary>
        public virtual DeviceAssetVersion Get(string id, DeviceAssetVersionGetOptions options = null, RequestOptions requestOptions = null)
        {
            return this.Request<DeviceAssetVersion>(BaseAddress.Api, HttpMethod.Get, $"/v1/terminal/device_asset_versions/{WebUtility.UrlEncode(id)}", options, requestOptions);
        }

        /// <summary>
        /// <p>Retrieve a <c>DeviceAssetVersion</c> object.</p>.
        /// </summary>
        public virtual Task<DeviceAssetVersion> GetAsync(string id, DeviceAssetVersionGetOptions options = null, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.RequestAsync<DeviceAssetVersion>(BaseAddress.Api, HttpMethod.Get, $"/v1/terminal/device_asset_versions/{WebUtility.UrlEncode(id)}", options, requestOptions, cancellationToken);
        }

        /// <summary>
        /// <p>Returns a list of <c>DeviceAssetVersion</c> objects.</p>.
        /// </summary>
        public virtual StripeList<DeviceAssetVersion> List(DeviceAssetVersionListOptions options = null, RequestOptions requestOptions = null)
        {
            return this.Request<StripeList<DeviceAssetVersion>>(BaseAddress.Api, HttpMethod.Get, $"/v1/terminal/device_asset_versions", options, requestOptions);
        }

        /// <summary>
        /// <p>Returns a list of <c>DeviceAssetVersion</c> objects.</p>.
        /// </summary>
        public virtual Task<StripeList<DeviceAssetVersion>> ListAsync(DeviceAssetVersionListOptions options = null, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.RequestAsync<StripeList<DeviceAssetVersion>>(BaseAddress.Api, HttpMethod.Get, $"/v1/terminal/device_asset_versions", options, requestOptions, cancellationToken);
        }

        /// <summary>
        /// <p>Returns a list of <c>DeviceAssetVersion</c> objects.</p>.
        /// </summary>
        public virtual IEnumerable<DeviceAssetVersion> ListAutoPaging(DeviceAssetVersionListOptions options = null, RequestOptions requestOptions = null)
        {
            return this.ListRequestAutoPaging<DeviceAssetVersion>($"/v1/terminal/device_asset_versions", options, requestOptions);
        }

        /// <summary>
        /// <p>Returns a list of <c>DeviceAssetVersion</c> objects.</p>.
        /// </summary>
        public virtual IAsyncEnumerable<DeviceAssetVersion> ListAutoPagingAsync(DeviceAssetVersionListOptions options = null, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.ListRequestAutoPagingAsync<DeviceAssetVersion>($"/v1/terminal/device_asset_versions", options, requestOptions, cancellationToken);
        }

        /// <summary>
        /// <p>Unarchives a <c>DeviceAssetVersion</c> object.</p>.
        /// </summary>
        public virtual DeviceAssetVersion Unarchive(string id, DeviceAssetVersionUnarchiveOptions options = null, RequestOptions requestOptions = null)
        {
            return this.Request<DeviceAssetVersion>(BaseAddress.Api, HttpMethod.Post, $"/v1/terminal/device_asset_versions/{WebUtility.UrlEncode(id)}/unarchive", options, requestOptions);
        }

        /// <summary>
        /// <p>Unarchives a <c>DeviceAssetVersion</c> object.</p>.
        /// </summary>
        public virtual Task<DeviceAssetVersion> UnarchiveAsync(string id, DeviceAssetVersionUnarchiveOptions options = null, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.RequestAsync<DeviceAssetVersion>(BaseAddress.Api, HttpMethod.Post, $"/v1/terminal/device_asset_versions/{WebUtility.UrlEncode(id)}/unarchive", options, requestOptions, cancellationToken);
        }

        /// <summary>
        /// <p>Update a <c>DeviceAssetVersion</c> object.</p>.
        /// </summary>
        public virtual DeviceAssetVersion Update(string id, DeviceAssetVersionUpdateOptions options, RequestOptions requestOptions = null)
        {
            return this.Request<DeviceAssetVersion>(BaseAddress.Api, HttpMethod.Post, $"/v1/terminal/device_asset_versions/{WebUtility.UrlEncode(id)}", options, requestOptions);
        }

        /// <summary>
        /// <p>Update a <c>DeviceAssetVersion</c> object.</p>.
        /// </summary>
        public virtual Task<DeviceAssetVersion> UpdateAsync(string id, DeviceAssetVersionUpdateOptions options, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.RequestAsync<DeviceAssetVersion>(BaseAddress.Api, HttpMethod.Post, $"/v1/terminal/device_asset_versions/{WebUtility.UrlEncode(id)}", options, requestOptions, cancellationToken);
        }
    }
}
