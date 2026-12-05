using System.Text.Json.Serialization;

namespace PractiX.Services;

public enum ContractStatus { Submitted, Approved, Signed, InProgress, Completed }

public class DepartmentStat
{
    public string Name { get; set; } = "";
    public int Students { get; set; }
    public int Passed { get; set; }
    public int Offers { get; set; }
}

public class Contract
{
    public string Id { get; set; } = "";
    public string Student { get; set; } = "";
    public string Company { get; set; } = "";
    public string Department { get; set; } = "";
    public ContractStatus Status { get; set; }
    public string? MentorContact { get; set; }
    public int? PlannedHours { get; set; }
    public DateTime? RequestedAtUtc { get; set; }

    /// <summary>Сколько обязательных полей не заполнено.</summary>
    [JsonIgnore]
    public int Missing =>
        (string.IsNullOrWhiteSpace(MentorContact) ? 1 : 0) +
        (PlannedHours is null or <= 0 ? 1 : 0);

    public Contract Clone() => (Contract)MemberwiseClone();
}

public class ImportRow
{
    public int Line { get; set; }
    public string StudentId { get; set; } = "";
    public string University { get; set; } = "";
    public string GradeText { get; set; } = "";
    public int? Grade { get; set; }
    public string CertificateUrl { get; set; } = "";

    /// <summary>Короткая причина для столбца «Проверка».</summary>
    public string? Error { get; set; }
    /// <summary>Полная фраза для плашки под таблицей.</summary>
    public string? BannerError { get; set; }
    /// <summary>Что исправить, — для окна после импорта.</summary>
    public string? FixHint { get; set; }

    public bool IsValid => Error is null;
}

public class PendingImport
{
    public string FileName { get; set; } = "";
    public long SizeBytes { get; set; }
    public List<ImportRow> Rows { get; set; } = new();

    public int Ready => Rows.Count(r => r.IsValid);
    public int Errors => Rows.Count(r => !r.IsValid);
}

public class StudentProfile
{
    public string StudentId { get; set; } = "";
    public int Grade { get; set; }
    public string? CertificateUrl { get; set; }
    public DateTime UpdatedUtc { get; set; } = DateTime.UtcNow;
}

public record ImportResult(int Applied, IReadOnlyList<ImportRow> Skipped);

public class UniversityData
{
    public string Name { get; set; } = "Webster";
    public string Semester { get; set; } = "осенний семестр 2026";
    public int TotalStudents { get; set; }
    public int Unplaced { get; set; }
    public List<DepartmentStat> Departments { get; set; } = new();
    public List<Contract> Contracts { get; set; } = new();
    public Dictionary<string, StudentProfile> Profiles { get; set; } = new();

    /// <summary>Загруженный, но ещё не подтверждённый CSV — хранится только в памяти.</summary>
    [JsonIgnore]
    public PendingImport? Pending { get; set; }
}
