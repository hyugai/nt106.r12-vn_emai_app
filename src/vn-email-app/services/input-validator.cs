using System.Net.Mail;

namespace nt106.r12_vn_emai_app.services;

internal static class InputValidator
{
    internal static bool IsValidEmail(string? email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return false;
        }

        var trimmed = email.Trim();
        if (!MailAddress.TryCreate(trimmed, out var address) ||
            !string.Equals(address.Address, trimmed, StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        var host = address.Host;
        return host.Contains('.') &&
               !host.StartsWith('.') &&
               !host.EndsWith('.') &&
               !host.Contains("..");
    }

    internal static bool ParseRecipients(
        string? input,
        out IReadOnlyList<string> recipients,
        out string? invalidRecipient)
    {
        recipients = [];
        invalidRecipient = null;

        if (string.IsNullOrWhiteSpace(input))
        {
            return false;
        }

        var parsed = new List<string>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var part in input.Split([',', ';'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            if (!IsValidEmail(part))
            {
                invalidRecipient = part;
                return false;
            }

            if (seen.Add(part))
            {
                parsed.Add(part);
            }
        }

        if (parsed.Count == 0)
        {
            return false;
        }

        recipients = parsed;
        return true;
    }

    internal static bool TryNormalizeAppPassword(string? input, out string normalized)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            normalized = string.Empty;
            return false;
        }

        normalized = string.Concat(input.Where(c => !char.IsWhiteSpace(c)));
        if (normalized.Length != 16 || !normalized.All(char.IsAsciiLetter))
        {
            normalized = string.Empty;
            return false;
        }

        return true;
    }
}
