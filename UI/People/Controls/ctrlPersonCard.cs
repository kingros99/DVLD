using BL;
using UI.Properties;

namespace UI.People.Controls
{
    public partial class ctrlPersonCard : UserControl
    {
        clsPerson _Person;

        public event EventHandler Update;

        public int PersonID = -1;
        public ctrlPersonCard()
        {
            InitializeComponent();

        }

        public void LoadPersonInfo(int PersonID)
        {
            _Person = clsPerson.GetPersonByID(PersonID);
            if (_Person == null)
            {
                ResetPersonInfo();
                MessageBox.Show("No Person with PersonID = " + PersonID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _FillPersonInfo();
        }
        //dsdas
        public void LoadPersonInfo(string NationalNo)
        {
            _Person = clsPerson.GetPersonByNatinalNo(NationalNo);
            if (_Person is null)
            {
                ResetPersonInfo();
                MessageBox.Show("No Person with National No = " + NationalNo, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _FillPersonInfo();
        }

        public void LoadPersonInfo(clsPerson person)
        {
            _Person = person;
            if (_Person is null)
            {
                ResetPersonInfo();
                MessageBox.Show("No Person", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            _FillPersonInfo();
        }

        private void ResetPersonInfo()
        {
            lblPersonID.Text = "[????]";
            lblFullName.Text = "[????]";
            lblNationalNo.Text = "[????]";
            lblGendor.Text = "[????]";
            lblEmail.Text = "[????]";
            lblAddress.Text = "[????]";
            lblDateOfBirth.Text = "[????]";
            lblPhone.Text = "[????]";
            lblCountry.Text = "[????]";
            pbPersonImage.Image = Resources.Male_512;
            llEditPersonInfo.Enabled = false;
        }

        private void _FillPersonInfo()
        {

            lblPersonID.Text = _Person.ID.ToString();
            PersonID = _Person.ID;
            lblFullName.Text = $"{_Person.FirstName} {_Person.SecondName} {_Person.ThirdName} {_Person.LastName}";
            lblNationalNo.Text = _Person.NationalNo;
            lblGendor.Text = _Person.Gender == 0 ? "Male" : "Female";
            lblEmail.Text = _Person.Email;
            lblAddress.Text = _Person.Address;
            lblDateOfBirth.Text = _Person.DateOfBirth.ToShortDateString();
            lblPhone.Text = _Person.Phone;
            var country = clsCountry.FindByID(_Person.NationalityCountryID);
            if (country != null)
            {
                lblCountry.Text = country.CountryName;
            }
            if (File.Exists(_Person.ImagePath))
            {
                using (var image = Image.FromFile(_Person.ImagePath))
                {
                    pbPersonImage.Image = new Bitmap(image);
                }
                pbPersonImage.SizeMode = PictureBoxSizeMode.Zoom;
            }
            else
            {
                pbPersonImage.Image = _Person.Gender == 0
               ? Resources.Male_512
               : Resources.Female_512;
            }
            llEditPersonInfo.Enabled = true;


        }

        private void llEditPersonInfo_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmAddUpdatePerson frmAddUpdatePerson = new frmAddUpdatePerson(_Person);
            frmAddUpdatePerson.Update += OnUpdate;
            frmAddUpdatePerson.ShowDialog();

        }

        private void OnUpdate(object sender, EventArgs e)
        {
            LoadPersonInfo(_Person.ID);
            Update?.Invoke(this, new EventArgs());

        }
    }
}
