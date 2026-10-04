using DAL;
using System.Data;

namespace BL
{
    public class clsDriver
    {
        public int DriverID { get; set; }

        public int PersonID { get; set; }

        private clsPerson? _Person;

        public clsPerson Person
        {
            get
            {
                if (_Person == null)
                    _Person = clsPerson.GetPersonByID(PersonID);

                return _Person;
            }
        }

        public int CreatedByUserID { get; set; }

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

        public DateTime CreatedTime { get; set; }

        public enMode mode;


        public clsDriver(
            int personID,
            int createdByUserID,
            DateTime createdTime)
        {
            DriverID = -1;
            PersonID = personID;
            CreatedByUserID = createdByUserID;
            CreatedTime = createdTime;
            mode = enMode.New;
        }

        private clsDriver(
            int driverID,
            int personID,
            int createdByUserID,
            DateTime createdTime)
        {
            DriverID = driverID;
            PersonID = personID;
            CreatedByUserID = createdByUserID;
            CreatedTime = createdTime;
            mode = enMode.Update;
        }


        #region Add

        private clsValidationResult _AddDriver()
        {
            var result = ValidateFields();

            if (!result.IsValid)
                return result;

            result = ValidateBusiness();

            if (!result.IsValid)
                return result;

            DriverID = DriversData.AddNewDriver(
                PersonID,
                CreatedByUserID,
                CreatedTime);

            if (DriverID == -1)
            {
                result.AddError("Failed to add new driver.");
            }

            return result;
        }

        #endregion


        #region Validation

        private clsValidationResult ValidateFields()
        {
            var result = new clsValidationResult();

            if (PersonID <= 0)
            {
                result.AddError("Person is required.");
            }

            if (CreatedByUserID <= 0)
            {
                result.AddError("Created By User is required.");
            }

            if (CreatedTime == DateTime.MinValue)
            {
                result.AddError("Created Time is required.");
            }
            else if (CreatedTime > DateTime.Now)
            {
                result.AddError("Created Time cannot be in the future.");
            }

            return result;
        }


        private clsValidationResult ValidateBusiness()
        {
            var result = new clsValidationResult();

            // PersonID and CreatedByUserID are foreign keys.
            // Their existence is validated by the database.
            // No separate database trip is needed before adding the driver.

            return result;
        }

        #endregion


        #region Delete

        public static clsValidationResult DeleteDriverByID(int driverID)
        {
            var result = new clsValidationResult();

            if (!DriversData.DeleteDriver(driverID))
            {
                result.AddError("Failed to delete driver.");
            }

            return result;
        }

        #endregion


        #region Get

        public static clsDriver? GetDriverByID(int driverID)
        {
            int personID = -1;
            int createdByUserID = -1;
            DateTime createdTime = DateTime.MinValue;

            if (DriversData.GetDriverByID(
                driverID,
                ref personID,
                ref createdByUserID,
                ref createdTime))
            {
                return new clsDriver(
                    driverID,
                    personID,
                    createdByUserID,
                    createdTime);
            }

            return null;
        }


        public static (bool isFound, int driverID) IsPersonIsADriver(int personID)
        {
            return DriversData.GetDriverIDByPersonID(personID);
        }


        public static int GetPersonIDByDriverID(int driverID)
        {
            return DriversData.GetPersonIDByDriverID(driverID);
        }


        public static DataTable GetAllDrivers()
        {
            return DriversData.GetAllDrivers();
        }

        #endregion


        #region Save

        public clsValidationResult Save()
        {
            switch (mode)
            {
                case enMode.New:
                    return _AddDriver();

                case enMode.Update:
                    // Implementation for updating driver
                    break;
            }

            return new clsValidationResult();
        }

        #endregion
    }
}