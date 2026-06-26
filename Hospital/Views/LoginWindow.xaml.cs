using Hospital.Data;
using Hospital.Models;
using Hospital.Views;
using System.Windows;

namespace Hospital.Views
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            using (var db = new AppDbContext())
            {
                var user = db.Employees
                .FirstOrDefault(x => x.Login == LoginBox.Text &&
                         x.PasswordHash == PasswordBox.Password);

                if (user != null)
                {
                    var splash = new SplashWindow(user);
                    splash.Show();
                    this.Close();
                }
                else
                {
                    ErrorText.Text = "Неверный логин или пароль";
                }
            }
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            var reg = new RegisterWindow();
            reg.Show();
            Close();
        }
    }
}