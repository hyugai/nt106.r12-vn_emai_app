namespace nt106.r12_vn_emai_app.models;

public sealed class EmailMessage
{
    public required string Sender { get; init; }
    public required IReadOnlyList<string> Recipients { get; init; }
    public required string Subject { get; init; }
    public required string Body { get; init; }
    public IReadOnlyList<string> AttachmentPaths { get; init; } = [];
}
