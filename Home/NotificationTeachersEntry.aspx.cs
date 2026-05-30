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


    
    //[WebMethod]
    //public static List<string> GetStaffName(string StaffName)
    //{
    //    List<string> ilist = new List<string>();
    //    OperationClass opration = new OperationClass();
    //    try
    //    {
    //        string caststatement = string.Empty;
    //        string selectstatment = string.Format(@"SELECT distinct UPPER(BatchCode) BatchCode,UPPER(Batch_for) Batch_for,class,upper(Divison) Divison,isnull(Current_Strength,0) Current_Strength,Max_student_Class,batch_Id,acadmic_year,{2} as total_fee FROM tblbatchmaster_new where acadmic_year={0} and batchCode like '{1}%' order by class", Convert.ToInt32(HttpContext.Current.Session["Year"]), caststatement);
    //        DataTable dt = opration.GetTable4Command(selectstatment);
    //        if (dt.Rows.Count > 0)
    //        {
    //            foreach (DataRow rows in dt.Rows)
    //                ilist.Add(Convert.ToString(rows["BatchCode"]) + "|" +
    //                    Convert.ToString(rows["Batch_for"]) + "|" +
    //                    Convert.ToString(rows["class"]) + "|" +
    //                    Convert.ToString(rows["divison"]) + "|" +
    //                    Convert.ToString(rows["total_fee"]) + "|" +
    //                    Convert.ToString(rows["Current_Strength"]) + "|" +
    //                    Convert.ToString(rows["Max_student_Class"]) + "|" +
    //                    Convert.ToString(rows["batch_id"]) + " | " +
    //                    Convert.ToString(rows["acadmic_year"]).ToUpper());

    //        }

    //    }
    //    catch (Exception ex)
    //    {
    //    }
    //    return ilist;
    //}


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

        if (radioval == "1")
        {
            string insertstatement = string.Format(@"if not exists(select * from tblTeacherNotification where id='-10') begin insert into tblTeacherNotification
(Subject,Messg,IsActive,CreatedOn,CreatedBy,ForDepartment,ForStaff,image_Path,image_name) values(N'{0}',N'{1}','{2}',getDate(),'{3}','{4}','{5}','{6}','{7}') select 100 end else begin select -100 end",
sub.Replace("'", "''").Trim(), msg.Replace("'", "''").Trim(), checkval, HttpContext.Current.Session["UserID"].ToString(), ForDepartment, ForStaff, HiddenimagePathPhoto, hiddenFileNameimg);

            strResult = operation.ExecuteScalar4Command(insertstatement);
            SendNotificationdata(sub.Replace("'", "''").Trim(), msg.Replace("'", "''").Trim(), ForStaff, ForDepartment);
        }
        else
        {
            string updateStatement = string.Format(@"if exists(select * from tblTeacherNotification where id='{0}') begin update tblTeacherNotification set Subject=N'{1}',
Messg=N'{2}',IsActive='{3}',ModifiedOn=getDate(),ModifiedBy='{4}',image_Path='{5}',image_name='{6}' where id='{0}' select 200 end else begin select -200 end", id, sub.Replace("'", "''").Trim(), msg.Replace("'", "''").Trim(), checkval, HttpContext.Current.Session["UserID"].ToString(), HiddenimagePathPhoto, hiddenFileNameimg);

            strResult = operation.ExecuteScalar4Command(updateStatement);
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
            foreach (DataRow dtRow in Studentdt.Rows)
            {

                url = string.Format(@"https://notify.esuor.com/api/Notification/PostNotification?TokenID=51080B32-9FAF-4651-A7AC-AA1A76AC172B&ids={0}&Message={1}&Title={2}&key1=Notice&key2=Teacher&ProjectId=DEM",
                        Convert.ToString(dtRow["DeviceID"].ToString().Trim()), description, msg1);

                ServicePointManager.Expect100Continue = true;
                ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
                ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
                var client = new RestClient(url);
                var request = new RestRequest("", Method.Get);
                request.AddHeader("ClientID", "LvG0KJVGlRmf3YdKclpLa3VkYEzuqpUZ");
                request.AddHeader("clientSecret", "A5D3QwD3yRw4aFUI");
                var response = client.Execute(request);

            }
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

        string selectStatement = string.Format(@"Select id,subject,messg,Convert(varchar(10),CreatedOn,103)as Date,case When IsActive=1 then 'Active' when IsActive=0 then 'InAcctive'
when IsActive is null then 'InAcctive' end as State,
case when ForDepartment='--Select--' then '--' else ForDepartment end ForDepartment,ForStaff from tblTeacherNotification");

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

        string selectStatement = string.Format(@"   Select ID,upper(Subject) Subject,upper(messg) messg,IsActive,upper(forDepartment) forDepartment  ,upper(ForStaff) ForStaff,case when IsMobileUpload=1
then (select distinct ApiUrl from tblcompanymaster where  isnull(ApiUrl,'A')!='A')+replace(image_Path collate database_default,'../','') else  
image_Path end image_Path,image_name from tblTeacherNotification where ID={0}", id);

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
        string query = string.Format(@"if exists(Select * from tblTeacherNotification where ID='{0}')begin delete from tblTeacherNotification where ID='{0}' Select 100
end else begin select -100 end",ID);
        strResult = operation.ExecuteScalar4Command(query);
        return strResult;
    }


}