using System.Drawing;
using System.Windows.Forms;
using System.Xml.Linq;

namespace UI.Applications.International_License
{
    partial class ctrlInternationalLicensePaidFees
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            panelFees = new Panel();
            lblPaidFeesTitle = new Label();
            lblPaidFeesValue = new Label();

            panelFees.SuspendLayout();
            SuspendLayout();

            // 
            // panelFees
            // 
            panelFees.BackColor = Color.FromArgb(236, 253, 245); // Soft Mint Green
            panelFees.BorderStyle = BorderStyle.FixedSingle;
            panelFees.Controls.Add(lblPaidFeesTitle);
            panelFees.Controls.Add(lblPaidFeesValue);
            panelFees.Location = new Point(15, 15);
            panelFees.Name = "panelFees";
            panelFees.Size = new Size(430, 105);
            panelFees.TabIndex = 0;

            // 
            // lblPaidFeesTitle
            // 
            lblPaidFeesTitle.AutoSize = false;
            lblPaidFeesTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblPaidFeesTitle.ForeColor = Color.FromArgb(6, 95, 70); // Deep Forest Green
            lblPaidFeesTitle.Location = new Point(0, 14);
            lblPaidFeesTitle.Name = "lblPaidFeesTitle";
            lblPaidFeesTitle.Size = new Size(430, 26);
            lblPaidFeesTitle.Text = "INTERNATIONAL LICENSE FEES";
            lblPaidFeesTitle.TextAlign = ContentAlignment.MiddleCenter;

            // 
            // lblPaidFeesValue
            // 
            lblPaidFeesValue.AutoSize = false;
            lblPaidFeesValue.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblPaidFeesValue.ForeColor = Color.FromArgb(5, 150, 105); // Vibrant Emerald
            lblPaidFeesValue.Location = new Point(0, 42);
            lblPaidFeesValue.Name = "lblPaidFeesValue";
            lblPaidFeesValue.Size = new Size(430, 50);
            lblPaidFeesValue.Text = "515.00";
            lblPaidFeesValue.TextAlign = ContentAlignment.MiddleCenter;

            // 
            // ctrlInternationalLicensePaidFees
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252); // Light Slate Background
            Controls.Add(panelFees);
            Name = "ctrlInternationalLicensePaidFees";
            Size = new Size(460, 135);

            panelFees.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelFees;
        private Label lblPaidFeesTitle;
        private Label lblPaidFeesValue;
    }
}