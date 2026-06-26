using System.Threading.Tasks;
using System.Windows;
using Hospital.Models;

namespace Hospital.Views
{
    public partial class SplashWindow : Window
    {
        private Employee _user;

        public SplashWindow(Employee user)
        {
            InitializeComponent();
            _user = user;

            Loaded += SplashWindow_Loaded;
        }

        private async void SplashWindow_Loaded(object sender, RoutedEventArgs e)
        {
            await Task.Delay(2500);

            var main = new MainWindow(_user);
            main.Show();

            this.Close();
        }
    }
}
