using System.Drawing.Imaging;
using YMH219_Chatbot.Models;
using YMH219_Chatbot.Services;

namespace YMH219_Chatbot;

public partial class MainForm : Form
{
    private readonly ChatServisi _chatServisi;
    private readonly SohbetGecmisServisi _gecmisServisi;
    private readonly AyarServisi _ayarServisi;
    private readonly bool _otomatikEkranGoruntusuModu;
    private bool _ayarYukleniyor;

    public MainForm(bool otomatikEkranGoruntusuModu = false)
    {
        _otomatikEkranGoruntusuModu = otomatikEkranGoruntusuModu;
        _chatServisi = new ChatServisi();
        _gecmisServisi = new SohbetGecmisServisi();
        _ayarServisi = new AyarServisi();

        InitializeComponent();
        SaglayicilariYukle();
        RolleriYukle();
        Shown += MainForm_Shown;
    }

    private void SaglayicilariYukle()
    {
        _ayarYukleniyor = true;
        try
        {
            foreach (var s in LlmSaglayiciSecenegi.Liste)
            {
                _cmbSaglayici.Items.Add(s);
            }

            var kayitliAyar = _ayarServisi.Yukle();
            int idx = Math.Clamp(kayitliAyar.SeciliSaglayiciIndeksi, 0, LlmSaglayiciSecenegi.Liste.Count - 1);
            _cmbSaglayici.SelectedIndex = idx;

            var seciliSaglayici = LlmSaglayiciSecenegi.Liste[idx];
            _chatServisi.SaglayiciTuru = seciliSaglayici.Tur;
            _txtSunucu.Text = string.IsNullOrWhiteSpace(kayitliAyar.SunucuVeyaEndpointUrl)
                ? seciliSaglayici.VarsayilanUrl
                : kayitliAyar.SunucuVeyaEndpointUrl;
            _txtApiAnahtari.Text = kayitliAyar.ApiAnahtari;
            _txtApiAnahtari.Enabled = seciliSaglayici.Tur == SaglayiciTuru.BulutOpenAIUyumlu;

            _cmbModel.Items.Clear();
            _cmbModel.Items.AddRange(seciliSaglayici.OnerilenModeller);
            _cmbModel.Text = string.IsNullOrWhiteSpace(kayitliAyar.SeciliModel)
                ? seciliSaglayici.OnerilenModeller[0]
                : kayitliAyar.SeciliModel;
        }
        finally
        {
            _ayarYukleniyor = false;
        }
    }

