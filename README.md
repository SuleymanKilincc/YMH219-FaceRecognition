# YMH219 – OpenCV ile Yüz Algılama ve Tanıma

Kameradan veya seçilen bir resimden **yüzleri bulup dikdörtgenle işaretleyen** ve yerel bir örnek kümesiyle
eğitilen bir modelle **kimin yüzü olduğunu tahmin eden** Windows Forms uygulaması. Tahmin edilen etiket
ve güven oranı arayüzde gösterilir. OpenCV'nin C# sarmalayıcısı **OpenCvSharp** kullanılmıştır.

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi.

## Ekran görüntüleri

| Açılış | Yüz algılama (model eğitilmeden) |
|---|---|
| ![Açılış](docs/screenshots/01-acilis.png) | ![Algılama](docs/screenshots/02-yuz-algilama.png) |

| Tanıma: "Orijinal" etiketi | Tanıma: "Koyu" etiketi |
|---|---|
| ![Orijinal](docs/screenshots/03-tanima-orijinal.png) | ![Koyu](docs/screenshots/04-tanima-koyu.png) |

> Ekran görüntülerinde, kimsenin kişisel görüntüsünü yayınlamamak için **kamu malı bir NASA fotoğrafı**
> (scikit-image örnek verisi) kullanılmıştır. "Orijinal" ve "Koyu" etiketleri aynı fotoğrafın iki sürümünü
> (özgün ve karartılmış/yansıtılmış) temsil eder; gerçek kişilerle deneme için kamera kullanılır.

## Kullanılan teknolojiler

- C# / .NET 10, Windows Forms (`net10.0-windows`)
- NuGet: **OpenCvSharp4**, **OpenCvSharp4.runtime.win**, **OpenCvSharp4.Extensions** (4.14)
- **Yüz algılama:** Haar cascade sınıflandırıcısı (`CascadeClassifier`, `haarcascade_frontalface_default.xml`)
- **Yüz tanıma:** LBPH (Local Binary Patterns Histograms, `LBPHFaceRecognizer`)
- GDI+ ile görüntü üzerine Türkçe karakter destekli etiket çizimi

## Kurulum ve çalıştırma

