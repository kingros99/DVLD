using System.ComponentModel;

namespace UI.Applications.International_License
{
    partial class frmNewInternationalLicenseApplication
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
            lblTitle = new Label();
            gpApplicationInfo = new GroupBox();
            pictureBox8 = new PictureBox();
            lblLocalLicenseID = new Label();
            label12 = new Label();
            pictureBox7 = new PictureBox();
            lblInternationalLicenseID = new Label();
            label10 = new Label();
            lblExpirationDate = new Label();
            pictureBox6 = new PictureBox();
            label8 = new Label();
            lblIssueDate = new Label();
            pictureBox5 = new PictureBox();
            label6 = new Label();
            pictureBox2 = new PictureBox();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            lblCreatedByUser = new Label();
            lblFees = new Label();
            label2 = new Label();
            pictureBox3 = new PictureBox();
            lblApplicationDate = new Label();
            pictureBox4 = new PictureBox();
            label5 = new Label();
            lblApplicationID = new Label();
            label4 = new Label();
            btnClose = new Button();
            btnIssueLicense = new Button();
            llShowLicenseHistory = new LinkLabel();
            llShowLicenseInfo = new LinkLabel();
            ctrlDriverLicenseInfoWithFilter2 = new UI.Licenses.ctrlDriverLicenseInfoWithFilter();
            gpApplicationInfo.SuspendLayout();
            ((ISupportInitialize)pictureBox8).BeginInit();
            ((ISupportInitialize)pictureBox7).BeginInit();
            ((ISupportInitialize)pictureBox6).BeginInit();
            ((ISupportInitialize)pictureBox5).BeginInit();
            ((ISupportInitialize)pictureBox2).BeginInit();
            ((ISupportInitialize)pictureBox1).BeginInit();
            ((ISupportInitialize)pictureBox3).BeginInit();
            ((ISupportInitialize)pictureBox4).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Microsoft Sans Serif", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(192, 0, 0);
            lblTitle.Location = new Point(12, 22);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(875, 39);
            lblTitle.TabIndex = 123;
            lblTitle.Text = "International License Application";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // gpApplicationInfo
            // 
            gpApplicationInfo.Controls.Add(pictureBox8);
            gpApplicationInfo.Controls.Add(lblLocalLicenseID);
            gpApplicationInfo.Controls.Add(label12);
            gpApplicationInfo.Controls.Add(pictureBox7);
            gpApplicationInfo.Controls.Add(lblInternationalLicenseID);
            gpApplicationInfo.Controls.Add(label10);
            gpApplicationInfo.Controls.Add(lblExpirationDate);
            gpApplicationInfo.Controls.Add(pictureBox6);
            gpApplicationInfo.Controls.Add(label8);
            gpApplicationInfo.Controls.Add(lblIssueDate);
            gpApplicationInfo.Controls.Add(pictureBox5);
            gpApplicationInfo.Controls.Add(label6);
            gpApplicationInfo.Controls.Add(pictureBox2);
            gpApplicationInfo.Controls.Add(pictureBox1);
            gpApplicationInfo.Controls.Add(label1);
            gpApplicationInfo.Controls.Add(lblCreatedByUser);
            gpApplicationInfo.Controls.Add(lblFees);
            gpApplicationInfo.Controls.Add(label2);
            gpApplicationInfo.Controls.Add(pictureBox3);
            gpApplicationInfo.Controls.Add(lblApplicationDate);
            gpApplicationInfo.Controls.Add(pictureBox4);
            gpApplicationInfo.Controls.Add(label5);
            gpApplicationInfo.Controls.Add(lblApplicationID);
            gpApplicationInfo.Controls.Add(label4);
            gpApplicationInfo.Location = new Point(12, 509);
            gpApplicationInfo.Name = "gpApplicationInfo";
            gpApplicationInfo.Size = new Size(905, 184);
            gpApplicationInfo.TabIndex = 172;
            gpApplicationInfo.TabStop = false;
            gpApplicationInfo.Text = "Application Info";
            // 
            // pictureBox8
            // 
            pictureBox8.Image = Properties.Resources.LocalDriving_License;
            pictureBox8.Location = new Point(581, 72);
            pictureBox8.Name = "pictureBox8";
            pictureBox8.Size = new Size(31, 26);
            pictureBox8.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox8.TabIndex = 195;
            pictureBox8.TabStop = false;
            // 
            // lblLocalLicenseID
            // 
            lblLocalLicenseID.AutoSize = true;
            lblLocalLicenseID.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLocalLicenseID.Location = new Point(619, 72);
            lblLocalLicenseID.Margin = new Padding(4, 0, 4, 0);
            lblLocalLicenseID.Name = "lblLocalLicenseID";
            lblLocalLicenseID.Size = new Size(62, 25);
            lblLocalLicenseID.TabIndex = 194;
            lblLocalLicenseID.Text = "[???]";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.Location = new Point(397, 72);
            label12.Margin = new Padding(4, 0, 4, 0);
            label12.Name = "label12";
            label12.Size = new Size(179, 25);
            label12.TabIndex = 193;
            label12.Text = "Local License ID:";
            // 
            // pictureBox7
            // 
            pictureBox7.Image = Properties.Resources.International_32;
            pictureBox7.Location = new Point(581, 40);
            pictureBox7.Name = "pictureBox7";
            pictureBox7.Size = new Size(31, 26);
            pictureBox7.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox7.TabIndex = 192;
            pictureBox7.TabStop = false;
            // 
            // lblInternationalLicenseID
            // 
            lblInternationalLicenseID.AutoSize = true;
            lblInternationalLicenseID.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblInternationalLicenseID.Location = new Point(619, 40);
            lblInternationalLicenseID.Margin = new Padding(4, 0, 4, 0);
            lblInternationalLicenseID.Name = "lblInternationalLicenseID";
            lblInternationalLicenseID.Size = new Size(62, 25);
            lblInternationalLicenseID.TabIndex = 191;
            lblInternationalLicenseID.Text = "[???]";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(410, 40);
            label10.Margin = new Padding(4, 0, 4, 0);
            label10.Name = "label10";
            label10.Size = new Size(151, 25);
            label10.TabIndex = 190;
            label10.Text = "I.L.License ID:";
            // 
            // lblExpirationDate
            // 
            lblExpirationDate.AutoSize = true;
            lblExpirationDate.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblExpirationDate.Location = new Point(619, 104);
            lblExpirationDate.Margin = new Padding(4, 0, 4, 0);
            lblExpirationDate.Name = "lblExpirationDate";
            lblExpirationDate.Size = new Size(136, 25);
            lblExpirationDate.TabIndex = 189;
            lblExpirationDate.Text = "[??/??/????]";
            // 
            // pictureBox6
            // 
            pictureBox6.Image = Properties.Resources.Calendar_32;
            pictureBox6.Location = new Point(581, 104);
            pictureBox6.Name = "pictureBox6";
            pictureBox6.Size = new Size(31, 26);
            pictureBox6.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox6.TabIndex = 188;
            pictureBox6.TabStop = false;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(410, 104);
            label8.Margin = new Padding(4, 0, 4, 0);
            label8.Name = "label8";
            label8.Size = new Size(166, 25);
            label8.TabIndex = 187;
            label8.Text = "Expiration Date:";
            // 
            // lblIssueDate
            // 
            lblIssueDate.AutoSize = true;
            lblIssueDate.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblIssueDate.Location = new Point(225, 104);
            lblIssueDate.Margin = new Padding(4, 0, 4, 0);
            lblIssueDate.Name = "lblIssueDate";
            lblIssueDate.Size = new Size(136, 25);
            lblIssueDate.TabIndex = 186;
            lblIssueDate.Text = "[??/??/????]";
            // 
            // pictureBox5
            // 
            pictureBox5.Image = Properties.Resources.Calendar_32;
            pictureBox5.Location = new Point(186, 104);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(31, 26);
            pictureBox5.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox5.TabIndex = 185;
            pictureBox5.TabStop = false;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(16, 104);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(122, 25);
            label6.TabIndex = 184;
            label6.Text = "Issue Date:";
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.Number_32;
            pictureBox2.Location = new Point(187, 40);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(31, 26);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 183;
            pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.User_32__2;
            pictureBox1.Location = new Point(581, 136);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(31, 26);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 182;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(410, 136);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(127, 25);
            label1.TabIndex = 181;
            label1.Text = "Created By:";
            // 
            // lblCreatedByUser
            // 
            lblCreatedByUser.AutoSize = true;
            lblCreatedByUser.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCreatedByUser.Location = new Point(619, 136);
            lblCreatedByUser.Margin = new Padding(4, 0, 4, 0);
            lblCreatedByUser.Name = "lblCreatedByUser";
            lblCreatedByUser.Size = new Size(74, 25);
            lblCreatedByUser.TabIndex = 180;
            lblCreatedByUser.Text = "[????]";
            // 
            // lblFees
            // 
            lblFees.AutoSize = true;
            lblFees.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFees.Location = new Point(225, 136);
            lblFees.Margin = new Padding(4, 0, 4, 0);
            lblFees.Name = "lblFees";
            lblFees.Size = new Size(62, 25);
            lblFees.TabIndex = 179;
            lblFees.Text = "[$$$]";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(16, 136);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(67, 25);
            label2.TabIndex = 177;
            label2.Text = "Fees:";
            // 
            // pictureBox3
            // 
            pictureBox3.Image = Properties.Resources.money_32;
            pictureBox3.Location = new Point(187, 136);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(31, 26);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 178;
            pictureBox3.TabStop = false;
            // 
            // lblApplicationDate
            // 
            lblApplicationDate.AutoSize = true;
            lblApplicationDate.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblApplicationDate.Location = new Point(225, 72);
            lblApplicationDate.Margin = new Padding(4, 0, 4, 0);
            lblApplicationDate.Name = "lblApplicationDate";
            lblApplicationDate.Size = new Size(136, 25);
            lblApplicationDate.TabIndex = 176;
            lblApplicationDate.Text = "[??/??/????]";
            // 
            // pictureBox4
            // 
            pictureBox4.Image = Properties.Resources.Calendar_32;
            pictureBox4.Location = new Point(187, 72);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(31, 26);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 175;
            pictureBox4.TabStop = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(16, 72);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(177, 25);
            label5.TabIndex = 174;
            label5.Text = "Application Date:";
            // 
            // lblApplicationID
            // 
            lblApplicationID.AutoSize = true;
            lblApplicationID.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblApplicationID.Location = new Point(225, 40);
            lblApplicationID.Margin = new Padding(4, 0, 4, 0);
            lblApplicationID.Name = "lblApplicationID";
            lblApplicationID.Size = new Size(62, 25);
            lblApplicationID.TabIndex = 173;
            lblApplicationID.Text = "[???]";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(16, 40);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(183, 25);
            label4.TabIndex = 172;
            label4.Text = "I.L.Application ID:";
            // 
            // btnClose
            // 
            btnClose.DialogResult = DialogResult.Cancel;
            btnClose.FlatStyle = FlatStyle.Popup;
            btnClose.Image = Properties.Resources.Close_32;
            btnClose.ImageAlign = ContentAlignment.MiddleLeft;
            btnClose.Location = new Point(658, 701);
            btnClose.Margin = new Padding(4, 5, 4, 5);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(126, 37);
            btnClose.TabIndex = 174;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // btnIssueLicense
            // 
            btnIssueLicense.Enabled = false;
            btnIssueLicense.FlatStyle = FlatStyle.Flat;
            btnIssueLicense.Image = Properties.Resources.International_32;
            btnIssueLicense.ImageAlign = ContentAlignment.MiddleLeft;
            btnIssueLicense.Location = new Point(791, 701);
            btnIssueLicense.Name = "btnIssueLicense";
            btnIssueLicense.Size = new Size(126, 37);
            btnIssueLicense.TabIndex = 175;
            btnIssueLicense.Text = "Issue";
            btnIssueLicense.UseVisualStyleBackColor = true;
            btnIssueLicense.Click += btnIssueLicense_Click;
            // 
            // llShowLicenseHistory
            // 
            llShowLicenseHistory.AutoSize = true;
            llShowLicenseHistory.Enabled = false;
            llShowLicenseHistory.Location = new Point(32, 703);
            llShowLicenseHistory.Name = "llShowLicenseHistory";
            llShowLicenseHistory.Size = new Size(210, 25);
            llShowLicenseHistory.TabIndex = 176;
            llShowLicenseHistory.TabStop = true;
            llShowLicenseHistory.Text = "Show Licenses History";
            llShowLicenseHistory.LinkClicked += llShowLicenseHistory_LinkClicked;
            // 
            // llShowLicenseInfo
            // 
            llShowLicenseInfo.AutoSize = true;
            llShowLicenseInfo.Enabled = false;
            llShowLicenseInfo.Location = new Point(257, 703);
            llShowLicenseInfo.Name = "llShowLicenseInfo";
            llShowLicenseInfo.Size = new Size(172, 25);
            llShowLicenseInfo.TabIndex = 177;
            llShowLicenseInfo.TabStop = true;
            llShowLicenseInfo.Text = "Show License Info";
            llShowLicenseInfo.LinkClicked += llShowLicenseInfo_LinkClicked;
            // 
            // ctrlDriverLicenseInfoWithFilter2
            // 
            ctrlDriverLicenseInfoWithFilter2.BackColor = Color.White;
            ctrlDriverLicenseInfoWithFilter2.Location = new Point(-1, 14);
            ctrlDriverLicenseInfoWithFilter2.Margin = new Padding(5);
            ctrlDriverLicenseInfoWithFilter2.Name = "ctrlDriverLicenseInfoWithFilter2";
            ctrlDriverLicenseInfoWithFilter2.Size = new Size(967, 503);
            ctrlDriverLicenseInfoWithFilter2.TabIndex = 178;
            ctrlDriverLicenseInfoWithFilter2.search += ctrlDriverLicenseInfoWithFilter2_search;
            // 
            // frmNewInternationalLicenseApplication
            // 
            AutoScaleDimensions = new SizeF(12F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoValidate = AutoValidate.EnableAllowFocusChange;
            BackColor = Color.White;
            CancelButton = btnClose;
            ClientSize = new Size(965, 762);
            Controls.Add(ctrlDriverLicenseInfoWithFilter2);
            Controls.Add(llShowLicenseInfo);
            Controls.Add(llShowLicenseHistory);
            Controls.Add(btnIssueLicense);
            Controls.Add(btnClose);
            Controls.Add(gpApplicationInfo);
            Controls.Add(lblTitle);
            Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Margin = new Padding(4, 5, 4, 5);
            Name = "frmNewInternationalLicenseApplication";
            StartPosition = FormStartPosition.CenterParent;
            Text = "New International License Application";
            Load += frmNewInternationalLicenseApplication_Load;
            gpApplicationInfo.ResumeLayout(false);
            gpApplicationInfo.PerformLayout();
            ((ISupportInitialize)pictureBox8).EndInit();
            ((ISupportInitialize)pictureBox7).EndInit();
            ((ISupportInitialize)pictureBox6).EndInit();
            ((ISupportInitialize)pictureBox5).EndInit();
            ((ISupportInitialize)pictureBox2).EndInit();
            ((ISupportInitialize)pictureBox1).EndInit();
            ((ISupportInitialize)pictureBox3).EndInit();
            ((ISupportInitialize)pictureBox4).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private Licenses.ctrlDriverLicenseInfoWithFilter ctrlDriverLicenseInfoWithFilter1;
        private System.Windows.Forms.GroupBox gpApplicationInfo;
        private System.Windows.Forms.PictureBox pictureBox8;
        private System.Windows.Forms.Label lblLocalLicenseID;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.PictureBox pictureBox7;
        private System.Windows.Forms.Label lblInternationalLicenseID;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label lblExpirationDate;
        private System.Windows.Forms.PictureBox pictureBox6;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label lblIssueDate;
        private System.Windows.Forms.PictureBox pictureBox5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblCreatedByUser;
        private System.Windows.Forms.Label lblFees;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.Label lblApplicationDate;
        private System.Windows.Forms.PictureBox pictureBox4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblApplicationID;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnIssueLicense;
        private System.Windows.Forms.LinkLabel llShowLicenseHistory;
        private System.Windows.Forms.LinkLabel llShowLicenseInfo;
        private Licenses.ctrlDriverLicenseInfoWithFilter ctrlDriverLicenseInfoWithFilter2;
    }
}