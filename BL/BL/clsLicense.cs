using DAL;

namespace BL
{
    using System.ComponentModel;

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
        public int LicenseClassID { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public string? Notes { get; set; }
        public decimal PaidFees { get; set; }
        public bool IsActive { get; set; }
        public enIssueReason IssueReason { get; set; }
        public int CreatedByUserID { get; set; }

        public clsLicense()
        {
            LicenseID = ApplicationID = DriverID = LicenseClassID = CreatedByUserID = -1;
            IssueDate = ExpirationDate = default;
            Notes = null;
            PaidFees = 0;
            IsActive = false;
            IssueReason = enIssueReason.FirstTime;
        }

        public clsLicense(
            int applicationID,
            int driverID,
            int licenseClassID,
            DateTime issueDate,
            DateTime expirationDate,
            string? notes,
            decimal paidFees,
            bool isActive,
            enIssueReason issueReason)
        {
            ApplicationID = applicationID;
            DriverID = driverID;
            LicenseClassID = licenseClassID;
            IssueDate = issueDate;
            ExpirationDate = expirationDate;
            Notes = notes;
            PaidFees = paidFees;
            IsActive = isActive;
            IssueReason = issueReason;
        }

        private clsLicense(
            int licenseID,
            int applicationID,
            int driverID,
            int licenseClassID,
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
    }
}