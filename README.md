# YMH219-NotepadApp

Notları bilgisayarda kalıcı olarak saklayan basit bir Windows Forms not defteri uygulamasıdır. Notlar JSON dosyasına serileştirilerek kaydedilir, uygulama yeniden açıldığında otomatik yüklenir.

## Kullanılan Teknolojiler

- C#
- .NET [8.0 veya 10.0, hangisini seçtiysen]
- Windows Forms
- System.Text.Json (ek NuGet paketi gerekmez)
- Visual Studio

## Kurulum ve Çalıştırma

1. Repoyu klonlayın: `git clone https://github.com/silaakdemiir/YMH219-NotepadApp.git`
2. `NotepadApp.sln` dosyasını Visual Studio ile açın.
3. **F5** tuşuna basarak çalıştırın.

## Temel Özellikler

- Başlık ve içerikten oluşan not ekleme
- Notları listeleme, düzenleme ve silme
- Notların JSON dosyasına kaydedilmesi, açılışta otomatik yüklenmesi
- Seçili notu .txt dosyası olarak dışa aktarma
- Her notun oluşturma ve düzenleme tarihinin tutulması
- Bozuk veya eksik dosya durumunda hata yönetimi

Notlar `%AppData%\NotepadApp\notlar.json` dosyasında saklanır.

## Ekran Görüntüleri

![Ana ekran](screenshots/ekran1.png)

![Notların listelendiği ekran](screenshots/ekran2.png)

## Bilinen Sınırlamalar

- Arama ve filtreleme özelliği yoktur.
- Kategori/etiket desteği yoktur.
- Düz metin kullanıldığı için biçimlendirme (kalın, italik vb.) desteklenmez.

## Öğrenci 

- Sıla Akdemir
- 260541319