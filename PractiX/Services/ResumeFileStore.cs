using System.Text.Json;

namespace PractiX.Services;

public record ResumeFile(Guid Id, string Name, string Extension, long Size);

/// <summary>Файлы резюме лежат в App_Data (не в wwwroot) под случайными именами.</summary>
public class ResumeFileStore
{
    public const long MaxBytes = 10 * 1024 * 1024;
    public static readonly string[] Allowed = { ".pdf", ".doc", ".docx", ".jpg", ".jpeg", ".png" };

    private readonly object _sync = new();
    private readonly string _folder;
    private readonly string _index;
    private readonly List<ResumeFile> _files;

    public ResumeFileStore(IWebHostEnvironment env)
    {
        _folder = Path.Combine(env.ContentRootPath, "App_Data", "resume");
        _index = Path.Combine(_folder, "index.json");
        _files = File.Exists(_index)
            ? JsonSerializer.Deserialize<List<ResumeFile>>(File.ReadAllText(_index)) ?? new()
            : new();
    }

    public IReadOnlyList<ResumeFile> All
    {
        get { lock (_sync) return _files.ToList(); }
    }

    public ResumeFile? Find(Guid id)
    {
        lock (_sync) return _files.FirstOrDefault(f => f.Id == id);
    }

    public string PathOf(ResumeFile file) => Path.Combine(_folder, file.Id + file.Extension);

    public void Add(IFormFile upload)
    {
        var name = Path.GetFileName(upload.FileName);
        var file = new ResumeFile(Guid.NewGuid(), name, Path.GetExtension(name).ToLowerInvariant(), upload.Length);
        lock (_sync)
        {
            Directory.CreateDirectory(_folder);
            using (var target = File.Create(PathOf(file))) upload.CopyTo(target);
            _files.Add(file);
            Save();
        }
    }

    public void Delete(Guid id)
    {
        lock (_sync)
        {
            var file = _files.FirstOrDefault(f => f.Id == id);
            if (file is null) return;
            File.Delete(PathOf(file));
            _files.Remove(file);
            Save();
        }
    }

    private void Save() => File.WriteAllText(_index, JsonSerializer.Serialize(_files));
}
