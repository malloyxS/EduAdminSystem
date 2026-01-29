using System;
using System.Windows;
using EduAdminSystem.Models;
using EduAdminSystem.Repositories;

namespace EduAdminSystem.Views
{
    public partial class TeacherEditDialog : Window
    {
        private readonly TeacherRepository _teacherRepository;
        private Teacher _teacher;

        public TeacherEditDialog(TeacherRepository teacherRepository, Teacher teacher = null)
        {
            InitializeComponent();
            _teacherRepository = teacherRepository;
            _teacher = teacher ?? new Teacher();

            txtSurname.Text = _teacher.Surname ?? "";
            txtFirstName.Text = _teacher.FirstName ?? "";
            txtPatronymic.Text = _teacher.Patronymic ?? "";
            txtSpecialization.Text = _teacher.Specialization ?? "";
            txtPhone.Text = _teacher.Phone ?? "";
        }

        private async void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSurname.Text) ||
                string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtSpecialization.Text))
            {
                MessageBox.Show("Заполните обязательные поля: Фамилия, Имя, Специализация", "Ошибка");
                return;
            }

            _teacher.Surname = txtSurname.Text.Trim();
            _teacher.FirstName = txtFirstName.Text.Trim();
            _teacher.Patronymic = string.IsNullOrWhiteSpace(txtPatronymic.Text) ? null : txtPatronymic.Text.Trim();
            _teacher.Specialization = txtSpecialization.Text.Trim();
            _teacher.Phone = string.IsNullOrWhiteSpace(txtPhone.Text) ? null : txtPhone.Text.Trim();

            try
            {
                if (_teacher.Id == 0)
                {
                    await _teacherRepository.AddAsync(_teacher);
                }
                else
                {
                    await _teacherRepository.UpdateAsync(_teacher);
                }
                MessageBox.Show("Преподаватель сохранён!", "Успех");
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка:\n{ex.Message}", "Ошибка");
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}