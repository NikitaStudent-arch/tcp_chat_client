using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace tcp_chat_client
{
    public partial class Form1 : Form
    {
        private string server_ip = "127.0.0.1";
        private int port = 5000;
        private string PathPhoto = "";
        public Form1()
        {
            InitializeComponent();
        }

        private void btn_open_picture_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Оберіть зображення";
            openFileDialog.Filter = "Зображення (*.jpg;*.jpeg;*.png;*.bmp;*.gif;*.webp)|*.jpg;*.jpeg;*.png;*.bmp;*.gif;*.webp|" +
                        "JPEG (*.jpg;*.jpeg)|*.jpg;*.jpeg|" +
                        "PNG (*.png)|*.png|" +
                        "BMP (*.bmp)|*.bmp|" +
                        "GIF (*.gif)|*.gif|" +
                        "WebP (*.webp)|*.webp|" +
                        "Усі файли (*.*)|*.*";
            if(openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string filePath = openFileDialog.FileName;
                picture_box.Image = Image.FromFile(filePath);
                picture_box.SizeMode = PictureBoxSizeMode.Zoom;
                PathPhoto = filePath;
            }
        }

        private async void btn_send_Click(object sender, EventArgs e)
        {
            if (PathPhoto == "")
            {
                tb_print_message.Invoke((MethodInvoker)(() =>
                tb_print_message.Text += "Оберіть зображення!\n"));
                return;
            }

            btn_send.Enabled = false;

            try
            {
                using (TcpClient tcpClient = new TcpClient())
                {
                    await tcpClient.ConnectAsync(server_ip, port);
                    using(NetworkStream stream = tcpClient.GetStream())
                    {
                        string message = tb_message.Text;
                        byte[] message_bytes = Encoding.UTF8.GetBytes(message);
                        byte[] message_size = BitConverter.GetBytes(message_bytes.Length);
                        await stream.WriteAsync(message_size, 0, message_size.Length);
                        await stream.WriteAsync(message_bytes, 0, message_bytes.Length);

                        FileInfo fileInfo = new FileInfo(PathPhoto);
                        long file_size = fileInfo.Length;
                        byte[] size_header = BitConverter.GetBytes(file_size);
                        await stream.WriteAsync(size_header, 0, size_header.Length);

                        byte[] buffer = new byte[64 * 1024];

                        FileStream fileStream = new FileStream(
                            PathPhoto, 
                            FileMode.Open,
                            FileAccess.Read,
                            FileShare.Read,
                            bufferSize: buffer.Length
                            );

                        int bytes_read = 0;
                        while((bytes_read = fileStream.Read(buffer, 0, buffer.Length)) > 0)
                        {
                            await stream.WriteAsync(buffer, 0, bytes_read);
                        }
                    }
                }
                tb_print_message.Invoke((MethodInvoker)(() =>
                tb_print_message.Text += "Зображення успішно відправлено!\n"));
            }
            catch (Exception ex)
            {
                tb_print_message.Invoke((MethodInvoker)(() =>
                tb_print_message.Text += $"Помилка відправки: {ex.Message}\n"));
            }
        }
    }
}