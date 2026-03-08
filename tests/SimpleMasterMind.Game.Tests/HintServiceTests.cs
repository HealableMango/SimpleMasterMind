using Microsoft.Extensions.DependencyInjection;
using SimpleMasterMind.Game.Services;
using SimpleMasterMind.Game.Tests.Core;
using SimpleMasterMind.Game.Utility;

namespace SimpleMasterMind.Game.Tests;

[TestFixture]
public class HintServiceTests : TestBase
{
    protected override void ConfigureServices(IServiceCollection services)
    {
        services.AddSimpleMasterMindGame();
    }
    
    private IHintService HintService => Provider.GetRequiredService<IHintService>();
    
    [Test]
    public void GetHint_AnswerNull_Throws() 
        => Assert.Throws<ArgumentNullException>(() => HintService.GetHint(null!, new[] { 1, 2, 3, 4 }));

    [Test]
    public void GetHint_LengthMismatch_Throws() 
        => Assert.Throws<ArgumentException>(() => HintService.GetHint(new[] { 1, 2, 3 }, new[] { 1, 2, 3, 4 }));

    [TestCase(new[] { 1, 2, 3, 4 }, new[] { 1, 2, 3, 4 }, "++++")]
    [TestCase(new[] { 1, 1, 1, 1 }, new[] { 2, 2, 2, 2 }, "")]
    [TestCase(new[] { 4, 1, 2, 3 }, new[] { 1, 2, 3, 4 }, "----")]
    [TestCase(new[] { 4, 2, 3, 3 }, new[] { 1, 2, 3, 4 }, "++-")]
    [TestCase(new[] { 1, 1, 1, 1 }, new[] { 1, 2, 3, 4 }, "+")]
    [TestCase(new[] { 1, 2, 1, 2 }, new[] { 1, 1, 2, 2 }, "++--")]
    public void GetHint_Scenarios_ReturnExpected(int[] answer, int[] secret, string expected)
    {
        var hint = HintService.GetHint(answer, secret);
        Assert.That(hint, Is.EqualTo(expected));
    }
}