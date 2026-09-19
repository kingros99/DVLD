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
        }

        public void LoadUserData(int UserID)
        {
            _user = clsUser.GetUserByID(UserID);

            if (_user is null)
            {
                MessageBox.Show($"No user Found With ID {UserID} ", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int personID = _user.PersonID;
            ctrlPersonCard2.LoadPersonInfo(personID);
            ctrlPersonCard2.Update += CtrlPersonCard2_Update;
           
            lblUserID.Text = UserID.ToString();
            lblUserName.Text = _user.UserName.ToString();
            lblIsActive.Text = _user.IsActive ? "Yes" : "No";
        }

        
    }
}
