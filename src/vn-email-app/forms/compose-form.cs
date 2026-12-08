using nt106.r12_vn_emai_app.models;
using nt106.r12_vn_emai_app.services;

namespace nt106.r12_vn_emai_app;

public partial class ComposeForm : Form
{
    private readonly GmailEmailSender _sender;
    private readonly string _accountEmail;
    private readonly CancellationTokenSource _lifetime = new();
    private readonly List<string> _attachmentPaths = [];
    private string? _appPassword;

    internal ComposeForm(GmailEmailSender sender, string accountEmail, string appPassword)
    {
        _sender = sender;
        _accountEmail = accountEmail;
        _appPassword = appPassword;
        InitializeComponent();
        _senderInput.Text = accountEmail;
        ActiveControl = _recipientInput;
    }

    private void AddAttachments(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog { Multiselect = true, Title = "Select email attachments" };
        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        var added = false;
        foreach (var path in dialog.FileNames)
        {
            if (!_attachmentPaths.Contains(path, StringComparer.OrdinalIgnoreCase))
            {
                _attachmentPaths.Add(path);
                added = true;
            }
        }

        if (added)
        {
            RefreshAttachmentList();
        }
    }

    private void RemoveSelectedAttachment(object? sender, EventArgs e)
    {
        var index = _attachmentsList.SelectedIndex;
        if (index >= 0)
        {
            _attachmentPaths.RemoveAt(index);
            RefreshAttachmentList();
        }
    }

    private void RefreshAttachmentList()
    {
        var duplicateNames = _attachmentPaths
            .Select(Path.GetFileName)
            .GroupBy(name => name, StringComparer.OrdinalIgnoreCase)
            .Where(group => group.Count() > 1)
            .Select(group => group.Key)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        _attachmentsList.BeginUpdate();
        try
        {
            _attachmentsList.Items.Clear();
            foreach (var path in _attachmentPaths)
            {
                var fileName = Path.GetFileName(path);
                if (duplicateNames.Contains(fileName))
                {
                    var parentDir = Path.GetFileName(Path.GetDirectoryName(path));
                    var display = string.IsNullOrEmpty(parentDir)
                        ? path
                        : $"{fileName} ({parentDir})";
                    _attachmentsList.Items.Add(display);
                }
                else
                {
                    _attachmentsList.Items.Add(fileName);
                }
            }
        }
        finally
        {
            _attachmentsList.EndUpdate();
        }
    }

    private async void SendClicked(object? sender, EventArgs e)
    {
        if (!InputValidator.ParseRecipients(_recipientInput.Text, out var recipients, out var invalidRecipient))
        {
            var error = invalidRecipient is null
                ? "Enter at least one valid recipient email address."
                : $"Enter a valid recipient email address ({invalidRecipient}).";
            SetStatus(error, isError: true);
            return;
        }

        if (string.IsNullOrWhiteSpace(_subjectInput.Text) || string.IsNullOrWhiteSpace(_bodyInput.Text))
        {
            SetStatus("Subject and message are required.", isError: true);
            return;
        }

        var missingFile = _attachmentPaths.FirstOrDefault(path => !File.Exists(path));
        if (missingFile is not null)
        {
            SetStatus($"Attachment was not found: {Path.GetFileName(missingFile)}", isError: true);
            return;
        }

        var message = new EmailMessage
        {
            Sender = _accountEmail,
            Recipients = recipients,
            Subject = _subjectInput.Text.Trim(),
            Body = _bodyInput.Text,
            AttachmentPaths = _attachmentPaths.ToArray()
        };
        var cancellationToken = _lifetime.Token;
        SetSending(true);
        SetStatus("Sending message…");

        try
        {
            await _sender.SendAsync(message, _appPassword!, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            _recipientInput.Clear();
            _subjectInput.Clear();
            _bodyInput.Clear();
            _attachmentPaths.Clear();
            _attachmentsList.Items.Clear();
            SetStatus("Gmail accepted the email for delivery.");
        }
        catch (Exception) when (cancellationToken.IsCancellationRequested)
        {
            // The compose window has closed.
        }
        catch (Exception ex)
        {
            SetStatus($"Email could not be sent. {ex.Message}", isError: true);
        }
        finally
        {
            if (!cancellationToken.IsCancellationRequested)
            {
                SetSending(false);
            }
        }
    }

    private void SetSending(bool sending)
    {
        _recipientInput.ReadOnly = sending;
        _subjectInput.ReadOnly = sending;
        _bodyInput.ReadOnly = sending;
        _attachButton.Enabled = !sending;
        _removeButton.Enabled = !sending;
        _sendButton.Enabled = !sending;
        _logoutButton.Enabled = !sending;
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
