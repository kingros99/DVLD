using DAL;
using System;
using System.Collections.Generic;

namespace BL
{
    public class clsLicenseClass
    {
        public int ID { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public byte MinAge { get; set; }

        public byte DefaultValidityLength { get; set; }

        public decimal Fees { get; set; }


        public clsLicenseClass()
        {
            this.ID = -1;
            this.Name = "";
            this.Description = "";
            this.MinAge = 0;
            this.DefaultValidityLength = 0;
            this.Fees = 0;
        }


        private clsLicenseClass(
            int ID,
            string Name,
            string Description,
            byte MinAge,
            byte DefaultValidityLength,
            decimal Fees)
        {
            this.ID = ID;
            this.Name = Name;
            this.Description = Description;
            this.MinAge = MinAge;
            this.DefaultValidityLength = DefaultValidityLength;
            this.Fees = Fees;
        }


        public static clsLicenseClass GetLicenseClassByID(int ID)
        {
            string ClassName = "";
            string ClassDescription = "";
            byte MinimumAllowedAge = 0;
            byte DefaultValidityLength = 0;
            decimal ClassFees = 0;

            if (LicenseClassesData.GetLicenseClassByID(
                ID,
                ref ClassName,
                ref ClassDescription,
                ref MinimumAllowedAge,
                ref DefaultValidityLength,
                ref ClassFees))
            {
                return new clsLicenseClass(
                    ID,
                    ClassName,
                    ClassDescription,
                    MinimumAllowedAge,
                    DefaultValidityLength,
                    ClassFees
                );
            }

            return null;
        }


        public static byte GetMinumumAgeOfLicenseClassByID(int LicenseClassID)
        {
            return LicenseClassesData.GetMinumumAgeOfLicenseClassByID(
                LicenseClassID);
        }


        public static decimal GetPriceOfLicenseClassByID(int LicenseClassID)
        {
            return LicenseClassesData.GetFeesOfLicenseClassByID(
                LicenseClassID);
        }


        public static System.Data.DataTable GetAllLicenseClasses()
        {
            return LicenseClassesData.GetAllLicenseClasses();
        }
    }
}