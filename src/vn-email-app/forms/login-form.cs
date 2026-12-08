using MailKit.Security;
using nt106.r12_vn_emai_app.services;

namespace nt106.r12_vn_emai_app;

public partial class LoginForm : Form
{
    private readonly GmailEmailSender _sender;
    private readonly CancellationTokenSource _lifetime = new();
    private string? _appPassword;

    internal LoginForm(GmailEmailSender sender)
    {
        _sender = sender;
        InitializeComponent();
    }

    internal string AccountEmail { get; private set; } = string.Empty;

    internal string TakeAppPassword()
    {
        var password = _appPassword ?? throw new InvalidOperationException("Sign in before composing a message.");
        _appPassword = null;
        return password;
    }

    private async void ConnectClicked(object? sender, EventArgs e)
    {
        var email = _emailInput.Text.Trim();
        if (!InputValidator.IsValidEmail(email))
        {
            SetStatus("Enter a valid Google account email address.", isError: true);
            return;
        }

        if (!InputValidator.TryNormalizeAppPassword(_passwordInput.Text, out var password))
        {
            SetStatus("Enter a valid 16-letter Google App Password.", isError: true);
            return;
        }

        var cancellationToken = _lifetime.Token;
        _emailInput.ReadOnly = true;
        _passwordInput.ReadOnly = true;
        _showPasswordCheckBox.Enabled = false;
        _connectButton.Enabled = false;
        SetStatus("Connecting to Gmail…");

        try
        {
            await _sender.VerifyCredentialsAsync(email, password, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            AccountEmail = email;
            _appPassword = password;
            _passwordInput.Clear();
            _showPasswordCheckBox.Checked = false;
            DialogResult = DialogResult.OK;
        }
        catch (Exception) when (cancellationToken.IsCancellationRequested)
        {
            // The login window has closed.
        }
        catch (AuthenticationException)
        {
            SetStatus("Gmail rejected the sign-in. Check your email address and Google App Password.", isError: true);
        }
        catch (Exception ex)
        {
            SetStatus($"Could not connect to Gmail. {ex.Message}", isError: true);
        }
        finally
        {
            if (!cancellationToken.IsCancellationRequested)
            {
                _emailInput.ReadOnly = false;
                _passwordInput.ReadOnly = false;
                _showPasswordCheckBox.Enabled = true;
                _connectButton.Enabled = true;
            }
        }
    }

    private void ShowPasswordChanged(object? sender, EventArgs e)
    {
        _passwordInput.UseSystemPasswordChar = !_showPasswordCheckBox.Checked;
    }

    private void SetStatus(string message, bool isError = false)
    {
        _statusLabel.Text = message;
        _statusLabel.ForeColor = isError ? Color.Firebrick : SystemColors.ControlText;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing && !IsDisposed)
        {
            _appPassword = null;
            _lifetime.Cancel();
            _lifetime.Dispose();
        }

        base.Dispose(disposing);
    }
}
