using BL;

namespace UI.Login
{
    public partial class frmLogin : Form
    {


        public frmLogin()
        {
            InitializeComponent();
        }

        private bool IsUserNamePasswordFilled()
        {
            return txtPassword.Text != "" && txtUserName.Text != "";
        }

       
           

        private async void btnLogin_Click(object sender, EventArgs e)
        {

            if (!IsUserNamePasswordFilled()) { MessageBox.Show("Please enter both username and password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }

            clsGlobal.CurrentUser = clsUser.GetUserByUsernameAndPassword(txtUserName.Text, txtPassword.Text);


            // for this to be used we need to hash the password before comparing it with the stored hash 
            // and we need to hash the unhashed in database.

            clsGlobal.CurrentUser = clsUser.GetUserByUsernameAndPassword(txtUserName.Text, clsGlobal.ComputeSha256Hash(txtPassword.Text));

            if (clsGlobal.CurrentUser is null) { MessageBox.Show("Please Check Username/Password", "Failed To Login", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }

            if (!clsGlobal.CurrentUser.IsActive) { MessageBox.Show("User Is not Active Please Contact Your Admin", "Failed To Login", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }


            clsGlobal.PasswordNonHashed = txtPassword.Text;

            HandleRememberMe();
            string RememberMe = chkRememberMe.Checked ? "Yes" : "No";
            DAL.Logger.LogInfo($"User '{clsGlobal.CurrentUser.UserName}' logged in successfully, Remember Me: {RememberMe}");
            OpenMainForm();
        }

        private void HandleRememberMe()
        {
            if (chkRememberMe.Checked)
            {
                clsGlobal.SaveUserNamePasswordRegistry();
            }
            else
            {
                clsGlobal.SaveUserNamePasswordRegistry(false);
            }
        }

        private void OpenMainForm()
        {
            FrmMain frmMain = new FrmMain();
            this.Hide();
            frmMain.SignOut += ShowLogin;
            frmMain.Show();

        }

        private void ShowLogin(object sender, EventArgs e)
        {
            FrmMain frmMain = (FrmMain)sender;
            LoadLoginData();
            this.Show();
            frmMain.Hide();

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private async void frmLogin_Load(object sender, EventArgs e)
        {
            LoadLoginData();
        }

        private async void LoadLoginData()
        {
            var (username, password) = await clsGlobal.GetUserNamePasswordRegistry();

            txtUserName.Text = username;
            txtPassword.Text = password;
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }
    }
}
