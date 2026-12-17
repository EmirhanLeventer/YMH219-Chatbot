namespace Chatbot;

/// <summary>
/// Ana pencere: üstte sohbet alanı, altta mesaj kutusu ve Gönder düğmesi.
/// </summary>
public partial class MainForm : Form
{
    public MainForm()
    {
        InitializeComponent();
    }

    private void btnSend_Click(object? sender, EventArgs e)
    {
        string text = txtMessage.Text.Trim();
        if (text.Length == 0)
        {
            ShowStatus("Lütfen bir mesaj yazın.", true);
            return;
        }

        AppendMessage("Sen", text, Color.RoyalBlue);
        txtMessage.Clear();
        ShowStatus("Bot henüz bağlanmadı.", false);
    }

    /// <summary>Enter mesajı gönderir, Shift+Enter alt satıra geçer.</summary>
    private void txtMessage_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter && !e.Shift)
        {
            e.SuppressKeyPress = true;
            btnSend.PerformClick();
        }
    }

    /// <summary>Sohbet alanının sonuna, gönderenin adı renkli olacak şekilde mesaj ekler.</summary>
    private void AppendMessage(string sender, string text, Color color)
    {
        rtbChat.SelectionStart = rtbChat.TextLength;
        rtbChat.SelectionColor = color;
        rtbChat.SelectionFont = new Font(rtbChat.Font, FontStyle.Bold);
        rtbChat.AppendText(sender + ": ");

        rtbChat.SelectionColor = rtbChat.ForeColor;
        rtbChat.SelectionFont = rtbChat.Font;
        rtbChat.AppendText(text + "\n\n");
        rtbChat.ScrollToCaret();
    }

    private void ShowStatus(string text, bool isError)
    {
        lblStatus.Text = text;
        lblStatus.ForeColor = isError ? Color.Firebrick : SystemColors.ControlText;
    }
}
