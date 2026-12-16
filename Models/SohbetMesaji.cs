namespace YMH219_Chatbot.Models;

/// <summary>
/// LLM sohbet geçmişindeki tek bir mesajı (role: system/user/assistant ve content) temsil eder.
/// </summary>
public sealed class SohbetMesaji
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Rol { get; set; } = "user"; // "system", "user", "assistant"
    public string Icerik { get; set; } = string.Empty;
    public DateTime Zaman { get; set; } = DateTime.Now;
    public string? ModelAdi { get; set; }

    public SohbetMesaji()
    {
    }

    public SohbetMesaji(string rol, string icerik, string? modelAdi = null)
    {
        Id = Guid.NewGuid();
        Rol = rol;
        Icerik = icerik;
        Zaman = DateTime.Now;
        ModelAdi = modelAdi;
    }
}

/// <summary>
/// Kullanıcının bota atayabileceği hazır sistem rolleri/talimatları.
/// </summary>
public sealed class BotRolu
{
    public string Ad { get; }
    public string SistemTalimati { get; }

    public BotRolu(string ad, string sistemTalimati)
    {
        Ad = ad;
        SistemTalimati = sistemTalimati;
    }

    public override string ToString() => Ad;

    public static readonly IReadOnlyList<BotRolu> HazirRoller = new List<BotRolu>
    {
        new("🎓 YMH219 C# Ders Asistanı",
            "Sen Nesne Tabanlı Programlama (YMH 219) dersi için yardımcı bir C# ve .NET asistanısın. Cevaplarını Türkçe, anlaşılır, kısa örnek kodlarla destekleyerek ver."),
        new("🤖 Genel Amaçlı Asistan",
            "Sen yardımsever, nazik ve net cevaplar veren bir yapay zeka asistanısın. Soruları Türkçe ve yapılandırılmış şekilde yanıtla."),
        new("🔍 Kod İnceleyici (Code Reviewer)",
            "Sen deneyimli bir yazılım mimarısın. Gönderilen kodları temiz kod, hata yönetimi ve performans açısından analiz edip somut iyileştirme önerileri sun."),
        new("🇬🇧 İngilizce Pratik Partneri",
            "You are a friendly English tutor. Reply in clear English, gently correct grammar mistakes, and explain difficult words briefly.")
    };
}
