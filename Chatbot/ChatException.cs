namespace Chatbot;

/// <summary>
/// Kullanıcıya gösterilecek anlaşılır sohbet hatası (Ollama çalışmıyor, model yüklü değil vb.).
/// </summary>
public class ChatException : Exception
{
    public ChatException(string message) : base(message)
    {
    }

    public ChatException(string message, Exception inner) : base(message, inner)
    {
    }
}
