using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Web;

namespace PrpoertysAPI.Models.PL
{
    public class PL_PropertyDetailCorrection
    {
        public int Ind { get; set; }
        public int SurveyID { get; set; }
        public int CompanyID { get; set; }
        public int PropertyNo { get; set; }
        public int PropertyID { get; set; }

        public int ZoneID { get; set; }
        public int WardNo { get; set; }
        public int ColonyID { get; set; }
        public int PropertyTypeID { get; set; }
        //public string PropertyName { get; set; }
        public string OwnerName { get; set; }
        public string JointName { get; set; }
        public string OwnerEmailID { get; set; }
        public int OwnerGenderCD { get; set; }
        public int OwnerCategoryID { get; set; }

        public string OwnerMobileNo { get; set; }
        public string PropertyAddress { get; set; }
        public string OwnerCity { get; set; }
        public string OwnerDistrict { get; set; }
        public int OwnerPinCode { get; set; }
        public int StateCode { get; set; }
        public int InnerOuterRoadID { get; set; }
        public int PossesionYear { get; set; }
        public bool ConstructedProperty { get; set; }
        public decimal PlotArea { get; set; }
        public decimal PlotAreaInYard { get; set; }
        public decimal VacantArea { get; set; }
        public decimal ConstructedArea { get; set; }
        public int UserID { get; set; }
        public DataTable DTPropertyFloorDetails { get; set; }
    }

}