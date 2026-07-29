namespace BugTaskTracker.Models
{
    public class YeniOzellik : Gorev
    {
        public string IlgiliModul { get; set; }   
        public int TahminiSureGun { get; set; }  

        public YeniOzellik(int id, string baslik, string aciklama, string atananKisi,
                            int tamamlanmaYuzdesi, string ilgiliModul, int tahminiSureGun)
            : base(id, baslik, aciklama, atananKisi, tamamlanmaYuzdesi)
        {
            this.IlgiliModul = ilgiliModul;
            this.TahminiSureGun = tahminiSureGun;
        }


        public override string GorevOzetiYazdir()
        {
            return $"[ÖZELLİK] #{Id} - {Baslik} | Modül: {IlgiliModul} | " +
                   $"Tahmini Süre: {TahminiSureGun} gün | Tamamlanma: %{TamamlanmaYuzdesi} | " +
                   $"Sorumlu: {AtananKisi}";
        }
    }
}
