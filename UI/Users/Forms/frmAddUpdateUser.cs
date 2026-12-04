using BL;
using System.Text.RegularExpressions;

namespace UI.Users.Forms
{
    public partial class frmAddUpdateUser : Form
    {
        // Form state and user data
        enMode mode;
        private int _UserID = -1;
        clsUser _User;

        // Raised when the user data is updated
        public event EventHandler Update;

        public frmAddUpdateUser()
        {
            InitializeComponent();
            mode = enMode.New;
            IntializeForm();
        }

        public frmAddUpdateUser(int UserID)
        {
            InitializeComponent();
            mode = enMode.Update;
            IntializeForm(UserID);
        }

        // Reuse the existing user object to avoid another database query.
        public frmAddUpdateUser(clsUser user)
        {
            InitializeComponent();
            mode = enMode.Update;
            IntializeForm(user);
        }

        #region Form Initialization

        // Initialize the form according to the current mode
        private void IntializeForm(int ID = -1)
        {
            switch (mode)
            {
                case enMode.New:
                    _UserID = ID;
                    lblTitle.Text = "Add New User";
                    break;

                case enMode.Update:
                    _UserID = ID;
                    _User = clsUser.GetUserByID(ID);
                    LoadUserData();
                    break;
            }
        }

        private void IntializeForm(clsUser user)
        {
            _User = user;
            _UserID = user.UserID;
            LoadUserData();
        }

        private void LoadUserData()
        {
            lblTitle.Text = "Update User";
            ctrlPersonCardWithFilter1.LoadPersonData(_User.Person);
            ctrlPersonCardWithFilter1.EnableFilter(false);
            lblUserID.Text = _UserID.ToString();
            chkIsActive.Checked = _User.IsActive;
            txtUserName.Text = _User.UserName;
            btnSave.Enabled = true;
        }


        #endregion

        #region Save User

        // Fill the existing user object with the updated form values
        private void FillUpdatedUserData()
        {
            _User.UserName = txtUserName.Text;
            _User.IsActive = chkIsActive.Checked;
        }

        // Save the user and display the result
        private bool HandleSavingToDB(clsUser user)
        {
            clsValidationResult result = user.Save();

            if (result.IsValid)
            {
                MessageBox.Show(
                    "User saved successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                UpdateCurrentUserIfNeeded(user);
                return true;
            }

            MessageBox.Show(
                string.Join(",", result.Errors),
                "Save Failed",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);

            return false;
        }

        private void UpdateCurrentUserIfNeeded(clsUser user)
        {
            if (user.UserID != clsGlobal.CurrentUser.UserID)
                return;

            clsGlobal.CurrentUser.UserName = user.UserName;
            clsGlobal.CurrentUser.IsActive = user.IsActive;
        }

        // Handle saving for both new and existing users
        private void HandleSave()
        {
            switch (mode)
            {
                case enMode.New:
                    clsUser newUser = new clsUser(
                        ctrlPersonCardWithFilter1.PersonID,
                        txtUserName.Text,
                        txtPassword.Text,
                        chkIsActive.Checked);

                    if (HandleSavingToDB(newUser))
                    {
                        lblUserID.Text = newUser.UserID.ToString();
                        OnUpdate(this, EventArgs.Empty);
                    }
                    break;

                case enMode.Update:
                    FillUpdatedUserData();

                    if (HandleSavingToDB(_User))
                    {
                        OnUpdate(this, EventArgs.Empty);
                    }
                    break;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Please fix the flashing errors before saving.");
                return;
            }

            HandleSave();
        }

        #endregion

        #region Navigation

        // Check whether the user can move to the login information tab
        private bool CanGoToLoginInfo()
        {
            if (ctrlPersonCardWithFilter1.PersonID == -1)
            {
                MessageBox.Show(
                    "Please select a person first.",
                    "Person Not Found",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }

            if (clsPerson.IsPersonAUserByID(ctrlPersonCardWithFilter1.PersonID) && mode == enMode.New)
            {
                MessageBox.Show(
                    "This person is already registered as a user.",
                    "Person Already Exists",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }

            return true;
        }

        private void btnPersonInfoNext_Click(object sender, EventArgs e)
        {
            if (!CanGoToLoginInfo())
                return;

            tcUserInfo.SelectedTab = tpLoginInfo;
            ConfigurePasswordFields();



            btnSave.Enabled = true;
        }

        private void tcUserInfo_Selecting(object sender, TabControlCancelEventArgs e)
        {
            if (e.TabPage == tpLoginInfo && !CanGoToLoginInfo())
            {
                e.Cancel = true;
            }

            ConfigurePasswordFields();





        }


        private bool CanInputPassword()
        {
            return mode != enMode.Update;
        }

        private void ConfigurePasswordFields()
        {
            txtPassword.Enabled = CanInputPassword();
            txtConfirmPassword.Enabled = CanInputPassword();
        }

        #endregion

        #region Validation

        // Check whether the username is available
        public bool IsUserNameUnique()
        {
            if (mode == enMode.Update && _User.UserName == txtUserName.Text)
            {
                return true;
            }

            if (clsUser.DoUserExistByUsername(txtUserName.Text))
            {
                return false;
            }

            return true;
        }

        // Check whether both password fields contain the same password
        public bool ArePasswordsMatch()
        {
            return txtPassword.Text == txtConfirmPassword.Text;
        }

        // Check whether the password follows the required pattern
        public bool CheckPasswrodPattern()
        {
            return Regex.IsMatch(txtPassword.Text, clsUser.PasswordPattern);
        }

        private void txtUserName_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUserName.Text))
            {
                errorProvider1.SetError(txtUserName, "Username is required.");
                return;
            }

            if (!IsUserNameUnique())
            {
                errorProvider1.SetError(txtUserName, "Username already used. Please change it.");
                return;
            }

            errorProvider1.SetError(txtUserName, "");
        }

        private void txtPassword_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (!CanInputPassword())
                return;


            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                errorProvider1.SetError(txtPassword, "Password is required.");
                return;
            }

            if (!CheckPasswrodPattern())
            {
                errorProvider1.SetError(
                    txtPassword,
                    "Password must be at least 8 characters long and contain at least one uppercase letter, one number, and one special character.");
                return;
            }

            errorProvider1.SetError(txtPassword, "");
        }

        private void txtConfirmPassword_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (!CanInputPassword())
                return;

            if (string.IsNullOrWhiteSpace(txtConfirmPassword.Text))
            {
                errorProvider1.SetError(txtConfirmPassword, "Confirm password is required.");
                return;
            }

            if (!ArePasswordsMatch())
            {
                errorProvider1.SetError(
                    txtConfirmPassword,
                    "Passwords don't match.");
                return;
            }

            errorProvider1.SetError(txtConfirmPassword, "");
        }

        #endregion

        #region Events

        // Notify the parent form that the user data changed
        public void OnUpdate(object sender, EventArgs e)
        {
            Update?.Invoke(sender, e);
        }

        private void ctrlPersonCardWithFilter1_Update(object sender, EventArgs e)
        {
            OnUpdate(sender, e);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #endregion

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void errorProvider1_RightToLeftChanged(object sender, EventArgs e)
        {

        }
    }
}