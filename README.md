# YMH219-Translator — Multilingual Dictionary & Translator

A Windows Forms desktop application built with **C# / .NET** for the **Object-Oriented Programming (YMH 219)** course. The application connects to an external translation web API asynchronously using `HttpClient`, parses JSON responses with `System.Text.Json`, and displays translations, dictionary/alternative matches, and translation history without freezing the UI.

---

## Technologies & API Choice

- **Language & Framework:** C#, .NET (`net11.0-windows`), Windows Forms
- **HTTP Client:** `System.Net.Http.HttpClient` (with `async`/`await` and `CancellationToken`)
- **JSON Serialization:** `System.Text.Json` (built-in, no external NuGet packages required)
- **Text-to-Speech:** Windows Speech API (`SAPI.SpVoice` via COM automation, no external NuGet packages required)
- **Translation API:** [MyMemory Translation API](https://mymemory.translated.net/doc/spec.php) (`https://api.mymemory.translated.net/get`)
  - **Why MyMemory?** It is a free, keyless REST API that returns both the primary translation (`responseData.translatedText`) and alternative translation memory/dictionary matches (`matches`). No API key is stored in the repository.

---

## Core Features

- **Multilingual Translation:** Select source and target languages from a preset list (English, Turkish, German, French, Spanish, Italian, Portuguese, Russian, Arabic, Japanese, Korean, Chinese Simplified).
- **Non-Blocking Asynchronous Requests:** Uses `async`/`await` with a live progress bar and status indicator so the UI remains responsive during network calls.
- **Object-Oriented Service Architecture:**
  - `ITranslationService` / `TranslationService`: Encapsulates API requests, JSON parsing, HTML entity decoding, and structured error handling (`TranslationServiceException`).
  - `HistoryService`: Tracks translation history in memory, persists it locally to `%LOCALAPPDATA%\YMH219-Translator\history.json`, and exports to `.txt` or `.json`.
  - `SpeechService`: Reads translated text aloud using Windows SAPI.
  - `LanguageOption`, `TranslationResult`, `TranslationMatch`, `TranslationHistoryItem`: Strongly typed models/records.
- **Dictionary & Alternative Matches:** Displays alternative translations, matched segments, quality scores, and match percentages in a `ListView` (double-click any row to copy).
- **Language Swap & Shortcuts:** Swap source and target languages (and text) with one click; press `Ctrl+Enter` to translate.
- **Translation History & Export:** View past translations, double-click a history entry to restore it, or export history to `.txt` / `.json`.
- **Resilient Error Handling:** Gracefully handles empty input, identical source/target languages, character limits, timeouts, malformed JSON, and offline/network failures with clear status messages and dialogs without crashing.

---

## Screenshots

### Main Translation & Dictionary Matches
![Main Translation Screen](docs/screenshots/main-translation.png)

### Translation History & Offline Network Error Handling
![History and Error Handling Screen](docs/screenshots/history-and-error-handling.png)

---

## Setup and Run Instructions

### Prerequisites
- Windows 10 / 11
- [.NET SDK](https://dotnet.microsoft.com/download) (or Visual Studio 2022/2026 with **.NET desktop development** workload)
- Internet connection for live translations

### Option 1: Visual Studio
1. Clone the repository:
   ```bash
   git clone https://github.com/mustafahaccar18-art/YMH219-Translator.git
   cd YMH219-Translator
   ```
2. Open `YMH219-Translator.slnx` in Visual Studio.
3. Press **F5** (or **Ctrl+F5**) to build and run `YMH219.Translator`.

### Option 2: .NET CLI
```bash
git clone https://github.com/mustafahaccar18-art/YMH219-Translator.git
cd YMH219-Translator
dotnet build YMH219-Translator.slnx
dotnet run --project YMH219.Translator/YMH219.Translator.csproj
```

---

## Project Structure

```text
YMH219-Translator/
├── .gitignore
├── README.md
├── YMH219-Translator.slnx
├── docs/
│   └── screenshots/
│       ├── main-translation.png
│       └── history-and-error-handling.png
└── YMH219.Translator/
    ├── Form1.cs
    ├── Form1.Designer.cs
    ├── Program.cs
    ├── YMH219.Translator.csproj
    ├── Models/
    │   ├── LanguageOption.cs
    │   ├── TranslationHistoryItem.cs
    │   └── TranslationResult.cs
    └── Services/
        ├── HistoryService.cs
        ├── ITranslationService.cs
        ├── SpeechService.cs
        ├── TranslationService.cs
        └── TranslationServiceException.cs
```

---

## Known Limitations & Development Notes

- **Character Limit & Daily Quota:** The free, anonymous MyMemory API endpoint limits each query to **500 characters** and applies a daily IP-based usage quota.
- **Internet Requirement:** An active internet connection is required for translation requests; when offline, the app catches `HttpRequestException` and displays a user-friendly error message without crashing.
- **Text-to-Speech Language Voices:** `SpeechService` uses the default Windows SAPI voice installed on the system; pronunciation quality for non-English languages depends on the Windows language packs/voices installed locally.

---

## Student Information

- **Course:** Nesne Tabanlı Programlama (YMH 219)
- **Student Name:** Mustafa Haccar *(update if needed)*
- **Student Number:** `[Your Student Number]`
