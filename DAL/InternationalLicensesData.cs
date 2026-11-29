using Microsoft.Data.SqlClient;
using System.Data;

namespace DAL
{
    public static class InternationalLicensesData

    {
        #region Add

        public static int AddInternationalLicense(
            int ApplicationID,
            int DriverID,
            int IssuedUsingLocalLicenseID,
            DateTime IssueDate,
            DateTime ExpirationDate,
            bool IsActive,
            int CreatedByUserID)
        {
            int InternationalLicenseID = -1;

            var (connection, command) = clsDataAcessSettings.CreateCommand(@"
        INSERT INTO InternationalLicenses
        (
            ApplicationID,
            DriverID,
            IssuedUsingLocalLicenseID,
            IssueDate,
            ExpirationDate,
            IsActive,
            CreatedByUserID
        )
        VALUES
        (
            @ApplicationID,
            @DriverID,
            @IssuedUsingLocalLicenseID,
            @IssueDate,
            @ExpirationDate,
            @IsActive,
            @CreatedByUserID
        );

        SELECT SCOPE_IDENTITY();");

            try
            {
                command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
                command.Parameters.AddWithValue("@DriverID", DriverID);
                command.Parameters.AddWithValue("@IssuedUsingLocalLicenseID", IssuedUsingLocalLicenseID);
                command.Parameters.AddWithValue("@IssueDate", IssueDate);
                command.Parameters.AddWithValue("@ExpirationDate", ExpirationDate);
                command.Parameters.AddWithValue("@IsActive", IsActive);
                command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

                connection.Open();

                var result = command.ExecuteScalar();

                if (result != null)
                    InternationalLicenseID = Convert.ToInt32(result);
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error adding international license for application ID ({ApplicationID}) and driver ID ({DriverID}).", ex);
                throw;
            }
            finally
            {
                connection.Close();
                connection.Dispose();
                command.Dispose();
            }

            return InternationalLicenseID;
        }

        #endregion

        #region Update

        public static bool UpdateInternationalLicense(
            int InternationalLicenseID,
            int ApplicationID,
            int DriverID,
            int IssuedUsingLocalLicenseID,
            DateTime IssueDate,
            DateTime ExpirationDate,
            bool IsActive,
            int CreatedByUserID)
        {
            bool isUpdated = false;

            var (connection, command) = clsDataAcessSettings.CreateCommand(@"
        UPDATE InternationalLicenses
        SET
            ApplicationID = @ApplicationID,
            DriverID = @DriverID,
            IssuedUsingLocalLicenseID = @IssuedUsingLocalLicenseID,
            IssueDate = @IssueDate,
            ExpirationDate = @ExpirationDate,
            IsActive = @IsActive,
            CreatedByUserID = @CreatedByUserID
        WHERE InternationalLicenseID = @InternationalLicenseID");

            try
            {
                command.Parameters.AddWithValue("@InternationalLicenseID", InternationalLicenseID);
                command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
                command.Parameters.AddWithValue("@DriverID", DriverID);
                command.Parameters.AddWithValue("@IssuedUsingLocalLicenseID", IssuedUsingLocalLicenseID);
                command.Parameters.AddWithValue("@IssueDate", IssueDate);
                command.Parameters.AddWithValue("@ExpirationDate", ExpirationDate);
                command.Parameters.AddWithValue("@IsActive", IsActive);
                command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

                connection.Open();

                isUpdated = command.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error updating international license ID ({InternationalLicenseID}).", ex);
                throw;
            }
            finally
            {
                connection.Close();
                connection.Dispose();
                command.Dispose();
            }

            return isUpdated;
        }

        #endregion

        #region Delete

        public static bool DeleteInternationalLicense(int InternationalLicenseID)
        {
            bool isDeleted = false;

            var (connection, command) = clsDataAcessSettings.CreateCommand(@"
        DELETE FROM InternationalLicenses
        WHERE InternationalLicenseID = @InternationalLicenseID");

            try
            {
                command.Parameters.AddWithValue("@InternationalLicenseID", InternationalLicenseID);

                connection.Open();

                isDeleted = command.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error deleting international license ID ({InternationalLicenseID}).", ex);
                throw;
            }
            finally
            {
                connection.Close();
                connection.Dispose();
                command.Dispose();
            }

            return isDeleted;
        }

        #endregion

        #region Get By ID

        public static bool GetInternationalLicenseByID(
            int InternationalLicenseID,
            ref int ApplicationID,
            ref int DriverID,
            ref int IssuedUsingLocalLicenseID,
            ref DateTime IssueDate,
            ref DateTime ExpirationDate,
            ref bool IsActive,
            ref int CreatedByUserID)
        {
            bool isFound = false;

            var (connection, command) = clsDataAcessSettings.CreateCommand(@"
        SELECT
            ApplicationID,
            DriverID,
            IssuedUsingLocalLicenseID,
            IssueDate,
            ExpirationDate,
            IsActive,
            CreatedByUserID
        FROM InternationalLicenses
        WHERE InternationalLicenseID = @InternationalLicenseID");

            try
            {
                command.Parameters.AddWithValue("@InternationalLicenseID", InternationalLicenseID);

                connection.Open();

                using var reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;

                    ApplicationID = (int)reader["ApplicationID"];
                    DriverID = (int)reader["DriverID"];
                    IssuedUsingLocalLicenseID = (int)reader["IssuedUsingLocalLicenseID"];
                    IssueDate = (DateTime)reader["IssueDate"];
                    ExpirationDate = (DateTime)reader["ExpirationDate"];
                    IsActive = (bool)reader["IsActive"];
                    CreatedByUserID = (int)reader["CreatedByUserID"];
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error retrieving international license by ID ({InternationalLicenseID}).", ex);
                throw;
            }
            finally
            {
                connection.Close();
                connection.Dispose();
                command.Dispose();
            }

            return isFound;
        }

        public static int GetApplicationIDByInternationalLicenseID(int internationalLicenseID)
        {
            int applicationID = -1;

            var (connection, command) = clsDataAcessSettings.CreateCommand(@"
        SELECT ApplicationID
        FROM InternationalLicenses
        WHERE InternationalLicenseID = @InternationalLicenseID");

            command.Parameters.AddWithValue("@InternationalLicenseID", internationalLicenseID);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                    applicationID = Convert.ToInt32(result);
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error retrieving application ID by international license ID ({internationalLicenseID}).", ex);
                throw;
            }
            finally
            {
                connection.Close();
                connection.Dispose();
                command.Dispose();
            }

            return applicationID;
        }

        #endregion

        #region Get International License DataTable By Person ID and NationalNO

        public static DataTable GetInternationalLicensesByPersonID(int PersonID)
        {
            var dt = new DataTable();

            var (connection, command) = clsDataAcessSettings.CreateCommand(@"
        SELECT
            'Int.License ID' = InternationalLicenses.InternationalLicenseID,
            'Application ID' = InternationalLicenses.ApplicationID,
            'L.Lic ID' = InternationalLicenses.IssuedUsingLocalLicenseID,
            'Issue Date' = InternationalLicenses.IssueDate,
            'Expiration Date' = InternationalLicenses.ExpirationDate,
            'Is Active' = InternationalLicenses.IsActive
        FROM InternationalLicenses
        INNER JOIN Applications
            ON Applications.ApplicationID = InternationalLicenses.ApplicationID
        INNER JOIN People
            ON People.PersonID = Applications.ApplicantPersonID
        WHERE People.PersonID = @PersonID");

            try
            {
                command.Parameters.AddWithValue("@PersonID", PersonID);

                connection.Open();

                using var reader = command.ExecuteReader();

                dt.Load(reader);
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error retrieving international licenses for person ID ({PersonID}).", ex);
                throw;
            }
            finally
            {
                connection.Close();
                connection.Dispose();
                command.Dispose();
            }

            return dt;
        }


        public static DataTable GetInternationalLicensesByNationalNo(string nationalNo)
        {
            var dt = new DataTable();

            var (connection, command) = clsDataAcessSettings.CreateCommand(@"
SELECT
    'Int.License ID' = InternationalLicenses.InternationalLicenseID,
    'Application ID' = InternationalLicenses.ApplicationID,
    'L.Lic ID' = InternationalLicenses.IssuedUsingLocalLicenseID,
    'Issue Date' = InternationalLicenses.IssueDate,
    'Expiration Date' = InternationalLicenses.ExpirationDate,
    'Is Active' = InternationalLicenses.IsActive
FROM InternationalLicenses
INNER JOIN Applications
    ON Applications.ApplicationID = InternationalLicenses.ApplicationID
INNER JOIN People
    ON People.PersonID = Applications.ApplicantPersonID
WHERE People.NationalNo = @NationalNo");

            try
            {
                command.Parameters.AddWithValue("@NationalNo", nationalNo);

                connection.Open();

                using var reader = command.ExecuteReader();

                dt.Load(reader);
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error retrieving international licenses for national no ({nationalNo}).", ex);
                throw;
            }
            finally
            {
                connection.Close();
                connection.Dispose();
                command.Dispose();
            }

            return dt;
        }

        public static DataTable GetInternationalLicensesByDriverID(int driverID)
        {
            var dt = new DataTable();

            var (connection, command) = clsDataAcessSettings.CreateCommand(@"
        SELECT
            'Int.License ID' = InternationalLicenseID,
            'Application ID' = ApplicationID,
            'L.Lic ID' = IssuedUsingLocalLicenseID,
            'Issue Date' = IssueDate,
            'Expiration Date' = ExpirationDate,
            'Is Active' = IsActive
        FROM InternationalLicenses
        WHERE DriverID = @DriverID");

            try
            {
                command.Parameters.AddWithValue("@DriverID", driverID);

                connection.Open();

                using var reader = command.ExecuteReader();

                dt.Load(reader);
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error retrieving international licenses for driver ID ({driverID}).", ex);
                throw;
            }
            finally
            {
                connection.Close();
                connection.Dispose();
                command.Dispose();
            }

            return dt;
        }
        #endregion


        #region Get Driver License ID

        public static (bool IsFound, int InternationalLicenseID, int IssuedUsingLocalLicenseID) GetActiveInternationalLicenseByDriverID(int driverID)
        {
            int internationalLicenseID = -1;
            int issuedUsingLocalLicenseID = -1;
            bool isFound = false;

            var (connection, command) =
                clsDataAcessSettings.CreateCommand(
                    @"SELECT InternationalLicenseID, IssuedUsingLocalLicenseID
              FROM InternationalLicenses
              WHERE DriverID = @DriverID  and IsActive=1");

            command.Parameters.AddWithValue("@DriverID", driverID);

            try
            {
                connection.Open();

                using SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    internationalLicenseID = (int)reader["InternationalLicenseID"];
                    issuedUsingLocalLicenseID = (int)reader["IssuedUsingLocalLicenseID"];

                    isFound = true;
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error retrieving active international license for driver ID ({driverID}).", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return (isFound, internationalLicenseID, issuedUsingLocalLicenseID);
        }

        #endregion

        #region Get All

        public static DataTable GetAllInternationalLicenses()
        {
            var dt = new DataTable();

            var (connection, command) = clsDataAcessSettings.CreateCommand(@"
  SELECT
            'Int.License ID' = InternationalLicenses.InternationalLicenseID,
            'Application ID' = InternationalLicenses.ApplicationID,
            'Driver ID' = InternationalLicenses.DriverID,
            'L.Lic ID' = InternationalLicenses.IssuedUsingLocalLicenseID,
            'Issue Date' = InternationalLicenses.IssueDate,
            'Expiration Date' = InternationalLicenses.ExpirationDate,
            'Is Active' = InternationalLicenses.IsActive
        FROM InternationalLicenses
        INNER JOIN Applications
            ON Applications.ApplicationID = InternationalLicenses.ApplicationID
        INNER JOIN People
            ON People.PersonID = Applications.ApplicantPersonID
        Inner JOin Drivers
            on Drivers.DriverID=InternationalLicenses.DriverID");

            try
            {
                connection.Open();

                using var reader = command.ExecuteReader();

                dt.Load(reader);
            }
            catch (Exception ex)
            {
                Logger.LogError("Error retrieving all international licenses.", ex);
                throw;
            }
            finally
            {
                connection.Close();
                connection.Dispose();
                command.Dispose();
            }

            return dt;
        }

        #endregion


        #region Get InternationalLicenseFees 

        public static decimal GetInternationalLicensePaidFeesByPersonID(int personID)
        {
            decimal paidFees = 0;

            var (connection, command) = clsDataAcessSettings.CreateCommand(@"
        SELECT ISNULL(SUM(Applications.PaidFees), 0)
        FROM Applications
        INNER JOIN InternationalLicenses
            ON InternationalLicenses.ApplicationID = Applications.ApplicationID
        WHERE Applications.ApplicationTypeID = 6
        AND Applications.ApplicantPersonID = @PersonID");

            command.Parameters.AddWithValue("@PersonID", personID);


            try
            {
                connection.Open();

                paidFees = Convert.ToDecimal(command.ExecuteScalar());
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error retrieving international license paid fees for person ID ({personID}).", ex);
                throw;
            }
            finally
            {
                connection.Close();
                command.Dispose();
            }

            return paidFees;
        }


        #endregion
        #region Change Active

        public static bool ChangeActive(int internationalLicenseID, bool isActive)
        {
            bool isUpdated = false;

            var (connection, command) =
                clsDataAcessSettings.CreateCommand(@"
            UPDATE InternationalLicenses
            SET IsActive = @IsActive
            WHERE InternationalLicenseID = @InternationalLicenseID");

            try
            {
                command.Parameters.AddWithValue("@InternationalLicenseID", internationalLicenseID);
                command.Parameters.AddWithValue("@IsActive", isActive);

                connection.Open();

                isUpdated = command.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error changing active status for international license ID ({internationalLicenseID}).", ex);
                throw;
            }
            finally
            {
                connection.Close();
                connection.Dispose();
                command.Dispose();
            }

            return isUpdated;
        }

        #endregion
    }
}