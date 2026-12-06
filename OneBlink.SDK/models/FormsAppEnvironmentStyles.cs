namespace OneBlink.SDK.Model
{
    public class FormsAppEnvironmentStyles : FormsAppEnvironmentStylesBase
    {
        public string logoUrl
        {
            get; set;
        }
        public string logoAltText
        {
            get; set;
        }
        public FormsAppEnvironmentLogoDimensions logoDimensions
        {
            get; set;
        }
        public FormsListStylesButtons buttons
        {
            get; set;
        }
        public FormsAppEnvironmentValidationIcon validationIcon
        {
            get; set;
        }
    }

    public class FormsAppEnvironmentLogoDimensions
    {
        public int width
        {
            get; set;
        }
        public int height
        {
            get; set;
        }
    }

    public class FormsAppEnvironmentValidationIcon
    {

        public string icon
        {
            get; set;
        }
        public string accessibleLabel
        {
            get; set;
        }

    }
}