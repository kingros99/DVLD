using BL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace UI.Applications.Local_Driving_License
{
    public partial class frmAddUpdateLocalDrivingLicesnseApplication : Form
    {
        public enMode mode;


        public event EventHandler Update;

        public void OnUpdate(object sender, EventArgs e)
        {
            Update?.Invoke(this, e);
        }
        public frmAddUpdateLocalDrivingLicesnseApplication()
        {
            InitializeComponent();
            FillData();
        }

        public void FillData()
        {
            lblFees.Text = clsApplicationType.GetApplicationTypeFeesByApplicationType(enApplicationType.NewLocalDrivingLicenseService).ToString();
            lblCreatedByUser.Text = clsGlobal.CurrentUser.UserName;
            lblApplicationDate.Text = DateTime.Now.ToShortDateString();
            cbLicenseClass.DataSource =clsGlobal.GetEnumDescriptions<enLicenseClass>();
            cbLicenseClass.SelectedIndex = 0;
           

        }

        private void btnApplicationInfoNext_Click(object sender, EventArgs e)
        {
            if (ctrlPersonCardWithFilter1.PersonID <= 0)
            {
                MessageBox.Show("Please select a person first.");
                return;
            }
            //safe index check if it is the last tab Nice..
            if (tcApplicationInfo.SelectedIndex < tcApplicationInfo.TabCount - 1)
            { tcApplicationInfo.SelectedIndex++;
                btnSave.Enabled = true;
            }
        }

        private void tcApplicationInfo_Selecting(object sender, TabControlCancelEventArgs e)
        {
            if (ctrlPersonCardWithFilter1.PersonID <= 0)
            { //block direct selecting of tab
                e.Cancel = true;
            }
        }


        private void btnSave_Click(object sender, EventArgs e)
        {
            var LicenseClass = (enLicenseClass)(cbLicenseClass.SelectedIndex + 1);

            var newLocalApplication = new clsLocalDrivingLicenseApplications(
                ctrlPersonCardWithFilter1.PersonID,
                DateTime.Now,
                enApplicationType.NewLocalDrivingLicenseService,
                decimal.Parse(lblFees.Text),
                clsGlobal.CurrentUser.UserID,
                LicenseClass);

            var result = newLocalApplication.Save();

            if (result.IsValid)
            {
                MessageBox.Show(
                    $"Application created successfully.\nApplication ID: {newLocalApplication.ApplicationID}",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                lblLocalDrivingLicebseApplicationID.Text =
                    newLocalApplication.ApplicationID.ToString();

                OnUpdate(sender, e);
                return;
            }

            MessageBox.Show(
                string.Join(Environment.NewLine, result.Errors),
                "Validation Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

