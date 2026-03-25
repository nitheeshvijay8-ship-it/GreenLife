using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using GreenLife.BLL;
using GreenLife.Models;

namespace GreenLife.UI
{
    public class AdminDashboard : Form
    {
        private TabControl tabControl;
        private ProductService _productService;
        private OrderService _orderService;
        private AuthService _authService;

        // Dashboard Tab
        private Label lblTotalSales, lblTotalProducts, lblActiveOrders;
        private ListBox listLowStockAlerts;

        // Products Tab
        private DataGridView dgvProducts;
        private Button btnAddProduct, btnUpdateProduct, btnDeleteProduct;

        // Orders Tab
        private DataGridView dgvOrders;
        private Button btnShipOrder, btnDeliverOrder;

        public AdminDashboard()
        {
            _productService = new ProductService();
            _orderService = new OrderService();
            _authService = new AuthService();
            InitializeComponent();
            LoadDashboardMetrics();
        }

        private void InitializeComponent()
        {
            this.Text = "Admin Dashboard - GreenLife Organic Store";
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

            // Dashboard Tab
            TabPage tabDashboard = new TabPage("Dashboard");
            lblTotalSales = new Label { Location = new Point(20, 20), Size = new Size(200, 30), Font = new Font("Arial", 12) };
            lblTotalProducts = new Label { Location = new Point(20, 60), Size = new Size(200, 30), Font = new Font("Arial", 12) };
            lblActiveOrders = new Label { Location = new Point(20, 100), Size = new Size(200, 30), Font = new Font("Arial", 12) };
            
            Label lblAlerts = new Label { Text = "Low Stock Alerts:", Location = new Point(300, 20), Size = new Size(200, 20), Font = new Font("Arial", 12, FontStyle.Bold) };
            listLowStockAlerts = new ListBox { Location = new Point(300, 50), Size = new Size(400, 450) };

            Button btnSeedData = new Button { Text = "Seed Dummy Data", Location = new Point(20, 140), Size = new Size(200, 35), BackColor = Color.LightBlue };
            btnSeedData.Click += (s, e) => {
                new DataSeeder().SeedData();
                LoadDashboardMetrics();
                MessageBox.Show("Dummy data seeded successfully!");
            };

            tabDashboard.Controls.Add(lblTotalSales);
            tabDashboard.Controls.Add(lblTotalProducts);
            tabDashboard.Controls.Add(lblActiveOrders);
            tabDashboard.Controls.Add(btnSeedData);
            tabDashboard.Controls.Add(lblAlerts);
            tabDashboard.Controls.Add(listLowStockAlerts);

            // Products Tab
            TabPage tabProducts = new TabPage("Product Management");
            dgvProducts = new DataGridView { Location = new Point(20, 20), Size = new Size(740, 400), SelectionMode = DataGridViewSelectionMode.FullRowSelect, ReadOnly = true, AllowUserToAddRows = false };
            
            btnAddProduct = new Button { Text = "Add", Location = new Point(20, 440), Size = new Size(100, 30) };
            btnAddProduct.Click += (s, e) => {
                var form = new ProductEditForm();
                if (form.ShowDialog() == DialogResult.OK) LoadProducts();
                LoadDashboardMetrics();
            };

            btnUpdateProduct = new Button { Text = "Update", Location = new Point(130, 440), Size = new Size(100, 30) };
            btnUpdateProduct.Click += (s, e) => {
                if (dgvProducts.SelectedRows.Count == 0) return;
                int pid = (int)dgvProducts.SelectedRows[0].Cells["ProductID"].Value;
                var prod = _productService.GetAllProducts().First(p => p.ProductID == pid);
                var form = new ProductEditForm(prod);
                if (form.ShowDialog() == DialogResult.OK) LoadProducts();
                LoadDashboardMetrics();
            };

            btnDeleteProduct = new Button { Text = "Delete", Location = new Point(240, 440), Size = new Size(100, 30) };
            btnDeleteProduct.Click += (s, e) => {
                if (dgvProducts.SelectedRows.Count == 0) return;
                int pid = (int)dgvProducts.SelectedRows[0].Cells["ProductID"].Value;
                _productService.DeleteProduct(pid);
                LoadProducts();
                LoadDashboardMetrics();
            };

            tabProducts.Controls.Add(dgvProducts);
            tabProducts.Controls.Add(btnAddProduct);
            tabProducts.Controls.Add(btnUpdateProduct);
            tabProducts.Controls.Add(btnDeleteProduct);

            // Orders Tab
            TabPage tabOrders = new TabPage("Order Management");
            dgvOrders = new DataGridView { Location = new Point(20, 20), Size = new Size(740, 400), SelectionMode = DataGridViewSelectionMode.FullRowSelect, ReadOnly = true, AllowUserToAddRows = false };

            btnShipOrder = new Button { Text = "Mark as Shipped", Location = new Point(20, 440), Size = new Size(150, 30) };
            btnShipOrder.Click += (s, e) => { UpdateOrderStatus("Shipped"); };
            
            btnDeliverOrder = new Button { Text = "Mark as Delivered", Location = new Point(180, 440), Size = new Size(150, 30) };
            btnDeliverOrder.Click += (s, e) => { UpdateOrderStatus("Delivered"); };

            Button btnExport = new Button { Text = "Export Reports to CSV", Location = new Point(600, 440), Size = new Size(150, 30) };
            btnExport.Click += BtnExport_Click;

            tabOrders.Controls.Add(dgvOrders);
            tabOrders.Controls.Add(btnShipOrder);
            tabOrders.Controls.Add(btnDeliverOrder);
            tabOrders.Controls.Add(btnExport);

            // Customers Tab
            TabPage tabCustomers = new TabPage("Customer Management");
            var dgvCustomers = new DataGridView { Location = new Point(20, 20), Size = new Size(740, 400), SelectionMode = DataGridViewSelectionMode.FullRowSelect, ReadOnly = true, AllowUserToAddRows = false, Name = "dgvCustomers" };
            
            var btnDeleteCustomer = new Button { Text = "Delete", Location = new Point(20, 440), Size = new Size(100, 30) };
            btnDeleteCustomer.Click += (s, e) => {
                if (dgvCustomers.SelectedRows.Count == 0) return;
                int cid = (int)dgvCustomers.SelectedRows[0].Cells["Id"].Value;
                try {
                    _authService.DeleteCustomer(cid);
                    dgvCustomers.DataSource = _authService.GetAllCustomers();
                } catch (Exception ex) {
                    MessageBox.Show("Cannot delete customer (they might have existing orders): " + ex.Message);
                }
            };
            tabCustomers.Controls.Add(dgvCustomers);
            tabCustomers.Controls.Add(btnDeleteCustomer);

            tabControl.TabPages.Add(tabDashboard);
            tabControl.TabPages.Add(tabProducts);
            tabControl.TabPages.Add(tabOrders);
            tabControl.TabPages.Add(tabCustomers);

            this.Controls.Add(tabControl);

            ThemeManager.ApplyTheme(this);

            tabControl.SelectedIndexChanged += (s, e) => {
                if (tabControl.SelectedTab == tabProducts) LoadProducts();
                if (tabControl.SelectedTab == tabOrders) LoadOrders();
                if (tabControl.SelectedTab == tabCustomers) dgvCustomers.DataSource = _authService.GetAllCustomers();
            };
        }

