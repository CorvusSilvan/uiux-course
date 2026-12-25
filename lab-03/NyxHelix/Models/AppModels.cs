using System.Text.Json.Serialization;

namespace NyxHelix.Models;

public class Strain
{
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string Lab { get; set; } = "";
    public string Status { get; set; } = "";
    public string ClearanceLevel { get; set; } = "L3";
    public string LastUpdated { get; set; } = "";
    public string Notes { get; set; } = "";

    [JsonIgnore]
    public string StatusBadge => Status switch
    {
        "Ізольовано" => "⛔ Ізольовано",
        "Дослідження" => "🔬 Дослідження",
        "Тестування" => "🧪 Тестування",
        "Архів" => "📦 Архів",
        _ => Status
    };

    [JsonIgnore]
    public string ClearanceBadge => ClearanceLevel == "L4"
        ? "🔒 L4 (Спецдопуск)"
        : "✅ L3 (Дозволено)";
}

public class VisualAsset
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N")[..6];
    public string StrainCode { get; set; } = "";
    public string Title { get; set; } = "";
    public string FilePath { get; set; } = "";
    public string Author { get; set; } = "Софія Р.";
    public string Version { get; set; } = "v1.0";
    public string DateAdded { get; set; } = "";
    public string Note { get; set; } = "";
}

public class AuditEntry
{
    public string Timestamp { get; set; } = "";
    public string Actor { get; set; } = "";
    public string StrainCode { get; set; } = "";
    public string Action { get; set; } = "";
    public string Details { get; set; } = "";
}

public class UserRemark
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N")[..6];
    public string Title { get; set; } = "";
    public string Author { get; set; } = "Користувач";
    public string Description { get; set; } = "";
    public string DateCreated { get; set; } = "";
    public bool IsDone { get; set; }
}

public class AppState
{
    public bool IsLightTheme { get; set; } = false;
    public double FontScale { get; set; } = 1.0;
    public string Language { get; set; } = "uk";
    public bool ConfirmOnExit { get; set; } = true;
    public bool IsDeveloperMode { get; set; } = false;

    public List<Strain> Strains { get; set; } = new();
    public List<VisualAsset> VisualAssets { get; set; } = new();
    public List<AuditEntry> AuditLogs { get; set; } = new();
    public List<UserRemark> Remarks { get; set; } = new();
}
