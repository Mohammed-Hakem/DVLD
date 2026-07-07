using DVLD_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BusinessLayer
{
    public class clsCountriesBusinessLayer
    {

        public static DataTable GetAllCountries()
        {
            DataTable dt = new DataTable();
            dt = clsContriesDataAccessLayer.GetAllCountries();

            return dt;
        }

    }
}
