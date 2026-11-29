using BL;
using System.Data;

public class clsCountry
{
    public int ID { get; set; }

    public string CountryName { get; set; } = string.Empty;

    public enMode enMode { get; set; }

    public clsCountry(string countryName)
    {
        this.ID = -1;
        this.CountryName = countryName;
        this.enMode = enMode.New;
        
    }

    private clsCountry(int ID, string countryName)
    {
        this.ID = ID;
        this.CountryName = countryName;
        this.enMode = enMode.Update;
    }

    private bool _AddNewCountry()
    {
        this.ID = DAL.CountryData.AddCountry(CountryName);

        return this.ID > 0;
    }

    private bool _UpdateCountry()
    {
        return DAL.CountryData.UpdateCountry(
            this.ID,
            this.CountryName
        );
    }

    public static clsCountry? FindByID(int ID)
    {
        string countryName = "";

        if (DAL.CountryData.GetCountryInfoByID(ID, ref countryName))
        {
            return new clsCountry(ID, countryName);
        }

        return null;
    }

    public static clsCountry? FindByName(string countryName)
    {
        int ID = -1;

        if (DAL.CountryData.GetCountryInfoByName(countryName, ref ID))
        {
            return new clsCountry(ID, countryName);
        }

        return null;
    }

    public static bool DeleteCountry(int ID)
    {
        return DAL.CountryData.DeleteCountry(ID);
    }

    public static DataTable GetAllCountries()
    {
        return DAL.CountryData.GetAllCountries();
    }

    public bool Save()
    {
        switch (this.enMode)
        {
            case enMode.New:

                if (_AddNewCountry())
                {
                    this.enMode = enMode.Update;
                    return true;
                }

                return false;

            case enMode.Update:

                return _UpdateCountry();
        }

        return false;
    }
}