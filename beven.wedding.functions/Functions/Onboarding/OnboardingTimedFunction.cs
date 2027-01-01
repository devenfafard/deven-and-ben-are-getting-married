using beven.wedding.functions.Functions.Onboarding.Services;
using beven.wedding.functions.Infrastructure.Api;
using beven.wedding.functions.Infrastructure;
using Microsoft.Azure.Functions.Worker;

namespace beven.wedding.functions.Functions.Onboarding;

public class OnboardingTimedFunction(OnboardingHandler handler)
    : BaseController
{
    [Function(nameof(OnboardingTimedFunction))]
    public async Task Run([TimerTrigger(BevenConstants.OncePerDayAtMidnight)] TimerInfo timerInfo, FunctionContext context)
    {
        await handler.OnboardNewUsers();
    }
}