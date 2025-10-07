using Microsoft.Extensions.Configuration;

namespace LoginApp.Backend.Configurtors;

public class JsonConfigurationBuilder
{
    public static IConfigurationRoot GetBuilder()
    {
        return new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json")
            .Build();
    }
}