using System.Windows;
using System.Windows.Controls;
using EduAdminSystem.Data;
using EduAdminSystem.Models;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System;

namespace EduAdminSystem.Views
{
    public partial class SchedulePage : Page
    {
        private List<Schedule> _allSchedules;

        public SchedulePage()
        {
            InitializeComponent();
            Loaded += SchedulePage_Loaded;
        }

        private void SchedulePage_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                LoadData();
                UpdateStatistics();
                StatusText.Text = "Данные загружены";
                LastUpdateText.Text = $"Обновлено: {DateTime.Now:HH:mm:ss}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadData()
        {
            using (var context = new AppDbContext())
            {
                // Загружаем расписание с включенными связанными данными
                _allSchedules = context.Schedules
                    .Include(s => s.Teacher)
                    .Include(s => s.Group)
                    .OrderBy(s => s.DayOfWeek)
                    .ThenBy(s => s.StartTime)
                    .ToList();

                // Устанавливаем данные в DataGrid
                ScheduleDataGrid.ItemsSource = _allSchedules;

                // Заполняем фильтр групп
                var groups = context.Groups.OrderBy(g => g.Name).ToList();
                GroupFilter.Items.Clear();
                GroupFilter.Items.Add(new Group { Id = 0, Name = "Все группы" });
                foreach (var group in groups)
                {
                    GroupFilter.Items.Add(group);
                }
                GroupFilter.SelectedIndex = 0;
            }
        }

        private void UpdateStatistics()
        {
            if (_allSchedules == null) return;

            TotalLessonsText.Text = _allSchedules.Count.ToString();

            // Занятий сегодня (по дню недели)
            int today = (int)DateTime.Now.DayOfWeek;
            if (today == 0) today = 7; // Воскресенье = 7
            int todayLessons = _allSchedules.Count(s => s.DayOfWeek == today);
            TodayLessonsText.Text = todayLessons.ToString();

            // Выбрано в DataGrid
            SelectedLessonsText.Text = ScheduleDataGrid.SelectedItems.Count.ToString();
        }

        // Обработчики событий
        private void GroupFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            FilterSchedules();
        }

        private void DayFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            FilterSchedules();
        }

        private void FilterSchedules()
        {
            if (_allSchedules == null) return;

            var filtered = _allSchedules.AsQueryable();

            // Фильтр по группе
            if (GroupFilter.SelectedItem is Group selectedGroup && selectedGroup.Id != 0)
            {
                filtered = filtered.Where(s => s.GroupId == selectedGroup.Id);
            }

            // Фильтр по дню недели
            if (DayFilter.SelectedItem is ComboBoxItem selectedDay && selectedDay.Tag != null)
            {
                if (int.TryParse(selectedDay.Tag.ToString(), out int day))
                {
                    filtered = filtered.Where(s => s.DayOfWeek == day);
                }
            }

            ScheduleDataGrid.ItemsSource = filtered.ToList();
            UpdateStatistics();
        }

        private void ScheduleDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateStatistics();
        }

        // КНОПКА ДОБАВЛЕНИЯ - ИСПРАВЛЕННЫЙ КОД
        private void BtnAddSchedule_Click(object sender, RoutedEventArgs e)
        {
            // Открываем диалоговое окно для добавления нового занятия
            var dialog = new ScheduleEditDialog();

            if (dialog.ShowDialog() == true)
            {
                // Обновляем данные после добавления
                LoadData();
                UpdateStatistics();
                StatusText.Text = "Занятие добавлено";
                LastUpdateText.Text = $"Обновлено: {DateTime.Now:HH:mm:ss}";

                MessageBox.Show("Новое занятие успешно добавлено в расписание!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        // КНОПКА РЕДАКТИРОВАНИЯ - ИСПРАВЛЕННЫЙ КОД
        private void BtnEditSchedule_Click(object sender, RoutedEventArgs e)
        {
            if (ScheduleDataGrid.SelectedItem is Schedule selectedSchedule)
            {
                // Открываем диалоговое окно для редактирования
                var dialog = new ScheduleEditDialog(selectedSchedule);

                if (dialog.ShowDialog() == true)
                {
                    // Обновляем данные после редактирования
                    LoadData();
                    UpdateStatistics();
                    StatusText.Text = "Занятие обновлено";
                    LastUpdateText.Text = $"Обновлено: {DateTime.Now:HH:mm:ss}";

                    MessageBox.Show("Занятие успешно обновлено!", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            else
            {
                MessageBox.Show("Выберите занятие для редактирования", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        // КНОПКА УДАЛЕНИЯ - ИСПРАВЛЕННЫЙ КОД
        private void BtnDeleteSchedule_Click(object sender, RoutedEventArgs e)
        {
            if (ScheduleDataGrid.SelectedItem is Schedule selectedSchedule)
            {
                var result = MessageBox.Show($"Удалить занятие '{selectedSchedule.Subject}'?",
                    "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        using (var context = new AppDbContext())
                        {
                            // Находим занятие в БД
                            var scheduleToDelete = context.Schedules
                                .FirstOrDefault(s => s.Id == selectedSchedule.Id);

                            if (scheduleToDelete != null)
                            {
                                context.Schedules.Remove(scheduleToDelete);
                                context.SaveChanges();

                                // Обновляем данные
                                LoadData();
                                UpdateStatistics();
                                StatusText.Text = "Занятие удалено";
                                LastUpdateText.Text = $"Обновлено: {DateTime.Now:HH:mm:ss}";

                                MessageBox.Show("Занятие успешно удалено!", "Успех",
                                    MessageBoxButton.OK, MessageBoxImage.Information);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите занятие для удаления", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}