using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace PrpoertysAPI.Models.PL
{
    public class PL_ApartmentMaster
    {

        public int Ind { get; set; } = 0;
        public int CompanyID { get; set; } = 0;
        public int UserID { get; set; } = 0;

        public int YearID { get; set; } = 0;
        public string ApartmentName { get; set; } = "";
        public int ZoneID { get; set; } = 0;
        public int WardNo { get; set; } = 0;
        public int ApartNoOfFloors { get; set; } = 0;
        public int ApartID { get; set; } = 0;
        public decimal TotalApartArea { get; set; } = 0;



    }
}