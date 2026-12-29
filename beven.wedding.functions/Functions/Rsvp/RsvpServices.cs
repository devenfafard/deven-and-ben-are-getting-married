using beven.wedding.functions.Domain;
using beven.wedding.functions.Domain.Rsvp;
using beven.wedding.functions.Functions.Rsvp.Services;
using Microsoft.Extensions.DependencyInjection;

namespace beven.wedding.functions.Functions.Rsvp;

public static class RsvpServices
{
    private static IServiceCollection _services = null!;

    public static IServiceCollection AddRsvpServices(this IServiceCollection services)
    {
        _services = services;

        _services.AddTransient<RsvpResponseAsyncValidator>()
                 .AddTransient<PersonValidatorService>()
                 .AddTransient<RsvpRepository>()
                 .AddTransient<RsvpHandler>();

        return services;
    }
}