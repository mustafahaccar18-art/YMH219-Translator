using System.Diagnostics;
using YMH219.Translator.Models;
using YMH219.Translator.Services;

namespace YMH219.Translator;

public partial class Form1 : Form
{
    private readonly ITranslationService _translationService;
    private readonly HistoryService _historyService;
    private readonly SpeechService _speechService;
    private CancellationTokenSource? _activeRequestCts;

    public Form1() : this(new TranslationService(), new HistoryService(), new SpeechService())
    {
    }

    public Form1(
        ITranslationService translationService,
        HistoryService historyService,
        SpeechService speechService)
    {
        _translationService = translationService;
        _historyService = historyService;
        _speechService = speechService;

        InitializeComponent();
        WireEvents();
        LoadLanguages();
    }

    private void WireEvents()
    {
        Load += Form1_Load;
        btnTranslate.Click += async (_, _) => await ExecuteTranslationAsync();
        btnSwap.Click += BtnSwap_Click;
        btnClear.Click += BtnClear_Click;
        btnCopy.Click += BtnCopy_Click;
        btnSpeak.Click += BtnSpeak_Click;
        btnExportHistory.Click += async (_, _) => await ExportHistoryAsync();
        btnClearHistory.Click += async (_, _) => await ClearHistoryAsync();

        txtSource.TextChanged += (_, _) =>
        {
            lblCharCount.Text = $"{txtSource.TextLength} / {txtSource.MaxLength}";
        };

        txtSource.KeyDown += async (_, e) =>
        {
            if (e.Control && e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await ExecuteTranslationAsync();
            }
        };

        lvMatches.DoubleClick += (_, _) =>
        {
            if (lvMatches.SelectedItems.Count > 0)
            {
                string selected = lvMatches.SelectedItems[0].Text;
                Clipboard.SetText(selected);
                SetStatus($"Copied alternative \"{selected}\" to clipboard.", isError: false);
            }
        };

        lstHistory.DoubleClick += (_, _) => RestoreSelectedHistoryItem();
    }

    private void LoadLanguages()
    {
        IReadOnlyList<LanguageOption> languages = LanguageOption.GetDefaultLanguages();
        cmbSourceLang.Items.AddRange([.. languages]);
        cmbTargetLang.Items.AddRange([.. languages]);

        cmbSourceLang.SelectedIndex = 0; // English
        cmbTargetLang.SelectedIndex = 1; // Turkish
    }

    private async void Form1_Load(object? sender, EventArgs e)
    {
        try
        {
            await _historyService.LoadAsync();
            RefreshHistoryList();
        }
        catch (Exception ex)
        {
            SetStatus($"Could not load saved history: {ex.Message}", isError: true);
        }
    }

    private async Task ExecuteTranslationAsync()
    {
        if (cmbSourceLang.SelectedItem is not LanguageOption sourceLang ||
            cmbTargetLang.SelectedItem is not LanguageOption targetLang)
        {
            SetStatus("Please select both source and target languages.", isError: true);
            return;
        }

        _activeRequestCts?.Cancel();
        _activeRequestCts?.Dispose();
        _activeRequestCts = new CancellationTokenSource();

        SetLoadingState(true, $"Translating from {sourceLang.Name} to {targetLang.Name}...");
        var stopwatch = Stopwatch.StartNew();

        try
        {
            TranslationResult result = await _translationService.TranslateAsync(
                txtSource.Text,
                sourceLang.Code,
                targetLang.Code,
                _activeRequestCts.Token);

            stopwatch.Stop();
            txtTarget.Text = result.TranslatedText;
            PopulateMatches(result.Matches);

            _historyService.Add(result);
            RefreshHistoryList();
            await _historyService.SaveAsync();

            SetStatus(
                $"Translated ({sourceLang.Code} -> {targetLang.Code}) in {stopwatch.ElapsedMilliseconds} ms.",
                isError: false);
        }
        catch (TranslationServiceException ex)
        {
            SetStatus(ex.Message, isError: true);
            MessageBox.Show(
                this,
                ex.Message,
                "Translation Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
        catch (OperationCanceledException)
        {
            SetStatus("Translation request was cancelled.", isError: false);
        }
        catch (Exception ex)
        {
            string message = $"Unexpected error: {ex.Message}";
            SetStatus(message, isError: true);
            MessageBox.Show(
                this,
                message,
                "Unexpected Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            SetLoadingState(false);
        }
    }

    private void BtnSwap_Click(object? sender, EventArgs e)
    {
        int sourceIndex = cmbSourceLang.SelectedIndex;
        cmbSourceLang.SelectedIndex = cmbTargetLang.SelectedIndex;
        cmbTargetLang.SelectedIndex = sourceIndex;

        if (!string.IsNullOrWhiteSpace(txtTarget.Text))
        {
            string previousTarget = txtTarget.Text;
            txtTarget.Text = txtSource.Text;
            txtSource.Text = previousTarget;
        }

        SetStatus("Swapped source and target languages.", isError: false);
    }

    private void BtnClear_Click(object? sender, EventArgs e)
    {
        txtSource.Clear();
        txtTarget.Clear();
        lvMatches.Items.Clear();
        SetStatus("Ready", isError: false);
        txtSource.Focus();
    }

    private void BtnCopy_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtTarget.Text))
        {
            SetStatus("Nothing to copy.", isError: true);
            return;
        }

        Clipboard.SetText(txtTarget.Text);
        SetStatus("Translated text copied to clipboard.", isError: false);
    }

