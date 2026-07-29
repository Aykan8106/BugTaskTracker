using System.Linq;
using Microsoft.AspNetCore.Mvc;
using BugTaskTracker.Models;

namespace BugTaskTracker.Controllers
{
    public class GorevController : Controller
    {
      
  
        public IActionResult Index()
        {
            
            ViewBag.Departmanlar = new[] { "Yazılım Geliştirme", "Hukuk", "İnsan Kaynakları", "Pazarlama" };
            ViewBag.ToplamGorevSayisi = VeriDeposu.Gorevler.Count;

        
            return View(VeriDeposu.Gorevler);
        }

 
        [Route("Gorev/Detay/{id:int}")]
        public IActionResult Detay(int id)
        {
            var gorev = VeriDeposu.Gorevler.FirstOrDefault(g => g.Id == id);
            if (gorev == null)
                return NotFound();

            ViewData["Baslik"] = "Görev Detay Sayfası";

            return View(gorev);
        }

        [Route("Gorev/Ozet/{id:int}")]
        public ContentResult Ozet(int id)
        {
            var gorev = VeriDeposu.Gorevler.FirstOrDefault(g => g.Id == id);
            if (gorev == null)
                return Content("Görev bulunamadı.");

            return Content(gorev.GorevOzetiYazdir());
        }

        [Route("Gorev/ListeJson")]
        public JsonResult ListeJson()
        {
            var sonuc = VeriDeposu.Gorevler.Select(g => new
            {
                g.Id,
                g.Baslik,
                g.TamamlanmaYuzdesi,
                g.AtananKisi,
                Tur = g is YazilimHatasi ? "Hata" : "Özellik"
            });

            return Json(sonuc);
        }

        [HttpGet]
        [Route("Gorev/GecikmeHesapla")]
        public IActionResult GecikmeHesapla()
        {
            return View();
        }

        [HttpPost]
        [Route("Gorev/GecikmeHesapla")]
        public IActionResult GecikmeHesaplaSonuc(int planlananGun, int gecenGun)
        {
            int kalanGun = planlananGun - gecenGun;
            bool gecikmisMi = kalanGun < 0;

            ViewBag.PlanlananGun = planlananGun;
            ViewBag.GecenGun = gecenGun;
            ViewBag.KalanGun = kalanGun;
            ViewBag.Durum = gecikmisMi ? "Gecikmiş" : "Zamanında";

            return View("GecikmeSonuc");
        }
        
        [HttpGet]
        [Route("Gorev/YeniGorev")]
        public IActionResult YeniGorev()
        {
            return View();
        }

        [HttpPost]
        [Route("Gorev/YeniGorev")]
        public IActionResult YeniGorevKaydet(
            string tur,
            string baslik,
            string aciklama,
            string atananKisi,
            int tamamlanmaYuzdesi,
            string hataSeviyesi,
            string hataOrtami,
            string ilgiliModul,
            int tahminiSureGun)
        {
            int yeniId = VeriDeposu.Gorevler.Any()
                ? VeriDeposu.Gorevler.Max(g => g.Id) + 1
                : 1;

            Gorev yeniGorev;

            if (tur == "Hata")
            {
                yeniGorev = new YazilimHatasi(yeniId, baslik, aciklama, atananKisi,
                    tamamlanmaYuzdesi, hataSeviyesi, hataOrtami);
            }
            else
            {
                yeniGorev = new YeniOzellik(yeniId, baslik, aciklama, atananKisi,
                    tamamlanmaYuzdesi, ilgiliModul, tahminiSureGun);
            }

            VeriDeposu.Gorevler.Add(yeniGorev);

            return RedirectToAction("Index");
        }
    
        [HttpGet]
        [Route("Gorev/Sil/{id:int}")]
        public IActionResult Sil(int id)
        {
            var gorev = VeriDeposu.Gorevler.FirstOrDefault(g => g.Id == id);
            if (gorev != null)
            {
                VeriDeposu.Gorevler.Remove(gorev);
            }
            return RedirectToAction("Index");
        }

        [HttpGet]
        [Route("Gorev/Duzenle/{id:int}")]
        public IActionResult Duzenle(int id)
        {
            var gorev = VeriDeposu.Gorevler.FirstOrDefault(g => g.Id == id);
            if (gorev == null)
                return NotFound();

            return View(gorev);
        }

        [HttpPost]
        [Route("Gorev/Duzenle/{id:int}")]
        public IActionResult DuzenleKaydet(
            int id,
            string baslik,
            string aciklama,
            string atananKisi,
            int tamamlanmaYuzdesi,
            string hataSeviyesi,
            string hataOrtami,
            string ilgiliModul,
            int tahminiSureGun)
        {
            var gorev = VeriDeposu.Gorevler.FirstOrDefault(g => g.Id == id);
            if (gorev == null)
                return NotFound();

 
            gorev.Baslik = baslik;
            gorev.Aciklama = aciklama;
            gorev.AtananKisi = atananKisi;
            gorev.TamamlanmaYuzdesi = tamamlanmaYuzdesi;

           
            if (gorev is YazilimHatasi hata)
            {
                hata.HataSeviyesi = hataSeviyesi;
                hata.HataOrtamiOlusanEkran = hataOrtami;
            }
            else if (gorev is YeniOzellik ozellik)
            {
                ozellik.IlgiliModul = ilgiliModul;
                ozellik.TahminiSureGun = tahminiSureGun;
            }

            return RedirectToAction("Index");
        }
    }

    
}
