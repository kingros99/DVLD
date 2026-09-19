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

        protected virtual void OnUpdate()
        {
            Update?.Invoke(this, EventArgs.Empty);
        }

        #region Fields

        string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
        string picPath = string.Empty;
        int gender = 0;

        bool removeImage = false;

        clsPerson? PersonToUpdate = null;

        enMode frmMode;

        bool isValid;


        #endregion


        #region Constructor

        public frmAddUpdatePerson(int personID)
        {
            InitializeComponent();

            RegisterInputRules();

            lblTitle.Text = "Update Person";
            PersonToUpdate = clsPerson.GetPersonByID(personID);
            frmMode = enMode.Update;
            _LoadPersonData();
            dtpDateOfBirth.MaxDate = DateTime.Today.AddYears(-18);
        }

        public frmAddUpdatePerson()
        {
            InitializeComponent();

            RegisterInputRules();

            frmMode = enMode.New;
            llRemoveImage.Visible = false;
            dtpDateOfBirth.MaxDate = DateTime.Today.AddYears(-18);
        }

        #endregion


        #region Form Load

        private void frmAddUpdatePerson_Load(object sender, EventArgs e)
        {
            LoadCountryData();
        }

        private void LoadCountryData()
        {
            DataTable dtCountries = clsCountry.GetAllCountries();

            cmbCountry.DataSource = dtCountries;
            cmbCountry.DisplayMember = "CountryName";
            cmbCountry.ValueMember = "CountryID";

            ChooseProperCountry();
        }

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

        private void HandleUpdatePersonImage()
        {
            llRemoveImage.Visible =
                PersonToUpdate!.ImagePath == "" ? false : true;

            if (PersonToUpdate.Gender == 0)
                rbMale.Checked = true;
            else
                rbFemale.Checked = true;

            Image defaultImage =
                PersonToUpdate.Gender == 0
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

        private void ValidateEmail(TextBox textBox, string pattern)
        {
            if (!Regex.IsMatch(textBox.Text, pattern))
            {
                errorProvider1.SetError(
                    textBox,
                    "Enter a Valid Email");
            }
            else
            {
                errorProvider1.SetError(textBox, "");
                isValid = true;
            }
        }

        private void ValidateAllFieldsAreFilled()
        {
            if (isValid)
            {
                isValid =
                    !string.IsNullOrEmpty(txtNationalNo.Text) &&
                    !string.IsNullOrWhiteSpace(txtFirstName.Text) &&
                    !string.IsNullOrWhiteSpace(txtSecondName.Text) &&
                    !string.IsNullOrWhiteSpace(txtLastName.Text) &&
                    !string.IsNullOrWhiteSpace(txtPhone.Text) &&
                    !string.IsNullOrWhiteSpace(txtAddress.Text);
            }
        }

        #endregion


        #region Input Rules

        private void RegisterInputRules()
        {
            txtNationalNo.KeyPress += Input_KeyPress;

            txtFirstName.KeyPress += Input_KeyPress;
            txtSecondName.KeyPress += Input_KeyPress;
            txtThirdName.KeyPress += Input_KeyPress;
            txtLastName.KeyPress += Input_KeyPress;

            txtPhone.KeyPress += Input_KeyPress;
        }

        private void Input_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox textBox = (TextBox)sender;


            

            // Names
             if (textBox == txtFirstName ||
                     textBox == txtSecondName ||
                     textBox == txtThirdName ||
                     textBox == txtLastName)
            {
                if (!char.IsLetter(e.KeyChar) &&
                    !char.IsControl(e.KeyChar) &&
                    e.KeyChar != ' ')
                {
                    e.Handled = true;

                    errorProvider1.SetError(
                        textBox,
                        "Letters only.");
                }
                else
                {
                    errorProvider1.SetError(textBox, "");
                }
            }

            // Phone
            else if (textBox == txtPhone)
            {
                if (!char.IsDigit(e.KeyChar) &&
                    !char.IsControl(e.KeyChar))
                {
                    e.Handled = true;

                    errorProvider1.SetError(
                        textBox,
                        "Numbers only.");
                }
                else
                {
                    errorProvider1.SetError(textBox, "");
                }
            }
        }

        #endregion


        #region Image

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

                    pbPersonImage.SizeMode =
                        PictureBoxSizeMode.Zoom;
                }
            }

            if (pbPersonImage.Image != Resources.Male_512 ||
                pbPersonImage.Image != Resources.Female_512)
            {
                llRemoveImage.Visible = true;
            }
        }

        private void llRemoveImage_LinkClicked(
            object sender,
            LinkLabelLinkClickedEventArgs e)
        {
            picPath = "";
            removeImage = true;

            CheckTheRightImage();

            pbPersonImage.SizeMode =
                PictureBoxSizeMode.Zoom;

            llRemoveImage.Visible = false;
        }

        #endregion


        #region Event Handlers

        private void rbFemale_CheckedChanged(
            object sender,
            EventArgs e)
        {
            CheckTheRightImage();
        }

        private void rbMale_CheckedChanged(
            object sender,
            EventArgs e)
        {
            CheckTheRightImage();
        }

        private void txtNationalNo_TextChanged(
            object sender,
            EventArgs e)
        {
            bool exists =
                clsPerson.DoesPersonExistWithNationalNo(
                    txtNationalNo.Text);

            if (exists &&
                (PersonToUpdate is null ||
                 PersonToUpdate.NationalNo != txtNationalNo.Text))
            {
                isValid = false;

                errorProvider1.SetError(
                    txtNationalNo,
                    "Already Exists");
            }
            else
            {
                isValid = true;

                errorProvider1.SetError(
                    txtNationalNo,
                    "");
            }
        }

        private void txtEmail_TextChanged(
            object sender,
            EventArgs e)
        {
            if (txtEmail.Text.Length > 0)
            {
                ValidateEmail(
                    (TextBox)sender,
                    emailPattern);
            }
        }

        #endregion


        #region Save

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

            PersonToUpdate.Gender =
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

        private bool _SavePerson(clsPerson person)
        {
            var result = person.Save();

            if (result.IsValid)
            {
                MessageBox.Show(
                    $"Saved Succefully!",
                    "Success",
                    MessageBoxButtons.OK);

                lblPersonID.Text =
                    person.ID.ToString();
                return true;
            }
            else
            {
                MessageBox.Show(
                    string.Join(
                        Environment.NewLine,
                        result.Errors),
                    "Failed To Save Person Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return false;
            }
        }

        private void btnSave_Click(
            object sender,
            EventArgs e)
        {
            ValidateAllFieldsAreFilled();

            if (!isValid)
            {
                MessageBox.Show(
                    "Failed To Save, Check Fields Again",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            int countryID =
                (int)cmbCountry!.SelectedValue!;

            SavePersonCaseHandler(countryID);
        }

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