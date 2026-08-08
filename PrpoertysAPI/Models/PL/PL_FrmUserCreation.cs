using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace PrpoertysAPI.Models.PL
{
    public class PL_FrmUserCreation
    {
        public int Ind { get; set; } 
        public int CompanyID { get; set; }
        public int UserType { get; set; }
        public int UserID { get; set; }
        public DataTable UserRightsDt { get; set; } = new DataTable();
        public bool IsActive { get; set; } = false;

        public string UserName { get; set; } = "";

        public string UserMobileNo { get; set; } = "";
        public string UserOtp { get; set; } = "";
    }
}