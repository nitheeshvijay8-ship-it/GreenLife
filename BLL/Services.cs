using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using MySqlConnector;
using GreenLife.Models;
using GreenLife.DAL;

namespace GreenLife.BLL
{
    public class AuthService
    {
        public Admin AdminLogin(string username, string password)
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();
                var cmd = new MySqlCommand("SELECT * FROM Admin WHERE Username=@u AND Password=@p", conn);
                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@p", password);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                        return new Admin { Id = reader.GetInt32("Id"), Username = reader.GetString("Username") };
                }
            }
            return null;
        }

        public Customer CustomerLogin(string identifier, string password)
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();
                var cmd = new MySqlCommand("SELECT * FROM Customer WHERE (Email=@u OR Username=@u OR Name=@u) AND Password=@p", conn);
                cmd.Parameters.AddWithValue("@u", identifier);
                cmd.Parameters.AddWithValue("@p", password);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int phoneIdx = reader.GetOrdinal("Phone");
                        int addressIdx = reader.GetOrdinal("Address");

                        return new Customer {
                            Id = reader.GetInt32("Id"),
                            Email = reader.GetString("Email"),
                            Name = reader.GetString("Name"),
                            Phone = reader.IsDBNull(phoneIdx) ? "" : reader.GetString("Phone"),
                            Address = reader.IsDBNull(addressIdx) ? "" : reader.GetString("Address"),
                            Password = reader.GetString("Password")
                        };
                    }
                }
            }
            return null;
        }

        public void RegisterCustomer(Customer customer)
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();
                var check = new MySqlCommand("SELECT COUNT(*) FROM Customer WHERE Email=@e", conn);
                check.Parameters.AddWithValue("@e", customer.Email);
                if (Convert.ToInt32(check.ExecuteScalar()) > 0)
                    throw new Exception("Email already exists.");

                var cmd = new MySqlCommand("INSERT INTO Customer (Username, Password, Name, Email, Phone, Address) VALUES (@un, @pw, @n, @em, @p, @a)", conn);
                cmd.Parameters.AddWithValue("@un", customer.Email); // Using email as username by default
                cmd.Parameters.AddWithValue("@em", customer.Email);
                cmd.Parameters.AddWithValue("@pw", customer.Password);
                cmd.Parameters.AddWithValue("@n", customer.Name);
                cmd.Parameters.AddWithValue("@p", customer.Phone);
                cmd.Parameters.AddWithValue("@a", customer.Address);
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateCustomerProfile(Customer customer)
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();
                var cmd = new MySqlCommand("UPDATE Customer SET Name=@n, Phone=@p, Address=@a, Password=@pw WHERE Id=@id", conn);
                cmd.Parameters.AddWithValue("@n", customer.Name);
                cmd.Parameters.AddWithValue("@p", customer.Phone);
                cmd.Parameters.AddWithValue("@a", customer.Address);
                cmd.Parameters.AddWithValue("@pw", customer.Password);
                cmd.Parameters.AddWithValue("@id", customer.Id);
                cmd.ExecuteNonQuery();
            }
        }

        public List<Customer> GetAllCustomers()
        {
            var list = new List<Customer>();
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();
                var cmd = new MySqlCommand("SELECT * FROM Customer", conn);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var phone = reader.GetOrdinal("Phone");
                        var address = reader.GetOrdinal("Address");

                        list.Add(new Customer {
                            Id = reader.GetInt32("Id"),
                            Email = reader.GetString("Email"),
                            Name = reader.GetString("Name"),
                            Phone = reader.IsDBNull(phone) ? "" : reader.GetString("Phone"),
                            Address = reader.IsDBNull(address) ? "" : reader.GetString("Address"),
                            Password = reader.GetString("Password")
                        });
                    }
                }
            }
            return list;
        }

        public void DeleteCustomer(int id)
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();
                var cmd = new MySqlCommand("DELETE FROM Customer WHERE Id=@i", conn);
                cmd.Parameters.AddWithValue("@i", id);
                cmd.ExecuteNonQuery();
            }
        }
    }

    public class ProductService
    {
        public List<Product> GetAllProducts()
        {
            var list = new List<Product>();
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();
                var cmd = new MySqlCommand("SELECT * FROM Product", conn);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read()) list.Add(MapProduct(reader));
                }
            }
            return list;
        }

        public void AddProduct(Product product)
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();
                var cmd = new MySqlCommand("INSERT INTO Product (Name, Category, Price, Stock, Supplier, Discount) VALUES (@n, @c, @p, @st, @su, @d)", conn);
                cmd.Parameters.AddWithValue("@n", product.Name);
                cmd.Parameters.AddWithValue("@c", product.Category);
                cmd.Parameters.AddWithValue("@p", product.Price);
                cmd.Parameters.AddWithValue("@st", product.Stock);
                cmd.Parameters.AddWithValue("@su", product.Supplier);
                cmd.Parameters.AddWithValue("@d", product.Discount);
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateProduct(Product product)
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();
                var cmd = new MySqlCommand("UPDATE Product SET Name=@n, Category=@c, Price=@p, Stock=@st, Supplier=@su, Discount=@d WHERE ProductID=@id", conn);
                cmd.Parameters.AddWithValue("@n", product.Name);
                cmd.Parameters.AddWithValue("@c", product.Category);
                cmd.Parameters.AddWithValue("@p", product.Price);
                cmd.Parameters.AddWithValue("@st", product.Stock);
                cmd.Parameters.AddWithValue("@su", product.Supplier);
                cmd.Parameters.AddWithValue("@d", product.Discount);
                cmd.Parameters.AddWithValue("@id", product.ProductID);
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteProduct(int productId)
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();
                var cmd = new MySqlCommand("DELETE FROM Product WHERE ProductID=@id", conn);
                cmd.Parameters.AddWithValue("@id", productId);
                cmd.ExecuteNonQuery();
            }
        }

        public List<Product> SearchProducts(string keyword, string category, decimal? minPrice, decimal? maxPrice)
        {
            var p = GetAllProducts().AsQueryable();
            if (!string.IsNullOrEmpty(keyword)) p = p.Where(x => x.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase));
            if (!string.IsNullOrEmpty(category) && category != "All") p = p.Where(x => x.Category == category);
            if (minPrice.HasValue) p = p.Where(x => x.Price >= minPrice.Value);
            if (maxPrice.HasValue) p = p.Where(x => x.Price <= maxPrice.Value);
            return p.ToList();
        }

        public List<Product> GetLowStockProducts() => GetAllProducts().Where(p => p.Stock < 5).ToList();

        public static Product MapProduct(MySqlDataReader reader)
        {
            return new Product {
                ProductID = reader.GetInt32("ProductID"),
                Name = reader.GetString("Name"),
                Category = reader.IsDBNull("Category") ? "" : reader.GetString("Category"),
                Price = reader.GetDecimal("Price"),
                Stock = reader.GetInt32("Stock"),
                Supplier = reader.IsDBNull("Supplier") ? "" : reader.GetString("Supplier"),
                Discount = reader.GetDecimal("Discount")
            };
        }
    }

    public class OrderService
    {
        public List<Order> GetAllOrders()
        {
            var list = new List<Order>();
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();
                var cmd = new MySqlCommand("SELECT * FROM Orders", conn);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read()) list.Add(MapOrder(reader));
                }
            }
            return list;
        }

        public List<Order> GetOrdersByCustomer(int customerId) => GetAllOrders().Where(o => o.CustomerID == customerId).ToList();

        public void PlaceOrder(Order order, List<OrderItem> items)
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();
                using (var trans = conn.BeginTransaction())
                {
                    try
                    {
                        var cmd = new MySqlCommand("INSERT INTO Orders (CustomerID, OrderDate, Status, TotalAmount) VALUES (@c, @d, 'Pending', @t)", conn, trans);
                        cmd.Parameters.AddWithValue("@c", order.CustomerID);
                        cmd.Parameters.AddWithValue("@d", DateTime.Now);
                        
                        decimal totalTemp = 0;
                        
                        // Execute and get inserted id
                        cmd.Parameters.AddWithValue("@t", 0); // placeholder
                        cmd.ExecuteNonQuery();
                        long orderId = cmd.LastInsertedId;

                        foreach (var item in items)
                        {
                            var prodCheck = new MySqlCommand("SELECT Price, Stock, Discount FROM Product WHERE ProductID=@pid", conn, trans);
                            prodCheck.Parameters.AddWithValue("@pid", item.ProductID);
                            decimal origPrice = 0;
                            int stock = 0;
                            decimal discount = 0;
                            using (var r = prodCheck.ExecuteReader())
                            {
                                if (r.Read())
                                {
                                    origPrice = r.GetDecimal(0);
                                    stock = r.GetInt32(1);
                                    discount = r.GetDecimal(2);
                                }
                                else throw new Exception("Product missing");
                            }

                            if (stock < item.Quantity) throw new Exception("Not enough stock.");

                            // Apply discount
                            decimal finalPrice = origPrice * (1 - (discount / 100));
                            totalTemp += finalPrice * item.Quantity;

                            var updStock = new MySqlCommand("UPDATE Product SET Stock = Stock - @q WHERE ProductID=@p", conn, trans);
                            updStock.Parameters.AddWithValue("@q", item.Quantity);
                            updStock.Parameters.AddWithValue("@p", item.ProductID);
                            updStock.ExecuteNonQuery();

                            var insItem = new MySqlCommand("INSERT INTO OrderItems (OrderID, ProductID, Quantity, Price) VALUES (@o, @p, @q, @pr)", conn, trans);
                            insItem.Parameters.AddWithValue("@o", orderId);
                            insItem.Parameters.AddWithValue("@p", item.ProductID);
                            insItem.Parameters.AddWithValue("@q", item.Quantity);
                            insItem.Parameters.AddWithValue("@pr", finalPrice);
                            insItem.ExecuteNonQuery();
                        }

                        var updTotal = new MySqlCommand("UPDATE Orders SET TotalAmount=@t WHERE OrderID=@id", conn, trans);
                        updTotal.Parameters.AddWithValue("@t", totalTemp);
                        updTotal.Parameters.AddWithValue("@id", orderId);
                        updTotal.ExecuteNonQuery();

                        trans.Commit();
                    }
                    catch
                    {
                        trans.Rollback();
                        throw;
                    }
                }
            }
        }

        public void UpdateOrderStatus(int orderId, string status)
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();
                var cmd = new MySqlCommand("UPDATE Orders SET Status=@s WHERE OrderID=@id", conn);
                cmd.Parameters.AddWithValue("@s", status);
                cmd.Parameters.AddWithValue("@id", orderId);
                cmd.ExecuteNonQuery();
            }
        }

        private Order MapOrder(MySqlDataReader reader)
        {
            return new Order {
                OrderID = reader.GetInt32("OrderID"),
                CustomerID = reader.GetInt32("CustomerID"),
                OrderDate = reader.GetDateTime("OrderDate"),
                Status = reader.GetString("Status"),
                TotalAmount = reader.GetDecimal("TotalAmount")
            };
        }
    public class DataSeeder
    {
        public void SeedData()
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();
                string[] queries = {
                    "INSERT IGNORE INTO Customer (Id, Username, Password, Name, Email, Phone, Address) VALUES (100, 'john@example.com', 'pass123', 'John Smith', 'john@example.com', '123-456-7890', '123 Meadow Lane'), (101, 'jane@example.com', 'pass456', 'Jane Doe', 'jane@example.com', '987-654-3210', '456 Orchard Blvd'), (102, 'mike@example.com', 'pass789', 'Mike Johnson', 'mike@example.com', '555-012-3456', '789 Pinecrest Dr'), (103, 'sarah@example.com', 'passabc', 'Sarah Wilson', 'sarah@example.com', '555-987-6543', '321 Oak Ridge')",
                    
                    "INSERT IGNORE INTO Product (ProductID, Name, Category, Price, Stock, Supplier, Discount) VALUES (100, 'Organic Fuji Apples (1lb)', 'Fruits', 3.99, 150, 'Green Valley Farms', 0.0), (107, 'Organic Bananas (Bunch)', 'Fruits', 2.49, 100, 'Tropical Harvest', 0.0), (108, 'Sweet Strawberries (16oz)', 'Fruits', 4.99, 45, 'Berry Lane', 10.0), (109, 'Hass Avocados (3pk)', 'Fruits', 5.50, 60, 'Sun-Kissed Groceries', 0.0), (101, 'Fresh Carrots (Bunch)', 'Vegetables', 1.49, 200, 'Root Organics', 0.0), (105, 'Kale Leaves (Bundle)', 'Vegetables', 2.00, 15, 'Green Valley Farms', 0.0), (110, 'Organic Spinach (5oz)', 'Vegetables', 3.25, 30, 'Green Valley Farms', 0.0), (111, 'Red Bell Peppers (2pk)', 'Vegetables', 3.99, 80, 'Green Valley Farms', 5.0), (102, 'Almond Milk (Unsweetened)', 'Dairy', 4.99, 50, 'Nutty Delights', 5.0), (104, 'Free Range Eggs (Dozen)', 'Dairy', 5.20, 30, 'Happy Hens', 0.0), (112, 'Organic Whole Milk (1/2gal)', 'Dairy', 4.75, 25, 'Midwest Dairy', 0.0), (113, 'Greek Yogurt (32oz)', 'Dairy', 6.50, 20, 'Midwest Dairy', 0.0), (103, 'Organic Quinoa (1kg)', 'Snacks', 8.50, 80, 'Grain Masters', 0.0), (114, 'Mixed Nuts (12oz)', 'Snacks', 12.99, 15, 'Nutty Delights', 15.0), (115, 'Rice Crackers (Baked)', 'Snacks', 3.25, 40, 'Asian Delights', 0.0), (106, 'Organic Honey (500g)', 'Pantry', 9.99, 4, 'Bee Happy', 10.0), (116, 'Olive Oil (Extra Virgin)', 'Pantry', 14.50, 12, 'Medita Organics', 0.0), (117, 'Dark Chocolate (85%)', 'Pantry', 3.99, 50, 'ChocoPure', 5.0)",
                    
                    "INSERT IGNORE INTO Orders (OrderID, CustomerID, OrderDate, Status, TotalAmount) VALUES (100, 100, '2026-03-10 10:30:00', 'Delivered', 13.18), (101, 101, '2026-03-22 14:45:00', 'Pending', 13.24), (102, 100, '2026-03-24 09:15:00', 'Shipped', 22.45), (103, 102, '2026-03-25 08:30:00', 'Pending', 34.12)",
                    
                    "INSERT IGNORE INTO OrderItems (OrderItemID, OrderID, ProductID, Quantity, Price) VALUES (100, 100, 100, 2, 3.99), (101, 100, 104, 1, 5.20), (102, 101, 103, 1, 8.50), (103, 101, 102, 1, 4.74), (104, 102, 110, 2, 3.25), (105, 102, 111, 1, 3.79), (106, 103, 116, 1, 14.50), (107, 103, 114, 1, 11.04)",
                    
                    "INSERT IGNORE INTO Review (ReviewID, ProductID, CustomerID, Rating, Comment) VALUES (100, 100, 100, 5, 'Absolutely delicious and incredibly fresh! Highly recommend.'), (101, 104, 100, 4, 'Great eggs, the yolks are very orange and tasty.'), (102, 103, 101, 5, 'High quality organic quinoa, cooks perfectly fluffy every time.'), (103, 102, 101, 4, 'Tastes good but wish the bottle was glass.'), (104, 108, 102, 5, 'Best strawberries ever!'), (105, 116, 102, 5, 'Very premium olive oil, smells amazing.')"
                };

                foreach (var q in queries)
                {
                    using (var cmd = new MySqlCommand(q, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }
    }
}
