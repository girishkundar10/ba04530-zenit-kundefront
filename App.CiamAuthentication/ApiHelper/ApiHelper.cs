/**************************************************************************************
 * Version                      Date                                   Name                                          Description
 * *************************************************************************************
  0.1                          28-02-2023                            Girish Kundar                             Created : CB-923 :  Accessing Shasl API's
****************************************************************************************/

using Entities;

namespace ShaslZenitIntegration.Models
{
    //public static class AppHelper
    //{
    //    public static string BaseURL { get; set; }
    //    public static string AppSettingJsonFileName { get; set; }
    //    public static string Environment { get; set; }
    //}

    public class ApiRequestHelper
    {
        public static bool ValidateInput(ShaslAPIRequestModel shaslAPIRequestModel)
        {
            if (shaslAPIRequestModel == null)
            {
                return false;
            }
            else if (string.IsNullOrEmpty(shaslAPIRequestModel.ApiUrl))
            {
                return false;
            }
            return true;
        }

        internal static bool ValidateHeader(ShaslAPIRequestModel shaslAPIRequestModel)
        {
            if (shaslAPIRequestModel.ApiHeaders == null)
            {
                return false;
            }
            return true;
        }
        internal static bool AddRequiredHeader(RestClient restClient, string jwttoken)
        {
            try
            {
                bool success = true;
                var traceIdHeader = restClient.HttpClient.DefaultRequestHeaders.Where(key => key.Key == "DNBAPI-Trace-Id").FirstOrDefault();
                if (traceIdHeader.Key == null)
                {
                    success = false;
                }
                restClient.HttpClient.DefaultRequestHeaders.Add("DNBAPI-Trace-Id", Guid.NewGuid().ToString());
                var authorizationHeader = restClient.HttpClient.DefaultRequestHeaders.Where(key => key.Key == "Authorization").FirstOrDefault();
                if (authorizationHeader.Key == null)
                {
                    success = false;
                }
                restClient.HttpClient.DefaultRequestHeaders.Add("Authorization", jwttoken);
                return success;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        //internal static Dictionary<string, string> GetHeaders(IAuthToken authToken, AppSettings settings, HttpRequest request)
        //{
        //    Dictionary<string, string> keyValuePairs = new Dictionary<string, string>();
        //    var brukerHeader = request.Headers.Where(header => header.Key == "DNBAPI-User-Id").FirstOrDefault();
        //    if (brukerHeader.Key != null)
        //        keyValuePairs.Add(key: "DNBAPI-User-Id", value: brukerHeader.Value.FirstOrDefault());

        //    if (settings != null && settings.CommonHeaders != null)
        //    {
        //        keyValuePairs.Add(key: "Authorization", value: "Bearer " + authToken.Value);
        //        foreach (var item in settings.CommonHeaders)
        //        {
        //            if (item.Key == "DNBAPI-Trace-Id")
        //            {
        //                keyValuePairs.Add(key: "DNBAPI-Trace-Id", value: Guid.NewGuid().ToString());
        //            }
        //            else
        //                keyValuePairs.Add(item.Key, item.Value);
        //        }
        //    }
        //    return keyValuePairs;
        //}
    }
}

