using Microsoft.Data.SqlClient;
using System.Data;

namespace DAL
{
    public static class PeopleData
    {
        #region Get Person Info

        public static bool GetPersonInfoByID(int personID, ref string NationalNo, ref string FirstName, ref string SecondName,
        ref string ThirdName, ref string LastName, ref DateTime DateOfBirth, ref int Gender,
        ref string Address, ref string Phone, ref string Email, ref int NationalityCountryId, ref string ImagePath)
        {
            bool isFound = false;
            var (connection, command) = clsDataAcessSettings.CreateCommand("SELECT * FROM People Where personID = @PersonId");
            command.Parameters.AddWithValue("@PersonId", personID);


            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {

                    // The record was found
                    isFound = true;

                    NationalNo = (string)reader["NationalNo"];
                    FirstName = (string)reader["FirstName"];
                    SecondName = (string)reader["SecondName"];
                    ThirdName = reader["ThirdName"] == DBNull.Value ? "" : (string)reader["ThirdName"];
                    LastName = (string)reader["LastName"];
                    DateOfBirth = (DateTime)reader["DateOfBirth"];
                    Gender = Convert.ToInt32(reader["Gender"]);
                    Address = (string)reader["Address"];
                    Phone = (string)reader["Phone"];
                    Email = reader["Email"] == DBNull.Value ? "" : (string)reader["Email"];


                    NationalityCountryId = Convert.ToInt32(reader["NationalityCountryID"]);
                    ImagePath = reader["ImagePath"] == DBNull.Value ? "" : (string)reader["ImagePath"];

                }
                else
                {
                    // The record was not found
                    isFound = false;
                }

            }
            catch (Exception ex)
            {
                Logger.LogError($"Error retrieving person info by ID ({personID}).", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }
            return isFound;
        }

