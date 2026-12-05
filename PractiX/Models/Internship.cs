namespace PractiX.Models;

public record Internship(string Company, string Direction, int Match, string Title,
    string[] Skills, int Weeks, int Hours, string Start, string Keywords = "");

public static class DemoData
{
    static readonly Internship DemoLab = new("DemoLab", "IT", 96, "Frontend-стажёр", new[] { "React", "JavaScript", "Git" }, 8, 20, "15 сентября");
    static readonly Internship Pixel = new("Pixel Studio", "Дизайн", 91, "UI/UX-стажёр", new[] { "Figma", "UX", "Прототипы" }, 8, 20, "15 сентября");
    static readonly Internship DataBridge = new("Data Bridge", "IT", 87, "Backend-стажёр", new[] { "Python", "SQL", "API" }, 8, 20, "15 сентября");
    static readonly Internship Cloud = new("Cloud Team", "IT", 89, "Backend-стажёр", new[] { "Python", "SQL", "API" }, 10, 24, "20 сентября");
    static readonly Internship TestSpace = new("Test Space", "IT", 87, "QA-стажёр", new[] { "Тестирование", "SQL", "API" }, 6, 20, "18 сентября");

    // Вымышленные практики по другим сферам
    static readonly Internship Extra1 = new("MedLine", "Медицина", 88, "Стажёр клиники", new[] { "Первая помощь", "Медкарты", "Пациенты" }, 8, 20, "15 сентября", "врач медсестра здоровье больница фармацевтика");
    static readonly Internship Extra2 = new("Pharma Study", "Медицина", 84, "Стажёр-фармацевт", new[] { "Фармакология", "Учёт", "Консультации" }, 6, 20, "18 сентября", "аптека лекарства фармация");
    static readonly Internship Extra3 = new("Biz Lab", "Бизнес", 90, "Стажёр-аналитик", new[] { "Excel", "Анализ", "Отчёты" }, 8, 20, "15 сентября", "менеджмент экономика аналитика");
    static readonly Internship Extra4 = new("Finance Hub", "Финансы", 86, "Стажёр-бухгалтер", new[] { "Учёт", "Excel", "1С" }, 8, 20, "20 сентября", "бухгалтерия банк экономика аудит");
    static readonly Internship Extra5 = new("Media Room", "Маркетинг", 85, "SMM-стажёр", new[] { "Контент", "Соцсети", "Аналитика" }, 6, 20, "18 сентября", "реклама продвижение медиа журналистика");
    static readonly Internship Extra6 = new("Build Group", "Инженерия", 83, "Инженер-стажёр", new[] { "AutoCAD", "Чертежи", "Сметы" }, 10, 24, "20 сентября", "строительство архитектура инженер");
    static readonly Internship Extra7 = new("Edu Space", "Образование", 82, "Помощник преподавателя", new[] { "Уроки", "Презентации", "Общение" }, 8, 16, "15 сентября", "педагогика учитель школа");
    static readonly Internship Extra8 = new("Legal Study", "Право", 81, "Стажёр-юрист", new[] { "Договоры", "Документы", "Исследования" }, 8, 20, "15 сентября", "юриспруденция юрист закон");
    static readonly Internship Extra9 = new("Travel Team", "Туризм", 80, "Стажёр по туризму", new[] { "Сервис", "Бронирование", "Английский" }, 6, 20, "18 сентября", "гостиница отель путешествия сервис");

    public static readonly List<Internship> Recommended = new() { DemoLab, Pixel, DataBridge };
    public static readonly List<Internship> Catalog = new() {
        DemoLab, Cloud, TestSpace, Pixel,
        Extra1, Extra2, Extra3, Extra4, Extra5, Extra6, Extra7, Extra8, Extra9
    };
}
