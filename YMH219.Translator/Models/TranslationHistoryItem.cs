namespace YMH219.Translator.Models;

/// <summary>
/// Represents a stored translation entry in the user's history.
/// </summary>
public sealed class TranslationHistoryItem
{
    public DateTime Timestamp { get; set; }
    public string SourceLanguage { get; set; } = string.Empty;
    public string TargetLanguage { get; set; } = string.Empty;
    public string SourceText { get; set; } = string.Empty;
    public string TranslatedText { get; set; } = string.Empty;

    public override string ToString()
    {
        string preview = SourceText.Length > 32 ? SourceText[..32] + "..." : SourceText;
        string targetPreview = TranslatedText.Length > 32 ? TranslatedText[..32] + "..." : TranslatedText;
        return $"[{Timestamp:HH:mm}] {SourceLanguage} → {TargetLanguage}: {preview} = {targetPreview}";
    }
}
