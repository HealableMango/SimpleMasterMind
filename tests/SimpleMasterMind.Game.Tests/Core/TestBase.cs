namespace SimpleMasterMind.Game.Tests.Core;

using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;

public abstract class TestBase
{
    protected ServiceProvider Services = null!;
    protected IServiceScope Scope = null!;

    protected IServiceProvider Provider => Scope.ServiceProvider;

    [SetUp]
    public void BaseSetUp()
    {
        var sc = new ServiceCollection();
        ConfigureServices(sc);

        Services = sc.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateScopes = true,
            ValidateOnBuild = true
        });

        Scope = Services.CreateScope();
    }

    [TearDown]
    public void BaseTearDown()
    {
        Scope.Dispose();
        Services.Dispose();
    }

    /// <summary>
    /// Override in fixtures to configure services
    /// </summary>
    protected abstract void ConfigureServices(IServiceCollection services);
}