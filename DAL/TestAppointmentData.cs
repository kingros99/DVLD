using System.Data;

namespace DAL
{
    public static class TestAppointmentsData
    {
        #region Get

        public static bool GetTestAppointmentByID(
            int testAppointmentID,
            ref int testTypeID,
            ref int localDrivingLicenseApplicationID,
            ref DateTime appointmentDate,
            ref decimal paidFees,
            ref int createdByUserID,
            ref bool isLocked,
            ref int? retakeTestApplicationID)
        {
            bool found = false;

            var (connection, command) = clsDataAcessSettings.CreateCommand(
                @"SELECT *
                  FROM TestAppointments
                  WHERE TestAppointmentID = @TestAppointmentID");

            command.Parameters.AddWithValue("@TestAppointmentID", testAppointmentID);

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

                            testTypeID = (int)reader["TestTypeID"];
                            localDrivingLicenseApplicationID =
                                (int)reader["LocalDrivingLicenseApplicationID"];
                            appointmentDate = (DateTime)reader["AppointmentDate"];
                            paidFees = (decimal)reader["PaidFees"];
                            createdByUserID = (int)reader["CreatedByUserID"];
                            isLocked = (bool)reader["IsLocked"];

                            retakeTestApplicationID =
                                reader["RetakeTestApplicationID"] == DBNull.Value
                                    ? null
                                    : (int?)reader["RetakeTestApplicationID"];
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error retrieving test appointment by ID ({testAppointmentID}).", ex);
                throw;
            }
            finally
            {
                connection.Dispose();
            }

            return found;
        }

