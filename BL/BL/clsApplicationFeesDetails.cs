using DAL;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL
{
    public class clsApplicationFeesDetails
    {
        public int LocalDrivingLicenseApplicationID { get; set; }
        public int ApplicationID { get; set; }
        public enLicenseClass LicenseClassID { get; set; }
        public DateTime ApplicationDate { get; set; }
        public enApplicationType ApplicationTypeID { get; set; }
        public enApplicationStatus ApplicationStatus { get; set; }
        public DateTime LastStatusDate { get; set; }

        public decimal ApplicationFees { get; set; }
        public decimal AppointmentsFees { get; set; }
        public decimal RetakesFees { get; set; }
        public decimal LicenseIssueFees { get; set; }
        public decimal TotalPaidFees { get; set; }

        public int AppointmentsCount { get; set; }
        public int RetakesCount { get; set; }

        public static clsApplicationFeesDetails?
    GetFeesDetailsByLocalApplicationID(
        int localDrivingLicenseApplicationID)
        {
            int applicationID = -1;
            int licenseClassID = -1;
            DateTime applicationDate = DateTime.MinValue;
            int applicationTypeID = -1;
            int applicationStatus = -1;
            DateTime lastStatusDate = DateTime.MinValue;

            decimal applicationFees = 0;
            decimal appointmentsFees = 0;
            decimal retakesFees = 0;
            decimal licenseIssueFees = 0;
            decimal totalPaidFees = 0;

            int totalRetakesCount = 0;
            int totalAppointmentsCount = 0;

            if (!ApplicationFeesDetailsData.GetFeesDetailsByLocalApplicationID(
                localDrivingLicenseApplicationID,
                ref applicationID,
                ref licenseClassID,
                ref applicationDate,
                ref applicationTypeID,
                ref applicationStatus,
                ref lastStatusDate,
                ref applicationFees,
                ref appointmentsFees,
                ref retakesFees,
                ref licenseIssueFees,
                ref totalPaidFees,
                ref totalRetakesCount,
                ref totalAppointmentsCount))
            {
                return null;
            }

            return new clsApplicationFeesDetails
            {
                LocalDrivingLicenseApplicationID = localDrivingLicenseApplicationID,
                ApplicationID = applicationID,
                LicenseClassID = (enLicenseClass)licenseClassID,
                ApplicationDate = applicationDate,
                ApplicationTypeID = (enApplicationType)applicationTypeID,
                ApplicationStatus = (enApplicationStatus)applicationStatus,
                LastStatusDate = lastStatusDate,

                ApplicationFees = applicationFees,
                AppointmentsFees = appointmentsFees,
                RetakesFees = retakesFees,
                LicenseIssueFees = licenseIssueFees,
                TotalPaidFees = totalPaidFees,

                RetakesCount = totalRetakesCount,
                AppointmentsCount = totalAppointmentsCount
            };
        }


    }    
    }
