using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using SimpleMasterMind.Game.Managers;
using SimpleMasterMind.Game.Services;
using SimpleMasterMind.Game.Tests.Core;
using SimpleMasterMind.Game.Utility;

namespace SimpleMasterMind.Game.Tests;

[TestFixture]
public class GameManagerTests : TestBase
{
    protected override void ConfigureServices(IServiceCollection services)
    {
        services.AddSingleton(Substitute.For<IHintService>());
        services.AddSingleton(Substitute.For<ISecretService>());
        services.AddSimpleMasterMindGame();
    }
    private ISecretService SecretService => Services.GetRequiredService<ISecretService>();
    private IGameManager GameManager => Services.GetRequiredService<IGameManager>();
    private IHintService HintService => Services.GetRequiredService<IHintService>();
    
    [Test]
    public void StartNew_SetsStateAndGeneratesNewSecret()
    {
        SecretService.GenerateNew(4).Returns(new[] { 1, 2, 3, 4 });

        GameStartedEventArgs? startedArgs = null;
        var startedCount = 0;
        GameManager.GameStarted += (_, e) =>
        {
            startedCount++;
            startedArgs = e;
        };
        
        GameManager.StartNew();

        Assert.That(GameManager.State, Is.EqualTo(GameState.Playing));
        SecretService.Received(1).GenerateNew(4);
        
        Assert.That(startedCount, Is.EqualTo(1), "GameStarted should fire exactly once.");
        Assert.That(startedArgs, Is.Not.Null);
        Assert.That(startedArgs!.SecretLength, Is.EqualTo(4));
        Assert.That(startedArgs.MaxAttempts, Is.EqualTo(10));
    }

    [Test]
    public void SubmitAnswer_WhenNotStarted_Throws() 
        => Assert.Throws<InvalidOperationException>(() => GameManager.SubmitAnswer(new[] { 1, 2, 3, 4 }));

    [Test]
    public void SubmitAnswer_CorrectGuess_Wins()
    {
        var secret = new[] { 1, 2, 3, 4 };
        SecretService.GenerateNew(4).Returns(secret);

        GameManager.StartNew();

        GuessSubmittedEventArgs? guessArgs = null;
        GameEndedEventArgs? endArgs = null;

        GameManager.GuessSubmitted += (_, e) => guessArgs = e;
        GameManager.GameEnded += (_, e) => endArgs = e;

        GameManager.SubmitAnswer(new[] { 1, 2, 3, 4 });

        Assert.That(GameManager.State, Is.EqualTo(GameState.Won));

        Assert.That(guessArgs, Is.Not.Null);
        Assert.That(guessArgs!.AttemptNumber, Is.EqualTo(1));
        Assert.That(guessArgs.AttemptsRemaining, Is.EqualTo(9));
        Assert.That(guessArgs.Hint, Is.EqualTo("++++"));
        Assert.That(guessArgs.State, Is.EqualTo(GameState.Won));

        Assert.That(endArgs, Is.Not.Null);
        Assert.That(endArgs!.State, Is.EqualTo(GameState.Won));
        Assert.That(endArgs.AttemptsUsed, Is.EqualTo(1));
    }

    [Test]
    public void SubmitAnswer_IncorrectGuess_DoesNotWin()
    {
        var secret = new[] { 1, 2, 3, 4 };
        SecretService.GenerateNew(4).Returns(secret);

        HintService.GetHint(Arg.Any<int[]>(), secret).Returns("++-");

        GameManager.StartNew();

        GuessSubmittedEventArgs? guessArgs = null;
        GameEndedEventArgs? endArgs = null;

        GameManager.GuessSubmitted += (_, e) => guessArgs = e;
        GameManager.GameEnded += (_, e) => endArgs = e;

        var answer = new[] { 4, 2, 3, 3 };
        GameManager.SubmitAnswer(answer);

        Assert.That(GameManager.State, Is.EqualTo(GameState.Playing));

        Assert.That(guessArgs, Is.Not.Null);
        Assert.That(guessArgs!.AttemptNumber, Is.EqualTo(1));
        Assert.That(guessArgs.AttemptsRemaining, Is.EqualTo(9));
        Assert.That(guessArgs.Hint, Is.EqualTo("++-"));
        Assert.That(guessArgs.State, Is.EqualTo(GameState.Playing));

        Assert.That(endArgs, Is.Null);

        HintService.Received(1).GetHint(Arg.Any<int[]>(), secret);
    }

    [Test]
    public void SubmitAnswer_TenthIncorrectGuess_Loses()
    {
        var secret = new[] { 1, 2, 3, 4 };
        SecretService.GenerateNew(4).Returns(secret);

        HintService.GetHint(Arg.Any<int[]>(), secret).Returns("");

        GameManager.StartNew();

        GuessSubmittedEventArgs? lastGuessArgs = null;
        GameEndedEventArgs? endArgs = null;

        GameManager.GuessSubmitted += (_, e) => lastGuessArgs = e;
        GameManager.GameEnded += (_, e) => endArgs = e;

        for (var i = 0; i < 10; i++)
            GameManager.SubmitAnswer(new[] { 6, 6, 6, 6 });

        Assert.That(GameManager.State, Is.EqualTo(GameState.Lost));

        Assert.That(lastGuessArgs, Is.Not.Null);
        Assert.That(lastGuessArgs!.AttemptNumber, Is.EqualTo(10));
        Assert.That(lastGuessArgs.AttemptsRemaining, Is.EqualTo(0));
        Assert.That(lastGuessArgs.State, Is.EqualTo(GameState.Lost));

        Assert.That(endArgs, Is.Not.Null);
        Assert.That(endArgs!.State, Is.EqualTo(GameState.Lost));
        Assert.That(endArgs.AttemptsUsed, Is.EqualTo(10));

        HintService.Received(10).GetHint(Arg.Any<int[]>(), secret);
    }
}