using System.Data;

namespace DAL
{
    public static class DetainedLicensesData
    {
        #region Get

        public static DataTable GetAllDetainedLicense()
        {
            var (connection, command) = clsDataAcessSettings.CreateCommand(
                @"SELECT
                    DetainID AS [D.ID],
                    DetainedLicenses.LicenseID AS [L.ID],
                    DetainDate AS [D.Date],
                    IsReleased AS [Is Released],
                    FineFees AS [Fine Fees],
                    ReleaseDate AS [Release Date],
                    People.NationalNo AS [N.No],
                    CONCAT_WS(' ', People.FirstName, People.SecondName,
                        People.ThirdName, People.LastName) AS [Full Name],
                    ReleaseApplicationID
                  FROM DetainedLicenses
                  JOIN Licenses
                    ON Licenses.LicenseID = DetainedLicenses.LicenseID
                  JOIN Drivers
                    ON Drivers.DriverID = Licenses.DriverID
                  JOIN People
                    ON People.PersonID = Drivers.PersonID;");

            var dataTable = new DataTable();

            try
            {
                using (connection)
                using (command)
                {
                    connection.Open();

                    using (var reader = command.ExecuteReader())
                        dataTable.Load(reader);
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("Error retrieving all detained licenses.", ex);
                throw;
            }

            return dataTable;
        }

        public static bool GetDetainedLicenseByLicenseID(
            int licenseID,
            ref int detainID,
            ref DateTime detainDate,
            ref decimal fineFees,
            ref int createdByUserID,
            ref bool isReleased,
            ref DateTime? releaseDate,
            ref int? releasedByUserID,
            ref int? releaseApplicationID)
        {
            var (connection, command) = clsDataAcessSettings.CreateCommand(
                @"SELECT DL.*
          FROM DetainedLicenses DL
          INNER JOIN Licenses L ON L.LicenseID = DL.LicenseID
          WHERE DL.LicenseID = @LicenseID
          AND L.IsActive = 1");

            command.Parameters.AddWithValue("@LicenseID", licenseID);

            try
            {
                connection.Open();
                var reader = command.ExecuteReader();

                if (!reader.Read())
                    return false;

                detainID = (int)reader["DetainID"];
                detainDate = (DateTime)reader["DetainDate"];
                fineFees = (decimal)reader["FineFees"];
                createdByUserID = (int)reader["CreatedByUserID"];
                isReleased = (bool)reader["IsReleased"];

                releaseDate = reader["ReleaseDate"] == DBNull.Value
                    ? null
                    : (DateTime?)reader["ReleaseDate"];

                releasedByUserID = reader["ReleasedByUserID"] == DBNull.Value
                    ? null
                    : (int?)reader["ReleasedByUserID"];

                releaseApplicationID = reader["ReleaseApplicationID"] == DBNull.Value
                    ? null
                    : (int?)reader["ReleaseApplicationID"];

                return true;


            }
            catch (Exception ex)
            {
                Logger.LogError($"Error retrieving detained license by license ID ({licenseID}).", ex);
                throw;
            }
        }
        public static bool IsLicenseDetained(int licenseID)
        {
            var (connection, command) = clsDataAcessSettings.CreateCommand(
                @"SELECT COUNT(*)
          FROM DetainedLicenses
          WHERE LicenseID = @LicenseID
          AND IsReleased = 0");

            command.Parameters.AddWithValue("@LicenseID", licenseID);

            try
            {
                using (connection)
                using (command)
                {
                    connection.Open();
                    return (int)command.ExecuteScalar() > 0;
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error checking if license ID ({licenseID}) is detained.", ex);
                throw;
            }
        }



        #endregion

        #region Add

        public static int AddDetainedLicense(
            int licenseID,
            decimal fineFees,
            int createdByUserID)
        {
            var (connection, command) = clsDataAcessSettings.CreateCommand(
                @"INSERT INTO DetainedLicenses
                  (
                      LicenseID,
                      DetainDate,
                      FineFees,
                      CreatedByUserID,
                      IsReleased,
                      ReleaseDate,
                      ReleasedByUserID,
                      ReleaseApplicationID
                  )
                  VALUES
                  (
                      @LicenseID,
                      GETDATE(),
                      @FineFees,
                      @CreatedByUserID,
                      0,
                      NULL,
                      NULL,
                      NULL
                  );

                  SELECT SCOPE_IDENTITY();");

            command.Parameters.AddWithValue("@LicenseID", licenseID);
            command.Parameters.AddWithValue("@FineFees", fineFees);
            command.Parameters.AddWithValue("@CreatedByUserID", createdByUserID);

            try
            {
                using (connection)
                using (command)
                {
                    connection.Open();

                    object? result = command.ExecuteScalar();

                    return result != null && result != DBNull.Value
                        ? Convert.ToInt32(result)
                        : -1;
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error adding detained license for license ID ({licenseID}).", ex);
                throw;
            }
        }

        #endregion

        #region Delete

        public static bool DeleteDetainedLicense(int detainID)
        {
            var (connection, command) = clsDataAcessSettings.CreateCommand(
                @"DELETE FROM DetainedLicenses
                  WHERE DetainID = @DetainID");

            command.Parameters.AddWithValue("@DetainID", detainID);

            try
            {
                using (connection)
                using (command)
                {
                    connection.Open();

                    return command.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error deleting detained license with detain ID ({detainID}).", ex);
                throw;
            }
        }

        #endregion

        public static bool ReleaseDetainByLicenseID(
       int licenseID,
       DateTime releaseDate,
       int releasedByUserID,
       int releaseApplicationID)
        {
            var (connection, command) = clsDataAcessSettings.CreateCommand(
                @"UPDATE DetainedLicenses
          SET IsReleased = 1,
              ReleaseDate = @ReleaseDate,
              ReleasedByUserID = @ReleasedByUserID,
              ReleaseApplicationID = @ReleaseApplicationID
          WHERE LicenseID = @LicenseID
            AND IsReleased = 0;");

            command.Parameters.AddWithValue("@LicenseID", licenseID);
            command.Parameters.AddWithValue("@ReleaseDate", releaseDate);
            command.Parameters.AddWithValue("@ReleasedByUserID", releasedByUserID);
            command.Parameters.AddWithValue("@ReleaseApplicationID", releaseApplicationID);

            try
            {
                using (connection)
                using (command)
                {
                    connection.Open();
                    return command.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error releasing detained license for license ID ({licenseID}).", ex);
                throw;
            }
        }
    }
}