using DAL;
using System.Data;
using System.Text.RegularExpressions;

namespace BL
{
    public enum enMode
    {
        Update,
        New
    }

    public class clsPerson
    {
        #region Fields

        public static readonly string emailPattern =
            @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

        private string PeopleImagesFolderPath = @"C:\Dvld-People-Pics";

        #endregion


        #region Properties

        public int ID { get; set; }

        public string NationalNo { get; set; }

        public string FirstName { get; set; }

        public string SecondName { get; set; }

        public string ThirdName { get; set; }

        public string LastName { get; set; }

        public DateTime DateOfBirth { get; set; }

        public string FullName
        {
            get
            {
                return FirstName + " " + SecondName + " " + ThirdName + " " + LastName;
            }
        }

        public int Age
        {
            get { return CalculateAge(DateOfBirth); }
        }

        // Lazy-load and cache the country to avoid repeated database queries.
        private clsCountry _country;

        public clsCountry Country
        {
            get
            {
                if (_country == null)
                {
                    _country = clsCountry.FindByID(NationalityCountryID);
                }

                return _country;
            }
        }

        public int _Gender { get; set; }

        public string Gender
        {
            get
            {
                if (_Gender == 0)
                {
                    return "Male";
                }
                else
                {
                    return "Female";
                }
            }
        }

        public string Address { get; set; }

        public string Phone { get; set; }

        public string Email { get; set; }

        public int NationalityCountryID { get; set; }

        public string ImagePath { get; set; }

        public enMode mode { get; set; }

        #endregion


        #region Constructors

        public clsPerson(
            string NationalNo,
            string FirstName,
            string SecondName,
            string ThirdName,
            string LastName,
            DateTime DateOfBirth,
            int Gender,
            string Address,
            string Phone,
            string Email,
            int NationalityCountryID,
            string ImagePath)
        {
            this.ID = -1;
            this.NationalNo = NationalNo;
            this.FirstName = FirstName;
            this.SecondName = SecondName;
            this.ThirdName = ThirdName;
            this.LastName = LastName;
            this.DateOfBirth = DateOfBirth;
            this._Gender = Gender;
            this.Address = Address;
            this.Phone = Phone;
            this.Email = Email;
            this.NationalityCountryID = NationalityCountryID;
            this.ImagePath = ImagePath;
            mode = enMode.New;
        }

        private clsPerson(
            int ID,
            string NationalNo,
            string FirstName,
            string SecondName,
            string ThirdName,
            string LastName,
            DateTime DateOfBirth,
            int Gender,
            string Address,
            string Phone,
            string Email,
            int NationalityCountryID,
            string ImagePath)
        {
            this.ID = ID;
            this.NationalNo = NationalNo;
            this.FirstName = FirstName;
            this.SecondName = SecondName;
            this.ThirdName = ThirdName;
            this.LastName = LastName;
            this.DateOfBirth = DateOfBirth;
            this._Gender = Gender;
            this.Address = Address;
            this.Phone = Phone;
            this.Email = Email;
            this.NationalityCountryID = NationalityCountryID;
            this.ImagePath = ImagePath;
            mode = enMode.Update;
        }

        #endregion


        #region Validation

        private clsValidationResult ValidateFields()
        {
            var result = new clsValidationResult();

            if (string.IsNullOrWhiteSpace(NationalNo))
            {
                result.AddError("National No. is required.");
            }

            if (string.IsNullOrWhiteSpace(FirstName))
            {
                result.AddError("First Name is required.");
            }

            if (string.IsNullOrWhiteSpace(SecondName))
            {
                result.AddError("Second Name is required.");
            }

            if (string.IsNullOrWhiteSpace(LastName))
            {
                result.AddError("Last Name is required.");
            }

            if (DateOfBirth == DateTime.MinValue)
            {
                result.AddError("Date of Birth is required.");
            }
            else if (DateOfBirth > DateTime.Today)
            {
                result.AddError("Date of Birth cannot be in the future.");
            }
            else if (DateOfBirth > DateTime.Today.AddYears(-18))
            {
                result.AddError("A person must be 18 years old or older.");
            }

            if (_Gender != 0 && _Gender != 1)
            {
                result.AddError("Invalid gender.");
            }

            if (string.IsNullOrWhiteSpace(Address))
            {
                result.AddError("Address is required.");
            }

            if (string.IsNullOrWhiteSpace(Phone))
            {
                result.AddError("Phone is required.");
            }

            if (!string.IsNullOrWhiteSpace(Email) &&
                !Regex.IsMatch(Email, emailPattern))
            {
                result.AddError("Email is not valid.");
            }

            if (NationalityCountryID <= 0)
            {
                result.AddError("Nationality Country is required.");
            }

            return result;
        }

