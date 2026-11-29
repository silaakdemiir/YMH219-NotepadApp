using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;

namespace NotepadApp
{
    public class NotDeposu
    {
        private string dosyaYolu;

        public NotDeposu()
        {
            // dosyayi AppData klasorune kaydediyoruz
            string klasor = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "NotepadApp");

            if (!Directory.Exists(klasor))
            {
                Directory.CreateDirectory(klasor);
            }

            dosyaYolu = Path.Combine(klasor, "notlar.json");
        }

        // dosyadan notlari okur
        public List<Not> Yukle()
        {
            List<Not> notlar = new List<Not>();

            // dosya yoksa (ilk acilis) bos liste donuyoruz
            if (!File.Exists(dosyaYolu))
            {
                return notlar;
            }

            try
            {
                string json = File.ReadAllText(dosyaYolu);
                notlar = JsonSerializer.Deserialize<List<Not>>(json);

                if (notlar == null)
                {
                    notlar = new List<Not>();
                }
            }
            catch (JsonException)
            {
                // dosya bozuksa program cokmesin
                MessageBox.Show("Not dosyasi bozuk, bos liste ile baslaniyor.");
                notlar = new List<Not>();
            }
            catch (IOException ex)
            {
                MessageBox.Show("Dosya okunamadi: " + ex.Message);
                notlar = new List<Not>();
            }

            return notlar;
        }
        public void Kaydet(List<Not> notlar)
        {
            try
            {
                JsonSerializerOptions secenekler = new JsonSerializerOptions();
                secenekler.WriteIndented = true;

                string json = JsonSerializer.Serialize(notlar, secenekler);
                File.WriteAllText(dosyaYolu, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kaydedilemedi: " + ex.Message);
            }
        }
    }
}