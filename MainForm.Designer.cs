#nullable enable

namespace GmailSender;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;

    private TableLayoutPanel _layout = null!;
    private TableLayoutPanel _attachmentPanel = null!;
    private FlowLayoutPanel _attachmentButtons = null!;
    private TableLayoutPanel _bottomBar = null!;
    private FlowLayoutPanel _actionButtons = null!;

    private Label _fromLabel = null!;
    private Label _passwordLabel = null!;
    private Label _toLabel = null!;
    private Label _subjectLabel = null!;
    private Label _bodyLabel = null!;
    private Label _attachmentLabel = null!;

    private TextBox _fromBox = null!;
    private TextBox _passwordBox = null!;
    private TextBox _toBox = null!;
    private TextBox _subjectBox = null!;
    private TextBox _bodyBox = null!;
    private ListBox _attachmentList = null!;
    private Button _addAttachmentButton = null!;
    private Button _removeAttachmentButton = null!;
    private Button _sendButton = null!;
    private Button _clearButton = null!;
    private Label _statusLabel = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components is not null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        _layout = new TableLayoutPanel();
        _fromLabel = new Label();
        _fromBox = new TextBox();
        _passwordLabel = new Label();
        _passwordBox = new TextBox();
        _toLabel = new Label();
        _toBox = new TextBox();
        _subjectLabel = new Label();
        _subjectBox = new TextBox();
        _bodyLabel = new Label();
        _bodyBox = new TextBox();
        _attachmentLabel = new Label();
        _attachmentPanel = new TableLayoutPanel();
        _attachmentList = new ListBox();
        _attachmentButtons = new FlowLayoutPanel();
        _addAttachmentButton = new Button();
        _removeAttachmentButton = new Button();
        _bottomBar = new TableLayoutPanel();
        _statusLabel = new Label();
        _actionButtons = new FlowLayoutPanel();
        _clearButton = new Button();
        _sendButton = new Button();
        _layout.SuspendLayout();
        _attachmentPanel.SuspendLayout();
        _attachmentButtons.SuspendLayout();
        _bottomBar.SuspendLayout();
        _actionButtons.SuspendLayout();
        SuspendLayout();
        // 
        // _layout
        // 
        _layout.ColumnCount = 2;
        _layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
        _layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _layout.Controls.Add(_fromLabel, 0, 0);
        _layout.Controls.Add(_fromBox, 1, 0);
        _layout.Controls.Add(_passwordLabel, 0, 1);
        _layout.Controls.Add(_passwordBox, 1, 1);
        _layout.Controls.Add(_toLabel, 0, 2);
        _layout.Controls.Add(_toBox, 1, 2);
        _layout.Controls.Add(_subjectLabel, 0, 3);
        _layout.Controls.Add(_subjectBox, 1, 3);
        _layout.Controls.Add(_bodyLabel, 0, 4);
        _layout.Controls.Add(_bodyBox, 1, 4);
        _layout.Controls.Add(_attachmentLabel, 0, 5);
        _layout.Controls.Add(_attachmentPanel, 1, 5);
        _layout.Controls.Add(_bottomBar, 0, 6);
        _layout.Dock = DockStyle.Fill;
        _layout.Location = new Point(0, 0);
        _layout.Name = "_layout";
        _layout.Padding = new Padding(12);
        _layout.RowCount = 7;
        _layout.RowStyles.Add(new RowStyle());
        _layout.RowStyles.Add(new RowStyle());
        _layout.RowStyles.Add(new RowStyle());
        _layout.RowStyles.Add(new RowStyle());
        _layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 125F));
        _layout.RowStyles.Add(new RowStyle());
        _layout.Size = new Size(774, 613);
        _layout.TabIndex = 0;
        // 
        // _fromLabel
        // 
        _fromLabel.AutoSize = true;
        _fromLabel.Location = new Point(12, 19);
        _fromLabel.Margin = new Padding(0, 7, 6, 6);
        _fromLabel.Name = "_fromLabel";
        _fromLabel.Size = new Size(50, 20);
        _fromLabel.TabIndex = 0;
        _fromLabel.Text = "From:";
        // 
        // _fromBox
        // 
        _fromBox.Dock = DockStyle.Fill;
        _fromBox.Location = new Point(142, 15);
        _fromBox.Margin = new Padding(0, 3, 0, 3);
        _fromBox.Name = "_fromBox";
        _fromBox.PlaceholderText = "example@gmail.com";
        _fromBox.Size = new Size(620, 29);
        _fromBox.TabIndex = 1;
        // 
        // _passwordLabel
        // 
        _passwordLabel.AutoSize = true;
        _passwordLabel.Location = new Point(12, 54);
        _passwordLabel.Margin = new Padding(0, 7, 6, 6);
        _passwordLabel.Name = "_passwordLabel";
        _passwordLabel.Size = new Size(120, 20);
        _passwordLabel.TabIndex = 2;
        _passwordLabel.Text = "App Password:";
        // 
        // _passwordBox
        // 
        _passwordBox.Dock = DockStyle.Fill;
        _passwordBox.Location = new Point(142, 50);
        _passwordBox.Margin = new Padding(0, 3, 0, 3);
        _passwordBox.Name = "_passwordBox";
        _passwordBox.PasswordChar = '*';
        _passwordBox.PlaceholderText = "16 ký tự App Password";
        _passwordBox.Size = new Size(620, 29);
        _passwordBox.TabIndex = 3;
        // 
        // _toLabel
        // 
        _toLabel.AutoSize = true;
        _toLabel.Location = new Point(12, 89);
        _toLabel.Margin = new Padding(0, 7, 6, 6);
        _toLabel.Name = "_toLabel";
        _toLabel.Size = new Size(29, 20);
        _toLabel.TabIndex = 4;
        _toLabel.Text = "To:";
        // 
        // _toBox
        // 
        _toBox.Dock = DockStyle.Fill;
        _toBox.Location = new Point(142, 85);
        _toBox.Margin = new Padding(0, 3, 0, 3);
        _toBox.Name = "_toBox";
        _toBox.PlaceholderText = "nguoinhan@gmail.com (cách nhau bởi dấu , nếu nhiều người)";
        _toBox.Size = new Size(620, 29);
        _toBox.TabIndex = 5;
        // 
        // _subjectLabel
        // 
        _subjectLabel.AutoSize = true;
        _subjectLabel.Location = new Point(12, 124);
        _subjectLabel.Margin = new Padding(0, 7, 6, 6);
        _subjectLabel.Name = "_subjectLabel";
        _subjectLabel.Size = new Size(76, 20);
        _subjectLabel.TabIndex = 6;
        _subjectLabel.Text = "Subject:";
        // 
        // _subjectBox
        // 
        _subjectBox.Dock = DockStyle.Fill;
        _subjectBox.Location = new Point(142, 120);
        _subjectBox.Margin = new Padding(0, 3, 0, 3);
        _subjectBox.Name = "_subjectBox";
        _subjectBox.PlaceholderText = "Nhập tiêu đề email...";
        _subjectBox.Size = new Size(620, 29);
        _subjectBox.TabIndex = 7;
        // 
        // _bodyLabel
        // 
        _bodyLabel.AutoSize = true;
        _bodyLabel.Location = new Point(12, 159);
        _bodyLabel.Margin = new Padding(0, 7, 6, 6);
        _bodyLabel.Name = "_bodyLabel";
        _bodyLabel.Size = new Size(49, 20);
        _bodyLabel.TabIndex = 8;
        _bodyLabel.Text = "Body:";
        // 
        // _bodyBox
        // 
        _bodyBox.AcceptsReturn = true;
        _bodyBox.Dock = DockStyle.Fill;
        _bodyBox.Location = new Point(142, 155);
        _bodyBox.Margin = new Padding(0, 3, 0, 3);
        _bodyBox.Multiline = true;
        _bodyBox.Name = "_bodyBox";
        _bodyBox.ScrollBars = ScrollBars.Vertical;
        _bodyBox.Size = new Size(620, 270);
        _bodyBox.TabIndex = 9;
        // 
        // _attachmentLabel
        // 
        _attachmentLabel.AutoSize = true;
        _attachmentLabel.Location = new Point(12, 435);
        _attachmentLabel.Margin = new Padding(0, 7, 6, 6);
        _attachmentLabel.Name = "_attachmentLabel";
        _attachmentLabel.Size = new Size(77, 20);
        _attachmentLabel.TabIndex = 10;
        _attachmentLabel.Text = "Đính kèm:";
        // 
        // _attachmentPanel
        // 
        _attachmentPanel.ColumnCount = 2;
        _attachmentPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _attachmentPanel.ColumnStyles.Add(new ColumnStyle());
        _attachmentPanel.Controls.Add(_attachmentList, 0, 0);
        _attachmentPanel.Controls.Add(_attachmentButtons, 1, 0);
        _attachmentPanel.Dock = DockStyle.Fill;
        _attachmentPanel.Location = new Point(142, 431);
        _attachmentPanel.Margin = new Padding(0, 3, 0, 3);
        _attachmentPanel.Name = "_attachmentPanel";
        _attachmentPanel.RowCount = 1;
        _attachmentPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _attachmentPanel.Size = new Size(620, 119);
        _attachmentPanel.TabIndex = 11;
        // 
        // _attachmentList
        // 
        _attachmentList.Dock = DockStyle.Fill;
        _attachmentList.HorizontalScrollbar = true;
        _attachmentList.Location = new Point(3, 3);
        _attachmentList.Name = "_attachmentList";
        _attachmentList.Size = new Size(448, 113);
        _attachmentList.TabIndex = 0;
        // 
        // _attachmentButtons
        // 
        _attachmentButtons.AutoSize = true;
        _attachmentButtons.Controls.Add(_addAttachmentButton);
        _attachmentButtons.Controls.Add(_removeAttachmentButton);
        _attachmentButtons.FlowDirection = FlowDirection.TopDown;
        _attachmentButtons.Location = new Point(460, 0);
        _attachmentButtons.Margin = new Padding(6, 0, 0, 0);
        _attachmentButtons.Name = "_attachmentButtons";
        _attachmentButtons.Size = new Size(160, 72);
        _attachmentButtons.TabIndex = 1;
        _attachmentButtons.WrapContents = false;
        // 
        // _addAttachmentButton
        // 
        _addAttachmentButton.AutoSize = true;
        _addAttachmentButton.Location = new Point(3, 3);
        _addAttachmentButton.Name = "_addAttachmentButton";
        _addAttachmentButton.Size = new Size(154, 30);
        _addAttachmentButton.TabIndex = 0;
        _addAttachmentButton.Text = "Chọn tệp đính kèm";
        _addAttachmentButton.Click += AddAttachmentButton_Click;
        // 
        // _removeAttachmentButton
        // 
        _removeAttachmentButton.AutoSize = true;
        _removeAttachmentButton.Location = new Point(3, 39);
        _removeAttachmentButton.Name = "_removeAttachmentButton";
        _removeAttachmentButton.Size = new Size(80, 30);
        _removeAttachmentButton.TabIndex = 1;
        _removeAttachmentButton.Text = "Xóa tệp";
        _removeAttachmentButton.Click += RemoveAttachmentButton_Click;
        // 
        // _bottomBar
        // 
        _bottomBar.AutoSize = true;
        _bottomBar.ColumnCount = 2;
        _layout.SetColumnSpan(_bottomBar, 2);
        _bottomBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _bottomBar.ColumnStyles.Add(new ColumnStyle());
        _bottomBar.Controls.Add(_statusLabel, 0, 0);
        _bottomBar.Controls.Add(_actionButtons, 1, 0);
        _bottomBar.Dock = DockStyle.Fill;
        _bottomBar.Location = new Point(12, 559);
        _bottomBar.Margin = new Padding(0, 6, 0, 0);
        _bottomBar.Name = "_bottomBar";
        _bottomBar.RowCount = 1;
        _bottomBar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _bottomBar.Size = new Size(750, 42);
        _bottomBar.TabIndex = 12;
        // 
        // _statusLabel
        // 
        _statusLabel.Anchor = AnchorStyles.Left;
        _statusLabel.AutoSize = true;
        _statusLabel.Location = new Point(3, 11);
        _statusLabel.Name = "_statusLabel";
        _statusLabel.Size = new Size(77, 20);
        _statusLabel.TabIndex = 0;
        _statusLabel.Text = "Sẵn sàng";
        // 
        // _actionButtons
        // 
        _actionButtons.AutoSize = true;
        _actionButtons.Controls.Add(_clearButton);
        _actionButtons.Controls.Add(_sendButton);
        _actionButtons.Location = new Point(482, 3);
        _actionButtons.Name = "_actionButtons";
        _actionButtons.Size = new Size(265, 36);
        _actionButtons.TabIndex = 1;
        _actionButtons.WrapContents = false;
        // 
        // _clearButton
        // 
        _clearButton.AutoSize = true;
        _clearButton.Location = new Point(3, 3);
        _clearButton.Name = "_clearButton";
        _clearButton.Size = new Size(169, 30);
        _clearButton.TabIndex = 0;
        _clearButton.Text = "Xóa nội dung (Clear)";
        _clearButton.Click += ClearButton_Click;
        // 
        // _sendButton
        // 
        _sendButton.AutoSize = true;
        _sendButton.Location = new Point(178, 3);
        _sendButton.Name = "_sendButton";
        _sendButton.Size = new Size(84, 30);
        _sendButton.TabIndex = 1;
        _sendButton.Text = "Gửi Email";
        _sendButton.Click += SendButton_Click;
        // 
        // MainForm
        // 
        AutoScaleDimensions = new SizeF(120F, 120F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(774, 613);
        Controls.Add(_layout);
        Font = new Font("Segoe UI", 9.5F);
        MinimumSize = new Size(680, 620);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Gmail Sender";
        _layout.ResumeLayout(false);
        _layout.PerformLayout();
        _attachmentPanel.ResumeLayout(false);
        _attachmentPanel.PerformLayout();
        _attachmentButtons.ResumeLayout(false);
        _attachmentButtons.PerformLayout();
        _bottomBar.ResumeLayout(false);
        _bottomBar.PerformLayout();
        _actionButtons.ResumeLayout(false);
        _actionButtons.PerformLayout();
        ResumeLayout(false);
    }
}
