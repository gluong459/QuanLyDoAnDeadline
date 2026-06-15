using System;
using System.Data.SqlClient;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Net.Mail;
using System.Windows;
using System.Windows.Input;

namespace QuanLyDoAnDeadline
{
    public partial class MainWindow : Window
    {
        public static string GlobalServerIP = "";
        public static string GlobalConnectionString = "";

        private string currentOTP = "";
        private string emailTarget = "";

        public MainWindow()
        {
            InitializeComponent();
            this.Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            this.Title = "Đang quét mạng LAN để tìm Máy chủ...";

            // Chạy ngầm việc quét Server liên tục để không làm đơ giao diện
            _ = Task.Run(async () =>
            {
                try
                {
                    using var udpClient = new UdpClient();
                    udpClient.Client.Bind(new IPEndPoint(IPAddress.Any, 8888));

                    // Vòng lặp quét liên tục mỗi 2s cho đến khi bắt được IP Server
                    while (string.IsNullOrEmpty(GlobalServerIP))
                    {
                        var receiveTask = udpClient.ReceiveAsync();
                        var timeoutTask = Task.Delay(2000);

                        var completedTask = await Task.WhenAny(receiveTask, timeoutTask);
                        if (completedTask == receiveTask)
                        {
                            var result = receiveTask.Result;
                            string message = Encoding.UTF8.GetString(result.Buffer);

                            if (message == "KANBAN_SERVER_HERE")
                            {
                                GlobalServerIP = result.RemoteEndPoint.Address.ToString();
                                GlobalConnectionString = $@"Data Source={GlobalServerIP},1433;Initial Catalog=QuanLyDoAnDeadline;User ID=sa;Password=123456;Encrypt=False;";

                                Application.Current.Dispatcher.Invoke(() => {
                                    this.Title = $"Đã kết nối Máy chủ: {GlobalServerIP}";
                                });
                                break; // Tìm thấy rồi thì thoát vòng lặp quét ngầm
                            }
                        }
                    }
                }
                catch { }
            });
        }

        private void Login_KeyDown(object sender, KeyEventArgs e) { if (e.Key == Key.Enter) BtnLogin_Click(sender, new RoutedEventArgs()); }
        private void Register_KeyDown(object sender, KeyEventArgs e) { if (e.Key == Key.Enter) BtnRegisterSubmit_Click(sender, new RoutedEventArgs()); }
        private void Forgot_KeyDown(object sender, KeyEventArgs e) { if (e.Key == Key.Enter) BtnSendOTP_Click(sender, new RoutedEventArgs()); }
        private void OTP_KeyDown(object sender, KeyEventArgs e) { if (e.Key == Key.Enter) BtnVerifyOTP_Click(sender, new RoutedEventArgs()); }
        private void Reset_KeyDown(object sender, KeyEventArgs e) { if (e.Key == Key.Enter) BtnSubmitNewPassword_Click(sender, new RoutedEventArgs()); }

        private void LinkRegister_Click(object sender, MouseButtonEventArgs e) { LoginForm.Visibility = Visibility.Collapsed; ForgotPasswordForm.Visibility = Visibility.Collapsed; ResetPasswordForm.Visibility = Visibility.Collapsed; RegisterForm.Visibility = Visibility.Visible; }
        private void LinkForgot_Click(object sender, MouseButtonEventArgs e) { LoginForm.Visibility = Visibility.Collapsed; RegisterForm.Visibility = Visibility.Collapsed; ResetPasswordForm.Visibility = Visibility.Collapsed; ForgotPasswordForm.Visibility = Visibility.Visible; }

