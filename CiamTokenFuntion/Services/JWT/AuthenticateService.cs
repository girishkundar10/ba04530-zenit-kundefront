/**************************************************************************************
 * Version                      Date                                   Name                                          Description
 * *************************************************************************************
  0.1                          10-01-2024                            Girish Kundar                             Created :  Accessing Shasl API's
****************************************************************************************/
using App.CiamAuthentication.AuthenticationService;
using App.CiamAuthentication.Interfaces;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.IdentityModel.Tokens.Jwt;

namespace CiamTokenFunctionApp.Services.JWT
{

    public class AuthenticateService : IAuthenitcate
    {
        private readonly ILogger<AuthenticateService> _log;
        private const string TokenCacheKey = "CiamToken";
        private IConfiguration configuration;
        private readonly IMemoryCache _memoryCache;


        public AuthenticateService(
                                                IMemoryCache memoryCache,
                                                ILogger<AuthenticateService> logger,
                                                IConfiguration configuration)
        {
            _memoryCache = memoryCache;
            _log = logger;
            this.configuration = configuration;
        }

        public async Task<IAuthToken> GetJWTAsync()
        {
            try
            {
                var authToken = await Authentication.GetJWTAsync(configuration);
                return authToken;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public async Task<IAuthToken> GetTokenAsync()
        {
            if (_memoryCache.TryGetValue(TokenCacheKey, out IAuthToken cachedToken))
            {
                _log.LogInformation("Token retrieved from cache.");
                 return cachedToken;
            }

            _log.LogInformation("Fetching new token from CIAM.");
            var token = await GetJWTAsync();
            if ( token != null && !string.IsNullOrEmpty(token.Value))
            {
                // Cache the token with a short expiration to handle clock skew.
                _memoryCache.Set(TokenCacheKey, token, GetTokenCacheOptions(token.Value));
            }
            return token;
        }

        private MemoryCacheEntryOptions GetTokenCacheOptions(string token)
        {
            Microsoft.IdentityModel.Logging.IdentityModelEventSource.ShowPII = true;
            var jwtHandler = new JwtSecurityTokenHandler();
            var jwtToken = jwtHandler.ReadJwtToken(token.Trim());
            // Set expiration a few minutes earlier than token expiry to handle clock skew.
            var expiry = jwtToken.ValidTo;
            var cacheDuration = expiry - DateTime.UtcNow - TimeSpan.FromMinutes(1);
            return new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = cacheDuration > TimeSpan.Zero ? cacheDuration : TimeSpan.FromMinutes(1) //Gets or sets an absolute expiration time, relative to now.
            };
        }
    }
}
