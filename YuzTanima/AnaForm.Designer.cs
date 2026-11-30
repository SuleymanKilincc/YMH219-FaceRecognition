namespace YuzTanima
{
    partial class AnaForm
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
            components = new System.ComponentModel.Container();
            tlpAna = new TableLayoutPanel();
            tlpSol = new TableLayoutPanel();
            pbGoruntu = new PictureBox();
            pnlKomutlar = new FlowLayoutPanel();
            btnKameraBaslat = new Button();
            btnKameraDurdur = new Button();
            btnGoruntuSec = new Button();
            btnYuzleriKaydet = new Button();
            tlpSag = new TableLayoutPanel();
            ornekPaneli = new OrnekPaneli();
            grpYuzler = new GroupBox();
            lvYuzler = new ListView();
            colSira = new ColumnHeader();
            colEtiket = new ColumnHeader();
            colGuven = new ColumnHeader();
            colMesafe = new ColumnHeader();
            statusStrip = new StatusStrip();
            lblDurum = new ToolStripStatusLabel();
            zamanlayici = new System.Windows.Forms.Timer(components);
            tlpAna.SuspendLayout();
            tlpSol.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbGoruntu).BeginInit();
            pnlKomutlar.SuspendLayout();
            tlpSag.SuspendLayout();
            grpYuzler.SuspendLayout();
            statusStrip.SuspendLayout();
            SuspendLayout();
            //
            // tlpAna
            //
            tlpAna.ColumnCount = 2;
            tlpAna.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpAna.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 450F));
            tlpAna.Controls.Add(tlpSol, 0, 0);
            tlpAna.Controls.Add(tlpSag, 1, 0);
            tlpAna.Dock = DockStyle.Fill;
            tlpAna.Name = "tlpAna";
            tlpAna.Padding = new Padding(8);
            tlpAna.RowCount = 1;
            tlpAna.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpAna.TabIndex = 0;
            //
            // tlpSol
            //
            tlpSol.ColumnCount = 1;
            tlpSol.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpSol.Controls.Add(pbGoruntu, 0, 0);
            tlpSol.Controls.Add(pnlKomutlar, 0, 1);
            tlpSol.Dock = DockStyle.Fill;
            tlpSol.Name = "tlpSol";
            tlpSol.RowCount = 2;
            tlpSol.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpSol.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
            tlpSol.TabIndex = 0;
            //
            // pbGoruntu
            //
            pbGoruntu.BackColor = Color.Black;
            pbGoruntu.Dock = DockStyle.Fill;
            pbGoruntu.Name = "pbGoruntu";
            pbGoruntu.SizeMode = PictureBoxSizeMode.Zoom;
            pbGoruntu.TabIndex = 0;
            pbGoruntu.TabStop = false;
            //
            // pnlKomutlar
            //
            pnlKomutlar.Controls.Add(btnKameraBaslat);
            pnlKomutlar.Controls.Add(btnKameraDurdur);
            pnlKomutlar.Controls.Add(btnGoruntuSec);
            pnlKomutlar.Controls.Add(btnYuzleriKaydet);
            pnlKomutlar.Dock = DockStyle.Fill;
            pnlKomutlar.Name = "pnlKomutlar";
            pnlKomutlar.Padding = new Padding(0, 8, 0, 0);
            pnlKomutlar.TabIndex = 1;
            //
            // btnKameraBaslat
            //
            btnKameraBaslat.Name = "btnKameraBaslat";
            btnKameraBaslat.Size = new Size(160, 40);
            btnKameraBaslat.TabIndex = 0;
            btnKameraBaslat.Text = "Kamerayı Başlat";
            btnKameraBaslat.UseVisualStyleBackColor = true;
            btnKameraBaslat.Click += btnKameraBaslat_Click;
            //
            // btnKameraDurdur
            //
            btnKameraDurdur.Enabled = false;
            btnKameraDurdur.Name = "btnKameraDurdur";
            btnKameraDurdur.Size = new Size(160, 40);
            btnKameraDurdur.TabIndex = 1;
            btnKameraDurdur.Text = "Kamerayı Durdur";
            btnKameraDurdur.UseVisualStyleBackColor = true;
            btnKameraDurdur.Click += btnKameraDurdur_Click;
            //
            // btnGoruntuSec
            //
            btnGoruntuSec.Name = "btnGoruntuSec";
            btnGoruntuSec.Size = new Size(140, 40);
            btnGoruntuSec.TabIndex = 2;
            btnGoruntuSec.Text = "Görüntü Seç";
            btnGoruntuSec.UseVisualStyleBackColor = true;
            btnGoruntuSec.Click += btnGoruntuSec_Click;
            //
            // btnYuzleriKaydet
            //
            btnYuzleriKaydet.Name = "btnYuzleriKaydet";
            btnYuzleriKaydet.Size = new Size(150, 40);
            btnYuzleriKaydet.TabIndex = 3;
            btnYuzleriKaydet.Text = "Yüzleri Kaydet";
            btnYuzleriKaydet.UseVisualStyleBackColor = true;
            btnYuzleriKaydet.Click += btnYuzleriKaydet_Click;
            //
            // tlpSag
            //
            tlpSag.ColumnCount = 1;
            tlpSag.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpSag.Controls.Add(ornekPaneli, 0, 0);
            tlpSag.Controls.Add(grpYuzler, 0, 1);
            tlpSag.Dock = DockStyle.Fill;
            tlpSag.Name = "tlpSag";
            tlpSag.RowCount = 2;
            tlpSag.RowStyles.Add(new RowStyle(SizeType.Absolute, 500F));
            tlpSag.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpSag.TabIndex = 1;
            //
            // ornekPaneli
            //
            ornekPaneli.Dock = DockStyle.Fill;
            ornekPaneli.Name = "ornekPaneli";
            ornekPaneli.TabIndex = 0;
            //
            // grpYuzler
            //
            grpYuzler.Controls.Add(lvYuzler);
            grpYuzler.Dock = DockStyle.Fill;
            grpYuzler.Name = "grpYuzler";
            grpYuzler.Padding = new Padding(8);
            grpYuzler.TabIndex = 1;
            grpYuzler.TabStop = false;
            grpYuzler.Text = "Algılanan yüzler";
            //
            // lvYuzler
            //
            lvYuzler.Columns.AddRange(new ColumnHeader[] { colSira, colEtiket, colGuven, colMesafe });
            lvYuzler.Dock = DockStyle.Fill;
            lvYuzler.FullRowSelect = true;
            lvYuzler.GridLines = true;
            lvYuzler.Name = "lvYuzler";
            lvYuzler.TabIndex = 0;
            lvYuzler.UseCompatibleStateImageBehavior = false;
            lvYuzler.View = View.Details;
            //
            // colSira
            //
            colSira.Text = "#";
            colSira.Width = 44;
            //
            // colEtiket
            //
            colEtiket.Text = "Etiket (tahmin)";
            colEtiket.Width = 190;
            //
            // colGuven
            //
            colGuven.Text = "Güven";
            colGuven.Width = 80;
            // 
            // colMesafe
            // 
            colMesafe.Text = "Uzaklık";
            colMesafe.Width = 90;
            //
            // statusStrip
            //
            statusStrip.ImageScalingSize = new Size(20, 20);
            statusStrip.Items.AddRange(new ToolStripItem[] { lblDurum });
            statusStrip.Name = "statusStrip";
            statusStrip.TabIndex = 1;
            //
            // lblDurum
            //
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(50, 20);
            lblDurum.Text = "Hazır.";
            //
            // zamanlayici
            //
            zamanlayici.Interval = 50;
            zamanlayici.Tick += zamanlayici_Tick;
            //
            // AnaForm
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1280, 720);
            Controls.Add(tlpAna);
            Controls.Add(statusStrip);
            MinimumSize = new Size(1100, 640);
            Name = "AnaForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Yüz Algılama ve Tanıma — YMH219";
            FormClosing += AnaForm_FormClosing;
            Load += AnaForm_Load;
            tlpAna.ResumeLayout(false);
            tlpSol.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pbGoruntu).EndInit();
            pnlKomutlar.ResumeLayout(false);
            tlpSag.ResumeLayout(false);
            grpYuzler.ResumeLayout(false);
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TableLayoutPanel tlpAna;
        private TableLayoutPanel tlpSol;
        private PictureBox pbGoruntu;
        private FlowLayoutPanel pnlKomutlar;
        private Button btnKameraBaslat;
        private Button btnKameraDurdur;
        private Button btnGoruntuSec;
        private Button btnYuzleriKaydet;
        private TableLayoutPanel tlpSag;
        private OrnekPaneli ornekPaneli;
        private GroupBox grpYuzler;
        private ListView lvYuzler;
        private ColumnHeader colSira;
        private ColumnHeader colEtiket;
        private ColumnHeader colGuven;
        private ColumnHeader colMesafe;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblDurum;
        private System.Windows.Forms.Timer zamanlayici;
    }
}
