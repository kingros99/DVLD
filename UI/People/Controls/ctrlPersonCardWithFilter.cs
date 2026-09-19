using System.ComponentModel;

namespace UI
{
    public partial class ctrlPersonCardWithFilter : UserControl
    {



        public event EventHandler Update;

        public void EnableFilter(bool enable)
        {
            if (enable)
            {
                gbFilters.Enabled = true;
            }
            else
            {
                gbFilters.Enabled = false;
            }
        }
        private void OnUpdate(object sender, EventArgs e)
        {
            Update?.Invoke(this, e);
        }

        public int PersonID
        {
            get { return ctrlPersonCard1.PersonID; }
        }


        public event Action<int> PersonSelected;

        public void OnPersonSelected(int personId)
        {
            PersonSelected?.Invoke(personId);
        }

        public ctrlPersonCardWithFilter()
        {
            InitializeComponent();
        }


        #region Adjust Filter Rules
        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            AdjustFilteringRulesToTextBox();
            txtFilterValue.Text = "";
        }
        private void AdjustFilteringRulesToTextBox()
        {
            string selected = cbFilterBy.SelectedItem.ToString();
            switch (selected)
            {
                case "National No.":
                    clsGlobal.EnableLetters(txtFilterValue);
                    clsGlobal.EnableNumbers(txtFilterValue);
                    break;

                case "Person ID":
                    clsGlobal.EnableNumbers(txtFilterValue);
                    clsGlobal.DisableLetters(txtFilterValue);
                    break;
            }
        }

        private void ctrlPersonCardWithFilter_Load(object sender, EventArgs e)
        {
            cbFilterBy.SelectedIndex = 0;
            txtFilterValue.Focus();
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)13)
            {
                btnFind.PerformClick();
            }
        }


        #endregion






        private void btnFind_Click(object sender, EventArgs e)
        {
            FindNow();
        }

        public void FindNow()
        {
            string selected = cbFilterBy.SelectedItem.ToString();
            switch (selected)
            {
                case "National No.":
                    ctrlPersonCard1.LoadPersonInfo(txtFilterValue.Text);
                    break;

                case "Person ID":
                    ctrlPersonCard1.LoadPersonInfo(Int32.Parse(txtFilterValue.Text));
                    break;
            }
            OnPersonSelected(PersonID);

        }

        public void LoadPersonData(int PersonID)
        {
            cbFilterBy.SelectedIndex=1;
            txtFilterValue.Focus();
            txtFilterValue.Text = PersonID.ToString();
            ctrlPersonCard1.LoadPersonInfo(PersonID);
        }

        private void btnAddNewPerson_Click(object sender, EventArgs e)
        {
            frmAddUpdatePerson frmAdd = new frmAddUpdatePerson();
            frmAdd.SendDataBack += RecieveDataBack;
            frmAdd.Update += OnUpdate;
            frmAdd.ShowDialog();


        }

        private void RecieveDataBack(int personId) // the event return the data on invoking
        {
            cbFilterBy.SelectedIndex = 1;
            txtFilterValue.Text = personId.ToString();
            ctrlPersonCard1.LoadPersonInfo(personId);

        }

        private void ctrlPersonCard1_Update(object sender, EventArgs e)
        {
            OnUpdate(sender,e);
        }
    }
}
