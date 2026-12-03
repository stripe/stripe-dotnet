namespace StripeTests
{
    using System;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Net.Http.Headers;
    using System.Text.Json;
    using System.Threading;
    using System.Threading.Tasks;
    using Moq;
    using Moq.Protected;
    using Newtonsoft.Json.Linq;
    using Stripe;
    using Xunit;

    public class SystemNetHttpClientTest : BaseStripeTest
    {
        // Raw SecurityProtocolType values, since some members are obsolete on modern .NET and
        // SystemDefault/Tls13 aren't in the net462 reference assemblies.
        private const SecurityProtocolType SystemDefault = (SecurityProtocolType)0;
        private const SecurityProtocolType Ssl3 = (SecurityProtocolType)48;
        private const SecurityProtocolType Tls10 = (SecurityProtocolType)192;
        private const SecurityProtocolType Tls12 = (SecurityProtocolType)3072;
        private const SecurityProtocolType Tls13 = (SecurityProtocolType)12288;

        public SystemNetHttpClientTest(MockHttpClientFixture mockHttpClientFixture)
            : base(mockHttpClientFixture)
        {
        }

        [Fact]
        public async Task MakeRequestAsync()
        {
            var responseMessage = new HttpResponseMessage(HttpStatusCode.OK);
            responseMessage.Content = new StringContent("Hello world!");
            this.MockHttpClientFixture.MockHandler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .Returns(Task.FromResult(responseMessage));
            var client = new SystemNetHttpClient(
                new HttpClient(this.MockHttpClientFixture.MockHandler.Object));
            var request = new StripeRequest(
                this.StripeClient,
                HttpMethod.Post,
                "/foo",
                null,
                null);

            var response = await client.MakeRequestAsync(request);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal("Hello world!", response.Content);
        }

        [Fact]
        public async Task MakeStreamingRequestAsync()
        {
            var responseMessage = new HttpResponseMessage(HttpStatusCode.OK);
            responseMessage.Content = new StringContent("Hello world!");
            this.MockHttpClientFixture.MockHandler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .Returns(Task.FromResult(responseMessage));
            var client = new SystemNetHttpClient(
                new HttpClient(this.MockHttpClientFixture.MockHandler.Object));
            var request = new StripeRequest(
                this.StripeClient,
                HttpMethod.Post,
                "/foo",
                null,
                null);

            var streamedResponse = await client.MakeStreamingRequestAsync(request);

            Assert.Equal(HttpStatusCode.OK, streamedResponse.StatusCode);

            var response = await streamedResponse.ToStripeResponseAsync();
            Assert.Equal("Hello world!", response.Content);
        }

        [Fact]
        public async Task UserAgentIncludesAppInfo()
        {
            var appInfo = new AppInfo
            {
                Name = "MyAwesomeApp",
                PartnerId = "pp_123",
                Version = "1.2.34",
                Url = "https://myawesomeapp.info",
            };

            var responseMessage = new HttpResponseMessage(HttpStatusCode.OK);
            responseMessage.Content = new StringContent("Hello world!");
            this.MockHttpClientFixture.MockHandler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .Returns(Task.FromResult(responseMessage));

            var client = new SystemNetHttpClient(
                httpClient: new HttpClient(this.MockHttpClientFixture.MockHandler.Object),
                appInfo: appInfo);
            var request = new StripeRequest(
                this.StripeClient,
                HttpMethod.Post,
                "/foo",
                null,
                null);
            await client.MakeRequestAsync(request);

            this.MockHttpClientFixture.MockHandler.Protected()
                .Verify(
                    "SendAsync",
                    Times.Once(),
                    ItExpr.Is<HttpRequestMessage>(m => this.VerifyHeaders(m.Headers)),
                    ItExpr.IsAny<CancellationToken>());
        }

        [Fact]
        public void CanInspectMaxNetworkRetries()
        {
            var client = new SystemNetHttpClient(
                httpClient: new HttpClient(this.MockHttpClientFixture.MockHandler.Object),
                maxNetworkRetries: 2);

            Assert.Equal(2, client.MaxNetworkRetries);
        }

        [Fact]
        public void CanInspectEnableTelemetry()
        {
            var client = new SystemNetHttpClient(
                httpClient: new HttpClient(this.MockHttpClientFixture.MockHandler.Object),
                enableTelemetry: true);

            Assert.True(client.EnableTelemetry);
        }

        [Fact]
        public async Task TelemetryIdIncludedInUserAgentHeader()
        {
            var responseMessage = new HttpResponseMessage(HttpStatusCode.OK);
            responseMessage.Content = new StringContent("Hello world!");
            this.MockHttpClientFixture.MockHandler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .Returns(Task.FromResult(responseMessage));

            var client = new SystemNetHttpClient(
                httpClient: new HttpClient(this.MockHttpClientFixture.MockHandler.Object),
                enableTelemetry: true);
            var request = new StripeRequest(
                this.StripeClient,
                HttpMethod.Post,
                "/foo",
                null,
                null);
            await client.MakeRequestAsync(request);

            this.MockHttpClientFixture.MockHandler.Protected()
                .Verify(
                    "SendAsync",
                    Times.Once(),
                    ItExpr.Is<HttpRequestMessage>(m => this.VerifyTelemetryIdHeader(m.Headers)),
                    ItExpr.IsAny<CancellationToken>());
        }

        [Fact]
        public async Task TelemetryIdAbsentFromUserAgentWhenTelemetryDisabled()
        {
            var responseMessage = new HttpResponseMessage(HttpStatusCode.OK);
            responseMessage.Content = new StringContent("Hello world!");
            this.MockHttpClientFixture.MockHandler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .Returns(Task.FromResult(responseMessage));

            var client = new SystemNetHttpClient(
                httpClient: new HttpClient(this.MockHttpClientFixture.MockHandler.Object),
                enableTelemetry: false);
            var request = new StripeRequest(
                this.StripeClient,
                HttpMethod.Post,
                "/foo",
                null,
                null);
            await client.MakeRequestAsync(request);

            this.MockHttpClientFixture.MockHandler.Protected()
                .Verify(
                    "SendAsync",
                    Times.Once(),
                    ItExpr.Is<HttpRequestMessage>(m => this.VerifyNoTelemetryIdHeader(m.Headers)),
                    ItExpr.IsAny<CancellationToken>());
        }

        [Fact]
        public void TestDetectAIAgent()
        {
            var result = SystemNetHttpClient.DetectAIAgent(
                key => key == "CLAUDECODE" ? "1" : null);
            Assert.Equal("claude_code", result);
        }

        [Fact]
        public void TestDetectAIAgentNoEnvVars()
        {
            var result = SystemNetHttpClient.DetectAIAgent(key => null);
            Assert.Equal(string.Empty, result);
        }

        [Fact]
        public void EnsureTls12EnabledLeavesSystemDefaultAlone()
        {
            // OR-ing Tls12 into SystemDefault (0) would cap the connection at TLS 1.2 and prevent
            // the OS from negotiating TLS 1.3.
            Assert.Equal(SystemDefault, SystemNetHttpClient.EnsureTls12Enabled(SystemDefault));
        }

        [Fact]
        public void EnsureTls12EnabledAddsTls12ToLegacyDefaults()
        {
            Assert.Equal(
                Ssl3 | Tls10 | Tls12,
                SystemNetHttpClient.EnsureTls12Enabled(Ssl3 | Tls10));
        }

        [Fact]
        public void EnsureTls12EnabledPreservesExplicitTls13()
        {
            Assert.Equal(Tls12 | Tls13, SystemNetHttpClient.EnsureTls12Enabled(Tls13));
            Assert.Equal(Tls12 | Tls13, SystemNetHttpClient.EnsureTls12Enabled(Tls12 | Tls13));
        }

        [Fact]
        public void TestDetectAIAgentFirstMatchWins()
        {
            var result = SystemNetHttpClient.DetectAIAgent(
                key => key == "CURSOR_AGENT" || key == "OPENCODE" ? "1" : null);
            Assert.Equal("cursor", result);
        }

        [Fact]
        public async Task AIAgentIncludedInHeaders()
        {
            var responseMessage = new HttpResponseMessage(HttpStatusCode.OK);
            responseMessage.Content = new StringContent("Hello world!");
            this.MockHttpClientFixture.MockHandler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .Returns(Task.FromResult(responseMessage));

            Environment.SetEnvironmentVariable("CLAUDECODE", "1");
            try
            {
                var client = new SystemNetHttpClient(
                    httpClient: new HttpClient(this.MockHttpClientFixture.MockHandler.Object));
                var request = new StripeRequest(
                    this.StripeClient,
                    HttpMethod.Post,
                    "/foo",
                    null,
                    null);
                await client.MakeRequestAsync(request);

                this.MockHttpClientFixture.MockHandler.Protected()
                    .Verify(
                        "SendAsync",
                        Times.Once(),
                        ItExpr.Is<HttpRequestMessage>(m => this.VerifyAIAgentHeaders(m.Headers)),
                        ItExpr.IsAny<CancellationToken>());
            }
            finally
            {
                Environment.SetEnvironmentVariable("CLAUDECODE", null);
            }
        }

        [Fact]
        public async Task UserAgentOmitsPlatformWhenTelemetryDisabled()
        {
            var responseMessage = new HttpResponseMessage(HttpStatusCode.OK);
            responseMessage.Content = new StringContent("Hello world!");
            this.MockHttpClientFixture.MockHandler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .Returns(Task.FromResult(responseMessage));

            var client = new SystemNetHttpClient(
                httpClient: new HttpClient(this.MockHttpClientFixture.MockHandler.Object),
                enableTelemetry: false);
            var request = new StripeRequest(
                this.StripeClient,
                HttpMethod.Post,
                "/foo",
                null,
                null);
            await client.MakeRequestAsync(request);

            this.MockHttpClientFixture.MockHandler.Protected()
                .Verify(
                    "SendAsync",
                    Times.Once(),
                    ItExpr.Is<HttpRequestMessage>(m => this.VerifyNoPlatformHeaders(m.Headers)),
                    ItExpr.IsAny<CancellationToken>());
        }

        private bool VerifyNoPlatformHeaders(HttpRequestHeaders headers)
        {
            var userAgentJson = JObject.Parse(headers.GetValues("X-Stripe-Client-User-Agent").First());

            Assert.Equal(".net", userAgentJson.Value<string>("lang"));
            Assert.Null(userAgentJson["platform"]);

            return true;
        }

        private bool VerifyHeaders(HttpRequestHeaders headers)
        {
            var userAgent = headers.UserAgent.ToString();
            using var doc = JsonDocument.Parse(headers.GetValues("X-Stripe-Client-User-Agent").First());
            var root = doc.RootElement;
            var appInfo = root.GetProperty("application");

            var userAgentJson = JObject.Parse(headers.GetValues("X-Stripe-Client-User-Agent").First());
            Assert.Contains("MyAwesomeApp/1.2.34 (https://myawesomeapp.info)", userAgent);

            Assert.Equal("MyAwesomeApp", appInfo.GetProperty("name").GetString());
            Assert.Equal("pp_123", appInfo.GetProperty("partner_id").GetString());
            Assert.Equal("1.2.34", appInfo.GetProperty("version").GetString());
            Assert.Equal("https://myawesomeapp.info", appInfo.GetProperty("url").GetString());

            Assert.Equal(".net", userAgentJson.Value<string>("lang"));
            Assert.NotEqual("?", userAgentJson.Value<string>("lang_version"));
            Assert.NotEqual("(unknown)", userAgentJson.Value<string>("lang_version"));
            Assert.NotEqual("unknown", userAgentJson.Value<string>("stripe_net_target_framework"));
            Assert.NotEqual("?", userAgentJson.Value<string>("platform"));
            Assert.NotEmpty(userAgentJson.Value<string>("bindings_version"));
            Assert.NotEmpty(userAgentJson.Value<string>("newtonsoft_json_version"));

            return true;
        }

        private bool VerifyAIAgentHeaders(HttpRequestHeaders headers)
        {
            var userAgent = headers.UserAgent.ToString();
            var userAgentJson = JObject.Parse(headers.GetValues("X-Stripe-Client-User-Agent").First());

            Assert.Contains("AIAgent/claude_code", userAgent);
            Assert.Equal("claude_code", userAgentJson.Value<string>("ai_agent"));

            return true;
        }

        private bool VerifyTelemetryIdHeader(HttpRequestHeaders headers)
        {
            var userAgentJson = JObject.Parse(headers.GetValues("X-Stripe-Client-User-Agent").First());
            var telemetryId = userAgentJson.Value<string>("telemetry_id");

            Assert.NotNull(telemetryId);
            Assert.Matches("^[0-9a-f]{32}$", telemetryId);

            return true;
        }

        private bool VerifyNoTelemetryIdHeader(HttpRequestHeaders headers)
        {
            var userAgentJson = JObject.Parse(headers.GetValues("X-Stripe-Client-User-Agent").First());

            Assert.Null(userAgentJson["telemetry_id"]);

            return true;
        }
    }
}
