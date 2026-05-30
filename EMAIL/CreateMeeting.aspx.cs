using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using System.Net;
using System.IO;
using System.Text;
using System.Web.Script.Serialization;
using System.Net.Mail;
using System.Globalization;

public partial class CreateMeeting : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request.QueryString["code"] != null)
            {
                HandleGoogleCallback(Request.QueryString["code"]);
            }
        }
    }

    private void HandleGoogleCallback(string code)
    {
        try
        {
            OperationClass opr = new OperationClass();
            DataTable dtSet = opr.GetTable4Command("SELECT TOP 1 * FROM tbl_MeetingSettings");
            if (dtSet.Rows.Count > 0)
            {
                string clientId = dtSet.Rows[0]["ZoomClientId"].ToString(); // Note: Reusing column or adding new
                string googleId = dtSet.Rows[0]["GoogleClientId"].ToString();
                string googleSecret = dtSet.Rows[0]["GoogleSecret"].ToString();
                string redirect = Request.Url.GetLeftPart(UriPartial.Path);

                string url = "https://oauth2.googleapis.com/token";
                string postData = string.Format("code={0}&client_id={1}&client_secret={2}&redirect_uri={3}&grant_type=authorization_code",
                    code, googleId, googleSecret, redirect);
                
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "POST";
                request.ContentType = "application/x-www-form-urlencoded";
                byte[] bytes = Encoding.UTF8.GetBytes(postData);
                using (Stream stream = request.GetRequestStream()) { stream.Write(bytes, 0, bytes.Length); }

                using (WebResponse response = request.GetResponse())
                using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                {
                    string json = reader.ReadToEnd();
                    JavaScriptSerializer js = new JavaScriptSerializer();
                    var data = js.Deserialize<Dictionary<string, object>>(json);
                    if (data.ContainsKey("refresh_token"))
                    {
                        string refreshToken = data["refresh_token"].ToString();
                        // Add column if not exists
                        try { opr.ExecuteScalar4Command("ALTER TABLE tbl_MeetingSettings ADD GoogleRefreshToken nvarchar(MAX) NULL"); } catch { }
                        opr.ExecuteScalar4Command(string.Format("UPDATE tbl_MeetingSettings SET GoogleRefreshToken = '{0}'", refreshToken));
                        Response.Write("<script>alert('Google Meet Authorized Successfully!'); window.location.href='CreateMeeting.aspx';</script>");
                    }
                }
            }
        }
        catch (Exception ex) { 
            Response.Write("<script>alert('Error: " + ex.Message.Replace("'", "") + "');</script>"); 
        }
    }

    private static void SaveSingleMeeting(OperationClass opr, string title, string type, string date, string start, string end, string gId, string pass, string link, string mid, string userId, string year, int id = 0)
    {
        string sql = "";
        if (id > 0)
        {
            sql = string.Format(@"
                UPDATE tbl_OnlineMeeting SET 
                Title=N'{0}', StartTime='{1}', EndTime='{2}', MeetingDate='{3}', GroupID='{4}', Password='{5}', MeetingLink='{6}', MeetingID='{7}'
                WHERE ID={8}",
                title.Replace("'", "''"), start, end, date, gId, pass.Replace("'", "''"), link, mid, id);
        }
        else
        {
            sql = string.Format(@"
                INSERT INTO tbl_OnlineMeeting (Title, MeetingType, MeetingDate, StartTime, EndTime, GroupID, Password, MeetingLink, MeetingID, CreatedBy, Acadmic_Year)
                VALUES (N'{0}', '{1}', '{2}', '{3}', '{4}', '{5}', '{6}', '{7}', '{8}', {9}, {10})",
                title.Replace("'", "''"), type, date, start, end, gId, pass.Replace("'", "''"), link, mid, userId, year);
        }
        opr.ExecuteScalar4Command(sql);
    }

    [WebMethod]
    public static string SaveMeeting(string title, string type, string date, string start, string end, string groupId, string pass, string link, string mid, int id = 0)
    {
        try
        {
            OperationClass opr = new OperationClass();
            
            // Check for Overlapping Meeting
            string checkSql = string.Format(@"
                SELECT COUNT(*) FROM tbl_OnlineMeeting 
                WHERE MeetingDate = '{0}' AND ID != {1}
                AND (
                    ('{2}' >= StartTime AND '{2}' < EndTime) OR 
                    ('{3}' > StartTime AND '{3}' <= EndTime) OR
                    (StartTime >= '{2}' AND StartTime < '{3}')
                )", date, id, start, end);
            
            int count = Convert.ToInt32(opr.ExecuteScalar4Command(checkSql));
            if (count > 0)
            {
                return "{\"error\":\"Conflict: A meeting is already scheduled for this date and time slot. Please select another time.\"}";
            }

            string apiError = "";

            // Check if we have API settings to create a REAL meeting (ZOOM)
            DataTable dtSet = opr.GetTable4Command("SELECT TOP 1 * FROM tbl_MeetingSettings");
            if (dtSet.Rows.Count > 0)
            {
                if (type.ToLower().Contains("zoom"))
                {
                    string clientId = dtSet.Rows[0]["ZoomClientId"].ToString().Trim();
                    string clientSecret = dtSet.Rows[0]["ZoomSecret"].ToString().Trim();
                    string accountId = dtSet.Rows[0]["ZoomAccountId"].ToString().Trim();

                    if (!string.IsNullOrEmpty(clientId) && !string.IsNullOrEmpty(clientSecret))
                    {
                        string token = GetZoomToken(clientId, clientSecret, accountId, out apiError);
                        if (!string.IsNullOrEmpty(token))
                        {
                            var zoomRes = CreateRealZoomMeeting(token, title, date, start, end, pass, out apiError);
                            if (zoomRes != null && zoomRes.ContainsKey("join_url"))
                            {
                                link = zoomRes["join_url"].ToString();
                                mid = zoomRes["id"].ToString();
                            }
                        }
                    }
                }
                else if (type.ToLower().Contains("google"))
                {
                    string gId = dtSet.Rows[0]["GoogleClientId"].ToString().Trim();
                    string gSec = dtSet.Rows[0]["GoogleSecret"].ToString().Trim();
                    string gRef = dtSet.Columns.Contains("GoogleRefreshToken") ? dtSet.Rows[0]["GoogleRefreshToken"].ToString().Trim() : "";

                    if (!string.IsNullOrEmpty(gId) && !string.IsNullOrEmpty(gRef))
                    {
                        string gToken = GetGoogleAccessToken(gId, gSec, gRef, out apiError);
                        if (!string.IsNullOrEmpty(gToken))
                        {
                            link = CreateRealGoogleMeet(gToken, title, date, start, end, out apiError);
                            mid = "GoogleMeet";
                        }
                    }
                }
            }

            if (!string.IsNullOrEmpty(apiError))
            {
                return "{\"error\":\"" + apiError.Replace("\"", "'").Replace("\r", "").Replace("\n", " ") + "\"}";
            }

            // Ensure table exists
            string setupSql = @"
                IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[tbl_OnlineMeeting]') AND type in (N'U'))
                BEGIN
                    CREATE TABLE [dbo].[tbl_OnlineMeeting](
                        [ID] [int] IDENTITY(1,1) NOT NULL,
                        [Title] [nvarchar](250) NULL,
                        [MeetingType] [nvarchar](50) NULL,
                        [MeetingDate] [date] NULL,
                        [StartTime] [nvarchar](50) NULL,
                        [EndTime] [nvarchar](50) NULL,
                        [GroupID] [nvarchar](50) NULL,
                        [Password] [nvarchar](100) NULL,
                        [MeetingLink] [nvarchar](max) NULL,
                        [MeetingID] [nvarchar](100) NULL,
                        [CreatedDate] [datetime] DEFAULT GETDATE(),
                        [CreatedBy] [int] NULL,
                        [Acadmic_Year] [int] NULL
                    )
                END";
            opr.ExecuteScalar4Command(setupSql);

            int userId = HttpContext.Current.Session["UserID"] != null ? Convert.ToInt32(HttpContext.Current.Session["UserID"]) : 0;
            int acadYear = HttpContext.Current.Session["Year"] != null ? Convert.ToInt32(HttpContext.Current.Session["Year"]) : 0;

            SaveSingleMeeting(opr, title, type, date, start, end, groupId, pass, link, mid, userId.ToString(), acadYear.ToString(), id);

            return "{\"link\":\"" + link + "\", \"mid\":\"" + mid + "\"}";
        }
        catch (Exception ex)
        {
            return "{\"error\":\"" + ex.Message.Replace("\"", "'") + "\"}";
        }
    }

    [WebMethod]
    public static List<BusinessEntities> GetStaffByGroup(string groupId)
    {
        List<BusinessEntities> list = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        string condition = "";
        if (groupId != "0" && !string.IsNullOrEmpty(groupId) && groupId.ToLower() != "all groups" && groupId.ToLower() != "select group")
        {
            condition = " and Department = '" + groupId + "'";
        }

        string sql = string.Format(@"select Name as StaffName, ltrim(rtrim(Email)) as BccMail from tbl_hrstaffnew where acadmic_year={0} and isnull(iscancelled,0)!=1 {1} order by StaffName",
            Convert.ToInt32(HttpContext.Current.Session["Year"]), condition);

        DataTable dt = operation.GetTable4Command(sql);
        foreach (DataRow row in dt.Rows)
        {
            if (!string.IsNullOrEmpty(row["BccMail"].ToString()))
            {
                BusinessEntities be = new BusinessEntities();
                be.AM = row["StaffName"].ToString();
                be.PM = row["BccMail"].ToString(); // Email
                list.Add(be);
            }
        }
        return list;
    }

    [WebMethod]
    public static List<BusinessEntities> GetBatchcodemaster()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            string sql = string.Format("select distinct batchcode,BatchId,seqence_no from tblbatchcodemaster where acadmic_year={0} order by seqence_no asc", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dtstandard = operation.GetTable4Command(sql);
            for (int i = 0; i < dtstandard.Rows.Count; i++)
            {
                BusinessEntities business = new BusinessEntities();
                business.BatchCode = Convert.ToString(dtstandard.Rows[i]["batchcode"]);
                ilist.Add(business);
            }
        }
        catch { }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetStandard(string BatchCode)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            string sql = string.Format("select Batch_for,seqence_no from tblBatchmaster where upper(BatchCode) = '{0}' and acadmic_year={1} order by seqence_no", BatchCode.Trim().ToUpper(), Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dtstandard = operation.GetTable4Command(sql);
            for (int i = 0; i < dtstandard.Rows.Count; i++)
            {
                BusinessEntities business = new BusinessEntities();
                business.ClassFor = Convert.ToString(dtstandard.Rows[i]["Batch_for"]);
                ilist.Add(business);
            }
        }
        catch { }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetDivision(string batchcode, string classname)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select distinct batchcode,Class_Name,division,class_id from tblclassmaster where batchcode='{0}' and Class_Name='{1}' and acadmic_year={2}", batchcode, classname, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.strClass = Convert.ToString(rows["Class_Name"]).ToUpper();
                    business.Class = Convert.ToInt32(rows["class_id"]);
                    business.Division = Convert.ToString(rows["division"]).ToUpper();
                    business.BatchCode = Convert.ToString(rows["batchcode"]).ToUpper();
                    ilist.Add(business);
                }
            }
        }
        catch { }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetStudentsByDivision(string batchcode, string classname, string division)
    {
        List<BusinessEntities> list = new List<BusinessEntities>();
        OperationClass oc = new OperationClass();
        try
        {
            string sql = string.Format(@"
                select distinct LTRIM(RTRIM(upper(a.surname) + ' ' + upper(a.name))) as 'StudentName', 
                isnull(d.Email_Address, '') as 'Email'
                from tbladmissionfeemaster a, tblclassmaster c, tblstudentmaster d, tblbatchmaster e
                where a.Batch_Code = c.BatchCode 
                and a.class_name = c.class_name 
                and isnull(a.iscancelled, 0) = 0 
                and a.acadmic_year = c.acadmic_year 
                and a.acadmic_year = e.acadmic_year 
                and a.class_name = e.Batch_for
                and a.division = c.division 
                and a.Applicant_type = CONVERT(varchar, d.student_code) 
                and a.acadmic_year = {0} 
                and a.batch_code = '{1}' 
                and a.class_name = '{2}' 
                and a.division = '{3}'
                order by StudentName", 
                Convert.ToInt32(HttpContext.Current.Session["Year"]), 
                batchcode.Replace("'", "''"), 
                classname.Replace("'", "''"), 
                division.Replace("'", "''"));

            DataTable dt = oc.GetTable4Command(sql);
            foreach (DataRow row in dt.Rows)
            {
                if (!string.IsNullOrEmpty(row["Email"].ToString()))
                {
                    BusinessEntities be = new BusinessEntities();
                    be.AM = row["StudentName"].ToString();
                    be.PM = row["Email"].ToString();
                    list.Add(be);
                }
            }
        }
        catch (Exception ex) {
            // Log error if needed
        }
        return list;
    }

    [WebMethod]
    public static string SendMeetingEmail(string title, string type, string date, string time, string link, string pass, string emails)
    {
        try
        {
            if (!IsValidEmailList(emails)) return "0";

            OperationClass Aru = new OperationClass();
            // Fetching SMTP settings and potentially a template from the database
            // Mimicking the user's provided pattern for dynamic data
            string sqlSettings = "SELECT TOP 1 'edusofterpsolution@gmail.com' as SenderID,'fztw zdkd vokz xhxy' NetworkCredPassword,587 as smtpPort,'smtp.gmail.com' smtpHost FROM tbl_MeetingSettings";
            DataTable dt = Aru.GetTable4Command(sqlSettings);
            
            if (dt.Rows.Count == 0) return "0";

            string senderID = Convert.ToString(dt.Rows[0]["SenderID"]);
            string senderPassword = Convert.ToString(dt.Rows[0]["NetworkCredPassword"]);
            int smtpPort = Convert.ToInt32(dt.Rows[0]["smtpPort"]);
            var smtpHost = Convert.ToString(dt.Rows[0]["smtpHost"]);

            string subject = "Invitation to Attend Online Meeting -" + title;
            
            // Plain Text Dynamic Body as requested
            // HTML Body to make link clickable
            string body = string.Format(@"
<div style='font-family: Arial, sans-serif; line-height: 1.6; color: #333;'>
Dear Participant,<br /><br />
Greetings from {6}<br /><br />
You are cordially invited to attend the online meeting scheduled as per the details below:<br /><br />
<strong>Meeting Details :</strong><br /><br />
<strong>Meeting Title </strong> : {0}<br />
<strong>Date </strong> : {1}<br />
<strong>Time </strong> : {2}<br />
<strong>Platform </strong> : {3}<br /><br />
<strong>Join Meeting Link :</strong><br />
<a href='{4}' style='color: #1a73e8; text-decoration: underline;'>{4}</a><br /><br />
<strong>Meeting Credentials (if applicable) :</strong><br /><br />
<strong>Passcode </strong>: {5}<br /><br />
Kindly join the meeting a few minutes before the scheduled time. Please ensure a stable internet connection for a smooth discussion.<br /><br />
For any assistance or queries, feel free to contact us.<br /><br />
<strong>Regards,<br />
Team | School Management | EdusoftERP | {6}
</strong></div>", 
            title, date, time, type, link, pass, CultureInfo.CurrentCulture.TextInfo.ToTitleCase(HttpContext.Current.Session["Sname"].ToString().ToLower()));

            foreach (string to in emails.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries))
            {
                using (SmtpClient smtp = new SmtpClient(smtpHost, smtpPort))
                {
                    smtp.Credentials = new System.Net.NetworkCredential(senderID, senderPassword);
                    smtp.EnableSsl = true;
                    
                    MailMessage message = new MailMessage(senderID, to.Trim(), subject, body);
                    message.IsBodyHtml = true; 
                    smtp.Send(message);
                }
            }
            
            return "1";
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine("Email error: " + ex.Message);
            return "0"; 
        }
    }

    private static bool IsValidEmail(string email)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(email))
                return true;
            var addr = new System.Net.Mail.MailAddress(email);
            return true;
        }
        catch { return false; }
    }

    private static bool IsValidEmailList(string emails)
    {
        if (string.IsNullOrWhiteSpace(emails))
            return true;

        foreach (string email in emails.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries))
        {
            if (!IsValidEmail(email.Trim()))
                return false;
        }
        return true;
    }

    private static void SendEmailBackground(string fromEmail, string toEmail, string ccEmail, string bccEmail, string subject, string bodyHtml)
    {
        try
        {
            MailMessage mail = new MailMessage();
            mail.From = new MailAddress(fromEmail);

            if (!string.IsNullOrEmpty(toEmail))
            {
                foreach (string addr in toEmail.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries))
                    mail.To.Add(addr.Trim());
            }
            else if (!string.IsNullOrEmpty(bccEmail))
            {
                // If no direct To address, add a placeholder or use From as To
                mail.To.Add(fromEmail);
            }

            if (!string.IsNullOrEmpty(ccEmail))
            {
                foreach (string addr in ccEmail.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries))
                    mail.CC.Add(addr.Trim());
            }

            if (!string.IsNullOrEmpty(bccEmail))
            {
                foreach (string addr in bccEmail.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries))
                    mail.Bcc.Add(addr.Trim());
            }

            mail.Subject = subject;
            mail.Body = bodyHtml;
            mail.IsBodyHtml = true;

            string pass = ConfigurationManager.AppSettings["AdminName"];
            using (SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587))
            {
                smtp.Credentials = new NetworkCredential(fromEmail, pass);
                smtp.EnableSsl = true;
                smtp.Send(mail);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine("Background email failed: " + ex.Message);
        }
    }

    [WebMethod]
    public static List<BusinessEntities> GetMeetings()
    {
        List<BusinessEntities> list = new List<BusinessEntities>();
        try
        {
            OperationClass opr = new OperationClass();
            string sql = string.Format(@"SELECT ID, Title, MeetingType, CONVERT(varchar, MeetingDate, 103) as MeetingDate, StartTime, EndTime, MeetingLink, MeetingID, GroupID, Password FROM tbl_OnlineMeeting WHERE Acadmic_Year={0} ORDER BY CreatedDate DESC", HttpContext.Current.Session["Year"] ?? 0);
            DataTable dt = opr.GetTable4Command(sql);
            foreach (DataRow row in dt.Rows)
            {
                BusinessEntities be = new BusinessEntities();
                be.ID = Convert.ToInt32(row["ID"]);
                be.Subject = row["Title"].ToString();
                be.Time = row["StartTime"].ToString() + " - " + row["EndTime"].ToString();
                be.Date = row["MeetingDate"].ToString();
                be.School = row["MeetingType"].ToString(); 
                be.Imagepath = row["MeetingLink"].ToString(); 
                be.Applicant = row["MeetingID"].ToString();
                be.AM = row["StartTime"].ToString();
                be.PM = row["EndTime"].ToString();
                be.P = row["GroupID"].ToString();
                be.Q = row["Password"].ToString();
                list.Add(be);
            }
        }
        catch { }
        return list;
    }

    [WebMethod]
    public static string SaveSettings(string zoomClientId, string zoomSecret, string zoomAccountId, string googleClientId, string googleSecret)
    {
        try
        {
            OperationClass opr = new OperationClass();
            string setupSql = @"
                IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[tbl_MeetingSettings]') AND type in (N'U'))
                BEGIN
                    CREATE TABLE [dbo].[tbl_MeetingSettings](
                        [ID] [int] IDENTITY(1,1) NOT NULL,
                        [ZoomClientId] [nvarchar](250) NULL,
                        [ZoomSecret] [nvarchar](250) NULL,
                        [ZoomAccountId] [nvarchar](250) NULL,
                        [GoogleClientId] [nvarchar](250) NULL,
                        [GoogleSecret] [nvarchar](250) NULL,
                        [GoogleRefreshToken] [nvarchar](MAX) NULL,
                        [CreatedDate] [datetime] DEFAULT GETDATE()
                    )
                END";
            opr.ExecuteScalar4Command(setupSql);

            // Ensure columns exist for older tables
            try { opr.ExecuteScalar4Command("ALTER TABLE tbl_MeetingSettings ADD GoogleClientId nvarchar(250) NULL"); } catch { }
            try { opr.ExecuteScalar4Command("ALTER TABLE tbl_MeetingSettings ADD GoogleSecret nvarchar(250) NULL"); } catch { }

            opr.ExecuteScalar4Command("DELETE FROM tbl_MeetingSettings"); 
            string sql = string.Format(@"INSERT INTO tbl_MeetingSettings (ZoomClientId, ZoomSecret, ZoomAccountId, GoogleClientId, GoogleSecret) VALUES ('{0}', '{1}', '{2}', '{3}', '{4}')",
                zoomClientId.Replace("'", "''"), zoomSecret.Replace("'", "''"), zoomAccountId.Replace("'", "''"),
                googleClientId.Replace("'", "''"), googleSecret.Replace("'", "''"));
            opr.ExecuteScalar4Command(sql);
            return "1";
        }
        catch (Exception ex) { return ex.Message; }
    }

    [WebMethod]
    public static Dictionary<string, string> GetSettings()
    {
        Dictionary<string, string> dict = new Dictionary<string, string>();
        try
        {
            OperationClass opr = new OperationClass();
            DataTable dt = opr.GetTable4Command("SELECT TOP 1 * FROM tbl_MeetingSettings");
            if (dt.Rows.Count > 0)
            {
                dict.Add("zoomClientId", dt.Rows[0]["ZoomClientId"].ToString());
                dict.Add("zoomSecret", dt.Rows[0]["ZoomSecret"].ToString());
                dict.Add("zoomAccountId", dt.Rows[0]["ZoomAccountId"].ToString());
                dict.Add("googleClientId", dt.Columns.Contains("GoogleClientId") ? dt.Rows[0]["GoogleClientId"].ToString() : "");
                dict.Add("googleSecret", dt.Columns.Contains("GoogleSecret") ? dt.Rows[0]["GoogleSecret"].ToString() : "");
                dict.Add("googleRefreshToken", dt.Columns.Contains("GoogleRefreshToken") ? dt.Rows[0]["GoogleRefreshToken"].ToString() : "");
            }
        }
        catch { }
        return dict;
    }

    private static string GetZoomToken(string clientId, string secret, string accountId, out string error)
    {
        error = "";
        try
        {
            ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072; // TLS 1.2
            string auth = Convert.ToBase64String(Encoding.UTF8.GetBytes(clientId + ":" + secret));
            string url = "https://zoom.us/oauth/token?grant_type=account_credentials&account_id=" + accountId;
            
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "POST";
            request.Headers["Authorization"] = "Basic " + auth;
            
            using (WebResponse response = request.GetResponse())
            using (StreamReader reader = new StreamReader(response.GetResponseStream()))
            {
                string json = reader.ReadToEnd();
                JavaScriptSerializer js = new JavaScriptSerializer();
                var data = js.Deserialize<Dictionary<string, object>>(json);
                return data["access_token"].ToString();
            }
        }
        catch (WebException ex)
        {
            using (var stream = ex.Response.GetResponseStream())
            using (var reader = new StreamReader(stream))
            {
                error = "Auth Error: " + reader.ReadToEnd();
            }
            return null;
        }
        catch (Exception ex) { error = ex.Message; return null; }
    }

    private static Dictionary<string, object> CreateRealZoomMeeting(string token, string title, string date, string start, string end, string pass, out string error)
    {
        error = "";
        try
        {
            string url = "https://api.zoom.us/v2/users/me/meetings";
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "POST";
            request.Headers["Authorization"] = "Bearer " + token;
            request.ContentType = "application/json";

            // Format start_time: 2024-05-13T16:00:00
            string startTimeStr = date + "T" + start + ":00";

            var meetingData = new {
                topic = title,
                type = 2, 
                start_time = startTimeStr,
                duration = 40,
                password = pass,
                timezone = "Asia/Kolkata",
                settings = new { join_before_host = true, mute_upon_entry = true, waiting_room = false }
            };

            JavaScriptSerializer js = new JavaScriptSerializer();
            string postData = js.Serialize(meetingData);
            byte[] bytes = Encoding.UTF8.GetBytes(postData);

            using (Stream stream = request.GetRequestStream())
            {
                stream.Write(bytes, 0, bytes.Length);
            }

            using (WebResponse response = request.GetResponse())
            using (StreamReader reader = new StreamReader(response.GetResponseStream()))
            {
                string json = reader.ReadToEnd();
                return js.Deserialize<Dictionary<string, object>>(json);
            }
        }
        catch (WebException ex)
        {
            using (var stream = ex.Response.GetResponseStream())
            using (var reader = new StreamReader(stream))
            {
                error = "Create Error: " + reader.ReadToEnd();
            }
            return null;
        }
        catch (Exception ex) { error = ex.Message; return null; }
    }

    private static string GetGoogleAccessToken(string clientId, string secret, string refresh, out string error)
    {
        error = "";
        try
        {
            string url = "https://oauth2.googleapis.com/token";
            string postData = string.Format("client_id={0}&client_secret={1}&refresh_token={2}&grant_type=refresh_token",
                clientId, secret, refresh);
            
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "POST";
            request.ContentType = "application/x-www-form-urlencoded";
            byte[] bytes = Encoding.UTF8.GetBytes(postData);
            using (Stream stream = request.GetRequestStream()) { stream.Write(bytes, 0, bytes.Length); }

            using (WebResponse response = request.GetResponse())
            using (StreamReader reader = new StreamReader(response.GetResponseStream()))
            {
                string json = reader.ReadToEnd();
                JavaScriptSerializer js = new JavaScriptSerializer();
                var data = js.Deserialize<Dictionary<string, object>>(json);
                return data["access_token"].ToString();
            }
        }
        catch (Exception ex) { error = "Google Auth Error: " + ex.Message; return null; }
    }

    private static string CreateRealGoogleMeet(string token, string title, string date, string start, string end, out string error)
    {
        error = "";
        try
        {
            string url = "https://www.googleapis.com/calendar/v3/calendars/primary/events?conferenceDataVersion=1";
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "POST";
            request.Headers["Authorization"] = "Bearer " + token;
            request.ContentType = "application/json";

            string sTime = date + "T" + start + ":00Z"; // Simplification
            string eTime = date + "T" + end + ":00Z";

            var eventData = new {
                summary = title,
                start = new { dateTime = sTime },
                end = new { dateTime = eTime },
                conferenceData = new {
                    createRequest = new { requestId = "sample" + DateTime.Now.Ticks, conferenceSolutionKey = new { type = "hangoutsMeet" } }
                }
            };

            JavaScriptSerializer js = new JavaScriptSerializer();
            string postData = js.Serialize(eventData);
            byte[] bytes = Encoding.UTF8.GetBytes(postData);
            using (Stream stream = request.GetRequestStream()) { stream.Write(bytes, 0, bytes.Length); }

            using (WebResponse response = request.GetResponse())
            using (StreamReader reader = new StreamReader(response.GetResponseStream()))
            {
                string json = reader.ReadToEnd();
                var data = js.Deserialize<Dictionary<string, object>>(json);
                if (data.ContainsKey("hangoutLink")) return data["hangoutLink"].ToString();
            }
        }
        catch (WebException ex)
        {
            using (var stream = ex.Response.GetResponseStream())
            using (var reader = new StreamReader(stream)) { error = "Google Meet API Error: " + reader.ReadToEnd(); }
        }
        catch (Exception ex) { error = "Google Meet Error: " + ex.Message; }
        return null;
    }
}

