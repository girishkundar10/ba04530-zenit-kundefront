/**************************************************************************************
 * Version                      Date                                   Name                                          Description
 * *************************************************************************************
  0.1                          28-02-2023                            CIAM                                            Created: CB-923 :  Accessing Shasl API's
****************************************************************************************/
using System;
using System.Collections.Generic;

namespace App.CiamAuthentication.Configurations
{
    public class CIAMAuthConfig
    {
        public string Use { get; set; }
        public string BaseURL { get; set; }
        public string ClientId { get; set; }
        public List<string> Scopes { get; set; }
        public TimeSpan Timeout { get; set; }
        public string JWTHeaderAlgType { get; set; } = "JWT";
        public string GrantType { get; set; } = "client_credentials";
        public string ClientAssertionType { get; set; } = "urn:ietf:params:oauth:client-assertion-type:jwt-bearer";
    }
}
