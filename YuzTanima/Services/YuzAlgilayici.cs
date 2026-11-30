using OpenCvSharp;
using Size = OpenCvSharp.Size;   // WinForms de System.Drawing.Size getirdiği için hangisi olduğunu belirtiyoruz

namespace YuzTanima.Services
{
    /// <summary>
    /// Yüz algılama: bir görüntüde yüz bölgelerini bulur. OpenCV'nin Haar cascade sınıflandırıcısını kullanır.
    /// Model dosyası (haarcascade_frontalface_default.xml) uygulamanın yanındaki Veri klasöründedir.
    /// </summary>
    public class YuzAlgilayici : IDisposable
    {
        /// <summary>Eğitimde ve tanımada kullanılan sabit yüz boyutu (piksel).</summary>
        public const int YuzBoyutu = 100;

        private readonly CascadeClassifier _siniflandirici;

        public YuzAlgilayici(string modelDosyasi)
        {
            if (!File.Exists(modelDosyasi))
            {
                throw new YuzHatasi($"Yüz algılama model dosyası bulunamadı:\n{Path.GetFileName(modelDosyasi)}\n\n" +
                                    "Dosyanın uygulamanın yanındaki \"Veri\" klasöründe olduğundan emin olun.");
            }

            try
            {
                _siniflandirici = new CascadeClassifier(modelDosyasi);
            }
            catch (OpenCVException ex)
            {
                throw new YuzHatasi("Yüz algılama model dosyası okunamadı (bozuk olabilir).", ex);
            }

            if (_siniflandirici.Empty())
            {
                _siniflandirici.Dispose();
                throw new YuzHatasi("Yüz algılama model dosyası boş veya geçersiz.");
            }
        }

        /// <summary>Gri tonlu görüntüdeki yüzleri bulur; en büyük yüz başta olacak şekilde sıralar.</summary>
        public Rect[] Algila(Mat griKare)
        {
            using var esitlenmis = new Mat();
            Cv2.EqualizeHist(griKare, esitlenmis);     // aydınlatma farklarını azaltır

            Rect[] yuzler = _siniflandirici.DetectMultiScale(
                esitlenmis, scaleFactor: 1.1, minNeighbors: 5,
                flags: HaarDetectionTypes.ScaleImage, minSize: new Size(60, 60));

            return yuzler.OrderByDescending(y => y.Width * y.Height).ToArray();
        }

        /// <summary>
        /// Bir yüz bölgesini eğitim/tanıma için hazırlar: kırpar, 100x100'e ölçekler, kontrastı eşitler.
        /// Dönen Mat'i çağıran Dispose eder.
        /// </summary>
        public static Mat YuzuHazirla(Mat griKare, Rect konum)
        {
            // Dikdörtgen görüntü sınırları dışına taşmasın.
            Rect guvenli = konum.Intersect(new Rect(0, 0, griKare.Width, griKare.Height));
            using var kirpilmis = new Mat(griKare, guvenli);

            var sonuc = new Mat();
            Cv2.Resize(kirpilmis, sonuc, new Size(YuzBoyutu, YuzBoyutu));
            Cv2.EqualizeHist(sonuc, sonuc);
            return sonuc;
        }

        public void Dispose() => _siniflandirici.Dispose();
    }
}
