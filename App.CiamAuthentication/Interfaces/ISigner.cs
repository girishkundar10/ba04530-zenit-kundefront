/**************************************************************************************
 * Version                      Date                                   Name                                          Description
 * *************************************************************************************
  0.1                          28-02-2023                            Girish Kundar                              Modified:CB-923 :  Accessing Shasl API's Logs added
                                                                                                                                                                           and changed he Send() method logic to call CIAM api.
****************************************************************************************/
namespace App.CiamAuthentication.Interfaces
{
    /// <summary>
    /// ISigner For CIAM
    /// </summary>
    public interface ISigner
    {
        /// <summary>
        /// Azure Key-Vault HSM Signer returns the signINRequest
        /// </summary>
        /// <param name="bytesToSign">This property returns the signature from Azure Key-Vault HSM in byte[] </param>
        /// <returns>byte[]</returns>
        byte[] Sign(byte[] bytesToSign);
    }
}