        private void BtnBackToLogin_Click(object sender, RoutedEventArgs e)
        {
            RegisterForm.Visibility = Visibility.Collapsed; ForgotPasswordForm.Visibility = Visibility.Collapsed; ResetPasswordForm.Visibility = Visibility.Collapsed; LoginForm.Visibility = Visibility.Visible;
            txtOTP.Text = ""; txtNewPass.Password = ""; txtConfirmPass.Password = ""; OTPZone.Visibility = Visibility.Collapsed;
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            // Ném lỗi ngay nếu chưa kết nối được Server
            if (string.IsNullOrEmpty(GlobalServerIP)) { MessageBox.Show("Lỗi kết nối!\nKhông tìm thấy Máy chủ!", "Lỗi kết nối", MessageBoxButton.OK, MessageBoxImage.Error); return; }

            string username = txtUser.Text.Trim(); string password = txtPass.Password;
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password)) { MessageBox.Show("Vui lòng nhập đầy đủ tài khoản và mật khẩu!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning); return; }

            try
            {
                using (SqlConnection conn = new SqlConnection(GlobalConnectionString))
                {
                    conn.Open();
                    string query = "SELECT COUNT(*) FROM Users WHERE Username = @User AND Password = @Pass";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@User", username); cmd.Parameters.AddWithValue("@Pass", password);
                        if (Convert.ToInt32(cmd.ExecuteScalar()) > 0)
                        {
                            ProjectListWindow projectWin = new ProjectListWindow(username);
                            Application.Current.MainWindow = projectWin;
                            projectWin.Show();
                            this.Close();
                        }
                        else { MessageBox.Show("Sai tài khoản hoặc mật khẩu!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error); }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi kết nối cơ sở dữ liệu: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error); }
        }

        private void BtnRegisterSubmit_Click(object sender, RoutedEventArgs e)
        {
            // Ném lỗi ngay nếu chưa kết nối được Server
            if (string.IsNullOrEmpty(GlobalServerIP)) { MessageBox.Show("Lỗi kết nối!\nKhông tìm thấy Máy chủ!", "Lỗi kết nối", MessageBoxButton.OK, MessageBoxImage.Error); return; }

            string username = txtRegUser.Text.Trim(); string email = txtRegEmail.Text.Trim(); string password = txtRegPass.Password;
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password)) { MessageBox.Show("Vui lòng điền đầy đủ thông tin đăng ký!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning); return; }

            try
            {
                using (SqlConnection conn = new SqlConnection(GlobalConnectionString))
                {
                    conn.Open();
                    string checkQuery = "SELECT COUNT(*) FROM Users WHERE Username = @User OR Email = @Email";
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@User", username); checkCmd.Parameters.AddWithValue("@Email", email);
                        if (Convert.ToInt32(checkCmd.ExecuteScalar()) > 0) { MessageBox.Show("Tên đăng nhập hoặc Email đã được sử dụng!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error); return; }
                    }
                    string insertQuery = "INSERT INTO Users (Username, Password, Email) VALUES (@User, @Pass, @Email)";
                    using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn))
                    {
                        insertCmd.Parameters.AddWithValue("@User", username); insertCmd.Parameters.AddWithValue("@Pass", password); insertCmd.Parameters.AddWithValue("@Email", email);
                        insertCmd.ExecuteNonQuery();
                        MessageBox.Show("Đăng ký tài khoản thành công!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                        BtnBackToLogin_Click(sender, e);
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi khi đăng ký: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error); }
        }

        private void BtnSendOTP_Click(object sender, RoutedEventArgs e)
        {
            // Ném lỗi ngay nếu chưa kết nối được Server
            if (string.IsNullOrEmpty(GlobalServerIP)) { MessageBox.Show("Lỗi kết nối!\nKhông tìm thấy Máy chủ!", "Lỗi kết nối", MessageBoxButton.OK, MessageBoxImage.Error); return; }

            emailTarget = txtForgotEmail.Text.Trim();
            if (string.IsNullOrEmpty(emailTarget)) { MessageBox.Show("Vui lòng nhập Email để nhận mã!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning); return; }

            try
            {
                using (SqlConnection conn = new SqlConnection(GlobalConnectionString))
                {
                    conn.Open();
                    string query = "SELECT COUNT(*) FROM Users WHERE Email = @Email";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Email", emailTarget);
                        if (Convert.ToInt32(cmd.ExecuteScalar()) == 0) { MessageBox.Show("Email này chưa được đăng ký trong hệ thống!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error); return; }
                    }
                }

                currentOTP = new Random().Next(100000, 999999).ToString();
                MailMessage message = new MailMessage("gluong27@gmail.com", emailTarget) { Subject = "Ma xac nhan OTP khoi phuc mat khau", Body = $"Mã xác nhận OTP của bạn là: {currentOTP}\nVui lòng nhập mã này vào phần mềm để xác thực." };
                SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587) { Credentials = new NetworkCredential("gluong27@gmail.com", "yhthuqfinlvxhxrd"), EnableSsl = true };
                smtp.Send(message);

                MessageBox.Show("Mã OTP đã được gửi thành công! Vui lòng kiểm tra hộp thư.", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                OTPZone.Visibility = Visibility.Visible;
            }
            catch (Exception ex) { MessageBox.Show("Lỗi hệ thống gửi thư: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error); }
        }

        private void BtnVerifyOTP_Click(object sender, RoutedEventArgs e)
        {
            if (txtOTP.Text.Trim() == currentOTP && !string.IsNullOrEmpty(currentOTP)) { ForgotPasswordForm.Visibility = Visibility.Collapsed; ResetPasswordForm.Visibility = Visibility.Visible; }
            else { MessageBox.Show("Mã xác nhận OTP không chính xác. Vui lòng thử lại!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error); }
        }

        private void BtnSubmitNewPassword_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(GlobalServerIP)) { MessageBox.Show("Lỗi kết nối!\nKhông tìm thấy Máy chủ!", "Lỗi kết nối", MessageBoxButton.OK, MessageBoxImage.Error); return; }

            string newPass = txtNewPass.Password; string confirmPass = txtConfirmPass.Password;
            if (string.IsNullOrEmpty(newPass) || string.IsNullOrEmpty(confirmPass)) { MessageBox.Show("Vui lòng nhập đầy đủ mật khẩu!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            if (newPass != confirmPass) { MessageBox.Show("Mật khẩu xác nhận không khớp!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error); return; }

            try
            {
                using (SqlConnection conn = new SqlConnection(GlobalConnectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("UPDATE Users SET Password = @NewPass WHERE Email = @Email", conn))
                    {
                        cmd.Parameters.AddWithValue("@NewPass", newPass); cmd.Parameters.AddWithValue("@Email", emailTarget);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Đổi mật khẩu thành công! Vui lòng đăng nhập lại.", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                BtnBackToLogin_Click(sender, e);
            }
            catch (Exception ex) { MessageBox.Show("Lỗi cập nhật mật khẩu mới: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error); }
        }
    }
}