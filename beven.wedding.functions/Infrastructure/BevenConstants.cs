using static System.Environment;

namespace beven.wedding.functions.Infrastructure;

public static class BevenConstants
{
    public const  int            StartOfStream         = 0;
    public const  string         InvalidString         = "";
    public const  int            InvalidInteger        = -1;
    public static DateTime       InvalidDateTime       = new DateTime(1601, 1, 1);
    
    public static IEnumerable<string> InvalidStringEnumerable => [];

    public const string OncePerDayAtMidnight = "0 0 0 * * *";

    // Error messages
    public const string NoSafeguardMessage = "Cannot determine safeguard from request body";
    public const string InvalidRequestMessage = "Cannot determine required fields from request body";

    // Environment constants
    public static readonly string CurrentEnvironment = 
        GetEnvironmentVariable("AZURE_FUNCTIONS_ENVIRONMENT") ??
            throw new InvalidOperationException("Environment must be defined");
    
    public static bool IsProduction => CurrentEnvironment == "Production";
    
    // App constants
    public static string AppTitle => $"{nameof(beven)}.{nameof(wedding)}.{nameof(functions)}";
    
    // Validation constants
    /*
     * '^' asserts position at start of a string
     * `[a-zA-Z]+` represents one or more lowercase/uppercase characters
     * `$` asserts end of string
     */
    public const string OnlyAlphanumericCharactersRegex = "^[a-zA-Z]+$";
}