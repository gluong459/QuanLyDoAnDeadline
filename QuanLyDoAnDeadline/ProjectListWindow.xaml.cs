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
using System.Windows.Shapes;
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

        public Brush ProgressColor
        {
            get
            {
                if (Deadline.HasValue && (Deadline.Value.Date - DateTime.Now.Date).TotalDays < 0)
                    return new SolidColorBrush(Color.FromRgb(255, 107, 107));

                int r = Progress <= 50 ? 220 : (int)(220 - (Progress - 50) * 4.4);
                int g = Progress >= 50 ? 180 : (int)(Progress * 3.6);
                r = Math.Max(0, Math.Min(255, r)); g = Math.Max(0, Math.Min(255, g));
                return new SolidColorBrush(Color.FromRgb((byte)r, (byte)g, 50));
            }
        }

        public Brush DeadlineColor
        {
            get
            {
                if (!Deadline.HasValue) return new SolidColorBrush(Color.FromRgb(153, 153, 153));
                double days = (Deadline.Value.Date - DateTime.Now.Date).TotalDays;

                if (days < 0) return new SolidColorBrush(Color.FromRgb(255, 107, 107));
                if (Progress == 100) return new SolidColorBrush(Color.FromRgb(78, 201, 176));
                if (days <= 3) return new SolidColorBrush(Color.FromRgb(255, 169, 77));
                if (days <= 7) return new SolidColorBrush(Color.FromRgb(252, 230, 138));
                return new SolidColorBrush(Color.FromRgb(153, 153, 153));
            }
        }
    }

    public class TaskItem
    {
        public int TaskID { get; set; }
        public string TaskName { get; set; }
        public string Description { get; set; }
        public string Username { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? Deadline { get; set; }
        public string Status { get; set; }
        public int Progress { get; set; }

        public string DisplayDeadline => Deadline.HasValue ? Deadline.Value.ToString("dd/MM/yyyy") : "Không hạn";
        public Visibility DeadlineVisibility => Deadline.HasValue ? Visibility.Visible : Visibility.Collapsed;
        public string DisplayProgress => $"{Progress}%";

        public Brush ProgressColor
        {
            get
            {
                if (Deadline.HasValue && (Deadline.Value.Date - DateTime.Now.Date).TotalDays < 0)
                    return new SolidColorBrush(Color.FromRgb(255, 107, 107));

                int r = Progress <= 50 ? 220 : (int)(220 - (Progress - 50) * 4.4);
                int g = Progress >= 50 ? 180 : (int)(Progress * 3.6);
                r = Math.Max(0, Math.Min(255, r)); g = Math.Max(0, Math.Min(255, g));
                return new SolidColorBrush(Color.FromRgb((byte)r, (byte)g, 50));
            }
        }

        public Brush DeadlineColor
        {
            get
            {
                if (!Deadline.HasValue) return new SolidColorBrush(Color.FromRgb(153, 153, 153));
                double days = (Deadline.Value.Date - DateTime.Now.Date).TotalDays;

                if (days < 0) return new SolidColorBrush(Color.FromRgb(255, 107, 107));
                if (Status == "DONE") return new SolidColorBrush(Color.FromRgb(78, 201, 176));
                if (days <= 3) return new SolidColorBrush(Color.FromRgb(255, 169, 77));
                if (days <= 7) return new SolidColorBrush(Color.FromRgb(252, 230, 138));
                return new SolidColorBrush(Color.FromRgb(153, 153, 153));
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

        public Brush RoleBackground => Role == "Trưởng nhóm" ? new SolidColorBrush(Color.FromRgb(62, 32, 32)) : new SolidColorBrush(Color.FromRgb(45, 45, 48));
        public Brush RoleForeground => Role == "Trưởng nhóm" ? new SolidColorBrush(Color.FromRgb(255, 107, 107)) : new SolidColorBrush(Color.FromRgb(78, 201, 176));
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
        private TaskItem currentEditingTask = null;
        private SubTaskItem currentEditingSubTask = null;
        private ProjectItem currentEditingProject = null;
        private string selectedAvatarPath = "";

        private bool isDarkMode = false;
        private bool isBurndownActive = false;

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
                        if (isBurndownActive) LoadBurndownChart();
                        else LoadTasks();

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
                this.Resources["TextTitle"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#005A9E"));
                this.Resources["BorderMain"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#CCCCCC"));
                this.Resources["AccentBtn"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#0078D7"));
                BtnThemeList.Content = "🌙 Tối";
                BtnThemeBoard.Content = "🌙 Tối";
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
                BtnThemeList.Content = "💡 Sáng";
                BtnThemeBoard.Content = "💡 Sáng";
            }
        }

        private void ShowOverlay(Grid overlay, Border box)
        {
            overlay.Opacity = 0;
            overlay.Visibility = Visibility.Visible;
            DoubleAnimation bgFade = new DoubleAnimation(0, 1, TimeSpan.FromSeconds(0.15));
            overlay.BeginAnimation(UIElement.OpacityProperty, bgFade);
        }

        private void HideOverlay(Grid overlay, Border box)
        {
            DoubleAnimation bgFade = new DoubleAnimation(1, 0, TimeSpan.FromSeconds(0.15));
            bgFade.Completed += (s, ev) => { overlay.Visibility = Visibility.Collapsed; };
            overlay.BeginAnimation(UIElement.OpacityProperty, bgFade);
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

        public void BtnSelectProfileImage_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image files (*.png;*.jpeg;*.jpg)|*.png;*.jpeg;*.jpg|All files (*.*)|*.*";
            if (openFileDialog.ShowDialog() == true)
            {
                selectedAvatarPath = openFileDialog.FileName;
                UpdateProfileOverlayAvatar();
            }
        }

        public void BtnSaveProfile_Click(object sender, RoutedEventArgs e)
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

        public void BtnCancelProfile_Click(object sender, RoutedEventArgs e) => HideOverlay(OverlayProfile, BoxProfile);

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
                                     FROM Projects p INNER JOIN ProjectMembers pm ON p.ProjectID = pm.ProjectID WHERE pm.Username = @User";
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

                string search = txtSearchProject.Text?.Trim().ToLower() ?? "";
                if (!string.IsNullOrEmpty(search))
                {
                    projects = projects.Where(p => p.ProjectName.ToLower().Contains(search)).ToList();
                }

                listProjects.ItemsSource = projects;
            }
            catch { }
        }

        private void txtSearchProject_TextChanged(object sender, TextChangedEventArgs e) { LoadProjects(); }

        private void txtSearchTask_TextChanged(object sender, TextChangedEventArgs e) { LoadTasks(); }

        private void ProjectCard_Click(object sender, MouseButtonEventArgs e)
        {
            if (sender is FrameworkElement element && element.DataContext is ProjectItem proj)
            {
                currentProjectID = proj.ProjectID;
                txtProjectTitle.Text = "BẢNG CÔNG VIỆC: " + proj.ProjectName.ToUpper();
                txtSearchTask.Text = "";

                isBurndownActive = false;
                GridBurndownView.Visibility = Visibility.Collapsed;
                GridKanbanColumns.Visibility = Visibility.Visible;
                BtnToggleBurndown.Content = "📈 Xem biểu đồ Burn-Up";

                LoadTasks();
                ViewProjectList.Visibility = Visibility.Collapsed;
                ViewKanbanBoard.Visibility = Visibility.Visible;
            }
        }

        private void BtnBackToList_Click(object sender, RoutedEventArgs e)
        {
            if (isBurndownActive)
            {
                BtnToggleBurndown_Click(null, null);
                return;
            }
            txtSearchProject.Text = "";
            LoadProjects();
            ViewKanbanBoard.Visibility = Visibility.Collapsed;
            ViewProjectList.Visibility = Visibility.Visible;
        }

        private void BtnToggleBurndown_Click(object sender, RoutedEventArgs e)
        {
            isBurndownActive = !isBurndownActive;
            if (isBurndownActive)
            {
                GridKanbanColumns.Visibility = Visibility.Collapsed;
                GridBurndownView.Visibility = Visibility.Visible;
                BtnToggleBurndown.Content = "📋 Xem bảng Kanban";
                Dispatcher.BeginInvoke(new Action(() => LoadBurndownChart()), System.Windows.Threading.DispatcherPriority.Render);
            }
            else
            {
                GridBurndownView.Visibility = Visibility.Collapsed;
                GridKanbanColumns.Visibility = Visibility.Visible;
                BtnToggleBurndown.Content = "📈 Xem biểu đồ Burn-Up";
                LoadTasks();
            }
        }

        private void cvsBurndown_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (isBurndownActive) LoadBurndownChart();
        }

        private void LoadBurndownChart()
        {
            if (currentProjectID == 0) return;
            cvsBurndown.Children.Clear();

            DateTime prjStart = DateTime.Now.Date;
            DateTime prjEnd = DateTime.Now.Date.AddDays(7);
            List<TaskItem> tasks = new List<TaskItem>();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("SELECT Deadline FROM Projects WHERE ProjectID = @ProjectID", conn))
                    {
                        cmd.Parameters.AddWithValue("@ProjectID", currentProjectID);
                        var dl = cmd.ExecuteScalar();
                        if (dl != DBNull.Value && dl != null) prjEnd = Convert.ToDateTime(dl).Date;
                    }

                    using (SqlCommand cmd = new SqlCommand("SELECT TaskID, TaskName, Status, StartDate, Deadline, Progress FROM Tasks WHERE ProjectID = @ProjectID", conn))
                    {
                        cmd.Parameters.AddWithValue("@ProjectID", currentProjectID);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                tasks.Add(new TaskItem
                                {
                                    TaskID = Convert.ToInt32(reader["TaskID"]),
                                    TaskName = reader["TaskName"].ToString(),
                                    Status = reader["Status"].ToString(),
                                    StartDate = reader["StartDate"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["StartDate"]) : null,
                                    Deadline = reader["Deadline"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["Deadline"]) : null,
                                    Progress = reader["Progress"] != DBNull.Value ? Convert.ToInt32(reader["Progress"]) : 0
                                });
                            }
                        }
                    }
                }

                if (tasks.Count > 0)
                {
                    var validStarts = tasks.Where(t => t.StartDate.HasValue).Select(t => t.StartDate.Value);
                    if (validStarts.Any()) prjStart = validStarts.Min().Date;
                }
                if (prjEnd <= prjStart) prjEnd = prjStart.AddDays(1);

                DateTime chartEnd = prjEnd > DateTime.Now.Date ? prjEnd : DateTime.Now.Date;
                int chartDays = (int)(chartEnd - prjStart).TotalDays;
                if (chartDays <= 0) chartDays = 1;

                int totalProjectDays = (int)(prjEnd - prjStart).TotalDays;
                if (totalProjectDays <= 0) totalProjectDays = 1;

                double canvasWidth = cvsBurndown.ActualWidth;
                double canvasHeight = cvsBurndown.ActualHeight;
                if (canvasWidth <= 0) canvasWidth = 600;
                if (canvasHeight <= 0) canvasHeight = 350;

                Line xAxis = new Line { X1 = 40, Y1 = canvasHeight - 30, X2 = canvasWidth - 20, Y2 = canvasHeight - 30, Stroke = Brushes.Gray, StrokeThickness = 2 };
                Line yAxis = new Line { X1 = 40, Y1 = 20, X2 = 40, Y2 = canvasHeight - 30, Stroke = Brushes.Gray, StrokeThickness = 2 };
                cvsBurndown.Children.Add(xAxis);
                cvsBurndown.Children.Add(yAxis);

                double xStep = (canvasWidth - 60) / chartDays;
                double yStep = (canvasHeight - 50) / 100.0;

                for (int i = 0; i <= chartDays; i++)
                {
                    double lx = 40 + i * xStep;

                    Line vLine = new Line
                    {
                        X1 = lx,
                        Y1 = 20,
                        X2 = lx,
                        Y2 = canvasHeight - 30,
                        Stroke = new SolidColorBrush(Color.FromArgb(30, 255, 255, 255)),
                        StrokeThickness = 1
                    };
                    cvsBurndown.Children.Add(vLine);

                    DateTime markDate = prjStart.AddDays(i);
                    TextBlock txtDate = new TextBlock
                    {
                        Text = markDate.ToString("dd/MM"),
                        Foreground = new SolidColorBrush(Color.FromRgb(150, 150, 150)),
                        FontSize = 10,
                        FontWeight = FontWeights.SemiBold
                    };
                    Canvas.SetLeft(txtDate, lx - 14);
                    Canvas.SetTop(txtDate, canvasHeight - 20);
                    cvsBurndown.Children.Add(txtDate);
                }

                Line idealLine = new Line
                {
                    X1 = 40,
                    Y1 = canvasHeight - 30,
                    X2 = 40 + totalProjectDays * xStep,
                    Y2 = 20,
                    Stroke = new SolidColorBrush(Color.FromRgb(150, 150, 150)),
                    StrokeThickness = 2
                };
                idealLine.StrokeDashArray = new DoubleCollection() { 4, 4 };
                cvsBurndown.Children.Add(idealLine);

                int maxDayToDraw = (int)(DateTime.Now.Date - prjStart).TotalDays;
                if (maxDayToDraw < 0) maxDayToDraw = 0;
                if (maxDayToDraw > chartDays) maxDayToDraw = chartDays;

                List<Point> pList = new List<Point>();
                DateTime today = DateTime.Now.Date;
                int hit100Day = -1;

                for (int i = 0; i <= maxDayToDraw; i++)
                {
                    double x = 40 + i * xStep;
                    DateTime currDay = prjStart.AddDays(i);
                    double totalProgressSum = 0;

                    foreach (var t in tasks)
                    {
                        DateTime start = t.StartDate.HasValue ? t.StartDate.Value.Date : prjStart;
                        if (currDay < start)
                        {
                            totalProgressSum += 0;
                        }
                        else if (currDay == today)
                        {
                            totalProgressSum += t.Progress;
                        }
                        else
                        {
                            if (t.Status == "DONE" && t.Deadline.HasValue && t.Deadline.Value.Date <= currDay)
                            {
                                totalProgressSum += 100;
                            }
                            else
                            {
                                double activeDays = (today - start).TotalDays;
                                if (activeDays <= 0) totalProgressSum += t.Progress;
                                else
                                {
                                    double daysPassed = (currDay - start).TotalDays;
                                    totalProgressSum += (t.Progress * daysPassed) / activeDays;
                                }
                            }
                        }
                    }

                    double overallProgressAtDay = tasks.Count > 0 ? totalProgressSum / tasks.Count : 0;
                    if (overallProgressAtDay > 100) overallProgressAtDay = 100;

                    double y = (canvasHeight - 30) - (overallProgressAtDay * yStep);
                    pList.Add(new Point(x, y));

                    if (overallProgressAtDay >= 99.9 && hit100Day == -1) hit100Day = i;
                }

                bool isCompleted = (hit100Day != -1);
                bool isLate = DateTime.Now.Date > prjEnd.Date;

                SolidColorBrush actualLineColor = isLate ? new SolidColorBrush(Color.FromRgb(255, 107, 107)) : new SolidColorBrush(Color.FromRgb(78, 201, 176));

                if (pList.Count > 1)
                {
                    Polyline actualLine = new Polyline
                    {
                        Points = new PointCollection(pList),
                        Stroke = actualLineColor,
                        StrokeThickness = 3,
                        StrokeLineJoin = PenLineJoin.Round
                    };
                    cvsBurndown.Children.Add(actualLine);
                }

                if (pList.Count > 0)
                {
                    Point lastP = pList.Last();
                    Ellipse dot = new Ellipse
                    {
                        Width = 8,
                        Height = 8,
                        Fill = actualLineColor
                    };
                    Canvas.SetLeft(dot, lastP.X - 4);
                    Canvas.SetTop(dot, lastP.Y - 4);
                    cvsBurndown.Children.Add(dot);

                    if (isCompleted)
                    {
                        TextBlock txtDone = new TextBlock
                        {
                            Text = isLate ? "★ HOÀN THÀNH (TRỄ HẠN)" : "★ HOÀN THÀNH",
                            Foreground = actualLineColor,
                            FontWeight = FontWeights.Bold,
                            FontSize = 12
                        };
                        Canvas.SetLeft(txtDone, lastP.X - 45);
                        Canvas.SetTop(txtDone, lastP.Y - 22);
                        cvsBurndown.Children.Add(txtDone);
                    }
                }
            }
            catch { }
        }

        private void LoadTasks()
        {
            if (currentProjectID == 0) return;
            List<TaskItem> todo = new List<TaskItem>(), doing = new List<TaskItem>(), done = new List<TaskItem>();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("SELECT TaskID, TaskName, Description, Status, Username, StartDate, Deadline, Progress FROM Tasks WHERE ProjectID = @ProjectID", conn))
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
                                    Description = reader["Description"] != DBNull.Value ? reader["Description"].ToString() : "",
                                    Status = reader["Status"].ToString(),
                                    Username = reader["Username"].ToString(),
                                    StartDate = reader["StartDate"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["StartDate"]) : null,
                                    Deadline = reader["Deadline"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["Deadline"]) : null,
                                    Progress = reader["Progress"] != DBNull.Value ? Convert.ToInt32(reader["Progress"]) : 0
                                };
                                if (task.Status == "TODO") todo.Add(task);
                                else if (task.Status == "DOING") doing.Add(task);
                                else if (task.Status == "DONE") done.Add(task);
                            }
                        }
                    }
                }

                string search = txtSearchTask.Text?.Trim().ToLower() ?? "";
                if (!string.IsNullOrEmpty(search))
                {
                    todo = todo.Where(t => t.TaskName.ToLower().Contains(search)).ToList();
                    doing = doing.Where(t => t.TaskName.ToLower().Contains(search)).ToList();
                    done = done.Where(t => t.TaskName.ToLower().Contains(search)).ToList();
                }

                listToDo.ItemsSource = todo; listDoing.ItemsSource = doing; listDone.ItemsSource = done;
            }
            catch { }
        }

        private void BtnOpenAddTask_Click(object sender, RoutedEventArgs e) { txtNewTaskName.Text = ""; txtNewTaskDescription.Text = ""; dpNewTaskStartDate.SelectedDate = DateTime.Now; dpNewTaskDeadline.SelectedDate = null; ShowOverlay(OverlayAddTask, BoxAddTask); }
        private void BtnCancelAddTask_Click(object sender, RoutedEventArgs e) => HideOverlay(OverlayAddTask, BoxAddTask);

        private async void BtnConfirmAddTask_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(txtNewTaskName.Text.Trim())) return;
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "INSERT INTO Tasks (ProjectID, Username, TaskName, Description, Status, StartDate, Deadline) VALUES (@ProjectID, @User, @TaskName, @Desc, 'TODO', @Start, @Deadline)";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ProjectID", currentProjectID);
                        cmd.Parameters.AddWithValue("@User", currentUser);
                        cmd.Parameters.AddWithValue("@TaskName", txtNewTaskName.Text.Trim());
                        cmd.Parameters.AddWithValue("@Desc", txtNewTaskDescription.Text.Trim());
                        cmd.Parameters.AddWithValue("@Start", dpNewTaskStartDate.SelectedDate.HasValue ? (object)dpNewTaskStartDate.SelectedDate.Value : DBNull.Value);
                        cmd.Parameters.AddWithValue("@Deadline", dpNewTaskDeadline.SelectedDate.HasValue ? (object)dpNewTaskDeadline.SelectedDate.Value : DBNull.Value);
                        cmd.ExecuteNonQuery();
                    }
                }
                HideOverlay(OverlayAddTask, BoxAddTask); LoadTasks();
                if (hubConnection != null && hubConnection.State == HubConnectionState.Connected) await hubConnection.InvokeAsync("SendUpdateSignal", currentProjectID);
            }
            catch { }
        }

        private void MenuEditTask_Click(object sender, RoutedEventArgs e)
        {
            TaskItem task = ((((sender as MenuItem)?.Parent as ContextMenu)?.PlacementTarget as ListBox)?.SelectedItem as TaskItem);
            if (task != null)
            {
                currentEditingTask = task;
                txtEditTaskName.Text = task.TaskName;
                txtEditTaskDescription.Text = task.Description;
                dpEditTaskStartDate.SelectedDate = task.StartDate;
                dpEditTaskDeadline.SelectedDate = task.Deadline;
                ShowOverlay(OverlayEditTask, BoxEditTask);
            }
        }

        private void BtnCancelEditTask_Click(object sender, RoutedEventArgs e) => HideOverlay(OverlayEditTask, BoxEditTask);

        private async void BtnSaveEditTask_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(txtEditTaskName.Text.Trim()) || currentEditingTask == null) return;
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "UPDATE Tasks SET TaskName = @Name, Description = @Desc, StartDate = @Start, Deadline = @Deadline WHERE TaskID = @TaskID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Name", txtEditTaskName.Text.Trim());
                        cmd.Parameters.AddWithValue("@Desc", txtEditTaskDescription.Text.Trim());
                        cmd.Parameters.AddWithValue("@Start", dpEditTaskStartDate.SelectedDate.HasValue ? (object)dpEditTaskStartDate.SelectedDate.Value : DBNull.Value);
                        cmd.Parameters.AddWithValue("@Deadline", dpEditTaskDeadline.SelectedDate.HasValue ? (object)dpEditTaskDeadline.SelectedDate.Value : DBNull.Value);
                        cmd.Parameters.AddWithValue("@TaskID", currentEditingTask.TaskID);
                        cmd.ExecuteNonQuery();
                    }
                }
                HideOverlay(OverlayEditTask, BoxEditTask); LoadTasks();
                if (hubConnection != null && hubConnection.State == HubConnectionState.Connected) await hubConnection.InvokeAsync("SendUpdateSignal", currentProjectID);
            }
            catch { }
        }

        private async void MenuDeleteTask_Click(object sender, RoutedEventArgs e)
        {
            TaskItem task = ((((sender as MenuItem)?.Parent as ContextMenu)?.PlacementTarget as ListBox)?.SelectedItem as TaskItem);
            if (task != null && MessageBox.Show($"Xóa công việc '{task.TaskName}'?", "Xác nhận", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        SqlTransaction trans = conn.BeginTransaction();
                        try
                        {
                            new SqlCommand("DELETE FROM SubTasks WHERE TaskID = " + task.TaskID, conn, trans).ExecuteNonQuery();
                            new SqlCommand("DELETE FROM Tasks WHERE TaskID = " + task.TaskID, conn, trans).ExecuteNonQuery();
                            trans.Commit();
                        }
                        catch { trans.Rollback(); }
                    }
                    LoadTasks(); if (hubConnection != null && hubConnection.State == HubConnectionState.Connected) await hubConnection.InvokeAsync("SendUpdateSignal", currentProjectID);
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
                txtDetailTaskDescription.Text = task.Description;
                txtDetailTaskDescription.Visibility = string.IsNullOrEmpty(task.Description) ? Visibility.Collapsed : Visibility.Visible;
                LoadSubTasks(); ShowOverlay(OverlayTaskDetails, BoxTaskDetails);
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

        private void MenuEditSubTask_Click(object sender, RoutedEventArgs e)
        {
            SubTaskItem subtask = ((((sender as MenuItem)?.Parent as ContextMenu)?.PlacementTarget as Grid)?.DataContext as SubTaskItem);
            if (subtask != null)
            {
                currentEditingSubTask = subtask;
                txtEditSubTaskName.Text = subtask.SubTaskName;
                ShowOverlay(OverlayEditSubTask, null);
            }
        }

        private void BtnCancelEditSubTask_Click(object sender, RoutedEventArgs e) => HideOverlay(OverlayEditSubTask, null);

        private async void BtnSaveEditSubTask_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(txtEditSubTaskName.Text.Trim()) || currentEditingSubTask == null) return;
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("UPDATE SubTasks SET SubTaskName = @Name WHERE SubTaskID = @ID", conn))
                    {
                        cmd.Parameters.AddWithValue("@Name", txtEditSubTaskName.Text.Trim());
                        cmd.Parameters.AddWithValue("@ID", currentEditingSubTask.SubTaskID);
                        cmd.ExecuteNonQuery();
                    }
                }
                HideOverlay(OverlayEditSubTask, null);
                LoadSubTasks();
                if (hubConnection != null && hubConnection.State == HubConnectionState.Connected) await hubConnection.InvokeAsync("SendUpdateSignal", currentProjectID);
            }
            catch { }
        }

        private async void MenuDeleteSubTask_Click(object sender, RoutedEventArgs e)
        {
            SubTaskItem subtask = ((((sender as MenuItem)?.Parent as ContextMenu)?.PlacementTarget as Grid)?.DataContext as SubTaskItem);
            if (subtask != null && MessageBox.Show($"Xóa việc con '{subtask.SubTaskName}'?", "Xác nhận", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        using (SqlCommand cmd = new SqlCommand("DELETE FROM SubTasks WHERE SubTaskID = @ID", conn))
                        {
                            cmd.Parameters.AddWithValue("@ID", subtask.SubTaskID);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    UpdateMainTaskProgress();
                    LoadSubTasks();
                    if (hubConnection != null && hubConnection.State == HubConnectionState.Connected) await hubConnection.InvokeAsync("SendUpdateSignal", currentProjectID);
                }
                catch { }
            }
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
                    string query = @"SELECT u.Username, u.Email, u.FullName, u.AvatarPath FROM ProjectMembers pm INNER JOIN Users u ON pm.Username = u.Username WHERE pm.ProjectID = @ProjectID";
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
                        using (SqlConnection conn = new SqlConnection(connectionString)) { conn.Open(); using (SqlCommand cmd = new SqlCommand("DELETE FROM ProjectMembers WHERE ProjectID = @ProjectID AND Username = @Username", conn)) { cmd.Parameters.AddWithValue("@ProjectID", currentProjectID); cmd.Parameters.AddWithValue("@Username", member.Username); cmd.ExecuteNonQuery(); } }
                        LoadProjectMembers(); if (hubConnection != null && hubConnection.State == HubConnectionState.Connected) await hubConnection.InvokeAsync("SendUpdateSignal", currentProjectID);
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
                        using (SqlCommand cmd = new SqlCommand("SELECT CreatedBy FROM Projects WHERE ProjectID = @ProjectID", conn)) { cmd.Parameters.AddWithValue("@ProjectID", currentProjectID); leader = cmd.ExecuteScalar()?.ToString() ?? ""; }
                        if (currentUser == leader) { MessageBox.Show("Trưởng nhóm không thể tự rời đồ án!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
                        using (SqlCommand cmd = new SqlCommand("DELETE FROM ProjectMembers WHERE ProjectID = @ProjectID AND Username = @Username", conn)) { cmd.Parameters.AddWithValue("@ProjectID", currentProjectID); cmd.Parameters.AddWithValue("@Username", currentUser); cmd.ExecuteNonQuery(); }
                    }
                    HideOverlay(OverlayMembers, BoxMembers); BtnBackToList_Click(null, null);
                    if (hubConnection != null && hubConnection.State == HubConnectionState.Connected) await hubConnection.InvokeAsync("SendUpdateSignal", currentProjectID);
                }
                catch { }
            }
        }

        private async void MenuEditProject_Click(object sender, RoutedEventArgs e)
        {
            ProjectItem proj = ((((sender as MenuItem)?.Parent as ContextMenu)?.PlacementTarget as Border)?.DataContext as ProjectItem);
            if (proj != null)
            {
                string leader = "";
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("SELECT CreatedBy FROM Projects WHERE ProjectID = " + proj.ProjectID, conn))
                    {
                        leader = cmd.ExecuteScalar()?.ToString() ?? "";
                    }
                }

                if (currentUser != leader)
                {
                    MessageBox.Show("Chỉ Trưởng nhóm mới có quyền sửa đồ án này!", "Từ chối", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                currentEditingProject = proj;
                txtEditProjectName.Text = proj.ProjectName;
                dpEditProjectDeadline.SelectedDate = proj.Deadline;
                ShowOverlay(OverlayEditProject, null);
            }
        }

        private void BtnCancelEditProject_Click(object sender, RoutedEventArgs e) => HideOverlay(OverlayEditProject, null);

        private async void BtnSaveEditProject_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(txtEditProjectName.Text.Trim()) || currentEditingProject == null) return;
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("UPDATE Projects SET ProjectName = @Name, Deadline = @Deadline WHERE ProjectID = @ID", conn))
                    {
                        cmd.Parameters.AddWithValue("@Name", txtEditProjectName.Text.Trim());
                        if (dpEditProjectDeadline.SelectedDate.HasValue) cmd.Parameters.AddWithValue("@Deadline", dpEditProjectDeadline.SelectedDate.Value); else cmd.Parameters.AddWithValue("@Deadline", DBNull.Value);
                        cmd.Parameters.AddWithValue("@ID", currentEditingProject.ProjectID);
                        cmd.ExecuteNonQuery();
                    }
                }
                HideOverlay(OverlayEditProject, null);
                LoadProjects();

                if (currentProjectID == currentEditingProject.ProjectID)
                {
                    txtProjectTitle.Text = "BẢNG CÔNG VIỆC: " + txtEditProjectName.Text.Trim().ToUpper();
                    if (isBurndownActive) LoadBurndownChart();
                }

                if (hubConnection != null && hubConnection.State == HubConnectionState.Connected) await hubConnection.InvokeAsync("SendUpdateSignal", currentEditingProject.ProjectID);
            }
            catch { }
        }

        private async void MenuDeleteProject_Click(object sender, RoutedEventArgs e)
        {
            ProjectItem proj = ((((sender as MenuItem)?.Parent as ContextMenu)?.PlacementTarget as Border)?.DataContext as ProjectItem);
            if (proj != null)
            {
                string leader = "";
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("SELECT CreatedBy FROM Projects WHERE ProjectID = " + proj.ProjectID, conn))
                    {
                        leader = cmd.ExecuteScalar()?.ToString() ?? "";
                    }
                }

                if (currentUser != leader)
                {
                    MessageBox.Show("Chỉ Trưởng nhóm mới có quyền xóa đồ án này!", "Từ chối", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (MessageBox.Show($"Xóa vĩnh viễn đồ án '{proj.ProjectName}' cùng toàn bộ công việc bên trong?", "Cảnh báo", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
                {
                    try
                    {
                        using (SqlConnection conn = new SqlConnection(connectionString))
                        {
                            conn.Open();
                            SqlTransaction trans = conn.BeginTransaction();
                            try
                            {
                                new SqlCommand("DELETE FROM SubTasks WHERE TaskID IN (SELECT TaskID FROM Tasks WHERE ProjectID = " + proj.ProjectID + ")", conn, trans).ExecuteNonQuery();
                                new SqlCommand("DELETE FROM Tasks WHERE ProjectID = " + proj.ProjectID, conn, trans).ExecuteNonQuery();
                                new SqlCommand("DELETE FROM ProjectMembers WHERE ProjectID = " + proj.ProjectID, conn, trans).ExecuteNonQuery();
                                new SqlCommand("DELETE FROM Projects WHERE ProjectID = " + proj.ProjectID, conn, trans).ExecuteNonQuery();
                                trans.Commit();
                            }
                            catch { trans.Rollback(); }
                        }
                        LoadProjects();
                        if (hubConnection != null && hubConnection.State == HubConnectionState.Connected) await hubConnection.InvokeAsync("SendUpdateSignal", proj.ProjectID);
                    }
                    catch { }
                }
            }
        }

        private void BtnOpenAddMemberOverlay_Click(object sender, RoutedEventArgs e) { txtSearchNewMember.Text = ""; searchNewMemberResults.Clear(); selectedNewMembers.Clear(); ShowOverlay(OverlayAddMember, BoxAddMember); }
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
                    string query = @"SELECT Username, Email, AvatarPath, FullName FROM Users WHERE (Username LIKE @Keyword OR Email LIKE @Keyword) AND Username NOT IN (SELECT Username FROM ProjectMembers WHERE ProjectID = @ProjectID)";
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

        private void AddMemberToProject_DoubleClick(object sender, MouseButtonEventArgs e) { if (listSearchNewMemberResults.SelectedItem is UserItem selectedUser && !selectedNewMembers.Any(u => u.Username == selectedUser.Username)) selectedNewMembers.Add(selectedUser); }
        private void RemoveMemberFromProject_DoubleClick(object sender, MouseButtonEventArgs e) { if (listSelectedNewMembers.SelectedItem is UserItem selectedUser) selectedNewMembers.Remove(selectedUser); }

        private async void BtnConfirmAddMembers_Click(object sender, RoutedEventArgs e)
        {
            if (selectedNewMembers.Count == 0) return;
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open(); SqlTransaction transaction = conn.BeginTransaction();
                    try
                    {
                        string insertMember = "INSERT INTO ProjectMembers (ProjectID, Username) VALUES (@ProjectID, @Username)";
                        foreach (var member in selectedNewMembers) { using (SqlCommand cmd = new SqlCommand(insertMember, conn, transaction)) { cmd.Parameters.AddWithValue("@ProjectID", currentProjectID); cmd.Parameters.AddWithValue("@Username", member.Username); cmd.ExecuteNonQuery(); } }
                        transaction.Commit(); HideOverlay(OverlayAddMember, BoxAddMember); LoadProjectMembers();
                        if (hubConnection != null && hubConnection.State == HubConnectionState.Connected) await hubConnection.InvokeAsync("SendUpdateSignal", currentProjectID);
                    }
                    catch { transaction.Rollback(); }
                }
            }
            catch { }
        }

        private void BtnOpenCreateProject_Click(object sender, RoutedEventArgs e) { txtProjectName.Text = ""; dpProjectDeadline.SelectedDate = null; txtSearchUser.Text = ""; searchResults.Clear(); selectedMembers.Clear(); selectedMembers.Add(new UserItem { Username = currentUser, Email = "You", AvatarPath = currentUserAvatarCache, FullName = currentUserFullNameCache }); ShowOverlay(OverlayCreateProject, BoxCreateProject); }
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
                        cmd.Parameters.AddWithValue("@Keyword", "%" + keyword + "%"); cmd.Parameters.AddWithValue("@CurrentUser", currentUser);
                        using (SqlDataReader reader = cmd.ExecuteReader()) { while (reader.Read()) { searchResults.Add(new UserItem { Username = reader["Username"].ToString(), Email = reader["Email"].ToString(), AvatarPath = reader["AvatarPath"] != DBNull.Value ? reader["AvatarPath"].ToString() : "", FullName = reader["FullName"] != DBNull.Value ? reader["FullName"].ToString() : "" }); } }
                    }
                }
            }
            catch { }
        }

        private void AddMember_DoubleClick(object sender, MouseButtonEventArgs e) { if (listSearchResults.SelectedItem is UserItem selectedUser && !selectedMembers.Any(u => u.Username == selectedUser.Username)) selectedMembers.Add(selectedUser); }
        private void RemoveMember_DoubleClick(object sender, MouseButtonEventArgs e) { if (listSelectedMembers.SelectedItem is UserItem selectedUser && selectedUser.Username != currentUser) selectedMembers.Remove(selectedUser); }

        private void BtnSaveProject_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(txtProjectName.Text.Trim())) return;
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open(); SqlTransaction transaction = conn.BeginTransaction();
                    try
                    {
                        string insertProject = "INSERT INTO Projects (ProjectName, Deadline, CreatedBy) OUTPUT INSERTED.ProjectID VALUES (@Name, @Deadline, @CreatedBy)";
                        int newProjectID;
                        using (SqlCommand cmd = new SqlCommand(insertProject, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@Name", txtProjectName.Text.Trim()); cmd.Parameters.AddWithValue("@CreatedBy", currentUser);
                            if (dpProjectDeadline.SelectedDate.HasValue) cmd.Parameters.AddWithValue("@Deadline", dpProjectDeadline.SelectedDate.Value); else cmd.Parameters.AddWithValue("@Deadline", DBNull.Value);
                            newProjectID = (int)cmd.ExecuteScalar();
                        }
                        string insertMember = "INSERT INTO ProjectMembers (ProjectID, Username) VALUES (@ProjectID, @Username)";
                        foreach (var member in selectedMembers) { using (SqlCommand cmd = new SqlCommand(insertMember, conn, transaction)) { cmd.Parameters.AddWithValue("@ProjectID", newProjectID); cmd.Parameters.AddWithValue("@Username", member.Username); cmd.ExecuteNonQuery(); } }
                        transaction.Commit(); HideOverlay(OverlayCreateProject, BoxCreateProject); LoadProjects();
                    }
                    catch { transaction.Rollback(); }
                }
            }
            catch { }
        }
    }
}