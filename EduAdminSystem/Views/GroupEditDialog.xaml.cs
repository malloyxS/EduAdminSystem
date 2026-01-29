using EduAdminSystem.Repositories;
using EduAdminSystem.Models;
using System;
using System.Windows;
using System.Xml.Linq;

namespace EduAdminSystem.Views
{
    public partial class GroupEditDialog : Window
    {
        private readonly GroupRepository _groupRepository;
        private Group _group;

        public GroupEditDialog(GroupRepository groupRepository, Group group = null)
        {
            InitializeComponent();
            _groupRepository = groupRepository ?? throw new ArgumentNullException(nameof(groupRepository));
            _group = group ?? new Group();

            txtName.Text = _group.Name ?? "";
            txtDirection.Text = _group.Direction ?? "";
        }

        private async void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название группы — это обязательное поле!",
                                "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _group.Name = txtName.Text.Trim();
            _group.Direction = string.IsNullOrWhiteSpace(txtDirection.Text) ? null : txtDirection.Text.Trim();

            try
            {
                if (_group.Id == 0)
                {
                    await _groupRepository.AddAsync(_group);
                    MessageBox.Show("Группа успешно добавлена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    await _groupRepository.UpdateAsync(_group);
                    MessageBox.Show("Группа успешно обновлена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении:\n{ex.Message}", "Ошибка БД", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}