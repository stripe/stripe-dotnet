// File generated from our OpenAPI spec
namespace Stripe.Terminal
{
    using System;
    using System.Collections.Generic;
    using System.Net;
    using System.Net.Http;
    using System.Threading;
    using System.Threading.Tasks;

    public class DeviceDeployGroupService : Service,
        ICreatable<DeviceDeployGroup, DeviceDeployGroupCreateOptions>,
        IDeletable<DeviceDeployGroup, DeviceDeployGroupDeleteOptions>,
        IListable<DeviceDeployGroup, DeviceDeployGroupListOptions>,
        IRetrievable<DeviceDeployGroup, DeviceDeployGroupGetOptions>,
        IUpdatable<DeviceDeployGroup, DeviceDeployGroupUpdateOptions>
    {
        public DeviceDeployGroupService()
        {
        }

        internal DeviceDeployGroupService(ApiRequestor requestor)
            : base(requestor)
        {
        }

        public DeviceDeployGroupService(IStripeClient client)
            : base(client)
        {
        }

        /// <summary>
        /// <p>Creates a new <c>DeviceDeployGroup</c> object.</p>.
        /// </summary>
        public virtual DeviceDeployGroup Create(DeviceDeployGroupCreateOptions options, RequestOptions requestOptions = null)
        {
            return this.Request<DeviceDeployGroup>(BaseAddress.Api, HttpMethod.Post, $"/v1/terminal/device_deploy_groups", options, requestOptions);
        }

        /// <summary>
        /// <p>Creates a new <c>DeviceDeployGroup</c> object.</p>.
        /// </summary>
        public virtual Task<DeviceDeployGroup> CreateAsync(DeviceDeployGroupCreateOptions options, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.RequestAsync<DeviceDeployGroup>(BaseAddress.Api, HttpMethod.Post, $"/v1/terminal/device_deploy_groups", options, requestOptions, cancellationToken);
        }

        /// <summary>
        /// <p>Deletes a <c>DeviceDeployGroup</c> object. Remove all location assignments from the
        /// deploy group before deleting it.</p>.
        /// </summary>
        public virtual DeviceDeployGroup Delete(string id, DeviceDeployGroupDeleteOptions options = null, RequestOptions requestOptions = null)
        {
            return this.Request<DeviceDeployGroup>(BaseAddress.Api, HttpMethod.Delete, $"/v1/terminal/device_deploy_groups/{WebUtility.UrlEncode(id)}", options, requestOptions);
        }

        /// <summary>
        /// <p>Deletes a <c>DeviceDeployGroup</c> object. Remove all location assignments from the
        /// deploy group before deleting it.</p>.
        /// </summary>
        public virtual Task<DeviceDeployGroup> DeleteAsync(string id, DeviceDeployGroupDeleteOptions options = null, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.RequestAsync<DeviceDeployGroup>(BaseAddress.Api, HttpMethod.Delete, $"/v1/terminal/device_deploy_groups/{WebUtility.UrlEncode(id)}", options, requestOptions, cancellationToken);
        }

        /// <summary>
        /// <p>Retrieves a <c>DeviceDeployGroup</c> object.</p>.
        /// </summary>
        public virtual DeviceDeployGroup Get(string id, DeviceDeployGroupGetOptions options = null, RequestOptions requestOptions = null)
        {
            return this.Request<DeviceDeployGroup>(BaseAddress.Api, HttpMethod.Get, $"/v1/terminal/device_deploy_groups/{WebUtility.UrlEncode(id)}", options, requestOptions);
        }

        /// <summary>
        /// <p>Retrieves a <c>DeviceDeployGroup</c> object.</p>.
        /// </summary>
        public virtual Task<DeviceDeployGroup> GetAsync(string id, DeviceDeployGroupGetOptions options = null, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.RequestAsync<DeviceDeployGroup>(BaseAddress.Api, HttpMethod.Get, $"/v1/terminal/device_deploy_groups/{WebUtility.UrlEncode(id)}", options, requestOptions, cancellationToken);
        }

        /// <summary>
        /// <p>Returns a list of <c>DeviceDeployGroup</c> objects.</p>.
        /// </summary>
        public virtual StripeList<DeviceDeployGroup> List(DeviceDeployGroupListOptions options = null, RequestOptions requestOptions = null)
        {
            return this.Request<StripeList<DeviceDeployGroup>>(BaseAddress.Api, HttpMethod.Get, $"/v1/terminal/device_deploy_groups", options, requestOptions);
        }

        /// <summary>
        /// <p>Returns a list of <c>DeviceDeployGroup</c> objects.</p>.
        /// </summary>
        public virtual Task<StripeList<DeviceDeployGroup>> ListAsync(DeviceDeployGroupListOptions options = null, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.RequestAsync<StripeList<DeviceDeployGroup>>(BaseAddress.Api, HttpMethod.Get, $"/v1/terminal/device_deploy_groups", options, requestOptions, cancellationToken);
        }

        /// <summary>
        /// <p>Returns a list of <c>DeviceDeployGroup</c> objects.</p>.
        /// </summary>
        public virtual IEnumerable<DeviceDeployGroup> ListAutoPaging(DeviceDeployGroupListOptions options = null, RequestOptions requestOptions = null)
        {
            return this.ListRequestAutoPaging<DeviceDeployGroup>($"/v1/terminal/device_deploy_groups", options, requestOptions);
        }

        /// <summary>
        /// <p>Returns a list of <c>DeviceDeployGroup</c> objects.</p>.
        /// </summary>
        public virtual IAsyncEnumerable<DeviceDeployGroup> ListAutoPagingAsync(DeviceDeployGroupListOptions options = null, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.ListRequestAutoPagingAsync<DeviceDeployGroup>($"/v1/terminal/device_deploy_groups", options, requestOptions, cancellationToken);
        }

        /// <summary>
        /// <p>Updates a new <c>DeviceDeployGroup</c> object.</p>.
        /// </summary>
        public virtual DeviceDeployGroup Update(string id, DeviceDeployGroupUpdateOptions options, RequestOptions requestOptions = null)
        {
            return this.Request<DeviceDeployGroup>(BaseAddress.Api, HttpMethod.Post, $"/v1/terminal/device_deploy_groups/{WebUtility.UrlEncode(id)}", options, requestOptions);
        }

        /// <summary>
        /// <p>Updates a new <c>DeviceDeployGroup</c> object.</p>.
        /// </summary>
        public virtual Task<DeviceDeployGroup> UpdateAsync(string id, DeviceDeployGroupUpdateOptions options, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.RequestAsync<DeviceDeployGroup>(BaseAddress.Api, HttpMethod.Post, $"/v1/terminal/device_deploy_groups/{WebUtility.UrlEncode(id)}", options, requestOptions, cancellationToken);
        }
    }
}
