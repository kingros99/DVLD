using BL;
using UI.Licenses;

namespace UI.Applications.International_License
{
    public partial class frmNewInternationalLicenseApplication : Form
    {
        public clsLicense LocalLicense;

        public event EventHandler Update;

        public void OnUpdate(object sender,EventArgs e)
        {
            Update?.Invoke(sender,e);
        }

        public frmNewInternationalLicenseApplication()
        {
            InitializeComponent();
            this.AcceptButton = ctrlDriverLicenseInfoWithFilter2.SearchButton;
        }

        public frmNewInternationalLicenseApplication(int localLicenseID) : this()
        {
            ctrlDriverLicenseInfoWithFilter2.LoadData(localLicenseID);
        }

        public void LoadBasicData()
        {
            lblApplicationDate.Text = DateTime.Now.ToShortDateString();
            lblIssueDate.Text = DateTime.Now.ToShortDateString();
            lblExpirationDate.Text = DateTime.Now.AddYears(1).ToShortDateString();
            lblFees.Text = clsApplicationType.GetApplicationTypeFeesByApplicationType(
                enApplicationType.NewInternationalLicense).ToString();
            lblCreatedByUser.Text = clsGlobal.CurrentUser.UserName;
        }

        private void frmNewInternationalLicenseApplication_Load(object sender, EventArgs e)
        {
            LoadBasicData();
        }

        private void CheckLicense()
        {
            if (ctrlDriverLicenseInfoWithFilter2.LicenseID == -1)
            {
                llShowLicenseHistory.Enabled = false;
                llShowLicenseInfo.Enabled = false;
                btnIssueLicense.Enabled = false;

                return;
            }

            LocalLicense = clsLicense.GetLicenseByLicenseID(
                ctrlDriverLicenseInfoWithFilter2.LicenseID);

            if (LocalLicense == null)
            {
                llShowLicenseHistory.Enabled = false;
                llShowLicenseInfo.Enabled = false;
                return;
            }

            lblLocalLicenseID.Text = LocalLicense.LicenseID.ToString();
            llShowLicenseHistory.Enabled = true;

            var result = clsInternationalLicense
                .GetActiveInternationalLicenseByDriverID(LocalLicense.DriverID);

            llShowLicenseInfo.Enabled = result.IsFound;

            if (result.IsFound)
            {
                lblApplicationID.Text =
                    clsInternationalLicense
                        .GetApplicationIDByInternationalLicenseID(result.InternationalLicenseID)
                        .ToString();

                lblInternationalLicenseID.Text =
                    result.InternationalLicenseID.ToString();
                btnIssueLicense.Enabled = false;
            }
            else
            {
                btnIssueLicense.Enabled = true;
            }
        }

        private void ctrlDriverLicenseInfoWithFilter2_search(object sender, EventArgs e)
        {
            CheckLicense();
      
        }

        private void llShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            int personID = clsDriver.GetPersonIDByDriverID(LocalLicense.DriverID);

            frmShowPersonLicenseHistory frm =
                new frmShowPersonLicenseHistory(personID);

            frm.MdiParent = this.MdiParent;
            frm.Show();
        }

        private void llShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            var result = clsInternationalLicense
                .GetActiveInternationalLicenseByDriverID(LocalLicense.DriverID);

            frmShowInternationalLicenseInfo frm =
                new frmShowInternationalLicenseInfo(result.InternationalLicenseID);

            frm.MdiParent = this.MdiParent;
            frm.Show();
        }

        private void btnIssueLicense_Click(object sender, EventArgs e)
        {
          

            clsInternationalLicense newInternationalLicense =
                new clsInternationalLicense(
                    LocalLicense.DriverID,
                    LocalLicense.LicenseID,
                    DateTime.Now,
                    clsGlobal.CurrentUser.UserID);

            var result = newInternationalLicense.Save();

            if (!result.IsValid)
            {
                MessageBox.Show(
                    String.Join(Environment.NewLine,result.Errors),
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            lblApplicationID.Text = newInternationalLicense.ApplicationID.ToString();

            lblInternationalLicenseID.Text =newInternationalLicense.InternationalLicenseID.ToString();

            MessageBox.Show(
                $"International license issued successfully.\n\n" +
                $"International License ID: {newInternationalLicense.InternationalLicenseID}",
                "License Issued",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            CheckLicense();
            OnUpdate(this,e);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
