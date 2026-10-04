namespace UI.Licenses
{
    partial class ctrlDriverLicenseInfoWithFilter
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            gbFilters = new GroupBox();
            btnFind = new Button();
            txtLicenseID = new TextBox();
            label1 = new Label();
            errorProvider1 = new ErrorProvider(components);
            ctrlDriverLicenseInfo1 = new ctrlDriverLicenseInfo();
            gbFilters.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // gbFilters
            // 
            gbFilters.Controls.Add(btnFind);
            gbFilters.Controls.Add(txtLicenseID);
            gbFilters.Controls.Add(label1);
            gbFilters.Location = new Point(15, 19);
            gbFilters.Margin = new Padding(5);
            gbFilters.Name = "gbFilters";
            gbFilters.Padding = new Padding(5);
            gbFilters.Size = new Size(535, 98);
            gbFilters.TabIndex = 17;
            gbFilters.TabStop = false;
            gbFilters.Text = "Filter";
            // 
            // btnFind
            // 
            btnFind.FlatStyle = FlatStyle.Flat;
            btnFind.Image = Properties.Resources.License_View_32;
            btnFind.Location = new Point(462, 25);
            btnFind.Margin = new Padding(5);
            btnFind.Name = "btnFind";
            btnFind.Size = new Size(58, 58);
            btnFind.TabIndex = 18;
            btnFind.UseVisualStyleBackColor = true;
            btnFind.Click += btnFind_Click;
            // 
            // txtLicenseID
            // 
            txtLicenseID.BorderStyle = BorderStyle.FixedSingle;
            txtLicenseID.Location = new Point(151, 40);
            txtLicenseID.Margin = new Padding(6, 8, 6, 8);
            txtLicenseID.Name = "txtLicenseID";
            txtLicenseID.Size = new Size(284, 27);
            txtLicenseID.TabIndex = 17;
            txtLicenseID.KeyPress += txtLicenseID_KeyPress;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(22, 39);
            label1.Margin = new Padding(5, 0, 5, 0);
            label1.Name = "label1";
            label1.Size = new Size(115, 25);
            label1.TabIndex = 19;
            label1.Text = "LicenseID:";
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // ctrlDriverLicenseInfo1
            // 
            ctrlDriverLicenseInfo1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ctrlDriverLicenseInfo1.Location = new Point(6, 112);
            ctrlDriverLicenseInfo1.Margin = new Padding(6, 8, 6, 8);
            ctrlDriverLicenseInfo1.Name = "ctrlDriverLicenseInfo1";
            ctrlDriverLicenseInfo1.Size = new Size(1155, 525);
            ctrlDriverLicenseInfo1.TabIndex = 0;
            // 
            // ctrlDriverLicenseInfoWithFilter
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(gbFilters);
            Controls.Add(ctrlDriverLicenseInfo1);
            Margin = new Padding(5);
            Name = "ctrlDriverLicenseInfoWithFilter";
            Size = new Size(967, 527);
            KeyDown += ctrlDriverLicenseInfoWithFilter_KeyDown;
            gbFilters.ResumeLayout(false);
            gbFilters.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);

        }

        #endregion

        private Licenses.ctrlDriverLicenseInfo ctrlDriverLicenseInfo1;
        private System.Windows.Forms.GroupBox gbFilters;
        private System.Windows.Forms.Button btnFind;
        private System.Windows.Forms.TextBox txtLicenseID;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}
