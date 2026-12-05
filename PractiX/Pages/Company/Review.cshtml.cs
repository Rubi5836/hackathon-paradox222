using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using PractiX.Services;

namespace PractiX.Pages.Company;

public class ReviewModel : PageModel
{
    private const string DefaultStudent = "014";
    private readonly CompanyStore _store;
    public ReviewModel(CompanyStore store) => _store = store;

    [BindProperty]
    public ReviewInput Input { get; set; } = new();

    public Candidate Student { get; private set; } = new();
    public bool OfferSent { get; private set; }

    public IEnumerable<SelectListItem> Marks =>
        Enumerable.Range(1, 5).Reverse().Select(n => new SelectListItem($"{n} / 5", n.ToString()));

    public IActionResult OnGet(string? id)
    {
        if (!Load(id)) return NotFound();

        Input = _store.GetReview(Student.Id) ?? new ReviewInput
        {
            Strengths = "Внимательно проверяет сценарии, понятно описывает ошибки и быстро учитывает обратную связь.",
            Growth = "Продолжить изучение автоматизации тестирования и больше практиковаться с API.",
            Recommendation = "Готов к позиции junior QA с поддержкой наставника.",
            AllowInResume = true
        };
        return Page();
    }

    public IActionResult OnPost(string? id)
    {
        if (!Load(id)) return NotFound();
        if (!ModelState.IsValid) return Page();

        _store.SaveReview(Student.Id, Input);
        TempData["Modal"] = "review";
        TempData["InResume"] = Input.AllowInResume;
        return RedirectToPage(new { id = Student.Id });
    }

    public IActionResult OnPostOffer(string? id)
    {
        if (!Load(id)) return NotFound();

        // Форма оффера не содержит полей отзыва, поэтому их проверка здесь не нужна.
        ModelState.Clear();
        _store.SendOffer(Student.Id);
        TempData["Modal"] = "offer";
        return RedirectToPage(new { id = Student.Id });
    }

    // Отзыв доступен только по завершённой практике.
    private bool Load(string? id)
    {
        var student = _store.Find(id ?? DefaultStudent);
        if (student is null || student.Status != CandidateStatus.Completed) return false;
        Student = student;
        OfferSent = _store.HasOffer(student.Id);
        return true;
    }
}
