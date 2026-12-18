using System.Text.Json.Serialization;

namespace Chatbot;

/// <summary>
/// Konuşmadaki tek bir mesaj. Role: "system" (talimat), "user" (kullanıcı) veya "assistant" (bot).
/// </summary>
public class ChatMessage
{
    [JsonPropertyName("role")]
    public string Role { get; set; }

    [JsonPropertyName("content")]
    public string Content { get; set; }

    public ChatMessage(string role, string content)
    {
        Role = role;
        Content = content;
    }
}