    private void BtnSpeak_Click(object? sender, EventArgs e)
    {
        if (_speechService.TrySpeak(txtTarget.Text, out string? error))
        {
            SetStatus("Speaking translated text...", isError: false);
        }
        else if (!string.IsNullOrWhiteSpace(error))
        {
            SetStatus(error, isError: true);
            MessageBox.Show(this, error, "Text-to-Speech", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    private async Task ExportHistoryAsync()
    {
        if (_historyService.Items.Count == 0)
        {
            SetStatus("Translation history is empty.", isError: true);
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Title = "Export Translation History",
            Filter = "Text File (*.txt)|*.txt|JSON File (*.json)|*.json",
            FileName = $"translation-history-{DateTime.Now:yyyyMMdd}"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            await _historyService.ExportAsync(dialog.FileName);
            SetStatus($"History exported to {Path.GetFileName(dialog.FileName)}.", isError: false);
        }
        catch (Exception ex)
        {
            SetStatus($"Failed to export history: {ex.Message}", isError: true);
        }
    }

    private async Task ClearHistoryAsync()
    {
        if (_historyService.Items.Count == 0)
        {
            return;
        }

        DialogResult confirm = MessageBox.Show(
            this,
            "Clear all saved translation history?",
            "Confirm Clear",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirm != DialogResult.Yes)
        {
            return;
        }

        _historyService.Clear();
        RefreshHistoryList();
        await _historyService.SaveAsync();
        SetStatus("Translation history cleared.", isError: false);
    }

    private void PopulateMatches(IReadOnlyList<TranslationMatch> matches)
    {
        lvMatches.BeginUpdate();
        lvMatches.Items.Clear();

        foreach (TranslationMatch match in matches)
        {
            var item = new ListViewItem(match.Translation);
            item.SubItems.Add(match.Segment);
            item.SubItems.Add(match.Quality);
            item.SubItems.Add($"{match.MatchScore:P0}");
            lvMatches.Items.Add(item);
        }

        lvMatches.EndUpdate();
    }

    private void RefreshHistoryList()
    {
        lstHistory.BeginUpdate();
        lstHistory.Items.Clear();
        foreach (TranslationHistoryItem item in _historyService.Items)
        {
            lstHistory.Items.Add(item);
        }
        lstHistory.EndUpdate();
    }

    private void RestoreSelectedHistoryItem()
    {
        if (lstHistory.SelectedItem is not TranslationHistoryItem item)
        {
            return;
        }

        SelectLanguageByCode(cmbSourceLang, item.SourceLanguage);
        SelectLanguageByCode(cmbTargetLang, item.TargetLanguage);
        txtSource.Text = item.SourceText;
        txtTarget.Text = item.TranslatedText;
        SetStatus("Restored translation from history.", isError: false);
    }

    private static void SelectLanguageByCode(ComboBox comboBox, string code)
    {
        for (int i = 0; i < comboBox.Items.Count; i++)
        {
            if (comboBox.Items[i] is LanguageOption opt &&
                string.Equals(opt.Code, code, StringComparison.OrdinalIgnoreCase))
            {
                comboBox.SelectedIndex = i;
                return;
            }
        }
    }

    private void SetLoadingState(bool isLoading, string? statusText = null)
    {
        btnTranslate.Enabled = !isLoading;
        btnSwap.Enabled = !isLoading;
        cmbSourceLang.Enabled = !isLoading;
        cmbTargetLang.Enabled = !isLoading;
        prgLoading.Visible = isLoading;
        UseWaitCursor = isLoading;

        if (!string.IsNullOrWhiteSpace(statusText))
        {
            SetStatus(statusText, isError: false);
        }
    }

    private void SetStatus(string message, bool isError)
    {
        lblStatus.Text = message;
        lblStatus.ForeColor = isError
            ? Color.FromArgb(185, 28, 28)
            : Color.FromArgb(51, 65, 85);
    }
}
