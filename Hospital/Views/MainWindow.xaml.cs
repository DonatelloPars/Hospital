using Hospital.Data;
using Hospital.Models;
using Hospital.Views;
using System.Windows;
using System.Diagnostics;

namespace Hospital
{
    public partial class MainWindow : Window
    {
        private Employee _currentEmployee;
        public MainWindow(Employee user)
        {
            InitializeComponent();
            _currentEmployee = user;

            LoadTests();

            if (_currentEmployee.IsAdmin)
                AdminPanelButton.Visibility = Visibility.Visible;
        }

        private void OpenWebsite_Click(object sender, RoutedEventArgs e)
        {
            string url = "https://gbuzsevcrb.ru/";

            Process.Start(new ProcessStartInfo
            {
                FileName = url,
                UseShellExecute = true
            });
        }

        private void AdminPanel_Click(object sender, RoutedEventArgs e)
        {
            var admin = new AdminWindow();
            admin.ShowDialog();

            LoadTests();
        }

        private void Author_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "Разработчик:\nКривдин Максим Григорьевич",
                "Автор",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private void LoadTests()
        {
            using (var db = new AppDbContext())
            {
                TestsList.ItemsSource = db.Tests.ToList();
                TestsList.DisplayMemberPath = "Title";
            }
        }

        private void StartSelectedTest_Click(object sender, RoutedEventArgs e)
        {
            if (TestsList.SelectedItem == null)
            {
                MessageBox.Show("Выберите тест");
                return;
            }

            var selectedTest = (Test)TestsList.SelectedItem;

            var testWindow = new TestWindow(
                selectedTest.Id,
                _currentEmployee.Id
            );

            testWindow.ShowDialog();
        }

        private void Profile_Click(object sender, RoutedEventArgs e)
        {
            var profile = new ProfileWindow(_currentEmployee);
            profile.ShowDialog();
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}