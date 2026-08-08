using Newtonsoft.Json.Linq;
using PrpoertysAPI.Models;
using PrpoertysAPI.Models.DL;
using PrpoertysAPI.Models.PL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace PrpoertysAPI.Controllers
{
    public class PropertyCorrectionController : ApiController
    {
        DL_PropertyDetailCorrection Property;
        [HttpPost]
        [Route("api/PropertyCorrection/GetAllData")]
        public IHttpActionResult GetAllData(PL_PropertyDetailCorrection PLProperty)
        {
            APIResponse res = new APIResponse();
            try
            {
                Property = new DL_PropertyDetailCorrection();
                DataSet ds = Property.GetAllData(PLProperty);

                if (ds != null && ds.Tables.Count > 0)
                {
                    res.Data = ds;
                    res.Msg = "DDL Data Loaded Successfully";
                    res.Successcode = "1";
                }
                else
                {
                    res.Data = null;
                    res.Msg = "No DDL Data Found";
                    res.Successcode = "0";
                }

                return Ok(res);
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.Msg = ex.Message;
                res.Successcode = "3";
                return Ok(res);
            }
        }

        //[HttpPost]
        //public DataTable SaveProperty(PL_PropertyDetail PLProperty)
        //{
        //    Property = new DL_PropertyDetail();
        //    DataTable dtSave = Property.SaveProperty(PLProperty);    //.GetLoginData(Objchklogin);
        //    return dtSave;
        //}
        [HttpPost]
        [Route("api/PropertyCorrection/SaveProperty")]
        public IHttpActionResult SaveProperty(PL_PropertyDetailCorrection PLProperty)
        {
            APIResponse res = new APIResponse();
            try
            {
                Property = new DL_PropertyDetailCorrection();
                DataTable dtSave = Property.UpdateProperty(PLProperty);

                if (dtSave != null && dtSave.Rows.Count > 0)
                {
                    res.Data = dtSave;
                    res.Msg = "Property Updated Successfully";
                    res.Successcode = "1";
                }
                else
                {
                    res.Data = null;
                    res.Msg = "Property Updated Failed";
                    res.Successcode = "0";
                }

                return Ok(res);
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.Msg = ex.Message;
                res.Successcode = "3";
                return Ok(res);
            }
        }
    }
}
