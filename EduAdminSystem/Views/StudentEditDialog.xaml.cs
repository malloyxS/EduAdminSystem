using EduAdminSystem.Data;
using EduAdminSystem.Models;
using System;
using System.Linq;
using System.Windows;
using Microsoft.EntityFrameworkCore;

namespace EduAdminSystem.Views
{
    public partial class StudentEditDialog : Window
    {
        private readonly AppDbContext _context;
        private Student _studentToEdit;

        public StudentEditDialog()
        {
            InitializeComponent();
            _context = new AppDbContext();
            LoadGroups();
            dpBirthDate.SelectedDate = DateTime.Now.AddYears(-18);
        }

        public StudentEditDialog(Student student) : this()
        {
            _studentToEdit = student;
            Title = "Редактирование студента";
            LoadStudentData();
        }

        private void LoadGroups()
        {
            try
            {
                var groups = _context.Groups
                    .OrderBy(g => g.Name)
                    .ToList();

                cmbGroup.ItemsSource = groups;

                if (groups.Any())
                {
                    cmbGroup.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Ошибка загрузки групп: {ex.Message}");
            }
        }

        private void LoadStudentData()
        {
            if (_studentToEdit == null) return;

            txtLastName.Text = _studentToEdit.Surname;
            txtFirstName.Text = _studentToEdit.FirstName;
            txtPatronymic.Text = _studentToEdit.Patronymic;
            dpBirthDate.SelectedDate = _studentToEdit.BirthDate;
            txtPhone.Text = _studentToEdit.Phone;

            if (_studentToEdit.GroupId > 0)
            {
                var studentGroup = _context.Groups
                    .FirstOrDefault(g => g.Id == _studentToEdit.GroupId);

                if (studentGroup != null)
                {
                    foreach (var item in cmbGroup.Items)
                    {
                        if (item is Group group && group.Id == studentGroup.Id)
                        {
                            cmbGroup.SelectedItem = item;
                            break;
                        }
                    }
                }
            }
        }

        private async void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!ValidateInput(out string errorMessage))
                {
                    ShowMessage(errorMessage);
                    return;
                }

                Student student;
                bool isNew = _studentToEdit == null;

                if (isNew)
                {
                    student = new Student();
                }
                else
                {
                    student = await _context.Students
                        .FirstOrDefaultAsync(s => s.Id == _studentToEdit.Id);

                    if (student == null)
                    {
                        ShowMessage("Студент не найден в базе данных");
                        return;
                    }
                }

                student.Surname = txtLastName.Text.Trim();
                student.FirstName = txtFirstName.Text.Trim();
                student.Patronymic = txtPatronymic.Text.Trim();
                student.BirthDate = dpBirthDate.SelectedDate ?? DateTime.Now.AddYears(-18);
                student.Phone = txtPhone.Text.Trim();

                if (cmbGroup.SelectedItem is Group selectedGroup)
                {
                    student.GroupId = selectedGroup.Id;
                }

                if (isNew)
                {
                    _context.Students.Add(student);
                }
                else
                {
                    _context.Students.Update(student);
                }

                await _context.SaveChangesAsync();

                MessageBox.Show(isNew ? "Студент успешно добавлен!" : "Данные студента обновлены!",
                    "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                ShowMessage($"Ошибка сохранения: {ex.Message}");
            }
        }

        private bool ValidateInput(out string errorMessage)
        {
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                errorMessage = "Введите фамилию";
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                errorMessage = "Введите имя";
                return false;
            }

            if (dpBirthDate.SelectedDate == null)
            {
                errorMessage = "Выберите дату рождения";
                return false;
            }

            if (dpBirthDate.SelectedDate > DateTime.Now)
            {
                errorMessage = "Дата рождения не может быть в будущем";
                return false;
            }

            if (cmbGroup.SelectedItem == null)
            {
                errorMessage = "Выберите группу";
                return false;
            }

            return true;
        }

        private void ShowMessage(string message)
        {
            txtMessage.Text = message;
            txtMessage.Visibility = Visibility.Visible;
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }

        protected override void OnClosed(EventArgs e)
        {
            _context?.Dispose();
            base.OnClosed(e);
        }
    }
}