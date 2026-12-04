namespace Stripe
{
    using System;
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    /// <summary>
    /// Helper class used by <see cref="SystemNetHttpClient"/> to manage request telemetry.
    /// </summary>
    public class RequestTelemetry
    {
        private readonly ConcurrentQueue<RequestMetrics> prevRequestMetrics
            = new ConcurrentQueue<RequestMetrics>();

        private static long MaxRequestMetricsQueueSize => 100;

        /// <summary>
        /// If telemetry is enabled and there is at least one metrics item in the queue, then add
        /// a <c>X-Stripe-Client-Telemetry</c> header with the item; otherwise, do nothing.
        /// </summary>
        /// <param name="headers">The request headers.</param>
        public void MaybeAddTelemetryHeader(IDictionary<string, string> headers)
        {
            if (headers.ContainsKey("X-Stripe-Client-Telemetry"))
            {
                return;
            }

            RequestMetrics requestMetrics;
            if (!this.prevRequestMetrics.TryDequeue(out requestMetrics))
            {
                return;
            }

            var payload = new ClientTelemetryPayload { LastRequestMetrics = requestMetrics };

            headers.Add("X-Stripe-Client-Telemetry", JsonUtils.SerializeObject(payload, Formatting.None));
        }

        /// <summary>
        /// If telemetry is enabled and the queue is not full, then enqueue a new metrics item;
        /// otherwise, do nothing.
        /// </summary>
        /// <param name="response">The HTTP response message.</param>
        /// <param name="duration">The request duration.</param>
        public void MaybeEnqueueMetrics(HttpResponseMessage response, TimeSpan duration)
        {
            this.MaybeEnqueueMetrics(response, duration, null);
        }

        /// <summary>
        /// If telemetry is enabled and the queue is not full, then enqueue a new metrics item;
        /// otherwise, do nothing.
        /// </summary>
        /// <param name="response">The HTTP response message.</param>
        /// <param name="duration">The request duration.</param>
        /// <param name="usage">Tracked behaviors.</param>
        public void MaybeEnqueueMetrics(HttpResponseMessage response, TimeSpan duration, List<string> usage)
        {
            this.MaybeEnqueueMetrics(
                new Outcome
                {
                    RequestId = GetRequestId(response),
                    HttpStatus = (int)response.StatusCode,
                },
                duration,
                usage);
        }

        internal static string GetRequestId(HttpResponseMessage response)
        {
            return response.Headers.Contains("Request-Id")
                ? response.Headers.GetValues("Request-Id").First()
                : null;
        }

        /// <summary>
        /// Enqueues a metrics item describing the terminal outcome of a request, unless the
        /// queue is full.
        /// </summary>
        /// <param name="outcome">The outcome of the request.</param>
        /// <param name="duration">The request duration.</param>
        /// <param name="usage">Tracked behaviors.</param>
        internal void MaybeEnqueueMetrics(Outcome outcome, TimeSpan duration, List<string> usage)
        {
            if (this.prevRequestMetrics.Count >= MaxRequestMetricsQueueSize)
            {
                return;
            }

            var metrics = new RequestMetrics
            {
                RequestId = string.IsNullOrEmpty(outcome.RequestId) ? null : outcome.RequestId,
                HttpStatus = outcome.HttpStatus,
                Error = outcome.Error,
                RequestStartMs = outcome.RequestStartMs,
                RetryCount = outcome.RetryCount,
                RequestDurationMs = (long)duration.TotalMilliseconds,
                RequestMetricId = Guid.NewGuid().ToString(),
            };

            if (usage != null && usage.Count > 0)
            {
                metrics.Usage = usage;
            }

            this.prevRequestMetrics.Enqueue(metrics);
        }

        /// <summary>The terminal outcome of a client request.</summary>
        internal class Outcome
        {
            public const string TimeoutError = "timeout";
            public const string ConnectionError = "connection_error";
            public const string InvalidResponseError = "invalid_response";
            public const string ApiError = "api_error";

            public string RequestId { get; set; }

            public int? HttpStatus { get; set; }

            public string Error { get; set; }

            public long RequestStartMs { get; set; }

            public int RetryCount { get; set; }

            /// <summary>
            /// Buckets a transport-level failure into a fixed error string, so that nothing from
            /// the exception (which could contain sensitive data) is reported.
            /// </summary>
            /// <param name="exception">The exception thrown while sending or reading.</param>
            /// <returns>The error string.</returns>
            public static string ClassifyException(Exception exception)
            {
                return exception is OperationCanceledException ? TimeoutError : ConnectionError;
            }

            /// <summary>
            /// Buckets a received response into a fixed error string based only on the shape of
            /// its body: a 200 must be a JSON object, anything else must be a JSON object with
            /// an <c>error</c> key.
            /// </summary>
            /// <param name="statusCode">The HTTP status code.</param>
            /// <param name="content">The response body.</param>
            /// <returns>The error string, or null if the response is a success.</returns>
            public static string ClassifyResponseBody(HttpStatusCode statusCode, string content)
            {
                try
                {
                    using (var document = System.Text.Json.JsonDocument.Parse(content))
                    {
                        var root = document.RootElement;
                        var isObject = root.ValueKind == System.Text.Json.JsonValueKind.Object;

                        if (statusCode == HttpStatusCode.OK)
                        {
                            return isObject ? null : InvalidResponseError;
                        }

                        return isObject && root.TryGetProperty("error", out _)
                            ? ApiError
                            : InvalidResponseError;
                    }
                }
                catch (System.Text.Json.JsonException)
                {
                    return InvalidResponseError;
                }
            }
        }

        private class ClientTelemetryPayload
        {
            [JsonProperty("last_request_metrics")]
            [STJS.JsonPropertyName("last_request_metrics")]
            public RequestMetrics LastRequestMetrics { get; set; }
        }

        private class RequestMetrics
        {
            [JsonProperty("request_id", NullValueHandling = NullValueHandling.Ignore)]
            [STJS.JsonPropertyName("request_id")]
            [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
            public string RequestId { get; set; }

            [JsonProperty("http_status", NullValueHandling = NullValueHandling.Ignore)]
            [STJS.JsonPropertyName("http_status")]
            [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
            public int? HttpStatus { get; set; }

            [JsonProperty("error", NullValueHandling = NullValueHandling.Ignore)]
            [STJS.JsonPropertyName("error")]
            [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
            public string Error { get; set; }

            [JsonProperty("request_start_ms")]
            [STJS.JsonPropertyName("request_start_ms")]
            public long RequestStartMs { get; set; }

            [JsonProperty("retry_count")]
            [STJS.JsonPropertyName("retry_count")]
            public int RetryCount { get; set; }

            [JsonProperty("request_duration_ms")]
            [STJS.JsonPropertyName("request_duration_ms")]
            public long RequestDurationMs { get; set; }

            [JsonProperty("request_metric_id")]
            [STJS.JsonPropertyName("request_metric_id")]
            public string RequestMetricId { get; set; }

            [JsonProperty("usage", NullValueHandling = NullValueHandling.Ignore)]
            [STJS.JsonPropertyName("usage")]
            [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
            public List<string> Usage { get; set; }
        }
    }
}
