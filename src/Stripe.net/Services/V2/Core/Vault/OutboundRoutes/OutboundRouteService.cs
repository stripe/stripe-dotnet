// File generated from our OpenAPI spec
namespace Stripe.V2.Core.Vault
{
    using System;
    using System.Collections.Generic;
    using System.Net;
    using System.Net.Http;
    using System.Threading;
    using System.Threading.Tasks;

    public class OutboundRouteService : Service
    {
        internal OutboundRouteService(ApiRequestor requestor)
            : base(requestor)
        {
        }

        internal OutboundRouteService(IStripeClient client)
            : base(client)
        {
        }

        /// <summary>
        /// Creates an outbound route.
        /// </summary>
        public virtual OutboundRoute Create(OutboundRouteCreateOptions options, RequestOptions requestOptions = null)
        {
            return this.Request<OutboundRoute>(BaseAddress.Api, HttpMethod.Post, $"/v2/core/vault/outbound_routes", options, requestOptions);
        }

        /// <summary>
        /// Creates an outbound route.
        /// </summary>
        public virtual Task<OutboundRoute> CreateAsync(OutboundRouteCreateOptions options, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.RequestAsync<OutboundRoute>(BaseAddress.Api, HttpMethod.Post, $"/v2/core/vault/outbound_routes", options, requestOptions, cancellationToken);
        }

        /// <summary>
        /// Deletes an outbound route.
        /// </summary>
        public virtual V2.DeletedObject Delete(string id, OutboundRouteDeleteOptions options = null, RequestOptions requestOptions = null)
        {
            return this.Request<V2.DeletedObject>(BaseAddress.Api, HttpMethod.Delete, $"/v2/core/vault/outbound_routes/{WebUtility.UrlEncode(id)}", options, requestOptions);
        }

        /// <summary>
        /// Deletes an outbound route.
        /// </summary>
        public virtual Task<V2.DeletedObject> DeleteAsync(string id, OutboundRouteDeleteOptions options = null, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.RequestAsync<V2.DeletedObject>(BaseAddress.Api, HttpMethod.Delete, $"/v2/core/vault/outbound_routes/{WebUtility.UrlEncode(id)}", options, requestOptions, cancellationToken);
        }

        /// <summary>
        /// Retrieves an outbound route by its resource ID.
        /// </summary>
        public virtual OutboundRoute Get(string id, OutboundRouteGetOptions options = null, RequestOptions requestOptions = null)
        {
            return this.Request<OutboundRoute>(BaseAddress.Api, HttpMethod.Get, $"/v2/core/vault/outbound_routes/{WebUtility.UrlEncode(id)}", options, requestOptions);
        }

        /// <summary>
        /// Retrieves an outbound route by its resource ID.
        /// </summary>
        public virtual Task<OutboundRoute> GetAsync(string id, OutboundRouteGetOptions options = null, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.RequestAsync<OutboundRoute>(BaseAddress.Api, HttpMethod.Get, $"/v2/core/vault/outbound_routes/{WebUtility.UrlEncode(id)}", options, requestOptions, cancellationToken);
        }

        /// <summary>
        /// Lists a page of the account's outbound routes.
        /// </summary>
        public virtual V2.StripeList<OutboundRoute> List(OutboundRouteListOptions options = null, RequestOptions requestOptions = null)
        {
            return this.Request<V2.StripeList<OutboundRoute>>(BaseAddress.Api, HttpMethod.Get, $"/v2/core/vault/outbound_routes", options, requestOptions);
        }

        /// <summary>
        /// Lists a page of the account's outbound routes.
        /// </summary>
        public virtual Task<V2.StripeList<OutboundRoute>> ListAsync(OutboundRouteListOptions options = null, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.RequestAsync<V2.StripeList<OutboundRoute>>(BaseAddress.Api, HttpMethod.Get, $"/v2/core/vault/outbound_routes", options, requestOptions, cancellationToken);
        }

        /// <summary>
        /// Lists a page of the account's outbound routes.
        /// </summary>
        public virtual IEnumerable<OutboundRoute> ListAutoPaging(OutboundRouteListOptions options = null, RequestOptions requestOptions = null)
        {
            return this.ListRequestAutoPaging<OutboundRoute>($"/v2/core/vault/outbound_routes", options, requestOptions);
        }

        /// <summary>
        /// Lists a page of the account's outbound routes.
        /// </summary>
        public virtual IAsyncEnumerable<OutboundRoute> ListAutoPagingAsync(OutboundRouteListOptions options = null, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.ListRequestAutoPagingAsync<OutboundRoute>($"/v2/core/vault/outbound_routes", options, requestOptions, cancellationToken);
        }

        /// <summary>
        /// Updates an outbound route. Omitted fields remain unchanged.
        /// </summary>
        public virtual OutboundRoute Update(string id, OutboundRouteUpdateOptions options, RequestOptions requestOptions = null)
        {
            return this.Request<OutboundRoute>(BaseAddress.Api, HttpMethod.Post, $"/v2/core/vault/outbound_routes/{WebUtility.UrlEncode(id)}", options, requestOptions);
        }

        /// <summary>
        /// Updates an outbound route. Omitted fields remain unchanged.
        /// </summary>
        public virtual Task<OutboundRoute> UpdateAsync(string id, OutboundRouteUpdateOptions options, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.RequestAsync<OutboundRoute>(BaseAddress.Api, HttpMethod.Post, $"/v2/core/vault/outbound_routes/{WebUtility.UrlEncode(id)}", options, requestOptions, cancellationToken);
        }
    }
}