Gereksinim: Windows ve [.NET 10 SDK](https://dotnet.microsoft.com/download) (Visual Studio 2026 ile birlikte gelir).
NuGet paketleri ilk derlemede otomatik indirilir (internet gerekir). Yüz algılama modeli depoda
`YuzTanima/Veri` klasöründedir ve derlemede çıktı klasörüne kopyalanır.

**Visual Studio ile:** `FaceRecognition.sln` dosyasını açın ve **F5** ile çalıştırın.

**Komut satırından:**

```powershell
git clone https://github.com/SuleymanKilincc/YMH219-FaceRecognition.git
cd YMH219-FaceRecognition
dotnet run --project YuzTanima
```

> Kamera için Windows Ayarları → Gizlilik ve güvenlik → Kamera bölümünde masaüstü uygulamalarına izin verilmelidir.
> Kamera yoksa **Görüntü Seç** ile bir resim dosyası kullanılabilir.

## Kullanım

1. **Kamerayı Başlat** veya **Görüntü Seç** ile bir görüntü gösterin. Yüzler **mavi** dikdörtgenle işaretlenir (henüz tanıma yok).
2. Sağdaki bölümde **kişi adı (etiket)** yazın ve **Karedeki Yüzü Örnek Ekle** ya da **10 Örnek (otomatik)** düğmesine basın.
   En az **iki farklı etiket** ekleyin. Kendi yüzünüzün farklı durumlarını da (ör. "Normal", "Gözlüklü") ayrı etiketler olarak ekleyebilirsiniz.
3. **Modeli Eğit**'e basın. Artık yüzler **yeşil** (tanındı) veya **turuncu** ("Bilinmiyor") dikdörtgenle,
   etiket ve güven oranıyla gösterilir. **Tanıma eşiği** kaydırıcısı "Bilinmiyor" sınırını ayarlar.

## Özellikler

- Kamera görüntüsü veya seçilen resim uygulama içinde gösterilir (**Kamerayı Başlat / Durdur**, **Görüntü Seç**)
- Algılanan her yüz dikdörtgenle işaretlenir; **birden fazla yüz** aynı karede işaretlenir
- **Tanıma:** tahmin edilen etiket, **güven oranı** ve ham **uzaklık** değeri hem görüntüde hem listede
- **Eğitim / veri ekleme ekranı:** kişi ekleme, örnek toplama, modeli eğitme, kişi silme, örnek klasörünü açma
- Uygulama açılırken, önceki örnekler varsa model **otomatik eğitilir**
- **Algılanan yüzleri ayrı klasöre kaydetme** (**Yüzleri Kaydet**)
- **Hata yönetimi (uygulama kapanmaz, anlaşılır mesaj verir):**
  - kamera açılamıyor veya bağlantısı kopuyor
  - yüz algılama model dosyası bulunamıyor / bozuk → yüz işlemleri devre dışı kalır, uyarı gösterilir
  - görüntü dosyası geçersiz, görüntüde yüz yok
  - tek etiketle eğitim denemesi, boş kişi adı, karede yüz yokken örnek ekleme

## Gizlilik ve kapsam

Bu çalışma yalnızca **ders kapsamında, yerel ve gönüllü örneklerle** yapılmak üzere tasarlanmıştır:

- Tüm örnekler ve algılanan yüzler **yalnızca bu bilgisayarda** `%AppData%\YMH219-YuzTanima` klasöründe tutulur; ağ bağlantısı kodu yoktur.
- Kamera yalnızca **Kamerayı Başlat**'a basıldığında açılır; gizli veya arka plan çalışması yoktur.
- Örnekler **Seçiliyi Sil** ile veya klasör silinerek tamamen kaldırılabilir.
- Başkasının yüzünü onayı olmadan örnek olarak eklemeyin; kamuya açık alanlarda kimlik takibi için kullanmayın.

## Proje yapısı ve sınıf tasarımı

```
YuzTanima/
├── Models/
│   ├── AlgilananYuz.cs       # bir yüz: konum, tahmin edilen etiket, uzaklık, güven
│   └── KisiBilgisi.cs        # kişi adı ve örnek sayısı (record)
├── Services/
│   ├── KameraServisi.cs      # VideoCapture sarmalayıcısı: aç, kare al, kapat
│   ├── YuzAlgilayici.cs      # Haar cascade ile yüz bulma; yüzü 100x100'e hazırlama
│   ├── YuzTanimaServisi.cs   # örnekleri diskte tutar, LBPH modelini eğitir, tahmin eder
│   ├── YuzIsleyici.cs        # algıla + tanı + görüntü üzerine çiz
│   └── YuzHatasi.cs          # kullanıcıya gösterilebilir hata (Exception'dan türer)
├── Veri/haarcascade_frontalface_default.xml   # OpenCV yüz algılama modeli
├── OrnekPaneli.cs            # UserControl: kişi ekleme ve eğitim ekranı
├── AnaForm.cs                # görüntü, kamera zamanlayıcısı, yüz listesi
└── Program.cs
```

- **Servisler** OpenCV'nin ayrıntılarını kapsüller; form yalnızca `YuzIsleyici` ve servislerin yöntemlerini çağırır.
- **`OrnekPaneli`** kamerayı bilmez; karedeki yüzü ana formdan bir işlev (`Func<Mat?>`) aracılığıyla ister.
- **Kaynak yönetimi:** `Mat`, `VideoCapture`, `CascadeClassifier` ve tanıyıcı `IDisposable`'dır; `using` ve `Dispose` ile serbest bırakılır.

## Güven oranı nasıl hesaplanıyor?

LBPH bir **uzaklık** üretir: ne kadar küçükse yüz o kişinin örneklerine o kadar benzer (0 = birebir aynı).
Arayüzdeki güven oranı `100 − uzaklık` (0–100 arasına sınırlı) olarak gösterilir ve ham uzaklık da yanında yazılır.
Uzaklık **eşik değerinden** (varsayılan 80) büyükse yüz "Bilinmiyor" olarak etiketlenir.

## Bilinen sınırlamalar / geliştirme notları

- Haar cascade **karşıdan bakan** yüzlerde iyi çalışır; yan profil, güçlü eğim veya maske/şapka takılı yüzler kaçabilir.
- LBPH ışığa, poza ve ifadeye duyarlıdır; her kişiden farklı ışık ve açılarda örnek eklemek doğruluğu artırır.
- Aynı kişi eğitimde olmayan bir fotoğrafla gösterildiğinde uzaklık artar (güven oranı düşük görünebilir); eşik buna göre ayarlanabilir.
- Örnek sayısı az olduğunda sonuçlar güvenilir değildir; bu uygulama bir **demonstrasyondur**, güvenlik amaçlı kimlik doğrulama için uygun değildir.
- Model diske kaydedilmez; açılışta örneklerden yeniden eğitilir (küçük veri kümeleri için saniyeden kısa sürer).

## Lisans notu

`Veri/haarcascade_frontalface_default.xml` OpenCV projesinin dağıttığı bir modeldir (dosyanın başındaki Intel lisans metnine bakınız).

## Öğrenci

- **Ad Soyad:** Süleyman Kılınç
- **Öğrenci No:** 250541031
