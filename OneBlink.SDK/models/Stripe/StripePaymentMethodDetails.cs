namespace OneBlink.SDK.Model
{
    public class StripePaymentMethodDetails
    {
        public string type
        {
            get; set;
        }
        public StripeCardDetails card
        {
            get; set;
        }
    }
}
