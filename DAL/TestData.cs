using Microsoft.Data.SqlClient;
using System.Data;

namespace DAL
{
    public class TestData
    {


        #region Add

        public static int AddTest(
            int testAppointmentID,
            bool testResult,
            string? notes,
            int createdByUserID)
        {
            int testID = -1;

            var (connection, command) = clsDataAcessSettings.CreateCommand(
                @"INSERT INTO Tests
              (
                  TestAppointmentID,
                  TestResult,
                  Notes,
                  CreatedByUserID
              )
              VALUES
              (
                  @TestAppointmentID,
                  @TestResult,
                  @Notes,
                  @CreatedByUserID
              );

              SELECT SCOPE_IDENTITY();");

            command.Parameters.AddWithValue(
                "@TestAppointmentID", testAppointmentID);

            command.Parameters.AddWithValue(
                "@TestResult", testResult);

            command.Parameters.AddWithValue(
                "@Notes", (object?)notes ?? DBNull.Value);

            command.Parameters.AddWithValue(
                "@CreatedByUserID", createdByUserID);

            try
            {
                using (connection)
                using (command)
                {
                    connection.Open();

                    testID = Convert.ToInt32(command.ExecuteScalar());
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error adding test for appointment ID ({testAppointmentID}).", ex);
                throw;
            }

            return testID;
        }

        #endregion

        #region Delete

        public static bool DeleteTest(int testID)
        {
            bool deleted = false;

            var (connection, command) = clsDataAcessSettings.CreateCommand(
                @"DELETE FROM Tests
              WHERE TestID = @TestID");

            command.Parameters.AddWithValue("@TestID", testID);

            try
            {
                using (connection)
                using (command)
                {
                    connection.Open();

                    deleted = command.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error deleting test ID ({testID}).", ex);
                throw;
            }

            return deleted;
        }

        #endregion

        #region Update

        public static bool UpdateTest(
            int testID,
            int testAppointmentID,
            bool testResult,
            string? notes,
            int createdByUserID)
        {
            bool updated = false;

            var (connection, command) = clsDataAcessSettings.CreateCommand(
                @"UPDATE Tests
              SET TestAppointmentID = @TestAppointmentID,
                  TestResult = @TestResult,
                  Notes = @Notes,
                  CreatedByUserID = @CreatedByUserID
              WHERE TestID = @TestID");

            command.Parameters.AddWithValue("@TestID", testID);

            command.Parameters.AddWithValue(
                "@TestAppointmentID", testAppointmentID);

            command.Parameters.AddWithValue(
                "@TestResult", testResult);

            command.Parameters.AddWithValue(
                "@Notes", (object?)notes ?? DBNull.Value);

            command.Parameters.AddWithValue(
                "@CreatedByUserID", createdByUserID);

            try
            {
                using (connection)
                using (command)
                {
                    connection.Open();

                    updated = command.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error updating test ID ({testID}).", ex);
                throw;
            }

            return updated;
        }

        #endregion

        #region Get By ID

        public static bool GetTestByTestID(
            int testID,
            ref int testAppointmentID,
            ref bool testResult,
            ref string? notes,
            ref int createdByUserID)
        {
            bool found = false;

            var (connection, command) = clsDataAcessSettings.CreateCommand(
                @"SELECT
                  TestAppointmentID,
                  TestResult,
                  Notes,
                  CreatedByUserID
              FROM Tests
              WHERE TestID = @TestID");

            command.Parameters.AddWithValue("@TestID", testID);

            try
            {
                using (connection)
                using (command)
                {
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            testAppointmentID =
                                Convert.ToInt32(reader["TestAppointmentID"]);

                            testResult =
                                Convert.ToBoolean(reader["TestResult"]);

                            notes =
                                reader["Notes"] == DBNull.Value
                                    ? null
                                    : reader["Notes"].ToString();

                            createdByUserID =
                                Convert.ToInt32(reader["CreatedByUserID"]);

                            found = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error retrieving test by test ID ({testID}).", ex);
                throw;
            }

            return found;
        }

        public static bool GetTestByAppointmentID(
      int testAppointmentID,
      ref int testID,
      ref bool testResult,
      ref string? notes,
      ref int createdByUserID)
        {
            bool found = false;

            var (connection, command) = clsDataAcessSettings.CreateCommand(
                @"SELECT *
          FROM Tests
          WHERE TestAppointmentID = @TestAppointmentID");

            command.Parameters.AddWithValue(
                "@TestAppointmentID",
                testAppointmentID);

            try
            {
                using (connection)
                using (command)
                {
                    connection.Open();

                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            found = true;

                            testID = (int)reader["TestID"];
                            testResult = (bool)reader["TestResult"];
                            notes = reader["Notes"] == DBNull.Value
                                ? null
                                : (string)reader["Notes"];
                            createdByUserID = (int)reader["CreatedByUserID"];
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error retrieving test by appointment ID ({testAppointmentID}).", ex);
                throw;
            }
            finally
            {
                connection.Dispose();
            }

            return found;
        }

        public static (bool found, int testID) GetTestIDByAppointmentID(int testAppointmentID)
        {
            bool found = false;
            int testID = -1;

            var (connection, command) = clsDataAcessSettings.CreateCommand(
                @"SELECT TestID
          FROM Tests
          WHERE TestAppointmentID = @TestAppointmentID");

            command.Parameters.AddWithValue("@TestAppointmentID", testAppointmentID);

            try
            {
                using (connection)
                using (command)
                {
                    connection.Open();

                    var reader = command.ExecuteReader();

                    if (reader.Read())
                    {
                        found = true;
                        testID = (int)reader["TestID"];
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error retrieving test ID by appointment ID ({testAppointmentID}).", ex);
                throw;
            }

            return (found, testID);
        }

        #endregion

        public static int GetFailedTrialsByLocalDrivingIdAndTypes(
            int localDrivingID,
            int testTypeID)
        {
            int trials = 0;

            var (connection, command) = clsDataAcessSettings.CreateCommand(
                @"SELECT COUNT(*) AS Trials
          FROM TestAppointments
          INNER JOIN Tests
              ON Tests.TestAppointmentID = TestAppointments.TestAppointmentID
          WHERE TestAppointments.LocalDrivingLicenseApplicationID = @LocalDrivingID
            AND TestAppointments.TestTypeID = @TestTypeID
            AND Tests.TestResult = 0");

            command.Parameters.AddWithValue("@LocalDrivingID", localDrivingID);
            command.Parameters.AddWithValue("@TestTypeID", testTypeID);

            try
            {

                connection.Open();
                trials = Convert.ToInt32(command.ExecuteScalar());

            }
            catch (Exception ex)
            {
                Logger.LogError($"Error retrieving failed trials for local driving ID ({localDrivingID}) and test type ID ({testTypeID}).", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return trials;
        }

        #region Get All

        public static DataTable GetAllTests()
        {
            DataTable dataTable = new DataTable();

            var (connection, command) = clsDataAcessSettings.CreateCommand(
                @"SELECT
                  TestID,
                  TestAppointmentID,
                  TestResult,
                  Notes,
                  CreatedByUserID
              FROM Tests");

            try
            {
                using (connection)
                using (command)
                {
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        dataTable.Load(reader);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("Error retrieving all tests.", ex);
                throw;
            }

            return dataTable;
        }

        #endregion
    }


}