using DAL;
using System.Data;
using System.Net.NetworkInformation;

namespace BL
{
    public enum enApplicationStatus
    {
        New = 1,


        Cancelled = 2,

        Completed = 3
    }




    public class clsApplication
    {
        #region Properties

        public int ApplicationID { get; set; }

        public int ApplicantPersonID { get; set; }

        public DateTime ApplicationDate { get; set; }

        public enApplicationType ApplicationTypeID { get; set; }

        public enApplicationStatus ApplicationStatus { get; set; }

        public DateTime LastStatusDate { get; set; }

        public decimal PaidFees { get; set; }

        public int CreatedByUserID { get; set; }

        public enMode mode { get; set; }

        private clsPerson _person;
        public clsPerson Person
        {
            get
            {
                if (_person == null)
                    _person = clsPerson.GetPersonByID(ApplicantPersonID)!;

                return _person;
            }
        }
        private clsUser _user;
        public clsUser User
        {
            get
            {
                if (_user == null)
                {
                    _user = clsUser.GetUserByID(CreatedByUserID);
                }
                return _user;
            }
        }

        private clsApplicationType _applicationType;

        public clsApplicationType ApplicationType
        {
            get
            {
                if (_applicationType == null)
                    _applicationType = clsApplicationType.GetApplicationTypeByID((int)ApplicationTypeID)!;

                return _applicationType;
            }
        }

        #endregion


        #region Constructors

        public clsApplication(
            int ApplicantPersonID,
            DateTime ApplicationDate,
            enApplicationType ApplicationTypeID,
            decimal PaidFees,
            int CreatedByUserID)
        {
            this.ApplicationID = -1;
            this.ApplicantPersonID = ApplicantPersonID;
            this.ApplicationDate = ApplicationDate;
            this.ApplicationTypeID = ApplicationTypeID;
            this.ApplicationStatus = enApplicationStatus.New;
            LastStatusDate = this.ApplicationDate;
            this.PaidFees = PaidFees;
            this.CreatedByUserID = CreatedByUserID;

            mode = enMode.New;
        }


        protected clsApplication(
            int ApplicationID,
            int ApplicantPersonID,
            DateTime ApplicationDate,
            enApplicationType ApplicationTypeID,
            enApplicationStatus ApplicationStatus,
            DateTime LastStatusDate,
            decimal PaidFees,
            int CreatedByUserID)
        {
            this.ApplicationID = ApplicationID;
            this.ApplicantPersonID = ApplicantPersonID;
            this.ApplicationDate = ApplicationDate;
            this.ApplicationTypeID = ApplicationTypeID;
            this.ApplicationStatus = ApplicationStatus;
            this.LastStatusDate = LastStatusDate;
            this.PaidFees = PaidFees;
            this.CreatedByUserID = CreatedByUserID;

            mode = enMode.Update;
        }

        #endregion


        #region Add

        protected clsValidationResult _AddNewApplication()
        {
            clsValidationResult result = new clsValidationResult();

            // Validations Local application
            // if the applicant has a already non closed application on the same license Done..
            // if the aplicant has a valid date license from the same class Done...
            // if the aplicant age is less than the required age for this class Done...
            //
            ValidationBasedOnType();

            this.ApplicationID = ApplicationsData.AddNewApplication(
                this.ApplicantPersonID,
                this.ApplicationDate,
                (int)this.ApplicationTypeID,
                (byte)this.ApplicationStatus,
                this.LastStatusDate,
                this.PaidFees,
                this.CreatedByUserID
            );

            if (this.ApplicationID == -1)
            {
                result.AddError("Failed to add application.");
            }

            return result;
        }

        #endregion


        #region Update

        private clsValidationResult _UpdateApplication()
        {
            clsValidationResult result = new clsValidationResult();

            // Validations

            bool updated = ApplicationsData.UpdateApplication(
                this.ApplicationID,
                this.ApplicantPersonID,
                this.ApplicationDate,
                (int)this.ApplicationTypeID,
                (byte)this.ApplicationStatus,
                this.LastStatusDate,
                this.PaidFees,
                this.CreatedByUserID
            );

            if (!updated)
            {
                result.AddError("Failed to update application.");
            }

            return result;
        }


