using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Chatbot;

/// <summary>
/// Sohbet servisi: mesajı bilgisayarda çalışan Ollama'ya gönderir ve botun yanıtını döndürür.
/// Konuşma geçmişini de tutar, böylece bot önceki mesajları dikkate alır.
/// Form, modele nasıl bağlanıldığını bilmez; sadece SendAsync'i çağırır.
/// Bir sorun olursa ChatException fırlatır (mesajı kullanıcıya gösterilebilir).
/// </summary>
public class ChatService
{
    private const string ApiUrl = "http://localhost:11434/api";
    private const string NotConnectedMessage =
        "Ollama'ya bağlanılamadı.\nOllama'nın kurulu ve açık olduğundan emin olun (kurulum için: kurulum.bat).";

    // HttpClient her istekte yeniden oluşturulmaz, tek bir tane kullanılır
    private static readonly HttpClient Client = new HttpClient
    {
        Timeout = TimeSpan.FromMinutes(5)   // model ilk mesajda belleğe yüklendiği için uzun sürebilir
    };

    // Konuşmanın tamamı. Model önceki mesajları kendisi hatırlamaz, her istekte bu liste gönderilir.
    private readonly List<ChatMessage> _history = new List<ChatMessage>();

    public string Model { get; set; } = "gemma3:4b";

    /// <summary>Botun rolü; sistem talimatı olarak her isteğin başına eklenir.</summary>
    public BotRole Role { get; set; } = BotRole.All[0];

    /// <summary>Bilgisayarda yüklü modellerin adlarını getirir.</summary>
    public async Task<List<string>> GetModelsAsync()
    {
        try
        {
            OllamaModelList? list = await Client.GetFromJsonAsync<OllamaModelList>(ApiUrl + "/tags");
            return list?.Models.Select(m => m.Name).ToList() ?? new List<string>();
        }
        catch (Exception ex) when (ex is HttpRequestException || ex is TaskCanceledException || ex is JsonException)
        {
            throw new ChatException(NotConnectedMessage, ex);
        }
    }

    public async Task<string> SendAsync(string text)
    {
        var userMessage = new ChatMessage("user", text);

        var request = new OllamaChatRequest { Model = Model };
        request.Messages.Add(new ChatMessage("system", Role.Instruction));
        request.Messages.AddRange(_history);
        request.Messages.Add(userMessage);

        string answer = await PostAsync(request);

        // Geçmişe ancak yanıt gelince eklenir; hata olursa yarım konuşma kalmaz
        _history.Add(userMessage);
        _history.Add(new ChatMessage("assistant", answer));
        return answer;
    }

    public IReadOnlyList<ChatMessage> History => _history;

    /// <summary>Dosyadan okunan sohbeti geçmişe koyar, bot kaldığı yerden devam eder.</summary>
    public void SetHistory(List<ChatMessage> messages)
    {
        _history.Clear();
        _history.AddRange(messages);
    }

    public void ClearHistory()
    {
        _history.Clear();
    }

    /// <summary>İsteği gönderir, yanıtı okur; teknik hataları anlaşılır mesaja çevirir.</summary>
    private async Task<string> PostAsync(OllamaChatRequest request)
    {
        try
        {
            // Nesne JSON'a çevrilir ve POST isteğinin gövdesine konur
            using HttpResponseMessage response = await Client.PostAsJsonAsync(ApiUrl + "/chat", request);

            if (response.StatusCode == HttpStatusCode.NotFound)
                throw new ChatException($"\"{Model}\" modeli bu bilgisayarda yüklü değil.\n" +
                                        $"Komut satırında şunu çalıştırın: ollama pull {Model}");

            if (!response.IsSuccessStatusCode)
                throw new ChatException($"Ollama hata döndürdü (HTTP {(int)response.StatusCode}).");

            OllamaChatResponse? result = await response.Content.ReadFromJsonAsync<OllamaChatResponse>();
            string answer = result?.Message?.Content?.Trim() ?? "";
            if (answer.Length == 0)
                throw new ChatException("Bot boş bir yanıt döndürdü. Mesajı tekrar gönderin.");

            return answer;
        }
        catch (HttpRequestException ex)
        {
            throw new ChatException(NotConnectedMessage, ex);
        }
        catch (TaskCanceledException ex)
        {
            throw new ChatException($"Bot {Client.Timeout.TotalMinutes} dakika içinde yanıt vermedi.\n" +
                                    "Daha küçük bir model deneyin.", ex);
        }
        catch (JsonException ex)
        {
            throw new ChatException("Ollama'dan beklenmeyen bir yanıt geldi.", ex);
        }
    }
}
