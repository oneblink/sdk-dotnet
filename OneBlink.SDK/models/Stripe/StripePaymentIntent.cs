using Newtonsoft.Json;

namespace OneBlink.SDK.Model
{
    /// <summary>
    /// A subset of the Stripe PaymentIntent object.
    /// See <c>https://docs.stripe.com/api/payment_intents/object</c>
    /// </summary>
    public class StripePaymentIntent
    {
        public string id
        {
            get; set;
        }
        public string @object
        {
            get; set;
        }
        [JsonProperty("amount_received")]
        public long? amountReceived
        {
            get; set;
        }
        public long? created
        {
            get; set;
        }
        public string status
        {
            get; set;
        }
        [JsonProperty("latest_charge")]
        public StripeCharge latestCharge
        {
            get; set;
        }
    }
}
