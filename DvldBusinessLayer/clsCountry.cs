using DvldDataAccessLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DvldBusinessLayer
{
    public class clsCountry
    {
        public int CountryID { get; set; }
        public string CountryName { get; set; }
        public static string GetCountryNameById(int CountryID)
        {
            return clsCountryData.GetCountryNameById(CountryID);
        }
    }
}
