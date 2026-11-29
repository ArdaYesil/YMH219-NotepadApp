namespace NotepadApp.Services;

/// <summary>Dosya okuma/yazma ile ilgili, kullanıcıya gösterilebilecek anlaşılır hata.</summary>
public class NoteStorageException : Exception
{
    public NoteStorageException(string message, Exception? inner = null)
        : base(message, inner)
    {
    }
}
