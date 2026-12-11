namespace YMH219.Translator.Models;

/// <summary>
/// Represents a selectable language with its ISO code and display name.
/// </summary>
public sealed record LanguageOption(string Code, string Name)
{
    public override string ToString() => $"{Name} ({Code})";

    public static IReadOnlyList<LanguageOption> GetDefaultLanguages() =>
    [
        new("en", "English"),
        new("tr", "Turkish"),
        new("de", "German"),
        new("fr", "French"),
        new("es", "Spanish"),
        new("it", "Italian"),
        new("pt", "Portuguese"),
        new("ru", "Russian"),
        new("ar", "Arabic"),
        new("ja", "Japanese"),
        new("ko", "Korean"),
        new("zh-CN", "Chinese (Simplified)")
    ];
}
