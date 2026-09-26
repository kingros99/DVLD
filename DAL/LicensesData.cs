using Microsoft.Data.SqlClient;
using System.Data;

namespace DAL
{
    public class LicensesData
    {
        public static int AddNewLicense(
            int applicationID,
            int driverID,
            int licenseClassID,
            DateTime issueDate,
            DateTime expirationDate,
            string notes,
            decimal paidFees,
            bool isActive,
            byte issueReason,
            int createdByUserID)
        {
            var (connection, command) =
                clsDataAcessSettings.CreateCommand(
                    @"INSERT INTO Licenses
                    (ApplicationID, DriverID, LicenseClassID, IssueDate, ExpirationDate,
                     Notes, PaidFees, IsActive, IssueReason, CreatedByUserID)
                    VALUES
                    (@ApplicationID, @DriverID, @LicenseClassID, @IssueDate, @ExpirationDate,
                     @Notes, @PaidFees, @IsActive, @IssueReason, @CreatedByUserID);
                    SELECT SCOPE_IDENTITY();");

            command.Parameters.AddWithValue("@ApplicationID", applicationID);
            command.Parameters.AddWithValue("@DriverID", driverID);
            command.Parameters.AddWithValue("@LicenseClassID", licenseClassID);
            command.Parameters.AddWithValue("@IssueDate", issueDate);
            command.Parameters.AddWithValue("@ExpirationDate", expirationDate);
            command.Parameters.AddWithValue("@Notes", (object)notes ?? DBNull.Value);
            command.Parameters.AddWithValue("@PaidFees", paidFees);
            command.Parameters.AddWithValue("@IsActive", isActive);
            command.Parameters.AddWithValue("@IssueReason", issueReason);
            command.Parameters.AddWithValue("@CreatedByUserID", createdByUserID);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null &&
                    int.TryParse(result.ToString(), out int licenseID))
                    return licenseID;
            }
            catch
            {
            }
            finally
            {
                connection.Close();
            }

            return -1;
        }


        public static bool DoesAPersonHasAcitveLicenseOnThisClass(
            int PersonID,
            int LicenseClassiD,
            ref int LicenseID)
        {
            var (connection, command) =
                clsDataAcessSettings.CreateCommand(
                    @"SELECT LicenseID
                      FROM Licenses
                      JOIN Drivers
                          ON Drivers.DriverID = Licenses.DriverID
                      WHERE PersonID = @PersonID
                      AND LicenseClassID = @LicenseClassID
                      AND IsActive = 1;");

            bool found = false;

            LicenseID = -1;

            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@LicenseClassID", LicenseClassiD);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null)
                {
                    LicenseID = (int)result;
                    found = true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error:  {ex}");
            }
            finally
            {
                connection.Close();
            }

            return found;
        }


        public static bool UpdateLicense(
            int licenseID,
            int applicationID,
            int driverID,
            int licenseClassID,
            DateTime issueDate,
            DateTime expirationDate,
            string notes,
            decimal paidFees,
            bool isActive,
            byte issueReason,
            int createdByUserID)
        {
            var (connection, command) =
                clsDataAcessSettings.CreateCommand(
                    @"UPDATE Licenses SET
                    ApplicationID = @ApplicationID,
                    DriverID = @DriverID,
                    LicenseClassID = @LicenseClassID,
                    IssueDate = @IssueDate,
                    ExpirationDate = @ExpirationDate,
                    Notes = @Notes,
                    PaidFees = @PaidFees,
                    IsActive = @IsActive,
                    IssueReason = @IssueReason,
                    CreatedByUserID = @CreatedByUserID
                    WHERE LicenseID = @LicenseID");

            command.Parameters.AddWithValue("@LicenseID", licenseID);
            command.Parameters.AddWithValue("@ApplicationID", applicationID);
            command.Parameters.AddWithValue("@DriverID", driverID);
            command.Parameters.AddWithValue("@LicenseClassID", licenseClassID);
            command.Parameters.AddWithValue("@IssueDate", issueDate);
            command.Parameters.AddWithValue("@ExpirationDate", expirationDate);
            command.Parameters.AddWithValue("@Notes", (object)notes ?? DBNull.Value);
            command.Parameters.AddWithValue("@PaidFees", paidFees);
            command.Parameters.AddWithValue("@IsActive", isActive);
            command.Parameters.AddWithValue("@IssueReason", issueReason);
            command.Parameters.AddWithValue("@CreatedByUserID", createdByUserID);

            try
            {
                connection.Open();

                return command.ExecuteNonQuery() > 0;
            }
            catch
            {
                return false;
            }
            finally
            {
                connection.Close();
            }
        }


        public static bool GetLicenseByID(
            int licenseID,
            ref int applicationID,
            ref int driverID,
            ref int licenseClassID,
            ref DateTime issueDate,
            ref DateTime expirationDate,
            ref string notes,
            ref decimal paidFees,
            ref bool isActive,
            ref byte issueReason,
            ref int createdByUserID)
        {
            var (connection, command) =
                clsDataAcessSettings.CreateCommand(
                    "SELECT * FROM Licenses WHERE LicenseID = @LicenseID");

            command.Parameters.AddWithValue("@LicenseID", licenseID);

            try
            {
                connection.Open();

                using SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    applicationID = (int)reader["ApplicationID"];
                    driverID = (int)reader["DriverID"];
                    licenseClassID = (int)reader["LicenseClassID"];
                    issueDate = (DateTime)reader["IssueDate"];
                    expirationDate = (DateTime)reader["ExpirationDate"];

                    notes = reader["Notes"] == DBNull.Value? null: (string)reader["Notes"];

                    paidFees = (decimal)reader["PaidFees"];

                    isActive = (bool)reader["IsActive"];

                    issueReason = (byte)reader["IssueReason"];

                    createdByUserID = (int)reader["CreatedByUserID"];

                    return true;
                }
            }
            catch
            {
            }
            finally
            {
                connection.Close();
            }

            return false;
        }


        public static DataTable GetAllLicenses()
        {
            var (connection, command) =
                clsDataAcessSettings.CreateCommand(
                    "SELECT * FROM Licenses");

            DataTable dataTable = new DataTable();

            try
            {
                connection.Open();

                using SqlDataReader reader = command.ExecuteReader();

                dataTable.Load(reader);
            }
            catch
            {
            }
            finally
            {
                connection.Close();
            }

            return dataTable;
        }


        public static bool DeleteLicense(int licenseID)
        {
            var (connection, command) =clsDataAcessSettings.CreateCommand("DELETE FROM Licenses WHERE LicenseID = @LicenseID");

            command.Parameters.AddWithValue("@LicenseID", licenseID);

            try
            {
                connection.Open();

                return command.ExecuteNonQuery() > 0;
            }
            catch
            {
                return false;
            }
            finally
            {
                connection.Close();
            }
        }
    }
}