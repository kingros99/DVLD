using Microsoft.Data.SqlClient;
using System.Data;

namespace DAL
{
    public class DriversData
    {
        #region Add

        public static int AddNewDriver(int personID, int createdByUserID, DateTime createdDate)
        {
            var (connection, command) =
                clsDataAcessSettings.CreateCommand(
                    @"INSERT INTO Drivers
                    (PersonID, CreatedByUserID, CreatedDate)
                    VALUES
                    (@PersonID, @CreatedByUserID, @CreatedDate);
                    SELECT SCOPE_IDENTITY();");

            command.Parameters.AddWithValue("@PersonID", personID);
            command.Parameters.AddWithValue("@CreatedByUserID", createdByUserID);
            command.Parameters.AddWithValue("@CreatedDate", createdDate);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null &&
                    int.TryParse(result.ToString(), out int driverID))
                    return driverID;
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error adding new driver for person ID ({personID}).", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return -1;
        }

        #endregion


        #region Get

        public static bool GetDriverByID(int driverID, ref int personID, ref int createdByUserID, ref DateTime createdTime)
        {
            var (connection, command) =
                clsDataAcessSettings.CreateCommand(
                    "SELECT * FROM Drivers WHERE DriverID = @DriverID");

            command.Parameters.AddWithValue("@DriverID", driverID);

            try
            {
                connection.Open();

                using SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    personID = (int)reader["PersonID"];
                    createdByUserID = (int)reader["CreatedByUserID"];
                    createdTime = (DateTime)reader["CreatedDate"];

                    return true;
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error retrieving driver by ID ({driverID}).", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return false;
        }

        public static (bool IsFound, int DriverID) GetDriverIDByPersonID(int personID)
        {
            int driverID = -1;
            bool isFound = false;

            var (connection, command) = clsDataAcessSettings.CreateCommand(
                @"SELECT DriverID
          FROM Drivers
          WHERE PersonID = @PersonID");

            command.Parameters.AddWithValue("@PersonID", personID);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                    driverID = Convert.ToInt32(result);
                    isFound = true;
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error retrieving driver ID by person ID ({personID}).", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return (isFound, driverID);
        }

        public static int GetPersonIDByDriverID(int driverID)
        {
            var (connection, command) =
                clsDataAcessSettings.CreateCommand(
                    "SELECT PersonID FROM Drivers WHERE DriverID = @DriverID");

            command.Parameters.AddWithValue("@DriverID", driverID);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                    return Convert.ToInt32(result);
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error retrieving person ID by driver ID ({driverID}).", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return -1;
        }

        public static DataTable GetAllDrivers()
        {
            var (connection, command) =
                clsDataAcessSettings.CreateCommand("SELECT * FROM vw_DriversList");

            DataTable dataTable = new DataTable();

            try
            {
                connection.Open();

                using SqlDataReader reader = command.ExecuteReader();

                dataTable.Load(reader);
            }
            catch (Exception ex)
            {
                Logger.LogError("Error retrieving all drivers.", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return dataTable;
        }

        #endregion


        #region Delete

        public static bool DeleteDriver(int driverID)
        {
            var (connection, command) =
                clsDataAcessSettings.CreateCommand(
                    "DELETE FROM Drivers WHERE DriverID = @DriverID");

            command.Parameters.AddWithValue("@DriverID", driverID);

            try
            {
                connection.Open();

                return command.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error deleting driver ID ({driverID}).", ex);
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