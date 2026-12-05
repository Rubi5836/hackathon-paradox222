using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PractiX.Services;

namespace PractiX.Pages.Student;

public class ResumeAddModel : PageModel
{
    private readonly ResumeFileStore _store;
    public ResumeAddModel(ResumeFileStore store) => _store = store;

    public string? Error { get; private set; }

    public void OnGet() { }

    public IActionResult OnPost(IFormFile? upload)
    {
        if (upload is null || upload.Length == 0)
            Error = "Выберите файл.";
        else if (upload.Length > ResumeFileStore.MaxBytes)
            Error = "Файл больше 10 МБ.";
        else if (!ResumeFileStore.Allowed.Contains(Path.GetExtension(upload.FileName).ToLowerInvariant()))
            Error = "Подходят только PDF, DOC, DOCX, JPG и PNG.";

        if (Error is not null) return Page();

        _store.Add(upload!);
        return RedirectToPage("/Student/Resume");
    }
}
