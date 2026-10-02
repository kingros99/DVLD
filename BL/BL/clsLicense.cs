using DAL;
using System.ComponentModel;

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
                    _LicenseClass = clsLicenseClass.GetLicenseClassByID((int)LicenseClassID);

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




        private clsValidationResult AddLicense()
        {
            var result = new clsValidationResult();

            // Validate application
            if (Application == null)
            {
                result.AddError("Application was not found.");
                return result;
            }


            if (Application.ApplicationTypeID != enApplicationType.NewLocalDrivingLicenseService)
            {
                result.AddError("This application type cannot be used to issue a local driving license.");
                return result;
            }

            // Validate license class
            if (LicenseClass == null)
            {
                result.AddError("License class was not found.");
                return result;
            }

            // Validate age
            if (Application.Person.Age < LicenseClass.MinAge)
            {
                result.AddError(
                    $"The applicant must be at least {LicenseClass.MinAge} years old.");
                return result;
            }

            // Validate issue date
            if (IssueDate < Application.ApplicationDate)
            {
                result.AddError("Issue date cannot be before the application date.");
                return result;
            }

            if (IssueDate > DateTime.Now)
            {
                result.AddError("Issue date cannot be in the future.");
                return result;
            }

            // Validate required tests in a dynamic way

            int passedTests =clsLocalDrivingLicenseApplications.GetPassedTestsPerLocalApplicationByLocalApplicationID(clsLocalDrivingLicenseApplications.GetLocalApplicationIDByApplicationID(ApplicationID));

            if (passedTests < Enum.GetValues<enTestType>().Length)
            {
                result.AddError("The applicant has not passed all required tests.");
                return result;
            }

            // Check existing active license
            var licenseCheck =clsLicense.DoesAPersonHasAcitveLicenseOnThisLicenseClass(Application.ApplicantPersonID,(int)LicenseClassID);

            if (licenseCheck.IsFound)
            {
                result.AddError(
                    $"This person already has an active license for this license class. " +
                    $"License ID: {licenseCheck.LicenseID}.");

                return result;
            }

            // Get or create driver
            var driverCheck =clsDriver.DoesPersonHasDriver(Application.ApplicantPersonID);

            if (!driverCheck.isFound)
            {
                var newDriver = new clsDriver(Application.ApplicantPersonID,CreatedByUserID,DateTime.Now);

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

            // Add license
            this.LicenseID = LicensesData.AddNewLicense(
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
            int licenseClassID=-1;
            DateTime issueDate = DateTime.MinValue;
            DateTime expirationDate = DateTime.MinValue;
            string? notes = null;
            decimal paidFees = 0;
            bool isActive = false;
            byte issueReason = 0;
            int createdByUserID = -1;

            if (!LicensesData.GetLicenseByApplicationID(applicationID,ref licenseID,ref driverID,ref licenseClassID,ref issueDate,ref expirationDate,ref notes,ref paidFees,ref isActive,ref issueReason,ref createdByUserID))
            {
                return null;
            }

            return new clsLicense(licenseID,applicationID,driverID,(enLicenseClass)licenseClassID,issueDate,expirationDate,notes,paidFees,isActive,(enIssueReason)issueReason,createdByUserID);
        }

        public static clsLicense? GetLicenseByLocalApplicationID(int localDrivingLicenseApplicationID)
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

        public static (bool isFound, int licenseID) GetLicenseIDByApplicationID(int applicationID)
        {
            int licenseID = -1;

            bool isFound =
                LicensesData.GetLicenseIDByApplicationID(
                    applicationID,
                    ref licenseID);

            return (isFound, licenseID);
        }
        public static (bool IsFound, int LicenseID) DoesAPersonHasAcitveLicenseOnThisLicenseClass(int PersonID, int LicenseClassID)
        {
            int LicenseID = -1;
            bool isFound = LicensesData.DoesAPersonHasAcitveLicenseOnThisClass(PersonID, LicenseClassID, ref LicenseID);

            return (isFound, LicenseID);
        }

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
    }
}