namespace YMH219_Chatbot;

internal static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        bool otomatikEkranGoruntusu = args.Any(a => string.Equals(a, "--auto-screenshot", StringComparison.OrdinalIgnoreCase));
        Application.Run(new MainForm(otomatikEkranGoruntusu));
    }
}
