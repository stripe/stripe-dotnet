namespace Stripe
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Net.Http;
    using System.Threading;
    using System.Threading.Tasks;
    using Newtonsoft.Json;
    using Stripe.V2.Core;

    using STJS = System.Text.Json.Serialization;

    /// <summary>
    /// A Stripe client, used to issue requests to Stripe's API and deserialize responses.
    /// </summary>
    public class StripeClient : IStripeClient
    {
        internal static readonly List<string> StripeClientUsage = new List<string> { "stripe_client" };

        private JsonSerializerSettings jsonSerializerSettings;

        // Fields: The beginning of the section generated from our OpenAPI spec
        private V1Services v1;
        private V2Services v2;

        // Fields: The end of the section generated from our OpenAPI spec
        internal StripeClient(ApiRequestor requestor)
        {
            this.Requestor = requestor;
#pragma warning disable CS0618 // Type or member is obsolete
            this.jsonSerializerSettings = StripeConfiguration.DefaultSerializerSettings(requestor);
#pragma warning restore CS0618 // Type or member is obsolete
        }

        /// <summary>Initializes a new instance of the <see cref="StripeClient"/> class.</summary>
        /// <param name="apiKey">The API key used by the client to make requests.</param>
        /// <param name="clientId">The client ID used by the client in OAuth requests.</param>
        /// <param name="httpClient">
        /// The <see cref="IHttpClient"/> client to use. If <c>null</c>, an HTTP client will be
        /// created with default parameters.
        /// </param>
        /// <param name="apiBase">
        /// The base URL for Stripe's API. Defaults to <see cref="DefaultApiBase"/>.
        /// </param>
        /// <param name="connectBase">
        /// The base URL for Stripe's OAuth API. Defaults to <see cref="DefaultConnectBase"/>.
        /// </param>
        /// <param name="filesBase">
        /// The base URL for Stripe's Files API. Defaults to <see cref="DefaultFilesBase"/>.
        /// </param>
        /// <param name="meterEventsBase">
        /// The base URL for Stripe's Meter Events API. Defaults to <see cref="DefaultMeterEventsBase"/>.
        /// </param>
        /// <exception cref="ArgumentNullException">if <c>apiKey</c> is <c>null</c>.</exception>
        /// <exception cref="ArgumentException">
        /// if <c>apiKey</c> is empty or contains whitespace.
        /// </exception>
        public StripeClient(
            string apiKey = null,
            string clientId = null,
            IHttpClient httpClient = null,
            string apiBase = null,
            string connectBase = null,
            string filesBase = null,
            string meterEventsBase = null)
            : this(new StripeClientOptions
            {
                ApiKey = apiKey,
                ClientId = clientId,
                HttpClient = httpClient,
                ApiBase = apiBase,
                ConnectBase = connectBase,
                FilesBase = filesBase,
                MeterEventsBase = meterEventsBase,
            })
        {
        }

        public StripeClient(StripeClientOptions options)
            : this(new LiveApiRequestor(options, StripeClientUsage))
        {
        }

        /// <summary>Default base URL for Stripe's API.</summary>
        public static string DefaultApiBase => "https://api.stripe.com";

        /// <summary>Default base URL for Stripe's OAuth API.</summary>
        public static string DefaultConnectBase => "https://connect.stripe.com";

        /// <summary>Default base URL for Stripe's Files API.</summary>
        public static string DefaultFilesBase => "https://files.stripe.com";

        /// <summary>Default base URL for Stripe's Meter Events API.</summary>
        public static string DefaultMeterEventsBase => "https://meter-events.stripe.com";

        internal ApiRequestor Requestor { get; }

        /// <summary>Gets the base URL for Stripe's API.</summary>
        /// <value>The base URL for Stripe's API.</value>
        public string ApiBase => this.Requestor?.ApiBase;

        /// <summary>Gets the API key used by the client to send requests.</summary>
        /// <value>The API key used by the client to send requests.</value>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public string ApiKey => this.Requestor?.ApiKey;

        /// <summary>Gets the client ID used by the client in OAuth requests.</summary>
        /// <value>The client ID used by the client in OAuth requests.</value>
        public string ClientId => this.Requestor?.ClientId;

        /// <summary>Gets the base URL for Stripe's OAuth API.</summary>
        /// <value>The base URL for Stripe's OAuth API.</value>
        public string ConnectBase => this.Requestor?.ConnectBase;

        /// <summary>Gets the base URL for Stripe's Files API.</summary>
        /// <value>The base URL for Stripe's Files API.</value>
        public string FilesBase => this.Requestor?.FilesBase;

        /// <summary>Gets the base URL for Stripe's Meter Events API.</summary>
        /// <value>The base URL for Stripe's Meter Events API.</value>
        public string MeterEventsBase => this.Requestor?.MeterEventsBase;

        /// <summary>Gets the <see cref="IHttpClient"/> used to send HTTP requests.</summary>
        /// <value>The <see cref="IHttpClient"/> used to send HTTP requests.</value>
        public IHttpClient HttpClient => this.Requestor?.HttpClient;

        // Properties: The beginning of the section generated from our OpenAPI spec
        public virtual V1Services V1 => this.v1 ??= new V1Services(this.Requestor);

        public virtual V2Services V2 => this.v2 ??= new V2Services(this.Requestor);

        // Properties: The end of the section generated from our OpenAPI spec

        /// <summary>Deserializes a JSON string into a Stripe object.</summary>
        /// <typeparam name="T">The type of the Stripe object to deserialize to.</typeparam>
        /// <param name="response">The HTTP response as a StripeResponse.</param>
        /// <returns>The deserialized Stripe object from the JSON string.</returns>
        public T Deserialize<T>(string response)
            where T : IStripeEntity
        {
            return StripeEntity.FromJson<T>(response);
        }

        /// <summary>Sends a request to Stripe's API as an asynchronous operation.</summary>
        /// <typeparam name="T">Type of the Stripe entity returned by the API.</typeparam>
        /// <param name="method">The HTTP method.</param>
        /// <param name="path">The path of the request.</param>
        /// <param name="options">The parameters of the request.</param>
        /// <param name="requestOptions">The special modifiers of the request.</param>
        /// <param name="cancellationToken">The cancellation token to cancel operation.</param>
        /// <returns>The task object representing the asynchronous operation.</returns>
        /// <exception cref="StripeException">Thrown if the request fails.</exception>
        public async Task<T> RequestAsync<T>(
            HttpMethod method,
            string path,
            BaseOptions options,
            RequestOptions requestOptions,
            CancellationToken cancellationToken = default)
            where T : IStripeEntity
        {
            return await this.Requestor.RequestAsync<T>(BaseAddress.Api, method, path, options, requestOptions, cancellationToken).ConfigureAwait(false);
        }

        /// <inheritdoc/>
        public async Task<Stream> RequestStreamingAsync(
            HttpMethod method,
            string path,
            BaseOptions options,
            RequestOptions requestOptions,
            CancellationToken cancellationToken = default)
        {
            return await this.Requestor.RequestStreamingAsync(BaseAddress.Api, method, path, options, requestOptions, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>Sends a request to Stripe's API as a synchronous operation.</summary>
        /// <param name="method">The HTTP method.</param>
        /// <param name="path">The path of the request.</param>
        /// <param name="content">The body of the request.</param>
        /// <param name="requestOptions">The special modifiers of the request.</param>
        /// <returns>The response as a StripeResponse.</returns>
        /// <exception cref="StripeException">Thrown if the request fails.</exception>
        public StripeResponse RawRequest(
            HttpMethod method,
            string path,
            string content = null,
            RawRequestOptions requestOptions = null)
        {
            return this.Requestor.RawRequest(method, path, content, requestOptions);
        }

        /// <summary>Sends a request to Stripe's API as an asynchronous operation.</summary>
        /// <param name="method">The HTTP method.</param>
        /// <param name="path">The path of the request.</param>
        /// <param name="content">The body of the request.</param>
        /// <param name="requestOptions">The special modifiers of the request.</param>
        /// <param name="cancellationToken">The cancellation token to cancel operation.</param>
        /// <returns>The task object representing the asynchronous operation.</returns>
        /// <exception cref="StripeException">Thrown if the request fails.</exception>
        public async Task<StripeResponse> RawRequestAsync(
            HttpMethod method,
            string path,
            string content = null,
            RawRequestOptions requestOptions = null,
            CancellationToken cancellationToken = default)
        {
            return await this.Requestor.RawRequestAsync(method, path, content, requestOptions, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Constructs a <see href="https://docs.stripe.com/event-destinations#thin-payload">thin event notification</see>
        /// from an incoming webhook after verifying its authenticity. To work with a webhook that
        /// has already been verified (i.e. one from a cloud provider, an asynchronous queue, or
        /// during testing), see <see cref="ParseEventNotificationWithoutVerification"/>.
        /// </summary>
        /// <param name="json">The JSON string to parse.</param>
        /// <param name="stripeSignatureHeader">
        /// The value of the <c>Stripe-Signature</c> header from the webhook request.
        /// </param>
        /// <param name="secret">The webhook endpoint's signing secret.</param>
        /// <param name="tolerance">The time tolerance, in seconds (default 300).</param>
        /// <returns>The deserialized <see cref="EventNotification"/>.</returns>
        /// <exception cref="StripeException">
        /// Thrown if the signature verification fails for any reason, of if the API version of the
        /// event doesn't match Stripe.net's default API version.
        /// </exception>
        public EventNotification ParseEventNotification(
            string json,
            string stripeSignatureHeader,
            string secret,
            long tolerance = EventUtility.DefaultTimeTolerance)
        {
            EventUtility.ValidateSignature(json, stripeSignatureHeader, secret, tolerance, DateTimeOffset.UtcNow.ToUnixTimeSeconds());
            return this.BuildEventNotification(json);
        }

        /// <summary>
        /// Constructs a <see href="https://docs.stripe.com/event-destinations#thin-payload">thin event notification</see>
        /// from an incoming webhook without first verifying its authenticity. Should be used after
        /// calling <see cref="EventUtility.ValidateSignature(string, string, string, long)"/> or with input from a trusted source
        /// (such as <see href="https://docs.stripe.com/event-destinations/eventbridge">AWS EventBridge</see>,
        /// or <see href="https://docs.stripe.com/event-destinations/eventgrid">Azure Event Grid</see>
        /// payload). Or, to verify &amp; parse in a single call, use
        /// <see cref="ParseEventNotification"/> instead.
        /// </summary>
        public EventNotification ParseEventNotificationWithoutVerification(string json)
        {
            var inner = EventUtility.MaybeExtractFromCloudProviderEnvelope(json);
            return this.BuildEventNotification(inner);
        }

        private EventNotification BuildEventNotification(string json)
        {
            using (var doc = System.Text.Json.JsonDocument.Parse(json))
            {
                return this.BuildEventNotification(doc.RootElement, json);
            }
        }

        private EventNotification BuildEventNotification(System.Text.Json.JsonElement element, string json = null)
        {
            if (element.TryGetProperty("object", out var objectProp))
            {
                var objectValue = objectProp.GetString();
                if (objectValue == "event")
                {
                    throw new ArgumentException(
                        "You passed a webhook payload to a function that expects a thin event notification. Use the corresponding ConstructEvent method instead.");
                }

                if (objectValue != "v2.core.event")
                {
                    throw new ArgumentException(
                        $"Unexpected object type '{objectValue}'. Expected 'v2.core.event' for an event notification.");
                }
            }

            return EventNotification.FromJson(json ?? element.GetRawText(), this);
        }

        /// <summary>
        /// Create a new StripeEventNotificationHandler bound to this StripeClient.
        /// </summary>
        /// <param name="webhookSecret">The secret for this event destination, e.g. "wh_sec_...".</param>
        /// <param name="fallbackCallback">The function to call when handing an event for whom there's no callback registered.</param>
        /// <returns></returns>
        public StripeEventNotificationHandler NotificationHandler(string webhookSecret, Action<object, StripeUnhandledEventNotificationEventArgs> fallbackCallback)
        {
            return new StripeEventNotificationHandler(this, webhookSecret, fallbackCallback);
        }

        /// <summary>
        /// Creates a handler that processes events without webhook signature verification.
        /// Intended for pre-authenticated channels like AWS EventBridge or Azure Event Grid.
        /// </summary>
        /// <param name="fallbackCallback">The function to call when handing an event for whom there's no callback registered.</param>
        public StripeEventNotificationHandlerWithoutVerification NotificationHandlerWithoutVerification(Action<object, StripeUnhandledEventNotificationEventArgs> fallbackCallback)
        {
            return StripeEventNotificationHandler.WithoutVerification(this, fallbackCallback);
        }

        /// <summary>
        /// Returns a new <see cref="StripeClient"/> with the same configuration as this one, but
        /// scoped to the given <see cref="StripeContext"/>. The returned client's Stripe-Account
        /// is cleared, since <paramref name="context"/> carries its own account scoping. A
        /// <c>null</c> context yields a client that sends neither Stripe-Account nor
        /// Stripe-Context. Useful when handling event notifications, where each event may carry
        /// its own context.
        /// </summary>
        /// <param name="context">The StripeContext to scope the new client to.</param>
        /// <returns>A new StripeClient scoped to <paramref name="context"/>.</returns>
        /// <exception cref="InvalidOperationException">
        /// Thrown if this client's requestor is not a <see cref="LiveApiRequestor"/>.
        /// </exception>
        public StripeClient WithStripeContext(StripeContext context)
        {
            if (!(this.Requestor is LiveApiRequestor requestor))
            {
                throw new InvalidOperationException("WithStripeContext requires a StripeClient with a LiveApiRequestor.");
            }

            return new StripeClient(requestor.WithStripeContext(context));
        }

        internal JsonSerializerSettings GetJsonSerializationSettings()
        {
            return this.jsonSerializerSettings;
        }
    }
}
