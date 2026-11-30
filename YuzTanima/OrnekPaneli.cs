using System.Diagnostics;
using OpenCvSharp;
using YuzTanima.Models;
using YuzTanima.Services;

namespace YuzTanima
{
    /// <summary>
    /// "Kişi ekle ve modeli eğit" bölümü (basit eğitim/veri ekleme ekranı): kişi adı yazılır, karedeki yüz
    /// örnek olarak kaydedilir, yeterli örnek olunca model eğitilir. Panel kamerayı bilmez; yüzü ana formdan
    /// bir işlev (yuzKaynagi) aracılığıyla ister. Asıl işi YuzTanimaServisi yapar.
    /// </summary>
    public partial class OrnekPaneli : UserControl
    {
        private const int OtomatikOrnekSayisi = 10;
        private const int OtomatikEnFazlaDeneme = 40;

        private YuzTanimaServisi? _servis;
        private Func<Mat?>? _yuzKaynagi;

        private int _kalanOrnek;
        private int _kalanDeneme;
        private bool _ornekDegisti;      // modeli eğittikten sonra örnek eklendi/silindi mi?

        /// <summary>Model eğitildi veya sıfırlandı (ana form görüntüyü yeniden işlesin diye).</summary>
        public event EventHandler? ModelDegisti;

        public OrnekPaneli()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Paneli servise ve yüz kaynağına bağlar. yuzKaynagi, ana formdaki karenin en büyük yüzünü
        /// hazırlanmış (100x100, gri) bir Mat olarak verir; yüz yoksa null döner.
        /// </summary>
        public void Baslat(YuzTanimaServisi servis, Func<Mat?> yuzKaynagi)
        {
            _servis = servis;
            _yuzKaynagi = yuzKaynagi;
            tbEsik.Value = (int)Math.Clamp(servis.EsikMesafe, tbEsik.Minimum, tbEsik.Maximum);
            EsikEtiketiniGuncelle();
            KisileriYenile();
            ModelEtiketiniGuncelle();
        }

        /// <summary>Listeyi ve model durumunu servisin güncel haline göre yeniler (ör. açılışta otomatik eğitimden sonra).</summary>
        public void Yenile()
        {
            _ornekDegisti = false;
            KisileriYenile();
            ModelEtiketiniGuncelle();
        }

        // ---------------------------------------------------------------
        // Örnek ekleme
        // ---------------------------------------------------------------

        private void btnOrnekEkle_Click(object sender, EventArgs e)
        {
            if (TekOrnekEkle(sessiz: false))
            {
                ModelEtiketiniGuncelle();
            }
        }

        /// <summary>Yüz karesi gelene kadar ~16 saniye boyunca, 0,4 saniyede bir, toplam 10 örnek toplar.</summary>
        private void btnOtomatikOrnek_Click(object sender, EventArgs e)
        {
            if (AdKontrolu() == null)
            {
                return;
            }
            _kalanOrnek = OtomatikOrnekSayisi;
            _kalanDeneme = OtomatikEnFazlaDeneme;
            OtomatikButonlariAyarla(calisiyor: true);
            tmrOtomatik.Start();
        }

