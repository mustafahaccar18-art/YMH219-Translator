namespace YMH219.Translator.Services;

/// <summary>
/// Exception thrown when a translation request fails due to validation, network, or API errors.
/// </summary>
public sealed class TranslationServiceException : Exception
{
    public TranslationServiceException(string message) : base(message)
    {
    }

    public TranslationServiceException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
