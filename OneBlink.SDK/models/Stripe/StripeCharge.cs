using Newtonsoft.Json;

namespace OneBlink.SDK.Model
{
    /// <summary>
    /// A subset of the Stripe Charge object.
    /// See <c>https://docs.stripe.com/api/charges/object</c>
    /// </summary>
    public class StripeCharge
    {
        public string id
        {
            get; set;
        }
        public string @object
        {
            get; set;
        }
        public long? amount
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
        [JsonProperty("receipt_number")]
        public string receiptNumber
        {
            get; set;
        }
        [JsonProperty("payment_method_details")]
        public StripePaymentMethodDetails paymentMethodDetails
        {
            get; set;
        }
    }
}
