using Microsoft.Extensions.DependencyInjection;

namespace SimpleMasterMind.ConsoleApp;

internal static class Program
{
    public static void Main(string[] args)
    {
        using var provider = Setup.BuildServiceProvider();
        var runner = provider.GetRequiredService<ConsoleGameRunner>();
        runner.Run();
    }
}