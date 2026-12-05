namespace PractiX.Services;

/// <summary>Небольшие помощники для русского языка.</summary>
public static class Ru
{
    /// <summary>Склонение по числу: 1 договор, 2 договора, 5 договоров.</summary>
    public static string Plural(int n, string one, string few, string many)
    {
        var abs = Math.Abs(n);
        var last2 = abs % 100;
        var last = abs % 10;
        if (last2 is >= 11 and <= 14) return many;
        if (last == 1) return one;
        if (last is >= 2 and <= 4) return few;
        return many;
    }
}
