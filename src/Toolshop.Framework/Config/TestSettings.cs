using DotNetEnv;

namespace Toolshop.Framework.Config;

/// <summary>
/// Central place for framework settings.
/// Each value comes from an environment variable or, if it is not set, from the .env file;
/// environment variables win, so CI can override anything without touching the code.
/// Settings without a default fail fast with the name of the missing variable.
/// </summary>
public static class TestSettings
{
    static TestSettings()
    {
        // Tests run from bin/Debug/net11.0, so look for .env in the parent folders too.
        // NoClobber: an environment variable that is already set is not replaced by .env.
        Env.TraversePath().NoClobber().Load();
    }

    public static string BaseUrl => Get("BASE_URL", "https://practicesoftwaretesting.com");
    public static string ApiUrl => Required("API_URL");
    public static string CustomerEmail => Required("CUSTOMER_EMAIL");
    public static string CustomerPassword => Required("CUSTOMER_PASSWORD");
    public static string AdminEmail => Required("ADMIN_EMAIL");
    public static string AdminPassword => Required("ADMIN_PASSWORD");

    private static string Get(string name, string defaultValue)
    {
        var value = Environment.GetEnvironmentVariable(name);
        return string.IsNullOrWhiteSpace(value) ? defaultValue : value;
    }

    private static string Required(string name)
    {
        var value = Environment.GetEnvironmentVariable(name);
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidOperationException(
                $"Setting {name} is not set: add it to .env or to the environment variables");
        }
        return value;
    }
}
