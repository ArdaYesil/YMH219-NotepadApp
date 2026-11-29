using System.Text.Json.Serialization;

namespace NotepadApp.Models;

/// <summary>
/// Tek bir not (föydeki "Not" sınıfı). JSON'a serileştirilen veri budur.
/// Tarihler sınıfın içinde yönetilir: oluşturma tarihi bir kez atanır,
/// düzenleme tarihi her Update çağrısında güncellenir.
/// </summary>
public class Note
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Title { get; set; } = "";

    /// <summary>Düz metin içerik: arama ve .txt dışa aktarma bunu kullanır.</summary>
    public string Content { get; set; } = "";

    /// <summary>Biçimlendirilmiş içerik (kalın, italik...) RTF olarak. Boş olabilir.</summary>
    public string? RichContent { get; set; }

    public string Category { get; set; } = "";
    public DateTime CreatedAt { get; init; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;

    /// <summary>JSON'dan okurken kullanılan boş yapıcı.</summary>
    public Note() { }

    public Note(string title, string content, string? richContent, string category)
    {
        Title = title.Trim();
        Content = content;
        RichContent = richContent;
        Category = category.Trim();
        CreatedAt = UpdatedAt = DateTime.Now;
    }

    /// <summary>Notu günceller ve düzenleme tarihini yeniler.</summary>
    public void Update(string title, string content, string? richContent, string category)
    {
        Title = title.Trim();
        Content = content;
        RichContent = richContent;
        Category = category.Trim();
        UpdatedAt = DateTime.Now;
    }

    /// <summary>Başlıkta, içerikte veya kategoride arar (büyük/küçük harf duyarsız).</summary>
    public bool Matches(string query) =>
        string.IsNullOrWhiteSpace(query) ||
        Title.Contains(query, StringComparison.CurrentCultureIgnoreCase) ||
        Content.Contains(query, StringComparison.CurrentCultureIgnoreCase) ||
        Category.Contains(query, StringComparison.CurrentCultureIgnoreCase);

    [JsonIgnore]
    public string DisplayCategory => string.IsNullOrWhiteSpace(Category) ? "Kategorisiz" : Category;

    /// <summary>Listede görünen metin.</summary>
    public override string ToString() => $"{Title}   ·  {UpdatedAt:dd.MM HH:mm}";
}
