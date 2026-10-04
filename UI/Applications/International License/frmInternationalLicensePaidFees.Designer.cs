namespace UI.Applications.International_License
{
    partial class frmInternationalLicensePaidFees
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            ctrlInternationalLicensePaidFees1 = new ctrlInternationalLicensePaidFees();
            SuspendLayout();
            // 
            // ctrlInternationalLicensePaidFees1
            // 
            ctrlInternationalLicensePaidFees1.BackColor = Color.White;
            ctrlInternationalLicensePaidFees1.Location = new Point(-27, -26);
            ctrlInternationalLicensePaidFees1.Margin = new Padding(3, 4, 3, 4);
            ctrlInternationalLicensePaidFees1.Name = "ctrlInternationalLicensePaidFees1";
            ctrlInternationalLicensePaidFees1.Size = new Size(502, 165);
            ctrlInternationalLicensePaidFees1.TabIndex = 0;
            // 
            // frmInternationalLicensePaidFees
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(475, 124);
            Controls.Add(ctrlInternationalLicensePaidFees1);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "frmInternationalLicensePaidFees";
            StartPosition = FormStartPosition.CenterParent;
            Text = "International License Fees";
            Load += frmInternationalLicensePaidFees_Load;
            ResumeLayout(false);
        }

        private ctrlInternationalLicensePaidFees ctrlInternationalLicensePaidFees1;
    }
}
