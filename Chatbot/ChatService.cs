using System.Net.Http.Json;

namespace Chatbot;

/// <summary>
/// Sohbet servisi: mesajı bilgisayarda çalışan Ollama'ya gönderir ve botun yanıtını döndürür.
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

    public string Model { get; set; } = "gemma3:4b";

    public async Task<string> SendAsync(string text)
    {
        var request = new OllamaChatRequest { Model = Model };
        request.Messages.Add(new ChatMessage("user", text));

        // Nesne JSON'a çevrilir ve POST isteğinin gövdesine konur
        HttpResponseMessage response = await Client.PostAsJsonAsync(ApiUrl, request);
        OllamaChatResponse? answer = await response.Content.ReadFromJsonAsync<OllamaChatResponse>();

        return answer?.Message?.Content.Trim() ?? "";
    }
}