        private clsValidationResult ValidateBusiness()
        {
            var result = new clsValidationResult();

            // National No., Phone, and Email uniqueness are business rules,
            // so the database trips stay.

            if (DAL.PeopleData.DoesPersonExistNationalNo(NationalNo, ID))
            {
                result.AddError(
                    "A person already exists with this National No.");

                return result;
            }

            if (DAL.PeopleData.DoesPersonExistPhone(Phone, ID))
            {
                result.AddError(
                    "A person already exists with this Phone.");

                return result;
            }

            if (!string.IsNullOrWhiteSpace(Email) &&
                DAL.PeopleData.DoesPersonExistEmail(Email, ID))
            {
                result.AddError(
                    "A person already exists with this Email.");

                return result;
            }

            if (Country is null)
            {
                // NationalityCountryID is a foreign key.
                // We load Country here because we need to verify
                // that the selected country exists.
                result.AddError(
                    "Nationality Country does not exist.");

                return result;
            }

            return result;
        }

        #endregion


        private string CopyImageToAnotherFolderWithRename(
            string sourcePath,
            string destinationFolder,
            string newFileName)
        {
            if (!File.Exists(sourcePath))
            {
                return string.Empty;
            }

            Directory.CreateDirectory(destinationFolder);

            string originalExtension = Path.GetExtension(sourcePath);
            string finalFileName = newFileName + originalExtension;

            string destinationPath =
                Path.Combine(destinationFolder, finalFileName);

            File.Copy(sourcePath, destinationPath, true);

            return destinationPath;
        }


        public clsValidationResult ChangeImagePath(string sourcePath)
        {
            var result = new clsValidationResult();

            if (sourcePath ==
                Path.Combine(
                    PeopleImagesFolderPath,
                    Path.GetFileName(sourcePath)))
            {
                return result;
            }

            if (string.IsNullOrEmpty(sourcePath))
            {
                try
                {
                    if (!string.IsNullOrEmpty(ImagePath) &&
                        File.Exists(ImagePath))
                    {
                        File.Delete(ImagePath);
                    }
                }
                catch (Exception ex)
                {
                    result.AddError("Problem With Removing Image.");
                    result.AddError(ex.Message);
                    DAL.Logger.LogError("Problem With Removing Image.",ex);
                    return result;
                }

                ImagePath = "";
                return result;
            }

            string oldImagePath = ImagePath;
            Guid guid = Guid.NewGuid();

            try
            {
                ImagePath = CopyImageToAnotherFolderWithRename(
                    sourcePath,
                    PeopleImagesFolderPath,
                    guid.ToString());
            }
            catch (Exception ex)
            {
                result.AddError("Problem With Copying Selected Image.");
                result.AddError(ex.Message);
                DAL.Logger.LogError("Problem With Copying Selected Image.", ex);

                return result;
            }

            if (!string.IsNullOrEmpty(oldImagePath) &&
                File.Exists(oldImagePath))
            {
                try
                {
                    File.Delete(oldImagePath);
                }
                catch (Exception ex)
                {
                    result.AddError(
                        "Problem With Deleting Old Image. Couldn't Change Correctly.");

                    result.AddError(ex.Message);
                    DAL.Logger.LogError("Problem With Deleting Old Image. Couldn't Change Correctly.", ex);
                    return result;
                }
            }

            return result;
        }


        private clsValidationResult _AddPerson()
        {
            var result = ValidateFields();

            if (!result.IsValid)
                return result;

            result = ValidateBusiness();

            if (!result.IsValid)
                return result;

            if (!string.IsNullOrEmpty(ImagePath))
            {
                Guid guid = Guid.NewGuid();

                try
                {
                    ImagePath = CopyImageToAnotherFolderWithRename(
                        ImagePath,
                        PeopleImagesFolderPath,
                        guid.ToString());
                }
                catch (Exception ex)
                {
                    result.AddError(
                        "Couldn't set image for newly added person.");

                    result.AddError(ex.Message);
                    DAL.Logger.LogError("Couldn't set image for newly added person.", ex); 
                    return result;
                }
            }

            ID = PeopleData.AddNewPerson(
                NationalNo,
                FirstName,
                SecondName,
                ThirdName,
                LastName,
                DateOfBirth,
                _Gender,
                Address,
                Phone,
                Email,
                NationalityCountryID,
                ImagePath);

            if (ID == -1)
            {
                result.AddError(
                    "Failed To Add Person To Database");
            }

            return result;
        }


