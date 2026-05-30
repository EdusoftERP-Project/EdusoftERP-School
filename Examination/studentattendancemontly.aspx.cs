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
using System.Text;
using System.IO;

public partial class Entry_studentattendancemontly : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            OperationClass opration = new OperationClass();
            HttpContext.Current.Session["Year"] = null;
            HttpContext.Current.Session["UserID"] = null;
            HttpContext.Current.Session["Name"] = null;
            if (Request.QueryString["Section"] != null && Request.QueryString["Standard"] != null && Request.QueryString["Division"] != null &&
                Request.QueryString["Month"] != null  && Request.QueryString["UserID"] != null && Request.QueryString["Isupdate"] != null
                && Request.QueryString["Year"] != null)
            {
                Session["Section"] = Request.QueryString["Section"].ToString();
                Session["Standard"] = Request.QueryString["Standard"].ToString();
                Session["Division"] = Request.QueryString["Division"].ToString();                
                Session["Month"] = Request.QueryString["Month"].ToString();
                Session["Isupdate"] = Request.QueryString["Isupdate"].ToString();
                HttpContext.Current.Session["Year"] = Request.QueryString["Year"].ToString();
                string Userid = string.Format(@"select distinct Staff_ID,name from tbl_hrstaffnew where staffuser='{0}' and acadmic_year={1}",
Request.QueryString["UserID"].ToString(), Request.QueryString["Year"].ToString());
                DataTable dt1 = opration.GetTable4Command(Userid);
                HttpContext.Current.Session["UserID"] = dt1.Rows[0]["Staff_ID"];
                HttpContext.Current.Session["Name"] = dt1.Rows[0]["name"];
            }
            else
            {
                HttpCookie myCookie = Request.Cookies["myCookie"];
                if (myCookie == null)
                {
                    Response.Redirect("~/frmlogin.aspx", false);
                    return;
                }
                if (!string.IsNullOrEmpty(myCookie.Values["UName"]))
                {
                    string UName = myCookie.Values["UName"].ToString();
                    string Ay = myCookie.Values["AC"].ToString();
                    string UI = myCookie.Values["UI"].ToString();
                    string Yr = myCookie.Values["Year"].ToString();
                    string tr = myCookie.Values["trust"].ToString();
                    string Ac = myCookie.Values["Access"].ToString();
                    string sn = myCookie.Values["Sname"].ToString();
                    string Name = myCookie.Values["Name"].ToString();
                    string GroupID = myCookie["GroupID"].ToString();
                    string GroupName = myCookie["GroupName"].ToString();


                    HttpContext.Current.Session["UserName"] = UName;
                    HttpContext.Current.Session["acadmicyear"] = Ay;
                    HttpContext.Current.Session["Year"] = Yr;
                    HttpContext.Current.Session["UserID"] = UI;
                    HttpContext.Current.Session["trust"] = tr;
                    HttpContext.Current.Session["Access"] = Ac;
                    HttpContext.Current.Session["Sname"] = sn;
                    HttpContext.Current.Session["Name"] = Name;

                }
                else if (Request.QueryString["Name"] == "Attendance List For ALL Batches")
                    normalexcelfilestudentlist("0");
                else if (Request.QueryString["Name"] == "Attendance List")
                    normalexcelfilestudentlist("0");
            }
        }
    }

    [WebMethod]
    public static List<BusinessEntities> fngetmonth()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();

        try
        {
            string abc = string.Format(@"select * from getmonth order by MonthID", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(abc);
            foreach (DataRow dr in dt.Rows)
            {
                BusinessEntities bussiness = new BusinessEntities();

                bussiness.Name = Convert.ToString(dr["MonthName"]).ToUpper();
                bussiness.ID = Convert.ToInt32(dr["month_no"]);
                


                ilist.Add(bussiness);




            }
        }
        catch (Exception rt)
        {

        }
        return ilist;
    }
    [WebMethod]
    public static List<BusinessEntities> GetStudentDetails(string BatchID, string month, Int32 Isupdate, string ClassID, string Division)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            opration.AcadmicYear();

        string condition = "", condition1 = "";
        if (BatchID != "" && BatchID != "0" && BatchID != "null")
        {
            condition = " and a.batch_Code='" + BatchID + "'";
            condition1 = " and batch_Code='" + BatchID + "'";
            HttpContext.Current.Session["batchid"] = BatchID;
        }
        if (ClassID != "" && ClassID != "0" && ClassID != "null")
        {
            condition += " and a.class_name='" + ClassID + "'";
            condition1 += " and class_name='" + ClassID + "'";
            HttpContext.Current.Session["classid"] = ClassID;
        }
        if (Division != "" && Division != "0" && Division != "null")
        {
            condition += " and lower(a.division)='" + Division.ToLower() + "'";
            condition1 += " and lower(division)='" + Division.ToLower() + "'";
            HttpContext.Current.Session["division"] = Division;
        }
        try
        {
            string selectstatment = "";
            if (Isupdate == 1)
            {

                selectstatment = string.Format(@"select distinct a.applicant_type,a.roll_number,upper(b.name+' '+b.father_name+' '+b.surname) as 'Name',a.class_name+'-'+a.division strclass  
from tbladmissionfeemaster a,tblstudentmaster b where convert(varchar,b.student_Code)=applicant_type
and  isnull(iscancelled,0)=0  {0} 
and rtrim(ltrim(lower(applicant_type))) !='new' and a.Acadmic_year={1}
and student_Code not in (select StudentCode from tblstudentattendencedetailsMonthly where AttendenceMonth={2} and Acadmic_Year={1}
{3}) order by a.roll_number",
condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), month, condition1);
            }
            else
            {
                selectstatment = string.Format(@"select a.applicant_type,a.roll_number,upper(a.name+' '+a.father_name+' '+a.surname) as 'Name',
Present,a.class_name+'-'+a.division strclass  from tbladmissionfeemaster a,tblstudentattendencedetailsMonthly b where a.Applicant_type=convert(varchar,b.StudentCode) and AttendenceMonth={2} and
 a.Acadmic_year=b.Acadmic_Year and a.Batch_code=b.Batch_code and a.Class_name=b.Class_name
and a.Acadmic_Year={1} {0} order by a.roll_number",
condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), month);
            }
            DataTable dt = opration.GetTable4Command(selectstatment);
            HttpContext.Current.Session["dta"] = dt;
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussinesss = new BusinessEntities();
                    bussinesss.StudentCode = Convert.ToString(row["applicant_type"]);
                    bussinesss.RollNumber = Convert.ToInt32(row["roll_number"]);
                    bussinesss.Name = Convert.ToString(row["Name"]);
                    bussinesss.strClass = Convert.ToString(row["strclass"]);
                    if (Isupdate == 1)
                        bussinesss.Present = "P";
                    else
                        bussinesss.Present = Convert.ToString(row["Present"]);
                    ilist.Add(bussinesss);
                }
            }
        }
        catch (Exception m)
        {
        }
        return ilist;
    }


    [WebMethod]
    public static string InsertupdateMarkDetails(List<string> ilist)
    {
        string strResult = "";
        OperationClass operationclass = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();
        try
        {
            string insertstatement = "";
            if (ilist[5] == "1")
            {
                insertstatement = string.Format(@"if not exists(select * from tblstudentattendencedetailsMonthly 
where Batch_Code='{0}' and StudentCode={1} and Roll_Number={2} and Acadmic_year={3} and AttendenceMonth={5})
begin insert into tblstudentattendencedetailsMonthly(
Batch_Code,
StudentCode,
Roll_Number,
Acadmic_year,
Present,
AttendenceMonth,
Created_on,
Created_by,
class_name,
division,
attendence_type)
values('{0}',
{1},
{2},
{3},
'{4}',
'{5}',
getdate(),
{6},
'{7}',
'{8}',
{9})
select @@IDENTITY
end else begin select -2 end", Convert.ToString(ilist[0] == "" ? "0" : ilist[10] == "null" ? "0" : ilist[0]),
                               Convert.ToInt32(ilist[1] == "" ? "0" : ilist[1] == "null" ? "0" : ilist[1]),
                               Convert.ToInt32(ilist[2] == "" ? "0" : ilist[2] == "null" ? "0" : ilist[2]),//roll
                               Convert.ToInt32(HttpContext.Current.Session["Year"]),
                              Convert.ToString(ilist[4] == "" ? "0" : ilist[4] == "null" ? "0" : ilist[4]),//pr
                              Convert.ToString(ilist[10] == "" ? "0" : ilist[10] == "null" ? "0" : ilist[10]),
                               Convert.ToInt32(HttpContext.Current.Session["UserID"]),
                                Convert.ToString(ilist[7] == "" ? "0" : ilist[7] == "null" ? "0" : ilist[7]).ToUpper(),
                              Convert.ToString(ilist[9] == "" ? "0" : ilist[9] == "null" ? "0" : ilist[9]).ToUpper() ,
                              Convert.ToInt32(ilist[10] == "" ? "0" : ilist[10] == "null" ? "0" : ilist[10]) 
                               );
            }
            else
            {
//                insertstatement = string.Format(@"
//update tblstudentattendencedetailsMonthly 
//set Present='{2}',
//Modified_on=getdate(),
//Modified_by={5}
//where StudentCode={1} and Acadmic_year={3} and Batch_Code='{0}' and class_name='{6}' 
//and AttendenceMonth={4} and lower(division)=lower('{7}') and attendence_type={8} 
//select 40
//                    ",Convert.ToString(ilist[0] == "" ? "0" : ilist[10] == "null" ? "0" : ilist[0]), 
//                      Convert.ToInt32(ilist[1] == "" ? "0" : ilist[1] == "null" ? "0" : ilist[1]),
//                     Convert.ToString(ilist[4] == "" ? "0" : ilist[4] == "null" ? "0" : ilist[4]),
//                      Convert.ToInt32(HttpContext.Current.Session["Year"]),
//                       Convert.ToString(ilist[10] == "" ? "0" : ilist[10] == "null" ? "0" : ilist[10]),
//                       Convert.ToInt32(HttpContext.Current.Session["UserID"]),
//                       Convert.ToString(ilist[7] == "" ? "0" : ilist[7] == "null" ? "0" : ilist[7]).ToUpper(),
//                        Convert.ToString(ilist[9] == "" ? "0" : ilist[9] == "null" ? "0" : ilist[9]).ToUpper(),
//                        Convert.ToInt32(ilist[10] == "" ? "0" : ilist[10] == "null" ? "0" : ilist[10]));
                insertstatement = string.Format(@"
update tblstudentattendencedetailsMonthly 
set Present='{2}',
Modified_on=getdate(),
Modified_by={5}
where StudentCode={1} and Acadmic_year={3} and Batch_Code='{0}' and class_name='{6}' 
and AttendenceMonth={4} and lower(division)=lower('{7}')  
select 40
                    ", Convert.ToString(ilist[0] == "" ? "0" : ilist[10] == "null" ? "0" : ilist[0]),
                    Convert.ToInt32(ilist[1] == "" ? "0" : ilist[1] == "null" ? "0" : ilist[1]),
                   Convert.ToString(ilist[4] == "" ? "0" : ilist[4] == "null" ? "0" : ilist[4]),
                    Convert.ToInt32(HttpContext.Current.Session["Year"]),
                     Convert.ToString(ilist[10] == "" ? "0" : ilist[10] == "null" ? "0" : ilist[10]),
                     Convert.ToInt32(HttpContext.Current.Session["UserID"]),
                     Convert.ToString(ilist[7] == "" ? "0" : ilist[7] == "null" ? "0" : ilist[7]).ToUpper(),
                      Convert.ToString(ilist[9] == "" ? "0" : ilist[9] == "null" ? "0" : ilist[9]).ToUpper(),
                      Convert.ToInt32(ilist[10] == "" ? "0" : ilist[10] == "null" ? "0" : ilist[10]));

            }
            strResult = operationclass.ExecuteScalar4Command(insertstatement);
        }
        catch (Exception n)
        {
            return null;
        }
        return strResult;
    }

















