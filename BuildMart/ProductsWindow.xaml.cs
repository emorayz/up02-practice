using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace BuildMart
{
    /// <summary>
    /// Окно списка товаров. Состав доступных функций зависит от роли:
    /// гость и клиент — только просмотр; менеджер — поиск, сортировка,
    /// фильтрация и заказы; администратор — полный цикл операций.
    /// </summary>
    public partial class ProductsWindow : Window
    {
        private readonly User _currentUser;
        private List<Product> _allProducts;

        /// <param name="user">Авторизованный пользователь или null для гостя.</param>
        public ProductsWindow(User user)
        {
            InitializeComponent();
            _currentUser = user;

            // ФИО в правом верхнем углу для авторизованных пользователей
            UserFioTextBlock.Text = user == null ? "Гость" : user.FullName;

            bool isManager = user != null && user.RoleName == "Менеджер";
            bool isAdmin = user != null && user.RoleName == "Администратор";

            if (isManager || isAdmin)
            {
                FilterPanel.Visibility = Visibility.Visible;
                OrdersButton.Visibility = Visibility.Visible;
                SortComboBox.SelectedIndex = 0;
                DiscountFilterComboBox.SelectedIndex = 0;
            }
            if (isAdmin)
            {
                AddProductButton.Visibility = Visibility.Visible;
                DeleteProductButton.Visibility = Visibility.Visible;
            }

            LoadProducts();
        }

        /// <summary>Загружает актуальный список товаров из базы данных.</summary>
        public void LoadProducts()
        {
            try
            {
                _allProducts = Db.GetProducts();
                ApplyFilter();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить товары:\n" + ex.Message,
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Применяет поиск, фильтрацию и сортировку одновременно.
        /// Вызывается при каждом изменении элементов управления —
        /// поэтому список обновляется в реальном времени.
        /// </summary>
        private void ApplyFilter()
        {
            IEnumerable<Product> query = _allProducts;

            // Поиск по всем текстовым полям одновременно
            string text = SearchTextBox?.Text?.Trim() ?? "";
            if (text.Length > 0)
            {
                query = query.Where(p =>
                    (p.ProductName ?? "").IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (p.ProductDescription ?? "").IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (p.CategoryName ?? "").IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (p.ManufacturerName ?? "").IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (p.SupplierName ?? "").IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (p.ProductArticleNumber ?? "").IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0);
            }

            // Фильтрация по диапазону действующей скидки
            if (DiscountFilterComboBox != null)
            {
                switch (DiscountFilterComboBox.SelectedIndex)
                {
                    case 1: query = query.Where(p => p.ProductDiscount < 12); break;
                    case 2: query = query.Where(p => p.ProductDiscount >= 12 && p.ProductDiscount < 19); break;
                    case 3: query = query.Where(p => p.ProductDiscount >= 19); break;
                }
            }

            // Сортировка (сохраняется при поиске и фильтрации)
            if (SortComboBox != null)
            {
                switch (SortComboBox.SelectedIndex)
                {
                    case 1: query = query.OrderBy(p => p.ProductPrice); break;
                    case 2: query = query.OrderByDescending(p => p.ProductPrice); break;
                    case 3: query = query.OrderBy(p => p.ProductQuantityInStock); break;
                    case 4: query = query.OrderByDescending(p => p.ProductQuantityInStock); break;
                    case 5: query = query.OrderBy(p => p.ProductDiscount); break;
                    case 6: query = query.OrderByDescending(p => p.ProductDiscount); break;
                }
            }

            ProductsListBox.ItemsSource = query.ToList();
        }

        private void Filter_Changed(object sender, RoutedEventArgs e)
        {
            if (_allProducts != null) ApplyFilter();
        }

        /// <summary>Добавление товара — кнопка «Добавить товар» (администратор).</summary>
        private void AddProductButton_Click(object sender, RoutedEventArgs e)
        {
            OpenEditor(null);
        }

        /// <summary>Редактирование товара — двойной щелчок по элементу списка
        /// (администратор).</summary>
        private void ProductsListBox_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            bool isAdmin = _currentUser != null && _currentUser.RoleName == "Администратор";
            if (isAdmin && ProductsListBox.SelectedItem is Product p)
                OpenEditor(p);
        }

        /// <summary>
        /// Открывает форму добавления/редактирования. Одновременно может
        /// существовать только одно такое окно, чтобы администратор
        /// случайно не изменял несколько товаров.
        /// </summary>
        private void OpenEditor(Product product)
        {
            foreach (Window w in Application.Current.Windows)
                if (w is ProductEditWindow)
                {
                    w.Activate();
                    return;
                }
            var editor = new ProductEditWindow(product);
            editor.Closed += (s, a) => LoadProducts();
            editor.ShowDialog();
        }

        /// <summary>Удаление выбранного товара с подтверждением и проверкой
        /// присутствия в заказах.</summary>
        private void DeleteProductButton_Click(object sender, RoutedEventArgs e)
        {
            if (!(ProductsListBox.SelectedItem is Product p))
            {
                MessageBox.Show("Сначала выберите товар в списке.",
                                "Удаление товара",
                                MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var confirm = MessageBox.Show(
                $"Вы действительно хотите удалить товар «{p.ProductName}»?\n" +
                "Операция необратима.",
                "Подтверждение удаления",
                MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (confirm != MessageBoxResult.Yes) return;

            try
            {
                // Товар, который присутствует в заказе, удалить нельзя
                if (Db.ProductUsedInOrders(p.ProductID))
                {
                    MessageBox.Show(
                        $"Товар «{p.ProductName}» присутствует в заказе, " +
                        "поэтому его нельзя удалить.",
                        "Удаление невозможно",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                Db.DeleteProduct(p.ProductID);
                LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось удалить товар:\n" + ex.Message,
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>Переход к списку заказов (менеджер, администратор).</summary>
        private void OrdersButton_Click(object sender, RoutedEventArgs e)
        {
            new OrdersWindow(_currentUser).Show();
            Close();
        }

        /// <summary>Выход на главный экран — окно входа.</summary>
        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            new LoginWindow().Show();
            Close();
        }
    }
}
