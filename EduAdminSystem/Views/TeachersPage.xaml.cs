using EduAdminSystem.Data;
using EduAdminSystem.Repositories;
using EduAdminSystem.Views;
using System;
using System.Windows;
using System.Windows.Controls;

namespace EduAdminSystem.Views
{
    public partial class TeachersPage : Page
    {
        public TeachersPage()
        {
            InitializeComponent();
            LoadTeachers();
        }

        private void LoadTeachers()
        {
            try
            {
                using var context = new AppDbContext();
                TeachersDataGrid.ItemsSource = context.Teachers.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки:\n{ex.Message}", "Ошибка");
            }
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            LoadTeachers();
        }

        private void AddTeacher_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new TeacherEditDialog(new TeacherRepository(new AppDbContext()));
            if (dialog.ShowDialog() == true)
            {
                LoadTeachers();
            }
        }
    }
}