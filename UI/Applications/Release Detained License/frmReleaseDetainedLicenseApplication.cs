using BL;
using System.ComponentModel;
using UI.Licenses;

namespace UI.Applications.Release_Detained_License
{
    public partial class frmReleaseDetainedLicenseApplication : Form
    {
        public clsLicense LocalLicense;
        public clsDetainedLicense DetainedLicense;

        public event EventHandler Update;

        public void OnUpdate(object sender, EventArgs e)
        {
            Update?.Invoke(sender, e);
        }

        public frmReleaseDetainedLicenseApplication()
        {
            InitializeComponent();
            this.AcceptButton = btnRelease;
        }

        public void LoadData(int licenseId)
        {
            ctrlDriverLicenseInfoWithFilter1.Search(licenseId);
            CheckLicense();

        }
        private void LoadBasicData()
        {
            lblApplicationFees.Text = clsApplicationType.GetApplicationTypeFeesByApplicationType(enApplicationType.ReleaseDetainedDrivingLicense).ToString();

            lblCreatedByUser.Text = clsGlobal.CurrentUser.UserName;


        }

        private void CheckLicense()
        {
            ResetForm();

            if (ctrlDriverLicenseInfoWithFilter1.LicenseID == -1)
                return;

            LocalLicense = clsLicense.GetLicenseByLicenseID(
                ctrlDriverLicenseInfoWithFilter1.LicenseID);

            if (LocalLicense == null)
                return;

            lblLicenseID.Text = LocalLicense.LicenseID.ToString();

            llShowLicenseInfo.Enabled = true;
            llShowLicenseHistory.Enabled = true;

            DetainedLicense = clsDetainedLicense.GetActiveDetainedLicenseByLicenseID(LocalLicense.LicenseID);

            if (DetainedLicense == null)
                return;

            lblDetainID.Text = DetainedLicense.DetaindID.ToString();
            lblDetainDate.Text = DetainedLicense.DetainDate.ToShortDateString();
            lblFineFees.Text = DetainedLicense.FineFees.ToString();
            lblApplicationID.Text = "N/A";

            lblTotalFees.Text = (
                DetainedLicense.FineFees +
                clsApplicationType.GetApplicationTypeFeesByApplicationType(
                    enApplicationType.ReleaseDetainedDrivingLicense)
            ).ToString();

            btnRelease.Enabled = true;
        }

        private void ResetForm()
        {
            LocalLicense = null;
            DetainedLicense = null;

            lblLicenseID.Text = "[???]";
            ResetDetainInfo();
        }

        private void ResetDetainInfo()
        {
            DetainedLicense = null;

            lblDetainID.Text = "[???]";
            lblDetainDate.Text = "[??/??/????]";
            lblFineFees.Text = "[$$$$]";
            lblApplicationID.Text = "[????]";
            lblTotalFees.Text = "[$$$$]";

            btnRelease.Enabled = false;
            llShowLicenseInfo.Enabled = false;
            llShowLicenseHistory.Enabled = false;
        }

  
        private void btnRelease_Click(object sender, EventArgs e)
        {
            if (LocalLicense == null || DetainedLicense == null)
            {
                MessageBox.Show("Please select a currently detained license.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var result = clsDetainedLicense.ReleaseDetain(DetainedLicense.LicenseID, clsGlobal.CurrentUser.UserID);

            if (!result.IsValid)
            {
                MessageBox.Show(
                    string.Join(Environment.NewLine, result.Errors),
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }
            DetainedLicense = clsDetainedLicense.GetActiveDetainedLicenseByLicenseID(LocalLicense.LicenseID);
            lblApplicationID.Text = DetainedLicense.ReleaseApplicationID.ToString();

            MessageBox.Show(
                $"License released successfully.\n\nApplication ID: {DetainedLicense.ReleaseApplicationID}",
                "License Released",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            CheckLicense();
            OnUpdate(this, e);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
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

        private void frmReleaseDetainedLicenseApplication_Load(object sender, EventArgs e)
        {
            LoadBasicData();

        }

        private void ctrlDriverLicenseInfoWithFilter1_search_1(object sender, EventArgs e)
        {
            CheckLicense();

        }
    }
}