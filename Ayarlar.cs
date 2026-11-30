using System;
using System.IO;
using System.Text.Json;

namespace CokluLLMKarsilastirma
{
    public class Ayarlar
    {
        public string GeminiApiKey { get; set; } = "";
        public string GeminiModel { get; set; } = "gemini-2.5-flash";

        public string GroqApiKey { get; set; } = "";
        public string LlamaModel { get; set; } = "llama-3.3-70b-versatile";
        public string QwenModel { get; set; } = "qwen/qwen3-32b";

        private static readonly string DosyaYolu =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appsettings.json");

        public static Ayarlar Yukle()
        {
            try
            {
                if (File.Exists(DosyaYolu))
                {
                    string json = File.ReadAllText(DosyaYolu);
                    var ayarlar = JsonSerializer.Deserialize<Ayarlar>(json);
                    if (ayarlar != null) return ayarlar;
                }
            }
            catch
            {
                // Dosya bozuksa varsayılan ayarlarla devam et
            }

            return new Ayarlar();
        }

        public void Kaydet()
        {
            var secenekler = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(this, secenekler);
            File.WriteAllText(DosyaYolu, json);
        }
    }
}
