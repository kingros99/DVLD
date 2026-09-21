namespace UI
{
    partial class FrmManagePeople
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
            components = new System.ComponentModel.Container();
            PictureBox PicPeople;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmManagePeople));
            label1 = new Label();
            dgvPeople = new DataGridView();
            cmsPeople = new ContextMenuStrip(components);
            showDetailsToolStripMenuItem = new ToolStripMenuItem();
            addNewPersonToolStripMenuItem = new ToolStripMenuItem();
            editToolStripMenuItem = new ToolStripMenuItem();
            deleteToolStripMenuItem = new ToolStripMenuItem();
            sendEmailToolStripMenuItem = new ToolStripMenuItem();
            phoneCallToolStripMenuItem = new ToolStripMenuItem();
            lblFilter = new Label();
            cbFilterPeople = new ComboBox();
            lblRecordsNumber = new Label();
            lblRecordsNumValue = new Label();
            btnAddNewPerson = new Button();
            btnClose = new Button();
            txtFilterPeopleValue = new TextBox();
            errorProviderForFilter = new ErrorProvider(components);
            PicPeople = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)PicPeople).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvPeople).BeginInit();
            cmsPeople.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProviderForFilter).BeginInit();
            SuspendLayout();
            // 
            // PicPeople
            // 
            PicPeople.Image = Properties.Resources.People_400;
            PicPeople.Location = new Point(534, 12);
            PicPeople.Name = "PicPeople";
            PicPeople.Size = new Size(336, 217);
            PicPeople.SizeMode = PictureBoxSizeMode.Zoom;
            PicPeople.TabIndex = 0;
            PicPeople.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Red;
            label1.Location = new Point(597, 232);
            label1.Name = "label1";
            label1.Size = new Size(219, 38);
            label1.TabIndex = 1;
            label1.Text = "Manage People";
            // 
            // dgvPeople
            // 
            dgvPeople.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPeople.ContextMenuStrip = cmsPeople;
            dgvPeople.Location = new Point(0, 312);
            dgvPeople.Name = "dgvPeople";
            dgvPeople.RowHeadersWidth = 51;
            dgvPeople.Size = new Size(1501, 368);
            dgvPeople.TabIndex = 2;
            // 
            // cmsPeople
            // 
            cmsPeople.ImageScalingSize = new Size(30, 30);
            cmsPeople.Items.AddRange(new ToolStripItem[] { showDetailsToolStripMenuItem, addNewPersonToolStripMenuItem, editToolStripMenuItem, deleteToolStripMenuItem, sendEmailToolStripMenuItem, phoneCallToolStripMenuItem });
            cmsPeople.Name = "contextMenuStrip1";
            cmsPeople.Size = new Size(202, 220);
            // 
            // showDetailsToolStripMenuItem
            // 
            showDetailsToolStripMenuItem.Image = (Image)resources.GetObject("showDetailsToolStripMenuItem.Image");
            showDetailsToolStripMenuItem.Name = "showDetailsToolStripMenuItem";
            showDetailsToolStripMenuItem.Size = new Size(201, 36);
            showDetailsToolStripMenuItem.Text = "Show Details";
            showDetailsToolStripMenuItem.Click += showDetailsToolStripMenuItem_Click;
            // 
            // addNewPersonToolStripMenuItem
            // 
            addNewPersonToolStripMenuItem.Image = Properties.Resources.Add_Person_401;
            addNewPersonToolStripMenuItem.Name = "addNewPersonToolStripMenuItem";
            addNewPersonToolStripMenuItem.Size = new Size(201, 36);
            addNewPersonToolStripMenuItem.Text = "Add New Person";
            addNewPersonToolStripMenuItem.Click += addNewPersonToolStripMenuItem_Click;
            // 
            // editToolStripMenuItem
            // 
            editToolStripMenuItem.Image = (Image)resources.GetObject("editToolStripMenuItem.Image");
            editToolStripMenuItem.Name = "editToolStripMenuItem";
            editToolStripMenuItem.Size = new Size(201, 36);
            editToolStripMenuItem.Text = "Edit";
            editToolStripMenuItem.Click += editToolStripMenuItem_Click;
            // 
            // deleteToolStripMenuItem
            // 
            deleteToolStripMenuItem.Image = (Image)resources.GetObject("deleteToolStripMenuItem.Image");
            deleteToolStripMenuItem.Name = "deleteToolStripMenuItem";
            deleteToolStripMenuItem.Size = new Size(201, 36);
            deleteToolStripMenuItem.Text = "Delete";
            deleteToolStripMenuItem.Click += deleteToolStripMenuItem_Click;
            // 
            // sendEmailToolStripMenuItem
            // 
            sendEmailToolStripMenuItem.Image = Properties.Resources.send_email_32;
            sendEmailToolStripMenuItem.Name = "sendEmailToolStripMenuItem";
            sendEmailToolStripMenuItem.Size = new Size(201, 36);
            sendEmailToolStripMenuItem.Text = "Send Email";
            sendEmailToolStripMenuItem.Click += sendEmailToolStripMenuItem_Click;
            // 
            // phoneCallToolStripMenuItem
            // 
            phoneCallToolStripMenuItem.Image = Properties.Resources.call_32;
            phoneCallToolStripMenuItem.Name = "phoneCallToolStripMenuItem";
            phoneCallToolStripMenuItem.Size = new Size(201, 36);
            phoneCallToolStripMenuItem.Text = "Phone Call";
            phoneCallToolStripMenuItem.Click += phoneCallToolStripMenuItem_Click;
            // 
            // lblFilter
            // 
            lblFilter.AutoSize = true;
            lblFilter.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFilter.Location = new Point(0, 281);
            lblFilter.Name = "lblFilter";
            lblFilter.Size = new Size(92, 25);
            lblFilter.TabIndex = 3;
            lblFilter.Text = "Filter By: ";
            // 
            // cbFilterPeople
            // 
            cbFilterPeople.FormattingEnabled = true;
            cbFilterPeople.Location = new Point(98, 278);
            cbFilterPeople.Name = "cbFilterPeople";
            cbFilterPeople.Size = new Size(151, 28);
            cbFilterPeople.TabIndex = 4;
            cbFilterPeople.SelectedIndexChanged += cbFilterPeople_SelectedIndexChanged;
            // 
            // lblRecordsNumber
            // 
            lblRecordsNumber.AutoSize = true;
            lblRecordsNumber.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRecordsNumber.Location = new Point(0, 714);
            lblRecordsNumber.Name = "lblRecordsNumber";
            lblRecordsNumber.Size = new Size(106, 25);
            lblRecordsNumber.TabIndex = 5;
            lblRecordsNumber.Text = "# Records: ";
            // 
            // lblRecordsNumValue
            // 
            lblRecordsNumValue.AutoSize = true;
            lblRecordsNumValue.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRecordsNumValue.Location = new Point(112, 714);
            lblRecordsNumValue.Name = "lblRecordsNumValue";
            lblRecordsNumValue.Size = new Size(36, 25);
            lblRecordsNumValue.TabIndex = 6;
            lblRecordsNumValue.Text = "???";
            // 
            // btnAddNewPerson
            // 
            btnAddNewPerson.Image = Properties.Resources.Add_Person_40;
            btnAddNewPerson.Location = new Point(1412, 248);
            btnAddNewPerson.Name = "btnAddNewPerson";
            btnAddNewPerson.Size = new Size(78, 61);
            btnAddNewPerson.TabIndex = 7;
            btnAddNewPerson.UseVisualStyleBackColor = true;
            btnAddNewPerson.Click += btnAddNewPerson_Click;
            // 
            // btnClose
            // 
            btnClose.Image = Properties.Resources.Close_32;
            btnClose.ImageAlign = ContentAlignment.MiddleLeft;
            btnClose.Location = new Point(1344, 714);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(146, 38);
            btnClose.TabIndex = 8;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // txtFilterPeopleValue
            // 
            txtFilterPeopleValue.Location = new Point(274, 279);
            txtFilterPeopleValue.Name = "txtFilterPeopleValue";
            txtFilterPeopleValue.Size = new Size(201, 27);
            txtFilterPeopleValue.TabIndex = 10;
            txtFilterPeopleValue.TextChanged += tbFilterPeople_TextChanged;
            txtFilterPeopleValue.KeyPress += txtFilterPeopleValue_Keypress;
            // 
            // errorProviderForFilter
            // 
            errorProviderForFilter.ContainerControl = this;
            // 
            // FrmManagePeople
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1502, 760);
            Controls.Add(txtFilterPeopleValue);
            Controls.Add(btnClose);
            Controls.Add(btnAddNewPerson);
            Controls.Add(lblRecordsNumValue);
            Controls.Add(lblRecordsNumber);
            Controls.Add(cbFilterPeople);
            Controls.Add(lblFilter);
            Controls.Add(dgvPeople);
            Controls.Add(label1);
            Controls.Add(PicPeople);
            Name = "FrmManagePeople";
            Text = "Manage People";
            Load += FrmManagePeople_Load;
            ((System.ComponentModel.ISupportInitialize)PicPeople).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvPeople).EndInit();
            cmsPeople.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)errorProviderForFilter).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        public PictureBox PicPeople;
        private Label label1;
        private DataGridView dgvPeople;
        private Label lblFilter;
        private ComboBox cbFilterPeople;
        private Label lblRecordsNumber;
        private Label lblRecordsNumValue;
        private Button btnAddNewPerson;
        private Button btnClose;
        private ContextMenuStrip cmsPeople;
        private ToolStripMenuItem showDetailsToolStripMenuItem;
        private ToolStripMenuItem addNewPersonToolStripMenuItem;
        private ToolStripMenuItem editToolStripMenuItem;
        private ToolStripMenuItem deleteToolStripMenuItem;
        private ToolStripMenuItem sendEmailToolStripMenuItem;
        private ToolStripMenuItem phoneCallToolStripMenuItem;
        private TextBox txtFilterPeopleValue;
        private ErrorProvider errorProviderForFilter;
    }
}