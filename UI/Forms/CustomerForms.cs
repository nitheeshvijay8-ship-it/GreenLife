using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using GreenLife.BLL;
using GreenLife.Models;

namespace GreenLife.UI
{
    public class CustomerDashboard : Form
    {
        private TabControl tabControl;
        private ProductService _productService;
        private OrderService _orderService;
        private AuthService _authService;
        private Customer _customer;
        
        // Cart State
        private List<OrderItem> _cart = new List<OrderItem>();

        // Shop Tab
        private DataGridView dgvShop;
        private TextBox txtSearch, txtMinPrice, txtMaxPrice;
        private ComboBox cbCategory;
        private Button btnSearch, btnAddToCart;

        // Cart Tab
        private DataGridView dgvCart;
        private Label lblCartTotal;
        private Button btnRemoveItem, btnCheckout;

        // Orders Tab
        private DataGridView dgvOrders;
        private Button btnTrackRefresh;

        // Profile Tab
        private TextBox txtName, txtPhone, txtAddress, txtPassword;
        private Button btnUpdateProfile;

        public CustomerDashboard(Customer customer)
        {
            _customer = customer;
            _productService = new ProductService();
            _orderService = new OrderService();
            _authService = new AuthService();
            InitializeComponent();
            LoadShop();
        }

