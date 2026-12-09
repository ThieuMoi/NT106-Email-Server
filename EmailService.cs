using System.Net;
using System.Net.Mail;
using System.Text;

namespace GmailSender;

public sealed record EmailRequest(
    string From,
    string AppPassword,
    string To,
    string Subject,
    string Body,
    IReadOnlyList<string> Attachments);

public static class EmailService
{
    private const string SmtpHost = "smtp.gmail.com";
    private const int SmtpPort = 587;
    private static readonly char[] RecipientSeparators = [',', ';'];

    public static string? Validate(EmailRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.From))
            return "Vui lòng nhập email người gửi (From).";

        if (!MailAddress.TryCreate(request.From.Trim(), out _))
            return "Địa chỉ email người gửi không hợp lệ.";

        if (string.IsNullOrWhiteSpace(request.AppPassword))
            return "Vui lòng nhập App Password.";

        var recipients = ParseRecipients(request.To);
        if (recipients.Count == 0)
            return "Vui lòng nhập ít nhất một email người nhận (To).";

        foreach (var recipient in recipients)
        {
            if (!MailAddress.TryCreate(recipient, out _))
                return $"Địa chỉ email người nhận không hợp lệ: {recipient}";
        }

        if (string.IsNullOrWhiteSpace(request.Subject))
            return "Vui lòng nhập tiêu đề email (Subject).";

        foreach (var path in request.Attachments)
        {
            if (!File.Exists(path))
                return $"Không tìm thấy tệp đính kèm: {path}";
        }

        return null;
    }

    public static MailMessage CreateMessage(EmailRequest request)
    {
        var message = new MailMessage
        {
            From = new MailAddress(request.From.Trim()),
            Subject = request.Subject.Trim(),
            SubjectEncoding = Encoding.UTF8,
            Body = request.Body,
            BodyEncoding = Encoding.UTF8,
            HeadersEncoding = Encoding.UTF8,
            IsBodyHtml = false,
        };

        foreach (var recipient in ParseRecipients(request.To))
            message.To.Add(new MailAddress(recipient));

        foreach (var path in request.Attachments)
        {
            var attachment = new Attachment(path)
            {
                Name = Path.GetFileName(path),
                NameEncoding = Encoding.UTF8,
            };
            message.Attachments.Add(attachment);
        }

        return message;
    }

    public static async Task SendAsync(EmailRequest request)
    {
        var error = Validate(request);
        if (error is not null)
            throw new ArgumentException(error, nameof(request));

        using var message = CreateMessage(request);
        using var client = new SmtpClient(SmtpHost, SmtpPort)
        {
            EnableSsl = true,
            DeliveryMethod = SmtpDeliveryMethod.Network,
            UseDefaultCredentials = false,
            Timeout = 30_000,
            Credentials = new NetworkCredential(
                request.From.Trim(),
                request.AppPassword.Replace(" ", "")),
        };

        await client.SendMailAsync(message);
    }

    public static string FormatError(Exception ex) => ex switch
    {
        SmtpException smtpEx when IsAuthenticationError(smtpEx) =>
            "Xác thực Gmail thất bại. Vui lòng kiểm tra lại email và App Password (16 ký tự tạo tại myaccount.google.com/apppasswords).",
        SmtpException smtpEx =>
            $"Lỗi gửi email qua SMTP ({smtpEx.StatusCode}): {smtpEx.Message}",
        IOException ioEx =>
            $"Lỗi đọc tệp đính kèm: {ioEx.Message}",
        _ =>
            $"Đã xảy ra lỗi: {ex.Message}",
    };

    private static List<string> ParseRecipients(string to) =>
        to.Split(RecipientSeparators, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
          .Where(s => !string.IsNullOrWhiteSpace(s))
          .ToList();

    private static bool IsAuthenticationError(SmtpException ex) =>
        ex.Message.Contains("535", StringComparison.OrdinalIgnoreCase) ||
        ex.Message.Contains("Authentication", StringComparison.OrdinalIgnoreCase) ||
        ex.Message.Contains("Username and Password not accepted", StringComparison.OrdinalIgnoreCase);
}
