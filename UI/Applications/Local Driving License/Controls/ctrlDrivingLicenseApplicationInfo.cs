using BL;
using System;
using System.Windows.Forms;

namespace UI.Applications.Local_Driving_License
{
    public partial class ctrlDrivingLicenseApplicationInfo : UserControl
    {
        public clsLocalDrivingLicenseApplications localDrivingLicenseApplication;

        public event EventHandler Update;

        public ctrlDrivingLicenseApplicationInfo()
        {
            InitializeComponent();
            ctrlApplicationBasicInfo1.Update += OnUpdate;
        }

        // Load an existing local driving license application to avoid another database query.
        public void LoadData(clsLocalDrivingLicenseApplications localDrivingLicenseApplication)
        {
            this.localDrivingLicenseApplication = localDrivingLicenseApplication;

            if (this.localDrivingLicenseApplication == null)
                return;

            FillData();
        }

        public void LoadData(int localDrivingApplicationID)
        {
            LoadData(
                clsLocalDrivingLicenseApplications
                .GetLocaldrivingLicenseApplicationByID(localDrivingApplicationID));
        }

        private void FillData()
        {
            lblLocalDrivingLicenseApplicationID.Text = localDrivingLicenseApplication.LocaldrivingLicenseApplicationsID.ToString();

            int passedTests =
                clsLocalDrivingLicenseApplications
                .GetPassedTestsPerLocalApplicationByLocalApplicationID(
                    localDrivingLicenseApplication.LocaldrivingLicenseApplicationsID);

            lblPassedTests.Text = passedTests.ToString();

            if (passedTests == 3)
            {
                llShowLicenceInfo.Enabled = true;
                lblAppliedFor.Text = clsGlobal.GetEnumDescription(localDrivingLicenseApplication.LicenseClassID);
            }
            else
            {
                llShowLicenceInfo.Enabled = false;
                lblAppliedFor.Text = "???";
            }

            ctrlApplicationBasicInfo1.LoadData(localDrivingLicenseApplication);
        }

        public void OnUpdate(object sender, EventArgs e)
        {
            Update?.Invoke(this, e);
        }

        private void llShowLicenceInfo_LinkClicked(
            object sender,
            LinkLabelLinkClickedEventArgs e)
        {
            // later
        }

        private void ctrlApplicationBasicInfo1_Load(
            object sender,
            EventArgs e)
        {
        }
    }
}