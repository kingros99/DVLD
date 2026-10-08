using DAL;
using System.ComponentModel;
using System.Data;

namespace BL
{
    public enum enIssueReason
    {
        [Description("First Time")]
        FirstTime = 1,

        [Description("Renew")]
        Renew = 2,

        [Description("Replacement for Damaged")]
        ReplacementForDamaged = 3,

        [Description("Replacement for Lost")]
        ReplacementForLost = 4
    }

    public class clsLicense
    {
        public int LicenseID { get; set; }
        public int ApplicationID { get; set; }
        public int DriverID { get; set; }
        public enLicenseClass LicenseClassID { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public string? Notes { get; set; }
        public decimal PaidFees { get; set; }
        public bool IsActive { get; set; }
        public enIssueReason IssueReason { get; set; }
        public int CreatedByUserID { get; set; }

        public enMode mode;

        private clsApplication? _Application;
        public clsApplication? Application
        {
            get
            {
                if (_Application == null)
                    _Application = clsApplication.GetApplicationByID(ApplicationID);

                return _Application;
            }
        }


        private clsDriver? _Driver;
        public clsDriver Driver
        {
            get
            {
                if (_Driver == null)
                    _Driver = clsDriver.GetDriverByID(DriverID);

                return _Driver;
            }
        }


        private clsLicenseClass? _LicenseClass;
        public clsLicenseClass LicenseClass
        {
            get
            {
                if (_LicenseClass == null)
                    _LicenseClass =
                        clsLicenseClass.GetLicenseClassByID((int)LicenseClassID);

                return _LicenseClass;
            }
        }


        private clsUser? _CreatedByUser;
        public clsUser CreatedByUser
        {
            get
            {
                if (_CreatedByUser == null)
                    _CreatedByUser = clsUser.GetUserByID(CreatedByUserID);

                return _CreatedByUser;
            }
        }


        public clsLicense(
            int applicationID,
            enLicenseClass licenseClassID,
            DateTime issueDate,
            DateTime expirationDate,
            string? notes,
            decimal paidFees,
            bool isActive,
            enIssueReason issueReason,
            int createdByUserID)
        {
            LicenseID = -1;
            ApplicationID = applicationID;
            LicenseClassID = licenseClassID;
            IssueDate = issueDate;
            ExpirationDate = expirationDate;
            Notes = notes;
            PaidFees = paidFees;
            IsActive = isActive;
            IssueReason = issueReason;
            CreatedByUserID = createdByUserID;
            mode = enMode.New;
        }


        private clsLicense(
            int licenseID,
            int applicationID,
            int driverID,
            enLicenseClass licenseClassID,
            DateTime issueDate,
            DateTime expirationDate,
            string? notes,
            decimal paidFees,
            bool isActive,
            enIssueReason issueReason,
            int createdByUserID)
        {
            LicenseID = licenseID;
            ApplicationID = applicationID;
            DriverID = driverID;
            LicenseClassID = licenseClassID;
            IssueDate = issueDate;
            ExpirationDate = expirationDate;
            Notes = notes;
            PaidFees = paidFees;
            IsActive = isActive;
            IssueReason = issueReason;
            CreatedByUserID = createdByUserID;
            mode = enMode.Update;
        }


        #region Add

        private clsValidationResult AddLicense()
        {
            var result = ValidateFields();

            if (!result.IsValid)
                return result;

            result = ValidateBusiness();

            if (!result.IsValid)
                return result;

            // Get or create driver
            var driverCheck =
                clsDriver.IsPersonIsADriver(Application!.ApplicantPersonID);

            if (!driverCheck.isFound)
            {
                var newDriver = new clsDriver(
                    Application.ApplicantPersonID,
                    CreatedByUserID,
                    DateTime.Now);

                var driverResult = newDriver.Save();

                if (!driverResult.IsValid)
                {
                    result.Errors.AddRange(driverResult.Errors);
                    return result;
                }

                DriverID = newDriver.DriverID;
            }
            else
            {
                DriverID = driverCheck.driverID;
            }

            LicenseID = LicensesData.AddNewLicense(
                ApplicationID,
                DriverID,
                (int)LicenseClassID,
                IssueDate,
                ExpirationDate,
                Notes,
                PaidFees,
                IsActive,
                (byte)IssueReason,
                CreatedByUserID);

            if (LicenseID == -1)
            {
                result.AddError("Failed to issue the new license.");
                return result;
            }

            mode = enMode.Update;

            return result;
        }


        public clsValidationResult RenewLicense(string notesOnRenew, int userToRenewID)
        {
            var result = new clsValidationResult();

            if (!IsActive)
            {
                result.AddError("You can't renew an inactive license.");
                return result;
            }

            if (ExpirationDate > DateTime.Now)
            {
                result.AddError("You can't renew a license that has not expired.");
                return result;
            }

            var renewalApplication = new clsApplication(
                Driver.PersonID,
                DateTime.Now,
                enApplicationType.RenewDrivingLicenseService,
                clsApplicationType.GetApplicationTypeFeesByApplicationType(
                    enApplicationType.RenewDrivingLicenseService),
                userToRenewID);

            var saveResult = renewalApplication.Save();

            if (!saveResult.IsValid)
            {
                result.AddErrors(saveResult.Errors);
                return result;
            }

            LicenseID = LicensesData.DeactivateOldLicenseIssueNew(
                LicenseID,
                renewalApplication.ApplicationID,
                DriverID,
                (int)LicenseClassID,
                DateTime.Now,
                DateTime.Now.AddYears(
                    clsLicenseClass.GetDefaultValidityLengthByID((int)LicenseClassID)),
                notesOnRenew,
                clsLicenseClass.GetPriceOfLicenseClassByID((int)LicenseClassID),
                true,
                (int)enIssueReason.Renew,
                userToRenewID);

            ApplicationID = renewalApplication.ApplicationID;

            return result;
        }


        public clsValidationResult ReplaceLostLicense(string notesOnReplace, int userToReplaceID)
        {
            var result = new clsValidationResult();

            if (!IsActive)
            {
                result.AddError("You can't Replace an inactive license.");
                return result;
            }

            var replaceForLostApplication = new clsApplication(
                Driver.PersonID,
                DateTime.Now,
                enApplicationType.ReplacementForLostDrivingLicense,
                clsApplicationType.GetApplicationTypeFeesByApplicationType(enApplicationType.ReplacementForLostDrivingLicense), userToReplaceID);

            var saveResult = replaceForLostApplication.Save();

            if (!saveResult.IsValid)
            {
                result.AddErrors(saveResult.Errors);
                return result;
            }

            LicenseID = LicensesData.DeactivateOldLicenseIssueNew(
                LicenseID,
                replaceForLostApplication.ApplicationID,
                DriverID,
                (int)LicenseClassID,
                IssueDate,
                ExpirationDate,
                notesOnReplace,
                clsLicenseClass.GetPriceOfLicenseClassByID((int)LicenseClassID),
                true,
                (int)enIssueReason.ReplacementForLost,
                userToReplaceID);

            ApplicationID = replaceForLostApplication.ApplicationID;

            return result;
        }

        public clsValidationResult ReplaceDamagedLicense(string notesOnReplace,int userToReplaceID)
        {
            var result = new clsValidationResult();

            if (!IsActive)
            {
                result.AddError("You can't replace an inactive license.");
                return result;
            }

            var replaceForDamagedApplication = new clsApplication(
                Driver.PersonID,
                DateTime.Now,
                enApplicationType.ReplacementForDamagedDrivingLicense,
                clsApplicationType.GetApplicationTypeFeesByApplicationType(
                    enApplicationType.ReplacementForDamagedDrivingLicense),
                userToReplaceID);

            var saveResult = replaceForDamagedApplication.Save();

            if (!saveResult.IsValid)
            {
                result.AddErrors(saveResult.Errors);
                return result;
            }

            LicenseID = LicensesData.DeactivateOldLicenseIssueNew(
                LicenseID,
                replaceForDamagedApplication.ApplicationID,
                DriverID,
                (int)LicenseClassID,
                IssueDate,
                ExpirationDate,
                notesOnReplace,
                clsLicenseClass.GetPriceOfLicenseClassByID((int)LicenseClassID),
                true,
                (int)enIssueReason.ReplacementForDamaged,
                userToReplaceID);

            ApplicationID = replaceForDamagedApplication.ApplicationID;

            return result;
        }

        #endregion


        #region Validation

        private clsValidationResult ValidateFields()
        {
            var result = new clsValidationResult();

            if (ApplicationID <= 0)
            {
                result.AddError("Application is required.");
            }

            if (!Enum.IsDefined(LicenseClassID))
            {
                result.AddError("Invalid license class.");
            }

            if (IssueDate == DateTime.MinValue)
            {
                result.AddError("Issue date is required.");
            }
            else if (IssueDate > DateTime.Now)
            {
                result.AddError("Issue date cannot be in the future.");
            }

            if (ExpirationDate == DateTime.MinValue)
            {
                result.AddError("Expiration date is required.");
            }
            else if (ExpirationDate <= IssueDate)
            {
                result.AddError("Expiration date must be after the issue date.");
            }

            if (PaidFees < 0)
            {
                result.AddError("Paid fees cannot be negative.");
            }

            if (!Enum.IsDefined(IssueReason))
            {
                result.AddError("Invalid issue reason.");
            }

            if (CreatedByUserID <= 0)
            {
                result.AddError("Created By User is required.");
            }

            return result;
        }


        private clsValidationResult ValidateBusiness()
        {
            var result = new clsValidationResult();

            if (Application is null)
            {
                // ApplicationID is a foreign key, so we do not need
                // a separate query just to check its existence.
                // However, Application is loaded here because its data
                // is required for the business rules below.
                result.AddError("Application was not found.");
                return result;
            }

            if (Application.ApplicationTypeID !=
                enApplicationType.NewLocalDrivingLicenseService)
            {
                result.AddError(
                    "This application type cannot be used to issue a local driving license.");

                return result;
            }



            if (Application.Person is null)
            {
                // ApplicantPersonID is a foreign key through the application.
                // We load Person because we need the applicant's age.
                result.AddError("Applicant person was not found.");
                return result;
            }

            if (LicenseClass is null)
            {
                // LicenseClassID is a foreign key.
                // We load LicenseClass because we need its MinAge.
                result.AddError("License class was not found.");
                return result;
            }

            if (Application.Person.Age < LicenseClass.MinAge)
            {
                result.AddError(
                    $"The applicant must be at least {LicenseClass.MinAge} years old.");

                return result;
            }

            if (IssueDate < Application.ApplicationDate)
            {
                result.AddError(
                    "Issue date cannot be before the application date.");

                return result;
            }

            // Required tests are a business rule, so the database trip stays.
            int localApplicationID = clsLocalDrivingLicenseApplications.GetLocalApplicationIDByApplicationID(ApplicationID);

            int passedTests = clsLocalDrivingLicenseApplications.GetPassedTestsPerLocalApplicationByLocalApplicationID(localApplicationID);
            int reqTestsToPass = Enum.GetValues<enTestType>().Length;
            if (passedTests < reqTestsToPass)
            {
                result.AddError($"The applicant has not passed all required tests. he only Passed {passedTests} of {reqTestsToPass}");

                return result;
            }

            // This is a business rule, so the database trip stays.
            var licenseCheck = clsLicense.DoesAPersonHasAcitveLicenseOnThisLicenseClass(Application.ApplicantPersonID, (int)LicenseClassID);

            if (licenseCheck.IsFound)
            {
                result.AddError(
                    $"This person already has an active license for this license class. " +
                    $"License ID: {licenseCheck.LicenseID}.");

                return result;
            }

            return result;
        }

        #endregion


        #region Get By ID

        public static clsLicense? GetLicenseByLicenseID(int licenseID)
        {
            int applicationID = -1;
            int driverID = -1;
            int licenseClassID = -1;
            DateTime issueDate = DateTime.MinValue;
            DateTime expirationDate = DateTime.MinValue;
            string? notes = null;
            decimal paidFees = 0;
            bool isActive = false;
            byte issueReason = 0;
            int createdByUserID = -1;

            if (!LicensesData.GetLicenseByLicenseID(
                licenseID,
                ref applicationID,
                ref driverID,
                ref licenseClassID,
                ref issueDate,
                ref expirationDate,
                ref notes,
                ref paidFees,
                ref isActive,
                ref issueReason,
                ref createdByUserID))
            {
                return null;
            }

            return new clsLicense(
                licenseID,
                applicationID,
                driverID,
                (enLicenseClass)licenseClassID,
                issueDate,
                expirationDate,
                notes,
                paidFees,
                isActive,
                (enIssueReason)issueReason,
                createdByUserID);
        }


        public static clsLicense? GetLicenseByApplicationID(int applicationID)
        {
            int licenseID = -1;
            int driverID = -1;
            int licenseClassID = -1;
            DateTime issueDate = DateTime.MinValue;
            DateTime expirationDate = DateTime.MinValue;
            string? notes = null;
            decimal paidFees = 0;
            bool isActive = false;
            byte issueReason = 0;
            int createdByUserID = -1;

            if (!LicensesData.GetLicenseByApplicationID(
                applicationID,
                ref licenseID,
                ref driverID,
                ref licenseClassID,
                ref issueDate,
                ref expirationDate,
                ref notes,
                ref paidFees,
                ref isActive,
                ref issueReason,
                ref createdByUserID))
            {
                return null;
            }

            return new clsLicense(
                licenseID,
                applicationID,
                driverID,
                (enLicenseClass)licenseClassID,
                issueDate,
                expirationDate,
                notes,
                paidFees,
                isActive,
                (enIssueReason)issueReason,
                createdByUserID);
        }


        public static clsLicense? GetLicenseByLocalApplicationID(
            int localDrivingLicenseApplicationID)
        {
            int licenseID = -1;
            int applicationID = -1;
            int driverID = -1;
            int licenseClassID = -1;
            DateTime issueDate = DateTime.MinValue;
            DateTime expirationDate = DateTime.MinValue;
            string? notes = null;
            decimal paidFees = 0;
            bool isActive = false;
            byte issueReason = 0;
            int createdByUserID = -1;

            if (!LicensesData.GetLicenseByLocalApplicationID(
                localDrivingLicenseApplicationID,
                ref licenseID,
                ref applicationID,
                ref driverID,
                ref licenseClassID,
                ref issueDate,
                ref expirationDate,
                ref notes,
                ref paidFees,
                ref isActive,
                ref issueReason,
                ref createdByUserID))
            {
                return null;
            }

            return new clsLicense(
                licenseID,
                applicationID,
                driverID,
                (enLicenseClass)licenseClassID,
                issueDate,
                expirationDate,
                notes,
                paidFees,
                isActive,
                (enIssueReason)issueReason,
                createdByUserID);
        }


        public static (bool isFound, int licenseID)
            GetLicenseIDByApplicationID(int applicationID)
        {
            int licenseID = -1;

            bool isFound =
                LicensesData.GetLicenseIDByApplicationID(
                    applicationID,
                    ref licenseID);

            return (isFound, licenseID);
        }


        public static (bool IsFound, int LicenseID)
            DoesAPersonHasAcitveLicenseOnThisLicenseClass(
                int PersonID,
                int LicenseClassID)
        {
            int LicenseID = -1;

            bool isFound =
                LicensesData.DoesAPersonHasAcitveLicenseOnThisClass(
                    PersonID,
                    LicenseClassID,
                    ref LicenseID);

            return (isFound, LicenseID);
        }

        #endregion


        #region Getter in Datatable 

        public static DataTable GetAllLicensesByDriverID(int driverID)
        {
            return LicensesData.GetAllLicensesByDriverID(driverID);
        }

        public static DataTable GetLicensesByPersonID(int personID)
        {
            return LicensesData.GetLicensesByPersonID(personID);
        }

        public static DataTable GetLicensesByNationalNo(string nationalNo)
        {
            return LicensesData.GetLicensesByNationalNo(nationalNo);
        }

        #endregion


        #region Save

        public clsValidationResult Save()
        {
            switch (mode)
            {
                case enMode.New:
                    return AddLicense();

                case enMode.Update:
                    return new clsValidationResult();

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
    }
}