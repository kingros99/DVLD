using System.Drawing;
using System.Windows.Forms;

namespace UI.Applications.Controls
{
    partial class ctrlLocalApplicationFeesDetails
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
            gbApplicationInfo = new GroupBox();
            lblApplicationIDTitle = new Label();
            lblApplicationIDValue = new Label();
            lblLicenseClassTitle = new Label();
            lblLicenseClassValue = new Label();
            lblApplicationDateTitle = new Label();
            lblApplicationDateValue = new Label();
            lblApplicationTypeTitle = new Label();
            lblApplicationTypeValue = new Label();
            lblStatusTitle = new Label();
            lblStatusValue = new Label();
            lblLastStatusDateTitle = new Label();
            lblLastStatusDateValue = new Label();

            gbFees = new GroupBox();
            lblApplicationFeesTitle = new Label();
            lblApplicationFeesValue = new Label();
            lblAppointmentsFeesTitle = new Label();
            lblAppointmentsFeesValue = new Label();
            lblRetakesFeesTitle = new Label();
            lblRetakesFeesValue = new Label();
            lblLicenseIssueFeesTitle = new Label();
            lblLicenseIssueFeesValue = new Label();
            lblAppointmentsCountTitle = new Label();
            lblAppointmentsCountValue = new Label();
            lblRetakesCountTitle = new Label();
            lblRetakesCountValue = new Label();

            panelTotal = new Panel();
            lblTotalPaidTitle = new Label();
            lblTotalPaidValue = new Label();

            gbApplicationInfo.SuspendLayout();
            gbFees.SuspendLayout();
            panelTotal.SuspendLayout();
            SuspendLayout();

            // 
            // gbApplicationInfo
            // 
            gbApplicationInfo.BackColor = Color.White;
            gbApplicationInfo.Controls.Add(lblApplicationIDTitle);
            gbApplicationInfo.Controls.Add(lblApplicationIDValue);
            gbApplicationInfo.Controls.Add(lblLicenseClassTitle);
            gbApplicationInfo.Controls.Add(lblLicenseClassValue);
            gbApplicationInfo.Controls.Add(lblApplicationDateTitle);
            gbApplicationInfo.Controls.Add(lblApplicationDateValue);
            gbApplicationInfo.Controls.Add(lblApplicationTypeTitle);
            gbApplicationInfo.Controls.Add(lblApplicationTypeValue);
            gbApplicationInfo.Controls.Add(lblStatusTitle);
            gbApplicationInfo.Controls.Add(lblStatusValue);
            gbApplicationInfo.Controls.Add(lblLastStatusDateTitle);
            gbApplicationInfo.Controls.Add(lblLastStatusDateValue);
            gbApplicationInfo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            gbApplicationInfo.ForeColor = Color.FromArgb(30, 58, 138); // Deep Navy
            gbApplicationInfo.Location = new Point(15, 15);
            gbApplicationInfo.Name = "gbApplicationInfo";
            gbApplicationInfo.Size = new Size(760, 225);
            gbApplicationInfo.TabIndex = 0;
            gbApplicationInfo.TabStop = false;
            gbApplicationInfo.Text = "Application Information";

            // 
            // Application Info - Titles (Muted Slate Gray)
            // 
            lblApplicationIDTitle.AutoSize = true;
            lblApplicationIDTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblApplicationIDTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblApplicationIDTitle.Location = new Point(25, 35);
            lblApplicationIDTitle.Name = "lblApplicationIDTitle";
            lblApplicationIDTitle.Text = "Application ID";

            lblLicenseClassTitle.AutoSize = true;
            lblLicenseClassTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblLicenseClassTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblLicenseClassTitle.Location = new Point(400, 35);
            lblLicenseClassTitle.Name = "lblLicenseClassTitle";
            lblLicenseClassTitle.Text = "License Class";

            lblApplicationDateTitle.AutoSize = true;
            lblApplicationDateTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblApplicationDateTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblApplicationDateTitle.Location = new Point(25, 98);
            lblApplicationDateTitle.Name = "lblApplicationDateTitle";
            lblApplicationDateTitle.Text = "Application Date";

