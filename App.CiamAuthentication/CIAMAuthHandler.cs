/**************************************************************************************
 * Version                      Date                                   Name                                          Description
 * *************************************************************************************
  0.1                          28-02-2023                            Girish Kundar                              Modified:CB-923 :  Accessing Shasl API's Logs added
****************************************************************************************/
using App.CiamAuthentication.ApiHelper;
using App.CiamAuthentication.Configurations;
using App.CiamAuthentication.Interfaces;
using App.CiamAuthentication.TokenModels;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using System.Net;
using System.Text;

namespace App.CiamAuthentication
{
    public class CIAMAuthHandler : ApiClientBase, IAuthHandler
    {
        private readonly ISigner _signer;
        private readonly CIAMAuthConfig _config;
        static readonly Serilog.ILogger Log = Serilog.Log.ForContext<CIAMAuthHandler>();
        public CIAMAuthHandler(ISigner signer, IOptions<CIAMAuthConfig> config) : base(config)
        {
            _config = config.Value ?? throw new ArgumentNullException(nameof(config));
            _signer = signer;
            //Log.Debug("_config : " + _config.ToString());
            //Log.Debug("_signer : " + _signer);

        }

        /// <summary>
        ///  GetAuthToken : Generates the payload and sends to CIAM Oauth endpoint and returns the JWT token
        /// </summary>
        /// <param name="cancellation"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        /// <exception cref="InvalidDataException"></exception>
        public IAuthToken GetAuthToken(CancellationToken cancellation)
        {
            //Log.Information("Log Method Entry GetAuthToken()");
            //Log.Information("_config.BaseURL :" + _config.BaseURL);
            Guid jti = Guid.NewGuid();
            string jwt = SignJWT(
                new JWTHeader
                {
                    alg = Jwa.ES256.Value,
                    typ = _config.JWTHeaderAlgType
                },
                new JWTPayload
                {
                    aud = new List<string> { _config.BaseURL },
                    iss = new Guid(_config.ClientId),
                    exp = (long)(DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1)).TotalSeconds + 3600),
                    sub = new Guid(_config.ClientId),
                    jti = jti,
                    iat = (long)DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1)).TotalSeconds
                }
            );
            if (string.IsNullOrEmpty(jwt))
            {
                return default;
            }
            //Log.Information(" All configuration values");
            //Log.Information("client_id : " + _config.ClientId);
            //Log.Information("scope : " + _config.Scopes);
            //Log.Information("client_assertion_type : " + _config.ClientAssertionType);
            //Log.Information("client_assertion : " + jwt);
            //Log.Information("grant_type : " + _config.GrantType);

            var ciamFormURLContent = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>("client_id", _config.ClientId),
                new KeyValuePair<string, string>("scope", string.Join(" ", _config.Scopes)),
                new KeyValuePair<string, string>("client_assertion_type", _config.ClientAssertionType),
                new KeyValuePair<string, string>("client_assertion", jwt),
                new KeyValuePair<string, string>("grant_type", _config.GrantType)
            };

            TokenResponse token = null;
            long requestedAt = DateTime.Now.Ticks;
            //Log.Information("Calling Send()  Method");
            Send(
                    new Uri(_config.BaseURL, UriKind.Absolute),
                    HttpMethod.Post,
                    ciamFormURLContent,
            cancellation,
                result =>
                {
                    if (result.StatusCode == (int)HttpStatusCode.OK)
                    {
                        token = JsonConvert.DeserializeObject<TokenResponse>(result.Content);
                    }
                    else
                    {
                        throw new Exception(JsonConvert.DeserializeObject<TokenFailureResponse>(result.Content)?.Error_Description);
                    }
                }
            );
            if (string.IsNullOrWhiteSpace(token?.Access_Token))
            {
                Log.Error("Getting Token value as Empty from CIAM Server");
                throw new InvalidDataException("Getting Token value as Empty from CIAM Server.");
            }
            token.RequestedAt = requestedAt;
            //Log.Information("Log Method Exit GetAuthToken()");
            return token;
        }

        /// <summary>


        /// <summary>
        ///  SignJWT : Methos to sign the payload by private key from Azure key vault
        /// </summary>
        /// <param name="header"></param>
        /// <param name="payload"></param>
        /// <returns></returns>
        /// <summary>
        ///  SignJWT : Methos to sign the payload by private key from Azure key vault
        /// </summary>
        /// <param name="header"></param>
        /// <param name="payload"></param>
        /// <returns></returns>
        private string SignJWT(JWTHeader header, JWTPayload payload)
        {
            //Log.Information("Log Method Entry SignJWT");
            var base64Header = Base64UrlEncoder.Encode(Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(header)));
            var base64Payload = Base64UrlEncoder.Encode(Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(payload)));
            var bytesToSign = new List<byte>();
            bytesToSign.AddRange(Encoding.UTF8.GetBytes(base64Header));
            bytesToSign.AddRange(Encoding.UTF8.GetBytes("."));
            bytesToSign.AddRange(Encoding.UTF8.GetBytes(base64Payload));

            var signingResponse = _signer.Sign(bytesToSign.ToArray());

            var encodedSignature = Base64UrlEncoder.Encode(signingResponse);
            //Log.Information("Log Method Exit SignJWT");
            return $"{base64Header}.{base64Payload}.{encodedSignature}";
        }

    }
}