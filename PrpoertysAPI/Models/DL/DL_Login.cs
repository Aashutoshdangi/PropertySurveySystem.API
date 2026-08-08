using Antlr.Runtime;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PrpoertysAPI.Models.PL;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Net;
using System.Text;
using System.Web;
using System.Web.UI.WebControls;

namespace PrpoertysAPI.Models.DL
{
    public class DL_Login
    {
        SqlConnection con = new SqlConnection();
        DataSet dsData;
        DataTable dtdata;

        internal DataTable CheckLoginData(PL_Login PLLogin)
        {
            DataTable CheckSaveOtp = new DataTable();
            try
            {
                if (Convert.ToInt32(PLLogin.Ind) == 18)
                {
                    dtdata = new DataTable();
                    ClsCon.cmd = new SqlCommand();
                    ClsCon.cmd.CommandType = CommandType.StoredProcedure;
                    ClsCon.cmd.CommandText = "SPSurveyLogin";
                    ClsCon.cmd.CommandTimeout = 0;

                    ClsCon.cmd.Parameters.AddWithValue("@Ind", PLLogin.Ind);
                    ClsCon.cmd.Parameters.AddWithValue("@MobileNo", PLLogin.MobileNo);

                    con = ClsCon.SqlConn();
                    ClsCon.cmd.Connection = con;

                    ClsCon.da = new SqlDataAdapter(ClsCon.cmd);
                    ClsCon.da.Fill(dtdata);

                    //if (dtdata.Rows.Count > 0)
                    //{
                    //    int OTP = OTPGenrate(dtdata.Rows[0]["MobileNo"].ToString(), dtdata.Rows[0]["Message"].ToString(), dtdata.Rows[0]["MessageTemplateID"].ToString());

                    //}}
                    return dtdata;
                }   
                else
                {
                    string CheckWeb;
                    Random random = new Random();
                    int value = random.Next(1001, 9999);
                    var IsSent = OTPSend((PLLogin.MobileNo).ToString(), value.ToString());
                    if (IsSent.Successcode == "1")
                    {
                        if (PLLogin.IsWebsite == true || PLLogin.IsWebsite.ToString() == "1")
                        {
                            CheckWeb = "WebSite Login Otp";
                        }
                        else
                        {
                            CheckWeb = "Not WebSite Login Otp";
                        }
                        WriteOtpLog((PLLogin.MobileNo).ToString(), value.ToString(), PLLogin.Ind, CheckWeb, " Login Otp Sent SuccessFully");
                        CheckSaveOtp = SaveOTPData(2, PLLogin.CompanyID, 0, PLLogin.MobileNo.ToString(), value.ToString());
                    }
                    else
                    {
                        if (PLLogin.IsWebsite == true || PLLogin.IsWebsite.ToString() == "1")
                        {
                            CheckWeb = "WebSite Login Otp";
                        }
                        else
                        {
                            CheckWeb = "Not WebSite Login Otp";
                        }
                        WriteOtpLog((PLLogin.MobileNo).ToString(), value.ToString(), PLLogin.Ind, CheckWeb, " Login Otp Sent Failled...");
                    }

                   // CheckSaveOtp = SaveOTPData(2, PLLogin.CompanyID, 0, PLLogin.MobileNo.ToString(), value.ToString());

                    if (Convert.ToInt32(CheckSaveOtp.Rows[0]["Result"]) > 0)
                    {
                        dtdata = new DataTable();
                        ClsCon.cmd = new SqlCommand();
                        ClsCon.cmd.CommandType = CommandType.StoredProcedure;
                        ClsCon.cmd.CommandText = "SPSurveyLogin";
                        ClsCon.cmd.CommandTimeout = 0;

                        ClsCon.cmd.Parameters.AddWithValue("@Ind", PLLogin.Ind);
                        ClsCon.cmd.Parameters.AddWithValue("@MobileNo", PLLogin.MobileNo);
                        con = ClsCon.SqlConn();
                        ClsCon.cmd.Connection = con;

                        ClsCon.da = new SqlDataAdapter(ClsCon.cmd);
                        ClsCon.da.Fill(dtdata);

                        //if (dtdata.Rows.Count > 0)
                        //{
                        //    int OTP = OTPGenrate(dtdata.Rows[0]["MobileNo"].ToString(), dtdata.Rows[0]["Message"].ToString(), dtdata.Rows[0]["MessageTemplateID"].ToString());

                        //}}
                        return dtdata;
                    }
                    else
                    {
                        return dtdata = null;
                        //https://api.celitix.com/rest/sms/sendsms
                    }
                }


            }
            catch (Exception ex)
            {
                return dtdata = null;
            }
        }
        //public int OTPGenrate(string MobileNo, string Message, string MessageTemplateID)
        //{
        //    Random random = new Random();
        //    int value = random.Next(1001, 9999);
        //    string msg = "Your OTP for LogIn Is." + value + ". ";
        //    msg += "Regards ";
        //    msg += "Nagar Nigam Jaipur Heritage";
        //    string lblMsg = "Your OTP number is" + value + "(sent by : Users)";
        //    String message1 = HttpUtility.UrlEncode(lblMsg);
        //    ServicePointManager.Expect100Continue = true;
        //    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
        //    using (var wb = new WebClient())
        //    {
        //        byte[] response = wb.UploadValues("https://www.proactivesms.in/sendsms.jsp?user=JMCJPR&password=1b503e570dXX&mobiles=" + MobileNo + "&sms=" + Message + value + ". NAGAR NIGAM GREATER JAIPUR&senderid=JMCJPR&tempid=" + MessageTemplateID, new NameValueCollection()
        //        {
        //        {"apikey","NzQ3ODQ2NmM0ODZhNjM2ZDU3NDI0ZDM0NmE3OTY2NGM="},
        //        {"numbers",MobileNo},
        //        {"lblMsg",message1},
        //        {"sender","TXTLCL"}
        //        });
        //        string result = System.Text.Encoding.UTF8.GetString(response);


