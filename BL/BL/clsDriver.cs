using DAL;
using System.Data;
using System.Xml.Linq;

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

        public clsDriver( int personID, int createdByUserID, DateTime createdTime)
        {
            DriverID = -1;
            PersonID = personID;
            CreatedByUserID = createdByUserID;
            CreatedTime = createdTime;
            mode = enMode.New;
        }
        private clsDriver(int driverID, int personID, int createdByUserID, DateTime createdTime)
        {
            DriverID = driverID;
            PersonID = personID;
            CreatedByUserID = createdByUserID;
            CreatedTime = createdTime;
            mode = enMode.Update;
        }

        private  clsValidationResult _AddDriver(int personID, int createdByUserID, DateTime createdTime)
        {
            var result = new clsValidationResult();
            this.DriverID = DAL.DriversData.AddNewDriver(personID, createdByUserID, createdTime);
            if (DriverID == -1)
            {
               result.AddError("Failed to add new driver.");
            }
            return result;
        }

        public static clsValidationResult DeleteDriverByID(int driverID)
        {
            var result = new clsValidationResult();
            if (!DAL.DriversData.DeleteDriver(driverID))
            {
                result.AddError("Failed to delete driver.");
            }
            return result;
        }

        public static clsDriver? GetDriverByID(int driverID)
        {
            int personID = -1;
            int createdByUserID = -1;
            DateTime createdTime = DateTime.MinValue;
            if (DAL.DriversData.GetDriverByID(driverID, ref personID, ref createdByUserID, ref createdTime))
                return new clsDriver(driverID, personID, createdByUserID, createdTime);
            return null;
        }

        public static (bool isFound , int driverID) DoesPersonHasDriver(int personID)
        {
            return DAL.DriversData.GetDriverIDByPersonID(personID);
        }

        public static DataTable GetAllDrivers()
        {
            return DriversData.GetAllDrivers();
        }

        public clsValidationResult Save()
        {
           switch(mode)
           {
               case enMode.New:
                   return _AddDriver(PersonID, CreatedByUserID, CreatedTime);
               case enMode.Update:
                   // Implementation for updating driver
                   break;
           }
           return new clsValidationResult();
        }


    }
}
