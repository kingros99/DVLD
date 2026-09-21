using BL;

namespace UI.Applications
{
    public partial class frmEditApplicationType : Form
    {
        public event EventHandler update;

        public clsApplicationType applicationType;
        public int ApplicationID;

        public void OnUpdate(object sender, EventArgs e)
        {
            update?.Invoke(this, e);
        }

        public frmEditApplicationType(int ApllicationID)
        {
            InitializeComponent();
            this.ApplicationID = ApllicationID;


        }
      
        
        private void frmEditApplicationType_Load(object sender, EventArgs e)
        {
            applicationType = clsApplicationType.GetApplicationTypeByID(this.ApplicationID);
            lblApplicationTypeID.Text = ApplicationID.ToString();
            txtTitle.Text = applicationType.Title;
            txtFees.Text = applicationType.Fees.ToString();
        }

        public bool ValidateTitleUnique()
        {

            return BL.clsApplicationType.DoesApplicationTypeTitleExists(txtTitle.Text, ApplicationID);
        }

        public bool ValidateFeesRight()
        {
            int fees = txtFees.Text != "" ? Convert.ToInt32(txtFees.Text) : 0;
            return fees >= 5;
        }

        public void FillNewApplicationData()
        {
            applicationType.Title = txtTitle.Text;
            applicationType.Fees = Int32.Parse(txtFees.Text);
        }
       
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Please fix the flashing errors before saving.");
                return;
            }
            FillNewApplicationData();
            var result = applicationType.Save();
            if (result.IsValid) 
            {
                MessageBox.Show("Application type saved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                OnUpdate(this, e);
            } 
            else 
            { 
                MessageBox.Show(string.Join(Environment.NewLine, result.Errors), "Save Failed", MessageBoxButtons.OK, MessageBoxIcon.Error); 
            }

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtFees_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Check if the pressed key is a letter
            if (char.IsLetter(e.KeyChar))
            {
                // Show the error icon and message next to txtFees
                errorProvider1.SetError(txtFees, "Letters are not allowed. Please enter numbers.");

                // Stop the letter from actually being typed into the TextBox
                e.Handled = true;
            }
            else
            {
                // Clear the error if they type a valid character (number, backspace, etc.)
                errorProvider1.SetError(txtFees, "");
            }
        }

        private void txtTitle_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            // 1. Check for empty string
            if (string.IsNullOrEmpty(txtTitle.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtTitle, "Title cannot be empty!");
                return; // Exits the method immediately! Database is safe.
            }

            // 2. Check for uniqueness (only runs if the string is NOT empty)
            if (ValidateTitleUnique())
            {
                e.Cancel = true;
                errorProvider1.SetError(txtTitle, "Please enter a unique title.");
                return; // Exits the method immediately!
            }

            // 3. If the code reaches this point, everything is valid
            errorProvider1.SetError(txtTitle, "");
            ;
        }

        private void txtFees_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtFees.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtFees, "Fees Can't Be Empty!");
                return; // Exits the method immediately! Database is safe.
            }
            if (!ValidateFeesRight())
            {
                e.Cancel = true;
                errorProvider1.SetError(txtFees, "Fees Must Be at least 5$");
                return;
            }
            errorProvider1.SetError(txtFees, "");

        }
    }
}