        //    }
        //    return value;
        //}
        internal DataTable SaveOTPData(int Ind, int CompanyID, int UserID, string MobileNo, string Otp)
        {
            try
            {
                ClsCon.cmd = new SqlCommand();
                ClsCon.cmd.CommandType = CommandType.StoredProcedure;
                ClsCon.cmd.CommandText = "SPSurveyLogin";
                ClsCon.cmd.CommandTimeout = 0;
                ClsCon.cmd.Parameters.AddWithValue("@Ind", Ind);
                ClsCon.cmd.Parameters.AddWithValue("@CompanyID", CompanyID);
                ClsCon.cmd.Parameters.AddWithValue("@UserID", UserID);

                ClsCon.cmd.Parameters.AddWithValue("@Otp", Otp);
                ClsCon.cmd.Parameters.AddWithValue("@MobileNo", MobileNo);
                con = ClsCon.SqlConn();
                ClsCon.cmd.Connection = con;
                dtdata = new DataTable();
                ClsCon.da = new SqlDataAdapter(ClsCon.cmd);
                ClsCon.da.Fill(dtdata);

                return dtdata;
            }
            catch (Exception ex)
            {
                return dtdata = null;
            }

        }


        internal DataTable SaveUserCreation(PL_FrmUserCreation plUser)
        {

            try
            {
                dtdata = new DataTable();
                ClsCon.cmd = new SqlCommand();
                ClsCon.cmd.CommandType = CommandType.StoredProcedure;
                ClsCon.cmd.CommandText = "SPSurveyLogin";
                ClsCon.cmd.CommandTimeout = 0;

                if (plUser.Ind == 11 || plUser.Ind == 15)
                {
                    Random random = new Random();
                    int value = random.Next(1001, 9999);
                    var IsSent = OTPSend((plUser.UserMobileNo).ToString(), value.ToString());

                    if (IsSent.Successcode == "1")
                    {

                        WriteOtpLog((plUser.UserMobileNo).ToString(), value.ToString(), plUser.Ind, "WebSite Login Otp", " User Creation  / Updation Otp Sent SuccessFully");
                        //return dtdata = SaveOTPData(plUser.Ind, plUser.CompanyID, plUser.UserID, plUser.UserMobileNo, value.ToString());

                    }
                    else
                    {

                        WriteOtpLog((plUser.UserMobileNo).ToString(), value.ToString(), plUser.Ind, "WebSite Login Otp", " User Creation  / Updation Otp Sent Failled...");
                        return dtdata = new DataTable();
                    }

                    return dtdata = SaveOTPData(plUser.Ind, plUser.CompanyID, plUser.UserID, plUser.UserMobileNo, value.ToString());

                }
                else
                {


                    ClsCon.cmd.Parameters.AddWithValue("@Ind", plUser.Ind);

                    ClsCon.cmd.Parameters.AddWithValue("@MobileNo", plUser.UserMobileNo);
                    ClsCon.cmd.Parameters.AddWithValue("@CompanyID", plUser.CompanyID);

                    ClsCon.cmd.Parameters.AddWithValue("@UserName", plUser.UserName);
                    ClsCon.cmd.Parameters.AddWithValue("@UserID", plUser.UserID);
                    ClsCon.cmd.Parameters.AddWithValue("@IsActive", plUser.IsActive);
                    //ClsCon.cmd.Parameters.AddWithValue("@DtUserRights", plUser.UserRightsDt = plUser.UserRightsDt == null ? DefaultRightsDt() : plUser.UserRightsDt);

                    ClsCon.cmd.Parameters.AddWithValue("@DtUserRights", plUser.UserRightsDt != null && plUser.UserRightsDt.Rows.Count > 0 ? plUser.UserRightsDt : DefaultRightsDt());


                    ClsCon.cmd.Parameters.AddWithValue("@OTP", plUser.UserOtp);

                    con = ClsCon.SqlConn();
                    ClsCon.cmd.Connection = con;

                    ClsCon.da = new SqlDataAdapter(ClsCon.cmd);
                    ClsCon.da.Fill(dtdata);
                    return dtdata;
                }

            }
            catch (Exception ex)
            {
                return dtdata = null;
            }
        }
        public DataTable DefaultRightsDt()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add(new DataColumn("UserID", typeof(int)));
            dt.Columns.Add(new DataColumn("PageID", typeof(int)));


