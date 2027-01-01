// File generated from our OpenAPI spec
namespace Stripe.Checkout
{
    using System;
    using System.Collections.Generic;
    using System.Net;
    using System.Net.Http;
    using System.Threading;
    using System.Threading.Tasks;

    public class SessionLineItemService : Service,
        INestedListable<LineItem, SessionLineItemListOptions>
    {
        public SessionLineItemService()
        {
        }

        internal SessionLineItemService(ApiRequestor requestor)
            : base(requestor)
        {
        }

        public SessionLineItemService(IStripeClient client)
            : base(client)
        {
        }

        /// <summary>
        /// <p>When retrieving a Checkout Session, expanding <c>line_items</c> includes only the
        /// first 10 items. Check <c>has_more</c> and use this endpoint to retrieve the remaining
        /// items with pagination.</p>.
        /// </summary>
        public virtual StripeList<LineItem> List(string parentId, SessionLineItemListOptions options = null, RequestOptions requestOptions = null)
        {
            return this.Request<StripeList<LineItem>>(BaseAddress.Api, HttpMethod.Get, $"/v1/checkout/sessions/{WebUtility.UrlEncode(parentId)}/line_items", options, requestOptions);
        }

        /// <summary>
        /// <p>When retrieving a Checkout Session, expanding <c>line_items</c> includes only the
        /// first 10 items. Check <c>has_more</c> and use this endpoint to retrieve the remaining
        /// items with pagination.</p>.
        /// </summary>
        public virtual Task<StripeList<LineItem>> ListAsync(string parentId, SessionLineItemListOptions options = null, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.RequestAsync<StripeList<LineItem>>(BaseAddress.Api, HttpMethod.Get, $"/v1/checkout/sessions/{WebUtility.UrlEncode(parentId)}/line_items", options, requestOptions, cancellationToken);
        }

        /// <summary>
        /// <p>When retrieving a Checkout Session, expanding <c>line_items</c> includes only the
        /// first 10 items. Check <c>has_more</c> and use this endpoint to retrieve the remaining
        /// items with pagination.</p>.
        /// </summary>
        public virtual IEnumerable<LineItem> ListAutoPaging(string parentId, SessionLineItemListOptions options = null, RequestOptions requestOptions = null)
        {
            return this.ListRequestAutoPaging<LineItem>($"/v1/checkout/sessions/{WebUtility.UrlEncode(parentId)}/line_items", options, requestOptions);
        }

        /// <summary>
        /// <p>When retrieving a Checkout Session, expanding <c>line_items</c> includes only the
        /// first 10 items. Check <c>has_more</c> and use this endpoint to retrieve the remaining
        /// items with pagination.</p>.
        /// </summary>
        public virtual IAsyncEnumerable<LineItem> ListAutoPagingAsync(string parentId, SessionLineItemListOptions options = null, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.ListRequestAutoPagingAsync<LineItem>($"/v1/checkout/sessions/{WebUtility.UrlEncode(parentId)}/line_items", options, requestOptions, cancellationToken);
        }
    }
}
