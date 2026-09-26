using DAL;
using System.ComponentModel;
using System.Data;

namespace BL
{
    public enum enApplicationType
    {
        [Description("New Local Driving License")]
        NewLocalDrivingLicenseService = 1,

        [Description("Renew Driving License")]
        RenewDrivingLicenseService = 2,

        [Description("Replacement For Lost Driving License")]
        ReplacementForLostDrivingLicense = 3,

        [Description("Replacement For Damaged Driving License")]
        ReplacementForDamagedDrivingLicense = 4,

        [Description("Release Detained Driving License")]
        ReleaseDetainedDrivingLicense = 5,

        [Description("New International License")]
        NewInternationalLicense = 6,

        [Description("Retake Test")]
        RetakeTest = 7
    }
    public class clsApplicationType
    {
        public int ID;
        public string Title;
        public decimal Fees;
        public enMode mode;

        private clsApplicationType(int ID, string Title, decimal Fees)
        {
            this.ID = ID;
            this.Title = Title;
            this.Fees = Fees;
        }
        public clsApplicationType(string Title, decimal Fees)
        {
            this.Title = Title;
            this.Fees = Fees;
        }

        private clsValidationResult UpdateApplicationType()
        {
            var result = new clsValidationResult();
            if (Fees < 5)
            {
                result.AddError("You Can't set fees Less Than 5$");
                return result;
            }
            if (DoesApplicationTypeTitleExists(Title, ID))
            {
                result.AddError("This Name Already Exists..");
                return result;
            }
            if (!DAL.ApplicationsTypesData.UpdateApplicationTypeById(ID, Title, Fees))
            {
                result.AddError("Problem With saving to DB..");
            }
            return result;
        }

        public static clsApplicationType GetApplicationTypeByID(int ID)
        {
            string title = "";
            decimal fees = 0;
            if(ApplicationsTypesData.GetApplicationTypeInfoByID(ID,ref title,ref fees))
            {
                return new clsApplicationType(ID,title, fees);
            }
            return null;

        }

        public static decimal GetApplicationTypeFeesByApplicationType(enApplicationType ApplicationType)
        { //this uses enum that assures the id crocctness
            decimal fees = 0;
            ApplicationsTypesData.GetApplicationFeesByID((int)ApplicationType, ref fees);
            return fees;

        }

        public static bool DoesApplicationTypeTitleExists(string applicationTitle, int applicationTypeID = -1)
        {

            return DAL.ApplicationsTypesData.DoesApplicationTypeNameExist(applicationTitle, applicationTypeID);

        }

        public static DataTable GetAllApplicationTypes()
        {
            return ApplicationsTypesData.GetAllApplicationsType();
        }

        public clsValidationResult Save()
        {
            switch (mode)
            {
                case enMode.Update:
                    return UpdateApplicationType();

                case enMode.New:
                    return new clsValidationResult();

                default:
                    var result = new clsValidationResult();
                    result.AddError("Problem with saving");
                    return result;
            }

        }
    }
}
