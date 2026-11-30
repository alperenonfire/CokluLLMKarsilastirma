using System;
using System.Windows.Forms;

namespace CokluLLMKarsilastirma
{
    public partial class FormAyarlar : Form
    {
        private readonly Ayarlar _ayarlar;

        public FormAyarlar()
        {
            InitializeComponent();
            _ayarlar = Ayarlar.Yukle();

            txtGeminiKey.Text = _ayarlar.GeminiApiKey;
            txtGeminiModel.Text = string.IsNullOrWhiteSpace(_ayarlar.GeminiModel)
                ? "gemini-2.5-flash"
                : _ayarlar.GeminiModel;

            txtGroqKey.Text = _ayarlar.GroqApiKey;
            txtLlamaModel.Text = string.IsNullOrWhiteSpace(_ayarlar.LlamaModel)
                ? "llama-3.3-70b-versatile"
                : _ayarlar.LlamaModel;

            txtQwenModel.Text = string.IsNullOrWhiteSpace(_ayarlar.QwenModel)
                ? "qwen/qwen3-32b"
                : _ayarlar.QwenModel;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            _ayarlar.GeminiApiKey = txtGeminiKey.Text.Trim();
            _ayarlar.GeminiModel = string.IsNullOrWhiteSpace(txtGeminiModel.Text)
                ? "gemini-2.5-flash"
                : txtGeminiModel.Text.Trim();

            _ayarlar.GroqApiKey = txtGroqKey.Text.Trim();
            _ayarlar.LlamaModel = string.IsNullOrWhiteSpace(txtLlamaModel.Text)
                ? "llama-3.3-70b-versatile"
                : txtLlamaModel.Text.Trim();

            _ayarlar.QwenModel = string.IsNullOrWhiteSpace(txtQwenModel.Text)
                ? "qwen/qwen3-32b"
                : txtQwenModel.Text.Trim();

            _ayarlar.Kaydet();
            MessageBox.Show("API ayarları başarıyla kaydedildi.", "Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
