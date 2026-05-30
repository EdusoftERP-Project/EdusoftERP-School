using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using System.Data;
using System.Collections;
using System.Text;
using System.IO;

public partial class HR_StaffAttendanceRegister : System.Web.UI.Page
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
    public static string GetPostList()
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        System.Data.DataTable dt = new System.Data.DataTable();

        string qry = string.Format(@"select Department,DepartmentCode from tbl_departmentmaster;");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }

    [WebMethod]
    public static string GetStaffList()
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        System.Data.DataTable dt = new System.Data.DataTable();

        string qry = string.Format(@"select distinct Staff_Id,Name from tbl_hrstaffnew  ORDER BY Staff_Id;");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }

    [WebMethod]
    public static string GetAttendanceRecord(string radioval, string startdate, string enddate, string month, string post, string Eid)
    {
        string strResult = string.Empty;
        try
        {
            OperationClass operation = new OperationClass();
            string condition = "";
            string condition1 = ""; 
            string selectstatement = "";
            System.Data.DataTable dt = new System.Data.DataTable();
            DataTable dtmain = new DataTable();


            string acadmicyear = HttpContext.Current.Session["acadmicyear"].ToString();
            string[] year = acadmicyear.Split('-');
            acadmicyear = year[1];


            if (radioval == "1")
            {
                condition += "and Convert(varchar(10),AttendanceDate,103)>='" + startdate + "' ";
                condition += "and Convert(varchar(10),AttendanceDate,103)<='" + enddate + "' ";
            }
            if (radioval == "2")
            {
                condition += "and Datepart(MM,AttendanceDate)='" + month + "' ";
            }
            if (post.ToUpper() != "YYY" && post.ToUpper() != "SELECT")
            {
                condition += "and Post='" + post + "'";
            }
            if (Eid.ToUpper() != "YYY" && Eid.ToUpper() != "SELECT")
            {
                condition += "and StaffAttendanceId='" + Eid + "'";
            }
           
            if (radioval == "1")
            {
//                selectstatement = string.Format(@"SELECT *,Convert(varchar(10),AttendanceDate,103) as DateofAttendance,b.Name,b.Post FROM tbl_HRAttendance a,
//tbl_HRInterviewMasternew b,tbl_HRStaffnew c where a.StaffAttendanceID=b.id {0}  and b.Id=c.Staff_ID  and IsActive=1
//order by DateofAttendance", condition, acadmicyear);

                selectstatement = string.Format(@"SELECT *,Convert(varchar(10),AttendanceDate,103) as DateofAttendance,b.Name,b.Post FROM tbl_HRAttendance a,
tbl_HRInterviewMasternew b,tbl_HRStaffnew c where a.StaffAttendanceID=b.id {0}  and b.Id=c.Staff_ID  and isnull(c.iscancelled,0)!=1
order by DateofAttendance", condition, acadmicyear);

                dt = operation.GetTable4Command(selectstatement);
                HttpContext.Current.Session["dt"] = dt;
                strResult = operation.ConvertDataTableTojSonString(dt);
                CreateHTML_Attendance(dt, radioval);
            }
            if (radioval == "2")
            {
//                selectstatement = string.Format(@"SELECT count(AttendanceDate)as TotalDays,(select count(Present) from tbl_HRAttendance a,tbl_HRInterviewMasternew b 
//where Present='P' and a.StaffAttendanceID=b.id {0})as PresentDays, (select count(Present) from tbl_HRAttendance a,tbl_HRInterviewMasternew b where Present='A' 
//and a.StaffAttendanceID=b.id {0})as AbsentDays,Name,Post FROM tbl_HRAttendance a,tbl_HRInterviewMasternew b where a.StaffAttendanceID=b.id {0} group by Name,Post", condition);

                selectstatement = string.Format(@"SELECT *,Convert(varchar(10),AttendanceDate,103) as DateofAttendance,b.Name,b.Post FROM tbl_HRAttendance a,
tbl_HRInterviewMasternew b,tbl_HRStaffnew c
where a.StaffAttendanceID=b.id and c.Staff_ID=b.id and isnull(c.IsActive,0)='1' and isnull(c.iscancelled,0)!=1 {0}", condition);
                DataTable dt1 = operation.GetTable4Command(selectstatement);

                if (dt1.Rows.Count > 0)
                {
                    for (int z = 0; z < dt1.Rows.Count; z++)
                    {
                        condition1 = "and StaffAttendanceID=" + dt1.Rows[z][1] + "";
                        selectstatement = string.Format(@"SELECT count(AttendanceDate)as TotalDays,StaffAttendanceID,
(select count(Present) from tbl_HRAttendance a,tbl_HRInterviewMasternew b where Present='P' and a.StaffAttendanceID=b.id and datepart(yyyy,AttendanceDate)='{2}' {0} {1} )as PresentDays, 
(select count(Present) from tbl_HRAttendance a,tbl_HRInterviewMasternew b where Present='A' and a.StaffAttendanceID=b.id and datepart(yyyy,AttendanceDate)='{2}' {0} {1} )as AbsentDays,
Upper(Name)Name,Upper(Post)Post FROM tbl_HRAttendance a,tbl_HRInterviewMasternew b where a.StaffAttendanceID=b.id and datepart(yyyy,AttendanceDate)='{2}' {0} {1} 
group by Name,Post,StaffAttendanceID  ", condition, condition1, DateTime.Now.Year.ToString());

                        dtmain = operation.GetTable4Command(selectstatement);
                        dt.Merge(dtmain);
                        //dt = operation.GetTable4Command(selectstatement);
                    }
                }

                HttpContext.Current.Session["dt"] = dt;
                strResult = operation.ConvertDataTableTojSonString(dt);
                CreateHTML_Attendance(dt, radioval);
            }



        }

        catch

        {

        }
       
        return strResult;
    }

    public static void CreateHTML_Attendance(DataTable dt, string radioval)
    {
        StringBuilder sb = new StringBuilder();
        try
        {
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<Html><head>");
            sb.Append("<style type=\"text/css\">");

            sb.Append(".tdleft { border: solid 1px; border-left: none;}");
            sb.Append(".tdtop { border: solid 1px; border-top: none;}");
            sb.Append(".tdtopleft{border: solid 1px; border-left: none;border-top: none;}");
            sb.Append(".tdall{border: solid 1px;}");
            sb.Append(".tdbottomleft{border: solid 1px; border-bottom: none; border-left: none;}");

            sb.Append("</style>");
            sb.Append("</head>");

            sb.Append("<span style='Aligin:center;text-align:center;'><h3>IRIS INTERNATIONAL SCHOOL AND JR.COLLEGE</h3></span>");
            if (radioval == "1")
            {
                sb.Append("<span style='Aligin:center;text-align:center;'><h3>DateWise Staff Attendance Report</h3></span>");
                sb.Append("<table style='width:100%;border-collapse:collapse;' border='1px'>");
                sb.Append("<tr>");
                sb.Append("<td align='center'><b>Sr No</b></td>");
                sb.Append("<td align='center'><b>Date</b></td>");
                sb.Append("<td align='center'><b>Name</b></td>");
                sb.Append("<td align='center'><b>EmployeeID</b></td>");
                sb.Append("<td align='center'><b>Post</b></td>");
                sb.Append("<td align='center'><b>Attendance</b></td>");
                sb.Append("</tr>");

                if (dt.Rows.Count > 0)
                {
                    for (int z = 0; z < dt.Rows.Count; z++)
                    {
                        sb.Append("<tr>");
                        sb.Append("<td>"+(z+1)+"</td>");
                        sb.Append("<td>" + dt.Rows[z]["DateofAttendance"] + "</td>");
                        sb.Append("<td>" + dt.Rows[z]["Name"] + "</td>");
                        sb.Append("<td>" + dt.Rows[z]["StaffAttendanceId"] + "</td>");
                        sb.Append("<td>" + dt.Rows[z]["Post"] + "</td>");
                        sb.Append("<td align='center'>" + dt.Rows[z]["Present"] + "</td>");
                        sb.Append("</tr>");
                    }
                }

                sb.Append("</table>");
            }
            if (radioval == "2")
            {
                sb.Append("<span style='Aligin:center;text-align:center;'><h3>MonthWise Staff Attendance Report</h3></span>");
                sb.Append("<table style='width:100%;border-collapse:collapse;' border='1px'>");
                sb.Append("<tr>");
                sb.Append("<td align='center'><b>Sr No</b></td>");
                sb.Append("<td align='center'><b>Name</b></td>");
                sb.Append("<td align='center'><b>Employee ID</b></td>");
                sb.Append("<td align='center'><b>Post</b></td>");
                sb.Append("<td align='center'><b>Total Days</b></td>");
                sb.Append("<td align='center'><b>Total Present</b></td>");
                sb.Append("<td align='center'><b>Total Absent</b></td>");
                sb.Append("</tr>");

                if (dt.Rows.Count > 0)
                {
                    for (int z = 0; z < dt.Rows.Count; z++)
                    {
                        sb.Append("<tr>");
                        sb.Append("<td>" + (z + 1) + "</td>");
                        sb.Append("<td>" + dt.Rows[z]["Name"] + "</td>");
                        sb.Append("<td>" + dt.Rows[z]["StaffAttendanceID"] + "</td>");
                        sb.Append("<td>" + dt.Rows[z]["Post"] + "</td>");
                        sb.Append("<td align='center'>" + dt.Rows[z]["TotalDays"] + "</td>");
                        sb.Append("<td align='center'>" + dt.Rows[z]["PresentDays"] + "</td>");
                        sb.Append("<td align='center'>" + dt.Rows[z]["AbsentDays"] + "</td>");
                        sb.Append("</tr>");
                    }
                }

                sb.Append("</table>");
            }

            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/StaffAttendanceRegister.html"));
            if (ff1.Exists)
                ff1.Delete();


            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/StaffAttendanceRegister.html"), false))
            {
                sw.Write(sb);
                sw.Close();
            }
        }
        catch (Exception acc)
        {
        }
    }


    

}