        private clsValidationResult _UpdatePerson()
        {
            var result = ValidateFields();

            if (!result.IsValid)
                return result;

            if (ID == -1)
            {
                result.AddError("This person is not Found");
                return result;
            }

            result = ValidateBusiness();

            if (!result.IsValid)
                return result;

            bool updatePerson =
                PeopleData.UpdatePerson(
                    this.ID,
                    this.NationalNo,
                    this.FirstName,
                    this.SecondName,
                    this.ThirdName,
                    this.LastName,
                    this.DateOfBirth,
                    this._Gender,
                    this.Address,
                    this.Phone,
                    this.Email,
                    this.NationalityCountryID,
                    this.ImagePath);

            if (!updatePerson)
            {
                result.AddError(
                    "Person Couldn't Be Updated Problem in Database");
            }

            return result;
        }


        public static clsValidationResult DeletePersonByID(int id)
        {
            var result = new clsValidationResult();

            if (PeopleData.IsPersonDriver(id))
            {
                result.AddError(
                    "This Person Has a driver Entity");
            }

            if (PeopleData.DoesPersonHaveApplication(id))
            {
                result.AddError(
                    "This Person Has a Applications Data Linked to him");
            }

            if (PeopleData.IsPersonUser(id))
            {
                result.AddError(
                    "This Person Is A User.");
            }

            if (!result.IsValid)
            {
                return result;
            }

            var person = GetPersonByID(id);

            bool deletePerson = PeopleData.DeletePerson(id);

            if (!deletePerson)
            {
                result.AddError(
                    "Couldn't Delete Person Proplem With Database");
            }

            person!.ChangeImagePath("");

            return result;
        }


        public static clsPerson? GetPersonByID(int id)
        {
            int gender = -1;
            int countryId = -1;

            string nationalNO = "";
            string firstName = "";
            string secondName = "";
            string thirdName = "";
            string lastName = "";
            string email = "";
            string phone = "";
            string address = "";
            string imagePath = "";

            DateTime dateOfBirth = DateTime.MinValue;

            if (PeopleData.GetPersonInfoByID(
                id,
                ref nationalNO,
                ref firstName,
                ref secondName,
                ref thirdName,
                ref lastName,
                ref dateOfBirth,
                ref gender,
                ref address,
                ref phone,
                ref email,
                ref countryId,
                ref imagePath))
            {
                return new clsPerson(
                    id,
                    nationalNO,
                    firstName,
                    secondName,
                    thirdName,
                    lastName,
                    dateOfBirth,
                    gender,
                    address,
                    phone,
                    email,
                    countryId,
                    imagePath);
            }

            return null;
        }


        public static clsPerson? GetPersonByNatinalNo(string nationalNo)
        {
            int personId = -1;
            int gender = -1;
            int countryId = -1;

            string firstName = "";
            string secondName = "";
            string thirdName = "";
            string lastName = "";
            string email = "";
            string phone = "";
            string address = "";
            string imagePath = "";

            DateTime dateOfBirth = DateTime.MinValue;

            if (PeopleData.GetPersonInfoByNationalNo(
                nationalNo,
                ref personId,
                ref firstName,
                ref secondName,
                ref thirdName,
                ref lastName,
                ref dateOfBirth,
                ref gender,
                ref address,
                ref phone,
                ref email,
                ref countryId,
                ref imagePath))
            {
                return new clsPerson(
                    personId,
                    nationalNo,
                    firstName,
                    secondName,
                    thirdName,
                    lastName,
                    dateOfBirth,
                    gender,
                    address,
                    phone,
                    email,
                    countryId,
                    imagePath);
            }

            return null;
        }


        public static bool DoesPersonExistWithId(int id)
        {
            return PeopleData.DoesPersonExist(id);
        }


        public static bool DoesPersonExistWithNationalNo(
            string nationalNo,
            int personID = -1)
        {
            return PeopleData.DoesPersonExistNationalNo(
                nationalNo,
                personID);
        }


        public static bool IsPersonAUserByID(int PersonID)
        {
            return PeopleData.IsPersonUser(PersonID);
        }


        public static int CalculateAge(DateTime dateOfBirth)
        {
            int age =
                DateTime.Today.Year -
                dateOfBirth.Year;

            if (dateOfBirth.Date >
                DateTime.Today.AddYears(-age))
            {
                age--;
            }

            return age;
        }


        #region Getters For View

        public static int GetAllPeopleCount()
        {
            return PeopleData.GetPeopleCount();
        }

        public static DataTable GetAllPeople()
        {
            return PeopleData.GetAllPeople();
        }

        #endregion


        public clsValidationResult Save()
        {
            switch (this.mode)
            {
                case enMode.New:
                    return _AddPerson();

                case enMode.Update:
                    return _UpdatePerson();

                default:
                    var result = new clsValidationResult();
                    result.AddError(
                        "Problem With Saving Internally");

                    return result;
            }
        }
    }
}