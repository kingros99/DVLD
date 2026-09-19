
using BL;
using Microsoft.VisualBasic.ApplicationServices;
using System.Text.RegularExpressions;

namespace UI.Users.Forms
{
    public partial class frmAddUpdateUser : Form
    {
        enMode mode;

        public event EventHandler Update;

        public void OnUpdate(object sender, EventArgs e)
        {
            Update?.Invoke(sender, e);
        }

        private int _UserID = -1;
        clsUser _User;

        public frmAddUpdateUser()
        {
            InitializeComponent();
            mode = enMode.New;
            HandleFormType();
        }

        public frmAddUpdateUser(int UserID)
        {
            InitializeComponent();
            mode = enMode.Update;
            HandleFormType(UserID);
        }

        private bool ValidateAll()
        {
            if (!ValidateAllFiealdsFilled())
            {
                MessageBox.Show(
                    "Please fill in all required fields.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }

            if (!IsUserNameUnique())
            {
                MessageBox.Show(
                    "This username is already in use. Please choose a different username.",
                    "Username Already Exists",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }

            if (!CheckPasswordSimalirty())
            {
                MessageBox.Show(
                    "The password and confirmation password do not match.",
                    "Password Mismatch",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }

            if (!CheckPasswrodPattern())
            {
                MessageBox.Show(
                    "The password does not meet the required format.",
                    "Invalid Password",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }

            return true;
        } //validate all fields and casses in a seprate method with sutibale messages to keep saving method clean

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateAll())
                return;
            HandleSave();



        }

        private void FillUpdatedUserData()
        {
            _User.UserName = txtUserName.Text;
            _User.Password = txtPassword.Text;
            _User.IsActive = chkIsActive.Checked;
        }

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
      
                return true;
            }

            MessageBox.Show(
                string.Join(",", result.Errors),
                "Save Failed",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);

            return false;
        }

        private void HandleSave()
        {
            switch (mode)
            {
                case enMode.New:
                    clsUser newUser= new clsUser(ctrlPersonCardWithFilter1.PersonID,txtUserName.Text,txtPassword.Text,chkIsActive.Checked);

                    HandleSavingToDB(newUser);
                    lblUserID.Text = newUser.UserID.ToString();
                    OnUpdate(this,EventArgs.Empty);
                    break;

                case enMode.Update:
                    FillUpdatedUserData();
                    HandleSavingToDB(_User);
                    OnUpdate(this, EventArgs.Empty);
                    break;
            }
        }




        public bool ValidateAllFiealdsFilled()
        {
            return txtPassword.Text != "" && txtConfirmPassword.Text != "" && txtUserName.Text != "";
        }
        private void HandleFormType(int ID = -1)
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
                    lblTitle.Text = "Update User";
                    ctrlPersonCardWithFilter1.LoadPersonData(_User.PersonID);
                    ctrlPersonCardWithFilter1.EnableFilter(false);
                    lblUserID.Text = _UserID.ToString();
                    chkIsActive.Checked = _User.IsActive;
                    txtUserName.Text = _User.UserName;
                    btnSave.Enabled = true;

                    break;
            }
        }


        public bool IsUserNameUnique()
        {
            if (mode == enMode.Update && _User.UserName == txtUserName.Text) // no problem if he uses same username..
            {
                return true;
            }
            if (clsUser.DoUserExistByUsername(txtUserName.Text)) //then username is taken for real
            {
                return false;
            }

            return true;

        }

        private void HandleErrorProviderForUserName()
        {
            if (!IsUserNameUnique())
            {
                errorProvider1.SetError(txtUserName, "Username is Taken Please Change It");
            }
            else
            {
                errorProvider1.SetError(txtUserName, "");
            }

        }
        public bool CheckPasswordSimalirty()
        {
            return txtPassword.Text == txtConfirmPassword.Text;
        }

        public bool CheckPasswrodPattern()
        {
            return Regex.IsMatch(txtPassword.Text, clsUser.PasswordPattern);
        }

        private void HandleErrorProviderForPassword()
        {
            if (!CheckPasswrodPattern())
            {
                errorProvider1.SetError(
                    txtPassword,
                    "Password must be at least 8 characters long and contain at least one uppercase letter, one number, and one special character."
                );

                return;
            }
            else
            {
                errorProvider1.SetError(txtPassword, "");
            }

            if (!CheckPasswordSimalirty() && txtPassword.Text != "")
            {
                errorProvider1.SetError(
                    txtConfirmPassword,
                    "Passwords Doesn't Match"
                );
            }
            else
            {
                errorProvider1.SetError(txtConfirmPassword, "");
            }
        }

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
            btnSave.Enabled = true;
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
            HandleErrorProviderForPassword();
        }

        private void txtConfirmPassword_TextChanged(object sender, EventArgs e)
        {
            HandleErrorProviderForPassword();
        }

        private void ctrlPersonCardWithFilter1_Update(object sender, EventArgs e)
        {
            OnUpdate(sender, e);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void tcUserInfo_Selecting(object sender, TabControlCancelEventArgs e)
        {
            if (e.TabPage == tpLoginInfo && !CanGoToLoginInfo())
            {
                e.Cancel = true;
            }
        }

        private void txtUserName_TextChanged(object sender, EventArgs e)
        {
            HandleErrorProviderForUserName();
        }


    }
}
