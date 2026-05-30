using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Globalization;


public partial class HR_Attendance : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

        //if (Session["UserName"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
        //    return;
        //}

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
    public static string GetStaffList()
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        System.Data.DataTable dt = new System.Data.DataTable();
        string qry = string.Format(@"select distinct Staff_Id,a.Name from tbl_HRStaffnew a,tbl_HRInterviewMasternew b where a.staff_id=b.Id ORDER BY Staff_Id;");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }

    [WebMethod]
    public static string GetTotalDays(string dates)
    {
        DateTime date = new DateTime();
        date = Convert.ToDateTime(DateTime.ParseExact(dates, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy"));
        int month = Convert.ToInt32(date.ToString("MM"));
        int year = Convert.ToInt32(date.ToString("yyyy"));
        int totaldays = System.DateTime.DaysInMonth(year, month);
        return totaldays.ToString();
    }



    [WebMethod]
    public static string DisplayByStaffInfo(int Staff_Id)      
    {
        string strResult = string.Empty;
        string PostCondition = string.Empty;
        OperationClass operation = new OperationClass();
        DataTable dt = new DataTable();
        //if (Convert.ToString(Staff_Id).ToUpper() == "YYY")
        //{
        //    PostCondition = string.Format("SELECT a.Id,a.Post,a.Name FROM tbl_HRInterviewMaster a,tbl_HROfferLatter b where b.AppointmentLetter_Issued in(select Id from tbl_HROfferLatter)and a.Id=b.Candidate_Id");
        //}
        //else
        {
            //PostCondition = string.Format("SELECT a.Id,a.Post,a.Name FROM tbl_HRInterviewMaster a,tbl_HROfferLatter b,tbl_HrStaff c where b.AppointmentLetter_Issued in(select Id from tbl_HROfferLatter)and a.Id=b.Candidate_Id and b.Candidate_Id=c.Staff_Id and c.Staff_Id like '{0}%'", Staff_Id);
            PostCondition = string.Format("SELECT a.Id,a.Post,a.Name FROM tbl_HRInterviewMasternew a,tbl_HROfferLatter b,tbl_HrStaffnew c where a.Id=b.Candidate_Id and b.Candidate_Id=c.Staff_Id and c.Staff_Id like '{0}%'", Staff_Id);
        }

        dt = operation.GetTable4Command(PostCondition);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

    [WebMethod]
    public static string DisplayByStaffInfoUpdate(int Staff_Id, string AttendanceDate)
    {
        string strResult = string.Empty;
        string PostCondition = string.Empty;
        OperationClass operation = new OperationClass();
        DataTable dt = new DataTable();
        DateTime attendanceDate = new DateTime();
        attendanceDate = DateTime.ParseExact(AttendanceDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);
       string str2 = attendanceDate.ToString("MM/dd/yyyy");


        //if (Convert.ToString(Staff_Id).ToUpper() == "YYY")
        //{
        //    PostCondition = string.Format("SELECT a.Id,a.Post,a.Name FROM tbl_HRInterviewMaster a,tbl_HROfferLatter b where b.AppointmentLetter_Issued in(select Id from tbl_HROfferLatter)and a.Id=b.Candidate_Id");
        //}
        //else
        {
            PostCondition = string.Format("select a.Id, Name,Post,b.Present,b.AttendanceDate from tbl_HRInterviewMasternew a,tbl_HRAttendance b,tbl_HROfferLatter c where c.AppointmentLetter_Issued in(select Id from tbl_HROfferLatter) and a.Id=c.Candidate_Id and c.Candidate_Id=b.StaffAttendanceId and StaffAttendanceId like '{0}%' and AttendanceDate='{1}'", Staff_Id, str2);
        }

        dt = operation.GetTable4Command(PostCondition);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

    [WebMethod]
    public static string DisplayByPostInfo(string Post)
    {
        string strResult = string.Empty;
        string PostCondition = string.Empty;
        OperationClass operation = new OperationClass();
        DataTable dt = new DataTable();

        if (Post == "YYY" || Post == "yyy")
        {
//            PostCondition = string.Format(@"SELECT a.Id,a.Post,a.Name FROM tbl_HRInterviewMaster a,tbl_HROfferLatter b,tbl_HRStaff c  
//            where b.AppointmentLetter_Issued in(select Id from tbl_HROfferLatter)and a.Id=b.Candidate_Id and a.Id=c.Staff_ID");
            PostCondition = string.Format(@"SELECT a.Id,a.Post,a.Name FROM tbl_HRInterviewMasternew a,tbl_HROfferLatter b,tbl_HRStaffnew c  
            where a.Id=b.Candidate_Id and a.Id=c.Staff_ID");
        }
        else
        {
//            PostCondition = string.Format(@"SELECT a.Id,a.Post,a.Name FROM tbl_HRInterviewMaster a,tbl_HROfferLatter b,tbl_HRStaff c  
//            where a.Id=c.Staff_ID and  b.AppointmentLetter_Issued in(select Id from tbl_HROfferLatter)and a.Id=b.Candidate_Id and Post like '{0}%'", Post);
            PostCondition = string.Format(@"SELECT a.Id,a.Post,a.Name FROM tbl_HRInterviewMasternew a,tbl_HROfferLatter b,tbl_HRStaffnew c  
            where a.Id=c.Staff_ID and a.Id=b.Candidate_Id and Post like '{0}%'", Post);
        }

        dt = operation.GetTable4Command(PostCondition);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

    [WebMethod]
    public static string DisplayByPostInfoUpdate(string Post, string AttendanceDate)
    {
        string strResult = string.Empty;
        string PostCondition = string.Empty;
        OperationClass operation = new OperationClass();
        DataTable dt = new DataTable();
        DateTime attendanceDate = new DateTime();
        attendanceDate = DateTime.ParseExact(AttendanceDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);

        if (Post == "YYY" || Post == "yyy")
        {
            PostCondition = string.Format("select a.Id,a.Name,a.Post,b.Present,b.AttendanceDate from tbl_HRInterviewMasternew a,tbl_HRAttendance b,tbl_HROfferLatter c where c.AppointmentLetter_Issued in(select Id from tbl_HROfferLatter) and a.Id=c.Candidate_Id and c.Candidate_Id=b.StaffAttendanceId and AttendanceDate='{0}';", attendanceDate);
        }
        else
        {
            PostCondition = string.Format("select a.Id, Name,Post,b.Present,b.AttendanceDate from tbl_HRInterviewMasternew a,tbl_HRAttendance b,tbl_HROfferLatter c where c.AppointmentLetter_Issued in(select Id from tbl_HROfferLatter) and a.Id=c.Candidate_Id and c.Candidate_Id=b.StaffAttendanceId and Post like '{0}%' and AttendanceDate='{1}'", Post, attendanceDate);
        }

        dt = operation.GetTable4Command(PostCondition);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

    [WebMethod]
    public static string InsertAttendanceDetails(string StaffAttendanceId, string AttendanceDate, string Day_Type, string Month, string Present, string val)
    {
        string strResult = string.Empty;
        string qry = "";
        OperationClass operation = new OperationClass();
        DateTime AttenDate = DateTime.Now;

        if (val == "-1")
        {
            strResult = "-1";
        }
        else if (val == "1")
        {
            AttenDate = DateTime.ParseExact(AttendanceDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            string date = AttenDate.ToString("MM/dd/yyyy"); 
            qry = string.Format(@"IF NOT EXISTS (SELECT Id FROM tbl_HRAttendance WHERE AttendanceDate ='{1}' And StaffAttendanceId='{0}')
            BEGIN
	        INSERT INTO tbl_HRAttendance 
	        (StaffAttendanceId,AttendanceDate, Day_Type, Month,Present,Created_On, Created_By,AcadmicYear)
	        VALUES ('{0}', '{1}', {2}, '{3}' ,'{4}',GETDATE(), '{5}',{6});
            SELECT @@IDENTITY;
            END
            ELSE
            BEGIN 
	        SELECT '-1';
            END",
            StaffAttendanceId,
            date,
            Day_Type,
            Month,
            Present.ToUpper(),

     Convert.ToInt32(HttpContext.Current.Session["UserID"].ToString()), HttpContext.Current.Session["Year"].ToString());
        }

        strResult = operation.ExecuteScalar4Command(qry);
        return strResult;
    }

    [WebMethod]
    public static string UpdateAttendanceDetails(string StaffAttendanceId, string AttendanceDate, string Day_Type, string Month, string Present, string val, string Id)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = "";
        OperationClass operation = new OperationClass();
        DateTime AttenDate = DateTime.Now;

        AttenDate = DateTime.ParseExact(AttendanceDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
        string date = AttenDate.ToString("MM/dd/yyyy");

        qry = string.Format(@"IF EXISTS(Select distinct (a.Id),a.Post,a.Name,b.Present from tbl_HRInterviewMasternew a ,tbl_HRAttendance b 
where b.StaffAttendanceId=a.Id AND B.AttendanceDate = '{1}' AND b.StaffAttendanceId = '{0}')
     BEGIN
     UPDATE tbl_HRAttendance
	 SET AttendanceDate = '{1}', Day_Type = '{2}', Month = '{3}', Present = '{4}', Modified_On = GETDATE(), Modified_By = '{5}'
	 WHERE StaffAttendanceId = '{0}' AND AttendanceDate = '{1}';
	 SELECT '200';
    END
    ELSE
    BEGIN
           SELECT '-1';
    END",
                  StaffAttendanceId,
                  date,
                  Day_Type,
                  Month,
                  Present.ToUpper(),
     Convert.ToInt32(HttpContext.Current.Session["UserID"]), Id);


        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

}