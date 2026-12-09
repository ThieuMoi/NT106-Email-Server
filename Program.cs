using System.Diagnostics;
using System.Text;

namespace GmailSender;

internal static class Program
{
    [STAThread]
    private static int Main(string[] args)
    {
        if (args.Contains("--self-check"))
        {
            RunSelfCheck();
            return 0;
        }

        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
        return 0;
    }

    private static void RunSelfCheck()
    {
        // 1. Reject missing fields, invalid emails, and missing attachments.
        Trace.Assert(EmailService.Validate(new EmailRequest("", "pass", "a@b.com", "Subj", "Body", [])) is not null);
        Trace.Assert(EmailService.Validate(new EmailRequest("invalid-email", "pass", "a@b.com", "Subj", "Body", [])) is not null);
        Trace.Assert(EmailService.Validate(new EmailRequest("a@gmail.com", "pass", "bad-to", "Subj", "Body", [])) is not null);
        Trace.Assert(EmailService.Validate(new EmailRequest("a@gmail.com", "pass", "b@gmail.com", "", "Body", [])) is not null);
        Trace.Assert(EmailService.Validate(new EmailRequest("a@gmail.com", "pass", "b@gmail.com", "Subj", "Body", ["Z:\\nonexistent_file_12345.txt"])) is not null);

        // 2. Accept Vietnamese subject, body, multiple recipients, and Vietnamese attachment filename.
        var tempFile = Path.Combine(Path.GetTempPath(), "báo_cáo_tiếng_việt.txt");
        File.WriteAllText(tempFile, "Nội dung tệp đính kèm tiếng Việt.", Encoding.UTF8);
        try
        {
            var request = new EmailRequest(
                "sender@gmail.com",
                "abcd efgh ijkl mnop",
                "recv1@gmail.com, recv2@uit.edu.vn",
                "Tiêu đề tiếng Việt có dấu",
                "Xin chào,\nĐây là nội dung tiếng Việt có dấu.",
                [tempFile]);

            Trace.Assert(EmailService.Validate(request) is null);

            using var message = EmailService.CreateMessage(request);
            Trace.Assert(message.SubjectEncoding == Encoding.UTF8);
            Trace.Assert(message.BodyEncoding == Encoding.UTF8);
            Trace.Assert(message.Subject == "Tiêu đề tiếng Việt có dấu");
            Trace.Assert(message.Body.Contains("tiếng Việt có dấu", StringComparison.Ordinal));
            Trace.Assert(message.To.Count == 2);
            Trace.Assert(message.Attachments.Count == 1);
            Trace.Assert(message.Attachments[0].Name == "báo_cáo_tiếng_việt.txt");
            Trace.Assert(message.Attachments[0].NameEncoding == Encoding.UTF8);
        }
        finally
        {
            if (File.Exists(tempFile))
                File.Delete(tempFile);
        }
    }
}
