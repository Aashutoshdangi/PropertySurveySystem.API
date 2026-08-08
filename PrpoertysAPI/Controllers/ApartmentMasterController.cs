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
    public class ApartmentMasterController : ApiController
    {
        DL_ApartmentMaster objDlAprtmst;

        [HttpPost]
        [Route("api/ApartmentMaster/AllDdlCall")]
        public IHttpActionResult AllDdlCall(PL_ApartmentMaster PlApartMst)
        {
            APIResponse res = new APIResponse();
            try
            {
                objDlAprtmst = new DL_ApartmentMaster();
                DataSet ds = objDlAprtmst.GetAllDDL(PlApartMst);

                if (ds != null && ds.Tables.Count > 0)
                {
                    res.Data = ds;
                    res.Msg = "Dropdown data loaded successfully";
                    res.Successcode = "1";
                }
                else
                {
                    res.Data = null;
                    res.Msg = "No dropdown data found";
                    res.Successcode = "0";
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.Msg = ex.Message;
                res.Successcode = "3";
            }

            return Ok(res);
        }

        [HttpPost]
        [Route("api/ApartmentMaster/SaveApartmentMaster")]
        public IHttpActionResult SaveApartmentMaster(PL_ApartmentMaster PlApart)
        {
            APIResponse res = new APIResponse();
            try
            {
                objDlAprtmst = new DL_ApartmentMaster();
                DataTable dtSave = objDlAprtmst.SaveApartmentData(PlApart);

                if (dtSave != null && dtSave.Rows.Count > 0)
                {
                    res.Data = dtSave;
                    res.Msg = "DLC Rate saved successfully";
                    res.Successcode = "1";
                }
                else
                {
                    res.Data = null;
                    res.Msg = "DLC Rate save failed";
                    res.Successcode = "0";
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.Msg = ex.Message;
                res.Successcode = "3";
            }

            return Ok(res);
        }
    }
}
