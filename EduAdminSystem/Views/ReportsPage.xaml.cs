using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using System.IO;
using EduAdminSystem.Models;

namespace EduAdminSystem.Views
{
    public partial class ReportsPage : Page
    {
        public ReportsPage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            dpStartDate.SelectedDate = DateTime.Now.AddMonths(-1);
            dpEndDate.SelectedDate = DateTime.Now;
        }

        private void btnGenerate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                pbGeneration.Visibility = Visibility.Visible;
                pbGeneration.IsIndeterminate = true;
                btnGenerate.IsEnabled = false;

                DateTime startDate = dpStartDate.SelectedDate ?? DateTime.Now.AddMonths(-1);
                DateTime endDate = dpEndDate.SelectedDate ?? DateTime.Now;

                if (rbStudentReport.IsChecked == true)
                {
                    GenerateStudentReport(startDate, endDate);
                }
                else if (rbTeacherReport.IsChecked == true)
                {
                    GenerateTeacherReport(startDate, endDate);
                }
                else if (rbGroupReport.IsChecked == true)
                {
                    GenerateGroupReport(startDate, endDate);
                }
                else if (rbAttendanceReport.IsChecked == true)
                {
                    GenerateAttendanceReport(startDate, endDate);
                }
                else if (rbGradesReport.IsChecked == true)
                {
                    GenerateGradesReport(startDate, endDate);
                }

                UpdateStatistics();

