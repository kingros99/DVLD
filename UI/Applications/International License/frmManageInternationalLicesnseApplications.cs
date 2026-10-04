using BL;
using System.Data;
using UI.Licenses;

namespace UI.Applications.International_License
{
    public partial class frmManageInternationalLicesnseApplications : Form
    {
        DataTable internationalLicenses;

        bool allowLetters = false;

        public frmManageInternationalLicesnseApplications()
        {
            InitializeComponent();
        }

        #region Load Form Data

        
        private void frmManageInternationalLicesnseApplications_Load(object sender,EventArgs e)
        {
            LoadInternationalLicensesData();
        }



        private void LoadInternationalLicensesData()
        {
            internationalLicenses = clsInternationalLicense.GetAllInternationalLicenses();

            dgvInternationalLicenses.DataSource = internationalLicenses;

            internationalLicenses.DefaultView.RowFilter = "";

            lblInternationalLicensesRecords.Text = internationalLicenses.Rows.Count.ToString();
        }



        #endregion


        #region Form Buttons



        private void btnNewApplication_Click(object sender, EventArgs e)
        {
            frmNewInternationalLicenseApplication frm = new frmNewInternationalLicenseApplication();
            frm.Update += (sender, e) => LoadInternationalLicensesData();
            frm.MdiParent = this.MdiParent;
            frm.Show();
        }
        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory(clsDriver.GetDriverByID(Convert.ToInt32(dgvInternationalLicenses.CurrentRow.Cells["Driver ID"].Value)).PersonID
);
            frm.MdiParent = this.MdiParent;
            frm.Show();
        }

        private void PesonDetailsToolStripMenuItem_Click(object sender, EventArgs e)

        {
           
            FrmPersonInfo frm = new FrmPersonInfo(clsDriver.GetDriverByID(Convert.ToInt32(dgvInternationalLicenses.CurrentRow.Cells["Driver ID"].Value)).PersonID);
            frm.MdiParent = this.MdiParent;
            frm.Show();
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int internationalLicenseID = Convert.ToInt32(dgvInternationalLicenses.CurrentRow.Cells["Int.License ID"].Value);
            frmShowInternationalLicenseInfo frm = new frmShowInternationalLicenseInfo(internationalLicenseID);
            frm.MdiParent = this.MdiParent;
            frm.Show();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #endregion


        #region Query Searching

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            if (txtFilterValue.Text.Length == 0)
            {
                internationalLicenses.DefaultView.RowFilter = "";

                lblInternationalLicensesRecords.Text =
                    internationalLicenses.DefaultView.Count.ToString();

                return;
            }

            FilterBySelectedColumn();
        }

        private void FilterBySelectedColumn()
        {
            string selectedColumn =
                cbFilterBy.SelectedItem!.ToString()!;

            switch (selectedColumn)
            {
                case "Int.License ID":

                    internationalLicenses.DefaultView.RowFilter =
                        $"[Int.License ID] = {txtFilterValue.Text}";

                    break;

                case "Application ID":

                    internationalLicenses.DefaultView.RowFilter =
                        $"[Application ID] = {txtFilterValue.Text}";

                    break;

                case "Driver ID":

                    internationalLicenses.DefaultView.RowFilter =
                        $"[Driver ID] = {txtFilterValue.Text}";

                    break;

                case "L.Lic ID":

                    internationalLicenses.DefaultView.RowFilter =
                        $"[L.Lic ID] = {txtFilterValue.Text}";

                    break;

                case "Issue Date":

                    internationalLicenses.DefaultView.RowFilter =
                        $"[Issue Date] LIKE '{txtFilterValue.Text}%'";

                    break;

                case "Expiration Date":

                    internationalLicenses.DefaultView.RowFilter =
                        $"[Expiration Date] LIKE '{txtFilterValue.Text}%'";

                    break;

                case "Is Active":

                    switch (cbIsReleased.SelectedItem!.ToString())
                    {
                        case "All":

                            internationalLicenses.DefaultView.RowFilter = "";

                            break;

                        case "Yes":

                            internationalLicenses.DefaultView.RowFilter =
                                "[Is Active] = true";

                            break;

                        case "No":

                            internationalLicenses.DefaultView.RowFilter =
                                "[Is Active] = false";

                            break;
                    }

                    break;
            }

            lblInternationalLicensesRecords.Text =
                internationalLicenses.DefaultView.Count.ToString();
        }

        #endregion


        #region Adjust Selected Filter Type

        private void ShowOrHideAndAdjustSettings()
        {
            string selectedColumn =
                cbFilterBy.SelectedItem!.ToString()!;

            if (selectedColumn == "None")
            {
                txtFilterValue.Visible = false;
                cbIsReleased.Visible = false;

                dgvInternationalLicenses.DataSource =
                    internationalLicenses;

                return;
            }

            if (selectedColumn == "Is Active")
            {
                txtFilterValue.Visible = false;
                cbIsReleased.Visible = true;

                return;
            }

            txtFilterValue.Visible = true;
            cbIsReleased.Visible = false;

            switch (selectedColumn)
            {
                case "Int.License ID":
                case "Application ID":
                case "Driver ID":
                case "L.Lic ID":

                    allowLetters = false;

                    break;

                case "Issue Date":
                case "Expiration Date":

                    allowLetters = true;

                    break;
            }
        }

        private void cbFilterBy_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            ShowOrHideAndAdjustSettings();
        }

        #endregion


        #region Filter KeyPress

        private void txtFilterValue_KeyPress(
            object sender,
            KeyPressEventArgs e)
        {
            if (!allowLetters && char.IsLetter(e.KeyChar))
            {
                e.Handled = true;

                errorProviderForFilter.SetError(
                    txtFilterValue,
                    "Only Nums Are Allowed.");

                return;
            }

            errorProviderForFilter.SetError(
                txtFilterValue,
                "");
        }

        #endregion


        #region Active Filter

        private void cbIsReleased_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            if (cbIsReleased.SelectedItem == null)
                return;

            FilterBySelectedColumn();
        }

        #endregion


    }
}