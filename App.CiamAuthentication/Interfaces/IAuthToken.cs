/**************************************************************************************
 * Version                      Date                                   Name                                          Description
 * *************************************************************************************
  0.1                          28-02-2023                            Girish Kundar                              Modified:CB-923 :  Accessing Shasl API's Logs added
                                                                                                                                                                           and changed he Send() method logic to call CIAM api.
****************************************************************************************/
namespace App.CiamAuthentication.Interfaces
{
    /// <summary>
    /// When implemented, represents an authorization token, which can be auto-refreshed.
    /// </summary>
    public interface IAuthToken
    {
        /// <summary>
        /// Type of authorization token. e.g. Basic, Bearer or null.
        /// </summary>
        string Scheme { get; set; }

        /// <summary>
        /// Authorization token value.
        /// </summary>
        string Value { get; set; }

        /// <summary>
        /// Datetimestamp when token was requested to authority. Recommened to use : DateTime.Ticks.
        /// </summary>
        long RequestedAt { get; set; }

        /// <summary>
        /// Number of milliseconds after which token should be auto refreshed. This should be less that exipiry time. Return null if token should not be auto refreshed.
        /// </summary>
        int? RefreshAfter { get; set; }
    }
}
