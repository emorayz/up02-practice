using System;
using System.Windows;
using System.Windows.Input;

namespace BuildMart
{
    /// <summary>
    /// Окно списка заказов для менеджера и администратора.
    /// Добавление, редактирование и удаление доступны только администратору.
    /// </summary>
    public partial class OrdersWindow : Window
    {
        private readonly User _currentUser;
        private readonly bool _isAdmin;

        public OrdersWindow(User user)
        {
            InitializeComponent();
            _currentUser = user;
            _isAdmin = user != null && user.RoleName == "Администратор";
            UserFioTextBlock.Text = user == null ? "Гость" : user.FullName;
            if (_isAdmin)
            {
                AddOrderButton.Visibility = Visibility.Visible;
                DeleteOrderButton.Visibility = Visibility.Visible;
            }
            LoadOrders();
        }

        /// <summary>Загружает актуальный список заказов из базы данных.</summary>
        public void LoadOrders()
        {
            try
            {
                OrdersListBox.ItemsSource = Db.GetOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить заказы:\n" + ex.Message,
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AddOrderButton_Click(object sender, RoutedEventArgs e)
        {
            var editor = new OrderEditWindow(null);
            editor.Closed += (s, a) => LoadOrders();
            editor.ShowDialog();
        }

        private void OrdersListBox_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (_isAdmin && OrdersListBox.SelectedItem is OrderInfo o)
            {
                var editor = new OrderEditWindow(o);
                editor.Closed += (s, a) => LoadOrders();
                editor.ShowDialog();
            }
        }

        /// <summary>Удаление выбранного заказа с подтверждением.</summary>
        private void DeleteOrderButton_Click(object sender, RoutedEventArgs e)
        {
            if (!(OrdersListBox.SelectedItem is OrderInfo o))
            {
                MessageBox.Show("Сначала выберите заказ в списке.",
                                "Удаление заказа",
                                MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            var confirm = MessageBox.Show(
                $"Удалить заказ №{o.OrderID}? Операция необратима.",
                "Подтверждение удаления",
                MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (confirm != MessageBoxResult.Yes) return;
            try
            {
                Db.DeleteOrder(o.OrderID);
                LoadOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось удалить заказ:\n" + ex.Message,
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>Возврат к списку товаров.</summary>
        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            new ProductsWindow(_currentUser).Show();
            Close();
        }
    }
}
