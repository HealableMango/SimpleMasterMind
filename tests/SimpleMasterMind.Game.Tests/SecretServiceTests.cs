using Microsoft.Extensions.DependencyInjection;
using SimpleMasterMind.Game.Services;
using SimpleMasterMind.Game.Tests.Core;
using SimpleMasterMind.Game.Utility;

namespace SimpleMasterMind.Game.Tests;

[TestFixture]
public class SecretServiceTests : TestBase
{
    protected override void ConfigureServices(IServiceCollection services)
    {
        services.AddSimpleMasterMindGame();
    }
    
    private ISecretService SecretService => Provider.GetRequiredService<ISecretService>();
    
    [Test]
    public void GenerateNew_LengthLessThanOrEqualToZero_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => SecretService.GenerateNew(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => SecretService.GenerateNew(-1));
    }

    [TestCase(1)]
    [TestCase(4)]
    [TestCase(10)]
    public void GenerateNew_ReturnsArrayOfCorrectLength(int length)
    {
        var secret = SecretService.GenerateNew(length);
        Assert.That(secret.Length, Is.EqualTo(length));
    }

    [Test]
    public void GenerateNew_AllDigitsBetween1And6Inclusive()
    {
        for (var i = 0; i < 50; i++)
        {
            var secret = SecretService.GenerateNew(4);
            Assert.That(secret, Has.All.InRange(1, 6));
        }
    }
}