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
using System.Windows.Forms;
using System.Text.RegularExpressions;
using System.Net;
using System.Data.Common;
using System.Data.SqlClient;
using System.Net.Mail;
using System.IO;
using System.Text;
using System.Reflection;
using PdfToImage;
using System.Threading;

//using Microsoft.Office.Interop.Word;
using PdfToImage;

public partial class Entry_Attendence : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (Session["UserName"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
        //    return;
        //}
        //if (Session["Acadmicyear"] == null)
        //{
        //    Response.Redirect("~/Master/CompanyMaster.aspx", false);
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
    public static List<BusinessEntities> Getteacher(string division, string standard)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select AssigneTeacher from tblclassmaster where acadmic_year={0} and
          class_name='{1}' and division='{2}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), standard, division);

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();

                    business.strClass = Convert.ToString(rows["AssigneTeacher"]).ToUpper();

                    ilist.Add(business);
                }
            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }


    [WebMethod]
    public static string getdatecondition(string division, string standard, string date, string radio)
    {
        string str = "";
        string sdate = "",edate = "";
        date = Convert.ToDateTime(date).ToString("dd/MM/yyyy");
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select start_school,end_school from tblclassmaster where
acadmic_year={0} and class_name='{1}'  and division='{2}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), standard, division);

            DataTable dtpdate = opration.GetTable4Command(selectstatment);   

            foreach (DataRow dr in dtpdate.Rows)
            {
                sdate = Convert.ToDateTime(dr["start_school"]).ToString("dd/MM/yyyy");

                edate = Convert.ToDateTime(dr["end_school"]).ToString("dd/MM/yyyy");
            }

            if (Convert.ToDateTime(sdate) <= Convert.ToDateTime(date) && Convert.ToDateTime(date) <= Convert.ToDateTime(edate))
            {
                //&& Convert.ToDateTime(date) <= Convert.ToDateTime(edate)
                str = "1";
            }
            else { str = "0"; }
           
        }
        catch (Exception)
        {
        }
        return str;
    }


    [WebMethod]
    public static string chkvaliddate(string date, string pdate, string radio)
    {
        string str = "";
        string todaydate="";
        date = Convert.ToDateTime(date).ToString("dd/MM/yyyy");
        todaydate = DateTime.Now.ToString("dd/MM/yyyy"); 
        OperationClass opration = new OperationClass();
        try
        {
            if (radio == "1")
            {
                if(Convert.ToString(HttpContext.Current.Session["classmasterdate"])=="")
                {
                      if (Convert.ToDateTime(date) == Convert.ToDateTime(pdate))
                      {
                       str = "-1";
                      }
                      else if (Convert.ToDateTime(todaydate) >= Convert.ToDateTime(date))
                      {

                          str = "1";
                      }

                      else { str = "0"; }
                }
                else
                {
                     if (Convert.ToDateTime(todaydate) >= Convert.ToDateTime(date))
                      {

                          str = "1";
                      }
                     else { str = "0"; }
                }
                
            }

           

        }
        catch (Exception)
        {
        }
        return str;
    }
   
    [WebMethod]
    public static List<BusinessEntities> GetStudentDetails(string BatchID, string month, Int32 Isupdate, string ClassID, string Division)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            opration.AcadmicYear();

        string condition = "";
        if (BatchID != "" && BatchID != "0" && BatchID != "null")
            condition = " and a.batch_Code='" + BatchID + "'";

        if (ClassID != "" && ClassID != "0" && ClassID != "null")
            condition += " and lower(a.class_Name) ='" + ClassID.Trim().ToLower() + "'";

        if (Division != "" && Division != "0" && Division != "null")
            condition += " and lower(a.division)='" + Division.ToLower() + "'";

        try
        {
            string selectstatment = "";
            if (Isupdate == 1)
            {

                selectstatment = string.Format(@"select distinct b.student_Code,a.roll_number,upper(b.surname+' '+b.name+' '+b.father_name) as 'Name' 
from tbladmissionfeemaster a,tblstudentmaster b where b.student_Code=convert(varchar,applicant_type) 
and  isnull(iscancelled,0)=0  {0} 
and rtrim(ltrim(lower(applicant_type))) !='new' 
and student_Code not in (select StudentCode from tblstudentattendencedetails where AttendenceMonth={2} and a.Acadmic_Year={1}
{0}) order by a.roll_number",
condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), month);
            }
            else
            {
                selectstatment = string.Format(@"select b.student_Code,a.roll_number,upper(b.surname+' '+b.name+' '+b.father_name) as 'Name',
Present from tblstudentmaster b,tblstudentattendencedetails a where b.student_Code=a.StudentCode and AttendenceMonth={2} 
and a.Acadmic_Year={1} {0} order by a.roll_number",
condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), month);
            }
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussinesss = new BusinessEntities();
                    bussinesss.StudentCode = Convert.ToString(row["student_Code"]);
                    bussinesss.RollNumber = Convert.ToInt32(row["roll_number"]);
                    bussinesss.Name = Convert.ToString(row["Name"]);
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
                insertstatement = string.Format(@"if not exists(select * from tblstudentattendencedetails 
where Batch_Code='{0}' and StudentCode={1} and Roll_Number={2} and Acadmic_year={3} and AttendenceMonth={5})
begin insert into tblstudentattendencedetails(
Batch_Code,StudentCode,Roll_Number,Acadmic_year,Present,AttendenceMonth,Created_on,Created_by,class_name,division)
values('{0}',{1},{2},{3},'{4}',{5},getdate(),{6},'{7}','{8}')
select 100
end else begin select -2 end", ilist[0],
                               Convert.ToInt32(ilist[1] == "" ? "0" : ilist[1] == "null" ? "0" : ilist[1]),
                               Convert.ToInt32(ilist[2] == "" ? "0" : ilist[2] == "null" ? "0" : ilist[2]),
                               Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[3], ilist[4],
                               Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[6].Trim(), ilist[7].ToUpper());
            }
            else
            {
                insertstatement = string.Format(@"update tblstudentattendencedetails set Present='{2}',
Modified_on=getdate(),Modified_by={5}
where StudentCode={1} and Acadmic_year={3} and Batch_Code='{0}' and class_name='{6}' and AttendenceMonth={4} and 
lower(division)=lower('{7}')  
select 150
", ilist[0],
Convert.ToInt32(ilist[1] == "" ? "0" : ilist[1] == "null" ? "0" : ilist[1]),
Convert.ToInt32(ilist[3] == "" ? "0" : ilist[3] == "null" ? "0" : ilist[3]),
Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[4],
Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[6].Trim(), ilist[7].ToUpper());
            }
            strResult = operationclass.ExecuteScalar4Command(insertstatement);
        }
        catch (Exception n)
        {
            return null;
        }
        return strResult;
    }

    [WebMethod]
    public static string GetWorkingDay(string BatchID, string month, string Std)
    {
        OperationClass opration = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            opration.AcadmicYear();
        string Days = "";
        try
        {
            string sqlGetWorkingDay = "";
            if (month == "1")
                sqlGetWorkingDay = string.Format(@"Select Jan from tblWorkingDayMaster where Acadmic_year={0} and batch_Code='{1}' and class='{2}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchID, Std);
            else if (month == "2")
                sqlGetWorkingDay = string.Format(@"Select Feb from tblWorkingDayMaster where Acadmic_year={0} and batch_Code='{1}' and class='{2}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchID, Std);
            else if (month == "3")
                sqlGetWorkingDay = string.Format(@"Select March from tblWorkingDayMaster where Acadmic_year={0} and batch_Code='{1}' and class='{2}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchID, Std);
            else if (month == "4")
                sqlGetWorkingDay = string.Format(@"Select April from tblWorkingDayMaster where Acadmic_year={0} and batch_Code='{1}' and class='{2}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchID, Std);
            else if (month == "5")
                sqlGetWorkingDay = string.Format(@"Select May from tblWorkingDayMaster where Acadmic_year={0} and batch_Code='{1}' and class='{2}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchID, Std);
            else if (month == "6")
                sqlGetWorkingDay = string.Format(@"Select Jun from tblWorkingDayMaster where Acadmic_year={0} and batch_Code='{1}' and class='{2}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchID, Std);
            else if (month == "7")
                sqlGetWorkingDay = string.Format(@"Select July from tblWorkingDayMaster where Acadmic_year={0} and batch_Code='{1}' and class='{2}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchID, Std);
            else if (month == "8")
                sqlGetWorkingDay = string.Format(@"Select Aug from tblWorkingDayMaster where Acadmic_year={0} and batch_Code='{1}' and class='{2}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchID, Std);
            else if (month == "9")
                sqlGetWorkingDay = string.Format(@"Select Sep from tblWorkingDayMaster where Acadmic_year={0} and batch_Code='{1}' and class='{2}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchID, Std);
            else if (month == "10")
                sqlGetWorkingDay = string.Format(@"Select Oct from tblWorkingDayMaster where Acadmic_year={0} and batch_Code='{1}' and class='{2}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchID, Std);
            else if (month == "11")
                sqlGetWorkingDay = string.Format(@"Select Nov from tblWorkingDayMaster where Acadmic_year={0} and batch_Code='{1}' and class='{2}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchID, Std);
            else if (month == "12")
                sqlGetWorkingDay = string.Format(@"Select Dec from tblWorkingDayMaster where Acadmic_year={0} and batch_Code='{1}' and class='{2}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchID, Std);

            Days = opration.ExecuteScalar4Command(sqlGetWorkingDay);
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
    public static List<BusinessEntities> GetStudentDetails(string BatchID, string date, Int32 Isupdate, Int32 day_status, string lastupdtdDate, string Class, string Division, string semester)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();


        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            opration.AcadmicYear();

        try
        {
            int days = 0;
            DateTime dateAttendence = DateTime.ParseExact(date, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);

            string selectstatment = "";
            int result = 0;
            if (Isupdate == 1)
            {
                #region //old
                //                selectstatment = string.Format(@"select * 
//from tblstudentattendencedetails 
                //where acadmic_year={0} and semester={5} and batch_code='{1}' and class_name='{4}' and division='{2}' and AttendenceDate='{3}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchID, Division, dateAttendence.ToString("MM/dd/yyyy"), Class, semester);
                #endregion
                selectstatment = string.Format(@"select * 
from tblstudentattendencedetails 
where acadmic_year={0} and batch_code='{1}' and class_name='{4}' and division='{2}' and AttendenceDate='{3}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchID, Division, dateAttendence.ToString("MM/dd/yyyy"), Class, semester);
                DataTable dt1 = opration.GetTable4Command(selectstatment);

                if (dt1.Rows.Count == 0)
                {

                    if (Convert.ToString(lastupdtdDate) != "0")
                    {
                        DateTime lastupdatedDate = DateTime.ParseExact(lastupdtdDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                        TimeSpan difference = dateAttendence - lastupdatedDate;
                        days = (int)difference.TotalDays;
                    }



                    if (days == 1 || Convert.ToString(lastupdtdDate) == "0" || days < 1)
                    {
                        #region //old
                        //                        selectstatment = string.Format(@"select b.student_Code,a.roll_number,upper(b.surname +' '+b.name+' '+b.father_name) as 'Name',
//isnull(Self_Moblie_Number,0) 'Self_Mobile',isnull(Mother_Mobile_Number,0) 'Mother_Mobile',isnull(Father_Mobile_number,0) 
//'Father_Mobile',convert(varchar(12),a.created_on,103) date,case when isnull(Father_Mobile_number,0) != 0   then 
//convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)when ISNULL(Mother_Mobile_Number,0) !=0 
//then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number)
//else convert(varchar,Self_Moblie_Number) end 'contact'
//from tbladmissionfeemaster a,tblstudentmaster b where 
//b.student_Code=convert(varchar,applicant_type) and rtrim(ltrim(lower(applicant_type))) !='new' and batch_code='{0}' and isnull(iscancelled,0)=0 and  class_name='{3}' and division='{4}' and
//student_Code not in (select StudentCode from tblstudentattendencedetails where DATEDIFF(d,convert(varchar,AttendenceDate,101),'{2}')=0 and batch_code='{0}' and class_name='{3}' and division='{4}' and semester={5})
                        //and a.Acadmic_Year={1} order by roll_number asc", BatchID, Convert.ToInt32(HttpContext.Current.Session["Year"]), dateAttendence.ToString("MM/dd/yyyy"), Class, Division, semester);
                        #endregion
                        selectstatment = string.Format(@"select b.student_Code,a.roll_number,upper(b.surname +' '+b.name+' '+b.father_name) as 'Name',
isnull(Self_Moblie_Number,0) 'Self_Mobile',isnull(Mother_Mobile_Number,0) 'Mother_Mobile',isnull(Father_Mobile_number,0) 
'Father_Mobile',convert(varchar(12),a.created_on,103) date,case when isnull(Father_Mobile_number,0) != 0   then 
convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)when ISNULL(Mother_Mobile_Number,0) !=0 
then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number)
else convert(varchar,Self_Moblie_Number) end 'contact'
from tbladmissionfeemaster a,tblstudentmaster b where 
b.student_Code=convert(varchar,applicant_type) and rtrim(ltrim(lower(applicant_type))) !='new' and batch_code='{0}' and isnull(iscancelled,0)=0 and  class_name='{3}' and division='{4}' and
student_Code not in (select StudentCode from tblstudentattendencedetails where DATEDIFF(d,convert(varchar,AttendenceDate,101),'{2}')=0 and batch_code='{0}' and class_name='{3}' and division='{4}')
and a.Acadmic_Year={1} order by roll_number asc", BatchID, Convert.ToInt32(HttpContext.Current.Session["Year"]), dateAttendence.ToString("MM/dd/yyyy"), Class, Division, semester);
                        DataTable dt = opration.GetTable4Command(selectstatment);
                        if (dt.Rows.Count > 0)
                        {
                            foreach (DataRow row in dt.Rows)
                            {
                                BusinessEntities bussinesss = new BusinessEntities();
                                bussinesss.StudentCode = Convert.ToString(row["student_Code"]);
                                bussinesss.RollNumber = Convert.ToInt32(row["roll_number"]);
                                bussinesss.Name = Convert.ToString(row["Name"]).ToUpper();
                                if (row["Self_Mobile"] != null || row["Self_Mobile"] != "0")
                                    if (Convert.ToString(row["Self_Mobile"]).Length > 9)
                                        bussinesss.SelfMobile = Convert.ToString(row["Self_Mobile"]);
                                if (row["Father_Mobile"] != null || row["Father_Mobile"] != "0")
                                    if (Convert.ToString(row["Father_Mobile"]).Length > 9)
                                        bussinesss.FatherMobile = Convert.ToString(row["Father_Mobile"]);
                                if (row["Mother_Mobile"] != null || row["Mother_Mobile"] != "0")
                                    if (Convert.ToString(row["Mother_Mobile"]).Length > 9)
                                        bussinesss.MotherMobile = Convert.ToString(row["Mother_Mobile"]);

                                if (Isupdate == 1)
                                {
                                    if (day_status == 1)
                                        bussinesss.Present = "P";
                                    else if (day_status == 2)
                                        bussinesss.Present = "H";
                                    else if (day_status == 3)
                                        bussinesss.Present = "U";
                                    else if (day_status == 4)
                                        bussinesss.Present = "S";
                                }
                                else
                                {
                                    //bussinesss.DayStatus = Convert.ToString(row["Day_status"]);

                                    //int DayStatus = Convert.ToInt32(row["Day_status"]);
                                    if (day_status == 1)
                                        bussinesss.Present = Convert.ToString(row["Present"]);
                                    else if (day_status == 2)
                                        bussinesss.Present = "H";
                                    else if (day_status == 3)
                                        bussinesss.Present = "U";
                                    else if (day_status == 4)
                                        bussinesss.Present = "S";
                                }
                                ilist.Add(bussinesss);
                            }
                        }
                    }
                    else if (days > 1)
                    {
                        DateTime lastupdatedDate = DateTime.ParseExact(lastupdtdDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                        string dateAfter = string.Format(@"select convert (varchar,( select DATEADD(DD, DATEDIFF(DY, 0, '{0}') ,+1)),103) AttendenceDate",lastupdatedDate.ToString("MM/dd/yyyy"));
                        DataTable dt = opration.GetTable4Command(dateAfter);
                        BusinessEntities bussinesss = new BusinessEntities();
                        if (dt.Rows.Count > 0)
                        {
                            foreach (DataRow row in dt.Rows)
                            {
                                bussinesss.Present = "false";
                                bussinesss.Date = Convert.ToString(row["AttendenceDate"]);
                                ilist.Add(bussinesss);
                            }
                        }
                    }
                }
            }
            else
            {

                #region //old
                //                selectstatment = string.Format(@"select b.student_Code,a.roll_number,upper(b.surname +' '+b.name+' '+b.father_name) as 'Name'
//,Present,Day_status
//from tbladmissionfeemaster a,tblstudentmaster b,tblstudentattendencedetails c where 
//convert(varchar(50),b.student_Code)=convert(varchar,applicant_type) and rtrim(ltrim(lower(applicant_type))) !='new' 
//and c.Batch_code='{0}' and isnull(iscancelled,0)=0 and  c.Class_name='{3}' and c.Division='{4}'
// and a.Acadmic_Year=c.Acadmic_year and convert(varchar(50),c.StudentCode)=convert(varchar,applicant_type) and 
//student_Code in (select StudentCode from tblstudentattendencedetails 
//where DATEDIFF(d,convert(varchar,AttendenceDate,101),'{2}')=0 and batch_code='{0}' and rtrim(ltrim(lower(applicant_type))) !='new'
// and class_name='{3}' and division='{4}' and semester={5} and Acadmic_year={1})
// and a.Batch_Code=c.Batch_code  and a.Division=c.Division
// and c.Acadmic_year={1} and 
// DATEDIFF(d,convert(varchar,AttendenceDate,101),'{2}')=0  
                //and a.Acadmic_Year={1} order by roll_number asc", BatchID, Convert.ToInt32(HttpContext.Current.Session["Year"]), dateAttendence.ToString("MM/dd/yyyy"), Class, Division, semester);
                #endregion
                selectstatment = string.Format(@"select b.student_Code,a.roll_number,upper(b.surname +' '+b.name+' '+b.father_name) as 'Name'
,Present,Day_status
from tbladmissionfeemaster a,tblstudentmaster b,tblstudentattendencedetails c where 
convert(varchar(50),b.student_Code)=convert(varchar,applicant_type) and rtrim(ltrim(lower(applicant_type))) !='new' 
and c.Batch_code='{0}' and isnull(iscancelled,0)=0 and  c.Class_name='{3}' and c.Division='{4}'
 and a.Acadmic_Year=c.Acadmic_year and convert(varchar(50),c.StudentCode)=convert(varchar,applicant_type) and 
student_Code in (select StudentCode from tblstudentattendencedetails 
where DATEDIFF(d,convert(varchar,AttendenceDate,101),'{2}')=0 and batch_code='{0}' and rtrim(ltrim(lower(applicant_type))) !='new'
 and class_name='{3}' and division='{4}' and Acadmic_year={1})
 and a.Batch_Code=c.Batch_code  and a.Division=c.Division
 and c.Acadmic_year={1} and 
 DATEDIFF(d,convert(varchar,AttendenceDate,101),'{2}')=0  
and a.Acadmic_Year={1} order by roll_number asc", BatchID, Convert.ToInt32(HttpContext.Current.Session["Year"]), dateAttendence.ToString("MM/dd/yyyy"), Class, Division, semester);

                DataTable dt = opration.GetTable4Command(selectstatment);
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        BusinessEntities bussinesss = new BusinessEntities();
                        bussinesss.StudentCode = Convert.ToString(row["student_Code"]);
                        bussinesss.RollNumber = Convert.ToInt32(row["roll_number"]);
                        bussinesss.Name = Convert.ToString(row["Name"]).ToUpper();

                        if (Isupdate == 1)
                        {


                            if (day_status == 1)
                                bussinesss.Present = "P";
                            else if (day_status == 2)
                                bussinesss.Present = "H";
                            else if (day_status == 3)
                                bussinesss.Present = "U";
                            else if (day_status == 4)
                                bussinesss.Present = "S";
                        }
                        else
                        {
                            bussinesss.DayStatus = Convert.ToString(day_status);

                            //int DayStatus = Convert.ToInt32(row["Day_status"]);
                            if (day_status == 1)
                                bussinesss.Present = Convert.ToString(row["Present"]);
                            else if (day_status == 2)
                                bussinesss.Present = "H";
                            else if (day_status == 3)
                                bussinesss.Present = "U";
                            else if (day_status == 4)
                                bussinesss.Present = "S";
                        }
                        ilist.Add(bussinesss);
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
    public static string InsertupdateAttendanceDetails(List<string> ilist)
    {
        string strResult = "";
        OperationClass operationclass = new OperationClass();
       
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();

        try
        {
            DateTime dateAttendence = DateTime.ParseExact(ilist[4], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);     
            DateTime moti = DateTime.Now;  //moti intime/outtime                                                     
            string hour = moti.Hour.ToString();
            string mins = moti.Minute.ToString();
            string sec = moti.Second.ToString();
            string milisec = moti.Millisecond.ToString();
            string date = dateAttendence.Date.ToString("yyyy-MM-dd");
            string inoutdatetime = date + " " + hour + ":" + mins + ":" + sec + "." + milisec;      //end
            string attendance_type = "Web Attendance";
            string insertstatement = "";
            if (ilist[5].Trim() == "1")
            {
                #region//old
//                insertstatement = string.Format(@"if not exists(select * from tblstudentattendencedetails 
//where Batch_code='{0}' and class_name='{6}' and StudentCode={1} and semester={7} and Acadmic_year={10} and 
//DATEDIFF(d,convert(varchar,AttendenceDate,101),'{4}')=0 )
//
//begin insert into tblstudentattendencedetails(
//Batch_Code,StudentCode,Roll_Number,Present,AttendenceDate,Day_status,
//Class_Name,semester,division,AttendenceMonth,Acadmic_year,Created_on,Created_by,attendence_type,intime,attendancetype
//)
//values('{0}',{1},{2},'{3}','{4}',{5},'{6}',{7},'{8}','{9}',{10},getdate(),{11},{12},'{14}','{13}')select 100 end else 
//begin select 50 end",

//                       ilist[0].ToUpper(), ilist[1], ilist[2], ilist[3], dateAttendence.ToString("MM/dd/yyyy"),
//                       ilist[6], ilist[7], ilist[8], ilist[9], ilist[10],
                // Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[11], attendance_type, inoutdatetime);
                #endregion
                insertstatement = string.Format(@"if not exists(select * from tblstudentattendencedetails 
where Batch_code='{0}' and class_name='{6}' and StudentCode={1} and semester={7} and Acadmic_year={10} and 
DATEDIFF(d,convert(varchar,AttendenceDate,101),'{4}')=0 )

begin insert into tblstudentattendencedetails(
Batch_Code,StudentCode,Roll_Number,Present,AttendenceDate,Day_status,
Class_Name,division,AttendenceMonth,Acadmic_year,Created_on,Created_by,attendence_type,intime,attendancetype
)
values('{0}',{1},{2},'{3}','{4}',{5},'{6}','{8}','{9}',{10},getdate(),{11},{12},'{14}','{13}')select 100 end else 
begin select 50 end",

                       ilist[0].ToUpper(), ilist[1], ilist[2], ilist[3], dateAttendence.ToString("MM/dd/yyyy"),
                       ilist[6], ilist[7], ilist[8], ilist[9], ilist[10],
 Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[11], attendance_type, inoutdatetime);
                strResult = operationclass.ExecuteScalar4Command(insertstatement);

            }

            else if (ilist[6] == "1" && ilist[3].Trim()!= "U" && ilist[3].Trim() != "S" && ilist[3].Trim() != "H")
            {
                #region//old
                //     insertstatement = string.Format(@"if exists(select * from tblstudentattendencedetails 
//
//where Batch_code='{0}' and class_name='{6}' and StudentCode={1} and semester={7} and Acadmic_year={10} and 
//DATEDIFF(d,convert(varchar,AttendenceDate,101),'{4}')=0 )
//
//begin update tblstudentattendencedetails set 
//Present='{3}',Day_status={5} , outtime='{13}' where batch_code='{0}' and class_name='{6}' and semester={7} and StudentCode={1} 
//and DATEDIFF(d,convert(varchar,AttendenceDate,101),'{4}')=0 and Acadmic_year={10} select 150 end else 
//begin select 50 end ", ilist[0].ToUpper(), ilist[1], ilist[2], ilist[3], dateAttendence.ToString("MM/dd/yyyy"),
//                       ilist[6], ilist[7], ilist[8], ilist[9], ilist[10],
                // Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[11], inoutdatetime);
                #endregion
                insertstatement = string.Format(@"if exists(select * from tblstudentattendencedetails 

where Batch_code='{0}' and class_name='{6}' and StudentCode={1}  and Acadmic_year={10} and 
DATEDIFF(d,convert(varchar,AttendenceDate,101),'{4}')=0 )

begin update tblstudentattendencedetails set 
Present='{3}',Day_status={5} , outtime='{13}' where batch_code='{0}' and class_name='{6}'  and StudentCode={1} 
and DATEDIFF(d,convert(varchar,AttendenceDate,101),'{4}')=0 and Acadmic_year={10} select 150 end else 
begin select 50 end ", ilist[0].ToUpper(), ilist[1], ilist[2], ilist[3], dateAttendence.ToString("MM/dd/yyyy"),
                       ilist[6], ilist[7], ilist[8], ilist[9], ilist[10],
 Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[11], inoutdatetime);
                strResult = operationclass.ExecuteScalar4Command(insertstatement);
            }      

        else
         
            {
                strResult = "Jaishreeram";
            }

           // strResult = operationclass.ExecuteScalar4Command(insertstatement);
            Entry_Attendence nrew = new Entry_Attendence();
            
         // if (ilist[3] == "A" || ilist[3] == "a")
         //  {
              // newaddTOSessionMobile(ilist[0].ToUpper(), ilist[1], ilist[2], ilist[3], dateAttendence.ToString("MM/dd/yyyy"), ilist[7], ilist[9]);
          // }
        }

        catch (Exception ex)
        {
            return strResult = "";
        }
        return strResult;
    }


    //for sms
    [WebMethod]
    public static string InsertupdateAttendanceDetailssms(List<string> ilist)
    {
        string strResult = "";
        string studentfatherno = "";
        string checknumbermother = "";
        string checknumberfather = "";
        string checknumberself = "";
        string date11 = ""; string words = "";
        OperationClass operationclass = new OperationClass();

        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();
        string batchcode = ilist[0].ToUpper();
        string studentcode = ilist[1];
        string rollno= ilist[2];
        string present = ilist[3];
        string clasname = ilist[7];
        string division = ilist[8];
       
        try
        {
            DateTime dateAttendence = DateTime.ParseExact(ilist[4], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);

            string insertstatement = "";
            string date = dateAttendence.ToString("MM/dd/yyyy");
       
            Entry_Attendence nrew = new Entry_Attendence();

            if (ilist[3] == "A" || ilist[3] == "a")
            {
                string SMSUSER = operationclass.ExecuteScalar4Command(string.Format(@"select * from forsms where SMSUSER='mishra'"));//"signumitechnology123@gmail.com";// use sender’s email id here..

                string SMSPWD = operationclass.ExecuteScalar4Command(string.Format(@"select * from forsms where SMSPWD='123456'")); //"signum123"; // sender password here…

                string username = operationclass.ExecuteScalar4Command(string.Format(@"select * from forsms where SMSID='IRISNL'"));

                DataTable dtadmissiondetail = operationclass.GetTable4Command(string.Format(@"select (a.Name+' '+ a.Father_Name+' '+a.Surname) as Name,Batch_Code,Division,Class_Name,Contact_no,
Father_Mobile_number,Self_Moblie_Number
from tbladmissionfeemaster a,tblstudentmaster b where Applicant_type='{0}' 
and a.Acadmic_Year={5} and Batch_Code='{1}'
and Division='{4}' and Class_Name='{3}' 
and a.Applicant_type=b.Student_Code", studentcode, batchcode, rollno, clasname, division, Convert.ToInt32(HttpContext.Current.Session["Year"])));

                DateTime todatedfa = new DateTime();
                todatedfa = DateTime.ParseExact(date, "MM/dd/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                date11 = todatedfa.ToString("dd/MM/yyyy");
                DateTime dt5 = DateTime.ParseExact(date11, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                words = DateToText(dt5, true);
                //DateTime dt4 = DateTime.Parse(date11);
                //words = DateToText(dt4, true);
                checknumberfather = operationclass.ExecuteScalar4Command(string.Format(@"select Self_Moblie_Number from tblstudentmaster where  Student_Code='{0}'", studentcode, batchcode, rollno, clasname, division, Convert.ToInt32(HttpContext.Current.Session["Year"])));
                checknumbermother = operationclass.ExecuteScalar4Command(string.Format(@"select Mother_Mobile_Number from tblstudentmaster where  Student_Code='{0}'", studentcode, batchcode, rollno, clasname, division, Convert.ToInt32(HttpContext.Current.Session["Year"])));
                checknumberself = operationclass.ExecuteScalar4Command(string.Format(@"select Father_Mobile_number from tblstudentmaster where  Student_Code='{0}' ", studentcode, batchcode, rollno, clasname, division, Convert.ToInt32(HttpContext.Current.Session["Year"])));
                if (checknumberfather != "0")
                {
                    studentfatherno = checknumberfather;
                }
                else if (checknumbermother != "0")
                {
                    studentfatherno = checknumbermother;
                }
                else
                {
                    studentfatherno = checknumberself;
                }

                if (studentfatherno != "0")
                {
                    strResult = "100";
                }
                else
                {
                    strResult = "101";
                }
                // Dear Parent, Your ward's, Ritesh attendance for the month of September 2018 is 20 days. Regards Popular Sammrat School
                //string url = string.Format(@"http://mainadmin.dove-sms.com/sendsms.jsp?user=" + username + "&password=" + password + "&mobiles={0}&sms={1}&senderid=" + userid + "", txtContactNo.Text, txtmessage.Text);
                //  string msg1 = "Respected Parent, Kindly note, your ward, " + dtadmissiondetail.Rows[0]["Name"] + " attendance for the day of " + words + " Is Absent Today. Regards IRIS INTERNATIONAL SCHOOL & COLLEGE.";
                string msg1 = "Respected Parent,\n Kindly note, your ward " + dtadmissiondetail.Rows[0]["Name"] + " is ABSENT in school today,\n " + words + "\n Regards.";
                //msg1 = Regex.Replace(msg1, @"\r\n", @"%0A");
                string msg2 = studentfatherno;
                msg2 = Regex.Replace(msg2, @"\r\n", @"%0A");
                msg2 = Regex.Replace(msg2, @" ", @"");

                //string url = string.Format(@"http://login.businesslead.co.in:/sendSMS?username=signumit&message=" + msg1 + "&sendername=" + SMSUSER + "&smstype=TRANS&numbers=" + msg2 + "&apikey=f59a7478-c64e-4c16-b00e-8f156db38d39");

                //Commented NK
                //string url = string.Format(@"http://mobicomm.dove-sms.com/mobicomm//submitsms.jsp?user=Shyampat&key=961866f5a9XX&mobile={0}&message={1}&senderid=GPMAND&accusage=1", msg1, msg2);

                //Code NK
                string url = string.Format(@"http://mobicomm.dove-sms.com/mobicomm//submitsms.jsp?user=Mishra&key=ed989ac038XX&mobile={1}&message={0}&senderid=IRISNL&accusage=1", msg1, msg2);



                //System.Diagnostics.Process.Start(url);
                WebRequest req = null;
                WebResponse res = null;
                req = WebRequest.Create(url);
                res = req.GetResponse();
            }
        }

        catch (Exception ex)
        {
            //return strResult = "";
            Console.WriteLine("StartSending0", ex.Message);
        }
        return strResult;
    }
   
    
    
    
    private void newaddTOSessionMobile(string batchcode,string studentcode,string rollno,string present,string date,string clasname,string division)
    {
        string result = "";
        string studentfatherno = "";
        string checknumbermother = "";
        string checknumberfather = "";
        string checknumberself = "";
        string date11 = ""; string words = "";
        OperationClass operation = new OperationClass();
        try
        {
            string SMSUSER = operation.ExecuteScalar4Command(string.Format(@"select * from forsms where SMSUSER='mishra'"));//"signumitechnology123@gmail.com";// use sender’s email id here..

            string SMSPWD = operation.ExecuteScalar4Command(string.Format(@"select * from forsms where SMSPWD='123456'")); //"signum123"; // sender password here…

            string username = operation.ExecuteScalar4Command(string.Format(@"select * from forsms where SMSID='IRISNL'"));

            DataTable dtadmissiondetail = operation.GetTable4Command(string.Format(@"select (a.Name+' '+ a.Father_Name+' '+a.Surname) as Name,Batch_Code,Division,Class_Name,Contact_no,
Father_Mobile_number,Mother_Mobile_Number
from tbladmissionfeemaster a,tblstudentmaster b where Applicant_type='{0}' 
and a.Acadmic_Year={5} and Batch_Code='{1}'
and Division='{4}' and Class_Name='{3}' 
and a.Applicant_type=b.Student_Code", studentcode, batchcode, rollno, clasname, division, Convert.ToInt32(HttpContext.Current.Session["Year"])));

            DateTime todatedfa = new DateTime();
            todatedfa = DateTime.ParseExact(date, "MM/dd/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            date11 = todatedfa.ToString("d/M/yyyy");
            DateTime dt4 = DateTime.Parse(date11);
            words = DateToText(dt4, true);
            checknumberfather = operation.ExecuteScalar4Command(string.Format(@"select Self_Moblie_Number from tblstudentmaster where  Student_Code='{0}'", studentcode, batchcode, rollno, clasname, division, Convert.ToInt32(HttpContext.Current.Session["Year"])));
            checknumbermother = operation.ExecuteScalar4Command(string.Format(@"select Mother_Mobile_Number from tblstudentmaster where  Student_Code='{0}'", studentcode, batchcode, rollno, clasname, division, Convert.ToInt32(HttpContext.Current.Session["Year"])));
            checknumberself = operation.ExecuteScalar4Command(string.Format(@"select Father_Mobile_number from tblstudentmaster where  Student_Code='{0}' ", studentcode, batchcode, rollno, clasname, division, Convert.ToInt32(HttpContext.Current.Session["Year"])));
            if (checknumberfather != "0")
            {
                studentfatherno = checknumberfather;
            }
            else if (checknumbermother != "0")
            {
                studentfatherno = checknumbermother;
            }
            else 
            {
                studentfatherno = checknumberself;
            }

            if (studentfatherno != "0")
            {
                result = "100";
            }
            else
            {
                result = "101";
            }
           // Dear Parent, Your ward's, Ritesh attendance for the month of September 2018 is 20 days. Regards Popular Sammrat School
            //string url = string.Format(@"http://mainadmin.dove-sms.com/sendsms.jsp?user=" + username + "&password=" + password + "&mobiles={0}&sms={1}&senderid=" + userid + "", txtContactNo.Text, txtmessage.Text);
          //  string msg1 = "Respected Parent, Kindly note, your ward, " + dtadmissiondetail.Rows[0]["Name"] + " attendance for the day of " + words + " Is Absent Today. Regards IRIS INTERNATIONAL SCHOOL & COLLEGE.";
            string msg1 = "Respected Parent,\n Kindly note, your ward " + dtadmissiondetail.Rows[0]["Name"] + " is ABSENT in school today,  " + words + "\n Regards.";
            //msg1 = Regex.Replace(msg1, @"\r\n", @"%0A");
            string msg2 = studentfatherno;
            msg2 = Regex.Replace(msg2, @"\r\n", @"%0A");
            msg2 = Regex.Replace(msg2, @" ", @"");

            //string url = string.Format(@"http://login.businesslead.co.in:/sendSMS?username=signumit&message=" + msg1 + "&sendername=" + SMSUSER + "&smstype=TRANS&numbers=" + msg2 + "&apikey=f59a7478-c64e-4c16-b00e-8f156db38d39");

            //Commented NK
            //string url = string.Format(@"http://mobicomm.dove-sms.com/mobicomm//submitsms.jsp?user=Shyampat&key=961866f5a9XX&mobile={0}&message={1}&senderid=GPMAND&accusage=1", msg1, msg2);

            //Code NK
            string url = string.Format(@"http://mobicomm.dove-sms.com/mobicomm//submitsms.jsp?user=Mishra&key=ed989ac038XX&mobile={1}&message={0}&senderid=IRISNL&accusage=1", msg1, msg2);



            //System.Diagnostics.Process.Start(url);
            WebRequest req = null;
            WebResponse res = null;
            req = WebRequest.Create(url);
            res = req.GetResponse();

        }
        catch (Exception ex)
        {
            Console.WriteLine("StartSending0", ex.Message);
        }

    }


    [WebMethod]
    public static string GetDateinWords(string Dates)
    {

        OperationClass opration = new OperationClass();
        string words = "";
        try
        {
            Thread.CurrentThread.CurrentCulture = CultureInfo.GetCultureInfo("en-US");
            DateTime dt4 = DateTime.Parse(Dates);
            words = DateToText(dt4, true);
        }
        catch (Exception ex)
        {
        }
        return words;
    }

    public static string DateToText(DateTime dt, bool isUK)
    {
        string[] ordinals =
        {
           "1","2","3","4","5","6","7","8","9","10","11","12","13","14","15",
           "16","17","18","19","20","21","22","23","24", 
           "25","26","27","28","29","30","31"
        };
        int day = dt.Day;
        int month = dt.Month;
        int year = dt.Year;
        DateTime dtm = new DateTime(1, month, 1);
        string date;
        if (isUK)
        {
            date = ordinals[day - 1] + "-" + dtm.ToString("MMMM") + "-" + year;
        }
        else
        {
            date = dtm.ToString("MMMM") + " " + ordinals[day - 1] + "-" + year;
        }

        return date;
    }

    public static string NumberToText(int number, bool isUK)
    {
        if (number == 0) return "Zero";
        string and = isUK ? "and " : ""; // deals with UK or US numbering
        if (number == -2147483648) return "Minus Two Billion One Hundred " + and +
        "Forty Seven Million Four Hundred " + and + "Eighty Three Thousand " +
        "Six Hundred " + and + "Forty Eight";
        int[] num = new int[4];
        int first = 0;
        int u, h, t;
        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        if (number < 0)
        {
            sb.Append("Minus ");
            number = -number;
        }
        string[] words0 = { "", "1 ", "2 ", "3 ", "4 ", "5 ", "6 ", "7 ", "8 ", "9 " };
        string[] words1 = { "10 ", "11 ", "12 ", "13 ", "14 ", "15 ", "16 ", "17 ", "18 ", "19" };
        string[] words2 = { "20", "30 ", "40 ", "50 ", "60 ", "70 ", "80 ", "90 " };
        string[] words3 = { "1000 ", "1000000000 ", "1000000000000000000000000000 " };
        num[0] = number % 1000;           // units
        num[1] = number / 1000;
        num[2] = number / 1000000;
        num[1] = num[1] - 1000 * num[2];  // thousands
        num[3] = number / 1000000000;     // billions
        num[2] = num[2] - 1000 * num[3];  // millions
        for (int i = 3; i > 0; i--)
        {
            if (num[i] != 0)
            {
                first = i;
                break;
            }
        }
        for (int i = first; i >= 0; i--)
        {
            if (num[i] == 0) continue;
            u = num[i] % 10;              // ones
            t = num[i] / 10;
            h = num[i] / 100;             // hundreds
            t = t - 10 * h;               // tens
            if (h > 0) sb.Append(words0[h] + "Hundred ");
            if (u > 0 || t > 0)
            {
                if (h > 0 || i < first) sb.Append(and);
                if (t == 0)
                    sb.Append(words0[u]);
                else if (t == 1)
                    sb.Append(words1[u]);
                else
                    sb.Append(words2[t - 2] + words0[u]);
            }
            if (i != 0) sb.Append(words3[i - 1]);
        }
        return sb.ToString().TrimEnd();
    }

    [WebMethod]
    public static List<BusinessEntities> GetPreviousDate(string Date, string batch_id, string subjectCode, int semester, string Class, string division)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        BusinessEntities bussinesss = new BusinessEntities();
        DataTable dt = new DataTable();
        string updatedDate="";
        try
        {
//            string updatedDate = string.Format(@"select convert (varchar,(select max(AttendenceDate)),103) AttendenceDate from tblstudentAttendencedetails 
//where acadmic_year={0} and batch_code='{1}' and class_name='{3}' and division='{4}' and semester={2} ", Convert.ToInt32(HttpContext.Current.Session["Year"]), batch_id, semester, Class.Trim(), division);


            updatedDate = string.Format(@"select convert (varchar,(select max(AttendenceDate)),103) AttendenceDate from tblstudentAttendencedetails 
where acadmic_year={0} and batch_code='{1}' and class_name='{3}' and division='{4}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), batch_id, semester, Class.Trim(), division);


            dt = opration.GetTable4Command(updatedDate);
            HttpContext.Current.Session["classmasterdate"] = null;
            HttpContext.Current.Session["previousDate"] = null;
            if (Convert.ToString(dt.Rows[0]["AttendenceDate"]) == "" || Convert.ToString(dt.Rows[0]["AttendenceDate"])==null)
            {
                updatedDate = string.Format(@"select Convert(varchar,start_school,103)AttendenceDate from tblclassmaster
where BatchCode='{0}' and class_name='{1}' and division='{2}' and Acadmic_year='{3}'", batch_id, Class.Trim(), division.Trim(), Convert.ToInt32(HttpContext.Current.Session["Year"]));
                dt = opration.GetTable4Command(updatedDate);
                HttpContext.Current.Session["classmasterdate"] = Convert.ToString(dt.Rows[0]["AttendenceDate"]);
            }
            HttpContext.Current.Session["previousDate"] = dt;
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow rows in dt.Rows)
                    bussinesss.Date = Convert.ToString(rows["AttendenceDate"] == DBNull.Value ? "" : rows["AttendenceDate"]);                     
                    //bussinesss.Time = Convert.ToString(rows["InTime"]);
                    ilist.Add(bussinesss);
            }
            else
            {
                bussinesss.Date = "0";
            }

        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static string addTOSession(string data)
    {
        string returnStr = "a";
        try
        {

            string data1 = data.Replace(" ", ",");
            // data1 = data1.Replace(",,", ",");
            //string[] array=data.Split();
            if (data1.Trim() == "")
            {
                returnStr = "100";
            }
            else
                HttpContext.Current.Session["phonedata"] = data1;
        }
        catch (Exception ex)
        { }
        return returnStr;
    }


    [WebMethod]
    public static string newaddTOSessionMobile(string AdmissionFormNo)
    {
        string result = "";
        OperationClass operation = new OperationClass();
        try
        {
            string SMSUSER = ConfigurationManager.AppSettings["SMSUSER"].ToString();//"signumitechnology123@gmail.com";// use sender’s email id here..

            string SMSPWD = ConfigurationManager.AppSettings["SMSPWD"].ToString(); //"signum123"; // sender password here…

            string username = ConfigurationManager.AppSettings["SMSID"].ToString();

            DataTable dtadmissiondetail = operation.GetTable4Command(string.Format(@"select (Name+' '+ Father_Name+' '+Surname) as Name,Class_Name, Fee_Paid
from tbladmissionfeemaster where Form_Number='{0}'", AdmissionFormNo));
            //string Password = operation.ExecuteScalar4Command(string.Format(@"select PasswordRaw from tblstudentmaster where Form_Number={0}", AdmissionFormNo));
            string TotalFee = operation.ExecuteScalar4Command(string.Format(@"select Total_Fee from tbladmissionfeemaster where Form_Number={0}", AdmissionFormNo));
            string studentfatherno = operation.ExecuteScalar4Command(string.Format(@"select contact_no from tbladmissionfeemaster where Form_Number={0}", AdmissionFormNo));
            if (studentfatherno != "0")
            {
                result = "100";
            }
            else
            {
                result = "101";
            }
            //string url = string.Format(@"http://mainadmin.dove-sms.com/sendsms.jsp?user=" + username + "&password=" + password + "&mobiles={0}&sms={1}&senderid=" + userid + "", txtContactNo.Text, txtmessage.Text);
            string msg1 = "Your Admission has been done in standard " + dtadmissiondetail.Rows[0]["Class_Name"] + ",Your Name " + dtadmissiondetail.Rows[0]["Name"] + " and You have paid " + dtadmissiondetail.Rows[0]["Fee_Paid"] + " from Total Amount " + TotalFee + " .";
            //msg1 = Regex.Replace(msg1, @"\r\n", @"%0A");
            string msg2 = studentfatherno;
            msg2 = Regex.Replace(msg2, @"\r\n", @"%0A");
            msg2 = Regex.Replace(msg2, @" ", @"");

            //string url = string.Format(@"http://login.businesslead.co.in:/sendSMS?username=signumit&message=" + msg1 + "&sendername=" + SMSUSER + "&smstype=TRANS&numbers=" + msg2 + "&apikey=f59a7478-c64e-4c16-b00e-8f156db38d39");

            //Commented NK
            //string url = string.Format(@"http://mobicomm.dove-sms.com/mobicomm//submitsms.jsp?user=Shyampat&key=961866f5a9XX&mobile={0}&message={1}&senderid=GPMAND&accusage=1", msg1, msg2);

            //Code NK
            string url = string.Format(@"http://mobicomm.dove-sms.com/mobicomm//submitsms.jsp?user=Mishra&key=ed989ac038XX&mobile={1}&message={0}&senderid=IRISNL&accusage=1", msg1, msg2);



            //System.Diagnostics.Process.Start(url);
            WebRequest req = null;
            WebResponse res = null;
            req = WebRequest.Create(url);
            res = req.GetResponse();

        }
        catch (Exception ex)
        {
            Console.WriteLine("StartSending0", ex.Message);
        }
        return result;
    }

    [WebMethod]
    public static string addTOSessionMobile(string data, string studentcode)
    {
        string returnStr = "a";
        try
        {

            string data1 = data.Replace(" ", ",");
            string data11 = studentcode.Replace(" ", ",");
            // data1 = data1.Replace(",,", ",");
            //string[] array=data.Split();
            if (data1.Trim() == "")
            {
                returnStr = "100";
            }
            else
                HttpContext.Current.Session["phonedata"] = data1;
                HttpContext.Current.Session["studentcode"] = data11;
        }
        catch (Exception ex)
        { }
        return returnStr;
    }
  
    
    [WebMethod]
    public static string check()
    {
        OperationClass op = new OperationClass();
        string sql = "";
        string result = "";
        try
        {
            sql = string.Format(@"select attendence_type from tblstudentattendencedetails where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            result = op.ExecuteScalar4Command(sql);
        }
        catch (Exception ex)
        {
            return null;
        }

        return result;
    }


    [WebMethod]
    public static string Gettotalstudents(List<string> ilist)
    {
        string strResult = "";
        OperationClass opration = new OperationClass();
        try
        {
            string condition = "where semester='" + ilist[6] + "' and batch_code='" + ilist[0] + "' and class_name='" + ilist[4] + "' and division='" + ilist[5] + "' and ACadmic_Year='" + HttpContext.Current.Session["Year"] + "' and Convert(varchar(10),AttendenceDate,103)='" + ilist[1] + "' ";

            //            string SelectStatement = string.Format(@"Select Count(*) from tblstudentattendance where Batch_Id='{0}' and ACadmic_Year='{1}'
            //and Convert(varchar(10),AttendenceDate,103)='{2}' ",BatchID,HttpContext.Current.Session["Year"],AttDate);

            string SelectStatement = string.Format(@"Select Count(*) Total,
(Select Count(*) from tblstudentattendencedetails {0} and Present='P') Present, 
(Select Count(*) from tblstudentattendencedetails {0} and Present='A') Absent
from tblstudentattendencedetails {0}", condition);

            DataTable dt = opration.GetTable4Command(SelectStatement);
            strResult = opration.ConvertDataTableTojSonString(dt);
        }
        catch (Exception ex)
        {
        }

        return strResult;

    }


}
