using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PractiX.Services;

namespace PractiX.Pages.Student;

public class ResumeModel : PageModel
{
    private readonly ResumeFileStore _store;
    public ResumeModel(ResumeFileStore store) => _store = store;

    public IReadOnlyList<ResumeFile> Files { get; private set; } = Array.Empty<ResumeFile>();

    public void OnGet() => Files = _store.All;

    public IActionResult OnGetFile(Guid id)
    {
        var file = _store.Find(id);
        if (file is null) return NotFound();
        return PhysicalFile(_store.PathOf(file), "application/octet-stream", file.Name);
    }

    public IActionResult OnPostDelete(Guid id)
    {
        _store.Delete(id);
        return RedirectToPage();
    }
}
