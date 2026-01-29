#nullable disable
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using System.IO;

namespace EduAdminSystem.Views
{
    public partial class TeacherSchedulePage : Page
    {
        private List<ScheduleItem> _scheduleData = new List<ScheduleItem>();

        public TeacherSchedulePage()
        {
            InitializeComponent();
            Loaded += Page_Loaded;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadTeacherInfo();
            LoadScheduleForDay(DayOfWeek.Monday);
            UpdateStatus("Расписание загружено");
        }

        private void LoadTeacherInfo()
        {
            try
            {
                if (CurrentUser.User != null && CurrentUser.User.Login != "Гость")
                {
                    TeacherInfoText.Text = $"Преподаватель: {CurrentUser.User.Login} | Расписание на неделю";
                }
                else
                {
                    TeacherInfoText.Text = "Преподаватель: Неавторизован";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки информации: {ex.Message}", "Ошибка");
            }
        }

        private void LoadScheduleForDay(DayOfWeek dayOfWeek)
        {
            try
            {
                // Получаем дату для выбранного дня текущей недели
                DateTime dayDate = GetDateForDayOfWeek(dayOfWeek);

                // Обновляем заголовок
                DayHeaderText.Text = $"{GetDayName(dayOfWeek)}, {dayDate:dd MMMM yyyy}";

                // Загружаем тестовые данные
                _scheduleData = GenerateTestScheduleForDay(dayOfWeek);

                // Обновляем DataGrid
                ScheduleDataGrid.ItemsSource = _scheduleData;

                // Обновляем статистику
                UpdateScheduleSummary();

                // Подсвечиваем активную кнопку дня
                HighlightSelectedDayButton(dayOfWeek);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки расписания: {ex.Message}", "Ошибка");
            }
        }

        private DateTime GetDateForDayOfWeek(DayOfWeek dayOfWeek)
        {
            DateTime today = DateTime.Today;
            int daysToAdd = ((int)dayOfWeek - (int)today.DayOfWeek + 7) % 7;
            return today.AddDays(daysToAdd);
        }

        private string GetDayName(DayOfWeek dayOfWeek)
        {
            switch (dayOfWeek)
            {
                case DayOfWeek.Monday: return "Понедельник";
                case DayOfWeek.Tuesday: return "Вторник";
                case DayOfWeek.Wednesday: return "Среда";
                case DayOfWeek.Thursday: return "Четверг";
                case DayOfWeek.Friday: return "Пятница";
                case DayOfWeek.Saturday: return "Суббота";
                default: return "Воскресенье";
            }
        }

        private List<ScheduleItem> GenerateTestScheduleForDay(DayOfWeek dayOfWeek)
        {
            var schedule = new List<ScheduleItem>();

            switch (dayOfWeek)
            {
                case DayOfWeek.Monday:
                    schedule.Add(new ScheduleItem { Time = "09:00 - 10:30", Group = "Группа 101", Subject = "Программирование", Room = "301", Type = "Лекция", Status = "Запланировано", Notes = "" });
                    schedule.Add(new ScheduleItem { Time = "11:00 - 12:30", Group = "Группа 102", Subject = "Дизайн", Room = "205", Type = "Практика", Status = "Идёт сейчас", Notes = "Принести ноутбуки" });
                    schedule.Add(new ScheduleItem { Time = "14:00 - 15:30", Group = "Группа 103", Subject = "Сети", Room = "401", Type = "Лабораторная", Status = "Запланировано", Notes = "Подготовить оборудование" });
                    break;

                case DayOfWeek.Tuesday:
                    schedule.Add(new ScheduleItem { Time = "10:00 - 11:30", Group = "Группа 101", Subject = "Базы данных", Room = "302", Type = "Лекция", Status = "Запланировано", Notes = "" });
                    schedule.Add(new ScheduleItem { Time = "12:00 - 13:30", Group = "Группа 104", Subject = "Веб-разработка", Room = "306", Type = "Практика", Status = "Отменено", Notes = "Перенесено на пятницу" });
                    break;

                case DayOfWeek.Wednesday:
                    schedule.Add(new ScheduleItem { Time = "09:00 - 10:30", Group = "Группа 102", Subject = "Дизайн", Room = "205", Type = "Лекция", Status = "Завершено", Notes = "Проверены работы" });
                    schedule.Add(new ScheduleItem { Time = "11:00 - 12:30", Group = "Группа 101", Subject = "Программирование", Room = "301", Type = "Практика", Status = "Запланировано", Notes = "Консультация после занятия" });
                    break;

                case DayOfWeek.Thursday:
                    schedule.Add(new ScheduleItem { Time = "14:00 - 15:30", Group = "Группа 103", Subject = "Сети", Room = "401", Type = "Лекция", Status = "Запланировано", Notes = "Принести презентацию" });
                    schedule.Add(new ScheduleItem { Time = "16:00 - 17:30", Group = "Все группы", Subject = "Консультация", Room = "305", Type = "Консультация", Status = "Запланировано", Notes = "Вопросы по курсовой" });
                    break;

                case DayOfWeek.Friday:
                    schedule.Add(new ScheduleItem { Time = "10:00 - 11:30", Group = "Группа 104", Subject = "Веб-разработка", Room = "306", Type = "Лекция", Status = "Запланировано", Notes = "Перенесено со вторника" });
                    schedule.Add(new ScheduleItem { Time = "12:00 - 15:00", Group = "Группа 101", Subject = "Программирование", Room = "301", Type = "Экзамен", Status = "Запланировано", Notes = "Финальный экзамен" });
                    break;

                case DayOfWeek.Saturday:
                    schedule.Add(new ScheduleItem { Time = "09:00 - 12:00", Group = "Аспиранты", Subject = "Научный семинар", Room = "Конференц-зал", Type = "Семинар", Status = "Запланировано", Notes = "Доклады аспирантов" });
                    break;

                default:
                    schedule.Add(new ScheduleItem { Time = "Выходной", Group = "-", Subject = "Нет занятий", Room = "-", Type = "Выходной", Status = "Свободно", Notes = "День для подготовки материалов" });
                    break;
            }

            return schedule;
        }

        private void UpdateScheduleSummary()
        {
            int totalLessons = _scheduleData.Count;
            int totalHours = totalLessons * 2; // примерно 2 часа на занятие

            ScheduleSummaryText.Text = $"Всего занятий: {totalLessons}";
            TotalHoursText.Text = totalHours.ToString();

            UpdateStatus($"Загружено {totalLessons} занятий");
        }

        private void HighlightSelectedDayButton(DayOfWeek dayOfWeek)
        {
            // Сбрасываем все кнопки
            ResetDayButtons();

            // Подсвечиваем выбранную
            var brush = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromArgb(255, 173, 216, 230));

            switch (dayOfWeek)
            {
                case DayOfWeek.Monday:
                    BtnMonday.Background = brush;
                    BtnMonday.Foreground = System.Windows.Media.Brushes.White;
                    break;
                case DayOfWeek.Tuesday:
                    BtnTuesday.Background = brush;
                    BtnTuesday.Foreground = System.Windows.Media.Brushes.White;
                    break;
                case DayOfWeek.Wednesday:
                    BtnWednesday.Background = brush;
                    BtnWednesday.Foreground = System.Windows.Media.Brushes.White;
                    break;
                case DayOfWeek.Thursday:
                    BtnThursday.Background = brush;
                    BtnThursday.Foreground = System.Windows.Media.Brushes.White;
                    break;
                case DayOfWeek.Friday:
                    BtnFriday.Background = brush;
                    BtnFriday.Foreground = System.Windows.Media.Brushes.White;
                    break;
                case DayOfWeek.Saturday:
                    BtnSaturday.Background = brush;
                    BtnSaturday.Foreground = System.Windows.Media.Brushes.White;
                    break;
            }
        }

