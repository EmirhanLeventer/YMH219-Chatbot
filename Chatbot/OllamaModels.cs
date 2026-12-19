using System.Text.Json.Serialization;

namespace Chatbot;

/// <summary>
/// Ollama'ya gönderilen isteğin JSON gövdesi.
/// Örnek: {"model":"gemma3:4b","messages":[{"role":"user","content":"Merhaba"}],"stream":false}
/// </summary>
public class OllamaChatRequest
{
    [JsonPropertyName("model")]
    public string Model { get; set; } = "";

    [JsonPropertyName("messages")]
    public List<ChatMessage> Messages { get; set; } = new List<ChatMessage>();

    // false: yanıt parça parça değil, tek seferde gelsin
    [JsonPropertyName("stream")]
    public bool Stream { get; set; }
}

/// <summary>Ollama'nın cevabından bize lazım olan kısım.</summary>
public class OllamaChatResponse
{
    [JsonPropertyName("message")]
    public ChatMessage? Message { get; set; }
}

/// <summary>Bilgisayarda yüklü modellerin listesi (/api/tags cevabı).</summary>
public class OllamaModelList
{
    [JsonPropertyName("models")]
    public List<OllamaModel> Models { get; set; } = new List<OllamaModel>();
}

public class OllamaModel
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = "";
}
