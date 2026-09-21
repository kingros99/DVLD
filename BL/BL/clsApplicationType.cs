using DAL;
using System.Data;

namespace BL
{
    public class clsApplicationType
    {
        public int ID;
        public string Title;
        public int Fees;

        public enMode mode;

        private clsApplicationType(int ID, string Title, int Fees)
        {
            this.ID = ID;
            this.Title = Title;
            this.Fees = Fees;
        }
        public clsApplicationType(string Title, int Fees)
        {
            this.Title = Title;
            this.Fees = Fees;
        }

        private clsValidationResult UpdateApplicationType()
        {
            var result = new clsValidationResult();
            if (Fees < 5)
            {
                result.AddError("You Can't set fees Less Than 5$");
                return result;
            }
            if (DoesApplicationTypeTitleExists(Title, ID))
            {
                result.AddError("This Name Already Exists..");
                return result;
            }
            if (!DAL.ApplicationsTypesData.UpdateApplicationTypeById(ID, Title, Fees))
            {
                result.AddError("Problem With saving to DB..");
            }
            return result;
        }

        public static clsApplicationType GetApplicationTypeByID(int ID)
        {
            string title = "";
            int fees = 0;
            if(ApplicationsTypesData.GetApplicationTypeInfoByID(ID,ref title,ref fees))
            {
                return new clsApplicationType(ID,title, fees);
            }
            return null;

        }


        public static bool DoesApplicationTypeTitleExists(string applicationTitle, int applicationTypeID = -1)
        {

            return DAL.ApplicationsTypesData.DoesApplicationTypeNameExist(applicationTitle, applicationTypeID);

        }

        public static DataTable GetAllApplicationTypes()
        {
            return ApplicationsTypesData.GetAllApplicationsType();
        }

        public clsValidationResult Save()
        {
            switch (mode)
            {
                case enMode.Update:
                    return UpdateApplicationType();

                case enMode.New:
                    return new clsValidationResult();

                default:
                    var result = new clsValidationResult();
                    result.AddError("Problem with saving");
                    return result;
            }

        }
    }
}
