using System.Net;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;

namespace AzureServerlessIntegrationHub;

public class IntakeFunction
{
    [Function("IntakeFunction")]
    public async Task<HttpResponseData> Run([HttpTrigger(AuthorizationLevel.Function, "post")] HttpRequestData req)
    {
        var response = req.CreateResponse(HttpStatusCode.Accepted);
        await response.WriteStringAsync("Request accepted for background processing.");
        return response;
    }
}
