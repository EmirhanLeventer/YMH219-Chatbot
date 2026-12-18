namespace Chatbot;

partial class MainForm
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        rtbChat = new RichTextBox();
        txtMessage = new TextBox();
        btnSend = new Button();
        btnClear = new Button();
        lblStatus = new Label();
        SuspendLayout();
        //
        // rtbChat
        //
        rtbChat.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        rtbChat.BackColor = SystemColors.Window;
        rtbChat.Font = new Font("Segoe UI", 10F);
        rtbChat.Location = new Point(12, 46);
        rtbChat.Name = "rtbChat";
        rtbChat.ReadOnly = true;
        rtbChat.Size = new Size(676, 362);
        rtbChat.TabIndex = 2;
        rtbChat.Text = "";
        //
        // txtMessage
        //
        txtMessage.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        txtMessage.Font = new Font("Segoe UI", 10F);
        txtMessage.Location = new Point(12, 418);
        txtMessage.Multiline = true;
        txtMessage.Name = "txtMessage";
        txtMessage.ScrollBars = ScrollBars.Vertical;
        txtMessage.Size = new Size(570, 60);
        txtMessage.TabIndex = 0;
        txtMessage.KeyDown += txtMessage_KeyDown;
        //
        // btnSend
        //
        btnSend.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnSend.Location = new Point(588, 418);
        btnSend.Name = "btnSend";
        btnSend.Size = new Size(100, 60);
        btnSend.TabIndex = 1;
        btnSend.Text = "Gönder";
        btnSend.UseVisualStyleBackColor = true;
        btnSend.Click += btnSend_Click;
        //
        // btnClear
        //
        btnClear.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnClear.Location = new Point(588, 10);
        btnClear.Name = "btnClear";
        btnClear.Size = new Size(100, 28);
        btnClear.TabIndex = 4;
        btnClear.Text = "Temizle";
        btnClear.UseVisualStyleBackColor = true;
        btnClear.Click += btnClear_Click;
        //
        // lblStatus
        //
        lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lblStatus.BorderStyle = BorderStyle.Fixed3D;
        lblStatus.Location = new Point(12, 486);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(676, 22);
        lblStatus.TabIndex = 3;
        lblStatus.Text = "Hazır.";
        lblStatus.TextAlign = ContentAlignment.MiddleLeft;
        //
        // MainForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(700, 520);
        Controls.Add(txtMessage);
        Controls.Add(btnSend);
        Controls.Add(btnClear);
        Controls.Add(rtbChat);
        Controls.Add(lblStatus);
        MinimumSize = new Size(560, 400);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Sohbet Botu";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private RichTextBox rtbChat;
    private TextBox txtMessage;
    private Button btnSend;
    private Button btnClear;
    private Label lblStatus;
}
