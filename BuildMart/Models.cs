using System;

namespace BuildMart
{
    /// <summary>Пользователь системы (клиент, менеджер, администратор).</summary>
    public class User
    {
        public int UserID { get; set; }
        public string UserSurname { get; set; }
        public string UserName { get; set; }
        public string UserPatronymic { get; set; }
        public string UserLogin { get; set; }
        public string RoleName { get; set; }

        /// <summary>ФИО для отображения в правом верхнем углу интерфейса.</summary>
        public string FullName =>
            (UserSurname + " " + UserName + " " + (UserPatronymic ?? "")).Trim();
    }

    /// <summary>Товар со всеми сведениями из базы данных.</summary>
    public class Product
    {
        public int ProductID { get; set; }
        public string ProductArticleNumber { get; set; }
        public string ProductName { get; set; }
        public int CategoryID { get; set; }
        public string CategoryName { get; set; }
        public string ProductDescription { get; set; }
        public int ManufacturerID { get; set; }
        public string ManufacturerName { get; set; }
        public int SupplierID { get; set; }
        public string SupplierName { get; set; }
        public decimal ProductPrice { get; set; }
        public int UnitID { get; set; }
        public string UnitName { get; set; }
        public int ProductQuantityInStock { get; set; }
        public int ProductDiscount { get; set; }
        public string ProductPhoto { get; set; }

        /// <summary>Итоговая цена с учётом действующей скидки.</summary>
        public decimal FinalPrice =>
            Math.Round(ProductPrice * (100 - ProductDiscount) / 100m, 2);

        /// <summary>Скидка больше 15% — строка подсвечивается цветом #483D8B.</summary>
        public bool HasBigDiscount => ProductDiscount > 15;

        /// <summary>Цена снижена — основная цена перечёркивается.</summary>
        public bool HasDiscount => ProductDiscount > 0;

        /// <summary>Товара нет на складе — строка выделяется серым.</summary>
        public bool IsOutOfStock => ProductQuantityInStock == 0;

        /// <summary>Полный путь к фото или к заглушке picture.png.</summary>
        public string PhotoPath
        {
            get
            {
                var dir = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images");
                var full = string.IsNullOrWhiteSpace(ProductPhoto)
                    ? "" : System.IO.Path.Combine(dir, ProductPhoto);
                return System.IO.File.Exists(full)
                    ? full : System.IO.Path.Combine(dir, "picture.png");
            }
        }
    }

    /// <summary>Заказ для списка заказов (макет модуля 4).</summary>
    public class OrderInfo
    {
        public int OrderID { get; set; }
        public string StatusName { get; set; }
        public int StatusID { get; set; }
        public string PickupAddress { get; set; }
        public int PickupPointID { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public string Articles { get; set; }

        public string DeliveryDateText =>
            DeliveryDate.HasValue ? DeliveryDate.Value.ToString("dd.MM.yyyy") : "—";
    }

    /// <summary>Элемент справочника (категория, производитель и т.д.).</summary>
    public class LookupItem
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public override string ToString() => Name;
    }
}