            return dt;

        }


        //public APIResponse OTPSend(string MobileNo, string OTP)
        //{
        //    APIResponse Res = new APIResponse();

        //    if (!string.IsNullOrEmpty(MobileNo))
        //    {
        //        string TemplateID = "1007739443942908193";
        //        string TemplateName = "DausaLoginOTP";
        //        string Header = "OCCPLI";

        //        // Replace placeholder with OTP
        //        //string Sms = "Dear Applicant, Your Login OTP For Dausa Nagar Parishad is  " + OTP + ". Dausa Nagar Parishad";
        //        string Sms = "Dear Applicant, Your OTP For dausa nagar palika is " + OTP + ". Dausa Nagar Palika";



        //        // Call SMS method
        //        SendMessage(TemplateID, TemplateName, Sms, Header, MobileNo);

        //        // Mask number safely (last 4 digits)
        //        string maskedMobile = "*****" + MobileNo.Substring(Math.Max(0, MobileNo.Length - 4));

        //        Res.Successcode = "1";
        //        Res.Msg = "OTP has been sent successfully to " + maskedMobile + ". Valid for 8 hrs.";
        //    }
        //    else
        //    {
        //        Res.Successcode = "0";
        //        Res.Msg = "OTP sending process can't be done because MobileNo not found.";
        //    }

