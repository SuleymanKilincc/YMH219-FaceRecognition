using System.Drawing;
using System.Drawing.Drawing2D;
using OpenCvSharp;
using OpenCvSharp.Extensions;
using YuzTanima.Models;
using Size = OpenCvSharp.Size;
using Rect = OpenCvSharp.Rect;

namespace YuzTanima.Services
{
    /// <summary>
    /// Bir görüntü karesini baştan sona işler: yüzleri bulur (YuzAlgilayici), model eğitilmişse her yüzün
    /// kim olduğunu tahmin eder (YuzTanimaServisi) ve sonucu görüntünün üzerine çizer.
    /// </summary>
    public class YuzIsleyici
    {
        private readonly YuzAlgilayici _algilayici;
        private readonly YuzTanimaServisi _tanima;

        public YuzIsleyici(YuzAlgilayici algilayici, YuzTanimaServisi tanima)
        {
            _algilayici = algilayici;
            _tanima = tanima;
        }

        /// <summary>Karedeki tüm yüzleri bulur ve (model varsa) tanır.</summary>
        public List<AlgilananYuz> Isle(Mat renkliKare)
        {
            using var gri = new Mat();
            Cv2.CvtColor(renkliKare, gri, ColorConversionCodes.BGR2GRAY);

            var sonuc = new List<AlgilananYuz>();
            foreach (Rect konum in _algilayici.Algila(gri))
            {
                if (!_tanima.Egitildi)
                {
                    sonuc.Add(new AlgilananYuz(konum));     // yalnızca algılama
                    continue;
                }

                using Mat yuz = YuzAlgilayici.YuzuHazirla(gri, konum);
                var tahmin = _tanima.Tani(yuz);
                if (tahmin == null)
                {
                    sonuc.Add(new AlgilananYuz(konum));
                    continue;
                }
                bool taninan = tahmin.Value.Mesafe <= _tanima.EsikMesafe;
                sonuc.Add(new AlgilananYuz(konum, tahmin.Value.Etiket, tahmin.Value.Mesafe, taninan));
            }
            return sonuc;
        }

        /// <summary>
        /// Kareyi bir Bitmap'e çevirip yüzlerin etrafına dikdörtgen ve ad yazısı çizer.
        /// Yazıyı OpenCV yerine GDI+ ile çiziyoruz çünkü OpenCV'nin PutText'i Türkçe karakterleri (ş, ğ, İ...) çizemez.
        /// </summary>
        public Bitmap Ciz(Mat renkliKare, IReadOnlyList<AlgilananYuz> yuzler)
        {
            Bitmap bmp = BitmapConverter.ToBitmap(renkliKare);
            using Graphics g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var yazi = new Font("Segoe UI", Math.Max(11f, bmp.Width / 55f), FontStyle.Bold);

            foreach (AlgilananYuz yuz in yuzler)
            {
                Color renk = !yuz.TanimaYapildi ? Color.DeepSkyBlue : yuz.Taninan ? Color.LimeGreen : Color.Orange;
                using var kalem = new Pen(renk, 3f);
                g.DrawRectangle(kalem, yuz.Konum.X, yuz.Konum.Y, yuz.Konum.Width, yuz.Konum.Height);

                string metin = yuz.ToString();
                SizeF olcu = g.MeasureString(metin, yazi);
                float x = yuz.Konum.X;
                float y = Math.Max(0, yuz.Konum.Y - olcu.Height - 2);
                using var arka = new SolidBrush(renk);
                g.FillRectangle(arka, x, y, olcu.Width + 6, olcu.Height);
                g.DrawString(metin, yazi, Brushes.Black, x + 3, y);
            }
            return bmp;
        }

        /// <summary>En büyük yüzü örnek/eğitim için hazırlar (100x100, gri). Yüz yoksa null.</summary>
        public Mat? EnBuyukYuzuHazirla(Mat renkliKare, IReadOnlyList<AlgilananYuz> yuzler)
        {
            if (yuzler.Count == 0)
            {
                return null;
            }
            using var gri = new Mat();
            Cv2.CvtColor(renkliKare, gri, ColorConversionCodes.BGR2GRAY);
            AlgilananYuz enBuyuk = yuzler.OrderByDescending(y => y.Konum.Width * y.Konum.Height).First();
            return YuzAlgilayici.YuzuHazirla(gri, enBuyuk.Konum);
        }
    }
}
