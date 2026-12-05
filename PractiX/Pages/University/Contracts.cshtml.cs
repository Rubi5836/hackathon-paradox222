using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PractiX.Services;

namespace PractiX.Pages.University;

public class ContractsModel : PageModel
{
    private readonly UniversityStore _store;
    public ContractsModel(UniversityStore store) => _store = store;

    public string UniversityName { get; private set; } = "";
    public string Semester { get; private set; } = "";
    public List<Contract> Rows { get; private set; } = new();
    public int Total { get; private set; }
    public int Flagged { get; private set; }
    public Contract? Selected { get; private set; }
    public string? StatusFilter { get; private set; }
    public bool OnlyIssues { get; private set; }

    public void OnGet(string? status, string? issues, string? id)
    {
        var all = _store.Contracts;
        UniversityName = _store.Name;
        Semester = _store.Semester;
        Total = all.Count;
        Flagged = all.Count(c => c.Missing > 0);

        StatusFilter = Enum.TryParse<ContractStatus>(status, out var st) && Enum.IsDefined(st) ? st.ToString() : null;
        OnlyIssues = issues == "1";

        Rows = all
            .Where(c => StatusFilter is null || c.Status.ToString() == StatusFilter)
            .Where(c => !OnlyIssues || c.Missing > 0)
            .ToList();

        // Карточка внизу: выбранный договор, иначе первый с замечаниями, иначе первый в списке.
        Selected = all.FirstOrDefault(c => c.Id == id)
                   ?? Rows.FirstOrDefault(c => c.Missing > 0)
                   ?? Rows.FirstOrDefault();
    }

    public IActionResult OnPostSave(string id, string? mentor, string? hours, string? status, string? issues)
    {
        int? plannedHours = null;
        if (!string.IsNullOrWhiteSpace(hours))
        {
            if (!int.TryParse(hours.Trim(), out var h) || h is < 1 or > 1000)
            {
                TempData["Flash"] = "Плановое количество часов — число от 1 до 1000.";
                return Back(id, status, issues);
            }
            plannedHours = h;
        }
        if (mentor is { Length: > 120 })
        {
            TempData["Flash"] = "Контакт наставника — не длиннее 120 символов.";
            return Back(id, status, issues);
        }

        if (!_store.UpdateContract(id, mentor, plannedHours))
            return NotFound();

        var missing = _store.FindContract(id)!.Missing;
        TempData["Flash"] = $"Изменения по договору {id} сохранены." +
                            (missing > 0 ? $" Пропущено полей: {missing}." : " Все обязательные поля заполнены.");
        return Back(id, status, issues);
    }

    public IActionResult OnPostRequest(string id, string? status, string? issues)
    {
        var c = _store.FindContract(id);
        if (c is null || !_store.RequestData(id)) return NotFound();

        TempData["Flash"] = $"Запрос на недостающие данные отправлен в {c.Company}.";
        return Back(id, status, issues);
    }

    private IActionResult Back(string id, string? status, string? issues) =>
        Redirect(Url.Page("/University/Contracts", new { id, status, issues }) + "#detail");

    public static string StatusText(ContractStatus s) => s switch
    {
        ContractStatus.Submitted => "Подана",
        ContractStatus.Approved => "Одобрена",
        ContractStatus.Signed => "Договор подписан",
        ContractStatus.InProgress => "Практика идёт",
        ContractStatus.Completed => "Завершена",
        _ => ""
    };

    public static string StatusCss(ContractStatus s) => s switch
    {
        ContractStatus.Approved => "blue",
        ContractStatus.Signed => "purple",
        ContractStatus.InProgress => "orange",
        ContractStatus.Completed => "green",
        _ => "neutral"
    };
}
