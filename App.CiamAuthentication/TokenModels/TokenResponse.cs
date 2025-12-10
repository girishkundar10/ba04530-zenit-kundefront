using App.CiamAuthentication.Interfaces;

namespace App.CiamAuthentication.TokenModels
{
    internal sealed class TokenResponse : IAuthToken
    {
        /// <summary>
        /// CIAM Token value
        /// </summary>
        public string Access_Token { get; set; }

        /// <summary>
        /// CIAM Token type
        /// </summary>
        public string Token_Type { get; set; }

        /// <summary>
        /// CIAM Token Expiry time
        /// </summary>
        public int Expires_In { get; set; }

        string IAuthToken.Scheme { get => Token_Type; set => Token_Type = value; }

        string IAuthToken.Value { get => Access_Token; set => Access_Token = value; }

        public long RequestedAt { get; set; }

        int? IAuthToken.RefreshAfter { get => Expires_In * 1000; set => Expires_In = (value ?? 0) / 1000; }
    }

    internal sealed class TokenFailureResponse
    {
        /// <summary>
        /// Error description
        /// </summary>
        public string Error_Description { get; set; }
        /// <summary>
        /// Error
        /// </summary>
        public string Error { get; set; }
    }
}
