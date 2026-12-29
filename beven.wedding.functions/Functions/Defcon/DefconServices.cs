using beven.wedding.functions.Domain.Person;
using beven.wedding.functions.Domain.Safeguard;
using Microsoft.Extensions.DependencyInjection;

namespace beven.wedding.functions.Functions.Defcon;

public static class DefconServices
{
    private static IServiceCollection _services = null!;

    public static IServiceCollection AddDefconServices(this IServiceCollection services)
    {
        _services = services;
        
        AddValidators();
        AddRepositories();
        
        return services;
    }

    private static void AddValidators()
    {
        _services.AddTransient<SafeguardResponseValidator>();
    }

    private static void AddRepositories()
    {
        _services.AddTransient<PersonRepository>();
    }
}