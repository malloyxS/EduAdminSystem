using EduAdminSystem.Data;
using EduAdminSystem.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace EduAdminSystem.Views
{
    public partial class ScheduleEditDialog : Window
    {
        private readonly AppDbContext _context;
        private Schedule _scheduleToEdit;

        // Конструктор для добавления
        public ScheduleEditDialog()
        {
            InitializeComponent();
            _context = new AppDbContext();
            LoadData();
        }

        // Конструктор для редактирования
        public ScheduleEditDialog(Schedule schedule) : this()
        {
            _scheduleToEdit = schedule;
            Title = "Редактирование занятия";
            LoadScheduleData();
        }

        private void LoadData()
        {
            try
            {
                // Загружаем группы
                var groups = _context.Groups
                    .OrderBy(g => g.Name)
                    .ToList();
                cmbGroup.ItemsSource = groups;

                // Загружаем преподавателей
                var teachers = _context.Teachers
                    .OrderBy(t => t.Surname)
                    .ThenBy(t => t.FirstName)
                    .ToList();
                cmbTeacher.ItemsSource = teachers;

                // Устанавливаем день недели по умолчанию
                cmbDayOfWeek.SelectedIndex = 0;

                if (groups.Any())
                    cmbGroup.SelectedIndex = 0;
                if (teachers.Any())
                    cmbTeacher.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                ShowMessage($"Ошибка загрузки данных: {ex.Message}");
            }
        }

        private void LoadScheduleData()
        {
            if (_scheduleToEdit == null) return;

            txtSubject.Text = _scheduleToEdit.Subject;
            txtRoom.Text = _scheduleToEdit.Room;

            // Выбираем группу
            var group = _context.Groups.FirstOrDefault(g => g.Id == _scheduleToEdit.GroupId);
            if (group != null)
            {
                cmbGroup.SelectedItem = group;
            }

            // Выбираем преподавателя
            var teacher = _context.Teachers.FirstOrDefault(t => t.Id == _scheduleToEdit.TeacherId);
            if (teacher != null)
            {
                cmbTeacher.SelectedItem = teacher;
            }

            // День недели
            foreach (ComboBoxItem item in cmbDayOfWeek.Items)
            {
                if (item.Tag != null && item.Tag.ToString() == _scheduleToEdit.DayOfWeek.ToString())
                {
                    cmbDayOfWeek.SelectedItem = item;
                    break;
                }
            }

            // Время
            txtStartHour.Text = _scheduleToEdit.StartTime.Hours.ToString("00");
            txtStartMinute.Text = _scheduleToEdit.StartTime.Minutes.ToString("00");
            txtEndHour.Text = _scheduleToEdit.EndTime.Hours.ToString("00");
            txtEndMinute.Text = _scheduleToEdit.EndTime.Minutes.ToString("00");

            // Статус
            foreach (ComboBoxItem item in cmbStatus.Items)
            {
                if (item.Tag?.ToString() == _scheduleToEdit.Status)
                {
                    cmbStatus.SelectedItem = item;
                    break;
                }
            }
        }

        private async void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Валидация
                if (!ValidateInput(out string errorMessage))
                {
                    ShowMessage(errorMessage);
                    return;
                }

                Schedule schedule;
                bool isNew = _scheduleToEdit == null;

                if (isNew)
                {
                    schedule = new Schedule();
                }
                else
                {
                    schedule = await _context.Schedules
                        .FirstOrDefaultAsync(s => s.Id == _scheduleToEdit.Id);

                    if (schedule == null)
                    {
                        ShowMessage("Занятие не найдено в базе данных");
                        return;
                    }
                }

                // Заполняем данные
                schedule.Subject = txtSubject.Text.Trim();
                schedule.Room = txtRoom.Text.Trim();

                if (cmbGroup.SelectedItem is Group selectedGroup)
                {
                    schedule.GroupId = selectedGroup.Id;
                }

                if (cmbTeacher.SelectedItem is Teacher selectedTeacher)
                {
                    schedule.TeacherId = selectedTeacher.Id;
                }

                if (cmbDayOfWeek.SelectedItem is ComboBoxItem selectedDay)
                {
                    schedule.DayOfWeek = int.Parse(selectedDay.Tag.ToString());
                }

                // Время
                int startHour = int.Parse(txtStartHour.Text);
                int startMinute = int.Parse(txtStartMinute.Text);
                schedule.StartTime = new TimeSpan(startHour, startMinute, 0);

                int endHour = int.Parse(txtEndHour.Text);
                int endMinute = int.Parse(txtEndMinute.Text);
                schedule.EndTime = new TimeSpan(endHour, endMinute, 0);

                if (cmbStatus.SelectedItem is ComboBoxItem selectedStatus)
                {
                    schedule.Status = selectedStatus.Tag.ToString();
                }

                // Проверка на пересечение времени
                if (await HasTimeConflict(schedule, isNew))
                {
                    ShowMessage("В это время у группы или преподавателя уже есть занятие");
                    return;
                }

                // Сохраняем
                if (isNew)
                {
                    _context.Schedules.Add(schedule);
                }
                else
                {
                    _context.Schedules.Update(schedule);
                }

                await _context.SaveChangesAsync();

                MessageBox.Show(isNew ? "Занятие успешно добавлено!" : "Занятие обновлено!",
                    "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                ShowMessage($"Ошибка сохранения: {ex.Message}");
            }
        }

        private async Task<bool> HasTimeConflict(Schedule newSchedule, bool isNew)
        {
            // Проверяем, нет ли у этой группы занятия в это же время
            var groupConflict = await _context.Schedules
                .AnyAsync(s => s.GroupId == newSchedule.GroupId
                            && s.DayOfWeek == newSchedule.DayOfWeek
                            && s.Id != (isNew ? 0 : newSchedule.Id) // Исключаем текущее занятие при редактировании
                            && ((s.StartTime <= newSchedule.StartTime && s.EndTime > newSchedule.StartTime)
                                || (s.StartTime < newSchedule.EndTime && s.EndTime >= newSchedule.EndTime)
                                || (s.StartTime >= newSchedule.StartTime && s.EndTime <= newSchedule.EndTime)));

            // Проверяем, нет ли у преподавателя занятия в это же время
            var teacherConflict = await _context.Schedules
                .AnyAsync(s => s.TeacherId == newSchedule.TeacherId
                            && s.DayOfWeek == newSchedule.DayOfWeek
                            && s.Id != (isNew ? 0 : newSchedule.Id)
                            && ((s.StartTime <= newSchedule.StartTime && s.EndTime > newSchedule.StartTime)
                                || (s.StartTime < newSchedule.EndTime && s.EndTime >= newSchedule.EndTime)
                                || (s.StartTime >= newSchedule.StartTime && s.EndTime <= newSchedule.EndTime)));

            return groupConflict || teacherConflict;
        }

        private bool ValidateInput(out string errorMessage)
        {
            errorMessage = string.Empty;

            // Проверка предмета
            if (string.IsNullOrWhiteSpace(txtSubject.Text))
            {
                errorMessage = "Введите название предмета";
                return false;
            }

            // Проверка аудитории
            if (string.IsNullOrWhiteSpace(txtRoom.Text))
            {
                errorMessage = "Введите номер аудитории";
                return false;
            }

            // Проверка группы
            if (cmbGroup.SelectedItem == null)
            {
                errorMessage = "Выберите группу";
                return false;
            }

            // Проверка преподавателя
            if (cmbTeacher.SelectedItem == null)
            {
                errorMessage = "Выберите преподавателя";
                return false;
            }

            // Проверка дня недели
            if (cmbDayOfWeek.SelectedItem == null)
            {
                errorMessage = "Выберите день недели";
                return false;
            }

            // Проверка времени
            if (!int.TryParse(txtStartHour.Text, out int startHour) || startHour < 0 || startHour > 23)
            {
                errorMessage = "Введите корректный час начала (0-23)";
                return false;
            }

            if (!int.TryParse(txtStartMinute.Text, out int startMinute) || startMinute < 0 || startMinute > 59)
            {
                errorMessage = "Введите корректные минуты начала (0-59)";
                return false;
            }

            if (!int.TryParse(txtEndHour.Text, out int endHour) || endHour < 0 || endHour > 23)
            {
                errorMessage = "Введите корректный час окончания (0-23)";
                return false;
            }

            if (!int.TryParse(txtEndMinute.Text, out int endMinute) || endMinute < 0 || endMinute > 59)
            {
                errorMessage = "Введите корректные минуты окончания (0-59)";
                return false;
            }

            // Проверка, что окончание позже начала
            var startTime = new TimeSpan(startHour, startMinute, 0);
            var endTime = new TimeSpan(endHour, endMinute, 0);

            if (endTime <= startTime)
            {
                errorMessage = "Время окончания должно быть позже времени начала";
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