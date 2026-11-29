using Microsoft.Data.SqlClient;
using System.Data;

namespace DAL
{
    public static class TestsTypeData
    {

        public static bool UpdateTestType(int id, string title, string description, decimal fees)
        {
            bool found = false;

            var (connection, command) = clsDataAcessSettings.CreateCommand(
                "UPDATE TestTypes SET TestTypeTitle = @Title, " +
                "TestTypeDescription = @Description, TestTypeFees = @Fees " +
                "WHERE TestTypeID = @ID");

            try
            {
                connection.Open();

                command.Parameters.AddWithValue("@ID", id);
                command.Parameters.AddWithValue("@Title", title);
                command.Parameters.AddWithValue("@Description", description);
                command.Parameters.AddWithValue("@Fees", fees);

                found = command.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error updating test type ID ({id}).", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return found;
        }

        public static bool GetTestTypeByID(
            int id,
            ref string title,
            ref string description,
            ref decimal fees)
        {
            bool found = false;

            var (connection, command) = clsDataAcessSettings.CreateCommand(
                "SELECT TestTypeTitle, TestTypeDescription, TestTypeFees " +
                "FROM TestTypes WHERE TestTypeID = @ID");

            try
            {
                command.Parameters.AddWithValue("@ID", id);

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        title = (string)reader["TestTypeTitle"];
                        description = (string)reader["TestTypeDescription"];
                        fees = Convert.ToDecimal(reader["TestTypeFees"]);

                        found = true;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error retrieving test type by ID ({id}).", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return found;
        }

        public static decimal GetTestTypeFeesByID(int id)
        {
            var (connection, command) = clsDataAcessSettings.CreateCommand(
                "SELECT TestTypeFees FROM TestTypes WHERE TestTypeID = @ID");

            try
            {
                command.Parameters.AddWithValue("@ID", id);

                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                    return Convert.ToDecimal(result);
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error retrieving test type fees by ID ({id}).", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return 0;
        }

        public static bool DoesTitleExits(string title, int ID = -1) { bool found = false; var (connection, command) = clsDataAcessSettings.CreateCommand("SELECT COUNT(*) FROM TestTypes WHERE TestTypeTitle = @Title AND ID = @ID "); try { command.Parameters.AddWithValue("@Title", title); command.Parameters.AddWithValue("@ID", ID); connection.Open(); found = Convert.ToInt32(command.ExecuteScalar()) > 0; } catch (Exception ex) { Logger.LogError($"Error checking if test type title ({title}) exists.", ex); throw; } finally { connection.Close(); } return found; }

        public static DataTable GetAllTestTypes()
        {
            DataTable dt = new DataTable();
            var (connection, command) = clsDataAcessSettings.CreateCommand("select TestTypeID as ID,TestTypeTitle as Title, TestTypeDescription as Description, TestTypeFees as Fees from TestTypes");
            try
            {
                connection.Open(); var tests = command.ExecuteReader(); if (tests.HasRows) { dt.Load(tests); }
            }
            catch (Exception ex)
            {
                Logger.LogError("Error retrieving all test types.", ex);
                throw;
            }
            finally
            { connection.Close(); }
            return dt;
        }

    }
}