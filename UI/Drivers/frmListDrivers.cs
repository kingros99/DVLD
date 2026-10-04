
using BL;
using System;
using System.Data;
using System.Windows.Forms;
using UI.Applications.International_License;
using UI.Licenses;

namespace UI.Drivers
{
    public partial class frmListDrivers : Form
    {
        public DataTable dtDrivers = clsDriver.GetAllDrivers();

        bool allowLetters = false;

        public frmListDrivers()
        {
            InitializeComponent();
        }

        private void frmListDrivers_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            LoadDriversData();
            cbFilterBy.SelectedIndex = 0;

        }

        private void LoadDriversData()
        {
            dtDrivers = clsDriver.GetAllDrivers();

            dgvDrivers.DataSource = dtDrivers;

            dtDrivers.DefaultView.RowFilter = "";

            lblRecordsCount.Text = dtDrivers.DefaultView.Count.ToString();

        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowOrHideAndAdjustSettings();
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            if (txtFilterValue.Text.Length == 0)
            {
                dtDrivers.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dtDrivers.DefaultView.Count.ToString();
                return;
            }

            FilterBySelectedColumn();
        }

        private void FilterBySelectedColumn()
        {
            string selectedColumn = cbFilterBy.SelectedItem!.ToString()!;

            switch (selectedColumn)
            {
                case "Driver ID":
                    dtDrivers.DefaultView.RowFilter =
                        $"[Driver ID] = {txtFilterValue.Text}";
                    break;

                case "Person ID":
                    dtDrivers.DefaultView.RowFilter =
                        $"[Person ID] = {txtFilterValue.Text}";
                    break;

                case "National No.":
                    dtDrivers.DefaultView.RowFilter =
                        $"[National No.] LIKE '{txtFilterValue.Text}%'";
                    break;

                case "Full Name":
                    dtDrivers.DefaultView.RowFilter =
                        $"[Full Name] LIKE '{txtFilterValue.Text}%'";
                    break;

                case "Date":
                    dtDrivers.DefaultView.RowFilter =
                        $"[Date] LIKE '{txtFilterValue.Text}%'";
                    break;

                case "Active Licenses":
                    dtDrivers.DefaultView.RowFilter =
                        $"[Active Licenses] = {txtFilterValue.Text}";
                    break;
            }
            lblRecordsCount.Text = dtDrivers.DefaultView.Count.ToString();

        }

        private void ShowOrHideAndAdjustSettings()
        {
            string selectedColumn = cbFilterBy.SelectedItem!.ToString()!;

            if (selectedColumn == "None")
            {
                txtFilterValue.Visible = false;
                dgvDrivers.DataSource = dtDrivers;
                dtDrivers.DefaultView.RowFilter = "";
                return;
            }

            txtFilterValue.Visible = true;

            switch (selectedColumn)
            {
                case "Driver ID":
                case "Person ID":
                case "Date":
                case "Active Licenses":
                    allowLetters = false;
                    break;

                case "National No.":
                case "Full Name":
                    allowLetters = true;
                    break;
            }
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!allowLetters && char.IsLetter(e.KeyChar))
            {
                e.Handled = true;

                errorProviderForFilter.SetError(
                    txtFilterValue,
                    "Only Nums Are Allowed.");

                return;
            }

            errorProviderForFilter.SetError(txtFilterValue, "");
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private int? GetSelectedValue(string columnName)
        {
            if (dgvDrivers.CurrentRow == null)
            {
                MessageBox.Show(
                    "Please select a driver first.",
                    "No Driver Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return null;
            }

            return Convert.ToInt32(dgvDrivers.CurrentRow.Cells[columnName].Value);
        }

        private int? GetSelectedDriverID()
        {
            return GetSelectedValue("Driver ID");
        }

        private int? GetSelectedPersonID()
        {
            return GetSelectedValue("Person ID");
        }

        private int? GetActiveOrdinaryLicenseID(int driverID)
        {
            DataTable licenses = clsLicense.GetAllLicensesByDriverID(driverID);

            foreach (DataRow row in licenses.Rows)
            {
                if (Convert.ToInt32(row["LicenseClassID"]) == (int)enLicenseClass.OrdinaryDrivingLicense &&
                    Convert.ToBoolean(row["IsActive"]))
                {
                    return Convert.ToInt32(row["LicenseID"]);
                }
            }

            return null;
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int? personID = GetSelectedPersonID();
            if (!personID.HasValue)
                return;

            FrmPersonInfo frm = new FrmPersonInfo(personID.Value);
            frm.MdiParent = this.MdiParent;
            frm.Show();
        }

        private void issueInternationalLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int? driverID = GetSelectedDriverID();
            if (!driverID.HasValue)
                return;

            int? localLicenseID = GetActiveOrdinaryLicenseID(driverID.Value);
            if (!localLicenseID.HasValue)
            {
                MessageBox.Show(
                    "The selected driver does not have an active ordinary local license.",
                    "Cannot Issue International License",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            frmNewInternationalLicenseApplication frm =
                new frmNewInternationalLicenseApplication(localLicenseID.Value);

            frm.MdiParent = this.MdiParent;
            frm.Show();
        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int? personID = GetSelectedPersonID();
            if (!personID.HasValue)
                return;

            frmShowPersonLicenseHistory frm =new frmShowPersonLicenseHistory(personID.Value);

            frm.MdiParent = this.MdiParent;
            frm.Show();
        }
    }
}

