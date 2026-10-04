using BL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace UI.Licenses
{
    public partial class frmIssueDriverLicenseFirstTime : Form
    {
        int localDrivingLicenseApplicationID;

        public event EventHandler Update;

        public void OnUpdate(object sender, EventArgs e)
        {
            Update?.Invoke(this, e);
        }
        public frmIssueDriverLicenseFirstTime(int localDrivingLicenseApplication)
        {
            InitializeComponent();
            this.localDrivingLicenseApplicationID = localDrivingLicenseApplication;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnIssueLicense_Click(object sender, EventArgs e)
        {
 
            clsLicense license = new clsLicense(ctrlDrivingLicenseApplicationInfo1.localDrivingLicenseApplication.ApplicationID, ctrlDrivingLicenseApplicationInfo1.localDrivingLicenseApplication.LicenseClassID
                , DateTime.Now, DateTime.Now.AddYears(clsLicenseClass.GetDefaultValidityLengthByID((int)ctrlDrivingLicenseApplicationInfo1.localDrivingLicenseApplication.LicenseClassID))
                ,txtNotes.Text==""? null:txtNotes.Text , clsLicenseClass.GetPriceOfLicenseClassByID((int)ctrlDrivingLicenseApplicationInfo1.localDrivingLicenseApplication.LicenseClassID), true,
                enIssueReason.FirstTime, clsGlobal.CurrentUser.UserID);
            var result = license.Save();

            if (result.IsValid)
            {
                MessageBox.Show(
                    @$"License issued successfully!

License ID: {license.LicenseID}
Driver ID: {license.DriverID}",
                    "License Issued",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
               clsApplication.ChangeStatus(ctrlDrivingLicenseApplicationInfo1.localDrivingLicenseApplication.ApplicationID,enApplicationStatus.Completed);
                OnUpdate(this, e);

            }
            else
            {
                MessageBox.Show(
                    string.Join(Environment.NewLine, result.Errors),
                    "Failed to Issue License",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

        }


        private void frmIssueDriverLicenseFirstTime_Load(object sender, EventArgs e)
        {
            ctrlDrivingLicenseApplicationInfo1.LoadData(localDrivingLicenseApplicationID);
        }
    }
}
