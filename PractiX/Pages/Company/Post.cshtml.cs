using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using PractiX.Services;

namespace PractiX.Pages.Company;

public class PostModel : PageModel
{
    private readonly CompanyStore _store;
    public PostModel(CompanyStore store) => _store = store;

    [BindProperty]
    public PracticeInput Input { get; set; } = new();

    public IEnumerable<SelectListItem> Directions => Options("IT", "Дизайн", "Бизнес");
    public IEnumerable<SelectListItem> Formats => Options("Гибридный", "Офис", "Удалённо");

    private static IEnumerable<SelectListItem> Options(params string[] values) =>
        values.Select(v => new SelectListItem(v + " ⌄", v));

    public void OnGet() => Input = new PracticeInput
    {
        Title = "Frontend-стажёр",
        Direction = "IT",
        Format = "Гибридный",
        City = "Ташкент",
        StartAndDuration = "15 сентября · 8 недель",
        Workload = "20 часов в неделю",
        Seats = 3,
        Skills = "JavaScript   ·   React   ·   Git",
        Tasks = "Разрабатывать интерфейсы личного кабинета, работать с компонентами и исправлять небольшие ошибки под руководством наставника.",
        Offer = "Наставник, гибкий график и сертификат. Возможность оффера по результатам практики."
    };

    public IActionResult OnPostPublish() => Save(publish: true);
    public IActionResult OnPostDraft() => Save(publish: false);

    private IActionResult Save(bool publish)
    {
        if (!ModelState.IsValid) return Page();

        _store.AddPractice(Input, publish);
        TempData["Flash"] = publish
            ? $"Практика «{Input.Title}» опубликована."
            : $"Черновик «{Input.Title}» сохранён.";
        return RedirectToPage();
    }
}
