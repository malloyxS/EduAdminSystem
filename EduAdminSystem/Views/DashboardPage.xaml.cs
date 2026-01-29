#nullable disable
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace EduAdminSystem.Views
{
    public partial class DashboardPage : Page
    {
        private DispatcherTimer _timer;
        private List<string> _activityLog = new List<string>();

        public DashboardPage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            InitializeTimer();
            LoadDashboardData();
            UpdateActivityLog("Панель управления загружена");
        }

        private void InitializeTimer()
        {
            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += Timer_Tick;
            _timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            UpdateDateTime();
        }

        private void LoadDashboardData()
        {
            try
            {
                UpdateUserInfo();

                UpdateStatistics();

                UpdateDateTime();

                UpdateConnectionStatus();
            }
            catch (Exception ex)
            {
                ShowErrorMessage("Ошибка загрузки данных: " + ex.Message);
            }
        }

        private void UpdateUserInfo()
        {
            if (CurrentUser.User != null)
            {
                string login = string.IsNullOrEmpty(CurrentUser.User.Login) ? "Гость" : CurrentUser.User.Login;
                string role = string.IsNullOrEmpty(CurrentUser.User.Role) ? "Неизвестно" : CurrentUser.User.Role;

                WelcomeText.Text = $"Добро пожаловать, {login}!";
                UserRoleText.Text = $"Роль: {role}";
                UserNameText.Text = $"Пользователь: {login}";
                LastLoginText.Text = $"Последний вход: {DateTime.Now:dd.MM.yyyy HH:mm}";

                UpdateButtonsAccess();
            }
            else
            {
                WelcomeText.Text = "Добро пожаловать в систему!";
                UserRoleText.Text = "Роль: Гость";
                UserNameText.Text = "Пользователь: Неавторизован";
                LastLoginText.Text = "Последний вход: Не выполнен";

                DisableAllButtons();
            }
        }

        private void UpdateButtonsAccess()
        {
            BtnStudents.IsEnabled = CurrentUser.IsAdmin || CurrentUser.IsDirector;
            BtnTeachers.IsEnabled = CurrentUser.IsAdmin;
            BtnGroups.IsEnabled = CurrentUser.IsAdmin || CurrentUser.IsDirector || CurrentUser.IsTeacher;
            BtnSchedule.IsEnabled = CurrentUser.IsAdmin || CurrentUser.IsDirector || CurrentUser.IsTeacher;
            BtnReports.IsEnabled = CurrentUser.IsAdmin || CurrentUser.IsDirector;
        }

        private void DisableAllButtons()
        {
            BtnStudents.IsEnabled = false;
            BtnTeachers.IsEnabled = false;
            BtnGroups.IsEnabled = false;
            BtnSchedule.IsEnabled = false;
            BtnReports.IsEnabled = false;
        }

        private void UpdateStatistics()
        {
            StudentsCountText.Text = "127";
            TeachersCountText.Text = "15";
            GroupsCountText.Text = "8";
        }

        private void UpdateDateTime()
        {
            DateTimeText.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy HH:mm:ss");
        }

        private void UpdateConnectionStatus()
        {
            ConnectionStatusText.Text = "✅ Система активна";
        }

        private void UpdateActivityLog(string activity)
        {
            string timestamp = DateTime.Now.ToString("HH:mm:ss");
            _activityLog.Insert(0, $"[{timestamp}] {activity}");

            if (_activityLog.Count > 10)
                _activityLog.RemoveAt(10);

            ActivityList.ItemsSource = null;
            ActivityList.ItemsSource = _activityLog;
        }

        private void ShowErrorMessage(string message)
        {
            MessageBox.Show(message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        private void ShowInfoMessage(string message)
        {
            MessageBox.Show(message, "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnStudents_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentUser.IsAdmin || CurrentUser.IsDirector)
            {
                NavigateToPage(typeof(StudentsPage));
                UpdateActivityLog("Переход в раздел Студенты");
            }
            else
            {
                ShowErrorMessage("Доступ запрещён. Требуются права Администратора или Директора.");
            }
        }

        private void BtnTeachers_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentUser.IsAdmin)
            {
                NavigateToPage(typeof(TeachersPage));
                UpdateActivityLog("Переход в раздел Преподаватели");
            }
            else
            {
                ShowErrorMessage("Доступ запрещён. Требуются права Администратора.");
            }
        }

        private void BtnGroups_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentUser.IsAdmin || CurrentUser.IsDirector)
            {
                NavigateToPage(typeof(GroupsPage));
                UpdateActivityLog("Переход в раздел Группы");
            }
            else if (CurrentUser.IsTeacher)
            {
                NavigateToPage(typeof(TeacherGroupsPage));
                UpdateActivityLog("Переход в раздел Мои группы");
            }
            else
            {
                ShowErrorMessage("Доступ запрещён.");
            }
        }

        private void BtnSchedule_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentUser.IsAdmin || CurrentUser.IsDirector)
            {
                NavigateToPage(typeof(SchedulePage));
                UpdateActivityLog("Переход в раздел Расписание");
            }
            else if (CurrentUser.IsTeacher)
            {
                NavigateToPage(typeof(TeacherSchedulePage));
                UpdateActivityLog("Переход в раздел Моё расписание");
            }
            else
            {
                ShowErrorMessage("Доступ запрещён.");
            }
        }

        private void BtnReports_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentUser.IsAdmin || CurrentUser.IsDirector)
            {
                NavigateToPage(typeof(ReportsPage));
                UpdateActivityLog("Переход в раздел Отчёты");
            }
            else
            {
                ShowErrorMessage("Доступ запрещён. Требуются права Администратора или Директора.");
            }
        }

        private void NavigateToPage(Type pageType)
        {
            try
            {
                if (Window.GetWindow(this) is MainWindow mainWindow)
                {
                    var page = Activator.CreateInstance(pageType) as Page;
                    if (page != null)
                    {
                        mainWindow.MainFrame.Navigate(page);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Ошибка навигации: {ex.Message}");
            }
        }

        private void Page_Unloaded(object sender, RoutedEventArgs e)
        {
            if (_timer != null)
            {
                _timer.Stop();
                _timer = null;
            }
        }
    }
}