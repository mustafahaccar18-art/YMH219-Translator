namespace YMH219.Translator.Services;

/// <summary>
/// Provides Windows SAPI text-to-speech playback without external NuGet dependencies.
/// </summary>
public sealed class SpeechService
{
    private const int SvsFlagsAsync = 1;
    private const int SvsFPurgeBeforeSpeak = 2;

    public bool TrySpeak(string text, out string? errorMessage)
    {
        errorMessage = null;
        if (string.IsNullOrWhiteSpace(text))
        {
            errorMessage = "There is no translated text to speak.";
            return false;
        }

        try
        {
            Type? sapiType = Type.GetTypeFromProgID("SAPI.SpVoice");
            if (sapiType is null)
            {
                errorMessage = "Windows Speech API (SAPI) is not available on this system.";
                return false;
            }

            dynamic? voice = Activator.CreateInstance(sapiType);
            if (voice is null)
            {
                errorMessage = "Could not initialize the Windows Speech voice.";
                return false;
            }

            voice.Speak(text, SvsFlagsAsync | SvsFPurgeBeforeSpeak);
            return true;
        }
        catch (Exception ex)
        {
            errorMessage = $"Unable to play speech: {ex.Message}";
            return false;
        }
    }
}
