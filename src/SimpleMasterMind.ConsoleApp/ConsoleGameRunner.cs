using SimpleMasterMind.Game.Interfaces;
using SimpleMasterMind.Game.Managers;

namespace SimpleMasterMind.ConsoleApp;

public class ConsoleGameRunner : IGameRunner
{
    private readonly IGameManager _game;

    public ConsoleGameRunner(IGameManager game)
    {
        _game = game;

        _game.GameStarted += OnGameStarted;
        _game.GuessSubmitted += OnGuessSubmitted;
        _game.GameEnded += OnGameEnded;
    }

    public void Run()
    {
        _game.StartNew();

        while (true)
        {
            var answer = ReadAnswerFromUser();

            try
            {
                _game.SubmitAnswer(answer);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                continue;
            }
            
            if (_game.State is GameState.Won or GameState.Lost)
            {
                Console.Write("Play again? (y/n): ");
                var input = Console.ReadLine()?.Trim().ToLowerInvariant();

                if (input is "y" or "yes")
                {
                    _game.StartNew();
                    continue;
                }

                break;
            }
        }
    }

    private static int[] ReadAnswerFromUser()
    {
        while (true)
        {
            Console.Write("Enter your guess (4 digits, each 1-6), e.g. 1234: ");
            var input = Console.ReadLine()?.Trim();

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Please enter a value.");
                continue;
            }

            input = input.Replace(" ", "");

            if (input.Length != 4)
            {
                Console.WriteLine("Guess must be exactly 4 digits.");
                continue;
            }

            var digits = new int[4];
            var valid = true;

            for (var i = 0; i < 4; i++)
            {
                if (!char.IsDigit(input[i]))
                {
                    valid = false;
                    break;
                }

                digits[i] = input[i] - '0';
                if (digits[i] >= 1 && digits[i] <= 6) continue;
                valid = false;
                break;
            }

            if (!valid)
            {
                Console.WriteLine("Invalid guess. Use 4 digits, each between 1 and 6.");
                continue;
            }

            return digits;
        }
    }

    private static void OnGameStarted(object? sender, GameStartedEventArgs e)
    {
        Console.WriteLine();
        Console.WriteLine("=== Simple MasterMind ===");
        Console.WriteLine($"Guess {e.SecretLength} digits. Each digit is 1-6. Attempts: {e.MaxAttempts}");
        Console.WriteLine("Hint: '+' correct digit & position, '-' correct digit wrong position.");
        Console.WriteLine("Pluses are printed first, then minuses.");
        Console.WriteLine();
    }

    private static void OnGuessSubmitted(object? sender, GuessSubmittedEventArgs e)
    {
        Console.WriteLine($"Hint: {e.Hint}");
        Console.WriteLine($"Attempts remaining: {e.AttemptsRemaining}");
        Console.WriteLine();
    }

    private static void OnGameEnded(object? sender, GameEndedEventArgs e)
    {
        var msg = e.State == GameState.Won
            ? $"You won in {e.AttemptsUsed} attempt(s)!"
            : "You lost! (No attempts remaining.)";

        Console.WriteLine(msg);
        Console.WriteLine();
    }
}