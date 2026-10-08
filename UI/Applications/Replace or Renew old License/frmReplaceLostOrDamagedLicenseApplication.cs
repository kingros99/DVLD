
using BL;
using UI.Licenses;

namespace UI.Applications.Replace_or_Renew_old_License
{
    public partial class frmReplaceLostOrDamagedLicenseApplication : Form
    {
        private clsLicense LocalLicense;

        private enApplicationType SelectedApplicationType =>
            rbLostLicense.Checked
                ? enApplicationType.ReplacementForLostDrivingLicense
                : enApplicationType.ReplacementForDamagedDrivingLicense;



        public frmReplaceLostOrDamagedLicenseApplication()
        {
            InitializeComponent();

            AcceptButton = ctrlDriverLicenseInfoWithFilter1.SearchButton;

            btnClose.Click += (s, e) => Close();
            btnIssueReplacement.Click += btnIssueReplacement_Click;
            llShowLicenseInfo.LinkClicked += llShowLicenseInfo_LinkClicked;
            llShowLicenseHistory.LinkClicked += llShowLicenseHistory_LinkClicked;

            rbDamagedLicense.Checked = true;
            LoadBasicData();
        }

        private void LoadBasicData()
        {
            lblRreplacedLicenseID.Text = "???";
            lblApplicationID.Text = "???";
            lblApplicationDate.Text = DateTime.Now.ToShortDateString();
            lblCreatedByUser.Text = clsGlobal.CurrentUser.UserName;
            lblOldLicenseID.Text = "???";

            UpdateApplicationType();
        }

        private void UpdateApplicationType()
        {
            lblApplicationFees.Text =clsApplicationType.GetApplicationTypeFeesByApplicationType(SelectedApplicationType).ToString();

            gpApplicationInfo.Text =$"Application Info for {clsGlobal.GetEnumDescription(SelectedApplicationType)}";

            lblTitle.Text = rbLostLicense.Checked
                ? "Lost License Replacement"
                : "Damaged License Replacement";
        }

        private void CheckLicense()
        {
            if (ctrlDriverLicenseInfoWithFilter1.LicenseID == -1)
            {
                LocalLicense = null;

                lblOldLicenseID.Text = "???";
                lblRreplacedLicenseID.Text = "???";
                lblApplicationID.Text = "???";

                btnIssueReplacement.Enabled = false;
                llShowLicenseInfo.Enabled = false;
                llShowLicenseHistory.Enabled = false;

                return;
            }

            LocalLicense = clsLicense.GetLicenseByLicenseID(
                ctrlDriverLicenseInfoWithFilter1.LicenseID);

            if (LocalLicense == null)
            {
                btnIssueReplacement.Enabled = false;
                llShowLicenseInfo.Enabled = false;
                llShowLicenseHistory.Enabled = false;
                return;
            }

            lblOldLicenseID.Text = LocalLicense.LicenseID.ToString();

            bool canReplace = LocalLicense.IsActive;

            btnIssueReplacement.Enabled = canReplace;
            llShowLicenseInfo.Enabled = true;
            llShowLicenseHistory.Enabled = true;
        }

        private void rbDamagedLicense_CheckedChanged(object sender, EventArgs e)
        {
            if (!rbDamagedLicense.Checked)
                return;
            UpdateApplicationType();
        }

        private void rbLostLicense_CheckedChanged(object sender, EventArgs e)
        {
            if (!rbLostLicense.Checked)
                return;
            UpdateApplicationType();
        }

        private void ctrlDriverLicenseInfoWithFilter1_search(object sender, EventArgs e)
        {
            CheckLicense();
        }

        private void btnIssueReplacement_Click(object sender, EventArgs e)
        {
            if (LocalLicense == null)
                return;

            var result = rbLostLicense.Checked
                ? LocalLicense.ReplaceLostLicense(
                    string.Empty, clsGlobal.CurrentUser.UserID)
                : LocalLicense.ReplaceDamagedLicense(
                    string.Empty, clsGlobal.CurrentUser.UserID);

            if (!result.IsValid)
            {
                MessageBox.Show(
                    string.Join(Environment.NewLine, result.Errors),
                    "License Replacement",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            lblRreplacedLicenseID.Text =LocalLicense.LicenseID.ToString();

            lblApplicationID.Text =LocalLicense.ApplicationID.ToString();

            MessageBox.Show(
                $"License replaced successfully!\n\n" +
                $"New License ID: {LocalLicense.LicenseID}\n" +
                $"Application ID: {LocalLicense.ApplicationID}",
                "License Replacement",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            btnIssueReplacement.Enabled = false;
            ctrlDriverLicenseInfoWithFilter1.Enabled = false;
            rbLostLicense.Enabled = false;
            rbDamagedLicense.Enabled = false;
        }

        private void llShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (LocalLicense == null)
                return;

            var frm = new frmShowLicenseInfo(LocalLicense.LicenseID);
            frm.MdiParent = MdiParent;
            frm.Show();
        }

        private void llShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (LocalLicense == null)
                return;

            int personID =clsDriver.GetPersonIDByDriverID(LocalLicense.DriverID);

            var frm = new frmShowPersonLicenseHistory(personID);
            frm.MdiParent = MdiParent;
            frm.Show();
        }
    }
}