            lblApplicationTypeTitle.AutoSize = true;
            lblApplicationTypeTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblApplicationTypeTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblApplicationTypeTitle.Location = new Point(400, 98);
            lblApplicationTypeTitle.Name = "lblApplicationTypeTitle";
            lblApplicationTypeTitle.Text = "Application Type";

            lblStatusTitle.AutoSize = true;
            lblStatusTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblStatusTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblStatusTitle.Location = new Point(25, 160);
            lblStatusTitle.Name = "lblStatusTitle";
            lblStatusTitle.Text = "Status";

            lblLastStatusDateTitle.AutoSize = true;
            lblLastStatusDateTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblLastStatusDateTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblLastStatusDateTitle.Location = new Point(400, 160);
            lblLastStatusDateTitle.Name = "lblLastStatusDateTitle";
            lblLastStatusDateTitle.Text = "Last Status Date";

            // 
            // Application Info - Values
            // 
            lblApplicationIDValue.AutoSize = true;
            lblApplicationIDValue.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblApplicationIDValue.ForeColor = Color.FromArgb(29, 78, 216); // Royal Blue for ID
            lblApplicationIDValue.Location = new Point(25, 58);
            lblApplicationIDValue.Name = "lblApplicationIDValue";
            lblApplicationIDValue.Text = "45";

            lblLicenseClassValue.AutoSize = true;
            lblLicenseClassValue.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblLicenseClassValue.ForeColor = Color.FromArgb(15, 23, 42); // Dark Slate
            lblLicenseClassValue.Location = new Point(400, 58);
            lblLicenseClassValue.Name = "lblLicenseClassValue";
            lblLicenseClassValue.Text = "Class 3: Ordinary Driving License";

            lblApplicationDateValue.AutoSize = true;
            lblApplicationDateValue.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
            lblApplicationDateValue.ForeColor = Color.FromArgb(51, 65, 85);
            lblApplicationDateValue.Location = new Point(25, 121);
            lblApplicationDateValue.Name = "lblApplicationDateValue";
            lblApplicationDateValue.Text = "02/10/2026";

            lblApplicationTypeValue.AutoSize = true;
            lblApplicationTypeValue.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
            lblApplicationTypeValue.ForeColor = Color.FromArgb(15, 23, 42);
            lblApplicationTypeValue.Location = new Point(400, 121);
            lblApplicationTypeValue.Name = "lblApplicationTypeValue";
            lblApplicationTypeValue.Text = "New Local Driving License";

            lblStatusValue.AutoSize = true;
            lblStatusValue.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblStatusValue.ForeColor = Color.FromArgb(22, 163, 74); // Emerald Green for Completed
            lblStatusValue.Location = new Point(25, 183);
            lblStatusValue.Name = "lblStatusValue";
            lblStatusValue.Text = "Completed";

            lblLastStatusDateValue.AutoSize = true;
            lblLastStatusDateValue.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
            lblLastStatusDateValue.ForeColor = Color.FromArgb(51, 65, 85);
            lblLastStatusDateValue.Location = new Point(400, 183);
            lblLastStatusDateValue.Name = "lblLastStatusDateValue";
            lblLastStatusDateValue.Text = "02/10/2026";

            // 
            // gbFees
            // 
            gbFees.BackColor = Color.White;
            gbFees.Controls.Add(lblApplicationFeesTitle);
            gbFees.Controls.Add(lblApplicationFeesValue);
            gbFees.Controls.Add(lblAppointmentsFeesTitle);
            gbFees.Controls.Add(lblAppointmentsFeesValue);
            gbFees.Controls.Add(lblRetakesFeesTitle);
            gbFees.Controls.Add(lblRetakesFeesValue);
            gbFees.Controls.Add(lblLicenseIssueFeesTitle);
            gbFees.Controls.Add(lblLicenseIssueFeesValue);
            gbFees.Controls.Add(lblAppointmentsCountTitle);
            gbFees.Controls.Add(lblAppointmentsCountValue);
            gbFees.Controls.Add(lblRetakesCountTitle);
            gbFees.Controls.Add(lblRetakesCountValue);
            gbFees.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            gbFees.ForeColor = Color.FromArgb(30, 58, 138); // Deep Navy
            gbFees.Location = new Point(15, 255);
            gbFees.Name = "gbFees";
            gbFees.Size = new Size(760, 225);
            gbFees.TabIndex = 1;
            gbFees.TabStop = false;
            gbFees.Text = "Fees & Breakdown";

