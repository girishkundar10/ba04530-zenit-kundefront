using CiamTokenFunctionApp.Services.JWT;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Azure.WebJobs.Extensions.OpenApi.Core.Attributes;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Serilog;
using System.Net;
using System.Text;

namespace CiamTokenFunctionApp.Functions;

public class GetCiamTokenFunction
{
    private readonly ILogger<GetCiamTokenFunction> _logger;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _config;
    private IAuthenitcate _authenitcateService;

    public GetCiamTokenFunction(ILogger<GetCiamTokenFunction> logger,
        IAuthenitcate authenitcate, IConfiguration configuration)
    {
        _logger = logger;
        _authenitcateService = authenitcate;
        _config = configuration;
    }

    [Function("GetCiamToken")]
    [OpenApiOperation(operationId: "GetCiamToken", tags: new[] { "Token" }, Summary = "Get CIAM access token", Description = "Returns CIAM access token JSON using configured client credentials.")]
    [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(object), Required = false, Description = "Optional body; not used for client credentials.")]
    [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(string), Summary = "Token JSON", Description = "CIAM token response including access_token, token_type, expires_in.")]
    [OpenApiResponseWithoutBody(statusCode: HttpStatusCode.BadGateway, Summary = "Token acquisition failed", Description = "Failed to retrieve CIAM token.")]
    [OpenApiResponseWithoutBody(statusCode: HttpStatusCode.InternalServerError, Summary = "Server error", Description = "Unhandled error retrieving CIAM token.")]

    public async Task<HttpResponseData> Run([HttpTrigger(AuthorizationLevel.Function, "post", Route = "token")] HttpRequestData req)
    {
        var response = req.CreateResponse();
        try
        {
            var authToken = await _authenitcateService.GetTokenAsync();
            if (authToken == null)
            {
                _logger.LogInformation("Authorization Failed. Please check the application log. ");
                _logger.LogError("CIAM token request failed: {Status}",HttpStatusCode.Unauthorized);
                response.StatusCode = HttpStatusCode.BadGateway;
                await response.WriteStringAsync("Failed to retrieve CIAM token.");
                return response;
            }

            // Forward token JSON as-is (contains access_token, token_type, expires_in)
            response.StatusCode = HttpStatusCode.OK;
            response.Headers.Add("Content-Type", "application/json");
            await response.WriteStringAsync(authToken.Value, Encoding.UTF8);
            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving CIAM token");
            response.StatusCode = HttpStatusCode.InternalServerError;
            await response.WriteStringAsync("Server error retrieving CIAM token.");
            return response;
        }
    }
}