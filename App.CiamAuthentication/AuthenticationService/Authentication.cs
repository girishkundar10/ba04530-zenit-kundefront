/**************************************************************************************
 * Version                      Date                                   Name                                          Description
 * *************************************************************************************
  1.0                          28-02-2023                            Girish Kundar                              Created: CB-923 :  Accessing Shasl API's
****************************************************************************************/

using App.CiamAuthentication;
using App.CiamAuthentication.Configurations;
using App.CiamAuthentication.Interfaces;
using App.CiamAuthentication.SignatureProviders;
using App.CiamAuthentication.TokenModels;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
namespace App.CiamAuthentication.AuthenticationService
{
    public class Authentication
    {
        internal static IAuthToken GetJWTToken(IConfiguration configuration)
        {
            //**** Uncomment these line for proper ciam authentication*****

             var host = Host.CreateDefaultBuilder().
            ConfigureServices((context, services) =>
            {
                services.Configure<CIAMAuthConfig>(configuration.GetSection(nameof(CIAMAuthConfig)));
                services.Configure<AzureKeyVaultHSMConfig>(configuration.GetSection(nameof(AzureKeyVaultHSMConfig)));
                services.AddScoped<ISigner, AzureKeyVaultHsmSigner>(
                                                                                                             serviceProvider => new AzureKeyVaultHsmSigner(
                                                                                                                  config: serviceProvider.GetRequiredService<IOptions<AzureKeyVaultHSMConfig>>()));
                services.AddScoped<IAuthHandler, CIAMAuthHandler>(
                           serviceProvider => new CIAMAuthHandler(
                                   signer: serviceProvider.GetRequiredService<ISigner>(),
                                       config: serviceProvider.GetRequiredService<IOptions<CIAMAuthConfig>>()
           ));
            }).Build();
            var service = host.Services.GetRequiredService<IAuthHandler>();
            var token = service.GetAuthToken(CancellationToken.None);
            return token;
            //return new TokenResponse();
        }
        public static Task<IAuthToken> GetJWTAsync(IConfiguration configuration)
        {
            return Task.Run(() =>
            {
                return GetJWTToken(configuration);
            });
        }
    }
}