        public static DataTable GetAllTestsByLocalApplicationIDAndTestTypeID(int localDrivingLicenseApplicationID, int testTypeID)
        {
            DataTable dt = new DataTable();

            var (connection, command) = clsDataAcessSettings.CreateCommand(
                @"SELECT TestAppointmentID,AppointmentDate,PaidFees,IsLocked
                  FROM TestAppointments
                  WHERE LocalDrivingLicenseApplicationID =
                        @LocalDrivingLicenseApplicationID
                  AND TestTypeID = @TestTypeID");

            command.Parameters.AddWithValue(
                "@LocalDrivingLicenseApplicationID",
                localDrivingLicenseApplicationID);

            command.Parameters.AddWithValue("@TestTypeID", testTypeID);

            try
            {
                using (connection)
                using (command)
                {
                    connection.Open();

                    using (var reader = command.ExecuteReader())
                    {
                        dt.Load(reader);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error retrieving test appointments for local driving license application ID ({localDrivingLicenseApplicationID}) and test type ID ({testTypeID}).", ex);
                throw;
            }
            finally
            {
                connection.Dispose();
            }

            return dt;
        }

        #endregion

        #region Add

        public static int AddTestAppointment(
            int testTypeID,
            int localDrivingLicenseApplicationID,
            decimal paidFees,
            DateTime appointmentDate,
            int createdByUserID,
            bool isLocked,
            int retakeTestApplicationID

            )
        {
            int testAppointmentID = -1;

            var (connection, command) = clsDataAcessSettings.CreateCommand(
                @"INSERT INTO TestAppointments
                  (
                      TestTypeID,
                      LocalDrivingLicenseApplicationID,
                      AppointmentDate,
                      PaidFees,
                      CreatedByUserID,
                      IsLocked,
                      RetakeTestApplicationID
                  )
                  VALUES
                  (
                      @TestTypeID,
                      @LocalDrivingLicenseApplicationID,
                      @AppointmentDate,
                      @PaidFees,
                      @CreatedByUserID,
                      @IsLocked,
                      @RetakeTestApplicationID
                  );

                  SELECT SCOPE_IDENTITY();");

            command.Parameters.AddWithValue("@TestTypeID", testTypeID);
            command.Parameters.AddWithValue(
                "@LocalDrivingLicenseApplicationID",
                localDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@AppointmentDate", appointmentDate);
            command.Parameters.AddWithValue("@PaidFees", paidFees);
            command.Parameters.AddWithValue("@CreatedByUserID", createdByUserID);
            command.Parameters.AddWithValue("@IsLocked", isLocked);
            command.Parameters.AddWithValue("@RetakeTestApplicationID", retakeTestApplicationID != -1 ? retakeTestApplicationID : DBNull.Value);

            try
            {
                using (connection)
                using (command)
                {
                    connection.Open();

                    object? result = command.ExecuteScalar();

                    if (result != null)
                        testAppointmentID = Convert.ToInt32(result);
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error adding test appointment for local driving license application ID ({localDrivingLicenseApplicationID}) and test type ID ({testTypeID}).", ex);
                throw;
            }
            finally
            {
                connection.Dispose();
            }

            return testAppointmentID;
        }

        #endregion

        #region Update

        public static bool UpdateTestAppointment(
            int testAppointmentID,
            int testTypeID,
            int localDrivingLicenseApplicationID,
            DateTime appointmentDate,
            decimal paidFees,
            int createdByUserID,
            int? retakeTestApplicationID)
        {
            bool updated = false;

            var (connection, command) = clsDataAcessSettings.CreateCommand(
                @"UPDATE TestAppointments
                  SET TestTypeID = @TestTypeID,
                      LocalDrivingLicenseApplicationID =
                          @LocalDrivingLicenseApplicationID,
                      AppointmentDate = @AppointmentDate,
                      PaidFees = @PaidFees,
                      CreatedByUserID = @CreatedByUserID,
                      RetakeTestApplicationID = @RetakeTestApplicationID
                  WHERE TestAppointmentID = @TestAppointmentID");

            command.Parameters.AddWithValue("@TestAppointmentID", testAppointmentID);
            command.Parameters.AddWithValue("@TestTypeID", testTypeID);
            command.Parameters.AddWithValue(
                "@LocalDrivingLicenseApplicationID",
                localDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@AppointmentDate", appointmentDate);
            command.Parameters.AddWithValue("@PaidFees", paidFees);
            command.Parameters.AddWithValue("@CreatedByUserID", createdByUserID);

            command.Parameters.AddWithValue(
                "@RetakeTestApplicationID",
                retakeTestApplicationID.HasValue
                    ? retakeTestApplicationID.Value
                    : DBNull.Value);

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
                Logger.LogError($"Error updating test appointment ID ({testAppointmentID}).", ex);
                throw;
            }
            finally
            {
                connection.Dispose();
            }

            return updated;
        }

        public static bool ChangeTestDate(int testAppointmentID, DateTime appointmentDate)
        {
            bool updated = false;

            var (connection, command) = clsDataAcessSettings.CreateCommand(
                @"UPDATE TestAppointments
                  SET AppointmentDate = @AppointmentDate
                  WHERE TestAppointmentID = @TestAppointmentID");

            command.Parameters.AddWithValue("@TestAppointmentID", testAppointmentID);
            command.Parameters.AddWithValue("@AppointmentDate", appointmentDate);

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
                Logger.LogError($"Error changing test date for test appointment ID ({testAppointmentID}).", ex);
                throw;
            }
            finally
            {
                connection.Dispose();
            }

            return updated;
        }

        #endregion

        #region Delete

        public static bool DeleteTestAppointment(int testAppointmentID)
        {
            bool deleted = false;

            var (connection, command) = clsDataAcessSettings.CreateCommand(
                @"DELETE FROM TestAppointments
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

                    deleted = command.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error deleting test appointment ID ({testAppointmentID}).", ex);
                throw;
            }
            finally
            {
                connection.Dispose();
            }

            return deleted;
        }

        #endregion


        #region Lock

        public static bool LockTestAppointment(int testAppointmentID)
        {
            bool locked = false;

            var (connection, command) = clsDataAcessSettings.CreateCommand(
                @"UPDATE TestAppointments
                  SET IsLocked = 1
                  WHERE TestAppointmentID = @TestAppointmentID");

            command.Parameters.AddWithValue("@TestAppointmentID", testAppointmentID);

            try
            {
                using (connection)
                using (command)
                {
                    connection.Open();

                    locked = command.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error locking test appointment ID ({testAppointmentID}).", ex);
                throw;
            }
            finally
            {
                connection.Dispose();
            }

            return locked;
        }

        public static bool LockExpiredTestAppointments()
        {
            var (connection, command) = clsDataAcessSettings.CreateCommand(
                @"UPDATE TestAppointments
          SET IsLocked = 1
          WHERE IsLocked = 0
            AND AppointmentDate < GETDATE()");

            try
            {
                using (connection)
                using (command)
                {
                    connection.Open();

                    return command.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("Error locking expired test appointments.", ex);
                throw;
            }
        } //check the Appointemnts to refresh the db and lock the time passed ones 


        #endregion

        public static (bool found, int testAppointmentID) DoesHaveUnlockedAppointmentOnType(int localDrivingLicenseApplicationID, int testTypeID)
        {
            bool found = false;
            int testAppointmentID = -1;

            var (connection, command) = clsDataAcessSettings.CreateCommand(
                @"SELECT TOP 1 TestAppointmentID
          FROM TestAppointments
          WHERE LocalDrivingLicenseApplicationID =
                @LocalDrivingLicenseApplicationID
          AND TestTypeID = @TestTypeID
          AND IsLocked = 0");

            command.Parameters.AddWithValue(
                "@LocalDrivingLicenseApplicationID",
                localDrivingLicenseApplicationID);

            command.Parameters.AddWithValue("@TestTypeID", testTypeID);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                    testAppointmentID = Convert.ToInt32(result);
                    found = true;
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error checking unlocked appointment for local driving license application ID ({localDrivingLicenseApplicationID}) and test type ID ({testTypeID}).", ex);
                throw;
            }
            finally
            {
                connection.Dispose();
            }

            return (found, testAppointmentID);
        }
        public static (bool found, int testID) DoesTestTypeHavePassedTest(int localDrivingLicenseApplicationID, int testTypeID)
        {
            bool found = false;
            int testID = -1;

            var (connection, command) = clsDataAcessSettings.CreateCommand(
                @"SELECT TOP 1 Tests.TestID
          FROM Tests
          INNER JOIN TestAppointments
              ON Tests.TestAppointmentID = TestAppointments.TestAppointmentID
          WHERE TestAppointments.TestTypeID = @TestTypeID
            AND TestAppointments.LocalDrivingLicenseApplicationID =
                @LocalDrivingLicenseApplicationID
            AND Tests.TestResult = 1");

            command.Parameters.AddWithValue("@TestTypeID", testTypeID);

            command.Parameters.AddWithValue(
                "@LocalDrivingLicenseApplicationID",
                localDrivingLicenseApplicationID);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                    testID = Convert.ToInt32(result);
                    found = true;
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error checking passed test for local driving license application ID ({localDrivingLicenseApplicationID}) and test type ID ({testTypeID}).", ex);
                throw;
            }
            finally
            {
                connection.Dispose();
            }

            return (found, testID);
        }
        public static bool DoesHaveFailedTest(
    int localDrivingLicenseApplicationID,
    int testTypeID)
        {
            bool found = false;

            var (connection, command) = clsDataAcessSettings.CreateCommand(
                @"SELECT COUNT(*)
          FROM Tests
          INNER JOIN TestAppointments
              ON Tests.TestAppointmentID = TestAppointments.TestAppointmentID
          WHERE TestAppointments.TestTypeID = @TestTypeID
            AND TestAppointments.LocalDrivingLicenseApplicationID =
                @LocalDrivingLicenseApplicationID
            AND Tests.TestResult = 0");

            command.Parameters.AddWithValue("@TestTypeID", testTypeID);

            command.Parameters.AddWithValue(
                "@LocalDrivingLicenseApplicationID",
                localDrivingLicenseApplicationID);

            try
            {
                connection.Open();

                found = Convert.ToInt32(command.ExecuteScalar()) > 0;
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error checking failed test for local driving license application ID ({localDrivingLicenseApplicationID}) and test type ID ({testTypeID}).", ex);
                throw;
            }
            finally
            {
                connection.Dispose();
            }

            return found;
        }

        public static bool IsTestAppointmentLocked(int testAppointmentID)
        {
            bool isLocked = false;

            var (connection, command) = clsDataAcessSettings.CreateCommand(
                @"SELECT IsLocked
          FROM TestAppointments
          WHERE TestAppointmentID = @TestAppointmentID");

            command.Parameters.AddWithValue("@TestAppointmentID", testAppointmentID);

            try
            {
                using (connection)
                using (command)
                {
                    connection.Open();

                    object? result = command.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                        isLocked = Convert.ToBoolean(result);
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error checking if test appointment ID ({testAppointmentID}) is locked.", ex);
                throw;
            }
            finally
            {
                connection.Dispose();
            }

            return isLocked;
        }

    }
}