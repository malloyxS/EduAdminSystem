#nullable disable
using System.Windows;
using EduAdminSystem.Views;

namespace EduAdminSystem
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            NavigateToDashboard();
        }

        private void NavigateToDashboard()
        {
            MainFrame.Navigate(new DashboardPage());
        }

        private void Dashboard_Click(object sender, RoutedEventArgs e)
        {
            NavigateToDashboard();
        }

        private void Students_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentUser.IsAdmin || CurrentUser.IsDirector)
            {
                MainFrame.Navigate(new StudentsPage());
            }
            else
            {
                MessageBox.Show("Доступ запрещён", "Ошибка");
            }
        }

        private void Teachers_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentUser.IsAdmin)
            {
                MainFrame.Navigate(new TeachersPage());
            }
            else
            {
                MessageBox.Show("Доступ запрещён", "Ошибка");
            }
        }

        private void Groups_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentUser.IsAdmin || CurrentUser.IsDirector)
            {
                MainFrame.Navigate(new GroupsPage());
            }
            else if (CurrentUser.IsTeacher)
            {
                MainFrame.Navigate(new TeacherGroupsPage());
            }
            else
            {
                MessageBox.Show("Доступ запрещён", "Ошибка");
            }
        }

        private void Schedule_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentUser.IsAdmin || CurrentUser.IsDirector)
            {
                MainFrame.Navigate(new SchedulePage());
            }
            else if (CurrentUser.IsTeacher)
            {
                MainFrame.Navigate(new TeacherSchedulePage());
            }
            else
            {
                MessageBox.Show("Доступ запрещён", "Ошибка");
            }
        }

        private void Reports_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentUser.IsAdmin || CurrentUser.IsDirector)
            {
                MainFrame.Navigate(new ReportsPage());
            }
            else
            {
                MessageBox.Show("Доступ запрещён", "Ошибка");
            }
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}