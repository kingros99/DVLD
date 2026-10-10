using BL;
using UI.Applications.Local_Driving_License;
using UI.Properties;

namespace UI.Licenses
{
    public partial class ctrlDriverLicenseInfo : UserControl
    {

        public int LicenseID=-1;
        private clsLicense _License;
        public ctrlDriverLicenseInfo()
        {
            InitializeComponent();
            linkLabelFeesDetails.Enabled = linkLabelViewProfile.Enabled = false;
        
        }

        public void LoadData(int licenseID)
        {
            _License = clsLicense.GetLicenseByLicenseID(licenseID);

            if (_License is null)
            {
                MessageBox.Show(
                    "The specified license could not be found.",
                    "License Not Found",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                ResetData();
                return;
            }

            FillData();
        }

        public void LoadData(clsLicense license)
        {
            if (license == null)
            {
                MessageBox.Show(
                    "The license information could not be loaded.",
                    "Invalid License",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                ResetData();

                return;
            }

            _License = license;
            FillData();
        }

        public void FillData()
        {
            this.LicenseID = _License.LicenseID;
            linkLabelFeesDetails.Enabled = true;
            linkLabelViewProfile.Enabled = true;
            lblClass.Text = clsGlobal.GetEnumDescription(_License.LicenseClassID);
            lblFullName.Text = _License.Driver.Person.FullName;
            lblLicenseID.Text = _License.LicenseID.ToString();
            lblNationalNo.Text = _License.Driver.Person.NationalNo;
            lblGendor.Text = _License.Driver.Person.Gender;
            lblIssueDate.Text = _License.IssueDate.ToShortDateString();
            lblIssueReason.Text = clsGlobal.GetEnumDescription(_License.IssueReason);
            lblNotes.Text = _License.Notes ?? "No Notes";
            lblIsActive.Text = _License.IsActive ? "Yes" : "No";
            lblDateOfBirth.Text = _License.Driver.Person.DateOfBirth.ToShortDateString() + " Age:" + _License.Driver.Person.Age;
            lblDriverID.Text = _License.DriverID.ToString();
            lblExpirationDate.Text = _License.ExpirationDate.ToShortDateString();
            lblIsDetained.Text = clsDetainedLicense.IsLicenseDetainedByLicenseID(_License.LicenseID) ? "Yes" : "No"; 
            if (_License.Driver.Person.ImagePath is not null && _License.Driver.Person.ImagePath != "")
            {
                pbPersonImage.Image = Image.FromFile(_License.Driver.Person.ImagePath);
            }

        }

        public void ResetData()
        {
            this.LicenseID = -1;
            linkLabelFeesDetails.Enabled = false;
            linkLabelViewProfile.Enabled = false;
            lblClass.Text = "???"; 
            lblFullName.Text = "???"; 
            lblLicenseID.Text = "???"; 
            lblNationalNo.Text = "???"; 
            lblGendor.Text = "???";
            lblIssueDate.Text = "???";
            lblIssueReason.Text = "???";
            lblNotes.Text = "???";
            lblIsActive.Text = "???";
            lblDateOfBirth.Text = "???"; 
            lblDriverID.Text = "???";
            lblExpirationDate.Text = "???";
            lblIsDetained.Text = "???";
            pbPersonImage.Image = Resources.Male_512;

        }


        private void linkLabelViewProfile_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FrmPersonInfo frmPersonInfo = new FrmPersonInfo(_License.Driver.Person);
            frmPersonInfo.MdiParent = this.FindForm()?.MdiParent; //it can updated the cashed person so we are safe
            frmPersonInfo.Update += (sender, e) => { FillData(); };
            frmPersonInfo.Show();
        }

        private void linkLabelFeesDetails_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmPaidFeesDetails frmPersonInfo = new frmPaidFeesDetails(clsLocalDrivingLicenseApplications.GetLocalApplicationIDByApplicationID(_License.ApplicationID));
            frmPersonInfo.MdiParent = this.FindForm()?.MdiParent; //it can updated the cashed person so we are safe

            frmPersonInfo.Show();
        }
    }
}
