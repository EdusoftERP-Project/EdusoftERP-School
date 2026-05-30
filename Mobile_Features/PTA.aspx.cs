using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Web.Services;
using System.Globalization;
using System.Web.Configuration;
using System.Text.RegularExpressions;
using System.Net;
using RestSharp;
using System.Threading.Tasks;

public partial class Master_NewsAnnouncement : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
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
            string Access = myCookie["Access"].ToString();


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
            HttpContext.Current.Session["Access"] = Access;
        }
    }


    [WebMethod]
    public static string DeleteMssg(string ID)
    {
        OperationClass operation = new OperationClass();
        string strResult = "";
        #region
        //        string query = string.Format(@"if exists(Select * from tblPTA where ID='{0}')
//begin delete from tblPTA where ID='{0}'
// Select 100
//end else begin select -100 end
// ", ID);
        //        strResult = operation.ExecuteScalar4Command(query);
        #endregion
        using (SqlConnection heartconnected = new SqlConnection(WebConfigurationManager.ConnectionStrings["SqlCon"].ToString()))
        {
            heartconnected.Open();
            SqlCommand moti = new SqlCommand("Arvind_GetPTAForMobileFeature", heartconnected);
            moti.CommandType = CommandType.StoredProcedure;
            moti.Parameters.AddWithValue("@Acadmic_Year", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            moti.Parameters.AddWithValue("@Id", ID);
            moti.Parameters.AddWithValue("@DeleteMssg", "delete");
            int chale_key = moti.ExecuteNonQuery();
            if (chale_key != 0)
            {
                strResult = "100";
            }
            else
            {
                strResult = "-100";
            }

        }
        return strResult;
    }

    [WebMethod]
    public static string insertnews(List<string> ilist)
    {
        string insertstr = "", strresult = "", conn11="";
        OperationClass operation = new OperationClass();
        DateTime date = new DateTime();
        if (ilist[0] != "null" && ilist[0] != "" && ilist[0] != "dd/MM/yyyy" && ilist[0] != null)
        {
            date = DateTime.ParseExact(ilist[0], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            conn11 = date.ToString("MM/dd/yyyy");

        }
        else
        {
            ilist[0] = null;
        }
        string nfjdhjf = Convert.ToString(HttpContext.Current.Session["UserID"]);
        //var watch = ilist[1] + " " + ilist[2];
        ilist[3] = ilist[3].Replace("'", "''");
        ilist[4] = ilist[4].Replace("'", "''");
        var watch = ilist[1] + " " + ilist[2];
        try
        {
            if(Convert.ToString(HttpContext.Current.Session["UserID"])=="1" || Convert.ToString(HttpContext.Current.Session["UserName"]).ToLower() == "superadmin")
            {
                #region
                //if (ilist[6] == "1")
                //{
                //    insertstr = string.Format(@"insert into tblPTA(TodayDate,Timing,Subject,Description,Active,Created_On,Created_By,Acadmic_Year) values('{0}','{1}','{2}','{3}',{4},getdate(),{5},{6})select 100", conn11, watch, ilist[3], ilist[4], ilist[5], HttpContext.Current.Session["UserID"], HttpContext.Current.Session["Year"]);
                //}
                //else
                //{
                //    insertstr = string.Format(@"if exists(select * from tblPTA where Timing='{1}' and TodayDate='{0}')update tblPTA set Subject='{2}',Description='{3}',Active={4},Modified_On=getdate(),Modified_By={5} where Timing='{1}' and TodayDate='{0}' select 101", conn11, watch, ilist[3], ilist[4], ilist[5], HttpContext.Current.Session["UserID"]);
                //}
                //strresult = operation.ExecuteScalar4Command(insertstr);
                #endregion
                using (SqlConnection heartconnected = new SqlConnection(WebConfigurationManager.ConnectionStrings["SqlCon"].ToString()))
                {
                    heartconnected.Open();
                    SqlCommand moti = new SqlCommand("Arvind_InsertPTAForMobileFeature", heartconnected);
                    moti.CommandType = CommandType.StoredProcedure;
                    moti.Parameters.AddWithValue("@TodayDate", conn11);
                    moti.Parameters.AddWithValue("@Timing", watch);
                    moti.Parameters.AddWithValue("@Subject", ilist[3].ToString());
                    moti.Parameters.AddWithValue("@Description", ilist[4].ToString());
                    moti.Parameters.AddWithValue("@Active", ilist[5].ToString());
                    moti.Parameters.AddWithValue("@Userid", Convert.ToInt32(HttpContext.Current.Session["UserID"]));
                    moti.Parameters.AddWithValue("@Acadmic_Year", Convert.ToInt32(HttpContext.Current.Session["Year"]));
                    int chale_key = moti.ExecuteNonQuery();
                    if (ilist[6] == "1")
                    {
                        strresult = "143";

                        SendNotificationdata(ilist[3].ToString().Trim(), ilist[4].ToString().Trim());
                    }
                    else
                    {
                        strresult = "766";
                        SendNotificationdata(ilist[3].ToString().Trim(), ilist[4].ToString().Trim());
                    }
                    heartconnected.Close();
                }
            }
        }
        catch (Exception ex)
        {
        }
        return strresult;
    }

    [WebMethod]
    public static string SendNotificationdata(string Subject, string description)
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
            SqlCommand cmd = new SqlCommand("SkApi_SendPTANotificationStudentdata", con);
            cmd.CommandType = CommandType.StoredProcedure;          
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
                    url = string.Format(@"https://cnotify.edusofterp.co.in/PostNotification.aspx?DeviceTokens={0}&Body={1}&Title={2}&Notice=PTA&SenderModule=Student&ProjectID=EDUDEM",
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



    [WebMethod]
    public static List<BusinessEntities> getdetails()
    {
        string details = "";
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            if (Convert.ToString(HttpContext.Current.Session["UserID"]) == "1" || Convert.ToString(HttpContext.Current.Session["UserName"]).ToLower() == "superadmin")
            {
                #region
                //details = string.Format(@"select Id,convert(varchar,TodayDate,103) as 'Date',Timing,Subject,Description,Active from tblPTA where Acadmic_Year={0} order by TodayDate desc", HttpContext.Current.Session["Year"]);
                //DataTable dt = operation.GetTable4Command(details);
                #endregion
                DataTable dt = new DataTable();
                using (SqlConnection moti = new SqlConnection(WebConfigurationManager.ConnectionStrings["SqlCon"].ToString()))
                {
                    moti.Open();
                    SqlCommand di_ = new SqlCommand("Arvind_GetPTAForMobileFeature", moti);
                    di_.CommandType = CommandType.StoredProcedure;
                    di_.Parameters.AddWithValue("@Acadmic_Year", Convert.ToInt32(HttpContext.Current.Session["Year"]));
                    di_.Parameters.AddWithValue("@Id", "0");
                    di_.Parameters.AddWithValue("@DeleteMssg", "Moti");
                    SqlDataAdapter da = new SqlDataAdapter(di_);
                    da.Fill(dt);
                    moti.Close();
                    if (dt.Rows.Count > 0)
                    {
                        foreach (DataRow rows in dt.Rows)
                        {
                            BusinessEntities buss = new BusinessEntities();
                            buss.ID = Convert.ToInt32(rows["Id"]);
                            buss.Date = Convert.ToString(rows["Date"]);
                            buss.Time = Convert.ToString(rows["Timing"]);
                            buss.Subject = Convert.ToString(rows["Subject"]);
                            buss.School = Convert.ToString(rows["Description"]);
                            buss.AccountId = Convert.ToInt16(rows["Active"]);
                            ilist.Add(buss);
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }
    [WebMethod]
    public static List<BusinessEntities> fetchdetails(int Id)
    {
        string details = "", result = "";
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            #region
            //details = string.Format(@"select Id,convert(varchar,TodayDate,103) as 'Date',Timing,Subject,Description,Active from tblPTA where Id={0}", Id);
            //DataTable dt = operation.GetTable4Command(details);
            #endregion
            DataTable dt = new DataTable();
            using (SqlConnection moti = new SqlConnection(WebConfigurationManager.ConnectionStrings["SqlCon"].ToString()))
            {
                moti.Open();
                SqlCommand di_ = new SqlCommand("Arvind_GetPTAForMobileFeature", moti);
                di_.CommandType = CommandType.StoredProcedure;
                di_.Parameters.AddWithValue("@Acadmic_Year", Convert.ToInt32(HttpContext.Current.Session["Year"]));
                di_.Parameters.AddWithValue("@Id", Id);
                di_.Parameters.AddWithValue("@DeleteMssg", "Moti");
                SqlDataAdapter da = new SqlDataAdapter(di_);
                da.Fill(dt);
                moti.Close();
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow rows in dt.Rows)
                    {
                        BusinessEntities buss = new BusinessEntities();
                        buss.ID = Convert.ToInt32(rows["Id"]);
                        buss.Date = Convert.ToString(rows["Date"]);
                        buss.Time = Convert.ToString(rows["Timing"]);
                        buss.Subject = Convert.ToString(rows["Subject"]);
                        buss.School = Convert.ToString(rows["Description"]);
                        buss.AccountId = Convert.ToInt16(rows["Active"]);
                        ilist.Add(buss);
                    }
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }
}