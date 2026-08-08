using Newtonsoft.Json.Linq;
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
    public class DL_ApartmentMaster
    {
        SqlConnection con = new SqlConnection();
        DataSet dsData;
        DataTable dtdata;
        internal DataSet GetAllDDL(PL_ApartmentMaster obj)
        {
            try
            {
                ClsCon.cmd = new SqlCommand();
                ClsCon.cmd.CommandType = CommandType.StoredProcedure;
                ClsCon.cmd.CommandText = "SPSurveyApartmentMaster";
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
        internal DataTable SaveApartmentData(PL_ApartmentMaster obj)
        {
            try
            {
                ClsCon.cmd = new SqlCommand();
                ClsCon.cmd.CommandType = CommandType.StoredProcedure;
                ClsCon.cmd.CommandText = "SPSurveyApartmentMaster";
                ClsCon.cmd.CommandTimeout = 0;
                ClsCon.cmd.Parameters.AddWithValue("@Ind", obj.Ind);
                ClsCon.cmd.Parameters.AddWithValue("@CompanyID", obj.CompanyID);
                ClsCon.cmd.Parameters.AddWithValue("@ApartConstrunctionYear", obj.YearID);
                ClsCon.cmd.Parameters.AddWithValue("@ApartFloors", obj.ApartNoOfFloors);
                ClsCon.cmd.Parameters.AddWithValue("@UserID", obj.UserID);
                ClsCon.cmd.Parameters.AddWithValue("@WardNo", obj.WardNo);
                ClsCon.cmd.Parameters.AddWithValue("@ApartmentTotalArea", obj.TotalApartArea);
                ClsCon.cmd.Parameters.AddWithValue("@ApartmentName", obj.ApartmentName); 
                ClsCon.cmd.Parameters.AddWithValue("@ApartID", obj.ApartID); 


                //@CompanyID ,@WardNo ,@ApartmentName ,@ApartmentTotalArea , 	@ApartFloors ,@ApartConstrunctionYear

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
    }
}