using System;
using System.Linq;
using System.Windows;
using Hospital.Data;
using Hospital.Models;

namespace Hospital.Views
{
    public partial class RegisterWindow : Window
    {
        public RegisterWindow()
        {
            InitializeComponent();
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(FullNameBox.Text) ||
                string.IsNullOrWhiteSpace(LoginBox.Text) ||
                string.IsNullOrWhiteSpace(PasswordBox.Password))
            {
                ErrorText.Text = "Заполните все обязательные поля";
                return;
            }

            using (var db = new AppDbContext())
            {
                // проверка логина
                if (db.Employees.Any(x => x.Login == LoginBox.Text))
                {
                    ErrorText.Text = "Такой логин уже существует";
                    return;
                }

                var employee = new Employee
                {
                    FullName = FullNameBox.Text,
                    Position = PositionBox.Text,
                    Login = LoginBox.Text,
                    PasswordHash = PasswordBox.Password, // ПРОСТО, без хэша
                    CreatedAt = DateTime.Now
                };

                db.Employees.Add(employee);
                db.SaveChanges();
            }

            MessageBox.Show("Регистрация успешна!", "Готово",
                MessageBoxButton.OK, MessageBoxImage.Information);

            var login = new LoginWindow();
            login.Show();
            Close();
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            var login = new LoginWindow();
            login.Show();
            Close();
        }
    }
}
