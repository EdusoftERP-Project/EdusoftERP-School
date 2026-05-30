using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;

public partial class TeachersLogin_StaffAttendance : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    [WebMethod]
    public static string getAttDetail()
    {
        String strResult = "";
        string condition = "";
        string condition1="";
        string selectstatement = "";

        condition += "and StaffAttendanceID=" + HttpContext.Current.Session["StaffID"] + "";
        //condition += "and StaffAttendanceID=" + HttpContext.Current.Session["StaffID"] + "";

        string acadmicyear = HttpContext.Current.Session["acadmicyear"].ToString();
        string[] year = acadmicyear.Split('-');
        acadmicyear = year[0];


        OperationClass operation = new OperationClass();
        DataTable dtmain = new DataTable();
        DataTable dt = new DataTable();

        for (int i = 1; i < 13; i++)
        {
            condition1="and Datepart(MM,AttendanceDate)='" + i + "' ";

            selectstatement = string.Format(@"SELECT isnull(count(AttendanceDate),0)as TotalDays,
(select isnull(count(Present),0) from tbl_HRAttendance a,tbl_HRInterviewMaster b where Present='P' and a.StaffAttendanceID=b.id and datepart(yyyy,AttendanceDate)='{2}' {0} {1})as PresentDays, 
(select isnull(count(Present),0) from tbl_HRAttendance a,tbl_HRInterviewMaster b where Present='A' and a.StaffAttendanceID=b.id and datepart(yyyy,AttendanceDate)='{2}' {0} {1})as AbsentDays
FROM tbl_HRAttendance a,tbl_HRInterviewMaster b where a.StaffAttendanceID=b.id and datepart(yyyy,AttendanceDate)='{2}' {0} {1}", condition, condition1, acadmicyear);

            dtmain = operation.GetTable4Command(selectstatement);
            dt.Merge(dtmain);  
        }

        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }



    [WebMethod]
    public static List<BusinessEntities> getDetailedData(int id)
    {
        string strResult = "";

        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();

        string acadmicyear = HttpContext.Current.Session["acadmicyear"].ToString();
        string[] year = acadmicyear.Split('-');
        acadmicyear = year[0];

        string selectStatement = string.Format(@"select Convert(varchar(10),attendancedate,103) as Date ,present from tbl_HRAttendance where StaffAttendanceID='{0}'
and datepart(MM,AttendanceDate)='{1}' and datepart(yyyy,AttendanceDate)='{2}'", HttpContext.Current.Session["StaffID"],id,acadmicyear);

        DataTable dt = opration.GetTable4Command(selectStatement);

        if (dt.Rows.Count > 0)
        {
            foreach (DataRow row in dt.Rows)
            {
                BusinessEntities business = new BusinessEntities();
                business.Date = Convert.ToString(row["Date"]);
                business.Name = Convert.ToString(row["present"]);
                ilist.Add(business);
            }
           
        }

        return ilist;
    }

}