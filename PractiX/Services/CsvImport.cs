using System.Text;

namespace PractiX.Services;

public record CsvParseResult(List<ImportRow> Rows, List<string> MissingColumns);

/// <summary>Разбор и проверка CSV с оценками и сертификатами.</summary>
public static class CsvImport
{
    public const string OwnUniversity = "Webster";
    public const int MaxRows = 5000;

    public const string SampleCsv =
        "student_id,university,grade,certificate_url\n" +
        "082,Webster,5,webster_082.pdf\n" +
        "083,Webster,4,webster_083.pdf\n" +
        "084,Webster,5,webster_084.pdf\n" +
        "085,Webster,4,webster_085.pdf\n" +
        "081,Webster,,webster_081.pdf\n";

    public static PendingImport Sample() => new()
    {
        FileName = "practix_webster_2026.csv",
        SizeBytes = 2458, // как в макете: 2,4 КБ
        Rows = Parse(SampleCsv).Rows
    };

    public static CsvParseResult Parse(string text)
    {
        text = text.TrimStart('\uFEFF');
        var firstLine = text.Split('\n', 2)[0];
        var delim = firstLine.Contains(';') && !firstLine.Contains(',') ? ';' : ',';

        var records = ReadRecords(text, delim);
        var rows = new List<ImportRow>();
        var missing = new List<string>();
        if (records.Count == 0) return new(rows, missing);

        var header = records[0].Select(h => h.Trim().ToLowerInvariant()).ToList();
        int Col(string name) => header.IndexOf(name);
        int idCol = Col("student_id"), uniCol = Col("university"), gradeCol = Col("grade"), certCol = Col("certificate_url");
        if (idCol < 0) missing.Add("student_id");
        if (gradeCol < 0) missing.Add("grade");
        if (missing.Count > 0) return new(rows, missing);

        string Cell(List<string> rec, int col) => col >= 0 && col < rec.Count ? rec[col].Trim() : "";
        var seen = new HashSet<string>();

        for (var i = 1; i < records.Count && rows.Count < MaxRows; i++)
        {
            var rec = records[i];
            if (rec.All(c => string.IsNullOrWhiteSpace(c))) continue; // пустая строка

            var id = NormalizeId(Cell(rec, idCol));
            var gradeText = Cell(rec, gradeCol);
            var uni = Cell(rec, uniCol);
            var row = new ImportRow
            {
                Line = i + 1, // строка файла: заголовок — первая
                StudentId = id,
                University = string.IsNullOrEmpty(uni) ? OwnUniversity : uni,
                GradeText = gradeText,
                CertificateUrl = Cell(rec, certCol)
            };

            if (id.Length == 0)
            {
                Fail(row, "Не указан студент", $"Строка {row.Line}: не указан студент", "укажи студента");
            }
            else if (gradeText.Length == 0)
            {
                Fail(row, "Не указана оценка", $"Строка {row.Line}: не указана оценка студента {id}", $"добавь оценку студента {id}");
            }
            else if (!int.TryParse(gradeText, out var g) || g is < 1 or > 5)
            {
                Fail(row, "Оценка от 1 до 5", $"Строка {row.Line}: оценка студента {id} должна быть числом от 1 до 5", $"исправь оценку студента {id}");
            }
            else if (!string.Equals(row.University, OwnUniversity, StringComparison.OrdinalIgnoreCase))
            {
                Fail(row, "Другой университет", $"Строка {row.Line}: студент {id} относится к другому университету ({row.University})", $"проверь университет студента {id}");
            }
            else if (!seen.Add(id))
            {
                Fail(row, "Дубликат студента", $"Строка {row.Line}: студент {id} уже есть в файле", $"убери дубликат студента {id}");
            }
            else
            {
                row.Grade = int.Parse(gradeText);
            }
            rows.Add(row);
        }
        return new(rows, missing);
    }

    private static void Fail(ImportRow row, string error, string banner, string hint)
    {
        row.Error = error;
        row.BannerError = banner;
        row.FixHint = hint;
    }

    private static string NormalizeId(string raw)
    {
        raw = raw.Trim();
        if (raw.StartsWith("Студент", StringComparison.OrdinalIgnoreCase))
            raw = raw["Студент".Length..].Trim();
        return raw.Length > 40 ? raw[..40] : raw;
    }

    private static List<List<string>> ReadRecords(string text, char delim)
    {
        var records = new List<List<string>>();
        var row = new List<string>();
        var sb = new StringBuilder();
        var quoted = false;

        for (var i = 0; i < text.Length; i++)
        {
            var c = text[i];
            if (quoted)
            {
                if (c == '"')
                {
                    if (i + 1 < text.Length && text[i + 1] == '"') { sb.Append('"'); i++; }
                    else quoted = false;
                }
                else sb.Append(c);
            }
            else if (c == '"') quoted = true;
            else if (c == delim) { row.Add(sb.ToString()); sb.Clear(); }
            else if (c is '\r' or '\n')
            {
                if (c == '\r' && i + 1 < text.Length && text[i + 1] == '\n') i++;
                row.Add(sb.ToString()); sb.Clear();
                records.Add(row); row = new List<string>();
            }
            else sb.Append(c);
        }
        if (sb.Length > 0 || row.Count > 0)
        {
            row.Add(sb.ToString());
            records.Add(row);
        }
        return records;
    }
}
