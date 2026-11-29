using Microsoft.Data.SqlClient;
using System.Data;

namespace DAL
{
    public static class UsersData
    {

        #region Get User

        public static bool GetUserInfoByID(
            int UserID,
            ref int PersonID,
            ref string UserName,
            ref string Password,
            ref bool IsActive)
        {
            bool isFound = false;

            var (connection, command) = clsDataAcessSettings.CreateCommand(
                "SELECT * FROM Users WHERE UserID = @UserID");

            command.Parameters.AddWithValue("@UserID", UserID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;

                    PersonID = (int)reader["PersonID"];
                    UserName = (string)reader["UserName"];
                    Password = (string)reader["Password"];
                    IsActive = Convert.ToBoolean(reader["IsActive"]);
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error retrieving user info by ID ({UserID}).", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }


        public static bool GetUserInfoByUserNamePassword(
            string UserName,
            string Password,
            ref int UserID,
            ref int PersonID,
            ref bool IsActive)
        {
            bool isFound = false;

            var (connection, command) = clsDataAcessSettings.CreateCommand(
                "SELECT * FROM Users WHERE UserName = @UserName AND Password = @Password");

            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@Password", Password);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;

                    UserID = (int)reader["UserID"];
                    PersonID = (int)reader["PersonID"];
                    IsActive = Convert.ToBoolean(reader["IsActive"]);
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error retrieving user info by username ({UserName}) and password.", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }


        public static bool GetUserInfoByUserName(
            string UserName,
            ref string Password,
            ref int UserID,
            ref int PersonID,
            ref bool IsActive)
        {
            bool isFound = false;

            var (connection, command) = clsDataAcessSettings.CreateCommand(
                "SELECT * FROM Users WHERE UserName = @UserName");

            command.Parameters.AddWithValue("@UserName", UserName);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;

                    UserID = (int)reader["UserID"];
                    PersonID = (int)reader["PersonID"];
                    Password = (string)reader["Password"];
                    IsActive = Convert.ToBoolean(reader["IsActive"]);
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error retrieving user info by username ({UserName}).", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }


        public static bool GetUserNameByUserId(int userID, ref string UserName)
        {
            bool found = false;
            var (connection, command) = clsDataAcessSettings.CreateCommand("SELECT UserName FROM Users WHERE UserID = @UserID");
            command.Parameters.AddWithValue("@UserID", userID);
            try
            {
                connection.Open();
                var excute = command.ExecuteScalar();

                if (excute != null)
                {
                    found = true;
                    UserName = (string)excute;
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error retrieving username by user ID ({userID}).", ex);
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

        public static int AddNewUser(
            int PersonID,
            string UserName,
            string Password,
            bool IsActive)
        {
            var (connection, command) = clsDataAcessSettings.CreateCommand(@"
                INSERT INTO Users
                    (UserName, Password, PersonID, IsActive)
                VALUES
                    (@UserName, @Password, @PersonID, @IsActive);

                SELECT SCOPE_IDENTITY();
            ");

            int newUserID = -1;

            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@Password", Password);
            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@IsActive", IsActive);

            try
            {
                connection.Open();

                newUserID = Convert.ToInt32(command.ExecuteScalar());
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error adding new user ({UserName}) for person ID ({PersonID}).", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return newUserID;
        }

        #endregion


        #region Update

        public static bool UpdateUserByID(
            int UserID,
            string UserName,
            string Password,
            bool IsActive)
        {
            bool Updated = false;

            var (connection, command) = clsDataAcessSettings.CreateCommand(@"
                UPDATE Users
                SET
                    UserName = @UserName,
                    Password = @Password,
                    IsActive = @IsActive
                WHERE UserID = @UserID;
            ");

            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@Password", Password);
            command.Parameters.AddWithValue("@IsActive", IsActive);
            command.Parameters.AddWithValue("@UserID", UserID);

            try
            {
                connection.Open();

                Updated = command.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error updating user ID ({UserID}).", ex);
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

        public static bool DeleteUserByID(int UserID)
        {
            bool Deleted = false;

            var (connection, command) = clsDataAcessSettings.CreateCommand(
                "DELETE FROM Users WHERE UserID = @UserID;");

            command.Parameters.AddWithValue("@UserID", UserID);

            try
            {
                connection.Open();

                Deleted = command.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error deleting user ID ({UserID}).", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return Deleted;
        }

        #endregion


        #region User Data In System Checks

        public static bool DoUserExistsByID(int UserID)
        {
            bool DoesExist = false;

            var (connection, command) = clsDataAcessSettings.CreateCommand(
                "SELECT COUNT(*) FROM Users WHERE UserID = @UserID;");

            command.Parameters.AddWithValue("@UserID", UserID);

            try
            {
                connection.Open();

                DoesExist = Convert.ToInt32(command.ExecuteScalar()) > 0;
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error checking if user exists by ID ({UserID}).", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return DoesExist;
        }


        public static bool DoUserExistsByUserName(string UserName, int userID = -1)
        {
            bool DoesExist = false;

            var (connection, command) = clsDataAcessSettings.CreateCommand(
                "SELECT COUNT(*) FROM Users WHERE UserName = @UserName and userID!=@UserID");

            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@userID", userID);


            try
            {
                connection.Open();

                DoesExist = Convert.ToInt32(command.ExecuteScalar()) > 0;
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error checking if user exists by username ({UserName}).", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return DoesExist;
        }


        public static bool DidThisUserCreateApplications(int UserID)
        {
            bool DidHe = false;

            var (connection, command) = clsDataAcessSettings.CreateCommand(
                "SELECT COUNT(*) FROM Applications WHERE CreatedByUserID = @UserID;");

            command.Parameters.AddWithValue("@UserID", UserID);

            try
            {
                connection.Open();

                DidHe = Convert.ToInt32(command.ExecuteScalar()) > 0;
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error checking if user ID ({UserID}) created applications.", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return DidHe;
        }


        public static bool DidThisUserCreateDetainedLicenseRecord(int UserID)
        {
            bool DidHe = false;

            var (connection, command) = clsDataAcessSettings.CreateCommand(
                "SELECT COUNT(*) FROM DetainedLicenses WHERE CreatedByUserID = @UserID;");

            command.Parameters.AddWithValue("@UserID", UserID);

            try
            {
                connection.Open();

                DidHe = Convert.ToInt32(command.ExecuteScalar()) > 0;
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error checking if user ID ({UserID}) created detained license records.", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return DidHe;
        }


        public static bool DidThisUserCreateADriver(int UserID)
        {
            bool DidHe = false;

            var (connection, command) = clsDataAcessSettings.CreateCommand(
                "SELECT COUNT(*) FROM Drivers WHERE CreatedByUserID = @UserID;");

            command.Parameters.AddWithValue("@UserID", UserID);

            try
            {
                connection.Open();

                DidHe = Convert.ToInt32(command.ExecuteScalar()) > 0;
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error checking if user ID ({UserID}) created a driver.", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return DidHe;
        }


        public static bool DidThisUserRealseDetainedLicense(int UserID)
        {
            bool DidHe = false;

            var (connection, command) = clsDataAcessSettings.CreateCommand(
                "SELECT COUNT(*) FROM DetainedLicenses WHERE ReleasedByUserID = @UserID;");

            command.Parameters.AddWithValue("@UserID", UserID);

            try
            {
                connection.Open();

                DidHe = Convert.ToInt32(command.ExecuteScalar()) > 0;
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error checking if user ID ({UserID}) released a detained license.", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return DidHe;
        }


        public static bool DidThisUserCreateAnInternationalLicense(int UserID)
        {
            bool DidHe = false;

            var (connection, command) = clsDataAcessSettings.CreateCommand(
                "SELECT COUNT(*) FROM InternationalLicenses WHERE CreatedByUserID = @UserID;");

            command.Parameters.AddWithValue("@UserID", UserID);

            try
            {
                connection.Open();

                DidHe = Convert.ToInt32(command.ExecuteScalar()) > 0;
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error checking if user ID ({UserID}) created an international license.", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return DidHe;
        }


        public static bool DidThisUserCreateALicense(int UserID)
        {
            bool DidHe = false;

            var (connection, command) = clsDataAcessSettings.CreateCommand(
                "SELECT COUNT(*) FROM Licenses WHERE CreatedByUserID = @UserID;");

            command.Parameters.AddWithValue("@UserID", UserID);

            try
            {
                connection.Open();

                DidHe = Convert.ToInt32(command.ExecuteScalar()) > 0;
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error checking if user ID ({UserID}) created a license.", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return DidHe;
        }


        public static bool DidThisUserCreateATestAppointment(int UserID)
        {
            bool DidHe = false;

            var (connection, command) = clsDataAcessSettings.CreateCommand(
                "SELECT COUNT(*) FROM TestAppointments WHERE CreatedByUserID = @UserID;");

            command.Parameters.AddWithValue("@UserID", UserID);

            try
            {
                connection.Open();

                DidHe = Convert.ToInt32(command.ExecuteScalar()) > 0;
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error checking if user ID ({UserID}) created a test appointment.", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return DidHe;
        }


        public static bool DidThisUserCreateATest(int UserID)
        {
            bool DidHe = false;

            var (connection, command) = clsDataAcessSettings.CreateCommand(
                "SELECT COUNT(*) FROM Tests WHERE CreatedByUserID = @UserID;");

            command.Parameters.AddWithValue("@UserID", UserID);

            try
            {
                connection.Open();

                DidHe = Convert.ToInt32(command.ExecuteScalar()) > 0;
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error checking if user ID ({UserID}) created a test.", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return DidHe;
        }

        #endregion


        #region Get All

        public static DataTable GetAllUsers()
        {
            DataTable dtUsers = new DataTable();

            var (connection, command) = clsDataAcessSettings.CreateCommand(
                "SELECT * FROM vw_Users;");

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                dtUsers.Load(reader);
            }
            catch (Exception ex)
            {
                Logger.LogError("Error retrieving all users.", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return dtUsers;
        }

        #endregion

    }
}