using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Hospital.Data;
using Hospital.Models;

namespace Hospital.Views
{
    public partial class TestWindow : Window
    {
        private int _employeeId;
        private int _testId;

        private List<Question> _questions;
        private int _currentIndex = 0;
        private int _correctAnswers = 0;

        public TestWindow(int testId, int employeeId)
        {
            InitializeComponent();

            _testId = testId;
            _employeeId = employeeId;

            using (var db = new AppDbContext())
            {
                _questions = db.Questions
                    .Where(q => q.TestId == testId)
                    .ToList();
            }

            ShowQuestion();
        }

        private void ShowQuestion()
        {
            var question = _questions[_currentIndex];

            QuestionText.Text = question.QuestionText;
            ProgressText.Text = $"Вопрос {_currentIndex + 1} из {_questions.Count}";
            AnswersPanel.Children.Clear();

            using (var db = new AppDbContext())
            {
                var answers = db.Answers
                    .Where(a => a.QuestionId == question.Id)
                    .ToList();

                foreach (var answer in answers)
                {
                    var rb = new RadioButton
                    {
                        Content = answer.AnswerText,
                        Tag = answer.IsCorrect,
                        Margin = new Thickness(0, 5, 0, 5),
                        FontSize = 14
                    };

                    AnswersPanel.Children.Add(rb);
                }
            }

            NextButton.Content =
                _currentIndex == _questions.Count - 1
                ? "Завершить"
                : "Далее";
        }

        private void Next_Click(object sender, RoutedEventArgs e)
        {
            var selected = AnswersPanel.Children
                .OfType<RadioButton>()
                .FirstOrDefault(r => r.IsChecked == true);

            if (selected == null)
            {
                MessageBox.Show("Выберите вариант ответа");
                return;
            }

            if ((int)selected.Tag == 1)
                _correctAnswers++;

            _currentIndex++;

            if (_currentIndex < _questions.Count)
            {
                ShowQuestion();
            }
            else
            {
                ShowResult();
            }
        }

        private void ShowResult()
        {
            using (var db = new AppDbContext())
            {
                db.TestResults.Add(new TestResult
                {
                    EmployeeId = _employeeId,
                    TestId = _testId,
                    Score = _correctAnswers,
                    CompletedAt = DateTime.Now
                });

                db.SaveChanges();
            }

            MessageBox.Show(
                $"Тест завершён!\nПравильных ответов: {_correctAnswers} из {_questions.Count}",
                "Результат",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            Close();
        }
    }
}
