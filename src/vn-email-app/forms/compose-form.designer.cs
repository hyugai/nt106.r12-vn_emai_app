namespace nt106.r12_vn_emai_app;

partial class ComposeForm
{
    private TextBox _senderInput = null!;
    private TextBox _recipientInput = null!;
    private TextBox _subjectInput = null!;
    private TextBox _bodyInput = null!;
    private ListBox _attachmentsList = null!;
    private Button _attachButton = null!;
    private Button _removeButton = null!;
    private Button _sendButton = null!;
    private Button _logoutButton = null!;
    private Label _statusLabel = null!;

    private void InitializeComponent()
    {
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(16),
            ColumnCount = 2,
            RowCount = 8
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 88));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));

        var fromLabel = new Label { Text = "&From", AutoSize = true, Anchor = AnchorStyles.Left, TabIndex = 0 };
        _senderInput = new TextBox { ReadOnly = true, Dock = DockStyle.Top, TabIndex = 1 };
        var toLabel = new Label { Text = "&To", AutoSize = true, Anchor = AnchorStyles.Left, TabIndex = 2 };
        _recipientInput = new TextBox { Dock = DockStyle.Top, TabIndex = 3 };
        var subjectLabel = new Label { Text = "S&ubject", AutoSize = true, Anchor = AnchorStyles.Left, TabIndex = 4 };
        _subjectInput = new TextBox { Dock = DockStyle.Top, TabIndex = 5 };
        var messageLabel = new Label { Text = "&Message", AutoSize = true, Anchor = AnchorStyles.Top | AnchorStyles.Left, TabIndex = 6 };
        _bodyInput = new TextBox
        {
            Dock = DockStyle.Fill,
            Multiline = true,
            AcceptsReturn = true,
            ScrollBars = ScrollBars.Vertical,
            TabIndex = 7
        };

        var attachmentsLabel = new Label { Text = "Attachments", AutoSize = true, Anchor = AnchorStyles.Left };
        var attachmentsActions = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, TabIndex = 8 };
        _attachButton = new Button { Text = "&Attach files…", AutoSize = true, TabIndex = 0 };
        _removeButton = new Button { Text = "&Remove selected", AutoSize = true, TabIndex = 1 };
        attachmentsActions.Controls.Add(_attachButton);
        attachmentsActions.Controls.Add(_removeButton);
        _attachmentsList = new ListBox
        {
            Dock = DockStyle.Fill,
            IntegralHeight = false,
            AccessibleName = "Attachments",
            HorizontalScrollbar = true,
            TabIndex = 9
        };

        var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, TabIndex = 10 };
        _sendButton = new Button { Text = "&Send", AutoSize = true, TabIndex = 0 };
        _logoutButton = new Button { Text = "&Log out", AutoSize = true, TabIndex = 1, DialogResult = DialogResult.Retry };
        actions.Controls.Add(_sendButton);
        actions.Controls.Add(_logoutButton);
        _statusLabel = new Label { Dock = DockStyle.Fill, Padding = new Padding(0, 8, 0, 0) };

        layout.Controls.Add(fromLabel, 0, 0);
        layout.Controls.Add(_senderInput, 1, 0);
        layout.Controls.Add(toLabel, 0, 1);
        layout.Controls.Add(_recipientInput, 1, 1);
        layout.Controls.Add(subjectLabel, 0, 2);
        layout.Controls.Add(_subjectInput, 1, 2);
        layout.Controls.Add(messageLabel, 0, 3);
        layout.Controls.Add(_bodyInput, 1, 3);
        layout.Controls.Add(attachmentsLabel, 0, 4);
        layout.Controls.Add(attachmentsActions, 1, 4);
        layout.Controls.Add(_attachmentsList, 1, 5);
        layout.Controls.Add(actions, 1, 6);
        layout.Controls.Add(_statusLabel, 0, 7);
        layout.SetColumnSpan(_statusLabel, 2);

        _attachButton.Click += AddAttachments;
        _removeButton.Click += RemoveSelectedAttachment;
        _sendButton.Click += SendClicked;

        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(760, 620);
        MinimumSize = new Size(440, 440);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "New message";
        Controls.Add(layout);
    }
}
