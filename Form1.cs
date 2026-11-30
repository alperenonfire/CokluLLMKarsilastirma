using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CokluLLMKarsilastirma
{
    public partial class Form1 : Form
    {
        private readonly LlmServisi _servis = new LlmServisi();
        private Ayarlar _ayarlar;

        public Form1()
        {
            InitializeComponent();
            _ayarlar = Ayarlar.Yukle();
            prgYukleniyor.Visible = false;

            if (string.IsNullOrWhiteSpace(_ayarlar.GeminiApiKey) ||
                string.IsNullOrWhiteSpace(_ayarlar.GroqApiKey))
            {
                lblDurum.Text = "Hazır — Başlamak için 'API Ayarları' butonundan anahtarlarınızı girin.";
            }
            else
            {
                lblDurum.Text = "Hazır";
            }
        }

        private async void btnGonder_Click(object sender, EventArgs e)
        {
            string soru = txtSoru.Text.Trim();

            if (string.IsNullOrWhiteSpace(soru))
            {
                MessageBox.Show("Lütfen önce bir soru yazın.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoru.Focus();
                return;
            }

            // İşlem boyunca butonları kilitle ve yükleme çubuğunu göster
            btnGonder.Enabled = false;
            btnTemizle.Enabled = false;
            btnAyarlar.Enabled = false;
            prgYukleniyor.Visible = true;
            lblDurum.Text = "3 yapay zeka modeline paralel sorgu gönderiliyor...";

            rtbGemini.Text = "Yanıt bekleniyor...";
            rtbLlama.Text = "Yanıt bekleniyor...";
            rtbQwen.Text = "Yanıt bekleniyor...";
            rtbKarsilastirma.Text = "Modellerin yanıtları bekleniyor...";

            lblGeminiSure.Text = "Durum: Sorgulanıyor...";
            lblLlamaSure.Text = "Durum: Sorgulanıyor...";
            lblQwenSure.Text = "Durum: Sorgulanıyor...";
            lblGeminiSure.ForeColor = Color.DimGray;
            lblLlamaSure.ForeColor = Color.DimGray;
            lblQwenSure.ForeColor = Color.DimGray;

            try
            {
                // 3 modeli aynı anda (paralel) sorgula, gelen cevabı anında kutusuna yaz
                var geminiGorev = CalistirVeYazAsync(
                    _servis.GeminiSorAsync(soru, _ayarlar.GeminiApiKey, _ayarlar.GeminiModel),
                    rtbGemini, lblGeminiSure);

                var llamaGorev = CalistirVeYazAsync(
                    _servis.GroqSorAsync(soru, _ayarlar.GroqApiKey, _ayarlar.LlamaModel),
                    rtbLlama, lblLlamaSure);

                var qwenGorev = CalistirVeYazAsync(
                    _servis.GroqSorAsync(soru, _ayarlar.GroqApiKey, _ayarlar.QwenModel),
                    rtbQwen, lblQwenSure);

                var sonuclar = await Task.WhenAll(geminiGorev, llamaGorev, qwenGorev);

                // 3 yanıt da geldikten sonra karşılaştırma ve ortak özet oluştur
                lblDurum.Text = "Yanıtlar karşılaştırılıyor ve ortak özet hazırlanıyor...";
                rtbKarsilastirma.Text = "Karşılaştırma analizi hazırlanıyor...";

                var karsilastirma = await _servis.KarsilastirAsync(
                    soru, sonuclar[0], sonuclar[1], sonuclar[2], _ayarlar);

                rtbKarsilastirma.Text = karsilastirma.Cevap;
                lblDurum.Text = karsilastirma.Basarili
                    ? $"Tamamlandı — Karşılaştırma süresi: {karsilastirma.SureSaniye:F2} sn"
                    : "Modeller tamamlandı ancak karşılaştırma adımında hata oluştu.";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Beklenmeyen bir hata oluştu:\n{ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblDurum.Text = "Hata oluştu.";
            }
            finally
            {
                btnGonder.Enabled = true;
                btnTemizle.Enabled = true;
                btnAyarlar.Enabled = true;
                prgYukleniyor.Visible = false;
            }
        }

        private async Task<ModelSonucu> CalistirVeYazAsync(
            Task<ModelSonucu> gorev,
            RichTextBox kutu,
            Label sureEtiketi)
        {
            var sonuc = await gorev;
            kutu.Text = sonuc.Cevap;

            if (sonuc.Basarili)
            {
                sureEtiketi.Text = $"Tamamlandı ({sonuc.SureSaniye:F2} sn)";
                sureEtiketi.ForeColor = Color.DarkGreen;
            }
            else
            {
                sureEtiketi.Text = $"Hata ({sonuc.SureSaniye:F2} sn)";
                sureEtiketi.ForeColor = Color.Firebrick;
            }

            return sonuc;
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            txtSoru.Clear();
            rtbGemini.Clear();
            rtbLlama.Clear();
            rtbQwen.Clear();
            rtbKarsilastirma.Clear();

            lblGeminiSure.Text = "Durum: Bekliyor";
            lblLlamaSure.Text = "Durum: Bekliyor";
            lblQwenSure.Text = "Durum: Bekliyor";
            lblGeminiSure.ForeColor = Color.DimGray;
            lblLlamaSure.ForeColor = Color.DimGray;
            lblQwenSure.ForeColor = Color.DimGray;

            lblDurum.Text = "Hazır";
            txtSoru.Focus();
        }

        private void btnAyarlar_Click(object sender, EventArgs e)
        {
            using var pencere = new FormAyarlar();
            if (pencere.ShowDialog() == DialogResult.OK)
            {
                _ayarlar = Ayarlar.Yukle();
                lblDurum.Text = "API ayarları güncellendi. Sorgu yapmaya hazır.";
            }
        }
    }
}
