using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using SimpleMasterMind.Game.Managers;
using SimpleMasterMind.Game.Services;

namespace SimpleMasterMind.Game.Utility;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers all services required to run the SimpleMasterMind game.
    /// </summary>
    public static IServiceCollection AddSimpleMasterMindGame(this IServiceCollection services)
    {
        // Services
        services.TryAddSingleton<ISecretService, SecretService>();
        services.TryAddSingleton<IHintService, HintService>();

        // Manager
        services.AddSingleton<IGameManager, GameManager>();

        return services;
    }
}