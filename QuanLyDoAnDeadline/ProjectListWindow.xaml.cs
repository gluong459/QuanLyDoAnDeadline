using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.SqlClient;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using Microsoft.AspNetCore.SignalR.Client;
using System.IO;

namespace QuanLyDoAnDeadline
{
    public class ProjectItem
    {
        public int ProjectID { get; set; }
        public string ProjectName { get; set; }
        public DateTime? Deadline { get; set; }
        public int Progress { get; set; }

        public string DisplayDeadline => Deadline.HasValue ? "Hạn chót: " + Deadline.Value.ToString("dd/MM/yyyy") : "Không có hạn";
        public string DisplayProgress => $"{Progress}%";

        public string ProgressColor
        {
            get
            {
                int r = Progress <= 50 ? 220 : (int)(220 - (Progress - 50) * 4.4);
                int g = Progress >= 50 ? 180 : (int)(Progress * 3.6);
                int b = 50;

                r = Math.Max(0, Math.Min(255, r));
                g = Math.Max(0, Math.Min(255, g));

                return $"#{r:X2}{g:X2}{b:X2}";
            }
        }
    }

    public class TaskItem
    {
        public int TaskID { get; set; }
        public string TaskName { get; set; }
        public string Username { get; set; }
        public DateTime? Deadline { get; set; }
        public string Status { get; set; }
        public int Progress { get; set; }

        public string DisplayDeadline => Deadline.HasValue ? Deadline.Value.ToString("dd/MM/yyyy") : "Không có hạn";
        public string DeadlineColor => (Deadline.HasValue && Deadline.Value.Date < DateTime.Now.Date && Status != "DONE") ? "Red" : "#555555";
        public string DisplayProgress => $"{Progress}%";

        public string ProgressColor
        {
            get
            {
                int r = Progress <= 50 ? 220 : (int)(220 - (Progress - 50) * 4.4);
                int g = Progress >= 50 ? 180 : (int)(Progress * 3.6);
                int b = 50;

                r = Math.Max(0, Math.Min(255, r));
                g = Math.Max(0, Math.Min(255, g));

                return $"#{r:X2}{g:X2}{b:X2}";
            }
        }
    }

    public class SubTaskItem
    {
        public int SubTaskID { get; set; }
        public string SubTaskName { get; set; }
        public bool IsCompleted { get; set; }

        public string CompletedBy { get; set; }
        public string AvatarPath { get; set; }
        public string FullName { get; set; }

        public Visibility CompletedVisibility => IsCompleted && !string.IsNullOrEmpty(CompletedBy) ? Visibility.Visible : Visibility.Collapsed;
        public string DisplayName => !string.IsNullOrEmpty(FullName) ? FullName : CompletedBy;
        public string AvatarChar => string.IsNullOrEmpty(CompletedBy) ? "" : CompletedBy.Substring(0, 1).ToUpper();

        public Brush AvatarImageBrush
        {
            get
            {
                if (!string.IsNullOrEmpty(AvatarPath))
                {
                    try
                    {
                        if (AvatarPath.Length > 200)
                        {
                            byte[] binaryData = Convert.FromBase64String(AvatarPath);
                            using (var stream = new MemoryStream(binaryData))
                            {
                                var image = new BitmapImage();
                                image.BeginInit();
                                image.CacheOption = BitmapCacheOption.OnLoad;
                                image.StreamSource = stream;
                                image.EndInit();
                                return new ImageBrush(image);
                            }
                        }
                        else { return new ImageBrush(new BitmapImage(new Uri(AvatarPath))); }
                    }
                    catch { return Brushes.Transparent; }
                }
                return Brushes.Transparent;
            }
        }
        public Visibility CharVisibility => string.IsNullOrEmpty(AvatarPath) ? Visibility.Visible : Visibility.Collapsed;
    }

    public class UserItem
    {
        public string Username { get; set; }
        public string Email { get; set; }
        public string AvatarPath { get; set; }
        public string FullName { get; set; }

        public string AvatarChar => string.IsNullOrEmpty(Username) ? "U" : Username.Substring(0, 1).ToUpper();
        public string DisplayName => !string.IsNullOrEmpty(FullName) ? FullName : Username;
        public string DisplayInfo => $"{DisplayName} ({Email})";

        public Brush AvatarImageBrush
        {
            get
            {
                if (!string.IsNullOrEmpty(AvatarPath))
                {
                    try
                    {
                        if (AvatarPath.Length > 200)
                        {
                            byte[] binaryData = Convert.FromBase64String(AvatarPath);
                            using (var stream = new MemoryStream(binaryData))
                            {
                                var image = new BitmapImage();
                                image.BeginInit();
                                image.CacheOption = BitmapCacheOption.OnLoad;
                                image.StreamSource = stream;
                                image.EndInit();
                                return new ImageBrush(image);
                            }
                        }
                        else { return new ImageBrush(new BitmapImage(new Uri(AvatarPath))); }
                    }
                    catch { return Brushes.Transparent; }
                }
                return Brushes.Transparent;
            }
        }
        public Visibility CharVisibility => string.IsNullOrEmpty(AvatarPath) ? Visibility.Visible : Visibility.Collapsed;
    }

