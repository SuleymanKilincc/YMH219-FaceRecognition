namespace YuzTanima.Services
{
    /// <summary>
    /// Kullanıcıya olduğu gibi gösterilebilecek hata (kamera açılamadı, model dosyası yok gibi).
    /// Servisler teknik OpenCV/IO hatalarını yakalayıp bunu fırlatır; form yalnızca bunu yakalar.
    /// </summary>
    public class YuzHatasi : Exception
    {
        public YuzHatasi(string mesaj, Exception? icHata = null) : base(mesaj, icHata)
        {
        }
    }
}
