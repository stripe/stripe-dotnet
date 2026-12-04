namespace StripeTests
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Net.Http.Headers;
    using System.Text;
    using System.Text.Json;
    using System.Threading;
    using System.Threading.Tasks;
    using Moq;
    using Moq.Protected;
    using Stripe;
    using Xunit;

    using static TelemetryTestUtils;

    public class TelemetryTest : BaseStripeTest
    {
        public TelemetryTest(MockHttpClientFixture mockHttpClientFixture)
            : base(mockHttpClientFixture)
        {
        }

        [Fact]
        public void TelemetryWorks()
        {
            this.MockHttpClientFixture.Reset();
            var fakeServer = FakeServer.ForMockHandler(this.MockHttpClientFixture.MockHandler);
            fakeServer.Delay = TimeSpan.FromMilliseconds(20);

            var service = new BalanceService(this.StripeClient);
            service.Get();
            fakeServer.Delay = TimeSpan.FromMilliseconds(40);
            service.Get();
            service.Get();

            this.MockHttpClientFixture.MockHandler.Protected()
                .Verify(
                    "SendAsync",
                    Times.Once(),
                    ItExpr.Is<HttpRequestMessage>(m =>
                        !m.Headers.Contains("X-Stripe-Client-Telemetry")),
                    ItExpr.IsAny<CancellationToken>());

            this.MockHttpClientFixture.MockHandler.Protected()
                .Verify(
                    "SendAsync",
                    Times.Once(),
                    ItExpr.Is<HttpRequestMessage>(m =>
                        TelemetryHeaderMatcher(
                            m.Headers,
                            (s) => s == "req_1",
                            (d) => d >= 15,
                            (_) => true)),
                    ItExpr.IsAny<CancellationToken>());

            this.MockHttpClientFixture.MockHandler.Protected()
                .Verify(
                    "SendAsync",
                    Times.Once(),
                    ItExpr.Is<HttpRequestMessage>(m =>
                        TelemetryHeaderMatcher(
                            m.Headers,
                            (s) => s == "req_2",
                            (d) => d >= 30,
                            (_) => true)),
                    ItExpr.IsAny<CancellationToken>());
        }

        [Fact]
        public void TelemetryIncludesUsage()
        {
            this.MockHttpClientFixture.Reset();
            var fakeServer = FakeServer.ForMockHandler(this.MockHttpClientFixture.MockHandler);

            var service = new TestService(this.StripeClient);
            service.MakeRequestWithUsage(new RequestOptions());
            service.MakeRequestWithUsage(new RequestOptions());

            this.MockHttpClientFixture.MockHandler.Protected()
                .Verify(
                    "SendAsync",
                    Times.Once(),
                    ItExpr.Is<HttpRequestMessage>(m =>
                        !m.Headers.Contains("X-Stripe-Client-Telemetry")),
                    ItExpr.IsAny<CancellationToken>());

            this.MockHttpClientFixture.MockHandler.Protected()
                .Verify(
                    "SendAsync",
                    Times.Once(),
                    ItExpr.Is<HttpRequestMessage>(m =>
                        TelemetryHeaderMatcher(
                            m.Headers,
                            (_) => true,
                            (_) => true,
                            (t) => t != null && t.Count >= 2 && t.Contains("llama") && t.Contains("bufo"))),
                    ItExpr.IsAny<CancellationToken>());
        }

        [Fact]
        public async Task TelemetryWorksWithConcurrentRequests()
        {
            this.MockHttpClientFixture.Reset();
            var fakeServer = FakeServer.ForMockHandler(this.MockHttpClientFixture.MockHandler);
            fakeServer.Delay = TimeSpan.FromMilliseconds(20);

            var service = new BalanceService(this.StripeClient);

            // the first 2 requests will not contain telemetry
            await Task.WhenAll(service.GetAsync(), service.GetAsync());

            // the following 2 requests will contain telemetry
            await Task.WhenAll(service.GetAsync(), service.GetAsync());

            this.MockHttpClientFixture.MockHandler.Protected()
                .Verify(
                    "SendAsync",
                    Times.Exactly(2),
                    ItExpr.Is<HttpRequestMessage>(m =>
                        !m.Headers.Contains("X-Stripe-Client-Telemetry")),
                    ItExpr.IsAny<CancellationToken>());

            this.MockHttpClientFixture.MockHandler.Protected()
                .Verify(
                    "SendAsync",
                    Times.Once(),
                    ItExpr.Is<HttpRequestMessage>(m =>
                        TelemetryHeaderMatcher(
                            m.Headers,
                            (s) => s == "req_1",
                            (d) => d >= 15,
                            (_) => true)),
                    ItExpr.IsAny<CancellationToken>());

            this.MockHttpClientFixture.MockHandler.Protected()
                .Verify(
                    "SendAsync",
                    Times.Once(),
                    ItExpr.Is<HttpRequestMessage>(m =>
                        TelemetryHeaderMatcher(
                            m.Headers,
                            (s) => s == "req_2",
                            (d) => d >= 15,
                            (_) => true)),
                    ItExpr.IsAny<CancellationToken>());
        }

        [Fact]
        public void NoTelemetryWhenDisabled()
        {
            var mockHandler = new Mock<HttpClientHandler> { CallBase = true };
            var httpClient = new SystemNetHttpClient(
                new System.Net.Http.HttpClient(mockHandler.Object),
                enableTelemetry: false);
            var stripeClient = new StripeClient("sk_test_123", httpClient: httpClient);

            mockHandler.Reset();
            var fakeServer = FakeServer.ForMockHandler(mockHandler);
            fakeServer.Delay = TimeSpan.FromMilliseconds(20);

            var service = new BalanceService(stripeClient);
            service.Get();
            fakeServer.Delay = TimeSpan.FromMilliseconds(40);
            service.Get();
            service.Get();

            mockHandler.Protected()
                .Verify(
                    "SendAsync",
                    Times.Exactly(3),
                    ItExpr.Is<HttpRequestMessage>(m =>
                        !m.Headers.Contains("X-Stripe-Client-Telemetry")),
                    ItExpr.IsAny<CancellationToken>());
        }

        [Fact]
        public void SuccessMetricsIncludeOutcomeFields()
        {
            var before = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            var metrics = this.SendAndGetMetrics(
                maxNetworkRetries: 0,
                (_) => JsonResponse(HttpStatusCode.OK, "{}", "req_ok"));
            var after = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

            Assert.Equal("req_ok", metrics.GetProperty("request_id").GetString());
            Assert.Equal(200, metrics.GetProperty("http_status").GetInt32());
            Assert.False(metrics.TryGetProperty("error", out _));
            Assert.Equal(0, metrics.GetProperty("retry_count").GetInt32());
            var startMs = metrics.GetProperty("request_start_ms").GetInt64();
            Assert.InRange(startMs, before, after);
            Assert.True(metrics.GetProperty("request_duration_ms").GetInt64() >= 0);
            Assert.True(Guid.TryParse(metrics.GetProperty("request_metric_id").GetString(), out _));
        }

        [Fact]
        public void MetricIdsAreDistinctPerMetric()
        {
            var first = this.SendAndGetMetrics(0, (_) => JsonResponse(HttpStatusCode.OK, "{}", "req_1"));
            var second = this.SendAndGetMetrics(0, (_) => JsonResponse(HttpStatusCode.OK, "{}", "req_1"));

            Assert.NotEqual(
                first.GetProperty("request_metric_id").GetString(),
                second.GetProperty("request_metric_id").GetString());
        }

        [Fact]
        public void ApiErrorIsRecordedWithoutRequestId()
        {
            var metrics = this.SendAndGetMetrics(
                maxNetworkRetries: 0,
                (_) => JsonResponse(
                    HttpStatusCode.BadRequest,
                    "{\"error\": {\"type\": \"invalid_request_error\", \"message\": \"private\"}}",
                    null));

            Assert.Equal("api_error", metrics.GetProperty("error").GetString());
            Assert.Equal(400, metrics.GetProperty("http_status").GetInt32());
            Assert.False(metrics.TryGetProperty("request_id", out _));
            Assert.DoesNotContain("private", metrics.GetRawText());
        }

        [Fact]
        public void ApiErrorIsRecordedWithRequestId()
        {
            var metrics = this.SendAndGetMetrics(
                maxNetworkRetries: 0,
                (_) => JsonResponse(
                    HttpStatusCode.BadRequest,
                    "{\"error\": {\"type\": \"invalid_request_error\"}}",
                    "req_err"));

            Assert.Equal("api_error", metrics.GetProperty("error").GetString());
            Assert.Equal("req_err", metrics.GetProperty("request_id").GetString());
        }

        [Fact]
        public void NonJsonErrorBodyIsInvalidResponse()
        {
            var metrics = this.SendAndGetMetrics(
                maxNetworkRetries: 0,
                (_) => JsonResponse(HttpStatusCode.BadGateway, "<html>private</html>", null));

            Assert.Equal("invalid_response", metrics.GetProperty("error").GetString());
            Assert.Equal(502, metrics.GetProperty("http_status").GetInt32());
            Assert.DoesNotContain("private", metrics.GetRawText());
        }

        [Theory]
        [InlineData("{\"message\": \"no error key\"}")]
        [InlineData("[]")]
        public void JsonErrorBodyWithoutErrorObjectIsInvalidResponse(string body)
        {
            var metrics = this.SendAndGetMetrics(
                maxNetworkRetries: 0,
                (_) => JsonResponse(HttpStatusCode.InternalServerError, body, null));

            Assert.Equal("invalid_response", metrics.GetProperty("error").GetString());
            Assert.Equal(500, metrics.GetProperty("http_status").GetInt32());
        }

        [Fact]
        public void InvalidJsonSuccessBodyIsInvalidResponse()
        {
            var metrics = this.SendAndGetMetrics(
                maxNetworkRetries: 0,
                (_) => JsonResponse(HttpStatusCode.OK, "invalid", null));

            Assert.Equal("invalid_response", metrics.GetProperty("error").GetString());
            Assert.Equal(200, metrics.GetProperty("http_status").GetInt32());
        }

        [Theory]
        [InlineData("null")]
        [InlineData("[]")]
        public void NonObjectJsonSuccessBodyIsInvalidResponse(string body)
        {
            var metrics = this.SendAndGetMetrics(
                maxNetworkRetries: 0,
                (_) => JsonResponse(HttpStatusCode.OK, body, null));

            Assert.Equal("invalid_response", metrics.GetProperty("error").GetString());
            Assert.Equal(200, metrics.GetProperty("http_status").GetInt32());
        }

        [Fact]
        public void NullJsonSuccessBodyThrowsStripeException()
        {
            var (client, _) = BuildClient(
                0,
                (_) => JsonResponse(HttpStatusCode.OK, "null", "req_null"));

            Assert.Throws<StripeException>(() => new BalanceService(client).Get());
        }

        [Fact]
        public void DurationIncludesReadingTheResponseBody()
        {
            var metrics = this.SendAndGetMetrics(
                maxNetworkRetries: 0,
                (_) => new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new SlowBodyContent("{}", TimeSpan.FromMilliseconds(300)),
                });

            Assert.True(metrics.GetProperty("request_duration_ms").GetInt64() >= 250);
        }

        [Fact]
        public void ConnectionErrorIsRecordedWithoutStatusOrRequestId()
        {
            var metrics = this.SendAndGetMetrics(
                maxNetworkRetries: 0,
                (_) => throw new HttpRequestException("example-private-message"));

            Assert.Equal("connection_error", metrics.GetProperty("error").GetString());
            Assert.False(metrics.TryGetProperty("http_status", out _));
            Assert.False(metrics.TryGetProperty("request_id", out _));
            Assert.DoesNotContain("private", metrics.GetRawText());
            Assert.True(Guid.TryParse(metrics.GetProperty("request_metric_id").GetString(), out _));
        }

        [Fact]
        public void TimeoutIsRecorded()
        {
            var metrics = this.SendAndGetMetrics(
                maxNetworkRetries: 0,
                (_) => throw new TaskCanceledException("timed out"));

            Assert.Equal("timeout", metrics.GetProperty("error").GetString());
            Assert.False(metrics.TryGetProperty("http_status", out _));
        }

        [Fact]
        public void UnexpectedClientExceptionIsRecordedAsConnectionError()
        {
            var metrics = this.SendAndGetMetrics(
                maxNetworkRetries: 0,
                (_) => throw new InvalidOperationException("example-private-message"));

            Assert.Equal("connection_error", metrics.GetProperty("error").GetString());
        }

        [Fact]
        public void OnlyTheFinalOutcomeIsRecordedWhenRetriesRecover()
        {
            var attempts = 0;
            var metrics = this.SendAndGetMetrics(
                maxNetworkRetries: 1,
                (_) =>
                {
                    attempts++;
                    if (attempts == 1)
                    {
                        throw new HttpRequestException("closed");
                    }

                    return JsonResponse(HttpStatusCode.OK, "{}", "req_second");
                });

            Assert.Equal(2, attempts);
            Assert.Equal("req_second", metrics.GetProperty("request_id").GetString());
            Assert.Equal(1, metrics.GetProperty("retry_count").GetInt32());
            Assert.False(metrics.TryGetProperty("error", out _));
        }

        [Fact]
        public void ConnectionErrorIsRecordedOnlyWhenRetriesAreExhausted()
        {
            var attempts = 0;
            var metrics = this.SendAndGetMetrics(
                maxNetworkRetries: 1,
                (_) =>
                {
                    attempts++;
                    throw new HttpRequestException("closed");
                });

            Assert.Equal(2, attempts);
            Assert.Equal("connection_error", metrics.GetProperty("error").GetString());
            Assert.Equal(1, metrics.GetProperty("retry_count").GetInt32());
        }

        [Fact]
        public async Task StreamingResponseIsRecorded()
        {
            var (client, handler) = BuildClient(
                0,
                (_) => JsonResponse(HttpStatusCode.OK, "streamed", null));

            using (var stream = await client.RequestStreamingAsync(HttpMethod.Get, "/v1/balance", null, null))
            {
                Assert.NotNull(stream);
            }

            var metrics = SendAndCaptureTelemetry(client, handler);
            Assert.Equal(200, metrics.GetProperty("http_status").GetInt32());
            Assert.False(metrics.TryGetProperty("request_id", out _));
            Assert.False(metrics.TryGetProperty("error", out _));
        }

        [Fact]
        public async Task StreamingErrorResponseIsClassified()
        {
            var (client, handler) = BuildClient(
                0,
                (_) => JsonResponse(
                    HttpStatusCode.BadRequest,
                    "{\"error\":{\"type\":\"invalid_request_error\"}}",
                    "req_err"));

            var exception = await Assert.ThrowsAsync<StripeException>(
                () => client.RequestStreamingAsync(HttpMethod.Get, "/v1/balance", null, null));

            Assert.Equal(HttpStatusCode.BadRequest, exception.HttpStatusCode);
            var metrics = SendAndCaptureTelemetry(client, handler);
            Assert.Equal(400, metrics.GetProperty("http_status").GetInt32());
            Assert.Equal("req_err", metrics.GetProperty("request_id").GetString());
            Assert.Equal("api_error", metrics.GetProperty("error").GetString());
        }

        [Fact]
        public void NoTelemetryRecordedOnFailureWhenDisabled()
        {
            var handler = new Mock<HttpClientHandler> { CallBase = true };
            handler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .Throws(new HttpRequestException("closed"));
            var httpClient = new SystemNetHttpClient(
                new System.Net.Http.HttpClient(handler.Object),
                maxNetworkRetries: 0,
                enableTelemetry: false);
            var service = new BalanceService(new StripeClient("sk_test_123", httpClient: httpClient));

            Assert.ThrowsAny<Exception>(() => service.Get());

            handler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .Returns(Task.FromResult(JsonResponse(HttpStatusCode.OK, "{}", "req_1")));
            service.Get();

            handler.Protected()
                .Verify(
                    "SendAsync",
                    Times.Exactly(2),
                    ItExpr.Is<HttpRequestMessage>(m =>
                        !m.Headers.Contains("X-Stripe-Client-Telemetry")),
                    ItExpr.IsAny<CancellationToken>());
        }

        private static HttpResponseMessage JsonResponse(
            HttpStatusCode statusCode,
            string body,
            string requestId)
        {
            var response = new HttpResponseMessage(statusCode)
            {
                Content = new StringContent(body, Encoding.UTF8),
            };
            if (requestId != null)
            {
                response.Headers.Add("Request-Id", requestId);
            }

            return response;
        }

        private static (StripeClient Client, Mock<HttpClientHandler> Handler) BuildClient(
            int maxNetworkRetries,
            Func<HttpRequestMessage, HttpResponseMessage> respond)
        {
            var handler = new Mock<HttpClientHandler> { CallBase = true };
            handler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .Returns((HttpRequestMessage m, CancellationToken _) =>
                    Task.FromResult(respond(m)));
            var httpClient = new SystemNetHttpClient(
                new System.Net.Http.HttpClient(handler.Object),
                maxNetworkRetries: maxNetworkRetries)
            {
                NetworkRetriesSleep = false,
            };
            return (new StripeClient("sk_test_123", httpClient: httpClient), handler);
        }

        private static JsonElement SendAndCaptureTelemetry(
            StripeClient client,
            Mock<HttpClientHandler> handler)
        {
            string telemetry = null;
            handler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .Returns((HttpRequestMessage m, CancellationToken _) =>
                {
                    telemetry = m.Headers.Contains("X-Stripe-Client-Telemetry")
                        ? m.Headers.GetValues("X-Stripe-Client-Telemetry").First()
                        : null;
                    return Task.FromResult(JsonResponse(HttpStatusCode.OK, "{}", "req_next"));
                });

            new BalanceService(client).Get();

            Assert.NotNull(telemetry);
            return JsonDocument.Parse(telemetry).RootElement.GetProperty("last_request_metrics").Clone();
        }

        private JsonElement SendAndGetMetrics(
            int maxNetworkRetries,
            Func<HttpRequestMessage, HttpResponseMessage> respond)
        {
            var (client, handler) = BuildClient(maxNetworkRetries, respond);
            try
            {
                new BalanceService(client).Get();
            }
            catch (StripeException)
            {
            }
            catch (HttpRequestException)
            {
            }
            catch (TaskCanceledException)
            {
            }
            catch (InvalidOperationException)
            {
            }

            return SendAndCaptureTelemetry(client, handler);
        }

        private class TestEntity : StripeEntity<TestEntity>
        {
        }

        private class TestService : Service<TestEntity>
        {
            // Real usage should mirror this and use a static readonly list, instead of creating
            // a new list every time.
            private static readonly List<string> TestUsage = new List<string> { "llama", "bufo" };

            public TestService(IStripeClient client)
                : base(client)
            {
            }

            public virtual void MakeRequestWithUsage(RequestOptions requestOptions)
            {
                RequestOptions ro = requestOptions.Clone();
                ro.Usage = TestUsage;
                this.Request<TestEntity>(BaseAddress.Api, HttpMethod.Get, $"/v1/customers/cus_xyz", null, ro);
            }
        }

        private class FakeServer
        {
            private readonly object lockObject = new object();

            public TimeSpan Delay { get; set; } = TimeSpan.Zero;

            public int RequestCount { get; protected set; }

            public static FakeServer ForMockHandler(Mock<HttpClientHandler> mockHandler)
            {
                var fakeServer = new FakeServer();
                mockHandler.Protected()
                    .Setup<Task<HttpResponseMessage>>(
                        "SendAsync",
                        ItExpr.IsAny<HttpRequestMessage>(),
                        ItExpr.IsAny<CancellationToken>())
                    .Returns(fakeServer.NextResponse);
                return fakeServer;
            }

            public async Task<HttpResponseMessage> NextResponse()
            {
                string requestId;

                lock (this.lockObject)
                {
                    this.RequestCount += 1;
                    requestId = $"req_{this.RequestCount}";
                }

                await Task.Delay(this.Delay).ConfigureAwait(false);

                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Headers = { { "Request-Id", requestId } },
                    Content = new StringContent("{}", Encoding.UTF8),
                };
            }
        }

        private sealed class SlowBodyContent : HttpContent
        {
            private readonly byte[] body;
            private readonly TimeSpan delay;

            public SlowBodyContent(string body, TimeSpan delay)
            {
                this.body = Encoding.UTF8.GetBytes(body);
                this.delay = delay;
            }

            protected override async Task SerializeToStreamAsync(
                System.IO.Stream stream,
                System.Net.TransportContext context)
            {
                await Task.Delay(this.delay).ConfigureAwait(false);
                await stream.WriteAsync(this.body, 0, this.body.Length).ConfigureAwait(false);
            }

            protected override bool TryComputeLength(out long length)
            {
                length = this.body.Length;
                return true;
            }
        }
    }
}
