namespace YMH219_Chatbot.Models;

/// <summary>
/// Desteklenen yerel ve bulut tabanlı LLM sağlayıcılarını tanımlar.
/// </summary>
public enum SaglayiciTuru
{
    YerelOllama,
    BulutOpenAIUyumlu
}

public sealed class LlmSaglayiciSecenegi
{
    public string Ad { get; }
    public SaglayiciTuru Tur { get; }
    public string VarsayilanUrl { get; }
    public string[] OnerilenModeller { get; }

    public LlmSaglayiciSecenegi(string ad, SaglayiciTuru tur, string varsayilanUrl, string[] onerilenModeller)
    {
        Ad = ad;
        Tur = tur;
        VarsayilanUrl = varsayilanUrl;
        OnerilenModeller = onerilenModeller;
    }

    public override string ToString() => Ad;

    public static readonly IReadOnlyList<LlmSaglayiciSecenegi> Liste = new List<LlmSaglayiciSecenegi>
    {
        new("🖥️ Yerel Ollama (Anahtarsız)",
            SaglayiciTuru.YerelOllama,
            "http://localhost:11434",
            new[] { "llama3.2", "qwen2.5:7b", "gemma2:9b", "mistral", "phi3" }),

        new("⚡ Groq Cloud API (Ücretsiz / Hızlı)",
            SaglayiciTuru.BulutOpenAIUyumlu,
            "https://api.groq.com/openai/v1/chat/completions",
            new[] { "llama-3.3-70b-versatile", "llama-3.1-8b-instant", "gemma2-9b-it", "mixtral-8x7b-32768" }),

        new("✨ Google Gemini API (OpenAI Uyumlu)",
            SaglayiciTuru.BulutOpenAIUyumlu,
            "https://generativelanguage.googleapis.com/v1beta/openai/chat/completions",
            new[] { "gemini-2.5-flash", "gemini-2.5-pro", "gemini-2.0-flash" }),

        new("🌐 OpenAI / OpenRouter (Özel URL)",
            SaglayiciTuru.BulutOpenAIUyumlu,
            "https://api.openai.com/v1/chat/completions",
            new[] { "gpt-4o-mini", "gpt-4o", "openai/gpt-oss-20b" })
    };
}

/// <summary>
/// .gitignore ile hariç tutulan appsettings.local.json dosyasında saklanan yerel kullanıcı ayarları.
/// </summary>
public sealed class YerelAyarlar
{
    public int SeciliSaglayiciIndeksi { get; set; }
    public string SunucuVeyaEndpointUrl { get; set; } = "http://localhost:11434";
    public string SeciliModel { get; set; } = "llama3.2";
    public string ApiAnahtari { get; set; } = string.Empty;
}
