using System.Net;
using beven.wedding.functions.Domain.PasscodeRequest;
using beven.wedding.functions.Functions.Passcode.Services;
using beven.wedding.functions.Infrastructure;
using beven.wedding.functions.Infrastructure.Api;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;

namespace beven.wedding.functions.Functions.Passcode;

public class PasscodeHttpFunction(ILogger<PasscodeHttpFunction> logger,
                                  PasscodeHandler handler)
    : BaseController
{
    [Function(nameof(PasscodeHttpFunction))]
    public async Task<IActionResult> Run(
        [HttpTrigger(AuthorizationLevel.Anonymous, WebRequestMethods.Http.Post, Route = nameof(Passcode))]
        HttpRequestData request)
    {
        var deserializedPasscodeResponse = await DeserializeHttpRequestIntoObjectAsync<PasscodeRequestDto>(request) ??
                                           PasscodeRequestDto.NullObject;

        if (deserializedPasscodeResponse.IsNullObject)
        {
            logger.LogWarning(BevenConstants.InvalidRequestMessage);

            return BadRequestResponse([BevenConstants.InvalidRequestMessage]);
        }

        if (await ValidateAsync(deserializedPasscodeResponse, request.FunctionContext) is (false, var errors)) return BadRequestResponse(errors);

        var responseData = PasscodeMapper.MapDtoToData(deserializedPasscodeResponse);

        await handler.HandleAsync(responseData);

        return OkResponse();
    }
}