namespace YuzTanima
{
    partial class OrnekPaneli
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

        #region Component Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            lblBaslikOrnek = new Label();
            tlpKisi = new TableLayoutPanel();
            lblKisi = new Label();
            txtKisi = new TextBox();
            pnlOrnekButonlari = new FlowLayoutPanel();
            btnOrnekEkle = new Button();
            btnOtomatikOrnek = new Button();
            lblKisilerEtiket = new Label();
            lvKisiler = new ListView();
            colKisi = new ColumnHeader();
            colOrnek = new ColumnHeader();
            tlpEsik = new TableLayoutPanel();
            lblEsik = new Label();
            tbEsik = new TrackBar();
            lblModel = new Label();
            pnlEgitimButonlari = new FlowLayoutPanel();
            btnEgit = new Button();
            btnKisiSil = new Button();
            btnVeriKlasoru = new Button();
            tmrOtomatik = new System.Windows.Forms.Timer(components);
            tlpKisi.SuspendLayout();
            pnlOrnekButonlari.SuspendLayout();
            tlpEsik.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)tbEsik).BeginInit();
            pnlEgitimButonlari.SuspendLayout();
            SuspendLayout();
            //
            // lblBaslikOrnek
            //
            lblBaslikOrnek.Dock = DockStyle.Top;
            lblBaslikOrnek.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblBaslikOrnek.ForeColor = Color.FromArgb(31, 78, 121);
            lblBaslikOrnek.Name = "lblBaslikOrnek";
            lblBaslikOrnek.Size = new Size(430, 32);
            lblBaslikOrnek.TabIndex = 0;
            lblBaslikOrnek.Text = "Kişi ekle ve modeli eğit";
            lblBaslikOrnek.TextAlign = ContentAlignment.MiddleLeft;
            //
            // tlpKisi
            //
            tlpKisi.ColumnCount = 2;
            tlpKisi.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 80F));
            tlpKisi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpKisi.Controls.Add(lblKisi, 0, 0);
            tlpKisi.Controls.Add(txtKisi, 1, 0);
            tlpKisi.Dock = DockStyle.Top;
            tlpKisi.Name = "tlpKisi";
            tlpKisi.RowCount = 1;
            tlpKisi.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            tlpKisi.Size = new Size(430, 38);
            tlpKisi.TabIndex = 1;
            //
            // lblKisi
            //
            lblKisi.Dock = DockStyle.Fill;
            lblKisi.Name = "lblKisi";
            lblKisi.TabIndex = 0;
            lblKisi.Text = "Kişi adı:";
            lblKisi.TextAlign = ContentAlignment.MiddleLeft;
            //
            // txtKisi
            //
            txtKisi.Dock = DockStyle.Fill;
            txtKisi.Margin = new Padding(3, 5, 3, 3);
            txtKisi.MaxLength = 30;
            txtKisi.Name = "txtKisi";
            txtKisi.PlaceholderText = "ör. Süleyman veya Gözlüklü";
            txtKisi.TabIndex = 1;
            //
            // pnlOrnekButonlari
            //
            pnlOrnekButonlari.Controls.Add(btnOrnekEkle);
            pnlOrnekButonlari.Controls.Add(btnOtomatikOrnek);
            pnlOrnekButonlari.Dock = DockStyle.Top;
            pnlOrnekButonlari.Name = "pnlOrnekButonlari";
            pnlOrnekButonlari.Size = new Size(430, 46);
            pnlOrnekButonlari.TabIndex = 2;
            //
            // btnOrnekEkle
            //
            btnOrnekEkle.Name = "btnOrnekEkle";
            btnOrnekEkle.Size = new Size(190, 36);
            btnOrnekEkle.TabIndex = 0;
            btnOrnekEkle.Text = "Karedeki Yüzü Örnek Ekle";
            btnOrnekEkle.UseVisualStyleBackColor = true;
            btnOrnekEkle.Click += btnOrnekEkle_Click;
            //
            // btnOtomatikOrnek
            //
            btnOtomatikOrnek.Name = "btnOtomatikOrnek";
            btnOtomatikOrnek.Size = new Size(190, 36);
            btnOtomatikOrnek.TabIndex = 1;
            btnOtomatikOrnek.Text = "10 Örnek (otomatik)";
            btnOtomatikOrnek.UseVisualStyleBackColor = true;
            btnOtomatikOrnek.Click += btnOtomatikOrnek_Click;
            //
            // lblKisilerEtiket
            //
            lblKisilerEtiket.Dock = DockStyle.Top;
            lblKisilerEtiket.Name = "lblKisilerEtiket";
            lblKisilerEtiket.Size = new Size(430, 26);
            lblKisilerEtiket.TabIndex = 3;
            lblKisilerEtiket.Text = "Kişiler ve örnek sayıları:";
            lblKisilerEtiket.TextAlign = ContentAlignment.BottomLeft;
            //
            // lvKisiler
            //
            lvKisiler.Columns.AddRange(new ColumnHeader[] { colKisi, colOrnek });
            lvKisiler.Dock = DockStyle.Fill;
            lvKisiler.FullRowSelect = true;
            lvKisiler.GridLines = true;
            lvKisiler.MultiSelect = false;
            lvKisiler.Name = "lvKisiler";
            lvKisiler.TabIndex = 4;
            lvKisiler.UseCompatibleStateImageBehavior = false;
            lvKisiler.View = View.Details;
            //
            // colKisi
            //
            colKisi.Text = "Kişi / etiket";
            colKisi.Width = 270;
            //
            // colOrnek
            //
            colOrnek.Text = "Örnek sayısı";
            colOrnek.Width = 110;
            //
            // tlpEsik
            //
            tlpEsik.ColumnCount = 1;
            tlpEsik.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpEsik.Controls.Add(lblEsik, 0, 0);
            tlpEsik.Controls.Add(tbEsik, 0, 1);
            tlpEsik.Dock = DockStyle.Bottom;
            tlpEsik.Name = "tlpEsik";
            tlpEsik.RowCount = 2;
            tlpEsik.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            tlpEsik.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tlpEsik.Size = new Size(430, 60);
            tlpEsik.TabIndex = 5;
            //
            // lblEsik
            //
            lblEsik.Dock = DockStyle.Fill;
            lblEsik.Name = "lblEsik";
            lblEsik.TabIndex = 0;
            lblEsik.Text = "Tanıma eşiği (uzaklık): 80";
            lblEsik.TextAlign = ContentAlignment.BottomLeft;
            //
            // tbEsik
            //
            tbEsik.Dock = DockStyle.Fill;
            tbEsik.Maximum = 150;
            tbEsik.Minimum = 20;
            tbEsik.Name = "tbEsik";
            tbEsik.TabIndex = 1;
            tbEsik.TickStyle = TickStyle.None;
            tbEsik.Value = 80;
            tbEsik.ValueChanged += tbEsik_ValueChanged;
            //
            // lblModel
            //
            lblModel.Dock = DockStyle.Bottom;
            lblModel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblModel.Name = "lblModel";
            lblModel.Size = new Size(430, 30);
            lblModel.TabIndex = 6;
            lblModel.Text = "Model henüz eğitilmedi.";
            lblModel.TextAlign = ContentAlignment.MiddleLeft;
            //
            // pnlEgitimButonlari
            //
            pnlEgitimButonlari.Controls.Add(btnEgit);
            pnlEgitimButonlari.Controls.Add(btnKisiSil);
            pnlEgitimButonlari.Controls.Add(btnVeriKlasoru);
            pnlEgitimButonlari.Dock = DockStyle.Bottom;
            pnlEgitimButonlari.Name = "pnlEgitimButonlari";
            pnlEgitimButonlari.Size = new Size(430, 46);
            pnlEgitimButonlari.TabIndex = 7;
            //
            // btnEgit
            //
            btnEgit.Name = "btnEgit";
            btnEgit.Size = new Size(130, 36);
            btnEgit.TabIndex = 0;
            btnEgit.Text = "Modeli Eğit";
            btnEgit.UseVisualStyleBackColor = true;
            btnEgit.Click += btnEgit_Click;
            //
            // btnKisiSil
            //
            btnKisiSil.Name = "btnKisiSil";
            btnKisiSil.Size = new Size(130, 36);
            btnKisiSil.TabIndex = 1;
            btnKisiSil.Text = "Seçiliyi Sil";
            btnKisiSil.UseVisualStyleBackColor = true;
            btnKisiSil.Click += btnKisiSil_Click;
            //
            // btnVeriKlasoru
            //
            btnVeriKlasoru.Name = "btnVeriKlasoru";
            btnVeriKlasoru.Size = new Size(130, 36);
            btnVeriKlasoru.TabIndex = 2;
            btnVeriKlasoru.Text = "Klasörü Aç";
            btnVeriKlasoru.UseVisualStyleBackColor = true;
            btnVeriKlasoru.Click += btnVeriKlasoru_Click;
            //
            // tmrOtomatik
            //
            tmrOtomatik.Interval = 400;
            tmrOtomatik.Tick += tmrOtomatik_Tick;
            //
            // OrnekPaneli
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(lvKisiler);
            Controls.Add(tlpEsik);
            Controls.Add(lblModel);
            Controls.Add(pnlEgitimButonlari);
            Controls.Add(lblKisilerEtiket);
            Controls.Add(pnlOrnekButonlari);
            Controls.Add(tlpKisi);
            Controls.Add(lblBaslikOrnek);
            Name = "OrnekPaneli";
            Size = new Size(430, 500);
            tlpKisi.ResumeLayout(false);
            pnlOrnekButonlari.ResumeLayout(false);
            tlpEsik.ResumeLayout(false);
            tlpEsik.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)tbEsik).EndInit();
            pnlEgitimButonlari.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label lblBaslikOrnek;
        private TableLayoutPanel tlpKisi;
        private Label lblKisi;
        private TextBox txtKisi;
        private FlowLayoutPanel pnlOrnekButonlari;
        private Button btnOrnekEkle;
        private Button btnOtomatikOrnek;
        private Label lblKisilerEtiket;
        private ListView lvKisiler;
        private ColumnHeader colKisi;
        private ColumnHeader colOrnek;
        private TableLayoutPanel tlpEsik;
        private Label lblEsik;
        private TrackBar tbEsik;
        private Label lblModel;
        private FlowLayoutPanel pnlEgitimButonlari;
        private Button btnEgit;
        private Button btnKisiSil;
        private Button btnVeriKlasoru;
        private System.Windows.Forms.Timer tmrOtomatik;
    }
}
