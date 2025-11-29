namespace GadgetInventoryManagementSystem
{
    partial class CustomerModuleForm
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
            btnClear = new Button();
            btnUpdate = new Button();
            btnSave = new Button();
            txtCPhone = new TextBox();
            label5 = new Label();
            txtCName = new TextBox();
            label2 = new Label();
            lblCId = new Label();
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
            label1.Size = new Size(167, 22);
            label1.TabIndex = 0;
            label1.Text = "Customer Module";
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.Black;
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(406, 392);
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
            btnUpdate.Location = new Point(255, 392);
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
            btnSave.Location = new Point(100, 392);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(94, 29);
            btnSave.TabIndex = 23;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // txtCPhone
            // 
            txtCPhone.Location = new Point(188, 177);
            txtCPhone.Name = "txtCPhone";
            txtCPhone.Size = new Size(356, 26);
            txtCPhone.TabIndex = 22;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(124, 180);
            label5.Name = "label5";
            label5.Size = new Size(64, 20);
            label5.TabIndex = 21;
            label5.Text = "Phone: ";
            // 
            // txtCName
            // 
            txtCName.Location = new Point(188, 124);
            txtCName.Name = "txtCName";
            txtCName.Size = new Size(356, 26);
            txtCName.TabIndex = 16;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(126, 127);
            label2.Name = "label2";
            label2.Size = new Size(61, 20);
            label2.TabIndex = 15;
            label2.Text = "Name: ";
            // 
            // lblCId
            // 
            lblCId.AutoSize = true;
            lblCId.Location = new Point(-1, 395);
            lblCId.Name = "lblCId";
            lblCId.Size = new Size(98, 20);
            lblCId.TabIndex = 26;
            lblCId.Text = "Customer Id";
            lblCId.Visible = false;
            // 
            // CustomerModuleForm
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(600, 430);
            Controls.Add(lblCId);
            Controls.Add(panel1);
            Controls.Add(btnClear);
            Controls.Add(btnUpdate);
            Controls.Add(btnSave);
            Controls.Add(txtCPhone);
            Controls.Add(label5);
            Controls.Add(txtCName);
            Controls.Add(label2);
            Font = new Font("Century Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.None;
            Name = "CustomerModuleForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CustomerModuleForm";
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
        public Button btnClear;
        public Button btnUpdate;
        public Button btnSave;
        public TextBox txtCPhone;
        private Label label5;
        public TextBox txtCName;
        private Label label2;
        public Label lblCId;
    }
}