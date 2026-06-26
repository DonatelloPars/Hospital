using Hospital.Data;
using Hospital.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Hospital.Views
{
    public partial class ProfileWindow : Window
    {
        private Employee _user;

        public ProfileWindow(Employee user)
        {
            InitializeComponent();
            _user = user;

            NameBox.Text = user.FullName;
            PositionBox.Text = user.Position;

            LoadResults();
        }

        private void LoadResults()
        {
            using (var db = new AppDbContext())
            {
                var results = db.TestResults
                    .Where(r => r.EmployeeId == _user.Id)
                    .ToList();

                var view = results.Select(r =>
                {
                    var test = db.Tests.FirstOrDefault(t => t.Id == r.TestId);
                    var totalQuestions = db.Questions.Count(q => q.TestId == r.TestId);

                    int percent = totalQuestions == 0 ? 0 : (r.Score * 100 / totalQuestions);

                    return new
                    {
                        TestTitle = test?.Title ?? "Тест",

                        ResultText = $"Результат: {r.Score}/{totalQuestions} ({percent}%)",

                        Status = percent >= 70 ? "СДАЛ" : "НЕ СДАЛ",

                        StatusColor = percent >= 70
                            ? System.Windows.Media.Brushes.Green
                            : System.Windows.Media.Brushes.Red,

                        Date = r.CompletedAt.ToString("dd.MM.yyyy HH:mm")
                    };
                }).ToList();

                ResultsList.ItemsSource = view;
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            using (var db = new AppDbContext())
            {
                var user = db.Employees.First(x => x.Id == _user.Id);

                user.FullName = NameBox.Text;
                user.Position = PositionBox.Text;

                db.SaveChanges();
            }

            MessageBox.Show("Сохранено!");
        }
    }
}
