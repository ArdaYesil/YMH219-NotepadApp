using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using NotepadApp.Models;

namespace NotepadApp.Services;

/// <summary>Yükleme sonucu: notlar + kullanıcıya gösterilecek bilgi/uyarı.</summary>
public record LoadResult(List<Note> Notes, string Message, bool IsWarning);

/// <summary>
/// Notları JSON dosyasına serileştirir (System.Text.Json) ve geri yükler.
/// Varsayılan dosya: %AppData%\YMH219-NotepadApp\notes.json
/// </summary>
public class JsonNoteStorage
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,                                  // Dosya insan tarafından da okunabilsin
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping  // Türkçe karakterler ş yerine ş olarak yazılsın
    };

    public string FilePath { get; }

    public JsonNoteStorage(string filePath)
    {
        FilePath = filePath;
    }

    public static string DefaultPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "YMH219-NotepadApp", "notes.json");

    /// <summary>
    /// Notları dosyaya yazar. Önce geçici dosyaya yazıp sonra yer değiştirir;
    /// böylece yazma yarıda kesilirse eski dosya bozulmaz.
    /// </summary>
    public void Save(IEnumerable<Note> notes) => SaveTo(FilePath, notes);

    public static void SaveTo(string path, IEnumerable<Note> notes)
    {
        try
        {
            string? folder = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(folder)) Directory.CreateDirectory(folder);

            string json = JsonSerializer.Serialize(notes.ToList(), Options);
            string temp = path + ".tmp";
            using (var writer = new StreamWriter(temp, append: false, new UTF8Encoding(false)))
            {
                writer.Write(json);
            }
            File.Move(temp, path, overwrite: true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new NoteStorageException("Notlar kaydedilemedi:\n" + ex.Message, ex);
        }
    }

    /// <summary>
    /// Varsayılan dosyadan yükler. Dosya yoksa boş liste döner (ilk açılış).
    /// Dosya bozuksa yedeğini alır, boş liste ve uyarı döner; uygulama çökmez.
    /// </summary>
    public LoadResult Load()
    {
        if (!File.Exists(FilePath))
            return new LoadResult(new List<Note>(), "Kayıtlı not bulunamadı, yeni bir not defteri başlatıldı.", false);

        try
        {
            List<Note> notes = LoadFrom(FilePath);
            return new LoadResult(notes, $"{notes.Count} not yüklendi.", false);
        }
        catch (NoteStorageException ex) when (ex.InnerException is JsonException)
        {
            string backup = BackupCorruptFile();
            return new LoadResult(new List<Note>(),
                "Not dosyası bozuk olduğu için okunamadı. Boş bir not defteri açıldı.\n" +
                $"Bozuk dosya şu adla saklandı:\n{backup}", true);
        }
    }

    /// <summary>
    /// Belirtilen JSON dosyasını okur. Dosya yoksa, okunamıyorsa veya bozuksa NoteStorageException fırlatır.
    /// </summary>
    public static List<Note> LoadFrom(string path)
    {
        if (!File.Exists(path))
            throw new NoteStorageException("Dosya bulunamadı:\n" + path);

        try
        {
            using var reader = new StreamReader(path, Encoding.UTF8);
            string json = reader.ReadToEnd();
            if (string.IsNullOrWhiteSpace(json)) return new List<Note>();

            List<Note> notes = JsonSerializer.Deserialize<List<Note>>(json, Options) ?? new List<Note>();

            // Eksik alanlı kayıtları ayıkla / düzelt
            notes.RemoveAll(n => n == null);
            foreach (Note n in notes)
            {
                n.Title ??= "";
                n.Content ??= "";
                n.Category ??= "";
                if (string.IsNullOrWhiteSpace(n.Title)) n.Title = "(başlıksız)";
            }
            return notes;
        }
        catch (JsonException ex)
        {
            throw new NoteStorageException("Dosya geçerli bir not dosyası değil (JSON biçimi bozuk):\n" + path, ex);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new NoteStorageException("Dosya okunamadı:\n" + ex.Message, ex);
        }
    }

    private string BackupCorruptFile()
    {
        string backup = Path.ChangeExtension(FilePath, $".bozuk_{DateTime.Now:yyyyMMdd_HHmmss}.json");
        try
        {
            File.Move(FilePath, backup);
            return backup;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return "(yedek alınamadı: " + ex.Message + ")";
        }
    }
}
