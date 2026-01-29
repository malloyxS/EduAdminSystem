using System.Windows;

namespace EduAdminSystem
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var loginView = new Views.LoginView();
            loginView.Show();
        }
    }
}