using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Web.Configuration;
using System.Net;
using RestSharp;
using System.Threading.Tasks;
using System.IO;

public partial class Entry_NotificationTeachersEntry : System.Web.UI.Page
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
        if (Request.Files.Count > 0 && Request.Form["action"] != null && Request.Form["action"] == "uploadSNoticeImage")
        {

            HttpPostedFile file = Request.Files[0];

            string fileName = Path.GetFileName(file.FileName);

            string newDriveUrl = OperationClass.UploadFileToGoogleDriveFromStream(
                file.InputStream,
                fileName,
                "EdusoftERP/Notice/Staff"
            );

            string json = "{ \"msg\":\"Success\", \"url\":\"" + newDriveUrl + "\", \"fileName\":\"" + fileName + "\" }";

            Response.Clear();
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();

        }
    }


    [WebMethod]
    public static string GetPostList()
    {
        string strResult = "";
        OperationClass operation = new OperationClass();
        System.Data.DataTable dt = new System.Data.DataTable();

        string qry = string.Format(@"SELECT distinct  designationcode,designation FROM tblDesignationMaster ORDER BY designation;");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }

    [WebMethod]
    public static List<string> GetStaffName(string StaffName, string Department)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string condition = "";
            if (Department.ToLower() != "yyy" && Department.ToLower() != "--select--")
            {
                condition += "and post='" + Department + "'";
            }
            string selectstatment = string.Format(@"Select ID,Name,StaffType,post from tbl_HRInterviewMasternew Where Name like '%{0}%' {1}", StaffName, condition);
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["ID"]) + "|" +
                        Convert.ToString(rows["Name"]) + "|" +
                        Convert.ToString(rows["StaffType"]) + "|" +
                        Convert.ToString(rows["post"]));

            }

        }
        catch (Exception ex)
        {
        }
        return ilist;
    }



    [WebMethod]
    public static string InsertNotification(string radioval, string checkval, string sub, string msg, string id, string ForStaff, string ForDepartment, string HiddenimagePathPhoto, string hiddenFileNameimg)
    {
        string strResult = "";
        OperationClass operation=new OperationClass();

        string year = HttpContext.Current.Session["Year"].ToString();


        if (radioval == "1")
        {
            string insertstatement = string.Format(@" insert into tblTeacherNotification
(Subject,Messg,IsActive,CreatedOn,CreatedBy,ForDepartment,ForStaff,image_Path,image_name,IsMobileUpload,Acadmic_year) values(N'{0}',N'{1}','{2}',getDate(),'{3}','{4}','{5}','{6}','{7}',0,{8}) select 100 ",
sub.Replace("'", "''").Trim(), msg.Replace("'", "''").Trim(), checkval, HttpContext.Current.Session["UserID"].ToString(), ForDepartment, ForStaff, HiddenimagePathPhoto, hiddenFileNameimg, year);



            object result = operation.ExecuteScalar4Command(insertstatement);

            if (result != null)
                strResult = result.ToString();
            else
                strResult = "-100";

            SendNotificationdata(sub.Replace("'", "''").Trim(), msg.Replace("'", "''").Trim(), ForStaff, ForDepartment);
        }
        else
        {
            string updateStatement = string.Format(@"  update tblTeacherNotification set Subject=N'{1}',
Messg=N'{2}',IsActive='{3}',ModifiedOn=getDate(),ModifiedBy='{4}',image_Path='{5}',image_name='{6}' where id='{0}' select 200 ", id, sub.Replace("'", "''").Trim(), msg.Replace("'", "''").Trim(), checkval, HttpContext.Current.Session["UserID"].ToString(), HiddenimagePathPhoto, hiddenFileNameimg);

            object result = operation.ExecuteScalar4Command(updateStatement);

            if (result != null)
                strResult = result.ToString();
            else
                strResult = "-100";
            SendNotificationdata(sub.Replace("'", "''").Trim(), msg.Replace("'", "''").Trim(), ForStaff, ForDepartment);
        }

        return strResult;
    }
   
    
    
    
    
    [WebMethod]
    public static string SendNotificationdata(string Subject, string description,string ForStaff, string ForDepartment)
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
            SqlCommand cmd = new SqlCommand("SkApi_SendNoticeNotificationStaffdata", con);
            cmd.CommandType = CommandType.StoredProcedure;           
            cmd.Parameters.AddWithValue("@Acadmic_Year", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            cmd.Parameters.AddWithValue("@Forstaff", ForStaff);
            cmd.Parameters.AddWithValue("@ForDepartment", ForDepartment);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable Studentdt = new DataTable();
            sda.Fill(Studentdt);
            con.Close();            
            Task.Run(() =>
            {               
                Task.Delay(5000).Wait(); 
                foreach (DataRow dtRow in Studentdt.Rows)
                {                    
                    url = string.Format(@"https://cnotify.edusofterp.co.in/PostNotification.aspx?DeviceTokens={0}&Body={1}&Title={2}&Notice=Notice&SenderModule=Teacher&ProjectID=EDUDEM",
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
    public static IList<BusinessEntities> GetNotification()
    {
        IList<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation=new OperationClass();
        string StaffName = "",Department="";


        string year = HttpContext.Current.Session["Year"].ToString();


        string selectStatement = string.Format(@"Select id,subject,messg,Convert(varchar(10),CreatedOn,103)as Date,case When IsActive=1 then 'Active' when IsActive=0 then 'InAcctive'
when IsActive is null then 'InAcctive' end as State,
case when ForDepartment='--Select--' then '--' else ForDepartment end ForDepartment,ForStaff from tblTeacherNotification where Acadmic_year='{0}'", year);

        //string selectStatement = string.Format(@"Select ID,Subject,messg,ForDepartment,ForStaff from tblTeacherNotification");


        DataTable dt = operation.GetTable4Command(selectStatement);
        if (dt.Rows.Count > 0)
        {
            foreach(DataRow row in dt.Rows)
            {
                if (row["ForStaff"].ToString().ToLower()!="yyy")
                {
                StaffName = operation.ExecuteScalar4Command(string.Format(@"Select Name from tbl_HRInterviewMaster where Id='{0}'", row["ForStaff"].ToString()));
                }
                else
                {
                    StaffName="YYY";
                }

                BusinessEntities business = new BusinessEntities();
                business.ID = Convert.ToInt32(row["id"]);
                business.Subject = Convert.ToString(row["subject"]);
                business.FatherMail = Convert.ToString(row["messg"]);
                business.Date = Convert.ToString(row["Date"]);
                business.Name = StaffName;
                business.GroupName = Convert.ToString(row["ForDepartment"]);
                ilist.Add(business);
            }
        }
        return ilist;
    }


    [WebMethod]
    public static string GetEditData(string id)
    {
        string strResult = "";
        OperationClass operation=new OperationClass();

        string year = HttpContext.Current.Session["Year"].ToString();

        string selectStatement = string.Format(@"   Select ID,upper(Subject) Subject,upper(messg) messg,IsActive,upper(forDepartment) forDepartment  ,upper(ForStaff) ForStaff,case when IsMobileUpload=1
then (select distinct ApiUrl from tblcompanymaster where  isnull(ApiUrl,'A')!='A')+replace(image_Path collate database_default,'../','') else  
image_Path end image_Path,image_name from tblTeacherNotification where ID={0} and Acadmic_year='{1}'", id, HttpContext.Current.Session["Year"].ToString());

//        string selectStatement = string.Format(@"Select a.ID,Subject,messg,IsActive,b.Name,b.Department from tblTeacherNotification a,tbl_HRInterviewMaster b
//where a.ForStaff=b.ID and a.ForStaff!='yyy'");

        
        DataTable dt = operation.GetTable4Command(selectStatement);

        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }


    [WebMethod]
    public static string DeleteMssg(string ID)
    {
        OperationClass operation = new OperationClass();
        string strResult = "";

        string year = HttpContext.Current.Session["Year"].ToString();


        string query = string.Format(@"if exists(Select * from tblTeacherNotification where ID='{0}')begin delete from tblTeacherNotification where ID='{0}' and Acadmic_year='{1}' Select 100
end else begin select -100 end", ID, HttpContext.Current.Session["Year"].ToString());
        strResult = operation.ExecuteScalar4Command(query);
        return strResult;
    }


}