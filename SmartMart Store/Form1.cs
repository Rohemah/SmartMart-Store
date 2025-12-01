namespace SmartMart_Store
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnViewPurchases_Click(object sender, EventArgs e)
        {
            using var db = new AppDbContext();
            var query = from c in db.Customers
                        join s in db.SalesRecords on c.CustomerId equals s.CustomerId
                        join p in db.Products on s.ProductId equals p.ProductId
                        select new
                        {
                            CustomerName = c.CustomerName,
                            c.City,
                            p.ProductName,
                            s.SaleDate
                        };

            dataGridView1.DataSource = query.ToList();
        }

        private void btnNoPurchases_Click(object sender, EventArgs e)
        {
            using var db = new AppDbContext();
            var query = from c in db.Customers
                        join s in db.SalesRecords on c.CustomerId equals s.CustomerId into sales
                        from s in sales.DefaultIfEmpty()
                        join p in db.Products on s != null ? s.ProductId : 0 equals p.ProductId into products
                        from p in products.DefaultIfEmpty()
                        select new
                        {
                            CustomerName = c.CustomerName,
                            c.City,
                            ProductName = p != null ? p.ProductName : "No Purchase",
                            SaleDate = s != null ? s.SaleDate : (DateTime?)null
                        };

            dataGridView1.DataSource = query.ToList();
        }

        private void btnSalesPerCustomer_Click(object sender, EventArgs e)
        {
            using var db = new AppDbContext();
            var query = db.Customers
                          .Select(c => new
                          {
                              CustomerName = c.CustomerName,
                              TotalPurchasedProducts = c.SalesRecords.Count
                          });

            dataGridView1.DataSource = query.ToList();
        }

        private void btnSalesPerCategory_Click(object sender, EventArgs e)
        {
            using var db = new AppDbContext();
            var query = from p in db.Products
                        join s in db.SalesRecords on p.ProductId equals s.ProductId
                        group s by p.Category into g
                        select new
                        {
                            Category = g.Key,
                            TotalSales = g.Count()
                        };

            dataGridView1.DataSource = query.ToList();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            using var db = new AppDbContext();
            db.Customers.Add(new Customer
            {
                CustomerName = txtCustomerName.Text,
                City = txtCustomerCity.Text
            });
            db.SaveChanges();
            MessageBox.Show("Customer added successfully!");
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            using var db = new AppDbContext();
            db.Products.Add(new Product
            {
                ProductName = txtProduct.Text,
                Category = txtCategory.Text
            });
            db.SaveChanges();
            MessageBox.Show("Product added successfully!");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtSaleCustId.Text, out int custId))
            {
                MessageBox.Show("Invalid Customer ID");
                return;
            }

            if (!int.TryParse(txtSaleProdId.Text, out int prodId))
            {
                MessageBox.Show("Invalid Product ID");
                return;
            }

            // Add Sale
            using var db = new AppDbContext();
            db.SalesRecords.Add(new SalesRecord
            {
                CustomerId = custId,
                ProductId = prodId,
                SaleDate = Convert.ToDateTime(dateTimePicker1.Value)
            });

            db.SaveChanges();
            MessageBox.Show("Sale record added successfully!");
        }

        private void btnViewPurchases_Click_1(object sender, EventArgs e)
        {
            using var db = new AppDbContext();
            var query = from c in db.Customers
                        join s in db.SalesRecords on c.CustomerId equals s.CustomerId
                        join p in db.Products on s.ProductId equals p.ProductId
                        select new
                        {
                            CustomerName = c.CustomerName,
                            c.City,
                            p.ProductName,
                            s.SaleDate
                        };

            dataGridView1.DataSource = query.ToList();
        }

        private void btnNoPurchases_Click_1(object sender, EventArgs e)
        {
            using var db = new AppDbContext();
            var query = from c in db.Customers
                        join s in db.SalesRecords on c.CustomerId equals s.CustomerId into sales
                        from s in sales.DefaultIfEmpty()
                        join p in db.Products on s != null ? s.ProductId : 0 equals p.ProductId into products
                        from p in products.DefaultIfEmpty()
                        select new
                        {
                            CustomerName = c.CustomerName,
                            c.City,
                            ProductName = p != null ? p.ProductName : "No Purchase",
                            SaleDate = s != null ? s.SaleDate : (DateTime?)null
                        };

            dataGridView1.DataSource = query.ToList();
        }

        private void btnSalesPerCustomer_Click_1(object sender, EventArgs e)
        {
            using var db = new AppDbContext();
            var query = db.Customers
                          .Select(c => new
                          {
                              CustomerName = c.CustomerName,
                              TotalPurchasedProducts = c.SalesRecords.Count
                          });

            dataGridView1.DataSource = query.ToList();
        }

        private void btnSalesPerCategory_Click_1(object sender, EventArgs e)
        {
            using var db = new AppDbContext();
            var query = from p in db.Products
                        join s in db.SalesRecords on p.ProductId equals s.ProductId
                        group s by p.Category into g
                        select new
                        {
                            Category = g.Key,
                            TotalSales = g.Count()
                        };

            dataGridView1.DataSource = query.ToList();
        }
    }
}

