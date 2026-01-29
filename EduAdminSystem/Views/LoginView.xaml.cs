using EduAdminSystem.Data;
using EduAdminSystem.Repositories;
using EduAdminSystem.Services;
using EduAdminSystem.Models;
using System.Windows;
using System.Threading.Tasks;

namespace EduAdminSystem.Views
{
    public partial class LoginView : Window
    {
        private readonly AuthService _authService;

        public LoginView()
        {
            InitializeComponent();

            // Создаем фабрику и зависимости
            var contextFactory = new AppDbContextFactory();
            var userRepository = new UserRepository(contextFactory);
            _authService = new AuthService(userRepository);
        }

        private async void Login_Click(object sender, RoutedEventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = pbPassword.Password;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            LoginBtn.IsEnabled = false;
            txtLogin.IsEnabled = false;
            pbPassword.IsEnabled = false;

            try
            {
                var user = await _authService.LoginAsync(login, password);

                if (user == null)
                {
                    MessageBox.Show("Неверный логин или пароль", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                CurrentUser.User = user;

                var mainWindow = new MainWindow();
                mainWindow.Show();
                this.Close();
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Ошибка при входе: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                LoginBtn.IsEnabled = true;
                txtLogin.IsEnabled = true;
                pbPassword.IsEnabled = true;
            }
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new RegistrationDialog();
            if (dialog.ShowDialog() == true)
            {
                MessageBox.Show("Регистрация успешна! Теперь вы можете войти с новыми данными.",
                    "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}