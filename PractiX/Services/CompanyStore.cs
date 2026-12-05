using System.Text.Json;

namespace PractiX.Services;

/// <summary>Демо-хранилище: данные в памяти + JSON-файл App_Data/company.json.</summary>
public class CompanyStore
{
    private readonly object _sync = new();
    private readonly string _path;
    private readonly CompanyData _data;

    public CompanyStore(IWebHostEnvironment env)
    {
        _path = Path.Combine(env.ContentRootPath, "App_Data", "company.json");
        _data = File.Exists(_path)
            ? JsonSerializer.Deserialize<CompanyData>(File.ReadAllText(_path)) ?? Seed()
            : Seed();
    }

    public IReadOnlyList<Candidate> Candidates
    {
        get { lock (_sync) return _data.Candidates.ToList(); }
    }

    public Candidate? Find(string id)
    {
        lock (_sync) return _data.Candidates.FirstOrDefault(c => c.Id == id);
    }

    /// <summary>Решение возможно только по новой заявке.</summary>
    public bool Decide(string id, CandidateStatus status)
    {
        lock (_sync)
        {
            var c = _data.Candidates.FirstOrDefault(x => x.Id == id);
            if (c is null || c.Status != CandidateStatus.New) return false;
            c.Status = status;
            Save();
            return true;
        }
    }

    public void AddPractice(PracticeInput input, bool publish)
    {
        lock (_sync)
        {
            _data.Practices.Add(new Practice { Data = input, IsPublished = publish });
            Save();
        }
    }

    public ReviewInput? GetReview(string id)
    {
        lock (_sync) return _data.Reviews.GetValueOrDefault(id);
    }

    public void SaveReview(string id, ReviewInput review)
    {
        lock (_sync) { _data.Reviews[id] = review; Save(); }
    }

    public bool HasOffer(string id)
    {
        lock (_sync) return _data.Offers.Contains(id);
    }

    public void SendOffer(string id)
    {
        lock (_sync) { _data.Offers.Add(id); Save(); }
    }

    private void Save()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
        File.WriteAllText(_path, JsonSerializer.Serialize(_data, new JsonSerializerOptions { WriteIndented = true }));
    }

    private static CompanyData Seed()
    {
        static Candidate C(string id, string track, string uni, string skills, decimal score, int match,
            CandidateStatus status = CandidateStatus.New) =>
            new() { Id = id, Track = track, University = uni, Skills = skills, Score = score, Match = match, Status = status };

        return new CompanyData
        {
            Candidates =
            {
                C("014", "QA", "Bucheon", "QA · SQL · API", 4.9m, 98, CandidateStatus.Completed),
                C("001", "Frontend", "Webster", "React · JS · Git", 4.7m, 96, CandidateStatus.Approved),
                C("027", "Frontend", "Tashkent Tech", "React · TypeScript", 4.8m, 94),
                C("038", "Frontend", "Sarbon", "HTML · CSS · JS", 4.5m, 89),
                C("042", "Frontend", "Bucheon", "JavaScript · Git", 4.6m, 86),
                C("056", "Frontend", "Webster", "HTML · Figma", 4.4m, 81),
            }
        };
    }
}
