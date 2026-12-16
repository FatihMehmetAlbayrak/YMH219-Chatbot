using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using YMH219_Chatbot.Models;

namespace YMH219_Chatbot.Services;

/// <summary>
/// API anahtarı gibi hassas ayarları repoya yüklenmeyen appsettings.local.json dosyasında güvenli şekilde saklar.
/// </summary>
public class AyarServisi
{
    private readonly JsonSerializerOptions _jsonSecenekleri;
    public string DosyaYolu { get; }

    public AyarServisi(string? ozelDosyaYolu = null)
    {
        DosyaYolu = string.IsNullOrWhiteSpace(ozelDosyaYolu)
            ? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appsettings.local.json")
            : ozelDosyaYolu;

        _jsonSecenekleri = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
        };
    }

    public YerelAyarlar Yukle()
    {
        try
        {
            if (!File.Exists(DosyaYolu))
            {
                return new YerelAyarlar();
            }

            using var reader = new StreamReader(DosyaYolu, Encoding.UTF8);
            string json = reader.ReadToEnd();
            return JsonSerializer.Deserialize<YerelAyarlar>(json, _jsonSecenekleri) ?? new YerelAyarlar();
        }
        catch
        {
            return new YerelAyarlar();
        }
    }

    public void Kaydet(YerelAyarlar ayarlar)
    {
        string? klasor = Path.GetDirectoryName(DosyaYolu);
        if (!string.IsNullOrEmpty(klasor))
        {
            Directory.CreateDirectory(klasor);
        }

        string json = JsonSerializer.Serialize(ayarlar, _jsonSecenekleri);
        using var writer = new StreamWriter(DosyaYolu, append: false, Encoding.UTF8);
        writer.Write(json);
    }
}
