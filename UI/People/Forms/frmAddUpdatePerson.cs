using BL;
using System.Data;
using System.Text.RegularExpressions;
using UI.Properties;


namespace UI
{


    public partial class frmAddUpdatePerson : Form
    {

        public event Action<int> SendDataBack;

        private void OnSendDataBack(int personId)
        {
            SendDataBack?.Invoke(personId);
        }

        public event EventHandler Update;

        public void OnUpdate()
        {
            Update?.Invoke(this, EventArgs.Empty);
        }



        #region Fields

        string picPath = string.Empty;
        int gender = 0;
        bool removeImage = false;
        clsPerson? PersonToUpdate = null;
        enMode frmMode;


        #endregion


        #region Constructor

        public frmAddUpdatePerson(int personID)
        {
            InitializeComponent();

            frmMode = enMode.Update;
            PersonToUpdate = clsPerson.GetPersonByID(personID);
            InitializeForm();
        }

        public frmAddUpdatePerson(clsPerson person)
        {
            InitializeComponent();

            frmMode = enMode.Update;
            PersonToUpdate = person;
            InitializeForm();
        }

        public frmAddUpdatePerson()
        {
            InitializeComponent();
            frmMode = enMode.New;
            InitializeForm();
        }

        // Initialize form settings based on the current mode.
        private void InitializeForm()
        {
            switch (frmMode)
            {
                case enMode.Update:
                    lblTitle.Text = "Update Person";
                    _LoadPersonData();
                    break;

                case enMode.New:
                    llRemoveImage.Visible = false;
                    break;
            }

            dtpDateOfBirth.MaxDate = DateTime.Today.AddYears(-18);
        }

        #endregion


        #region Form Load

        private void frmAddUpdatePerson_Load(object sender, EventArgs e)
        {
            LoadCountryData();
        }

        // Load all countries into the combo box and select the appropriate country.
        private void LoadCountryData()
        {
            DataTable dtCountries = clsCountry.GetAllCountries();

            cmbCountry.DataSource = dtCountries;
            cmbCountry.DisplayMember = "CountryName";
            cmbCountry.ValueMember = "CountryID";

            ChooseProperCountry();
        }

        // Select the current person's country when updating,
        // or set the default country when adding a new person.
        private void ChooseProperCountry()
        {
            switch (frmMode)
            {
                case enMode.Update:
                    cmbCountry.SelectedValue =
                        PersonToUpdate!.NationalityCountryID;
                    break;

                case enMode.New:
                    cmbCountry.SelectedIndex = 50;
                    break;
            }
        }

        #endregion


        #region Person Data

        // Load the existing person's data into the form controls.
        private void _LoadPersonData()
        {
            lblPersonID.Text = PersonToUpdate!.ID.ToString();

            txtNationalNo.Text = PersonToUpdate.NationalNo;
            txtFirstName.Text = PersonToUpdate.FirstName;
            txtSecondName.Text = PersonToUpdate.SecondName;
            txtThirdName.Text = PersonToUpdate.ThirdName;
            txtLastName.Text = PersonToUpdate.LastName;
            txtAddress.Text = PersonToUpdate.Address;
            txtPhone.Text = PersonToUpdate.Phone;
            txtEmail.Text = PersonToUpdate.Email;

            dtpDateOfBirth.Value = PersonToUpdate.DateOfBirth;

            HandleUpdatePersonImage();
        }

        // Load the saved image if available; otherwise use the default gender image.
        private void HandleUpdatePersonImage()
        {
            llRemoveImage.Visible =
                PersonToUpdate!.ImagePath == "" ? false : true;

            if (PersonToUpdate.Gender == "Male")
                rbMale.Checked = true;
            else
                rbFemale.Checked = true;

            Image defaultImage =
                PersonToUpdate.Gender == "Male"
                    ? Resources.Male_512
                    : Resources.Female_512;

            if (string.IsNullOrEmpty(PersonToUpdate.ImagePath) ||
                !File.Exists(PersonToUpdate.ImagePath))
            {
                pbPersonImage.Image = defaultImage;
            }
            else
            {
                using (var image =
                    Image.FromFile(PersonToUpdate.ImagePath))
                {
                    pbPersonImage.Image = new Bitmap(image);
                }
            }
        }

        // Update the displayed image and gender value based on the selected gender.
        private void CheckTheRightImage()
        {
            if (rbMale.Checked)
            {
                pbPersonImage.Image = Resources.Male_512;
                gender = 0;
            }
            else
            {
                pbPersonImage.Image = Resources.Female_512;
                gender = 1;
            }
        }

        #endregion


        #region Validation

        // Validate email format when an email is provided.
        private void txtEmail_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (!String.IsNullOrEmpty(txtEmail.Text) &&
                !Regex.IsMatch(txtEmail.Text, clsPerson.emailPattern))
            {
                errorProvider1.SetError(txtEmail, "Enter a Valid Email");
                e.Cancel = true;
                return;
            }

            errorProvider1.SetError(txtEmail, "");

        }

        // Validate that the national number is provided and unique.
        private void txtNationalNo_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {

            if (String.IsNullOrEmpty(txtNationalNo.Text))
            {
                errorProvider1.SetError(
                    txtNationalNo,
                    "National No. Is Required Field");

                e.Cancel = true;
                return;
            }

            // Exclude the current person when checking uniqueness during an update.
            int personId = PersonToUpdate?.ID ?? -1;

            if (clsPerson.DoesPersonExistWithNationalNo(
                txtNationalNo.Text,
                personId))
            {
                errorProvider1.SetError(
                    txtNationalNo,
                    "National No. Already Exists");

                e.Cancel = true;
                return;
            }

            errorProvider1.SetError(txtNationalNo, "");

        }

