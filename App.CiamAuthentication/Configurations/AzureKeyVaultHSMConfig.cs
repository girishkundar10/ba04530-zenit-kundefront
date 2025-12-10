/**************************************************************************************
 * Version                      Date                                   Name                                          Description
 * *************************************************************************************
  0.1                          28-02-2023                            Girish Kundar                              Modified:CB-923 :  Accessing Shasl API's Logs added
                                                                                                                                                                           and changed he Send() method logic to call CIAM api.
****************************************************************************************/
namespace App.CiamAuthentication.Configurations
{
    public class AzureKeyVaultHSMConfig
    {
        public string KeyVaultName { get; set; }
        public string KeyName { get; set; }
    }
}
