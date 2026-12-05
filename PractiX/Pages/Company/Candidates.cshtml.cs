using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using PractiX.Services;

namespace PractiX.Pages.Company;

public class CandidatesModel : PageModel
{
    private readonly CompanyStore _store;
    public CandidatesModel(CompanyStore store) => _store = store;

    public List<Candidate> Rows { get; private set; } = new();
    public List<SelectListItem> Universities { get; private set; } = new();
    public string? University { get; private set; }
    public string Sort { get; private set; } = "desc";
    public int Total { get; private set; }
    public int Waiting { get; private set; }
    public int Approved { get; private set; }
    public int Completed { get; private set; }

    public void OnGet(string? university, string? sort)
    {
        var all = _store.Candidates;
        University = string.IsNullOrWhiteSpace(university) ? null : university;
        Sort = sort == "asc" ? "asc" : "desc";

        Total = all.Count;
        Waiting = all.Count(c => c.Status == CandidateStatus.New);
        Approved = all.Count(c => c.Status == CandidateStatus.Approved);
        Completed = all.Count(c => c.Status == CandidateStatus.Completed);

        var filtered = all.Where(c => University is null || c.University == University);
        Rows = (Sort == "asc" ? filtered.OrderBy(c => c.Match) : filtered.OrderByDescending(c => c.Match)).ToList();

        Universities = all.Select(c => c.University).Distinct().Order()
            .Select(u => new SelectListItem(u + " ⌄", u, u == University))
            .Prepend(new SelectListItem("Все вузы ⌄", "", University is null))
            .ToList();
    }

    public IActionResult OnPostApprove(string id, string? university, string? sort) =>
        Decide(id, CandidateStatus.Approved, university, sort);

    public IActionResult OnPostReject(string id, string? university, string? sort) =>
        Decide(id, CandidateStatus.Rejected, university, sort);

    private IActionResult Decide(string id, CandidateStatus status, string? university, string? sort)
    {
        if (!_store.Decide(id, status))
            TempData["Flash"] = "По этой заявке решение уже принято.";
        return RedirectToPage(new { university, sort });
    }

    public static string StatusText(CandidateStatus s) => s switch
    {
        CandidateStatus.Approved => "одобрена",
        CandidateStatus.Rejected => "отклонена",
        CandidateStatus.Completed => "завершена",
        _ => "новая заявка"
    };

    public static string Score(decimal value) =>
        value.ToString("0.0", CultureInfo.InvariantCulture).Replace('.', ',');
}
