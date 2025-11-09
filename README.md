# Not Defteri (C# WinForms)

Basit bir Not Defteri uygulamasını C# ve WinForms ile geliştirdim. TXT dosyalarını açıp kaydedebilir, metni düzenleyebilir, sözcük kaydırmayı aç/kapatabilir ve yazı tipini değiştirebilirsiniz. Başlıkta aktif dosya adı ve kaydedilmemiş değişiklikler `*` ile gösterilir, durum çubuğunda karakter sayısı yer alır.

## Özellikler
- Dosya: `Yeni`, `Aç...`, `Kaydet`, `Farklı Kaydet...`, `Çıkış`
- Düzen: `Kes`, `Kopyala`, `Yapıştır`, `Tümünü Seç`
- Biçim: `Sözcük Kaydırma` (aç/kapa), `Yazı Tipi...`
- Durum çubuğu: anlık karakter sayısı
- Başlık: dosya adı ve kaydedilmemiş değişiklik göstergesi

## Gereksinimler
- .NET SDK `9.0` (Windows hedefi)
- Windows üzerinde Visual Studio 2022 (veya daha güncel) — `.NET Desktop Development` iş yükü etkin olmalı

## Kurulum ve Çalıştırma

### Visual Studio ile
1. Visual Studio'yu açın.
2. `File → Open → Project/Solution` ile `NotDefteri.csproj` dosyasını seçin.
3. `F5` ile çalıştırın.

### .NET CLI ile
```bash
cd c:\Users\ASUS\Desktop\notDefteri
dotnet build
dotnet run
```

## Kullanım
- `Dosya → Yeni`: Mevcut içerik temizlenir, yeni belge açılır.
- `Dosya → Aç...`: Bir `.txt` dosyasını seçip içeriğini düzenleyebilirsiniz.
- `Dosya → Kaydet`: Açık dosyayı mevcut yoluna yazar.
- `Dosya → Farklı Kaydet...`: İçeriği yeni bir dosyaya kaydeder.
- `Düzen` menüsündeki kes/kopyala/yapıştır/tümünü seç işlemleri metin alanı üzerinde çalışır.
- `Biçim → Sözcük Kaydırma`: Uzun satırların satır sonunda otomatik olarak kırılmasını aç/kapatır.
- `Biçim → Yazı Tipi...`: Metin alanının yazı tipi ve boyutunu değiştirir.

### Klavye Kısayolları
- Yeni: `Ctrl + N`
- Aç: `Ctrl + O`
- Kaydet: `Ctrl + S`
- Farklı Kaydet: `Ctrl + Shift + S`
- Çıkış: `Ctrl + W` (Alternatif: `Alt + F4`)
- Kes: `Ctrl + X`
- Kopyala: `Ctrl + C`
- Yapıştır: `Ctrl + V`
- Tümünü Seç: `Ctrl + A`

## Proje Yapısı
- `Form1.cs`: Uygulama mantığı (dosya aç/kaydet, düzenleme ve biçim olayları)
- `Form1.Designer.cs`: WinForms bileşenleri ve yerleşim
- `Program.cs`: Uygulama giriş noktası

## Notlar
- `RichTextBox` kullanıldığı için metin düzenleme pratik ve hızlıdır.
- Kaydedilmemiş değişiklikler olduğunda uyarı verir; başlıktaki `*` göstergesi aktiftir.

## Yol Haritası (isteğe bağlı)
- Bul/Değiştir özelliği
- Satır/sütun konumu göstergesi
- Son açılan dosyalar listesi
- Tema (açık/koyu)

## Ekran Görüntüleri / GIF
- Ana ekran (tam ekran Not Defteri): `assets/notdefteri-ana.png`
- Yazı tipi seçimi: `assets/notdefteri-font.png`
- Dosya açma penceresi: `assets/notdefteri-open.png`



