using BL;
using System.ComponentModel;

namespace UI.People.Controls
{
    public partial class ctrlPersonCardWithFilter : UserControl
    {
        public event EventHandler Update;

        // Determines whether the current filter allows letters.
        bool allowLetters = false;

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

        // Notify the parent that the person data has been updated.
        private void OnUpdate(object sender, EventArgs e)
        {
            Update?.Invoke(this, e);
        }

        public int PersonID
        {
            get { return ctrlPersonCard1.PersonID; }
        }

        public event Action<int> PersonSelected;

        // Notify the parent when a person has been selected.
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
            // Adjust the allowed input based on the selected filter.
            AdjustFilteringRulesToTextBox();

            // Clear the previous filter value when changing the filter type.
            txtFilterValue.Text = "";
        }

        // Configure the textbox input rules based on the selected filter.
        private void AdjustFilteringRulesToTextBox()
        {
            string selected = cbFilterBy.SelectedItem.ToString();

            switch (selected)
            {
                case "National No.":
                    allowLetters = true;
                    break;

                case "Person ID":
                    allowLetters = false;
                    break;
            }
        }

        private void ctrlPersonCardWithFilter_Load(object sender, EventArgs e)
        {
            // Set the default filter and focus the filter textbox.
            cbFilterBy.SelectedIndex = 0;
            txtFilterValue.Focus();
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Prevent symbols and punctuation from being entered.
            if (!char.IsLetterOrDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
                return;
            }

            // Prevent letters when the selected filter only accepts numbers.
            if (!allowLetters && char.IsLetter(e.KeyChar))
            {
                e.Handled = true;

                errorProviderForFiltering.SetError(
                    txtFilterValue,
                    "Only Nums Are Allowed.");

                return;
            }
            else
            {
                errorProviderForFiltering.SetError(txtFilterValue, "");
            }

            // Allow Enter to trigger the Find button.
            if (e.KeyChar == (char)13)
            {
                if (!this.ValidateChildren())
                {
                    MessageBox.Show("Check The Flashing Cards");
                }
                else
                {
                    btnFind.PerformClick();
                }
            }
        }

        #endregion


        private void btnFind_Click(object sender, EventArgs e)
        {
            FindNow();
        }

        // Find and display the person using the selected filter.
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

        // Load a person directly by ID or Object To avoid db queries and update the filter controls.
        public void LoadPersonData(int PersonID)
        {
            cbFilterBy.SelectedIndex = 1;
            txtFilterValue.Focus();
            txtFilterValue.Text = PersonID.ToString();

            ctrlPersonCard1.LoadPersonInfo(PersonID);
        }
        public void LoadPersonData(clsPerson person)
        {
            cbFilterBy.SelectedIndex = 1;
            txtFilterValue.Focus();
            txtFilterValue.Text = person.ID.ToString();

            ctrlPersonCard1.LoadPersonInfo(person);
        }

        private void btnAddNewPerson_Click(object sender, EventArgs e)
        {
            frmAddUpdatePerson frmAdd = new frmAddUpdatePerson();

            // Subscribe to events to receive updates from the Add Person form.
            frmAdd.SendDataBack += RecieveDataBack;
            frmAdd.Update += OnUpdate;

            frmAdd.ShowDialog();
        }

        // Receive the newly created person's ID and display their information.
        private void RecieveDataBack(int personId)
        {
            cbFilterBy.SelectedIndex = 1;
            txtFilterValue.Text = personId.ToString();

            ctrlPersonCard1.LoadPersonInfo(personId);
        }

        // Forward updates from the person card to the parent control.
        private void ctrlPersonCard1_Update(object sender, EventArgs e)
        {
            OnUpdate(sender, e);
        }
    }
}