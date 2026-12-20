# YMH219 — LLM ile Sohbet Botu

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi. Bilgisayarda çalışan bir büyük dil modeline (LLM)
bağlanıp kullanıcıyla sohbet eden Windows Forms uygulaması. Amaç; servise POST isteği göndermek, konuşma geçmişini
tutarak bağlamı korumak ve sohbet mantığını ayrı bir servis sınıfında toplamaktır.

## Kurulum ve Çalıştırma

**Gereksinimler:** Windows 10/11 ve [.NET 8 SDK](https://dotnet.microsoft.com/download).
Kurulum sırasında internet gerekir, sonrasında uygulama internetsiz çalışır.

1. Depoyu indirin (Code → Download ZIP) ve klasöre çıkarın.
2. **`kurulum.bat`** dosyasına çift tıklayın. Ollama programını kurar ve seçtiğiniz modeli indirir:
   - `gemma3:4b` (3,3 GB, önerilen)
   - `gemma3:1b` (0,8 GB, zayıf bilgisayarlar için; yanıtları daha zayıftır)
3. Uygulamayı başlatın:

```bash
dotnet run --project Chatbot
```

Visual Studio 2022 ile: `Chatbot.sln` → **F5**.

`kurulum.bat` çalışmazsa elle kurulum: [ollama.com/download](https://ollama.com/download) adresinden Ollama'yı kurun,
sonra komut satırında `ollama pull gemma3:4b` yazın.

> **Not:** Model belleğe yüklendiği için ilk yanıt gecikebilir (denemede ilk kurulumdan sonra yaklaşık 1,5 dakika
> sürdü). Sonraki yanıtlar hızlı gelir.

## Model Tercihi

Bulut tabanlı bir API yerine **yerel model** kullanıldı: **Ollama** üzerinde **Gemma 3** (`gemma3:4b`).

- Ücretsizdir ve **API anahtarı gerektirmez**, bu yüzden kodda veya depoda gizli bir bilgi yoktur.
- Mesajlar bilgisayardan dışarı çıkmaz.
- İstek adresi: `POST http://localhost:11434/api/chat`

```json
{"model": "gemma3:4b", "messages": [{"role": "user", "content": "Merhaba"}], "stream": false}
```

## Kullanılan Teknolojiler

- **C# / .NET 8**, **Windows Forms**
- **HttpClient** ile POST isteği, **async/await**
- **System.Text.Json** ile JSON serileştirme ve çözümleme
- **Ollama** (yerel dil modeli sunucusu)
- Ek NuGet paketi kullanılmadı, hepsi .NET ile birlikte gelir.

## Temel Özellikler

- Mesaj yazıp gönderme (Enter gönderir, Shift+Enter alt satıra geçer)
- **Konuşma geçmişi:** önceki mesajlar her istekte modele gönderilir, bot bağlamı korur
- **Rol seçme:** genel asistan, ders asistanı, İngilizce öğretmeni
- **Model seçme:** bilgisayarda yüklü Ollama modelleri listelenir
- Sohbeti **dosyaya kaydetme ve açma** (`.json`); açılan sohbete kaldığı yerden devam edilir
- **Temizle** ile sohbeti ve geçmişi silme
- **Hata yönetimi:** Ollama kapalıysa, model yüklü değilse, yanıt gelmezse veya dosya bozuksa uygulama kapanmaz,
  anlaşılır bir mesaj gösterir. Gönderilemeyen mesaj kutuda kalır.

## Ekran Görüntüleri

**Sohbet** (bot, kullanıcının ilk mesajda söylediği adı hatırlıyor; sohbet dosyadan açıldı)

![Sohbet](screenshots/1_sohbet.png)

**Ollama'ya ulaşılamadığında gösterilen hata**

![Hata mesajı](screenshots/2_ollama_kapali_hatasi.png)

## Proje Yapısı

| Dosya | Görevi |
|-------|--------|
| `MainForm.cs` | Arayüz: mesaj gönderme, sohbeti gösterme, düğmeler, hata mesajları |
| `ChatService.cs` | **Sohbet servisi:** geçmişi tutar, Ollama'ya istek atar, hataları anlaşılır mesaja çevirir |
| `ChatMessage.cs` | Konuşmadaki bir mesaj (rol ve içerik) |
| `OllamaModels.cs` | İstek ve cevap JSON'larının C# karşılıkları |
| `BotRole.cs` | Bot rolleri ve sistem talimatları |
| `ChatFile.cs` | Sohbeti dosyaya kaydeder ve dosyadan okur |
| `ChatException.cs` | Kullanıcıya gösterilecek hata türü |
| `kurulum.bat` | Ollama'yı ve modeli kurar |

## Bilinen Sınırlamalar / Geliştirme Notları

- Küçük bir model kullanıldığı için bot bazen yanlış bilgi verebilir veya bozuk cümle kurabilir.
- Çok uzun sohbetlerde modelin bağlam sınırı dolar ve bot ilk mesajları unutabilir.
- Yanıt tek seferde gelir, kelime kelime yazılmaz (`stream: false`).
- Hız bilgisayara bağlıdır; ekran kartı olmayan bilgisayarlarda daha yavaştır.
- Uygulama eğitim amaçlıdır; zararlı içerik üretmek için kullanılmamalıdır.
- Geliştirme fikri: yanıtın yazılırken parça parça gösterilmesi.

## Öğrenci

- **Ad Soyad:** Emirhan LEVENTER
- **Öğrenci No:** 250542004