        public static clsValidationResult ChangeStatus(int applicationID, enApplicationStatus newStatus)
        {
            clsValidationResult result = new clsValidationResult();

            enApplicationStatus currentStatus = GetApplicationStatus(applicationID);

            if (currentStatus == 0) //making it safe more here :)
            {
                result.AddError($"The Application with ID= {applicationID} Doesn't Exist");
                return result;
            }
              

            result =ValidateUpdatingApplicationStatus(currentStatus,newStatus);
            if (!result.IsValid)
            {
                return result;
            }

            if (!ApplicationsData.UpdateApplicationStatus(applicationID, (byte)newStatus, DateTime.Now))
            {
                result.AddError("Failed To Update Stauts");
            }
            return result;
        }


        public static clsValidationResult ValidateUpdatingApplicationStatus(enApplicationStatus currentStatus, enApplicationStatus newStatus)
        {
            clsValidationResult result = new clsValidationResult();
            switch (currentStatus)
            {
                case enApplicationStatus.New:
                    if (newStatus == enApplicationStatus.New)
                    {
                        result.AddError("The application is already new.");
                    }
                    break;

                case enApplicationStatus.Cancelled:
                    if (newStatus == enApplicationStatus.Cancelled)
                    {
                        result.AddError("The application is already cancelled.");
                    }

                    if (newStatus == enApplicationStatus.Completed)
                    {
                        result.AddError("A cancelled application cannot be completed.");
                    }
                    break;

                case enApplicationStatus.Completed:
                    if (newStatus == enApplicationStatus.Completed)
                    {
                        result.AddError("The application is already completed.");
                    }

                    if (newStatus == enApplicationStatus.Cancelled)
                    {
                        result.AddError("A completed application cannot be cancelled.");
                    }
                    break;
            }
            return result;
        }

        #endregion


        #region Delete

        public static clsValidationResult DeleteApplicationByID(int id)
        {
            clsValidationResult result = new clsValidationResult();

            // Validations

            bool deleted = ApplicationsData.DeleteApplication(id);

            if (!deleted)
            {
                result.AddError("Failed to delete application.");
            }

            return result;
        }

        #endregion


        #region Get

        public static enApplicationStatus GetApplicationStatus(int applicationID)
        {
            
            return (enApplicationStatus)ApplicationsData.GetApplicationStatus(applicationID);
        }
        public static clsApplication? GetApplicationByID(int id)
        {
            int applicantPersonID = -1;
            int applicationTypeID = -1;
            byte applicationStatus = 0;
            int createdByUserID = -1;

            DateTime applicationDate = DateTime.MinValue;
            DateTime lastStatusDate = DateTime.MinValue;

            decimal paidFees = 0;

            if (ApplicationsData.GetApplicationInfoByID(
                id,
                ref applicantPersonID,
                ref applicationDate,
                ref applicationTypeID,
                ref applicationStatus,
                ref lastStatusDate,
                ref paidFees,
                ref createdByUserID))
            {
                return new clsApplication(
                    id,
                    applicantPersonID,
                    applicationDate,
                    (enApplicationType)applicationTypeID,
                    (enApplicationStatus)applicationStatus,
                    lastStatusDate,
                    paidFees,
                    createdByUserID
                );
            }

            return null;
        }


        public static DataTable GetAllApplications()
        {
            return ApplicationsData.GetAllApplications();
        }

        #endregion


        #region Checks

        public void ValidationBasedOnType()
        {
            // it will have a switch to switch between validations between each type
            switch (ApplicationTypeID)
            {
            }
        }

        #endregion


        #region Save

        public virtual clsValidationResult Save()
        {
            switch (this.mode)
            {
                case enMode.New:

                    return _AddNewApplication();

                case enMode.Update:

                    return _UpdateApplication();

                default:

                    clsValidationResult result = new clsValidationResult();
                    result.AddError("Invalid application mode.");

                    return result;
            }
        }

        #endregion
    }
}