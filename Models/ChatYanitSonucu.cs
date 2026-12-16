namespace YMH219_Chatbot.Models;

/// <summary>
/// LLM servis çağrısının sonucunu, token/süre bilgisini ve varsa hata mesajını taşır.
/// </summary>
public sealed class ChatYanitSonucu
{
    public bool Basarili { get; init; }
    public string YanitMetni { get; init; } = string.Empty;
    public string KullanilanModel { get; init; } = string.Empty;
    public long SureMs { get; init; }
    public string? HataMesaji { get; init; }

    public static ChatYanitSonucu Hata(string model, string hataMesaji, long sureMs = 0)
        => new()
        {
            Basarili = false,
            KullanilanModel = model,
            HataMesaji = hataMesaji,
            SureMs = sureMs
        };
}