                MessageBox.Show("Отчёт успешно сгенерирован!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при генерации отчёта: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                pbGeneration.Visibility = Visibility.Collapsed;
                pbGeneration.IsIndeterminate = false;
                btnGenerate.IsEnabled = true;
            }
        }

        private void GenerateStudentReport(DateTime startDate, DateTime endDate)
        {
            var reportData = new List<StudentReportItem>
            {
                new StudentReportItem
                {
                    Id = 1,
                    FullName = "Иванов Иван Иванович",
                    Group = "Группа 101",
                    AverageGrade = 4.5,
                    AttendanceRate = 95.2,
                    TotalClasses = 21,
                    BirthDate = new DateTime(2003, 5, 15),
                    Phone = "+7 (123) 456-78-90"
                },
                new StudentReportItem
                {
                    Id = 2,
                    FullName = "Петров Петр Петрович",
                    Group = "Группа 102",
                    AverageGrade = 3.8,
                    AttendanceRate = 87.5,
                    TotalClasses = 18,
                    BirthDate = new DateTime(2002, 8, 22),
                    Phone = "+7 (987) 654-32-10"
                },
                new StudentReportItem
                {
                    Id = 3,
                    FullName = "Сидорова Анна Сергеевна",
                    Group = "Группа 101",
                    AverageGrade = 4.9,
                    AttendanceRate = 98.7,
                    TotalClasses = 23,
                    BirthDate = new DateTime(2003, 2, 10),
                    Phone = "+7 (555) 123-45-67"
                },
                new StudentReportItem
                {
                    Id = 4,
                    FullName = "Кузнецова Елена Викторовна",
                    Group = "Группа 103",
                    AverageGrade = 4.2,
                    AttendanceRate = 91.3,
                    TotalClasses = 19,
                    BirthDate = new DateTime(2002, 11, 30),
                    Phone = "+7 (777) 888-99-00"
                }
            };

            dgReportResults.ItemsSource = reportData;
        }

        private void GenerateTeacherReport(DateTime startDate, DateTime endDate)
        {
            var reportData = new List<TeacherReportItem>
            {
                new TeacherReportItem
                {
                    Id = 1,
                    FullName = "Сидорова Анна Владимировна",
                    Specialization = "Математика",
                    GroupsCount = 3,
                    TotalStudents = 75,
                    Phone = "+7 (123) 456-78-90",
                    Experience = 15,
                    Email = "sidorova@university.edu"
                },
                new TeacherReportItem
                {
                    Id = 2,
                    FullName = "Петров Алексей Иванович",
                    Specialization = "Программирование",
                    GroupsCount = 4,
                    TotalStudents = 92,
                    Phone = "+7 (987) 654-32-10",
                    Experience = 8,
                    Email = "petrov@university.edu"
                },
                new TeacherReportItem
                {
                    Id = 3,
                    FullName = "Ковалёва Мария Сергеевна",
                    Specialization = "Английский язык",
                    GroupsCount = 2,
                    TotalStudents = 48,
                    Phone = "+7 (555) 333-22-11",
                    Experience = 12,
                    Email = "kovaleva@university.edu"
                }
            };

            dgReportResults.ItemsSource = reportData;
        }

        private void GenerateGroupReport(DateTime startDate, DateTime endDate)
        {
            var reportData = new List<GroupReportItem>
            {
                new GroupReportItem
                {
                    Id = 1,
                    Name = "Группа 101",
                    Direction = "Программирование",
                    TeacherName = "Сидорова А.В.",
                    StudentsCount = 25,
                    AvgAge = 19.5,
                    StartYear = 2023,
                    AvgGrade = 4.3
                },
                new GroupReportItem
                {
                    Id = 2,
                    Name = "Группа 102",
                    Direction = "Дизайн",
                    TeacherName = "Петров А.И.",
                    StudentsCount = 22,
                    AvgAge = 20.1,
                    StartYear = 2023,
                    AvgGrade = 4.1
                },
                new GroupReportItem
                {
                    Id = 3,
                    Name = "Группа 103",
                    Direction = "Маркетинг",
                    TeacherName = "Ковалёва М.С.",
                    StudentsCount = 18,
                    AvgAge = 19.8,
                    StartYear = 2023,
                    AvgGrade = 4.4
                }
            };

            dgReportResults.ItemsSource = reportData;
        }

        private void GenerateAttendanceReport(DateTime startDate, DateTime endDate)
        {
            var attendanceData = new[]
            {
                new
                {
                    Студент = "Иванов И.И.",
                    Группа = "Группа 101",
                    Всего_занятий = 21,
                    Присутствовал = 20,
                    Отсутствовал = 1,
                    Процент_посещаемости = 95.24,
                    Пропуски_по_уважительной = 0,
                    Пропуски_без_причины = 1
                },
                new
                {
                    Студент = "Петров П.П.",
                    Группа = "Группа 102",
                    Всего_занятий = 18,
                    Присутствовал = 16,
                    Отсутствовал = 2,
                    Процент_посещаемости = 88.89,
                    Пропуски_по_уважительной = 1,
                    Пропуски_без_причины = 1
                },
                new
                {
                    Студент = "Сидорова А.С.",
                    Группа = "Группа 101",
                    Всего_занятий = 23,
                    Присутствовал = 23,
                    Отсутствовал = 0,
                    Процент_посещаемости = 100.00,
                    Пропуски_по_уважительной = 0,
                    Пропуски_без_причины = 0
                }
            };

            dgReportResults.ItemsSource = attendanceData;
        }

        private void GenerateGradesReport(DateTime startDate, DateTime endDate)
        {
            var gradesData = new[]
            {
                new
                {
                    Дата = "15.03.2024",
                    Студент = "Иванов И.И.",
                    Группа = "Группа 101",
                    Предмет = "Математика",
                    Оценка = 5,
                    Присутствие = "Да",
                    Преподаватель = "Сидорова А.В.",
                    Комментарий = "Отличная работа"
                },
                new
                {
                    Дата = "16.03.2024",
                    Студент = "Петров П.П.",
                    Группа = "Группа 102",
                    Предмет = "Программирование",
                    Оценка = 4,
                    Присутствие = "Да",
                    Преподаватель = "Петров А.И.",
                    Комментарий = "Хорошо, но есть ошибки"
                },
                new
                {
                    Дата = "17.03.2024",
                    Студент = "Сидорова А.С.",
                    Группа = "Группа 101",
                    Предмет = "Английский язык",
                    Оценка = 5,
                    Присутствие = "Да",
                    Преподаватель = "Ковалёва М.С.",
                    Комментарий = "Отличное произношение"
                },
                new
                {
                    Дата = "18.03.2024",
                    Студент = "Иванов И.И.",
                    Группа = "Группа 101",
                    Предмет = "Физика",
                    Оценка = 3,
                    Присутствие = "Нет",
                    Преподаватель = "Сидорова А.В.",
                    Комментарий = "Отсутствовал на занятии"
                }
            };

            dgReportResults.ItemsSource = gradesData;
        }

        private void UpdateStatistics()
        {
            int itemCount = dgReportResults.Items.Count;

            string reportType = GetSelectedReportType();
            DateTime startDate = dpStartDate.SelectedDate ?? DateTime.Now.AddMonths(-1);
            DateTime endDate = dpEndDate.SelectedDate ?? DateTime.Now;

            tbStats.Text = $"Тип отчёта: {reportType} | " +
                          $"Найдено записей: {itemCount} | " +
                          $"Период: {startDate:dd.MM.yyyy} - {endDate:dd.MM.yyyy} | " +
                          $"Дата генерации: {DateTime.Now:dd.MM.yyyy HH:mm} | " +
                          $"Пользователь: {CurrentUser.User?.Login ?? "Неавторизован"}";
        }

        private string GetSelectedReportType()
        {
            if (rbStudentReport.IsChecked == true) return "Отчёт по студентам";
            if (rbTeacherReport.IsChecked == true) return "Отчёт по преподавателям";
            if (rbGroupReport.IsChecked == true) return "Отчёт по группам";
            if (rbAttendanceReport.IsChecked == true) return "Отчёт по посещаемости";
            if (rbGradesReport.IsChecked == true) return "Отчёт по успеваемости";
            return "Не выбран";
        }

        private void btnExport_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                SaveFileDialog saveDialog = new SaveFileDialog
                {
                    Filter = "Текстовые файлы (*.txt)|*.txt|CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*",
                    FileName = $"Отчет_{GetSelectedReportType().Replace(" ", "_")}_{DateTime.Now:yyyyMMdd_HHmmss}"
                };

                if (saveDialog.ShowDialog() == true)
                {
                    ExportToFile(saveDialog.FileName);

                    MessageBox.Show($"Отчёт успешно экспортирован в файл:\n{saveDialog.FileName}",
                        "Экспорт завершён", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при экспорте: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ExportToFile(string filePath)
        {
            using (StreamWriter writer = new StreamWriter(filePath, false, System.Text.Encoding.UTF8))
            {
                writer.WriteLine("ОТЧЁТ СИСТЕМЫ УПРАВЛЕНИЯ ОБРАЗОВАНИЕМ");
                writer.WriteLine(new string('=', 60));
                writer.WriteLine($"Тип отчёта: {GetSelectedReportType()}");
                writer.WriteLine($"Дата генерации: {DateTime.Now:dd.MM.yyyy HH:mm}");
                writer.WriteLine($"Пользователь: {CurrentUser.User?.Login ?? "Неавторизован"}");
                writer.WriteLine($"Роль пользователя: {CurrentUser.User?.Role ?? "Неизвестно"}");
                writer.WriteLine($"Период отчёта: с {dpStartDate.SelectedDate:dd.MM.yyyy} по {dpEndDate.SelectedDate:dd.MM.yyyy}");
                writer.WriteLine(new string('-', 60));
                writer.WriteLine();

                if (dgReportResults.Items.Count > 0)
                {
                    var firstItem = dgReportResults.Items[0];
                    var properties = firstItem.GetType().GetProperties();

                    writer.WriteLine(string.Join(" | ", properties.Select(p => p.Name)));
                    writer.WriteLine(new string('-', 80));

                    foreach (var item in dgReportResults.Items)
                    {
                        var values = properties.Select(p =>
                        {
                            var value = p.GetValue(item);
                            return value?.ToString()?.Replace("\n", " ") ?? "";
                        });
                        writer.WriteLine(string.Join(" | ", values));
                    }
                }
                else
                {
                    writer.WriteLine("Нет данных для экспорта.");
                }

                writer.WriteLine();
                writer.WriteLine(new string('=', 60));
                writer.WriteLine($"Всего записей: {dgReportResults.Items.Count}");
                writer.WriteLine("Экспорт завершён успешно.");
            }
        }

        private void btnPrint_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                PrintDialog printDialog = new PrintDialog();
                if (printDialog.ShowDialog() == true)
                {
                    MessageBox.Show("Функция печати успешно вызвана. Для полноценной печати\n" +
                                  "необходимо реализовать логику формирования печатной формы.",
                                  "Печать", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при печати: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            dgReportResults.ItemsSource = null;
            tbStats.Text = "Отчёт не сгенерирован. Выберите тип отчёта и нажмите 'Сгенерировать отчёт'.";
        }

        public class StudentReportItem
        {
            public int Id { get; set; }
            public string FullName { get; set; } = string.Empty;
            public string Group { get; set; } = string.Empty;
            public double AverageGrade { get; set; }
            public double AttendanceRate { get; set; }
            public int TotalClasses { get; set; }
            public DateTime BirthDate { get; set; }
            public string Phone { get; set; } = string.Empty;
            public int Age => DateTime.Now.Year - BirthDate.Year;
        }

        public class TeacherReportItem
        {
            public int Id { get; set; }
            public string FullName { get; set; } = string.Empty;
            public string Specialization { get; set; } = string.Empty;
            public int GroupsCount { get; set; }
            public int TotalStudents { get; set; }
            public string Phone { get; set; } = string.Empty;
            public int Experience { get; set; }
            public string Email { get; set; } = string.Empty;
        }

        public class GroupReportItem
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public string Direction { get; set; } = string.Empty;
            public string TeacherName { get; set; } = string.Empty;
            public int StudentsCount { get; set; }
            public double AvgAge { get; set; }
            public int StartYear { get; set; }
            public double AvgGrade { get; set; }
        }
    }
}