using System.Data;

namespace DAL
{
    public class LicenseClassesData
    {
        public static bool GetLicenseClassByID(
            int ID,
            ref string ClassName,
            ref string ClassDescription,
            ref byte MinimumAllowedAge,
            ref byte DefaultValidityLength,
            ref decimal ClassFees)
        {
            bool isFound = false;

            var (connection, command) =
                clsDataAcessSettings.CreateCommand(
                    @"select * from LicenseClasses where LicenseClassID = @ID");

            command.Parameters.AddWithValue("@ID", ID);

            try
            {
                connection.Open();

                var reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;

                    ClassName = (string)reader["ClassName"];

                    ClassDescription = (string)reader["ClassDescription"];

                    MinimumAllowedAge = (byte)reader["MinimumAllowedAge"];

                    DefaultValidityLength = (byte)reader["DefaultValidityLength"];

                    ClassFees = (decimal)reader["ClassFees"];
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error retrieving license class by ID ({ID}).", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }


        public static byte GetMinumumAgeOfLicenseClassByID(int ID)
        {
            var (connection, command) =
                clsDataAcessSettings.CreateCommand(
                    "SELECT MinimumAllowedAge FROM LicenseClasses WHERE LicenseClassID = @ID");

            command.Parameters.AddWithValue("@ID", ID);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null)
                    return (byte)result;
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error retrieving minimum age for license class ID ({ID}).", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return 0;
        }


        public static decimal GetFeesOfLicenseClassByID(int ID)
        {
            var (connection, command) =
                clsDataAcessSettings.CreateCommand(
                    "SELECT ClassFees FROM LicenseClasses WHERE LicenseClassID = @ID");

            command.Parameters.AddWithValue("@ID", ID);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null)
                    return (decimal)result;
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error retrieving fees for license class ID ({ID}).", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return 0;
        }


        public static byte GetDefaultValidityLengthByID(int ID)
        {
            var (connection, command) =
                clsDataAcessSettings.CreateCommand(
                    "SELECT DefaultValidityLength FROM LicenseClasses WHERE LicenseClassID = @ID");

            command.Parameters.AddWithValue("@ID", ID);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                    return Convert.ToByte(result);
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error retrieving default validity length for license class ID ({ID}).", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return 0;
        }


        public static DataTable GetAllLicenseClasses()
        {
            DataTable dtLicenseClasses = new DataTable();

            var (connection, command) =
                clsDataAcessSettings.CreateCommand(
                    @"select * from LicenseClasses");

            try
            {
                connection.Open();

                var data = command.ExecuteReader();

                if (data.HasRows)
                    dtLicenseClasses.Load(data);
            }
            catch (Exception ex)
            {
                Logger.LogError("Error retrieving all license classes.", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return dtLicenseClasses;
        }
    }
}