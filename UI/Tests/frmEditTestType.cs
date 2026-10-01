using BL;
using System.ComponentModel;

namespace UI.Tests
{
    public partial class frmEditTestType : Form
    {
        public event EventHandler update;

        public clsTestType testType;
        public int TestTypeID;

        private void OnUpdate(object sender, EventArgs e)
        {
            update?.Invoke(this, e);
        }

        public frmEditTestType(int TestTypeID)
        {
            InitializeComponent();
            this.TestTypeID = TestTypeID;
            LoadDataTestTypeToEditData();
        }

        public void LoadDataTestTypeToEditData()
        {
            testType = clsTestType.GetTestTypeByID(this.TestTypeID);
            lblTestTypeID.Text = TestTypeID.ToString();
            txtTitle.Text = testType.Title;
            txtDescription.Text = testType.Description;
            txtFees.Text = testType.Fees.ToString();
        }

        public bool IsTitleUnique()
        {
            return clsTestType.DoesTitleExists(txtTitle.Text, TestTypeID);
        }

        public bool AreFeesRight()
        {
            double fees = txtFees.Text != "" ? Convert.ToDouble(txtFees.Text) : 0;
            return fees >= 5;
        }

        public void FillNewTestTypeData()
        {
            testType.Title = txtTitle.Text;
            testType.Description = txtDescription.Text;
            testType.Fees = Convert.ToDecimal(txtFees.Text);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Please fix the flashing errors before saving.");
                return;
            }

            FillNewTestTypeData();
            var result = testType.Save();

            HandleSaveMesage(result,e);

        }

        public void HandleSaveMesage(clsValidationResult saveResult,EventArgs e)
        {
            if (saveResult.IsValid)
            {
                MessageBox.Show(
                    "Test type saved successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                OnUpdate(this, e);
            }
            else
            {
                MessageBox.Show(
                    string.Join(Environment.NewLine, saveResult.Errors),
                    "Save Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtFees_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsLetter(e.KeyChar))
            {
                errorProvider1.SetError(
                    txtFees,
                    "Letters are not allowed. Please enter numbers.");

                e.Handled = true;
            }
            else
            {
                errorProvider1.SetError(txtFees, "");
            }
        }

        private void txtTitle_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtTitle.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(
                    txtTitle,
                    "Title cannot be empty!");
                return;
            }

            if (IsTitleUnique())
            {
                e.Cancel = true;
                errorProvider1.SetError(
                    txtTitle,
                    "Please enter a unique title.");
                return;
            }

            errorProvider1.SetError(txtTitle, "");
        }

        private void txtDescription_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtDescription.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(
                    txtDescription,
                    "Description cannot be empty!");
                return;
            }

            errorProvider1.SetError(txtDescription, "");
        }

        private void txtFees_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtFees.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(
                    txtFees,
                    "Fees can't be empty!");
                return;
            }

            if (!AreFeesRight())
            {
                e.Cancel = true;
                errorProvider1.SetError(
                    txtFees,
                    "Fees must be at least 5$");
                return;
            }

            errorProvider1.SetError(txtFees, "");
        }
    }
}