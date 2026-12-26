using System.Net;
using System.Text.Json;
using beven.wedding.functions.Domain.Rsvp;
using beven.wedding.functions.Domain.Safeguard;
using beven.wedding.functions.Infrastructure;
using beven.wedding.functions.Infrastructure.Api;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;

namespace beven.wedding.functions.Functions.Rsvp;

public class RsvpHttpFunction(ILogger<RsvpHttpFunction> logger, RsvpRepository repository, RsvpDtoValidator validator) : BaseController
{
    public async Task<IActionResult> Run(
        [HttpTrigger(AuthorizationLevel.Anonymous, WebRequestMethods.Http.Post, Route = nameof(Defcon))]
        HttpRequestData request)
    {
        using var memoryStream = new MemoryStream();

        await request.Body.CopyToAsync(memoryStream);

        memoryStream.Position = Constants.StartOfStream;

        var deserializedRsvpDto = await JsonSerializer.DeserializeAsync<RsvpDto>(memoryStream);

        if (deserializedRsvpDto is null)
        {
            logger.LogWarning(Constants.InvalidRequestMessage);

            return BadRequestResponse([Constants.InvalidRequestMessage]);
        }

        var validationResult = await validator.ValidateAsync(deserializedRsvpDto);

        if (validationResult.IsValid is false)
            return BadRequestResponse(validationResult.Errors.Select(static e => e.ErrorMessage));

        await repository.UpdateRsvp(deserializedRsvpDto.Responses);

        return new JsonResult(OkResponse());
    }
}