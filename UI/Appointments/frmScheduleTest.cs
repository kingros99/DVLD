using BL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace UI.Appointments
{
    public partial class frmScheduleTest : Form
    {
        int _LocalDrivingLicenseApplicationID;

        public EventHandler Update;


        public void OnUpdate(object sender, EventArgs e)
        {
            Update?.Invoke(this, e);
        }

        enTestType TestType;

        enMode mode;

        int _TestAppointmentID;


        public frmScheduleTest(int LocalDrivingLicenseApplicationID, enTestType TestType,enMode mode,int TestAppointmentID=-1)
        {
            InitializeComponent();
            _LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID;
            this.TestType = TestType;
            this.mode = mode;
            this._TestAppointmentID = TestAppointmentID;
        }


        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmScheduleTest_Load(object sender, EventArgs e)
        {
            ctrlScheduleTest1.LoadData(this.mode, _LocalDrivingLicenseApplicationID, this.TestType,this._TestAppointmentID);
            ctrlScheduleTest1.Update += OnUpdate;
        }
    }
}
