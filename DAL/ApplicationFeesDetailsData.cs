using Microsoft.Data.SqlClient;

namespace DAL
{
    public class ApplicationFeesDetailsData
    {
        public static bool GetFeesDetailsByLocalApplicationID(
    int localDrivingLicenseApplicationID,
    ref int applicationID,
    ref int licenseClassID,
    ref DateTime applicationDate,
    ref int applicationTypeID,
    ref int applicationStatus,
    ref DateTime lastStatusDate,
    ref decimal applicationFees,
    ref decimal appointmentsFees,
    ref decimal retakesFees,
    ref decimal licenseIssueFees,
    ref decimal totalPaidFees,
    ref int totalRetakesCount,
    ref int totalAppointmentsCount)
        {
            var (connection, command) =
                clsDataAcessSettings.CreateCommand(@"
            SELECT
                LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID,
                Applications.ApplicationID,
                LocalDrivingLicenseApplications.LicenseClassID,
                Applications.ApplicationDate,
                Applications.ApplicationTypeID,
                Applications.ApplicationStatus,
                Applications.LastStatusDate,

                'Application Fees' = Applications.PaidFees,
                'Appointments Fees' = SUM(TestAppointments.PaidFees),

                'Retakes Fees' = ISNULL(SUM(RetakeApplications.PaidFees),0),

                'License Issue Fees' = ISNULL(Licenses.PaidFees,0),

                'Total Paid Fees' = SUM(
                    TestAppointments.PaidFees
                    + CASE
                        WHEN TestAppointments.RetakeTestApplicationID IS NOT NULL
                        THEN RetakeApplications.PaidFees
                        ELSE 0
                      END
                ) + Applications.PaidFees + ISNULL(Licenses.PaidFees,0),

                'Total Retakes Count' = COUNT(RetakeTestApplicationID),

                'Total Appointments Count' = COUNT(TestAppointmentID)

            FROM LocalDrivingLicenseApplications

            JOIN Applications
                ON Applications.ApplicationID =
                   LocalDrivingLicenseApplications.ApplicationID

            JOIN TestAppointments
                ON TestAppointments.LocalDrivingLicenseApplicationID =
                   LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID

            LEFT JOIN Applications AS RetakeApplications
                ON RetakeApplications.ApplicationID =
                   TestAppointments.RetakeTestApplicationID

            LEFT JOIN Licenses
                ON Licenses.ApplicationID =
                   Applications.ApplicationID

            WHERE LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID =
                  @LocalDrivingLicenseApplicationID

            GROUP BY
                LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID,
                Applications.ApplicationID,
                LocalDrivingLicenseApplications.LicenseClassID,
                Applications.ApplicationDate,
                Applications.ApplicationTypeID,
                Applications.ApplicationStatus,
                Applications.LastStatusDate,
                Applications.PaidFees,
                Licenses.PaidFees");

            command.Parameters.AddWithValue(
                "@LocalDrivingLicenseApplicationID",
                localDrivingLicenseApplicationID);

            try
            {
                connection.Open();

                using SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    applicationID = (int)reader["ApplicationID"];
                    licenseClassID = (int)reader["LicenseClassID"];
                    applicationDate = (DateTime)reader["ApplicationDate"];
                    applicationTypeID = (int)reader["ApplicationTypeID"];
                    applicationStatus = Convert.ToInt32(reader["ApplicationStatus"]);
                    lastStatusDate = (DateTime)reader["LastStatusDate"];

                    applicationFees = (decimal)reader["Application Fees"];
                    appointmentsFees = (decimal)reader["Appointments Fees"];
                    retakesFees = (decimal)reader["Retakes Fees"];
                    licenseIssueFees = (decimal)reader["License Issue Fees"];
                    totalPaidFees = (decimal)reader["Total Paid Fees"];

                    totalRetakesCount = (int)reader["Total Retakes Count"];
                    totalAppointmentsCount = (int)reader["Total Appointments Count"];

                    return true;
                }
            }
            catch(Exception ex)
            {
                Logger.LogError("Error retrieving fees details by local application ID.", ex);
                throw new Exception("Error retrieving fees details by local application ID.", ex);
            }
            finally
            {
                connection.Close();
            }

            return false;
        }
    }
}
