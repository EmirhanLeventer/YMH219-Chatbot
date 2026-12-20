namespace Chatbot;

/// <summary>
/// Ana pencere: üstte model ve rol seçimi, ortada sohbet alanı, altta mesaj kutusu ve Gönder düğmesi.
/// </summary>
public partial class MainForm : Form
{
    private readonly ChatService _service = new ChatService();

    public MainForm()
    {
        InitializeComponent();
        cmbRole.Items.AddRange(BotRole.All);
        cmbRole.SelectedIndex = 0;
    }

    private async void MainForm_Load(object? sender, EventArgs e)
    {
        try
        {
            await LoadModelsAsync();
            ShowStatus("Hazır.", false);
        }
        catch (ChatException ex)
        {
            ShowStatus("Hata: " + ex.Message.Replace('\n', ' '), true);
        }
    }

    /// <summary>Yüklü modelleri listeye doldurur; varsayılan model yoksa ilk yüklü model seçilir.</summary>
    private async Task LoadModelsAsync()
    {
        List<string> models = await _service.GetModelsAsync();
        if (models.Count == 0)
            throw new ChatException("Ollama'da yüklü model yok.\nModeli indirmek için kurulum.bat dosyasını çalıştırın.");

        cmbModel.Items.Clear();
        cmbModel.Items.AddRange(models.ToArray());
        cmbModel.SelectedIndex = Math.Max(0, models.IndexOf(_service.Model));
    }

    private void cmbModel_SelectedIndexChanged(object? sender, EventArgs e)
    {
        _service.Model = cmbModel.Text;
    }

    private void cmbRole_SelectedIndexChanged(object? sender, EventArgs e)
    {
        _service.Role = (BotRole)cmbRole.SelectedItem!;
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
            if (cmbModel.Items.Count == 0)
                await LoadModelsAsync();   // açılışta Ollama kapalıysa tekrar dene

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

    private void btnSave_Click(object? sender, EventArgs e)
    {
        if (_service.History.Count == 0)
        {
            ShowStatus("Kaydedilecek bir sohbet yok.", true);
            return;
        }

        using var dialog = new SaveFileDialog();
        dialog.Filter = "Sohbet dosyası (*.json)|*.json";
        dialog.FileName = $"sohbet_{DateTime.Now:yyyyMMdd_HHmm}.json";
        if (dialog.ShowDialog() != DialogResult.OK)
            return;

        try
        {
            ChatFile.Save(dialog.FileName, _service.History);
            ShowStatus("Sohbet kaydedildi: " + Path.GetFileName(dialog.FileName), false);
        }
        catch (ChatException ex)
        {
            ShowStatus("Hata: sohbet kaydedilemedi.", true);
            MessageBox.Show(this, ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void btnOpen_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog();
        dialog.Filter = "Sohbet dosyası (*.json)|*.json";
        if (dialog.ShowDialog() != DialogResult.OK)
            return;

        try
        {
            List<ChatMessage> messages = ChatFile.Load(dialog.FileName);
            _service.SetHistory(messages);

            rtbChat.Clear();
            foreach (ChatMessage message in messages)
            {
                if (message.Role == "user")
                    AppendMessage("Sen", message.Content, Color.RoyalBlue);
                else
                    AppendMessage("Bot", message.Content, Color.SeaGreen);
            }
            ShowStatus("Sohbet açıldı: " + Path.GetFileName(dialog.FileName), false);
        }
        catch (ChatException ex)
        {
            ShowStatus("Hata: sohbet açılamadı.", true);
            MessageBox.Show(this, ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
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
        btnSave.Enabled = !busy;
        btnOpen.Enabled = !busy;
        cmbModel.Enabled = !busy;
        cmbRole.Enabled = !busy;
        txtMessage.ReadOnly = busy;
    }

    private void ShowStatus(string text, bool isError)
    {
        lblStatus.Text = text;
        lblStatus.ForeColor = isError ? Color.Firebrick : SystemColors.ControlText;
    }
}