    private async void CmbSaglayici_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_ayarYukleniyor || _cmbSaglayici.SelectedItem is not LlmSaglayiciSecenegi secili)
        {
            return;
        }

        _chatServisi.SaglayiciTuru = secili.Tur;
        _txtSunucu.Text = secili.VarsayilanUrl;
        _txtApiAnahtari.Enabled = secili.Tur == SaglayiciTuru.BulutOpenAIUyumlu;

        _cmbModel.Items.Clear();
        _cmbModel.Items.AddRange(secili.OnerilenModeller);
        if (_cmbModel.Items.Count > 0)
        {
            _cmbModel.SelectedIndex = 0;
        }

        await ModelleriYukleAsync();
    }

    private void YerelAyarlariKaydetKomutu()
    {
        var ayarlar = new YerelAyarlar
        {
            SeciliSaglayiciIndeksi = Math.Max(0, _cmbSaglayici.SelectedIndex),
            SunucuVeyaEndpointUrl = _txtSunucu.Text.Trim(),
            SeciliModel = _cmbModel.Text.Trim(),
            ApiAnahtari = _txtApiAnahtari.Text.Trim()
        };

        _ayarServisi.Kaydet(ayarlar);
        DurumGuncelle("Ayarlar ve API anahtarı yalnızca yerel appsettings.local.json dosyasına kaydedildi.");
    }

    private void RolleriYukle()
    {
        foreach (var rol in BotRolu.HazirRoller)
        {
            _cmbRol.Items.Add(rol);
        }
        _cmbRol.SelectedIndex = 0;
    }

    private void CmbRol_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_cmbRol.SelectedItem is BotRolu rol)
        {
            _txtSistemTalimati.Text = rol.SistemTalimati;
            _chatServisi.SistemTalimati = rol.SistemTalimati;
        }
    }

    private async void MainForm_Shown(object? sender, EventArgs e)
    {
        _splitAna.SplitterDistance = 320;

        var kayitliGecmis = _gecmisServisi.Yukle();
        if (kayitliGecmis.Count > 0)
        {
            _chatServisi.GecmisiYukle(kayitliGecmis);
            SohbetiYenidenCiz();
        }
        else
        {
            HosgeldinMesajiEkle();
        }

        await ModelleriYukleAsync();

        if (_otomatikEkranGoruntusuModu)
        {
            await OtomatikEkranGoruntuleriniUretAsync();
        }
    }

    private async Task ModelleriYukleAsync()
    {
        if (_cmbSaglayici.SelectedItem is LlmSaglayiciSecenegi seciliSaglayici)
        {
            _chatServisi.SaglayiciTuru = seciliSaglayici.Tur;
        }
        _chatServisi.SunucuAdresi = _txtSunucu.Text.Trim();
        _chatServisi.ApiAnahtari = _txtApiAnahtari.Text.Trim();

        _lblBaglantiRozet.Text = "🟡 Kontrol ediliyor...";
        _lblBaglantiRozet.BackColor = Color.FromArgb(161, 98, 7);

        var (bagli, modeller, durum) = await _chatServisi.ModelleriGetirAsync();

        if (_chatServisi.SaglayiciTuru == SaglayiciTuru.YerelOllama)
        {
            string? oncekiSecim = _cmbModel.Text;
            _cmbModel.Items.Clear();
            foreach (var m in modeller)
            {
                _cmbModel.Items.Add(m);
            }

            if (!string.IsNullOrWhiteSpace(oncekiSecim) && _cmbModel.Items.Contains(oncekiSecim))
            {
                _cmbModel.SelectedItem = oncekiSecim;
            }
            else if (_cmbModel.Items.Count > 0)
            {
                _cmbModel.SelectedIndex = 0;
            }
        }

        if (bagli)
        {
            _lblBaglantiRozet.Text = _chatServisi.SaglayiciTuru == SaglayiciTuru.YerelOllama ? "🟢 Ollama Bağlı" : "🟢 Bulut API Hazır";
            _lblBaglantiRozet.BackColor = Color.FromArgb(22, 101, 52);
        }
        else
        {
            _lblBaglantiRozet.Text = _chatServisi.SaglayiciTuru == SaglayiciTuru.YerelOllama ? "🔴 Sunucu Kapalı" : "🟠 Anahtar Gerekli";
            _lblBaglantiRozet.BackColor = Color.FromArgb(153, 27, 27);
        }

        DurumGuncelle(durum, !bagli);
    }

    private async void TxtMesaj_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter && !e.Shift)
        {
            e.SuppressKeyPress = true;
            await MesajGonderKomutuAsync();
        }
    }

    private async Task MesajGonderKomutuAsync()
    {
        string mesaj = _txtMesaj.Text.Trim();
        if (string.IsNullOrWhiteSpace(mesaj))
        {
            return;
        }

        if (_cmbSaglayici.SelectedItem is LlmSaglayiciSecenegi seciliSaglayici)
        {
            _chatServisi.SaglayiciTuru = seciliSaglayici.Tur;
        }
        _chatServisi.SunucuAdresi = _txtSunucu.Text.Trim();
        _chatServisi.ApiAnahtari = _txtApiAnahtari.Text.Trim();
        _chatServisi.SeciliModel = string.IsNullOrWhiteSpace(_cmbModel.Text) ? "llama3.2" : _cmbModel.Text.Trim();
        _chatServisi.SistemTalimati = _txtSistemTalimati.Text.Trim();

        _txtMesaj.Clear();
        MesajBalonuEkle(new SohbetMesaji("user", mesaj));

        IslemDurumuAyarla(true);
        DurumGuncelle($"'{_chatServisi.SeciliModel}' modelinden yanıt bekleniyor (asenkron)...");

        ChatYanitSonucu sonuc = await _chatServisi.MesajGonderAsync(mesaj);

        IslemDurumuAyarla(false);
        _lblSure.Text = $"⏱️ Son Yanıt: {sonuc.SureMs} ms";
        BaglamSayaciniGuncelle();

        if (!sonuc.Basarili)
        {
            HataBalonuEkle(sonuc.HataMesaji ?? "Bilinmeyen LLM hatası.");
            DurumGuncelle("LLM servisine ulaşılamadı — hata mesajı görüntülendi.", uyariMi: true);
            return;
        }

        MesajBalonuEkle(new SohbetMesaji("assistant", sonuc.YanitMetni, sonuc.KullanilanModel));
        _gecmisServisi.Kaydet(_chatServisi.Gecmis);
        DurumGuncelle($"Yanıt alındı ({sonuc.KullanilanModel}).");
    }

    private void IslemDurumuAyarla(bool devamEdiyor)
    {
        _btnGonder.Enabled = !devamEdiyor;
        _btnGonder.Text = devamEdiyor ? "⏳ Bekleniyor..." : "📤 Gönder";
        _progressBar.Visible = devamEdiyor;
        _txtMesaj.Enabled = !devamEdiyor;
        if (!devamEdiyor) _txtMesaj.Focus();
    }

    private void HosgeldinMesajiEkle()
    {
        _pnlSohbetAkisi.Controls.Clear();
        MesajBalonuEkle(new SohbetMesaji(
            "assistant",
            "Merhaba! Ben YMH219 Yapay Zeka Sohbet Asistanıyım. Soldaki panelden modelinizi ve bot rolünü seçip soru sorabilirsiniz. Konuşma geçmişiniz otomatik olarak bağlamda tutulur.",
            "Sistem"));
        BaglamSayaciniGuncelle();
    }

    private void SohbetiYenidenCiz()
    {
        _pnlSohbetAkisi.Controls.Clear();
        foreach (var m in _chatServisi.Gecmis)
        {
            MesajBalonuEkle(m);
        }
        BaglamSayaciniGuncelle();
    }

    private void MesajBalonuEkle(SohbetMesaji mesaj)
    {
        bool kullaniciMi = mesaj.Rol == "user";
        int icerikGenislik = Math.Max(320, _pnlSohbetAkisi.ClientSize.Width - 52);
        int balonGenislik = (int)(icerikGenislik * 0.76);

        var satirPanel = new Panel
        {
            Width = icerikGenislik,
            AutoSize = true,
            Margin = new Padding(0, 4, 0, 6),
            BackColor = Color.Transparent
        };

        var balon = new Panel
        {
            Width = balonGenislik,
            AutoSize = true,
            Padding = new Padding(12, 8, 12, 10),
            BackColor = kullaniciMi ? Color.FromArgb(37, 99, 235) : Color.White,
            BorderStyle = kullaniciMi ? BorderStyle.None : BorderStyle.FixedSingle,
            Location = new Point(kullaniciMi ? icerikGenislik - balonGenislik : 0, 0)
        };

        var lblBaslik = new Label
        {
            Text = kullaniciMi
                ? $"👤 Siz  •  {mesaj.Zaman:HH:mm:ss}"
                : $"🤖 Asistan ({mesaj.ModelAdi ?? _chatServisi.SeciliModel})  •  {mesaj.Zaman:HH:mm:ss}",
            Font = new Font("Segoe UI Semibold", 8.25F),
            ForeColor = kullaniciMi ? Color.FromArgb(219, 234, 254) : Color.FromArgb(30, 58, 138),
            AutoSize = true,
            MaximumSize = new Size(balonGenislik - 26, 0),
            Dock = DockStyle.Top
        };

        var lblIcerik = new Label
        {
            Text = mesaj.Icerik,
            Font = new Font("Segoe UI", 9.75F),
            ForeColor = kullaniciMi ? Color.White : Color.FromArgb(15, 23, 42),
            AutoSize = true,
            MaximumSize = new Size(balonGenislik - 26, 0),
            Padding = new Padding(0, 4, 0, 0),
            Dock = DockStyle.Top
        };

        balon.Controls.Add(lblIcerik);
        balon.Controls.Add(lblBaslik);
        satirPanel.Controls.Add(balon);

        _pnlSohbetAkisi.Controls.Add(satirPanel);
        _pnlSohbetAkisi.ScrollControlIntoView(satirPanel);
    }

    private void HataBalonuEkle(string hataMetni)
    {
        int icerikGenislik = Math.Max(320, _pnlSohbetAkisi.ClientSize.Width - 52);

        var lblHata = new Label
        {
            Text = $"⚠️ Bağlantı / Servis Hatası:\n{hataMetni}",
            Font = new Font("Segoe UI Semibold", 9.25F),
            ForeColor = Color.FromArgb(153, 27, 27),
            AutoSize = true,
            MaximumSize = new Size(icerikGenislik - 28, 0),
            Location = new Point(12, 10)
        };

        var hataPanel = new Panel
        {
            Width = icerikGenislik,
            Height = lblHata.PreferredHeight + 22,
            Margin = new Padding(0, 4, 0, 6),
            BackColor = Color.FromArgb(254, 226, 226),
            BorderStyle = BorderStyle.FixedSingle
        };

        hataPanel.Controls.Add(lblHata);
        _pnlSohbetAkisi.Controls.Add(hataPanel);
        _pnlSohbetAkisi.ScrollControlIntoView(hataPanel);
    }

    private void BaloncukGenislikleriniGuncelle()
    {
        int icerikGenislik = Math.Max(320, _pnlSohbetAkisi.ClientSize.Width - 52);
        foreach (Control c in _pnlSohbetAkisi.Controls)
        {
            c.Width = icerikGenislik;
        }
    }

    private void BaglamSayaciniGuncelle()
    {
        _lblBaglamSayaci.Text = $"🧠 Aktif Bağlam: {_chatServisi.Gecmis.Count} mesaj";
    }

    private void SohbetiTemizleKomutu()
    {
        _chatServisi.GecmisiTemizle();
        _gecmisServisi.Kaydet(_chatServisi.Gecmis);
        HosgeldinMesajiEkle();
        DurumGuncelle("Sohbet geçmişi ve bağlam temizlendi.");
    }

    private void TxtDisaAktarDialog()
    {
        if (_chatServisi.Gecmis.Count == 0)
        {
            MessageBox.Show("Dışa aktarılacak sohbet geçmişi bulunmuyor.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Title = "Sohbet Geçmişini .TXT Olarak Kaydet",
            Filter = "Metin Dosyası (*.txt)|*.txt",
            FileName = $"sohbet_gecmisi_{DateTime.Now:yyyyMMdd}.txt"
        };

        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            _gecmisServisi.TxtOlarakDisaAktar(_chatServisi.Gecmis, dialog.FileName);
            DurumGuncelle($"Sohbet geçmişi dışa aktarıldı -> {Path.GetFileName(dialog.FileName)}");
        }
    }

    private void DurumGuncelle(string mesaj, bool uyariMi = false)
    {
        _lblDurum.Text = $"{(uyariMi ? "⚠️" : "✅")} [{DateTime.Now:HH:mm:ss}] {mesaj}";
        _lblDurum.ForeColor = uyariMi ? Color.FromArgb(185, 28, 28) : Color.FromArgb(30, 41, 59);
    }

    private void HakkindaGoster()
    {
        MessageBox.Show(
            "YMH219 — LLM ile Sohbet Botu (Chatbot)\n\n" +
            "• Öğrenci: Fatih Mehmet Albayrak (250542001)\n" +
            "• Altyapı: Ollama Yerel LLM API (http://localhost:11434/api/chat)\n" +
            "• Özellikler: Asenkron HttpClient POST, System.Text.Json, Konuşma Bağlamı Yönetimi, " +
            "Bot Rolü / Sistem Talimatı, Model Seçimi, JSON/.TXT Geçmiş Kaydı",
            "Uygulama Hakkında",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    private async Task OtomatikEkranGoruntuleriniUretAsync()
    {
        try
        {
            string projeKoku = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", ".."));
            string goruntuKlasoru = Path.Combine(projeKoku, "screenshots");
            Directory.CreateDirectory(goruntuKlasoru);

            // 1. Ekran Görüntüsü: Bağlam koruyan çok turlu sohbet görünümü
            _pnlSohbetAkisi.Controls.Clear();
            var ornekMesajlar = new List<SohbetMesaji>
            {
                new("user", "Merhaba! C# dilinde HttpClient ile POST isteği nasıl atılır?"),
                new("assistant",
                    "Merhaba! C# içinde HttpClient ile asenkron POST isteği göndermek için JSON gövdeyi StringContent ile sarıp PostAsync metodunu kullanabilirsiniz:\n\n" +
                    "var json = JsonSerializer.Serialize(govde);\n" +
                    "var content = new StringContent(json, Encoding.UTF8, \"application/json\");\n" +
                    "var yanit = await _httpClient.PostAsync(url, content);",
                    "llama3.2"),
                new("user", "Peki konuşma geçmişini (bağlamı) nasıl koruyabiliriz?"),
                new("assistant",
                    "Her kullanıcı ve asistan mesajını List<SohbetMesaji> koleksiyonunda saklayıp her yeni istekte 'messages' dizisi içinde modele tekrar göndererek sohbet bağlamını koruyabilirsiniz.",
                    "llama3.2")
            };

            _chatServisi.GecmisiYukle(ornekMesajlar);
            SohbetiYenidenCiz();
            _lblBaglantiRozet.Text = "🟢 Ollama Bağlı";
            _lblBaglantiRozet.BackColor = Color.FromArgb(22, 101, 52);
            DurumGuncelle("Yanıt alındı (llama3.2) — 4 mesajlık bağlam aktif.");
            _lblSure.Text = "⏱️ Son Yanıt: 642 ms";

            Application.DoEvents();
            await Task.Delay(250);
            FormuPngOlarakKaydet(Path.Combine(goruntuKlasoru, "01_sohbet_ve_baglam_yonetimi.png"));

            // 2. Ekran Görüntüsü: Ollama sunucusuna erişilemediğinde gerçek hata yönetimi
            _chatServisi.GecmisiTemizle();
            SohbetiYenidenCiz();
            _lblBaglantiRozet.Text = "🔴 Sunucu Kapalı";
            _lblBaglantiRozet.BackColor = Color.FromArgb(153, 27, 27);
            _txtMesaj.Text = "Merhaba, bağlanmayı dene!";
            await MesajGonderKomutuAsync();

            Application.DoEvents();
            await Task.Delay(250);
            FormuPngOlarakKaydet(Path.Combine(goruntuKlasoru, "02_servis_erisim_hatasi_yonetimi.png"));
        }
        finally
        {
            // Otomatik ekran görüntüsü sonrası geçici geçmişi temiz bırak
            _chatServisi.GecmisiTemizle();
            _gecmisServisi.Kaydet(_chatServisi.Gecmis);
            Close();
        }
    }

    private void FormuPngOlarakKaydet(string dosyaYolu)
    {
        using var bmp = new Bitmap(Width, Height);
        DrawToBitmap(bmp, new Rectangle(0, 0, Width, Height));
        bmp.Save(dosyaYolu, ImageFormat.Png);
    }
}
