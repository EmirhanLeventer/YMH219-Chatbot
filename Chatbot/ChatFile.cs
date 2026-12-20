using System.Text.Encodings.Web;
using System.Text.Json;

namespace Chatbot;

/// <summary>
/// Sohbet geçmişini .json dosyasına kaydeder ve dosyadan okur.
/// </summary>
public static class ChatFile
{
    public static void Save(string path, IReadOnlyList<ChatMessage> messages)
    {
        try
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping   // Türkçe harfler dosyada düzgün görünsün
            };
            string json = JsonSerializer.Serialize(messages, options);
            File.WriteAllText(path, json);
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
        {
            throw new ChatException("Sohbet kaydedilemedi:\n" + ex.Message, ex);
        }
    }

    public static List<ChatMessage> Load(string path)
    {
        try
        {
            var messages = JsonSerializer.Deserialize<List<ChatMessage>>(File.ReadAllText(path));

            // Başka bir .json dosyası seçilmiş olabilir
            if (messages == null || messages.Count == 0 || messages.Any(m => m?.Role == null || m.Content == null))
                throw new ChatException("Bu dosya bir sohbet dosyası değil.");

            return messages;
        }
        catch (JsonException ex)
        {
            throw new ChatException("Dosya okunamadı, bozuk olabilir.", ex);
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
        {
            throw new ChatException("Dosya açılamadı:\n" + ex.Message, ex);
        }
    }
}
