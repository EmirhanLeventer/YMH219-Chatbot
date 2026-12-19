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
    private const string ApiUrl = "http://localhost:11434/api/chat";

    // HttpClient her istekte yeniden oluşturulmaz, tek bir tane kullanılır
    private static readonly HttpClient Client = new HttpClient
    {
        Timeout = TimeSpan.FromMinutes(5)   // model ilk mesajda belleğe yüklendiği için uzun sürebilir
    };

    // Konuşmanın tamamı. Model önceki mesajları kendisi hatırlamaz, her istekte bu liste gönderilir.
    private readonly List<ChatMessage> _history = new List<ChatMessage>();

    public string Model { get; set; } = "gemma3:4b";

    public async Task<string> SendAsync(string text)
    {
        var userMessage = new ChatMessage("user", text);

        var request = new OllamaChatRequest { Model = Model };
        request.Messages.AddRange(_history);
        request.Messages.Add(userMessage);

        string answer = await PostAsync(request);

        // Geçmişe ancak yanıt gelince eklenir; hata olursa yarım konuşma kalmaz
        _history.Add(userMessage);
        _history.Add(new ChatMessage("assistant", answer));
        return answer;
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
            using HttpResponseMessage response = await Client.PostAsJsonAsync(ApiUrl, request);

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
            throw new ChatException("Ollama'ya bağlanılamadı.\n" +
                                    "Ollama'nın kurulu ve açık olduğundan emin olun.", ex);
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
