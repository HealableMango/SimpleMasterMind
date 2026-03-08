namespace SimpleMasterMind.Game.Services;

public interface IHintService
{
    string GetHint(int[] answer, int[] secret);
}

internal class HintService : IHintService
{
    public string GetHint(int[] answer, int[] secret)
    {
        if (answer is null) throw new ArgumentNullException(nameof(answer));
        
        if (answer.Length != secret.Length)
            throw new ArgumentException($"Answer must be length {secret.Length}.", nameof(answer));

        var usedSecret = new bool[secret.Length];
        var usedGuess = new bool[secret.Length];

        var plus = string.Empty;
        var minus = string.Empty;
        
        for (var i = 0; i < secret.Length; i++)
        {
            if (answer[i] == secret[i])
            {
                plus += '+';
                usedSecret[i] = true;
                usedGuess[i] = true;
            }
        }
        
        for (var i = 0; i < secret.Length; i++)
        {
            if (usedGuess[i]) continue;

            for (var j = 0; j < secret.Length; j++)
            {
                if (usedSecret[j]) continue;

                if (answer[i] == secret[j])
                {
                    minus += '-';
                    usedSecret[j] = true;
                    break;
                }
            }
        }

        return plus + minus;
    }
}