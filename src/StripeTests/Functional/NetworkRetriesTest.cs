namespace StripeTests
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Reflection;
    using System.Text;
    using System.Threading;
    using System.Threading.Tasks;
    using Moq.Protected;
    using Stripe;
    using Xunit;

    public class NetworkRetriesTest : BaseStripeTest
    {
        public NetworkRetriesTest(MockHttpClientFixture mockHttpClientFixture)
            : base(mockHttpClientFixture)
        {
            var httpClient = new SystemNetHttpClient(
                httpClient: new System.Net.Http.HttpClient(
                    this.MockHttpClientFixture.MockHandler.Object),
                maxNetworkRetries: 2)
            {
                NetworkRetriesSleep = false,
            };
            this.StripeClient = new StripeClient("sk_test_123", httpClient: httpClient);
        }

        private new IStripeClient StripeClient { get; }

        /* We really should be testing the behavior when the response has a `Stripe-Should-Retry`
         * header, however .NET makes it basically impossible to test this because:
         * 1. `HttpResponseMessage` doesn't let you set `Headers`, and
         * 2. `HttpResponseHeaders` is a sealed class with no public constructor.
         */

        [Fact]
        public void RetryOnConflict()
        {
            this.MockHttpClientFixture.MockHandler.Protected()
                .SetupSequence<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .Returns(Task.FromResult(
                    new HttpResponseMessage(HttpStatusCode.Conflict)
                    {
                        Content = new StringContent("{}", Encoding.UTF8),
                    }))
                .Returns(Task.FromResult(
                    new HttpResponseMessage(HttpStatusCode.OK)
                    {
                        Content = new StringContent("{}", Encoding.UTF8),
                    }))
                .Throws(new StripeTestException("Unexpected invocation"));

            var service = new BalanceService(this.StripeClient);
            var balance = service.Get();

            Assert.NotNull(balance);
            Assert.Equal(1, balance.StripeResponse.NumRetries);
        }

        [Fact]
        public void RetryOnServiceUnavailable()
        {
            this.MockHttpClientFixture.MockHandler.Protected()
                .SetupSequence<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .Returns(Task.FromResult(
                    new HttpResponseMessage(HttpStatusCode.ServiceUnavailable)
                    {
                        Content = new StringContent("{}", Encoding.UTF8),
                    }))
                .Returns(Task.FromResult(
                    new HttpResponseMessage(HttpStatusCode.OK)
                    {
                        Content = new StringContent("{}", Encoding.UTF8),
                    }))
                .Throws(new StripeTestException("Unexpected invocation"));

            var service = new BalanceService(this.StripeClient);
            var balance = service.Get();

            Assert.NotNull(balance);
            Assert.Equal(1, balance.StripeResponse.NumRetries);
        }

        [Fact]
        public void RetryOnInternalServerError()
        {
            this.MockHttpClientFixture.MockHandler.Protected()
                .SetupSequence<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .Returns(Task.FromResult(
                    new HttpResponseMessage(HttpStatusCode.InternalServerError)
                    {
                        Content = new StringContent("{}", Encoding.UTF8),
                    }))
                .Returns(Task.FromResult(
                    new HttpResponseMessage(HttpStatusCode.OK)
                    {
                        Content = new StringContent("{}", Encoding.UTF8),
                    }))
                .Throws(new StripeTestException("Unexpected invocation"));

            var service = new BalanceService(this.StripeClient);
            var balance = service.Get();

            Assert.NotNull(balance);
            Assert.Equal(1, balance.StripeResponse.NumRetries);
        }

        [Fact]
        public void RetryOnHttpRequestException()
        {
            this.MockHttpClientFixture.MockHandler.Protected()
                .SetupSequence<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .Throws(new HttpRequestException("Connection error"))
                .Returns(Task.FromResult(
                    new HttpResponseMessage(HttpStatusCode.OK)
                    {
                        Content = new StringContent("{}", Encoding.UTF8),
                    }))
                .Throws(new StripeTestException("Unexpected invocation"));

            var service = new BalanceService(this.StripeClient);
            var balance = service.Get();

            Assert.NotNull(balance);
            Assert.Equal(1, balance.StripeResponse.NumRetries);
        }

        [Fact]
        public void RethrowHttpRequestExceptionAfterAllAttempts()
        {
            this.MockHttpClientFixture.MockHandler.Protected()
                .SetupSequence<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .Throws(new HttpRequestException("Connection error 1"))
                .Throws(new HttpRequestException("Connection error 2"))
                .Throws(new HttpRequestException("Connection error 3"))
                .Throws(new StripeTestException("Unexpected invocation"));

            var service = new BalanceService(this.StripeClient);
            var exception = Assert.Throws<HttpRequestException>(() => service.Get());

            Assert.NotNull(exception);
            Assert.Equal("Connection error 3", exception.Message);
        }

        [Fact]
        public void RetryOnTimeout()
        {
            this.MockHttpClientFixture.MockHandler.Protected()
                .SetupSequence<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .Throws(new OperationCanceledException("Timeout"))
                .Returns(Task.FromResult(
                    new HttpResponseMessage(HttpStatusCode.OK)
                    {
                        Content = new StringContent("{}", Encoding.UTF8),
                    }))
                .Throws(new StripeTestException("Unexpected invocation"));

            var service = new BalanceService(this.StripeClient);
            var balance = service.Get();

            Assert.NotNull(balance);
            Assert.Equal(1, balance.StripeResponse.NumRetries);
        }

        [Fact]
        public void RethrowTimeoutExceptionAfterAllAttempts()
        {
            this.MockHttpClientFixture.MockHandler.Protected()
                .SetupSequence<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .Throws(new TaskCanceledException("Timeout 1"))
                .Throws(new TaskCanceledException("Timeout 2"))
                .Throws(new TaskCanceledException("Timeout 3"))
                .Throws(new StripeTestException("Unexpected invocation"));

            var service = new BalanceService(this.StripeClient);
            var exception = Assert.Throws<TaskCanceledException>(() => service.Get());

            Assert.NotNull(exception);

            Assert.Equal("Timeout 3", exception.Message);
        }

        [Fact]
        public async Task DoNotRetryOnCancel()
        {
            var requestCount = 0;
            this.MockHttpClientFixture.MockHandler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .Returns<HttpRequestMessage, CancellationToken>(async (_, t) =>
                    {
                        requestCount += 1;
                        await Task.Delay(TimeSpan.FromSeconds(1), t).ConfigureAwait(false);
                        return new HttpResponseMessage(HttpStatusCode.OK)
                        {
                            Content = new StringContent("{}", Encoding.UTF8),
                        };
                    });

            var service = new BalanceService(this.StripeClient);
            var source = new CancellationTokenSource();
            source.CancelAfter(TimeSpan.FromMilliseconds(10));
            await Assert.ThrowsAsync<TaskCanceledException>(async () =>
                await service.GetAsync(null, source.Token));

            Assert.Equal(1, requestCount);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void RetriedV1PostReusesIdempotencyKey(bool connectionError)
        {
            var requests = this.FailOnceThenSucceed(connectionError);

            var service = new CustomerService(this.StripeClient);
            var customer = service.Create(new CustomerCreateOptions());

            Assert.Equal(1, customer.StripeResponse.NumRetries);
            AssertSameIdempotencyKey(requests, null);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void RetriedV2PostReusesIdempotencyKey(bool connectionError)
        {
            var requests = this.FailOnceThenSucceed(connectionError);

            var service = new Stripe.V2.Core.AccountService(this.StripeClient);
            var account = service.Create(new Stripe.V2.Core.AccountCreateOptions());

            Assert.Equal(1, account.StripeResponse.NumRetries);
            AssertSameIdempotencyKey(requests, null);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void RetriedPostReusesCallerSuppliedIdempotencyKey(bool connectionError)
        {
            var requests = this.FailOnceThenSucceed(connectionError);

            var service = new CustomerService(this.StripeClient);
            var customer = service.Create(
                new CustomerCreateOptions(),
                new RequestOptions { IdempotencyKey = "caller_supplied_key" });

            Assert.Equal(1, customer.StripeResponse.NumRetries);
            AssertSameIdempotencyKey(requests, "caller_supplied_key");
        }

        /// <summary>
        /// Asserts that there were two attempts and that both sent the same non-empty
        /// Idempotency-Key, equal to <paramref name="expectedKey"/> when one is given.
        /// </summary>
        private static void AssertSameIdempotencyKey(List<HttpRequestMessage> requests, string expectedKey)
        {
            Assert.Equal(2, requests.Count);
            var keys = requests.Select(r => r.Headers.GetValues("Idempotency-Key").Single()).ToList();
            Assert.False(string.IsNullOrEmpty(keys[0]));
            Assert.Equal(keys[0], keys[1]);
            if (expectedKey != null)
            {
                Assert.Equal(expectedKey, keys[0]);
            }
        }

        /// <summary>
        /// Sets up the mock handler to fail the first attempt with a retryable error (a
        /// connection error or a 503) and answer the next with a 200, recording every request.
        /// </summary>
        /// <param name="connectionError">Whether the first attempt fails with a connection error rather than a 503.</param>
        /// <returns>The list the requests are recorded into.</returns>
        private List<HttpRequestMessage> FailOnceThenSucceed(bool connectionError)
        {
            var requests = new List<HttpRequestMessage>();
            this.MockHttpClientFixture.MockHandler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .Returns<HttpRequestMessage, CancellationToken>((request, _) =>
                {
                    requests.Add(request);
                    if (requests.Count == 1 && connectionError)
                    {
                        throw new HttpRequestException("Connection error");
                    }

                    var status = requests.Count == 1 ? HttpStatusCode.ServiceUnavailable : HttpStatusCode.OK;
                    return Task.FromResult(new HttpResponseMessage(status)
                    {
                        Content = new StringContent("{}", Encoding.UTF8),
                    });
                });
            return requests;
        }
    }
}
