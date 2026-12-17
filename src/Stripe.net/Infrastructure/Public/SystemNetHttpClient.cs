namespace Stripe
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.IO;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Net.Http.Headers;
    using System.Text;
    using System.Threading;
    using System.Threading.Tasks;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;

    /// <summary>
    /// Standard client to make requests to Stripe's API, using
    /// <see cref="System.Net.Http.HttpClient"/> to send HTTP requests. It can gather telemetry
    /// about request latency (via <see cref="RequestTelemetry"/>) and automatically retry failed
    /// requests when it's safe to do so.
    /// </summary>
    public class SystemNetHttpClient : IHttpClient
    {
        /// <summary>Default maximum number of retries made by the client.</summary>
        public const int DefaultMaxNumberRetries = 2;

        private const string StripeNetTargetFramework =
#if NET8_0
            "net8.0"
#elif NET9_0
            "net9.0"
#elif NET10_0
            "net10.0"
#elif NETCOREAPP3_1
            "netcoreapp3.1"
#elif NETSTANDARD2_0
            "netstandard2.0"
#elif NET462
            "net462"
#else
#warning "Unknown target framework"
            "unknown"
#endif
        ;

        private static readonly Lazy<System.Net.Http.HttpClient> LazyDefaultHttpClient
            = new Lazy<System.Net.Http.HttpClient>(BuildDefaultSystemNetHttpClient);

        private readonly System.Net.Http.HttpClient httpClient;

        private readonly AppInfo appInfo;

        private readonly RequestTelemetry requestTelemetry = new RequestTelemetry();

        private readonly object randLock = new object();

        private readonly Random rand = new Random();

        private string stripeClientUserAgentString;

        internal static readonly (string EnvVar, string Slug)[] AIAgents = new (string EnvVar, string Slug)[]
        {
            // The beginning of the section generated from our OpenAPI spec
            ("ANTIGRAVITY_CLI_ALIAS", "antigravity"),
            ("CLAUDECODE", "claude_code"),
            ("CLINE_ACTIVE", "cline"),
            ("CODEX_SANDBOX", "codex_cli"),
            ("CODEX_THREAD_ID", "codex_cli"),
            ("CODEX_SANDBOX_NETWORK_DISABLED", "codex_cli"),
            ("CODEX_CI", "codex_cli"),
            ("CURSOR_AGENT", "cursor"),
            ("GEMINI_CLI", "gemini_cli"),
            ("HERMES_AGENT", "hermes"),
            ("OPENCLAW_SHELL", "openclaw"),
            ("OPENCODE", "open_code"),

            // The end of the section generated from our OpenAPI spec
        };

        // ServicePointManager only affects HttpClient on .NET Framework (modern .NET's
        // SocketsHttpHandler ignores it), so this is only needed where we might be running on it.
#if NETFRAMEWORK || NETSTANDARD2_0
        static SystemNetHttpClient()
        {
            ServicePointManager.SecurityProtocol =
                EnsureTls12Enabled(ServicePointManager.SecurityProtocol);
        }
#endif

        /// <summary>
        /// Initializes a new instance of the <see cref="SystemNetHttpClient"/> class.
        /// </summary>
        /// <param name="httpClient">
        /// The <see cref="System.Net.Http.HttpClient"/> client to use. If <c>null</c>, an HTTP
        /// client will be created with default parameters.
        /// </param>
        /// <param name="maxNetworkRetries">
        /// The maximum number of times the client will retry requests that fail due to an
        /// intermittent problem.
        /// </param>
        /// <param name="appInfo">
        /// Information about the "app" which this integration belongs to. This should be reserved
        /// for plugins that wish to identify themselves with Stripe.
        /// </param>
        /// <param name="enableTelemetry">
        /// Whether to enable request latency telemetry or not.
        /// </param>
        public SystemNetHttpClient(
            System.Net.Http.HttpClient httpClient = null,
            int maxNetworkRetries = DefaultMaxNumberRetries,
            AppInfo appInfo = null,
            bool enableTelemetry = true)
        {
            this.httpClient = httpClient ?? LazyDefaultHttpClient.Value;
            this.MaxNetworkRetries = maxNetworkRetries;
            this.appInfo = appInfo;
            this.EnableTelemetry = enableTelemetry;

            this.stripeClientUserAgentString = this.BuildStripeClientUserAgentString();
        }

        /// <summary>Default timespan before the request times out.</summary>
        public static TimeSpan DefaultHttpTimeout => TimeSpan.FromSeconds(80);

        /// <summary>
        /// Maximum sleep time between tries to send HTTP requests after network failure.
        /// </summary>
        public static TimeSpan MaxNetworkRetriesDelay => TimeSpan.FromSeconds(5);

        /// <summary>
        /// Minimum sleep time between tries to send HTTP requests after network failure.
        /// </summary>
        public static TimeSpan MinNetworkRetriesDelay => TimeSpan.FromMilliseconds(500);

        /// <summary>
        /// Gets whether telemetry was enabled for this client.
        /// </summary>
        public bool EnableTelemetry { get; }

        /// <summary>
        /// Gets how many network retries were configured for this client.
        /// </summary>
        public int MaxNetworkRetries { get; }

        /// <summary>
        /// Gets or sets a value indicating whether the client should sleep between automatic
        /// request retries.
        /// </summary>
        /// <remarks>This is an internal property meant to be used in tests only.</remarks>
        internal bool NetworkRetriesSleep { get; set; } = true;

        /// <summary>
        /// Initializes a new instance of the <see cref="System.Net.Http.HttpClient"/> class
        /// with default parameters.
        /// </summary>
        /// <returns>The new instance of the <see cref="System.Net.Http.HttpClient"/> class.</returns>
        public static System.Net.Http.HttpClient BuildDefaultSystemNetHttpClient()
        {
            // We set the User-Agent and X-Stripe-Client-User-Agent headers in each request
            // message rather than through the client's `DefaultRequestHeaders` because we
            // want these headers to be present even when a custom HTTP client is used.
            return new System.Net.Http.HttpClient
            {
                Timeout = DefaultHttpTimeout,
            };
        }

        /// <summary>Sends a request to Stripe's API as an asynchronous operation.</summary>
        /// <param name="request">The parameters of the request to send.</param>
        /// <param name="cancellationToken">The cancellation token to cancel operation.</param>
        /// <returns>The task object representing the asynchronous operation.</returns>
        public async Task<StripeResponse> MakeRequestAsync(
            StripeRequest request,
            CancellationToken cancellationToken = default)
        {
            var sent = await this.SendHttpRequest(request, cancellationToken).ConfigureAwait(false);
            var response = sent.Response;

            string content;
            try
            {
                var reader = new StreamReader(
                    await response.Content.ReadAsStreamAsync().ConfigureAwait(false));
                content = await reader.ReadToEndAsync().ConfigureAwait(false);
            }
            catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
            {
                this.RecordMetrics(
                    sent,
                    request,
                    RequestTelemetry.Outcome.ClassifyException(exception),
                    includeStatus: true);
                throw;
            }

            this.RecordMetrics(
                sent,
                request,
                null,
                includeStatus: true,
                responseBody: content);

            return new StripeResponse(response.StatusCode, response.Headers, content)
            {
                NumRetries = sent.Retries,
            };
        }

        public async Task<StripeStreamedResponse> MakeStreamingRequestAsync(
            StripeRequest request,
            CancellationToken cancellationToken = default)
        {
            var sent = await this.SendHttpRequest(request, cancellationToken).ConfigureAwait(false);
            var response = sent.Response;

            var body = await response.Content.ReadAsStreamAsync().ConfigureAwait(false);

            if (response.StatusCode == HttpStatusCode.OK || !this.EnableTelemetry)
            {
                this.RecordMetrics(sent, request, null, includeStatus: true);
            }
            else
            {
                // Error bodies are small and the caller reads them in full anyway, so buffering
                // them lets us classify the error without changing what the caller sees.
                string content;
                try
                {
                    using (var reader = new StreamReader(body))
                    {
                        content = await reader.ReadToEndAsync().ConfigureAwait(false);
                    }
                }
                catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
                {
                    this.RecordMetrics(
                        sent,
                        request,
                        RequestTelemetry.Outcome.ClassifyException(exception),
                        includeStatus: true);
                    throw;
                }

                this.RecordMetrics(sent, request, null, includeStatus: true, responseBody: content);
                body = new MemoryStream(Encoding.UTF8.GetBytes(content));
            }

            return new StripeStreamedResponse(response.StatusCode, response.Headers, body)
            {
                NumRetries = sent.Retries,
            };
        }

        private static string DetectAIAgent()
        {
            return DetectAIAgent(System.Environment.GetEnvironmentVariable);
        }

        internal static string DetectAIAgent(Func<string, string> getEnv)
        {
            foreach (var (envVar, slug) in AIAgents)
            {
                var val = getEnv(envVar);
                if (!string.IsNullOrEmpty(val))
                {
                    return slug;
                }
            }

            return string.Empty;
        }

        /// <summary>
        /// Returns the protocols to use so that TLS 1.2 (which Stripe's API requires) is enabled,
        /// without capping the connection at TLS 1.2.
        /// </summary>
        /// <remarks>
        /// <para>
        /// When <paramref name="current"/> is <c>SecurityProtocolType.SystemDefault</c>
        /// (the default for apps targeting .NET Framework 4.7+), the OS picks the protocol version,
        /// which includes TLS 1.3 where it's supported. Since <c>SystemDefault</c> is <c>0</c>,
        /// OR-ing <c>Tls12</c> into it would replace "let the OS decide" with "TLS 1.2 only",
        /// so we leave it alone.
        /// </para>
        /// <para>
        /// Otherwise, an explicit set of protocols is in use (e.g. <c>Ssl3 | Tls</c> on apps
        /// targeting .NET Framework 4.6 or earlier), so we add TLS 1.2 to it.
        /// </para>
        /// </remarks>
        internal static SecurityProtocolType EnsureTls12Enabled(SecurityProtocolType current)
        {
            if (current == SecurityProtocols.SystemDefault)
            {
                return current;
            }

            return current | SecurityProtocolType.Tls12;
        }

        private static string ClassifyConnectionError(Exception exception)
        {
            return exception is OperationCanceledException
                ? RequestTelemetry.Outcome.TimeoutError
                : RequestTelemetry.Outcome.ConnectionError;
        }

        private static string ClassifyBody(HttpStatusCode statusCode, string content)
        {
            try
            {
                using (var document = System.Text.Json.JsonDocument.Parse(content))
                {
                    var root = document.RootElement;
                    var isObject = root.ValueKind == System.Text.Json.JsonValueKind.Object;

                    if (statusCode == HttpStatusCode.OK)
                    {
                        return isObject ? null : RequestTelemetry.Outcome.InvalidResponseError;
                    }

                    return isObject && root.TryGetProperty("error", out _)
                        ? RequestTelemetry.Outcome.ApiError
                        : RequestTelemetry.Outcome.InvalidResponseError;
                }
            }
            catch (System.Text.Json.JsonException)
            {
                return RequestTelemetry.Outcome.InvalidResponseError;
            }
        }

        /// <summary>
        /// Records the terminal outcome of a request. Telemetry must never change the result of
        /// the API request, so any failure here is swallowed.
        /// </summary>
        private void RecordMetrics(
            SentRequest sent,
            StripeRequest request,
            string error,
            bool includeStatus,
            string responseBody = null)
        {
            if (!this.EnableTelemetry)
            {
                return;
            }

            try
            {
                if (responseBody != null)
                {
                    error = RequestTelemetry.Outcome.ClassifyResponseBody(sent.Response.StatusCode, responseBody);
                }

                var outcome = new RequestTelemetry.Outcome
                {
                    Error = error,
                    RequestStartMs = sent.StartMs,
                    RetryCount = sent.Retries,
                };

                if (includeStatus && sent.Response != null)
                {
                    outcome.HttpStatus = (int)sent.Response.StatusCode;
                    outcome.RequestId = RequestTelemetry.GetRequestId(sent.Response);
                }

                this.requestTelemetry.MaybeEnqueueMetrics(
                    outcome,
                    sent.Stopwatch.Elapsed,
                    request.Usage);
            }
            catch (Exception)
            {
                // Intentionally ignored; see the method documentation.
            }
        }

        private async Task<SentRequest> SendHttpRequest(
            StripeRequest request,
            CancellationToken cancellationToken)
        {
            Exception requestException;
            Stopwatch stopwatch;
            long startMs;
            HttpResponseMessage response = null;
            int retry = 0;

            if (this.EnableTelemetry)
            {
                this.requestTelemetry.MaybeAddTelemetryHeader(request.StripeHeaders);
            }

            while (true)
            {
                requestException = null;

                var httpRequest = this.BuildRequestMessage(request);

                startMs = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
                stopwatch = Stopwatch.StartNew();

                try
                {
                    response = await this.httpClient.SendAsync(httpRequest, cancellationToken)
                        .ConfigureAwait(false);
                }
                catch (HttpRequestException exception)
                {
                    requestException = exception;
                }
                catch (OperationCanceledException exception)
                    when (!cancellationToken.IsCancellationRequested)
                {
                    requestException = exception;
                }
                catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
                {
                    this.RecordMetrics(
                        new SentRequest(null, retry, startMs, stopwatch),
                        request,
                        RequestTelemetry.Outcome.ClassifyException(exception),
                        includeStatus: false);
                    throw;
                }

                if (!this.ShouldRetry(
                    retry,
                    requestException != null,
                    response?.StatusCode,
                    response?.Headers))
                {
                    break;
                }

                retry += 1;
                await Task.Delay(this.SleepTime(retry)).ConfigureAwait(false);
            }

            var sent = new SentRequest(response, retry, startMs, stopwatch);

            if (requestException != null)
            {
                this.RecordMetrics(
                    sent,
                    request,
                    RequestTelemetry.Outcome.ClassifyException(requestException),
                    includeStatus: false);
                throw requestException;
            }

            return sent;
        }

        private string BuildStripeClientUserAgentString()
        {
            var values = new Dictionary<string, object>
            {
                { "bindings_version", StripeConfiguration.StripeNetVersion },
                { "lang", ".net" },
                { "stripe_net_target_framework", StripeNetTargetFramework },
            };
            if (this.EnableTelemetry)
            {
                var telemetryId = TelemetryId.Get();
                if (!string.IsNullOrEmpty(telemetryId))
                {
                    values["telemetry_id"] = telemetryId;
                }
            }

            // The following values are in try/catch blocks on the off chance that the
            // RuntimeInformation methods fail in an unexpected way. This should ~never happen, but
            // if it does it should not prevent users from sending requests.
            // See https://github.com/stripe/stripe-dotnet/issues/1986 for context.
            try
            {
                values.Add("lang_version", RuntimeInformation.GetRuntimeVersion());
            }
            catch (Exception)
            {
                values.Add("lang_version", "(unknown)");
            }

            if (this.EnableTelemetry)
            {
                try
                {
                    values.Add(
                        "platform",
                        $"{Environment.OSVersion} {System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture}");
                }
                catch (Exception)
                {
                    values.Add("platform", "(unknown)");
                }
            }

            try
            {
                values.Add("newtonsoft_json_version", RuntimeInformation.GetNewtonsoftJsonVersion());
            }
            catch (Exception)
            {
                values.Add("newtonsoft_json_version", "(unknown)");
            }

            if (this.appInfo != null)
            {
                values.Add("application", this.appInfo);
            }

            var aiAgent = DetectAIAgent();
            if (!string.IsNullOrEmpty(aiAgent))
            {
                values.Add("ai_agent", aiAgent);
            }

            return JsonUtils.SerializeObject(values, Formatting.None);
        }

        private string BuildUserAgentString(ApiMode apiMode)
        {
            var userAgent = $"Stripe/{apiMode} .NetBindings/{StripeConfiguration.StripeNetVersion}";

            if (this.appInfo != null)
            {
                userAgent += " " + this.appInfo.FormatUserAgent();
            }

            var aiAgent = DetectAIAgent();
            if (!string.IsNullOrEmpty(aiAgent))
            {
                userAgent += $" AIAgent/{aiAgent}";
            }

            return userAgent;
        }

        private bool ShouldRetry(
            int numRetries,
            bool error,
            HttpStatusCode? statusCode,
            HttpHeaders headers)
        {
            // Do not retry if we are out of retries.
            if (numRetries >= this.MaxNetworkRetries)
            {
                return false;
            }

            // Retry on connection error.
            if (error == true)
            {
                return true;
            }

            // The API may ask us not to retry (eg; if doing so would be a no-op)
            // or advise us to retry (eg; in cases of lock timeouts); we defer to that.
            if (headers != null && headers.Contains("Stripe-Should-Retry"))
            {
                var value = headers.GetValues("Stripe-Should-Retry").First();

                switch (value)
                {
                    case "true":
                        return true;
                    case "false":
                        return false;
                }
            }

            // Retry on conflict errors.
            if (statusCode == HttpStatusCode.Conflict)
            {
                return true;
            }

            // Retry on 500, 503, and other internal errors.
            //
            // Note that we expect the Stripe-Should-Retry header to be false
            // in most cases when a 500 is returned, since our idempotency framework
            // would typically replay it anyway.
            if (statusCode.HasValue && ((int)statusCode.Value >= 500))
            {
                return true;
            }

            return false;
        }

        private System.Net.Http.HttpRequestMessage BuildRequestMessage(StripeRequest request)
        {
            var requestMessage = new System.Net.Http.HttpRequestMessage(request.Method, request.Uri);

            // Standard headers
            requestMessage.Headers.TryAddWithoutValidation("User-Agent", this.BuildUserAgentString(request.ApiMode));
            requestMessage.Headers.Authorization = request.AuthorizationHeader;

            // Custom headers
            requestMessage.Headers.Add("X-Stripe-Client-User-Agent", this.stripeClientUserAgentString);
            foreach (var header in request.StripeHeaders)
            {
                requestMessage.Headers.Add(header.Key, header.Value);
            }

            // Request body
            requestMessage.Content = request.Content;

            return requestMessage;
        }

        private TimeSpan SleepTime(int numRetries)
        {
            // We disable sleeping in some cases for tests.
            if (!this.NetworkRetriesSleep)
            {
                return TimeSpan.Zero;
            }

            // Apply exponential backoff with MinNetworkRetriesDelay on the number of numRetries
            // so far as inputs.
            var delay = TimeSpan.FromTicks((long)(MinNetworkRetriesDelay.Ticks
                * Math.Pow(2, numRetries - 1)));

            // Do not allow the number to exceed MaxNetworkRetriesDelay
            if (delay > MaxNetworkRetriesDelay)
            {
                delay = MaxNetworkRetriesDelay;
            }

            // Apply some jitter by randomizing the value in the range of 75%-100%.
            var jitter = 1.0;
            lock (this.randLock)
            {
                jitter = (3.0 + this.rand.NextDouble()) / 4.0;
            }

            delay = TimeSpan.FromTicks((long)(delay.Ticks * jitter));

            // But never sleep less than the base sleep seconds.
            if (delay < MinNetworkRetriesDelay)
            {
                delay = MinNetworkRetriesDelay;
            }

            return delay;
        }

        private sealed class SentRequest
        {
            public SentRequest(
                HttpResponseMessage response,
                int retries,
                long startMs,
                Stopwatch stopwatch)
            {
                this.Response = response;
                this.Retries = retries;
                this.StartMs = startMs;
                this.Stopwatch = stopwatch;
            }

            public HttpResponseMessage Response { get; }

            public int Retries { get; }

            public long StartMs { get; }

            public Stopwatch Stopwatch { get; }
        }
    }
}
