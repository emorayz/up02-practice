using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;

namespace BuildMart
{
    /// <summary>
    /// Класс доступа к базе данных. Все запросы параметризованы,
    /// что защищает приложение от SQL-инъекций.
    /// </summary>
    public static class Db
    {
        private static SqlConnection Open()
        {
            var con = new SqlConnection(Config.ConnectionString);
            con.Open();
            return con;
        }

        /// <summary>
        /// Авторизация пользователя по логину и паролю из базы данных.
        /// </summary>
        /// <param name="login">Логин пользователя</param>
        /// <param name="password">Пароль пользователя</param>
        /// <returns>Объект пользователя при успехе, иначе null</returns>
        public static User AuthenticateUser(string login, string password)
        {
            using (var con = Open())
            using (var cmd = con.CreateCommand())
            {
                cmd.CommandText =
                    @"SELECT u.UserID, u.UserSurname, u.UserName, u.UserPatronymic,
                             u.UserLogin, r.RoleName
                      FROM Users u JOIN Roles r ON r.RoleID = u.RoleID
                      WHERE u.UserLogin = @login AND u.UserPassword = @password";
                cmd.Parameters.AddWithValue("@login", login);
                cmd.Parameters.AddWithValue("@password", password);
                using (var rd = cmd.ExecuteReader())
                {
                    if (!rd.Read()) return null;
                    return new User
                    {
                        UserID = rd.GetInt32(0),
                        UserSurname = rd.GetString(1),
                        UserName = rd.GetString(2),
                        UserPatronymic = rd.IsDBNull(3) ? "" : rd.GetString(3),
                        UserLogin = rd.GetString(4),
                        RoleName = rd.GetString(5)
                    };
                }
            }
        }

        /// <summary>Получает пользователя по логину (демонстрационный режим).</summary>
        public static User GetUserByLogin(string login)
        {
            using (var con = Open())
            using (var cmd = con.CreateCommand())
            {
                cmd.CommandText =
                    @"SELECT u.UserID, u.UserSurname, u.UserName, u.UserPatronymic,
                             u.UserLogin, r.RoleName
                      FROM Users u JOIN Roles r ON r.RoleID = u.RoleID
                      WHERE u.UserLogin = @login";
                cmd.Parameters.AddWithValue("@login", login);
                using (var rd = cmd.ExecuteReader())
                {
                    if (!rd.Read()) return null;
                    return new User
                    {
                        UserID = rd.GetInt32(0),
                        UserSurname = rd.GetString(1),
                        UserName = rd.GetString(2),
                        UserPatronymic = rd.IsDBNull(3) ? "" : rd.GetString(3),
                        UserLogin = rd.GetString(4),
                        RoleName = rd.GetString(5)
                    };
                }
            }
        }

