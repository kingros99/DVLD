using BL;

namespace UI.Tests
{
    public partial class frmTakeTest : Form
    {
        public event EventHandler Update;

        public void OnUpdate(object sender, EventArgs e)
        {
            Update?.Invoke(this, e);
        }
        int appointmentID;
        public frmTakeTest(int appointmentID)
        {
            InitializeComponent();
            this.appointmentID = appointmentID;
        }

        private void frmTakeTest_Load(object sender, EventArgs e)
        {

           
            ctrlSecheduledTest1.LoadData(appointmentID);

        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            clsTest test = new clsTest(appointmentID, rbPass.Checked, txtNotes.Text==""? null:txtNotes.Text , clsGlobal.CurrentUser.UserID);

            var saveResult = test.Save();
            if (saveResult.IsValid)
            {
                MessageBox.Show("Test saved successfully.");
                ctrlSecheduledTest1.SetTestID(test.TestID);
                clsTestAppointment.LockAppointment(appointmentID);
                if (rbPass.Checked)
                {
                    OnUpdate(this, EventArgs.Empty);
                }


            }
            else
            {

                MessageBox.Show(String.Join("\n", saveResult.Errors), "Validation Errors", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
