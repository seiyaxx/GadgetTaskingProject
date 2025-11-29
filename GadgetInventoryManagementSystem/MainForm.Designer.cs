namespace GadgetInventoryManagementSystem
{
    partial class MainForm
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
            panel1 = new Panel();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label2 = new Label();
            btnOrder = new CustomerButton();
            btnCustomer = new CustomerButton();
            btnCategory = new CustomerButton();
            btnUser = new CustomerButton();
            btnProduct = new CustomerButton();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            label3 = new Label();
            panel2 = new Panel();
            panelMain = new Panel();
            pictureBox2 = new PictureBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)btnOrder).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btnCustomer).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btnCategory).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btnUser).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btnProduct).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panelMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Black;
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(btnOrder);
            panel1.Controls.Add(btnCustomer);
            panel1.Controls.Add(btnCategory);
            panel1.Controls.Add(btnUser);
            panel1.Controls.Add(btnProduct);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(label3);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1103, 115);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.ForeColor = Color.White;
            label7.Location = new Point(401, 90);
            label7.Name = "label7";
            label7.Size = new Size(96, 20);
            label7.TabIndex = 20;
            label7.Text = "CUSTOMERS";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.ForeColor = Color.White;
            label6.Location = new Point(500, 90);
            label6.Name = "label6";
            label6.Size = new Size(100, 20);
            label6.TabIndex = 19;
            label6.Text = "CATEGORIES";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.White;
            label5.Location = new Point(626, 90);
            label5.Name = "label5";
            label5.Size = new Size(51, 20);
            label5.TabIndex = 18;
            label5.Text = "USERS";
            label5.Click += label5_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.White;
            label4.Location = new Point(719, 90);
            label4.Name = "label4";
            label4.Size = new Size(66, 20);
            label4.TabIndex = 17;
            label4.Text = "ORDERS";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.White;
            label2.Location = new Point(305, 90);
            label2.Name = "label2";
            label2.Size = new Size(86, 20);
            label2.TabIndex = 16;
            label2.Text = "PRODUCTS";
            // 
            // btnOrder
            // 
            btnOrder.Image = Properties.Resources.Purchase_Order;
            btnOrder.ImageHover = Properties.Resources.Purchase_Order_2;
            btnOrder.ImageNormal = Properties.Resources.Purchase_Order;
            btnOrder.Location = new Point(724, 42);
            btnOrder.Name = "btnOrder";
            btnOrder.Size = new Size(57, 51);
            btnOrder.SizeMode = PictureBoxSizeMode.Zoom;
            btnOrder.TabIndex = 15;
            btnOrder.TabStop = false;
            btnOrder.Click += btnOrder_Click;
            // 
            // btnCustomer
            // 
            btnCustomer.Image = Properties.Resources.Conference_Foreground_Selected;
            btnCustomer.ImageHover = Properties.Resources.Staff;
            btnCustomer.ImageNormal = Properties.Resources.Conference_Foreground_Selected;
            btnCustomer.Location = new Point(421, 42);
            btnCustomer.Name = "btnCustomer";
            btnCustomer.Size = new Size(57, 51);
            btnCustomer.SizeMode = PictureBoxSizeMode.Zoom;
            btnCustomer.TabIndex = 14;
            btnCustomer.TabStop = false;
            btnCustomer.Click += btnCustomer_Click;
            // 
            // btnCategory
            // 
            btnCategory.Image = Properties.Resources.Category;
            btnCategory.ImageHover = Properties.Resources.Category_2;
            btnCategory.ImageNormal = Properties.Resources.Category;
            btnCategory.Location = new Point(522, 42);
            btnCategory.Name = "btnCategory";
            btnCategory.Size = new Size(57, 51);
            btnCategory.SizeMode = PictureBoxSizeMode.Zoom;
            btnCategory.TabIndex = 13;
            btnCategory.TabStop = false;
            btnCategory.Click += btnCategory_Click;
            // 
            // btnUser
            // 
            btnUser.Image = Properties.Resources.People;
            btnUser.ImageHover = Properties.Resources.People_2;
            btnUser.ImageNormal = Properties.Resources.People;
            btnUser.Location = new Point(623, 42);
            btnUser.Name = "btnUser";
            btnUser.Size = new Size(57, 51);
            btnUser.SizeMode = PictureBoxSizeMode.Zoom;
            btnUser.TabIndex = 12;
            btnUser.TabStop = false;
            btnUser.Click += btnUser_Click;
            // 
            // btnProduct
            // 
            btnProduct.Image = Properties.Resources.Product;
            btnProduct.ImageHover = Properties.Resources.Open_Box;
            btnProduct.ImageNormal = Properties.Resources.Product;
            btnProduct.Location = new Point(320, 42);
            btnProduct.Name = "btnProduct";
            btnProduct.Size = new Size(57, 51);
            btnProduct.SizeMode = PictureBoxSizeMode.Zoom;
            btnProduct.TabIndex = 11;
            btnProduct.TabStop = false;
            btnProduct.Click += btnProduct_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources._1000152059;
            pictureBox1.Location = new Point(3, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(125, 115);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 10;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.White;
            label1.Location = new Point(431, 20);
            label1.Name = "label1";
            label1.Size = new Size(238, 20);
            label1.TabIndex = 9;
            label1.Text = "Inventory Management System";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.White;
            label3.Location = new Point(503, 0);
            label3.Name = "label3";
            label3.Size = new Size(105, 20);
            label3.TabIndex = 8;
            label3.Text = "GadgetTrack";
            // 
            // panel2
            // 
            panel2.BackColor = Color.Black;
            panel2.Dock = DockStyle.Bottom;
            panel2.Location = new Point(0, 486);
            panel2.Name = "panel2";
            panel2.Size = new Size(1103, 21);
            panel2.TabIndex = 1;
            // 
            // panelMain
            // 
            panelMain.BackColor = Color.White;
            panelMain.Controls.Add(pictureBox2);
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(0, 115);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(1103, 371);
            panelMain.TabIndex = 2;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.Opening_GadgetTrack;
            pictureBox2.Location = new Point(105, 22);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(910, 330);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 0;
            pictureBox2.TabStop = false;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1103, 507);
            Controls.Add(panelMain);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Font = new Font("Century Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MainForm";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)btnOrder).EndInit();
            ((System.ComponentModel.ISupportInitialize)btnCustomer).EndInit();
            ((System.ComponentModel.ISupportInitialize)btnCategory).EndInit();
            ((System.ComponentModel.ISupportInitialize)btnUser).EndInit();
            ((System.ComponentModel.ISupportInitialize)btnProduct).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panelMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Panel panelMain;
        private Label label3;
        private Label label1;
        private PictureBox pictureBox1;
        private CustomerButton btnProduct;
        private CustomerButton btnCustomer;
        private CustomerButton btnCategory;
        private CustomerButton btnUser;
        private CustomerButton btnOrder;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label2;
        private PictureBox pictureBox2;
    }
}