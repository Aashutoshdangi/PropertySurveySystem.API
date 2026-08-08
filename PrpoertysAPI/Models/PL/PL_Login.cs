using System;

namespace PrpoertysAPI.Models.PL
{
    public class PL_Login
    {
        public int Ind { get; set; }
        public int CompanyID { get; set; }
        public Int64 MobileNo { get; set; }
        public int OTP { get; set; }
        public int UserType { get; set; }
        public bool IsWebsite { get; set; } = false;

    }
}