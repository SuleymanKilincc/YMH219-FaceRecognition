using OpenCvSharp;

namespace YuzTanima.Models
{
    /// <summary>
    /// Bir karede bulunan tek bir yüz: nerede olduğu ve (model eğitilmişse) kim olduğu tahmini.
    /// </summary>
    public class AlgilananYuz
    {
        /// <summary>Yüzün görüntüdeki dikdörtgeni.</summary>
        public Rect Konum { get; }

        /// <summary>Tahmin edilen kişi etiketi; model eğitilmemişse null.</summary>
        public string? Etiket { get; }

        /// <summary>LBPH uzaklığı: küçük = örneğe benziyor, büyük = benzemiyor (0 ideal).</summary>
        public double Mesafe { get; }

        /// <summary>Uzaklık eşiğin altında kaldıysa tahmin kabul edilir, değilse "Bilinmiyor".</summary>
        public bool Taninan { get; }

        /// <summary>Yalnızca algılama (henüz tanıma modeli yok).</summary>
        public AlgilananYuz(Rect konum)
        {
            Konum = konum;
        }

        /// <summary>Algılama + tanıma sonucu.</summary>
        public AlgilananYuz(Rect konum, string etiket, double mesafe, bool taninan)
        {
            Konum = konum;
            Etiket = etiket;
            Mesafe = mesafe;
            Taninan = taninan;
        }

        public bool TanimaYapildi => Etiket != null;

        /// <summary>Uzaklığı 0-100 arası bir güven yüzdesine çevirir (uzaklık küçüldükçe güven artar).</summary>
        public double Guven => Math.Clamp(100 - Mesafe, 0, 100);

        public string GuvenYazisi => TanimaYapildi ? $"%{Guven:0}" : "-";

        /// <summary>Ham LBPH uzaklığı (küçük = benzer). Güven yüzdesinin nasıl çıktığını göstermek için listede yer alır.</summary>
        public string MesafeYazisi => TanimaYapildi ? $"{Mesafe:0}" : "-";

        /// <summary>Görüntünün üzerine ve listeye yazılan ad.</summary>
        public string Ad => !TanimaYapildi ? "Yüz" : Taninan ? Etiket! : "Bilinmiyor";

        public override string ToString() => TanimaYapildi ? $"{Ad} ({GuvenYazisi})" : Ad;
    }
}
