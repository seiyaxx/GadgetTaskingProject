using System.ComponentModel;
using System.Windows.Forms;

namespace GadgetInventoryManagementSystem
{
    public partial class CustomerButton : PictureBox
    {
        private IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code
        private void InitializeComponent()
        {
            ((ISupportInitialize)this).BeginInit();
            SuspendLayout();
            // 
            // CustomerButton
            // 
            MouseLeave += CustomerButton_MouseLeave;
            MouseHover += CustomerButton_MouseHover;
            ((ISupportInitialize)this).EndInit();
            ResumeLayout(false);
        }
        #endregion
    }
}
