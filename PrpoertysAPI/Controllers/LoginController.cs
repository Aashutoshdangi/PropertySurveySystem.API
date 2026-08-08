using Newtonsoft.Json.Linq;
using PrpoertysAPI.Models;
using PrpoertysAPI.Models.DL;
using PrpoertysAPI.Models.PL;
using System;
using System.Data;
using System.IO;
using System.Net;
using System.Text;
using System.Web.Http;

namespace PrpoertysAPI.Controllers
{
    [RoutePrefix("api/Login")]
    public class LoginController : ApiController
    {

        DL_Login objLogin;
        [HttpPost]
        [Route("CheckLoginMob")]
        public IHttpActionResult CheckLoginMob(PL_Login obj)
        {
            APIResponse res = new APIResponse();
            try
            {
                objLogin = new DL_Login();
                DataTable dt = objLogin.CheckLoginData(obj);
                if (dt.Rows.Count > 0)
                {   
                    res.Data = dt;
                    res.Msg = "User Found ";
                    res.Successcode = "1";
                    return Ok(res);
                }
                else
                {
                    res.Successcode = "0";
                    res.Data = null;
                    res.Msg = "User Not Found";
                    return Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Successcode = "3";
                res.Data = null;
                res.Msg = ex.Message;
                return Ok(res);
            }

        }
        //[HttpGet]
        //[Route("Login/SaveOTP")]
        //public IHttpActionResult SaveOTP(PL_Login obj)
        //{
        //    APIResponse res = new APIResponse();
        //    try
        //    {
        //        objLogin = new DL_Login();
        //        DataTable dt = objLogin.SaveOTPData(obj);

        //        if (dt != null && dt.Rows.Count > 0)
        //        {
        //            res.Data = dt;
        //            res.Msg = "OTP Saved Successfully";
        //            res.Successcode = "1";
        //        }
        //        else
        //        {
        //            res.Data = null;
        //            res.Msg = "OTP Save Failed";
        //            res.Successcode = "0";
        //        }

        //        return Ok(res);
        //    }
        //    catch (Exception ex)
        //    {
        //        res.Data = null;
        //        res.Msg = ex.Message;
        //        res.Successcode = "3";
        //        return Ok(res);
        //    }
        //}

        [HttpPost]
        [Route("UserCreation")]
        public IHttpActionResult UserCreation(PL_FrmUserCreation objUser)
        {
            APIResponse res = new APIResponse();
            try
            {
                objLogin = new DL_Login();
                DataTable dt = objLogin.SaveUserCreation(objUser);

                if (dt != null && dt.Rows.Count > 0)
                {
                    res.Data = dt;
                    res.Msg = "User Created Successfully";
                    res.Successcode = "1";
                }
                else
                {
                    res.Data = null;
                    res.Msg = "User Creation Failed";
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

//[HttpGet]
//public DataTable SaveOTP(PL_Login obj)
//{
//    objLogin = new DL_Login();
//    DataTable dt = objLogin.SaveOTPData(obj);
//    return dt;
//}


//[HttpPost]
//[Route("api/Login/UserCreation")]
//public DataTable UserCreation(PL_FrmUserCreation objUser)
//{
//    objLogin = new DL_Login();
//    DataTable dt = objLogin.SaveUserCreation(objUser);
//    return dt;
//}
//[HttpPost]
//public DataTable CheckLogin(PL_Login obj)
//{
//    objLogin = new DL_Login();
//    DataTable dt = objLogin.CheckLoginData(obj);
//    return dt;
//}

