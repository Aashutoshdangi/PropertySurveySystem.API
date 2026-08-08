using System;
using System.Data;
using System.Data.SqlClient;


namespace PrpoertysAPI.Models.DL
{
    public class DL_PropertyDetail
    {
        SqlConnection con = new SqlConnection();
        DataSet dsData;
        DataTable dtdata;

        internal DataSet GetAllDDL(PL_PropertyDetail obj)
        {
            try
            {

                ClsCon.cmd = new SqlCommand();
                ClsCon.cmd.CommandType = CommandType.StoredProcedure;
                ClsCon.cmd.CommandText = "SPPropertySurveyDtls";
                ClsCon.cmd.CommandTimeout = 0;
                ClsCon.cmd.Parameters.AddWithValue("@Ind", obj.Ind);
                ClsCon.cmd.Parameters.AddWithValue("@RecordID", obj.RecordID);
                ClsCon.cmd.Parameters.AddWithValue("@CompanyID", obj.CompanyID);
                ClsCon.cmd.Parameters.AddWithValue("@UserID", obj.UserID);
                ClsCon.cmd.Parameters.AddWithValue("@WardNo", obj.WardNo);
                ClsCon.cmd.Parameters.AddWithValue("@RejectRemark", obj.RejectRemark);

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
        internal DataTable SaveProperty(PL_PropertyDetail Property)
        {
            try
            {
                ClsCon.cmd = new SqlCommand();
                ClsCon.cmd.CommandType = CommandType.StoredProcedure;
                ClsCon.cmd.CommandText = "SPPropertySurveyDtls";
                ClsCon.cmd.CommandTimeout = 0;
                ClsCon.cmd.Parameters.AddWithValue("@Ind", Property.Ind);
                ClsCon.cmd.Parameters.AddWithValue("@RecordID", Property.RecordID);
                ClsCon.cmd.Parameters.AddWithValue("@CompanyID", Property.CompanyID);
                ClsCon.cmd.Parameters.AddWithValue("@UserID", Property.UserID);
                ClsCon.cmd.Parameters.AddWithValue("@EntryDate", Property.EntryDate);
                ClsCon.cmd.Parameters.AddWithValue("@ZoneID", Property.ZoneID);
                ClsCon.cmd.Parameters.AddWithValue("@WardNo", Property.WardNo);
                ClsCon.cmd.Parameters.AddWithValue("@InformationProvideBy", Property.InformationProvideBy);
                ClsCon.cmd.Parameters.AddWithValue("@InformerName", Property.InformerName);
                ClsCon.cmd.Parameters.AddWithValue("@RelationWithOnwerID", Property.RelationWithOnwerID);
                ClsCon.cmd.Parameters.AddWithValue("@InformerMobileNo", Property.InformerMobileNo);
                ClsCon.cmd.Parameters.AddWithValue("@InformerPhoto", Property.InformerPhoto);
                ClsCon.cmd.Parameters.AddWithValue("@PropertyFloorDetails", Property.DTPropertyFloorDetails !=null && Property.DTPropertyFloorDetails.Rows.Count > 0 ? Property.DTPropertyFloorDetails : DtPrpertyDetails());
                // Informar Inforaton ---5
                ClsCon.cmd.Parameters.AddWithValue("@DetailsOfOnwershipID", Property.DetailsOfOnwershipID);
                //DataTable dtForInsert = Property.DtOwnerDetails;
                //if (!dtForInsert.Columns.Contains("GenderID"))
                //{
                //    dtForInsert.Columns.Add(new DataColumn("GenderID", typeof(Int32)));
                //}
                //if (!dtForInsert.Columns.Contains("CategoryID"))
                //{
                //    dtForInsert.Columns.Add(new DataColumn("CategoryID", typeof(Int32)));
                //}

                ClsCon.cmd.Parameters.AddWithValue("@OwnerDetails", Property.DtOwnerDetails != null && Property.DtOwnerDetails.Rows.Count > 0 ? Property.DtOwnerDetails : DtOwnerDetails());

                ClsCon.cmd.Parameters.AddWithValue("@Ownere1stMobileNo", Property.Ownere1stMobileNo);
                ClsCon.cmd.Parameters.AddWithValue("@Owner1stWhatsappNo", Property.OwnerWhatsapp);
                ClsCon.cmd.Parameters.AddWithValue("@Owner1stEmailID", Property.Owner1stEmailID);
                ClsCon.cmd.Parameters.AddWithValue("@Owner1stAdharNo", Property.Owner1stAdharNo);
                ClsCon.cmd.Parameters.AddWithValue("@Owner1stPANNo", Property.Owner1stPANNo);
                ClsCon.cmd.Parameters.AddWithValue("@OwnerCAddress", Property.OwnerCAddress);
                ClsCon.cmd.Parameters.AddWithValue("@OwnerCCity", Property.OwnerCCity);
                ClsCon.cmd.Parameters.AddWithValue("@OwnerCDistrict", Property.OwnerCDistrict);
                ClsCon.cmd.Parameters.AddWithValue("@OwnerCState", Property.OwnerCState);
                ClsCon.cmd.Parameters.AddWithValue("@OwnerCPinCode", Property.OwnerCPinCode);
                ClsCon.cmd.Parameters.AddWithValue("@OwnerPAddress", Property.OwnerPAddress);
                ClsCon.cmd.Parameters.AddWithValue("@OwnerPCity", Property.OwnerPCity);
                ClsCon.cmd.Parameters.AddWithValue("@OwnerPDistrict", Property.OwnerPDistrict);
                ClsCon.cmd.Parameters.AddWithValue("@OwnerPState", Property.OwnerPState);
                ClsCon.cmd.Parameters.AddWithValue("@OwnerPPinCode", Property.OwnerPPinCode);
                ClsCon.cmd.Parameters.AddWithValue("@PropertyTypeID", Property.PropertyTypeID);
                ClsCon.cmd.Parameters.AddWithValue("@PropertyType", Property.PropertyType);
                ClsCon.cmd.Parameters.AddWithValue("@PropertyNo", Property.PropertyNo);
                ClsCon.cmd.Parameters.AddWithValue("@PropertyName", Property.PropertyName);
                ClsCon.cmd.Parameters.AddWithValue("@ColonyName", Property.ColonyName);
                ClsCon.cmd.Parameters.AddWithValue("@LandMark", Property.LandMark);
                ClsCon.cmd.Parameters.AddWithValue("@City", Property.City);
                ClsCon.cmd.Parameters.AddWithValue("@District", Property.District);
                ClsCon.cmd.Parameters.AddWithValue("@PinCode", Property.PinCode);
                ClsCon.cmd.Parameters.AddWithValue("@StateCode", Property.StateCode); 
                ClsCon.cmd.Parameters.AddWithValue("@PropPossesionYear", Property.PropPossesionYear); 


                ClsCon.cmd.Parameters.AddWithValue("@PropertyRoadOn", Property.PropertyRoadOn);
                ClsCon.cmd.Parameters.AddWithValue("@ConstructedProperty", Property.ConstructedProperty);
                ClsCon.cmd.Parameters.AddWithValue("@RCC", Property.RCC);
                ClsCon.cmd.Parameters.AddWithValue("@TinShade", Property.TinShade);
                ClsCon.cmd.Parameters.AddWithValue("@KachchaHouse", Property.KachchaHouse);
                ClsCon.cmd.Parameters.AddWithValue("@SemiRCCKachchaHouse", Property.SemiRCCKachchaHouse);
                ClsCon.cmd.Parameters.AddWithValue("@plotAreaLength", Property.plotAreaLength);
                ClsCon.cmd.Parameters.AddWithValue("@plotAreaWidth", Property.plotAreaWidth);
                ClsCon.cmd.Parameters.AddWithValue("@plotAreaHeight", Property.plotAreaHeight);
                ClsCon.cmd.Parameters.AddWithValue("@PlinthAreaLength", Property.PlinthAreaLength);
                ClsCon.cmd.Parameters.AddWithValue("@PlinthAreaWidth", Property.PlinthAreaWidth);
                ClsCon.cmd.Parameters.AddWithValue("@PlinthAreaHeight", Property.PlinthAreaHeight);
                ClsCon.cmd.Parameters.AddWithValue("@VacantAreaLength", Property.VacantAreaLength);
                ClsCon.cmd.Parameters.AddWithValue("@VacantAreaWidth", Property.VacantAreaWidth);
                ClsCon.cmd.Parameters.AddWithValue("@VacantAreaHeight", Property.VacantAreaHeight);
                ClsCon.cmd.Parameters.AddWithValue("@ConstructedAreaLength", Property.ConstructedAreaLength);
                ClsCon.cmd.Parameters.AddWithValue("@ConstructedAreaWidth", Property.ConstructedAreaWidth);
                ClsCon.cmd.Parameters.AddWithValue("@ConstructedAreaHeight", Property.ConstructedAreaHeight);
                ClsCon.cmd.Parameters.AddWithValue("@NoofFloor", Property.NoofFloor);
                ClsCon.cmd.Parameters.AddWithValue("@Parking", Property.Parking);
                ClsCon.cmd.Parameters.AddWithValue("@PrivateToilet", Property.PrivateToilet);
                ClsCon.cmd.Parameters.AddWithValue("@OpenToilet", Property.OpenToilet);
                ClsCon.cmd.Parameters.AddWithValue("@FireFightingSystem", Property.FireFightingSystem);
                ClsCon.cmd.Parameters.AddWithValue("@MobileTower", Property.MobileTower);
                ClsCon.cmd.Parameters.AddWithValue("@TelecomName", Property.TelecomName);
                ClsCon.cmd.Parameters.AddWithValue("@AdvertisementHoarding", Property.AdvertisementHoarding);
                ClsCon.cmd.Parameters.AddWithValue("@Advertisement7FtAbove", Property.Advertisement7FtAbove);
                ClsCon.cmd.Parameters.AddWithValue("@AdvertisementHoardingLenght", Property.AdvHoardingLenght);
                ClsCon.cmd.Parameters.AddWithValue("@AdvertisementHoardingWidth", Property.AdvHoardingWidth);
                ClsCon.cmd.Parameters.AddWithValue("@PayUrbanTax", Property.PayUrbanTax);
                ClsCon.cmd.Parameters.AddWithValue("@UrbanAccountNo", Property.UrbanAccountNo);
                ClsCon.cmd.Parameters.AddWithValue("@PayUrbanAssessmentLease", Property.PayUrbanAssessmentLease);
                ClsCon.cmd.Parameters.AddWithValue("@LeaseAccountNo", Property.LeaseAccountNo);
                ClsCon.cmd.Parameters.AddWithValue("@BookNo", Property.BookNo);
                ClsCon.cmd.Parameters.AddWithValue("@PageNo", Property.PageNo);
                ClsCon.cmd.Parameters.AddWithValue("@SerialNo", Property.SerialNo);



                ////----  Property Photos ---3

                ClsCon.cmd.Parameters.AddWithValue("@Photo1", Property.Photo1);
                ClsCon.cmd.Parameters.AddWithValue("@Photo2", Property.Photo2);
                ClsCon.cmd.Parameters.AddWithValue("@Photo3", Property.Photo3);
                if (Property.Ind == 4 || Property.Ind == 7)
                {
                    ClsCon.cmd.Parameters.AddWithValue("@PropLatitute", Property.Latitute);
                    ClsCon.cmd.Parameters.AddWithValue("@PropLogitute", Property.Logintute);


                }
                else if (Property.Ind == 2)
                {
                    ClsCon.cmd.Parameters.AddWithValue("@InfoLatitute", Property.Latitute);
                    ClsCon.cmd.Parameters.AddWithValue("@InfoLogitute", Property.Logintute);
                }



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
        public DataTable DtPrpertyDetails()
        {
            
                DataTable dt = new DataTable();
                dt.TableName = "DtPropertyDetails";
                dt.Columns.Add(new DataColumn("FloorPropertyTypeID", typeof(int)));
                dt.Columns.Add(new DataColumn("FloorPropertyUseID", typeof(int)));
                dt.Columns.Add(new DataColumn("FloorTypeID", typeof(int)));
                dt.Columns.Add(new DataColumn("FloorArea", typeof(string)));
              dt.Columns.Add(new DataColumn("FloorConstructionYearID", typeof(int)));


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