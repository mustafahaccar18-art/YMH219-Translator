using YMH219.Translator.Models;

namespace YMH219.Translator.Services;

/// <summary>
/// Defines a contract for translating text between languages.
/// </summary>
public interface ITranslationService
{
    Task<TranslationResult> TranslateAsync(
        string text,
        string sourceLanguageCode,
        string targetLanguageCode,
        CancellationToken cancellationToken = default);
}
