using DAL;
using System.Data;

namespace BL
{
    public class clsInternationalLicense
    {
        public int InternationalLicenseID { get; set; }

        public int ApplicationID { get; set; }

        private clsApplication? _Application;

        public clsApplication Application
        {
            get
            {
                if (_Application is null)
                {
                    _Application = clsApplication.GetApplicationByID(ApplicationID);
                }

                return _Application;
            }
        }

        public int DriverID { get; set; }

        private clsDriver? _Driver;

        public clsDriver Driver
        {
            get
            {
                if (_Driver is null)
                {
                    _Driver = clsDriver.GetDriverByID(DriverID);
                }

                return _Driver;
            }
        }

        public int IssuedUsingLocalLicenseID { get; set; }

        private clsLicense? _License;

        public clsLicense IssuedWithLicense
        {
            get
            {
                if (_License is null)
                {
                    _License = clsLicense.GetLicenseByLicenseID(
                        IssuedUsingLocalLicenseID);
                }

                return _License;
            }
        }

        public DateTime IssueDate { get; set; }

        public DateTime ExpirationDate { get; set; }

        public bool IsActive { get; set; }

        public int CreateedByUserID { get; set; }

        private clsUser? _User;

        public clsUser CreatedByUser
        {
            get
            {
                if (_User is null)
                {
                    _User = clsUser.GetUserByID(CreateedByUserID);
                }

                return _User;
            }
        }

        public enMode mode;


        #region Constructors

        public clsInternationalLicense(
            int DriverID,
            int IssuedUsingLocalLicenseID,
            DateTime IssueDate,

            int CreateedByUserID)
        {
            InternationalLicenseID = -1;
            this.DriverID = DriverID;
            this.IssuedUsingLocalLicenseID = IssuedUsingLocalLicenseID;
            this.IssueDate = IssueDate;
            this.IsActive = true;
            this.CreateedByUserID = CreateedByUserID;

            mode = enMode.New;
        }


        private clsInternationalLicense(
            int InternationalLicenseID,
            int ApplicationID,
            int DriverID,
            int IssuedUsingLocalLicenseID,
            DateTime IssueDate,
            DateTime ExpirationDate,
            bool IsActive,
            int CreateedByUserID)
        {
            this.InternationalLicenseID = InternationalLicenseID;
            this.ApplicationID = ApplicationID;
            this.DriverID = DriverID;
            this.IssuedUsingLocalLicenseID = IssuedUsingLocalLicenseID;
            this.IssueDate = IssueDate;
            this.ExpirationDate = ExpirationDate;
            this.IsActive = IsActive;
            this.CreateedByUserID = CreateedByUserID;

            mode = enMode.Update;
        }

        #endregion


        #region Get By ID

        public static clsInternationalLicense? GetInternationalLicenseByID(
            int InternationalLicenseID)
        {
            int ApplicationID = -1;
            int DriverID = -1;
            int IssuedUsingLocalLicenseID = -1;
            DateTime IssueDate = DateTime.MinValue;
            DateTime ExpirationDate = DateTime.MinValue;
            bool IsActive = false;
            int CreateedByUserID = -1;

            if (InternationalLicensesData.GetInternationalLicenseByID(
                InternationalLicenseID,
                ref ApplicationID,
                ref DriverID,
                ref IssuedUsingLocalLicenseID,
                ref IssueDate,
                ref ExpirationDate,
                ref IsActive,
                ref CreateedByUserID))
            {
                return new clsInternationalLicense(
                    InternationalLicenseID,
                    ApplicationID,
                    DriverID,
                    IssuedUsingLocalLicenseID,
                    IssueDate,
                    ExpirationDate,
                    IsActive,
                    CreateedByUserID);
            }

            return null;
        }

        #endregion


        #region Add

        private clsValidationResult Add()
        {
            var result = ValidateFields();

            if (!result.IsValid)
                return result;

            result = ValidateBusiness();

            if (!result.IsValid)
                return result;

            // we need to create application here
            var Application = new clsApplication(Driver.Person.ID, DateTime.Now, enApplicationType.NewInternationalLicense, clsApplicationType.GetApplicationTypeFeesByApplicationType(enApplicationType.NewInternationalLicense), CreateedByUserID);
            result = Application.Save();

            this.ApplicationID = Application.ApplicationID;


            if (!result.IsValid)
                return result;
            this.ExpirationDate = DateTime.Now.AddYears(1);
            InternationalLicenseID =
                InternationalLicensesData.AddInternationalLicense(
                    ApplicationID,
                    DriverID,
                    IssuedUsingLocalLicenseID,
                    IssueDate,
                    ExpirationDate,
                    IsActive,
                    CreateedByUserID);

            if (InternationalLicenseID == -1)
            {
                result.AddError("Problem With Saving In DB.");
                return result;
            }

            mode = enMode.Update;

            return result;
        }