    public class ProjectMemberItem
    {
        public string Username { get; set; }
        public string Email { get; set; }
        public string AvatarPath { get; set; }
        public string FullName { get; set; }
        public string Role { get; set; }

        public Visibility KickVisibility { get; set; } = Visibility.Collapsed;

        public string AvatarChar => string.IsNullOrEmpty(Username) ? "U" : Username.Substring(0, 1).ToUpper();
        public string DisplayName => !string.IsNullOrEmpty(FullName) ? FullName : Username;

        public Brush AvatarImageBrush
        {
            get
            {
                if (!string.IsNullOrEmpty(AvatarPath))
                {
                    try
                    {
                        if (AvatarPath.Length > 200)
                        {
                            byte[] binaryData = Convert.FromBase64String(AvatarPath);
                            using (var stream = new MemoryStream(binaryData))
                            {
                                var image = new BitmapImage();
                                image.BeginInit();
                                image.CacheOption = BitmapCacheOption.OnLoad;
                                image.StreamSource = stream;
                                image.EndInit();
                                return new ImageBrush(image);
                            }
                        }
                        else { return new ImageBrush(new BitmapImage(new Uri(AvatarPath))); }
                    }
                    catch { return Brushes.Transparent; }
                }
                return Brushes.Transparent;
            }
        }
        public Visibility CharVisibility => string.IsNullOrEmpty(AvatarPath) ? Visibility.Visible : Visibility.Collapsed;

        public Brush RoleBackground => Role == "Trưởng nhóm" ? (Brush)new BrushConverter().ConvertFrom("#FFEBEE") : (Brush)new BrushConverter().ConvertFrom("#E8F5E9");
        public Brush RoleForeground => Role == "Trưởng nhóm" ? (Brush)new BrushConverter().ConvertFrom("#D32F2F") : (Brush)new BrushConverter().ConvertFrom("#2E7D32");
    }

    public partial class ProjectListWindow : Window
    {
        private string connectionString = MainWindow.GlobalConnectionString;

        private string currentUser;
        private string currentUserAvatarCache = "";
        private string currentUserFullNameCache = "";
        private string currentUserBioCache = "";

        private int currentProjectID = 0;
        private int selectedTaskIDForDetails = 0;
        private string selectedAvatarPath = "";

        private bool isDarkMode = false;

        private ObservableCollection<UserItem> searchResults = new ObservableCollection<UserItem>();
        private ObservableCollection<UserItem> selectedMembers = new ObservableCollection<UserItem>();

        private ObservableCollection<UserItem> searchNewMemberResults = new ObservableCollection<UserItem>();
        private ObservableCollection<UserItem> selectedNewMembers = new ObservableCollection<UserItem>();

        private HubConnection hubConnection;

        public ProjectListWindow(string username)
        {
            InitializeComponent();
            currentUser = username;
            txtWelcome_List.Text = username;
            txtWelcome_Board.Text = username;

            txtAvatarChar_List.Text = username.Substring(0, 1).ToUpper();
            txtAvatarChar_Board.Text = username.Substring(0, 1).ToUpper();
            txtProfileAvatarChar.Text = username.Substring(0, 1).ToUpper();
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            listSearchResults.ItemsSource = searchResults;
            listSelectedMembers.ItemsSource = selectedMembers;

            listSearchNewMemberResults.ItemsSource = searchNewMemberResults;
            listSelectedNewMembers.ItemsSource = selectedNewMembers;

            LoadUserInfo();
            LoadProjects();

            hubConnection = new HubConnectionBuilder()
                .WithUrl($"http://{MainWindow.GlobalServerIP}:5000/kanbanhub")
                .WithAutomaticReconnect()
                .Build();

            hubConnection.On<int>("ReceiveUpdateSignal", (projectId) =>
            {
                Application.Current.Dispatcher.Invoke(() =>
                {
                    LoadProjects();
                    if (currentProjectID == projectId)
                    {
                        LoadTasks();
                        if (OverlayMembers.Visibility == Visibility.Visible) LoadProjectMembers();
                        if (OverlayTaskDetails.Visibility == Visibility.Visible) LoadSubTasks();
                    }
                });
            });

            try { await hubConnection.StartAsync(); } catch { }
        }