//    [WebMethod]
//    public static string InsertupdateMarkDetails(List<string> ilist)
    
//{
//        string strResult = "";
//        OperationClass operationclass = new OperationClass();
//        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
//            operationclass.AcadmicYear();
//        try
//        {
//            string insertstatement = "";
//            if (ilist[5] == "1")
//            {
//                insertstatement = string.Format(@"if not exists(select * from tblstudentattendencedetailsMonthly 
//where Batch_Code='{0}' and StudentCode={1} and Roll_Number={2} and Acadmic_year={3} and AttendenceMonth={5})
//begin insert into tblstudentattendencedetailsMonthly(
//Batch_Code,StudentCode,Roll_Number,Acadmic_year,Present,AttendenceMonth,Created_on,Created_by,class_name,division,attendence_type)
//values('{0}',{1},{2},{3},'{4}',{5},getdate(),{6},'{7}','{8}',{9})
//select @@IDENTITY
//end else begin select -2 end", ilist[0],
//                               Convert.ToInt32(ilist[1] == "" ? "0" : ilist[1] == "null" ? "0" : ilist[1]),
//                               Convert.ToInt32(ilist[2] == "" ? "0" : ilist[2] == "null" ? "0" : ilist[2]),
//                               Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[3], ilist[4],
//                               Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[6], ilist[7].ToUpper(),ilist[8]);
//            }
//            else
//            {
//                insertstatement = string.Format(@"update tblstudentattendencedetailsMonthly set Present='{2}',Modified_on=getdate(),Modified_by={5}
//where StudentCode={1} and Acadmic_year={3} and Batch_Code='{0}' and class_name='{6}' and AttendenceMonth={4} and lower(division)=lower('{7}') and attendence_type={8} 
//select {1}
//", ilist[0],
//Convert.ToInt32(ilist[1] == "" ? "0" : ilist[1] == "null" ? "0" : ilist[1]),
//Convert.ToInt32(ilist[3] == "" ? "0" : ilist[3] == "null" ? "0" : ilist[3]),
//Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[4],
//Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[6], ilist[7].ToUpper(),ilist[8]);
//            }
//            strResult = operationclass.ExecuteScalar4Command(insertstatement);
//        }
//        catch (Exception n)
//        {
//            return null;
//        }
//        return strResult;
//    }


    [WebMethod]
    public static string GetWorkingDay(string BatchID, string month, string Std)
    {
        OperationClass opration = new OperationClass();
        string monthname = "";
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            opration.AcadmicYear();
        string Days = "";
        try
        {
            string sqlGetWorkingDay = "";

            sqlGetWorkingDay = string.Format(@"select isnull (sum(isnull(workingdaycount,0)),0) workingdaycount  from tbl_working_day_examination where class_id='{3}' and acadmic_year={0} and
 month_id=(select  MonthID
 from [GetMonth] where month_no={2})", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchID, month, Std);

            //if (Std.ToLower() == "ninth")
            //{
            //    if (month == "1")
            //        sqlGetWorkingDay = string.Format(@"Select Jan from tblWorkingDayMaster where Acadmic_year={0} and class_name='Ninth' and batch_Code='{1}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchID);
            //    else if (month == "2")
            //        sqlGetWorkingDay = string.Format(@"Select Feb from tblWorkingDayMaster where Acadmic_year={0} and class_name='Ninth' and batch_Code='{1}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchID);
            //    else if (month == "3")
            //        sqlGetWorkingDay = string.Format(@"Select March from tblWorkingDayMaster where Acadmic_year={0} and class_name='Ninth' and batch_Code='{1}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchID);
            //    else if (month == "4")
            //        sqlGetWorkingDay = string.Format(@"Select April from tblWorkingDayMaster where Acadmic_year={0} and class_name='Ninth' and batch_Code='{1}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchID);
            //    else if (month == "5")
            //        sqlGetWorkingDay = string.Format(@"Select May from tblWorkingDayMaster where Acadmic_year={0} and class_name='Ninth' and batch_Code='{1}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchID);
            //    else if (month == "6")
            //        sqlGetWorkingDay = string.Format(@"Select Jun from tblWorkingDayMaster where Acadmic_year={0} and class_name='Ninth' and batch_Code='{1}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchID);
            //    else if (month == "7")
            //        sqlGetWorkingDay = string.Format(@"Select July from tblWorkingDayMaster where Acadmic_year={0} and class_name='Ninth' and batch_Code='{1}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchID);
            //    else if (month == "8")
            //        sqlGetWorkingDay = string.Format(@"Select Aug from tblWorkingDayMaster where Acadmic_year={0} and class_name='Ninth' and batch_Code='{1}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchID);
            //    else if (month == "9")
            //        sqlGetWorkingDay = string.Format(@"Select Sep from tblWorkingDayMaster where Acadmic_year={0} and class_name='Ninth' and batch_Code='{1}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchID);
            //    else if (month == "10")
            //        sqlGetWorkingDay = string.Format(@"Select Oct from tblWorkingDayMaster where Acadmic_year={0} and class_name='Ninth' and batch_Code='{1}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchID);
            //    else if (month == "11")
            //        sqlGetWorkingDay = string.Format(@"Select Nov from tblWorkingDayMaster where Acadmic_year={0} and class_name='Ninth' and batch_Code='{1}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchID);
            //    else if (month == "12")
            //        sqlGetWorkingDay = string.Format(@"Select Dec from tblWorkingDayMaster where Acadmic_year={0} and class_name='Ninth' and batch_Code='{1}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchID);
            //}
            //else
            //{
            //    if (month == "1")
            //        sqlGetWorkingDay = string.Format(@"Select Jan from tblWorkingDayMaster where Acadmic_year={0}  and batch_Code='{1}' and class='{2}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchID, Std);
            //    else if (month == "2")
            //        sqlGetWorkingDay = string.Format(@"Select Feb from tblWorkingDayMaster where Acadmic_year={0} and batch_Code='{1}' and class='{2}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchID, Std);
            //    else if (month == "3")
            //        sqlGetWorkingDay = string.Format(@"Select March from tblWorkingDayMaster where Acadmic_year={0} and batch_Code='{1}' and class='{2}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchID, Std);
            //    else if (month == "4")
            //        sqlGetWorkingDay = string.Format(@"Select April from tblWorkingDayMaster where Acadmic_year={0} and batch_Code='{1}' and class='{2}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchID, Std);
            //    else if (month == "5")
            //        sqlGetWorkingDay = string.Format(@"Select May from tblWorkingDayMaster where Acadmic_year={0} and batch_Code='{1}' and class='{2}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchID, Std);
            //    else if (month == "6")
            //        sqlGetWorkingDay = string.Format(@"Select Jun from tblWorkingDayMaster where Acadmic_year={0} and batch_Code='{1}' and class='{2}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchID, Std);
            //    else if (month == "7")
            //        sqlGetWorkingDay = string.Format(@"Select July from tblWorkingDayMaster where Acadmic_year={0} and batch_Code='{1}' and class='{2}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchID, Std);
            //    else if (month == "8")
            //        sqlGetWorkingDay = string.Format(@"Select Aug from tblWorkingDayMaster where Acadmic_year={0} and batch_Code='{1}' and class='{2}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchID, Std);
            //    else if (month == "9")
            //        sqlGetWorkingDay = string.Format(@"Select Sep from tblWorkingDayMaster where Acadmic_year={0} and batch_Code='{1}' and class='{2}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchID, Std);
            //    else if (month == "10")
            //        sqlGetWorkingDay = string.Format(@"Select Oct from tblWorkingDayMaster where Acadmic_year={0} and batch_Code='{1}' and class='{2}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchID, Std);
            //    else if (month == "11")
            //        sqlGetWorkingDay = string.Format(@"Select Nov from tblWorkingDayMaster where Acadmic_year={0} and batch_Code='{1}' and class='{2}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchID, Std);
            //    else if (month == "12")
            //        sqlGetWorkingDay = string.Format(@"Select Dec from tblWorkingDayMaster where Acadmic_year={0} and batch_Code='{1}' and class='{2}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchID, Std);
            //}
            if (month == "1")
                monthname = "JANUARY";
            if (month == "2")
                monthname = "FEBRUARY";
            if (month == "3")
                monthname = "MARCH";
            if (month == "4")
                monthname = "APRIL";
            if (month == "5")
                monthname = "MAY";
            if (month == "6")
                monthname = "JUNE";
            if (month == "7")
                monthname = "JULY";
            if (month == "8")
                monthname = "AUGUST";
            if (month == "9")
                monthname = "SEPTEMBER";
            if (month == "10")
                monthname = "OCTOBER";
            if (month == "11")
                monthname = "NOVEMBER";
            if (month == "12")
                monthname = "DECEMBER";
            Days = opration.ExecuteScalar4Command(sqlGetWorkingDay);
            HttpContext.Current.Session["days"] = Days;
            HttpContext.Current.Session["month"] = monthname;
            if (Days == "" || Days.ToUpper() == "NULL")
                Days = "0";
        }
        catch (Exception m)
        {
            return "0";
        }
        return Days;
    }
    [WebMethod]
    public static string check()
    {
        OperationClass op = new OperationClass();
        string sql = "";
        string result = "";
        try
        {
            sql = string.Format(@"select attendence_type from tblstudentattendencedetailsMonthly where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            result = op.ExecuteScalar4Command(sql);
        }
        catch (Exception ex)
        {
            return null;
        }

        return result;
    }


    private void normalexcelfilestudentlist(string MinusColumn)
    {
        try
        {
            // DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
            DataTable dt = (DataTable)HttpContext.Current.Session["dta"];
            if (dt.Rows.Count > 0)
            {
                HttpContext context = HttpContext.Current;
                context.Response.Clear();
                context.Response.ClearContent();
                context.Response.ClearHeaders();
                context.Response.Buffer = true;
                context.Response.ContentType = "application/vnd.ms-excel";
                context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
                context.Response.AddHeader("content-disposition", "attachment;filename=Report_" + DateTime.Now + ".xls");
                context.Response.ContentEncoding = Encoding.UTF8;
                context.Response.Charset = "";
                context.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
                context.Response.Write("<BR><BR><BR>");
                OperationClass operation = new OperationClass();
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                context.Response.Write("<div align='center'  style='width:100%;font-weight:bold;  font-family:algerian;'><font size='14.0pt'>" + SchoolName.ToUpper() + "</font></div>");
                context.Response.Write("<div align='center'  style='width:70%;font-weight:bold'><font size='12.0pt'>" + Convert.ToString(Request.QueryString["Heading"]) + " For - " + Convert.ToString(HttpContext.Current.Session["month"]) + "&nbsp;&nbsp;&nbsp;" + DateTime.Today.ToString("dd/MM/yyyy") + "</font></div>");
                context.Response.Write("<div align='center'  style='width:100%;font-weight:bold'><font size='12.0pt'>" + Convert.ToString(HttpContext.Current.Session["batchid"]) + "&nbsp;&nbsp;(" + Convert.ToString(HttpContext.Current.Session["classid"]) + "-" + Convert.ToString(HttpContext.Current.Session["division"]) + ") &nbsp;&nbsp;&nbsp;&nbsp;&nbsp; working days - " + Convert.ToString(HttpContext.Current.Session["days"]) + "</font></div>");
                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");
                if (dt.Rows.Count <= 65536)
                {
                    int ColumnNo = dt.Columns.Count;
                    if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
                        ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);
                    //for (int i = 0; i < ColumnNo; i++)
                    //{
                    //    context.Response.Write("<Td>");
                    //    context.Response.Write("<B>");
                    //    context.Response.Write(dt.Columns[i].ColumnName.ToUpper());
                    //    context.Response.Write("</B>");
                    //    context.Response.Write("</Td>");
                    //}
                    //context.Response.Write("<td><b>Sr.No</b></td>");
                    context.Response.Write("<td><b>Student Code</b></td>");
                    context.Response.Write("<td><b>RNO.</b></td>");
                    context.Response.Write("<td><b>Name</b></td>");
                    context.Response.Write("<td><b>Present Days</b></td>");
                    //context.Response.Write("<td><b>Mother Name</b></td>");
                    //context.Response.Write("<td><b>Standard</b></td>");
                    //context.Response.Write("<td><b>RNO.</b></td>");
                    //context.Response.Write("<td><b>Birth Date</b></td>");
                    //context.Response.Write("<td><b>Gr. No.</b></td>");
                    //context.Response.Write("<td><b>Student Id</b></td>");

                    context.Response.Write("</TR>");
                    foreach (DataRow row in dt.Rows)
                    {
                        context.Response.Write("<TR>");
                        for (int i = 0; i < ColumnNo; i++)
                        {
                            context.Response.Write("<Td>");
                            context.Response.Write(row[i].ToString());
                            context.Response.Write("</Td>");
                        }
                        context.Response.Write("</TR>");
                    }
                }
                context.Response.Write("</Table>");
                context.Response.Write("</font>");
                context.Response.Flush();
                context.Response.End();
            }
        }
        catch (Exception e)
        {

        }
    }
}