using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;
using YMH219.Translator.Models;

namespace YMH219.Translator.Services;

/// <summary>
/// Encapsulates asynchronous translation and dictionary lookup via the MyMemory Translation API.
/// </summary>
public sealed class TranslationService : ITranslationService
{
    private const string BaseUrl = "https://api.mymemory.translated.net/get";
    private const int MaxTextLength = 500;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly HttpClient _httpClient;

    public TranslationService(HttpClient? httpClient = null)
    {
        _httpClient = httpClient ?? CreateDefaultHttpClient();
    }

    private static HttpClient CreateDefaultHttpClient()
    {
        var client = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(15)
        };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("YMH219-Translator/1.0");
        return client;
    }

    public async Task<TranslationResult> TranslateAsync(
        string text,
        string sourceLanguageCode,
        string targetLanguageCode,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            throw new TranslationServiceException("Please enter text to translate.");
        }

        string trimmedText = text.Trim();
        if (trimmedText.Length > MaxTextLength)
        {
            throw new TranslationServiceException(
                $"Text exceeds the {MaxTextLength}-character limit for the free MyMemory API (current: {trimmedText.Length}).");
        }

        if (string.IsNullOrWhiteSpace(sourceLanguageCode) || string.IsNullOrWhiteSpace(targetLanguageCode))
        {
            throw new TranslationServiceException("Please select both source and target languages.");
        }

        if (string.Equals(sourceLanguageCode, targetLanguageCode, StringComparison.OrdinalIgnoreCase))
        {
            throw new TranslationServiceException("Source and target languages cannot be the same.");
        }

        string requestUrl =
            $"{BaseUrl}?q={Uri.EscapeDataString(trimmedText)}&langpair={Uri.EscapeDataString(sourceLanguageCode)}|{Uri.EscapeDataString(targetLanguageCode)}";

        try
        {
            using HttpResponseMessage response = await _httpClient.GetAsync(requestUrl, cancellationToken);
            string json = await response.Content.ReadAsStringAsync(cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                throw new TranslationServiceException(
                    $"Translation service returned HTTP {(int)response.StatusCode} ({response.ReasonPhrase}).");
            }

            MyMemoryResponse? payload = JsonSerializer.Deserialize<MyMemoryResponse>(json, JsonOptions);
            if (payload is null || payload.ResponseData is null)
            {
                throw new TranslationServiceException("Received an empty or invalid response from the translation service.");
            }

            if (payload.ResponseStatus != 200)
            {
                string detail = string.IsNullOrWhiteSpace(payload.ResponseDetails)
                    ? "Unknown API error."
                    : payload.ResponseDetails;
                throw new TranslationServiceException($"API Error ({payload.ResponseStatus}): {detail}");
            }

            string translatedText = ResolvePrimaryTranslation(
                payload.ResponseData.TranslatedText,
                payload.Matches,
                trimmedText);

            if (string.IsNullOrWhiteSpace(translatedText))
            {
                throw new TranslationServiceException("No translation could be found for the given text.");
            }

            List<TranslationMatch> matches = ExtractMatches(payload.Matches, translatedText);

            return new TranslationResult(
                SourceText: trimmedText,
                TranslatedText: translatedText,
                SourceLanguageCode: sourceLanguageCode,
                TargetLanguageCode: targetLanguageCode,
                Matches: matches,
                Timestamp: DateTime.Now);
        }
        catch (TranslationServiceException)
        {
            throw;
        }
        catch (HttpRequestException ex)
        {
            throw new TranslationServiceException(
                "Network error: Unable to reach the translation service. Please check your internet connection and try again.",
                ex);
        }
        catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            throw new TranslationServiceException(
                "Request timed out while waiting for the translation service. Please try again.",
                ex);
        }
        catch (JsonException ex)
        {
            throw new TranslationServiceException(
                "Failed to parse the response from the translation service.",
                ex);
        }
    }

    private static string ResolvePrimaryTranslation(
        string? rawTranslatedText,
        List<MyMemoryMatch>? rawMatches,
        string sourceText)
    {
        string primary = WebUtility.HtmlDecode(rawTranslatedText ?? string.Empty).Trim();
        if (!string.IsNullOrWhiteSpace(primary))
        {
            return primary;
        }

        if (rawMatches is null || rawMatches.Count == 0)
        {
            return string.Empty;
        }

        string? fallbackSameAsSource = null;
        foreach (MyMemoryMatch match in rawMatches)
        {
            string candidate = WebUtility.HtmlDecode(match.Translation ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(candidate))
            {
                continue;
            }

            if (!string.Equals(candidate, sourceText, StringComparison.OrdinalIgnoreCase))
            {
                return candidate;
            }

            fallbackSameAsSource ??= candidate;
        }

        return fallbackSameAsSource ?? string.Empty;
    }

    private static List<TranslationMatch> ExtractMatches(List<MyMemoryMatch>? rawMatches, string primaryTranslation)
    {
        if (rawMatches is null || rawMatches.Count == 0)
        {
            return [];
        }

        var results = new List<TranslationMatch>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { primaryTranslation };

        foreach (MyMemoryMatch match in rawMatches)
        {
            string decodedTranslation = WebUtility.HtmlDecode(match.Translation ?? string.Empty).Trim();
            string decodedSegment = WebUtility.HtmlDecode(match.Segment ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(decodedTranslation) || !seen.Add(decodedTranslation))
            {
                continue;
            }

            results.Add(new TranslationMatch(
                Segment: decodedSegment,
                Translation: decodedTranslation,
                Quality: match.Quality?.ToString() ?? "-",
                MatchScore: match.Match));

            if (results.Count >= 6)
            {
                break;
            }
        }

        return results;
    }

    private sealed class MyMemoryResponse
    {
        [JsonPropertyName("responseData")]
        public MyMemoryResponseData? ResponseData { get; set; }

        [JsonPropertyName("responseStatus")]
        public int ResponseStatus { get; set; }

        [JsonPropertyName("responseDetails")]
        public string? ResponseDetails { get; set; }

        [JsonPropertyName("matches")]
        public List<MyMemoryMatch>? Matches { get; set; }
    }

    private sealed class MyMemoryResponseData
    {
        [JsonPropertyName("translatedText")]
        public string? TranslatedText { get; set; }
    }

    private sealed class MyMemoryMatch
    {
        [JsonPropertyName("segment")]
        public string? Segment { get; set; }

        [JsonPropertyName("translation")]
        public string? Translation { get; set; }

        [JsonPropertyName("quality")]
        public object? Quality { get; set; }

        [JsonPropertyName("match")]
        public double Match { get; set; }
    }
}
