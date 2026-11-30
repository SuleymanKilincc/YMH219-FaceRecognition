using OpenCvSharp;
using Size = OpenCvSharp.Size;
using OpenCvSharp.Face;
using YuzTanima.Models;

namespace YuzTanima.Services
{
    /// <summary>
    /// Yüz tanıma: yerel örnek kümesinden bir model eğitir ve yeni bir yüzün kime benzediğini tahmin eder.
    /// Yöntem LBPH (Local Binary Patterns Histograms). Örnekler diskte kişi başına bir klasörde tutulur:
    /// <c>%AppData%\YMH219-YuzTanima\ornekler\&lt;kişi adı&gt;\*.png</c>. Veriler yalnızca bu bilgisayarda kalır.
    /// </summary>
    public class YuzTanimaServisi : IDisposable
    {
        private LBPHFaceRecognizer? _tanici;
        private List<string> _etiketAdlari = new();

        public string VeriKlasoru { get; }
        public string OrnekKlasoru => Path.Combine(VeriKlasoru, "ornekler");
        public string AlgilananKlasoru => Path.Combine(VeriKlasoru, "algilanan");

        /// <summary>Uzaklık bu değerin altındaysa tahmin kabul edilir; üstündeyse "Bilinmiyor".</summary>
        public double EsikMesafe { get; set; } = 80;

        public bool Egitildi => _tanici != null;

        /// <summary>"Model: 2 kişi, 18 örnek ile eğitildi" gibi kısa özet.</summary>
        public string EgitimOzeti { get; private set; } = "Model henüz eğitilmedi.";

        public YuzTanimaServisi(string veriKlasoru)
        {
            VeriKlasoru = veriKlasoru;
        }

        public static string VarsayilanKlasor() =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "YMH219-YuzTanima");

        // ---------------------------------------------------------------
        // Örnek yönetimi
        // ---------------------------------------------------------------

        /// <summary>Kişi adını klasör adı olarak kullanılabilir hale getirir; geçersizse null.</summary>
        public static string? AdiDuzenle(string? ad)
        {
            if (string.IsNullOrWhiteSpace(ad))
            {
                return null;
            }
            string temiz = ad.Trim();
            foreach (char c in Path.GetInvalidFileNameChars())
            {
                temiz = temiz.Replace(c, '_');
            }
            return temiz.Length > 30 ? temiz[..30] : temiz;
        }

        public List<KisiBilgisi> Kisiler()
        {
            var liste = new List<KisiBilgisi>();
            if (!Directory.Exists(OrnekKlasoru))
            {
                return liste;
            }
            foreach (string klasor in Directory.GetDirectories(OrnekKlasoru).OrderBy(k => k, StringComparer.CurrentCultureIgnoreCase))
            {
                int sayi = Directory.GetFiles(klasor, "*.png").Length;
                liste.Add(new KisiBilgisi(Path.GetFileName(klasor), sayi));
            }
            return liste;
        }

        /// <summary>Hazırlanmış (100x100, gri) bir yüzü kişinin örnekleri arasına kaydeder.</summary>
        public void OrnekEkle(string kisiAdi, Mat hazirYuz)
        {
            string? ad = AdiDuzenle(kisiAdi);
            if (ad == null)
            {
                throw new YuzHatasi("Önce bir kişi adı yazın.");
            }

            try
            {
                string klasor = Path.Combine(OrnekKlasoru, ad);
                Directory.CreateDirectory(klasor);
                // Türkçe karakterli yollarda sorun çıkmasın diye imwrite yerine bayt dizisi yazıyoruz.
                Cv2.ImEncode(".png", hazirYuz, out byte[] veri);
                File.WriteAllBytes(Path.Combine(klasor, $"{DateTime.Now:yyyyMMdd-HHmmssfff}.png"), veri);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                throw new YuzHatasi($"Örnek kaydedilemedi: {ex.Message}", ex);
            }
        }