        //    return Res; // ✅ missing return added
        //}


        //public void SendMessage(string TemplateID, string TemplateName, string SMS, string Heade, string MobileNo)
        //{
        //    try
        //    {
        //        string SenderID = "OCCPLI";
        //        // string MobileNo = MobileNo.Trim(); 
        //        // string Message = HttpUtility.UrlEncode("Dear " + name + "\nYour payment of Rs." + amount + " has been received against order no." + orderno + ".");
        //        //string Message = HttpUtility.UrlEncode("Your application for " + ServiceName + " recd. Inward No. " + InwardNo + " dt " + Dated + ". Quote Inward No. For Future Correspondence / Query. \n IDA, Indore");
        //        StringBuilder sbpostdata = new StringBuilder();
        //        sbpostdata.AppendFormat("&mobiles={0}", MobileNo);
        //        sbpostdata.AppendFormat("&message={0}", SMS);
        //        sbpostdata.AppendFormat("&sender={0}", SenderID);
        //        sbpostdata.AppendFormat("&route={0}", "4");
        //        sbpostdata.AppendFormat("&templateid={0}", TemplateID);
        //        string sendSMSUri = "";

        //        sendSMSUri = "http://msg.msgclub.net/sendhttp.php?authkey=413Azi1FBPp532d30e3";
        //        HttpWebRequest httpWReq = (HttpWebRequest)WebRequest.Create(sendSMSUri);
        //        UTF8Encoding encoding = new UTF8Encoding();
        //        byte[] data = encoding.GetBytes(sbpostdata.ToString());
        //        httpWReq.Method = "POST";
        //        httpWReq.ContentType = "application/x-www-form-urlencoded";
        //        httpWReq.ContentLength = data.Length;
        //        using (Stream stream = httpWReq.GetRequestStream())
        //        { stream.Write(data, 0, data.Length); }
        //        HttpWebResponse Response = (HttpWebResponse)httpWReq.GetResponse();
        //        StreamReader Reader = new StreamReader(Response.GetResponseStream(), Encoding.UTF8);
        //        string ResponseString = Reader.ReadToEnd();
        //        Reader.Close();
        //        Response.Close();
        //    }
        //    catch (Exception)
        //    { throw; }
        //}


