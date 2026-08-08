using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using PrpoertysAPI.Models;
using PrpoertysAPI.Models.DL;

namespace PrpoertysAPI.Controllers
{
   
    public class PropertyDetailController : ApiController
    {
        
        DL_PropertyDetail Property;
        //[HttpPost]
        //[Route("api/PropertyDetail/AllDdlCall")]
        //public DataSet AllDdlCall(PL_PropertyDetail PLProperty)
        //{
        //    Property = new DL_PropertyDetail();
        //    DataSet ds = Property.GetAllDDL(PLProperty);
        //    return ds;
        //}

        [HttpPost]
        [Route("api/PropertyDetail/AllDdlCall")]
        public IHttpActionResult AllDdlCall(PL_PropertyDetail PLProperty)
        {
            APIResponse res = new APIResponse();
            try
            {
                Property = new DL_PropertyDetail();
                DataSet ds = Property.GetAllDDL(PLProperty);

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
        [Route("api/PropertyDetail/SaveProperty")]
        public IHttpActionResult SaveProperty(PL_PropertyDetail PLProperty)
        {
            APIResponse res = new APIResponse();
            try
            {
                Property = new DL_PropertyDetail();
                DataTable dtSave = Property.SaveProperty(PLProperty);

                if (dtSave != null && dtSave.Rows.Count > 0)
                {
                    res.Data = dtSave;
                    res.Msg = "Property Saved Successfully";
                    res.Successcode = "1";
                }
                else
                {
                    res.Data = null;
                    res.Msg = "Property Save Failed";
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
