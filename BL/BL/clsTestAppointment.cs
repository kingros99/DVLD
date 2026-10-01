using DAL;
using System.Data;

namespace BL
{
    public class clsTestAppointment
    {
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
                return new clsTestAppointment(appointmentID, (enTestType)testTypeID, localDrivingLicenseApplicationID, appointmentDate, paidFees, createdByUserID, isLocked, retakeTestApplicationID);
            }
            return null;
        }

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

            if (DoesHaveUnlockedAppointmentOnType(this.LocalDrivingLicenseApplicationID, (int)this.TestTypeID))
            {
                result.AddError("You already have an unlocked appointment for this test type with ID{}.");
                return result;
            }

            if (DoesTestTypeHavePassedTest(this.LocalDrivingLicenseApplicationID, (int)this.TestTypeID))
            {
                result.AddError("You have already passed this test type with a test id{}.");
                return result;
            }

            var sequenceCheckResult = CheckTestSequence(this.LocalDrivingLicenseApplicationID, this.TestTypeID);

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

            if (DoesHaveFailedTest(this.LocalDrivingLicenseApplicationID, (int)this.TestTypeID))
            {
                // create The Retake Applciation

                var retakeApplication = new clsApplication(LocalApplication.ApplicantPersonID, DateTime.Now, enApplicationType.RetakeTest, clsApplicationType.GetApplicationTypeFeesByApplicationType(enApplicationType.RetakeTest), CreatedByUserID);
                retakeApplication.Save();

                this.RetakeTestApplicationID = retakeApplication.ApplicationID;

                if (this.RetakeTestApplicationID == -1)
                {
                    result.AddError("Failed to add Retake Application.");
                    return result;
                }

                this.PaidFees += retakeApplication.PaidFees;
            }

            this.ID = TestAppointmentsData.AddTestAppointment((int)TestTypeID, LocalDrivingLicenseApplicationID, PaidFees, AppointmentDate, CreatedByUserID, IsLocked, RetakeTestApplicationID ?? -1);

            if (this.ID == -1)
            {
                result.AddError("Failed to add test appointment.");
            }

            return result;
        }

        public static bool DoesHaveUnlockedAppointmentOnType(int localDrivingLicenseApplicationID, int testTypeID)
        {
            return TestAppointmentsData.DoesHaveUnlockedAppointmentOnType(localDrivingLicenseApplicationID, testTypeID);
        }

        public static bool DoesTestTypeHavePassedTest(int localDrivingLicenseApplicationID, int testTypeID)
        {
            return TestAppointmentsData.DoesTestTypeHavePassedTest(localDrivingLicenseApplicationID, testTypeID);
        }

        public static bool DoesHaveFailedTest(int localDrivingLicenseApplicationID, int testTypeID)
        {
            return TestAppointmentsData.DoesHaveFailedTest(localDrivingLicenseApplicationID, testTypeID);
        }

        private static clsValidationResult CheckTestSequence(int ApplicantID, enTestType testTypeID) // the test u want to take
        {
            switch (testTypeID)
            {
                case enTestType.VisionTest:
                    // no checks needed for vision test, as it is the first test in the sequence
                    break;
                case enTestType.WrittenTheoryTest:
                    // Check if the applicant has passed the vision test before allowing them to take the written theory test
                    if (!DoesTestTypeHavePassedTest(ApplicantID, (int)enTestType.VisionTest))
                    {
                        return new clsValidationResult { Errors = new List<string> { "You must pass the vision test before taking the written theory test." } };
                    }
                    break;
                case enTestType.PracticalStreetTest:
                    // Check if the applicant has passed the Written Theory Test before allowing them to take the practical street test
                    if (!DoesTestTypeHavePassedTest(ApplicantID, (int)enTestType.WrittenTheoryTest))
                    {
                        return new clsValidationResult { Errors = new List<string> { "You must pass the written theory test before taking the practical street test." } };
                    }
                    break;
            }
            return new clsValidationResult();
        }


        public clsValidationResult ChangeDate(DateTime newDate)
        {
            var result = new clsValidationResult();


            if (newDate < DateTime.Now)
            {
                result.AddError("New appointment date cannot be in the past.");
                return result;
            }
            if (!TestAppointmentsData.ChangeTestDate(this.ID, newDate))
            {
                result.AddError("Failed to change the appointment date.");
            }
            ;

            return result;

        }

        public static clsValidationResult LockAppointment(int testAppointmentID)
        {

            var result = new clsValidationResult();
            if (!TestAppointmentsData.LockTestAppointment(testAppointmentID))
            {
                result.AddError("Failed to lock the appointment.");
            }
            return result;
        }

        public static DataTable GetAllAppointmentsByLocalDrivingLicenseApplicationIDandType(int localDrivingLicenseApplicationID, enTestType testType)
        {
            return TestAppointmentsData.GetAllTestsByLocalApplicationIDAndTestTypeID(localDrivingLicenseApplicationID, (int)testType);
        }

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
                        Errors = new List<string> { "Invalid mode." }
                    };
            }
        }
    }
}
