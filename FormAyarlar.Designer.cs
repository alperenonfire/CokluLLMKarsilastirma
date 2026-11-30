namespace CokluLLMKarsilastirma
{
    partial class FormAyarlar
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblGeminiKey = new Label();
            lblGeminiModel = new Label();
            lblGroqKey = new Label();
            lblLlamaModel = new Label();
            lblQwenModel = new Label();
            txtGeminiKey = new TextBox();
            txtGeminiModel = new TextBox();
            txtGroqKey = new TextBox();
            txtLlamaModel = new TextBox();
            txtQwenModel = new TextBox();
            btnKaydet = new Button();
            SuspendLayout();
            // 
            // lblGeminiKey
            // 
            lblGeminiKey.AutoSize = true;
            lblGeminiKey.Location = new Point(25, 28);
            lblGeminiKey.Name = "lblGeminiKey";
            lblGeminiKey.Size = new Size(113, 20);
            lblGeminiKey.TabIndex = 0;
            lblGeminiKey.Text = "Gemini API Key:";
            // 
            // lblGeminiModel
            // 
            lblGeminiModel.AutoSize = true;
            lblGeminiModel.Location = new Point(25, 66);
            lblGeminiModel.Name = "lblGeminiModel";
            lblGeminiModel.Size = new Size(106, 20);
            lblGeminiModel.TabIndex = 1;
            lblGeminiModel.Text = "Gemini Model:";
            // 
            // lblGroqKey
            // 
            lblGroqKey.AutoSize = true;
            lblGroqKey.Location = new Point(25, 104);
            lblGroqKey.Name = "lblGroqKey";
            lblGroqKey.Size = new Size(99, 20);
            lblGroqKey.TabIndex = 2;
            lblGroqKey.Text = "Groq API Key:";
            // 
            // lblLlamaModel
            // 
            lblLlamaModel.AutoSize = true;
            lblLlamaModel.Location = new Point(25, 142);
            lblLlamaModel.Name = "lblLlamaModel";
            lblLlamaModel.Size = new Size(118, 20);
            lblLlamaModel.TabIndex = 3;
            lblLlamaModel.Text = "GPT-OSS Model:";
            // 
            // lblQwenModel
            // 
            lblQwenModel.AutoSize = true;
            lblQwenModel.Location = new Point(25, 180);
            lblQwenModel.Name = "lblQwenModel";
            lblQwenModel.Size = new Size(97, 20);
            lblQwenModel.TabIndex = 4;
            lblQwenModel.Text = "Qwen Model:";
            // 
            // txtGeminiKey
            // 
            txtGeminiKey.Location = new Point(144, 25);
            txtGeminiKey.Name = "txtGeminiKey";
            txtGeminiKey.Size = new Size(306, 27);
            txtGeminiKey.TabIndex = 5;
            txtGeminiKey.UseSystemPasswordChar = true;
            // 
            // txtGeminiModel
            // 
            txtGeminiModel.Location = new Point(144, 63);
            txtGeminiModel.Name = "txtGeminiModel";
            txtGeminiModel.Size = new Size(306, 27);
            txtGeminiModel.TabIndex = 6;
            txtGeminiModel.Text = "gemini-3.8-flash";
            // 
            // txtGroqKey
            // 
            txtGroqKey.Location = new Point(144, 101);
            txtGroqKey.Name = "txtGroqKey";
            txtGroqKey.Size = new Size(306, 27);
            txtGroqKey.TabIndex = 7;
            txtGroqKey.UseSystemPasswordChar = true;
            // 
            // txtLlamaModel
            // 
            txtLlamaModel.Location = new Point(144, 139);
            txtLlamaModel.Name = "txtLlamaModel";
            txtLlamaModel.Size = new Size(306, 27);
            txtLlamaModel.TabIndex = 8;
            txtLlamaModel.Text = "openai/gpt-oss-120b";
            // 
            // txtQwenModel
            // 
            txtQwenModel.Location = new Point(144, 177);
            txtQwenModel.Name = "txtQwenModel";
            txtQwenModel.Size = new Size(306, 27);
            txtQwenModel.TabIndex = 9;
            txtQwenModel.Text = "qwen/qwen3.8-27b";
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(321, 222);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(129, 29);
            btnKaydet.TabIndex = 10;
            btnKaydet.Text = "Kaydet ve Kapat";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // FormAyarlar
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(462, 263);
            Controls.Add(btnKaydet);
            Controls.Add(txtQwenModel);
            Controls.Add(txtLlamaModel);
            Controls.Add(txtGroqKey);
            Controls.Add(txtGeminiModel);
            Controls.Add(txtGeminiKey);
            Controls.Add(lblQwenModel);
            Controls.Add(lblLlamaModel);
            Controls.Add(lblGroqKey);
            Controls.Add(lblGeminiModel);
            Controls.Add(lblGeminiKey);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormAyarlar";
            StartPosition = FormStartPosition.CenterParent;
            Text = "API Ayarları";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblGeminiKey;
        private Label lblGeminiModel;
        private Label lblGroqKey;
        private Label lblLlamaModel;
        private Label lblQwenModel;
        private TextBox txtGeminiKey;
        private TextBox txtGeminiModel;
        private TextBox txtGroqKey;
        private TextBox txtLlamaModel;
        private TextBox txtQwenModel;
        private Button btnKaydet;
    }
}