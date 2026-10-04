using BL;
using System.Data;
using UI.Appointments;
using UI.Licenses;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace UI.Applications.Local_Driving_License
{
    public partial class frmManageLocalDrivingLicenseApplications : Form
    {
        DataTable dtLocalApplications;

        bool allowLetters = false;
        public frmManageLocalDrivingLicenseApplications()
        {
            InitializeComponent();
            Load();
        }

        public void Load()
        {
            dtLocalApplications = clsLocalDrivingLicenseApplications.GetAllLocalApplciations();
            lblRecordsCount.Text = dtLocalApplications.Rows.Count.ToString();
            dgvLocalDrivingLicenseApplications.DataSource = dtLocalApplications;
            dtLocalApplications.DefaultView.RowFilter = "";
            cbFilterBy.SelectedIndex = 0;

        }

        public void OnUpdate(object sender, EventArgs e)
        {
            Load();
        }

        private void FilterBySelectedColumn()
        {
            string selectedColumn = cbFilterBy.SelectedItem!.ToString()!;

            switch (selectedColumn)
            {
                // '=' matches the exact value, while 'LIKE' allows partial matching using patterns such as '%text%'.
                case "L.D.L.AppID":
                    var id = Int32.Parse(txtFilterValue.Text);
                    dtLocalApplications.DefaultView.RowFilter = $"[L. D. L. AppID] = {id}";
                    break;
                case "National No.":
                    dtLocalApplications.DefaultView.RowFilter = $"[National NO.] LIKE '{txtFilterValue.Text}%'";
                    break;

                case "Full Name":
                    dtLocalApplications.DefaultView.RowFilter = $"[Full Name] LIKE '{txtFilterValue.Text}%'";
                    break;

                case "Status":
                    dtLocalApplications.DefaultView.RowFilter = $"[Status] LIKE '{txtFilterValue.Text}%'";
                    break;

            }
            lblRecordsCount.Text = dtLocalApplications.Rows.Count.ToString();
        }

        public void AdjustSettingForSelectedSearchType()
        {
            string selectedValue = cbFilterBy.SelectedItem.ToString();
            txtFilterValue.Text = "";

            if (selectedValue == "None")
            {
                txtFilterValue.Visible = false;

            }
            else
            {
                txtFilterValue.Visible = true;
            }

            switch (selectedValue)
            {

                case "L.D.L.AppID":
                    allowLetters = false;
                    break;
                case "National No.":
                case "Full Name":
                case "Status":
                    allowLetters = true;
                    break;
            }
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            bool isNumber = char.IsDigit(e.KeyChar);// block letters
            bool isControlKey = char.IsControl(e.KeyChar);

            if (!allowLetters && !isNumber && !isControlKey)
            {
                e.Handled = true;
            }
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            if (txtFilterValue.Text == "")
            {
                dtLocalApplications.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dtLocalApplications.Rows.Count.ToString();
                return;
            }
            else
            {
                FilterBySelectedColumn();
            }
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            AdjustSettingForSelectedSearchType();
            txtFilterValue.Focus();
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(dgvLocalDrivingLicenseApplications!.CurrentRow!.Cells[0].Value);
            frmLocalDrivingLicenseApplicationInfo frm = new frmLocalDrivingLicenseApplicationInfo(id);
            frm.MdiParent = this.MdiParent;
            frm.Update += OnUpdate;
            frm.Show();

        }

        private void btnAddNewApplication_Click(object sender, EventArgs e)
        {
            frmAddUpdateLocalDrivingLicesnseApplication frm = new frmAddUpdateLocalDrivingLicesnseApplication();
            frm.Update += OnUpdate;
            frm.MdiParent = this.MdiParent;
            frm.Show();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void CancelApplicaitonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(dgvLocalDrivingLicenseApplications!.CurrentRow!.Cells[0].Value);

            var result = clsLocalDrivingLicenseApplications.UpdateLocalApplicationStatus(id, enApplicationStatus.Cancelled);

            if (result.IsValid)
            {
                MessageBox.Show("Application cancelled successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Load();
                return;
            }

            MessageBox.Show(String.Join(Environment.NewLine, result.Errors), "Cancellation Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void DeleteApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(dgvLocalDrivingLicenseApplications!.CurrentRow!.Cells[0].Value);

            DialogResult confirm = MessageBox.Show("Are you sure you want to delete this application?\n\nThis action cannot be undone.", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
                return;

            var result = clsLocalDrivingLicenseApplications.DeleteLocalApplicationByID(id);

            if (result.IsValid)
            {
                MessageBox.Show("Application deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Load();
                return;
            }

            MessageBox.Show(String.Join(Environment.NewLine, result.Errors), "Deletion Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void dgvLocalDrivingLicenseApplications_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                dgvLocalDrivingLicenseApplications.Rows[e.RowIndex].Selected = true;

                // get data from the row
                var row = dgvLocalDrivingLicenseApplications.Rows[e.RowIndex];

                int numPassedTests = Convert.ToInt32(row.Cells["Passed Tests"].Value);

                string status = (string)row.Cells["Status"].Value;

                DeleteApplicationToolStripMenuItem.Enabled = numPassedTests == 0;
                CancelApplicaitonToolStripMenuItem.Enabled = status == "New";
                showLicenseToolStripMenuItem.Enabled = status == "Completed";
                issueDrivingLicenseFirstTimeToolStripMenuItem.Enabled = numPassedTests == 3 && status == "New";
                ScheduleTestsMenue.Enabled = status == "New";
                scheduleVisionTestToolStripMenuItem.Enabled = numPassedTests == 0;
                scheduleWrittenTestToolStripMenuItem.Enabled = numPassedTests == 1;
                scheduleStreetTestToolStripMenuItem.Enabled = numPassedTests == 2;

            }
        }


        private void scheduleVisionTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmManageTestTypeAppointments frm = new frmManageTestTypeAppointments(Convert.ToInt32(dgvLocalDrivingLicenseApplications!.CurrentRow!.Cells[0].Value), enTestType.VisionTest);
            frm.Update += OnUpdate;

            frm.MdiParent = this.MdiParent;
            frm.Show();

        }

        private void scheduleWrittenTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmManageTestTypeAppointments frm = new frmManageTestTypeAppointments(Convert.ToInt32(dgvLocalDrivingLicenseApplications!.CurrentRow!.Cells[0].Value), enTestType.WrittenTheoryTest);
            frm.Update += OnUpdate;

            frm.MdiParent = this.MdiParent;
            frm.Show();
        }

        private void scheduleStreetTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmManageTestTypeAppointments frm = new frmManageTestTypeAppointments(Convert.ToInt32(dgvLocalDrivingLicenseApplications!.CurrentRow!.Cells[0].Value), enTestType.PracticalStreetTest);
            frm.Update += OnUpdate;
            frm.MdiParent = this.MdiParent;
            frm.Show();
        }

        private void issueDrivingLicenseFirstTimeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(dgvLocalDrivingLicenseApplications!.CurrentRow!.Cells[0].Value);
            frmIssueDriverLicenseFirstTime frm = new frmIssueDriverLicenseFirstTime(id);
            frm.Update += OnUpdate;
            frm.MdiParent = this.MdiParent;
            frm.Show();
        }

        private void showLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int localApplicationID =
                Convert.ToInt32(
                    dgvLocalDrivingLicenseApplications!
                    .CurrentRow!
                    .Cells[0].Value);

            clsLicense? license =
                clsLicense.GetLicenseByLocalApplicationID(localApplicationID);

            if (license is null)
            {
                MessageBox.Show(
                    "No license has been issued for this application.",
                    "License Not Found",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            frmShowLicenseInfo frm = new frmShowLicenseInfo(license);
            frm.MdiParent = this.MdiParent;
            frm.Show();


        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(dgvLocalDrivingLicenseApplications!.CurrentRow!.Cells[0].Value);
            clsLocalDrivingLicenseApplications localpplication = clsLocalDrivingLicenseApplications.GetLocaldrivingLicenseApplicationByID(id);
            frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory(localpplication.ApplicantPersonID);
            frm.MdiParent = this.MdiParent;
            frm.Show();
        }

        private void cmsApplications_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {

        }

        private void showPaidFeesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(dgvLocalDrivingLicenseApplications!.CurrentRow!.Cells[0].Value);
            frmPaidFeesDetails frm = new frmPaidFeesDetails(id);
            frm.MdiParent = this.MdiParent;
            frm.Show();
        }
    }
}

