using PrpoertysAPI.Models.PL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace PrpoertysAPI.Models.DL
{
    public class DL_PropertyDetailCorrection
    {
        SqlConnection con = new SqlConnection();
        DataSet dsData;
        DataTable dtdata;
        SqlTransaction contrans;

        internal DataSet GetAllData(PL_PropertyDetailCorrection obj)
        {
            try
            {

                ClsCon.cmd = new SqlCommand();
                ClsCon.cmd.CommandType = CommandType.StoredProcedure;
                ClsCon.cmd.CommandText = "SPPropertyDetailsCorrection";
                ClsCon.cmd.CommandTimeout = 0;
                ClsCon.cmd.Parameters.AddWithValue("@Ind", obj.Ind);
                ClsCon.cmd.Parameters.AddWithValue("@SurveyID", obj.SurveyID);
                ClsCon.cmd.Parameters.AddWithValue("@PropertyNo", obj.PropertyNo);
                ClsCon.cmd.Parameters.AddWithValue("@CompanyID", obj.CompanyID);
                ClsCon.cmd.Parameters.AddWithValue("@UserID", obj.UserID);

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
        internal DataTable UpdateProperty(PL_PropertyDetailCorrection Property)
        {
           
            try
            {

                ClsCon.cmd = new SqlCommand();
                ClsCon.cmd.CommandType = CommandType.StoredProcedure;
                ClsCon.cmd.CommandText = "SPPropertyDetailsCorrection";
                ClsCon.cmd.CommandTimeout = 0;
                ClsCon.cmd.Parameters.AddWithValue("@Ind", Property.Ind);
                ClsCon.cmd.Parameters.AddWithValue("@PropertyNo", Property.PropertyNo);
                ClsCon.cmd.Parameters.AddWithValue("@SurveyID", Property.SurveyID);
                ClsCon.cmd.Parameters.AddWithValue("@CompanyID", Property.CompanyID);
                ClsCon.cmd.Parameters.AddWithValue("@UserID", Property.UserID);
                ClsCon.cmd.Parameters.AddWithValue("@PropertyID", Property.PropertyID);
                ClsCon.cmd.Parameters.AddWithValue("@ZoneID", Property.ZoneID);
                ClsCon.cmd.Parameters.AddWithValue("@WardNo", Property.WardNo);
                ClsCon.cmd.Parameters.AddWithValue("@OwnerCity", Property.OwnerCity);
                ClsCon.cmd.Parameters.AddWithValue("@InnerOuterRoadID", Property.InnerOuterRoadID);
                ClsCon.cmd.Parameters.AddWithValue("@OwnerPinCode", Property.OwnerPinCode);
                ClsCon.cmd.Parameters.AddWithValue("@PropertyFloorDetailsUP", Property.DTPropertyFloorDetails != null && Property.DTPropertyFloorDetails.Rows.Count > 0 ? Property.DTPropertyFloorDetails : DtPrpertyDetails());
                ClsCon.cmd.Parameters.AddWithValue("@OwnerMobileNo", Property.OwnerMobileNo);
                ClsCon.cmd.Parameters.AddWithValue("@PropertyTypeID", Property.PropertyTypeID);
                ClsCon.cmd.Parameters.AddWithValue("@PossesionYear", Property.PossesionYear);
                ClsCon.cmd.Parameters.AddWithValue("@ConstructedArea", Property.ConstructedArea);
                ClsCon.cmd.Parameters.AddWithValue("@VacantArea", Property.VacantArea);
                ClsCon.cmd.Parameters.AddWithValue("@PlotArea", Property.PlotArea);
                ClsCon.cmd.Parameters.AddWithValue("@PlotAreaInYard", Property.PlotAreaInYard);
                ClsCon.cmd.Parameters.AddWithValue("@OwnerEmailID", Property.OwnerEmailID);
                ClsCon.cmd.Parameters.AddWithValue("@OwnerCategoryID", Property.OwnerCategoryID);
                ClsCon.cmd.Parameters.AddWithValue("@StateCode", Property.StateCode);
                ClsCon.cmd.Parameters.AddWithValue("@ConstructedProperty", Property.ConstructedProperty);
                ClsCon.cmd.Parameters.AddWithValue("@ColonyID", Property.ColonyID);
                ClsCon.cmd.Parameters.AddWithValue("@OwnerName", Property.OwnerName);
                ClsCon.cmd.Parameters.AddWithValue("@JointName", Property.JointName);
                ClsCon.cmd.Parameters.AddWithValue("@OwnerGenderCD", Property.OwnerGenderCD);
                ClsCon.cmd.Parameters.AddWithValue("@PropertyAddress", Property.PropertyAddress);
                ClsCon.cmd.Parameters.AddWithValue("@OwnerDistrict", Property.OwnerDistrict);
                con = ClsCon.SqlConn();
                ClsCon.cmd.Connection = con;
                contrans = con.BeginTransaction();
                ClsCon.cmd.Transaction = contrans;
                dtdata = new DataTable();
                ClsCon.da = new SqlDataAdapter(ClsCon.cmd);
                ClsCon.da.Fill(dtdata);
                contrans.Commit();
            }
            catch (Exception ex)
            {
                contrans.Rollback();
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
        public DataTable DtPrpertyDetails()
        {

            DataTable dt = new DataTable();
            dt.TableName = "DtPropertyDetails";
            dt.Columns.Add(new DataColumn("FloorPropertyTypeID", typeof(int)));
            dt.Columns.Add(new DataColumn("FloorPropertyUseID", typeof(int)));
            dt.Columns.Add(new DataColumn("FloorTypeID", typeof(int)));
            dt.Columns.Add(new DataColumn("FloorArea", typeof(string)));
            dt.Columns.Add(new DataColumn("FloorConstructionYear", typeof(int)));


            return dt;
        }
        public DataTable DtOwnerDetails()
        {

            DataTable dt = new DataTable();
            dt.TableName = "DtOwnerDetails";
            dt.Columns.Add(new DataColumn("OwnerName", typeof(string)));
            dt.Columns.Add(new DataColumn("OwnerFName", typeof(string)));
            dt.Columns.Add(new DataColumn("Age", typeof(int)));
            dt.Columns.Add(new DataColumn("ProfessionID", typeof(int)));
            dt.Columns.Add(new DataColumn("GenderID", typeof(int)));
            dt.Columns.Add(new DataColumn("CategoryID", typeof(int)));

            return dt;
        }


    }
}