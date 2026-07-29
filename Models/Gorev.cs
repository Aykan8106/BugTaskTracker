using System;

namespace BugTaskTracker.Models
{
    public abstract class Gorev
    {
        public int Id { get; set; }
        public string Baslik { get; set; }
        public string Aciklama { get; set; }
        public string AtananKisi { get; set; }
        public DateTime OlusturmaTarihi { get; set; }


        private int _tamamlanmaYuzdesi;
        public int TamamlanmaYuzdesi
        {
            get { return _tamamlanmaYuzdesi; }
            set
            {
                if (value < 0)
                    _tamamlanmaYuzdesi = 0;      
                else if (value > 100)
                    _tamamlanmaYuzdesi = 100;    
                else
                    _tamamlanmaYuzdesi = value;
            }
        }

        
        protected Gorev(int id, string baslik, string aciklama, string atananKisi, int tamamlanmaYuzdesi)
        {
            this.Id = id;
            this.Baslik = baslik;
            this.Aciklama = aciklama;
            this.AtananKisi = atananKisi;
            this.OlusturmaTarihi = DateTime.Now;
            this.TamamlanmaYuzdesi = tamamlanmaYuzdesi;
        }
          public abstract string GorevOzetiYazdir();
    }
}