        private void InitializeComponent()
        {
            this.Text = $"Welcome, {_customer.Name} - GreenLife";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            tabControl = new TabControl { Location = new Point(0, 0), Size = new Size(784, 510), Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right };
            
            var btnLogout = new Button { Text = "Logout", Location = new Point(670, 520), Size = new Size(100, 30), Anchor = AnchorStyles.Bottom | AnchorStyles.Right };
            btnLogout.Click += (s, e) => {
                this.Hide();
                new LoginForm().ShowDialog();
                this.Close();
            };
            this.Controls.Add(btnLogout);

            // -------------------- SHOP TAB --------------------
            TabPage tabShop = new TabPage("Shop");
            tabShop.Controls.Add(new Label { Text = "Search:", Location = new Point(20, 20), AutoSize = true });
            txtSearch = new TextBox { Location = new Point(80, 18), Width = 150 };

            tabShop.Controls.Add(new Label { Text = "Category:", Location = new Point(240, 20), AutoSize = true });
            cbCategory = new ComboBox { Location = new Point(300, 18), Width = 100 };
            cbCategory.Items.AddRange(new[] { "All", "Vegetables", "Fruits", "Dairy", "Snacks", "Pantry" });
            cbCategory.SelectedIndex = 0;

            tabShop.Controls.Add(new Label { Text = "Min $:", Location = new Point(410, 20), AutoSize = true });
            txtMinPrice = new TextBox { Location = new Point(450, 18), Width = 50 };

            tabShop.Controls.Add(new Label { Text = "Max $:", Location = new Point(510, 20), AutoSize = true });
            txtMaxPrice = new TextBox { Location = new Point(550, 18), Width = 50 };

            btnSearch = new Button { Text = "Filter", Location = new Point(610, 16), Width = 80 };
            btnSearch.Click += (s, e) => LoadShop();

            dgvShop = new DataGridView { Location = new Point(20, 50), Size = new Size(740, 400), SelectionMode = DataGridViewSelectionMode.FullRowSelect, ReadOnly = true, AllowUserToAddRows = false };

            btnAddToCart = new Button { Text = "Add to Cart", Location = new Point(20, 460), Width = 150, Height = 35 };
            btnAddToCart.Click += BtnAddToCart_Click;

            tabShop.Controls.Add(txtSearch);
            tabShop.Controls.Add(cbCategory);
            tabShop.Controls.Add(txtMinPrice);
            tabShop.Controls.Add(txtMaxPrice);
            tabShop.Controls.Add(btnSearch);
            tabShop.Controls.Add(dgvShop);

            var btnReviews = new Button { Text = "View/Leave Reviews", Location = new Point(180, 460), Width = 150, Height = 35 };
            btnReviews.Click += BtnReviews_Click;
            tabShop.Controls.Add(btnReviews);

            tabShop.Controls.Add(btnAddToCart);

            // -------------------- CART TAB --------------------
            TabPage tabCart = new TabPage("Shopping Cart");
            dgvCart = new DataGridView { Location = new Point(20, 20), Size = new Size(740, 350), SelectionMode = DataGridViewSelectionMode.FullRowSelect, ReadOnly = true, AllowUserToAddRows = false };

            lblCartTotal = new Label { Text = "Total: $0.00", Font = new Font("Arial", 14, FontStyle.Bold), Location = new Point(20, 380), AutoSize = true };

            btnRemoveItem = new Button { Text = "Remove Item", Location = new Point(20, 420), Width = 150, Height = 35 };
            btnRemoveItem.Click += BtnRemoveItem_Click;

            btnCheckout = new Button { Text = "Checkout", Location = new Point(610, 420), Width = 150, Height = 35, BackColor = Color.LightGreen };
            btnCheckout.Click += BtnCheckout_Click;

            tabCart.Controls.Add(dgvCart);
            tabCart.Controls.Add(lblCartTotal);
            tabCart.Controls.Add(btnRemoveItem);
            tabCart.Controls.Add(btnCheckout);

            // -------------------- ORDERS TAB --------------------
            TabPage tabOrders = new TabPage("My Orders");
            dgvOrders = new DataGridView { Location = new Point(20, 20), Size = new Size(740, 400), SelectionMode = DataGridViewSelectionMode.FullRowSelect, ReadOnly = true, AllowUserToAddRows = false };

            btnTrackRefresh = new Button { Text = "Refresh", Location = new Point(20, 430), Width = 100, Height = 30 };
            btnTrackRefresh.Click += (s, e) => LoadOrders();

            Button btnExportOrder = new Button { Text = "Export Order History", Location = new Point(130, 430), Width = 150, Height = 30 };
            btnExportOrder.Click += BtnExportOrder_Click;

            tabOrders.Controls.Add(dgvOrders);
            tabOrders.Controls.Add(btnTrackRefresh);
            tabOrders.Controls.Add(btnExportOrder);

            // -------------------- PROFILE TAB --------------------
            TabPage tabProfile = new TabPage("Profile");
            int py = 30;
            tabProfile.Controls.Add(new Label { Text = "Name:", Location = new Point(50, py), AutoSize = true });
            txtName = new TextBox { Location = new Point(150, py), Width = 250, Text = _customer.Name };

            tabProfile.Controls.Add(new Label { Text = "Phone:", Location = new Point(50, py += 40), AutoSize = true });
            txtPhone = new TextBox { Location = new Point(150, py), Width = 250, Text = _customer.Phone };

            tabProfile.Controls.Add(new Label { Text = "Address:", Location = new Point(50, py += 40), AutoSize = true });
            txtAddress = new TextBox { Location = new Point(150, py), Width = 250, Text = _customer.Address };
            
            tabProfile.Controls.Add(new Label { Text = "Password:", Location = new Point(50, py += 40), AutoSize = true });
            txtPassword = new TextBox { Location = new Point(150, py), Width = 250, Text = _customer.Password, PasswordChar = '*' };

            btnUpdateProfile = new Button { Text = "Save Changes", Location = new Point(150, py += 50), Width = 150, Height = 35 };
            btnUpdateProfile.Click += BtnUpdateProfile_Click;

            tabProfile.Controls.Add(txtName);
            tabProfile.Controls.Add(txtPhone);
            tabProfile.Controls.Add(txtAddress);
            tabProfile.Controls.Add(txtPassword);
            tabProfile.Controls.Add(btnUpdateProfile);

            // Append Tabs
            tabControl.TabPages.Add(tabShop);
            tabControl.TabPages.Add(tabCart);
            tabControl.TabPages.Add(tabOrders);
            tabControl.TabPages.Add(tabProfile);

            this.Controls.Add(tabControl);

            ThemeManager.ApplyTheme(this);

            tabControl.SelectedIndexChanged += (s, e) => {
                if (tabControl.SelectedTab == tabCart) RefreshCart();
                if (tabControl.SelectedTab == tabOrders) LoadOrders();
            };
        }

