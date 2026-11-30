using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace CokluLLMKarsilastirma
{
    public class ModelSonucu
    {
        public bool Basarili { get; set; }
        public string Cevap { get; set; } = "";
        public double SureSaniye { get; set; }
    }

    public class LlmServisi
    {
        private static readonly HttpClient _http = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(60)
        };

        public async Task<ModelSonucu> GeminiSorAsync(string soru, string apiKey, string model)
        {
            var sw = Stopwatch.StartNew();

            if (string.IsNullOrWhiteSpace(apiKey))
                return new ModelSonucu { Basarili = false, Cevap = "Hata: Gemini API anahtarı girilmemiş. 'API Ayarları' butonundan ekleyin." };

            try
            {
                // 1) Önce ayarlardaki modeli 15 sn zaman aşımıyla dene
                var ilkDeneme = await TekGeminiIstegiAsync(soru, apiKey, model, 15);
                if (ilkDeneme.Basarili)
                {
                    sw.Stop();
                    ilkDeneme.SureSaniye = sw.Elapsed.TotalSeconds;
                    return ilkDeneme;
                }

                // 2) 503 (yoğunluk), 404 veya zaman aşımı olduysa anahtarındaki diğer aktif Google modellerini otomatik dene
                var yedekModeller = await YedekGeminiModelleriniGetirAsync(apiKey, model);
                foreach (var yedekModel in yedekModeller)
                {
                    var yedekDeneme = await TekGeminiIstegiAsync(soru, apiKey, yedekModel, 15);
                    if (yedekDeneme.Basarili)
                    {
                        sw.Stop();
                        yedekDeneme.SureSaniye = sw.Elapsed.TotalSeconds;
                        yedekDeneme.Cevap = $"[Aktif Model: {yedekModel}]\n\n{yedekDeneme.Cevap}";
                        return yedekDeneme;
                    }
                }

                sw.Stop();
                ilkDeneme.SureSaniye = sw.Elapsed.TotalSeconds;
                return ilkDeneme;
            }
            catch (Exception ex)
            {
                sw.Stop();
                return new ModelSonucu { Basarili = false, Cevap = $"Bağlantı Hatası:\n{ex.Message}", SureSaniye = sw.Elapsed.TotalSeconds };
            }
        }

        private async Task<ModelSonucu> TekGeminiIstegiAsync(string soru, string apiKey, string model, int timeoutSaniye)
        {
            var govde = new
            {
                contents = new[]
                {
                    new
                    {
                        role = "user",
                        parts = new[] { new { text = soru } }
                    }
                }
            };

            string jsonGovde = JsonSerializer.Serialize(govde);
            string url = $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent?key={apiKey}";

            var (ok, icerik, hataKodu) = await PostJsonAsync(url, jsonGovde, null, timeoutSaniye);

            if (!ok)
                return new ModelSonucu { Basarili = false, Cevap = $"Gemini API Hatası ({hataKodu}):\n{icerik}" };

            using var doc = JsonDocument.Parse(icerik);
            var parts = doc.RootElement
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts");

            var sb = new StringBuilder();
            foreach (var part in parts.EnumerateArray())
            {
                if (part.TryGetProperty("thought", out var thoughtEl) && thoughtEl.ValueKind == JsonValueKind.True)
                    continue;

                if (part.TryGetProperty("text", out var textEl))
                    sb.Append(textEl.GetString());
            }

            return new ModelSonucu { Basarili = true, Cevap = MarkdownTemizle(sb.ToString()) };
        }

        private async Task<List<string>> YedekGeminiModelleriniGetirAsync(string apiKey, string haricModel)
        {
            var adaylar = new List<string>();
            try
            {
                string url = $"https://generativelanguage.googleapis.com/v1beta/models?key={apiKey}";
                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(10));
                using var yanit = await _http.GetAsync(url, cts.Token);
                if (!yanit.IsSuccessStatusCode) return adaylar;

                string json = await yanit.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(json);
                if (!doc.RootElement.TryGetProperty("models", out var models)) return adaylar;

                foreach (var m in models.EnumerateArray())
                {
                    if (!m.TryGetProperty("name", out var nameEl)) continue;
                    string kisaAd = (nameEl.GetString() ?? "").Replace("models/", "");

                    if (string.Equals(kisaAd, haricModel, StringComparison.OrdinalIgnoreCase))
                        continue;

                    bool metinDestekli = false;
                    if (m.TryGetProperty("supportedGenerationMethods", out var methods))
                    {
                        foreach (var met in methods.EnumerateArray())
                        {
                            if (met.GetString() == "generateContent")
                            {
                                metinDestekli = true;
                                break;
                            }
                        }
                    }

                    if (!metinDestekli) continue;

                    string lower = kisaAd.ToLowerInvariant();
                    if (lower.Contains("embedding") || lower.Contains("tts") || lower.Contains("image") ||
                        lower.Contains("audio") || lower.Contains("robotics") || lower.Contains("computer-use") ||
                        lower.Contains("deep-research"))
                        continue;

                    if (lower.Contains("flash") || lower.Contains("gemma") || lower.Contains("gemini"))
                        adaylar.Add(kisaAd);
                }

                // En hızlı ve en az yoğun (lite / flash / gemma) modelleri öne al
                return adaylar
                    .OrderByDescending(a => a.Contains("lite", StringComparison.OrdinalIgnoreCase))
                    .ThenByDescending(a => a.Contains("flash", StringComparison.OrdinalIgnoreCase))
                    .ThenByDescending(a => a.Contains("gemma", StringComparison.OrdinalIgnoreCase))
                    .Take(5)
                    .ToList();
            }
            catch
            {
                return adaylar;
            }
        }

        public async Task<ModelSonucu> GroqSorAsync(string soru, string apiKey, string model)
        {
            var sw = Stopwatch.StartNew();

            if (string.IsNullOrWhiteSpace(apiKey))
                return new ModelSonucu { Basarili = false, Cevap = "Hata: Groq API anahtarı girilmemiş. 'API Ayarları' butonundan ekleyin." };

            try
            {
                string url = "https://api.groq.com/openai/v1/chat/completions";

                var govde = new
                {
                    model = model,
                    messages = new[]
                    {
                        new { role = "user", content = soru }
                    }
                };

                string jsonGovde = JsonSerializer.Serialize(govde);
                var (ok, icerik, hataKodu) = await PostJsonAsync(url, jsonGovde, apiKey, 30);

                sw.Stop();

                if (!ok)
                    return new ModelSonucu { Basarili = false, Cevap = $"Groq API Hatası ({hataKodu}):\n{icerik}", SureSaniye = sw.Elapsed.TotalSeconds };

                using var doc = JsonDocument.Parse(icerik);
                string metin = doc.RootElement
                    .GetProperty("choices")[0]
                    .GetProperty("message")
                    .GetProperty("content")
                    .GetString() ?? "";

                return new ModelSonucu { Basarili = true, Cevap = MarkdownTemizle(metin), SureSaniye = sw.Elapsed.TotalSeconds };
            }
            catch (Exception ex)
            {
                sw.Stop();
                return new ModelSonucu { Basarili = false, Cevap = $"Bağlantı Hatası:\n{ex.Message}", SureSaniye = sw.Elapsed.TotalSeconds };
            }
        }

        public async Task<ModelSonucu> KarsilastirAsync(
            string soru,
            ModelSonucu gemini,
            ModelSonucu gptOss,
            ModelSonucu qwen,
            Ayarlar ayarlar)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Kullanıcının sorusu:");
            sb.AppendLine(soru);
            sb.AppendLine();
            sb.AppendLine("Aşağıda 3 farklı yapay zeka modelinin bu soruya verdiği yanıtlar yer almaktadır:");
            sb.AppendLine($"--- 1) Google Gemini ---\n{(gemini.Basarili ? gemini.Cevap : "(Yanıt alınamadı)")}\n");
            sb.AppendLine($"--- 2) OpenAI GPT-OSS ---\n{(gptOss.Basarili ? gptOss.Cevap : "(Yanıt alınamadı)")}\n");
            sb.AppendLine($"--- 3) Alibaba Qwen ---\n{(qwen.Basarili ? qwen.Cevap : "(Yanıt alınamadı)")}\n");
            sb.AppendLine("Lütfen bu yanıtları Türkçe olarak kısa, net ve SADECE DÜZ METİN halinde karşılaştır (Markdown tablosu, yıldız ** veya HTML etiketi kullanma):");
            sb.AppendLine("1. Ortak Noktalar");
            sb.AppendLine("2. Farklılıklar veya Eksikler");
            sb.AppendLine("3. Nihai Ortak Özet / En Doğru Cevap");

            string prompt = sb.ToString();

            // Hız ve kararlılık için önce Groq (GPT-OSS) ile karşılaştır; çalışmıyorsa Gemini ile yedekle
            if (!string.IsNullOrWhiteSpace(ayarlar.GroqApiKey) && gptOss.Basarili)
                return await GroqSorAsync(prompt, ayarlar.GroqApiKey, ayarlar.LlamaModel);

            if (!string.IsNullOrWhiteSpace(ayarlar.GeminiApiKey) && gemini.Basarili)
                return await GeminiSorAsync(prompt, ayarlar.GeminiApiKey, ayarlar.GeminiModel);

            return new ModelSonucu { Basarili = false, Cevap = "Karşılaştırma yapılabilmesi için en az bir geçerli API anahtarı gerekir." };
        }

        private static string MarkdownTemizle(string metin)
        {
            if (string.IsNullOrWhiteSpace(metin)) return "";
            metin = Regex.Replace(metin, @"<think>[\s\S]*?</think>", "", RegexOptions.IgnoreCase);
            metin = Regex.Replace(metin, @"<br\s*/?>", "\n", RegexOptions.IgnoreCase);
            metin = Regex.Replace(metin, @"^#{1,6}\s*", "", RegexOptions.Multiline);
            metin = metin.Replace("**", "").Replace("__", "").Replace("`", "");
            return metin.Trim();
        }

        private async Task<(bool Ok, string Icerik, int Kod)> PostJsonAsync(
            string url,
            string jsonGovde,
            string? bearerToken,
            int timeoutSaniye)
        {
            try
            {
                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(timeoutSaniye));
                using var istek = new HttpRequestMessage(HttpMethod.Post, url);
                istek.Content = new StringContent(jsonGovde, Encoding.UTF8, "application/json");

                if (!string.IsNullOrWhiteSpace(bearerToken))
                    istek.Headers.Authorization = new AuthenticationHeaderValue("Bearer", bearerToken);

                using var yanit = await _http.SendAsync(istek, cts.Token);
                string icerik = await yanit.Content.ReadAsStringAsync();
                return (yanit.IsSuccessStatusCode, icerik, (int)yanit.StatusCode);
            }
            catch (TaskCanceledException)
            {
                return (false, "Sunucu zaman aşımına uğradı (15 saniye içinde yanıt vermedi).", 408);
            }
        }
    }
}