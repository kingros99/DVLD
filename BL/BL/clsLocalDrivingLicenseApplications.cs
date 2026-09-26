using DAL;
using System.Data;

namespace BL
{
    public enum enLicenseClass
    {
        SmallMotorcycle = 1,
        HeavyMotorcycle = 2,
        OrdinaryDrivingLicense = 3,
        CommercialDrivingLicense = 4,
        AgriculturalVehicle = 5,
        SmallAndMediumBus = 6,
        TruckAndBus = 7
    }

    public class clsLocalDrivingLicenseApplications : clsApplication
    {
        #region Properties

        public int LocaldrivingLicenseApplicationsID;
        public enLicenseClass LicenseClassID;

        private clsLicenseClass _LicenseClass;

        public clsLicenseClass LicenseClass
        {
            get
            {
                if (_LicenseClass == null)
                    _LicenseClass = clsLicenseClass.GetLicenseClassByID((int)LicenseClassID);

                return _LicenseClass;
            }
        }

        #endregion


        #region Constructors

        public clsLocalDrivingLicenseApplications(int ApplicantPersonID, DateTime ApplicationDate, enApplicationType ApplicationTypeID, decimal PaidFees, int CreatedByUserID, enLicenseClass licenseClassID)
            : base(ApplicantPersonID, ApplicationDate, ApplicationTypeID, PaidFees, CreatedByUserID)
        {
            this.LicenseClassID = licenseClassID;
        }

        private clsLocalDrivingLicenseApplications(int LocalDrivingLicenseApplicationsID, int ApplicationID, int ApplicantPersonID, DateTime ApplicationDate, enApplicationType ApplicationTypeID, enApplicationStatus ApplicationStatus, DateTime LastStatusDate, decimal PaidFees, int CreatedByUserID, enLicenseClass LicenseClassID)
            : base(ApplicationID, ApplicantPersonID, ApplicationDate, ApplicationTypeID, ApplicationStatus, LastStatusDate, PaidFees, CreatedByUserID)
        {
            this.LocaldrivingLicenseApplicationsID = LocalDrivingLicenseApplicationsID;
            this.LicenseClassID = LicenseClassID;
        }

        #endregion
    
        
        
        #region Update


        public static clsValidationResult UpdateLocalApplicationStatus(int localApplicationID, enApplicationStatus newStatus)
        {
            var result = new clsValidationResult();
            int MainApplicatonID = GetApplicationIDByLocalApplicationID(localApplicationID);
            if (MainApplicatonID < 0)
            {
                result.AddError("This Local Application has no Base Application");
                return result;
            }
            return clsApplication.ChangeStatus(MainApplicatonID, newStatus);
        }


        #endregion


        #region Add


        private clsValidationResult _AddNew()
        {
            var result = ValidateNewLocalDrivingLicenseApplications();

            if (!result.IsValid)
                return result;

            var applicationResult = base._AddNewApplication();

            if (!applicationResult.IsValid)
                return applicationResult;

            this.LocaldrivingLicenseApplicationsID =
                LocalDrivingLicenseApplicationsData.AddNewLocalDrivingLicenseApplication(ApplicationID, (int)LicenseClassID);

            if (this.LocaldrivingLicenseApplicationsID == -1)
            {
                result.AddError("Failed to add local driving license application to database.");
                return result;
            }

            return result;
        }

        #endregion


        #region Delete

        public static clsValidationResult DeleteLocalApplicationByID(int LocalApplicationID)
        {
            var result = new clsValidationResult();

            if (DoesLocalApplicationsHasTestAppointments(LocalApplicationID))
            {
                result.AddError("Cannot delete this local application because it has test appointments.");
                return result;
            }

            int MainApplicationID = GetApplicationIDByLocalApplicationID(LocalApplicationID);

            if (MainApplicationID == -1)
            {
                result.AddError("Failed to find the main application for this local application.");
                return result;
            }

            if (!LocalDrivingLicenseApplicationsData.DeleteLocalDrivingLicenseApplication(LocalApplicationID))
            {
                result.AddError("Failed to delete local driving license application.");
                return result;
            }

            var applicationResult = DeleteApplicationByID(MainApplicationID);

            if (!applicationResult.IsValid)
            {
                result.AddError("Failed to delete the main application.");
                return result;
            }

            return result;
        }

        #endregion


        #region Get