        /// <summary>Список товаров со сведениями из связанных справочников.</summary>
        public static List<Product> GetProducts()
        {
            var list = new List<Product>();
            using (var con = Open())
            using (var cmd = con.CreateCommand())
            {
                cmd.CommandText =
                    @"SELECT p.ProductID, p.ProductArticleNumber, p.ProductName,
                             p.CategoryID, c.CategoryName, p.ProductDescription,
                             p.ManufacturerID, m.ManufacturerName,
                             p.SupplierID, s.SupplierName, p.ProductPrice,
                             p.UnitID, un.UnitName, p.ProductQuantityInStock,
                             p.ProductDiscount, p.ProductPhoto
                      FROM Products p
                      JOIN Categories c    ON c.CategoryID = p.CategoryID
                      JOIN Manufacturers m ON m.ManufacturerID = p.ManufacturerID
                      JOIN Suppliers s     ON s.SupplierID = p.SupplierID
                      JOIN Units un        ON un.UnitID = p.UnitID
                      ORDER BY p.ProductID";
                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        list.Add(new Product
                        {
                            ProductID = rd.GetInt32(0),
                            ProductArticleNumber = rd.GetString(1),
                            ProductName = rd.GetString(2),
                            CategoryID = rd.GetInt32(3),
                            CategoryName = rd.GetString(4),
                            ProductDescription = rd.IsDBNull(5) ? "" : rd.GetString(5),
                            ManufacturerID = rd.GetInt32(6),
                            ManufacturerName = rd.GetString(7),
                            SupplierID = rd.GetInt32(8),
                            SupplierName = rd.GetString(9),
                            ProductPrice = rd.GetDecimal(10),
                            UnitID = rd.GetInt32(11),
                            UnitName = rd.GetString(12),
                            ProductQuantityInStock = rd.GetInt32(13),
                            ProductDiscount = rd.GetInt32(14),
                            ProductPhoto = rd.IsDBNull(15) ? "" : rd.GetString(15)
                        });
                    }
                }
            }
            return list;
        }

        /// <summary>Читает справочник в список элементов для ComboBox.</summary>
        public static List<LookupItem> GetLookup(string table, string idCol, string nameCol)
        {
            // Имена таблиц/колонок передаются только из кода приложения,
            // поэтому интерполяция здесь безопасна
            var list = new List<LookupItem>();
            using (var con = Open())
            using (var cmd = con.CreateCommand())
            {
                cmd.CommandText =
                    $"SELECT {idCol}, {nameCol} FROM {table} ORDER BY {nameCol}";
                using (var rd = cmd.ExecuteReader())
                    while (rd.Read())
                        list.Add(new LookupItem { ID = rd.GetInt32(0), Name = rd.GetString(1) });
            }
            return list;
        }

        /// <summary>Список заказов с артикулами товаров (для макета модуля 4).</summary>
        public static List<OrderInfo> GetOrders()
        {
            var list = new List<OrderInfo>();
            using (var con = Open())
            using (var cmd = con.CreateCommand())
            {
                cmd.CommandText =
                    @"SELECT o.OrderID, o.StatusID, st.StatusName,
                             o.PickupPointID, pp.PickupAddress,
                             o.OrderDate, o.DeliveryDate,
                             ISNULL((SELECT STRING_AGG(p.ProductArticleNumber, ', ')
                                     FROM OrderProduct op
                                     JOIN Products p ON p.ProductID = op.ProductID
                                     WHERE op.OrderID = o.OrderID), '') AS Articles
                      FROM Orders o
                      JOIN OrderStatuses st ON st.StatusID = o.StatusID
                      JOIN PickupPoints pp  ON pp.PickupPointID = o.PickupPointID
                      ORDER BY o.OrderID";
                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        list.Add(new OrderInfo
                        {
                            OrderID = rd.GetInt32(0),
                            StatusID = rd.GetInt32(1),
                            StatusName = rd.GetString(2),
                            PickupPointID = rd.GetInt32(3),
                            PickupAddress = rd.GetString(4),
                            OrderDate = rd.GetDateTime(5),
                            DeliveryDate = rd.IsDBNull(6) ? (DateTime?)null : rd.GetDateTime(6),
                            Articles = rd.GetString(7)
                        });
                    }
                }
            }
            return list;
        }

        /// <summary>Проверяет, присутствует ли товар хотя бы в одном заказе.</summary>
        public static bool ProductUsedInOrders(int productId)
        {
            using (var con = Open())
            using (var cmd = con.CreateCommand())
            {
                cmd.CommandText =
                    "SELECT COUNT(*) FROM OrderProduct WHERE ProductID = @id";
                cmd.Parameters.AddWithValue("@id", productId);
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        /// <summary>Добавляет новый товар в базу данных.</summary>
        public static void InsertProduct(Product p)
        {
            using (var con = Open())
            using (var cmd = con.CreateCommand())
            {
                cmd.CommandText =
                    @"INSERT INTO Products (ProductArticleNumber, ProductName,
                          CategoryID, ProductDescription, ManufacturerID,
                          SupplierID, ProductPrice, UnitID,
                          ProductQuantityInStock, ProductDiscount, ProductPhoto)
                      VALUES (@art, @name, @cat, @descr, @man, @sup,
                              @price, @unit, @qty, @disc, @photo)";
                FillProductParams(cmd, p);
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>Сохраняет изменения существующего товара.</summary>
        public static void UpdateProduct(Product p)
        {
            using (var con = Open())
            using (var cmd = con.CreateCommand())
            {
                cmd.CommandText =
                    @"UPDATE Products SET ProductArticleNumber=@art,
                          ProductName=@name, CategoryID=@cat,
                          ProductDescription=@descr, ManufacturerID=@man,
                          SupplierID=@sup, ProductPrice=@price, UnitID=@unit,
                          ProductQuantityInStock=@qty, ProductDiscount=@disc,
                          ProductPhoto=@photo
                      WHERE ProductID=@id";
                FillProductParams(cmd, p);
                cmd.Parameters.AddWithValue("@id", p.ProductID);
                cmd.ExecuteNonQuery();
            }
        }

        private static void FillProductParams(SqlCommand cmd, Product p)
        {
            cmd.Parameters.AddWithValue("@art", p.ProductArticleNumber);
            cmd.Parameters.AddWithValue("@name", p.ProductName);
            cmd.Parameters.AddWithValue("@cat", p.CategoryID);
            cmd.Parameters.AddWithValue("@descr", p.ProductDescription ?? "");
            cmd.Parameters.AddWithValue("@man", p.ManufacturerID);
            cmd.Parameters.AddWithValue("@sup", p.SupplierID);
            cmd.Parameters.AddWithValue("@price", p.ProductPrice);
            cmd.Parameters.AddWithValue("@unit", p.UnitID);
            cmd.Parameters.AddWithValue("@qty", p.ProductQuantityInStock);
            cmd.Parameters.AddWithValue("@disc", p.ProductDiscount);
            cmd.Parameters.AddWithValue("@photo",
                string.IsNullOrWhiteSpace(p.ProductPhoto) ? (object)DBNull.Value : p.ProductPhoto);
        }

        /// <summary>Удаляет товар из базы данных.</summary>
        public static void DeleteProduct(int productId)
        {
            using (var con = Open())
            using (var cmd = con.CreateCommand())
            {
                cmd.CommandText = "DELETE FROM Products WHERE ProductID = @id";
                cmd.Parameters.AddWithValue("@id", productId);
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>Добавляет заказ (состав — один товар с артикулом).</summary>
        public static void InsertOrder(int statusId, int pickupPointId,
                                       DateTime orderDate, DateTime? deliveryDate,
                                       int productId)
        {
            using (var con = Open())
            using (var cmd = con.CreateCommand())
            {
                cmd.CommandText =
                    @"INSERT INTO Orders (StatusID, PickupPointID, ClientID,
                                          OrderDate, DeliveryDate)
                      VALUES (@st, @pp, NULL, @od, @dd);
                      SELECT SCOPE_IDENTITY();";
                cmd.Parameters.AddWithValue("@st", statusId);
                cmd.Parameters.AddWithValue("@pp", pickupPointId);
                cmd.Parameters.AddWithValue("@od", orderDate);
                cmd.Parameters.AddWithValue("@dd",
                    deliveryDate.HasValue ? (object)deliveryDate.Value : DBNull.Value);
                int orderId = Convert.ToInt32(decimal.Parse(
                    cmd.ExecuteScalar().ToString()));

                cmd.Parameters.Clear();
                cmd.CommandText =
                    @"INSERT INTO OrderProduct (OrderID, ProductID, Quantity)
                      VALUES (@o, @p, 1)";
                cmd.Parameters.AddWithValue("@o", orderId);
                cmd.Parameters.AddWithValue("@p", productId);
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>Сохраняет изменения заказа и его первую позицию.</summary>
        public static void UpdateOrder(int orderId, int statusId, int pickupPointId,
                                       DateTime orderDate, DateTime? deliveryDate,
                                       int productId)
        {
            using (var con = Open())
            using (var cmd = con.CreateCommand())
            {
                cmd.CommandText =
                    @"UPDATE Orders SET StatusID=@st, PickupPointID=@pp,
                          OrderDate=@od, DeliveryDate=@dd
                      WHERE OrderID=@id;
                      UPDATE OrderProduct SET ProductID=@p
                      WHERE OrderProductID = (SELECT TOP 1 OrderProductID
                                              FROM OrderProduct WHERE OrderID=@id);";
                cmd.Parameters.AddWithValue("@st", statusId);
                cmd.Parameters.AddWithValue("@pp", pickupPointId);
                cmd.Parameters.AddWithValue("@od", orderDate);
                cmd.Parameters.AddWithValue("@dd",
                    deliveryDate.HasValue ? (object)deliveryDate.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@id", orderId);
                cmd.Parameters.AddWithValue("@p", productId);
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>Удаляет заказ вместе с его составом.</summary>
        public static void DeleteOrder(int orderId)
        {
            using (var con = Open())
            using (var cmd = con.CreateCommand())
            {
                cmd.CommandText =
                    @"DELETE FROM OrderProduct WHERE OrderID=@id;
                      DELETE FROM Orders WHERE OrderID=@id;";
                cmd.Parameters.AddWithValue("@id", orderId);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
