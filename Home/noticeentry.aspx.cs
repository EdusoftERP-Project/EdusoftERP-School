using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Web.Services;
using System.Globalization;
using System.IO;
using System.Text;
using System.Net;
using System.Text.RegularExpressions;
using System.Data.SqlClient;
using System.Web.Configuration;
using RestSharp;

public partial class Home_noticeentry : System.Web.UI.Page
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

//    [WebMethod]
//    public static string insertnotice(string batchcode, string ClassID, string Division, string student, string IsActive, string date, string Notice, Int32 Isupdate)
//    {
//        OperationClass operation = new OperationClass();
//        string insertstatement = "";
//        DataTable dt=new DataTable();
//        DateTime datestart = new DateTime();
//        List<BusinessEntities> ilist = new List<BusinessEntities>();
       
//        string condition = "", condition1 = "", orderClause = "", conn="";

//        datestart = DateTime.ParseExact(date, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
//        date = datestart.ToString("MM/dd/yyyy");

//        if (batchcode == "YYY")
//        {
//            batchcode = "All";
//            ClassID = "All";
//            Division = "All";
//            student = "All";
//        }
//        try
//        {
//            if (Isupdate == 1)
//            {
//                insertstatement = string.Format(@"insert into tblstudentnotice (Section,std,div,student_code,notice,issuedate,isactive,acadmic_year)
//                                  values('{0}','{1}','{2}','{3}','{4}','{5}','{6}',{7}) select 1 ", batchcode, ClassID, Division, student, Notice, date, IsActive, Convert.ToInt32(HttpContext.Current.Session["Year"]));
//                conn = operation.ExecuteScalar4Command(insertstatement);
//            }
//            else 
//            {
//                insertstatement = string.Format(@"update tblstudentnotice set Section='{0}',std='{1}',div='{2}',student_code='{3}',notice='{4}',issuedate='{5}',isactive='{6}' where id={8}", 
//                    batchcode, ClassID, Division, student, Notice, date, IsActive);
//                conn = operation.ExecuteScalar4Command(insertstatement);
            
//            }
           
