namespace CokluLLMKarsilastirma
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
            pnlUst = new Panel();
            btnAyarlar = new Button();
            btnTemizle = new Button();
            btnGonder = new Button();
            txtSoru = new TextBox();
            lblSoru = new Label();
            grpGemini = new GroupBox();
            lblGeminiSure = new Label();
            rtbGemini = new RichTextBox();
            grpLlama = new GroupBox();
            lblLlamaSure = new Label();
            rtbLlama = new RichTextBox();
            grpQwen = new GroupBox();
            lblQwenSure = new Label();
            rtbQwen = new RichTextBox();
            grpKarsilastirma = new GroupBox();
            rtbKarsilastirma = new RichTextBox();
            statusStrip1 = new StatusStrip();
            lblDurum = new ToolStripStatusLabel();
            prgYukleniyor = new ToolStripProgressBar();
            pnlUst.SuspendLayout();
            grpGemini.SuspendLayout();
            grpLlama.SuspendLayout();
            grpQwen.SuspendLayout();
            grpKarsilastirma.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // pnlUst
            // 
            pnlUst.Controls.Add(btnAyarlar);
            pnlUst.Controls.Add(btnTemizle);
            pnlUst.Controls.Add(btnGonder);
            pnlUst.Controls.Add(txtSoru);
            pnlUst.Controls.Add(lblSoru);
            pnlUst.Dock = DockStyle.Top;
            pnlUst.Font = new Font("Segoe UI", 9.75F);
            pnlUst.Location = new Point(0, 0);
            pnlUst.Name = "pnlUst";
            pnlUst.Padding = new Padding(11, 10, 11, 10);
            pnlUst.Size = new Size(1274, 95);
            pnlUst.TabIndex = 0;
            // 
            // btnAyarlar
            // 
            btnAyarlar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAyarlar.BackColor = Color.DimGray;
            btnAyarlar.FlatStyle = FlatStyle.Flat;
            btnAyarlar.ForeColor = Color.White;
            btnAyarlar.Location = new Point(1012, 51);
            btnAyarlar.Name = "btnAyarlar";
            btnAyarlar.Size = new Size(250, 39);
            btnAyarlar.TabIndex = 4;
            btnAyarlar.Text = "API Ayarları";
            btnAyarlar.UseVisualStyleBackColor = false;
            btnAyarlar.Click += btnAyarlar_Click;
            // 
            // btnTemizle
            // 
            btnTemizle.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnTemizle.FlatStyle = FlatStyle.Flat;
            btnTemizle.Location = new Point(745, 51);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(250, 39);
            btnTemizle.TabIndex = 3;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            btnTemizle.Click += btnTemizle_Click;
            // 
            // btnGonder
            // 
            btnGonder.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnGonder.BackColor = Color.DodgerBlue;
            btnGonder.FlatStyle = FlatStyle.Flat;
            btnGonder.ForeColor = Color.White;
            btnGonder.Location = new Point(479, 51);
            btnGonder.Name = "btnGonder";
            btnGonder.Size = new Size(250, 39);
            btnGonder.TabIndex = 2;
            btnGonder.Text = "Sorgula";
            btnGonder.UseVisualStyleBackColor = false;
            btnGonder.Click += btnGonder_Click;
            // 
            // txtSoru
            // 
            txtSoru.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSoru.Font = new Font("Segoe UI", 9F);
            txtSoru.Location = new Point(14, 45);
            txtSoru.Multiline = true;
            txtSoru.Name = "txtSoru";
            txtSoru.ScrollBars = ScrollBars.Vertical;
            txtSoru.Size = new Size(442, 50);
            txtSoru.TabIndex = 1;
            // 
            // lblSoru
            // 
            lblSoru.AutoSize = true;
            lblSoru.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSoru.Location = new Point(12, 10);
            lblSoru.Name = "lblSoru";
            lblSoru.Size = new Size(140, 23);
            lblSoru.TabIndex = 0;
            lblSoru.Text = "Sorunuzu Yazın :";
            // 
            // grpGemini
            // 
            grpGemini.Controls.Add(lblGeminiSure);
            grpGemini.Controls.Add(rtbGemini);
            grpGemini.Location = new Point(12, 107);
            grpGemini.Name = "grpGemini";
            grpGemini.Size = new Size(412, 196);
            grpGemini.TabIndex = 1;
            grpGemini.TabStop = false;
            grpGemini.Text = "Google Gemini";
            // 
            // lblGeminiSure
            // 
            lblGeminiSure.AutoSize = true;
            lblGeminiSure.ForeColor = Color.DimGray;
            lblGeminiSure.Location = new Point(6, 169);
            lblGeminiSure.Name = "lblGeminiSure";
            lblGeminiSure.Size = new Size(131, 23);
            lblGeminiSure.TabIndex = 1;
            lblGeminiSure.Text = "Durum: Bekliyor";
            // 
            // rtbGemini
            // 
            rtbGemini.BackColor = Color.White;
            rtbGemini.BorderStyle = BorderStyle.None;
            rtbGemini.Location = new Point(6, 28);
            rtbGemini.Name = "rtbGemini";
            rtbGemini.ReadOnly = true;
            rtbGemini.Size = new Size(400, 138);
            rtbGemini.TabIndex = 0;
            rtbGemini.Text = "";
            // 
            // grpLlama
            // 
            grpLlama.Controls.Add(lblLlamaSure);
            grpLlama.Controls.Add(rtbLlama);
            grpLlama.Location = new Point(430, 107);
            grpLlama.Name = "grpLlama";
            grpLlama.Size = new Size(412, 196);
            grpLlama.TabIndex = 2;
            grpLlama.TabStop = false;
            grpLlama.Text = "OpenAI GPT-OSS (Groq)";
            // 
            // lblLlamaSure
            // 
            lblLlamaSure.AutoSize = true;
            lblLlamaSure.ForeColor = Color.DimGray;
            lblLlamaSure.Location = new Point(6, 169);
            lblLlamaSure.Name = "lblLlamaSure";
            lblLlamaSure.Size = new Size(131, 23);
            lblLlamaSure.TabIndex = 1;
            lblLlamaSure.Text = "Durum: Bekliyor";
            // 
            // rtbLlama
            // 
            rtbLlama.BackColor = Color.White;
            rtbLlama.BorderStyle = BorderStyle.None;
            rtbLlama.Location = new Point(6, 28);
            rtbLlama.Name = "rtbLlama";
            rtbLlama.ReadOnly = true;
            rtbLlama.Size = new Size(400, 138);
            rtbLlama.TabIndex = 0;
            rtbLlama.Text = "";
            // 
            // grpQwen
            // 
            grpQwen.Controls.Add(lblQwenSure);
            grpQwen.Controls.Add(rtbQwen);
            grpQwen.Location = new Point(862, 107);
            grpQwen.Name = "grpQwen";
            grpQwen.Size = new Size(412, 196);
            grpQwen.TabIndex = 3;
            grpQwen.TabStop = false;
            grpQwen.Text = "Alibaba Qwen (Groq)";
            // 
            // lblQwenSure
            // 
            lblQwenSure.AutoSize = true;
            lblQwenSure.ForeColor = Color.DimGray;
            lblQwenSure.Location = new Point(6, 169);
            lblQwenSure.Name = "lblQwenSure";
            lblQwenSure.Size = new Size(131, 23);
            lblQwenSure.TabIndex = 1;
            lblQwenSure.Text = "Durum: Bekliyor";
            // 
            // rtbQwen
            // 
            rtbQwen.BackColor = Color.White;
            rtbQwen.BorderStyle = BorderStyle.None;
            rtbQwen.Location = new Point(6, 28);
            rtbQwen.Name = "rtbQwen";
            rtbQwen.ReadOnly = true;
            rtbQwen.Size = new Size(400, 138);
            rtbQwen.TabIndex = 0;
            rtbQwen.Text = "";
            // 
            // grpKarsilastirma
            // 
            grpKarsilastirma.Controls.Add(rtbKarsilastirma);
            grpKarsilastirma.Location = new Point(12, 309);
            grpKarsilastirma.Name = "grpKarsilastirma";
            grpKarsilastirma.Size = new Size(1262, 271);
            grpKarsilastirma.TabIndex = 4;
            grpKarsilastirma.TabStop = false;
            grpKarsilastirma.Text = "Karşılaştırma ve Ortak Özet";
            // 
            // rtbKarsilastirma
            // 
            rtbKarsilastirma.BackColor = Color.WhiteSmoke;
            rtbKarsilastirma.Location = new Point(6, 28);
            rtbKarsilastirma.Name = "rtbKarsilastirma";
            rtbKarsilastirma.ReadOnly = true;
            rtbKarsilastirma.Size = new Size(1250, 237);
            rtbKarsilastirma.TabIndex = 0;
            rtbKarsilastirma.Text = "";
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblDurum, prgYukleniyor });
            statusStrip1.Location = new Point(0, 647);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1274, 26);
            statusStrip1.TabIndex = 5;
            statusStrip1.Text = "statusStrip1";
            // 
            // lblDurum
            // 
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(1259, 20);
            lblDurum.Spring = true;
            lblDurum.Text = "Hazır";
            lblDurum.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // prgYukleniyor
            // 
            prgYukleniyor.Name = "prgYukleniyor";
            prgYukleniyor.Size = new Size(150, 18);
            prgYukleniyor.Style = ProgressBarStyle.Marquee;
            prgYukleniyor.Visible = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1274, 673);
            Controls.Add(statusStrip1);
            Controls.Add(grpKarsilastirma);
            Controls.Add(grpQwen);
            Controls.Add(grpLlama);
            Controls.Add(grpGemini);
            Controls.Add(pnlUst);
            Font = new Font("Segoe UI", 9.75F);
            MinimumSize = new Size(1150, 720);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Çoklu LLM Karşılaştırma Asistanı";
            pnlUst.ResumeLayout(false);
            pnlUst.PerformLayout();
            grpGemini.ResumeLayout(false);
            grpGemini.PerformLayout();
            grpLlama.ResumeLayout(false);
            grpLlama.PerformLayout();
            grpQwen.ResumeLayout(false);
            grpQwen.PerformLayout();
            grpKarsilastirma.ResumeLayout(false);
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlUst;
        private Label lblSoru;
        private TextBox txtSoru;
        private Button btnGonder;
        private Button btnAyarlar;
        private Button btnTemizle;
        private GroupBox grpGemini;
        private GroupBox grpLlama;
        private GroupBox grpQwen;
        private RichTextBox rtbGemini;
        private Label lblGeminiSure;
        private RichTextBox rtbLlama;
        private Label lblLlamaSure;
        private Label lblQwenSure;
        private RichTextBox rtbQwen;
        private GroupBox grpKarsilastirma;
        private RichTextBox rtbKarsilastirma;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblDurum;
        private ToolStripProgressBar prgYukleniyor;
    }
}
