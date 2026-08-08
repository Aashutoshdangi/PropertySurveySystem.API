using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace PrpoertysAPI.Models
{
    public abstract class ClsCon
    {

        static SqlConnection con;
        public static SqlCommand cmd;
        public static SqlDataAdapter da;

        public static SqlConnection SqlConn()
        {

            con = new SqlConnection(ConfigurationManager.ConnectionStrings["Con"].ConnectionString);
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            return con;
        }
    }
}