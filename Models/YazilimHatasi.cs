namespace BugTaskTracker.Models
{
    public class YazilimHatasi : Gorev
    {
        public string HataSeviyesi { get; set; } 
        public string HataOrtamiOlusanEkran { get; set; }

        public YazilimHatasi(int id, string baslik, string aciklama, string atananKisi,
                              int tamamlanmaYuzdesi, string hataSeviyesi, string hataOrtami)
            : base(id, baslik, aciklama, atananKisi, tamamlanmaYuzdesi)
        {
            this.HataSeviyesi = hataSeviyesi;
            this.HataOrtamiOlusanEkran = hataOrtami;
        }
        public override string GorevOzetiYazdir()
        {
            return $"[HATA] #{Id} - {Baslik} | Seviye: {HataSeviyesi} | " +
                   $"Ortam: {HataOrtamiOlusanEkran} | Tamamlanma: %{TamamlanmaYuzdesi} | " +
                   $"Sorumlu: {AtananKisi}";
        }
    }
}
