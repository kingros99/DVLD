using BL;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace UI.Applications.Controls
{
    public partial class ctrlLocalApplicationFeesDetails : UserControl
    {
        private int _localApplicationID = -1;



        public ctrlLocalApplicationFeesDetails()
        {
            InitializeComponent();
        }

        public void LoadData(int localApplicationID)
        {
            clsApplicationFeesDetails? feesDetails = clsApplicationFeesDetails.GetFeesDetailsByLocalApplicationID(localApplicationID);

            if (feesDetails is null)
            {
                ResetDefaultValues();
                MessageBox.Show($"No fee details found for Local Application ID = {localApplicationID}.",
                    "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _localApplicationID = feesDetails.LocalDrivingLicenseApplicationID;

            // 1. Application Information Labels
            lblApplicationIDValue.Text = feesDetails.ApplicationID.ToString();
            lblApplicationDateValue.Text = feesDetails.ApplicationDate.ToString("dd/MM/yyyy");
            lblLastStatusDateValue.Text = feesDetails.LastStatusDate.ToString("dd/MM/yyyy");

            // If you have BLL classes for LicenseClass and ApplicationType, you can replace these with:
            // lblLicenseClassValue.Text = clsLicenseClass.Find(feesDetails.LicenseClassID)?.ClassName ?? $"Class #{feesDetails.LicenseClassID}";
            // lblApplicationTypeValue.Text = clsApplicationType.Find(feesDetails.ApplicationTypeID)?.Title ?? $"Type #{feesDetails.ApplicationTypeID}";
            lblLicenseClassValue.Text = clsGlobal.GetEnumDescription(feesDetails.LicenseClassID);
            lblApplicationTypeValue.Text = clsGlobal.GetEnumDescription(feesDetails.ApplicationTypeID);

            lblStatusValue.Text = clsGlobal.GetEnumDescription(feesDetails.ApplicationStatus);
            ApplyStatusColor(feesDetails.ApplicationStatus);

            // 2. Fees Labels
            lblApplicationFeesValue.Text = feesDetails.ApplicationFees.ToString("F2");
            lblAppointmentsFeesValue.Text = feesDetails.AppointmentsFees.ToString("F2");
            lblRetakesFeesValue.Text = feesDetails.RetakesFees.ToString("F2");
            lblLicenseIssueFeesValue.Text = feesDetails.LicenseIssueFees.ToString("F2");

            // 3. Counts Labels
            lblAppointmentsCountValue.Text = feesDetails.AppointmentsCount.ToString();
            lblRetakesCountValue.Text = feesDetails.RetakesCount.ToString();

            // 4. Total Paid Label
            lblTotalPaidValue.Text = feesDetails.TotalPaidFees.ToString("F2");
        }

        public void ResetDefaultValues()
        {
            _localApplicationID = -1;

            lblApplicationIDValue.Text = "[????]";
            lblLicenseClassValue.Text = "[????]";
            lblApplicationDateValue.Text = "[??/??/????]";
            lblApplicationTypeValue.Text = "[????]";
            lblStatusValue.Text = "[????]";
            lblLastStatusDateValue.Text = "[??/??/????]";

            lblApplicationFeesValue.Text = "0.00";
            lblAppointmentsFeesValue.Text = "0.00";
            lblRetakesFeesValue.Text = "0.00";
            lblLicenseIssueFeesValue.Text = "0.00";

            lblAppointmentsCountValue.Text = "0";
            lblRetakesCountValue.Text = "0";
            lblTotalPaidValue.Text = "0.00";

            lblStatusValue.ForeColor = Color.FromArgb(100, 116, 139);
        }
        private void ApplyStatusColor(enApplicationStatus status)
        {
            lblStatusValue.ForeColor = status switch
            {
                enApplicationStatus.New => Color.FromArgb(2, 132, 199),       // Sky Blue
                enApplicationStatus.Cancelled => Color.FromArgb(220, 38, 38), // Crimson Red
                enApplicationStatus.Completed => Color.FromArgb(22, 163, 74), // Emerald Green
                _ => Color.FromArgb(15, 23, 42)                               // Dark Slate (Default)
            };
        }

    }
}