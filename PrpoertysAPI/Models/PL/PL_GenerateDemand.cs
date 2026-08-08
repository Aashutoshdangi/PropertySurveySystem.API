using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace PrpoertysAPI.Models.PL
{
    public class PL_GenerateDemand
    {
        public int Ind { get; set; } = 0;
        public int CompanyID { get; set; } = 0;
        public int PropertyNo { get; set; } = 0;
        public int YearID { get; set; } = 0;

        public int UserID { get; set; } = 0;
        public int ZoneID { get; set; } = 0;
        public int WardNo { get; set; } = 0;
        public int ColonyID { get; set; } = 0;
        public string ColonyNameHindi { get; set; } = "";
        public string ColonyName { get; set; } = "";
        public int PropertyTypeID { get; set; } = 0;
        public int CategoryID { get; set; } = 0;

     
     
    }
}