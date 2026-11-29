using System.Text;
using NotepadApp.Models;

namespace NotepadApp.Services;

/// <summary>Bir notu düz metin (.txt) dosyasına dışa aktarır.</summary>
public static class TextExporter
{
    public static void Export(Note note, string path)
    {
        try
        {
            using var writer = new StreamWriter(path, append: false, Encoding.UTF8);
            writer.WriteLine(note.Title);
            writer.WriteLine(new string('=', Math.Max(10, note.Title.Length)));
            writer.WriteLine($"Kategori   : {note.DisplayCategory}");
            writer.WriteLine($"Oluşturma  : {note.CreatedAt:dd.MM.yyyy HH:mm:ss}");
            writer.WriteLine($"Düzenleme  : {note.UpdatedAt:dd.MM.yyyy HH:mm:ss}");
            writer.WriteLine();
            writer.WriteLine(note.Content);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new NoteStorageException("Not dışa aktarılamadı:\n" + ex.Message, ex);
        }
    }

    /// <summary>Başlıktan dosya adı için güvenli bir ad üretir.</summary>
    public static string SuggestFileName(Note note)
    {
        string name = string.Concat(note.Title.Select(c => Path.GetInvalidFileNameChars().Contains(c) ? '_' : c)).Trim();
        if (name.Length == 0) name = "not";
        if (name.Length > 60) name = name[..60];
        return name + ".txt";
    }
}
