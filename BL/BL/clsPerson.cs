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
        public static readonly string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";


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

        public string FullName { get
            {
                return FirstName + " "+ SecondName + " "+ ThirdName + " "+ LastName;
            } }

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
        public clsPerson(string NationalNo, string FirstName, string SecondName,
          string ThirdName, string LastName, DateTime DateOfBirth, int Gender,
          string Address, string Phone, string Email,
          int NationalityCountryID, string ImagePath)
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

        private clsPerson(int ID, string NationalNo, string FirstName, string SecondName,
            string ThirdName, string LastName, DateTime DateOfBirth, int Gender,
            string Address, string Phone, string Email,
            int NationalityCountryID, string ImagePath)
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

        private clsValidationResult ValidateProperties(clsValidationResult result)
        {

            if (DAL.PeopleData.DoesPersonExistNationalNo(this.NationalNo, this.ID))
            {
                result.AddError("a person Already Exist With This NationalNo");
            }
            if (!string.IsNullOrEmpty(Email) && !Regex.IsMatch(Email, emailPattern))
            {
                result.AddError("Email is not Valid, Edit it or remove it");

            }
            else
            {
                if (DAL.PeopleData.DoesPersonExistEmail(this.Email, this.ID))
                {
                    result.AddError("a person Already Exist With This Email");
                }
            }

            if (DateOfBirth > DateTime.Today.AddYears(-18))
            {
                result.AddError("a person Must be 18 years old or older");

            }
            if (DAL.PeopleData.DoesPersonExistPhone(this.Phone, this.ID))
            {
                result.AddError("a person Already Exist With This Phone");
            }
            return result;
        }

        private string CopyImageToAnotherFolderWithRename(string sourcePath, string destinationFolder, string newFileName)
        {
            if (!File.Exists(sourcePath))
            {

                return string.Empty;
            }


            Directory.CreateDirectory(destinationFolder);

            string originalExtension = Path.GetExtension(sourcePath);
            string finalFileName = newFileName + originalExtension;

            string destinationPath = Path.Combine(destinationFolder, finalFileName);

            File.Copy(sourcePath, destinationPath, true);

            return destinationPath;
        }

        public clsValidationResult ChangeImagePath(string sourcePath)
        {
            var result = new clsValidationResult();

            if (sourcePath == Path.Combine(PeopleImagesFolderPath, Path.GetFileName(sourcePath)))
            {
                return result;
            }

            if (string.IsNullOrEmpty(sourcePath))
            {
                try
                {
                    if (!string.IsNullOrEmpty(ImagePath) && File.Exists(ImagePath))
                    {
                        File.Delete(ImagePath);
                    }


                }
                catch (Exception ex)
                {
                    result.AddError("Problem With Removing Image.");
                    result.AddError(ex.Message);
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
                return result;
            }

            if (!string.IsNullOrEmpty(oldImagePath) && File.Exists(oldImagePath))
            {
                try
                {
                    File.Delete(oldImagePath);
                }
                catch (Exception ex)
                {
                    result.AddError("Problem With Deleting Old Image. Couldn't Change Correctly.");
                    result.AddError(ex.Message);
                    return result;
                }
            }

            return result;
        }

        private clsValidationResult _AddPerson()
        {
            var result = new clsValidationResult();
            ValidateProperties(result);

            if (!result.IsValid) { return result; }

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
                    result.AddError("Couldn't set image for newly added person.");
                    result.AddError(ex.Message);
                    return result;
                }
            }



            this.ID = PeopleData.AddNewPerson(this.NationalNo, this.FirstName, this.SecondName
            , this.ThirdName, this.LastName, this.DateOfBirth, this._Gender
            , this.Address, this.Phone, this.Email,
            this.NationalityCountryID, this.ImagePath);
            if (this.ID == -1) { result.AddError("Failed To Add Person To Database"); }

            return result;
        }

        private clsValidationResult _UpdatePerson()
        {
            var result = new clsValidationResult();
            ValidateProperties(result);
            if (!result.IsValid) { return result; }
            if (ID == -1)
            {
                result.AddError("This person is not Found");
                return result;
            }
            bool updatePerson = PeopleData.UpdatePerson(this.ID, this.NationalNo, this.FirstName, this.SecondName
                , this.ThirdName, this.LastName, this.DateOfBirth, this._Gender
                , this.Address, this.Phone, this.Email,
                this.NationalityCountryID, this.ImagePath);
            if (!updatePerson)
            {
                result.AddError("Person Couldn't Be Updated Problem in Database");
            }

            return result;

        }


        public static clsValidationResult DeletePersonByID(int id)
        {
            var result = new clsValidationResult();

            if (PeopleData.IsPersonDriver(id))
            {
                result.AddError("This Person Has a driver Entity");

            }
            if (PeopleData.DoesPersonHaveApplication(id))
            {
                result.AddError("This Person Has a Applications Data Linked to him");
            }
            if (PeopleData.IsPersonUser(id))
            {
                result.AddError("This Person Is A User.");
            }
            if (!result.IsValid) { return result; }
            var person = GetPersonByID(id);
            bool deletePerson = PeopleData.DeletePerson(id);
            if (!deletePerson) { result.AddError("Couldn't Delete Person Proplem With Database"); }
            person!.ChangeImagePath("");
            return result;
        }

        public static clsPerson? GetPersonByID(int id)
        {
            int gender = -1, countryId = -1;
            string nationalNO = "", firstName = "", secondName = "", thirdName = "", lastName = "", email = "", phone = "", address = "", imagePath = "";
            DateTime dateOfBirth = DateTime.MinValue;
            if (PeopleData.GetPersonInfoByID(id, ref nationalNO, ref firstName, ref secondName, ref thirdName, ref lastName
                , ref dateOfBirth, ref gender, ref address, ref phone, ref email, ref countryId, ref imagePath))
            {
                return new clsPerson(id, nationalNO, firstName, secondName, thirdName, lastName, dateOfBirth, gender, address, phone, email, countryId, imagePath);
            }
            return null;
        }


        public static clsPerson? GetPersonByNatinalNo(string nationalNo)
        {
            int personId = -1, gender = -1, countryId = -1;
            string firstName = "", secondName = "", thirdName = "", lastName = "", email = "", phone = "", address = "", imagePath = "";
            DateTime dateOfBirth = DateTime.MinValue;
            if (PeopleData.GetPersonInfoByNationalNo(nationalNo, ref personId, ref firstName, ref secondName, ref thirdName, ref lastName
                , ref dateOfBirth, ref gender, ref address, ref phone,
                ref email, ref countryId, ref imagePath))
            {
                return new clsPerson(personId, nationalNo, firstName, secondName, thirdName, lastName, dateOfBirth, gender, address, phone, email, countryId, imagePath);

            }
            return null;
        }

        public static bool DoesPersonExistWithId(int id)
        {
            return PeopleData.DoesPersonExist(id);
        }

        public static bool DoesPersonExistWithNationalNo(string nationalNo, int personID = -1)
        {
            return PeopleData.DoesPersonExistNationalNo(nationalNo, personID);
        }


        public static bool IsPersonAUserByID(int PersonID)
        {
            return PeopleData.IsPersonUser(PersonID);
        }

        public static int CalculateAge(DateTime dateOfBirth)
        {
            int age = DateTime.Today.Year - dateOfBirth.Year;

            if (dateOfBirth.Date > DateTime.Today.AddYears(-age))
                age--;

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

                default: // result will be created only if mode is not update or new
                    var result = new clsValidationResult();
                    result.AddError("Problem With Saving Internally");
                    return result;
            }

        }











    }
}
