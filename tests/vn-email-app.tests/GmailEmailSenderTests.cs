using MimeKit;
using nt106.r12_vn_emai_app.models;
using nt106.r12_vn_emai_app.services;
using Xunit;

namespace vn_email_app.tests;

public sealed class GmailEmailSenderTests
{
    [Fact]
    public async Task BuildMimeMessageAsync_PreservesVietnameseTextAndAttachments()
    {
        var tempDir = Path.Combine(Path.GetTempPath(), $"vn-email-test-{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempDir);
        var attachmentPath = Path.Combine(tempDir, "tài-liệu-tiếng-việt.txt");
        await File.WriteAllTextAsync(attachmentPath, "Nội dung tệp đính kèm có dấu tiếng Việt.");

        try
        {
            var email = new EmailMessage
            {
                Sender = "sender@gmail.com",
                Recipients = ["nguoi.nhan@gmail.com", "ban.be@example.com"],
                Subject = "Thư thử nghiệm tiếng Việt: Xin chào thế giới!",
                Body = "Chào bạn,\nĐây là nội dung email tiếng Việt có dấu: ă, â, đ, ê, ô, ơ, ư.",
                AttachmentPaths = [attachmentPath]
            };

            using var mime = await GmailEmailSender.BuildMimeMessageAsync(email, CancellationToken.None);

            Assert.Equal("sender@gmail.com", mime.From.Mailboxes.Single().Address);
            Assert.Equal(
                ["nguoi.nhan@gmail.com", "ban.be@example.com"],
                mime.To.Mailboxes.Select(m => m.Address).ToArray());
            Assert.Equal(email.Subject, mime.Subject);
            Assert.Equal(
            email.Body.ReplaceLineEndings("\n"),
            mime.TextBody?.ReplaceLineEndings("\n")
                );

            var attachment = Assert.IsAssignableFrom<MimePart>(Assert.Single(mime.Attachments));
            Assert.Equal("tài-liệu-tiếng-việt.txt", attachment.FileName);
        }
        finally
        {
            Directory.Delete(tempDir, recursive: true);
        }
    }
}
