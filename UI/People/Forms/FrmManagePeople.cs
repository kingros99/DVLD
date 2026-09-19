using BL;
using System.Data;


namespace UI
{

    public partial class FrmManagePeople : Form
    {
        DataTable people = clsPerson.GetAllPeople();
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
            frmPersonInfo.ShowDialog();



        }
        #endregion


        #region Query Searching
        private void tbFilterPeople_TextChanged(object sender, EventArgs e)
        {
            FilterBySelectedColumn((TextBox)sender);
        }

        private void FilterBySelectedColumn(TextBox textBox)
        {
            string selectedColumn =
                cbFilterPeople.SelectedItem!.ToString()!;

            switch (selectedColumn)
            {
                case "Person ID":
                    people.DefaultView.RowFilter =
                        $"[Person ID] = {textBox.Text}";
                    break;

                case "National No.":
                    people.DefaultView.RowFilter =
                        $"[National No.] LIKE '{textBox.Text}%'";
                    break;

                case "First Name":
                    people.DefaultView.RowFilter =
                        $"[First Name] LIKE '{textBox.Text}%'";
                    break;

                case "Second Name":
                    people.DefaultView.RowFilter =
                        $"[Second Name] LIKE '{textBox.Text}%'";
                    break;

                case "Third Name":
                    people.DefaultView.RowFilter =
                        $"[Third Name] LIKE '{textBox.Text}%'";
                    break;

                case "Last Name":
                    people.DefaultView.RowFilter =
                        $"[Last Name] LIKE '{textBox.Text}%'";
                    break;

                case "Gender":
                    people.DefaultView.RowFilter =
                        $"[Gender] LIKE '{textBox.Text}%'";
                    break;

                case "Date Of Birth":
                    people.DefaultView.RowFilter =
                        $"[Date Of Birth] LIKE '{textBox.Text}%'";
                    break;

                case "Nationality":
                    people.DefaultView.RowFilter =
                        $"[Nationality] LIKE '{textBox.Text}%'";
                    break;

                case "Phone":
                    people.DefaultView.RowFilter =
                        $"[Phone] LIKE '{textBox.Text}%'";
                    break;

                case "Email":
                    people.DefaultView.RowFilter =
                        $"[Email] LIKE '{textBox.Text}%'";
                    break;
            }

            lblRecordsNumValue.Text = people.DefaultView.Count.ToString();
        }
        #endregion


        #region Adjust Selected Filter Type

        private void ShowOrHideAndAdjustSettings()
        {
            string selectedColumn =
                cbFilterPeople.SelectedItem!.ToString()!;

            if (selectedColumn != "None")
            {
                txtFilterPeopleValue.Visible = true;

                switch (selectedColumn)
                {
                    case "Person ID":
                        clsGlobal.DisableLetters(txtFilterPeopleValue);
                        clsGlobal.EnableNumbers(txtFilterPeopleValue);
                        break;

                    case "National No.":
                        clsGlobal.EnableNumbers(txtFilterPeopleValue);
                        clsGlobal.EnableLetters(txtFilterPeopleValue);
                        break;

                    case "First Name":
                        clsGlobal.DisableNumbers(txtFilterPeopleValue);
                        clsGlobal.EnableLetters(txtFilterPeopleValue);
                        break;

                    case "Second Name":
                        clsGlobal.DisableNumbers(txtFilterPeopleValue);
                        clsGlobal.EnableLetters(txtFilterPeopleValue);
                        break;

                    case "Third Name":
                        clsGlobal.DisableNumbers(txtFilterPeopleValue);
                        clsGlobal.EnableLetters(txtFilterPeopleValue);
                        break;

                    case "Last Name":
                        clsGlobal.DisableNumbers(txtFilterPeopleValue);
                        clsGlobal.EnableLetters(txtFilterPeopleValue);
                        break;

                    case "Gender":
                        clsGlobal.DisableNumbers(txtFilterPeopleValue);
                        clsGlobal.EnableLetters(txtFilterPeopleValue);
                        break;

                    case "Date Of Birth":
                        clsGlobal.DisableLetters(txtFilterPeopleValue);
                        clsGlobal.EnableNumbers(txtFilterPeopleValue);
                        break;

                    case "Nationality":
                        clsGlobal.DisableNumbers(txtFilterPeopleValue);
                        clsGlobal.EnableNumbers(txtFilterPeopleValue);
                        break;

                    case "Phone":
                        clsGlobal.EnableNumbers(txtFilterPeopleValue);
                        clsGlobal.DisableLetters(txtFilterPeopleValue);
                        break;

                    case "Email":
                        clsGlobal.EnableNumbers(txtFilterPeopleValue);
                        clsGlobal.EnableLetters(txtFilterPeopleValue);
                        break;
                }
            }
            else
            {
                txtFilterPeopleValue.Visible = false;
                dgvPeople.DataSource = people;
            }
        }


        private void cbFilterPeople_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowOrHideAndAdjustSettings();
        }

        #endregion
    }
}
