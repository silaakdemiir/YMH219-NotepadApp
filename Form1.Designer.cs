namespace NotepadApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lstNotlar = new ListBox();
            txtBaslik = new TextBox();
            rtbIcerik = new RichTextBox();
            btnYeni = new Button();
            btnKaydet = new Button();
            btnSil = new Button();
            btnDisaAktar = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            SuspendLayout();
            // 
            // lstNotlar
            // 
            lstNotlar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            lstNotlar.FormattingEnabled = true;
            lstNotlar.Location = new Point(41, 88);
            lstNotlar.Name = "lstNotlar";
            lstNotlar.Size = new Size(310, 244);
            lstNotlar.TabIndex = 0;
            lstNotlar.SelectedIndexChanged += lstNotlar_SelectedIndexChanged;
            // 
            // txtBaslik
            // 
            txtBaslik.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtBaslik.Location = new Point(218, 12);
            txtBaslik.Name = "txtBaslik";
            txtBaslik.Size = new Size(316, 27);
            txtBaslik.TabIndex = 1;
            // 
            // rtbIcerik
            // 
            rtbIcerik.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            rtbIcerik.Location = new Point(408, 89);
            rtbIcerik.Name = "rtbIcerik";
            rtbIcerik.Size = new Size(316, 243);
            rtbIcerik.TabIndex = 2;
            rtbIcerik.Text = "";
            // 
            // btnYeni
            // 
            btnYeni.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnYeni.Location = new Point(41, 362);
            btnYeni.Name = "btnYeni";
            btnYeni.Size = new Size(94, 29);
            btnYeni.TabIndex = 3;
            btnYeni.Text = "Yeni";
            btnYeni.UseVisualStyleBackColor = true;
            btnYeni.Click += btnYeni_Click;
            // 
            // btnKaydet
            // 
            btnKaydet.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnKaydet.Location = new Point(234, 362);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(94, 29);
            btnKaydet.TabIndex = 4;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnSil
            // 
            btnSil.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnSil.Location = new Point(435, 362);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(94, 29);
            btnSil.TabIndex = 5;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            // 
            // btnDisaAktar
            // 
            btnDisaAktar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnDisaAktar.Location = new Point(630, 362);
            btnDisaAktar.Name = "btnDisaAktar";
            btnDisaAktar.Size = new Size(94, 29);
            btnDisaAktar.TabIndex = 6;
            btnDisaAktar.Text = "Dışa Aktar";
            btnDisaAktar.UseVisualStyleBackColor = true;
            btnDisaAktar.Click += btnDisaAktar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(147, 15);
            label1.Name = "label1";
            label1.Size = new Size(54, 20);
            label1.TabIndex = 7;
            label1.Text = "Başlık :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(516, 54);
            label2.Name = "label2";
            label2.Size = new Size(51, 20);
            label2.TabIndex = 8;
            label2.Text = "İçerik :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(144, 55);
            label3.Name = "label3";
            label3.Size = new Size(75, 20);
            label3.TabIndex = 9;
            label3.Text = "Notlarım :";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnDisaAktar);
            Controls.Add(btnSil);
            Controls.Add(btnKaydet);
            Controls.Add(btnYeni);
            Controls.Add(rtbIcerik);
            Controls.Add(txtBaslik);
            Controls.Add(lstNotlar);
            Name = "Form1";
            Text = "Not Defteri";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox lstNotlar;
        private TextBox txtBaslik;
        private RichTextBox rtbIcerik;
        private Button btnYeni;
        private Button btnKaydet;
        private Button btnSil;
        private Button btnDisaAktar;
        private Label label1;
        private Label label2;
        private Label label3;
    }
}
