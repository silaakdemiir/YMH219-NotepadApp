using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace NotepadApp
{
    public partial class Form1 : Form
    {
        NotDeposu depo = new NotDeposu();
        List<Not> notlar = new List<Not>();
        Not seciliNot = null;

        public Form1()
        {
            InitializeComponent();

            notlar = depo.Yukle();
            ListeyiYenile();
        }

        private void ListeyiYenile()
        {
            lstNotlar.Items.Clear();
            foreach (Not n in notlar)
            {
                lstNotlar.Items.Add(n);
            }
        }

        // kutulari bosaltir
        private void Temizle()
        {
            seciliNot = null;
            txtBaslik.Clear();
            rtbIcerik.Clear();
            lstNotlar.ClearSelected();
        }

        // listeden bir not secilince kutulara doldur
        private void lstNotlar_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstNotlar.SelectedItem != null)
            {
                seciliNot = (Not)lstNotlar.SelectedItem;
                txtBaslik.Text = seciliNot.Baslik;
                rtbIcerik.Text = seciliNot.Icerik;
            }
        }

        private void btnYeni_Click(object sender, EventArgs e)
        {
            Temizle();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            // baslik bos olmasin
            if (txtBaslik.Text.Trim() == "")
            {
                MessageBox.Show("Baslik bos olamaz.");
                return;
            }

            if (seciliNot == null)
            {
                // yeni not ekle
                Not yeniNot = new Not();
                yeniNot.Baslik = txtBaslik.Text.Trim();
                yeniNot.Icerik = rtbIcerik.Text;
                notlar.Add(yeniNot);
            }
            else
            {
                // var olan notu duzenle
                seciliNot.Baslik = txtBaslik.Text.Trim();
                seciliNot.Icerik = rtbIcerik.Text;
                seciliNot.DuzenlemeTarihi = DateTime.Now;
            }

            depo.Kaydet(notlar);
            ListeyiYenile();
            Temizle();
            MessageBox.Show("Not kaydedildi.");
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (seciliNot == null)
            {
                MessageBox.Show("Once bir not secin.");
                return;
            }

            DialogResult cevap = MessageBox.Show("Not silinsin mi?", "Onay", MessageBoxButtons.YesNo);
            if (cevap == DialogResult.Yes)
            {
                notlar.Remove(seciliNot);
                depo.Kaydet(notlar);
                ListeyiYenile();
                Temizle();
            }
        }

        private void btnDisaAktar_Click(object sender, EventArgs e)
        {
            if (seciliNot == null)
            {
                MessageBox.Show("Once bir not secin.");
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Metin Dosyasi|*.txt";
            sfd.FileName = seciliNot.Baslik;

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string metin = seciliNot.Baslik + "\r\n" +
                                   seciliNot.DuzenlemeTarihi.ToString("dd.MM.yyyy HH:mm") + "\r\n\r\n" +
                                   seciliNot.Icerik;

                    File.WriteAllText(sfd.FileName, metin);
                    MessageBox.Show("Disa aktarildi.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message);
                }
            }
        }

        private void checkedListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}