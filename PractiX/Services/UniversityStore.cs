using System.Text.Json;

namespace PractiX.Services;

/// <summary>Демо-хранилище университета: данные в памяти + JSON-файл App_Data/university.json.</summary>
public class UniversityStore
{
    private readonly object _sync = new();
    private readonly string _path;
    private readonly UniversityData _data;

    public UniversityStore(IWebHostEnvironment env)
    {
        _path = Path.Combine(env.ContentRootPath, "App_Data", "university.json");
        _data = Load() ?? Seed();
        _data.Pending = CsvImport.Sample(); // страница импорта открывается как в макете
    }

    public string Name { get { lock (_sync) return _data.Name; } }
    public string Semester { get { lock (_sync) return _data.Semester; } }
    public int TotalStudents { get { lock (_sync) return _data.TotalStudents; } }
    public int Unplaced { get { lock (_sync) return _data.Unplaced; } }

    public IReadOnlyList<DepartmentStat> Departments
    {
        get { lock (_sync) return _data.Departments.ToList(); }
    }

    public IReadOnlyList<Contract> Contracts
    {
        get { lock (_sync) return _data.Contracts.Select(c => c.Clone()).ToList(); }
    }

    public Contract? FindContract(string? id)
    {
        lock (_sync) return _data.Contracts.FirstOrDefault(c => c.Id == id)?.Clone();
    }

    public bool UpdateContract(string id, string? mentor, int? hours)
    {
        lock (_sync)
        {
            var c = _data.Contracts.FirstOrDefault(x => x.Id == id);
            if (c is null) return false;
            c.MentorContact = string.IsNullOrWhiteSpace(mentor) ? null : mentor.Trim();
            c.PlannedHours = hours;
            Save();
            return true;
        }
    }

    public bool RequestData(string id)
    {
        lock (_sync)
        {
            var c = _data.Contracts.FirstOrDefault(x => x.Id == id);
            if (c is null) return false;
            c.RequestedAtUtc = DateTime.UtcNow;
            Save();
            return true;
        }
    }

    public PendingImport? Pending
    {
        get { lock (_sync) return _data.Pending; }
    }

    public void SetPending(PendingImport? pending)
    {
        lock (_sync) _data.Pending = pending;
    }

    /// <summary>Записывает в профили только корректные строки; строки с ошибками не меняют данные.</summary>
    public ImportResult? ApplyImport()
    {
        lock (_sync)
        {
            var pending = _data.Pending;
            if (pending is null) return null;

            var applied = 0;
            foreach (var row in pending.Rows.Where(r => r.IsValid))
            {
                _data.Profiles[row.StudentId] = new StudentProfile
                {
                    StudentId = row.StudentId,
                    Grade = row.Grade!.Value,
                    CertificateUrl = string.IsNullOrWhiteSpace(row.CertificateUrl) ? null : row.CertificateUrl,
                    UpdatedUtc = DateTime.UtcNow
                };
                applied++;
            }
            var skipped = pending.Rows.Where(r => !r.IsValid).ToList();
            _data.Pending = null;
            Save();
            return new ImportResult(applied, skipped);
        }
    }

    private UniversityData? Load()
    {
        try
        {
            return File.Exists(_path)
                ? JsonSerializer.Deserialize<UniversityData>(File.ReadAllText(_path))
                : null;
        }
        catch (JsonException) { return null; }
    }

    private void Save()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
        File.WriteAllText(_path, JsonSerializer.Serialize(_data, new JsonSerializerOptions { WriteIndented = true }));
    }

    private static UniversityData Seed()
    {
        static Contract C(string id, string student, string company, string dept, ContractStatus status,
            string? mentor, int? hours) =>
            new() { Id = id, Student = student, Company = company, Department = dept, Status = status, MentorContact = mentor, PlannedHours = hours };

        return new UniversityData
        {
            TotalStudents = 240,
            Unplaced = 18,
            Departments =
            {
                new() { Name = "IT", Students = 80, Passed = 64, Offers = 24 },
                new() { Name = "Бизнес", Students = 64, Passed = 44, Offers = 14 },
                new() { Name = "Дизайн", Students = 56, Passed = 38, Offers = 12 },
                new() { Name = "Инженерия", Students = 40, Passed = 22, Offers = 4 },
            },
            Contracts =
            {
                C("PX-1001", "Студент 001", "DemoLab", "IT", ContractStatus.Approved, null, null),
                C("PX-1008", "Студент 008", "Data Bridge", "Бизнес", ContractStatus.Signed, "+998 90 111 22 33", 120),
                C("PX-1019", "Студент 019", "Cloud Team", "IT", ContractStatus.InProgress, "+998 91 222 33 44", 120),
                C("PX-1062", "Студент 062", "Pixel Studio", "Дизайн", ContractStatus.Completed, "+998 93 333 44 55", 100),
                C("PX-1074", "Студент 074", "Next Lab", "Инженерия", ContractStatus.Submitted, null, 80),
            }
        };
    }
}
