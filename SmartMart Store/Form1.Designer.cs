namespace SmartMart_Store
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dataGridView1 = new DataGridView();
            btnSalesPerCategory = new Button();
            btnSalesPerCustomer = new Button();
            btnNoPurchases = new Button();
            btnViewPurchases = new Button();
            label1 = new Label();
            label2 = new Label();
            txtCustomerName = new TextBox();
            txtCustomerCity = new TextBox();
            button1 = new Button();
            label3 = new Label();
            label4 = new Label();
            btnAddProduct = new Button();
            txtCategory = new TextBox();
            txtProduct = new TextBox();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            button2 = new Button();
            txtSaleProdId = new TextBox();
            txtSaleCustId = new TextBox();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            dateTimePicker1 = new DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(30, 303);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(1199, 284);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // btnSalesPerCategory
            // 
            btnSalesPerCategory.BackColor = Color.Bisque;
            btnSalesPerCategory.Location = new Point(789, 593);
            btnSalesPerCategory.Name = "btnSalesPerCategory";
            btnSalesPerCategory.Size = new Size(186, 34);
            btnSalesPerCategory.TabIndex = 8;
            btnSalesPerCategory.Text = "SalesPerCategory";
            btnSalesPerCategory.UseVisualStyleBackColor = false;
            btnSalesPerCategory.Click += btnSalesPerCategory_Click_1;
            // 
            // btnSalesPerCustomer
            // 
            btnSalesPerCustomer.BackColor = Color.Bisque;
            btnSalesPerCustomer.Location = new Point(541, 593);
            btnSalesPerCustomer.Name = "btnSalesPerCustomer";
            btnSalesPerCustomer.Size = new Size(186, 34);
            btnSalesPerCustomer.TabIndex = 7;
            btnSalesPerCustomer.Text = "SalesPerCustomer";
            btnSalesPerCustomer.UseVisualStyleBackColor = false;
            btnSalesPerCustomer.Click += btnSalesPerCustomer_Click_1;
            // 
            // btnNoPurchases
            // 
            btnNoPurchases.BackColor = Color.Bisque;
            btnNoPurchases.Location = new Point(281, 593);
            btnNoPurchases.Name = "btnNoPurchases";
            btnNoPurchases.Size = new Size(186, 34);
            btnNoPurchases.TabIndex = 6;
            btnNoPurchases.Text = "NoPurchases";
            btnNoPurchases.UseVisualStyleBackColor = false;
            btnNoPurchases.Click += btnNoPurchases_Click_1;
            // 
            // btnViewPurchases
            // 
            btnViewPurchases.BackColor = Color.Bisque;
            btnViewPurchases.Location = new Point(20, 593);
            btnViewPurchases.Name = "btnViewPurchases";
            btnViewPurchases.Size = new Size(186, 34);
            btnViewPurchases.TabIndex = 5;
            btnViewPurchases.Text = "ViewPurchases";
            btnViewPurchases.UseVisualStyleBackColor = false;
            btnViewPurchases.Click += btnViewPurchases_Click_1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 55);
            label1.Name = "label1";
            label1.Size = new Size(145, 25);
            label1.TabIndex = 9;
            label1.Text = "Customer Name:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 112);
            label2.Name = "label2";
            label2.Size = new Size(46, 25);
            label2.TabIndex = 10;
            label2.Text = "City:";
            // 
            // txtCustomerName
            // 
            txtCustomerName.BackColor = Color.Bisque;
            txtCustomerName.Location = new Point(152, 55);
            txtCustomerName.Name = "txtCustomerName";
            txtCustomerName.Size = new Size(150, 31);
            txtCustomerName.TabIndex = 11;
            // 
            // txtCustomerCity
            // 
            txtCustomerCity.BackColor = Color.Bisque;
            txtCustomerCity.Location = new Point(64, 112);
            txtCustomerCity.Name = "txtCustomerCity";
            txtCustomerCity.Size = new Size(150, 31);
            txtCustomerCity.TabIndex = 12;
            // 
            // button1
            // 
            button1.BackColor = Color.Bisque;
            button1.Location = new Point(20, 178);
            button1.Name = "button1";
            button1.Size = new Size(174, 34);
            button1.TabIndex = 13;
            button1.Text = "Add Customer";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(12, 9);
            label3.Name = "label3";
            label3.Size = new Size(218, 29);
            label3.TabIndex = 14;
            label3.Text = "Customer Section";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(472, 9);
            label4.Name = "label4";
            label4.Size = new Size(198, 29);
            label4.TabIndex = 20;
            label4.Text = "Product Section";
            // 
            // btnAddProduct
            // 
            btnAddProduct.BackColor = Color.Bisque;
            btnAddProduct.Location = new Point(447, 178);
            btnAddProduct.Name = "btnAddProduct";
            btnAddProduct.Size = new Size(174, 34);
            btnAddProduct.TabIndex = 19;
            btnAddProduct.Text = "Add Product";
            btnAddProduct.UseVisualStyleBackColor = false;
            btnAddProduct.Click += btnAddProduct_Click;
            // 
            // txtCategory
            // 
            txtCategory.BackColor = Color.Bisque;
            txtCategory.Location = new Point(541, 109);
            txtCategory.Name = "txtCategory";
            txtCategory.Size = new Size(150, 31);
            txtCategory.TabIndex = 18;
            // 
            // txtProduct
            // 
            txtProduct.BackColor = Color.Bisque;
            txtProduct.Location = new Point(577, 55);
            txtProduct.Name = "txtProduct";
            txtProduct.Size = new Size(150, 31);
            txtProduct.TabIndex = 17;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(447, 112);
            label5.Name = "label5";
            label5.Size = new Size(88, 25);
            label5.TabIndex = 16;
            label5.Text = "Category:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(447, 55);
            label6.Name = "label6";
            label6.Size = new Size(130, 25);
            label6.TabIndex = 15;
            label6.Text = "Product Name:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(895, 9);
            label7.Name = "label7";
            label7.Size = new Size(169, 29);
            label7.TabIndex = 26;
            label7.Text = "Sales Section";
            // 
            // button2
            // 
            button2.BackColor = Color.Bisque;
            button2.Location = new Point(972, 223);
            button2.Name = "button2";
            button2.Size = new Size(174, 34);
            button2.TabIndex = 25;
            button2.Text = "Add Sale Record";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // txtSaleProdId
            // 
            txtSaleProdId.BackColor = Color.Bisque;
            txtSaleProdId.Location = new Point(1017, 112);
            txtSaleProdId.Name = "txtSaleProdId";
            txtSaleProdId.Size = new Size(150, 31);
            txtSaleProdId.TabIndex = 24;
            // 
            // txtSaleCustId
            // 
            txtSaleCustId.BackColor = Color.Bisque;
            txtSaleCustId.Location = new Point(1017, 61);
            txtSaleCustId.Name = "txtSaleCustId";
            txtSaleCustId.Size = new Size(150, 31);
            txtSaleCustId.TabIndex = 23;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(895, 112);
            label9.Name = "label9";
            label9.Size = new Size(101, 25);
            label9.TabIndex = 21;
            label9.Text = "Product ID:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(895, 61);
            label10.Name = "label10";
            label10.Size = new Size(116, 25);
            label10.TabIndex = 27;
            label10.Text = "Customer ID:";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(895, 161);
            label11.Name = "label11";
            label11.Size = new Size(90, 25);
            label11.TabIndex = 28;
            label11.Text = "Sale Date:";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(991, 161);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(238, 31);
            dateTimePicker1.TabIndex = 29;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Tan;
            ClientSize = new Size(1241, 639);
            Controls.Add(dateTimePicker1);
            Controls.Add(label11);
            Controls.Add(label10);
            Controls.Add(label7);
            Controls.Add(button2);
            Controls.Add(txtSaleProdId);
            Controls.Add(txtSaleCustId);
            Controls.Add(label9);
            Controls.Add(label4);
            Controls.Add(btnAddProduct);
            Controls.Add(txtCategory);
            Controls.Add(txtProduct);
            Controls.Add(label5);
            Controls.Add(label6);
            Controls.Add(label3);
            Controls.Add(button1);
            Controls.Add(txtCustomerCity);
            Controls.Add(txtCustomerName);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnSalesPerCategory);
            Controls.Add(btnSalesPerCustomer);
            Controls.Add(btnNoPurchases);
            Controls.Add(btnViewPurchases);
            Controls.Add(dataGridView1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Button btnSalesPerCategory;
        private Button btnSalesPerCustomer;
        private Button btnNoPurchases;
        private Button btnViewPurchases;
        private Label label1;
        private Label label2;
        private TextBox txtCustomerName;
        private TextBox txtCustomerCity;
        private Button button1;
        private Label label3;
        private Label label4;
        private Button btnAddProduct;
        private TextBox txtCategory;
        private TextBox txtProduct;
        private Label label5;
        private Label label6;
        private Label label7;
        private Button button2;
        private TextBox txtSaleProdId;
        private TextBox txtSaleCustId;
        private Label label9;
        private Label label10;
        private Label label11;
        private DateTimePicker dateTimePicker1;
    }
}
