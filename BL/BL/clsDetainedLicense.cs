using DAL;
using System.Data;

namespace BL
{
    public class clsDetainedLicense
    {
        public int DetaindID { get; private set; }
        public int LicenseID { get; private set; }
        public DateTime DetainDate { get; private set; }
        public decimal FineFees { get; private set; }
        public int CreatedByUserID { get; private set; }
        public bool IsRealsed { get; private set; }
        public DateTime? ReleaseDate { get; private set; }
        public int? RealsedByUserID { get; private set; }
        public int? ReleaseApplicationID { get; private set; }

        public enMode mode;


        public clsDetainedLicense(

            int licenseID,
            decimal fineFees,
            int createdByUserID)
        {
            LicenseID = licenseID;
            DetainDate = DateTime.Now;
            FineFees = fineFees;
            CreatedByUserID = createdByUserID;
            IsRealsed = false;
            ReleaseDate = null;
            RealsedByUserID = null;
            ReleaseApplicationID = null;
            mode = enMode.New;
        }


        private clsDetainedLicense(
            int detaindID,
            int licenseID,
            DateTime detainDate,
            decimal fineFees,
            int createdByUserID,
            bool isRealsed,
            DateTime? releaseDate,
            int? realsedByUserID,
            int? releaseApplicationID)
        {
            DetaindID = detaindID;
            LicenseID = licenseID;
            DetainDate = detainDate;
            FineFees = fineFees;
            CreatedByUserID = createdByUserID;
            IsRealsed = isRealsed;
            ReleaseDate = releaseDate;
            RealsedByUserID = realsedByUserID;
            ReleaseApplicationID = releaseApplicationID;
            mode = enMode.Update;

        }


        public static clsDetainedLicense GetActiveDetainedLicenseByLicenseID(int licenseId)
        {
            int DetainID = 0, createdByUserID = 0;
            DateTime detainDate = DateTime.MinValue;
            decimal fineFees = 0;
            bool isReleased = false;
            DateTime? releaseDate = null;
            int? releasedByUserID = null, releaseApplicationID = null;

            bool isFound = DetainedLicensesData.GetDetainedLicenseByLicenseID(
                licenseId,
                ref DetainID,
                ref detainDate,
                ref fineFees,
                ref createdByUserID,
                ref isReleased,
                ref releaseDate,
                ref releasedByUserID,
                ref releaseApplicationID);

            if (!isFound)
                return null;

            return new clsDetainedLicense(
                DetainID,
                licenseId,
                detainDate,
                fineFees,
                createdByUserID,
                isReleased,
                releaseDate,
                releasedByUserID,
                releaseApplicationID);
        }

        public static bool IsLicenseDetainedByLicenseID(int LicenseID)
        {
            return DetainedLicensesData.IsLicenseDetained(LicenseID);
        }

        #region Add

        private clsValidationResult _AddDetainedLicense()
        {
            var result = new clsValidationResult();

            if (DetainedLicensesData.IsLicenseDetained(LicenseID))
            {
                result.AddError("License Is Already Detained");
                return result;
            }


            DetaindID = DetainedLicensesData.AddDetainedLicense(
                LicenseID,
                FineFees,
                CreatedByUserID);

            if (DetaindID == -1)
                result.AddError("Failed to detain the license.");

            return result;
        }

        #endregion

        #region Delete

        public static clsValidationResult DeleteDetainedLicenseByID(int detainID)
        {
            var result = new clsValidationResult();

            if (!DetainedLicensesData.DeleteDetainedLicense(detainID))
                result.AddError("Failed to delete the detention record.");

            return result;
        }

        #endregion

        #region Release

        public static clsValidationResult ReleaseDetain(int LicenseID, int releasedByUserID)
        {
            var result = new clsValidationResult();
            if (!DetainedLicensesData.IsLicenseDetained(LicenseID))
            {
                result.AddError("License Is Not Detained");
                return result;
            }
            var License = clsLicense.GetLicenseByLicenseID(LicenseID);
            var releaseApplication = new clsApplication(License.Driver.PersonID, DateTime.Now, enApplicationType.ReleaseDetainedDrivingLicense, clsApplicationType.GetApplicationTypeFeesByApplicationType(enApplicationType.ReleaseDetainedDrivingLicense), releasedByUserID);
            var applicationResult = releaseApplication.Save();


            if (!applicationResult.IsValid)
            {
                return applicationResult;
            }


            if (!DetainedLicensesData.ReleaseDetainByLicenseID(
                LicenseID,
                releaseApplication.ApplicationDate,
                releasedByUserID,
                releaseApplication.ApplicationID))
            {
                result.AddError("Failed to release the detained license.");
                return result;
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
                    return _AddDetainedLicense();

                case enMode.Update:
                    return new clsValidationResult();

                default:
                    return new clsValidationResult
                    {
                        Errors = new List<string> { "Invalid mode." }
                    };
            }
        }

        #endregion

        public static DataTable GetAllDetainedLicense()
        {
            return DetainedLicensesData.GetAllDetainedLicense();
        }
    }
}