#nullable disable
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using System.IO;

namespace EduAdminSystem.Views
{
    public partial class TeacherGroupsPage : Page
    {
        private List<GroupInfo> _teacherGroups = new List<GroupInfo>();
        private List<StudentInfo> _selectedGroupStudents = new List<StudentInfo>();

        public TeacherGroupsPage()
        {
            InitializeComponent();
            Loaded += Page_Loaded;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadTeacherData();
            LoadTeacherGroups();
            UpdateStatus("Страница загружена");
        }

        private void LoadTeacherData()
        {
            try
            {
                if (CurrentUser.User != null && CurrentUser.User.Login != "Гость")
                {
                    TeacherNameText.Text = $"Преподаватель: {CurrentUser.User.Login}";
                }
                else
                {
                    TeacherNameText.Text = "Преподаватель: Неавторизован";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка");
            }
        }

        private void LoadTeacherGroups()
        {
            try
            {
                // Тестовые данные для демонстрации
                _teacherGroups = new List<GroupInfo>
                {
                    new GroupInfo { Id = 1, Name = "Группа 101", Direction = "Программирование", StudentsCount = 25 },
                    new GroupInfo { Id = 2, Name = "Группа 102", Direction = "Дизайн", StudentsCount = 22 },
                    new GroupInfo { Id = 3, Name = "Группа 103", Direction = "Сетевое администрирование", StudentsCount = 18 },
                    new GroupInfo { Id = 4, Name = "Группа 104", Direction = "Базы данных", StudentsCount = 20 }
                };

                GroupsListView.ItemsSource = _teacherGroups;
                GroupsCountText.Text = $"Всего групп: {_teacherGroups.Count}";

                UpdateStatus($"Загружено {_teacherGroups.Count} групп");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки групп: {ex.Message}", "Ошибка");
                UpdateStatus("Ошибка загрузки данных");
            }
        }

        private void GroupsListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (GroupsListView.SelectedItem is GroupInfo selectedGroup)
            {
                ShowGroupDetails(selectedGroup);
                LoadGroupStudents(selectedGroup.Id);
            }
        }

        private void ShowGroupDetails(GroupInfo group)
        {
            SelectedGroupName.Text = group.Name;
            SelectedGroupInfo.Text = $"{group.Direction} • {group.StudentsCount} студентов";
        }

        private void LoadGroupStudents(int groupId)
        {
            try
            {
                // Тестовые данные студентов
                _selectedGroupStudents = new List<StudentInfo>
                {
                    new StudentInfo {
                        Id = 1,
                        Surname = "Иванов",
                        FirstName = "Иван",
                        Patronymic = "Иванович",
                        BirthDate = new DateTime(2003, 5, 15),
                        Phone = "+7 (123) 456-78-90",
                        AverageGrade = 4.5
                    },
                    new StudentInfo {
                        Id = 2,
                        Surname = "Петров",
                        FirstName = "Петр",
                        Patronymic = "Петрович",
                        BirthDate = new DateTime(2002, 8, 22),
                        Phone = "+7 (987) 654-32-10",
                        AverageGrade = 3.8
                    },
                    new StudentInfo {
                        Id = 3,
                        Surname = "Сидорова",
                        FirstName = "Анна",
                        Patronymic = "Сергеевна",
                        BirthDate = new DateTime(2003, 2, 10),
                        Phone = "+7 (555) 123-45-67",
                        AverageGrade = 4.9
                    },
                    new StudentInfo {
                        Id = 4,
                        Surname = "Кузнецова",
                        FirstName = "Елена",
                        Patronymic = "Викторовна",
                        BirthDate = new DateTime(2002, 11, 30),
                        Phone = "+7 (777) 888-99-00",
                        AverageGrade = 4.2
                    }
                };

                StudentsDataGrid.ItemsSource = _selectedGroupStudents;
                UpdateStatus($"Загружено {_selectedGroupStudents.Count} студентов");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки студентов: {ex.Message}", "Ошибка");
            }
        }

        private void BtnExportStudents_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedGroupStudents.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта", "Информация");
                return;
            }

