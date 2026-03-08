using Microsoft.Extensions.DependencyInjection;
using SimpleMasterMind.Game.Utility;

namespace SimpleMasterMind.ConsoleApp;

public static class Setup
{
    public static ServiceProvider BuildServiceProvider()
    {
        var services = new ServiceCollection();
        services.AddSimpleMasterMindGame();
        services.AddSingleton<ConsoleGameRunner>();

        return services.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateScopes = true,
            ValidateOnBuild = true
        });
    }
}