        private static readonly object _lock = new object();
        public static void WriteOtpLog(string mobileNumber, string otp, int Ind, string IsWebsite, string status)
        {
            try
            {
                //// Create logs directory if not exists
                //string logDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");
                //if (!Directory.Exists(logDirectory))
                //    Directory.CreateDirectory(logDirectory);

                //// Log file name (daily)
                //string logFilePath = Path.Combine(logDirectory, $"OtpLog_{DateTime.Now:yyyyMMdd}.txt");

                string logDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "LogDocumentFile");

                // Ensure directory exists
                if (!Directory.Exists(logDirectory))
                    Directory.CreateDirectory(logDirectory);

                // Single fixed log file name (same file used every time)
                string logFilePath = Path.Combine(logDirectory, "OtpLog.txt");
                if (!File.Exists(logFilePath))
                {
                    using (var fs = File.Create(logFilePath))
                    {
                        // Optional: write header line
                        byte[] header = new System.Text.UTF8Encoding(true)
                            .GetBytes("=== OTP LOG FILE ===" + Environment.NewLine);
                        fs.Write(header, 0, header.Length);
                    }
                }

                // Log entry
                string logEntry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | Mobile: {mobileNumber} | OTP: {otp} |   Ind : {Ind} |   {IsWebsite} | Status: {status}";

                // Thread-safe file writing
                lock (_lock)
                {
                    File.AppendAllText(logFilePath, logEntry + Environment.NewLine);
                }
            }
            catch (Exception ex)
            {
                // If you want, log errors in another file
                //File.AppendAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs", "ErrorLog.txt"),
                //    $"{DateTime.Now}: Error writing OTP log - {ex.Message}{Environment.NewLine}");
                try
                {
                    string errorPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "LogDocumentFile", "ErrorLog.txt");
                    File.AppendAllText(errorPath, $"{DateTime.Now}: Error writing OTP log - {ex.Message}{Environment.NewLine}");
                }
                catch { }
            }
        }




        public APIResponse OTPSend(string MobileNo, string OTP)
        {
            APIResponse Res = new APIResponse();

            if (!string.IsNullOrEmpty(MobileNo))
            {
                //string TemplateID = "1007739443942908193";
                //string TemplateName = "DausaLoginOTP";
                //string Header = "OCCPLI";

                //string Sms = "Dear Applicant, Your OTP For dausa nagar palika is " + OTP + ". Dausa Nagar Palika";
                SmsItem objSmsItem = new SmsItem();
                objSmsItem.tempid = "1407176163398293858";
                objSmsItem.senderid = "NDAUSA";
                objSmsItem.entityid = "1401402050000075947";
                objSmsItem.unicode = "0";
                objSmsItem.mobiles = MobileNo;
                objSmsItem.sms = "Dear Applicant, Your OTP For dausa nagar palika is " + OTP + ". Dausa Nagar Palika";

                SendSms(objSmsItem);

                string maskedMobile = "*****" + MobileNo.Substring(Math.Max(0, MobileNo.Length - 4));

                Res.Successcode = "1";
                Res.Msg = "OTP has been sent successfully to " + maskedMobile + ". Valid for 8 hrs.";
            }
            else
            {
                Res.Successcode = "0";
                Res.Msg = "OTP sending process can't be done because MobileNo not found. 0ea6395b85XX";
            }

            return Res;
        }

        public class SmsItem
        {
            public string sms { get; set; }
            public string mobiles { get; set; }
            public string senderid { get; set; }
            public string tempid { get; set; }
            public string entityid { get; set; }
            public string unicode { get; set; }
        }

        public class Root
        {
            public List<SmsItem> listsms { get; set; }
        }

        public string SendSms(SmsItem objSmsItem)
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            string apiUrl = "https://www.api.celitix.com/rest/sms/sendsms"; // your actual API URL
            string apiKey = " 149303300358356463460606565563599600"; // your real API key only for git demo but real is working on server

            // 1️⃣ Prepare request JSON
            var smsData = new
            {
                listsms = new[]
                {
            new
            {
                sms = objSmsItem.sms,
                mobiles = objSmsItem.mobiles,
                senderid = objSmsItem.senderid,
                tempid = objSmsItem.tempid,
                entityid = objSmsItem.entityid,
                unicode = objSmsItem.unicode
               // variables = new[] { otp } // if Celitix supports DLT variables
            }
        }
            };

            // 2️⃣ Convert to JSON
            string jsonData = JsonConvert.SerializeObject(smsData);

            // 3️⃣ Create WebRequest
            var request = (HttpWebRequest)WebRequest.Create(apiUrl);
            request.Method = "POST";
            request.ContentType = "application/json";
            request.Headers.Add("key", apiKey);
            request.Accept = "application/json";

            // 4️⃣ Write JSON body
            using (var streamWriter = new StreamWriter(request.GetRequestStream()))
            {
                streamWriter.Write(jsonData);
                streamWriter.Flush();
                streamWriter.Close();
            }

            // 5️⃣ Get response
            try
            {
                var response = (HttpWebResponse)request.GetResponse();
                using (var streamReader = new StreamReader(response.GetResponseStream()))
                {
                    string result = streamReader.ReadToEnd();
                    return result; // API response (JSON)
                }
            }
            catch (WebException ex)
            {
                using (var streamReader = new StreamReader(ex.Response.GetResponseStream()))
                {
                    string errorResponse = streamReader.ReadToEnd();
                    return "Error: " + errorResponse;
                }
            }
        }

    }
}
