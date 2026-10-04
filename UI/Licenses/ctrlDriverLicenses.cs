using BL;

namespace UI.Licenses
{
    public partial class ctrlDriverLicenses : UserControl
    {
        public ctrlDriverLicenses()
        {
            InitializeComponent();
        }

        public void LoadDataPersonID(int personID)
        {
            dgvInternationalLicensesHistory.DataSource = clsInternationalLicense.GetInternationalLicensesByPersonID(personID);
            dgvLocalLicensesHistory.DataSource = clsLicense.GetLicensesByPersonID(personID);
            lblInternationalLicensesRecords.Text = dgvInternationalLicensesHistory.RowCount.ToString();
            lblLocalLicensesRecords.Text = dgvLocalLicensesHistory.RowCount.ToString();
        }
        public void LoadDataDriverID(int DriverID)
        {
            dgvInternationalLicensesHistory.DataSource = clsInternationalLicense.GetInternationalLicensesByDriverID(DriverID);
            dgvLocalLicensesHistory.DataSource = clsLicense.GetAllLicensesByDriverID(DriverID);
            lblInternationalLicensesRecords.Text = dgvInternationalLicensesHistory.RowCount.ToString();
            lblLocalLicensesRecords.Text = dgvLocalLicensesHistory.RowCount.ToString();
        }
        public void LoadDataNationalNo(string NationalNo)
        {
            dgvInternationalLicensesHistory.DataSource = clsInternationalLicense.GetInternationalLicensesByNationalNo(NationalNo);
            dgvLocalLicensesHistory.DataSource = clsLicense.GetLicensesByNationalNo(NationalNo);
            lblInternationalLicensesRecords.Text = dgvInternationalLicensesHistory.RowCount.ToString();
            lblLocalLicensesRecords.Text = dgvLocalLicensesHistory.RowCount.ToString();

        }

        private void showLicenseInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(dgvLocalLicensesHistory.CurrentRow.Cells["Lic.ID"].Value);
            frmShowLicenseInfo frm = new frmShowLicenseInfo(id);
            frm.MdiParent = this.FindForm().MdiParent;
            frm.Show();
        }

        private void InternationalLicenseHistorytoolStripMenuItem_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(dgvInternationalLicensesHistory.CurrentRow.Cells["Int.License ID"].Value);
            frmShowInternationalLicenseInfo frm = new frmShowInternationalLicenseInfo(id);
            frm.MdiParent = this.FindForm().MdiParent;
            frm.Show();
        }
    }
}
