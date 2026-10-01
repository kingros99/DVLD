using BL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using UI.Applications;
using UI.Tests;

namespace UI.Appointments
{
    public partial class frmManageTestTypeAppointments : Form
    {
        public event EventHandler Update;

        public void OnUpdate(object sender, EventArgs e)
        {
            Update?.Invoke(this, e);
        }
        private DataTable _dtLicenseTestAppointments;
        private int _LocalDrivingLicenseApplicationID;
        private enTestType _TestType;   
        
        public frmManageTestTypeAppointments(int LocalDrivingLicenseApplicationID, enTestType TestType)
        {
            InitializeComponent();
            _LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID;
            _TestType = TestType;
            LoadData();
        }


        private void LoadData()
        {
            HandleMainPhoto();
            lblTitle.Text = $"{clsGlobal.GetEnumDescription(_TestType)} Test Appointments";
            ctrlDrivingLicenseApplicationInfo1.LoadData(_LocalDrivingLicenseApplicationID);
            LoadGridData();


        }

        private void LoadGridData()
        {
            _dtLicenseTestAppointments = clsTestAppointment.GetAllAppointmentsByLocalDrivingLicenseApplicationIDandType(_LocalDrivingLicenseApplicationID, _TestType);
            dgvLicenseTestAppointments.DataSource = _dtLicenseTestAppointments;
            lblRecordsCount.Text = $"Total Records: {_dtLicenseTestAppointments.Rows.Count}";
        }
      
       private void HandleMainPhoto()
        {
            switch (_TestType)
            {
                case enTestType.VisionTest:
                    pbTestTypeImage.Image = Properties.Resources.Vision_512;
                    break;
                case enTestType.WrittenTheoryTest:
                    pbTestTypeImage.Image = Properties.Resources.Written_Test_512;
                    break;
                case enTestType.PracticalStreetTest:
                    pbTestTypeImage.Image = Properties.Resources.Street_Test_32;
                    break;
                default:
                    pbTestTypeImage.Image = null;
                    break;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAddNewAppointment_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dgvLicenseTestAppointments.Rows)
            {
                if (!Convert.ToBoolean(row.Cells["IsLocked"].Value))
                {
                    MessageBox.Show("You Already Have An Appointment Scheduled");
                    return;
                }
            }
            frmScheduleTest frmEditApplicationType = new frmScheduleTest(_LocalDrivingLicenseApplicationID, _TestType, BL.enMode.New);
            frmEditApplicationType.Update += (s, args) => LoadGridData();
            frmEditApplicationType.ShowDialog();

        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int _TestAppointmentID = Convert.ToInt32(dgvLicenseTestAppointments.SelectedRows[0].Cells["TestAppointmentID"].Value);
            frmScheduleTest frmEditTestAppointment = new frmScheduleTest(_LocalDrivingLicenseApplicationID, _TestType, BL.enMode.Update,_TestAppointmentID);
            frmEditTestAppointment.Update += (s, args) => LoadGridData();
            frmEditTestAppointment.ShowDialog();
        }

        private void takeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int _TestAppointmentID = Convert.ToInt32(dgvLicenseTestAppointments.SelectedRows[0].Cells["TestAppointmentID"].Value);
            frmTakeTest frm = new frmTakeTest(_TestAppointmentID);
            frm.Update += (s, args) => LoadGridData();
            frm.Update +=OnUpdate;
            frm.ShowDialog();

        }


    }
}
