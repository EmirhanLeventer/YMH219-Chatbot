namespace Chatbot;

/// <summary>
/// Ana pencere: üstte sohbet alanı, altta mesaj kutusu ve Gönder düğmesi.
/// </summary>
public partial class MainForm : Form
{
    private readonly ChatService _service = new ChatService();

    public MainForm()
    {
        InitializeComponent();
    }

    /// <summary>
    /// async olduğu için yanıt beklenirken pencere donmaz.
    /// </summary>
    private async void btnSend_Click(object? sender, EventArgs e)
    {
        string text = txtMessage.Text.Trim();
        if (text.Length == 0)
        {
            ShowStatus("Lütfen bir mesaj yazın.", true);
            return;
        }

        SetBusy(true);   // yanıt gelmeden ikinci mesaj gönderilmesin
        ShowStatus("Bot yazıyor... (ilk mesajda model yüklendiği için biraz sürebilir)", false);

        try
        {
            string answer = await _service.SendAsync(text);
            AppendMessage("Sen", text, Color.RoyalBlue);
            AppendMessage("Bot", answer, Color.SeaGreen);
            txtMessage.Clear();
            ShowStatus("Hazır.", false);
        }
        catch (ChatException ex)
        {
            // Mesaj kutuda kalır, kullanıcı sorunu çözünce tekrar gönderebilir
            ShowStatus("Hata: " + ex.Message.Split('\n')[0], true);
            MessageBox.Show(this, ex.Message, "Yanıt alınamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        finally
        {
            SetBusy(false);
            txtMessage.Focus();
        }
    }

    /// <summary>Sohbeti ve botun hatırladığı geçmişi siler.</summary>
    private void btnClear_Click(object? sender, EventArgs e)
    {
        _service.ClearHistory();
        rtbChat.Clear();
        ShowStatus("Sohbet temizlendi.", false);
        txtMessage.Focus();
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

    private void SetBusy(bool busy)
    {
        btnSend.Enabled = !busy;
        btnClear.Enabled = !busy;
        txtMessage.ReadOnly = busy;
    }

    private void ShowStatus(string text, bool isError)
    {
        lblStatus.Text = text;
        lblStatus.ForeColor = isError ? Color.Firebrick : SystemColors.ControlText;
    }
}
