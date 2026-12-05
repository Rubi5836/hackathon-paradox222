using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PractiX.Services;

namespace PractiX.Pages.Student;

public class ApplicationsModel : PageModel
{
    public void OnGet() { }

    public IActionResult OnGetAdvice(string? q) => new JsonResult(SkillAdvisor.Answer(q));
}
