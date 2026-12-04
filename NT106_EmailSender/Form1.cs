using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace NT106_EmailSender 
{
    public partial class Form1 : Form
    {
        private TextBox txtFrom = null!;
        private TextBox txtPassword = null!;
        private TextBox txtTo = null!;
        private TextBox txtSubject = null!;
        private TextBox txtBody = null!;
        private ListBox lstAttachments = null!;
        private Button btnAddFile = null!;
        private Button btnRemoveFile = null!;
        private Button btnSend = null!;
        private Label lblStatus = null!;
        private TextBox txtLog = null!;

        private readonly List<string> _attachmentPaths = new List<string>();

        public Form1()
        {
            InitializeComponent();
            SetupUI();
        }

        private void SetupUI()
        {
            this.Text = "NT106 - Ứng dụng gửi Email qua Gmail SMTP (MailKit)";
            this.ClientSize = new Size(840, 690);
            this.MinimumSize = new Size(840, 690);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 9.5f);

            var lblFrom = new Label { Text = "Gmail gửi:", Location = new Point(15, 18), Size = new Size(115, 23) };
            txtFrom = new TextBox { Location = new Point(135, 15), Size = new Size(270, 25), PlaceholderText = "example@gmail.com" };

            var lblPass = new Label { Text = "App Password:", Location = new Point(420, 18), Size = new Size(105, 23) };
            txtPassword = new TextBox
            {
                Location = new Point(530, 15),
                Size = new Size(290, 25),
                UseSystemPasswordChar = true,
                PlaceholderText = "Nhập 16 ký tự App Password"
            };

            var lblTo = new Label { Text = "Người nhận (To):", Location = new Point(15, 53), Size = new Size(115, 23) };
            txtTo = new TextBox
            {
                Location = new Point(135, 50),
                Size = new Size(685, 25),
                PlaceholderText = "nguoinhan@gmail.com (nhiều email cách nhau bằng dấu phẩy)"
            };

            var lblSubject = new Label { Text = "Tiêu đề:", Location = new Point(15, 88), Size = new Size(115, 23) };
            txtSubject = new TextBox
            {
                Location = new Point(135, 85),
                Size = new Size(685, 25),
                PlaceholderText = "Nhập tiêu đề tiếng Việt có dấu..."
            };

            var lblBody = new Label { Text = "Nội dung:", Location = new Point(15, 123), Size = new Size(115, 23) };
            txtBody = new TextBox
            {
                Location = new Point(135, 120),
                Size = new Size(685, 145),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                AcceptsReturn = true
            };

            var lblAttach = new Label { Text = "Tệp đính kèm:", Location = new Point(15, 280), Size = new Size(115, 23) };
            lstAttachments = new ListBox { Location = new Point(135, 278), Size = new Size(535, 82) };

            btnAddFile = new Button { Text = "+ Chọn tệp...", Location = new Point(680, 278), Size = new Size(140, 36) };
            btnAddFile.Click += BtnAddFile_Click;

            btnRemoveFile = new Button { Text = "Xóa tệp", Location = new Point(680, 322), Size = new Size(140, 36) };
            btnRemoveFile.Click += BtnRemoveFile_Click;

            btnSend = new Button
            {
                Text = "Gửi Email",
                Location = new Point(135, 372),
                Size = new Size(160, 38),
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold)
            };
            btnSend.Click += BtnSend_Click;

            lblStatus = new Label
            {
                Text = "Sẵn sàng.",
                Location = new Point(310, 381),
                Size = new Size(510, 23),
                ForeColor = Color.DimGray
            };

            var lblLog = new Label
            {
                Text = "Nhật ký giao thức SMTP (Protocol Log):",
                Location = new Point(15, 422),
                Size = new Size(500, 23),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };

            txtLog = new TextBox
            {
                Location = new Point(15, 448),
                Size = new Size(805, 225),
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Both,
                WordWrap = false,
                Font = new Font("Consolas", 9.5f),
                BackColor = Color.FromArgb(24, 24, 24),
                ForeColor = Color.LightGreen
            };

            this.Controls.AddRange(new Control[]
            {
                lblFrom, txtFrom, lblPass, txtPassword,
                lblTo, txtTo,
                lblSubject, txtSubject,
                lblBody, txtBody,
                lblAttach, lstAttachments, btnAddFile, btnRemoveFile,
                btnSend, lblStatus,
                lblLog, txtLog
            });
        }

        private void BtnAddFile_Click(object? sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog
            {
                Title = "Chọn tệp đính kèm",
                Multiselect = true
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                foreach (string path in dialog.FileNames)
                {
                    if (!_attachmentPaths.Contains(path))
                    {
                        _attachmentPaths.Add(path);
                        lstAttachments.Items.Add(Path.GetFileName(path) + $" ({new FileInfo(path).Length / 1024} KB)");
                    }
                }
            }
        }

        private void BtnRemoveFile_Click(object? sender, EventArgs e)
        {
            int idx = lstAttachments.SelectedIndex;
            if (idx >= 0)
            {
                _attachmentPaths.RemoveAt(idx);
                lstAttachments.Items.RemoveAt(idx);
            }
        }

        private async void BtnSend_Click(object? sender, EventArgs e)
        {
            string fromEmail = txtFrom.Text.Trim();
            string appPassword = txtPassword.Text.Replace(" ", "").Trim();
            string toRaw = txtTo.Text.Trim();

            if (string.IsNullOrEmpty(fromEmail) || string.IsNullOrEmpty(appPassword) || string.IsNullOrEmpty(toRaw))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Gmail gửi, App Password và Email người nhận.",
                    "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnSend.Enabled = false;
            lblStatus.ForeColor = Color.DarkBlue;
            lblStatus.Text = "Đang kết nối smtp.gmail.com:587 và gửi thư...";
            txtLog.Clear();

            using var logStream = new MemoryStream();

            try
            {
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(fromEmail, fromEmail));

                string[] recipients = toRaw.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (string rcpt in recipients)
                {
                    message.To.Add(MailboxAddress.Parse(rcpt.Trim()));
                }

                message.Subject = txtSubject.Text;

                var bodyBuilder = new BodyBuilder
                {
                    TextBody = txtBody.Text
                };

                foreach (string filePath in _attachmentPaths)
                {
                    bodyBuilder.Attachments.Add(filePath);
                }

                message.Body = bodyBuilder.ToMessageBody();

                using (var logger = new ProtocolLogger(logStream, leaveOpen: true))
                using (var client = new SmtpClient(logger))
                {
                    await client.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
                    await client.AuthenticateAsync(fromEmail, appPassword);
                    await client.SendAsync(message);
                    await client.DisconnectAsync(true);
                }

                lblStatus.ForeColor = Color.Green;
                lblStatus.Text = "Gửi email thành công!";
                MessageBox.Show("Email đã được gửi thành công!", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                lblStatus.ForeColor = Color.Red;
                lblStatus.Text = "Gửi thất bại. Xem chi tiết lỗi bên dưới.";
                MessageBox.Show($"Lỗi khi gửi email:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                string rawLog = Encoding.UTF8.GetString(logStream.ToArray());
                txtLog.Text = rawLog.Replace("\r\n", "\n").Replace("\n", Environment.NewLine);
                btnSend.Enabled = true;
            }
        }
    }
}