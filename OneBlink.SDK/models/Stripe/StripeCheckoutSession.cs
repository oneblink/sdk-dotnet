using Newtonsoft.Json;

namespace OneBlink.SDK.Model
{
    /// <summary>
    /// A subset of the Stripe Checkout Session object.
    /// See <c>https://docs.stripe.com/api/checkout/sessions/object</c>
    /// </summary>
    public class StripeCheckoutSession
    {
        public string id
        {
            get; set;
        }
        public string @object
        {
            get; set;
        }
        [JsonProperty("client_reference_id")]
        public string clientReferenceId
        {
            get; set;
        }
        [JsonProperty("amount_total")]
        public long? amountTotal
        {
            get; set;
        }
        public string currency
        {
            get; set;
        }
        public long? created
        {
            get; set;
        }
        [JsonProperty("customer_details")]
        public StripeCustomerDetails customerDetails
        {
            get; set;
        }
        public bool? livemode
        {
            get; set;
        }
        [JsonProperty("payment_status")]
        public string paymentStatus
        {
            get; set;
        }
        public string status
        {
            get; set;
        }
        [JsonProperty("payment_intent")]
        public StripePaymentIntent paymentIntent
        {
            get; set;
        }
    }
}
