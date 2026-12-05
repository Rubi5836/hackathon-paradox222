using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PractiX.Models;

namespace PractiX.Pages.Student;

public class SearchModel : PageModel
{
    // Текст из поля «Профессия»
    [BindProperty(SupportsGet = true)] public string? Q { get; set; }
    // Выбранная специальность
    [BindProperty(SupportsGet = true)] public string? Spec { get; set; }

    public List<Internship> Results { get; private set; } = new();
    public string? ActiveSpec { get; private set; }

    // Специальности для каждого направления
    private static readonly Dictionary<string, string[]> Specialties = new()
    {
        ["IT"] = new[] { "Frontend", "Backend", "QA", "UI/UX" },
        ["Дизайн"] = new[] { "UI/UX" },
        ["Медицина"] = new[] { "Врач", "Фармацевт" },
        ["Бизнес"] = new[] { "Аналитик" },
        ["Финансы"] = new[] { "Бухгалтер" },
        ["Маркетинг"] = new[] { "SMM" },
        ["Инженерия"] = new[] { "Инженер" },
        ["Образование"] = new[] { "Преподаватель" },
        ["Право"] = new[] { "Юрист" },
        ["Туризм"] = new[] { "Гостиница" }
    };

    public List<string> SpecChips { get; private set; } = new();
    // Все направления из каталога
    public List<string> DirectionChips { get; } = DemoData.Catalog.Select(i => i.Direction).Distinct().ToList();
    public string? ActiveDirection { get; private set; }

    public void OnGet()
    {
        var firstVisit = !Request.Query.ContainsKey("q") && Spec is null;
        if (firstVisit) Q = "IT";

        // Как в макете: при первом входе подсвечен Frontend, но показаны все IT-практики
        ActiveSpec = firstVisit ? "Frontend" : Spec;

        // Кнопка специальности ищет по всему каталогу, иначе ищем по тексту поля
        var bySpec = !string.IsNullOrWhiteSpace(Spec);
        Results = InternshipSearch.Find(DemoData.Catalog, bySpec ? Spec : Q)
            .OrderByDescending(i => i.Match).ToList();

        // Фильтры подстраиваются под найденные направления
        var directions = Results.Select(i => i.Direction).Distinct().ToList();
        var showDefault = directions.Count == 0 || (!bySpec && string.IsNullOrWhiteSpace(Q));
        ActiveDirection = !showDefault && directions.Count == 1 ? directions[0] : null;
        if (bySpec) Q = ActiveDirection;

        SpecChips = (showDefault ? new List<string> { "IT" } : directions)
            .SelectMany(d => Specialties.GetValueOrDefault(d, Array.Empty<string>()))
            .Distinct().ToList();
    }

    public string CountText =>
        Results.Count % 10 == 1 && Results.Count % 100 != 11 ? "предложение"
        : Results.Count % 10 is >= 2 and <= 4 && Results.Count % 100 is < 12 or > 14 ? "предложения"
        : "предложений";
}
