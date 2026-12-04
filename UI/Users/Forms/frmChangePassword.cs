using BL;
using System.Text.RegularExpressions;

namespace UI.Users.Forms
{
    public partial class frmChangePassword : Form
    {
        public event EventHandler Update;

        #region Form Initialization

        // Initialize the form and load the selected user's data.
        public frmChangePassword(int userID)
        {
            InitializeComponent();
            ctrlUserCard1.LoadUserData(userID);
            ctrlUserCard1.Update += OnUpdate;
        }
        // to use it in main for optmization of the db rounds
        public frmChangePassword(clsUser user)
        {
            InitializeComponent();
            ctrlUserCard1.LoadUserData(user);
            ctrlUserCard1.Update += OnUpdate;
        }


        #endregion


        #region Events

        // Notify the parent form when the user data has been updated.
        public void OnUpdate(object sender, EventArgs e)
        {
            Update?.Invoke(sender, e);
        }

        #endregion


        #region Password Change

        // Display the result of the password change operation.
        public bool HandlePasswordChangeResultMessage(clsValidationResult result)
        {
            if (result.IsValid)
            {
                MessageBox.Show(
                    "Your password has been changed successfully.",
                    "Password Changed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return true;
            }

            MessageBox.Show(
                string.Join(Environment.NewLine, result.Errors),
                "Password Change Failed",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);

            return false;
        }

        // Validate the form, save the new password, and update the current user's credentials if needed.
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Please fix the flashing errors before saving.");
                return;
            }


            ctrlUserCard1._user.Password = txtNewPassword.Text;
            var result = ctrlUserCard1._user.Save();

            if (HandlePasswordChangeResultMessage(result))
            {
                if (clsGlobal.CurrentUser.UserID == ctrlUserCard1._user.UserID)
                {
                    // Update the current user's password in memory and save it to the registry.
                    clsGlobal.CurrentUser.Password = txtNewPassword.Text;
                    clsGlobal.SaveUserNamePasswordRegistry();
                }
            }
        }

        #endregion


        #region Validation

        // Validate that the current password is provided and matches the user's password.
        private void txtCurrentPassword_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCurrentPassword.Text))
            {
                errorProvider1.SetError(txtCurrentPassword, "Current password is required.");
                e.Cancel = true;
                return;
            }

            if (clsGlobal.ComputeSha256Hash(txtCurrentPassword.Text) != ctrlUserCard1._user.Password)
            {
                errorProvider1.SetError(txtCurrentPassword, "Current password is incorrect.");
                e.Cancel = true;
                return;
            }

            errorProvider1.SetError(txtCurrentPassword, "");
        }

        // Validate the new password against the required password pattern.
        private void txtNewPassword_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNewPassword.Text))
            {
                errorProvider1.SetError(txtNewPassword, "New password is required.");
                e.Cancel = true;
                return;
            }

            if (!Regex.IsMatch(txtNewPassword.Text, clsUser.PasswordPattern))
            {
                errorProvider1.SetError(txtNewPassword, "Password must be at least 8 characters long and contain at least one uppercase letter, one number, and one special character.");
                e.Cancel = true;
                return;
            }

            errorProvider1.SetError(txtNewPassword, "");
        }

        // Validate that the confirmation password is provided and matches the new password.
        private void txtConfirmPassword_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtConfirmPassword.Text))
            {
                errorProvider1.SetError(txtConfirmPassword, "Please confirm the new password.");
                e.Cancel = true;
                return;
            }

            if (txtNewPassword.Text != txtConfirmPassword.Text)
            {
                errorProvider1.SetError(txtConfirmPassword, "Passwords do not match.");
                e.Cancel = true;
                return;
            }

            errorProvider1.SetError(txtConfirmPassword, "");
        }

        #endregion


        #region Form Buttons

        // Close the change password form.
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #endregion
    }
}