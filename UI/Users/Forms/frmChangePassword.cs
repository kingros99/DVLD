using BL;
using System.Text.RegularExpressions;

namespace UI.Users.Forms
{
    public partial class frmChangePassword : Form
    {

        public event EventHandler Update;

        public void OnUpdate(object sender,EventArgs e)
        {
            Update?.Invoke(sender, e);
        }

        public frmChangePassword(int userID)
        {
            InitializeComponent();
            ctrlUserCard1.LoadUserData(userID);
            ctrlUserCard1.Update += OnUpdate;

        }
        public bool ValidateFieldsFilled()
        {
            return txtCurrentPassword.Text != "" && txtNewPassword.Text != "" && txtConfirmPassword.Text != "";
        }
        public bool ValidatePasswordsSimillarity()
        {
            return txtNewPassword.Text == txtConfirmPassword.Text;
        }

        public bool ValidatePasswordIsNew()
        {
            return txtCurrentPassword.Text != txtNewPassword.Text;
        }
        public bool DoPasswordMatchTheRules()
        {
            return Regex.IsMatch(txtNewPassword.Text, clsUser.PasswordPattern);
        }


        public bool HandlePasswordChangeResult(clsValidationResult result)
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
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateFieldsFilled()) { MessageBox.Show("Please Fill all Fields", "Check Fields", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
            if (!ValidatePasswordsSimillarity()) { MessageBox.Show("Please Confrim your password Correctly", "Check Confrim Passwrord", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
            if (!ValidatePasswordIsNew()) { MessageBox.Show("Please Enter a new Passworrd", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
            if (!DoPasswordMatchTheRules())
            {
                MessageBox.Show("Password must be at least 8 characters long and contain at least one uppercase letter, one number, and one special character.",
                    "Invalid Password",
                     MessageBoxButtons.OK,
                     MessageBoxIcon.Error);
                return;
            }
            ctrlUserCard1._user.Password = txtNewPassword.Text;
            var result = ctrlUserCard1._user.Save();
           if(HandlePasswordChangeResult(result) &&clsGlobal.CurrentUser.UserID==ctrlUserCard1._user.UserID)
            {
                clsGlobal.CurrentUser.Password=txtNewPassword.Text;
                clsGlobal.SaveUserNamePassword();
            };

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void CurrentPasswordError()
        {
            if (txtCurrentPassword.Text != ctrlUserCard1._user.Password && txtCurrentPassword.Text != "")
            {
                errorProvider1.SetError(txtCurrentPassword, "Current password is incorrect.");
            }
            else
            {
                errorProvider1.SetError(txtCurrentPassword, "");
            }
        }

        private void NewPasswordMatchError()
        {
            errorProvider1.SetError(txtNewPassword, "");
            errorProvider1.SetError(txtConfirmPassword, "");

            if (txtNewPassword.Text == "" || txtConfirmPassword.Text == "")
                return;

            if (!Regex.IsMatch(txtNewPassword.Text, clsUser.PasswordPattern))
            {
                errorProvider1.SetError(txtNewPassword, "Password must be at least 8 characters long and contain at least one uppercase letter, one number, and one special character.\",\r\n\"Invalid Password");

            }

            if (txtNewPassword.Text != txtConfirmPassword.Text)
            {
                errorProvider1.SetError(txtConfirmPassword, "Passwords Do not Match");
            }
        }
        
        
        private void txtCurrentPassword_TextChanged(object sender, EventArgs e)
        {
            CurrentPasswordError();
        }

        private void txtNewPassword_TextChanged(object sender, EventArgs e)
        {
            NewPasswordMatchError();
        }

        private void txtConfirmPassword_TextChanged(object sender, EventArgs e)
        {
            NewPasswordMatchError();
        }
    }
}
