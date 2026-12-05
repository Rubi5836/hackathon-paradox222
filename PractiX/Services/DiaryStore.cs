using System.Text.Json;

namespace PractiX.Services;

public class DiaryEntry
{
    public string? Done { get; set; }
    public string? Result { get; set; }
    public int? Hours { get; set; }
    public bool Submitted { get; set; }
}

/// <summary>Записи дневника: в памяти и в App_Data/diary.json.</summary>
public class DiaryStore
{
    private readonly object _sync = new();
    private readonly string _path;
    private readonly Dictionary<int, DiaryEntry> _entries;

    public DiaryStore(IWebHostEnvironment env)
    {
        _path = Path.Combine(env.ContentRootPath, "App_Data", "diary.json");
        _entries = File.Exists(_path)
            ? JsonSerializer.Deserialize<Dictionary<int, DiaryEntry>>(File.ReadAllText(_path)) ?? new()
            : new();
    }

    public DiaryEntry? Get(int week)
    {
        lock (_sync) return _entries.GetValueOrDefault(week);
    }

    /// <summary>Отправленную запись изменить нельзя.</summary>
    public bool Save(int week, DiaryEntry entry)
    {
        lock (_sync)
        {
            if (_entries.TryGetValue(week, out var old) && old.Submitted) return false;
            _entries[week] = entry;
            Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
            File.WriteAllText(_path, JsonSerializer.Serialize(_entries));
            return true;
        }
    }
}
