namespace NotepadApp;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        menuMain = new MenuStrip();
        mnuFile = new ToolStripMenuItem();
        mnuNew = new ToolStripMenuItem();
        mnuSave = new ToolStripMenuItem();
        mnuSaveAll = new ToolStripMenuItem();
        mnuAutoSave = new ToolStripMenuItem();
        mnuSep1 = new ToolStripSeparator();
        mnuExportTxt = new ToolStripMenuItem();
        mnuExportJson = new ToolStripMenuItem();
        mnuImportJson = new ToolStripMenuItem();
        mnuSep2 = new ToolStripSeparator();
        mnuExit = new ToolStripMenuItem();
        mnuEdit = new ToolStripMenuItem();
        mnuDelete = new ToolStripMenuItem();
        mnuSep3 = new ToolStripSeparator();
        mnuBold = new ToolStripMenuItem();
        mnuItalic = new ToolStripMenuItem();
        mnuUnderline = new ToolStripMenuItem();
        txtSearch = new TextBox();
        cmbFilter = new ComboBox();
        lstNotes = new ListBox();
        lblCount = new Label();
        btnNew = new Button();
        btnDelete = new Button();
        lblTitle = new Label();
        txtTitle = new TextBox();
        lblCategory = new Label();
        cmbCategory = new ComboBox();
        btnBold = new Button();
        btnItalic = new Button();
        btnUnderline = new Button();
        lblFormat = new Label();
        rtbContent = new RichTextBox();
        lblDates = new Label();
        btnSave = new Button();
        btnExport = new Button();
        lblDirty = new Label();
        statusStrip = new StatusStrip();
        lblStatus = new ToolStripStatusLabel();
        lblFile = new ToolStripStatusLabel();
        menuMain.SuspendLayout();
        statusStrip.SuspendLayout();
        SuspendLayout();
        //
        // menuMain
        //
        menuMain.Items.AddRange(new ToolStripItem[] { mnuFile, mnuEdit });
        menuMain.Location = new Point(0, 0);
        menuMain.Name = "menuMain";
        menuMain.Size = new Size(980, 24);
        //
        // mnuFile
        //
        mnuFile.DropDownItems.AddRange(new ToolStripItem[] { mnuNew, mnuSave, mnuSaveAll, mnuAutoSave, mnuSep1, mnuExportTxt, mnuExportJson, mnuImportJson, mnuSep2, mnuExit });
        mnuFile.Text = "&Dosya";
        mnuNew.ShortcutKeys = Keys.Control | Keys.N;
        mnuNew.Text = "Yeni Not";
        mnuNew.Click += BtnNew_Click;
        mnuSave.ShortcutKeys = Keys.Control | Keys.S;
        mnuSave.Text = "Notu Kaydet";
        mnuSave.Click += BtnSave_Click;
        mnuSaveAll.ShortcutKeys = Keys.Control | Keys.Shift | Keys.S;
        mnuSaveAll.Text = "Tüm Notları Dosyaya Yaz";
        mnuSaveAll.Click += MnuSaveAll_Click;
        mnuAutoSave.Checked = true;
        mnuAutoSave.CheckOnClick = true;
        mnuAutoSave.CheckState = CheckState.Checked;
        mnuAutoSave.Text = "Her İşlemden Sonra Otomatik Kaydet";
        mnuAutoSave.CheckedChanged += MnuAutoSave_CheckedChanged;
        mnuExportTxt.ShortcutKeys = Keys.Control | Keys.E;
        mnuExportTxt.Text = "Notu .txt Olarak Dışa Aktar...";
        mnuExportTxt.Click += BtnExport_Click;
        mnuExportJson.Text = "Tüm Notları JSON Olarak Kaydet (Yedek)...";
        mnuExportJson.Click += MnuExportJson_Click;
        mnuImportJson.Text = "JSON Dosyasından Notları Yükle...";
        mnuImportJson.Click += MnuImportJson_Click;
        mnuExit.Text = "Çıkış";
        mnuExit.Click += (s, e) => Close();
        //
        // mnuEdit
        //
        mnuEdit.DropDownItems.AddRange(new ToolStripItem[] { mnuDelete, mnuSep3, mnuBold, mnuItalic, mnuUnderline });
        mnuEdit.Text = "Dü&zen";
        mnuDelete.Text = "Notu Sil";
        mnuDelete.Click += BtnDelete_Click;
        mnuBold.ShortcutKeys = Keys.Control | Keys.B;
        mnuBold.Text = "Kalın";
        mnuBold.Click += BtnBold_Click;
        mnuItalic.ShortcutKeys = Keys.Control | Keys.I;
        mnuItalic.Text = "İtalik";
        mnuItalic.Click += BtnItalic_Click;
        mnuUnderline.ShortcutKeys = Keys.Control | Keys.U;
        mnuUnderline.Text = "Altı Çizili";
        mnuUnderline.Click += BtnUnderline_Click;
        //
        // txtSearch
        //
        txtSearch.Font = new Font("Segoe UI", 10F);
        txtSearch.Location = new Point(12, 36);
        txtSearch.Name = "txtSearch";
        txtSearch.PlaceholderText = "🔍  Başlık, içerik veya kategoride ara...";
        txtSearch.Size = new Size(300, 25);
        txtSearch.TextChanged += Filter_Changed;
        //
        // cmbFilter
        //
        cmbFilter.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbFilter.Location = new Point(12, 68);
        cmbFilter.Name = "cmbFilter";
        cmbFilter.Size = new Size(300, 23);
        cmbFilter.SelectedIndexChanged += Filter_Changed;
        //
        // lstNotes
        //
        lstNotes.Font = new Font("Segoe UI", 10F);
        lstNotes.IntegralHeight = false;
        lstNotes.ItemHeight = 17;
        lstNotes.Location = new Point(12, 98);
        lstNotes.Name = "lstNotes";
        lstNotes.Size = new Size(300, 418);
        lstNotes.SelectedIndexChanged += LstNotes_SelectedIndexChanged;
        //
        // lblCount
        //
        lblCount.ForeColor = Color.DimGray;
        lblCount.Location = new Point(12, 520);
        lblCount.Name = "lblCount";
        lblCount.Size = new Size(300, 20);
        lblCount.Text = "0 not";
        //
        // btnNew
        //
        btnNew.BackColor = Color.FromArgb(25, 118, 210);
        btnNew.FlatStyle = FlatStyle.Flat;
        btnNew.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
        btnNew.ForeColor = Color.White;
        btnNew.Location = new Point(12, 544);
        btnNew.Name = "btnNew";
        btnNew.Size = new Size(145, 36);
        btnNew.Text = "+ Yeni Not";
        btnNew.UseVisualStyleBackColor = false;
        btnNew.Click += BtnNew_Click;
        //
        // btnDelete
        //
        btnDelete.BackColor = Color.FromArgb(198, 40, 40);
        btnDelete.FlatStyle = FlatStyle.Flat;
        btnDelete.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
        btnDelete.ForeColor = Color.White;
        btnDelete.Location = new Point(167, 544);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(145, 36);
        btnDelete.Text = "Sil";
        btnDelete.UseVisualStyleBackColor = false;
        btnDelete.Click += BtnDelete_Click;
        //
        // lblTitle
        //
        lblTitle.AutoSize = true;
        lblTitle.Location = new Point(326, 36);
        lblTitle.Name = "lblTitle";
        lblTitle.Text = "Başlık:";
        //
        // txtTitle
        //
        txtTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        txtTitle.Location = new Point(326, 56);
        txtTitle.MaxLength = 100;
        txtTitle.Name = "txtTitle";
        txtTitle.Size = new Size(420, 27);
        txtTitle.TextChanged += Editor_Changed;
        //
        // lblCategory
        //
        lblCategory.AutoSize = true;
        lblCategory.Location = new Point(756, 36);
        lblCategory.Name = "lblCategory";
        lblCategory.Text = "Kategori (yazın ya da seçin):";
        //
        // cmbCategory
        //
        cmbCategory.Font = new Font("Segoe UI", 10F);
        cmbCategory.Location = new Point(756, 56);
        cmbCategory.MaxLength = 30;
        cmbCategory.Name = "cmbCategory";
        cmbCategory.Size = new Size(212, 25);
        cmbCategory.TextChanged += Editor_Changed;
        //
        // btnBold
        //
        btnBold.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnBold.Location = new Point(326, 92);
        btnBold.Name = "btnBold";
        btnBold.Size = new Size(36, 28);
        btnBold.TabStop = false;
        btnBold.Text = "K";
        btnBold.Click += BtnBold_Click;
        //
        // btnItalic
        //
        btnItalic.Font = new Font("Times New Roman", 11F, FontStyle.Italic);
        btnItalic.Location = new Point(366, 92);
        btnItalic.Name = "btnItalic";
        btnItalic.Size = new Size(36, 28);
        btnItalic.TabStop = false;
        btnItalic.Text = "İ";
        btnItalic.Click += BtnItalic_Click;
        //
        // btnUnderline
        //
        btnUnderline.Font = new Font("Segoe UI", 10F, FontStyle.Underline);
        btnUnderline.Location = new Point(406, 92);
        btnUnderline.Name = "btnUnderline";
        btnUnderline.Size = new Size(36, 28);
        btnUnderline.TabStop = false;
        btnUnderline.Text = "A";
        btnUnderline.Click += BtnUnderline_Click;
        //
        // lblFormat
        //
        lblFormat.ForeColor = Color.DimGray;
        lblFormat.Location = new Point(450, 98);
        lblFormat.Name = "lblFormat";
        lblFormat.Size = new Size(518, 20);
        lblFormat.Text = "Kalın / İtalik / Altı çizili  (Ctrl+B, Ctrl+I, Ctrl+U) — seçili metne uygulanır";
        //
        // rtbContent
        //
        rtbContent.AcceptsTab = true;
        rtbContent.Font = new Font("Segoe UI", 10.5F);
        rtbContent.Location = new Point(326, 124);
        rtbContent.Name = "rtbContent";
        rtbContent.Size = new Size(642, 392);
        rtbContent.Text = "";
        rtbContent.TextChanged += Editor_Changed;
        //
        // lblDates
        //
        lblDates.ForeColor = Color.DimGray;
        lblDates.Location = new Point(326, 520);
        lblDates.Name = "lblDates";
        lblDates.Size = new Size(642, 20);
        lblDates.Text = "";
        //
        // btnSave
        //
        btnSave.BackColor = Color.FromArgb(46, 125, 50);
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
        btnSave.ForeColor = Color.White;
        btnSave.Location = new Point(326, 544);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(150, 36);
        btnSave.Text = "✔ Kaydet";
        btnSave.UseVisualStyleBackColor = false;
        btnSave.Click += BtnSave_Click;
        //
        // btnExport
        //
        btnExport.Font = new Font("Segoe UI", 9.75F);
        btnExport.Location = new Point(484, 544);
        btnExport.Name = "btnExport";
        btnExport.Size = new Size(170, 36);
        btnExport.Text = ".txt Olarak Dışa Aktar";
        btnExport.Click += BtnExport_Click;
        //
        // lblDirty
        //
        lblDirty.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblDirty.ForeColor = Color.DarkOrange;
        lblDirty.Location = new Point(664, 553);
        lblDirty.Name = "lblDirty";
        lblDirty.Size = new Size(304, 20);
        lblDirty.Text = "";
        lblDirty.TextAlign = ContentAlignment.MiddleRight;
        //
        // statusStrip
        //
        statusStrip.Items.AddRange(new ToolStripItem[] { lblStatus, lblFile });
        statusStrip.Name = "statusStrip";
        //
        // lblStatus
        //
        lblStatus.Name = "lblStatus";
        lblStatus.Spring = true;
        lblStatus.Text = "Hazır";
        lblStatus.TextAlign = ContentAlignment.MiddleLeft;
        //
        // lblFile
        //
        lblFile.ForeColor = Color.DimGray;
        lblFile.Name = "lblFile";
        lblFile.Text = "";
        //
        // MainForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(980, 614);
        Controls.Add(menuMain);
        Controls.Add(txtSearch);
        Controls.Add(cmbFilter);
        Controls.Add(lstNotes);
        Controls.Add(lblCount);
        Controls.Add(btnNew);
        Controls.Add(btnDelete);
        Controls.Add(lblTitle);
        Controls.Add(txtTitle);
        Controls.Add(lblCategory);
        Controls.Add(cmbCategory);
        Controls.Add(btnBold);
        Controls.Add(btnItalic);
        Controls.Add(btnUnderline);
        Controls.Add(lblFormat);
        Controls.Add(rtbContent);
        Controls.Add(lblDates);
        Controls.Add(btnSave);
        Controls.Add(btnExport);
        Controls.Add(lblDirty);
        Controls.Add(statusStrip);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MainMenuStrip = menuMain;
        MaximizeBox = false;
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH219 - Not Defteri";
        FormClosing += MainForm_FormClosing;
        Shown += MainForm_Shown;
        menuMain.ResumeLayout(false);
        menuMain.PerformLayout();
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private MenuStrip menuMain;
    private ToolStripMenuItem mnuFile;
    private ToolStripMenuItem mnuNew;
    private ToolStripMenuItem mnuSave;
    private ToolStripMenuItem mnuSaveAll;
    private ToolStripMenuItem mnuAutoSave;
    private ToolStripSeparator mnuSep1;
    private ToolStripMenuItem mnuExportTxt;
    private ToolStripMenuItem mnuExportJson;
    private ToolStripMenuItem mnuImportJson;
    private ToolStripSeparator mnuSep2;
    private ToolStripMenuItem mnuExit;
    private ToolStripMenuItem mnuEdit;
    private ToolStripMenuItem mnuDelete;
    private ToolStripSeparator mnuSep3;
    private ToolStripMenuItem mnuBold;
    private ToolStripMenuItem mnuItalic;
    private ToolStripMenuItem mnuUnderline;
    private TextBox txtSearch;
    private ComboBox cmbFilter;
    private ListBox lstNotes;
    private Label lblCount;
    private Button btnNew;
    private Button btnDelete;
    private Label lblTitle;
    private TextBox txtTitle;
    private Label lblCategory;
    private ComboBox cmbCategory;
    private Button btnBold;
    private Button btnItalic;
    private Button btnUnderline;
    private Label lblFormat;
    private RichTextBox rtbContent;
    private Label lblDates;
    private Button btnSave;
    private Button btnExport;
    private Label lblDirty;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel lblStatus;
    private ToolStripStatusLabel lblFile;
}