//        }
//        catch (Exception ex)
//        {
//            return null;
//        }
//        return conn;
//    }




    [WebMethod]
    public static string DeleteMssg(string ID)
    {
        OperationClass operation = new OperationClass();
        string strResult = "";
        string query = string.Format(@"if exists(Select * from tblstudentnotice where Id='{0}')
begin delete from tblstudentnotice where Id='{0}'
 Select 100
end else begin select -100 end
 ", ID);
        strResult = operation.ExecuteScalar4Command(query);
        return strResult;
    }



    [WebMethod]
    public static string insertnotice(List<string> ilist)
    {
        string insertstr = "", strresult = "", conn11 = "";
        OperationClass operation = new OperationClass();
        DateTime date = new DateTime();       
        ilist[5] = ilist[5].Replace("'", "''");

        if (ilist[0] != "null" && ilist[0] != "" && ilist[0] != "dd/MM/yyyy" && ilist[0] != null)
        {
            date = DateTime.ParseExact(ilist[0], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            conn11 = date.ToString("MM/dd/yyyy");

        }
        else
        {
            ilist[0] = null;
        }

        if (ilist[1] == "YYY")
        {
            ilist[1] = "All";
            ilist[2] = "All";
            ilist[3] = "All";
            ilist[4] = "All";
        }

        if (ilist[2] == "Select" || ilist[2].ToLower() == "select")
        {
            ilist[2] = "All";
        }

        if (ilist[3] == "Select" || ilist[3].ToLower() == "select")
        {
            ilist[3] = "All";
        }       
        try
        {
                if (ilist[7] == "1")
                {
                    insertstr = string.Format(@"insert into tblstudentnotice (Section,std,div,student_code,notice,issuedate,isactive,acadmic_year,subject,created_by,image_Path,image_name)
                                values('{0}','{1}','{2}','{3}',N'{4}','{5}','{6}',{7},N'{8}','{9}','{10}','{11}') select 1 ",
ilist[1], ilist[2], ilist[3], ilist[4], ilist[5].Replace("'", "''").Trim(), conn11, ilist[6], HttpContext.Current.Session["Year"], ilist[8].Replace("'", "''").Trim(), HttpContext.Current.Session["username"], ilist[9], ilist[10]);
                    strresult = operation.ExecuteScalar4Command(insertstr);
                    //SendNotificationdata(ilist[1], ilist[2], ilist[3], ilist[4], ilist[5], ilist[8]);
                } 
                else                               
                {
                    int id = Convert.ToInt32(HttpContext.Current.Session["ID"]);
                    string ID1 = id.ToString();
                    insertstr = string.Format(@"update tblstudentnotice set Section='{0}',std='{1}',div='{2}',student_code='{3}',notice=N'{4}',issuedate='{5}',isactive={7},subject=N'{8}',image_Path='{9}',image_name='{10}'
                                    where id='{6}' select 2", ilist[1], ilist[2], ilist[3], ilist[4], ilist[5].Replace("'", "''").Trim(), conn11, ID1, ilist[6], ilist[8].Replace("'", "''").Trim(), ilist[9], ilist[10]);
                    strresult = operation.ExecuteScalar4Command(insertstr);
                    //SendNotificationdata(ilist[1], ilist[2], ilist[3], ilist[4], ilist[5], ilist[8]);
                }
               
       
        }
        catch (Exception ex)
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
            //string msg2 = mobile;
            string msg2 = "";
            msg2 = Regex.Replace(msg2, @"\r\n", @"%0A");
            msg2 = Regex.Replace(msg2, @" ", @"");
            SqlConnection con = new SqlConnection(WebConfigurationManager.ConnectionStrings["SqlCon"].ToString());
            con.Open();
            SqlCommand cmd = new SqlCommand("Arvind_SendNotificationStudentdata", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Batch_Code", Section);
            cmd.Parameters.AddWithValue("@Class_Name", Standard);
            cmd.Parameters.AddWithValue("@Division", Division);
            cmd.Parameters.AddWithValue("@studentcode", StudentCode);
            cmd.Parameters.AddWithValue("@Acadmic_Year", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            //cmd.Parameters.AddWithValue("", Subject);
            //cmd.Parameters.AddWithValue("", description);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable Studentdt = new DataTable();
            sda.Fill(Studentdt);
            con.Close();
            foreach (DataRow dtRow in Studentdt.Rows)
            {
                
                if (Convert.ToString(dtRow["DeviceID"].ToString().Trim()) != "NOT_HERE")
                {

                    url = string.Format(@"https://notify.esuor.com/api/Notification/PostNotification?TokenID=51080B32-9FAF-4651-A7AC-AA1A76AC172B&ids={0}&Message={1}&Title={2}",
                            Convert.ToString(dtRow["DeviceID"].ToString().Trim()), description, msg1);

                    ServicePointManager.Expect100Continue = true;
                    ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
                    ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
                    var client = new RestClient(url);                    
                    var request = new RestRequest("", Method.Get);
                    request.AddHeader("ClientID", "LvG0KJVGlRmf3YdKclpLa3VkYEzuqpUZ");
                    request.AddHeader("clientSecret", "A5D3QwD3yRw4aFUI");
                    //request.AddHeader("Content-Type", "application/json; charset=utf-8");
                    var response = client.Execute(request);                    
                    //if (response.ErrorException != null)
                    //{
                    //    throw new ApplicationException("Error retrieving users: " + response.ErrorException.Message);
                    //}

                    //if (!response.IsSuccessful)
                    //{
                    //    throw new ApplicationException("Error retrieving users: " + response.StatusCode + " " + response.StatusDescription);
                    //}
                }
                else
                {
                    //om sir given (DeviceID is NULL)
                    url = string.Format(@"https://notify.esuor.com/api/Notification/PostNotification?TokenID=51080B32-9FAF-4651-A7AC-AA1A76AC172B&ids=fk0wF1bHT1iCCjSE7BQgfZ:APA91bHBVAPNkHTmmZdvc-jEzaD9LdHA2zjQ-F3ejL36EukIMsRou-kC_PHk-usKwPCpvNzAqrdeS0UpwyEGZSErWYuC1RI1wurnCGU7AeyvqdrV_3ICikx2QjDxJo55EIBaAzhE4Yu8&Message={1}&Title={2}", Convert.ToString(dtRow["DeviceID"].ToString().Trim()), description, msg1);
                    HttpWebRequest req1 = null;
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls;
                    req1 = (HttpWebRequest)WebRequest.Create(url);
                    req1.Method = "GET";
                    WebProxy myProxy = new WebProxy("120.198.230.8:81");
                    req1.Proxy = myProxy;
                }                
            }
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
            if (Convert.ToString(HttpContext.Current.Session["UserID"]) == "1")
            {
                details = string.Format(@"select Id,Section,std,div,Student_code,notice ,convert(varchar,issuedate,103) as 'Date',isactive ,subject
from tblstudentnotice where Acadmic_Year={0} 
                order by issuedate desc", HttpContext.Current.Session["Year"]);
                DataTable dt = operation.GetTable4Command(details);
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow rows in dt.Rows)
                    {
                        BusinessEntities buss = new BusinessEntities();
                        buss.ID = Convert.ToInt32(rows["Id"]);
                        buss.Date = Convert.ToString(rows["Date"]);
                        buss.Time = Convert.ToString(rows["Section"]);
                        buss.Subject = Convert.ToString(rows["std"]);
                        buss.School = Convert.ToString(rows["div"]);
                        buss.Applicant = Convert.ToString(rows["Student_code"]);
                        buss.GRNumber = Convert.ToString(rows["notice"]);
                        buss.AccountId = Convert.ToInt16(rows["isactive"]);
                        buss.Name1 = Convert.ToString(rows["subject"]);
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


    [WebMethod]
    public static List<BusinessEntities> fetchdetails(int Id)
    {
        string details = "", result = "";
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        HttpContext.Current.Session["ID"] = Id;
        try
        {
            details = string.Format(@"select  Id,Section,std,div,Student_code,notice,subject,
             convert(varchar,issuedate,103) as 'Date',isactive,case when IsMobileUpload=1
then (select distinct ApiUrl from tblcompanymaster where  isnull(ApiUrl,'A')!='A')+replace(image_Path collate database_default,'../','') else  
image_Path end image_Path,image_name from tblstudentnotice where Id={0}", Id);
            DataTable dt = operation.GetTable4Command(details);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities buss = new BusinessEntities();
                    buss.ID = Convert.ToInt32(rows["Id"]);
                    buss.Date = Convert.ToString(rows["Date"]);
                    buss.Time = Convert.ToString(rows["Section"]);
                    buss.Subject = Convert.ToString(rows["std"]);
                    buss.School = Convert.ToString(rows["div"]);
                    buss.Applicant = Convert.ToString(rows["Student_code"]);
                    buss.GRNumber = Convert.ToString(rows["notice"]);
                    buss.AccountId = Convert.ToInt16(rows["isactive"]);
                    buss.Name1 = Convert.ToString(rows["subject"]);
                    buss.Imagepath = Convert.ToString(rows["image_Path"]);
                    buss.ImagepathF = Convert.ToString(rows["image_name"]);                   
                    ilist.Add(buss);
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }
}   
