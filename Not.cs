using System;

namespace NotepadApp
{
    public class Not
    {
        public string Baslik { get; set; }
        public string Icerik { get; set; }
        public DateTime OlusturmaTarihi { get; set; }
        public DateTime DuzenlemeTarihi { get; set; }

        public Not()
        {
            // yeni not olusunca tarihleri simdiki zaman yapiyoruz
            OlusturmaTarihi = DateTime.Now;
            DuzenlemeTarihi = DateTime.Now;
        }
        public override string ToString()
        {
            return Baslik + " (" + DuzenlemeTarihi.ToString("dd.MM.yyyy HH:mm") + ")";
        }
    }
}