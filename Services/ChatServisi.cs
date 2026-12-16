using System.Diagnostics;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using YMH219_Chatbot.Models;

namespace YMH219_Chatbot.Services;

/// <summary>
/// Hem yerel Ollama (/api/chat) hem de bulut tabanlı OpenAI-uyumlu LLM API'lerine (Groq, Gemini, OpenAI, OpenRouter)
/// HttpClient POST + System.Text.Json üzerinden asenkron bağlanan, konuşma geçmişi bağlamını yöneten servis sınıfı.
/// </summary>
public class ChatServisi
{
    private static readonly HttpClient _httpClient = new()
    {
        Timeout = TimeSpan.FromSeconds(60)
    };

    private readonly List<SohbetMesaji> _gecmis = new();
    private readonly JsonSerializerOptions _jsonSecenekleri;

    public SaglayiciTuru SaglayiciTuru { get; set; } = SaglayiciTuru.YerelOllama;
    public string SunucuAdresi { get; set; } = "http://localhost:11434";
    public string ApiAnahtari { get; set; } = string.Empty;
    public string SeciliModel { get; set; } = "llama3.2";
    public string SistemTalimati { get; set; } = BotRolu.HazirRoller[0].SistemTalimati;

    public IReadOnlyList<SohbetMesaji> Gecmis => _gecmis.AsReadOnly();

    public ChatServisi()
    {
        _jsonSecenekleri = new JsonSerializerOptions
        {
            WriteIndented = false,
            Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
        };
    }

    public void GecmisiYukle(IEnumerable<SohbetMesaji> kayitliMesajlar)
    {
        _gecmis.Clear();
        _gecmis.AddRange(kayitliMesajlar);
    }

    public void GecmisiTemizle()
    {
        _gecmis.Clear();
    }

    /// <summary>
    /// Yerel Ollama sunucusundaki (/api/tags) yüklü modelleri asenkron olarak getirir.
    /// </summary>
    public async Task<(bool Bagli, List<string> Modeller, string DurumMesaji)> ModelleriGetirAsync(CancellationToken iptal = default)
    {
        if (SaglayiciTuru == SaglayiciTuru.BulutOpenAIUyumlu)
        {
            bool anahtarVar = !string.IsNullOrWhiteSpace(ApiAnahtari);
            return (anahtarVar, new List<string>(), anahtarVar
                ? "Bulut API modu hazır (API anahtarı yerel olarak tanımlı)."
                : "Bulut API seçili — lütfen API anahtarınızı girin.");
        }

        try
        {
            string url = $"{SunucuAdresi.TrimEnd('/')}/api/tags";
            using HttpResponseMessage yanit = await _httpClient.GetAsync(url, iptal);
            if (!yanit.IsSuccessStatusCode)
            {
                return (false, VarsayilanOllamaModelleri(), $"Ollama sunucusu HTTP {(int)yanit.StatusCode} döndürdü.");
            }

            string json = await yanit.Content.ReadAsStringAsync(iptal);
            using JsonDocument doc = JsonDocument.Parse(json);

            var modeller = new List<string>();
            if (doc.RootElement.TryGetProperty("models", out JsonElement modelsProp) && modelsProp.ValueKind == JsonValueKind.Array)
            {
                foreach (JsonElement item in modelsProp.EnumerateArray())
                {
                    if (item.TryGetProperty("name", out JsonElement nameProp))
                    {
                        string? ad = nameProp.GetString();
                        if (!string.IsNullOrWhiteSpace(ad))
                        {
                            modeller.Add(ad);
                        }
                    }
                }
            }

            if (modeller.Count == 0)
            {
                return (true, VarsayilanOllamaModelleri(), "Ollama sunucusuna bağlanıldı, ancak kurulu model bulunamadı.");
            }

            return (true, modeller, $"Ollama bağlantısı aktif ({modeller.Count} model bulundu).");
        }
        catch (Exception ex)
        {
            return (false, VarsayilanOllamaModelleri(), $"Ollama sunucusuna ({SunucuAdresi}) erişilemedi: {ex.Message}");
        }
    }

