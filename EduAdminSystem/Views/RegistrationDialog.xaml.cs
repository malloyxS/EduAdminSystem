using EduAdminSystem.Data;
using EduAdminSystem.Models;
using EduAdminSystem.Repositories;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace EduAdminSystem.Views
{
    public partial class RegistrationDialog : Window
    {
        private readonly UserRepository _userRepository;

        public RegistrationDialog()
        {
            InitializeComponent();

            var contextFactory = new AppDbContextFactory();
            _userRepository = new UserRepository(contextFactory);

            cmbRole.SelectedIndex = 0;
        }

        private async void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            btnRegister.IsEnabled = false;
            txtMessage.Visibility = Visibility.Collapsed;

            string login = txtLogin.Text.Trim();
            string password = txtPassword.Password;
            string confirmPassword = txtConfirmPassword.Password;

            if (cmbRole.SelectedItem is not ComboBoxItem selectedRole)
            {
                ShowMessage("Выберите роль пользователя");
                btnRegister.IsEnabled = true;
                return;
            }
            string role = selectedRole.Tag.ToString() ?? "Teacher";

            if (!ValidateInput(login, password, confirmPassword, out string errorMessage))
            {
                ShowMessage(errorMessage);
                btnRegister.IsEnabled = true;
                return;
            }

            try
            {
                bool loginExists = await _userRepository.LoginExistsAsync(login);
                if (loginExists)
                {
                    ShowMessage("Пользователь с таким логином уже существует");
                    btnRegister.IsEnabled = true;
                    return;
                }

                var newUser = new User
                {
                    Login = login,
                    PasswordHash = password, 
                    Role = role
                };

                bool success = await _userRepository.CreateUserAsync(newUser);

                if (success)
                {
                    MessageBox.Show("Пользователь успешно зарегистрирован!",
                        "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    this.DialogResult = true;
                    this.Close();
                }
                else
                {
                    ShowMessage("Ошибка при сохранении пользователя");
                }
            }
            catch (System.Exception ex)
            {
                ShowMessage($"Ошибка регистрации: {ex.Message}");
            }
            finally
            {
                btnRegister.IsEnabled = true;
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }

        private bool ValidateInput(string login, string password, string confirmPassword, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(login))
            {
                errorMessage = "Введите логин";
                return false;
            }

            if (login.Length < 3)
            {
                errorMessage = "Логин должен содержать не менее 3 символов";
                return false;
            }

            if (!Regex.IsMatch(login, @"^[a-zA-Z0-9_]+$"))
            {
                errorMessage = "Логин может содержать только буквы, цифры и подчеркивание";
                return false;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                errorMessage = "Введите пароль";
                return false;
            }

            if (password.Length < 6)
            {
                errorMessage = "Пароль должен содержать не менее 6 символов";
                return false;
            }

            if (password != confirmPassword)
            {
                errorMessage = "Пароли не совпадают";
                return false;
            }

            return true;
        }

        private void ShowMessage(string message)
        {
            txtMessage.Text = message;
            txtMessage.Visibility = Visibility.Visible;
        }
    }
}