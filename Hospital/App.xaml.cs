using Hospital.Data;
using Hospital.Models;
using System.Linq;
using System.Windows;
using QuestPDF.Infrastructure;

namespace Hospital
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            QuestPDF.Settings.License = LicenseType.Community;

            using (var db = new AppDbContext())
            {
                db.Database.EnsureCreated();

                if (!db.Employees.Any(x => x.Login == "admin"))
                {
                    db.Employees.Add(new Employee
                    {
                        FullName = "Администратор",
                        Login = "admin",
                        PasswordHash = "admin",
                        Position = "Администратор",
                        CreatedAt = DateTime.Now,
                        IsAdmin = true
                    });

                    db.SaveChanges();
                }
            }
        }
    }
}
