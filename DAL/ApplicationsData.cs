using Microsoft.Data.SqlClient;
using System.Data;

namespace DAL
{
    public static class ApplicationsData
    {
        #region Get

        public static bool GetApplicationInfoByID(
            int applicationID,
            ref int ApplicantPersonID,
            ref DateTime ApplicationDate,
            ref int ApplicationTypeID,
            ref byte ApplicationStatus,
            ref DateTime LastStatusDate,
            ref decimal PaidFees,
            ref int CreatedByUserID)
        {
            bool isFound = false;

            var (connection, command) =
                clsDataAcessSettings.CreateCommand(
                    "SELECT * FROM Applications WHERE ApplicationID = @ApplicationID");

            command.Parameters.AddWithValue("@ApplicationID", applicationID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;

                    ApplicantPersonID =
                        Convert.ToInt32(reader["ApplicantPersonID"]);

                    ApplicationDate =
                        (DateTime)reader["ApplicationDate"];

                    ApplicationTypeID =
                        Convert.ToInt32(reader["ApplicationTypeID"]);

                    ApplicationStatus =
                        Convert.ToByte(reader["ApplicationStatus"]);

                    LastStatusDate =
                        (DateTime)reader["LastStatusDate"];

                    PaidFees =
                        Convert.ToDecimal(reader["PaidFees"]);

                    CreatedByUserID =
                        Convert.ToInt32(reader["CreatedByUserID"]);
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("Error retrieving application info by ID.", ex);
                throw new Exception("Error retrieving application info by ID.", ex);
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }

        #endregion


        #region Add

        public static int AddNewApplication(
            int ApplicantPersonID,
            DateTime ApplicationDate,
            int ApplicationTypeID,
            byte ApplicationStatus,
            DateTime LastStatusDate,
            decimal PaidFees,
            int CreatedByUserID)
        {
            int newApplicationID = -1;

            var (connection, command) =
                clsDataAcessSettings.CreateCommand(@"
                    INSERT INTO Applications
                    (
                        ApplicantPersonID,
                        ApplicationDate,
                        ApplicationTypeID,
                        ApplicationStatus,
                        LastStatusDate,
                        PaidFees,
                        CreatedByUserID
                    )
                    VALUES
                    (
                        @ApplicantPersonID,
                        @ApplicationDate,
                        @ApplicationTypeID,
                        @ApplicationStatus,
                        @LastStatusDate,
                        @PaidFees,
                        @CreatedByUserID
                    );

                    SELECT SCOPE_IDENTITY();
                ");

            command.Parameters.AddWithValue(
                "@ApplicantPersonID", ApplicantPersonID);

            command.Parameters.AddWithValue(
                "@ApplicationDate", ApplicationDate);

            command.Parameters.AddWithValue(
                "@ApplicationTypeID", ApplicationTypeID);

            command.Parameters.AddWithValue(
                "@ApplicationStatus", ApplicationStatus);

            command.Parameters.AddWithValue(
                "@LastStatusDate", LastStatusDate);

            command.Parameters.AddWithValue(
                "@PaidFees", PaidFees);

            command.Parameters.AddWithValue(
                "@CreatedByUserID", CreatedByUserID);

            try
            {
                connection.Open();

                newApplicationID =
                    Convert.ToInt32(command.ExecuteScalar());
            }
            catch (Exception ex)
            {
                Logger.LogError("Error adding new application.", ex);
                throw new Exception("Error adding new application.", ex);
            }
            finally
            {
                connection.Close();
            }

            return newApplicationID;
        }

        #endregion


        #region Update

        public static bool UpdateApplication(
            int ApplicationID,
            int ApplicantPersonID,
            DateTime ApplicationDate,
            int ApplicationTypeID,
            byte ApplicationStatus,
            DateTime LastStatusDate,
            decimal PaidFees,
            int CreatedByUserID)
        {
            bool updated = false;

            var (connection, command) =
                clsDataAcessSettings.CreateCommand(@"
                    UPDATE Applications SET

                        ApplicantPersonID = @ApplicantPersonID,
                        ApplicationDate = @ApplicationDate,
                        ApplicationTypeID = @ApplicationTypeID,
                        ApplicationStatus = @ApplicationStatus,
                        LastStatusDate = @LastStatusDate,
                        PaidFees = @PaidFees,
                        CreatedByUserID = @CreatedByUserID

                    WHERE ApplicationID = @ApplicationID;
                ");

            command.Parameters.AddWithValue(
                "@ApplicationID", ApplicationID);

            command.Parameters.AddWithValue(
                "@ApplicantPersonID", ApplicantPersonID);

            command.Parameters.AddWithValue(
                "@ApplicationDate", ApplicationDate);

            command.Parameters.AddWithValue(
                "@ApplicationTypeID", ApplicationTypeID);

            command.Parameters.AddWithValue(
                "@ApplicationStatus", ApplicationStatus);

            command.Parameters.AddWithValue(
                "@LastStatusDate", LastStatusDate);

            command.Parameters.AddWithValue(
                "@PaidFees", PaidFees);

            command.Parameters.AddWithValue(
                "@CreatedByUserID", CreatedByUserID);

            try
            {
                connection.Open();

                updated = command.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                
                Logger.LogError("Error updating application.", ex);
                throw new Exception("Error updating application.", ex);
            }
            finally
            {
                connection.Close();
            }

            return updated;
        }

        public static bool UpdateApplicationStatus(int ApplicationID, byte ApplicationStatus, DateTime LastStatusDate)
        {
            bool updated = false;

            var (connection, command) =
                clsDataAcessSettings.CreateCommand(@"UPDATE Applications
            SET ApplicationStatus = @ApplicationStatus,
                LastStatusDate = @LastStatusDate
            WHERE ApplicationID = @ApplicationID;");

            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            command.Parameters.AddWithValue("@ApplicationStatus", ApplicationStatus);
            command.Parameters.AddWithValue("@LastStatusDate", LastStatusDate);

            try
            {
                connection.Open();
                updated = command.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                
                Logger.LogError("Error updating application status.", ex);
                throw new Exception("Error updating application status.", ex);
            }
            finally
            {
                connection.Close();
            }

            return updated;
        }
        #endregion



        #region Delete

        public static bool DeleteApplication(int applicationID)
        {
            bool isDeleted = false;

            var (connection, command) =
                clsDataAcessSettings.CreateCommand(
                    "DELETE FROM Applications WHERE ApplicationID = @ApplicationID");

            command.Parameters.AddWithValue(
                "@ApplicationID", applicationID);

            try
            {
                connection.Open();

                isDeleted = command.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                Logger.LogError("Error deleting application.", ex);
                throw new Exception("Error deleting application.", ex);
            }
            finally
            {
                connection.Close();
            }

            return isDeleted;
        }

        #endregion


        #region Getters


        public static byte GetApplicationStatus(int ApplicationID)
        {
            byte applicationStatus = 0;

            var (connection, command) =clsDataAcessSettings.CreateCommand("SELECT ApplicationStatus FROM Applications WHERE ApplicationID = @ApplicationID");

            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null)
                    applicationStatus = Convert.ToByte(result);
            }
            catch (Exception ex)
            {
                Logger.LogError("Error retrieving application status.", ex);
                throw new Exception("Error retrieving application status.", ex);
            }
            finally
            {
                connection.Close();
            }

            return applicationStatus;
        }

        public static DataTable GetAllApplications()
        {
            DataTable dtApplications = new DataTable();

            var (connection, command) =
                clsDataAcessSettings.CreateCommand(
                    "SELECT * FROM Applications");

            try
            {
                connection.Open();

                var data = command.ExecuteReader();

                if (data.HasRows)
                {
                    dtApplications.Load(data);
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("Error retrieving all applications.", ex);
                throw new Exception("Error retrieving all applications.", ex);
            }
            finally
            {
                connection.Close();
            }

            return dtApplications;
        }

        #endregion
    }
}