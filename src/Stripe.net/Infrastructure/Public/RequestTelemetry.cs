namespace Stripe
{
    using System;
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.Linq;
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

        /// <summary>
        /// Enqueues a metrics item describing the terminal outcome of a request, unless the
        /// queue is full or a metric ID cannot be generated. Never throws.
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

            string requestMetricId;
            try
            {
                requestMetricId = Guid.NewGuid().ToString();
            }
            catch (Exception)
            {
                // Telemetry must not change the result of the API request.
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
                RequestMetricId = requestMetricId,
            };

            if (usage != null && usage.Count > 0)
            {
                metrics.Usage = usage;
            }

            this.prevRequestMetrics.Enqueue(metrics);
        }

        private static string GetRequestId(HttpResponseMessage response)
        {
            return response.Headers.Contains("Request-Id")
                ? response.Headers.GetValues("Request-Id").First()
                : null;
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
