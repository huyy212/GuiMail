using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GuiMail
{
    public partial class Form1 : Form
    {
        private List<string> attachedFiles = new List<string>();
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string mailfrom = textBox1.Text.Trim();
            string mailto = textBox2.Text.Trim();
            string password = textBox3.Text.Trim();
            if (string.IsNullOrEmpty(mailfrom) || string.IsNullOrEmpty(mailto) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ From, To và App Password!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                using (SmtpClient smtpClient = new SmtpClient("smtp.gmail.com", 587))
                {
                    smtpClient.EnableSsl = true;
                    smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network;
                    smtpClient.UseDefaultCredentials = false;
                    smtpClient.Credentials = new NetworkCredential(mailfrom, password);
                    using (MailMessage message = new MailMessage())
                    {
                        message.From = new MailAddress(mailfrom);
                        message.To.Add(mailto);
                        message.SubjectEncoding = Encoding.UTF8;
                        message.BodyEncoding = Encoding.UTF8;
                        message.Subject = textBox4.Text.Trim();
                        message.IsBodyHtml = false; 
                        message.Body = richTextBox1.Text;
                        foreach (string filePath in attachedFiles)
                        {
                            if (File.Exists(filePath))
                            {
                                Attachment attachment = new Attachment(filePath);
                                message.Attachments.Add(attachment);
                            }
                        }

                        smtpClient.Send(message);
                        MessageBox.Show("Gửi email thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Gửi thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Title = "Chọn tệp đính kèm";
                openFileDialog.Multiselect = true; 
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    attachedFiles.Clear();
                    attachedFiles.AddRange(openFileDialog.FileNames);

                    List<string> fileNames = new List<string>();
                    foreach (string file in attachedFiles)
                    {
                        fileNames.Add(Path.GetFileName(file));
                    }
                    label6.Text = "Đã chọn: " + string.Join(", ", fileNames);
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox3.Clear();
            textBox2.Clear();
            textBox4.Clear();
            richTextBox1.Clear();
            attachedFiles.Clear();
            textBox1.Focus();
        }
    }
}
