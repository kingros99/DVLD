using BL;
using System.Data;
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
            frmScheduleTest frmEditTestAppointment = new frmScheduleTest(_LocalDrivingLicenseApplicationID, _TestType, BL.enMode.Update, _TestAppointmentID);
            frmEditTestAppointment.Update += (s, args) => LoadGridData();
            frmEditTestAppointment.ShowDialog();
        }

        private void takeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int _TestAppointmentID = Convert.ToInt32(dgvLicenseTestAppointments.SelectedRows[0].Cells["TestAppointmentID"].Value);
            frmTakeTest frm = new frmTakeTest(_TestAppointmentID);
            frm.Update += (s, args) => LoadGridData();
            frm.Update += OnUpdate;
            frm.ShowDialog();

        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // This is a critical operation, so it is disabled in the UI.
            // The API is kept available in case an unexpected scenario requires it.


            int _TestAppointmentID = Convert.ToInt32(dgvLicenseTestAppointments.SelectedRows[0].Cells["TestAppointmentID"].Value);

            if (MessageBox.Show("Are you sure you want to delete this appointment?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }
            var result = clsTestAppointment.DeleteAppointmentById(_TestAppointmentID);
            if (result.IsValid)
            {
                MessageBox.Show("Appointment deleted successfully.", "Delete Appointment", MessageBoxButtons.OK, MessageBoxIcon.Information);
                OnUpdate(this, e);
            }
            else
            {
                MessageBox.Show(string.Join(Environment.NewLine, result.Errors), "Failed to Delete Appointment", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
    }
}
