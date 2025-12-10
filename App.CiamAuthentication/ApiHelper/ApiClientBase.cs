/**************************************************************************************
 * Version                      Date                                   Name                                          Description
 * *************************************************************************************
  0.1                          28-02-2023                            Girish Kundar                              Modified:CB-923 :  Accessing Shasl API's Logs added
                                                                                                                                                                           and changed he Send() method logic to call CIAM api.
****************************************************************************************/
using App.CiamAuthentication.Configurations;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Serilog;

namespace App.CiamAuthentication.ApiHelper
{
    public abstract class ApiClientBase : IDisposable
    {
        private readonly HttpClient _client;
        private readonly CIAMAuthConfig _ciamAuthConfig;

        public ApiClientBase(IOptions<CIAMAuthConfig> ciamAuthConfig)
        {
            Log.Debug("Method Entry : ApiClientBase");
            _ciamAuthConfig = ciamAuthConfig.Value;
            _client = new HttpClient()
            {
                BaseAddress = new Uri(_ciamAuthConfig.BaseURL),
                Timeout = new TimeSpan(0, 0, 30)
            };
            _client.DefaultRequestHeaders.Add("Accept", "application/json");
            Log.Debug("Method Exit : ApiClientBase");
        }

        //protected void Send(Uri requestUri, HttpMethod method, HttpContent content, CancellationToken cancellation, Action<ResponseData> responseParser)
        protected void Send(Uri requestUri, HttpMethod method, List<KeyValuePair<string, string>> content, CancellationToken cancellation, Action<ResponseData> responseParser)
        {
            Log.Debug("Method Entry : Send");
            Log.Debug("requestUri :" + requestUri);
            Log.Debug("method :" + method);
            Log.Debug("content :" + content);
            var contentAsJson = JsonConvert.SerializeObject(content, Formatting.Indented);
            Log.Debug("contentAsJson :" + contentAsJson);

            try
            {
                Task<HttpResponseMessage> httpResponseMessage = _client.PostAsync(requestUri, new FormUrlEncodedContent(content));
                var responseMessage = httpResponseMessage.Result;
                if (responseMessage == null)
                {
                    Log.Debug("Unknown error!  response is null . Could not retrieve response.");
                    throw new Exception("Unknown error! Could not retrieve response.");
                }
                Log.Debug("success :" + responseMessage);
                Log.Debug("StatusCode :" + responseMessage.StatusCode);
                Log.Debug("Content :" + responseMessage.Content);
                string resultToken = httpResponseMessage.Result.Content.ReadAsStringAsync().Result;
                Log.Debug("resulttoken :" + resultToken);

                Log.Debug("Adding Header information to response");
                List<HeaderData> responseHeaders = new List<HeaderData>();
                responseHeaders.AddRange(responseMessage.Headers.Select(H => new HeaderData(true, H.Key, H.Value.ToArray())));
                Log.Debug("Adding header data :responseHeaders");
                Log.Debug("Method Exit : ExecuteRequest");
                ResponseData responseData = new ResponseData(responseMessage.StatusCode, resultToken, responseHeaders.ToArray());
                Log.Debug(" ExecuteRequest method result :" + responseData);
                responseParser.Invoke(responseData);
            }
            catch (Exception ex)
            {
                Log.Debug("Exception at  _client.PostAsync(requestUri, new FormUrlEncodedContent(content)");
                Log.Error(ex.ToString());
                throw ex;
            }

            Log.Debug("Method Exit : Send");
        }

        void IDisposable.Dispose() => _client.Dispose();
    }
}
