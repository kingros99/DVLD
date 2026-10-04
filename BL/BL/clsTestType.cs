using DAL;
using System.ComponentModel;
using System.Data;

public enum enTestType
{
    [Description("Vision Test")]
    VisionTest = 1,

    [Description("Written Theory Test")]
    WrittenTheoryTest = 2,

    [Description("Practical Street Test")]
    PracticalStreetTest = 3
}

namespace BL


{
    public class clsTestType
    {

        public int ID;

        public string Title;

        public string Description;

        public decimal Fees;

        public enMode mode;
        private clsTestType(int ID, string Title, string Description, decimal Fees)
        {
            this.ID = ID;
            this.Title = Title;
            this.Description = Description;
            this.Fees = Fees;
            mode = enMode.Update;
        }
        public clsTestType(string Title, string Description, decimal Fees)
        {
            ID = -1;
            this.Title = Title;
            this.Description = Description;
            this.Fees = Fees;
            mode = enMode.New;
        }


        public static clsTestType GetTestTypeByID(int ID)
        {
            string title = "", Description = "";
            decimal fees = 0;

            if (TestsTypeData.GetTestTypeByID(ID, ref title, ref Description, ref fees))
            {
                return new clsTestType(ID, title, Description, fees);
            }
            return null;
        }

        public clsValidationResult Update()
        {
            var result = new clsValidationResult();

            if (DoesTitleExists(Title, ID))
            {
                result.AddError("Title Already Exists Please Put a unique TestType");
                return result;

            }
            if (!TestsTypeData.UpdateTestType(ID, Title, Description, Fees))
            {
                result.AddError("Problem With DB..");
            }
            return result;

        }

        public static bool DoesTitleExists(string title, int ID = -1)
        {
            return TestsTypeData.DoesTitleExits(title, ID);
        }

        public static decimal GetTestTypeFees(enTestType testTypeID)
        {
            return TestsTypeData.GetTestTypeFeesByID((int)testTypeID);
        }

        public static DataTable GetAllTestTypes()
        {
            return TestsTypeData.GetAllTestTypes();
        }
         



        public clsValidationResult Save()
        {
            switch (mode)
            {
                case enMode.Update:
                    return Update();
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
