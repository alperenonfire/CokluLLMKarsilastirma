# Çoklu LLM Karşılaştırma Asistanı (C# WinForms)

Tek bir soruyu **Google Gemini**, **OpenAI GPT-OSS (Groq)** ve **Alibaba Qwen (Groq)** modellerine aynı anda (paralel) gönderen, yanıt sürelerini ölçen ve üç cevabı çapraz karşılaştırarak ortak bir özet çıkaran masaüstü uygulaması.

(<img width="1258" height="633" alt="image" src="https://github.com/user-attachments/assets/c2cd49c8-d5f0-42f4-8fb4-4299f308f4e7" />)

## Özellikler
- **Paralel Sorgulama:** `async/await` ve `Task.WhenAll` ile 3 farklı LLM sağlayıcısından eşzamanlı yanıt alma.
- **Karşılaştırmalı Analiz:** Tüm yanıtlar geldikten sonra ortak noktalar, farklılıklar ve nihai özeti otomatik üretme.
- **Otomatik Yedek Model (Fallback):** Seçili Gemini modelinde yoğunluk (`503`) veya zaman aşımı yaşanırsa aktif Google modellerini otomatik tarayıp alternatif modele geçme.
- **Temiz Çıktı & Süre Takibi:** Ham Markdown/düşünme etiketlerini temizleme ve her modelin yanıt süresini ayrı ölçme.
- **Yerel Ayar Yönetimi:** API anahtarları ve model ID'leri kod içine gömülmeden yerel `appsettings.json` dosyasında saklanır.

## Kullanılan Teknolojiler
- C# / .NET (Windows Forms)
- `HttpClient` & `System.Text.Json`
- Google Gemini API & Groq API

## Kurulum ve Çalıştırma
1. Repoyu klonlayın ve `CokluLLMKarsilastirma.slnx` dosyasını Visual Studio ile açın.
2. Projeyi `F5` ile çalıştırın.
3. Sağ üstteki **API Ayarları** butonuna tıklayıp kendi Google AI Studio (Gemini) ve Groq API anahtarlarınızı girip kaydedin.