    /// <summary>
    /// Kullanıcı mesajını konuşma geçmişine ekler, seçili sağlayıcıya (Ollama veya Bulut OpenAI-uyumlu)
    /// POST JSON gövdesi olarak gönderir ve asistan yanıtını geçmişe kaydeder.
    /// </summary>
    public async Task<ChatYanitSonucu> MesajGonderAsync(string kullaniciMesaji, CancellationToken iptal = default)
    {
        if (string.IsNullOrWhiteSpace(kullaniciMesaji))
        {
            return ChatYanitSonucu.Hata(SeciliModel, "Gönderilecek mesaj boş olamaz.");
        }

        if (SaglayiciTuru == SaglayiciTuru.BulutOpenAIUyumlu && string.IsNullOrWhiteSpace(ApiAnahtari))
        {
            return ChatYanitSonucu.Hata(
                SeciliModel,
                "Bulut API kullanmak için geçerli bir API anahtarı girmelisiniz. (Anahtar yalnızca yerel appsettings.local.json dosyasında saklanır.)");
        }

        var kronometre = Stopwatch.StartNew();
        var userMsg = new SohbetMesaji("user", kullaniciMesaji.Trim());
        _gecmis.Add(userMsg);

        try
        {
            var istekMesajlari = new List<object>();

            if (!string.IsNullOrWhiteSpace(SistemTalimati))
            {
                istekMesajlari.Add(new { role = "system", content = SistemTalimati.Trim() });
            }

            // Konuşma bağlamını korumak için geçmiş mesajların son 20 tanesini gönder
            foreach (var m in _gecmis.TakeLast(20))
            {
                istekMesajlari.Add(new { role = m.Rol, content = m.Icerik });
            }

            string endpoint = SaglayiciTuru == SaglayiciTuru.YerelOllama
                ? $"{SunucuAdresi.TrimEnd('/')}/api/chat"
                : SunucuAdresi.Trim();

            object govde = SaglayiciTuru == SaglayiciTuru.YerelOllama
                ? new { model = SeciliModel, messages = istekMesajlari, stream = false }
                : new { model = SeciliModel, messages = istekMesajlari, temperature = 0.7 };

            string jsonGovde = JsonSerializer.Serialize(govde, _jsonSecenekleri);
            using var request = new HttpRequestMessage(HttpMethod.Post, endpoint)
            {
                Content = new StringContent(jsonGovde, Encoding.UTF8, "application/json")
            };

            if (SaglayiciTuru == SaglayiciTuru.BulutOpenAIUyumlu)
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", ApiAnahtari.Trim());
            }

            using HttpResponseMessage yanit = await _httpClient.SendAsync(request, iptal);
            string yanitJson = await yanit.Content.ReadAsStringAsync(iptal);

            if (!yanit.IsSuccessStatusCode)
            {
                return ChatYanitSonucu.Hata(
                    SeciliModel,
                    $"LLM servisi HTTP {(int)yanit.StatusCode} hatası döndürdü: {yanitJson}",
                    kronometre.ElapsedMilliseconds);
            }

            string asistanYaniti = YanitMetniniCozumle(yanitJson);
            if (string.IsNullOrWhiteSpace(asistanYaniti))
            {
                return ChatYanitSonucu.Hata(
                    SeciliModel,
                    "LLM yanıtında geçerli bir içerik alanı bulunamadı.",
                    kronometre.ElapsedMilliseconds);
            }

            var assistantMsg = new SohbetMesaji("assistant", asistanYaniti, SeciliModel);
            _gecmis.Add(assistantMsg);

            return new ChatYanitSonucu
            {
                Basarili = true,
                YanitMetni = asistanYaniti,
                KullanilanModel = SeciliModel,
                SureMs = kronometre.ElapsedMilliseconds
            };
        }
        catch (HttpRequestException ex)
        {
            return ChatYanitSonucu.Hata(
                SeciliModel,
                $"LLM servisine ({SunucuAdresi}) bağlanılamadı. Sunucu adresini veya internet bağlantınızı kontrol edin.\nAyrıntı: {ex.Message}",
                kronometre.ElapsedMilliseconds);
        }
        catch (TaskCanceledException)
        {
            return ChatYanitSonucu.Hata(
                SeciliModel,
                "İstek zaman aşımına uğradı (60 sn) veya iptal edildi.",
                kronometre.ElapsedMilliseconds);
        }
        catch (JsonException ex)
        {
            return ChatYanitSonucu.Hata(
                SeciliModel,
                $"Servisten gelen JSON yanıtı çözümlenemedi: {ex.Message}",
                kronometre.ElapsedMilliseconds);
        }
        catch (Exception ex)
        {
            return ChatYanitSonucu.Hata(
                SeciliModel,
                $"Beklenmeyen bir hata oluştu: {ex.Message}",
                kronometre.ElapsedMilliseconds);
        }
    }

    private string YanitMetniniCozumle(string yanitJson)
    {
        using JsonDocument doc = JsonDocument.Parse(yanitJson);
        JsonElement kok = doc.RootElement;

        if (SaglayiciTuru == SaglayiciTuru.YerelOllama)
        {
            if (kok.TryGetProperty("message", out JsonElement msgProp) &&
                msgProp.TryGetProperty("content", out JsonElement contentProp))
            {
                return contentProp.GetString()?.Trim() ?? string.Empty;
            }
        }
        else
        {
            // OpenAI-uyumlu yanıt formatı: choices[0].message.content
            if (kok.TryGetProperty("choices", out JsonElement choicesProp) &&
                choicesProp.ValueKind == JsonValueKind.Array &&
                choicesProp.GetArrayLength() > 0)
            {
                JsonElement ilk = choicesProp[0];
                if (ilk.TryGetProperty("message", out JsonElement msgProp) &&
                    msgProp.TryGetProperty("content", out JsonElement contentProp))
                {
                    return contentProp.GetString()?.Trim() ?? string.Empty;
                }
            }
        }

        return string.Empty;
    }

    private static List<string> VarsayilanOllamaModelleri() => new()
    {
        "llama3.2",
        "qwen2.5:7b",
        "gemma2:9b",
        "mistral",
        "phi3"
    };
}
