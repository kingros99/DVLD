using BL;
using UI.Licenses;

namespace UI.Applications.Renew_License
{
    public partial class frmRenewLocalDrivingLicenseApplication : Form
    {
        clsLicense LocalLicense;
        public frmRenewLocalDrivingLicenseApplication()
        {
            InitializeComponent();
            this.AcceptButton = ctrlDriverLicenseInfoWithFilter1.SearchButton;

        }

        private void frmRenewLocalDrivingLicenseApplication_Load(object sender, EventArgs e)
        {
            LoadBasicData();
        }

        public void LoadBasicData()
        {
            lblRenewedLicenseID.Text = "???";
            lblApplicationID.Text = "???";
            lblApplicationDate.Text = DateTime.Now.ToShortDateString();
            lblIssueDate.Text = DateTime.Now.ToShortDateString();
            lblApplicationFees.Text = clsApplicationType.GetApplicationTypeFeesByApplicationType(enApplicationType.RenewDrivingLicenseService).ToString();
            lblCreatedByUser.Text = clsGlobal.CurrentUser.UserName;
            lblOldLicenseID.Text = "???";
            lblExpirationDate.Text = "???";
            lblLicenseFees.Text = "???";
            lblTotalFees.Text = "???";
          
        }
        private void CheckLicense()
        {
            if (ctrlDriverLicenseInfoWithFilter1.LicenseID == -1)
            {
                txtNotes.Enabled = llShowLicenseHistory.Enabled = llShowLicenseInfo.Enabled = btnRenewLicense.Enabled = false;
                LoadBasicData();
                return;

            }

            LocalLicense = clsLicense.GetLicenseByLicenseID(ctrlDriverLicenseInfoWithFilter1.LicenseID);

            if (LocalLicense == null)
            {
                llShowLicenseHistory.Enabled = false;
                llShowLicenseInfo.Enabled = false;
                return;
            }

            lblOldLicenseID.Text = LocalLicense.LicenseID.ToString();
            lblExpirationDate.Text = DateTime.Now.AddYears(LocalLicense.LicenseClass.DefaultValidityLength).ToShortDateString();
            lblLicenseFees.Text = (LocalLicense.LicenseClass.Fees).ToString();
            lblTotalFees.Text =(decimal.Parse(lblApplicationFees.Text) + LocalLicense.LicenseClass.Fees).ToString();
           btnRenewLicense.Enabled= txtNotes.Enabled = llShowLicenseInfo.Enabled = llShowLicenseHistory.Enabled = true;


        }

        private void ctrlDriverLicenseInfoWithFilter1_search(object sender, EventArgs e)
        {
            CheckLicense();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnRenewLicense_Click(object sender, EventArgs e)
        {
          var result=  LocalLicense.RenewLicense(txtNotes.Text, clsGlobal.CurrentUser.UserID);
            if (result.IsValid)
            {
                lblRenewedLicenseID.Text = LocalLicense.LicenseID.ToString();
                lblApplicationID.Text = LocalLicense.ApplicationID.ToString();

                MessageBox.Show(
            $"License renewed successfully!\n\n" +
            $"New License ID: {LocalLicense.LicenseID}\n" +
            $"Application ID: {LocalLicense.ApplicationID}",
            "Renew License",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);

                txtNotes.Enabled = false;
                btnRenewLicense.Enabled = false;
                ctrlDriverLicenseInfoWithFilter1.Enabled = false;
            }
            else
            {
                MessageBox.Show(
                    String.Join(Environment.NewLine,result.Errors),
                    "Renew License",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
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
            frmShowLicenseInfo frm =new frmShowLicenseInfo(LocalLicense.LicenseID);

            frm.MdiParent = this.MdiParent;
            frm.Show();
        }
    }
}
