using DAL;
using System.Data;

namespace BL
{
    public class clsTestAppointment
    {
        #region Properties

        public int ID { get; set; }

        public enTestType TestTypeID { get; set; }

        private clsTestType? _testType;

        public clsTestType testType
        {
            get
            {
                if (_testType == null)
                {
                    _testType = clsTestType.GetTestTypeByID((int)TestTypeID);
                }

                return _testType;
            }
        }

        public int LocalDrivingLicenseApplicationID { get; set; }

        private clsLocalDrivingLicenseApplications? _LocalApplication;

        public clsLocalDrivingLicenseApplications LocalApplication
        {
            get
            {
                if (_LocalApplication == null)
                {
                    _LocalApplication =
                        clsLocalDrivingLicenseApplications
                        .GetLocaldrivingLicenseApplicationByID(
                            LocalDrivingLicenseApplicationID);
                }

                return _LocalApplication;
            }
        }

        public DateTime AppointmentDate { get; set; }

        public decimal PaidFees;

        public int CreatedByUserID { get; set; }

        private clsUser? _CreatedByUser;

        public clsUser CreatedByUser
        {
            get
            {
                if (_CreatedByUser == null)
                {
                    _CreatedByUser = clsUser.GetUserByID(CreatedByUserID);
                }

                return _CreatedByUser;
            }
        }

        public bool IsLocked { get; set; }

        public int? RetakeTestApplicationID { get; set; }

        public enMode Mode { get; private set; }

        #endregion


        #region Constructors

        public clsTestAppointment(
            enTestType testTypeID,
            int localDrivingLicenseApplicationID,
            DateTime appointmentDate,
            decimal paidFees,
            int createdByUserID)
        {
            ID = -1;
            TestTypeID = testTypeID;
            LocalDrivingLicenseApplicationID = localDrivingLicenseApplicationID;
            AppointmentDate = appointmentDate;
            PaidFees = paidFees;
            CreatedByUserID = createdByUserID;
            IsLocked = false;
            RetakeTestApplicationID = null;
            Mode = enMode.New;
        }

        private clsTestAppointment(
            int id,
            enTestType testTypeID,
            int localDrivingLicenseApplicationID,
            DateTime appointmentDate,
            decimal paidFees,
            int createdByUserID,
            bool isLocked,
            int? retakeTestApplicationID)
        {
            ID = id;
            TestTypeID = testTypeID;
            LocalDrivingLicenseApplicationID = localDrivingLicenseApplicationID;
            AppointmentDate = appointmentDate;
            PaidFees = paidFees;
            CreatedByUserID = createdByUserID;
            IsLocked = isLocked;
            RetakeTestApplicationID = retakeTestApplicationID;
            Mode = enMode.Update;
        }

        #endregion


        #region Get By ID

        public static clsTestAppointment? GetAppointmentByID(int appointmentID)
        {
            int testTypeID = -1;
            int localDrivingLicenseApplicationID = -1;
            DateTime appointmentDate = DateTime.MinValue;
            decimal paidFees = 0;
            int createdByUserID = -1;
            bool isLocked = false;
            int? retakeTestApplicationID = null;

            if (TestAppointmentsData.GetTestAppointmentByID(
                appointmentID,
                ref testTypeID,
                ref localDrivingLicenseApplicationID,
                ref appointmentDate,
                ref paidFees,
                ref createdByUserID,
                ref isLocked,
                ref retakeTestApplicationID))
            {
                return new clsTestAppointment(
                    appointmentID,
                    (enTestType)testTypeID,
                    localDrivingLicenseApplicationID,
                    appointmentDate,
                    paidFees,
                    createdByUserID,
                    isLocked,
                    retakeTestApplicationID);
            }

            return null;
        }

        #endregion


        #region Add

        private clsValidationResult _ValidateAdd()
        {
            var result = new clsValidationResult();

            if (this.AppointmentDate < DateTime.Now)
            {
                result.AddError("Appointment date cannot be in the past.");
                return result;
            }

            if (this.PaidFees < 0)
            {
                result.AddError("Paid fees cannot be negative.");
                return result;
            }

            var checkUnLockedAppointmentOnType =
                DoesHaveUnlockedAppointmentOnType(
                    this.LocalDrivingLicenseApplicationID,
                    (int)this.TestTypeID);

            if (checkUnLockedAppointmentOnType.isFound)
            {
                result.AddError(
                    $"You already have an unlocked appointment for this test type with ID {checkUnLockedAppointmentOnType.AppointmentID}.");
                return result;
            }

            var checkIfTestPassed =
                DoesTestTypeHavePassedTest(
                    this.LocalDrivingLicenseApplicationID,
                    (int)this.TestTypeID);

            if (checkIfTestPassed.isFound)
            {
                result.AddError(
                    $"You have already passed this test type with a test id {checkIfTestPassed.TestID}.");
                return result;
            }

            var sequenceCheckResult =
                CheckTestSequence(
                    this.LocalDrivingLicenseApplicationID,
                    this.TestTypeID);

            if (!sequenceCheckResult.IsValid)
            {
                result.Errors.AddRange(sequenceCheckResult.Errors);
                return result;
            }

            return result;
        }

