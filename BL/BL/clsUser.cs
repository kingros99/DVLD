
using DAL;
using System.Data;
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

        private clsValidationResult ValidatePassword()
        {
            var result = new clsValidationResult();

            if (!Regex.IsMatch(this.Password, PasswordPattern))
            {
                result.AddError(
                    "Password must be at least 8 characters and contain at least one uppercase letter, number, and symbol.");
            }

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
            var ValidationResult = ValidatePassword();


            if (UsersData.DoUserExistsByUserName(this.UserName))
            {
                ValidationResult.AddError("Username Is Taken, Please Change It");
            }

            if (!ValidationResult.IsValid)
                return ValidationResult;

            this.UserID = UsersData.AddNewUser(
                PersonID,
                UserName,
                Password,
                IsActive);

            if (this.UserID == -1)
            {
                ValidationResult.AddError("Problem With Saving In DB.");
            }

            return ValidationResult;
        }

        private clsValidationResult UpdateUser()
        {
            var ValidationResult = ValidatePassword();

            if (UsersData.DoUserExistsByUserName(this.UserName, this.UserID))
            {
                ValidationResult.AddError("Username Is Taken, Please Change It");
            }

            if (!ValidationResult.IsValid)
                return ValidationResult;

            if (!UsersData.UpdateUserByID(
                UserID,
                UserName,
                Password,
                IsActive))
            {
                ValidationResult.AddError("Problem With Saving In DB.");
            }

            return ValidationResult;
        }

        #endregion


        #region Getters

        public static clsUser GetUserByID(int UserID)
        {
            string username = "", password = "";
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
            int PersonID = 0, UserID = -1;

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
            int PersonID = 0, UserID = -1;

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
            UsersData.GetUserNameByUserId(userID, ref username);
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
                    result.AddError("Problem With Saving Internally");
                    return result;
            }
        }
    }
}
