// File generated from our OpenAPI spec
namespace Stripe
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class PaymentIntentPaymentMethodOptionsOptions : INestedOptions, IHasSetTracking
    {
        private PaymentIntentPaymentMethodOptionsAcssDebitOptions acssDebit;
        private PaymentIntentPaymentMethodOptionsAeonPayOptions aeonPay;
        private PaymentIntentPaymentMethodOptionsAffirmOptions affirm;
        private PaymentIntentPaymentMethodOptionsAfterpayClearpayOptions afterpayClearpay;
        private PaymentIntentPaymentMethodOptionsAlipayOptions alipay;
        private PaymentIntentPaymentMethodOptionsAlmaOptions alma;
        private PaymentIntentPaymentMethodOptionsAmazonPayOptions amazonPay;
        private PaymentIntentPaymentMethodOptionsAuBecsDebitOptions auBecsDebit;
        private PaymentIntentPaymentMethodOptionsAuPayOptions auPay;
        private PaymentIntentPaymentMethodOptionsBacsDebitOptions bacsDebit;
        private PaymentIntentPaymentMethodOptionsBancontactOptions bancontact;
        private PaymentIntentPaymentMethodOptionsBillieOptions billie;
        private PaymentIntentPaymentMethodOptionsBizumOptions bizum;
        private PaymentIntentPaymentMethodOptionsBlikOptions blik;
        private PaymentIntentPaymentMethodOptionsBoletoOptions boleto;
        private PaymentIntentPaymentMethodOptionsCardPresentOptions cardPresent;
        private PaymentIntentPaymentMethodOptionsCarecreditOptions carecredit;
        private PaymentIntentPaymentMethodOptionsCashappOptions cashapp;
        private PaymentIntentPaymentMethodOptionsCryptoOptions crypto;
        private PaymentIntentPaymentMethodOptionsCustomerBalanceOptions customerBalance;
        private PaymentIntentPaymentMethodOptionsDbaraiOptions dbarai;
        private PaymentIntentPaymentMethodOptionsEpsOptions eps;
        private PaymentIntentPaymentMethodOptionsFpxOptions fpx;
        private PaymentIntentPaymentMethodOptionsGetflexOptions getflex;
        private PaymentIntentPaymentMethodOptionsGiftCardOptions giftCard;
        private PaymentIntentPaymentMethodOptionsGiropayOptions giropay;
        private PaymentIntentPaymentMethodOptionsGopayOptions gopay;
        private PaymentIntentPaymentMethodOptionsGrabpayOptions grabpay;
        private PaymentIntentPaymentMethodOptionsIdBankTransferOptions idBankTransfer;
        private PaymentIntentPaymentMethodOptionsIdealOptions ideal;
        private PaymentIntentPaymentMethodOptionsInteracPresentOptions interacPresent;
        private PaymentIntentPaymentMethodOptionsKakaoPayOptions kakaoPay;
        private PaymentIntentPaymentMethodOptionsKlarnaOptions klarna;
        private PaymentIntentPaymentMethodOptionsKonbiniOptions konbini;
        private PaymentIntentPaymentMethodOptionsKrCardOptions krCard;
        private PaymentIntentPaymentMethodOptionsLinkOptions link;
        private PaymentIntentPaymentMethodOptionsMbWayOptions mbWay;
        private PaymentIntentPaymentMethodOptionsMerpayOptions merpay;
        private PaymentIntentPaymentMethodOptionsMobilepayOptions mobilepay;
        private PaymentIntentPaymentMethodOptionsMultibancoOptions multibanco;
        private PaymentIntentPaymentMethodOptionsNaverPayOptions naverPay;
        private PaymentIntentPaymentMethodOptionsNzBankAccountOptions nzBankAccount;
        private PaymentIntentPaymentMethodOptionsOxxoOptions oxxo;
        private PaymentIntentPaymentMethodOptionsP24Options p24;
        private PaymentIntentPaymentMethodOptionsPayByBankOptions payByBank;
        private PaymentIntentPaymentMethodOptionsPaycoOptions payco;
        private PaymentIntentPaymentMethodOptionsPaynowOptions paynow;
        private PaymentIntentPaymentMethodOptionsPaypalOptions paypal;
        private PaymentIntentPaymentMethodOptionsPaypayOptions paypay;
        private PaymentIntentPaymentMethodOptionsPaytoOptions payto;
        private PaymentIntentPaymentMethodOptionsPixOptions pix;
        private PaymentIntentPaymentMethodOptionsPromptpayOptions promptpay;
        private PaymentIntentPaymentMethodOptionsQrisOptions qris;
        private PaymentIntentPaymentMethodOptionsRakutenPayOptions rakutenPay;
        private PaymentIntentPaymentMethodOptionsRechnungOptions rechnung;
        private PaymentIntentPaymentMethodOptionsRevolutPayOptions revolutPay;
        private PaymentIntentPaymentMethodOptionsSamsungPayOptions samsungPay;
        private PaymentIntentPaymentMethodOptionsSatispayOptions satispay;
        private PaymentIntentPaymentMethodOptionsScalapayOptions scalapay;
        private PaymentIntentPaymentMethodOptionsSepaDebitOptions sepaDebit;
        private PaymentIntentPaymentMethodOptionsSequraOptions sequra;
        private PaymentIntentPaymentMethodOptionsSezzleOptions sezzle;
        private PaymentIntentPaymentMethodOptionsShopeepayOptions shopeepay;
        private PaymentIntentPaymentMethodOptionsSofortOptions sofort;
        private PaymentIntentPaymentMethodOptionsStripeBalanceOptions stripeBalance;
        private PaymentIntentPaymentMethodOptionsSunbitOptions sunbit;
        private PaymentIntentPaymentMethodOptionsSwishOptions swish;
        private PaymentIntentPaymentMethodOptionsTossPayOptions tossPay;
        private PaymentIntentPaymentMethodOptionsTwintOptions twint;
        private PaymentIntentPaymentMethodOptionsUpiOptions upi;
        private PaymentIntentPaymentMethodOptionsUsBankAccountOptions usBankAccount;
        private PaymentIntentPaymentMethodOptionsVippsOptions vipps;
        private PaymentIntentPaymentMethodOptionsWechatPayOptions wechatPay;
        private PaymentIntentPaymentMethodOptionsZipOptions zip;

        [JsonIgnore]
        [STJS.JsonIgnore]
        internal SetTracker SetTracker { get; } = new SetTracker();

        /// <summary>
        /// If this is a <c>acss_debit</c> PaymentMethod, this sub-hash contains details about the
        /// ACSS Debit payment method options.
        /// </summary>
        [JsonProperty("acss_debit", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("acss_debit")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsAcssDebitOptions AcssDebit
        {
            get => this.acssDebit;
            set
            {
                this.acssDebit = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>aeon_pay</c> PaymentMethod, this sub-hash contains details about the
        /// AEON Pay payment method options.
        /// </summary>
        [JsonProperty("aeon_pay", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("aeon_pay")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsAeonPayOptions AeonPay
        {
            get => this.aeonPay;
            set
            {
                this.aeonPay = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is an <c>affirm</c> PaymentMethod, this sub-hash contains details about the
        /// Affirm payment method options.
        /// </summary>
        [JsonProperty("affirm", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("affirm")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsAffirmOptions Affirm
        {
            get => this.affirm;
            set
            {
                this.affirm = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>afterpay_clearpay</c> PaymentMethod, this sub-hash contains details
        /// about the Afterpay Clearpay payment method options.
        /// </summary>
        [JsonProperty("afterpay_clearpay", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("afterpay_clearpay")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsAfterpayClearpayOptions AfterpayClearpay
        {
            get => this.afterpayClearpay;
            set
            {
                this.afterpayClearpay = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>alipay</c> PaymentMethod, this sub-hash contains details about the
        /// Alipay payment method options.
        /// </summary>
        [JsonProperty("alipay", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("alipay")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsAlipayOptions Alipay
        {
            get => this.alipay;
            set
            {
                this.alipay = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>alma</c> PaymentMethod, this sub-hash contains details about the Alma
        /// payment method options.
        /// </summary>
        [JsonProperty("alma", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("alma")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsAlmaOptions Alma
        {
            get => this.alma;
            set
            {
                this.alma = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>amazon_pay</c> PaymentMethod, this sub-hash contains details about the
        /// Amazon Pay payment method options.
        /// </summary>
        [JsonProperty("amazon_pay", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("amazon_pay")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsAmazonPayOptions AmazonPay
        {
            get => this.amazonPay;
            set
            {
                this.amazonPay = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>au_becs_debit</c> PaymentMethod, this sub-hash contains details about
        /// the AU BECS Direct Debit payment method options.
        /// </summary>
        [JsonProperty("au_becs_debit", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("au_becs_debit")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsAuBecsDebitOptions AuBecsDebit
        {
            get => this.auBecsDebit;
            set
            {
                this.auBecsDebit = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>au_pay</c> PaymentMethod, this sub-hash contains details about the au
        /// PAY payment method options.
        /// </summary>
        [JsonProperty("au_pay", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("au_pay")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsAuPayOptions AuPay
        {
            get => this.auPay;
            set
            {
                this.auPay = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>bacs_debit</c> PaymentMethod, this sub-hash contains details about the
        /// BACS Debit payment method options.
        /// </summary>
        [JsonProperty("bacs_debit", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("bacs_debit")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsBacsDebitOptions BacsDebit
        {
            get => this.bacsDebit;
            set
            {
                this.bacsDebit = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>bancontact</c> PaymentMethod, this sub-hash contains details about the
        /// Bancontact payment method options.
        /// </summary>
        [JsonProperty("bancontact", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("bancontact")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsBancontactOptions Bancontact
        {
            get => this.bancontact;
            set
            {
                this.bancontact = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>billie</c> PaymentMethod, this sub-hash contains details about the
        /// Billie payment method options.
        /// </summary>
        [JsonProperty("billie", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("billie")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsBillieOptions Billie
        {
            get => this.billie;
            set
            {
                this.billie = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>bizum</c> PaymentMethod, this sub-hash contains details about the Bizum
        /// payment method options.
        /// </summary>
        [JsonProperty("bizum", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("bizum")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsBizumOptions Bizum
        {
            get => this.bizum;
            set
            {
                this.bizum = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>blik</c> PaymentMethod, this sub-hash contains details about the BLIK
        /// payment method options.
        /// </summary>
        [JsonProperty("blik", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("blik")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsBlikOptions Blik
        {
            get => this.blik;
            set
            {
                this.blik = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>boleto</c> PaymentMethod, this sub-hash contains details about the
        /// Boleto payment method options.
        /// </summary>
        [JsonProperty("boleto", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("boleto")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsBoletoOptions Boleto
        {
            get => this.boleto;
            set
            {
                this.boleto = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// Configuration for any card payments attempted on this PaymentIntent.
        /// </summary>
        [JsonProperty("card")]
        [STJS.JsonPropertyName("card")]
        public PaymentIntentPaymentMethodOptionsCardOptions Card { get; set; }

        /// <summary>
        /// If this is a <c>card_present</c> PaymentMethod, this sub-hash contains details about the
        /// Card Present payment method options.
        /// </summary>
        [JsonProperty("card_present", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("card_present")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsCardPresentOptions CardPresent
        {
            get => this.cardPresent;
            set
            {
                this.cardPresent = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>carecredit</c> PaymentMethod, this sub-hash contains details about the
        /// CareCredit payment method options.
        /// </summary>
        [JsonProperty("carecredit", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("carecredit")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsCarecreditOptions Carecredit
        {
            get => this.carecredit;
            set
            {
                this.carecredit = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>cashapp</c> PaymentMethod, this sub-hash contains details about the Cash
        /// App Pay payment method options.
        /// </summary>
        [JsonProperty("cashapp", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("cashapp")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsCashappOptions Cashapp
        {
            get => this.cashapp;
            set
            {
                this.cashapp = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>crypto</c> PaymentMethod, this sub-hash contains details about the
        /// Crypto payment method options.
        /// </summary>
        [JsonProperty("crypto", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("crypto")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsCryptoOptions Crypto
        {
            get => this.crypto;
            set
            {
                this.crypto = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>customer balance</c> PaymentMethod, this sub-hash contains details about
        /// the customer balance payment method options.
        /// </summary>
        [JsonProperty("customer_balance", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("customer_balance")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsCustomerBalanceOptions CustomerBalance
        {
            get => this.customerBalance;
            set
            {
                this.customerBalance = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>dbarai</c> PaymentMethod, this sub-hash contains details about the
        /// d-Barai payment method options.
        /// </summary>
        [JsonProperty("dbarai", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("dbarai")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsDbaraiOptions Dbarai
        {
            get => this.dbarai;
            set
            {
                this.dbarai = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>eps</c> PaymentMethod, this sub-hash contains details about the EPS
        /// payment method options.
        /// </summary>
        [JsonProperty("eps", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("eps")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsEpsOptions Eps
        {
            get => this.eps;
            set
            {
                this.eps = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>fpx</c> PaymentMethod, this sub-hash contains details about the FPX
        /// payment method options.
        /// </summary>
        [JsonProperty("fpx", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("fpx")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsFpxOptions Fpx
        {
            get => this.fpx;
            set
            {
                this.fpx = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>getflex</c> PaymentMethod, this sub-hash contains details about the
        /// GetFlex payment method options.
        /// </summary>
        [JsonProperty("getflex", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("getflex")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsGetflexOptions Getflex
        {
            get => this.getflex;
            set
            {
                this.getflex = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>gift_card</c> PaymentMethod, this sub-hash contains details about the
        /// gift card payment method options.
        /// </summary>
        [JsonProperty("gift_card", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("gift_card")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsGiftCardOptions GiftCard
        {
            get => this.giftCard;
            set
            {
                this.giftCard = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>giropay</c> PaymentMethod, this sub-hash contains details about the
        /// Giropay payment method options.
        /// </summary>
        [JsonProperty("giropay", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("giropay")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsGiropayOptions Giropay
        {
            get => this.giropay;
            set
            {
                this.giropay = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>gopay</c> PaymentMethod, this sub-hash contains details about the Gopay
        /// payment method options.
        /// </summary>
        [JsonProperty("gopay", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("gopay")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsGopayOptions Gopay
        {
            get => this.gopay;
            set
            {
                this.gopay = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>grabpay</c> PaymentMethod, this sub-hash contains details about the
        /// Grabpay payment method options.
        /// </summary>
        [JsonProperty("grabpay", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("grabpay")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsGrabpayOptions Grabpay
        {
            get => this.grabpay;
            set
            {
                this.grabpay = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>id_bank_transfer</c> PaymentMethod, this sub-hash contains details about
        /// the Indonesia Bank Transfer payment method options.
        /// </summary>
        [JsonProperty("id_bank_transfer", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("id_bank_transfer")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsIdBankTransferOptions IdBankTransfer
        {
            get => this.idBankTransfer;
            set
            {
                this.idBankTransfer = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>ideal</c> PaymentMethod, this sub-hash contains details about the Ideal
        /// payment method options.
        /// </summary>
        [JsonProperty("ideal", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("ideal")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsIdealOptions Ideal
        {
            get => this.ideal;
            set
            {
                this.ideal = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>interac_present</c> PaymentMethod, this sub-hash contains details about
        /// the Card Present payment method options.
        /// </summary>
        [JsonProperty("interac_present", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("interac_present")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsInteracPresentOptions InteracPresent
        {
            get => this.interacPresent;
            set
            {
                this.interacPresent = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>kakao_pay</c> PaymentMethod, this sub-hash contains details about the
        /// Kakao Pay payment method options.
        /// </summary>
        [JsonProperty("kakao_pay", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("kakao_pay")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsKakaoPayOptions KakaoPay
        {
            get => this.kakaoPay;
            set
            {
                this.kakaoPay = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>klarna</c> PaymentMethod, this sub-hash contains details about the
        /// Klarna payment method options.
        /// </summary>
        [JsonProperty("klarna", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("klarna")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsKlarnaOptions Klarna
        {
            get => this.klarna;
            set
            {
                this.klarna = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>konbini</c> PaymentMethod, this sub-hash contains details about the
        /// Konbini payment method options.
        /// </summary>
        [JsonProperty("konbini", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("konbini")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsKonbiniOptions Konbini
        {
            get => this.konbini;
            set
            {
                this.konbini = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>kr_card</c> PaymentMethod, this sub-hash contains details about the KR
        /// Card payment method options.
        /// </summary>
        [JsonProperty("kr_card", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("kr_card")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsKrCardOptions KrCard
        {
            get => this.krCard;
            set
            {
                this.krCard = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>link</c> PaymentMethod, this sub-hash contains details about the Link
        /// payment method options (Link is also known as Onelink in the UK).
        /// </summary>
        [JsonProperty("link", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("link")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsLinkOptions Link
        {
            get => this.link;
            set
            {
                this.link = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>mb_way</c> PaymentMethod, this sub-hash contains details about the MB
        /// WAY payment method options.
        /// </summary>
        [JsonProperty("mb_way", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("mb_way")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsMbWayOptions MbWay
        {
            get => this.mbWay;
            set
            {
                this.mbWay = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>merpay</c> PaymentMethod, this sub-hash contains details about the
        /// Merpay payment method options.
        /// </summary>
        [JsonProperty("merpay", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("merpay")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsMerpayOptions Merpay
        {
            get => this.merpay;
            set
            {
                this.merpay = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>MobilePay</c> PaymentMethod, this sub-hash contains details about the
        /// MobilePay payment method options.
        /// </summary>
        [JsonProperty("mobilepay", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("mobilepay")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsMobilepayOptions Mobilepay
        {
            get => this.mobilepay;
            set
            {
                this.mobilepay = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>multibanco</c> PaymentMethod, this sub-hash contains details about the
        /// Multibanco payment method options.
        /// </summary>
        [JsonProperty("multibanco", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("multibanco")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsMultibancoOptions Multibanco
        {
            get => this.multibanco;
            set
            {
                this.multibanco = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>naver_pay</c> PaymentMethod, this sub-hash contains details about the
        /// Naver Pay payment method options.
        /// </summary>
        [JsonProperty("naver_pay", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("naver_pay")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsNaverPayOptions NaverPay
        {
            get => this.naverPay;
            set
            {
                this.naverPay = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>nz_bank_account</c> PaymentMethod, this sub-hash contains details about
        /// the NZ BECS Direct Debit payment method options.
        /// </summary>
        [JsonProperty("nz_bank_account", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("nz_bank_account")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsNzBankAccountOptions NzBankAccount
        {
            get => this.nzBankAccount;
            set
            {
                this.nzBankAccount = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>oxxo</c> PaymentMethod, this sub-hash contains details about the OXXO
        /// payment method options.
        /// </summary>
        [JsonProperty("oxxo", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("oxxo")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsOxxoOptions Oxxo
        {
            get => this.oxxo;
            set
            {
                this.oxxo = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>p24</c> PaymentMethod, this sub-hash contains details about the
        /// Przelewy24 payment method options.
        /// </summary>
        [JsonProperty("p24", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("p24")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsP24Options P24
        {
            get => this.p24;
            set
            {
                this.p24 = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>pay_by_bank</c> PaymentMethod, this sub-hash contains details about the
        /// PayByBank payment method options.
        /// </summary>
        [JsonProperty("pay_by_bank", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("pay_by_bank")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsPayByBankOptions PayByBank
        {
            get => this.payByBank;
            set
            {
                this.payByBank = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>payco</c> PaymentMethod, this sub-hash contains details about the PAYCO
        /// payment method options.
        /// </summary>
        [JsonProperty("payco", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("payco")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsPaycoOptions Payco
        {
            get => this.payco;
            set
            {
                this.payco = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>paynow</c> PaymentMethod, this sub-hash contains details about the
        /// PayNow payment method options.
        /// </summary>
        [JsonProperty("paynow", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("paynow")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsPaynowOptions Paynow
        {
            get => this.paynow;
            set
            {
                this.paynow = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>paypal</c> PaymentMethod, this sub-hash contains details about the
        /// PayPal payment method options.
        /// </summary>
        [JsonProperty("paypal", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("paypal")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsPaypalOptions Paypal
        {
            get => this.paypal;
            set
            {
                this.paypal = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>paypay</c> PaymentMethod, this sub-hash contains details about the
        /// PayPay payment method options.
        /// </summary>
        [JsonProperty("paypay", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("paypay")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsPaypayOptions Paypay
        {
            get => this.paypay;
            set
            {
                this.paypay = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>payto</c> PaymentMethod, this sub-hash contains details about the PayTo
        /// payment method options.
        /// </summary>
        [JsonProperty("payto", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("payto")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsPaytoOptions Payto
        {
            get => this.payto;
            set
            {
                this.payto = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>pix</c> PaymentMethod, this sub-hash contains details about the Pix
        /// payment method options.
        /// </summary>
        [JsonProperty("pix", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("pix")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsPixOptions Pix
        {
            get => this.pix;
            set
            {
                this.pix = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>promptpay</c> PaymentMethod, this sub-hash contains details about the
        /// PromptPay payment method options.
        /// </summary>
        [JsonProperty("promptpay", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("promptpay")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsPromptpayOptions Promptpay
        {
            get => this.promptpay;
            set
            {
                this.promptpay = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>qris</c> PaymentMethod, this sub-hash contains details about the QRIS
        /// payment method options.
        /// </summary>
        [JsonProperty("qris", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("qris")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsQrisOptions Qris
        {
            get => this.qris;
            set
            {
                this.qris = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>rakuten_pay</c> PaymentMethod, this sub-hash contains details about the
        /// Rakuten Pay payment method options.
        /// </summary>
        [JsonProperty("rakuten_pay", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("rakuten_pay")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsRakutenPayOptions RakutenPay
        {
            get => this.rakutenPay;
            set
            {
                this.rakutenPay = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>rechnung</c> PaymentMethod, this sub-hash contains details about the
        /// Rechnung payment method options.
        /// </summary>
        [JsonProperty("rechnung", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("rechnung")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsRechnungOptions Rechnung
        {
            get => this.rechnung;
            set
            {
                this.rechnung = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>revolut_pay</c> PaymentMethod, this sub-hash contains details about the
        /// Revolut Pay payment method options.
        /// </summary>
        [JsonProperty("revolut_pay", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("revolut_pay")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsRevolutPayOptions RevolutPay
        {
            get => this.revolutPay;
            set
            {
                this.revolutPay = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>samsung_pay</c> PaymentMethod, this sub-hash contains details about the
        /// Samsung Pay payment method options.
        /// </summary>
        [JsonProperty("samsung_pay", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("samsung_pay")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsSamsungPayOptions SamsungPay
        {
            get => this.samsungPay;
            set
            {
                this.samsungPay = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>satispay</c> PaymentMethod, this sub-hash contains details about the
        /// Satispay payment method options.
        /// </summary>
        [JsonProperty("satispay", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("satispay")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsSatispayOptions Satispay
        {
            get => this.satispay;
            set
            {
                this.satispay = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>scalapay</c> PaymentMethod, this sub-hash contains details about the
        /// ScalaPay payment method options.
        /// </summary>
        [JsonProperty("scalapay", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("scalapay")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsScalapayOptions Scalapay
        {
            get => this.scalapay;
            set
            {
                this.scalapay = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>sepa_debit</c> PaymentIntent, this sub-hash contains details about the
        /// SEPA Debit payment method options.
        /// </summary>
        [JsonProperty("sepa_debit", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("sepa_debit")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsSepaDebitOptions SepaDebit
        {
            get => this.sepaDebit;
            set
            {
                this.sepaDebit = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>sequra</c> PaymentMethod, this sub-hash contains details about the
        /// SeQura payment method options.
        /// </summary>
        [JsonProperty("sequra", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("sequra")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsSequraOptions Sequra
        {
            get => this.sequra;
            set
            {
                this.sequra = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>sezzle</c> PaymentMethod, this sub-hash contains details about the
        /// Sezzle payment method options.
        /// </summary>
        [JsonProperty("sezzle", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("sezzle")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsSezzleOptions Sezzle
        {
            get => this.sezzle;
            set
            {
                this.sezzle = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>shopeepay</c> PaymentMethod, this sub-hash contains details about the
        /// ShopeePay / SPayLater payment method options.
        /// </summary>
        [JsonProperty("shopeepay", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("shopeepay")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsShopeepayOptions Shopeepay
        {
            get => this.shopeepay;
            set
            {
                this.shopeepay = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>sofort</c> PaymentMethod, this sub-hash contains details about the
        /// SOFORT payment method options.
        /// </summary>
        [JsonProperty("sofort", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("sofort")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsSofortOptions Sofort
        {
            get => this.sofort;
            set
            {
                this.sofort = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>stripe_balance</c> PaymentMethod, this sub-hash contains details about
        /// the Stripe Balance payment method options.
        /// </summary>
        [JsonProperty("stripe_balance", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("stripe_balance")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsStripeBalanceOptions StripeBalance
        {
            get => this.stripeBalance;
            set
            {
                this.stripeBalance = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>sunbit</c> PaymentMethod, this sub-hash contains details about the
        /// Sunbit payment method options.
        /// </summary>
        [JsonProperty("sunbit", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("sunbit")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsSunbitOptions Sunbit
        {
            get => this.sunbit;
            set
            {
                this.sunbit = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>Swish</c> PaymentMethod, this sub-hash contains details about the Swish
        /// payment method options.
        /// </summary>
        [JsonProperty("swish", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("swish")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsSwishOptions Swish
        {
            get => this.swish;
            set
            {
                this.swish = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>toss_pay</c> PaymentMethod, this sub-hash contains details about the
        /// Toss Pay payment method options.
        /// </summary>
        [JsonProperty("toss_pay", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("toss_pay")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsTossPayOptions TossPay
        {
            get => this.tossPay;
            set
            {
                this.tossPay = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>twint</c> PaymentMethod, this sub-hash contains details about the TWINT
        /// payment method options.
        /// </summary>
        [JsonProperty("twint", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("twint")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsTwintOptions Twint
        {
            get => this.twint;
            set
            {
                this.twint = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>upi</c> PaymentIntent, this sub-hash contains details about the UPI
        /// payment method options.
        /// </summary>
        [JsonProperty("upi", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("upi")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsUpiOptions Upi
        {
            get => this.upi;
            set
            {
                this.upi = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>us_bank_account</c> PaymentMethod, this sub-hash contains details about
        /// the US bank account payment method options.
        /// </summary>
        [JsonProperty("us_bank_account", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("us_bank_account")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsUsBankAccountOptions UsBankAccount
        {
            get => this.usBankAccount;
            set
            {
                this.usBankAccount = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>Vipps</c> PaymentMethod, this sub-hash contains details about the Vipps
        /// payment method options.
        /// </summary>
        [JsonProperty("vipps", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("vipps")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsVippsOptions Vipps
        {
            get => this.vipps;
            set
            {
                this.vipps = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>wechat_pay</c> PaymentMethod, this sub-hash contains details about the
        /// WeChat Pay payment method options.
        /// </summary>
        [JsonProperty("wechat_pay", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("wechat_pay")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsWechatPayOptions WechatPay
        {
            get => this.wechatPay;
            set
            {
                this.wechatPay = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// If this is a <c>zip</c> PaymentMethod, this sub-hash contains details about the Zip
        /// payment method options.
        /// </summary>
        [JsonProperty("zip", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("zip")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsZipOptions Zip
        {
            get => this.zip;
            set
            {
                this.zip = value;
                this.SetTracker.Track();
            }
        }

        bool IHasSetTracking.IsPropertySet(string propertyName)
        {
            return this.SetTracker.IsSet(propertyName);
        }
    }
}