        private void LoadShop()
        {
            decimal? min = decimal.TryParse(txtMinPrice.Text, out decimal m1) ? m1 : (decimal?)null;
            decimal? max = decimal.TryParse(txtMaxPrice.Text, out decimal m2) ? m2 : (decimal?)null;
            string keyword = txtSearch.Text.Trim();
            string category = cbCategory.SelectedItem?.ToString();

            var results = _productService.SearchProducts(keyword, category, min, max);
            dgvShop.DataSource = null;
            dgvShop.DataSource = results.Where(p => p.Stock > 0).ToList();
        }

        private void BtnAddToCart_Click(object sender, EventArgs e)
        {
            if (dgvShop.SelectedRows.Count == 0) return;
            var row = dgvShop.SelectedRows[0];
            int productId = (int)row.Cells["ProductID"].Value;
            var product = _productService.GetAllProducts().First(p => p.ProductID == productId);

            int qty = 1;
            using (var prompt = new Form() { Width = 300, Height = 150, Text = "Enter quantity:", StartPosition = FormStartPosition.CenterParent })
            {
                var lbl = new Label() { Left = 20, Top = 20, Text = "Quantity:" };
                var pTxt = new TextBox() { Left = 20, Top = 50, Width = 100, Text = "1" };
                var btnOk = new Button() { Text = "OK", Left = 130, Top = 50, Width = 80, DialogResult = DialogResult.OK };
                prompt.Controls.Add(lbl);
                prompt.Controls.Add(pTxt);
                prompt.Controls.Add(btnOk);
                prompt.AcceptButton = btnOk;

                if (prompt.ShowDialog() == DialogResult.OK)
                {
                    int.TryParse(pTxt.Text, out qty);
                }
                else return;
            }

            if (qty > 0)
            {
                if (qty > product.Stock)
                {
                    MessageBox.Show($"Only {product.Stock} items available in stock.");
                    return;
                }

                var existing = _cart.FirstOrDefault(c => c.ProductID == productId);
                if (existing != null)
                {
                    existing.Quantity += qty;
                }
                else
                {
                    // Apply discount logic when adding to cart
                    decimal finalPrice = product.Price * (1 - (product.Discount / 100));
                    _cart.Add(new OrderItem
                    {
                        ProductID = product.ProductID,
                        Quantity = qty,
                        Price = finalPrice
                    });
                }
                MessageBox.Show("Added to cart!");
            }
        }

        private void BtnReviews_Click(object sender, EventArgs e)
        {
            if (dgvShop.SelectedRows.Count == 0) return;
            int productId = (int)dgvShop.SelectedRows[0].Cells["ProductID"].Value;
            var product = _productService.GetAllProducts().First(p => p.ProductID == productId);
            
            var reviewForm = new Form() { Size = new Size(400, 300), StartPosition = FormStartPosition.CenterParent, Text = $"Reviews for {product.Name}" };
            var lbReviews = new ListBox() { Location = new Point(20, 20), Size = new Size(340, 150) };
            
            // Load reviews
            var reviews = new List<Review>();
            using (var conn = DAL.DbConnection.GetConnection())
            {
                conn.Open();
                var cmd = new MySqlConnector.MySqlCommand("SELECT * FROM Review WHERE ProductID=@p", conn);
                cmd.Parameters.AddWithValue("@p", productId);
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                        reviews.Add(new Review { Rating = r.GetInt32("Rating"), Comment = r.GetString("Comment") });
                }
            }
            
            foreach(var r in reviews) lbReviews.Items.Add($"Rating: {r.Rating}/5 - {r.Comment}");
            if (!reviews.Any()) lbReviews.Items.Add("No reviews yet.");

            var txtComment = new TextBox() { Location = new Point(20, 180), Size = new Size(250, 20) };
            var cbRating = new ComboBox() { Location = new Point(280, 180), Size = new Size(80, 20), DropDownStyle = ComboBoxStyle.DropDownList };
            cbRating.Items.AddRange(new object[] { 1, 2, 3, 4, 5 });
            cbRating.SelectedIndex = 4;

