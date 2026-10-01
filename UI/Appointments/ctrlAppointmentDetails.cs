using BL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.DirectoryServices.ActiveDirectory;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace UI.Appointments
{
    public partial class ctrlAppointmentDetails : UserControl
    {
        clsLocalDrivingLicenseApplications localDrivingLicenseApplication;

        enTestType TestTypeID;

        int TestAppointmentID;

        public int TestID;
        public ctrlAppointmentDetails()
        {
            InitializeComponent();
        }
        public void LoadData(int TestAppointmentID)
        {
            this.TestAppointmentID = TestAppointmentID;
            var appointment = clsTestAppointment.GetAppointmentByID(TestAppointmentID);
            this.localDrivingLicenseApplication = appointment!.LocalApplication;
            this.TestTypeID = appointment.TestTypeID;


            lblLocalDrivingLicenseAppID.Text = localDrivingLicenseApplication.LocaldrivingLicenseApplicationsID.ToString();

            lblDrivingClass.Text = clsGlobal.GetEnumDescription(localDrivingLicenseApplication.LicenseClassID);

            lblFullName.Text = localDrivingLicenseApplication.Person.FullName;

            int failedTrials = clsTest.GetFailedTrialsByLocalDrivingIdAndTypes(localDrivingLicenseApplication.LocaldrivingLicenseApplicationsID, (int)TestTypeID);

            lblTrial.Text = failedTrials.ToString();

            lblFees.Text = clsTestAppointment.GetAppointmentByID(TestAppointmentID)!.PaidFees.ToString("C");

            _HandlePhotoBasedOntype();

        }

        public void SetTestID(int TestID)
        {
            this.TestID = TestID;
            lblTestID.Text = TestID.ToString();
            lblTestID.Enabled = true;
        }

        private void _HandlePhotoBasedOntype()
        {
            switch (TestTypeID)
            {
                case enTestType.VisionTest:
                    pbTestTypeImage.Image = Properties.Resources.Vision_512;
                    break;

                case enTestType.WrittenTheoryTest:
                    pbTestTypeImage.Image = Properties.Resources.Written_Test_512;
                    break;

                case enTestType.PracticalStreetTest:
                    pbTestTypeImage.Image = Properties.Resources.driving_test_512;
                    break;
            }
        }


    }
}

