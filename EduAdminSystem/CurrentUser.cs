#nullable disable
using EduAdminSystem.Models;

namespace EduAdminSystem
{
    public static class CurrentUser
    {
        private static User _user = new User
        {
            Id = 0,
            Login = "Гость",
            PasswordHash = "",
            Role = "Guest"
        };

        public static User User
        {
            get { return _user; }
            set
            {
                if (value != null)
                    _user = value;
            }
        }

        public static bool IsAuthenticated
        {
            get { return User != null && User.Role != "Guest"; }
        }

        public static bool IsAdmin
        {
            get { return IsAuthenticated && User.Role == "Admin"; }
        }

        public static bool IsDirector
        {
            get { return IsAuthenticated && User.Role == "Director"; }
        }

        public static bool IsTeacher
        {
            get { return IsAuthenticated && User.Role == "Teacher"; }
        }

        public static void Initialize(User user)
        {
            if (user != null)
            {
                User = user;
            }
        }

        public static void Logout()
        {
            _user = new User
            {
                Id = 0,
                Login = "Гость",
                PasswordHash = "",
                Role = "Guest"
            };
        }

        public static string GetWelcomeMessage()
        {
            if (IsAuthenticated)
            {
                return $"Добро пожаловать, {User.Login}! ({User.Role})";
            }
            return "Добро пожаловать! Пожалуйста, войдите в систему.";
        }
    }
}