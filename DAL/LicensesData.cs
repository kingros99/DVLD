using Microsoft.Data.SqlClient;
using System.Data;

namespace DAL
{
    public class LicensesData
    {
        #region Add

        public static int AddNewLicense(int applicationID, int driverID, int licenseClassID, DateTime issueDate, DateTime expirationDate, string notes, decimal paidFees, bool isActive, byte issueReason, int createdByUserID)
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
            command.Parameters.AddWithValue("@Notes", (object?)notes ?? DBNull.Value); //convert to object while allowing it to be null by object?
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
            catch (Exception ex)
            {
                Logger.LogError($"Error adding new license for application ID ({applicationID}) and driver ID ({driverID}).", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return -1;
        }

        #endregion


        #region ReNewLicense

        public static int DeactivateOldLicenseIssueNew(int oldLicenseID, int applicationID, int driverID, int licenseClassID, DateTime issueDate, DateTime expirationDate, string notes, decimal paidFees, bool isActive, byte issueReason, int createdByUserID)
        {
            var (connection, command) =
                clsDataAcessSettings.CreateCommand(
                    @" Update Licenses Set IsActive=0 where LicenseID=@oldLicenseID
                    INSERT INTO Licenses
                    (ApplicationID, DriverID, LicenseClassID, IssueDate, ExpirationDate,
                     Notes, PaidFees, IsActive, IssueReason, CreatedByUserID)
                    VALUES
                    (@ApplicationID, @DriverID, @LicenseClassID, @IssueDate, @ExpirationDate,
                     @Notes, @PaidFees, @IsActive, @IssueReason, @CreatedByUserID);
                    SELECT SCOPE_IDENTITY();");
            command.Parameters.AddWithValue("@oldLicenseID", oldLicenseID);
            command.Parameters.AddWithValue("@ApplicationID", applicationID);
            command.Parameters.AddWithValue("@DriverID", driverID);
            command.Parameters.AddWithValue("@LicenseClassID", licenseClassID);
            command.Parameters.AddWithValue("@IssueDate", issueDate);
            command.Parameters.AddWithValue("@ExpirationDate", expirationDate);
            command.Parameters.AddWithValue("@Notes", (object?)notes ?? DBNull.Value); //convert to object while allowing it to be null by object?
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
            catch (Exception ex)
            {
                Logger.LogError($"Error deactivating old license ID ({oldLicenseID}) and issuing new license for application ID ({applicationID}).", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return -1;
        }



        #endregion


        #region Check

        public static bool DoesAPersonHasAcitveLicenseOnThisClass(int PersonID, int LicenseClassiD, ref int LicenseID)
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
                Logger.LogError($"Error checking active license for person ID ({PersonID}) and license class ID ({LicenseClassiD}).", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return found;
        }



        #endregion


        #region Update

        public static bool UpdateLicense(int licenseID, int applicationID, int driverID, int licenseClassID, DateTime issueDate, DateTime expirationDate, string notes, decimal paidFees, bool isActive, byte issueReason, int createdByUserID)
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
            catch (Exception ex)
            {
                Logger.LogError($"Error updating license ID ({licenseID}).", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }
        }

        #endregion


        #region Get

        public static bool GetLicenseByLicenseID(int licenseID, ref int applicationID, ref int driverID, ref int licenseClassID, ref DateTime issueDate, ref DateTime expirationDate, ref string notes, ref decimal paidFees, ref bool isActive, ref byte issueReason, ref int createdByUserID)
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

                    notes = reader["Notes"] == DBNull.Value ? null : (string)reader["Notes"];

                    paidFees = (decimal)reader["PaidFees"];
                    isActive = (bool)reader["IsActive"];
                    issueReason = (byte)reader["IssueReason"];
                    createdByUserID = (int)reader["CreatedByUserID"];

                    return true;
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error retrieving license by license ID ({licenseID}).", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return false;
        }

        public static bool GetLicenseByApplicationID(int applicationID, ref int licenseID, ref int driverID, ref int licenseClassID, ref DateTime issueDate, ref DateTime expirationDate, ref string notes, ref decimal paidFees, ref bool isActive, ref byte issueReason, ref int createdByUserID)
        {
            var (connection, command) = clsDataAcessSettings.CreateCommand("SELECT * FROM Licenses WHERE applicationID = @applicationID");

            command.Parameters.AddWithValue("@applicationID", applicationID);

            try
            {
                connection.Open();

                using SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    licenseID = (int)reader["LicenseID"];
                    driverID = (int)reader["DriverID"];
                    licenseClassID = (int)reader["LicenseClassID"];
                    issueDate = (DateTime)reader["IssueDate"];
                    expirationDate = (DateTime)reader["ExpirationDate"];

                    notes = reader["Notes"] == DBNull.Value ? null : (string)reader["Notes"];

                    paidFees = (decimal)reader["PaidFees"];
                    isActive = (bool)reader["IsActive"];
                    issueReason = (byte)reader["IssueReason"];
                    createdByUserID = (int)reader["CreatedByUserID"];

                    return true;
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error retrieving license by application ID ({applicationID}).", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return false;
        }


        public static bool GetLicenseByLocalApplicationID(
    int localDrivingLicenseApplicationID,
    ref int licenseID,
    ref int applicationID,
    ref int driverID,
    ref int licenseClassID,
    ref DateTime issueDate,
    ref DateTime expirationDate,
    ref string? notes,
    ref decimal paidFees,
    ref bool isActive,
    ref byte issueReason,
    ref int createdByUserID)
        {
            var (connection, command) =
                clsDataAcessSettings.CreateCommand(@"
            SELECT
                Licenses.LicenseID,
                Licenses.ApplicationID,
                Licenses.DriverID,
                Licenses.LicenseClassID,
                Licenses.IssueDate,
                Licenses.ExpirationDate,
                Licenses.Notes,
                Licenses.PaidFees,
                Licenses.IsActive,
                Licenses.IssueReason,
                Licenses.CreatedByUserID
            FROM Applications
            INNER JOIN Licenses
                ON Licenses.ApplicationID = Applications.ApplicationID
            INNER JOIN LocalDrivingLicenseApplications
                ON LocalDrivingLicenseApplications.ApplicationID =
                   Applications.ApplicationID
            WHERE LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID =
                  @LocalDrivingLicenseApplicationID");

            command.Parameters.AddWithValue(
                "@LocalDrivingLicenseApplicationID",
                localDrivingLicenseApplicationID);

            try
            {
                connection.Open();

                using SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    licenseID = (int)reader["LicenseID"];
                    applicationID = (int)reader["ApplicationID"];
                    driverID = (int)reader["DriverID"];
                    licenseClassID = (int)reader["LicenseClassID"];
                    issueDate = (DateTime)reader["IssueDate"];
                    expirationDate = (DateTime)reader["ExpirationDate"];

                    notes = reader["Notes"] == DBNull.Value
                        ? null
                        : (string)reader["Notes"];

                    paidFees = (decimal)reader["PaidFees"];
                    isActive = (bool)reader["IsActive"];
                    issueReason = (byte)reader["IssueReason"];
                    createdByUserID = (int)reader["CreatedByUserID"];

                    return true;
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error retrieving license by local driving license application ID ({localDrivingLicenseApplicationID}).", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return false;
        }


        public static bool GetLicenseIDByApplicationID(int applicationID, ref int licenseID)
        {
            var (connection, command) =
                clsDataAcessSettings.CreateCommand(@"
            SELECT LicenseID
            FROM Licenses
            WHERE ApplicationID = @ApplicationID");

            command.Parameters.AddWithValue("@ApplicationID", applicationID);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null)
                {
                    licenseID = Convert.ToInt32(result);
                    return true;
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error retrieving license ID by application ID ({applicationID}).", ex);
                throw;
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
            catch (Exception ex)
            {
                Logger.LogError("Error retrieving all licenses.", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return dataTable;
        }


        public static DataTable GetAllLicensesByDriverID(int driverID)
        {
            var (connection, command) =
                clsDataAcessSettings.CreateCommand("SELECT * FROM Licenses WHERE DriverID = @DriverID");
            command.Parameters.AddWithValue("@DriverID", driverID);
            DataTable dataTable = new DataTable();
            try
            {
                connection.Open();
                using SqlDataReader reader = command.ExecuteReader();
                dataTable.Load(reader);
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error retrieving all licenses for driver ID ({driverID}).", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }
            return dataTable;
        }


        public static DataTable GetLicensesByPersonID(int PersonID)
        {
            DataTable dt = new DataTable();

            string query = @"
        SELECT 
            'Lic.ID' = LicenseID,
            'App.ID' = Licenses.ApplicationID,
            'Class Name' = LicenseClasses.ClassName,
            'Issue Date' = IssueDate,
            'Is Active' = IsActive
        FROM Licenses
        INNER JOIN LicenseClasses 
            ON LicenseClasses.LicenseClassID = Licenses.LicenseClassID
        INNER JOIN Applications 
            ON Applications.ApplicationID = Licenses.ApplicationID
        INNER JOIN People 
            ON People.PersonID = Applications.ApplicantPersonID
        WHERE People.PersonID = @PersonID";

            var (connection, command) = clsDataAcessSettings.CreateCommand(query);

            try
            {
                command.Parameters.AddWithValue("@PersonID", PersonID);

                connection.Open();

                using SqlDataReader reader = command.ExecuteReader();

                dt.Load(reader);
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error retrieving licenses for person ID ({PersonID}).", ex);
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

        public static DataTable GetLicensesByNationalNo(string nationalNo)
        {
            DataTable dt = new DataTable();

            string query = @"
        SELECT 
            'Lic.ID' = LicenseID,
            'App.ID' = Licenses.ApplicationID,
            'Class Name' = LicenseClasses.ClassName,
            'Issue Date' = IssueDate,
            'Is Active' = IsActive
        FROM Licenses
        INNER JOIN LicenseClasses 
            ON LicenseClasses.LicenseClassID = Licenses.LicenseClassID
        INNER JOIN Applications 
            ON Applications.ApplicationID = Licenses.ApplicationID
        INNER JOIN People 
            ON People.PersonID = Applications.ApplicantPersonID
        WHERE People.NationalNo = @NationalNo";

            var (connection, command) = clsDataAcessSettings.CreateCommand(query);

            try
            {
                command.Parameters.AddWithValue("@NationalNo", nationalNo);

                connection.Open();

                using SqlDataReader reader = command.ExecuteReader();

                dt.Load(reader);
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error retrieving licenses for national no ({nationalNo}).", ex);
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


        #region Delete

        public static bool DeleteLicense(int licenseID)
        {
            var (connection, command) =
                clsDataAcessSettings.CreateCommand(
                    "DELETE FROM Licenses WHERE LicenseID = @LicenseID");

            command.Parameters.AddWithValue("@LicenseID", licenseID);

            try
            {
                connection.Open();

                return command.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error deleting license ID ({licenseID}).", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }
        }

        #endregion
    }
}