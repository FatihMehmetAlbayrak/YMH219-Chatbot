# 🤖 YMH219 — LLM ile Sohbet Botu (Chatbot)

[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![Windows Forms](https://img.shields.io/badge/Platform-Windows_Forms-0078D7?logo=windows&logoColor=white)](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/)
[![C#](https://img.shields.io/badge/Language-C%23_13-239120?logo=csharp&logoColor=white)](https://learn.microsoft.com/en-us/dotnet/csharp/)
[![LLM](https://img.shields.io/badge/LLM-Ollama_Local_API-0F766E)](https://ollama.com/)

Bu proje, **Nesne Tabanlı Programlama (YMH 219)** dersi Ek Uygulama Ödevi kapsamında C# ve .NET Windows Forms mimarisi kullanılarak geliştirilmiş bir **Büyük Dil Modeli (LLM) Sohbet Botu (Chatbot)** uygulamasıdır.

Uygulama, yerel bilgisayarda ücretsiz olarak çalışan **Ollama** servisinin `/api/chat` ve `/api/tags` uç noktalarına **`HttpClient`** ile asenkron (`async/await`) POST ve GET istekleri gönderir; konuşma geçmişini **`List<SohbetMesaji>`** koleksiyonunda tutarak çok turlu sohbetlerde bağlamı (context) korur ve tüm sohbet mantığını **`ChatServisi`** sınıfı içinde kapsüller.

---

## 📸 Ekran Görüntüleri

### 1. Çok Turlu Sohbet Akışı, Bağlam Yönetimi ve Bot Rolü Seçimi
Kullanıcı ve asistan mesaj baloncukları, aktif bağlam sayacı (`🧠 Aktif Bağlam: 4 mesaj`), model seçimi (`llama3.2`) ve sistem talimatı paneli:

![Sohbet ve Bağlam Yönetimi](screenshots/01_sohbet_ve_baglam_yonetimi.png)

---

### 2. LLM Servisine Erişilemediğinde Hata Yönetimi
Yerel Ollama servisi kapalı olduğunda veya ağ/bağlantı hatası oluştuğunda (`HttpRequestException`) uygulama çökmeden kullanıcıya anlaşılır bir hata balonu ve durum bildirimi gösterir:

![Servis Erişim Hatası Yönetimi](screenshots/02_servis_erisim_hatasi_yonetimi.png)

---

## 🚀 Uygulamanın Temel Özellikleri

### ✅ Asgari Uygulama Gereksinimleri
- **Mesaj Gönderme ve Yanıt Alma:** Kullanıcı çok satırlı mesaj kutusuna (`Enter` ile gönder, `Shift+Enter` ile alt satır) mesaj yazabilir; yanıtlar sohbet baloncukları hâlinde arayüzde görüntülenir.
- **Konuşma Geçmişi ile Bağlam Koruma:** Tüm kullanıcı ve asistan mesajları `List<SohbetMesaji>` koleksiyonunda saklanır ve her yeni POST isteğinde `messages` dizisi içinde modele tekrar iletilerek önceki mesajların bağlamı korunur.
- **Hibrit LLM Sağlayıcı Desteği (Yerel Ollama + Bulut API):**
  - **Yerel Model (Ollama):** Ücretsiz, API anahtarı gerektirmeyen yerel **Ollama** (`http://localhost:11434/api/chat`).
  - **Bulut API (OpenAI-Uyumlu):** **Groq Cloud**, **Google Gemini (OpenAI Uyumlu)**, **OpenAI** ve **OpenRouter** uç noktaları desteklenir. API anahtarı kaynak koda gömülmez; `.gitignore` ile hariç tutulan yerel `appsettings.local.json` dosyasında saklanır.
- **Kapsüllenmiş Servis Katmanı (`ChatServisi`):** HTTP POST gövdesi hazırlama, `System.Text.Json` ile serileştirme/çözümleme, model listeleme (`/api/tags`) ve istisna yönetimi `ChatServisi` sınıfında kapsüllenmiştir.
- **Çökmesiz Hata Yönetimi:** Ollama servisi kapalı olduğunda, zaman aşımı (`TaskCanceledException`) veya geçersiz JSON yanıtı (`JsonException`) oluştuğunda uygulama kapanmaz; kullanıcıya anlaşılır hata balonu gösterir.

### 🌟 İsteğe Bağlı Geliştirmeler (Bonus Özellikler)
- 🎭 **Bot Rolü / Sistem Talimatı (`BotRolu`):** `🎓 YMH219 C# Ders Asistanı`, `🤖 Genel Amaçlı Asistan`, `🔍 Kod İnceleyici` ve `🇬🇧 İngilizce Pratik Partneri` hazır rolleri veya özelleştirilebilir sistem talimatı (`role: "system"`).
- 🧠 **Kurulu Modelleri Otomatik Listeleme:** `/api/tags` uç noktasından bilgisayarda yüklü Ollama modelleri (`llama3.2`, `qwen2.5:7b`, `gemma2:9b`, `mistral`, `phi3` vb.) çekilip seçilebilir.
- 💾 **Sohbet Geçmişini Kaydetme ve Dışa Aktarma (`SohbetGecmisServisi`):** Konuşma geçmişi `Data/sohbet_gecmisi.json` dosyasında kalıcı olarak saklanır; istenildiğinde `.txt` dosyası olarak dışa aktarılabilir.
- 🗑️ **Yeni Sohbet / Geçmişi Temizleme:** Üst bardaki veya menüdeki `Temizle` komutuyla aktif bağlam ve geçmiş tek tıkla sıfırlanabilir.

---

## 🛠️ Kullanılan Teknolojiler ve NuGet Paketleri

- **Programlama Dili:** C# 13
- **Çalışma Zamanı & SDK:** .NET 10.0 Windows Desktop SDK (`net10.0-windows`)
- **Arayüz Teknolojisi:** Windows Forms (WinForms) — Özel mesaj baloncuklu `FlowLayoutPanel` sohbet akışı
- **Web İstekleri & Asenkron Programlama:** `System.Net.Http.HttpClient` (`PostAsync`, `GetAsync`), `async` / `await`
- **JSON Serileştirme / Çözümleme:** `System.Text.Json` (`JsonSerializer`, `JsonDocument`)
- **LLM Altyapısı:** Ollama Yerel LLM API (`http://localhost:11434`)
- **Harici NuGet Paketi:** Harici üçüncü parti NuGet paketi yoktur; tamamen .NET standart sınıf kütüphaneleri (BCL) ile geliştirilmiştir.

---

## 💻 Kurulum ve Çalıştırma Adımları

### Gereksinimler
- Windows 10 veya Windows 11 işletim sistemi
- [.NET 10.0 SDK](https://dotnet.microsoft.com/download) (veya Visual Studio 2022+ `.NET Masaüstü Geliştirme` iş yükü)
- [Ollama](https://ollama.com/download) (yerel LLM yanıtları için)

### 1. Ollama Kurulumu ve Model İndirme (Yerel LLM)

```bash
# Örnek bir model indirin ve Ollama servisini çalıştırın
ollama pull llama3.2
ollama serve
```

### 2. Projeyi Derleme ve Çalıştırma

```bash
# 1. Depoyu klonlayın
git clone https://github.com/FatihMehmetAlbayrak/YMH219-Chatbot.git
cd YMH219-Chatbot

# 2. Projeyi derleyin
dotnet build

# 3. Uygulamayı çalıştırın
dotnet run
```

*(Alternatif olarak Visual Studio üzerinden `YMH219_Chatbot.csproj` dosyasını açıp `F5` ile çalıştırabilirsiniz.)*

---

## 📁 Proje Dizin Yapısı

```text
YMH219-Chatbot/
├── .gitignore                                     # bin/, obj/, .vs/, Data/ ve gizli dosyaları dışlayan kurallar
├── README.md                                      # Proje dokümantasyonu ve kullanım kılavuzu
├── EkOdev9_Chatbot_Foyu.pdf                       # Ödev yönergesi föyü
├── YMH219_Chatbot.csproj                          # .NET Windows Forms proje dosyası
├── Program.cs                                     # Uygulama giriş noktası (Main)
├── MainForm.cs                                    # Sohbet baloncukları, asenkron olaylar ve hata yönetimi
├── MainForm.Designer.cs                           # Windows Forms kontrolleri ve yerleşim tasarımı
├── Models/
│   ├── SohbetMesaji.cs                            # Mesaj modeli (Rol, İçerik, Zaman) ve BotRolu tanımları
│   └── ChatYanitSonucu.cs                         # LLM yanıt sonucu ve hata durum modeli
├── Services/
│   ├── ChatServisi.cs                             # Ollama POST/GET HttpClient ve bağlam yönetim servisi
│   └── SohbetGecmisServisi.cs                     # JSON kalıcılık ve .txt dışa aktarma servisi
└── screenshots/
    ├── 01_sohbet_ve_baglam_yonetimi.png           # Çok turlu sohbet ve bağlam görünümü
    └── 02_servis_erisim_hatasi_yonetimi.png       # Servis erişim hatası yönetimi görünümü
```

---

## ⚠️ Bilinen Sınırlamalar ve Geliştirme Notları

- **Yerel Sunucu Gereksinimi:** Yanıt alabilmek için bilgisayarda Ollama servisinin (`http://localhost:11434`) çalışır durumda ve seçili modelin indirilmiş olması gerekir; aksi hâlde uygulama bağlantı hatası bildirimi gösterir.
- **Bağlam Penceresi:** Token ve performans dengesi için her POST isteğinde sistem talimatına ek olarak konuşma geçmişindeki son 20 mesaj gönderilir.
- **Platform Bağımlılığı:** Uygulama `System.Windows.Forms` (`net10.0-windows`) kullandığı için Windows işletim sisteminde çalışır.

---

## 👤 Öğrenci Bilgileri

| Bilgi | Değer |
| :--- | :--- |
| **Adı Soyadı** | Fatih Mehmet Albayrak |
| **Öğrenci Numarası** | 250542001 |
| **Ders** | Nesne Tabanlı Programlama (YMH 219) |
| **Ödev** | LLM ile Sohbet Botu (Chatbot) |
| **GitHub Depo Adı** | `YMH219-Chatbot` |
