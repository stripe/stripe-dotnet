namespace StripeTests
{
    using System.Net;
    using System.Threading;
    using System.Threading.Tasks;
    using Moq;
    using Newtonsoft.Json;
    using Stripe;
    using Xunit;

    using STJ = System.Text.Json.JsonSerializer;

    public class StripeClientSerializationTest : BaseStripeTest
    {
        private const string ClientApiKey = "sdk-serialization-client-test-key";
        private const string GlobalApiKey = "sdk-serialization-global-test-key";

        [Fact]
        public void ClientJsonOmitsApiKey()
        {
            var client = new StripeClient(ClientApiKey);
            var scopedClient = client.WithStripeContext(StripeContext.Parse("acct_123"));

            Assert.Equal(ClientApiKey, client.ApiKey);
            Assert.Equal(ClientApiKey, scopedClient.ApiKey);
            AssertApiKeyOmitted(client);
            AssertApiKeyOmitted<IStripeClient>(client);
            AssertApiKeyOmitted(scopedClient);
        }

        [Fact]
        public void GlobalClientAndServiceJsonOmitApiKeys()
        {
            var originalApiKey = StripeConfiguration.ApiKey;
            var originalClient = StripeConfiguration.StripeClient;

            try
            {
                StripeConfiguration.ApiKey = GlobalApiKey;
                var globalClient = StripeConfiguration.StripeClient;
                Assert.IsType<DefaultStripeClient>(globalClient);
                Assert.Equal(GlobalApiKey, globalClient.ApiKey);

                var client = new StripeClient(ClientApiKey);
                AssertApiKeyOmitted(globalClient);
                AssertApiKeyOmitted<object>(globalClient);
                AssertApiKeyOmitted(client);
                AssertApiKeyOmitted(client.V1.Customers);
            }
            finally
            {
                StripeConfiguration.ApiKey = originalApiKey;
                StripeConfiguration.StripeClient = originalClient;
            }
        }

        [Fact]
        public async Task ScopedClientStillSendsApiKey()
        {
            var httpClient = new Mock<IHttpClient>(MockBehavior.Strict);
            httpClient
                .Setup(c => c.MakeRequestAsync(It.IsAny<StripeRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new StripeResponse(HttpStatusCode.OK, null, "{\"id\":\"cus_123\"}"));
            var client = new StripeClient(ClientApiKey, httpClient: httpClient.Object)
                .WithStripeContext(StripeContext.Parse("acct_123"));

            await client.V1.Customers.GetAsync("cus_123");

            httpClient.Verify(
                c => c.MakeRequestAsync(
                    It.Is<StripeRequest>(r => r.AuthorizationHeader.ToString() == "Bearer " + ClientApiKey),
                    It.IsAny<CancellationToken>()),
                Times.Once());
        }

        private static void AssertApiKeyOmitted<T>(T value)
        {
            foreach (var json in new[] { STJ.Serialize(value), JsonConvert.SerializeObject(value) })
            {
                Assert.Contains("\"ApiBase\"", json);
                Assert.DoesNotContain("\"ApiKey\"", json);
                Assert.DoesNotContain(ClientApiKey, json);
                Assert.DoesNotContain(GlobalApiKey, json);
            }
        }
    }
}
