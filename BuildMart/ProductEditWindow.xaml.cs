using System;
using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;
using Microsoft.Win32;

namespace BuildMart
{
    /// <summary>
    /// Форма добавления/редактирования товара. При редактировании все поля
    /// подгружаются из базы данных; при добавлении ID не отображается и
    /// вычисляется автоматически (IDENTITY).
    /// </summary>
    public partial class ProductEditWindow : Window
    {
        private readonly Product _product;
        private string _newPhotoPath;

        /// <param name="product">Товар для редактирования или null для добавления.</param>
        public ProductEditWindow(Product product)
        {
            InitializeComponent();
            _product = product;

            CategoryComboBox.ItemsSource = Db.GetLookup("Categories", "CategoryID", "CategoryName");
            ManufacturerComboBox.ItemsSource = Db.GetLookup("Manufacturers", "ManufacturerID", "ManufacturerName");
            SupplierComboBox.ItemsSource = Db.GetLookup("Suppliers", "SupplierID", "SupplierName");
            UnitComboBox.ItemsSource = Db.GetLookup("Units", "UnitID", "UnitName");

            if (product == null)
            {
                HeaderTextBlock.Text = "Добавление товара";
                Title = "Добавление товара";
                PhotoImage.Source = LoadImage(
                    Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images", "picture.png"));
                DiscountTextBox.Text = "0";
            }
            else
            {
                HeaderTextBlock.Text = "Редактирование товара";
                Title = "Редактирование товара";
                IdTextBox.Visibility = Visibility.Visible;
                IdTextBox.Text = product.ProductID.ToString();
                ArticleTextBox.Text = product.ProductArticleNumber;
                NameTextBox.Text = product.ProductName;
                DescriptionTextBox.Text = product.ProductDescription;
                PriceTextBox.Text = product.ProductPrice.ToString("F2");
                QuantityTextBox.Text = product.ProductQuantityInStock.ToString();
                DiscountTextBox.Text = product.ProductDiscount.ToString();
                SelectById(CategoryComboBox, product.CategoryID);
                SelectById(ManufacturerComboBox, product.ManufacturerID);
                SelectById(SupplierComboBox, product.SupplierID);
                SelectById(UnitComboBox, product.UnitID);
                PhotoImage.Source = LoadImage(product.PhotoPath);
            }
        }

        private static void SelectById(System.Windows.Controls.ComboBox box, int id)
        {
            foreach (LookupItem item in box.Items)
                if (item.ID == id) { box.SelectedItem = item; return; }
            if (box.Items.Count > 0) box.SelectedIndex = 0;
        }

        private static BitmapImage LoadImage(string path)
        {
            var bmp = new BitmapImage();
            bmp.BeginInit();
            bmp.CacheOption = BitmapCacheOption.OnLoad;
            bmp.UriSource = new Uri(path);
            bmp.EndInit();
            return bmp;
        }

        /// <summary>
        /// Выбор изображения товара: размер ограничен 300х200 пикселями,
        /// файл сохраняется в папку с приложением, в БД пишется путь,
        /// старое фото при замене удаляется.
        /// </summary>
        private void SelectPhotoButton_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog
            {
                Filter = "Изображения|*.png;*.jpg;*.jpeg;*.bmp"
            };
            if (dlg.ShowDialog() != true) return;

            var bmp = new BitmapImage(new Uri(dlg.FileName));
            if (bmp.PixelWidth > 300 || bmp.PixelHeight > 200)
            {
                MessageBox.Show(
                    $"Размер изображения {bmp.PixelWidth}х{bmp.PixelHeight} " +
                    "превышает допустимый 300х200 пикселей. " +
                    "Выберите изображение меньшего размера.",
                    "Ошибка загрузки изображения",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Удаляем старое фото при замене (кроме заглушки)
            if (_product != null && !string.IsNullOrWhiteSpace(_product.ProductPhoto))
            {
                var oldPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                                           "images", _product.ProductPhoto);
                try { if (File.Exists(oldPath)) File.Delete(oldPath); }
                catch { /* файл может быть занят — не критично */ }
            }

            var fileName = Guid.NewGuid().ToString("N").Substring(0, 8) +
                           Path.GetExtension(dlg.FileName);
            var dest = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                                    "images", fileName);
            File.Copy(dlg.FileName, dest, true);
            _newPhotoPath = fileName;
            PhotoImage.Source = LoadImage(dest);
        }

        /// <summary>Проверяет введённые данные и сохраняет товар в БД.</summary>
        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ArticleTextBox.Text) ||
                string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                MessageBox.Show("Заполните артикул и наименование товара.",
                                "Проверка данных",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!decimal.TryParse(PriceTextBox.Text.Replace('.', ','),
                                  out decimal price) || price < 0)
            {
                MessageBox.Show("Цена должна быть неотрицательным числом, " +
                                "допускаются сотые части (например, 1000,50).",
                                "Проверка данных",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!int.TryParse(QuantityTextBox.Text, out int qty) || qty < 0)
            {
                MessageBox.Show("Количество на складе должно быть " +
                                "неотрицательным целым числом.",
                                "Проверка данных",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!int.TryParse(DiscountTextBox.Text, out int disc) ||
                disc < 0 || disc > 100)
            {
                MessageBox.Show("Скидка должна быть целым числом от 0 до 100.",
                                "Проверка данных",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (CategoryComboBox.SelectedItem == null ||
                ManufacturerComboBox.SelectedItem == null ||
                SupplierComboBox.SelectedItem == null ||
                UnitComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите категорию, производителя, " +
                                "поставщика и единицу измерения.",
                                "Проверка данных",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var p = _product ?? new Product();
            p.ProductArticleNumber = ArticleTextBox.Text.Trim();
            p.ProductName = NameTextBox.Text.Trim();
            p.CategoryID = ((LookupItem)CategoryComboBox.SelectedItem).ID;
            p.ProductDescription = DescriptionTextBox.Text.Trim();
            p.ManufacturerID = ((LookupItem)ManufacturerComboBox.SelectedItem).ID;
            p.SupplierID = ((LookupItem)SupplierComboBox.SelectedItem).ID;
            p.ProductPrice = price;
            p.UnitID = ((LookupItem)UnitComboBox.SelectedItem).ID;
            p.ProductQuantityInStock = qty;
            p.ProductDiscount = disc;
            if (_newPhotoPath != null) p.ProductPhoto = _newPhotoPath;

            try
            {
                if (_product == null) Db.InsertProduct(p);
                else Db.UpdateProduct(p);
                MessageBox.Show("Данные товара успешно сохранены.",
                                "Сохранение",
                                MessageBoxButton.OK, MessageBoxImage.Information);
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сохранить товар:\n" + ex.Message,
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>Возврат к списку товаров без сохранения.</summary>
        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