        public static clsLocalDrivingLicenseApplications GetLocaldrivingLicenseApplicationByID(int LocaldrivingLicenseApplicationID)
        {
            int applicationID = -1;
            int applicantPersonID = -1;
            int applicationTypeID = -1;
            byte applicationStatus = 0;
            int createdByUserID = -1;
            int licenseClassID = -1;

            DateTime applicationDate = DateTime.MinValue;
            DateTime lastStatusDate = DateTime.MinValue;

            decimal paidFees = 0;

            if (LocalDrivingLicenseApplicationsData.GetLocalDrivingLicenseApplicationInfoByID(
                LocaldrivingLicenseApplicationID,
                ref applicationID,
                ref applicantPersonID,
                ref applicationDate,
                ref applicationTypeID,
                ref applicationStatus,
                ref lastStatusDate,
                ref paidFees,
                ref createdByUserID,
                ref licenseClassID))
            {
                return new clsLocalDrivingLicenseApplications(
                    LocaldrivingLicenseApplicationID,
                    applicationID,
                    applicantPersonID,
                    applicationDate,
                    (enApplicationType)applicationTypeID,
                    (enApplicationStatus)applicationStatus,
                    lastStatusDate,
                    paidFees,
                    createdByUserID,
                    (enLicenseClass)licenseClassID);
            }

            return null;
        }

        public static int GetApplicationIDByLocalApplicationID(int LocalapplicationID)
        {
            int mainApplicationID = -1;

            LocalDrivingLicenseApplicationsData.GetApplicationIDByLocalApplicationID(LocalapplicationID, ref mainApplicationID);

            return mainApplicationID;
        }

        public static int GetPassedTestsPerLocalApplicationByAppID(int localDrivingApplicationID)
        {
            int passedTests = 0;

            LocalDrivingLicenseApplicationsData.GetPassedTestsPerLocalApplicationByID(localDrivingApplicationID, ref passedTests);

            return passedTests;
        }

        public static DataTable GetAllLocalApplciations()
        {
            return LocalDrivingLicenseApplicationsData.GetAllLocalDrivingLicenseApplications();
        }

        #endregion


        #region Validation

        public clsValidationResult ValidateNewLocalDrivingLicenseApplications()
        {
            var result = new clsValidationResult();

            var existingApplication =
                DoesAPersonHasActiveLocalApplicationForThisLicenseClass(ApplicantPersonID, (int)LicenseClassID);

            if (existingApplication.IsFound)
            {
                result.AddError(@$"The applicant already has an active application for this license class.
Local Application ID: {existingApplication.LocalDrivingApplicationID}
Main Application ID: {existingApplication.MainApplicationID}");
            }

            var existingLicense =
                clsLicense.DoesAPersonHasAcitveLicenseOnThisLicenseClass(ApplicantPersonID, (int)LicenseClassID);

            if (existingLicense.IsFound)
            {
                result.AddError($"The applicant already has an active license for this license class with ID {existingLicense.LicenseID}");
            }

            if (Person.Age < LicenseClass.MinAge)
            {
                result.AddError($"The applicant is {Person.Age} years old, but the minimum required age for this license class is {LicenseClass.MinAge}.");
            }

            return result;
        }

        #endregion

    
        #region Helpers

        private static bool DoesLocalApplicationsHasTestAppointments(int applicationID)
        {
            return LocalDrivingLicenseApplicationsData.DoesHaveTestAppointment(applicationID);
        }

        public (bool IsFound, int LocalDrivingApplicationID, int MainApplicationID) DoesAPersonHasActiveLocalApplicationForThisLicenseClass(int personID, int licenseClass)
        {
            int localDrivingApplicationID = -1;
            int mainApplicationID = -1;

            bool isFound =
                LocalDrivingLicenseApplicationsData.DoesPersonHaveNonClosedLocalApplicationOnSameLicenseClass(
                    personID,
                    licenseClass,
                    ref localDrivingApplicationID,
                    ref mainApplicationID);

            return (isFound, localDrivingApplicationID, mainApplicationID);
        }

        #endregion



        #region Save

        public override clsValidationResult Save()
        {
            switch (mode)
            {
                case enMode.New:
                    return _AddNew();

                case enMode.Update:
                    return base.Save();

                default:
                    return new clsValidationResult();
            }
        }



        #endregion




    }
}