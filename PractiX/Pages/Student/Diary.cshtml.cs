using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PractiX.Services;

namespace PractiX.Pages.Student;

public class DiaryModel : PageModel
{
    private static readonly string[] Ranges =
    {
        "1–7 сентября", "8–14 сентября", "15–21 сентября",
        "22–28 сентября", "29 сентября – 5 октября", "6–12 октября"
    };

    private readonly DiaryStore _store;
    public DiaryModel(DiaryStore store) => _store = store;

    [BindProperty] public DiaryEntry Input { get; set; } = new();

    public int Week { get; private set; } = 1;
    public string Range => Ranges[Week - 1];
    public bool Submitted { get; private set; }

    public List<string> Missing
    {
        get
        {
            var list = new List<string>();
            if (string.IsNullOrWhiteSpace(Input.Result)) list.Add("результат работы");
            if (Input.Hours is null or < 1 or > 60) list.Add("количество часов");
            return list;
        }
    }

    public void OnGet(int week = 1)
    {
        SetWeek(week);
        Input = _store.Get(Week) ?? new DiaryEntry
        {
            Done = Week == 1
                ? "Изучил требования к личному кабинету. Составил 12 тест-кейсов для регистрации и проверил 3 ключевых сценария."
                : null
        };
        Submitted = Input.Submitted;
    }

    public IActionResult OnPostDraft(int week = 1) => Save(week, submit: false);
    public IActionResult OnPostSubmit(int week = 1) => Save(week, submit: true);

    private IActionResult Save(int week, bool submit)
    {
        SetWeek(week);
        if (!ModelState.IsValid || (submit && Missing.Count > 0)) return Page();

        Input.Submitted = submit;
        if (_store.Save(Week, Input))
            TempData["DiaryModal"] = submit ? "sent" : "draft";
        return RedirectToPage(new { week = Week });
    }

    private void SetWeek(int week) => Week = Math.Clamp(week, 1, Ranges.Length);
}
