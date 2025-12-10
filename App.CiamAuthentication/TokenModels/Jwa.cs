namespace App.CiamAuthentication.TokenModels
{
    public class Jwa
    {
        public string Value { get; private set; }

        private Jwa(string value)
        {
            Value = value;
        }

        public static Jwa ES256 { get { return new Jwa("ES256"); } }
    }
}