        private void BtnToggleTheme_Click(object sender, RoutedEventArgs e)
        {
            isDarkMode = !isDarkMode;
            if (isDarkMode)
            {
                this.Resources["BgMain"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F3F3F3"));
                this.Resources["BgCard"] = new SolidColorBrush(Colors.White);
                this.Resources["BgColumn"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#EAEAEA"));
                this.Resources["BgInput"] = new SolidColorBrush(Colors.White);
                this.Resources["TextMain"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#1E1E1E"));
                this.Resources["TextTitle"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#005A9E")); // Xanh đậm
                this.Resources["BorderMain"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#CCCCCC"));
                this.Resources["AccentBtn"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#0078D7"));
                BtnThemeList.Content = "🌙 Sáng";
                BtnThemeBoard.Content = "🌙 Sáng";
            }
            else
            {
                this.Resources["BgMain"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#1E1E1E"));
                this.Resources["BgCard"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#252526"));
                this.Resources["BgColumn"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2D2D30"));
                this.Resources["BgInput"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#1E1E1E"));
                this.Resources["TextMain"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#D4D4D4"));
                this.Resources["TextTitle"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#4EC9B0"));
                this.Resources["BorderMain"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#3F3F46"));
                this.Resources["AccentBtn"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#007ACC"));
                BtnThemeList.Content = "💡 Tối";
                BtnThemeBoard.Content = "💡 Tối";
            }
        }

        private void ShowOverlay(Grid overlay, Border box)
        {
            overlay.Opacity = 0;
            overlay.Visibility = Visibility.Visible;
            DoubleAnimation bgFade = new DoubleAnimation(0, 1, TimeSpan.FromSeconds(0.2));
            overlay.BeginAnimation(UIElement.OpacityProperty, bgFade);
            Storyboard boxAnimIn = (Storyboard)FindResource("OverlayFadeIn");
            boxAnimIn.Begin(box);
        }

        private void HideOverlay(Grid overlay, Border box)
        {
            DoubleAnimation bgFade = new DoubleAnimation(1, 0, TimeSpan.FromSeconds(0.2));
            bgFade.Completed += (s, e) => { overlay.Visibility = Visibility.Collapsed; };
            overlay.BeginAnimation(UIElement.OpacityProperty, bgFade);
            Storyboard boxAnimOut = (Storyboard)FindResource("OverlayFadeOut");
            boxAnimOut.Begin(box);
        }

        private void LoadUserInfo()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT FullName, AvatarPath, Bio FROM Users WHERE Username = @User";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@User", currentUser);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                currentUserFullNameCache = reader["FullName"] != DBNull.Value ? reader["FullName"].ToString() : "";
                                currentUserAvatarCache = reader["AvatarPath"] != DBNull.Value ? reader["AvatarPath"].ToString() : "";
                                currentUserBioCache = reader["Bio"] != DBNull.Value ? reader["Bio"].ToString() : "";

                                string displayWelcome = !string.IsNullOrEmpty(currentUserFullNameCache) ? currentUserFullNameCache : currentUser;
                                txtWelcome_List.Text = displayWelcome;
                                txtWelcome_Board.Text = displayWelcome;

                                if (!string.IsNullOrEmpty(currentUserAvatarCache))
                                {
                                    try
                                    {
                                        Brush brush = Brushes.Transparent;
                                        if (currentUserAvatarCache.Length > 200)
                                        {
                                            byte[] binaryData = Convert.FromBase64String(currentUserAvatarCache);
                                            using (var stream = new MemoryStream(binaryData))
                                            {
                                                var image = new BitmapImage();
                                                image.BeginInit();
                                                image.CacheOption = BitmapCacheOption.OnLoad;
                                                image.StreamSource = stream;
                                                image.EndInit();
                                                brush = new ImageBrush(image);
                                            }
                                        }
                                        else
                                        {
                                            brush = new ImageBrush(new BitmapImage(new Uri(currentUserAvatarCache)));
                                        }

                                        elAvatar_List.Fill = brush;
                                        elAvatar_Board.Fill = brush;
                                        txtAvatarChar_List.Visibility = Visibility.Collapsed;
                                        txtAvatarChar_Board.Visibility = Visibility.Collapsed;
                                    }
                                    catch { }
                                }
                            }
                        }
                    }
                }
            }
            catch { }
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            new MainWindow().Show();
            this.Close();
        }

        private void Avatar_Click(object sender, MouseButtonEventArgs e)
        {
            txtProfileFullName.Text = currentUserFullNameCache;
            txtProfileBio.Text = currentUserBioCache;
            selectedAvatarPath = currentUserAvatarCache;
            UpdateProfileOverlayAvatar();
            ShowOverlay(OverlayProfile, BoxProfile);
        }

        private void UpdateProfileOverlayAvatar()
        {
            if (!string.IsNullOrEmpty(selectedAvatarPath))
            {
                try
                {
                    if (selectedAvatarPath.Length > 200 && !selectedAvatarPath.Contains("\\"))
                    {
                        byte[] binaryData = Convert.FromBase64String(selectedAvatarPath);
                        using (var stream = new MemoryStream(binaryData))
                        {
                            var image = new BitmapImage();
                            image.BeginInit();
                            image.CacheOption = BitmapCacheOption.OnLoad;
                            image.StreamSource = stream;
                            image.EndInit();
                            elProfileAvatar.Fill = new ImageBrush(image);
                        }
                    }
                    else
                    {
                        elProfileAvatar.Fill = new ImageBrush(new BitmapImage(new Uri(selectedAvatarPath)));
                    }
                    txtProfileAvatarChar.Visibility = Visibility.Collapsed;
                }
                catch { }
            }
        }

        private void BtnSelectProfileImage_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image files (*.png;*.jpeg;*.jpg)|*.png;*.jpeg;*.jpg|All files (*.*)|*.*";
            if (openFileDialog.ShowDialog() == true)
            {
                selectedAvatarPath = openFileDialog.FileName;
                UpdateProfileOverlayAvatar();
            }
        }

        private void BtnSaveProfile_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string avatarDataToSave = selectedAvatarPath;
                    if (!string.IsNullOrEmpty(selectedAvatarPath) && selectedAvatarPath.Contains("\\"))
                    {
                        byte[] imageArray = File.ReadAllBytes(selectedAvatarPath);
                        avatarDataToSave = Convert.ToBase64String(imageArray);
                    }

                    string query = "UPDATE Users SET FullName = @FullName, Bio = @Bio, AvatarPath = @AvatarPath WHERE Username = @User";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@FullName", txtProfileFullName.Text.Trim());
                        cmd.Parameters.AddWithValue("@Bio", txtProfileBio.Text.Trim());
                        cmd.Parameters.AddWithValue("@AvatarPath", avatarDataToSave);
                        cmd.Parameters.AddWithValue("@User", currentUser);
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadUserInfo();
                HideOverlay(OverlayProfile, BoxProfile);
            }
            catch { }
        }

        private void BtnCancelProfile_Click(object sender, RoutedEventArgs e) => HideOverlay(OverlayProfile, BoxProfile);

        private void LoadProjects()
        {
            List<ProjectItem> projects = new List<ProjectItem>();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"SELECT p.ProjectID, p.ProjectName, p.Deadline, 
                                     ISNULL((SELECT AVG(Progress) FROM Tasks WHERE ProjectID = p.ProjectID), 0) AS CalculatedProgress 
                                     FROM Projects p 
                                     INNER JOIN ProjectMembers pm ON p.ProjectID = pm.ProjectID 
                                     WHERE pm.Username = @User";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@User", currentUser);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                projects.Add(new ProjectItem
                                {
                                    ProjectID = Convert.ToInt32(reader["ProjectID"]),
                                    ProjectName = reader["ProjectName"].ToString(),
                                    Deadline = reader["Deadline"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["Deadline"]) : null,
                                    Progress = Convert.ToInt32(reader["CalculatedProgress"])
                                });
                            }
                        }
                    }
                }
                listProjects.ItemsSource = projects;
            }
            catch { }
        }

        private void ProjectCard_Click(object sender, MouseButtonEventArgs e)
        {
            if (sender is FrameworkElement element && element.DataContext is ProjectItem proj)
            {
                currentProjectID = proj.ProjectID;
                txtProjectTitle.Text = "BẢNG CÔNG VIỆC: " + proj.ProjectName.ToUpper();
                LoadTasks();

                ViewProjectList.Visibility = Visibility.Collapsed;
                ViewKanbanBoard.Visibility = Visibility.Visible;

                Storyboard fadeIn = (Storyboard)FindResource("FadeInTransition");
                fadeIn.Begin(ViewKanbanBoard);
            }
        }

        private void BtnBackToList_Click(object sender, RoutedEventArgs e)
        {
            LoadProjects();
            ViewKanbanBoard.Visibility = Visibility.Collapsed;
            ViewProjectList.Visibility = Visibility.Visible;

            Storyboard fadeIn = (Storyboard)FindResource("FadeInTransition");
            fadeIn.Begin(ViewProjectList);
        }

        private void BtnOpenCreateProject_Click(object sender, RoutedEventArgs e)
        {
            txtProjectName.Text = "";
            dpProjectDeadline.SelectedDate = null;
            txtSearchUser.Text = "";
            searchResults.Clear();
            selectedMembers.Clear();

            selectedMembers.Add(new UserItem
            {
                Username = currentUser,
                Email = "You",
                AvatarPath = currentUserAvatarCache,
                FullName = currentUserFullNameCache
            });

            ShowOverlay(OverlayCreateProject, BoxCreateProject);
        }

        private void BtnCancelCreateProject_Click(object sender, RoutedEventArgs e) => HideOverlay(OverlayCreateProject, BoxCreateProject);

        private void BtnSearchUser_Click(object sender, RoutedEventArgs e)
        {
            string keyword = txtSearchUser.Text.Trim();
            if (string.IsNullOrEmpty(keyword)) return;
            searchResults.Clear();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT Username, Email, AvatarPath, FullName FROM Users WHERE (Username LIKE @Keyword OR Email LIKE @Keyword) AND Username != @CurrentUser";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Keyword", "%" + keyword + "%");
                        cmd.Parameters.AddWithValue("@CurrentUser", currentUser);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                searchResults.Add(new UserItem
                                {
                                    Username = reader["Username"].ToString(),
                                    Email = reader["Email"].ToString(),
                                    AvatarPath = reader["AvatarPath"] != DBNull.Value ? reader["AvatarPath"].ToString() : "",
                                    FullName = reader["FullName"] != DBNull.Value ? reader["FullName"].ToString() : ""
                                });
                            }
                        }
                    }
                }
            }
            catch { }
        }

        private void AddMember_DoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (listSearchResults.SelectedItem is UserItem selectedUser && !selectedMembers.Any(u => u.Username == selectedUser.Username))
                selectedMembers.Add(selectedUser);
        }

        private void RemoveMember_DoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (listSelectedMembers.SelectedItem is UserItem selectedUser && selectedUser.Username != currentUser)
                selectedMembers.Remove(selectedUser);
        }

        private void BtnSaveProject_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(txtProjectName.Text.Trim())) return;
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlTransaction transaction = conn.BeginTransaction();
                    try
                    {
                        string insertProject = "INSERT INTO Projects (ProjectName, Deadline, CreatedBy) OUTPUT INSERTED.ProjectID VALUES (@Name, @Deadline, @CreatedBy)";
                        int newProjectID;
                        using (SqlCommand cmd = new SqlCommand(insertProject, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@Name", txtProjectName.Text.Trim());
                            cmd.Parameters.AddWithValue("@CreatedBy", currentUser);
                            if (dpProjectDeadline.SelectedDate.HasValue) cmd.Parameters.AddWithValue("@Deadline", dpProjectDeadline.SelectedDate.Value);
                            else cmd.Parameters.AddWithValue("@Deadline", DBNull.Value);
                            newProjectID = (int)cmd.ExecuteScalar();
                        }

                        string insertMember = "INSERT INTO ProjectMembers (ProjectID, Username) VALUES (@ProjectID, @Username)";
                        foreach (var member in selectedMembers)
                        {
                            using (SqlCommand cmd = new SqlCommand(insertMember, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@ProjectID", newProjectID);
                                cmd.Parameters.AddWithValue("@Username", member.Username);
                                cmd.ExecuteNonQuery();
                            }
                        }
                        transaction.Commit();
                        HideOverlay(OverlayCreateProject, BoxCreateProject);
                        LoadProjects();
                    }
                    catch { transaction.Rollback(); }
                }
            }
            catch { }
        }

        private void BtnShowMembers_Click(object sender, RoutedEventArgs e)
        {
            if (currentProjectID == 0) return;
            LoadProjectMembers();
            ShowOverlay(OverlayMembers, BoxMembers);
        }

        private void BtnCloseMembers_Click(object sender, RoutedEventArgs e) => HideOverlay(OverlayMembers, BoxMembers);

        private void LoadProjectMembers()
        {
            List<ProjectMemberItem> members = new List<ProjectMemberItem>();
            string projectLeader = "";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("SELECT CreatedBy FROM Projects WHERE ProjectID = @ProjectID", conn))
                    {
                        cmd.Parameters.AddWithValue("@ProjectID", currentProjectID);
                        projectLeader = cmd.ExecuteScalar()?.ToString() ?? "";
                    }

                    string query = @"
                        SELECT u.Username, u.Email, u.FullName, u.AvatarPath
                        FROM ProjectMembers pm
                        INNER JOIN Users u ON pm.Username = u.Username
                        WHERE pm.ProjectID = @ProjectID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ProjectID", currentProjectID);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string username = reader["Username"].ToString();
                                bool isLeader = (username == projectLeader);

                                members.Add(new ProjectMemberItem
                                {
                                    Username = username,
                                    Email = reader["Email"].ToString(),
                                    FullName = reader["FullName"] != DBNull.Value ? reader["FullName"].ToString() : "",
                                    AvatarPath = reader["AvatarPath"] != DBNull.Value ? reader["AvatarPath"].ToString() : "",
                                    Role = isLeader ? "Trưởng nhóm" : "Thành viên",
                                    KickVisibility = (currentUser == projectLeader && !isLeader) ? Visibility.Visible : Visibility.Collapsed
                                });
                            }
                        }
                    }
                }
                members = members.OrderBy(m => m.Role == "Thành viên").ToList();
                listProjectMembers.ItemsSource = members;
            }
            catch { }
        }

        private async void BtnKickMember_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is ProjectMemberItem member)
            {
                if (MessageBox.Show($"Bạn có chắc muốn xóa {member.DisplayName} khỏi đồ án?", "Xác nhận", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    try
                    {
                        using (SqlConnection conn = new SqlConnection(connectionString))
                        {
                            conn.Open();
                            using (SqlCommand cmd = new SqlCommand("DELETE FROM ProjectMembers WHERE ProjectID = @ProjectID AND Username = @Username", conn))
                            {
                                cmd.Parameters.AddWithValue("@ProjectID", currentProjectID);
                                cmd.Parameters.AddWithValue("@Username", member.Username);
                                cmd.ExecuteNonQuery();
                            }
                        }
                        LoadProjectMembers();

                        if (hubConnection != null && hubConnection.State == HubConnectionState.Connected)
                        {
                            await hubConnection.InvokeAsync("SendUpdateSignal", currentProjectID);
                        }
                    }
                    catch { }
                }
            }
        }

        private async void BtnLeaveProject_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn rời khỏi đồ án này?", "Xác nhận rời", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        string leader = "";
                        using (SqlCommand cmd = new SqlCommand("SELECT CreatedBy FROM Projects WHERE ProjectID = @ProjectID", conn))
                        {
                            cmd.Parameters.AddWithValue("@ProjectID", currentProjectID);
                            leader = cmd.ExecuteScalar()?.ToString() ?? "";
                        }

                        if (currentUser == leader)
                        {
                            MessageBox.Show("Trưởng nhóm không thể tự rời đồ án!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }

                        using (SqlCommand cmd = new SqlCommand("DELETE FROM ProjectMembers WHERE ProjectID = @ProjectID AND Username = @Username", conn))
                        {
                            cmd.Parameters.AddWithValue("@ProjectID", currentProjectID);
                            cmd.Parameters.AddWithValue("@Username", currentUser);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    HideOverlay(OverlayMembers, BoxMembers);
                    BtnBackToList_Click(null, null);

                    if (hubConnection != null && hubConnection.State == HubConnectionState.Connected)
                    {
                        await hubConnection.InvokeAsync("SendUpdateSignal", currentProjectID);
                    }
                }
                catch { }
            }
        }

        private void BtnOpenAddMemberOverlay_Click(object sender, RoutedEventArgs e)
        {
            txtSearchNewMember.Text = "";
            searchNewMemberResults.Clear();
            selectedNewMembers.Clear();
            ShowOverlay(OverlayAddMember, BoxAddMember);
        }

        private void BtnCancelAddMember_Click(object sender, RoutedEventArgs e) => HideOverlay(OverlayAddMember, BoxAddMember);

        private void BtnSearchNewMember_Click(object sender, RoutedEventArgs e)
        {
            string keyword = txtSearchNewMember.Text.Trim();
            if (string.IsNullOrEmpty(keyword)) return;
            searchNewMemberResults.Clear();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"SELECT Username, Email, AvatarPath, FullName FROM Users 
                                     WHERE (Username LIKE @Keyword OR Email LIKE @Keyword) 
                                     AND Username NOT IN (SELECT Username FROM ProjectMembers WHERE ProjectID = @ProjectID)";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Keyword", "%" + keyword + "%");
                        cmd.Parameters.AddWithValue("@ProjectID", currentProjectID);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                searchNewMemberResults.Add(new UserItem
                                {
                                    Username = reader["Username"].ToString(),
                                    Email = reader["Email"].ToString(),
                                    AvatarPath = reader["AvatarPath"] != DBNull.Value ? reader["AvatarPath"].ToString() : "",
                                    FullName = reader["FullName"] != DBNull.Value ? reader["FullName"].ToString() : ""
                                });
                            }
                        }
                    }
                }
            }
            catch { }
        }

        private void AddMemberToProject_DoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (listSearchNewMemberResults.SelectedItem is UserItem selectedUser && !selectedNewMembers.Any(u => u.Username == selectedUser.Username))
                selectedNewMembers.Add(selectedUser);
        }

        private void RemoveMemberFromProject_DoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (listSelectedNewMembers.SelectedItem is UserItem selectedUser)
                selectedNewMembers.Remove(selectedUser);
        }

        private async void BtnConfirmAddMembers_Click(object sender, RoutedEventArgs e)
        {
            if (selectedNewMembers.Count == 0) return;
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlTransaction transaction = conn.BeginTransaction();
                    try
                    {
                        string insertMember = "INSERT INTO ProjectMembers (ProjectID, Username) VALUES (@ProjectID, @Username)";
                        foreach (var member in selectedNewMembers)
                        {
                            using (SqlCommand cmd = new SqlCommand(insertMember, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@ProjectID", currentProjectID);
                                cmd.Parameters.AddWithValue("@Username", member.Username);
                                cmd.ExecuteNonQuery();
                            }
                        }
                        transaction.Commit();
                        HideOverlay(OverlayAddMember, BoxAddMember);
                        LoadProjectMembers();

                        if (hubConnection != null && hubConnection.State == HubConnectionState.Connected)
                        {
                            await hubConnection.InvokeAsync("SendUpdateSignal", currentProjectID);
                        }
                    }
                    catch { transaction.Rollback(); }
                }
            }
            catch { }
        }

        private void LoadTasks()
        {
            if (currentProjectID == 0) return;
            List<TaskItem> todoList = new List<TaskItem>(), doingList = new List<TaskItem>(), doneList = new List<TaskItem>();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT TaskID, TaskName, Status, Username, Deadline, Progress FROM Tasks WHERE ProjectID = @ProjectID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ProjectID", currentProjectID);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                TaskItem task = new TaskItem
                                {
                                    TaskID = Convert.ToInt32(reader["TaskID"]),
                                    TaskName = reader["TaskName"].ToString(),
                                    Status = reader["Status"].ToString(),
                                    Username = reader["Username"].ToString(),
                                    Deadline = reader["Deadline"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["Deadline"]) : null,
                                    Progress = reader["Progress"] != DBNull.Value ? Convert.ToInt32(reader["Progress"]) : 0
                                };
                                if (task.Status == "TODO") todoList.Add(task);
                                else if (task.Status == "DOING") doingList.Add(task);
                                else if (task.Status == "DONE") doneList.Add(task);
                            }
                        }
                    }
                }
                listToDo.ItemsSource = todoList;
                listDoing.ItemsSource = doingList;
                listDone.ItemsSource = doneList;
            }
            catch { }
        }

        private void BtnOpenAddTask_Click(object sender, RoutedEventArgs e)
        {
            txtNewTaskName.Text = "";
            dpNewTaskDeadline.SelectedDate = null;
            ShowOverlay(OverlayAddTask, BoxAddTask);
        }

        private void BtnCancelAddTask_Click(object sender, RoutedEventArgs e) => HideOverlay(OverlayAddTask, BoxAddTask);

        private async void BtnConfirmAddTask_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(txtNewTaskName.Text.Trim())) return;
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "INSERT INTO Tasks (ProjectID, Username, TaskName, Status, Deadline) VALUES (@ProjectID, @User, @TaskName, 'TODO', @Deadline)";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ProjectID", currentProjectID);
                        cmd.Parameters.AddWithValue("@User", currentUser);
                        cmd.Parameters.AddWithValue("@TaskName", txtNewTaskName.Text.Trim());
                        if (dpNewTaskDeadline.SelectedDate.HasValue) cmd.Parameters.AddWithValue("@Deadline", dpNewTaskDeadline.SelectedDate.Value);
                        else cmd.Parameters.AddWithValue("@Deadline", DBNull.Value);
                        cmd.ExecuteNonQuery();
                    }
                }
                HideOverlay(OverlayAddTask, BoxAddTask);
                LoadTasks();

                if (hubConnection != null && hubConnection.State == HubConnectionState.Connected)
                {
                    await hubConnection.InvokeAsync("SendUpdateSignal", currentProjectID);
                }
            }
            catch { }
        }

        private async void MenuDeleteTask_Click(object sender, RoutedEventArgs e)
        {
            MenuItem menuItem = sender as MenuItem;
            ContextMenu contextMenu = menuItem?.Parent as ContextMenu ?? (menuItem?.Parent as MenuItem)?.Parent as ContextMenu;
            TaskItem task = (contextMenu?.PlacementTarget as ListBox)?.SelectedItem as TaskItem;

            if (task != null && MessageBox.Show($"Xóa công việc '{task.TaskName}'?", "Xác nhận", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        using (SqlCommand cmd = new SqlCommand("DELETE FROM Tasks WHERE TaskID = @TaskID", conn))
                        {
                            cmd.Parameters.AddWithValue("@TaskID", task.TaskID);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    LoadTasks();

                    if (hubConnection != null && hubConnection.State == HubConnectionState.Connected)
                    {
                        await hubConnection.InvokeAsync("SendUpdateSignal", currentProjectID);
                    }
                }
                catch { }
            }
        }

        private void TaskCard_Click(object sender, MouseButtonEventArgs e)
        {
            if (sender is FrameworkElement element && element.DataContext is TaskItem task)
            {
                selectedTaskIDForDetails = task.TaskID;
                txtDetailTaskName.Text = task.TaskName;
                LoadSubTasks();
                ShowOverlay(OverlayTaskDetails, BoxTaskDetails);
            }
        }

        private void BtnCloseOverlayDetails_Click(object sender, RoutedEventArgs e) => HideOverlay(OverlayTaskDetails, BoxTaskDetails);

        private void LoadSubTasks()
        {
            List<SubTaskItem> subTasks = new List<SubTaskItem>();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"SELECT s.SubTaskID, s.SubTaskName, s.IsCompleted, s.CompletedBy, u.FullName, u.AvatarPath 
                                     FROM SubTasks s 
                                     LEFT JOIN Users u ON s.CompletedBy = u.Username 
                                     WHERE s.TaskID = @TaskID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@TaskID", selectedTaskIDForDetails);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                subTasks.Add(new SubTaskItem
                                {
                                    SubTaskID = Convert.ToInt32(reader["SubTaskID"]),
                                    SubTaskName = reader["SubTaskName"].ToString(),
                                    IsCompleted = Convert.ToBoolean(reader["IsCompleted"]),
                                    CompletedBy = reader["CompletedBy"] != DBNull.Value ? reader["CompletedBy"].ToString() : "",
                                    FullName = reader["FullName"] != DBNull.Value ? reader["FullName"].ToString() : "",
                                    AvatarPath = reader["AvatarPath"] != DBNull.Value ? reader["AvatarPath"].ToString() : ""
                                });
                            }
                        }
                    }
                }
                listSubTasks.ItemsSource = subTasks;
            }
            catch { }
        }

        private void UpdateMainTaskProgress()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    int total = 0, completed = 0;
                    using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) AS Total, SUM(CAST(IsCompleted AS INT)) AS Completed FROM SubTasks WHERE TaskID = @TaskID", conn))
                    {
                        cmd.Parameters.AddWithValue("@TaskID", selectedTaskIDForDetails);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                total = reader["Total"] != DBNull.Value ? Convert.ToInt32(reader["Total"]) : 0;
                                completed = reader["Completed"] != DBNull.Value ? Convert.ToInt32(reader["Completed"]) : 0;
                            }
                        }
                    }

                    int progress = total > 0 ? (completed * 100) / total : 0;
                    string status = progress == 100 ? "DONE" : (progress > 0 ? "DOING" : "TODO");

                    using (SqlCommand cmd = new SqlCommand("UPDATE Tasks SET Progress = @Progress, Status = @Status WHERE TaskID = @TaskID", conn))
                    {
                        cmd.Parameters.AddWithValue("@Progress", progress);
                        cmd.Parameters.AddWithValue("@Status", status);
                        cmd.Parameters.AddWithValue("@TaskID", selectedTaskIDForDetails);
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadTasks();
            }
            catch { }
        }

        private async void BtnAddSubTask_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(txtNewSubTask.Text.Trim())) return;
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("INSERT INTO SubTasks (TaskID, SubTaskName) VALUES (@TaskID, @Name)", conn))
                    {
                        cmd.Parameters.AddWithValue("@TaskID", selectedTaskIDForDetails);
                        cmd.Parameters.AddWithValue("@Name", txtNewSubTask.Text.Trim());
                        cmd.ExecuteNonQuery();
                    }
                }
                txtNewSubTask.Text = "";
                UpdateMainTaskProgress();
                LoadSubTasks();

                if (hubConnection != null && hubConnection.State == HubConnectionState.Connected)
                {
                    await hubConnection.InvokeAsync("SendUpdateSignal", currentProjectID);
                }
            }
            catch { }
        }

        private async void CheckBox_Changed(object sender, RoutedEventArgs e)
        {
            if (sender is CheckBox chk && chk.DataContext is SubTaskItem subTask)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        string query = "UPDATE SubTasks SET IsCompleted = @IsCompleted, CompletedBy = @CompletedBy WHERE SubTaskID = @SubTaskID";
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            bool isChecked = chk.IsChecked == true;
                            cmd.Parameters.AddWithValue("@IsCompleted", isChecked);

                            if (isChecked) cmd.Parameters.AddWithValue("@CompletedBy", currentUser);
                            else cmd.Parameters.AddWithValue("@CompletedBy", DBNull.Value);

                            cmd.Parameters.AddWithValue("@SubTaskID", subTask.SubTaskID);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    UpdateMainTaskProgress();
                    LoadSubTasks();

                    if (hubConnection != null && hubConnection.State == HubConnectionState.Connected)
                    {
                        await hubConnection.InvokeAsync("SendUpdateSignal", currentProjectID);
                    }
                }
                catch { }
            }
        }
    }
}