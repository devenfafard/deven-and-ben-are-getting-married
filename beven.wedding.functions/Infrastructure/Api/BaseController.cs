using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;
using beven.wedding.functions.Infrastructure.Common;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.DependencyInjection;

namespace beven.wedding.functions.Infrastructure.Api;

public class BaseController : ControllerBase
{
    private static readonly (bool, IEnumerable<string>) ValidResult = (true, []);

    private static readonly JsonSerializerOptions Options = new()
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private protected IActionResult OkResponse()
    {
        return Ok(ApiResponse<NullApiData>.WithNullData());
    }

    private protected IActionResult OkResponse<T>(T data)
    {
        return Ok(ApiResponse<T>.WithData(data));
    }

    private protected IActionResult BadRequestResponse(IEnumerable<string> errors)
    {
        return BadRequest(ApiResponse<NullApiData>.WithStatusCodeAndErrors(HttpStatusCode.BadRequest, errors));
    }

    private protected async Task<(bool isValid, IEnumerable<string>)> ValidateAsync<T>(T data, FunctionContext context)
    {
        var validator = context.InstanceServices.GetRequiredService<IValidator<T>>();

        var validationResult = await validator.ValidateAsync(data);

        return validationResult.IsValid
            ? ValidResult
            : (false, validationResult.Errors.Select(static e => e.ErrorMessage));
    }

    private protected async Task<TObject?> DeserializeHttpRequestIntoObjectAsync<TObject>(HttpRequestData requestData)
        where TObject : INullableObject
    {
        using var memoryStream = new MemoryStream();
        await requestData.Body.CopyToAsync(memoryStream);
        memoryStream.Position = BevenConstants.StartOfStream;

        return await JsonSerializer.DeserializeAsync<TObject>(memoryStream, Options);
    }
}