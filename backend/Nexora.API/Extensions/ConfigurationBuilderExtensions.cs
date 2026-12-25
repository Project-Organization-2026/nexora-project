namespace Nexora.API.Extensions;

public static class ConfigurationBuilderExtensions
{
    public static IConfigurationBuilder AddLocalEnvironmentVariables(this IConfigurationBuilder builder)
    {
        var connectionString = Environment.GetEnvironmentVariable("DB_CONNECTION_STRING");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("DB_CONNECTION_STRING is not set in configuration");
        }

        return builder.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["ConnectionStrings:DefaultConnection"] = connectionString
        });
    }
}
