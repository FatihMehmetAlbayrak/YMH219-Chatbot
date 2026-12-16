using System.Diagnostics;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using YMH219_Chatbot.Models;

namespace YMH219_Chatbot.Services;

/// <summary>
/// Ollama yerel LLM servisiyle (http://localhost:11434) HttpClient POST + System.Text.Json üzerinden
/// asenkron iletişim kuran, konuşma geçmişi bağlamını (context) ve sistem rolünü yöneten servis sınıfı.
/// </summary>
public class ChatServisi
{
    private static readonly HttpClient _httpClient = new()
    {
        Timeout = TimeSpan.FromSeconds(60)
    };

    private readonly List<SohbetMesaji> _gecmis = new();
    private readonly JsonSerializerOptions _jsonSecenekleri;

    public string SunucuAdresi { get; set; } = "http://localhost:11434";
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
        try
        {
            string url = $"{SunucuAdresi.TrimEnd('/')}/api/tags";
            using HttpResponseMessage yanit = await _httpClient.GetAsync(url, iptal);
            if (!yanit.IsSuccessStatusCode)
            {
                return (false, VarsayilanModeller(), $"Ollama sunucusu HTTP {(int)yanit.StatusCode} döndürdü.");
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
                return (true, VarsayilanModeller(), "Ollama sunucusuna bağlanıldı, ancak kurulu model bulunamadı.");
            }

            return (true, modeller, $"Ollama bağlantısı aktif ({modeller.Count} model bulundu).");
        }
        catch (Exception ex)
        {
            return (false, VarsayilanModeller(), $"Ollama sunucusuna ({SunucuAdresi}) erişilemedi: {ex.Message}");
        }
    }

    /// <summary>
    /// Kullanıcı mesajını konuşma geçmişine ekler, tüm bağlamı POST JSON gövdesi olarak LLM'e gönderir
    /// ve asistan yanıtını geçmişe kaydederek döndürür.
    /// </summary>
    public async Task<ChatYanitSonucu> MesajGonderAsync(string kullaniciMesaji, CancellationToken iptal = default)
    {
        if (string.IsNullOrWhiteSpace(kullaniciMesaji))
        {
            return ChatYanitSonucu.Hata(SeciliModel, "Gönderilecek mesaj boş olamaz.");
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

            // Konuşma bağlamını korumak için geçmiş mesajların tamamını (son 20 mesaj penceresi) gönder
            foreach (var m in _gecmis.TakeLast(20))
            {
                istekMesajlari.Add(new { role = m.Rol, content = m.Icerik });
            }

            var govde = new
            {
                model = SeciliModel,
                messages = istekMesajlari,
                stream = false
            };

            string jsonGovde = JsonSerializer.Serialize(govde, _jsonSecenekleri);
            using var content = new StringContent(jsonGovde, Encoding.UTF8, "application/json");
            string endpoint = $"{SunucuAdresi.TrimEnd('/')}/api/chat";

            using HttpResponseMessage yanit = await _httpClient.PostAsync(endpoint, content, iptal);
            string yanitJson = await yanit.Content.ReadAsStringAsync(iptal);

            if (!yanit.IsSuccessStatusCode)
            {
                return ChatYanitSonucu.Hata(
                    SeciliModel,
                    $"LLM servisi HTTP {(int)yanit.StatusCode} hatası döndürdü: {yanitJson}",
                    kronometre.ElapsedMilliseconds);
            }

            using JsonDocument doc = JsonDocument.Parse(yanitJson);
            if (!doc.RootElement.TryGetProperty("message", out JsonElement msgProp) ||
                !msgProp.TryGetProperty("content", out JsonElement contentProp))
            {
                return ChatYanitSonucu.Hata(
                    SeciliModel,
                    "LLM yanıtında beklenen 'message.content' alanı bulunamadı.",
                    kronometre.ElapsedMilliseconds);
            }

            string asistanYaniti = contentProp.GetString()?.Trim() ?? string.Empty;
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
                $"LLM servisine ({SunucuAdresi}) bağlanılamadı. Ollama'nın çalıştığından ve '{SeciliModel}' modelinin yüklü olduğundan emin olun.\nAyrıntı: {ex.Message}",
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

    private static List<string> VarsayilanModeller() => new()
    {
        "llama3.2",
        "qwen2.5:7b",
        "gemma2:9b",
        "mistral",
        "phi3"
    };
}
