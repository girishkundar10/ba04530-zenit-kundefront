/**************************************************************************************
 * Version                      Date                                   Name                                          Description
 * *************************************************************************************
  0.1                          28-02-2023                            Girish Kundar                              Modified:CB-923 :  Accessing Shasl API's Logs added
                                                                                                                                                                           and changed he Send() method logic to call CIAM api.
****************************************************************************************/
using System.Threading;
using System.Threading.Tasks;

namespace App.CiamAuthentication.Interfaces
{
    /// <summary>
    /// When implemented, helps to retrieve the Authorization token header.
    /// </summary>
    public interface IAuthHandler
    {
        /// <summary>
        /// Retrieves the Authorization token header.
        /// </summary>
        /// <param name="cancellation">Token to early cancellation if needed.</param>
        /// <returns>Authorization token data.</returns>
        IAuthToken GetAuthToken(CancellationToken cancellation);
    }
}
