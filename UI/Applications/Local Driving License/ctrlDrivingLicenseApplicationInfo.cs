using BL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using UI.Applications.Controls;

namespace UI.Applications.Local_Driving_License
{
    public partial class ctrlDrivingLicenseApplicationInfo : UserControl
    {
        int localDrivingApplicationID;

        clsLocalDrivingLicenseApplications localDrivingLicenseApplication;

        public event EventHandler Update;

        public ctrlDrivingLicenseApplicationInfo()
        {
            InitializeComponent();
        }

        public void LoadData(int localDrivingApplicationID)
        {
            this.localDrivingApplicationID = localDrivingApplicationID;
            localDrivingLicenseApplication =
                clsLocalDrivingLicenseApplications.GetLocaldrivingLicenseApplicationByID(
                    localDrivingApplicationID);

            if (localDrivingLicenseApplication != null)
            {
                FillData();
                return;
            }
        }

        private void FillData()
        {
            lblLocalDrivingLicenseApplicationID.Text =
                localDrivingApplicationID.ToString();

            lblPassedTests.Text =
                clsLocalDrivingLicenseApplications
                .GetPassedTestsPerLocalApplicationByAppID(localDrivingApplicationID)
                .ToString();

            if (lblPassedTests.Text == "3")
            {
                llShowLicenceInfo.Enabled = true;
                lblAppliedFor.Text = "Hanle later";
            }
            else
            {
                llShowLicenceInfo.Enabled = false;
                lblAppliedFor.Text = "???";
            }

            ctrlApplicationBasicInfo1.LoadData(localDrivingLicenseApplication!);
            ctrlApplicationBasicInfo1.Update += OnUpdate;
        }

        public void OnUpdate(object sender, EventArgs e)
        {
            Update?.Invoke(this, e);
        }

        private void llShowLicenceInfo_LinkClicked(
            object sender,
            LinkLabelLinkClickedEventArgs e)
        {
            //later
        }

        private void ctrlApplicationBasicInfo1_Load(
            object sender,
            EventArgs e)
        {
        }
    }
}