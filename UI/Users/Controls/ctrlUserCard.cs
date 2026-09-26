using BL;

namespace UI.Users.Controls
{
    public partial class ctrlUserCard : UserControl
    {
        public clsUser _user=null;


        public event EventHandler? Update;

        private void CtrlPersonCard2_Update(object? sender, EventArgs e)
        {
            Update?.Invoke(this, EventArgs.Empty);
        }

        public ctrlUserCard()
        {
            InitializeComponent();
            // i moved the event sub to the constructor only as to avdoid if the methods be called repatly the event get so many subscribtion and excute more than necessary
           ctrlPersonCard2.Update += CtrlPersonCard2_Update;
        }

        public void LoadUserData(int UserID)
        {
            _user = clsUser.GetUserByID(UserID);

            if (_user is null)
            {
                MessageBox.Show($"No user Found With ID {UserID} ", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ctrlPersonCard2.LoadPersonInfo(_user.Person);
 
            lblUserID.Text = _user.UserID.ToString();
            lblUserName.Text = _user.UserName.ToString();
            lblIsActive.Text = _user.IsActive ? "Yes" : "No";
        }
        // added a user method that takes a object
        public void LoadUserData(clsUser user)
        {
            _user = user;

            if (_user is null)
            {
                MessageBox.Show($"No user Found", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ctrlPersonCard2.LoadPersonInfo(_user.Person);
            lblUserID.Text = user.UserID.ToString();
            lblUserName.Text = _user.UserName.ToString();
            lblIsActive.Text = _user.IsActive ? "Yes" : "No";
        }


    }
}