        private void tmrOtomatik_Tick(object sender, EventArgs e)
        {
            _kalanDeneme--;
            if (TekOrnekEkle(sessiz: true))
            {
                _kalanOrnek--;
            }

            if (_kalanOrnek <= 0 || _kalanDeneme <= 0)
            {
                tmrOtomatik.Stop();
                OtomatikButonlariAyarla(calisiyor: false);
                int eklenen = OtomatikOrnekSayisi - _kalanOrnek;
                ModelEtiketiniGuncelle();
                MessageBox.Show(
                    eklenen == OtomatikOrnekSayisi
                        ? $"{eklenen} örnek eklendi."
                        : $"{eklenen} örnek eklenebildi. Yüzünüzün kamerada net göründüğünden emin olun.",
                    "Örnek ekleme", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void OtomatikButonlariAyarla(bool calisiyor)
        {
            btnOtomatikOrnek.Enabled = !calisiyor;
            btnOrnekEkle.Enabled = !calisiyor;
            btnEgit.Enabled = !calisiyor;
            btnKisiSil.Enabled = !calisiyor;
            txtKisi.Enabled = !calisiyor;
        }

        /// <summary>Kişi adı geçerliyse düzenlenmiş halini döner; değilse uyarır ve null döner.</summary>
        private string? AdKontrolu()
        {
            string? ad = YuzTanimaServisi.AdiDuzenle(txtKisi.Text);
            if (ad == null)
            {
                MessageBox.Show("Önce bir kişi adı (etiket) yazın.", "Örnek ekleme",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtKisi.Focus();
            }
            return ad;
        }

        private bool TekOrnekEkle(bool sessiz)
        {
            if (_servis == null || _yuzKaynagi == null)
            {
                return false;
            }
            string? ad = sessiz ? YuzTanimaServisi.AdiDuzenle(txtKisi.Text) : AdKontrolu();
            if (ad == null)
            {
                return false;
            }

            using Mat? yuz = _yuzKaynagi();
            if (yuz == null)
            {
                if (!sessiz)
                {
                    MessageBox.Show("Karede yüz bulunamadı.\nKamerayı başlatıp yüzünüzü kameraya çevirin " +
                                    "veya yüz içeren bir görüntü seçin.", "Örnek ekleme",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                return false;
            }

            try
            {
                _servis.OrnekEkle(ad, yuz);
            }
            catch (YuzHatasi ex)
            {
                MessageBox.Show(ex.Message, "Örnek ekleme", MessageBoxButtons.OK, MessageBoxIcon.Error);
                tmrOtomatik.Stop();
                OtomatikButonlariAyarla(calisiyor: false);
                return false;
            }

            _ornekDegisti = true;
            KisileriYenile();
            return true;
        }

        // ---------------------------------------------------------------
        // Eğitim ve veri yönetimi
        // ---------------------------------------------------------------

        private void btnEgit_Click(object sender, EventArgs e)
        {
            if (_servis == null) return;
            try
            {
                _servis.Egit();
                _ornekDegisti = false;
                ModelEtiketiniGuncelle();
                ModelDegisti?.Invoke(this, EventArgs.Empty);
            }
            catch (YuzHatasi ex)
            {
                MessageBox.Show(ex.Message, "Model eğitimi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnKisiSil_Click(object sender, EventArgs e)
        {
            if (_servis == null || lvKisiler.SelectedItems.Count == 0)
            {
                MessageBox.Show("Silmek için listeden bir kişi seçin.", "Kişiyi sil",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string ad = lvKisiler.SelectedItems[0].Text;
            DialogResult cevap = MessageBox.Show($"\"{ad}\" kişisinin tüm örnekleri silinsin mi?\nBu işlem geri alınamaz.",
                "Kişiyi sil", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (cevap != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _servis.KisiSil(ad);
                _ornekDegisti = false;
                KisileriYenile();
                ModelEtiketiniGuncelle();
                ModelDegisti?.Invoke(this, EventArgs.Empty);
            }
            catch (YuzHatasi ex)
            {
                MessageBox.Show(ex.Message, "Kişiyi sil", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnVeriKlasoru_Click(object sender, EventArgs e)
        {
            if (_servis == null) return;
            try
            {
                Directory.CreateDirectory(_servis.OrnekKlasoru);
                Process.Start(new ProcessStartInfo("explorer.exe", $"\"{_servis.OrnekKlasoru}\"") { UseShellExecute = true });
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.ComponentModel.Win32Exception)
            {
                MessageBox.Show($"Klasör açılamadı: {ex.Message}", "Klasör", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void tbEsik_ValueChanged(object sender, EventArgs e)
        {
            if (_servis != null)
            {
                _servis.EsikMesafe = tbEsik.Value;
            }
            EsikEtiketiniGuncelle();
            ModelDegisti?.Invoke(this, EventArgs.Empty);    // eşik değişince etiketler yeniden hesaplansın
        }

        // ---------------------------------------------------------------
        // Ekran güncelleme
        // ---------------------------------------------------------------

        private void KisileriYenile()
        {
            if (_servis == null) return;

            lvKisiler.BeginUpdate();
            lvKisiler.Items.Clear();
            foreach (KisiBilgisi kisi in _servis.Kisiler())
            {
                var satir = new ListViewItem(kisi.Ad);
                satir.SubItems.Add(kisi.OrnekSayisi.ToString());
                lvKisiler.Items.Add(satir);
            }
            lvKisiler.EndUpdate();
        }

        private void ModelEtiketiniGuncelle()
        {
            if (_servis == null) return;

            if (!_servis.Egitildi)
            {
                lblModel.Text = _servis.EgitimOzeti;
                lblModel.ForeColor = SystemColors.GrayText;
            }
            else if (_ornekDegisti)
            {
                lblModel.Text = $"{_servis.EgitimOzeti} (yeni örnekler için tekrar eğitin)";
                lblModel.ForeColor = Color.DarkOrange;
            }
            else
            {
                lblModel.Text = _servis.EgitimOzeti;
                lblModel.ForeColor = Color.SeaGreen;
            }
        }

        private void EsikEtiketiniGuncelle()
        {
            lblEsik.Text = $"Tanıma eşiği (uzaklık): {tbEsik.Value}   (küçük = daha sıkı)";
        }
    }
}
