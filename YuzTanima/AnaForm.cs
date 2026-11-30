using OpenCvSharp;
using YuzTanima.Models;
using YuzTanima.Services;

namespace YuzTanima
{
    /// <summary>
    /// Ana pencere: kamera görüntüsünü veya seçilen bir resmi gösterir, yüzleri dikdörtgenle işaretler
    /// ve (model eğitilmişse) kim olduğunu yazar. Ağır işi servisler yapar: KameraServisi (kamera),
    /// YuzAlgilayici (yüz bulma), YuzTanimaServisi (tanıma), YuzIsleyici (hepsini birleştirip çizme).
    /// </summary>
    public partial class AnaForm : Form
    {
        // Büyük fotoğraflar ekranda ve işlemede yavaşlatmasın diye bu boyuta küçültülür.
        private const int EnFazlaGenislik = 960;
        private const int EnFazlaYukseklik = 720;

        private readonly KameraServisi _kamera = new();
        private readonly YuzTanimaServisi _tanima = new(YuzTanimaServisi.VarsayilanKlasor());
        private YuzAlgilayici? _algilayici;
        private YuzIsleyici? _isleyici;

        // Ekranda şu an gösterilen karenin kopyası ve içindeki yüzler (örnek eklemek / kaydetmek için).
        private Mat? _guncelKare;
        private List<AlgilananYuz> _guncelYuzler = new();
        private string _sonListeOzeti = "";

        public AnaForm()
        {
            InitializeComponent();

            ornekPaneli.Baslat(_tanima, SonYuzuHazirla);
            ornekPaneli.ModelDegisti += (_, _) =>
            {
                DurumYaz(_tanima.EgitimOzeti);
                MevcutKareyiYenidenIsle();    // etiketler yeni modele göre güncellensin
            };
        }

        private void AnaForm_Load(object sender, EventArgs e)
        {
            try
            {
                string modelYolu = Path.Combine(AppContext.BaseDirectory, "Veri", "haarcascade_frontalface_default.xml");
                _algilayici = new YuzAlgilayici(modelYolu);
                _isleyici = new YuzIsleyici(_algilayici, _tanima);
                DurumYaz("Hazır. Kamerayı başlatın veya bir görüntü seçin.");
            }
            catch (YuzHatasi ex)
            {
                // Model dosyası yok / bozuk: uygulama kapanmaz, kullanıcı bilgilendirilir ve yüz işlemleri kapatılır.
                MessageBox.Show(ex.Message, "Model dosyası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnKameraBaslat.Enabled = false;
                btnGoruntuSec.Enabled = false;
                DurumYaz("Yüz algılama modeli yüklenemedi.");
            }
            BosEkraniGoster();
            OncekiOrnekleriYukle();
        }

        /// <summary>
        /// Önceki oturumlardan en az iki kişiye ait örnek kalmışsa modeli açılışta otomatik eğitir;
        /// böylece her açılışta "Modeli Eğit"e basmak gerekmez. Başarısız olursa sessizce geçilir.
        /// </summary>
        private void OncekiOrnekleriYukle()
        {
            try
            {
                if (_tanima.Kisiler().Count(k => k.OrnekSayisi > 0) >= 2)
                {
                    _tanima.Egit();
                    ornekPaneli.Yenile();
                    DurumYaz($"Önceki örneklerle model eğitildi. {_tanima.EgitimOzeti}");
                }
            }
            catch (YuzHatasi)
            {
                // Bozuk örnek vb.: kullanıcı isterse "Modeli Eğit" ile yeniden dener ve hata mesajını görür.
            }
        }

        private void AnaForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            zamanlayici.Stop();
            _kamera.Dispose();
            _tanima.Dispose();
            _algilayici?.Dispose();
            _guncelKare?.Dispose();
        }

        // ---------------------------------------------------------------
        // Kamera
        // ---------------------------------------------------------------

