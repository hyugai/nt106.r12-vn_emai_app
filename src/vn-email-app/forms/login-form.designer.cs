namespace nt106.r12_vn_emai_app;

partial class LoginForm
{
    private TextBox _emailInput = null!;
    private TextBox _passwordInput = null!;
    private CheckBox _showPasswordCheckBox = null!;
    private Button _connectButton = null!;
    private Label _statusLabel = null!;

    private void InitializeComponent()
    {
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(16),
            ColumnCount = 2,
            RowCount = 5
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var emailLabel = new Label { Text = "&Google account", AutoSize = true, Anchor = AnchorStyles.Left, TabIndex = 0 };
        _emailInput = new TextBox { Dock = DockStyle.Top, TabIndex = 1 };
        var passwordLabel = new Label { Text = "&App Password", AutoSize = true, Anchor = AnchorStyles.Left, TabIndex = 2 };
        _passwordInput = new TextBox { Dock = DockStyle.Top, UseSystemPasswordChar = true, TabIndex = 3 };
        _showPasswordCheckBox = new CheckBox { Text = "&Show password", AutoSize = true, Anchor = AnchorStyles.Left, TabIndex = 4 };
        _connectButton = new Button { Text = "&Connect", AutoSize = true, TabIndex = 5 };
        _statusLabel = new Label { Dock = DockStyle.Fill, Padding = new Padding(0, 8, 0, 0) };

        layout.Controls.Add(emailLabel, 0, 0);
        layout.Controls.Add(_emailInput, 1, 0);
        layout.Controls.Add(passwordLabel, 0, 1);
        layout.Controls.Add(_passwordInput, 1, 1);
        layout.Controls.Add(_showPasswordCheckBox, 1, 2);
        layout.Controls.Add(_connectButton, 1, 3);
        layout.Controls.Add(_statusLabel, 0, 4);
        layout.SetColumnSpan(_statusLabel, 2);
        _showPasswordCheckBox.CheckedChanged += ShowPasswordChanged;
        _connectButton.Click += ConnectClicked;

        AcceptButton = _connectButton;
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(460, 250);
        MinimumSize = new Size(360, 250);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Gmail Sign In";
        Controls.Add(layout);
    }
}
