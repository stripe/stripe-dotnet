// File generated from our OpenAPI spec
namespace Stripe
{
    using System;
    using System.Net;
    using System.Net.Http;
    using System.Threading;
    using System.Threading.Tasks;

    public class PricingExperimentService : Service,
        IRetrievable<PricingExperiment, PricingExperimentGetOptions>
    {
        public PricingExperimentService()
        {
        }

        internal PricingExperimentService(ApiRequestor requestor)
            : base(requestor)
        {
        }

        public PricingExperimentService(IStripeClient client)
            : base(client)
        {
        }

        /// <summary>
        /// <p>Retrieves a pricing experiment, including its status, end time, and variants.</p>.
        /// </summary>
        public virtual PricingExperiment Get(string id, PricingExperimentGetOptions options = null, RequestOptions requestOptions = null)
        {
            return this.Request<PricingExperiment>(BaseAddress.Api, HttpMethod.Get, $"/v1/pricing_experiments/{WebUtility.UrlEncode(id)}", options, requestOptions);
        }

        /// <summary>
        /// <p>Retrieves a pricing experiment, including its status, end time, and variants.</p>.
        /// </summary>
        public virtual Task<PricingExperiment> GetAsync(string id, PricingExperimentGetOptions options = null, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.RequestAsync<PricingExperiment>(BaseAddress.Api, HttpMethod.Get, $"/v1/pricing_experiments/{WebUtility.UrlEncode(id)}", options, requestOptions, cancellationToken);
        }

        /// <summary>
        /// <p>Resolves a visitor’s assignment for a pricing experiment and returns the Price to
        /// show. The first qualified resolution records the visitor’s exposure, and repeat calls
        /// with the same visitor return the same assignment until the experiment ends.</p>.
        /// </summary>
        public virtual PricingExperimentAssignment Resolve(string id, PricingExperimentResolveOptions options = null, RequestOptions requestOptions = null)
        {
            return this.Request<PricingExperimentAssignment>(BaseAddress.Api, HttpMethod.Post, $"/v1/pricing_experiments/{WebUtility.UrlEncode(id)}/resolve", options, requestOptions);
        }

        /// <summary>
        /// <p>Resolves a visitor’s assignment for a pricing experiment and returns the Price to
        /// show. The first qualified resolution records the visitor’s exposure, and repeat calls
        /// with the same visitor return the same assignment until the experiment ends.</p>.
        /// </summary>
        public virtual Task<PricingExperimentAssignment> ResolveAsync(string id, PricingExperimentResolveOptions options = null, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.RequestAsync<PricingExperimentAssignment>(BaseAddress.Api, HttpMethod.Post, $"/v1/pricing_experiments/{WebUtility.UrlEncode(id)}/resolve", options, requestOptions, cancellationToken);
        }
    }
}
