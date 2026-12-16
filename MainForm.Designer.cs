#nullable enable
using System.Drawing;
using System.Windows.Forms;

namespace YMH219_Chatbot;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;

    private MenuStrip _menuStrip = null!;
    private ToolStripMenuItem _menuDosya = null!;
    private ToolStripMenuItem _menuTxtDisaAktar = null!;
    private ToolStripMenuItem _menuSohbetTemizle = null!;
    private ToolStripMenuItem _menuCikis = null!;
    private ToolStripMenuItem _menuBaglanti = null!;
    private ToolStripMenuItem _menuModelleriYenile = null!;
    private ToolStripMenuItem _menuHakkinda = null!;

    private Panel _headerPanel = null!;
    private Label _lblBaslik = null!;
    private Label _lblAltBaslik = null!;
    private Label _lblBaglantiRozet = null!;
    private Button _btnTemizle = null!;
    private Button _btnDisaAktar = null!;

    private SplitContainer _splitAna = null!;

    // Sol Panel: Sağlayıcı, Model, API Anahtarı ve Sistem Talimatı (Rol) Ayarları
    private ComboBox _cmbSaglayici = null!;
    private TextBox _txtSunucu = null!;
    private TextBox _txtApiAnahtari = null!;
    private Button _btnAyarKaydet = null!;
    private ComboBox _cmbModel = null!;
    private Button _btnModelleriYenile = null!;
    private ComboBox _cmbRol = null!;
    private TextBox _txtSistemTalimati = null!;
    private Label _lblBaglamSayaci = null!;

    // Sağ Panel: Sohbet Akışı + Mesaj Gönderme Alanı
    private FlowLayoutPanel _pnlSohbetAkisi = null!;
    private ProgressBar _progressBar = null!;
    private TextBox _txtMesaj = null!;
    private Button _btnGonder = null!;

    private StatusStrip _statusStrip = null!;
    private ToolStripStatusLabel _lblDurum = null!;
    private ToolStripStatusLabel _lblSure = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        SuspendLayout();

        Text = "YMH219 — LLM ile Sohbet Botu (Chatbot • Ollama Web API)";
        Size = new Size(1180, 800);
        MinimumSize = new Size(940, 640);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(241, 245, 249);
        Font = new Font("Segoe UI", 9.5F);

        OlusturMenuStrip();
        OlusturHeaderPanel();
        OlusturStatusStrip();
        OlusturAnaSplitContainer();

        Controls.Add(_splitAna);
        Controls.Add(_headerPanel);
        Controls.Add(_menuStrip);
        Controls.Add(_statusStrip);
        MainMenuStrip = _menuStrip;

        ResumeLayout(false);
        PerformLayout();
    }

    private void OlusturMenuStrip()
    {
        _menuStrip = new MenuStrip
        {
            BackColor = Color.White,
            ForeColor = Color.FromArgb(30, 41, 59),
            Font = new Font("Segoe UI Semibold", 9.25F),
            Padding = new Padding(8, 3, 0, 3)
        };

        _menuDosya = new ToolStripMenuItem("📁 &Sohbet");
        _menuTxtDisaAktar = new ToolStripMenuItem("📄 Sohbet Geçmişini .TXT Olarak Dışa Aktar...", null, (_, _) => TxtDisaAktarDialog());
        _menuSohbetTemizle = new ToolStripMenuItem("🗑️ Yeni Sohbet / Geçmişi Temizle", null, (_, _) => SohbetiTemizleKomutu());
        _menuCikis = new ToolStripMenuItem("🚪 Çıkış", null, (_, _) => Close());
        _menuDosya.DropDownItems.AddRange(new ToolStripItem[]
        {
            _menuTxtDisaAktar,
            _menuSohbetTemizle,
            new ToolStripSeparator(),
            _menuCikis
        });

        _menuBaglanti = new ToolStripMenuItem("🔌 &LLM & Yardım");
        _menuModelleriYenile = new ToolStripMenuItem("🔄 Ollama Modellerini Yenile", null, async (_, _) => await ModelleriYukleAsync());
        _menuHakkinda = new ToolStripMenuItem("ℹ️ Uygulama Hakkında", null, (_, _) => HakkindaGoster());
        _menuBaglanti.DropDownItems.AddRange(new ToolStripItem[]
        {
            _menuModelleriYenile,
            new ToolStripSeparator(),
            _menuHakkinda
        });

        _menuStrip.Items.AddRange(new ToolStripItem[] { _menuDosya, _menuBaglanti });
    }

    private void OlusturHeaderPanel()
    {
        _headerPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 68,
            BackColor = Color.FromArgb(15, 23, 42),
            Padding = new Padding(16, 10, 16, 10)
        };

        _lblBaslik = new Label
        {
            Text = "🤖 YMH219 — LLM ile Sohbet Botu (Chatbot)",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            ForeColor = Color.White,
            AutoSize = true,
            Location = new Point(16, 8)
        };

        _lblAltBaslik = new Label
        {
            Text = "HttpClient POST • System.Text.Json • Konuşma Bağlamı (Context) • Sistem Rolü • Ollama Yerel LLM",
            Font = new Font("Segoe UI", 8.5F),
            ForeColor = Color.FromArgb(148, 163, 184),
            AutoSize = true,
            Location = new Point(18, 40)
        };

        var sagFlow = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            AutoSize = true,
            WrapContents = false,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 8, 0, 0)
        };

        _lblBaglantiRozet = new Label
        {
            Text = "🟡 Kontrol ediliyor...",
            Font = new Font("Segoe UI Semibold", 8.75F),
            ForeColor = Color.White,
            BackColor = Color.FromArgb(71, 85, 105),
            AutoSize = true,
            Padding = new Padding(10, 6, 10, 6),
            Margin = new Padding(0, 1, 8, 1)
        };

        _btnDisaAktar = new Button
        {
            Text = "📄 .TXT Kaydet",
            Size = new Size(112, 32),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(51, 65, 85),
            ForeColor = Color.White,
            Font = new Font("Segoe UI Semibold", 8.75F),
            Margin = new Padding(0, 0, 6, 0),
            Cursor = Cursors.Hand
        };
        _btnDisaAktar.FlatAppearance.BorderSize = 0;
        _btnDisaAktar.Click += (_, _) => TxtDisaAktarDialog();

        _btnTemizle = new Button
        {
            Text = "🗑️ Temizle",
            Size = new Size(98, 32),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(185, 28, 28),
            ForeColor = Color.White,
            Font = new Font("Segoe UI Semibold", 8.75F),
            Margin = new Padding(0),
            Cursor = Cursors.Hand
        };
        _btnTemizle.FlatAppearance.BorderSize = 0;
        _btnTemizle.Click += (_, _) => SohbetiTemizleKomutu();

        sagFlow.Controls.Add(_lblBaglantiRozet);
        sagFlow.Controls.Add(_btnDisaAktar);
        sagFlow.Controls.Add(_btnTemizle);

        _headerPanel.Controls.Add(sagFlow);
        _headerPanel.Controls.Add(_lblBaslik);
        _headerPanel.Controls.Add(_lblAltBaslik);
    }

    private void OlusturAnaSplitContainer()
    {
        _splitAna = new SplitContainer
        {
            Dock = DockStyle.Fill,
            SplitterDistance = 320,
            SplitterWidth = 8,
            BackColor = Color.FromArgb(226, 232, 240),
            Padding = new Padding(10)
        };

        OlusturSolAyarPaneli(_splitAna.Panel1);
        OlusturSagSohbetPaneli(_splitAna.Panel2);
    }

    private void OlusturSolAyarPaneli(SplitterPanel solPanel)
    {
        solPanel.BackColor = Color.White;
        solPanel.Padding = new Padding(14);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 13
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));  // Başlık
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));  // Sağlayıcı label
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));  // Sağlayıcı combo
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));  // Sunucu label
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));  // Sunucu textbox
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));  // API Anahtarı label
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));  // API Anahtarı + Kaydet
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));  // Model label
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));  // Model combo + yenile
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));  // Rol label
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));  // Rol combo
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));  // Sistem talimatı
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));  // Bağlam sayacı

        var lblAyarBaslik = new Label
        {
            Text = "⚙️ Sağlayıcı, Model & Bağlam",
            Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 41, 59),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        };

        var lblSaglayici = new Label
        {
            Text = "LLM Sağlayıcı:",
            Font = new Font("Segoe UI Semibold", 8.75F),
            ForeColor = Color.FromArgb(71, 85, 105),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.BottomLeft
        };

        _cmbSaglayici = new ComboBox
        {
            Dock = DockStyle.Fill,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI", 9.25F),
            Margin = new Padding(0, 3, 0, 3)
        };
        _cmbSaglayici.SelectedIndexChanged += CmbSaglayici_SelectedIndexChanged;

        var lblSunucu = new Label
        {
            Text = "Sunucu / API Endpoint URL:",
            Font = new Font("Segoe UI Semibold", 8.75F),
            ForeColor = Color.FromArgb(71, 85, 105),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.BottomLeft
        };

        _txtSunucu = new TextBox
        {
            Text = "http://localhost:11434",
            Dock = DockStyle.Fill,
            Font = new Font("Consolas", 9F),
            Margin = new Padding(0, 3, 0, 3)
        };

        var lblApi = new Label
        {
            Text = "API Anahtarı (Yalnızca Bulut — Yerel Saklanır):",
            Font = new Font("Segoe UI Semibold", 8.75F),
            ForeColor = Color.FromArgb(71, 85, 105),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.BottomLeft
        };

        var apiRow = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Margin = new Padding(0, 2, 0, 2)
        };
        apiRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        apiRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 78F));

        _txtApiAnahtari = new TextBox
        {
            Dock = DockStyle.Fill,
            PasswordChar = '*',
            PlaceholderText = "sk-... / gsk_... / AIza...",
            Font = new Font("Consolas", 9F),
            Margin = new Padding(0, 3, 4, 3),
            Enabled = false
        };

        _btnAyarKaydet = new Button
        {
            Text = "💾 Kaydet",
            Dock = DockStyle.Fill,
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(37, 99, 235),
            ForeColor = Color.White,
            Font = new Font("Segoe UI Semibold", 8.5F),
            Margin = new Padding(2, 2, 0, 3),
            Cursor = Cursors.Hand
        };
        _btnAyarKaydet.FlatAppearance.BorderSize = 0;
        _btnAyarKaydet.Click += (_, _) => YerelAyarlariKaydetKomutu();

        apiRow.Controls.Add(_txtApiAnahtari, 0, 0);
        apiRow.Controls.Add(_btnAyarKaydet, 1, 0);

        var lblModel = new Label
        {
            Text = "Kullanılacak LLM Modeli:",
            Font = new Font("Segoe UI Semibold", 8.75F),
            ForeColor = Color.FromArgb(71, 85, 105),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.BottomLeft
        };

        var modelRow = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Margin = new Padding(0, 2, 0, 2)
        };
        modelRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        modelRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 40F));

        _cmbModel = new ComboBox
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9.25F),
            Margin = new Padding(0, 3, 4, 3)
        };

        _btnModelleriYenile = new Button
        {
            Text = "🔄",
            Dock = DockStyle.Fill,
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(241, 245, 249),
            ForeColor = Color.FromArgb(30, 41, 59),
            Margin = new Padding(2, 2, 0, 3),
            Cursor = Cursors.Hand
        };
        _btnModelleriYenile.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        _btnModelleriYenile.Click += async (_, _) => await ModelleriYukleAsync();

        modelRow.Controls.Add(_cmbModel, 0, 0);
        modelRow.Controls.Add(_btnModelleriYenile, 1, 0);

        var lblRol = new Label
        {
            Text = "Bot Rolü (Sistem Talimatı):",
            Font = new Font("Segoe UI Semibold", 8.75F),
            ForeColor = Color.FromArgb(71, 85, 105),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.BottomLeft
        };

        _cmbRol = new ComboBox
        {
            Dock = DockStyle.Fill,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI", 9.25F),
            Margin = new Padding(0, 3, 0, 3)
        };
        _cmbRol.SelectedIndexChanged += CmbRol_SelectedIndexChanged;

        _txtSistemTalimati = new TextBox
        {
            Dock = DockStyle.Fill,
            Multiline = true,
            ScrollBars = ScrollBars.Vertical,
            Font = new Font("Segoe UI", 8.75F),
            BackColor = Color.FromArgb(248, 250, 252),
            ForeColor = Color.FromArgb(30, 41, 59),
            BorderStyle = BorderStyle.FixedSingle,
            Margin = new Padding(0, 5, 0, 5)
        };

        _lblBaglamSayaci = new Label
        {
            Text = "🧠 Aktif Bağlam: 0 mesaj",
            Font = new Font("Segoe UI Semibold", 9F),
            ForeColor = Color.FromArgb(37, 99, 235),
            BackColor = Color.FromArgb(239, 246, 255),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter
        };

        layout.Controls.Add(lblAyarBaslik, 0, 0);
        layout.Controls.Add(lblSaglayici, 0, 1);
        layout.Controls.Add(_cmbSaglayici, 0, 2);
        layout.Controls.Add(lblSunucu, 0, 3);
        layout.Controls.Add(_txtSunucu, 0, 4);
        layout.Controls.Add(lblApi, 0, 5);
        layout.Controls.Add(apiRow, 0, 6);
        layout.Controls.Add(lblModel, 0, 7);
        layout.Controls.Add(modelRow, 0, 8);
        layout.Controls.Add(lblRol, 0, 9);
        layout.Controls.Add(_cmbRol, 0, 10);
        layout.Controls.Add(_txtSistemTalimati, 0, 11);
        layout.Controls.Add(_lblBaglamSayaci, 0, 12);

        solPanel.Controls.Add(layout);
    }

    private void OlusturSagSohbetPaneli(SplitterPanel sagPanel)
    {
        sagPanel.BackColor = Color.White;
        sagPanel.Padding = new Padding(12);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 6F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 74F));

        _pnlSohbetAkisi = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            BackColor = Color.FromArgb(248, 250, 252),
            Padding = new Padding(12)
        };
        _pnlSohbetAkisi.SizeChanged += (_, _) => BaloncukGenislikleriniGuncelle();

        _progressBar = new ProgressBar
        {
            Dock = DockStyle.Fill,
            Style = ProgressBarStyle.Marquee,
            MarqueeAnimationSpeed = 25,
            Visible = false
        };

        var girisTablo = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Margin = new Padding(0, 6, 0, 0)
        };
        girisTablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        girisTablo.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));

        _txtMesaj = new TextBox
        {
            Dock = DockStyle.Fill,
            Multiline = true,
            ScrollBars = ScrollBars.Vertical,
            Font = new Font("Segoe UI", 10.5F),
            BackColor = Color.FromArgb(248, 250, 252),
            BorderStyle = BorderStyle.FixedSingle,
            PlaceholderText = "Mesajınızı yazın... (Göndermek için Enter, alt satır için Shift+Enter)"
        };
        _txtMesaj.KeyDown += TxtMesaj_KeyDown;

        _btnGonder = new Button
        {
            Text = "📤 Gönder",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI Semibold", 10.5F),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(37, 99, 235),
            ForeColor = Color.White,
            Margin = new Padding(8, 0, 0, 0),
            Cursor = Cursors.Hand
        };
        _btnGonder.FlatAppearance.BorderSize = 0;
        _btnGonder.Click += async (_, _) => await MesajGonderKomutuAsync();

        girisTablo.Controls.Add(_txtMesaj, 0, 0);
        girisTablo.Controls.Add(_btnGonder, 1, 0);

        layout.Controls.Add(_pnlSohbetAkisi, 0, 0);
        layout.Controls.Add(_progressBar, 0, 1);
        layout.Controls.Add(girisTablo, 0, 2);

        sagPanel.Controls.Add(layout);
    }

    private void OlusturStatusStrip()
    {
        _statusStrip = new StatusStrip
        {
            BackColor = Color.FromArgb(226, 232, 240)
        };

        _lblDurum = new ToolStripStatusLabel
        {
            Text = "✅ Hazır — Mesajınızı yazıp gönderebilirsiniz.",
            Spring = true,
            TextAlign = ContentAlignment.MiddleLeft,
            ForeColor = Color.FromArgb(30, 41, 59)
        };

        _lblSure = new ToolStripStatusLabel
        {
            Text = "⏱️ Son Yanıt: -",
            ForeColor = Color.FromArgb(71, 85, 105),
            Font = new Font("Consolas", 8.75F)
        };

        _statusStrip.Items.AddRange(new ToolStripItem[] { _lblDurum, _lblSure });
    }
}
