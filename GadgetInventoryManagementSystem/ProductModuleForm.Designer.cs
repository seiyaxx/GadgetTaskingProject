namespace GadgetInventoryManagementSystem
{
    partial class ProductModuleForm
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
            pictureBoxClose = new PictureBox();
            label1 = new Label();
            txtPDes = new TextBox();
            label6 = new Label();
            btnClear = new Button();
            btnUpdate = new Button();
            btnSave = new Button();
            label5 = new Label();
            txtPPrice = new TextBox();
            label4 = new Label();
            txtPQty = new TextBox();
            label3 = new Label();
            txtPName = new TextBox();
            label2 = new Label();
            comboCat = new ComboBox();
            lblPid = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxClose).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Black;
            panel1.Controls.Add(pictureBoxClose);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(600, 69);
            panel1.TabIndex = 14;
            // 
            // pictureBoxClose
            // 
            pictureBoxClose.BackColor = Color.Transparent;
            pictureBoxClose.Image = Properties.Resources.Close_Window_3;
            pictureBoxClose.Location = new Point(553, 19);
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
            label1.Size = new Size(150, 22);
            label1.TabIndex = 0;
            label1.Text = "Product Module";
            // 
            // txtPDes
            // 
            txtPDes.Location = new Point(188, 271);
            txtPDes.Name = "txtPDes";
            txtPDes.Size = new Size(356, 26);
            txtPDes.TabIndex = 27;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(91, 274);
            label6.Name = "label6";
            label6.Size = new Size(99, 20);
            label6.TabIndex = 26;
            label6.Text = "Description: ";
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.Black;
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(406, 388);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(94, 29);
            btnClear.TabIndex = 25;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.Black;
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(255, 388);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(94, 29);
            btnUpdate.TabIndex = 24;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.Black;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(100, 388);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(94, 29);
            btnSave.TabIndex = 23;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(103, 326);
            label5.Name = "label5";
            label5.Size = new Size(87, 20);
            label5.TabIndex = 21;
            label5.Text = "Category: ";
            // 
            // txtPPrice
            // 
            txtPPrice.Location = new Point(188, 220);
            txtPPrice.Name = "txtPPrice";
            txtPPrice.Size = new Size(356, 26);
            txtPPrice.TabIndex = 20;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(136, 223);
            label4.Name = "label4";
            label4.Size = new Size(54, 20);
            label4.TabIndex = 19;
            label4.Text = "Price: ";
            // 
            // txtPQty
            // 
            txtPQty.Location = new Point(188, 170);
            txtPQty.Name = "txtPQty";
            txtPQty.Size = new Size(356, 26);
            txtPQty.TabIndex = 18;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(111, 173);
            label3.Name = "label3";
            label3.Size = new Size(79, 20);
            label3.TabIndex = 17;
            label3.Text = "Quantity: ";
            // 
            // txtPName
            // 
            txtPName.Location = new Point(188, 120);
            txtPName.Name = "txtPName";
            txtPName.Size = new Size(356, 26);
            txtPName.TabIndex = 16;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(67, 123);
            label2.Name = "label2";
            label2.Size = new Size(123, 20);
            label2.TabIndex = 15;
            label2.Text = "Product Name: ";
            // 
            // comboCat
            // 
            comboCat.DropDownStyle = ComboBoxStyle.DropDownList;
            comboCat.FormattingEnabled = true;
            comboCat.Location = new Point(188, 323);
            comboCat.Name = "comboCat";
            comboCat.Size = new Size(356, 28);
            comboCat.TabIndex = 28;
            // 
            // lblPid
            // 
            lblPid.AutoSize = true;
            lblPid.Location = new Point(8, 392);
            lblPid.Name = "lblPid";
            lblPid.Size = new Size(86, 20);
            lblPid.TabIndex = 29;
            lblPid.Text = "Product Id";
            lblPid.Visible = false;
            // 
            // ProductModuleForm
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(600, 430);
            Controls.Add(lblPid);
            Controls.Add(comboCat);
            Controls.Add(panel1);
            Controls.Add(txtPDes);
            Controls.Add(label6);
            Controls.Add(btnClear);
            Controls.Add(btnUpdate);
            Controls.Add(btnSave);
            Controls.Add(label5);
            Controls.Add(txtPPrice);
            Controls.Add(label4);
            Controls.Add(txtPQty);
            Controls.Add(label3);
            Controls.Add(txtPName);
            Controls.Add(label2);
            Font = new Font("Century Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.None;
            Name = "ProductModuleForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ProductModuleForm";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxClose).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private PictureBox pictureBoxClose;
        private Label label1;
        public TextBox txtPDes;
        private Label label6;
        public Button btnClear;
        public Button btnUpdate;
        public Button btnSave;
        private Label label5;
        public TextBox txtPPrice;
        private Label label4;
        public TextBox txtPQty;
        private Label label3;
        public TextBox txtPName;
        private Label label2;
        public ComboBox comboCat;
        public Label lblPid;
    }
}