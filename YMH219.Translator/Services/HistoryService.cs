using System.Text;
using System.Text.Json;
using YMH219.Translator.Models;

namespace YMH219.Translator.Services;

/// <summary>
/// Manages translation history persistence and file export.
/// </summary>
public sealed class HistoryService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    private readonly string _storagePath;
    private readonly List<TranslationHistoryItem> _items = [];

    public HistoryService(string? storagePath = null)
    {
        string appDataDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "YMH219-Translator");
        _storagePath = storagePath ?? Path.Combine(appDataDir, "history.json");
    }

    public IReadOnlyList<TranslationHistoryItem> Items => _items;

    public void Add(TranslationResult result)
    {
        _items.Insert(0, new TranslationHistoryItem
        {
            Timestamp = result.Timestamp,
            SourceLanguage = result.SourceLanguageCode,
            TargetLanguage = result.TargetLanguageCode,
            SourceText = result.SourceText,
            TranslatedText = result.TranslatedText
        });
    }

    public void Clear() => _items.Clear();

    public async Task LoadAsync()
    {
        if (!File.Exists(_storagePath))
        {
            return;
        }

        string json = await File.ReadAllTextAsync(_storagePath, Encoding.UTF8);
        List<TranslationHistoryItem>? loaded = JsonSerializer.Deserialize<List<TranslationHistoryItem>>(json);
        if (loaded is null)
        {
            return;
        }

        _items.Clear();
        _items.AddRange(loaded);
    }

    public async Task SaveAsync()
    {
        string? directory = Path.GetDirectoryName(_storagePath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        string json = JsonSerializer.Serialize(_items, JsonOptions);
        await File.WriteAllTextAsync(_storagePath, json, Encoding.UTF8);
    }

    public async Task ExportAsync(string filePath)
    {
        if (Path.GetExtension(filePath).Equals(".json", StringComparison.OrdinalIgnoreCase))
        {
            string json = JsonSerializer.Serialize(_items, JsonOptions);
            await File.WriteAllTextAsync(filePath, json, Encoding.UTF8);
            return;
        }

        var sb = new StringBuilder();
        sb.AppendLine("YMH219 Multilingual Translator - Translation History");
        sb.AppendLine($"Exported: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        sb.AppendLine(new string('-', 60));

        foreach (TranslationHistoryItem item in _items)
        {
            sb.AppendLine($"[{item.Timestamp:yyyy-MM-dd HH:mm:ss}] {item.SourceLanguage} -> {item.TargetLanguage}");
            sb.AppendLine($"  Source     : {item.SourceText}");
            sb.AppendLine($"  Translation: {item.TranslatedText}");
            sb.AppendLine();
        }

        await File.WriteAllTextAsync(filePath, sb.ToString(), Encoding.UTF8);
    }
}
