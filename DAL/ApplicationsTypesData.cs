using Microsoft.Data.SqlClient;
using System.Data;

namespace DAL
{
    public class ApplicationsTypesData
    {
        public static bool UpdateApplicationTypeById(int applicationTypeID, string applicationTypeTitle, decimal applicationFees)
        {
            bool updated = false; 
            var (connection, command) = clsDataAcessSettings.CreateCommand(@"UPDATE ApplicationTypes SET ApplicationTypeTitle = @title,ApplicationFees = @fees WHERE ApplicationTypeID = @id");

            command.Parameters.AddWithValue("@id", applicationTypeID);
            command.Parameters.AddWithValue("@title", applicationTypeTitle);
            command.Parameters.AddWithValue("@fees", applicationFees);
            try
            {
                connection.Open();
                updated = command.ExecuteNonQuery() > 0;


            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            finally
            {
                connection.Close();
            }
            return updated;
        }

        public static bool GetApplicationTypeInfoByID(int ID,ref string applicationTypeTitle,ref decimal applicationFees)
        {

            bool found=false;
            var (connection, command) =clsDataAcessSettings.CreateCommand(@"SELECT ApplicationTypeTitle, ApplicationFees FROM ApplicationTypes WHERE ApplicationTypeID = @id");
            
            command.Parameters.AddWithValue("@id", ID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();
                {
                    if (reader.Read())
                    {
                        applicationTypeTitle = (string)reader["ApplicationTypeTitle"];
                        applicationFees = (decimal)reader["ApplicationFees"];

                        found =true;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            finally
            {
                connection.Close();
            }

            return found;
        }
        public static bool DoesApplicationTypeNameExist(string applicationTypeTitle, int ID = -1)
        {
            var (connection, command) = clsDataAcessSettings.CreateCommand(@"Select count(*) from ApplicationTypes where ApplicationTypeTitle=@ApplicationTypeTitle and ApplicationTypeID != @id ");
            bool found = false;
            command.Parameters.AddWithValue("@ApplicationTypeTitle", applicationTypeTitle);
            command.Parameters.AddWithValue("@id", ID);


            try
            {
                connection.Open();
                found= ((int)command.ExecuteScalar())>0;


            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            finally
            {
                connection.Close();
            }
            return found;
        }

        public static bool GetApplicationFeesByID(int applicationTypeID,ref decimal applicationFees)
        {
            bool found = false;

            var (connection, command) =
                clsDataAcessSettings.CreateCommand("SELECT ApplicationFees FROM ApplicationTypes WHERE ApplicationTypeID = @ApplicationTypeID");

            command.Parameters.AddWithValue("@ApplicationTypeID",applicationTypeID);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                    applicationFees = (decimal)result;
                    found = true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            finally
            {
                connection.Close();
            }

            return found;
        }
        public static DataTable GetAllApplicationsType()
        {
            DataTable dtApplicationTypes = new DataTable();
            var (connection, command) = clsDataAcessSettings.CreateCommand("SELECT ID=ApplicationTypeID ,Title=ApplicationTypeTitle ,Fees=ApplicationFees FROM ApplicationTypes");
            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                dtApplicationTypes.Load(reader);

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            finally
            {
                connection.Close();
            }
            return dtApplicationTypes;
        }
    }
}
