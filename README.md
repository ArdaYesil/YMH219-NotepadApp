# YMH219-NotepadApp

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi: notları bilgisayarda **kalıcı olarak saklayan** bir Windows Forms not defteri.

Notlar `List<Note>` koleksiyonunda tutulur ve **System.Text.Json** ile bir JSON dosyasına **serileştirilir**. Uygulama kapatılıp açıldığında notlar dosyadan otomatik olarak geri yüklenir.

## Kullanılan Teknolojiler

- C# / .NET 8 (`net8.0-windows`)
- Windows Forms (MenuStrip, ListBox, TextBox, ComboBox, RichTextBox, StatusStrip)
- `System.IO`: `File`, `Directory`, `StreamReader`, `StreamWriter`
- `System.Text.Json`: serileştirme ve geri yükleme
- Harici NuGet paketi **yok**

## Kurulum ve Çalıştırma

1. Depoyu klonlayın: `git clone https://github.com/<kullanici-adi>/YMH219-NotepadApp.git`
2. `YMH219-NotepadApp.sln` dosyasını Visual Studio ile açın.
3. `F5` ile çalıştırın. Komut satırından: `dotnet run --project NotepadApp`

Notlar şu dosyada saklanır: `%AppData%\YMH219-NotepadApp\notes.json`

## Temel Özellikler

**Asgari gereksinimler**
- Başlık ve içerikten oluşan not **ekleme, listeleme, düzenleme, silme**.
- Notların **JSON** dosyasına serileştirilerek kaydedilmesi ve uygulama açılınca **otomatik geri yüklenmesi**.
- Seçili notu **düz metin (.txt)** olarak dışa aktarma (*Dosya → Notu .txt Olarak Dışa Aktar*, `Ctrl+E`).
- **Kaydet / Yükle**: tüm notları JSON yedeği olarak kaydetme ve JSON dosyasından yükleme menüleri.
- Notlar `Note` sınıfı ve `List<Note>` koleksiyonu ile `NoteManager` üzerinden yönetilir.
- Her notun **oluşturma** ve **son düzenleme** tarihi tutulur ve gösterilir.

**Hata yönetimi**
- **Dosya yoksa** (ilk açılış): boş bir not defteri başlatılır, kullanıcı bilgilendirilir.
- **Dosya bozuksa**: uygulama çökmez, bozuk dosya `notes.bozuk_<tarih>.json` adıyla yedeklenir, uyarı gösterilir.
- **Yüklenmek istenen dosya bulunamazsa / geçerli bir not dosyası değilse**: anlaşılır hata mesajı gösterilir.
- **Yazma hatası** (izin yok, disk dolu, dosya kilitli): not uygulamada kalır, kullanıcı uyarılır.
- Kaydetme önce geçici dosyaya yapılır, sonra asıl dosyanın yerine taşınır. Böylece yazma yarıda kesilirse eski veri bozulmaz.
- Boş başlıkla kayıt engellenir. Kaydedilmemiş değişiklik varken başka nota geçilirse veya uygulama kapatılırsa kullanıcıya sorulur.

**İsteğe bağlı geliştirmeler**
- Başlık, içerik veya kategoriye göre **arama** ve **kategori filtresi**.
- **Her işlemden sonra otomatik kaydetme** (menüden açılıp kapatılabilir).
- **Kategori** desteği.
- **RichTextBox ile biçimlendirme**: kalın, italik, altı çizili (`Ctrl+B / Ctrl+I / Ctrl+U`). Biçim bilgisi RTF olarak saklanır.

## Örnek JSON Kaydı

```json
[
  {
    "Id": "6f1c2e9a-...",
    "Title": "Alışveriş listesi",
    "Content": "Süt, ekmek, peynir, çay",
    "RichContent": null,
    "Category": "Ev",
    "CreatedAt": "2026-11-27T13:35:00",
    "UpdatedAt": "2026-11-28T13:35:00"
  }
]
```

## Proje Yapısı

```
NotepadApp/
├── Program.cs
├── MainForm.cs / MainForm.Designer.cs   Arayüz: liste, arama, düzenleyici, menüler
├── Models/
│   └── Note.cs                  Not sınıfı: başlık, içerik, kategori, tarihler
└── Services/
    ├── NoteManager.cs           List<Note> yönetimi: ekle, güncelle, sil, ara, otomatik kaydet
    ├── JsonNoteStorage.cs       JSON serileştirme / geri yükleme, bozuk dosya yönetimi
    ├── TextExporter.cs          Notu .txt olarak dışa aktarma (StreamWriter)
    └── NoteStorageException.cs  Kullanıcıya gösterilecek anlaşılır dosya hatası
```

## Ekran Görüntüleri

| Notlar ve biçimli içerik | Arama / filtreleme |
|---|---|
| ![Notlar](docs/01-notlar.png) | ![Arama](docs/02-arama.png) |

## Bilinen Sınırlamalar / Geliştirme Notları

- Notlar tek bir JSON dosyasında tutulur; çok sayıda (binlerce) notta her kaydetmede dosyanın tamamı yeniden yazılır.
- Biçimlendirme kalın, italik ve altı çizili ile sınırlıdır; .txt dışa aktarmada biçim bilgisi kaybolur.
- Aynı anda birden fazla uygulama penceresi açılırsa son kaydeden pencerenin notları geçerli olur.

## Öğrenci

- **Ad Soyad:** Arda Yeşil
- **Öğrenci No:** 250542013
