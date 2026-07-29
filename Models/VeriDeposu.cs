using System.Collections.Generic;

namespace BugTaskTracker.Models
{
    public static class VeriDeposu
    {
        public static List<Gorev> Gorevler = new List<Gorev>
        {
            new YazilimHatasi(1, "Giriş ekranında şifre kontrolü çalışmıyor",
                "Kullanıcı yanlış şifre girse dahi sisteme giriş yapabiliyor.",
                "Mehtap Turan", 40, "Kritik", "Giriş Ekranı"),

            new YazilimHatasi(2, "Rapor sayfası tarih filtresi hatalı",
                "Tarih aralığı seçilse dahi tüm kayıtlar listeleniyor.",
                "Elif Deniz", 70, "Orta", "Raporlama Modülü"),

            new YeniOzellik(3, "Karanlık tema desteği",
                "Kullanıcıların arayüzü koyu renkte kullanabilmesi isteniyor.",
                "Furkan Sevindir", 20, "Arayüz", 5),

            new YeniOzellik(4, "Excel'e aktarma özelliği",
                "Görev listesinin Excel dosyası olarak indirilebilmesi isteniyor.",
                "Gökdeniz Kılıç", 0, "Raporlama Modülü", 3),
        };
    }
}
