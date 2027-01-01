using System.Net;
using beven.wedding.functions.Domain.Rsvp;
using beven.wedding.functions.Functions.Rsvp.Services;
using beven.wedding.functions.Infrastructure;
using beven.wedding.functions.Infrastructure.Api;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;

namespace beven.wedding.functions.Functions.Rsvp;

public class RsvpHttpFunction(ILogger<RsvpHttpFunction> logger,
                              RsvpHandler handler) : BaseController
{
    [Function(nameof(RsvpHttpFunction))]
    public async Task<IActionResult> Run(
        [HttpTrigger(AuthorizationLevel.Anonymous, WebRequestMethods.Http.Post, Route = nameof(Rsvp))]
        HttpRequestData request)
    {
        var deserializedRsvpResponse = await DeserializeHttpRequestIntoObjectAsync<RsvpResponse>(request) ?? RsvpResponse.NullObject;

        if (deserializedRsvpResponse.IsNullObject)
        {
            logger.LogWarning(BevenConstants.InvalidRequestMessage);

            return BadRequestResponse([BevenConstants.InvalidRequestMessage]);
        }

        if (await ValidateAsync(deserializedRsvpResponse, request.FunctionContext) is (false, var errors))
        {
            return BadRequestResponse(errors);
        }

        var responseData = deserializedRsvpResponse.Responses.Select(RsvpMapper.MapDtoToData);
        
        await handler.HandleAsync(responseData);
        
        return OkResponse();
    }
}