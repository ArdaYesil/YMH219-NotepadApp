using NotepadApp.Models;

namespace NotepadApp.Services;

/// <summary>
/// Not koleksiyonunu (List&lt;Note&gt;) yönetir: ekleme, güncelleme, silme, arama.
/// Kalıcılık JsonNoteStorage'a devredilir; AutoSave açıksa her işlemden sonra kaydedilir.
/// </summary>
public class NoteManager
{
    private readonly List<Note> _notes = new();
    private readonly JsonNoteStorage _storage;

    public NoteManager(JsonNoteStorage storage)
    {
        _storage = storage;
    }

    public IReadOnlyList<Note> Notes => _notes;
    public bool AutoSave { get; set; } = true;

    /// <summary>Son kaydedilmemiş değişiklik var mı? (otomatik kaydetme kapalıyken)</summary>
    public bool HasUnsavedChanges { get; private set; }

    public string StoragePath => _storage.FilePath;

    /// <summary>Başlangıçta varsayılan dosyadan yükler.</summary>
    public LoadResult Load()
    {
        LoadResult result = _storage.Load();
        _notes.Clear();
        _notes.AddRange(result.Notes);
        HasUnsavedChanges = false;
        return result;
    }

    /// <summary>Başka bir JSON dosyasındaki notları mevcut listenin yerine yükler.</summary>
    public int ImportFrom(string path)
    {
        List<Note> notes = JsonNoteStorage.LoadFrom(path);
        _notes.Clear();
        _notes.AddRange(notes);
        Changed();
        return notes.Count;
    }

    public void ExportTo(string path) => JsonNoteStorage.SaveTo(path, _notes);

    public void Save()
    {
        _storage.Save(_notes);
        HasUnsavedChanges = false;
    }

    // ------------------------------------------------------------------

    public static string? Validate(string title) =>
        string.IsNullOrWhiteSpace(title) ? "Not başlığı boş olamaz." :
        title.Trim().Length > 100 ? "Başlık en fazla 100 karakter olabilir." :
        null;

    public Note Add(string title, string content, string? richContent, string category)
    {
        ThrowIfInvalid(title);
        var note = new Note(title, content, richContent, category);
        _notes.Add(note);
        Changed();
        return note;
    }

    public void Update(Note note, string title, string content, string? richContent, string category)
    {
        ThrowIfInvalid(title);
        note.Update(title, content, richContent, category);
        Changed();
    }

    public bool Delete(Note note)
    {
        bool removed = _notes.Remove(note);
        if (removed) Changed();
        return removed;
    }

    /// <summary>Aramaya ve kategoriye uyan notlar, en son düzenlenen en üstte.</summary>
    public IEnumerable<Note> Search(string query, string? category) =>
        _notes.Where(n => n.Matches(query))
              .Where(n => category == null || n.DisplayCategory == category)
              .OrderByDescending(n => n.UpdatedAt);

    /// <summary>Kullanılan tüm kategoriler (alfabetik).</summary>
    public IReadOnlyList<string> Categories =>
        _notes.Select(n => n.DisplayCategory)
              .Distinct()
              .OrderBy(c => c, StringComparer.CurrentCultureIgnoreCase)
              .ToList();

    public Note? Find(Guid id) => _notes.FirstOrDefault(n => n.Id == id);

    private static void ThrowIfInvalid(string title)
    {
        string? error = Validate(title);
        if (error != null) throw new ArgumentException(error);
    }

    private void Changed()
    {
        HasUnsavedChanges = true;
        if (AutoSave) Save();
    }
}
