using System.Net.Http.Json;

namespace Chatbot;

/// <summary>
/// Sohbet servisi: mesajı bilgisayarda çalışan Ollama'ya gönderir ve botun yanıtını döndürür.
/// Konuşma geçmişini de tutar, böylece bot önceki mesajları dikkate alır.
/// Form, modele nasıl bağlanıldığını bilmez; sadece SendAsync'i çağırır.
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
        _history.Add(new ChatMessage("user", text));

        var request = new OllamaChatRequest { Model = Model };
        request.Messages.AddRange(_history);

        // Nesne JSON'a çevrilir ve POST isteğinin gövdesine konur
        HttpResponseMessage response = await Client.PostAsJsonAsync(ApiUrl, request);
        OllamaChatResponse? result = await response.Content.ReadFromJsonAsync<OllamaChatResponse>();

        string answer = result?.Message?.Content.Trim() ?? "";
        _history.Add(new ChatMessage("assistant", answer));
        return answer;
    }

    public void ClearHistory()
    {
        _history.Clear();
    }
}
