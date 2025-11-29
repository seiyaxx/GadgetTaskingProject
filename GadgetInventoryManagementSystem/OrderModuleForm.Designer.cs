namespace GadgetInventoryManagementSystem
{
    partial class OrderModuleForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle13 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle16 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle17 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle18 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle14 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle15 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle19 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle22 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle23 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle24 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle20 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle21 = new DataGridViewCellStyle();
            pictureBoxClose = new PictureBox();
            label1 = new Label();
            panel1 = new Panel();
            dgvCustomer = new DataGridView();
            Column5 = new DataGridViewTextBoxColumn();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            panel2 = new Panel();
            lblOid = new Label();
            label7 = new Label();
            txtCName = new TextBox();
            label6 = new Label();
            txtCId = new TextBox();
            label4 = new Label();
            txtSearchCust = new TextBox();
            label2 = new Label();
            panel3 = new Panel();
            UDQty = new NumericUpDown();
            btnClear = new Button();
            btnInsert = new Button();
            dtOrder = new DateTimePicker();
            label13 = new Label();
            label12 = new Label();
            txtPName = new TextBox();
            txtTotal = new TextBox();
            label11 = new Label();
            label10 = new Label();
            txtPrice = new TextBox();
            label9 = new Label();
            label8 = new Label();
            txtPId = new TextBox();
            label5 = new Label();
            txtSearchProd = new TextBox();
            label3 = new Label();
            dgvProduct = new DataGridView();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column6 = new DataGridViewTextBoxColumn();
            Column7 = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)pictureBoxClose).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCustomer).BeginInit();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)UDQty).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvProduct).BeginInit();
            SuspendLayout();
            // 
            // pictureBoxClose
            // 
            pictureBoxClose.BackColor = Color.Transparent;
            pictureBoxClose.Image = Properties.Resources.Close_Window_3;
            pictureBoxClose.Location = new Point(906, 17);
            pictureBoxClose.Name = "pictureBoxClose";
            pictureBoxClose.Size = new Size(30, 30);
            pictureBoxClose.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxClose.TabIndex = 11;
            pictureBoxClose.TabStop = false;
            pictureBoxClose.Click += pictureBoxClose_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.ControlText;
            label1.Font = new Font("Century Gothic", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(21, 25);
            label1.Name = "label1";
            label1.Size = new Size(133, 22);
            label1.TabIndex = 0;
            label1.Text = "Order Module";
            // 
            // panel1
            // 
            panel1.BackColor = Color.Black;
            panel1.Controls.Add(pictureBoxClose);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(961, 69);
            panel1.TabIndex = 1;
            // 
            // dgvCustomer
            // 
            dgvCustomer.AllowUserToAddRows = false;
            dgvCustomer.BackgroundColor = Color.White;
            dgvCustomer.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle13.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle13.BackColor = Color.Black;
            dataGridViewCellStyle13.Font = new Font("Century Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle13.ForeColor = Color.White;
            dataGridViewCellStyle13.SelectionBackColor = SystemColors.Desktop;
            dataGridViewCellStyle13.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle13.WrapMode = DataGridViewTriState.True;
            dgvCustomer.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle13;
            dgvCustomer.ColumnHeadersHeight = 29;
            dgvCustomer.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvCustomer.Columns.AddRange(new DataGridViewColumn[] { Column5, Column1, Column2 });
            dataGridViewCellStyle16.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle16.BackColor = Color.Black;
            dataGridViewCellStyle16.Font = new Font("Century Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle16.ForeColor = Color.Black;
            dataGridViewCellStyle16.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle16.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle16.WrapMode = DataGridViewTriState.False;
            dgvCustomer.DefaultCellStyle = dataGridViewCellStyle16;
            dgvCustomer.Dock = DockStyle.Top;
            dgvCustomer.Location = new Point(0, 0);
            dgvCustomer.Name = "dgvCustomer";
            dataGridViewCellStyle17.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle17.BackColor = Color.Black;
            dataGridViewCellStyle17.Font = new Font("Century Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle17.ForeColor = Color.White;
            dataGridViewCellStyle17.SelectionBackColor = Color.Black;
            dataGridViewCellStyle17.SelectionForeColor = Color.White;
            dataGridViewCellStyle17.WrapMode = DataGridViewTriState.True;
            dgvCustomer.RowHeadersDefaultCellStyle = dataGridViewCellStyle17;
            dgvCustomer.RowHeadersVisible = false;
            dgvCustomer.RowHeadersWidth = 51;
            dataGridViewCellStyle18.BackColor = Color.White;
            dataGridViewCellStyle18.ForeColor = Color.Black;
            dgvCustomer.RowsDefaultCellStyle = dataGridViewCellStyle18;
            dgvCustomer.RowTemplate.DefaultCellStyle.BackColor = Color.DimGray;
            dgvCustomer.RowTemplate.DefaultCellStyle.ForeColor = Color.White;
            dgvCustomer.RowTemplate.DefaultCellStyle.SelectionBackColor = Color.DarkGray;
            dgvCustomer.RowTemplate.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvCustomer.Size = new Size(297, 215);
            dgvCustomer.TabIndex = 5;
            dgvCustomer.CellClick += dgvCustomer_CellClick;
            dgvCustomer.CellContentClick += dgvCustomer_CellContentClick;
            // 
            // Column5
            // 
            Column5.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewCellStyle14.BackColor = Color.Black;
            dataGridViewCellStyle14.ForeColor = Color.White;
            Column5.DefaultCellStyle = dataGridViewCellStyle14;
            Column5.HeaderText = "No.";
            Column5.MinimumWidth = 6;
            Column5.Name = "Column5";
            Column5.Width = 62;
            // 
            // Column1
            // 
            Column1.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewCellStyle15.BackColor = Color.Black;
            dataGridViewCellStyle15.ForeColor = Color.White;
            Column1.DefaultCellStyle = dataGridViewCellStyle15;
            Column1.HeaderText = "Customer Id";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.Width = 125;
            // 
            // Column2
            // 
            Column2.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Column2.HeaderText = "Name";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            // 
            // panel2
            // 
            panel2.Controls.Add(lblOid);
            panel2.Controls.Add(label7);
            panel2.Controls.Add(txtCName);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(txtCId);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(txtSearchCust);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(dgvCustomer);
            panel2.Dock = DockStyle.Left;
            panel2.Location = new Point(0, 69);
            panel2.Name = "panel2";
            panel2.Size = new Size(297, 543);
            panel2.TabIndex = 6;
            // 
            // lblOid
            // 
            lblOid.AutoSize = true;
            lblOid.Location = new Point(12, 511);
            lblOid.Name = "lblOid";
            lblOid.Size = new Size(61, 20);
            lblOid.TabIndex = 13;
            lblOid.Text = "label14";
            lblOid.Visible = false;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(21, 354);
            label7.Name = "label7";
            label7.Size = new Size(131, 20);
            label7.TabIndex = 12;
            label7.Text = "Customer Name:";
            // 
            // txtCName
            // 
            txtCName.Enabled = false;
            txtCName.Location = new Point(21, 377);
            txtCName.Name = "txtCName";
            txtCName.Size = new Size(258, 26);
            txtCName.TabIndex = 11;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(21, 292);
            label6.Name = "label6";
            label6.Size = new Size(102, 20);
            label6.TabIndex = 10;
            label6.Text = "Customer Id:";
            // 
            // txtCId
            // 
            txtCId.Enabled = false;
            txtCId.Location = new Point(21, 315);
            txtCId.Name = "txtCId";
            txtCId.Size = new Size(258, 26);
            txtCId.TabIndex = 9;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(34, 224);
            label4.Name = "label4";
            label4.Size = new Size(94, 20);
            label4.TabIndex = 8;
            label4.Text = "Search Box:";
            // 
            // txtSearchCust
            // 
            txtSearchCust.Location = new Point(130, 221);
            txtSearchCust.Name = "txtSearchCust";
            txtSearchCust.Size = new Size(154, 26);
            txtSearchCust.TabIndex = 7;
            txtSearchCust.TextChanged += txtSearchCust_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Century Gothic", 10.8F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(3, 255);
            label2.Name = "label2";
            label2.Size = new Size(103, 22);
            label2.TabIndex = 6;
            label2.Text = "CUSTOMER";
            // 
            // panel3
            // 
            panel3.Controls.Add(UDQty);
            panel3.Controls.Add(btnClear);
            panel3.Controls.Add(btnInsert);
            panel3.Controls.Add(dtOrder);
            panel3.Controls.Add(label13);
            panel3.Controls.Add(label12);
            panel3.Controls.Add(txtPName);
            panel3.Controls.Add(txtTotal);
            panel3.Controls.Add(label11);
            panel3.Controls.Add(label10);
            panel3.Controls.Add(txtPrice);
            panel3.Controls.Add(label9);
            panel3.Controls.Add(label8);
            panel3.Controls.Add(txtPId);
            panel3.Controls.Add(label5);
            panel3.Controls.Add(txtSearchProd);
            panel3.Controls.Add(label3);
            panel3.Controls.Add(dgvProduct);
            panel3.Dock = DockStyle.Right;
            panel3.Location = new Point(317, 69);
            panel3.Name = "panel3";
            panel3.Size = new Size(644, 543);
            panel3.TabIndex = 7;
            // 
            // UDQty
            // 
            UDQty.Location = new Point(479, 357);
            UDQty.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            UDQty.Name = "UDQty";
            UDQty.Size = new Size(153, 26);
            UDQty.TabIndex = 29;
            UDQty.ValueChanged += numericUpDown1_ValueChanged;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.Black;
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(339, 502);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(121, 29);
            btnClear.TabIndex = 28;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnInsert
            // 
            btnInsert.BackColor = Color.Black;
            btnInsert.FlatAppearance.BorderSize = 0;
            btnInsert.FlatStyle = FlatStyle.Flat;
            btnInsert.ForeColor = Color.White;
            btnInsert.Location = new Point(183, 502);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(121, 29);
            btnInsert.TabIndex = 26;
            btnInsert.Text = "Order Insert";
            btnInsert.UseVisualStyleBackColor = false;
            btnInsert.Click += btnInsert_Click;
            // 
            // dtOrder
            // 
            dtOrder.CustomFormat = "dd/MM/yyyy";
            dtOrder.Format = DateTimePickerFormat.Custom;
            dtOrder.Location = new Point(21, 441);
            dtOrder.Name = "dtOrder";
            dtOrder.Size = new Size(258, 26);
            dtOrder.TabIndex = 24;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(21, 418);
            label13.Name = "label13";
            label13.Size = new Size(96, 20);
            label13.TabIndex = 23;
            label13.Text = "Order Date:";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(21, 354);
            label12.Name = "label12";
            label12.Size = new Size(119, 20);
            label12.TabIndex = 22;
            label12.Text = "Product Name:";
            // 
            // txtPName
            // 
            txtPName.Enabled = false;
            txtPName.Location = new Point(21, 377);
            txtPName.Name = "txtPName";
            txtPName.Size = new Size(258, 26);
            txtPName.TabIndex = 21;
            // 
            // txtTotal
            // 
            txtTotal.Location = new Point(479, 398);
            txtTotal.Name = "txtTotal";
            txtTotal.Size = new Size(153, 26);
            txtTotal.TabIndex = 20;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(433, 401);
            label11.Name = "label11";
            label11.Size = new Size(46, 20);
            label11.TabIndex = 19;
            label11.Text = "Total:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(404, 359);
            label10.Name = "label10";
            label10.Size = new Size(75, 20);
            label10.TabIndex = 17;
            label10.Text = "Quantity:";
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(479, 315);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(153, 26);
            txtPrice.TabIndex = 16;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(429, 318);
            label9.Name = "label9";
            label9.Size = new Size(50, 20);
            label9.TabIndex = 15;
            label9.Text = "Price:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(21, 292);
            label8.Name = "label8";
            label8.Size = new Size(90, 20);
            label8.TabIndex = 14;
            label8.Text = "Product Id:";
            // 
            // txtPId
            // 
            txtPId.Enabled = false;
            txtPId.Location = new Point(21, 315);
            txtPId.Name = "txtPId";
            txtPId.Size = new Size(258, 26);
            txtPId.TabIndex = 13;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(281, 224);
            label5.Name = "label5";
            label5.Size = new Size(94, 20);
            label5.TabIndex = 12;
            label5.Text = "Search Box:";
            // 
            // txtSearchProd
            // 
            txtSearchProd.Location = new Point(377, 221);
            txtSearchProd.Name = "txtSearchProd";
            txtSearchProd.Size = new Size(255, 26);
            txtSearchProd.TabIndex = 11;
            txtSearchProd.TextChanged += txtSearchProd_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Century Gothic", 10.8F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Black;
            label3.Location = new Point(3, 255);
            label3.Name = "label3";
            label3.Size = new Size(92, 22);
            label3.TabIndex = 10;
            label3.Text = "PRODUCT";
            // 
            // dgvProduct
            // 
            dgvProduct.AllowUserToAddRows = false;
            dgvProduct.BackgroundColor = Color.White;
            dgvProduct.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle19.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle19.BackColor = Color.Black;
            dataGridViewCellStyle19.Font = new Font("Century Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle19.ForeColor = Color.White;
            dataGridViewCellStyle19.SelectionBackColor = SystemColors.Desktop;
            dataGridViewCellStyle19.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle19.WrapMode = DataGridViewTriState.True;
            dgvProduct.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle19;
            dgvProduct.ColumnHeadersHeight = 29;
            dgvProduct.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvProduct.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3, Column3, Column4, Column6, Column7 });
            dataGridViewCellStyle22.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle22.BackColor = Color.Black;
            dataGridViewCellStyle22.Font = new Font("Century Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle22.ForeColor = Color.Black;
            dataGridViewCellStyle22.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle22.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle22.WrapMode = DataGridViewTriState.False;
            dgvProduct.DefaultCellStyle = dataGridViewCellStyle22;
            dgvProduct.Dock = DockStyle.Top;
            dgvProduct.Location = new Point(0, 0);
            dgvProduct.Name = "dgvProduct";
            dataGridViewCellStyle23.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle23.BackColor = Color.Black;
            dataGridViewCellStyle23.Font = new Font("Century Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle23.ForeColor = Color.White;
            dataGridViewCellStyle23.SelectionBackColor = Color.Black;
            dataGridViewCellStyle23.SelectionForeColor = Color.White;
            dataGridViewCellStyle23.WrapMode = DataGridViewTriState.True;
            dgvProduct.RowHeadersDefaultCellStyle = dataGridViewCellStyle23;
            dgvProduct.RowHeadersVisible = false;
            dgvProduct.RowHeadersWidth = 51;
            dataGridViewCellStyle24.BackColor = Color.White;
            dataGridViewCellStyle24.ForeColor = Color.Black;
            dgvProduct.RowsDefaultCellStyle = dataGridViewCellStyle24;
            dgvProduct.RowTemplate.DefaultCellStyle.BackColor = Color.DimGray;
            dgvProduct.RowTemplate.DefaultCellStyle.ForeColor = Color.White;
            dgvProduct.RowTemplate.DefaultCellStyle.SelectionBackColor = Color.DarkGray;
            dgvProduct.RowTemplate.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvProduct.Size = new Size(644, 215);
            dgvProduct.TabIndex = 9;
            dgvProduct.CellClick += dgvProduct_CellClick;
            dgvProduct.CellContentClick += dgvProduct_CellContentClick;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewCellStyle20.BackColor = Color.Black;
            dataGridViewCellStyle20.ForeColor = Color.White;
            dataGridViewTextBoxColumn1.DefaultCellStyle = dataGridViewCellStyle20;
            dataGridViewTextBoxColumn1.HeaderText = "No.";
            dataGridViewTextBoxColumn1.MinimumWidth = 6;
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            dataGridViewTextBoxColumn1.Width = 62;
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewCellStyle21.BackColor = Color.Black;
            dataGridViewCellStyle21.ForeColor = Color.White;
            dataGridViewTextBoxColumn2.DefaultCellStyle = dataGridViewCellStyle21;
            dataGridViewTextBoxColumn2.HeaderText = "Product Id";
            dataGridViewTextBoxColumn2.MinimumWidth = 6;
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            dataGridViewTextBoxColumn2.Width = 111;
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewTextBoxColumn3.HeaderText = "Name";
            dataGridViewTextBoxColumn3.MinimumWidth = 6;
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            dataGridViewTextBoxColumn3.Width = 82;
            // 
            // Column3
            // 
            Column3.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            Column3.HeaderText = "Quantity";
            Column3.MinimumWidth = 6;
            Column3.Name = "Column3";
            Column3.Width = 99;
            // 
            // Column4
            // 
            Column4.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            Column4.HeaderText = "Price";
            Column4.MinimumWidth = 6;
            Column4.Name = "Column4";
            Column4.Width = 74;
            // 
            // Column6
            // 
            Column6.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Column6.HeaderText = "Description";
            Column6.MinimumWidth = 6;
            Column6.Name = "Column6";
            // 
            // Column7
            // 
            Column7.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            Column7.HeaderText = "Category";
            Column7.MinimumWidth = 6;
            Column7.Name = "Column7";
            Column7.Width = 107;
            // 
            // OrderModuleForm
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(961, 612);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Font = new Font("Century Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.None;
            Name = "OrderModuleForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "OrderModuleForm";
            ((System.ComponentModel.ISupportInitialize)pictureBoxClose).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCustomer).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)UDQty).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvProduct).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBoxClose;
        private Label label1;
        private Panel panel1;
        private DataGridView dgvCustomer;
        private Panel panel2;
        private DataGridViewTextBoxColumn Column5;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private Panel panel3;
        private DataGridView dgvProduct;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column6;
        private DataGridViewTextBoxColumn Column7;
        private Label label2;
        private Label label3;
        private TextBox txtSearchCust;
        private TextBox txtSearchProd;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private TextBox txtCName;
        private Label label9;
        private Label label8;
        private TextBox txtTotal;
        private Label label11;
        private Label label10;
        private Label label12;
        private TextBox txtPName;
        private Label label13;
        public Button btnClear;
        public Button btnInsert;
        public Label lblOid;
        public TextBox txtCId;
        public TextBox txtPrice;
        public TextBox txtPId;
        public DateTimePicker dtOrder;
        public NumericUpDown UDQty;
    }
}