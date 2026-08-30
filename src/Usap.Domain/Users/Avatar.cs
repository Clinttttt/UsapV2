namespace Usap.Domain.Users;

public sealed class Avatar
{
    private Avatar()
    {
    }

    public int Id { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string Symbol { get; private set; } = string.Empty;

    public string GradientStart { get; private set; } = string.Empty;

    public string GradientEnd { get; private set; } = string.Empty;

    public static Avatar Create(int id, string name, string symbol, string gradientStart, string gradientEnd) =>
        new()
        {
            Id = id,
            Name = name,
            Symbol = symbol,
            GradientStart = gradientStart,
            GradientEnd = gradientEnd
        };
}
