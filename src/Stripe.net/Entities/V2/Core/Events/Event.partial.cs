namespace Stripe.V2.Core
{
    using System;
    using System.Collections.Generic;
    using System.Net.Http;
    using System.Threading;
    using System.Threading.Tasks;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    /// <summary>
    /// Manually-maintained convenience methods added to V2 Events.
    /// </summary>
    [JsonConverter(typeof(V2EventConverter))]
    [STJS.JsonConverter(typeof(STJV2EventConverter))]
    public partial class Event : StripeEntity<Event>, IHasId, IHasObject
    {
        internal static readonly List<string> PullEventUsage = new List<string> { "pull_event" };

        /// <summary>
        /// Used for .FetchObject and .FetchData helpers.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]

        internal ApiRequestor Requestor { get; set; }

        [JsonIgnore]
        [STJS.JsonIgnore]
        internal string RequestApiKey { get; set; }

        /// <summary>
        /// Makes an API request to fetch the object associated with this event.
        /// </summary>
        /// <typeparam name="T">The type of the object to fetch.</typeparam>
        protected virtual T FetchRelatedObject<T>(EventRelatedObject relatedObject)
            where T : IStripeEntity
        {
            return this.FetchRelatedObject<T>(relatedObject?.Url);
        }

        /// <summary>
        /// Makes an API request to fetch the object associated with this event.
        /// </summary>
        /// <typeparam name="T">The type of the object to fetch.</typeparam>
        protected virtual Task<T> FetchRelatedObjectAsync<T>(EventRelatedObject relatedObject, CancellationToken cancellationToken = default)
            where T : IStripeEntity
        {
            return this.FetchRelatedObjectAsync<T>(relatedObject?.Url, cancellationToken);
        }

        /// <summary>
        /// Makes an API request to fetch the object associated with this event.
        /// </summary>
        /// <typeparam name="T">The type of the object to fetch.</typeparam>
        protected virtual T FetchRelatedObject<T>(EventRelatedSingletonObject relatedObject)
            where T : IStripeEntity
        {
            return this.FetchRelatedObject<T>(relatedObject?.Url);
        }

        /// <summary>
        /// Makes an API request to fetch the object associated with this event.
        /// </summary>
        /// <typeparam name="T">The type of the object to fetch.</typeparam>
        protected virtual Task<T> FetchRelatedObjectAsync<T>(EventRelatedSingletonObject relatedObject, CancellationToken cancellationToken = default)
            where T : IStripeEntity
        {
            return this.FetchRelatedObjectAsync<T>(relatedObject?.Url, cancellationToken);
        }

        private T FetchRelatedObject<T>(string url)
            where T : IStripeEntity
        {
            Task<T> objectTask = this.FetchRelatedObjectAsync<T>(url, default);
            if (objectTask == null)
            {
                return default(T);
            }

            return objectTask.ConfigureAwait(false).GetAwaiter().GetResult();
        }

        private Task<T> FetchRelatedObjectAsync<T>(string url, CancellationToken cancellationToken)
            where T : IStripeEntity
        {
            if (url == null)
            {
                return null;
            }

            RequestOptions opts = new RequestOptions
            {
                ApiKey = this.RequestApiKey,
                StripeRequestTrigger = $"event={this.Id}",
            };
            if (this.Context != null)
            {
                opts.StripeContext = this.Context;
            }

            return this.Requestor.RequestAsync<T>(
                    BaseAddress.Api,
                    HttpMethod.Get,
                    url,
                    null,
                    opts,
                    cancellationToken: cancellationToken);
        }
    }
}
