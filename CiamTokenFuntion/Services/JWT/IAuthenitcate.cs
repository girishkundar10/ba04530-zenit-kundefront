/**************************************************************************************
 * Version                      Date                                   Name                                          Description
 * *************************************************************************************
  0.1                          10-01-2024                            Girish Kundar                             Created :  Accessing Shasl API's
****************************************************************************************/
using App.CiamAuthentication.Interfaces;

namespace CiamTokenFunctionApp.Services.JWT
{
    public interface IAuthenitcate
    {
        public Task<IAuthToken> GetTokenAsync();
    }
}
