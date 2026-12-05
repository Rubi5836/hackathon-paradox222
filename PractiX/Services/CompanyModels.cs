using System.ComponentModel.DataAnnotations;

namespace PractiX.Services;

public enum CandidateStatus { New, Approved, Rejected, Completed }

public class Candidate
{
    public string Id { get; set; } = "";
    public string Track { get; set; } = "";
    public string University { get; set; } = "";
    public string Skills { get; set; } = "";
    public decimal Score { get; set; }
    public int Match { get; set; }
    public CandidateStatus Status { get; set; }
}

public class PracticeInput
{
    private const string Required_ = "Заполните это поле";

    [Required(ErrorMessage = Required_), StringLength(120)]
    public string Title { get; set; } = "";
    [Required(ErrorMessage = Required_)]
    public string Direction { get; set; } = "";
    [Required(ErrorMessage = Required_)]
    public string Format { get; set; } = "";
    [Required(ErrorMessage = Required_), StringLength(80)]
    public string City { get; set; } = "";
    [Required(ErrorMessage = Required_), StringLength(120)]
    public string StartAndDuration { get; set; } = "";
    [StringLength(80)]
    public string? Workload { get; set; }
    [Range(1, 100, ErrorMessage = "От 1 до 100")]
    public int? Seats { get; set; }
    [Required(ErrorMessage = Required_), StringLength(300)]
    public string Skills { get; set; } = "";
    [Required(ErrorMessage = Required_), StringLength(2000)]
    public string Tasks { get; set; } = "";
    [StringLength(1000)]
    public string? Offer { get; set; }
}

public class Practice
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public bool IsPublished { get; set; }
    public DateTime SavedAtUtc { get; set; } = DateTime.UtcNow;
    public PracticeInput Data { get; set; } = new();
}

public class ReviewInput
{
    [Range(1, 5)] public int Quality { get; set; } = 5;
    [Range(1, 5)] public int Independence { get; set; } = 4;
    [Range(1, 5)] public int Communication { get; set; } = 5;
    [Required(ErrorMessage = "Заполните это поле"), StringLength(2000)]
    public string Strengths { get; set; } = "";
    [StringLength(2000)] public string? Growth { get; set; }
    [StringLength(2000)] public string? Recommendation { get; set; }
    public bool AllowInResume { get; set; }
}

public class CompanyData
{
    public List<Candidate> Candidates { get; set; } = new();
    public List<Practice> Practices { get; set; } = new();
    public Dictionary<string, ReviewInput> Reviews { get; set; } = new();
    public HashSet<string> Offers { get; set; } = new();
}