        private void ResetDayButtons()
        {
            BtnMonday.Background = System.Windows.Media.Brushes.White;
            BtnMonday.Foreground = System.Windows.Media.Brushes.Black;

            BtnTuesday.Background = System.Windows.Media.Brushes.White;
            BtnTuesday.Foreground = System.Windows.Media.Brushes.Black;

            BtnWednesday.Background = System.Windows.Media.Brushes.White;
            BtnWednesday.Foreground = System.Windows.Media.Brushes.Black;

            BtnThursday.Background = System.Windows.Media.Brushes.White;
            BtnThursday.Foreground = System.Windows.Media.Brushes.Black;

            BtnFriday.Background = System.Windows.Media.Brushes.White;
            BtnFriday.Foreground = System.Windows.Media.Brushes.Black;

            BtnSaturday.Background = System.Windows.Media.Brushes.White;
            BtnSaturday.Foreground = System.Windows.Media.Brushes.Black;
        }

        private void DayButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button)
            {
                DayOfWeek selectedDay = DayOfWeek.Monday;

                switch (button.Name)
                {
                    case "BtnMonday": selectedDay = DayOfWeek.Monday; break;
                    case "BtnTuesday": selectedDay = DayOfWeek.Tuesday; break;
                    case "BtnWednesday": selectedDay = DayOfWeek.Wednesday; break;
                    case "BtnThursday": selectedDay = DayOfWeek.Thursday; break;
                    case "BtnFriday": selectedDay = DayOfWeek.Friday; break;
                    case "BtnSaturday": selectedDay = DayOfWeek.Saturday; break;
                }

                LoadScheduleForDay(selectedDay);
            }
        }

        private void WeekSelector_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (WeekSelector.SelectedItem is ComboBoxItem selectedItem)
            {
                string weekType = selectedItem.Content.ToString();
                MessageBox.Show($"Выбрана {weekType.ToLower()}", "Информация");
                UpdateStatus($"Переключение на {weekType.ToLower()}");
            }
        }

        private void BtnPrint_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Функция печати будет доступна в следующем обновлении", "Информация");
            UpdateStatus("Запрос на печать отправлен");
        }

        private void BtnExport_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                SaveFileDialog saveDialog = new SaveFileDialog
                {
                    Filter = "Текстовые файлы (*.txt)|*.txt|CSV файлы (*.csv)|*.csv",
                    FileName = $"Расписание_{DateTime.Now:yyyyMMdd_HHmmss}"
                };

                if (saveDialog.ShowDialog() == true)
                {
                    ExportScheduleToFile(saveDialog.FileName);
                    MessageBox.Show($"Расписание экспортировано в файл:\n{saveDialog.FileName}",
                        "Экспорт завершён");
                    UpdateStatus("Расписание экспортировано");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка экспорта: {ex.Message}", "Ошибка");
            }
        }

        private void ExportScheduleToFile(string filePath)
        {
            using (StreamWriter writer = new StreamWriter(filePath, false, System.Text.Encoding.UTF8))
            {
                writer.WriteLine("РАСПИСАНИЕ ПРЕПОДАВАТЕЛЯ");
                writer.WriteLine($"Дата: {DayHeaderText.Text}");
                writer.WriteLine($"Преподаватель: {CurrentUser.User?.Login ?? "Неизвестно"}");
                writer.WriteLine(new string('=', 60));
                writer.WriteLine();

                writer.WriteLine("Время\tГруппа\tПредмет\tАудитория\tТип\tСтатус\tПримечания");

                foreach (var item in _scheduleData)
                {
                    writer.WriteLine($"{item.Time}\t{item.Group}\t{item.Subject}\t{item.Room}\t" +
                                   $"{item.Type}\t{item.Status}\t{item.Notes}");
                }
            }
        }

        private void UpdateStatus(string message)
        {
            StatusText.Text = message;
        }

        // Класс для элемента расписания
        public class ScheduleItem
        {
            public string Time { get; set; }
            public string Group { get; set; }
            public string Subject { get; set; }
            public string Room { get; set; }
            public string Type { get; set; }
            public string Status { get; set; }
            public string Notes { get; set; }
        }
    }
}