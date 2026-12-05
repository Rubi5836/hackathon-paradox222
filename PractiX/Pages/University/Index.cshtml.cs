using System.Globalization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PractiX.Services;

namespace PractiX.Pages.University;

public class IndexModel : PageModel
{
    // Шкала графика из макета: 64 студента занимают ~69% дорожки.
    private const double AxisMax = 92.5;

    private readonly UniversityStore _store;
    public IndexModel(UniversityStore store) => _store = store;

    public string Name { get; private set; } = "";
    public string Semester { get; private set; } = "";
    public int Students { get; private set; }
    public int Passed { get; private set; }
    public int Offers { get; private set; }
    public int Unplaced { get; private set; }
    public int Flagged { get; private set; }
    public IReadOnlyList<DepartmentStat> Departments { get; private set; } = Array.Empty<DepartmentStat>();
    public int[] Ticks { get; } = { 0, 20, 40, 60, 80 };

    public void OnGet()
    {
        Name = _store.Name;
        Semester = _store.Semester;
        Students = _store.TotalStudents;
        Unplaced = _store.Unplaced;
        Departments = _store.Departments;
        Passed = Departments.Sum(d => d.Passed);
        Offers = Departments.Sum(d => d.Offers);
        Flagged = _store.Contracts.Count(c => c.Missing > 0);
    }

    public string Share(int part) => Percent(part, Students);

    /// <summary>Ширина заливки в процентах дорожки (всегда с точкой — это CSS).</summary>
    public string Width(int value) =>
        Math.Min(100, value / AxisMax * 100).ToString("0.##", CultureInfo.InvariantCulture);

    private static string Percent(int part, int total)
    {
        if (total <= 0) return "0%";
        var v = Math.Round(part * 100.0 / total, 1);
        return v.ToString("0.#", CultureInfo.InvariantCulture).Replace('.', ',') + "%";
    }
}
