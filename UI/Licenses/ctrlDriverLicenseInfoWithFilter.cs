namespace UI.Licenses
{
    public partial class ctrlDriverLicenseInfoWithFilter : UserControl
    {
        public Button SearchButton;

        public event EventHandler search;

        public void OnSearch(object sender, EventArgs e)
        {
            search?.Invoke(sender, e);
        }
        public int LicenseID
        {
            get
            {

                return ctrlDriverLicenseInfo1.LicenseID;
            }
        }
        public ctrlDriverLicenseInfoWithFilter()
        {
            InitializeComponent();
            SearchButton = btnFind;
        }

        public void LoadData(int licenseID)
        {
            txtLicenseID.Text = licenseID.ToString();
            ctrlDriverLicenseInfo1.LoadData(licenseID);
            OnSearch(this, EventArgs.Empty);
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            if (txtLicenseID.Text.Trim().Length <= 0)
            {
                errorProvider1.SetError(txtLicenseID, "Please enter ID.");
                return;
            }
            ctrlDriverLicenseInfo1.LoadData(Int32.Parse(txtLicenseID.Text));

         
                OnSearch(sender, e);
            
        }

        private void txtLicenseID_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                errorProvider1.SetError(txtLicenseID, "Please enter numbers only.");
                e.Handled = true;
            }
            else
            {
                errorProvider1.SetError(txtLicenseID, "");

            }
        }

        public void Search(int licenseID)
        {
            txtLicenseID.Text = licenseID.ToString();
            ctrlDriverLicenseInfo1.LoadData(licenseID);
            OnSearch(this, EventArgs.Empty);

            ctrlDriverLicenseInfo1.Enabled = false;
        }

    }
}
