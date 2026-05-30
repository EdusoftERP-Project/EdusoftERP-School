using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using System.Data;
using System.Data.SqlClient;
using System.Web.Configuration;
using System.Net;
using System.Text.RegularExpressions;
using System.Data.SqlClient;
using System.Web.Configuration;
using RestSharp;
using System.Threading.Tasks;

public partial class Reports_StudentNotice : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
                     
            if (Request.QueryString["Isupdate"] != null && Request.QueryString["Year"] != null)
            {
                HttpContext.Current.Session["UserID"] = null;
                HttpContext.Current.Session["Name"] = null;
                HttpContext.Current.Session["Isupdate"] = null;
                HttpContext.Current.Session["UserID"] = "1";
                HttpContext.Current.Session["Name"] = "admin";
                HttpContext.Current.Session["Isupdate"] = Request.QueryString["Isupdate"];
                HttpContext.Current.Session["Year"] = Request.QueryString["Year"];
            }
            else
            {
                HttpCookie myCookie = Request.Cookies["myCookie"];

                if (myCookie == null)
                {
                    Response.Redirect("~/frmlogin.aspx", false);
                }
                else
                {
                    string UName = myCookie["UName"].ToString();
                    string AC = myCookie["AC"].ToString();

                    string UI = myCookie["UI"].ToString();
                    string Name = myCookie["Name"].ToString();
                    string GroupID = myCookie["GroupID"].ToString();
                    string GroupName = myCookie["GroupName"].ToString();
                    string Year = myCookie["Year"].ToString();
                    string Sname = myCookie["Sname"].ToString();
                    string trust = myCookie["trust"].ToString();


                    //Yes userId is found. Mission accomplished.
                    HttpContext.Current.Session["UserName"] = UName;
                    HttpContext.Current.Session["acadmicyear"] = AC;

                    HttpContext.Current.Session["UserID"] = UI;
                    HttpContext.Current.Session["Name"] = Name;
                    HttpContext.Current.Session["GroupID"] = GroupID;
                    HttpContext.Current.Session["GroupName"] = GroupName;
                    HttpContext.Current.Session["Year"] = Year;
                    HttpContext.Current.Session["Sname"] = Sname;
                    HttpContext.Current.Session["trust"] = trust;
                }
            }
        }        
    }   
    [WebMethod]
    public static List<BusinessEntities> InsertUpdate(string Radio)
    {       
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        DataTable Moti = new DataTable();       
        try
        {
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
            string BatchCodeList = string.Join(",", batchCodes);
            SqlConnection spflt = new SqlConnection(WebConfigurationManager.ConnectionStrings["SqlCon"].ToString());
            spflt.Open();
            SqlCommand love = new SqlCommand("Arvind_GetHideShowStudentNoticeReportData", spflt);
            love.CommandType = CommandType.StoredProcedure;
            love.Parameters.AddWithValue("@acadmic_year", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            love.Parameters.AddWithValue("@RadioType", Convert.ToInt32(Radio.Trim()));
            love.Parameters.AddWithValue("@BatchCode", BatchCodeList);
            SqlDataAdapter Arvind = new SqlDataAdapter(love);
            Arvind.Fill(Moti);
            if (Moti.Rows.Count > 0)
            {
                HttpContext.Current.Session["dt"] = Moti;
                foreach (DataRow row in Moti.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.ID = Convert.ToInt32(row["id"]);
                    bussiness.Date = Convert.ToString(row["issuedate"]);
                    bussiness.BatchCode = Convert.ToString(row["Section"]);
                    bussiness.ClassFor = Convert.ToString(row["Std"]);
                    bussiness.Division = Convert.ToString(row["Div"]);
                    bussiness.Semester = Convert.ToString(row["Student_code"]);
                    bussiness.Note = Convert.ToString(row["Notice"]) == "NULL" ? "" : Convert.ToString(row["Notice"]);
                    bussiness.Subject = Convert.ToString(row["Subject"]) == "NULL" ? "" : Convert.ToString(row["Subject"]);
                    bussiness.subject1 = Convert.ToString(row["isshow"]) == "NULL" ? "" : Convert.ToString(row["isshow"]);
                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist;
    }

    [WebMethod]
    public static string GetAprroved(string Studentid)
    {
        string strresult = "";
        try
        {
            SqlConnection spflt = new SqlConnection(WebConfigurationManager.ConnectionStrings["SqlCon"].ToString());
            spflt.Open();
            SqlCommand love = new SqlCommand("Arvind_GetAprrovedStudentNotices", spflt);
            love.CommandType = CommandType.StoredProcedure;
            love.Parameters.AddWithValue("@acadmic_year", Convert.ToString(HttpContext.Current.Session["Year"]));
            love.Parameters.AddWithValue("@id", Studentid);
            SqlDataAdapter sda = new SqlDataAdapter(love);
            DataTable mummy = new DataTable();
            sda.Fill(mummy);
            spflt.Close();
            if (Convert.ToString(mummy.Rows[0]["Msg"]) == "success")
            {
                strresult = "100";
                String section = Convert.ToString(mummy.Rows[0]["Section"]).Trim();
                string std= Convert.ToString(mummy.Rows[0]["std"]).Trim();
                String div = Convert.ToString(mummy.Rows[0]["div"]).Trim();
                String student_code = Convert.ToString(mummy.Rows[0]["student_code"]).Trim();
                String Description = Convert.ToString(mummy.Rows[0]["Description"]).Trim();
                String Title = Convert.ToString(mummy.Rows[0]["Title"]).Trim();
                SendNotificationdata(section, std, div, student_code, Description, Title);
                
            }
            else
            {
                strresult = "";
            }

        }
        catch (Exception)
        {            
        }
        return strresult;
    }

    [WebMethod]
    public static string SendNotificationdata(string Section, string Standard, string Division, string StudentCode, string description, string Subject)
    {
        string result = "1";
        string url = "";
        OperationClass operation = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operation.AcadmicYear();
        try
        {
            string msg1 = "Subject : " + Subject + "";
            string msg2 = "";
            msg2 = Regex.Replace(msg2, @"\r\n", @"%0A");
            msg2 = Regex.Replace(msg2, @" ", @"");
            IEnumerable<string> description1 = description.Replace("&", "").Split().Take(20);
            description = String.Join(Environment.NewLine, description1.ToArray()) + " .......";
            description = description.Replace("\n", " ");
            SqlConnection con = new SqlConnection(WebConfigurationManager.ConnectionStrings["SqlCon"].ToString());
            con.Open();
            SqlCommand cmd = new SqlCommand("Arvind_SendNotificationStudentdata", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Batch_Code", Section);
            cmd.Parameters.AddWithValue("@Class_Name", Standard);
            cmd.Parameters.AddWithValue("@Division", Division);
            cmd.Parameters.AddWithValue("@studentcode", StudentCode);
            cmd.Parameters.AddWithValue("@Acadmic_Year", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable Studentdt = new DataTable();
            sda.Fill(Studentdt);
            con.Close();            
            Task.Run(() =>
            {
                Task.Delay(5000).Wait();
                foreach (DataRow dtRow in Studentdt.Rows)
                {                 
                    url = string.Format(@"https://cnotify.edusofterp.co.in/PostNotification.aspx?DeviceTokens={0}&Body={1}&Title={2}&Notice=Notice&SenderModule=Student&ProjectID=EDUDEM",
                                             Convert.ToString(dtRow["DeviceID"].ToString().Trim()), description, msg1);
                    ServicePointManager.Expect100Continue = true;
                    ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
                    ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
                    HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                    request.Method = "GET";
                    HttpWebResponse response = (HttpWebResponse)request.GetResponse();
                }
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine("StartSending", url + ex.Message);
        }
        return result;
    }
}