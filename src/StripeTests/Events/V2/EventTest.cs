namespace StripeTests.V2
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net.Http;
    using System.Security.Cryptography;
    using System.Text;
    using System.Threading;
    using System.Threading.Tasks;
    using Moq;
    using Moq.Protected;
    using Stripe;
    using Stripe.Billing;
    using Stripe.Events;
    using Stripe.Infrastructure;
    using Stripe.V2;
    using Xunit;
    using STJ = System.Text.Json;

    public class EventTest : BaseStripeTest
    {
        public static readonly string WebhookSecret = "whsec_test_secret";
        private static readonly string Scheme = "v1";

        private static string v2UnknownEventPayload =
            @"{
                  ""id"": ""evt_234"",
                  ""object"": ""v2.core.event"",
                  ""type"": ""this.event.doesnt.exist"",
                  ""created"": ""2022-02-15T00:27:45.330Z"",
                  ""livemode"": true,
                  ""related_object"": {
                    ""id"": ""fa_123"",
                    ""type"": ""financial_account"",
                    ""url"": ""/v2/financial_accounts/fa_123"",
                    ""stripe_context"": ""acct_123""
                  },
                  ""data"": {
                    ""v1_event_id"": ""evt_789"",
                    ""enabled_features"": [""foo""]
                  }
              }";

        // Note: yes the event type says v1; this is a v2 style event with a v1 event
        // payload that does not have a related object
        private static string v2KnownEventNoRelatedObjectPayload =
            @"{
                ""id"": ""evt_234"",
                ""object"": ""v2.core.event"",
                ""type"": ""v1.billing.meter.no_meter_found"",
                ""created"": ""2022-02-15T00:27:45.330Z"",
                ""livemode"": true
              }";

        private static string v2KnownEventPayload =
            @"{
                ""id"": ""evt_234"",
                ""object"": ""v2.core.event"",
                ""type"": ""v1.billing.meter.error_report_triggered"",
                ""created"": ""2022-02-15T00:27:45.330Z"",
                ""context"": ""context 123"",
                ""livemode"": true,
                ""related_object"": {
                  ""id"": ""me_123"",
                  ""type"": ""billing.meter"",
                  ""url"": ""/v1/billing/meters/me_123"",
                  ""stripe_context"": ""acct_123""
                }
              }";

        // A platform-owned event: same as v2KnownEventPayload, but with no context.
        private static string v2KnownPlatformEventPayload =
            @"{
                ""id"": ""evt_234"",
                ""object"": ""v2.core.event"",
                ""type"": ""v1.billing.meter.error_report_triggered"",
                ""created"": ""2022-02-15T00:27:45.330Z"",
                ""livemode"": true,
                ""related_object"": {
                  ""id"": ""me_123"",
                  ""type"": ""billing.meter"",
                  ""url"": ""/v1/billing/meters/me_123""
                }
              }";

        private static string v2KnownEventWithDataPayload =
            @"{
                  ""id"": ""evt_234"",
                  ""object"": ""v2.core.event"",
                  ""type"": ""v1.billing.meter.error_report_triggered"",
                  ""created"": ""2022-02-15T00:27:45.330Z"",
                  ""context"": ""context 123"",
                  ""livemode"": true,
                  ""related_object"": {
                    ""id"": ""me_123"",
                    ""type"": ""billing.meter"",
                    ""url"": ""/v1/billing/meters/me_123"",
                    ""stripe_context"": ""acct_123""
                  },
                  ""data"": {
                    ""developer_message_summary"": ""bar"",
                    ""reason"": {
                      ""error_count"": 1,
                      ""error_types"": [
                        {
                          ""code"": ""meter_event_invalid_value"",
                          ""error_count"": 1,
                          ""sample_errors"": [
                            {
                              ""error_message"": ""choose better"",
                              ""request"": {
                                  ""identifier"": ""a""
                              }
                            }
                          ]
                        }
                      ]
                    }
                  }
                }";

        private static string v2KnownEventLivemodeFalsePayload =
            @"{
                ""id"": ""evt_234"",
                ""object"": ""v2.core.event"",
                ""type"": ""v1.billing.meter.no_meter_found"",
                ""created"": ""2022-02-15T00:27:45.330Z"",
                ""livemode"": false
              }";

        private static string v2KnownEventWithReasonPayload =
            @"{
                ""id"": ""evt_234"",
                ""object"": ""v2.core.event"",
                ""type"": ""v1.billing.meter.no_meter_found"",
                ""created"": ""2022-02-15T00:27:45.330Z"",
                ""livemode"": true,
                ""reason"": {
                    ""type"": ""a.b.c"",
                    ""request"": {
                        ""id"": ""r_123"",
                        ""idempotency_key"": ""key""
                    }
                }
              }";

        private static string singletonRelatedObjectPayload =
            @"{
                ""type"": ""billing.meter"",
                ""url"": ""/v1/billing/meters/me_123""
              }";

        private static string meterPayload =
            @"{
                ""id"": ""meter_123"",
                ""object"": ""billing.meter""
              }";

        private StripeClient stripeClient;

        public EventTest(MockHttpClientFixture mockHttpClientFixture)
            : base(mockHttpClientFixture)
        {
            this.stripeClient = this.StripeClient as StripeClient;
        }

        private static string ComputeHmacSha256(string secret, string message)
        {
            byte[] keyBytes = Encoding.UTF8.GetBytes(secret);
            byte[] messageBytes = Encoding.UTF8.GetBytes(message);

            using var hmac = new HMACSHA256(keyBytes);
            byte[] hashBytes = hmac.ComputeHash(messageBytes);
            return StringUtils.ToHexString(hashBytes);
        }

        /// <summary>
        /// Asserts that every recorded request was scoped to the event's own context: a
        /// platform-owned event sends neither Stripe-Account nor Stripe-Context, and an event
        /// with a context sends only that context.
        /// </summary>
        private static void AssertScopedToEventContext(List<HttpRequestMessage> requests, bool platformOwned)
        {
            Assert.NotEmpty(requests);
            foreach (var request in requests)
            {
                Assert.False(request.Headers.Contains("Stripe-Account"), $"unexpected Stripe-Account header on {request.RequestUri}");
                if (platformOwned)
                {
                    Assert.False(request.Headers.Contains("Stripe-Context"), $"unexpected Stripe-Context header on {request.RequestUri}");
                }
                else
                {
                    Assert.Equal(new[] { "context 123" }, request.Headers.GetValues("Stripe-Context"));
                }
            }
        }

        /// <summary>
        /// Generates a Stripe-Signature header.
        /// </summary>
        /// <param name="payload">JSON payload to sign.</param>
        /// <returns>The contents of the generated header.</returns>
        public static string GenerateSigHeader(string payload)
        {
            long timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

            string signature = ComputeHmacSha256(WebhookSecret, $"{timestamp}.{payload}");
            string header = $"t={timestamp},{Scheme}={signature}";
            return header;
        }

        /// <summary>
        /// Parse a EventNotification payload. This uses StripeClient.ParseEventNotification to
        /// parse a EventNotification and then uses the method to retrieve the full Event.
        /// </summary>
        /// <param name="payload">The json payload to parse.</param>
        /// <returns>A V2.Core.Event derived class.</returns>
        private Stripe.V2.Core.Event DoParseSignedEventAndFetch(string payload)
        {
            this.MockHttpClientFixture.MockHandler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    Content = new StringContent(payload),
                });

            var bte = this.DoParseSignedEventNotification(payload);

            // fetch full event
            return bte.FetchEvent<Stripe.V2.Core.Event>();
        }

        /// <summary>
        /// Parse a EventNotification payload. This uses StripeClient.ParseEventNotification to
        /// parse a EventNotification and then uses the EventService.
        /// </summary>
        /// <param name="payload">The json payload to parse.</param>
        /// <returns>An EventNotification derived class.</returns>
        private Stripe.V2.Core.EventNotification DoParseSignedEventNotification(string payload)
        {
            var notif = this.stripeClient.ParseEventNotification(payload, GenerateSigHeader(payload), WebhookSecret);

            // Check to make sure this parsed the payload correctly
            Assert.NotNull(notif.Id);
            return notif;
        }

        /// <summary>
        /// Helper for asserting an object is of a type and casting to that type, all in one go.
        /// </summary>
        /// <typeparam name="T">The type your object should be.</typeparam>
        /// <param name="o">Your object.</param>
        /// <returns>The input object, cast to type T.</returns>
        private T AssertAndCast<T>(object o)
        {
            Assert.IsType<T>(o);
            return (T)o;
        }

        /// <summary>
        /// Sets up the mock http client to answer any request with the given payload.
        /// </summary>
        /// <param name="payload">The json payload to respond with.</param>
        private void MockResponse(string payload)
        {
            this.MockHttpClientFixture.MockHandler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    Content = new StringContent(payload),
                });
        }

        /// <summary>
        /// Builds a client configured with a Stripe-Account, wired to the shared mock HTTP
        /// handler. Used to verify that an event's own context-scoping clears a stale account
        /// the client was otherwise configured with.
        /// </summary>
        /// <param name="stripeAccount">The Stripe-Account to configure the client with.</param>
        private StripeClient BuildClientWithStripeAccount(string stripeAccount)
        {
            var httpClient = new SystemNetHttpClient(new HttpClient(this.MockHttpClientFixture.MockHandler.Object));
            return new StripeClient(new StripeClientOptions
            {
                ApiKey = "sk_test_123",
                StripeAccount = stripeAccount,
                HttpClient = httpClient,
            });
        }

        /// <summary>
        /// Builds a client configured with both a default Stripe-Account and a default
        /// Stripe-Context, wired to the shared mock HTTP handler.
        /// </summary>
        private StripeClient BuildClientWithDefaultAccountAndContext()
        {
            var httpClient = new SystemNetHttpClient(new HttpClient(this.MockHttpClientFixture.MockHandler.Object));
            return new StripeClient(new StripeClientOptions
            {
                ApiKey = "sk_test_123",
                StripeAccount = "acct_default",
                StripeContext = "ctx_default",
                HttpClient = httpClient,
            });
        }

        /// <summary>
        /// Sets up the mock http client to answer any request with the given payload, recording
        /// every request it receives from now on.
        /// </summary>
        /// <param name="payload">The json payload to respond with.</param>
        /// <returns>The list the requests are recorded into.</returns>
        private List<HttpRequestMessage> CaptureRequests(string payload)
        {
            var requests = new List<HttpRequestMessage>();
            this.MockHttpClientFixture.MockHandler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .Callback<HttpRequestMessage, CancellationToken>((request, _) => requests.Add(request))
                .ReturnsAsync(() => new HttpResponseMessage
                {
                    Content = new StringContent(payload),
                });
            return requests;
        }

        [Fact]
        public void ParseEventNotificationWithoutRelatedObject()
        {
            var eventNotif = this.stripeClient.ParseEventNotification(v2KnownEventNoRelatedObjectPayload, GenerateSigHeader(v2KnownEventNoRelatedObjectPayload), WebhookSecret);
            Assert.NotNull(eventNotif);
            Assert.Equal("evt_234", eventNotif.Id);
            Assert.Equal("v2.core.event", eventNotif.Object);
            Assert.Equal("v1.billing.meter.no_meter_found", eventNotif.Type);
            Assert.Equal(new DateTime(2022, 2, 15, 0, 27, 45, 330, DateTimeKind.Utc), eventNotif.Created);
            Assert.True(eventNotif.Livemode);
            Assert.Null(eventNotif.Context);
        }

        [Fact]
        public void ParseEventNotificationWithRelatedObject()
        {
            var eventNotif = this.stripeClient.ParseEventNotification(v2KnownEventPayload, GenerateSigHeader(v2KnownEventPayload), WebhookSecret);
            Assert.NotNull(eventNotif);
            Assert.Equal("evt_234", eventNotif.Id);
            Assert.Equal("v1.billing.meter.error_report_triggered", eventNotif.Type);
            Assert.Equal(new DateTime(2022, 2, 15, 0, 27, 45, 330, DateTimeKind.Utc), eventNotif.Created);
            Assert.True(eventNotif.Livemode);
            Assert.Equal("context 123", eventNotif.Context);
            var evt = this.AssertAndCast<V1BillingMeterErrorReportTriggeredEventNotification>(eventNotif);

            Assert.NotNull(evt.RelatedObject);
            Assert.Equal("me_123", evt.RelatedObject.Id);
            Assert.Equal("billing.meter", evt.RelatedObject.Type);
            Assert.Equal("/v1/billing/meters/me_123", evt.RelatedObject.Url);
        }

        [Fact]
        public void ParseUnknownEvent()
        {
            var notif = this.DoParseSignedEventNotification(v2UnknownEventPayload);
            var stripeEvent = this.AssertAndCast<UnknownEventNotification>(notif);

            Assert.NotNull(stripeEvent);
            Assert.Equal("evt_234", stripeEvent.Id);
            Assert.Equal("this.event.doesnt.exist", stripeEvent.Type);
            Assert.Equal(new DateTime(2022, 2, 15, 0, 27, 45, 330, DateTimeKind.Utc), stripeEvent.Created);
        }

        [Fact]
        public void ParseEventNotificationWithLivemodeFalse()
        {
            var eventNotif = this.stripeClient.ParseEventNotification(v2KnownEventLivemodeFalsePayload, GenerateSigHeader(v2KnownEventLivemodeFalsePayload), WebhookSecret);
            Assert.NotNull(eventNotif);
            Assert.Equal("evt_234", eventNotif.Id);
            Assert.Equal("v1.billing.meter.no_meter_found", eventNotif.Type);
            Assert.Equal(new DateTime(2022, 2, 15, 0, 27, 45, 330, DateTimeKind.Utc), eventNotif.Created);
            Assert.False(eventNotif.Livemode);
            Assert.Null(eventNotif.Context);
        }

        [Fact]
        public void ParseEventNotificationWithReason()
        {
            var eventNotif = this.stripeClient.ParseEventNotification(v2KnownEventWithReasonPayload, GenerateSigHeader(v2KnownEventWithReasonPayload), WebhookSecret);
            Assert.NotNull(eventNotif);
            Assert.Equal("evt_234", eventNotif.Id);
            Assert.Equal("v1.billing.meter.no_meter_found", eventNotif.Type);
            Assert.Equal(new DateTime(2022, 2, 15, 0, 27, 45, 330, DateTimeKind.Utc), eventNotif.Created);
            Assert.True(eventNotif.Livemode);
            Assert.Null(eventNotif.Context);

            Assert.NotNull(eventNotif.Reason);
            Assert.Equal("a.b.c", eventNotif.Reason.Type);
            Assert.Equal("r_123", eventNotif.Reason.Request.Id);
            Assert.Equal("key", eventNotif.Reason.Request.IdempotencyKey);
        }

        [Fact]
        public void ParseEventNotificationWithInvalidSignature()
        {
            var exception = Assert.Throws<StripeException>(() => this.stripeClient.ParseEventNotification(v2UnknownEventPayload, "invalid signature", WebhookSecret));

            Assert.Matches("header format is unexpected", exception.Message);
        }

        [Fact]
        public void RejectV1PayloadInParseEventNotification()
        {
            var v1Payload = @"{
                ""id"": ""evt_123"",
                ""object"": ""event"",
                ""type"": ""customer.created"",
                ""api_version"": ""2017-05-25"",
                ""created"": 1533204620,
                ""livemode"": false
            }";

            var exception = Assert.Throws<ArgumentException>(() =>
                this.stripeClient.ParseEventNotification(
                    v1Payload,
                    GenerateSigHeader(v1Payload),
                    WebhookSecret));

            Assert.Contains("ConstructEvent", exception.Message);
        }

        [Fact]
        public void ParseUnknownEventDirectly()
        {
            var stripeEvent = JsonUtils.DeserializeObject<Stripe.V2.Core.Event>(v2UnknownEventPayload);
            Assert.NotNull(stripeEvent);
            Assert.Equal("evt_234", stripeEvent.Id);
            Assert.Equal("v2.core.event", stripeEvent.Object);
            Assert.Equal("this.event.doesnt.exist", stripeEvent.Type);
            Assert.Equal(new DateTime(2022, 2, 15, 0, 27, 45, 330, DateTimeKind.Utc), stripeEvent.Created);
            Assert.Null(stripeEvent.Requestor);
        }

        [Fact]
        public void ParseKnownEvent()
        {
            var stripeEvent = this.DoParseSignedEventAndFetch(v2KnownEventPayload);
            Assert.NotNull(stripeEvent);
            Assert.True(stripeEvent is V1BillingMeterErrorReportTriggeredEvent);

            // The requestor isn't the same instance once the event carries its own context: it's
            // scoped to that context (see LiveApiRequestor.WithStripeContext) rather than being
            // literally the client's requestor.
            var requestor = Assert.IsType<LiveApiRequestor>(stripeEvent.Requestor);
            Assert.Equal(this.stripeClient.ApiKey, requestor.ApiKey);
            Assert.Equal("context 123", requestor.CurrentStripeContext?.ToString());
        }

        [Fact]
        public void ParseEventData()
        {
            var parsed = this.DoParseSignedEventAndFetch(v2KnownEventWithDataPayload);
            var stripeEvent = this.AssertAndCast<V1BillingMeterErrorReportTriggeredEvent>(parsed);

            var eventData = stripeEvent.Data;
            Assert.NotNull(eventData);

#pragma warning disable xUnit2013 // Do not use equality check to check for collection size.
            Assert.Equal("bar", eventData.DeveloperMessageSummary);
            Assert.Equal(1, eventData.Reason.ErrorCount);
            Assert.Equal(1, eventData.Reason.ErrorTypes.Count);
            Assert.Equal("meter_event_invalid_value", eventData.Reason.ErrorTypes[0].Code);
            Assert.Equal(1, eventData.Reason.ErrorTypes[0].ErrorCount);
            Assert.Equal(1, eventData.Reason.ErrorTypes[0].SampleErrors.Count);
            Assert.Equal("choose better", eventData.Reason.ErrorTypes[0].SampleErrors[0].ErrorMessage);
            Assert.Equal("a", eventData.Reason.ErrorTypes[0].SampleErrors[0].Request.Identifier);
#pragma warning restore xUnit2013 // Do not use equality check to check for collection size.
        }

        [Fact]
        public void FetchRelatedObject()
        {
            var parsed = this.DoParseSignedEventAndFetch(v2KnownEventPayload);
            var stripeEvent = this.AssertAndCast<V1BillingMeterErrorReportTriggeredEvent>(parsed);

            var relatedObjectPayload = @"
            {
                ""id"": ""meter_123"",
                ""object"": ""billing.meter""
            }";
            this.MockHttpClientFixture.MockHandler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    Content = new StringContent(relatedObjectPayload),
                });
            var relatedObject = stripeEvent.FetchRelatedObject();
            Assert.Equal("meter_123", relatedObject.Id);
            Assert.Equal("billing.meter", relatedObject.Object);
        }

        [Fact]
        public async Task FetchRelatedObjectDoesNotLeakStaleStripeAccount()
        {
            // The event was retrieved (directly, not via a webhook) through a client configured
            // with a default Stripe-Account. That account must not ride along when fetching the
            // event's related object alongside the event's own context.
            var client = this.BuildClientWithStripeAccount("acct_stale");
            this.MockResponse(v2KnownEventPayload);

            var v2EventService = new Stripe.V2.Core.EventService(client);
            var v2Event = await v2EventService.GetAsync("evt_234");
            var stripeEvent = this.AssertAndCast<V1BillingMeterErrorReportTriggeredEvent>(v2Event);

            var relatedObjectPayload = @"
            {
                ""id"": ""meter_123"",
                ""object"": ""billing.meter""
            }";
            this.MockResponse(relatedObjectPayload);
            var relatedObject = stripeEvent.FetchRelatedObject();
            Assert.Equal("meter_123", relatedObject.Id);

            this.MockHttpClientFixture.MockHandler.Protected()
                .Verify<Task<HttpResponseMessage>>(
                    "SendAsync",
                    Times.AtLeastOnce(),
                    ItExpr.Is<HttpRequestMessage>(m =>
                        !m.Headers.Contains("Stripe-Account") &&
                        m.Headers.Contains("Stripe-Context") &&
                        m.Headers.GetValues("Stripe-Context").First() == "context 123"),
                    ItExpr.IsAny<CancellationToken>());
        }

        [Fact]
        public void FetchRelatedObjectFromNotif()
        {
            var notif = this.DoParseSignedEventNotification(v2KnownEventPayload);
            var evt = this.AssertAndCast<V1BillingMeterErrorReportTriggeredEventNotification>(notif);

            Assert.IsType<StripeContext>(evt.Context);

            var relatedObjectPayload = @"
            {
                ""id"": ""meter_123"",
                ""object"": ""billing.meter""
            }";
            this.MockHttpClientFixture.MockHandler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    Content = new StringContent(relatedObjectPayload),
                });
            var relatedObject = evt.FetchRelatedObject();
            Assert.IsType<Meter>(relatedObject);

            Assert.Equal("meter_123", relatedObject.Id);
            Assert.Equal("billing.meter", relatedObject.Object);

            this.MockHttpClientFixture.MockHandler.Protected()
                .Verify<Task<HttpResponseMessage>>(
                    "SendAsync",
                    Times.AtLeastOnce(),
                    ItExpr.Is<HttpRequestMessage>(m =>
                        m.Headers.Contains("Stripe-Request-Trigger") &&
                        m.Headers.GetValues("Stripe-Request-Trigger").First() == "event=evt_234"),
                    ItExpr.IsAny<CancellationToken>());
        }

        [Fact]
        public void FetchEventFromNotifDoesNotLeakStaleStripeAccount()
        {
            // The notification was parsed through a client configured with a default
            // Stripe-Account. That account must not ride along when fetching the full event
            // alongside the event's own context.
            var client = this.BuildClientWithStripeAccount("acct_stale");
            var notif = client.ParseEventNotification(v2KnownEventPayload, GenerateSigHeader(v2KnownEventPayload), WebhookSecret);

            this.MockResponse(v2KnownEventPayload);
            var fetched = notif.FetchEvent<Stripe.V2.Core.Event>();
            Assert.NotNull(fetched);

            this.MockHttpClientFixture.MockHandler.Protected()
                .Verify<Task<HttpResponseMessage>>(
                    "SendAsync",
                    Times.AtLeastOnce(),
                    ItExpr.Is<HttpRequestMessage>(m =>
                        !m.Headers.Contains("Stripe-Account") &&
                        m.Headers.Contains("Stripe-Context") &&
                        m.Headers.GetValues("Stripe-Context").First() == "context 123"),
                    ItExpr.IsAny<CancellationToken>());
        }

        [Fact]
        public void FetchRelatedObjectFromNotifDoesNotLeakStaleStripeAccount()
        {
            // Same as above, but for FetchRelatedObject instead of FetchEvent.
            var client = this.BuildClientWithStripeAccount("acct_stale");
            var notif = client.ParseEventNotification(v2KnownEventPayload, GenerateSigHeader(v2KnownEventPayload), WebhookSecret);
            var evt = this.AssertAndCast<V1BillingMeterErrorReportTriggeredEventNotification>(notif);

            var relatedObjectPayload = @"
            {
                ""id"": ""meter_123"",
                ""object"": ""billing.meter""
            }";
            this.MockResponse(relatedObjectPayload);
            var relatedObject = evt.FetchRelatedObject();
            Assert.Equal("meter_123", relatedObject.Id);

            this.MockHttpClientFixture.MockHandler.Protected()
                .Verify<Task<HttpResponseMessage>>(
                    "SendAsync",
                    Times.AtLeastOnce(),
                    ItExpr.Is<HttpRequestMessage>(m =>
                        !m.Headers.Contains("Stripe-Account") &&
                        m.Headers.Contains("Stripe-Context") &&
                        m.Headers.GetValues("Stripe-Context").First() == "context 123"),
                    ItExpr.IsAny<CancellationToken>());
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task FetchEventFromNotifIsScopedToEventContext(bool platformOwned)
        {
            var payload = platformOwned ? v2KnownPlatformEventPayload : v2KnownEventPayload;
            var client = this.BuildClientWithDefaultAccountAndContext();
            var notif = this.AssertAndCast<V1BillingMeterErrorReportTriggeredEventNotification>(
                client.ParseEventNotification(payload, GenerateSigHeader(payload), WebhookSecret));

            var requests = this.CaptureRequests(payload);
            var fetched = await notif.FetchEventAsync();
            Assert.Equal("evt_234", fetched.Id);
            AssertScopedToEventContext(requests, platformOwned);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task FetchRelatedObjectFromNotifIsScopedToEventContext(bool platformOwned)
        {
            var payload = platformOwned ? v2KnownPlatformEventPayload : v2KnownEventPayload;
            var client = this.BuildClientWithDefaultAccountAndContext();
            var notif = this.AssertAndCast<V1BillingMeterErrorReportTriggeredEventNotification>(
                client.ParseEventNotification(payload, GenerateSigHeader(payload), WebhookSecret));

            var requests = this.CaptureRequests(meterPayload);
            var relatedObject = await notif.FetchRelatedObjectAsync();
            Assert.Equal("meter_123", relatedObject.Id);
            AssertScopedToEventContext(requests, platformOwned);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task FetchRelatedObjectFromFetchedEventIsScopedToEventContext(bool platformOwned)
        {
            var payload = platformOwned ? v2KnownPlatformEventPayload : v2KnownEventPayload;
            var client = this.BuildClientWithDefaultAccountAndContext();
            var notif = this.AssertAndCast<V1BillingMeterErrorReportTriggeredEventNotification>(
                client.ParseEventNotification(payload, GenerateSigHeader(payload), WebhookSecret));

            this.MockResponse(payload);
            var stripeEvent = await notif.FetchEventAsync();

            var requests = this.CaptureRequests(meterPayload);
            var relatedObject = await stripeEvent.FetchRelatedObjectAsync();
            Assert.Equal("meter_123", relatedObject.Id);
            AssertScopedToEventContext(requests, platformOwned);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task FetchRelatedObjectFromRetrievedEventIsScopedToEventContext(bool platformOwned)
        {
            var payload = platformOwned ? v2KnownPlatformEventPayload : v2KnownEventPayload;
            var client = this.BuildClientWithDefaultAccountAndContext();

            this.MockResponse(payload);
            var stripeEvent = this.AssertAndCast<V1BillingMeterErrorReportTriggeredEvent>(
                await client.V2.Core.Events.GetAsync("evt_234"));

            var requests = this.CaptureRequests(meterPayload);
            var relatedObject = await stripeEvent.FetchRelatedObjectAsync();
            Assert.Equal("meter_123", relatedObject.Id);
            AssertScopedToEventContext(requests, platformOwned);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task FetchRelatedObjectUsesRequestApiKey(bool async)
        {
            var client = this.BuildClientWithDefaultAccountAndContext();
            var options = new RequestOptions { ApiKey = "sk_test_event" };
            var eventRequests = this.CaptureRequests(v2KnownEventPayload);

            var retrieved = async
                ? await client.V2.Core.Events.GetAsync("evt_234", requestOptions: options)
                : client.V2.Core.Events.Get("evt_234", requestOptions: options);

            options.ApiKey = "sk_test_later";
            var stripeEvent = this.AssertAndCast<V1BillingMeterErrorReportTriggeredEvent>(retrieved);
            var relatedRequests = this.CaptureRequests(meterPayload);
            var meter = async ? await stripeEvent.FetchRelatedObjectAsync() : stripeEvent.FetchRelatedObject();

            Assert.Equal("meter_123", meter.Id);
            Assert.Equal("sk_test_event", Assert.Single(eventRequests).Headers.Authorization.Parameter);
            Assert.Equal("sk_test_event", Assert.Single(relatedRequests).Headers.Authorization.Parameter);
            AssertScopedToEventContext(relatedRequests, false);
        }

        [Theory]
        [InlineData(null, "sk_test_123")]
        [InlineData("", "sk_test_123")]
        [InlineData("sk_test_event", "sk_test_event")]
        [InlineData(" sk_test_event", " sk_test_event")]
        public async Task FetchRelatedObjectFromListedEventsUsesEventKeyAndContext(string apiKey, string expectedKey)
        {
            var client = this.BuildClientWithDefaultAccountAndContext();
            var options = new RequestOptions { ApiKey = apiKey };
            var payload = $@"{{""data"":[{v2KnownEventPayload},{v2KnownPlatformEventPayload}]}}";
            var eventRequests = this.CaptureRequests(payload);
            var page = await client.V2.Core.Events.ListAsync(requestOptions: options);
            Assert.Equal(expectedKey, Assert.Single(eventRequests).Headers.Authorization.Parameter);

            for (var i = 0; i < page.Data.Count; i++)
            {
                var stripeEvent = this.AssertAndCast<V1BillingMeterErrorReportTriggeredEvent>(page.Data[i]);
                var requests = this.CaptureRequests(meterPayload);
                Assert.Equal("meter_123", (await stripeEvent.FetchRelatedObjectAsync()).Id);
                Assert.Equal(expectedKey, Assert.Single(requests).Headers.Authorization.Parameter);
                AssertScopedToEventContext(requests, i == 1);
            }

            Assert.Equal(2, page.Data.Count);
        }

        [Fact]
        public async Task FetchRelatedObjectFromLaterEventPageUsesThatPagesKeyAndContext()
        {
            var client = this.BuildClientWithDefaultAccountAndContext();
            var options = new RequestOptions { ApiKey = "sk_test_first" };
            var initialRequests = this.CaptureRequests(
                $@"{{""data"":[{v2KnownEventPayload}],""next_page_url"":""/v2/core/events?page=next""}}");

            await using var events = client.V2.Core.Events.ListAutoPagingAsync(requestOptions: options).GetAsyncEnumerator();
            Assert.True(await events.MoveNextAsync());
            Assert.Equal("sk_test_first", Assert.Single(initialRequests).Headers.Authorization.Parameter);

            options.ApiKey = "sk_test_next";
            var pageRequests = this.CaptureRequests($@"{{""data"":[{v2KnownPlatformEventPayload}]}}");
            Assert.True(await events.MoveNextAsync());
            Assert.Equal("sk_test_next", Assert.Single(pageRequests).Headers.Authorization.Parameter);

            var stripeEvent = this.AssertAndCast<V1BillingMeterErrorReportTriggeredEvent>(events.Current);
            var relatedRequests = this.CaptureRequests(meterPayload);
            Assert.Equal("meter_123", (await stripeEvent.FetchRelatedObjectAsync()).Id);
            Assert.Equal("sk_test_next", Assert.Single(relatedRequests).Headers.Authorization.Parameter);
            AssertScopedToEventContext(relatedRequests, true);
        }

        [Fact]
        public void FetchObjectNoRelatedObject()
        {
            var parsed = this.DoParseSignedEventNotification(v2KnownEventNoRelatedObjectPayload);
            Assert.IsType<V1BillingMeterNoMeterFoundEventNotification>(parsed);

            var eventType = typeof(V1BillingMeterNoMeterFoundEventNotification);
            Assert.Null(eventType.GetMethod("FetchRelatedObject"));
            Assert.Null(eventType.GetMethod("FetchRelatedObjectAsync"));
            Assert.Null(eventType.GetProperty("RelatedObject"));
        }

        [Fact]
        public async void FetchRelatedObjectAsync()
        {
            var parsed = this.DoParseSignedEventNotification(v2KnownEventPayload);
            var stripeEvent = this.AssertAndCast<V1BillingMeterErrorReportTriggeredEventNotification>(parsed);

            var relatedObjectPayload = @"
            {
                ""id"": ""meter_123"",
                ""object"": ""billing.meter""
            }";
            this.MockHttpClientFixture.MockHandler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    Content = new StringContent(relatedObjectPayload),
                });
            var relatedObject = await stripeEvent.FetchRelatedObjectAsync();
            Assert.Equal("meter_123", relatedObject.Id);
            Assert.Equal("billing.meter", relatedObject.Object);

            this.MockHttpClientFixture.MockHandler.Protected()
                .Verify<Task<HttpResponseMessage>>(
                    "SendAsync",
                    Times.AtLeastOnce(),
                    ItExpr.Is<HttpRequestMessage>(m =>
                        m.Headers.Contains("Stripe-Request-Trigger") &&
                        m.Headers.GetValues("Stripe-Request-Trigger").First() == "event=evt_234"),
                    ItExpr.IsAny<CancellationToken>());
        }

        [Fact]
        public async void RequestorIsPropagated()
        {
            this.MockHttpClientFixture.MockHandler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    Content = new StringContent(v2KnownEventWithDataPayload),
                });

            var v2EventService = new Stripe.V2.Core.EventService(this.stripeClient);
            var v2Event = await v2EventService.GetAsync("evt_234");

            // The requestor isn't the same instance once the event carries its own context: it's
            // scoped to that context (see LiveApiRequestor.WithStripeContext) rather than being
            // literally the client's requestor.
            var requestor = Assert.IsType<LiveApiRequestor>(v2Event.Requestor);
            Assert.Equal(this.stripeClient.ApiKey, requestor.ApiKey);
            Assert.Equal("context 123", requestor.CurrentStripeContext?.ToString());
        }

        [Fact]
        public void ParseEventRelatedSingletonObject()
        {
            var nsjRelatedObject = JsonUtils.DeserializeObject<Stripe.V2.Core.EventRelatedSingletonObject>(
                singletonRelatedObjectPayload);
            Assert.Equal("billing.meter", nsjRelatedObject.Type);
            Assert.Equal("/v1/billing/meters/me_123", nsjRelatedObject.Url);

            var stjRelatedObject = STJ.JsonSerializer.Deserialize<Stripe.V2.Core.EventRelatedSingletonObject>(
                singletonRelatedObjectPayload, StripeConfiguration.SerializerOptions);
            Assert.Equal("billing.meter", stjRelatedObject.Type);
            Assert.Equal("/v1/billing/meters/me_123", stjRelatedObject.Url);

            // Singleton related objects have no id at all, so they don't implement IHasId.
            Assert.Null(typeof(Stripe.V2.Core.EventRelatedSingletonObject).GetProperty("Id"));
            Assert.DoesNotContain(
                typeof(IHasId),
                typeof(Stripe.V2.Core.EventRelatedSingletonObject).GetInterfaces());
        }

        [Fact]
        public void ParseEventNotificationRelatedSingletonObject()
        {
            var nsjRelatedObject = JsonUtils.DeserializeObject<Stripe.V2.Core.EventNotificationRelatedSingletonObject>(
                singletonRelatedObjectPayload);
            Assert.Equal("billing.meter", nsjRelatedObject.Type);
            Assert.Equal("/v1/billing/meters/me_123", nsjRelatedObject.Url);

            var stjRelatedObject = STJ.JsonSerializer.Deserialize<Stripe.V2.Core.EventNotificationRelatedSingletonObject>(
                singletonRelatedObjectPayload, StripeConfiguration.SerializerOptions);
            Assert.Equal("billing.meter", stjRelatedObject.Type);
            Assert.Equal("/v1/billing/meters/me_123", stjRelatedObject.Url);

            Assert.Null(typeof(Stripe.V2.Core.EventNotificationRelatedSingletonObject).GetProperty("Id"));
        }

        [Fact]
        public async Task FetchRelatedSingletonObjectFromNotif()
        {
            this.MockResponse(meterPayload);
            var eventNotif = new SingletonEventNotification(this.stripeClient);

            var relatedObject = await eventNotif.DoFetchRelatedObjectAsync(
                new Stripe.V2.Core.EventNotificationRelatedSingletonObject
                {
                    Type = "billing.meter",
                    Url = "/v1/billing/meters/me_123",
                });
            Assert.Equal("meter_123", relatedObject.Id);
            Assert.Equal("billing.meter", relatedObject.Object);
        }

        /// <summary>
        /// No singleton event is generated yet, so this stands in for one to exercise the
        /// EventRelatedSingletonObject fetch helpers.
        /// </summary>
        private class SingletonEvent : Stripe.V2.Core.Event
        {
            public Meter DoFetchRelatedObject(Stripe.V2.Core.EventRelatedSingletonObject relatedObject)
            {
                return this.FetchRelatedObject<Meter>(relatedObject);
            }

            public Task<Meter> DoFetchRelatedObjectAsync(Stripe.V2.Core.EventRelatedSingletonObject relatedObject)
            {
                return this.FetchRelatedObjectAsync<Meter>(relatedObject);
            }
        }

        /// <summary>
        /// No singleton event is generated yet, so this stands in for one to exercise the
        /// EventNotificationRelatedSingletonObject fetch helpers.
        /// </summary>
        private class SingletonEventNotification : Stripe.V2.Core.EventNotification
        {
            public SingletonEventNotification(StripeClient client)
            {
                this.Client = client;
            }

            public Meter DoFetchRelatedObject(Stripe.V2.Core.EventNotificationRelatedSingletonObject relatedObject)
            {
                return this.FetchRelatedObject<Meter>(relatedObject);
            }

            public Task<Meter> DoFetchRelatedObjectAsync(Stripe.V2.Core.EventNotificationRelatedSingletonObject relatedObject)
            {
                return this.FetchRelatedObjectAsync<Meter>(relatedObject);
            }
        }
    }
}
