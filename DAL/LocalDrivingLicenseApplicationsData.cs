using Microsoft.Data.SqlClient;
using System.Data;

namespace DAL
{
    public class LocalDrivingLicenseApplicationsData
    {
        public static int AddNewLocalDrivingLicenseApplication(
            int ApplicationID,
            int LicenseClassID)
        {
            int LocalDrivingLicenseApplicationID = -1;

            var (connection, command) =
                clsDataAcessSettings.CreateCommand(@"
                    INSERT INTO LocalDrivingLicenseApplications
                    (ApplicationID, LicenseClassID)
                    VALUES
                    (@ApplicationID, @LicenseClassID);

                    SELECT SCOPE_IDENTITY();");

            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                    LocalDrivingLicenseApplicationID =
                        Convert.ToInt32(result);
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error adding local driving license application for application ID ({ApplicationID}) and license class ID ({LicenseClassID}).", ex);
                throw;
            }
            finally
            {
                connection.Dispose();
                command.Dispose();
            }

            return LocalDrivingLicenseApplicationID;
        }


        public static bool GetLocalDrivingLicenseApplicationInfoByID(
            int LocalDrivingLicenseApplicationID,
            ref int ApplicationID,
            ref int LicenseClassID)
        {
            bool found = false;

            var (connection, command) =
                clsDataAcessSettings.CreateCommand(@"
                    SELECT *
                    FROM LocalDrivingLicenseApplications
                    WHERE LocalDrivingLicenseApplicationID =
                        @LocalDrivingLicenseApplicationID");

            command.Parameters.AddWithValue(
                "@LocalDrivingLicenseApplicationID",
                LocalDrivingLicenseApplicationID);

            try
            {
                connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        found = true;

                        ApplicationID =
                            Convert.ToInt32(reader["ApplicationID"]);

                        LicenseClassID =
                            Convert.ToInt32(reader["LicenseClassID"]);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error retrieving local driving license application info by ID ({LocalDrivingLicenseApplicationID}).", ex);
                throw;
            }
            finally
            {
                connection.Dispose();
                command.Dispose();
            }

            return found;
        }


        public static bool GetLocalDrivingLicenseApplicationInfoByID(
            int localDrivingLicenseApplicationID,
            ref int applicationID,
            ref int applicantPersonID,
            ref DateTime applicationDate,
            ref int applicationTypeID,
            ref byte applicationStatus,
            ref DateTime lastStatusDate,
            ref decimal paidFees,
            ref int createdByUserID,
            ref int licenseClassID)
        {
            bool found = false;

            var (connection, command) =
                clsDataAcessSettings.CreateCommand(@"
                    SELECT
                        LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID,
                        LocalDrivingLicenseApplications.ApplicationID,
                        LocalDrivingLicenseApplications.LicenseClassID,
                        Applications.ApplicantPersonID,
                        Applications.ApplicationDate,
                        Applications.ApplicationTypeID,
                        Applications.ApplicationStatus,
                        Applications.LastStatusDate,
                        Applications.PaidFees,
                        Applications.CreatedByUserID
                    FROM LocalDrivingLicenseApplications
                    INNER JOIN Applications
                        ON Applications.ApplicationID =
                           LocalDrivingLicenseApplications.ApplicationID
                    WHERE LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID =
                          @LocalDrivingLicenseApplicationID");

            command.Parameters.AddWithValue(
                "@LocalDrivingLicenseApplicationID",
                localDrivingLicenseApplicationID);

            try
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        found = true;

                        applicationID =
                            (int)reader["ApplicationID"];

                        licenseClassID =
                            (int)reader["LicenseClassID"];

                        applicantPersonID =
                            (int)reader["ApplicantPersonID"];

                        applicationDate =
                            (DateTime)reader["ApplicationDate"];

                        applicationTypeID =
                            (int)reader["ApplicationTypeID"];

                        applicationStatus =
                            (byte)reader["ApplicationStatus"];

                        lastStatusDate =
                            (DateTime)reader["LastStatusDate"];

                        paidFees =
                            (decimal)reader["PaidFees"];

                        createdByUserID =
                            (int)reader["CreatedByUserID"];
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error retrieving full local driving license application info by ID ({localDrivingLicenseApplicationID}).", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return found;
        }


        public static bool UpdateLocalDrivingLicenseApplication(
            int LocalDrivingLicenseApplicationID,
            int ApplicationID,
            int LicenseClassID)
        {
            int rowsAffected = 0;

            var (connection, command) =
                clsDataAcessSettings.CreateCommand(@"
                    UPDATE LocalDrivingLicenseApplications
                    SET
                        ApplicationID = @ApplicationID,
                        LicenseClassID = @LicenseClassID
                    WHERE LocalDrivingLicenseApplicationID =
                        @LocalDrivingLicenseApplicationID");

            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);

            command.Parameters.AddWithValue(
                "@LocalDrivingLicenseApplicationID",
                LocalDrivingLicenseApplicationID);

            try
            {
                connection.Open();

                rowsAffected = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error updating local driving license application ID ({LocalDrivingLicenseApplicationID}).", ex);
                throw;
            }
            finally
            {
                connection.Dispose();
                command.Dispose();
            }

            return rowsAffected > 0;
        }


        public static bool DeleteLocalDrivingLicenseApplication(int LocalDrivingLicenseApplicationID)
        {
            int rowsAffected = 0;

            var (connection, command) =
                clsDataAcessSettings.CreateCommand(@"
                    DELETE FROM LocalDrivingLicenseApplications
                    WHERE LocalDrivingLicenseApplicationID =
                        @LocalDrivingLicenseApplicationID");

            command.Parameters.AddWithValue(
                "@LocalDrivingLicenseApplicationID",
                LocalDrivingLicenseApplicationID);

            try
            {
                connection.Open();

                rowsAffected = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error deleting local driving license application ID ({LocalDrivingLicenseApplicationID}).", ex);
                throw;
            }
            finally
            {
                connection.Dispose();
                command.Dispose();
            }

            return rowsAffected > 0;
        }


        public static bool DoesHaveTestAppointment(int localDrivingLicenseApplicationID)
        {
            var (connection, command) =
                clsDataAcessSettings.CreateCommand(
                    "SELECT * FROM LocalDrivingLicenseApplications " +
                    "INNER JOIN TestAppointments ON " +
                    "TestAppointments.LocalDrivingLicenseApplicationID = " +
                    "LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID " +
                    "WHERE LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = " +
                    "@LocalDrivingLicenseApplicationID");

            command.Parameters.AddWithValue(
                "@LocalDrivingLicenseApplicationID",
                localDrivingLicenseApplicationID);

            try
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    return reader.HasRows;
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error checking if local driving license application ID ({localDrivingLicenseApplicationID}) has a test appointment.", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }
        }



        public static bool DoesPersonHaveNonClosedLocalApplicationOnSameLicenseClass(
            int personID,
            int licenseClassID,
            ref int ActiveLocalApplicationID,
            ref int ActiveMainApplicationID)
        {
            bool found = false;

            var (connection, command) =
                clsDataAcessSettings.CreateCommand(@"
                    SELECT
                        LocalDrivingLicenseApplicationID,
                        Applications.ApplicationID
                    FROM LocalDrivingLicenseApplications
                    INNER JOIN Applications
                        ON LocalDrivingLicenseApplications.ApplicationID =
                           Applications.ApplicationID
                    WHERE LicenseClassID = @LicenseClassID
                    AND ApplicantPersonID = @PersonID
                    AND Applications.ApplicationStatus = 1");

            command.Parameters.AddWithValue(
                "@LicenseClassID",
                licenseClassID);

            command.Parameters.AddWithValue(
                "@PersonID",
                personID);

            try
            {
                connection.Open();

                var reader = command.ExecuteReader();

                if (reader.Read())
                {
                    found = true;

                    ActiveLocalApplicationID =
                        (int)reader["LocalDrivingLicenseApplicationID"];

                    ActiveMainApplicationID =
                        (int)reader["ApplicationID"];
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error checking non-closed local application for person ID ({personID}) and license class ID ({licenseClassID}).", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return found;
        }


        public static bool GetPassedTestsPerLocalApplicationByID(
            int LocalDrivingLicenseApplicationID,
            ref int passedTests)
        {
            bool found = false;

            var (connection, command) =
                clsDataAcessSettings.CreateCommand(@"
                    SELECT COUNT(Tests.TestID) AS PassedTests
                    FROM LocalDrivingLicenseApplications
                    LEFT JOIN TestAppointments
                        ON TestAppointments.LocalDrivingLicenseApplicationID =
                           LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID
                    LEFT JOIN Tests
                        ON Tests.TestAppointmentID =
                           TestAppointments.TestAppointmentID
                        AND Tests.TestResult = 1
                    WHERE LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID =
                          @LocalDrivingLicenseApplicationID
                    GROUP BY LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID");

            command.Parameters.AddWithValue(
                "@LocalDrivingLicenseApplicationID",
                LocalDrivingLicenseApplicationID);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null)
                {
                    passedTests = Convert.ToInt32(result);
                    found = true;
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error retrieving passed tests count for local driving license application ID ({LocalDrivingLicenseApplicationID}).", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return found;
        }

        public static bool GetApplicationIDByLocalApplicationID(int localDrivingLicenseApplicationID, ref int applicationID)
        {
            var (connection, command) =
                clsDataAcessSettings.CreateCommand(@"SELECT ApplicationID FROM LocalDrivingLicenseApplications  WHERE LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID");

            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", localDrivingLicenseApplicationID);

            try
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        applicationID = (int)reader["ApplicationID"];
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error retrieving application ID by local application ID ({localDrivingLicenseApplicationID}).", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return false;
        }
        public static bool GetLocalApplicationIDByApplicationID(int ApplicationID, ref int LocalapplicationID)
        {
            var (connection, command) = clsDataAcessSettings.CreateCommand(@"
            SELECT LocalDrivingLicenseApplicationID
            FROM Applications
            INNER JOIN LocalDrivingLicenseApplications
                ON Applications.ApplicationID =
                   LocalDrivingLicenseApplications.ApplicationID
            WHERE Applications.ApplicationID = @ApplicationID");

            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null)
                {
                    LocalapplicationID = Convert.ToInt32(result);
                    return true;
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error retrieving local application ID by application ID ({ApplicationID}).", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return false;
        }

        public static int GetApplicantPersonIDByLocalDrivingLicenseAppID(int localDrivingLicenseAppID)
        {
            var (connection, command) = clsDataAcessSettings.CreateCommand(@"
            SELECT Applications.ApplicantPersonID
            FROM LocalDrivingLicenseApplications
            INNER JOIN Applications
                ON Applications.ApplicationID =
                   LocalDrivingLicenseApplications.ApplicationID
            WHERE LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID");

            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", localDrivingLicenseAppID);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                    return Convert.ToInt32(result);
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error retrieving applicant person ID by local driving license application ID ({localDrivingLicenseAppID}).", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return -1;
        }


        public static DataTable GetAllLocalDrivingLicenseApplications()
        {
            DataTable dt = new DataTable();

            var (connection, command) =
                clsDataAcessSettings.CreateCommand(
                    @"SELECT * FROM [vw_LocalDrivingLicenseApplications]");

            try
            {
                connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    dt.Load(reader);
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("Error retrieving all local driving license applications.", ex);
                throw;
            }
            finally
            {
                connection.Dispose();
                command.Dispose();
            }

            return dt;
        }
    }
}