        private void LoadDashboardMetrics()
        {
            var orders = _orderService.GetAllOrders();
            var products = _productService.GetAllProducts();

            lblTotalSales.Text = $"Total Sales: ${orders.Sum(o => o.TotalAmount):0.00}";
            lblTotalProducts.Text = $"Total Products: {products.Count}";
            lblActiveOrders.Text = $"Active Orders: {orders.Count(o => o.Status == "Pending" || o.Status == "Shipped")}";

            listLowStockAlerts.Items.Clear();
            foreach(var p in _productService.GetLowStockProducts())
            {
                listLowStockAlerts.Items.Add($"{p.Name} - Stock: {p.Stock} (!)");
            }
        }

        private void LoadProducts()
        {
            dgvProducts.DataSource = null;
            dgvProducts.DataSource = _productService.GetAllProducts();
        }

        private void LoadOrders()
        {
            dgvOrders.DataSource = null;
            dgvOrders.DataSource = _orderService.GetAllOrders();
        }

        private void UpdateOrderStatus(string status)
        {
            if (dgvOrders.SelectedRows.Count == 0) return;
            int orderId = (int)dgvOrders.SelectedRows[0].Cells["OrderID"].Value;
            _orderService.UpdateOrderStatus(orderId, status);
            LoadOrders();
            LoadDashboardMetrics();
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            var reports = _orderService.GetAllOrders();
            string csvFile = "SalesReport.csv";
            using (var writer = new System.IO.StreamWriter(csvFile))
            {
                writer.WriteLine("OrderID,CustomerID,Status,TotalAmount,OrderDate");
                foreach (var o in reports)
                    writer.WriteLine($"{o.OrderID},{o.CustomerID},{o.Status},{o.TotalAmount},{o.OrderDate}");
            }
            MessageBox.Show($"Report exported successfully to {System.IO.Path.GetFullPath(csvFile)}");
        }
    }

