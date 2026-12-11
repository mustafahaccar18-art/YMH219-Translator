#nullable enable

namespace YMH219.Translator;

partial class Form1
{
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        SuspendLayout();

        BackColor = Color.FromArgb(245, 247, 250);
        Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        MinimumSize = new Size(820, 580);
        Size = new Size(960, 660);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH219 Multilingual Dictionary & Translator";

        // Header Panel
        pnlHeader = new Panel
        {
            Dock = DockStyle.Top,
            Height = 64,
            BackColor = Color.FromArgb(30, 41, 59),
            Padding = new Padding(18, 10, 18, 10)
        };

        lblTitle = new Label
        {
            Text = "Multilingual Dictionary & Translator",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(18, 10)
        };

        lblSubtitle = new Label
        {
            Text = "MyMemory Translation API · Async HttpClient & System.Text.Json",
            ForeColor = Color.FromArgb(148, 163, 184),
            Font = new Font("Segoe UI", 9F),
            AutoSize = true,
            Location = new Point(20, 38)
        };

        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Controls.Add(lblSubtitle);

        // Controls Bar
        pnlControls = new Panel
        {
            Dock = DockStyle.Top,
            Height = 58,
            BackColor = Color.White,
            Padding = new Padding(16, 12, 16, 10)
        };

        lblSourceLang = new Label
        {
            Text = "From:",
            AutoSize = true,
            Location = new Point(16, 18),
            ForeColor = Color.FromArgb(51, 65, 85),
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
        };

