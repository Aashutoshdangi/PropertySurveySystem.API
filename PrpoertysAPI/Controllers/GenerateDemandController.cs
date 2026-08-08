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
    public class GenerateDemandController : ApiController
    {
        DL_GenerateDemand DlGen;
        [HttpPost]
        [Route("api/GenerateDemand/DemandGenerate")]
        public IHttpActionResult DemandGenerate(PL_GenerateDemand PlDlcRate)
        {
            APIResponse res = new APIResponse();
            try
            {
                DlGen = new DL_GenerateDemand();
                DataTable dtSave = DlGen.DemandGenerate(PlDlcRate);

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
    }
}
