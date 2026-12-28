using beven.wedding.functions.Domain;
using beven.wedding.functions.Domain.Rsvp;
using Microsoft.Extensions.DependencyInjection;

namespace beven.wedding.functions.Functions.Rsvp;

public static class RsvpServices
{
    private static IServiceCollection _services = null!;

    public static IServiceCollection AddRsvpServices(this IServiceCollection services)
    {
        _services = services;

        AddValidators();
        AddRepositories();
        AddMappers();

        return services;
    }

    private static void AddValidators()
    {
        _services.AddTransient<RsvpResponseAsyncValidator>()
                 .AddTransient<PersonValidatorService>();
    }

    private static void AddRepositories()
    {
        _services.AddTransient<RsvpRepository>();
    }

    private static void AddMappers()
    {
        _services.AddTransient<RsvpMapper>();
    }
}