using DVDLDataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVDLBussinessLayer
{
    public class clsCountry
    {
       public int CountryID {  get; set; }
       public string CountryName { get; set; }
        static public DataTable GetAllCountries()
        {
            return clsCountryData.GetAllCountries();
        }
    }
}
