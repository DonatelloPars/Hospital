using Hospital.Data;
using Hospital.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using ScottPlot;
using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows;
using System.Windows.Controls;
using static System.Net.Mime.MediaTypeNames;

namespace Hospital.Views
{
    public partial class AdminWindow : Window
    {
        public AdminWindow()
        {
            InitializeComponent();
            LoadTests();
            LoadEmployees();
        }

        private byte[] GenerateChart(List<string> labels, List<double> values)
        {
            var plt = new ScottPlot.Plot();

            double[] vals = values.ToArray();
            double[] positions = Enumerable.Range(0, vals.Length).Select(x => (double)x).ToArray();

            var bars = plt.Add.Bars(positions, vals);

            // подписи
            plt.Axes.Bottom.TickGenerator = new ScottPlot.TickGenerators.NumericManual(positions, labels.ToArray());

            // лимиты
            plt.Axes.Left.Min = 0;
            plt.Axes.Left.Max = 100;

            plt.Title("Результаты тестов");

            // важно: задать размер
            return plt.GetImageBytes(600, 300);
        }

        private void GeneratePdf_Click(object sender, RoutedEventArgs e)
        {
            var desktop = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            var path = System.IO.Path.Combine(desktop, "Report.pdf");

            using (var db = new AppDbContext())
            {
                var employees = db.Employees.ToList();

                Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Margin(20);

                        page.Content().Column(col =>
                        {
                            col.Item().Text("ОТЧЕТ ПО СОТРУДНИКАМ")
                                .FontSize(20)
                                .Bold()
                                .AlignCenter();

                            foreach (var emp in employees)
                            {
                                col.Item().PaddingTop(15)
                                    .Text($"{emp.FullName} ({emp.Position})")
                                    .Bold();

                                var results = db.TestResults
                                    .Where(r => r.EmployeeId == emp.Id)
                                    .ToList();

                                if (results.Count == 0)
                                {
                                    col.Item().Text("Нет пройденных тестов");
                                    continue;
                                }

                                // 📊 ДАННЫЕ ДЛЯ ГРАФИКА
                                var labels = new List<string>();
                                var values = new List<double>();

                                foreach (var r in results)
                                {
                                    var test = db.Tests.FirstOrDefault(t => t.Id == r.TestId);
                                    var total = db.Questions.Count(q => q.TestId == r.TestId);

                                    double percent = total == 0 ? 0 : (r.Score * 100.0 / total);

                                    labels.Add(test?.Title ?? "Тест");
                                    values.Add(percent);
                                }

                                // 📊 ГРАФИК
                                var chartBytes = GenerateChart(labels, values);
                                col.Item().PaddingTop(10).Image(chartBytes);

                                // 📋 ТАБЛИЦА
                                col.Item().PaddingTop(10).Table(table =>
                                {
                                    table.ColumnsDefinition(columns =>
                                    {
                                        columns.RelativeColumn();
                                        columns.RelativeColumn();
                                        columns.RelativeColumn();
                                    });

                                    table.Header(header =>
                                    {
                                        header.Cell().Text("Тест").Bold();
                                        header.Cell().Text("Результат").Bold();
                                        header.Cell().Text("Статус").Bold();
                                    });

                                    foreach (var r in results)
                                    {
                                        var test = db.Tests.FirstOrDefault(t => t.Id == r.TestId);
                                        var total = db.Questions.Count(q => q.TestId == r.TestId);

                                        int percent = total == 0 ? 0 : (int)(r.Score * 100.0 / total);

                                        string status = percent >= 70 ? "СДАЛ" : "НЕ СДАЛ";

                                        table.Cell().Text(test?.Title ?? "Тест");
                                        table.Cell().Text($"{r.Score}/{total} ({percent}%)");
                                        table.Cell().Text(status);
                                    }
                                });

                                // 📊 СРЕДНИЙ РЕЗУЛЬТАТ
                                float avg = (float)values.Average();

                                col.Item().PaddingTop(5)
                                    .Text($"Средний результат: {avg:0}%")
                                    .Bold();

                                // 📊 ПРОГРЕСС-БАР
                                col.Item().Height(10).Background(QuestPDF.Helpers.Colors.Grey.Lighten2);

                                col.Item().Row(row =>
                                {
                                    float safeAvg = avg <= 0 ? 1 : avg;
                                    float safeRest = (100 - avg) <= 0 ? 1 : (100 - avg);

                                    row.RelativeItem(safeAvg)
                                       .Background(avg >= 70
                                           ? QuestPDF.Helpers.Colors.Green.Medium
                                           : QuestPDF.Helpers.Colors.Red.Medium);

                                    row.RelativeItem(safeRest)
                                       .Background(QuestPDF.Helpers.Colors.Grey.Lighten2);
                                });
                            }
                        });
                    });
                })
                .GeneratePdf(path);
            }

            // открыть файл
            Process.Start(new ProcessStartInfo
            {
                FileName = path,
                UseShellExecute = true
            });

            MessageBox.Show("PDF отчет создан на рабочем столе!");
        }

        private void EmployeesList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (EmployeesList.SelectedItem == null)
                return;

            var employee = (Employee)EmployeesList.SelectedItem;

            using (var db = new AppDbContext())
            {
                var results = db.TestResults
                    .Where(r => r.EmployeeId == employee.Id)
                    .ToList();

                var view = results.Select(r =>
                {
                    var test = db.Tests.FirstOrDefault(t => t.Id == r.TestId);
                    var total = db.Questions.Count(q => q.TestId == r.TestId);

                    int percent = total == 0 ? 0 : (r.Score * 100 / total);

                    return new
                    {
                        TestTitle = test?.Title ?? "Тест",
                        Result = $"Результат: {r.Score}/{total} ({percent}%)",
                        Status = percent >= 70 ? "СДАЛ" : "НЕ СДАЛ",
                        Color = percent >= 70
                            ? System.Windows.Media.Brushes.Green
                            : System.Windows.Media.Brushes.Red
                    };
                }).ToList();

                EmployeeResultsList.ItemsSource = view;
            }
        }

        private void DeleteEmployee_Click(object sender, RoutedEventArgs e)
        {
            if (EmployeesList.SelectedItem == null)
            {
                MessageBox.Show("Выберите сотрудника");
                return;
            }

            var employee = (Employee)EmployeesList.SelectedItem;

            if (employee.IsAdmin)
            {
                MessageBox.Show("Нельзя удалить администратора!");
                return;
            }

            var result = MessageBox.Show(
                $"Удалить {employee.FullName}?",
                "Подтверждение",
                MessageBoxButton.YesNo);

            if (result != MessageBoxResult.Yes)
                return;

            using (var db = new AppDbContext())
            {
                // удаляем сначала результаты
                var results = db.TestResults
                    .Where(r => r.EmployeeId == employee.Id);

                db.TestResults.RemoveRange(results);

                // потом сотрудника
                var emp = db.Employees.First(x => x.Id == employee.Id);
                db.Employees.Remove(emp);

                db.SaveChanges();
            }

            MessageBox.Show("Сотрудник удалён");

            LoadEmployees();
            EmployeeResultsList.ItemsSource = null;
        }

        private void DeleteTest_Click(object sender, RoutedEventArgs e)
        {
            if (TestsList.SelectedItem == null)
            {
                MessageBox.Show("Выберите тест");
                return;
            }

            var test = (Test)TestsList.SelectedItem;

            var confirm = MessageBox.Show(
                $"Удалить тест \"{test.Title}\"?",
                "Подтверждение",
                MessageBoxButton.YesNo);

            if (confirm != MessageBoxResult.Yes)
                return;

            using (var db = new AppDbContext())
            {
                // удаляем ответы
                var questions = db.Questions.Where(q => q.TestId == test.Id).ToList();

                foreach (var q in questions)
                {
                    var answers = db.Answers.Where(a => a.QuestionId == q.Id);
                    db.Answers.RemoveRange(answers);
                }

                // удаляем вопросы
                db.Questions.RemoveRange(questions);

                // удаляем результаты
                var results = db.TestResults.Where(r => r.TestId == test.Id);
                db.TestResults.RemoveRange(results);

                // удаляем сам тест
                var t = db.Tests.First(x => x.Id == test.Id);
                db.Tests.Remove(t);

                db.SaveChanges();
            }

            MessageBox.Show("Тест удалён");

            LoadTests();
        }

        private void CreateTest_Click(object sender, RoutedEventArgs e)
        {
            using (var db = new AppDbContext())
            {
                var test = new Test
                {
                    Title = TestNameBox.Text
                };

                db.Tests.Add(test);
                db.SaveChanges();

                var question = new Question
                {
                    TestId = test.Id,
                    QuestionText = QuestionBox.Text
                };

                db.Questions.Add(question);
                db.SaveChanges();

                AddAnswer(db, question.Id, Answer1Box.Text, Correct1.IsChecked == true);
                AddAnswer(db, question.Id, Answer2Box.Text, Correct2.IsChecked == true);
                AddAnswer(db, question.Id, Answer3Box.Text, Correct3.IsChecked == true);

                db.SaveChanges();
            }

            LoadTests();

            MessageBox.Show("Тест добавлен!");
        }

        private void LoadTests()
        {
            using (var db = new AppDbContext())
            {
                TestsList.ItemsSource = db.Tests.ToList();
                TestsList.DisplayMemberPath = "Title";
            }
        }

        private void AddQuestion_Click(object sender, RoutedEventArgs e)
        {
            if (TestsList.SelectedItem == null)
            {
                MessageBox.Show("Выберите тест");
                return;
            }

            var selectedTest = (Test)TestsList.SelectedItem;

            using (var db = new AppDbContext())
            {
                var question = new Question
                {
                    TestId = selectedTest.Id,
                    QuestionText = QuestionBox.Text
                };

                db.Questions.Add(question);
                db.SaveChanges();

                AddAnswer(db, question.Id, Answer1Box.Text, Correct1.IsChecked == true);
                AddAnswer(db, question.Id, Answer2Box.Text, Correct2.IsChecked == true);
                AddAnswer(db, question.Id, Answer3Box.Text, Correct3.IsChecked == true);

                db.SaveChanges();
            }

            MessageBox.Show("Вопрос добавлен!");
        }

        private void LoadEmployees()
        {
            using (var db = new AppDbContext())
            {
                EmployeesList.ItemsSource = db.Employees.ToList();
                EmployeesList.DisplayMemberPath = "FullName";
            }
        }

        private void AddAnswer(AppDbContext db, int questionId, string text, bool isCorrect)
        {
            db.Answers.Add(new Answer
            {
                QuestionId = questionId,
                AnswerText = text,
                IsCorrect = isCorrect ? 1 : 0
            });
        }
    }
}
