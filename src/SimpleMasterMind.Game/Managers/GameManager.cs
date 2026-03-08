using SimpleMasterMind.Game.Services;

namespace SimpleMasterMind.Game.Managers;

public sealed record GameStartedEventArgs(int SecretLength, int MaxAttempts);
public sealed record GuessSubmittedEventArgs(int AttemptNumber, int AttemptsRemaining, string Hint, GameState State);
public sealed record GameEndedEventArgs(GameState State, int AttemptsUsed);

public interface IGameManager
{
    event EventHandler<GameStartedEventArgs>? GameStarted;
    event EventHandler<GuessSubmittedEventArgs>? GuessSubmitted;
    event EventHandler<GameEndedEventArgs>? GameEnded;
    GameState State { get; }

    void StartNew();
    void SubmitAnswer(int[] answer);
}

internal class GameManager(IHintService hintService, ISecretService secretService) : IGameManager
{
    public event EventHandler<GameStartedEventArgs>? GameStarted;
    public event EventHandler<GuessSubmittedEventArgs>? GuessSubmitted;
    public event EventHandler<GameEndedEventArgs>? GameEnded;

    private const int SecretLength = 4;
    private const int MaxAttempts = 10;
    private int[]? _secret;
    private int _attempts;
    
    public GameState State { get; private set; } = GameState.Starting;
    
    public void StartNew()
    {
        _secret = secretService.GenerateNew(SecretLength);
        _attempts = 0;
        State = GameState.Playing;
        GameStarted?.Invoke(this, new GameStartedEventArgs(SecretLength, MaxAttempts));
    }

    public void SubmitAnswer(int[] answer)
    {
        if (answer is null) throw new ArgumentNullException(nameof(answer));
        if (State is GameState.Won or GameState.Lost)
            throw new InvalidOperationException("Game is over. Start a new game to continue.");
        if (_secret is null)
            throw new InvalidOperationException("Game has not been started. Call StartNew().");
        if (answer.Length != _secret.Length)
            throw new ArgumentException($"Answer must be length {_secret.Length}.", nameof(answer));

        _attempts++;
        
        var isCorrect = true;
        for (var i = 0; i < _secret.Length; i++)
        {
            if (answer[i] != _secret[i])
            {
                isCorrect = false;
                break;
            }
        }

        var hint = isCorrect ? new string('+', _secret.Length) : hintService.GetHint(answer, _secret);

        if (isCorrect)
        {
            State = GameState.Won;
        }
        else if (_attempts >= MaxAttempts)
        {
            State = GameState.Lost;
        }
        else
        {
            State = GameState.Playing;
        }

        var attemptsRemaining = Math.Max(0, MaxAttempts - _attempts);
        GuessSubmitted?.Invoke(this, new GuessSubmittedEventArgs(
            AttemptNumber: _attempts,
            AttemptsRemaining: attemptsRemaining,
            Hint: hint,
            State: State
        ));

        if (State is GameState.Won or GameState.Lost)
        {
            GameEnded?.Invoke(this, new GameEndedEventArgs(
                State: State,
                AttemptsUsed: _attempts
            ));
        }
    }
}