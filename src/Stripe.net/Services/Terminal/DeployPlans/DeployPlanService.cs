// File generated from our OpenAPI spec
namespace Stripe.Terminal
{
    using System;
    using System.Collections.Generic;
    using System.Net;
    using System.Net.Http;
    using System.Threading;
    using System.Threading.Tasks;

    public class DeployPlanService : Service,
        ICreatable<DeployPlan, DeployPlanCreateOptions>,
        IListable<DeployPlan, DeployPlanListOptions>,
        IRetrievable<DeployPlan, DeployPlanGetOptions>
    {
        public DeployPlanService()
        {
        }

        internal DeployPlanService(ApiRequestor requestor)
            : base(requestor)
        {
        }

        public DeployPlanService(IStripeClient client)
            : base(client)
        {
        }

        /// <summary>
        /// <p>Moving <c>DeployPlan</c> to activated state.</p>.
        /// </summary>
        public virtual DeployPlan Activate(string id, DeployPlanActivateOptions options = null, RequestOptions requestOptions = null)
        {
            return this.Request<DeployPlan>(BaseAddress.Api, HttpMethod.Post, $"/v1/terminal/deploy_plans/{WebUtility.UrlEncode(id)}/activate", options, requestOptions);
        }

        /// <summary>
        /// <p>Moving <c>DeployPlan</c> to activated state.</p>.
        /// </summary>
        public virtual Task<DeployPlan> ActivateAsync(string id, DeployPlanActivateOptions options = null, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.RequestAsync<DeployPlan>(BaseAddress.Api, HttpMethod.Post, $"/v1/terminal/deploy_plans/{WebUtility.UrlEncode(id)}/activate", options, requestOptions, cancellationToken);
        }

        /// <summary>
        /// <p>Advancing progress <c>DeployPlan</c> object to next rollout stage.</p>.
        /// </summary>
        public virtual DeployPlan Advance(string id, DeployPlanAdvanceOptions options = null, RequestOptions requestOptions = null)
        {
            return this.Request<DeployPlan>(BaseAddress.Api, HttpMethod.Post, $"/v1/terminal/deploy_plans/{WebUtility.UrlEncode(id)}/advance", options, requestOptions);
        }

        /// <summary>
        /// <p>Advancing progress <c>DeployPlan</c> object to next rollout stage.</p>.
        /// </summary>
        public virtual Task<DeployPlan> AdvanceAsync(string id, DeployPlanAdvanceOptions options = null, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.RequestAsync<DeployPlan>(BaseAddress.Api, HttpMethod.Post, $"/v1/terminal/deploy_plans/{WebUtility.UrlEncode(id)}/advance", options, requestOptions, cancellationToken);
        }

        /// <summary>
        /// <p>Creates a new <c>DeployPlan</c> object.</p>.
        /// </summary>
        public virtual DeployPlan Create(DeployPlanCreateOptions options, RequestOptions requestOptions = null)
        {
            return this.Request<DeployPlan>(BaseAddress.Api, HttpMethod.Post, $"/v1/terminal/deploy_plans", options, requestOptions);
        }

        /// <summary>
        /// <p>Creates a new <c>DeployPlan</c> object.</p>.
        /// </summary>
        public virtual Task<DeployPlan> CreateAsync(DeployPlanCreateOptions options, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.RequestAsync<DeployPlan>(BaseAddress.Api, HttpMethod.Post, $"/v1/terminal/deploy_plans", options, requestOptions, cancellationToken);
        }

        /// <summary>
        /// <p>Retrieve a <c>DeployPlan</c> object.</p>.
        /// </summary>
        public virtual DeployPlan Get(string id, DeployPlanGetOptions options = null, RequestOptions requestOptions = null)
        {
            return this.Request<DeployPlan>(BaseAddress.Api, HttpMethod.Get, $"/v1/terminal/deploy_plans/{WebUtility.UrlEncode(id)}", options, requestOptions);
        }

        /// <summary>
        /// <p>Retrieve a <c>DeployPlan</c> object.</p>.
        /// </summary>
        public virtual Task<DeployPlan> GetAsync(string id, DeployPlanGetOptions options = null, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.RequestAsync<DeployPlan>(BaseAddress.Api, HttpMethod.Get, $"/v1/terminal/deploy_plans/{WebUtility.UrlEncode(id)}", options, requestOptions, cancellationToken);
        }

        /// <summary>
        /// <p>Returns a list of <c>DeployPlan</c> objects.</p>.
        /// </summary>
        public virtual StripeList<DeployPlan> List(DeployPlanListOptions options = null, RequestOptions requestOptions = null)
        {
            return this.Request<StripeList<DeployPlan>>(BaseAddress.Api, HttpMethod.Get, $"/v1/terminal/deploy_plans", options, requestOptions);
        }

        /// <summary>
        /// <p>Returns a list of <c>DeployPlan</c> objects.</p>.
        /// </summary>
        public virtual Task<StripeList<DeployPlan>> ListAsync(DeployPlanListOptions options = null, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.RequestAsync<StripeList<DeployPlan>>(BaseAddress.Api, HttpMethod.Get, $"/v1/terminal/deploy_plans", options, requestOptions, cancellationToken);
        }

        /// <summary>
        /// <p>Returns a list of <c>DeployPlan</c> objects.</p>.
        /// </summary>
        public virtual IEnumerable<DeployPlan> ListAutoPaging(DeployPlanListOptions options = null, RequestOptions requestOptions = null)
        {
            return this.ListRequestAutoPaging<DeployPlan>($"/v1/terminal/deploy_plans", options, requestOptions);
        }

        /// <summary>
        /// <p>Returns a list of <c>DeployPlan</c> objects.</p>.
        /// </summary>
        public virtual IAsyncEnumerable<DeployPlan> ListAutoPagingAsync(DeployPlanListOptions options = null, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.ListRequestAutoPagingAsync<DeployPlan>($"/v1/terminal/deploy_plans", options, requestOptions, cancellationToken);
        }

        /// <summary>
        /// <p>Moving <c>DeployPlan</c> to paused state.</p>.
        /// </summary>
        public virtual DeployPlan Pause(string id, DeployPlanPauseOptions options = null, RequestOptions requestOptions = null)
        {
            return this.Request<DeployPlan>(BaseAddress.Api, HttpMethod.Post, $"/v1/terminal/deploy_plans/{WebUtility.UrlEncode(id)}/pause", options, requestOptions);
        }

        /// <summary>
        /// <p>Moving <c>DeployPlan</c> to paused state.</p>.
        /// </summary>
        public virtual Task<DeployPlan> PauseAsync(string id, DeployPlanPauseOptions options = null, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.RequestAsync<DeployPlan>(BaseAddress.Api, HttpMethod.Post, $"/v1/terminal/deploy_plans/{WebUtility.UrlEncode(id)}/pause", options, requestOptions, cancellationToken);
        }
    }
}
