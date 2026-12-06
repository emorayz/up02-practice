using System;
using System.Windows;

namespace BuildMart
{
    /// <summary>
    /// Окно входа — первое, что видит пользователь при запуске приложения.
    /// </summary>
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Проверяет логин и пароль по базе данных и открывает
        /// окно, соответствующее роли пользователя.
        /// </summary>
        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var user = Db.AuthenticateUser(LoginTextBox.Text.Trim(),
                                               PasswordBox.Password);
                if (user == null)
                {
                    MessageBox.Show(
                        "Пользователь с таким логином и паролем не найден. " +
                        "Проверьте правильность ввода и повторите попытку.",
                        "Ошибка авторизации",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                new ProductsWindow(user).Show();
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось подключиться к базе данных:\n" + ex.Message,
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>Переход к просмотру товаров в роли гостя (без фильтрации,
        /// сортировки и поиска).</summary>
        private void GuestButton_Click(object sender, RoutedEventArgs e)
        {
            new ProductsWindow(null).Show();
            Close();
        }
    }
}
