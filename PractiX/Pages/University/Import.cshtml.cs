using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PractiX.Services;

namespace PractiX.Pages.University;

public class ImportModel : PageModel
{
    private const long MaxBytes = 10 * 1024 * 1024;

    private readonly UniversityStore _store;
    public ImportModel(UniversityStore store) => _store = store;

    public PendingImport? Pending { get; private set; }
    public string UniversityName { get; private set; } = "";
    public string? ModalText { get; private set; }

    public void OnGet()
    {
        Pending = _store.Pending;
        UniversityName = _store.Name;
        ModalText = TempData["ModalText"] as string;
    }

    public async Task<IActionResult> OnPostUploadAsync(IFormFile? file)
    {
        if (file is null || file.Length == 0)
            return Fail("Выбери CSV-файл с оценками и сертификатами.");
        if (file.Length > MaxBytes)
            return Fail("Файл больше 10 МБ. Раздели его на несколько частей.");
        if (!file.FileName.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
            return Fail("Нужен файл в формате CSV.");

        string text;
        try
        {
            using var reader = new StreamReader(file.OpenReadStream(), new UTF8Encoding(false, true));
            text = await reader.ReadToEndAsync();
        }
        catch (DecoderFallbackException)
        {
            return Fail("Файл должен быть в кодировке UTF-8.");
        }

        var parsed = CsvImport.Parse(text);
        if (parsed.MissingColumns.Count > 0)
            return Fail("В CSV нет обязательных столбцов: " + string.Join(", ", parsed.MissingColumns) + ".");
        if (parsed.Rows.Count == 0)
            return Fail("В файле нет строк для импорта.");

        var name = Path.GetFileName(file.FileName);
        _store.SetPending(new PendingImport
        {
            FileName = name.Length > 100 ? name[..100] : name,
            SizeBytes = file.Length,
            Rows = parsed.Rows
        });
        return RedirectToPage();
    }

    public IActionResult OnPostSample()
    {
        _store.SetPending(CsvImport.Sample());
        return RedirectToPage();
    }

    public IActionResult OnGetSampleCsv() =>
        File(new UTF8Encoding(true).GetPreamble().Concat(Encoding.UTF8.GetBytes(CsvImport.SampleCsv)).ToArray(),
            "text/csv", "practix_webster_sample.csv");

    public IActionResult OnPostConfirm()
    {
        var result = _store.ApplyImport();
        if (result is null || result.Applied == 0)
        {
            TempData["Flash"] = "Нет корректных строк для импорта.";
            return RedirectToPage();
        }

        var n = result.Applied;
        var text = Ru.Plural(n, "Обновлён", "Обновлены", "Обновлено") + $" {n} " +
                   Ru.Plural(n, "профиль студента", "профиля студентов", "профилей студентов") + ".";
        if (result.Skipped.Count == 1)
            text += $" Строка с ошибкой пропущена: {result.Skipped[0].FixHint} и загрузи её повторно.";
        else if (result.Skipped.Count > 1)
            text += $" Строки с ошибками пропущены ({result.Skipped.Count}): исправь CSV и загрузи их повторно.";

        TempData["ModalText"] = text;
        return RedirectToPage();
    }

    public string SizeText(long bytes) =>
        (bytes / 1024.0).ToString("0.0", System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',') + " КБ";

    public string CountText(PendingImport p)
    {
        var ready = $"{p.Ready} " + (p.Ready % 10 == 1 && p.Ready % 100 != 11 ? "готова" : "готовы");
        return p.Errors == 0
            ? ready
            : $"{ready} · {p.Errors} {Ru.Plural(p.Errors, "ошибка", "ошибки", "ошибок")}";
    }

    private IActionResult Fail(string message)
    {
        TempData["Flash"] = message;
        return RedirectToPage();
    }
}
