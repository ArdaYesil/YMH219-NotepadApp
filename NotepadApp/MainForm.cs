using NotepadApp.Models;
using NotepadApp.Services;

namespace NotepadApp;

/// <summary>
/// Ana pencere: solda not listesi (arama + kategori filtresi), sağda düzenleyici.
/// Veri işlemlerini NoteManager yapar; form yalnızca onun metotlarını çağırır ve sonucu gösterir.
/// </summary>
public partial class MainForm : Form
{
    private const string AllCategories = "Tüm kategoriler";

    private readonly NoteManager _manager = new(new JsonNoteStorage(JsonNoteStorage.DefaultPath));

    private Note? _current;          // Düzenleyicide açık not (null = yeni, henüz kaydedilmemiş not)
    private bool _editorDirty;       // Düzenleyicide kaydedilmemiş değişiklik var mı?
    private bool _loadingEditor;     // Düzenleyici programla doldurulurken "değişti" sayılmasın
    private bool _updatingList;      // Liste programla doldurulurken seçim olayı yok sayılsın

    public MainForm()
    {
        InitializeComponent();
        lblFile.Text = "Dosya: " + _manager.StoragePath;
    }

    private void MainForm_Shown(object? sender, EventArgs e)
    {
        // Uygulama açılınca notlar JSON dosyasından otomatik yüklenir
        LoadResult result = _manager.Load();
        SetStatus(result.Message.Split('\n')[0], result.IsWarning);
        if (result.IsWarning) ShowWarning(result.Message);

        RefreshCategories();
        RefreshList();

        if (lstNotes.Items.Count > 0) lstNotes.SelectedIndex = 0;
        else StartNewNote();
    }

    // ------------------------------------------------------------------
    // Liste, arama ve filtre
    // ------------------------------------------------------------------

    /// <summary>Listeyi aramaya ve kategori filtresine göre yeniden doldurur.</summary>
    private void RefreshList(Guid? selectId = null)
    {
        string? category = cmbFilter.SelectedItem as string is { } c && c != AllCategories ? c : null;
        var notes = _manager.Search(txtSearch.Text.Trim(), category).ToList();

        _updatingList = true;
        lstNotes.BeginUpdate();
        lstNotes.Items.Clear();
        foreach (Note note in notes) lstNotes.Items.Add(note);
        lstNotes.EndUpdate();

        Guid? id = selectId ?? _current?.Id;
        lstNotes.SelectedItem = notes.FirstOrDefault(n => n.Id == id);
        _updatingList = false;

        lblCount.Text = notes.Count == _manager.Notes.Count
            ? $"{notes.Count} not"
            : $"{notes.Count} / {_manager.Notes.Count} not gösteriliyor";
    }

    private void RefreshCategories()
    {
        string? selectedFilter = cmbFilter.SelectedItem as string;
        string editorCategory = cmbCategory.Text;
        var categories = _manager.Categories;

        cmbFilter.Items.Clear();
        cmbFilter.Items.Add(AllCategories);
        foreach (string c in categories) cmbFilter.Items.Add(c);
        cmbFilter.SelectedItem = selectedFilter != null && cmbFilter.Items.Contains(selectedFilter) ? selectedFilter : AllCategories;

        bool wasLoading = _loadingEditor;
        _loadingEditor = true;
        cmbCategory.Items.Clear();
        foreach (string c in categories.Where(c => c != "Kategorisiz")) cmbCategory.Items.Add(c);
        cmbCategory.Text = editorCategory;
        _loadingEditor = wasLoading;
    }

    private void Filter_Changed(object? sender, EventArgs e)
    {
        if (cmbFilter.Items.Count == 0) return;
        RefreshList();
    }