            try
            {
                SaveFileDialog saveDialog = new SaveFileDialog
                {
                    Filter = "Текстовые файлы (*.txt)|*.txt|CSV файлы (*.csv)|*.csv",
                    FileName = $"Студенты_группы_{DateTime.Now:yyyyMMdd_HHmmss}"
                };

                if (saveDialog.ShowDialog() == true)
                {
                    ExportStudentsToFile(saveDialog.FileName);
                    MessageBox.Show($"Список студентов экспортирован в файл:\n{saveDialog.FileName}",
                        "Экспорт завершён");
                    UpdateStatus("Список студентов экспортирован");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка экспорта: {ex.Message}", "Ошибка");
            }
        }

        private void ExportStudentsToFile(string filePath)
        {
            using (StreamWriter writer = new StreamWriter(filePath, false, System.Text.Encoding.UTF8))
            {
                writer.WriteLine("СПИСОК СТУДЕНТОВ");
                writer.WriteLine($"Группа: {SelectedGroupName.Text}");
                writer.WriteLine($"Дата экспорта: {DateTime.Now:dd.MM.yyyy HH:mm}");
                writer.WriteLine(new string('=', 60));
                writer.WriteLine();

                writer.WriteLine("№\tФамилия\tИмя\tОтчество\tДата рождения\tТелефон\tСредний балл");

                int counter = 1;
                foreach (var student in _selectedGroupStudents)
                {
                    writer.WriteLine($"{counter}\t{student.Surname}\t{student.FirstName}\t{student.Patronymic}\t" +
                                   $"{student.BirthDate:dd.MM.yyyy}\t{student.Phone}\t{student.AverageGrade:N2}");
                    counter++;
                }
            }
        }

        private void BtnPrintSchedule_Click(object sender, RoutedEventArgs e)
        {
            if (GroupsListView.SelectedItem == null)
            {
                MessageBox.Show("Выберите группу для просмотра расписания", "Информация");
                return;
            }

            var group = GroupsListView.SelectedItem as GroupInfo;
            MessageBox.Show($"Расписание для группы '{group.Name}' будет отображено в следующем обновлении.",
                "Функция в разработке");
            UpdateStatus("Запрос на расписание группы отправлен");
        }

        private void BtnViewAttendance_Click(object sender, RoutedEventArgs e)
        {
            if (GroupsListView.SelectedItem == null)
            {
                MessageBox.Show("Выберите группу для просмотра посещаемости", "Информация");
                return;
            }

            var group = GroupsListView.SelectedItem as GroupInfo;

            // Создаем окно с посещаемостью
            var attendanceWindow = new AttendanceWindow(group.Name, _selectedGroupStudents);
            attendanceWindow.ShowDialog();

            UpdateStatus("Просмотр посещаемости завершен");
        }

        private void UpdateStatus(string message)
        {
            StatusText.Text = message;
            LastUpdateText.Text = $"Обновлено: {DateTime.Now:HH:mm:ss}";
        }

        // Классы для данных
        public class GroupInfo
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Direction { get; set; }
            public int StudentsCount { get; set; }
        }

        public class StudentInfo
        {
            public int Id { get; set; }
            public string Surname { get; set; }
            public string FirstName { get; set; }
            public string Patronymic { get; set; }
            public DateTime BirthDate { get; set; }
            public string Phone { get; set; }
            public double AverageGrade { get; set; }
        }
    }

    // Вспомогательное окно для посещаемости
    public class AttendanceWindow : Window
    {
        public AttendanceWindow(string groupName, List<TeacherGroupsPage.StudentInfo> students)
        {
            Title = $"Посещаемость группы: {groupName}";
            Width = 600;
            Height = 400;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;

            var grid = new Grid();

            // Заголовок
            var header = new TextBlock
            {
                Text = $"Посещаемость группы: {groupName}",
                FontSize = 18,
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(20, 20, 20, 10),
                HorizontalAlignment = HorizontalAlignment.Center
            };

            // Таблица посещаемости
            var dataGrid = new DataGrid
            {
                Margin = new Thickness(20, 50, 20, 50),
                AutoGenerateColumns = true,
                ItemsSource = students,
                IsReadOnly = true
            };

            // Кнопка закрытия
            var closeButton = new Button
            {
                Content = "Закрыть",
                Width = 100,
                Height = 30,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Bottom,
                Margin = new Thickness(0, 0, 0, 20)
            };
            closeButton.Click += (s, e) => this.Close();

            grid.Children.Add(header);
            grid.Children.Add(dataGrid);
            grid.Children.Add(closeButton);

            Content = grid;
        }
    }
}