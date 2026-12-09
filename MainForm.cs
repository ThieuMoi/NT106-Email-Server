namespace GmailSender;

public partial class MainForm : Form
{
    public MainForm()
    {
        InitializeComponent();
    }

    private void AddAttachmentButton_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Chọn tệp đính kèm",
            Multiselect = true,
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        foreach (var file in dialog.FileNames)
        {
            if (!_attachmentList.Items.Contains(file))
                _attachmentList.Items.Add(file);
        }
    }

    private void RemoveAttachmentButton_Click(object? sender, EventArgs e)
    {
        if (_attachmentList.SelectedIndex >= 0)
            _attachmentList.Items.RemoveAt(_attachmentList.SelectedIndex);
    }

    private void ClearButton_Click(object? sender, EventArgs e)
    {
        _toBox.Clear();
        _subjectBox.Clear();
        _bodyBox.Clear();
        _attachmentList.Items.Clear();
        _statusLabel.Text = "Sẵn sàng";
    }

    private async void SendButton_Click(object? sender, EventArgs e)
    {
        var attachments = _attachmentList.Items.Cast<string>().ToArray();
        var request = new EmailRequest(
            _fromBox.Text,
            _passwordBox.Text,
            _toBox.Text,
            _subjectBox.Text,
            _bodyBox.Text,
            attachments);

        var validationError = EmailService.Validate(request);
        if (validationError is not null)
        {
            MessageBox.Show(this, validationError, "Thiếu hoặc sai thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        SetSendingState(true);
        try
        {
            await EmailService.SendAsync(request);
            _statusLabel.Text = "Gửi email thành công!";
            MessageBox.Show(this, "Email đã được gửi thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            _statusLabel.Text = "Gửi thất bại.";
            MessageBox.Show(this, EmailService.FormatError(ex), "Lỗi gửi email", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            SetSendingState(false);
        }
    }

    private void SetSendingState(bool sending)
    {
        _fromBox.Enabled = !sending;
        _passwordBox.Enabled = !sending;
        _toBox.Enabled = !sending;
        _subjectBox.Enabled = !sending;
        _bodyBox.Enabled = !sending;
        _attachmentList.Enabled = !sending;
        _addAttachmentButton.Enabled = !sending;
        _removeAttachmentButton.Enabled = !sending;
        _clearButton.Enabled = !sending;
        _sendButton.Enabled = !sending;
        _statusLabel.Text = sending ? "Đang gửi..." : _statusLabel.Text;
        Cursor = sending ? Cursors.WaitCursor : Cursors.Default;
    }
}
