using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace UI.Applications.Local_Driving_License
{
    public partial class frmLocalDrivingLicenseApplicationInfo : Form
    {

        public event EventHandler Update;

        public void OnUpdate(object sender, EventArgs e)
        {
            Update?.Invoke(this, e);
        }
        public frmLocalDrivingLicenseApplicationInfo(int localDrivingApplicationID)
        {
            InitializeComponent();
            ctrlDrivingLicenseApplicationInfo1.LoadData(localDrivingApplicationID);
            ctrlDrivingLicenseApplicationInfo1.Update += OnUpdate;

        }

        private void ctrlDrivingLicenseApplicationInfo1_Load(object sender, EventArgs e)
        {

        }

        

        private void frmLocalDrivingLicenseApplicationInfo_Load(object sender, EventArgs e)
        {

        }
    }
}