        public static bool GetPersonInfoByNationalNo(string nationalNo,
        ref int personID, ref string FirstName, ref string SecondName,
        ref string ThirdName, ref string LastName, ref DateTime DateOfBirth,
        ref int Gender, ref string Address, ref string Phone,
        ref string Email, ref int NationalityCountryId, ref string ImagePath)
        {
            bool isFound = false;

            var (connection, command) =
                clsDataAcessSettings.CreateCommand(
                    "SELECT * FROM People WHERE NationalNo = @NationalNo");

            command.Parameters.AddWithValue("@NationalNo", nationalNo);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;

                    personID = (int)reader["PersonID"];
                    FirstName = (string)reader["FirstName"];
                    SecondName = (string)reader["SecondName"];
                    ThirdName = reader["ThirdName"] == DBNull.Value ? "" : (string)reader["ThirdName"];
                    LastName = (string)reader["LastName"];
                    DateOfBirth = (DateTime)reader["DateOfBirth"];
                    Gender = Convert.ToInt32(reader["Gender"]);
                    Address = (string)reader["Address"];
                    Phone = (string)reader["Phone"];
                    Email = reader["Email"] == DBNull.Value ? "" : (string)reader["Email"];


                    NationalityCountryId = Convert.ToInt32(reader["NationalityCountryID"]);
                    ImagePath = reader["ImagePath"] == DBNull.Value ? "" : (string)reader["ImagePath"];
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error retrieving person info by national no ({nationalNo}).", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }

        public static bool GetPersonAgeByID(int personID, ref int age)
        {
            bool found = false;

            var (connection, command) = clsDataAcessSettings.CreateCommand("SELECT DateOfBirth FROM People Where personID = @PersonId");
            command.Parameters.AddWithValue("@PersonId", personID);


            try
            {
                connection.Open();
                var reader = command.ExecuteReader();
                if (reader.Read())
                {
                    found = true;

                    DateTime dateOfBirth = (DateTime)reader["DateOfBirth"];

                    age = DateTime.Now.Year - dateOfBirth.Year;

                    if (dateOfBirth.Date > DateTime.Now.AddYears(-age))
                    { age--; }

                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error retrieving person age by ID ({personID}).", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }
            return found;
        }

        #endregion


        #region Add

        public static int AddNewPerson(string NationalNo, string FirstName, string SecondName,
        string ThirdName, string LastName, DateTime DateOfBirth, int Gender,
        string Address, string Phone, string Email, int NationalityCountryId, string ImagePath)
        {
            var (connection, command) = clsDataAcessSettings.CreateCommand(@"
INSERT INTO PEOPLE 
    (NationalNo, FirstName, SecondName, ThirdName, LastName, 
     DateOfBirth, Gender, Address, Phone, Email, 
     NationalityCountryId, ImagePath) 
VALUES 
    (@NationalNo, @FirstName, @SecondName, @ThirdName, @LastName, 
     @DateOfBirth, @Gender, @Address, @Phone, @Email, 
     @NationalityCountryId, @ImagePath); 
 
SELECT SCOPE_IDENTITY(); 
");
            int newPersonId = -1;
            command.Parameters.AddWithValue("@NationalNo", NationalNo);
            command.Parameters.AddWithValue("@FirstName", FirstName);
            command.Parameters.AddWithValue("@SecondName", SecondName);
            command.Parameters.AddWithValue("@ThirdName", string.IsNullOrEmpty(ThirdName) ? DBNull.Value : ThirdName);
            command.Parameters.AddWithValue("@LastName", LastName);
            command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
            command.Parameters.AddWithValue("@Gender", Gender);
            command.Parameters.AddWithValue("@Address", Address);
            command.Parameters.AddWithValue("@Phone", Phone);
            command.Parameters.AddWithValue("@Email", string.IsNullOrEmpty(Email) ? DBNull.Value : Email);
            command.Parameters.AddWithValue("@NationalityCountryId", NationalityCountryId);
            command.Parameters.AddWithValue("@ImagePath", string.IsNullOrEmpty(ImagePath) ? DBNull.Value : ImagePath);

            try
            {
                connection.Open();
                newPersonId = Convert.ToInt32(command.ExecuteScalar());
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error adding new person with national no ({NationalNo}).", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return newPersonId;

        }

        #endregion


        #region Update

        public static bool UpdatePerson(int PersonID, string NationalNo, string FirstName, string SecondName,
        string ThirdName, string LastName, DateTime DateOfBirth, int Gender,
        string Address, string Phone, string Email, int NationalityCountryId, string ImagePath)
        {
            bool Updated = false;
            var (connection, command) = clsDataAcessSettings.CreateCommand(@"UPDATE People SET 
    NationalNo = @NationalNo,FirstName = @FirstName,SecondName = @SecondName,ThirdName = @ThirdName,LastName = @LastName,DateOfBirth = @DateOfBirth,Gender = @Gender, 
    Address = @Address,Phone = @Phone,Email = @Email,NationalityCountryId = @NationalityCountryId,ImagePath = @ImagePath WHERE PersonID = @PersonID;");

            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@NationalNo", NationalNo);
            command.Parameters.AddWithValue("@FirstName", FirstName);
            command.Parameters.AddWithValue("@SecondName", SecondName);
            command.Parameters.AddWithValue("@ThirdName", String.IsNullOrEmpty(ThirdName) ? DBNull.Value : ThirdName);
            command.Parameters.AddWithValue("@LastName", LastName);
            command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
            command.Parameters.AddWithValue("@Gender", Gender);
            command.Parameters.AddWithValue("@Address", Address);
            command.Parameters.AddWithValue("@Phone", Phone);
            command.Parameters.AddWithValue("@Email", String.IsNullOrEmpty(Email) ? DBNull.Value : Email);
            command.Parameters.AddWithValue("@NationalityCountryId", NationalityCountryId);
            command.Parameters.AddWithValue("@ImagePath", String.IsNullOrEmpty(ImagePath) ? DBNull.Value : ImagePath);

            try
            {
                connection.Open();
                Updated = command.ExecuteNonQuery() > 0;

            }
            catch (Exception ex)
            {
                Logger.LogError($"Error updating person ID ({PersonID}).", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return Updated;



        }

        #endregion


        #region Delete

        public static bool DeletePerson(int personID)
        {
            bool isDeleted = false;

            var (connection, command) =
                clsDataAcessSettings.CreateCommand(
                    "DELETE FROM People WHERE PersonID = @personID");

            command.Parameters.AddWithValue("@personID", personID);

            try
            {
                connection.Open();

                int rows = command.ExecuteNonQuery();
                isDeleted = rows > 0;
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error deleting person ID ({personID}).", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return isDeleted;
        }

        #endregion


        #region Get All People 
        public static int GetPeopleCount()
        {

            int count = -1;
            var (connection, command) = clsDataAcessSettings.CreateCommand(
                "SELECT COUNT(*) FROM People");



            try
            {
                connection.Open();

                count = (int)command.ExecuteScalar();


            }
            catch (Exception ex)
            {
                Logger.LogError("Error retrieving people count.", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return count;
        }

        public static DataTable GetAllPeople()
        {
            DataTable dtPeople = new DataTable();
            var (connection, command) = clsDataAcessSettings.CreateCommand(@"select * from persons");
            try
            {
                connection.Open();
                var data = command.ExecuteReader();
                if (data.HasRows) { dtPeople.Load(data); }

            }
            catch (Exception ex)
            {
                Logger.LogError("Error retrieving all people.", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }
            return dtPeople;
        }

        #endregion


        #region Check Person Is Linked To Other Data

        public static bool DoesPersonExist(int personID)
        {
            bool isFound = false;
            var (connection, command) = clsDataAcessSettings.CreateCommand("SELECT COUNT(*) FROM People Where personID = @PersonId");
            command.Parameters.AddWithValue("@PersonId", personID);
            try
            {
                connection.Open();
                int count = (int)command.ExecuteScalar(); // Return the value of the first column in first row
                isFound = count > 0;

            }
            catch (Exception ex)
            {
                Logger.LogError($"Error checking if person ID ({personID}) exists.", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }
            return isFound;
        }

        public static bool IsPersonUser(int personID)
        {
            bool isFound = false;

            var (connection, command) = clsDataAcessSettings.CreateCommand(
                "SELECT COUNT(*) FROM Users WHERE personID = @PersonId");

            command.Parameters.AddWithValue("@PersonId", personID);

            try
            {
                connection.Open();

                int count = (int)command.ExecuteScalar();

                isFound = count > 0;
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error checking if person ID ({personID}) is a user.", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }


        public static bool IsPersonDriver(int personID)
        {
            bool isFound = false;

            var (connection, command) = clsDataAcessSettings.CreateCommand(
                "SELECT COUNT(*) FROM Drivers WHERE personID = @PersonId");

            command.Parameters.AddWithValue("@PersonId", personID);

            try
            {
                connection.Open();

                int count = (int)command.ExecuteScalar();

                isFound = count > 0;
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error checking if person ID ({personID}) is a driver.", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }

        public static bool DoesPersonHaveApplication(int personID)
        {
            bool isFound = false;

            var (connection, command) = clsDataAcessSettings.CreateCommand(
                "SELECT COUNT(*) FROM Applications WHERE ApplicantPersonID = @PersonId");

            command.Parameters.AddWithValue("@PersonId", personID);

            try
            {
                connection.Open();

                int count = (int)command.ExecuteScalar();

                isFound = count > 0;
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error checking if person ID ({personID}) has an application.", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }

        //public static bool DoesPersonExist(string columnName, string value, int ID = -1)
        //{
        //    bool isFound = false;

        //    string query = $@"
        //SELECT COUNT(*)
        //FROM People
        //WHERE {columnName} = @Value
        //AND (@ID = -1 OR PersonID != @ID)";

        //    var (connection, command) = clsDataAcessSettings.CreateCommand(query);

        //    command.Parameters.AddWithValue("@Value", value);
        //    command.Parameters.AddWithValue("@ID", ID);

        //    try
        //    {
        //        connection.Open();

        //        int count = (int)command.ExecuteScalar();

        //        isFound = count > 0;
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"Error: {ex.Message}");
        //    }
        //    finally
        //    {
        //        connection.Close();
        //    }

        //    return isFound;
        //}

        public static bool DoesPersonExistNationalNo(string nationalNo, int ID = -1)
        {
            bool isFound = false;

            var (connection, command) = clsDataAcessSettings.CreateCommand(
                "SELECT COUNT(*) FROM People WHERE NationalNo = @NationalNo AND PersonID != @ID");

            command.Parameters.AddWithValue("@NationalNo", nationalNo);
            command.Parameters.AddWithValue("@ID", ID);

            try
            {
                connection.Open();

                int count = (int)command.ExecuteScalar();

                isFound = count > 0;
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error checking if national no ({nationalNo}) exists.", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }

        public static bool DoesPersonExistPhone(string phone, int ID = -1)
        {
            bool isFound = false;

            var (connection, command) = clsDataAcessSettings.CreateCommand(
                "SELECT COUNT(*) FROM People WHERE Phone = @Phone AND PersonID != @ID");

            command.Parameters.AddWithValue("@Phone", phone);
            command.Parameters.AddWithValue("@ID", ID);

            try
            {
                connection.Open();

                int count = (int)command.ExecuteScalar();

                isFound = count > 0;
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error checking if phone ({phone}) exists.", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }

        public static bool DoesPersonExistEmail(string email, int ID = -1)
        {
            bool isFound = false;

            var (connection, command) = clsDataAcessSettings.CreateCommand(
                "SELECT COUNT(*) FROM People WHERE Email = @Email AND PersonID != @ID");

            command.Parameters.AddWithValue("@Email", email);
            command.Parameters.AddWithValue("@ID", ID);

            try
            {
                connection.Open();

                int count = (int)command.ExecuteScalar();

                isFound = count > 0;
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error checking if email ({email}) exists.", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }

        #endregion
    }
}