using PractiX.Models;

namespace PractiX.Services;

public record SkillMatch(string Name, bool Has);
public record Source(string Skill, string Title, string Url);
public record Advice(string Text, List<SkillMatch> Skills, List<Source> Sources);

/// <summary>Помощник на правилах: сравнивает навыки из резюме с требованиями. Внешний ИИ не используется.</summary>
public static class SkillAdvisor
{
    private const int LowPercent = 60;

    // Те же навыки, что на странице «Моё резюме»
    private static readonly string[] StudentSkills = { "JavaScript", "React", "HTML / CSS", "Git", "Тестирование" };

    // Расширенные демо-требования; для остальных практик берутся навыки из карточки
    private static readonly Dictionary<string, string[]> Requirements = new()
    {
        ["Frontend-стажёр"] = new[] { "React", "JavaScript", "Git", "HTML / CSS", "TypeScript" },
        ["Backend-стажёр"] = new[] { "Python", "SQL", "API", "Git", "Linux" },
        ["QA-стажёр"] = new[] { "Тестирование", "SQL", "API", "Git", "JavaScript" },
        ["UI/UX-стажёр"] = new[] { "Figma", "UX", "Прототипы", "HTML / CSS", "Исследования" }
    };

    private static readonly Dictionary<string, (string Title, string Url)> Free = new()
    {
        ["JavaScript"] = ("MDN: руководство по JavaScript", "https://developer.mozilla.org/ru/docs/Web/JavaScript/Guide_ru"),
        ["React"] = ("react.dev: официальный курс", "https://react.dev/learn"),
        ["HTML / CSS"] = ("MDN: Learn web development", "https://developer.mozilla.org/en-US/docs/Learn"),
        ["Git"] = ("Книга Pro Git на русском", "https://git-scm.com/book/ru/v2"),
        ["TypeScript"] = ("The TypeScript Handbook", "https://typescriptlang.org/docs/handbook/intro"),
        ["Python"] = ("Официальный учебник Python", "https://docs.python.org/ru/3/tutorial/"),
        ["SQL"] = ("SQLBolt: интерактивные уроки", "https://sqlbolt.com/"),
        ["API"] = ("Postman Learning Center", "https://learning.postman.com/docs/getting-started/introduction/"),
        ["Linux"] = ("Linux Journey на LabEx", "https://labex.io/linuxjourney"),
        ["Figma"] = ("Figma Learn: курсы и уроки", "https://help.figma.com/hc/en-us/categories/23557013073047-Courses-tutorials-projects"),
        ["Прототипы"] = ("Figma Learn: курсы и уроки", "https://help.figma.com/hc/en-us/categories/23557013073047-Courses-tutorials-projects"),
        ["UX"] = ("Nielsen Norman Group: основы UX", "https://www.nngroup.com/articles/ux-basics-study-guide/"),
        ["Английский"] = ("British Council LearnEnglish", "https://learnenglish.britishcouncil.org/"),
        ["Первая помощь"] = ("IFRC: первая помощь", "https://www.ifrc.org/our-work/health-and-care/first-aid")
    };

    public static Advice Answer(string? question)
    {
        var q = (question ?? "").Trim();
        var lower = q.ToLowerInvariant();
        if (lower.Contains("заявк") || lower.Contains("статус"))
            return Plain("Твоя заявка в DemoLab одобрена, договор на стороне университета. Сроки подписания уточни у куратора. Я не меняю статусы.");

        // Практика, на которую указывает больше всего слов вопроса
        var words = q.Split(new[] { ' ', ',', '.', '?', '!', '·' }, StringSplitOptions.RemoveEmptyEntries)
            .Where(w => w.Length >= 2);
        var best = words.SelectMany(w => InternshipSearch.Find(DemoData.Catalog, w))
            .GroupBy(i => i)
            .OrderByDescending(g => g.Count()).ThenByDescending(g => g.Key.Match)
            .Select(g => g.Key)
            .FirstOrDefault();
        if (best is null)
            return Plain("Напиши, куда хочешь подать заявку: например, «Backend», «дизайн», «маркетинг» или название компании.");

        var required = Requirements.GetValueOrDefault(best.Title, best.Skills);
        var skills = required.Select(s => new SkillMatch(s, StudentSkills.Contains(s))).ToList();
        var have = skills.Count(s => s.Has);
        var percent = have * 100 / skills.Count;
        var text = $"{best.Title} · {best.Company}: совпадает {have} из {skills.Count} навыков ({percent}%). ";

        var sources = new List<Source>();
        if (percent >= LowPercent)
        {
            text += "Хорошее совпадение, можно подавать заявку. Решение принимает компания.";
        }
        else
        {
            var missing = skills.Where(s => !s.Has).Select(s => s.Name).ToList();
            sources = missing.Where(Free.ContainsKey)
                .Select(s => new Source(s, Free[s].Title, Free[s].Url)).ToList();
            text += "Пока совпадение низкое. Подтяни недостающие навыки и подай заявку позже.";
            var others = missing.Where(s => !Free.ContainsKey(s)).ToList();
            if (others.Count > 0)
                text += $" По темам «{string.Join(", ", others)}» спроси материалы у куратора.";
        }
        return new Advice(text, skills, sources);
    }

    private static Advice Plain(string text) => new(text, new(), new());
}
