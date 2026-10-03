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
            catch
            {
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
            catch
            {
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
            catch
            {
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
            catch
            {
            }
            finally
            {
                connection.Close();
                connection.Dispose();
                command.Dispose();
            }

            return isFound;
        }

        #endregion

        #region Get By Person ID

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
            catch
            {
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

        #region Get All

        public static DataTable GetAllInternationalLicenses()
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
            ON People.PersonID = Applications.ApplicantPersonID");

            try
            {
                connection.Open();

                using var reader = command.ExecuteReader();

                dt.Load(reader);
            }
            catch
            {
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
    }
}
