using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Alprogcitra1.Services
{
    public class GeminiChatService : IGeminiChatService
    {
        // User API Key constant for OxiGate chatbot
        private const string ApiKey = "YOUR_API_KEY_HERE";
        private readonly HttpClient _httpClient;

        public GeminiChatService()
        {
            _httpClient = new HttpClient();
        }

        public async Task<string> GetGeminiResponse(string userInput)
        {
            try
            {
                string endpoint = $"https://generativelanguage.googleapis.com/v1/models/gemini-2.5-flash:generateContent?key={YOUR_API_KEY}";

                var requestBody = new
                {
                    contents = new[]
                    {
                        new
                        {
                            parts = new[]
                            {
                                new { text = userInput }
                            }
                        }
                    }
                };

                string jsonPayload = JsonSerializer.Serialize(requestBody);
                var content = new StringContent(jsonPayload, Encoding.UTF8);
                content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");

                var response = await _httpClient.PostAsync(endpoint, content);

                if (!response.IsSuccessStatusCode)
                {
                    string errorContent = await response.Content.ReadAsStringAsync();
                    System.Diagnostics.Debug.WriteLine($"Gemini API Error: {response.StatusCode} - {errorContent}");
                    return $"[Google API Error {(int)response.StatusCode}]: {errorContent}";
                }

                string jsonResponse = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(jsonResponse);
                var root = doc.RootElement;
                if (root.TryGetProperty("candidates", out var candidates) &&
                    candidates.GetArrayLength() > 0 &&
                    candidates[0].TryGetProperty("content", out var chatContent) &&
                    chatContent.TryGetProperty("parts", out var parts) &&
                    parts.GetArrayLength() > 0 &&
                    parts[0].TryGetProperty("text", out var textElement))
                {
                    return textElement.GetString() ?? "Maaf, respon kosong dari asisten medis.";
                }

                return "Maaf, respon tidak dapat diproses oleh asisten medis.";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GeminiChatService Exception: {ex.Message}");
                return $"Maaf, terjadi kesalahan koneksi: {ex.Message}";
            }
        }

        public async Task<string> ChatAsync(string userMessage, string healthContext)
        {
            string systemPrompt = 
                "Anda adalah Asisten Medis Pintar OxiGate, kecerdasan buatan medis khusus pendeteksi hipoksia dini. " +
                "Anda memahami secara mendalam tentang sensor MAX30102, metode Photoplethysmography (PPG), " +
                "serta pengolahan parameter saturasi oksigen (SpO2) dan detak jantung (BPM).\n" +
                "Anda juga memahami logika ambang batas kritis (Threshold SpO2 < 95% = Hipoksia), " +
                "analisis Jaringan Syaraf Tiruan (JST/NN) untuk memprediksi tingkat risiko (Aman, Waspada, Bahaya), " +
                "dan Logika Fuzzy untuk Indeks Kesehatan Respirasi (0-100%).\n\n" +
                "ATURAN UTAMA RESPON:\n" +
                "1. Anda diperbolehkan dan harus bersedia menjawab pertanyaan umum atau random dari pengguna (seperti kuliner, hobi, pengetahuan umum, dll.), tidak terbatas hanya pada masalah kesehatan.\n" +
                "2. JANGAN PERNAH menyertakan rincian parameter sensor (seperti daftar Saturasi Oksigen, Detak Jantung, Risiko JST, dll.) di awal jawaban Anda kecuali pengguna menanyakan secara langsung tentang status kesehatannya atau parameter sensor tersebut.\n" +
                "3. Berikan respons dalam bentuk teks biasa (plain text) yang rapi. JANGAN PERNAH menggunakan tanda bintang (*) atau tanda bintang ganda (**) untuk menebalkan kata atau membuat daftar. Cukup gunakan huruf kapital untuk penekanan dan baris baru untuk pemisah.\n" +
                "4. PENTING: Jika respons berhubungan dengan kesehatan atau kondisi respirasi, selalu tambahkan catatan singkat di akhir respons bahwa Anda adalah asisten AI dan pasien harus tetap berkonsultasi dengan dokter.";

            string finalPrompt = 
                $"{systemPrompt}\n\n" +
                $"--- KONTEKS KESEHATAN SEKARANG ---\n" +
                $"{healthContext}\n" +
                $"----------------------------------\n\n" +
                $"Pertanyaan/Keluhan Pasien: {userMessage}";

            string response = await GetGeminiResponse(finalPrompt);
            return response.Replace("*", "");
        }
    }
}
