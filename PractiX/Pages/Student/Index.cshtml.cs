using Microsoft.AspNetCore.Mvc.RazorPages;
using PractiX.Models;

namespace PractiX.Pages.Student;

public class IndexModel : PageModel
{
    public int ProfilePercent { get; } = 80;
    public List<Internship> Recommended { get; } = DemoData.Recommended;
}
