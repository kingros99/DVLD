using BL;

namespace UI.Licenses
{
    public partial class frmDetainLicenseApplication : Form
    {
        public clsLicense LocalLicense;

        public event EventHandler Update;

        public void OnUpdate(object sender, EventArgs e)
        {
            Update?.Invoke(sender, e);
        }

        public frmDetainLicenseApplication()
        {
            InitializeComponent();
            this.AcceptButton = btnDetain;
        }

        private void CheckLicense()
        {
            if (ctrlDriverLicenseInfoWithFilter1.LicenseID == -1)
            {
                ResetForm();
                return;
            }

            LocalLicense = clsLicense.GetLicenseByLicenseID(ctrlDriverLicenseInfoWithFilter1.LicenseID);

            if (LocalLicense == null)
            {
                ResetForm();
                return;
            }

            lblLicenseID.Text = LocalLicense.LicenseID.ToString();
            lblCreatedByUser.Text = clsGlobal.CurrentUser.UserName;

            var detainedLicense = clsDetainedLicense.GetActiveDetainedLicenseByLicenseID(LocalLicense.LicenseID);

            if (detainedLicense != null)
            {
                lblDetainID.Text = detainedLicense.DetaindID.ToString();
                lblDetainDate.Text = detainedLicense.DetainDate.ToShortDateString();
                txtFineFees.Text = detainedLicense.FineFees.ToString();

                btnDetain.Enabled = false;
                llShowLicenseInfo.Enabled = true;
                llShowLicenseHistory.Enabled = true;
                return;
            }

            lblDetainID.Text = "N/A";
            lblDetainDate.Text = DateTime.Now.ToShortDateString();
            txtFineFees.Text = string.Empty;

            btnDetain.Enabled = LocalLicense.IsActive;
            llShowLicenseInfo.Enabled = true;
            llShowLicenseHistory.Enabled = true;
        }

        private void ResetForm()
        {
            LocalLicense = null;

            lblLicenseID.Text = "N/A";
            lblDetainID.Text = "N/A";
            lblDetainDate.Text = "N/A";
            lblCreatedByUser.Text = "N/A";
            txtFineFees.Text = string.Empty;

            btnDetain.Enabled = false;
            llShowLicenseInfo.Enabled = false;
            llShowLicenseHistory.Enabled = false;
        }

        private void ctrlDriverLicenseInfoWithFilter1_search(object sender, EventArgs e)
        {
            CheckLicense();
        }

        private void btnDetain_Click(object sender, EventArgs e)
        {
            if (LocalLicense == null)
            {
                MessageBox.Show("Please select a license first.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!decimal.TryParse(txtFineFees.Text, out decimal fineFees) || fineFees < 0)
            {
                MessageBox.Show("Please enter a valid fine fee.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtFineFees.Focus();
                return;
            }

            var detainedLicense = new clsDetainedLicense(LocalLicense.LicenseID,fineFees,clsGlobal.CurrentUser.UserID);

            var result = detainedLicense.Save();

            if (!result.IsValid)
            {
                MessageBox.Show(
                    string.Join(Environment.NewLine, result.Errors),
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show(
                $"License detained successfully.\n\nDetain ID: {detainedLicense.DetaindID}",
                "License Detained",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            CheckLicense();
            OnUpdate(this, e);
        }

        private void txtFineFees_TextChanged(object sender, EventArgs e)
        {
            btnDetain.Enabled = LocalLicense != null
                && LocalLicense.IsActive
                && decimal.TryParse(txtFineFees.Text, out decimal fineFees)
                && fineFees >= 0;
        }

        private void llShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (LocalLicense == null)
                return;

            frmShowLicenseInfo frm = new frmShowLicenseInfo(LocalLicense.LicenseID);
            frm.MdiParent = MdiParent;
            frm.Show();
        }

        private void llShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (LocalLicense == null)
                return;

            int personID = clsDriver.GetPersonIDByDriverID(LocalLicense.DriverID);

            frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory(personID);
            frm.MdiParent = MdiParent;
            frm.Show();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}