        private clsValidationResult _AddTestAppointment()
        {
            var result = _ValidateAdd();

            if (!result.IsValid)
            {
                return result;
            }

            if (DoesHaveFailedTest(
                this.LocalDrivingLicenseApplicationID,
                (int)this.TestTypeID))
            {
                var retakeApplication = new clsApplication(
                    LocalApplication.ApplicantPersonID,
                    DateTime.Now,
                    enApplicationType.RetakeTest,
                    clsApplicationType.GetApplicationTypeFeesByApplicationType(
                        enApplicationType.RetakeTest),
                    CreatedByUserID);

                retakeApplication.Save();

                this.RetakeTestApplicationID =
                    retakeApplication.ApplicationID;

                if (this.RetakeTestApplicationID == -1)
                {
                    result.AddError("Failed to add Retake Application.");
                    return result;
                }
            }

            this.ID = TestAppointmentsData.AddTestAppointment(
                (int)TestTypeID,
                LocalDrivingLicenseApplicationID,
                PaidFees,
                AppointmentDate,
                CreatedByUserID,
                IsLocked,
                RetakeTestApplicationID ?? -1);

            if (this.ID == -1)
            {
                result.AddError("Failed to add test appointment.");
            }

            return result;
        }

        #endregion


        #region Validation Helpers

        public static (bool isFound, int AppointmentID)
            DoesHaveUnlockedAppointmentOnType(
                int localDrivingLicenseApplicationID,
                int testTypeID)
        {
            return TestAppointmentsData
                .DoesHaveUnlockedAppointmentOnType(
                    localDrivingLicenseApplicationID,
                    testTypeID);
        }

        public static (bool isFound, int TestID)
            DoesTestTypeHavePassedTest(
                int localDrivingLicenseApplicationID,
                int testTypeID)
        {
            return TestAppointmentsData
                .DoesTestTypeHavePassedTest(
                    localDrivingLicenseApplicationID,
                    testTypeID);
        }

        public static bool DoesHaveFailedTest(
            int localDrivingLicenseApplicationID,
            int testTypeID)
        {
            return TestAppointmentsData.DoesHaveFailedTest(
                localDrivingLicenseApplicationID,
                testTypeID);
        }

        private static clsValidationResult CheckTestSequence(
            int ApplicantID,
            enTestType testTypeID)
        {
            switch (testTypeID)
            {
                case enTestType.VisionTest:
                    break;

                case enTestType.WrittenTheoryTest:

                    if (!DoesTestTypeHavePassedTest(
                        ApplicantID,
                        (int)enTestType.VisionTest).isFound)
                    {
                        return new clsValidationResult
                        {
                            Errors = new List<string>
                            {
                                "You must pass the vision test before taking the written theory test."
                            }
                        };
                    }

                    break;

                case enTestType.PracticalStreetTest:

                    if (!DoesTestTypeHavePassedTest(
                        ApplicantID,
                        (int)enTestType.WrittenTheoryTest).isFound)
                    {
                        return new clsValidationResult
                        {
                            Errors = new List<string>
                            {
                                "You must pass the written theory test before taking the practical street test."
                            }
                        };
                    }

                    break;
            }

            return new clsValidationResult();
        }

        #endregion


        #region Delete

        public static clsValidationResult DeleteAppointmentById(
            int appointmentID)
        {
            // first check if it is not locked and then ceck for a retake application if there

            var result = new clsValidationResult();

            clsTestAppointment appointmentToDelete = clsTestAppointment.GetAppointmentByID(appointmentID);

            if (appointmentToDelete == null)
            {
                result.AddError("appointment not Found");
                return result;
            }
            if (appointmentToDelete.RetakeTestApplicationID != null)//delete it's retake application
            {
                clsApplication.DeleteApplicationByID((int)appointmentToDelete.RetakeTestApplicationID);
            }

            if (TestAppointmentsData.IsTestAppointmentLocked(appointmentID)) //delete its Test
            {
                clsTest.DeleteTest(clsTest.GetTestIDByAppointmentID(appointmentID).testID);
            }

            TestAppointmentsData.DeleteTestAppointment(appointmentID);


            return result;
        }

        #endregion


        #region Update

        public clsValidationResult ChangeDate(DateTime newDate)
        {
            var result = new clsValidationResult();

            if (newDate < DateTime.Now)
            {
                result.AddError(
                    "New appointment date cannot be in the past.");
                return result;
            }

            if (!TestAppointmentsData.ChangeTestDate(
                this.ID,
                newDate))
            {
                result.AddError(
                    "Failed to change the appointment date.");
            }

            return result;
        }

        public static clsValidationResult LockAppointment(
            int testAppointmentID)
        {
            var result = new clsValidationResult();

            if (!TestAppointmentsData.LockTestAppointment(
                testAppointmentID))
            {
                result.AddError("Failed to lock the appointment.");
            }

            return result;
        }

        #endregion


        #region Get All

        public static DataTable
            GetAllAppointmentsByLocalDrivingLicenseApplicationIDandType(
                int localDrivingLicenseApplicationID,
                enTestType testType)
        {
            return TestAppointmentsData
                .GetAllTestsByLocalApplicationIDAndTestTypeID(
                    localDrivingLicenseApplicationID,
                    (int)testType);
        }

        #endregion


        #region Save

        public clsValidationResult Save()
        {
            switch (Mode)
            {
                case enMode.New:
                    return _AddTestAppointment();

                case enMode.Update:
                    return new clsValidationResult();

                default:
                    return new clsValidationResult
                    {
                        Errors = new List<string>
                        {
                            "Invalid mode."
                        }
                    };
            }
        }

        #endregion
    }
}