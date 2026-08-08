using PrpoertysAPI.Models.PL;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace PrpoertysAPI.Models.DL
{
    public class DL_GenerateDemand
    {
        SqlConnection con = new SqlConnection();
        DataSet dsData;
        DataTable dtdata;
     

        internal DataTable DemandGenerate(PL_GenerateDemand obj)
        {
            try
            {
             
                ClsCon.cmd = new SqlCommand();
                ClsCon.cmd.CommandType = CommandType.StoredProcedure;
                ClsCon.cmd.CommandType = CommandType.StoredProcedure;
                ClsCon.cmd.CommandText = "SPPropertyDemandCreation";
                ClsCon.cmd.CommandTimeout = 0;
                ClsCon.cmd.Parameters.AddWithValue("@Ind", obj.Ind);
                ClsCon.cmd.Parameters.AddWithValue("@CompanyID", obj.CompanyID);
                ClsCon.cmd.Parameters.AddWithValue("@WardNo", obj.WardNo);
                ClsCon.cmd.Parameters.AddWithValue("@ColonyID", obj.ColonyID);
                ClsCon.cmd.Parameters.AddWithValue("@UserID", obj.UserID);

                ClsCon.cmd.Parameters.AddWithValue("@PropertyNo", obj.PropertyNo);
                ClsCon.cmd.Parameters.AddWithValue("@SurveyID", obj.CategoryID);

                con = ClsCon.SqlConn();

                ClsCon.cmd.Connection = con;
                dtdata = new DataTable();
                ClsCon.da = new SqlDataAdapter(ClsCon.cmd);
                ClsCon.da.Fill(dtdata);
            }
            catch (Exception ex)
            {
                dtdata = new DataTable();
                //dtdata.DataSetName = "error";
                return dtdata;
            }
            finally
            {
                con.Close();
                con.Dispose();
                ClsCon.da.Dispose();
                ClsCon.cmd.Dispose();
            }
            return dtdata;
        }
        internal DataSet GetAllDDL(PL_GenerateDemand obj)
        {
            try
            {
                ClsCon.cmd = new SqlCommand();
                ClsCon.cmd.CommandType = CommandType.StoredProcedure;
                ClsCon.cmd.CommandText = "SPPropertyDemandCreation";
                ClsCon.cmd.CommandTimeout = 0;
                ClsCon.cmd.Parameters.AddWithValue("@Ind", obj.Ind);
                ClsCon.cmd.Parameters.AddWithValue("@CompanyID", obj.CompanyID);
                con = ClsCon.SqlConn();
                ClsCon.cmd.Connection = con;
                DataSet DllDs = new DataSet();
                ClsCon.da = new SqlDataAdapter(ClsCon.cmd);
                ClsCon.da.Fill(DllDs);
                DllDs.DataSetName = "success";
                return DllDs;
            }
            catch (Exception ex)
            {
                return dsData = null;
            }

        }
    }
}