            // 
            // Fee Titles
            // 
            lblApplicationFeesTitle.AutoSize = true;
            lblApplicationFeesTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblApplicationFeesTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblApplicationFeesTitle.Location = new Point(25, 35);
            lblApplicationFeesTitle.Name = "lblApplicationFeesTitle";
            lblApplicationFeesTitle.Text = "Application Fees";

            lblAppointmentsFeesTitle.AutoSize = true;
            lblAppointmentsFeesTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblAppointmentsFeesTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblAppointmentsFeesTitle.Location = new Point(400, 35);
            lblAppointmentsFeesTitle.Name = "lblAppointmentsFeesTitle";
            lblAppointmentsFeesTitle.Text = "Appointments Fees";

            lblRetakesFeesTitle.AutoSize = true;
            lblRetakesFeesTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblRetakesFeesTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblRetakesFeesTitle.Location = new Point(25, 98);
            lblRetakesFeesTitle.Name = "lblRetakesFeesTitle";
            lblRetakesFeesTitle.Text = "Retakes Fees";

            lblLicenseIssueFeesTitle.AutoSize = true;
            lblLicenseIssueFeesTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblLicenseIssueFeesTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblLicenseIssueFeesTitle.Location = new Point(400, 98);
            lblLicenseIssueFeesTitle.Name = "lblLicenseIssueFeesTitle";
            lblLicenseIssueFeesTitle.Text = "License Issue Fees";

            // 
            // Fee Values
            // 
            lblApplicationFeesValue.AutoSize = true;
            lblApplicationFeesValue.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            lblApplicationFeesValue.ForeColor = Color.FromArgb(3, 105, 161); // Ocean Blue
            lblApplicationFeesValue.Location = new Point(25, 58);
            lblApplicationFeesValue.Name = "lblApplicationFeesValue";
            lblApplicationFeesValue.Text = "50.00";

            lblAppointmentsFeesValue.AutoSize = true;
            lblAppointmentsFeesValue.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            lblAppointmentsFeesValue.ForeColor = Color.FromArgb(3, 105, 161);
            lblAppointmentsFeesValue.Location = new Point(400, 58);
            lblAppointmentsFeesValue.Name = "lblAppointmentsFeesValue";
            lblAppointmentsFeesValue.Text = "150.00";

            lblRetakesFeesValue.AutoSize = true;
            lblRetakesFeesValue.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            lblRetakesFeesValue.ForeColor = Color.FromArgb(217, 119, 6); // Amber for Retake Fees
            lblRetakesFeesValue.Location = new Point(25, 121);
            lblRetakesFeesValue.Name = "lblRetakesFeesValue";
            lblRetakesFeesValue.Text = "50.00";

            lblLicenseIssueFeesValue.AutoSize = true;
            lblLicenseIssueFeesValue.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            lblLicenseIssueFeesValue.ForeColor = Color.FromArgb(3, 105, 161);
            lblLicenseIssueFeesValue.Location = new Point(400, 121);
            lblLicenseIssueFeesValue.Name = "lblLicenseIssueFeesValue";
            lblLicenseIssueFeesValue.Text = "200.00";

            // 
            // Counts
            // 
            lblAppointmentsCountTitle.AutoSize = true;
            lblAppointmentsCountTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblAppointmentsCountTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblAppointmentsCountTitle.Location = new Point(25, 160);
            lblAppointmentsCountTitle.Name = "lblAppointmentsCountTitle";
            lblAppointmentsCountTitle.Text = "Appointments Count";

            lblAppointmentsCountValue.AutoSize = true;
            lblAppointmentsCountValue.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblAppointmentsCountValue.ForeColor = Color.FromArgb(15, 23, 42);
            lblAppointmentsCountValue.Location = new Point(25, 183);
            lblAppointmentsCountValue.Name = "lblAppointmentsCountValue";
            lblAppointmentsCountValue.Text = "4";

