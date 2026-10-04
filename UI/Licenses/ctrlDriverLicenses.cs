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

    }
}
