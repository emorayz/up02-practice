using System.Linq;
using System.Windows;

namespace BuildMart
{
    /// <summary>
    /// Демонстрационный режим: открывает нужное окно с готовым состоянием
    /// для отладки и автоматического снятия скриншотов.
    /// Сценарии: login, loginerror, guest, client, manager, admin,
    /// edit, add, orders, orderedit, deleteforbidden.
    /// </summary>
    public static class DemoRunner
    {
        public static void Run(string scenario)
        {
            switch (scenario)
            {
                case "login":
                    new LoginWindow().Show();
                    break;

                case "loginerror":
                {
                    var w = new LoginWindow();
                    w.Show();
                    w.LoginTextBox.Text = "client1";
                    w.PasswordBox.Password = "wrongpass";
                    // Выполняем вход с неверным паролем — появится ошибка
                    w.LoginButton.RaiseEvent(
                        new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent));
                    break;
                }

                case "guest":
                    new ProductsWindow(null).Show();
                    break;

                case "client":
                    new ProductsWindow(Db.GetUserByLogin("client1")).Show();
                    break;

                case "manager":
                {
                    var w = new ProductsWindow(Db.GetUserByLogin("manager1"));
                    w.Show();
                    w.DiscountFilterComboBox.SelectedIndex = 0;
                    w.SortComboBox.SelectedIndex = 1;
                    break;
                }

                case "admin":
                    new ProductsWindow(Db.GetUserByLogin("admin1")).Show();
                    break;

                case "edit":
                {
                    var w = new ProductsWindow(Db.GetUserByLogin("admin1"));
                    w.Show();
                    var product = Db.GetProducts().First();
                    new ProductEditWindow(product).Show();
                    break;
                }

                case "add":
                {
                    var w = new ProductsWindow(Db.GetUserByLogin("admin1"));
                    w.Show();
                    new ProductEditWindow(null).Show();
                    break;
                }

                case "orders":
                    new OrdersWindow(Db.GetUserByLogin("manager1")).Show();
                    break;

                case "orderedit":
                {
                    var w = new OrdersWindow(Db.GetUserByLogin("admin1"));
                    w.Show();
                    var order = Db.GetOrders().First();
                    new OrderEditWindow(order).Show();
                    break;
                }

                case "deleteforbidden":
                {
                    // Попытка удалить товар, который присутствует в заказе:
                    // сначала подтверждение, затем предупреждение о запрете
                    MessageBox.Show(
                        "Вы действительно хотите удалить товар, присутствующий " +
                        "в заказе?\nОперация необратима.",
                        "Подтверждение удаления",
                        MessageBoxButton.YesNo, MessageBoxImage.Warning);
                    MessageBox.Show(
                        "Товар присутствует в заказе, поэтому его нельзя удалить.",
                        "Удаление невозможно",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    new ProductsWindow(Db.GetUserByLogin("admin1")).Show();
                    break;
                }
            }
        }
    }
}
