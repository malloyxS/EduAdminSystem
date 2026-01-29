using System;
using System.Windows;
using System.Windows.Controls;
using EduAdminSystem.Data;
using EduAdminSystem.Views;
using EduAdminSystem.Repositories;

namespace EduAdminSystem.Views
{
    public partial class GroupsPage : Page
    {
        public GroupsPage()
        {
            InitializeComponent();
            LoadGroups();
        }

        private void LoadGroups()
        {
            try
            {
                using var context = new AppDbContext();
                GroupsDataGrid.ItemsSource = context.Groups.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки:\n{ex.Message}", "Ошибка");
            }
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            LoadGroups();
        }

        private void AddGroup_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new GroupEditDialog(new GroupRepository(new AppDbContext()));
            if (dialog.ShowDialog() == true)
            {
                LoadGroups();
            }
        }
    }
}