            lblRetakesCountTitle.AutoSize = true;
            lblRetakesCountTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblRetakesCountTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblRetakesCountTitle.Location = new Point(400, 160);
            lblRetakesCountTitle.Name = "lblRetakesCountTitle";
            lblRetakesCountTitle.Text = "Retakes Count";

            lblRetakesCountValue.AutoSize = true;
            lblRetakesCountValue.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblRetakesCountValue.ForeColor = Color.FromArgb(217, 119, 6); // Amber for Retakes Count
            lblRetakesCountValue.Location = new Point(400, 183);
            lblRetakesCountValue.Name = "lblRetakesCountValue";
            lblRetakesCountValue.Text = "1";

            // 
            // panelTotal
            // 
            panelTotal.BackColor = Color.FromArgb(236, 253, 245); // Soft Mint Green
            panelTotal.BorderStyle = BorderStyle.FixedSingle;
            panelTotal.Controls.Add(lblTotalPaidTitle);
            panelTotal.Controls.Add(lblTotalPaidValue);
            panelTotal.Location = new Point(15, 495);
            panelTotal.Name = "panelTotal";
            panelTotal.Size = new Size(760, 105);
            panelTotal.TabIndex = 2;

            // 
            // lblTotalPaidTitle
            // 
            lblTotalPaidTitle.AutoSize = false;
            lblTotalPaidTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTotalPaidTitle.ForeColor = Color.FromArgb(6, 95, 70); // Deep Forest Green
            lblTotalPaidTitle.Location = new Point(0, 14);
            lblTotalPaidTitle.Name = "lblTotalPaidTitle";
            lblTotalPaidTitle.Size = new Size(760, 26);
            lblTotalPaidTitle.Text = "TOTAL PAID";
            lblTotalPaidTitle.TextAlign = ContentAlignment.MiddleCenter;

            // 
            // lblTotalPaidValue
            // 
            lblTotalPaidValue.AutoSize = false;
            lblTotalPaidValue.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTotalPaidValue.ForeColor = Color.FromArgb(5, 150, 105); // Vibrant Emerald
            lblTotalPaidValue.Location = new Point(0, 42);
            lblTotalPaidValue.Name = "lblTotalPaidValue";
            lblTotalPaidValue.Size = new Size(760, 50);
            lblTotalPaidValue.Text = "450.00";
            lblTotalPaidValue.TextAlign = ContentAlignment.MiddleCenter;

            // 
            // ctrlLocalApplicationFeesDetails
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252); // Light Slate Background
            Controls.Add(panelTotal);
            Controls.Add(gbFees);
            Controls.Add(gbApplicationInfo);
            Name = "ctrlLocalApplicationFeesDetails";
            Size = new Size(790, 615);

            gbApplicationInfo.ResumeLayout(false);
            gbApplicationInfo.PerformLayout();
            gbFees.ResumeLayout(false);
            gbFees.PerformLayout();
            panelTotal.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox gbApplicationInfo;

        private Label lblApplicationIDTitle;
        private Label lblApplicationIDValue;
        private Label lblLicenseClassTitle;
        private Label lblLicenseClassValue;
        private Label lblApplicationDateTitle;
        private Label lblApplicationDateValue;
        private Label lblApplicationTypeTitle;
        private Label lblApplicationTypeValue;
        private Label lblStatusTitle;
        private Label lblStatusValue;
        private Label lblLastStatusDateTitle;
        private Label lblLastStatusDateValue;

        private GroupBox gbFees;

        private Label lblApplicationFeesTitle;
        private Label lblApplicationFeesValue;
        private Label lblAppointmentsFeesTitle;
        private Label lblAppointmentsFeesValue;
        private Label lblRetakesFeesTitle;
        private Label lblRetakesFeesValue;
        private Label lblLicenseIssueFeesTitle;
        private Label lblLicenseIssueFeesValue;
        private Label lblAppointmentsCountTitle;
        private Label lblAppointmentsCountValue;
        private Label lblRetakesCountTitle;
        private Label lblRetakesCountValue;

        private Panel panelTotal;
        private Label lblTotalPaidTitle;
        private Label lblTotalPaidValue;
    }
}