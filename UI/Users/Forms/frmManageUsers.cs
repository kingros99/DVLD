using BL;
using System.Data;


namespace UI.Users.Forms
{
    public partial class frmManageUsers : Form
    {

        public DataTable users = clsUser.GetAllUsers();





        public frmManageUsers()
        {
            InitializeComponent();
        }

        public void LoadUsers()
        {

            users = clsUser.GetAllUsers();
            dgvUsers.DataSource = users;
            users.DefaultView.RowFilter = "";
            lblRecordsCount.Text = users.Rows.Count.ToString();
        }

        public void OnUpdate(object sender, EventArgs e)
        {
            LoadUsers();
        }



        public void AdjustSettingForSelectedSearchItem()
        {
            string selected = cbFilterBy.SelectedItem!.ToString()!;

            if (selected == "None")
            {
                txtFilterValue.Visible = false;
                cbIsActive.Visible = false;
                users.DefaultView.RowFilter = "";
                return;
            }
            txtFilterValue.Visible = true;

            switch (selected)
            {
                case "User ID":
                    clsGlobal.DisableLetters(txtFilterValue);
                    clsGlobal.EnableNumbers(txtFilterValue);
                    break;
                case "Person ID":
                    clsGlobal.DisableLetters(txtFilterValue);
                    clsGlobal.EnableNumbers(txtFilterValue);
                    break;
                case "Full Name":
                    clsGlobal.EnableLetters(txtFilterValue);
                    clsGlobal.DisableNumbers(txtFilterValue);
                    break;
                case "UserName":
                    clsGlobal.EnableLetters(txtFilterValue);
                    clsGlobal.EnableNumbers(txtFilterValue);
                    break;
                case "Is Active":
                    txtFilterValue.Visible = false;
                    cbIsActive.Visible = true;

                    break;
            }

        }
        private void FilterBySelectedSearchItem(TextBox textBox)
        {
            string selectedColumn =
                cbFilterBy.SelectedItem!.ToString()!;

            switch (selectedColumn)
            {
                case "Person ID":
                    users.DefaultView.RowFilter =
                        $"[Person ID] ={textBox.Text}";
                    break;

                case "User ID":
                    users.DefaultView.RowFilter =
                        $"[User ID] = {textBox.Text}";
                    break;

                case "Full Name":
                    users.DefaultView.RowFilter =
                        $"[Full Name] LIKE '{textBox.Text}%'";
                    break;

                case "UserName":
                    users.DefaultView.RowFilter =
                        $"[UserName] LIKE '{textBox.Text}%'";
                    break;

           
            }

            lblRecordsCount.Text = users.DefaultView.Count.ToString();
        }

        private void FilterBySelectedActiveState()
        {
            switch (cbIsActive.SelectedItem.ToString())
            {
                case "Yes":
                    users.DefaultView.RowFilter = $"[Is Active] = 1";
                    break;
                case "No":
                    users.DefaultView.RowFilter = $"[Is Active] = 0";
                    break;
                default:
                    users.DefaultView.RowFilter = "";
                    break;
            }
            lblRecordsCount.Text = users.DefaultView.Count.ToString();
        }


        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilterValue.Text = "";
            lblRecordsCount.Text = users.DefaultView.Count.ToString();
            AdjustSettingForSelectedSearchItem();
        }


        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cbIsActive_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterBySelectedActiveState();
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            if (txtFilterValue.Text.Length == 0)
            {
                users.DefaultView.RowFilter = "";
                lblRecordsCount.Text = users.DefaultView.Count.ToString();

                return;
            }
            FilterBySelectedSearchItem((TextBox)sender);

        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count == 0)
                return;

            int userId = Convert.ToInt32(
                dgvUsers.SelectedRows[0].Cells["User ID"].Value
            );

            var deleteResult = clsUser.DeleteUserByID(userId);

            if (deleteResult.IsValid)
            {
                MessageBox.Show(
                    $"User With ID {userId} was deleted successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information

                );
                LoadUsers();
            }
            else
            {
                MessageBox.Show(
                    string.Join(Environment.NewLine, deleteResult.Errors),
                    "Delete Failed/Linked Data",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int userId = Convert.ToInt32(dgvUsers.SelectedRows[0].Cells["User ID"].Value);
            frmAddUpdateUser frmAddUpdateUser = new frmAddUpdateUser(userId);
            frmAddUpdateUser.MdiParent = this.MdiParent;
            frmAddUpdateUser.Update += OnUpdate;
            frmAddUpdateUser.Show();
        }



        private void ChangePasswordtoolStripMenuItem_Click(object sender, EventArgs e)
        {
            int userId = Convert.ToInt32(dgvUsers.SelectedRows[0].Cells["User ID"].Value);
            frmChangePassword frmChangePassword = new frmChangePassword(userId);
            frmChangePassword.Update += OnUpdate;
            frmChangePassword.MdiParent = this.MdiParent;
            frmChangePassword.Show();
        }



        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int userId = Convert.ToInt32(dgvUsers.SelectedRows[0].Cells["User ID"].Value);
            frmUserInfo frmUserInfo = new frmUserInfo(userId);
            frmUserInfo.MdiParent = this.MdiParent;
            frmUserInfo.Update += OnUpdate;
            frmUserInfo.Show();
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            frmAddUpdateUser frmAddUpdateUser = new frmAddUpdateUser();
            frmAddUpdateUser.MdiParent = this.MdiParent;
            frmAddUpdateUser.Update += OnUpdate;
            frmAddUpdateUser.Show();
        }

        private void AddNewUsertoolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdateUser frmAddUpdateUser = new frmAddUpdateUser();
            frmAddUpdateUser.MdiParent = this.MdiParent;
            frmAddUpdateUser.Update += OnUpdate;
            frmAddUpdateUser.Show();
        }

        private void frmManageUsers_Load(object sender, EventArgs e)
        {
            LoadUsers();
        }

        private void sendEmailToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This Feature is not Implemented yet ", "Coming Soon", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void phoneCallToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
    "This Feature is not Implemented yet ", "Coming Soon", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}


