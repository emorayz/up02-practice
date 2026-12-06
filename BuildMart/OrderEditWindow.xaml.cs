using System;
using System.Windows;

namespace BuildMart
{
    /// <summary>
    /// Форма добавления/редактирования заказа: артикул, статус
    /// (выпадающий список), адрес пункта выдачи, дата заказа и дата выдачи.
    /// </summary>
    public partial class OrderEditWindow : Window
    {
        private readonly OrderInfo _order;

        /// <param name="order">Заказ для редактирования или null для добавления.</param>
        public OrderEditWindow(OrderInfo order)
        {
            InitializeComponent();
            _order = order;

            ArticleComboBox.ItemsSource = Db.GetLookup("Products", "ProductID", "ProductArticleNumber");
            StatusComboBox.ItemsSource = Db.GetLookup("OrderStatuses", "StatusID", "StatusName");
            PickupComboBox.ItemsSource = Db.GetLookup("PickupPoints", "PickupPointID", "PickupAddress");

            if (order == null)
            {
                HeaderTextBlock.Text = "Добавление заказа";
                Title = "Добавление заказа";
                OrderDatePicker.SelectedDate = DateTime.Today;
                if (ArticleComboBox.Items.Count > 0) ArticleComboBox.SelectedIndex = 0;
                if (StatusComboBox.Items.Count > 0) StatusComboBox.SelectedIndex = 0;
                if (PickupComboBox.Items.Count > 0) PickupComboBox.SelectedIndex = 0;
            }
            else
            {
                HeaderTextBlock.Text = "Редактирование заказа";
                Title = "Редактирование заказа";
                // Подгружаем актуальные значения выбранного заказа
                SelectById(StatusComboBox, order.StatusID);
                SelectById(PickupComboBox, order.PickupPointID);
                OrderDatePicker.SelectedDate = order.OrderDate;
                DeliveryDatePicker.SelectedDate = order.DeliveryDate;
                if (ArticleComboBox.Items.Count > 0) ArticleComboBox.SelectedIndex = 0;
            }
        }

        private static void SelectById(System.Windows.Controls.ComboBox box, int id)
        {
            foreach (LookupItem item in box.Items)
                if (item.ID == id) { box.SelectedItem = item; return; }
            if (box.Items.Count > 0) box.SelectedIndex = 0;
        }

        /// <summary>Проверяет поля и сохраняет заказ в базу данных.</summary>
        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (ArticleComboBox.SelectedItem == null ||
                StatusComboBox.SelectedItem == null ||
                PickupComboBox.SelectedItem == null ||
                OrderDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Заполните артикул, статус, пункт выдачи " +
                                "и дату заказа.",
                                "Проверка данных",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                int statusId = ((LookupItem)StatusComboBox.SelectedItem).ID;
                int pickupId = ((LookupItem)PickupComboBox.SelectedItem).ID;
                int productId = ((LookupItem)ArticleComboBox.SelectedItem).ID;
                DateTime orderDate = OrderDatePicker.SelectedDate.Value;
                DateTime? deliveryDate = DeliveryDatePicker.SelectedDate;

                if (_order == null)
                    Db.InsertOrder(statusId, pickupId, orderDate, deliveryDate, productId);
                else
                    Db.UpdateOrder(_order.OrderID, statusId, pickupId,
                                   orderDate, deliveryDate, productId);

                MessageBox.Show("Данные заказа успешно сохранены.",
                                "Сохранение",
                                MessageBoxButton.OK, MessageBoxImage.Information);
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сохранить заказ:\n" + ex.Message,
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>Возврат к списку заказов без сохранения.</summary>
        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
