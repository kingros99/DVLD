using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace DAL
{
    public static class CountryData
    {
        public static bool GetCountryInfoByID(int ID, ref string CountryName)
        {
            bool isFound = false;

            var (connection, command) = clsDataAcessSettings.CreateCommand(
                "SELECT * FROM Countries WHERE CountryID = @CountryId");

            command.Parameters.AddWithValue("@CountryId", ID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;

                    CountryName = reader["CountryName"] == DBNull.Value
                        ? ""
                        : (string)reader["CountryName"];
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error retrieving country info by ID ({ID}).", ex);
                throw new Exception("Error retrieving country info by ID.", ex);
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }

        public static bool GetCountryInfoByName(string CountryName, ref int ID)
        {
            bool isFound = false;

            var (connection, command) = clsDataAcessSettings.CreateCommand(
                "SELECT * FROM Countries WHERE CountryName = @CountryName");

            command.Parameters.AddWithValue("@CountryName", CountryName);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;

                    ID = (int)reader["CountryID"];
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error retrieving country info by name ({CountryName}).", ex);
                throw new Exception("Error retrieving country info by name.", ex);
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }

        public static int AddCountry(string CountryName)
        {
            int ID = -1;

            var (connection, command) = clsDataAcessSettings.CreateCommand(@"
                INSERT INTO Countries (CountryName)
                VALUES (@CountryName);

                SELECT SCOPE_IDENTITY();");

            command.Parameters.AddWithValue("@CountryName", CountryName);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    ID = insertedID;
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error adding country ({CountryName}).", ex);
                throw new Exception("Error adding country.", ex);
            }
            finally
            {
                connection.Close();
            }

            return ID;
        }

        public static bool UpdateCountry(int ID, string CountryName)
        {
            bool isUpdated = false;

            var (connection, command) = clsDataAcessSettings.CreateCommand(
                "UPDATE Countries SET CountryName = @CountryName WHERE CountryID = @CountryId");

            command.Parameters.AddWithValue("@CountryName", CountryName);
            command.Parameters.AddWithValue("@CountryId", ID);

            try
            {
                connection.Open();

                int rowsAffected = command.ExecuteNonQuery();

                isUpdated = rowsAffected > 0;
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error updating country ID ({ID}) to ({CountryName}).", ex);
                throw new Exception("Error updating country.", ex);
            }
            finally
            {
                connection.Close();
            }

            return isUpdated;
        }

        public static bool DeleteCountry(int ID)
        {
            bool isDeleted = false;

            var (connection, command) = clsDataAcessSettings.CreateCommand(
                "DELETE FROM Countries WHERE CountryID = @CountryId");

            command.Parameters.AddWithValue("@CountryId", ID);

            try
            {
                connection.Open();

                int rowsAffected = command.ExecuteNonQuery();

                isDeleted = rowsAffected > 0;
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error deleting country ID ({ID}).", ex);
                throw new Exception("Error deleting country.", ex);
            }
            finally
            {
                connection.Close();
            }

            return isDeleted;
        }

        public static DataTable GetAllCountries()
        {
            DataTable dtCountries = new DataTable();

            var (connection, command) = clsDataAcessSettings.CreateCommand(
                "SELECT * FROM Countries");

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                dtCountries.Load(reader);
            }
            catch (Exception ex)
            {
                Logger.LogError("Error retrieving all countries.", ex);
                throw new Exception("Error retrieving all countries.", ex);
            }
            finally
            {
                connection.Close();
            }

            return dtCountries;
        }

        public static bool DoesCountryExistsByName(string CountryName)
        {
            bool isFound = false;

            var (connection, command) = clsDataAcessSettings.CreateCommand(
                "SELECT COUNT(*) FROM Countries WHERE CountryName = @CountryName");

            command.Parameters.AddWithValue("@CountryName", CountryName);

            try
            {
                connection.Open();

                int count = (int)command.ExecuteScalar();

                isFound = count > 0;
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error checking if country exists by name ({CountryName}).", ex);
                throw new Exception("Error checking if country exists by name.", ex);
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }
    }
}