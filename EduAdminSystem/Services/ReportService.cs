using EduAdminSystem.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EduAdminSystem.Services
{
    public class ReportService
    {
        private void CreateDocument<T>(List<T> data, string title, string filePath, Action<TableDescriptor> tableSetup)
        {
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.Header().Text(title).FontSize(24);
                    page.Content().Table(table =>
                    {
                        tableSetup(table);
                    });
                });
            });

            document.GeneratePdf(filePath);
        }

        public void GenerateP1Report(List<Grade> grades, string filePath)
        {
            if (grades == null || !grades.Any())
                throw new ArgumentException("Список оценок пуст");

            CreateDocument(grades, "Форма П-1: Посещаемость", filePath, table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.RelativeColumn();
                    columns.RelativeColumn();
                    columns.RelativeColumn();
                });

                table.Header(header =>
                {
                    header.Cell().Text("Дата").Bold();
                    header.Cell().Text("Посещал").Bold();
                    header.Cell().Text("Комментарий").Bold();
                });

                foreach (var grade in grades)
                {
                    table.Cell().Text(grade.Date.ToShortDateString());
                    table.Cell().Text(grade.IsPresent ? "Да" : "Нет");
                    table.Cell().Text(grade.Comment ?? "—");
                }
            });
        }

        public void GenerateP2Report(List<Grade> grades, string filePath)
        {
            if (grades == null || !grades.Any())
                throw new ArgumentException("Список оценок пуст");

            CreateDocument(grades, "Форма П-2: Успеваемость", filePath, table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.RelativeColumn();  // Дата
                    columns.RelativeColumn();  // Фамилия студента
                    columns.RelativeColumn();  // Имя студента
                    columns.RelativeColumn();  // Оценка
                    columns.RelativeColumn();  // Посещаемость
                    columns.RelativeColumn();  // Комментарий
                });

                table.Header(header =>
                {
                    header.Cell().Text("Дата").Bold();
                    header.Cell().Text("Фамилия").Bold();
                    header.Cell().Text("Имя").Bold();
                    header.Cell().Text("Оценка").Bold();
                    header.Cell().Text("Посещал").Bold();
                    header.Cell().Text("Комментарий").Bold();
                });

                foreach (var grade in grades)
                {
                    table.Cell().Text(grade.Date.ToShortDateString());
                    table.Cell().Text(grade.Student?.Surname ?? "—");
                    table.Cell().Text(grade.Student?.FirstName ?? "—");

                    string gradeValue = grade.Value?.ToString() ?? "—";
                    table.Cell().Text(gradeValue);

                    table.Cell().Text(grade.IsPresent ? "Да" : "Нет");


                    table.Cell().Text(grade.Comment ?? "—");
                }
            });
        }

        public void GenerateU1Report(List<Student> students, string filePath)
        {
            if (students == null || !students.Any())
                throw new ArgumentException("Список студентов пуст");

            CreateDocument(students, "Форма У-1: Студенты", filePath, table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.RelativeColumn();
                    columns.RelativeColumn();
                    columns.RelativeColumn();
                    columns.RelativeColumn();
                    columns.RelativeColumn();
                });

                table.Header(header =>
                {
                    header.Cell().Text("ID").Bold();
                    header.Cell().Text("Фамилия").Bold();
                    header.Cell().Text("Имя").Bold();
                    header.Cell().Text("Отчество").Bold();
                    header.Cell().Text("Телефон").Bold();
                });

                foreach (var student in students)
                {
                    table.Cell().Text(student.Id.ToString());
                    table.Cell().Text(student.Surname ?? "—");
                    table.Cell().Text(student.FirstName ?? "—");
                    table.Cell().Text(student.Patronymic ?? "—");
                    table.Cell().Text(student.Phone ?? "—");
                }
            });
        }

        public void GenerateU2Report(List<Group> groups, string filePath)
        {
            if (groups == null || !groups.Any())
                throw new ArgumentException("Список групп пуст");

            CreateDocument(groups, "Форма У-2: Группы", filePath, table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.RelativeColumn();
                    columns.RelativeColumn();
                    columns.RelativeColumn();
                    columns.RelativeColumn();
                });

                table.Header(header =>
                {
                    header.Cell().Text("ID").Bold();
                    header.Cell().Text("Название").Bold();
                    header.Cell().Text("Преподаватель").Bold();
                    header.Cell().Text("Кол-во студентов").Bold();
                });

                foreach (var group in groups)
                {
                    table.Cell().Text(group.Id.ToString());
                    table.Cell().Text(group.Name);
                    table.Cell().Text(group.Teacher?.FullName ?? "—");
                    table.Cell().Text(group.Students?.Count.ToString() ?? "0");
                }
            });
        }

        public void GenerateU3Report(List<Teacher> teachers, string filePath)
        {
            if (teachers == null || !teachers.Any())
                throw new ArgumentException("Список преподавателей пуст");

            CreateDocument(teachers, "Форма У-3: Преподаватели", filePath, table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.RelativeColumn();
                    columns.RelativeColumn();
                    columns.RelativeColumn();
                    columns.RelativeColumn();
                });

                table.Header(header =>
                {
                    header.Cell().Text("ID").Bold();
                    header.Cell().Text("Фамилия").Bold();
                    header.Cell().Text("Имя").Bold();
                    header.Cell().Text("Отчество").Bold();
                });

                foreach (var teacher in teachers)
                {
                    table.Cell().Text(teacher.Id.ToString());
                    table.Cell().Text(teacher.Surname ?? "—");
                    table.Cell().Text(teacher.FirstName ?? "—");
                    table.Cell().Text(teacher.Patronymic ?? "—");
                }
            });
        }

        public void GenerateScheduleReport(List<Schedule> schedules, string filePath)
        {
            if (schedules == null || !schedules.Any())
                throw new ArgumentException("Список расписаний пуст");

            CreateDocument(schedules, "Расписание занятий", filePath, table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.RelativeColumn();
                    columns.RelativeColumn();
                    columns.RelativeColumn();
                    columns.RelativeColumn();
                    columns.RelativeColumn();
                });

                table.Header(header =>
                {
                    header.Cell().Text("Предмет").Bold();
                    header.Cell().Text("Аудитория").Bold();
                    header.Cell().Text("День").Bold();
                    header.Cell().Text("Время").Bold();
                    header.Cell().Text("Преподаватель").Bold();
                });

                foreach (var schedule in schedules)
                {
                    table.Cell().Text(schedule.Subject);
                    table.Cell().Text(schedule.Room);
                    table.Cell().Text(GetDayOfWeekName(schedule.DayOfWeek));
                    table.Cell().Text($"{schedule.StartTime:hh\\:mm} - {schedule.EndTime:hh\\:mm}");
                    table.Cell().Text(schedule.Teacher?.FullName ?? "—");
                }
            });
        }

        private string GetDayOfWeekName(int dayOfWeek)
        {
            return dayOfWeek switch
            {
                1 => "Понедельник",
                2 => "Вторник",
                3 => "Среда",
                4 => "Четверг",
                5 => "Пятница",
                6 => "Суббота",
                7 => "Воскресенье",
                _ => "Неизвестно"
            };
        }
    }
}