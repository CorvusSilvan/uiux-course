using System.IO;
using System.Text.Json;
using NyxHelix.Models;

namespace NyxHelix.Services;

public static class StateService
{
    private static readonly string AppDataFolder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "NyxHelix");

    private static readonly string StateFilePath = Path.Combine(AppDataFolder, "lab02_state.json");
    private static readonly string SamplesFolder = Path.Combine(AppDataFolder, "Samples");

    public static AppState Current { get; private set; } = new();

    public static void Load()
    {
        Directory.CreateDirectory(AppDataFolder);
        EnsureSampleIllustrations();

        if (File.Exists(StateFilePath))
        {
            try
            {
                var json = File.ReadAllText(StateFilePath);
                var loaded = JsonSerializer.Deserialize<AppState>(json);
                if (loaded != null && loaded.Strains.Count > 0)
                {
                    Current = loaded;
                    return;
                }
            }
            catch
            {
            }
        }

        Current = CreateDefaultState();
        Save();
    }

    public static void Save()
    {
        Directory.CreateDirectory(AppDataFolder);
        var json = JsonSerializer.Serialize(Current, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(StateFilePath, json);
    }

    public static void ResetToDefaults()
    {
        EnsureSampleIllustrations();
        Current = CreateDefaultState();
        Save();
    }

    private static AppState CreateDefaultState()
    {
        return new AppState
        {
            IsLightTheme = false,
            FontScale = 1.0,
            Language = "uk",
            ConfirmOnExit = true,
            IsDeveloperMode = false,
            Strains = new List<Strain>
            {
                new() { Code = "NX-01", Name = "Man-made evolution", Lab = "Лабораторія «Нікта»", Status = "Ізольовано", ClearanceLevel = "L4", LastUpdated = "24.12.2026 09:15", Notes = "Кріоконтейнер №1, подвійна герметизація." },
                new() { Code = "NX-04", Name = "Twilight Herald", Lab = "Лабораторія «Ерен»", Status = "Дослідження", ClearanceLevel = "L3", LastUpdated = "24.12.2026 10:30", Notes = "Спостереження циркадної активності культури." },
                new() { Code = "NX-07", Name = "Reaper", Lab = "Лабораторія «Нікта»", Status = "Архів", ClearanceLevel = "L3", LastUpdated = "22.12.2026 16:40", Notes = "Завершений протокол 2025-Q4." },
                new() { Code = "NX-11", Name = "Red Thread", Lab = "Лабораторія «Гекса»", Status = "Тестування", ClearanceLevel = "L3", LastUpdated = "23.12.2026 14:20", Notes = "Перевірка стабільності мембрани." },
                new() { Code = "NX-13", Name = "Black Zenith", Lab = "Лабораторія «Гекса»", Status = "Ізольовано", ClearanceLevel = "L4", LastUpdated = "24.12.2026 08:05", Notes = "Вимагає підтвердження офіцера біобезпеки." }
            },
            VisualAssets = new List<VisualAsset>
            {
                new()
                {
                    StrainCode = "NX-01",
                    Title = "Схема подвійної спіралі NX-01",
                    FilePath = Path.Combine(SamplesFolder, "nx01_schema.svg"),
                    Author = "Софія Р.",
                    Version = "v1.2",
                    DateAdded = "20.12.2026",
                    Note = "Оновлено маркування ділянок мутації (SVG вектор)."
                },
                new()
                {
                    StrainCode = "NX-04",
                    Title = "Морфологія мембрани NX-04",
                    FilePath = Path.Combine(SamplesFolder, "nx04_membrane.svg"),
                    Author = "Софія Р.",
                    Version = "v1.0",
                    DateAdded = "21.12.2026",
                    Note = "Перегляд на нейтральному сірому тлі."
                },
                new()
                {
                    StrainCode = "NX-11",
                    Title = "Капсульна структура NX-11",
                    FilePath = Path.Combine(SamplesFolder, "nx11_capsule.svg"),
                    Author = "Софія Р.",
                    Version = "v2.1",
                    DateAdded = "23.12.2026",
                    Note = "Фінальна схема для звіту лабораторії «Гекса»."
                }
            },
            AuditLogs = new List<AuditEntry>
            {
                new() { Timestamp = "24.12.2026 09:15", Actor = "Ірина В. (L3)", StrainCode = "NX-01", Action = "Перевірка ізоляції", Details = "Підтверджено статус «Ізольовано» у боксі А2." },
                new() { Timestamp = "24.12.2026 08:05", Actor = "Артем Л. (Біобезпека)", StrainCode = "NX-13", Action = "Аудит допуску", Details = "Призначено рівень доступу L4." },
                new() { Timestamp = "23.12.2026 14:20", Actor = "Софія Р. (Ілюстратор)", StrainCode = "NX-11", Action = "Оновлення ілюстрації", Details = "Завантажено схему v2.1 у локальний архів." }
            },
            Remarks = new List<UserRemark>
            {
                new() { Title = "P1: Додати світлу тему і масштаб", Author = "Артем Л.", Description = "Темний інтерфейс і дрібний текст стомлюють очі під час нічного аудиту.", DateCreated = "18.12.2026", IsDone = true },
                new() { Title = "P2: Пошук і фільтр у реєстрі", Author = "Ірина В.", Description = "Потрібен миттєвий пошук штамів за кодом і лабораторією.", DateCreated = "19.12.2026", IsDone = true },
                new() { Title = "P3: Зберігати дані між запусками", Author = "Ірина В.", Description = "Усі нові записи, версії малюнків і налаштування мають лишатися після закриття.", DateCreated = "19.12.2026", IsDone = true },
                new() { Title = "P4: Показувати рівень допуску та причину блокування", Author = "Ірина В.", Description = "Потрібно одразу бачити, чи є допуск L4, і чому слот камери зайнятий.", DateCreated = "20.12.2026", IsDone = true },
                new() { Title = "P5: Нейтральний фон для SVG/PNG малюнків", Author = "Софія Р.", Description = "Червоний акцент і чорне тло спотворюють сприйняття кольорів ілюстрації.", DateCreated = "21.12.2026", IsDone = true },
                new() { Title = "P6: Журнал аудиту дій у лабораторіях", Author = "Артем Л.", Description = "Має бути видно, хто і коли змінив статус небезпечного штаму.", DateCreated = "22.12.2026", IsDone = true },
                new() { Title = "P7: Експорт картки штаму в PDF", Author = "Ірина В.", Description = "Заплановано на наступну ітерацію для друку паперових протоколів.", DateCreated = "23.12.2026", IsDone = false }
            }
        };
    }

    private static void EnsureSampleIllustrations()
    {
        Directory.CreateDirectory(SamplesFolder);

        var svg1 = Path.Combine(SamplesFolder, "nx01_schema.svg");
        if (!File.Exists(svg1))
        {
            File.WriteAllText(svg1, """
            <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 320 220">
              <polygon points="160,15 265,70 265,150 160,205 55,150 55,70" fill="none" stroke="#C8102E" stroke-width="6"/>
              <path d="M110,55 C200,85 120,135 210,165" fill="none" stroke="#F2F2F2" stroke-width="6" stroke-linecap="round"/>
              <path d="M210,55 C120,85 200,135 110,165" fill="none" stroke="#C8102E" stroke-width="6" stroke-linecap="round"/>
              <line x1="128" y1="80" x2="192" y2="80" stroke="#22252A" stroke-width="4"/>
              <line x1="138" y1="110" x2="182" y2="110" stroke="#22252A" stroke-width="4"/>
              <line x1="128" y1="140" x2="192" y2="140" stroke="#22252A" stroke-width="4"/>
              <text x="160" y="192" text-anchor="middle" font-family="Segoe UI" font-size="12" fill="#14161A">NX-01 HELIX SCHEMA</text>
            </svg>
            """);
        }

        var svg2 = Path.Combine(SamplesFolder, "nx04_membrane.svg");
        if (!File.Exists(svg2))
        {
            File.WriteAllText(svg2, """
            <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 320 220">
              <circle cx="160" cy="110" r="78" fill="#E6E8EC" stroke="#1E2028" stroke-width="5"/>
              <circle cx="160" cy="110" r="46" fill="none" stroke="#3B82F6" stroke-width="5" stroke-dasharray="10 6"/>
              <circle cx="160" cy="110" r="18" fill="#C8102E"/>
              <line x1="160" y1="20" x2="160" y2="64" stroke="#1E2028" stroke-width="3"/>
              <line x1="160" y1="156" x2="160" y2="200" stroke="#1E2028" stroke-width="3"/>
              <text x="160" y="212" text-anchor="middle" font-family="Segoe UI" font-size="12" fill="#14161A">NX-04 MEMBRANE LAYER</text>
            </svg>
            """);
        }

        var svg3 = Path.Combine(SamplesFolder, "nx11_capsule.svg");
        if (!File.Exists(svg3))
        {
            File.WriteAllText(svg3, """
            <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 320 220">
              <rect x="65" y="55" width="190" height="110" rx="55" fill="#FFFFFF" stroke="#14161A" stroke-width="5"/>
              <rect x="85" y="75" width="150" height="70" rx="35" fill="none" stroke="#D97706" stroke-width="4"/>
              <circle cx="125" cy="110" r="14" fill="#C8102E"/>
              <circle cx="195" cy="110" r="14" fill="#14161A"/>
              <line x1="139" y1="110" x2="181" y2="110" stroke="#4A505C" stroke-width="4"/>
              <text x="160" y="195" text-anchor="middle" font-family="Segoe UI" font-size="12" fill="#14161A">NX-11 CAPSULE VECTOR</text>
            </svg>
            """);
        }
    }
}
