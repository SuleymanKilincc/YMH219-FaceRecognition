using OpenCvSharp;

namespace YuzTanima.Services
{
    /// <summary>Kamerayı açar ve kare kare görüntü verir (OpenCV VideoCapture sarmalayıcısı).</summary>
    public class KameraServisi : IDisposable
    {
        private VideoCapture? _kamera;

        public bool Acik => _kamera != null && _kamera.IsOpened();

        public void Baslat(int cihazNo = 0)
        {
            if (Acik)
            {
                return;
            }

            try
            {
                var kamera = new VideoCapture(cihazNo);
                if (!kamera.IsOpened())
                {
                    kamera.Dispose();
                    throw new YuzHatasi("Kamera açılamadı.\nBir kameranın takılı olduğundan, başka bir program tarafından " +
                                        "kullanılmadığından ve Windows Ayarları → Gizlilik ve güvenlik → Kamera bölümünde " +
                                        "masaüstü uygulamalarına izin verildiğinden emin olun.");
                }
                kamera.Set(VideoCaptureProperties.FrameWidth, 640);
                kamera.Set(VideoCaptureProperties.FrameHeight, 480);
                _kamera = kamera;
            }
            catch (OpenCVException ex)
            {
                throw new YuzHatasi($"Kamera başlatılırken hata oluştu: {ex.Message}", ex);
            }
        }

        /// <summary>Kameradan bir kare okur. Kare alınamazsa null döner. Dönen Mat'i çağıran Dispose eder.</summary>
        public Mat? KareAl()
        {
            if (!Acik)
            {
                return null;
            }
            var kare = new Mat();
            if (!_kamera!.Read(kare) || kare.Empty())
            {
                kare.Dispose();
                return null;
            }
            return kare;
        }

        public void Durdur()
        {
            _kamera?.Release();
            _kamera?.Dispose();
            _kamera = null;
        }

        public void Dispose() => Durdur();
    }
}