        #endregion


        #region Validation

        private clsValidationResult ValidateFields()
        {
            var result = new clsValidationResult();



            if (DriverID <= 0)
            {
                result.AddError("Driver is required.");
            }

            if (IssuedUsingLocalLicenseID <= 0)
            {
                result.AddError("Local License is required.");
            }

            if (CreateedByUserID <= 0)
            {
                result.AddError("Created By User is required.");
            }

            if (IssueDate == DateTime.MinValue)
            {
                result.AddError("Issue Date is required.");
            }
            else if (IssueDate > DateTime.Now)
            {
                result.AddError("Issue Date cannot be in the future.");
            }


            return result;
        }


        private clsValidationResult ValidateBusiness()
        {
            var result = new clsValidationResult();


            var DriverCheck = InternationalLicensesData.GetActiveInternationalLicenseByDriverID(DriverID);

            if (DriverCheck.IsFound)
            {
                result.AddError(@$"The driver already has an (active) international license with Id= {DriverCheck.InternationalLicenseID}
issued with Local License of Id ={DriverCheck.IssuedUsingLocalLicenseID} ");
                return result;
            }


            if (IssuedWithLicense is null)
            {
                result.AddError("Local License you are trying to issue with is not Found.");
                return result;
            }

            if (IssuedWithLicense.LicenseClassID != enLicenseClass.OrdinaryDrivingLicense)
            {
                result.AddError("Local License you are trying to issue Needs to be of the Third Class..");
                return result;
            }
            if (!IssuedWithLicense.IsActive)
            {
                result.AddError("Local License you are trying to issue with is not active.");
            }

            // Detain to come later...


            return result;
        }

        #endregion


        #region Update

        private clsValidationResult Update()
        {
            var result = ValidateFields();

            if (!result.IsValid)
                return result;

            result = ValidateBusiness();

            if (!result.IsValid)
                return result;

            if (!InternationalLicensesData.UpdateInternationalLicense(
                InternationalLicenseID,
                ApplicationID,
                DriverID,
                IssuedUsingLocalLicenseID,
                IssueDate,
                ExpirationDate,
                IsActive,
                CreateedByUserID))
            {
                result.AddError("Problem With Saving In DB.");
                return result;
            }

            return result;
        }

        public static clsValidationResult ChangeLicenseActivnnes(int licenseId, bool IsActive)
        {
            var result = new clsValidationResult();
            if (!InternationalLicensesData.ChangeActive(licenseId, IsActive))
            {
                result.AddError("Failed To Change Activness");
            }
            return result;
        }

        #endregion


        #region Save

        public clsValidationResult Save()
        {
            switch (mode)
            {
                case enMode.New:
                    return Add();

                case enMode.Update:
                    return Update();

                default:
                    return new clsValidationResult
                    {
                        Errors = new List<string>
                        {
                            "Invalid mode."
                        }
                    };
            }
        }

        #endregion


        #region Delete

        public static bool DeleteInternationalLicense(
            int InternationalLicenseID)
        {
            return InternationalLicensesData.DeleteInternationalLicense(
                InternationalLicenseID);
        }

        #endregion


        #region Get Internatinal License Grid By Person ID & NationalNO

        public static DataTable GetInternationalLicensesByPersonID(
            int PersonID)
        {
            return InternationalLicensesData
                .GetInternationalLicensesByPersonID(PersonID);
        }
        public static DataTable GetInternationalLicensesByNationalNo(string NationalNo)
        {
            return InternationalLicensesData.GetInternationalLicensesByNationalNo(NationalNo);
        }

        public static DataTable GetInternationalLicensesByDriverID(int DriverID)
        {
            return InternationalLicensesData.GetInternationalLicensesByDriverID(DriverID);
        }

        public static (bool IsFound, int InternationalLicenseID, int IssuedUsingLocalLicenseID)
    GetActiveInternationalLicenseByDriverID(int driverID)
        {
            return InternationalLicensesData.GetActiveInternationalLicenseByDriverID(driverID);
        }

        public static int GetApplicationIDByInternationalLicenseID(int internationalLicenseID)
        {
            return InternationalLicensesData.GetApplicationIDByInternationalLicenseID(internationalLicenseID);
        }
        #endregion


        public static decimal GetInternationalLicensePaidFeesByPersonID(int personID)
        {
            return InternationalLicensesData.GetInternationalLicensePaidFeesByPersonID(personID);
        }

        #region Get All

        public static DataTable GetAllInternationalLicenses()
        {
            return InternationalLicensesData.GetAllInternationalLicenses();
        }

        #endregion
    }
}