            var btnSubmit = new Button() { Text = "Submit Review", Location = new Point(20, 210), Size = new Size(150, 30) };
            btnSubmit.Click += (s, ev) => {
                if (string.IsNullOrWhiteSpace(txtComment.Text)) return;
                
                using (var conn = DAL.DbConnection.GetConnection())
                {
                    conn.Open();
                    var cmd = new MySqlConnector.MySqlCommand("INSERT INTO Review (ProductID, CustomerID, Rating, Comment) VALUES (@p, @c, @r, @com)", conn);
                    cmd.Parameters.AddWithValue("@p", productId);
                    cmd.Parameters.AddWithValue("@c", _customer.Id);
                    cmd.Parameters.AddWithValue("@r", (int)cbRating.SelectedItem);
                    cmd.Parameters.AddWithValue("@com", txtComment.Text);
                    cmd.ExecuteNonQuery();
                }
                
                lbReviews.Items.Add($"Rating: {(int)cbRating.SelectedItem}/5 - {txtComment.Text}");
                txtComment.Clear();
            };

            reviewForm.Controls.Add(lbReviews);
            reviewForm.Controls.Add(txtComment);
            reviewForm.Controls.Add(cbRating);
            reviewForm.Controls.Add(btnSubmit);
            reviewForm.ShowDialog();
        }

        private void RefreshCart()
        {
            dgvCart.DataSource = null;
            var displayCart = _cart.Select(c => new {
                ProductID = c.ProductID,
                Name = _productService.GetAllProducts().First(p => p.ProductID == c.ProductID).Name,
                Quantity = c.Quantity,
                Price = c.Price,
                Subtotal = c.Quantity * c.Price
            }).ToList();

            dgvCart.DataSource = displayCart;
            lblCartTotal.Text = $"Total: ${_cart.Sum(c => c.Price * c.Quantity):0.00}";
        }

        private void BtnRemoveItem_Click(object sender, EventArgs e)
        {
            if (dgvCart.SelectedRows.Count == 0) return;
            int productId = (int)dgvCart.SelectedRows[0].Cells["ProductID"].Value;
            var item = _cart.FirstOrDefault(c => c.ProductID == productId);
            if (item != null)
            {
                _cart.Remove(item);
                RefreshCart();
            }
        }

        private void BtnCheckout_Click(object sender, EventArgs e)
        {
            if (!_cart.Any())
            {
                MessageBox.Show("Cart is empty!");
                return;
            }

            try
            {
                var order = new Order { CustomerID = _customer.Id };
                _orderService.PlaceOrder(order, _cart);
                _cart.Clear();
                RefreshCart();
                MessageBox.Show("Order placed successfully!");
                tabControl.SelectedIndex = 2; // Switch to Orders tab
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void LoadOrders()
        {
            dgvOrders.DataSource = null;
            dgvOrders.DataSource = _orderService.GetOrdersByCustomer(_customer.Id);
        }

        private void BtnExportOrder_Click(object sender, EventArgs e)
        {
            var reports = _orderService.GetOrdersByCustomer(_customer.Id);
            string csvFile = $"MyOrders_{_customer.Id}.csv";
            using (var writer = new System.IO.StreamWriter(csvFile))
            {
                writer.WriteLine("OrderID,Status,TotalAmount,OrderDate");
                foreach (var o in reports)
                    writer.WriteLine($"{o.OrderID},{o.Status},{o.TotalAmount},{o.OrderDate}");
            }
            MessageBox.Show($"Order history exported to {System.IO.Path.GetFullPath(csvFile)}");
        }

        private void BtnUpdateProfile_Click(object sender, EventArgs e)
        {
            _customer.Name = txtName.Text;
            _customer.Phone = txtPhone.Text;
            _customer.Address = txtAddress.Text;
            if (!string.IsNullOrWhiteSpace(txtPassword.Text)) _customer.Password = txtPassword.Text;

            _authService.UpdateCustomerProfile(_customer);
            MessageBox.Show("Profile updated successfully!");
        }
    }
}
