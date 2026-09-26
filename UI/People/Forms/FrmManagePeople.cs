using BL;
using System.Data;


namespace UI
{

    public partial class FrmManagePeople : Form
    {
        DataTable people = clsPerson.GetAllPeople();

        bool allowLetters = false;
        public FrmManagePeople()
        {
            InitializeComponent();
        }



        #region Load Form Data
        private void FrmManagePeople_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            LoadPeopleData();
            LoadcmbFilterData();
        }

        private void LoadcmbFilterData()
        {
            cbFilterPeople.Items.Add("None");

            foreach (DataColumn column in ((DataTable)dgvPeople!.DataSource!).Columns)
            {
                cbFilterPeople.Items.Add(column.ColumnName);
            }

            cbFilterPeople.SelectedIndex = 0;

            int rowCount = dgvPeople.Rows.Count;
            lblRecordsNumValue.Text = rowCount.ToString();
        }

        private void OnUpdate(object sender, EventArgs e)
        {
            LoadPeopleData();
        }
        private void LoadPeopleData()
        {

            people = clsPerson.GetAllPeople();
            dgvPeople.DataSource = people;
            people.DefaultView.RowFilter = "";
            lblRecordsNumValue.Text = people.Rows.Count.ToString();

        }
        #endregion


        #region Form Main Buttons
        private void btnAddNewPerson_Click(object sender, EventArgs e)
        {
            frmAddUpdatePerson frmManagePeople = new frmAddUpdatePerson();
            frmManagePeople.Update += OnUpdate;
            frmManagePeople.ShowDialog();

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        #endregion


        #region MenuStripItems Click
        private void addNewPersonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdatePerson frmManagePeople = new frmAddUpdatePerson();
            frmManagePeople.Update += OnUpdate;
            frmManagePeople.ShowDialog();

        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int selectedPersonID =
                Convert.ToInt32(dgvPeople.CurrentRow.Cells["Person ID"].Value);

            DialogResult msgResult = MessageBox.Show(
                "Are you sure you want to delete this person?",
                "Warning",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (msgResult == DialogResult.Yes)
            {
                var result = clsPerson.DeletePersonByID(selectedPersonID);

                if (result.IsValid)
                {
                    MessageBox.Show(
                        $"Person With ID ={selectedPersonID} was Deleted Succesfuly",
                        "Done",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    LoadPeopleData();
                }
                else
                {
                    MessageBox.Show(
                        string.Join(Environment.NewLine, result.Errors),
                        "Failed To Delete Person Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private void sendEmailToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "This Feature is not Implemented yet ",
                "Coming Soon",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        private void phoneCallToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "This Feature is not Implemented yet ",
                "Coming Soon",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int selectedPersonID =
                Convert.ToInt32(dgvPeople.CurrentRow.Cells["Person ID"].Value);

            frmAddUpdatePerson frmManagePeople = new frmAddUpdatePerson(selectedPersonID);
            frmManagePeople.Update += OnUpdate;
            frmManagePeople.ShowDialog();



        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int selectedPersonID =
                Convert.ToInt32(dgvPeople.CurrentRow.Cells["Person ID"].Value);

            FrmPersonInfo frmPersonInfo = new FrmPersonInfo(selectedPersonID);
            frmPersonInfo.Update += OnUpdate;
            frmPersonInfo.MdiParent = this.MdiParent;
            frmPersonInfo.Show();



        }
        #endregion


        #region Query Searching
        private void tbFilterPeople_TextChanged(object sender, EventArgs e)
        {
            if (txtFilterPeopleValue.Text.Length == 0)
            {
                people.DefaultView.RowFilter = "";
                lblRecordsNumber.Text = people.DefaultView.Count.ToString();
                return;
            }
            FilterBySelectedColumn();
        }

        private void FilterBySelectedColumn()
        {
            string selectedColumn = cbFilterPeople.SelectedItem!.ToString()!;

            switch (selectedColumn)
            {
                case "Person ID":


                    people.DefaultView.RowFilter = $"[Person ID] = {txtFilterPeopleValue.Text}";
                    break;

                case "National No.":
                    people.DefaultView.RowFilter = $"[National No.] LIKE '{txtFilterPeopleValue.Text}%'";
                    break;

                case "First Name":
                    people.DefaultView.RowFilter = $"[First Name] LIKE '{txtFilterPeopleValue.Text}%'";
                    break;

                case "Second Name":
                    people.DefaultView.RowFilter = $"[Second Name] LIKE '{txtFilterPeopleValue.Text}%'";
                    break;

                case "Third Name":
                    people.DefaultView.RowFilter = $"[Third Name] LIKE '{txtFilterPeopleValue.Text}%'";
                    break;

                case "Last Name":
                    people.DefaultView.RowFilter = $"[Last Name] LIKE '{txtFilterPeopleValue.Text}%'";
                    break;

                case "Gender":
                    people.DefaultView.RowFilter = $"[Gender] LIKE '{txtFilterPeopleValue.Text}%'";
                    break;

                case "Date Of Birth":
                    people.DefaultView.RowFilter = $"[Date Of Birth] LIKE '{txtFilterPeopleValue.Text}%'";
                    break;

                case "Nationality":
                    people.DefaultView.RowFilter = $"[Nationality] LIKE '{txtFilterPeopleValue.Text}%'";
                    break;

                case "Phone":
                    people.DefaultView.RowFilter = $"[Phone] LIKE '{txtFilterPeopleValue.Text}%'";
                    break;

                case "Email":
                    people.DefaultView.RowFilter = $"[Email] LIKE '{txtFilterPeopleValue.Text}%'";
                    break;
            }

            lblRecordsNumValue.Text = people.DefaultView.Count.ToString();
        }
        #endregion


        #region Adjust Selected Filter Type

        private void ShowOrHideAndAdjustSettings()
        {
            string selectedColumn = cbFilterPeople.SelectedItem!.ToString()!;

            if (selectedColumn == "None")
            {
                txtFilterPeopleValue.Visible = false;
                dgvPeople.DataSource = people;
                return;
            }

            txtFilterPeopleValue.Visible = true;

            switch (selectedColumn)
            {
                case "Person ID":
                case "Phone":
                case "Date Of Birth":
                    allowLetters = false;
                    break;
                case "National No.":
                case "First Name":
                case "Second Name":
                case "Third Name":
                case "Last Name":
                case "Gender":
                case "Nationality":
                case "Email":
                    allowLetters = true;
                    break;
            }
        }

        private void cbFilterPeople_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowOrHideAndAdjustSettings();
        }

        public void txtFilterPeopleValue_Keypress(object sender, KeyPressEventArgs e)
        {
            if (!allowLetters && char.IsLetter(e.KeyChar))
            {
                e.Handled = true;

                errorProviderForFilter.SetError(txtFilterPeopleValue, "Only Nums Are Allowed.");

                return;
            }

            errorProviderForFilter.SetError(txtFilterPeopleValue, "");
        }

        #endregion
    }
}
