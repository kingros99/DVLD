
using BL;
using System.Data;

namespace UI.Users.Forms
{
    public partial class frmManageUsers : Form
    {
        public DataTable users = clsUser.GetAllUsers();
        bool allowLetters;

        #region Constructor

        public frmManageUsers()
        {
            InitializeComponent();
        }

        #endregion

        #region Form Loading & Data

        // Loads users from the database and refreshes the grid.
        public void LoadUsers()
        {
            users = clsUser.GetAllUsers();
            dgvUsers.DataSource = users;
            users.DefaultView.RowFilter = "";
            lblRecordsCount.Text = users.Rows.Count.ToString();
        }

        // Called when another form updates user data.
        public void OnUpdate(object sender, EventArgs e)
        {
            LoadUsers();
        }

        private void frmManageUsers_Load(object sender, EventArgs e)
        {
            LoadUsers();
        }

        #endregion

        #region Filtering

        // Adjusts the filter controls based on the selected filter type.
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
                case "Person ID":
                    allowLetters = false;
                    break;

                case "Full Name":
                case "UserName":
                    allowLetters = true;
                    break;

                case "Is Active":
                    txtFilterValue.Visible = false;
                    cbIsActive.Visible = true;
                    break;
            }
        }

        // Applies the text filter to the selected column.
        private void FilterBySelectedSearchItem()
        {
            string selectedColumn = cbFilterBy.SelectedItem!.ToString()!;

            switch (selectedColumn)
            {
                case "Person ID":
                    users.DefaultView.RowFilter = $"[Person ID] ={txtFilterValue.Text}";
                    break;

                case "User ID":
                    users.DefaultView.RowFilter = $"[User ID] = {txtFilterValue.Text}";
                    break;

                case "Full Name":
                    users.DefaultView.RowFilter = $"[Full Name] LIKE '{txtFilterValue.Text}%'";
                    break;

                case "UserName":
                    users.DefaultView.RowFilter = $"[UserName] LIKE '{txtFilterValue.Text}%'";
                    break;
            }

            lblRecordsCount.Text = users.DefaultView.Count.ToString();
        }

        // Applies the active-state filter.
        private void FilterBySelectedActiveState()
        {
            switch (cbIsActive.SelectedItem.ToString())
            {
                case "Yes":
                    users.DefaultView.RowFilter = "[Is Active] = 1";
                    break;

                case "No":
                    users.DefaultView.RowFilter = "[Is Active] = 0";
                    break;

                default:
                    users.DefaultView.RowFilter = "";
                    break;
            }

            lblRecordsCount.Text = users.DefaultView.Count.ToString();
        }

        #endregion

        #region User Actions

        // Deletes the selected user.
        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count == 0)
                return;

            int userId = Convert.ToInt32(dgvUsers.SelectedRows[0].Cells["User ID"].Value);
            var deleteResult = clsUser.DeleteUserByID(userId);

            if (deleteResult.IsValid)
            {
                MessageBox.Show($"User With ID {userId} was deleted successfully.","Success",MessageBoxButtons.OK,MessageBoxIcon.Information);
                LoadUsers();
            }
            else
            {
                MessageBox.Show(string.Join(Environment.NewLine, deleteResult.Errors),"Delete Failed/Linked Data",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
        }

        // Opens the selected user in edit mode.
        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int userId = Convert.ToInt32(dgvUsers.SelectedRows[0].Cells["User ID"].Value);
            frmAddUpdateUser frmAddUpdateUser = new frmAddUpdateUser(userId);

            frmAddUpdateUser.MdiParent = this.MdiParent;
            frmAddUpdateUser.Update += OnUpdate;
            frmAddUpdateUser.Show();
        }

        // Opens the change password form for the selected user.
        private void ChangePasswordtoolStripMenuItem_Click(object sender, EventArgs e)
        {
            int userId = Convert.ToInt32(dgvUsers.SelectedRows[0].Cells["User ID"].Value);
            frmChangePassword frmChangePassword = new frmChangePassword(userId);

            frmChangePassword.Update += OnUpdate;
            frmChangePassword.MdiParent = this.MdiParent;
            frmChangePassword.Show();
        }

        // Shows details of the selected user.
        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int userId = Convert.ToInt32(dgvUsers.SelectedRows[0].Cells["User ID"].Value);
            frmUserInfo frmUserInfo = new frmUserInfo(userId);

            frmUserInfo.MdiParent = this.MdiParent;
            frmUserInfo.Update += OnUpdate;
            frmUserInfo.Show();
        }

        // Opens a new user form.
        private void btnAddUser_Click(object sender, EventArgs e)
        {
            frmAddUpdateUser frmAddUpdateUser = new frmAddUpdateUser();

            frmAddUpdateUser.MdiParent = this.MdiParent;
            frmAddUpdateUser.Update += OnUpdate;
            frmAddUpdateUser.Show();
        }

        // Opens a new user form from the context menu.
        private void AddNewUsertoolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdateUser frmAddUpdateUser = new frmAddUpdateUser();

            frmAddUpdateUser.MdiParent = this.MdiParent;
            frmAddUpdateUser.Update += OnUpdate;
            frmAddUpdateUser.Show();
        }

        #endregion

        #region Filter Events

        // Changes the filter controls when the selected filter changes.
        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilterValue.Text = "";
            lblRecordsCount.Text = users.DefaultView.Count.ToString();
            AdjustSettingForSelectedSearchItem();
        }

        // Applies the active-state filter when its value changes.
        private void cbIsActive_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterBySelectedActiveState();
        }

        // Applies the text filter whenever the user types.
        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            if (txtFilterValue.Text.Length == 0)
            {
                users.DefaultView.RowFilter = "";
                lblRecordsCount.Text = users.DefaultView.Count.ToString();
                return;
            }

            FilterBySelectedSearchItem();
        }

        #endregion

        #region Input Validation

        // Prevents letters when filtering by numeric IDs.
        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!allowLetters && !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
                errorProvider1.SetError(txtFilterValue, "Only numbers are allowed.");
                return;
            }

            errorProvider1.SetError(txtFilterValue, "");
        }

        #endregion

        #region Other Actions

        // Closes the current form.
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Placeholder for the future email feature.
        private void sendEmailToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This Feature is not Implemented yet ", "Coming Soon", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        // Placeholder for the future phone call feature.
        private void phoneCallToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This Feature is not Implemented yet ", "Coming Soon", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        #endregion
    }
}