    public class ProductEditForm : Form
    {
        private TextBox txtName, txtCategory, txtPrice, txtStock, txtSupplier, txtDiscount;
        private Button btnSave;
        private Product _product;
        private ProductService _productService;
        private bool _isUpdate = false;

        public ProductEditForm(Product product = null)
        {
            _productService = new ProductService();
            _isUpdate = product != null;
            _product = product ?? new Product();
            InitializeComponent();
            if (_isUpdate)
            {
                txtName.Text = _product.Name;
                txtCategory.Text = _product.Category;
                txtPrice.Text = _product.Price.ToString();
                txtStock.Text = _product.Stock.ToString();
                txtSupplier.Text = _product.Supplier;
                txtDiscount.Text = _product.Discount.ToString();
            }
        }

        private void InitializeComponent()
        {
            this.Text = _isUpdate ? "Edit Product" : "Add Product";
            this.Size = new Size(350, 450);
            this.StartPosition = FormStartPosition.CenterParent;

            int y = 20;

            this.Controls.Add(new Label { Text = "Name:", Bounds = new Rectangle(20, y, 100, 20) });
            txtName = new TextBox { Bounds = new Rectangle(20, y += 20, 280, 25) };

            this.Controls.Add(new Label { Text = "Category:", Bounds = new Rectangle(20, y += 40, 100, 20) });
            txtCategory = new TextBox { Bounds = new Rectangle(20, y += 20, 280, 25) };

            this.Controls.Add(new Label { Text = "Price:", Bounds = new Rectangle(20, y += 40, 100, 20) });
            txtPrice = new TextBox { Bounds = new Rectangle(20, y += 20, 280, 25) };

            this.Controls.Add(new Label { Text = "Stock:", Bounds = new Rectangle(20, y += 40, 100, 20) });
            txtStock = new TextBox { Bounds = new Rectangle(20, y += 20, 280, 25) };

            this.Controls.Add(new Label { Text = "Supplier:", Bounds = new Rectangle(20, y += 40, 100, 20) });
            txtSupplier = new TextBox { Bounds = new Rectangle(20, y += 20, 280, 25) };

            this.Controls.Add(new Label { Text = "Discount (%):", Bounds = new Rectangle(20, y += 40, 100, 20) });
            txtDiscount = new TextBox { Bounds = new Rectangle(20, y += 20, 280, 25) };

            btnSave = new Button { Text = "Save", Bounds = new Rectangle(20, y += 50, 280, 35) };
            btnSave.Click += BtnSave_Click;
            this.Controls.Add(btnSave);

            this.Controls.Add(txtName);
            this.Controls.Add(txtCategory);
            this.Controls.Add(txtPrice);
            this.Controls.Add(txtStock);
            this.Controls.Add(txtSupplier);
            this.Controls.Add(txtDiscount);

            ThemeManager.ApplyTheme(this);
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || !decimal.TryParse(txtPrice.Text, out decimal price) || !int.TryParse(txtStock.Text, out int stock))
            {
                MessageBox.Show("Please fill all required fields correctly. Price and Stock must be numbers.");
                return;
            }

            _product.Name = txtName.Text;
            _product.Category = txtCategory.Text;
            _product.Price = price;
            _product.Stock = stock;
            _product.Supplier = txtSupplier.Text;
            _product.Discount = decimal.TryParse(txtDiscount.Text, out decimal d) ? d : 0;

            if (_isUpdate) _productService.UpdateProduct(_product);
            else _productService.AddProduct(_product);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
