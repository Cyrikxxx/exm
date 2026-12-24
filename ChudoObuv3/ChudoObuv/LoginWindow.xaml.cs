using System;
using System.Linq;
using System.Windows;

namespace ChudoObuv
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
            LoginTextBox.Focus();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginTextBox.Text.Trim();
            if (login == "")
            {
                MessageBox.Show("Введите логин.\nЛогин указан в списке пользователей, например: asidorova.",
                                "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                User user = AppData.Db.Users.FirstOrDefault(u => u.Login == login);
                if (user == null)
                {
                    MessageBox.Show("Пользователь с логином «" + login + "» не найден.\n" +
                                    "Проверьте написание и раскладку клавиатуры (логин набирается латиницей) или войдите как гость.",
                                    "Ошибка входа", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                OpenCatalog(user);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось подключиться к базе данных.\nПроверьте, что SQL Server запущен, и повторите вход.\n\n" + ex.Message,
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void GuestButton_Click(object sender, RoutedEventArgs e)
        {
            OpenCatalog(null);
        }

        private void OpenCatalog(User user)
        {
            AppData.CurrentUser = user;
            AppData.Cart.Clear();
            MainWindow catalogWindow = new MainWindow();
            catalogWindow.Show();
            Close();
        }
    }
}
