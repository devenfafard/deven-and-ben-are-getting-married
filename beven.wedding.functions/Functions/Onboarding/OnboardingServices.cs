using beven.wedding.functions.Functions.Onboarding.Services;
using Microsoft.Extensions.DependencyInjection;

namespace beven.wedding.functions.Functions.Onboarding;

public static class OnboardingServices
{
    private static IServiceCollection _services = null!;

    public static IServiceCollection AddOnboardingServices(this IServiceCollection services)
    {
        _services = services;

        _services.AddTransient<OnboardingHandler>();

        return services;
    }
}