namespace PractiX.Models;

/// <summary>Поиск по сфере, названию, компании и навыкам. Допускает одну опечатку.</summary>
public static class InternshipSearch
{
    public static IEnumerable<Internship> Find(IEnumerable<Internship> items, string? query)
    {
        var terms = Words(query ?? "");
        return items.Where(item =>
        {
            var words = Words($"{item.Direction} {item.Title} {item.Company} {item.Keywords} {string.Join(' ', item.Skills)}");
            return terms.All(term => words.Any(word => Matches(word, term)));
        });
    }

    private static string[] Words(string text) =>
        text.ToLowerInvariant().Replace('ё', 'е')
            .Split(new[] { ' ', ',', '.', '-', '/', '·' }, StringSplitOptions.RemoveEmptyEntries);

    private static bool Matches(string word, string term)
    {
        // Короткие запросы (IT, QA) — только точное совпадение
        if (term.Length < 3) return word == term;
        if (word.StartsWith(term, StringComparison.Ordinal)) return true;
        return term.Length >= 5 && OneTypo(word, term);
    }

    // Одна замена, пропуск или лишняя буква
    private static bool OneTypo(string a, string b)
    {
        if (Math.Abs(a.Length - b.Length) > 1) return false;
        var i = 0;
        while (i < a.Length && i < b.Length && a[i] == b[i]) i++;
        var restA = a.Length > b.Length || a.Length == b.Length ? i + 1 : i;
        var restB = b.Length > a.Length || a.Length == b.Length ? i + 1 : i;
        return a[Math.Min(restA, a.Length)..] == b[Math.Min(restB, b.Length)..];
    }
}