        cmbSourceLang = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Location = new Point(66, 14),
            Size = new Size(190, 28)
        };

        btnSwap = new Button
        {
            Text = "⇄ Swap",
            Location = new Point(266, 13),
            Size = new Size(76, 30),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(241, 245, 249),
            ForeColor = Color.FromArgb(30, 41, 59),
            Cursor = Cursors.Hand
        };
        btnSwap.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);

        lblTargetLang = new Label
        {
            Text = "To:",
            AutoSize = true,
            Location = new Point(354, 18),
            ForeColor = Color.FromArgb(51, 65, 85),
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
        };

        cmbTargetLang = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Location = new Point(384, 14),
            Size = new Size(190, 28)
        };

        btnTranslate = new Button
        {
            Text = "Translate",
            Location = new Point(594, 12),
            Size = new Size(120, 32),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(37, 99, 235),
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnTranslate.FlatAppearance.BorderSize = 0;

        btnClear = new Button
        {
            Text = "Clear",
            Location = new Point(724, 12),
            Size = new Size(84, 32),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(241, 245, 249),
            ForeColor = Color.FromArgb(51, 65, 85),
            Cursor = Cursors.Hand
        };
        btnClear.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);

        pnlControls.Controls.Add(lblSourceLang);
        pnlControls.Controls.Add(cmbSourceLang);
        pnlControls.Controls.Add(btnSwap);
        pnlControls.Controls.Add(lblTargetLang);
        pnlControls.Controls.Add(cmbTargetLang);
        pnlControls.Controls.Add(btnTranslate);
        pnlControls.Controls.Add(btnClear);

        // Translation TableLayoutPanel
        tblTranslation = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Padding = new Padding(14, 12, 14, 8)
        };
        tblTranslation.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tblTranslation.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tblTranslation.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        // Source Box Panel
        pnlSourceBox = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(12),
            Margin = new Padding(0, 0, 7, 0)
        };

        lblSourceText = new Label
        {
            Text = "Source Text (Ctrl+Enter to translate)",
            ForeColor = Color.FromArgb(71, 85, 105),
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(12, 10)
        };

        lblCharCount = new Label
        {
            Text = "0 / 500",
            ForeColor = Color.FromArgb(100, 116, 139),
            Font = new Font("Segoe UI", 8.5F),
            AutoSize = true,
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            Location = new Point(360, 11)
        };

        txtSource = new TextBox
        {
            Multiline = true,
            ScrollBars = ScrollBars.Vertical,
            BorderStyle = BorderStyle.FixedSingle,
            Font = new Font("Segoe UI", 11F),
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            Location = new Point(12, 36),
            Size = new Size(410, 210),
            MaxLength = 500
        };

        pnlSourceBox.Controls.Add(lblSourceText);
        pnlSourceBox.Controls.Add(lblCharCount);
        pnlSourceBox.Controls.Add(txtSource);

        // Target Box Panel
        pnlTargetBox = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(12),
            Margin = new Padding(7, 0, 0, 0)
        };

        lblTargetText = new Label
        {
            Text = "Translation",
            ForeColor = Color.FromArgb(71, 85, 105),
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(12, 10)
        };

        btnSpeak = new Button
        {
            Text = "Speak",
            Size = new Size(68, 24),
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            Location = new Point(280, 7),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(241, 245, 249),
            ForeColor = Color.FromArgb(30, 41, 59),
            Font = new Font("Segoe UI", 8.5F),
            Cursor = Cursors.Hand
        };
        btnSpeak.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);

        btnCopy = new Button
        {
            Text = "Copy",
            Size = new Size(68, 24),
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            Location = new Point(354, 7),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(241, 245, 249),
            ForeColor = Color.FromArgb(30, 41, 59),
            Font = new Font("Segoe UI", 8.5F),
            Cursor = Cursors.Hand
        };
        btnCopy.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);

        txtTarget = new TextBox
        {
            Multiline = true,
            ReadOnly = true,
            BackColor = Color.FromArgb(248, 250, 252),
            ScrollBars = ScrollBars.Vertical,
            BorderStyle = BorderStyle.FixedSingle,
            Font = new Font("Segoe UI", 11F),
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            Location = new Point(12, 36),
            Size = new Size(410, 210)
        };

        pnlTargetBox.Controls.Add(lblTargetText);
        pnlTargetBox.Controls.Add(btnSpeak);
        pnlTargetBox.Controls.Add(btnCopy);
        pnlTargetBox.Controls.Add(txtTarget);

        tblTranslation.Controls.Add(pnlSourceBox, 0, 0);
        tblTranslation.Controls.Add(pnlTargetBox, 1, 0);

        // Bottom TabControl (Dictionary Matches + History)
        tabBottom = new TabControl
        {
            Dock = DockStyle.Bottom,
            Height = 200,
            Padding = new Point(12, 4)
        };

        tabMatches = new TabPage("Dictionary & Alternative Matches")
        {
            BackColor = Color.White,
            Padding = new Padding(8)
        };

        lvMatches = new ListView
        {
            Dock = DockStyle.Fill,
            View = View.Details,
            FullRowSelect = true,
            GridLines = true,
            BorderStyle = BorderStyle.FixedSingle
        };
        lvMatches.Columns.Add("Alternative Translation", 280);
        lvMatches.Columns.Add("Matched Segment", 320);
        lvMatches.Columns.Add("Quality", 80);
        lvMatches.Columns.Add("Match", 80);
        tabMatches.Controls.Add(lvMatches);

        tabHistory = new TabPage("Translation History")
        {
            BackColor = Color.White,
            Padding = new Padding(8)
        };

        lstHistory = new ListBox
        {
            Dock = DockStyle.Fill,
            BorderStyle = BorderStyle.FixedSingle,
            Font = new Font("Segoe UI", 9.5F)
        };

        pnlHistoryActions = new Panel
        {
            Dock = DockStyle.Right,
            Width = 140,
            Padding = new Padding(8, 0, 0, 0)
        };

        btnExportHistory = new Button
        {
            Text = "Export History...",
            Dock = DockStyle.Top,
            Height = 32,
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(241, 245, 249),
            Cursor = Cursors.Hand
        };
        btnExportHistory.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);

        btnClearHistory = new Button
        {
            Text = "Clear History",
            Dock = DockStyle.Top,
            Height = 32,
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(254, 242, 242),
            ForeColor = Color.FromArgb(185, 28, 28),
            Cursor = Cursors.Hand
        };
        btnClearHistory.FlatAppearance.BorderColor = Color.FromArgb(254, 202, 202);

        var spacer = new Panel { Dock = DockStyle.Top, Height = 8 };
        pnlHistoryActions.Controls.Add(btnClearHistory);
        pnlHistoryActions.Controls.Add(spacer);
        pnlHistoryActions.Controls.Add(btnExportHistory);

        tabHistory.Controls.Add(lstHistory);
        tabHistory.Controls.Add(pnlHistoryActions);

        tabBottom.TabPages.Add(tabMatches);
        tabBottom.TabPages.Add(tabHistory);

        // StatusStrip
        statusStrip = new StatusStrip
        {
            BackColor = Color.White
        };

        lblStatus = new ToolStripStatusLabel
        {
            Text = "Ready",
            Spring = true,
            TextAlign = ContentAlignment.MiddleLeft
        };

        prgLoading = new ToolStripProgressBar
        {
            Style = ProgressBarStyle.Marquee,
            MarqueeAnimationSpeed = 30,
            Visible = false,
            Size = new Size(120, 16)
        };

        statusStrip.Items.Add(lblStatus);
        statusStrip.Items.Add(prgLoading);

        // Add controls to Form in correct Dock order
        Controls.Add(tblTranslation);
        Controls.Add(tabBottom);
        Controls.Add(pnlControls);
        Controls.Add(pnlHeader);
        Controls.Add(statusStrip);

        ResumeLayout(false);
        PerformLayout();
    }

    private System.ComponentModel.IContainer? components = null;

    private Panel pnlHeader = null!;
    private Label lblTitle = null!;
    private Label lblSubtitle = null!;

    private Panel pnlControls = null!;
    private Label lblSourceLang = null!;
    private ComboBox cmbSourceLang = null!;
    private Button btnSwap = null!;
    private Label lblTargetLang = null!;
    private ComboBox cmbTargetLang = null!;
    private Button btnTranslate = null!;
    private Button btnClear = null!;

    private TableLayoutPanel tblTranslation = null!;
    private Panel pnlSourceBox = null!;
    private Label lblSourceText = null!;
    private Label lblCharCount = null!;
    private TextBox txtSource = null!;

    private Panel pnlTargetBox = null!;
    private Label lblTargetText = null!;
    private Button btnSpeak = null!;
    private Button btnCopy = null!;
    private TextBox txtTarget = null!;

    private TabControl tabBottom = null!;
    private TabPage tabMatches = null!;
    private ListView lvMatches = null!;
    private TabPage tabHistory = null!;
    private ListBox lstHistory = null!;
    private Panel pnlHistoryActions = null!;
    private Button btnExportHistory = null!;
    private Button btnClearHistory = null!;

    private StatusStrip statusStrip = null!;
    private ToolStripStatusLabel lblStatus = null!;
    private ToolStripProgressBar prgLoading = null!;
}