        private void txtFirstName_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(
                    txtFirstName,
                    "First name cannot be empty.");

                return;
            }

            errorProvider1.SetError(txtFirstName, "");
        }

        private void txtSecondName_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSecondName.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(
                    txtSecondName,
                    "Second name cannot be empty.");

                return;
            }

            errorProvider1.SetError(txtSecondName, "");
        }

        private void txtLastName_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(
                    txtLastName,
                    "Last name cannot be empty.");

                return;
            }

            errorProvider1.SetError(txtLastName, "");
        }

        private void txtPhone_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(
                    txtPhone,
                    "Phone cannot be empty.");

                return;
            }

            errorProvider1.SetError(txtPhone, "");
        }

        private void txtAddress_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAddress.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(
                    txtAddress,
                    "Address cannot be empty.");

                return;
            }

            errorProvider1.SetError(txtAddress, "");
        }

        private void cmbCountry_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (cmbCountry.SelectedIndex == -1)
            {
                e.Cancel = true;
                errorProvider1.SetError(
                    cmbCountry,
                    "Please select a country.");

                return;
            }

            errorProvider1.SetError(cmbCountry, "");
        }

        #endregion


        #region Image

        // Open an image file and display it as the person's selected image.
        private void llSetImage_LinkClicked(
            object sender,
            LinkLabelLinkClickedEventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter =
                    "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    picPath = ofd.FileName;

                    using (var image = Image.FromFile(picPath))
                    {
                        pbPersonImage.Image =
                            new Bitmap(image);
                    }
                }
            }

            if (pbPersonImage.Image != Resources.Male_512 ||
                pbPersonImage.Image != Resources.Female_512)
            {
                llRemoveImage.Visible = true;
            }
        }
        // Remove the current image and restore the default gender image.
        private void llRemoveImage_LinkClicked(object sender,LinkLabelLinkClickedEventArgs e)
        {
            picPath = "";
            removeImage = true;
            CheckTheRightImage();
            llRemoveImage.Visible = false;
        }

        #endregion


        #region Changing Default Image and Keypress events

        private void rbFemale_CheckedChanged(object sender, EventArgs e)
        {
            CheckTheRightImage();
        }

        private void rbMale_CheckedChanged(object sender, EventArgs e)
        {
            CheckTheRightImage();
        }

        // Prevent non-numeric characters from being entered into the phone field.
        private void txtPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
                errorProvider1.SetError(
                    txtPhone,
                    "Phone can contain numbers only.");

                return;
            }

            errorProvider1.SetError(txtPhone, "");
        }

        #endregion


        #region Save

        // Copy the form values into the person being updated.
        private void _fillPersonToUpdate()
        {
            PersonToUpdate!.NationalNo =
                txtNationalNo.Text;

            PersonToUpdate.FirstName =
                txtFirstName.Text;

            PersonToUpdate.SecondName =
                txtSecondName.Text;

            PersonToUpdate.ThirdName =
                txtThirdName.Text;

            PersonToUpdate.LastName =
                txtLastName.Text;

            PersonToUpdate.DateOfBirth =
                dtpDateOfBirth.Value.Date;

            PersonToUpdate._Gender =
                gender;

            PersonToUpdate.Address =
                txtAddress.Text;

            PersonToUpdate.Phone =
                txtPhone.Text;

            PersonToUpdate.Email =
                txtEmail.Text;

            PersonToUpdate.NationalityCountryID =
                Convert.ToInt32(cmbCountry.SelectedValue);

            if (removeImage)
            {
                PersonToUpdate.ChangeImagePath("");
            }
            else if (!string.IsNullOrEmpty(picPath))
            {
                PersonToUpdate.ChangeImagePath(picPath);
            }
        }

        // Save the person and display the result to the user.
        private bool _SavePerson(clsPerson person)
        {
            var result = person.Save();

            if (result.IsValid)
            {
                MessageBox.Show(
                    $"Saved Succefully!",
                    "Success",
                    MessageBoxButtons.OK);

                lblPersonID.Text = person.ID.ToString();
                return true;
            }
            else
            {
                MessageBox.Show(
                    string.Join(Environment.NewLine, result.Errors),
                    "Failed To Save Person Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }
        }

        // Validate all fields before attempting to save.
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show(
                    "Please fix the flashing errors before saving.");

                return;
            }

            int countryID =
                (int)cmbCountry!.SelectedValue!;

            SavePersonCaseHandler(countryID);
        }

        // Handle saving differently depending on whether the form is in New or Update mode.
        private void SavePersonCaseHandler(int countryID)
        {
            switch (frmMode)
            {
                case enMode.New:

                    clsPerson person =
                        new clsPerson(
                            txtNationalNo.Text,
                            txtFirstName.Text,
                            txtSecondName.Text,
                            txtThirdName.Text,
                            txtLastName.Text,
                            dtpDateOfBirth.Value.Date,
                            gender,
                            txtAddress.Text,
                            txtPhone.Text,
                            txtEmail.Text,
                            countryID,
                            picPath);

                    if (_SavePerson(person))
                    {
                        OnUpdate();
                        OnSendDataBack(person.ID);
                    }

                    break;

                case enMode.Update:

                    _fillPersonToUpdate();

                    if (_SavePerson(PersonToUpdate!))
                    {
                        OnUpdate();
                    }

                    break;
            }
        }

        #endregion


    }
}