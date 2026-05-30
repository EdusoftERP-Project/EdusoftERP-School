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
        if (Session["StudentCode"] == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }
        if (Session["Acadmicyear"] == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }

    }

    [WebMethod]
    public static string getAttDetail()
    {
        String strResult = "";
        string condition = "";
        string condition1="";
        string selectstatement = "";
        string selectstatement1 = "";

       // condition += "and Applicant_type='" + HttpContext.Current.Session["StudentCode"] + "'";
       string studencode= HttpContext.Current.Session["StudentCode"].ToString();
        //condition += "and StaffAttendanceID=" + HttpContext.Current.Session["StaffID"] + "";

        string acadmicyear = HttpContext.Current.Session["Acadmicyear"].ToString();
        string[] year = acadmicyear.Split('-');
        acadmicyear = year[0];
        OperationClass operation = new OperationClass();
         selectstatement1 = string.Format(@"SELECT Jan,Feb,March,April,May,Jun,July,Aug,Sep,Oct,Nov,Dec FROM tblWorkingDayMaster
 where Batch_Code='{0}' and class='{1}' and Acadmic_Year={2}", HttpContext.Current.Session["batch"], HttpContext.Current.Session["class"], HttpContext.Current.Session["Year"]);

        DataTable monthss = operation.GetTable4Command(selectstatement1);


       
        DataTable dtmain = new DataTable();
        DataTable dt = new DataTable();

        for (int i = 1; i < 13; i++)
        {
            condition1 = "and Datepart(MM,a.AttendenceDate)='" + i + "' ";

            condition = "and Datepart(MM,a.AttendenceDate)='" + i + "' ";

            selectstatement = string.Format(@"SELECT isnull(count(a.AttendenceDate),0)as TotalDays,
(select isnull(count(a.Present),0) from tblstudentattendencedetails a,tbladmissionfeemaster b 
where Present='P' and a.StudentCode=b.Applicant_type and a.Acadmic_Year=b.Acadmic_year 
and lower(Applicant_type)!='new'
 and datepart(yyyy,a.AttendenceDate)='{2}' 
and b.Applicant_type='{0}' {1} )as PresentDays, 
(select isnull(count(a.Present),0) from tblstudentattendencedetails a,tbladmissionfeemaster b 
where Present='A' and a.StudentCode=b.Applicant_type 
 and a.Acadmic_Year=b.Acadmic_year 
and lower(Applicant_type)!='new' and datepart(yyyy,a.AttendenceDate)='{2}'
 and Applicant_type='{0}'{1} )as AbsentDays
FROM tblstudentattendencedetails a,tbladmissionfeemaster b where  
a.StudentCode=b.Applicant_type and a.Acadmic_Year=b.Acadmic_year 
and lower(Applicant_type)!='new'
and datepart(yyyy,a.AttendenceDate)='{2}' and Applicant_type='{0}'
{1} ", studencode, condition1, acadmicyear);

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

        string selectStatement = string.Format(@"select Convert(varchar(10),AttendenceDate,103) 
as Date ,present from tblstudentattendencedetails where StudentCode='{0}'
and datepart(MM,AttendenceDate)='{1}' and datepart(yyyy,AttendenceDate)='{2}'", HttpContext.Current.Session["StudentCode"], id, acadmicyear);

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