    private void LstNotes_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_updatingList || lstNotes.SelectedItem is not Note note || note == _current) return;

        if (!ConfirmLeaveEditor())
        {
            // Kullanıcı vazgeçti: seçimi eski nota geri al
            _updatingList = true;
            lstNotes.SelectedItem = _current;
            _updatingList = false;
            return;
        }

        ShowNote(note);
    }

    // ------------------------------------------------------------------
    // Düzenleyici
    // ------------------------------------------------------------------

    private void ShowNote(Note note)
    {
        _current = note;
        _loadingEditor = true;

        txtTitle.Text = note.Title;
        cmbCategory.Text = note.Category;
        try
        {
            if (!string.IsNullOrEmpty(note.RichContent)) rtbContent.Rtf = note.RichContent;
            else rtbContent.Text = note.Content;
        }
        catch (ArgumentException)
        {
            rtbContent.Text = note.Content; // Biçim bilgisi bozuksa düz metni göster
        }

        _loadingEditor = false;
        SetEditorDirty(false);
        UpdateDates();
    }

    private void StartNewNote()
    {
        _current = null;
        _loadingEditor = true;
        txtTitle.Clear();
        cmbCategory.Text = "";
        rtbContent.Clear();
        _loadingEditor = false;

        _updatingList = true;
        lstNotes.ClearSelected();
        _updatingList = false;

        SetEditorDirty(false);
        UpdateDates();
        txtTitle.Focus();
    }

    private void Editor_Changed(object? sender, EventArgs e)
    {
        if (!_loadingEditor) SetEditorDirty(true);
    }

    private void SetEditorDirty(bool dirty)
    {
        _editorDirty = dirty;
        lblDirty.Text = dirty ? "● Kaydedilmemiş değişiklik var" : "";
        Text = "YMH219 - Not Defteri" + (dirty ? " *" : "");
    }

    private void UpdateDates()
    {
        lblDates.Text = _current == null
            ? "Yeni not — henüz kaydedilmedi"
            : $"Oluşturma: {_current.CreatedAt:dd.MM.yyyy HH:mm:ss}     Son düzenleme: {_current.UpdatedAt:dd.MM.yyyy HH:mm:ss}";
    }

    // ------------------------------------------------------------------
    // Ekle / Düzenle / Sil
    // ------------------------------------------------------------------

    private void BtnNew_Click(object? sender, EventArgs e)
    {
        if (ConfirmLeaveEditor()) StartNewNote();
    }

    private void BtnSave_Click(object? sender, EventArgs e) => SaveCurrent();

    /// <summary>Düzenleyicideki notu kaydeder: yeni ise ekler, var olan ise günceller.</summary>
    private bool SaveCurrent()
    {
        string? error = NoteManager.Validate(txtTitle.Text);
        if (error != null)
        {
            ShowWarning(error);
            txtTitle.Focus();
            return false;
        }

        string title = txtTitle.Text, category = cmbCategory.Text;
        string content = rtbContent.Text, rich = rtbContent.Rtf ?? "";
        bool isNew = _current == null;

        try
        {
            if (isNew) _current = _manager.Add(title, content, rich, category);
            else _manager.Update(_current!, title, content, rich, category);

            SetStatus(isNew ? $"'{_current!.Title}' eklendi" : $"'{_current!.Title}' güncellendi");
        }
        catch (NoteStorageException ex)
        {
            // Not bellekte duruyor ama dosyaya yazılamadı
            ShowError(ex.Message + "\n\nNot uygulamada duruyor; sorunu giderip 'Tüm Notları Dosyaya Yaz' ile tekrar deneyin.");
            SetStatus("Dosyaya yazılamadı!", warning: true);
        }

        SetEditorDirty(false);
        UpdateDates();
        RefreshCategories();
        RefreshList(_current?.Id);
        return true;
    }

    private void BtnDelete_Click(object? sender, EventArgs e)
    {
        if (_current == null)
        {
            ShowInfo("Silmek için listeden bir not seçin.");
            return;
        }

        var answer = MessageBox.Show(this, $"'{_current.Title}' notu kalıcı olarak silinecek. Emin misiniz?",
            "Notu Sil", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (answer != DialogResult.Yes) return;

        string title = _current.Title;
        try
        {
            _manager.Delete(_current);
            SetStatus($"'{title}' silindi");
        }
        catch (NoteStorageException ex)
        {
            ShowError(ex.Message);
        }

        RefreshCategories();
        RefreshList();
        if (lstNotes.Items.Count > 0) { _current = null; lstNotes.SelectedIndex = 0; }
        else StartNewNote();
    }

    // ------------------------------------------------------------------
    // Dışa aktarma / JSON kaydet-yükle
    // ------------------------------------------------------------------

    private void BtnExport_Click(object? sender, EventArgs e)
    {
        if (_editorDirty || _current == null)
        {
            var answer = MessageBox.Show(this, "Dışa aktarmadan önce not kaydedilmeli. Şimdi kaydedilsin mi?",
                "Dışa Aktar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes || !SaveCurrent()) return;
        }

        using var dialog = new SaveFileDialog
        {
            Title = "Notu düz metin olarak kaydet",
            Filter = "Metin dosyası (*.txt)|*.txt",
            FileName = TextExporter.SuggestFileName(_current!)
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            TextExporter.Export(_current!, dialog.FileName);
            SetStatus("Not dışa aktarıldı: " + dialog.FileName);
        }
        catch (NoteStorageException ex)
        {
            ShowError(ex.Message);
        }
    }

    private void MnuSaveAll_Click(object? sender, EventArgs e)
    {
        if (_editorDirty && !SaveCurrent()) return;
        try
        {
            _manager.Save();
            SetStatus($"{_manager.Notes.Count} not dosyaya yazıldı");
        }
        catch (NoteStorageException ex)
        {
            ShowError(ex.Message);
        }
    }

    private void MnuAutoSave_CheckedChanged(object? sender, EventArgs e)
    {
        _manager.AutoSave = mnuAutoSave.Checked;
        SetStatus(mnuAutoSave.Checked ? "Otomatik kaydetme açık" : "Otomatik kaydetme kapalı — kaydetmek için Ctrl+Shift+S");
        if (mnuAutoSave.Checked && _manager.HasUnsavedChanges) MnuSaveAll_Click(sender, e);
    }

    private void MnuExportJson_Click(object? sender, EventArgs e)
    {
        using var dialog = new SaveFileDialog
        {
            Title = "Tüm notları JSON olarak kaydet",
            Filter = "JSON dosyası (*.json)|*.json",
            FileName = $"notlar_yedek_{DateTime.Now:yyyyMMdd_HHmm}.json"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            _manager.ExportTo(dialog.FileName);
            SetStatus($"{_manager.Notes.Count} not JSON olarak kaydedildi: {dialog.FileName}");
        }
        catch (NoteStorageException ex)
        {
            ShowError(ex.Message);
        }
    }

    private void MnuImportJson_Click(object? sender, EventArgs e)
    {
        if (!ConfirmLeaveEditor()) return;

        using var dialog = new OpenFileDialog
        {
            Title = "Notları yüklemek için JSON dosyası seçin",
            Filter = "JSON dosyası (*.json)|*.json|Tüm dosyalar|*.*"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        var answer = MessageBox.Show(this, "Mevcut notların yerine seçilen dosyadaki notlar yüklenecek. Devam edilsin mi?",
            "JSON'dan Yükle", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (answer != DialogResult.Yes) return;

        try
        {
            int count = _manager.ImportFrom(dialog.FileName);
            SetStatus($"{count} not yüklendi: {Path.GetFileName(dialog.FileName)}");
        }
        catch (NoteStorageException ex)
        {
            ShowError(ex.Message);   // Dosya bulunamadı / bozuk / okunamadı
            return;
        }

        _current = null;
        RefreshCategories();
        RefreshList();
        if (lstNotes.Items.Count > 0) lstNotes.SelectedIndex = 0;
        else StartNewNote();
    }

    // ------------------------------------------------------------------
    // Biçimlendirme (RichTextBox)
    // ------------------------------------------------------------------

    private void BtnBold_Click(object? sender, EventArgs e) => ToggleStyle(FontStyle.Bold);
    private void BtnItalic_Click(object? sender, EventArgs e) => ToggleStyle(FontStyle.Italic);
    private void BtnUnderline_Click(object? sender, EventArgs e) => ToggleStyle(FontStyle.Underline);

    /// <summary>Seçili metnin stilini açar/kapatır (XOR).</summary>
    private void ToggleStyle(FontStyle style)
    {
        Font current = rtbContent.SelectionFont ?? rtbContent.Font; // Karışık seçimde null gelebilir
        rtbContent.SelectionFont = new Font(current, current.Style ^ style);
        rtbContent.Focus();
        SetEditorDirty(true); // Biçim değişikliği TextChanged tetiklemez
    }

    // ------------------------------------------------------------------
    // Kapanış ve yardımcılar
    // ------------------------------------------------------------------

    /// <summary>
    /// Düzenleyicide kaydedilmemiş değişiklik varsa sorar.
    /// true = devam edilebilir, false = kullanıcı vazgeçti.
    /// </summary>
    private bool ConfirmLeaveEditor()
    {
        if (!_editorDirty) return true;

        var answer = MessageBox.Show(this, "Açık notta kaydedilmemiş değişiklikler var. Kaydedilsin mi?",
            "Kaydedilmemiş Değişiklik", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

        if (answer == DialogResult.Cancel) return false;
        if (answer == DialogResult.Yes) return SaveCurrent();

        SetEditorDirty(false); // Hayır: değişiklikler atılır
        return true;
    }

    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (!ConfirmLeaveEditor())
        {
            e.Cancel = true;
            return;
        }

        if (_manager.HasUnsavedChanges)
        {
            var answer = MessageBox.Show(this, "Notlar henüz dosyaya yazılmadı (otomatik kaydetme kapalı). Şimdi kaydedilsin mi?",
                "Çıkış", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (answer == DialogResult.Cancel) { e.Cancel = true; return; }
            if (answer == DialogResult.Yes)
            {
                try { _manager.Save(); }
                catch (NoteStorageException ex) { ShowError(ex.Message); e.Cancel = true; }
            }
        }
    }

    private void SetStatus(string text, bool warning = false)
    {
        lblStatus.Text = $"[{DateTime.Now:HH:mm:ss}] {text}";
        lblStatus.ForeColor = warning ? Color.Firebrick : SystemColors.ControlText;
    }

    private void ShowInfo(string message) =>
        MessageBox.Show(this, message, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

    private void ShowWarning(string message) =>
        MessageBox.Show(this, message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    private void ShowError(string message) =>
        MessageBox.Show(this, message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
}
