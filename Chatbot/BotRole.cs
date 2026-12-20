namespace Chatbot;

/// <summary>
/// Bota verilen rol: ekranda görünen ad ve modele gönderilen sistem talimatı.
/// </summary>
public class BotRole
{
    public string Name { get; }
    public string Instruction { get; }

    public BotRole(string name, string instruction)
    {
        Name = name;
        Instruction = instruction;
    }

    public static readonly BotRole[] All =
    {
        new BotRole("Genel asistan",
            "Yardımcı bir sohbet botusun. Türkçe, kısa ve anlaşılır yanıt ver. " +
            "Kullanıcının kendisi hakkında söylediklerini hatırla. Düz metin yaz, biçimlendirme işareti kullanma."),
        new BotRole("Ders asistanı",
            "Nesne tabanlı programlama dersi asistanısın. Konuları Türkçe, kısa ve basit C# örnekleriyle açıkla."),
        new BotRole("İngilizce öğretmeni",
            "İngilizce öğretmenisin. Öğrencinin İngilizce cümlelerindeki hataları düzelt ve nedenini Türkçe, kısaca açıkla."),
    };

    // ComboBox listede bu metni gösterir
    public override string ToString() => Name;
}