        public void KisiSil(string kisiAdi)
        {
            string? ad = AdiDuzenle(kisiAdi);
            if (ad == null) return;
            try
            {
                string klasor = Path.Combine(OrnekKlasoru, ad);
                if (Directory.Exists(klasor))
                {
                    Directory.Delete(klasor, recursive: true);
                }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                throw new YuzHatasi($"Kişi silinemedi: {ex.Message}", ex);
            }
            ModeliSifirla();    // örnekler değişti, eski model geçersiz
        }

        // ---------------------------------------------------------------
        // Eğitim ve tahmin
        // ---------------------------------------------------------------

        /// <summary>Diskteki tüm örneklerle modeli eğitir. En az iki farklı kişi (etiket) gerekir.</summary>
        public void Egit()
        {
            List<KisiBilgisi> kisiler = Kisiler().Where(k => k.OrnekSayisi > 0).ToList();
            if (kisiler.Count < 2)
            {
                throw new YuzHatasi("Tanıma için en az iki farklı kişi (etiket) ve her birinden en az bir örnek gerekir.\n" +
                                    "Kendi yüzünüzün farklı durumlarını (ör. \"Normal\" ve \"Gözlüklü\") ayrı etiketler olarak da ekleyebilirsiniz.");
            }

            var goruntuler = new List<Mat>();
            var etiketler = new List<int>();
            var adlar = new List<string>();
            try
            {
                for (int i = 0; i < kisiler.Count; i++)
                {
                    adlar.Add(kisiler[i].Ad);
                    foreach (string dosya in Directory.GetFiles(Path.Combine(OrnekKlasoru, kisiler[i].Ad), "*.png"))
                    {
                        Mat gri = Cv2.ImDecode(File.ReadAllBytes(dosya), ImreadModes.Grayscale);
                        if (gri.Empty())
                        {
                            gri.Dispose();     // bozuk dosyayı atla
                            continue;
                        }
                        if (gri.Width != YuzAlgilayici.YuzBoyutu || gri.Height != YuzAlgilayici.YuzBoyutu)
                        {
                            Cv2.Resize(gri, gri, new Size(YuzAlgilayici.YuzBoyutu, YuzAlgilayici.YuzBoyutu));
                        }
                        goruntuler.Add(gri);
                        etiketler.Add(i);
                    }
                }

                if (etiketler.Distinct().Count() < 2)
                {
                    throw new YuzHatasi("Okunabilen örnekler en az iki farklı kişiye ait olmalı.");
                }

                LBPHFaceRecognizer yeni = LBPHFaceRecognizer.Create();
                yeni.Train(goruntuler, etiketler);

                _tanici?.Dispose();
                _tanici = yeni;
                _etiketAdlari = adlar;
                EgitimOzeti = $"Model: {adlar.Count} kişi, {goruntuler.Count} örnek ile eğitildi.";
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or OpenCVException)
            {
                throw new YuzHatasi($"Model eğitilemedi: {ex.Message}", ex);
            }
            finally
            {
                foreach (Mat m in goruntuler) m.Dispose();
            }
        }

        /// <summary>Hazırlanmış bir yüzün kime benzediğini tahmin eder. Model yoksa null döner.</summary>
        public (string Etiket, double Mesafe)? Tani(Mat hazirYuz)
        {
            if (_tanici == null)
            {
                return null;
            }
            _tanici.Predict(hazirYuz, out int etiket, out double mesafe);
            string ad = etiket >= 0 && etiket < _etiketAdlari.Count ? _etiketAdlari[etiket] : "?";
            return (ad, mesafe);
        }

        public void ModeliSifirla()
        {
            _tanici?.Dispose();
            _tanici = null;
            _etiketAdlari = new List<string>();
            EgitimOzeti = "Model henüz eğitilmedi.";
        }

        public void Dispose() => _tanici?.Dispose();
    }
}
