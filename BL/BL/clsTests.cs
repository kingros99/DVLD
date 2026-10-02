using System;
using System.Data;
using DAL;
namespace BL
{
    public class clsTest
    {
        public int TestID { get; set; }
        public int TestAppointmentID { get; set; }
        public bool TestResult { get; set; }
        public string? Notes { get; set; }
        public int CreatedByUserID { get; set; }

        public enMode mode { get; set; } 

        private clsTestAppointment? _TestAppointment;
        public clsTestAppointment TestAppointment
        {
            get
            {
                if (_TestAppointment == null)
                    _TestAppointment =
                        clsTestAppointment.GetAppointmentByID(TestAppointmentID);

                return _TestAppointment;
            }
        }

        private clsUser? _CreatedByUser;
        public clsUser CreatedByUser
        {
            get
            {
                if (_CreatedByUser == null)
                    _CreatedByUser = clsUser.GetUserByID(CreatedByUserID);

                return _CreatedByUser;
            }
        }

        public clsTest(int testAppointmentID,bool testResult,string? notes,int createdByUserID)
        {
            TestID = -1;
            TestAppointmentID = testAppointmentID;
            TestResult = testResult;
            Notes = notes;
            CreatedByUserID = createdByUserID;
            mode = enMode.New;
        }

        private clsTest(int testID,int testAppointmentID,bool testResult,string? notes,int createdByUserID)
        {
            TestID = testID;
            TestAppointmentID = testAppointmentID;
            TestResult = testResult;
            Notes = notes;
            CreatedByUserID = createdByUserID;
            mode = enMode.Update;
        }

        #region Add

        private clsValidationResult _ValidateAdd()
        {
            var result = new clsValidationResult();

            var test = clsTest.GetTestIDByAppointmentID(TestAppointmentID);

            if (test.found)
            {
                result.AddError("This Test Has Alread Been Taken.");
                return result;
            }

            return result;
        }

        public clsValidationResult _AddTest()
        {
            var result = _ValidateAdd();

            if (!result.IsValid)
                return result;

            TestID = TestData.AddTest(TestAppointmentID,TestResult,Notes,CreatedByUserID);

            if (TestID == -1)
                result.AddError("Failed to add test.");

            return result;
        }

        #endregion

        #region Delete

        public static bool DeleteTest(int testID)
        {
            return TestData.DeleteTest(testID);
        }

        #endregion

        #region Update

        public clsValidationResult UpdateTest()
        {
            var result = new clsValidationResult();

            if (!TestData.UpdateTest(
                TestID,
                TestAppointmentID,
                TestResult,
                Notes,
                CreatedByUserID))
            {
                result.AddError("Failed to update test.");
            }

            return result;
        }

        #endregion

        #region Get By ID

        public static clsTest? GetTestByTestID(int testID)
        {
            int testAppointmentID = -1;
            bool testResult = false;
            string? notes = null;
            int createdByUserID = -1;

            if (!TestData.GetTestByTestID(
                testID,
                ref testAppointmentID,
                ref testResult,
                ref notes,
                ref createdByUserID))
            {
                return null;
            }

            return new clsTest(
                testID,
                testAppointmentID,
                testResult,
                notes,
                createdByUserID);
        }

        public static clsTest? GetTestByAppointmentID(int testAppointmentID)
        {
            int testID = -1;
            bool testResult = false;
            string? notes = null;
            int createdByUserID = -1;

            if (!TestData.GetTestByAppointmentID(
                testAppointmentID,
                ref testID,
                ref testResult,
                ref notes,
                ref createdByUserID))
            {
                return null;
            }

            return new clsTest(
                testID,
                testAppointmentID,
                testResult,
                notes,
                createdByUserID);
        }

        public static (bool found, int testID) GetTestIDByAppointmentID(int testAppointmentID)
        {
            return TestData.GetTestIDByAppointmentID(testAppointmentID);
        }
        
        #endregion

        #region Get All

        public static DataTable GetAllTests()
        {
            return TestData.GetAllTests();
        }

        #endregion

        #region Get Failed Trials

        public static int GetFailedTrialsByLocalDrivingIdAndTypes(int localDrivingID,int testTypeID)
        {
            return TestData.GetFailedTrialsByLocalDrivingIdAndTypes(
                localDrivingID,
                testTypeID);
        }

        #endregion


        public clsValidationResult Save()
        {
            switch (mode)
            {
                case enMode.New:
                    return _AddTest();
                case enMode.Update:
                    return UpdateTest();
                default:
                    var result = new clsValidationResult();
                    result.AddError("Invalid mode.");
                    return result;
            }
        }
    }
}