        private void btnKameraBaslat_Click(object sender, EventArgs e)
        {
            try
            {
                _kamera.Baslat();
            }
            catch (YuzHatasi ex)
            {
                MessageBox.Show(ex.Message, "Kamera", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DurumYaz("Kamera açılamadı.");
                return;
            }
            zamanlayici.Start();
            KameraButonlariniAyarla();
        }

        private void btnKameraDurdur_Click(object sender, EventArgs e)
        {
            KameraDurdur();
            DurumYaz("Kamera durduruldu.");
        }

        private void KameraDurdur()
        {
            zamanlayici.Stop();
            _kamera.Durdur();
            KameraButonlariniAyarla();
        }

        private void KameraButonlariniAyarla()
        {
            btnKameraBaslat.Enabled = !_kamera.Acik && _isleyici != null;
            btnKameraDurdur.Enabled = _kamera.Acik;
        }

        /// <summary>Her 50 ms'de bir: kameradan kare al, yüzleri işle, ekranda göster.</summary>
        private void zamanlayici_Tick(object sender, EventArgs e)
        {
            using Mat? kare = _kamera.KareAl();
            if (kare == null)
            {
                KameraDurdur();
                MessageBox.Show("Kameradan görüntü alınamıyor. Kamera bağlantısı kopmuş veya başka bir program " +
                                "tarafından kullanılıyor olabilir.", "Kamera", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DurumYaz("Kameradan görüntü alınamadı.");
                return;
            }
            KareyiIsle(kare);
        }

        // ---------------------------------------------------------------
        // Görüntü dosyası
        // ---------------------------------------------------------------

        private void btnGoruntuSec_Click(object sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog
            {
                Title = "Yüz içeren bir görüntü seçin",
                Filter = "Görüntü dosyaları (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp"
            };
            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            KameraDurdur();
            try
            {
                using Mat resim = GoruntuOku(dialog.FileName);
                KareyiIsle(resim);
                if (_guncelYuzler.Count == 0)
                {
                    DurumYaz("Görüntüde yüz bulunamadı.");
                }
            }
            catch (YuzHatasi ex)
            {
                MessageBox.Show(ex.Message, "Görüntü", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DurumYaz("Görüntü açılamadı.");
            }
        }

        /// <summary>Dosyayı okur (Türkçe karakterli yollar için baytlardan çözerek) ve gerekirse küçültür.</summary>
        private static Mat GoruntuOku(string dosyaYolu)
        {
            Mat resim;
            try
            {
                resim = Cv2.ImDecode(File.ReadAllBytes(dosyaYolu), ImreadModes.Color);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                throw new YuzHatasi($"Dosya okunamadı: {ex.Message}", ex);
            }

            if (resim.Empty())
            {
                resim.Dispose();
                throw new YuzHatasi("Seçilen dosya geçerli bir görüntü değil.");
            }

            double oran = Math.Min(1.0, Math.Min((double)EnFazlaGenislik / resim.Width, (double)EnFazlaYukseklik / resim.Height));
            if (oran < 1.0)
            {
                Cv2.Resize(resim, resim, new OpenCvSharp.Size((int)(resim.Width * oran), (int)(resim.Height * oran)));
            }
            return resim;
        }

        // ---------------------------------------------------------------
        // Yüzleri kaydet
        // ---------------------------------------------------------------

        private void btnYuzleriKaydet_Click(object sender, EventArgs e)
        {
            if (_guncelKare == null || _guncelYuzler.Count == 0)
            {
                MessageBox.Show("Kaydedilecek yüz yok. Önce kamerayı başlatın veya yüz içeren bir görüntü seçin.",
                    "Yüzleri kaydet", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                Directory.CreateDirectory(_tanima.AlgilananKlasoru);
                string damga = DateTime.Now.ToString("yyyyMMdd-HHmmss");
                for (int i = 0; i < _guncelYuzler.Count; i++)
                {
                    Rect guvenli = _guncelYuzler[i].Konum.Intersect(new Rect(0, 0, _guncelKare.Width, _guncelKare.Height));
                    using var kirpilmis = new Mat(_guncelKare, guvenli);
                    Cv2.ImEncode(".png", kirpilmis, out byte[] veri);
                    File.WriteAllBytes(Path.Combine(_tanima.AlgilananKlasoru, $"yuz-{damga}-{i + 1}.png"), veri);
                }
                DurumYaz($"{_guncelYuzler.Count} yüz \"algilanan\" klasörüne kaydedildi.");
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show($"Yüzler kaydedilemedi:\n{ex.Message}", "Yüzleri kaydet", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------------------------------------------------------------
        // Kare işleme ve ekran
        // ---------------------------------------------------------------

        /// <summary>Kareyi işler (yüz bul, tanı, çiz), ekranda gösterir ve örnek/kaydetme için kopyasını saklar.</summary>
        private void KareyiIsle(Mat kare)
        {
            if (_isleyici == null) return;

            List<AlgilananYuz> yuzler = _isleyici.Isle(kare);
            Bitmap yeni = _isleyici.Ciz(kare, yuzler);

            Image? eski = pbGoruntu.Image;
            pbGoruntu.Image = yeni;
            eski?.Dispose();

            Mat kopya = kare.Clone();
            _guncelKare?.Dispose();         // kare _guncelKare ile aynı nesne olsa bile işimiz bitti
            _guncelKare = kopya;
            _guncelYuzler = yuzler;

            ListeyiGuncelle(yuzler);
            lblDurum.Text = $"{(_kamera.Acik ? "Kamera açık" : "Görüntü")}  ·  {yuzler.Count} yüz algılandı" +
                            (_tanima.Egitildi ? "  ·  tanıma açık" : "");
        }

        /// <summary>Model eğitilince veya eşik değişince, durağan kareyi yeni ayarlarla yeniden işler.</summary>
        private void MevcutKareyiYenidenIsle()
        {
            if (_guncelKare != null && !_kamera.Acik)
            {
                KareyiIsle(_guncelKare);
            }
        }

        /// <summary>Örnek eklemek için karedeki en büyük yüzü hazırlar (ornekPaneli bunu çağırır).</summary>
        private Mat? SonYuzuHazirla()
        {
            return _guncelKare != null && _isleyici != null
                ? _isleyici.EnBuyukYuzuHazirla(_guncelKare, _guncelYuzler)
                : null;
        }

        private void ListeyiGuncelle(IReadOnlyList<AlgilananYuz> yuzler)
        {
            // Her karede liste yenilenirse titrer; yalnızca içerik değiştiyse yenile.
            string ozet = string.Join("|", yuzler.Select(y => y.ToString()));
            if (ozet == _sonListeOzeti)
            {
                return;
            }
            _sonListeOzeti = ozet;

            lvYuzler.BeginUpdate();
            lvYuzler.Items.Clear();
            for (int i = 0; i < yuzler.Count; i++)
            {
                var satir = new ListViewItem((i + 1).ToString());
                satir.SubItems.Add(yuzler[i].Ad);
                satir.SubItems.Add(yuzler[i].GuvenYazisi);
                satir.SubItems.Add(yuzler[i].MesafeYazisi);
                lvYuzler.Items.Add(satir);
            }
            lvYuzler.EndUpdate();
        }

        private void BosEkraniGoster()
        {
            var bmp = new Bitmap(640, 480);
            using (Graphics g = Graphics.FromImage(bmp))
            using (var yazi = new Font("Segoe UI", 16F))
            {
                g.Clear(Color.FromArgb(32, 34, 40));
                const string metin = "Kamerayı başlatın veya bir görüntü seçin";
                SizeF olcu = g.MeasureString(metin, yazi);
                g.DrawString(metin, yazi, Brushes.Gainsboro, (bmp.Width - olcu.Width) / 2, (bmp.Height - olcu.Height) / 2);
            }
            pbGoruntu.Image = bmp;
        }

        private void DurumYaz(string mesaj)
        {
            lblDurum.Text = mesaj;
        }
    }
}
