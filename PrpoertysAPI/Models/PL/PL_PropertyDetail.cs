using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace PrpoertysAPI.Models
{
    public class PL_PropertyDetail
    {
        public int Ind { get; set; } 
        public int RecordID { get; set; }
        public int CompanyID { get; set; }

        // --------------------------Informar Inforaton ---5
        public string EntryDate { get; set; } 
        public int ZoneID { get; set; }
        public int WardNo { get; set; }
        public int InformationProvideBy { get; set; }
        public string InformerName { get; set; } 
        public int RelationWithOnwerID { get; set; }
        public long InformerMobileNo { get; set; }

        public string InformerPhoto { get; set; }
        public string RejectRemark { get; set; } = "";

        // -------------------------- Owner Information  --11

        public int DetailsOfOnwershipID { get; set; }
        public string DetailsOfOnwershipDesc { get; set; }
        public string Ownere1stMobileNo { get; set; }
        public string OwnerWhatsapp { get; set; }
        public string Owner1stEmailID { get; set; }
        public string Owner1stAdharNo { get; set; }
        public string Owner1stPANNo { get; set; }

        public string OwnerCAddress { get; set; }
        public string OwnerCCity { get; set; }
        public string OwnerCDistrict { get; set; }
        public int OwnerCState { get; set; }

        public int OwnerCPinCode { get; set; }
        public string OwnerPAddress { get; set; }
        public string OwnerPCity { get; set; }
        public string OwnerPDistrict { get; set; }
        public int OwnerPState { get; set; }
        public int OwnerPPinCode { get; set; }

        //--------------- Property Details --11
        public int PropertyTypeID { get; set; }
        public int PropPossesionYear { get; set; }

        public string PropertyType { get; set; }
        public string PropertyNo { get; set; }
        public string PropertyName { get; set; }
        public string ColonyName { get; set; }
        public string LandMark { get; set; }
        public string City { get; set; }
        public string District { get; set; }
        public int PinCode { get; set; }
        public int StateCode { get; set; }

        public int PropertyRoadOn { get; set; }
        //---ConstructionType
        public bool ConstructedProperty { get; set; }
        public bool RCC { get; set; }
        public bool TinShade { get; set; }
        public bool KachchaHouse { get; set; }
        public bool SemiRCCKachchaHouse { get; set; }

        public decimal plotAreaLength { get; set; }
        public decimal plotAreaWidth  { get; set; }
        public decimal plotAreaHeight { get; set; }

        public decimal PlinthAreaLength { get; set; }
        public decimal PlinthAreaWidth { get; set; }
        public decimal PlinthAreaHeight { get; set; }

        public decimal VacantAreaLength { get; set; }
        public decimal VacantAreaWidth { get; set; }
        public decimal VacantAreaHeight { get; set; }

        public decimal ConstructedAreaLength { get; set; }
        public decimal ConstructedAreaWidth { get; set; }
        public decimal ConstructedAreaHeight { get; set; }
        public int NoofFloor { get; set; }

        public bool Parking { get; set; }
        public bool PrivateToilet { get; set; }
        public bool OpenToilet { get; set; }
        public bool FireFightingSystem { get; set; }
        public bool MobileTower { get; set; }
        public string TelecomName { get; set; }
        public bool AdvertisementHoarding { get; set; }
        public bool Advertisement7FtAbove { get; set; }
        public decimal AdvHoardingLenght { get; set; }
        public decimal AdvHoardingWidth { get; set; }
        public bool PayUrbanTax { get; set; }
        public string UrbanAccountNo { get; set; }
        public bool PayUrbanAssessmentLease { get; set; }
        public string LeaseAccountNo { get; set; }
        public int BookNo { get; set; }
        public int PageNo { get; set; }
        public int SerialNo { get; set; }

        public string Photo1 { get; set; }
        public string Photo2 { get; set; }
        public string Photo3 { get; set; }

        public decimal Latitute { get; set; }
        public decimal Logintute { get; set; }
     
        public int UserID { get; set; }
        public DataTable DtOwnerDetails { get; set; }
        public DataTable DTPropertyFloorDetails { get; set; } 


    }
}