using System;
using System.Windows;
using System.Windows.Controls;
using EduAdminSystem.Data;
using EduAdminSystem.Views;

namespace EduAdminSystem.Views
{
    public partial class StudentsPage : Page
    {
        public StudentsPage()
        {
            InitializeComponent();
            LoadStudents();
        }

        private void LoadStudents()
        {
            try
            {
                using var context = new AppDbContext();
                StudentsDataGrid.ItemsSource = context.Students.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки:\n{ex.Message}", "Ошибка");
            }
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            LoadStudents();
        }

        private void AddStudent_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new StudentEditDialog();
            if (dialog.ShowDialog() == true)
            {
                LoadStudents();
            }
        }
        private void BtnAddStudent_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new StudentEditDialog();
            if (dialog.ShowDialog() == true)
            {
                // Обновляем список студентов
                LoadStudents();
                MessageBox.Show("Студент успешно добавлен!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}