namespace SimpleMasterMind.Game.Services;

public interface ISecretService
{
    int[] GenerateNew(int length);
}

internal class SecretService : ISecretService
{
    private const int MinDigit = 1;
    private const int MaxDigitExclusive = 7; // 1..6 inclusive
    
    public int[] GenerateNew(int length)
    {
        if (length <= 0)
            throw new ArgumentOutOfRangeException(nameof(length), length, "Length must be greater than zero.");
        var secret = new int[length];

        for (var i = 0; i < length; i++)
        {
            secret[i] = Random.Shared.Next(MinDigit, MaxDigitExclusive);
        }

        return secret;
    }
}