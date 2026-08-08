using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using PrpoertysAPI.Models;
using PrpoertysAPI.Models.DL;
using PrpoertysAPI.Models.PL;

namespace PrpoertysAPI.Controllers
{
    public class DLCRateController : ApiController
    {

        DL_DLCRate DlcRate;

        [HttpPost]
        [Route("api/DLCRate/AllDdlCall")]
        public IHttpActionResult AllDdlCall(PL_DLCRate PlDlcRate)
        {
            APIResponse res = new APIResponse();
            try
            {
                DlcRate = new DL_DLCRate();
                DataSet ds = DlcRate.GetAllDDL(PlDlcRate);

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
        [Route("api/DLCRate/SaveDLCRate")] 
        public IHttpActionResult SaveDLCRate(PL_DLCRate PlDlcRate)
        {
            APIResponse res = new APIResponse();
            try
            {
                DlcRate = new DL_DLCRate();
                DataTable dtSave = DlcRate.SaveDLCRate(PlDlcRate);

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

        [HttpPost]
        [Route("api/DLCRate/DemandGenerate")] 
        public IHttpActionResult DemandGenerate(PL_DLCRate PlDlcRate)
        {
            APIResponse res = new APIResponse();
            try
            {
                DlcRate = new DL_DLCRate();
                DataTable dtSave = DlcRate.DemandGenerate(PlDlcRate);

                if (dtSave != null && dtSave.Rows.Count > 0)
                {
                    res.Data = dtSave;
                    res.Msg = "Demand Generated  successfully";
                    res.Successcode = "1";
                }
                else
                {
                    res.Data = null;
                    res.Msg = "Demand Generated  failed";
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
        //DL_DLCRate DlcRate;
        //[HttpPost]
        //[Route("api/DLCRate/AllDdlCall")]
        //public DataSet AllDdlCall(PL_DLCRate PlDlcRate)
        //{
        //    DlcRate = new DL_DLCRate();
        //    DataSet ds = DlcRate.GetAllDDL(PlDlcRate);
        //    return ds;
        //}
        //[HttpPost]
        //public DataTable SaveDLCRate(PL_DLCRate PlDlcRate)
        //{
        //    DlcRate = new DL_DLCRate();
        //    DataTable dtSave = DlcRate.SaveDLCRate(PlDlcRate);    //.GetLoginData(Objchklogin);
        //    return dtSave;
        //}
    }
}
