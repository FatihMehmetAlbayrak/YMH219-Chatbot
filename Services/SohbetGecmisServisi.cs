using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using YMH219_Chatbot.Models;

namespace YMH219_Chatbot.Services;

/// <summary>
/// Sohbet geçmişini JSON dosyasında kalıcı olarak saklayan ve .txt olarak dışa aktaran servis sınıfı.
/// </summary>
public class SohbetGecmisServisi
{
    private readonly JsonSerializerOptions _jsonSecenekleri;
    public string DosyaYolu { get; }

    public SohbetGecmisServisi(string? ozelDosyaYolu = null)
    {
        string veriKlasoru = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
        Directory.CreateDirectory(veriKlasoru);

        DosyaYolu = string.IsNullOrWhiteSpace(ozelDosyaYolu)
            ? Path.Combine(veriKlasoru, "sohbet_gecmisi.json")
            : ozelDosyaYolu;

        _jsonSecenekleri = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
        };
    }

    public List<SohbetMesaji> Yukle()
    {
        try
        {
            if (!File.Exists(DosyaYolu))
            {
                return new List<SohbetMesaji>();
            }

            using var reader = new StreamReader(DosyaYolu, Encoding.UTF8);
            string json = reader.ReadToEnd();
            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<SohbetMesaji>();
            }

            return JsonSerializer.Deserialize<List<SohbetMesaji>>(json, _jsonSecenekleri) ?? new List<SohbetMesaji>();
        }
        catch
        {
            return new List<SohbetMesaji>();
        }
    }

    public void Kaydet(IEnumerable<SohbetMesaji> mesajlar)
    {
        string? klasor = Path.GetDirectoryName(DosyaYolu);
        if (!string.IsNullOrEmpty(klasor))
        {
            Directory.CreateDirectory(klasor);
        }

        string json = JsonSerializer.Serialize(mesajlar, _jsonSecenekleri);
        using var writer = new StreamWriter(DosyaYolu, append: false, Encoding.UTF8);
        writer.Write(json);
    }

    public void TxtOlarakDisaAktar(IEnumerable<SohbetMesaji> mesajlar, string hedefDosyaYolu)
    {
        var sb = new StringBuilder();
        sb.AppendLine("========================================================================");
        sb.AppendLine("  YMH219 — LLM İLE SOHBET BOTU (CHATBOT) KONUŞMA GEÇMİŞİ");
        sb.AppendLine($"  Dışa Aktarım Tarihi: {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
        sb.AppendLine("========================================================================");
        sb.AppendLine();

        foreach (var m in mesajlar)
        {
            string kim = m.Rol == "user" ? "KULLANICI" : $"ASİSTAN ({m.ModelAdi ?? "LLM"})";
            sb.AppendLine($"[{m.Zaman:dd.MM.yyyy HH:mm:ss}] {kim}:");
            sb.AppendLine(m.Icerik);
            sb.AppendLine("------------------------------------------------------------------------");
        }

        using var writer = new StreamWriter(hedefDosyaYolu, append: false, Encoding.UTF8);
        writer.Write(sb.ToString());
    }
}
