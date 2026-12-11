namespace YMH219.Translator.Models;

/// <summary>
/// Represents an alternative translation or dictionary match returned by the API.
/// </summary>
public sealed record TranslationMatch(
    string Segment,
    string Translation,
    string Quality,
    double MatchScore);

/// <summary>
/// Represents the result of a translation request.
/// </summary>
public sealed record TranslationResult(
    string SourceText,
    string TranslatedText,
    string SourceLanguageCode,
    string TargetLanguageCode,
    IReadOnlyList<TranslationMatch> Matches,
    DateTime Timestamp);
