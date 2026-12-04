using DAL;
using System.Data;
using System.Text;
using System.Text.RegularExpressions;

namespace BL
{
    public class clsUser
    {
        public const string PasswordPattern =
            @"^(?=.*[A-Z])(?=.*\d)(?=.*[^a-zA-Z0-9]).{8,}$";


        #region Properties

        public int UserID { get; set; }

        public int PersonID { get; set; }

        public string UserName { get; set; }

        public string Password { get; set; }

        public bool IsActive { get; set; }

        public enMode enMode { get; set; }

        private clsPerson _person;

        public clsPerson Person
        {
            get
            {
                if (_person == null)
                {
                    _person = clsPerson.GetPersonByID(PersonID)!;
                }

                return _person;
            }
        }

        #endregion


        #region Constructors

        clsUser(
            int UserID,
            int personID,
            string UserName,
            string Password,
            bool IsActive)
        {
            this.UserID = UserID;
            this.PersonID = personID;
            this.UserName = UserName;
            this.Password = Password;
            this.IsActive = IsActive;
            this.enMode = enMode.Update;
        }

        public clsUser(
            int personID,
            string UserName,
            string Password,
            bool IsActive)
        {
            UserID = -1;
            this.PersonID = personID;
            this.UserName = UserName;
            this.Password = Password;
            this.IsActive = IsActive;
            this.enMode = enMode.New;
        }

        #endregion


        #region Validation

        private clsValidationResult ValidateFields()
        {
            var result = new clsValidationResult();

            if (PersonID <= 0)
            {
                result.AddError("Person is required.");
            }

            if (string.IsNullOrWhiteSpace(UserName))
            {
                result.AddError("Username is required.");
            }

            if (string.IsNullOrWhiteSpace(Password))
            {
                result.AddError("Password is required.");
            }
            else if (!Regex.IsMatch(Password, PasswordPattern))
            {
                result.AddError(
                    "Password must be at least 8 characters and contain at least one uppercase letter, number, and symbol.");
            }

            return result;
        }

        private clsValidationResult ValidateBusiness()
        {
            var result = new clsValidationResult();

            // UserName uniqueness is a business rule,
            // so the database trip stays.

            if (UsersData.DoUserExistsByUserName(
                UserName,
                UserID))
            {
                result.AddError(
                    "Username Is Taken, Please Change It");

                return result;
            }

            // PersonID is a foreign key.
            // Its existence is validated by the database.
            // No separate database trip is needed before saving.

            return result;
        }

        private static clsValidationResult ValidationOfDeletions(int userID)
        {
            var result = new clsValidationResult();

            if (UsersData.DidThisUserCreateADriver(userID))
            {
                result.AddError(
                    "This user cannot be deleted because they created driver records.");
            }

            if (UsersData.DidThisUserCreateDetainedLicenseRecord(userID))
            {
                result.AddError(
                    "This user cannot be deleted because they created detained license records.");
            }

            if (UsersData.DidThisUserCreateAnInternationalLicense(userID))
            {
                result.AddError(
                    "This user cannot be deleted because they created international license records.");
            }

            if (UsersData.DidThisUserRealseDetainedLicense(userID))
            {
                result.AddError(
                    "This user cannot be deleted because they released detained licenses.");
            }

            if (UsersData.DidThisUserCreateApplications(userID))
            {
                result.AddError(
                    "This user cannot be deleted because they created application records.");
            }

            if (UsersData.DidThisUserCreateALicense(userID))
            {
                result.AddError(
                    "This user cannot be deleted because they created license records.");
            }

            if (UsersData.DidThisUserCreateATest(userID))
            {
                result.AddError(
                    "This user cannot be deleted because they created test records.");
            }

            if (UsersData.DidThisUserCreateATestAppointment(userID))
            {
                result.AddError(
                    "This user cannot be deleted because they created test appointment records.");
            }

            return result;
        }

        #endregion


        #region Add / Update

        private clsValidationResult AddUser()
        {
            var result = ValidateFields();

            if (!result.IsValid)
                return result;

            result = ValidateBusiness();

            if (!result.IsValid)
                return result;

            UserID = UsersData.AddNewUser(
                PersonID,
                UserName,
                ComputeSha256Hash(Password),
                IsActive);

            if (UserID == -1)
            {
                result.AddError(
                    "Problem With Saving In DB.");
            }

            return result;
        }

        private clsValidationResult UpdateUser()
        {
            var result = ValidateFields();

            if (!result.IsValid)
                return result;

            if (UserID == -1)
            {
                result.AddError(
                    "This user is not found.");

                return result;
            }

            result = ValidateBusiness();

            if (!result.IsValid)
                return result;

            if (!UsersData.UpdateUserByID(
                UserID,
                UserName,
                Password,
                IsActive))
            {
                result.AddError(
                    "Problem With Saving In DB.");
            }

            return result;
        }

        #endregion


        #region Getters

        public static clsUser GetUserByID(int UserID)
        {
            string username = "";
            string password = "";

            bool isActive = false;

            int PersonID = 0;

            if (UsersData.GetUserInfoByID(
                UserID,
                ref PersonID,
                ref username,
                ref password,
                ref isActive))
            {
                return new clsUser(
                    UserID,
                    PersonID,
                    username,
                    password,
                    isActive);
            }

            return null;
        }


        public static clsUser GetUserByUsername(string username)
        {
            string password = "";

            bool isActive = false;

            int PersonID = 0;
            int UserID = -1;

            if (UsersData.GetUserInfoByUserName(
                username,
                ref password,
                ref UserID,
                ref PersonID,
                ref isActive))
            {
                return new clsUser(
                    UserID,
                    PersonID,
                    username,
                    password,
                    isActive);
            }

            return null;
        }


        public static clsUser GetUserByUsernameAndPassword(
            string username,
            string password)
        {
            bool isActive = false;

            int PersonID = 0;
            int UserID = -1;

            if (UsersData.GetUserInfoByUserNamePassword(
                username,
                password,
                ref UserID,
                ref PersonID,
                ref isActive))
            {
                return new clsUser(
                    UserID,
                    PersonID,
                    username,
                    password,
                    isActive);
            }

            return null;
        }


        public static string GetUserNameByUserID(int userID)
        {
            string username = "";

            UsersData.GetUserNameByUserId(
                userID,
                ref username);

            return username;
        }


        public static DataTable GetAllUsers()
        {
            return UsersData.GetAllUsers();
        }

        #endregion


        #region Delete

        public static clsValidationResult DeleteUserByID(int userID)
        {
            var result = ValidationOfDeletions(userID);

            if (!result.IsValid)
                return result;

            if (!UsersData.DeleteUserByID(userID))
            {
                result.AddError(
                    "Couldn't Delete Problem With DB, Or Check UserID");
            }

            return result;
        }

        #endregion


        #region Check Exisiting

        public static bool DoUserExistByID(int userID)
        {
            return UsersData.DoUserExistsByID(userID);
        }

        public static bool DoUserExistByUsername(string userName)
        {
            return UsersData.DoUserExistsByUserName(userName);
        }

        #endregion

        public  String ComputeSha256Hash(string input)
        {
            using (var sha256 = System.Security.Cryptography.SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(input);
                byte[] hash = sha256.ComputeHash(bytes);
                return BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
            }
        }
        public clsValidationResult Save()
        {
            switch (enMode)
            {
                case enMode.New:
                    return AddUser();

                case enMode.Update:
                    return UpdateUser();

                default:
                    var result = new clsValidationResult();

                    result.AddError(
                        "Problem With Saving Internally");

                    return result;
            }
        }
    }
}