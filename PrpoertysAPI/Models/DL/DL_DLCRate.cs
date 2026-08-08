using Newtonsoft.Json.Linq;
using PrpoertysAPI.Models.PL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace PrpoertysAPI.Models.DL
{
    public class DL_DLCRate
    {
        SqlConnection con = new SqlConnection();
        DataSet dsData;
        DataTable dtdata;
        internal DataSet GetAllDDL(PL_DLCRate obj)
        {
            try
            {
                ClsCon.cmd = new SqlCommand();
                ClsCon.cmd.CommandType = CommandType.StoredProcedure;
                ClsCon.cmd.CommandText = "SPSurveyDLCRate";
                ClsCon.cmd.CommandTimeout = 0;
                ClsCon.cmd.Parameters.AddWithValue("@Ind", obj.Ind);
                ClsCon.cmd.Parameters.AddWithValue("@CompanyID", obj.CompanyID);
                ClsCon.cmd.Parameters.AddWithValue("@WardNo", obj.WardNo);
                ClsCon.cmd.Parameters.AddWithValue("@ColonyID", obj.ColonyID);              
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

        internal DataTable DemandGenerate(PL_DLCRate obj)
        {
            try
            {
                ClsCon.cmd = new SqlCommand();
                ClsCon.cmd.CommandType = CommandType.StoredProcedure;
                ClsCon.cmd.CommandText = "SPSurveyDLCRate";
                ClsCon.cmd.CommandTimeout = 0;
                ClsCon.cmd.Parameters.AddWithValue("@Ind", obj.Ind);
                ClsCon.cmd.Parameters.AddWithValue("@CompanyID", obj.CompanyID);
                ClsCon.cmd.Parameters.AddWithValue("@ZoneID", obj.ZoneID);
                ClsCon.cmd.Parameters.AddWithValue("@YearID", obj.YearID);

                ClsCon.cmd.Parameters.AddWithValue("@WardNo", obj.WardNo);
                ClsCon.cmd.Parameters.AddWithValue("@CategoryID", obj.CategoryID);
                ClsCon.cmd.Parameters.AddWithValue("@ColonyName", obj.ColonyName);
                ClsCon.cmd.Parameters.AddWithValue("@ColonyID", obj.ColonyID);
                ClsCon.cmd.Parameters.AddWithValue("@ColonyNameHindi", obj.ColonyNameHindi);
                ClsCon.cmd.Parameters.AddWithValue("@Exterior", obj.Exterior);
                ClsCon.cmd.Parameters.AddWithValue("@Interior", obj.Interior);
                ClsCon.cmd.Parameters.AddWithValue("@Unit", obj.Unit);
                ClsCon.cmd.Parameters.AddWithValue("@UserID", obj.UserID);

                ClsCon.cmd.Parameters.AddWithValue("@PropertyTypeID", obj.PropertyTypeID);
                //ClsCon.cmd.Parameters.AddWithValue("@DtColonyDLCRate", obj.DtColonyDLCRate);

                ClsCon.cmd.Parameters.AddWithValue("@DtColonyDLCRate", obj.DtColonyDLCRate != null && obj.DtColonyDLCRate.Rows.Count > 0 ? obj.DtColonyDLCRate : ColonyDefaultDT());


                ClsCon.cmd.Parameters.AddWithValue("@DLCRateDocumentPDFUrl", obj.DLCRateDocumentPDFUrl);

                ClsCon.cmd.Parameters.AddWithValue("@DLCRateDocumentPDFTitle", obj.DLCRateDocumentPDFTitle);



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
        internal DataTable SaveDLCRate(PL_DLCRate obj)
        {
            try
            {
                ClsCon.cmd = new SqlCommand();
                ClsCon.cmd.CommandType = CommandType.StoredProcedure;
                ClsCon.cmd.CommandText = "SPSurveyDLCRate";
                ClsCon.cmd.CommandTimeout = 0;
                ClsCon.cmd.Parameters.AddWithValue("@Ind", obj.Ind);
                ClsCon.cmd.Parameters.AddWithValue("@CompanyID", obj.CompanyID);
                ClsCon.cmd.Parameters.AddWithValue("@ZoneID", obj.ZoneID); 
                ClsCon.cmd.Parameters.AddWithValue("@YearID", obj.YearID); 

                ClsCon.cmd.Parameters.AddWithValue("@WardNo", obj.WardNo);
                ClsCon.cmd.Parameters.AddWithValue("@CategoryID", obj.CategoryID);
                ClsCon.cmd.Parameters.AddWithValue("@ColonyName", obj.ColonyName);
                ClsCon.cmd.Parameters.AddWithValue("@ColonyID", obj.ColonyID);
                ClsCon.cmd.Parameters.AddWithValue("@ColonyNameHindi", obj.ColonyNameHindi);
                ClsCon.cmd.Parameters.AddWithValue("@Exterior", obj.Exterior);
                ClsCon.cmd.Parameters.AddWithValue("@Interior", obj.Interior);
                ClsCon.cmd.Parameters.AddWithValue("@Unit", obj.Unit);
                ClsCon.cmd.Parameters.AddWithValue("@UserID", obj.UserID); 

                ClsCon.cmd.Parameters.AddWithValue("@PropertyTypeID", obj.PropertyTypeID); 
                //ClsCon.cmd.Parameters.AddWithValue("@DtColonyDLCRate", obj.DtColonyDLCRate);

                ClsCon.cmd.Parameters.AddWithValue("@DtColonyDLCRate", obj.DtColonyDLCRate != null && obj.DtColonyDLCRate.Rows.Count > 0 ? obj.DtColonyDLCRate : ColonyDefaultDT());


                ClsCon.cmd.Parameters.AddWithValue("@DLCRateDocumentPDFUrl", obj.DLCRateDocumentPDFUrl);

                ClsCon.cmd.Parameters.AddWithValue("@DLCRateDocumentPDFTitle", obj.DLCRateDocumentPDFTitle);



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

        public DataTable ColonyDefaultDT()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("CategoryID", typeof(string));
            dt.Columns.Add("Interior", typeof(int));
            dt.Columns.Add("Exterier", typeof(int));
            dt.Columns.Add("UnitID", typeof(int));
            return dt;
        }
    }
}