using BL;
using System;
using System.Windows.Forms;

namespace UI.Appointments
{
    public partial class ctrlAddUpdateApppointment : UserControl
    {
        private enMode SaveMode;
        private bool Retake = false;

        private clsTestType TestType;
        private enTestType TestTypeID;

        private clsLocalDrivingLicenseApplications localDrivingLicenseApplication;

        private int TestAppointmentID;

        private clsTestAppointment testAppointment;

        public event EventHandler Update;

        public ctrlAddUpdateApppointment()
        {
            InitializeComponent();
            dtpTestDate.MinDate = DateTime.Today;
        }

        public void LoadData(enMode Mode, int LocalDrivingLicenseApplicationID, enTestType TestTypeID, int TestAppointmentID = -1)
        {

            this.localDrivingLicenseApplication =clsLocalDrivingLicenseApplications.GetLocaldrivingLicenseApplicationByID(LocalDrivingLicenseApplicationID);

            this.SaveMode = Mode;
            this.TestTypeID = TestTypeID;
            this.TestAppointmentID = TestAppointmentID;
            if (TestAppointmentID != -1)
            {
                testAppointment = clsTestAppointment.GetAppointmentByID(TestAppointmentID);
                dtpTestDate.Value = testAppointment.AppointmentDate;
            }

            lblLocalDrivingLicenseAppID.Text =localDrivingLicenseApplication.LocaldrivingLicenseApplicationsID.ToString();

            lblDrivingClass.Text =clsGlobal.GetEnumDescription(localDrivingLicenseApplication.LicenseClassID);

            lblFullName.Text =localDrivingLicenseApplication.Person.FullName;

            int failedTrials =clsTest.GetFailedTrialsByLocalDrivingIdAndTypes(localDrivingLicenseApplication.LocaldrivingLicenseApplicationsID,(int)TestTypeID);

            lblTrial.Text = failedTrials.ToString();

            Retake = failedTrials > 0;

            TestType = clsTestType.GetTestTypeByID((int)TestTypeID);

            lblFees.Text = TestType.Fees.ToString("C");

            _HandlePhotoBasedOntype();
            _HandleRetakeTestInfo();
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

        private void _HandleRetakeTestInfo()
        {
            if (Retake)
            {
                gbRetakeTestInfo.Enabled = true;
                decimal retakeFees =clsApplicationType.GetApplicationTypeFeesByApplicationType(enApplicationType.RetakeTest);
                lblRetakeAppFees.Text = retakeFees.ToString("C");
                lblTotalFees.Text = (TestType.Fees + retakeFees).ToString("C");
                lblRetakeTestAppID.Text=testAppointment?.RetakeTestApplicationID?.ToString() ?? "N/A";
            }
            else
            {
                gbRetakeTestInfo.Enabled = false;
                lblRetakeAppFees.Text = "0";
                lblTotalFees.Text = TestType.Fees.ToString("C");
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            switch (SaveMode)
            {
                case enMode.New:
                    _SaveNewAppointment();
                    break;

                case enMode.Update:
                    _UpdateAppointment();
                    break;
            }
        }

        private void _SaveNewAppointment()
        {
           testAppointment =
                new clsTestAppointment(
                    TestTypeID,
                    localDrivingLicenseApplication
                        .LocaldrivingLicenseApplicationsID,
                    dtpTestDate.Value,
                    TestType.Fees,
                    clsGlobal.CurrentUser.UserID);

            clsValidationResult result = testAppointment.Save();

            if (!result.IsValid)
            {
                MessageBox.Show(
                    String.Join("\n", result.Errors),
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            MessageBox.Show(
                "Appointment scheduled successfully.",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            lblRetakeTestAppID.Text =testAppointment.RetakeTestApplicationID?.ToString() ?? "N/A";

            OnUpdate();
        }

        private void _UpdateAppointment()
        {
            testAppointment =clsTestAppointment.GetAppointmentByID(TestAppointmentID);

            clsValidationResult result =testAppointment.ChangeDate(dtpTestDate.Value);

            if (!result.IsValid)
            {
                MessageBox.Show(
                    String.Join("\n", result.Errors),
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            MessageBox.Show(
                "Appointment updated successfully.",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            lblRetakeTestAppID.Text =testAppointment.RetakeTestApplicationID?.ToString() ?? "N/A";

            OnUpdate();
        }

        private void OnUpdate()
        {
            Update?.Invoke(this, EventArgs.Empty);
        }
    }
}