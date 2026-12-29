using beven.wedding.functions.Functions.Passcode.Services;
using Microsoft.Extensions.DependencyInjection;

namespace beven.wedding.functions.Functions.Passcode;

public static class PasscodeServices
{
    private static IServiceCollection _services = null!;

    public static IServiceCollection AddPasscodeServices(this IServiceCollection services)
    {
        _services = services;

        _services.AddTransient<PasscodeHandler>();

        return services;
    }
}