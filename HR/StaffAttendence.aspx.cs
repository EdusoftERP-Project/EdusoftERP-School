using System;
using System.Collections;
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
using System.Collections.Generic;
using System.Web.Services;
using System.Globalization;

public partial class HR_StaffAttendence : System.Web.UI.Page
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
        //if (Session["Sname"] == null)
        //{
        //    Response.Redirect("~/Master/OrganisationMaster.aspx", false);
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
    public static List<BusinessEntities> GetStaffDetails(string Date, Int32 Month, Int32 Isupdate, Int32 Status, string Type, string lastupdtdDate)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();

        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            opration.AcadmicYear();
        string selectstatment = "";
        int days = 0;

        try
        {
            DateTime dateAttendence = DateTime.ParseExact(Date, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);

            if (Convert.ToInt32(Isupdate) == 1)
            {
                selectstatment = string.Format(@"select * from tblstaffattendence 
where stafftype='{1}' and AttendenceDate='{2}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Type, dateAttendence.ToString("MM/dd/yyyy"), Date);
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
                        if (Type == "YYY")
                        {
                            selectstatment = string.Format(@"select distinct staff_id,upper(ltrim(rtrim(name))) 'Name' from  tbl_HRstaffnew where   isnull(iscancelled,0)!=1 and acadmic_year={0} order by  staff_id ", Convert.ToInt32(HttpContext.Current.Session["year"]));
                        }
                        else
                        {
                            selectstatment = string.Format(@"select distinct staff_id,upper(ltrim(rtrim(name))) 'Name' from  tbl_HRstaffnew
where Department='{1}'  and  isnull(iscancelled,0)!=1 and acadmic_year={0} order by  staff_id ", Convert.ToInt32(HttpContext.Current.Session["year"]), Type);
                        }
                        DataTable dt = opration.GetTable4Command(selectstatment);
                        if (dt.Rows.Count > 0)
                        {
                            foreach (DataRow row in dt.Rows)
                            {
                                BusinessEntities bussinesss = new BusinessEntities();

                                bussinesss.ID = Convert.ToInt32(row["staff_id"]);
                                bussinesss.Name = Convert.ToString(row["Name"]).ToUpper();

                                if (Status == 1)
                                    bussinesss.Present = "P";
                                else if (Status == 2)
                                    bussinesss.Present = "H";
                                else if (Status == 3)
                                    bussinesss.Present = "U";
                                else if (Status == 4)
                                    bussinesss.Present = "S";
                                ilist.Add(bussinesss);
                            }
                        }
                    }
                    else if (days > 1)
                    {
                        DateTime lastupdatedDate = DateTime.ParseExact(lastupdtdDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                        string dateAfter = string.Format(@"select convert (varchar,( select DATEADD(DD, DATEDIFF(DY, 0, '{0}') ,+1)),103) AttendenceDate", lastupdatedDate);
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
            else if (Convert.ToInt32(Isupdate) == 2)
            {
                if (Type == "YYY")
                {
                    selectstatment = string.Format(@"select distinct staffcode 'Teacher_code',upper(ltrim(rtrim(name))) 'Name' ,Present,Day_status 
from  tbl_HRstaffnew a,  tblstaffattendence b where  ISNULL(IsActive,0)=0 and a.Staff_ID=b.staffcode and  isnull(iscancelled,0)!=1 and  
DATEDIFF(d,convert(varchar,AttendenceDate,101),'{1}')=0  and a.acadmic_year={0} order by staffcode", Convert.ToInt32(HttpContext.Current.Session["year"]), dateAttendence.ToString("MM/dd/yyyy"));
                }
                else
                {
                    selectstatment = string.Format(@"select distinct staffcode 'Teacher_code',upper(ltrim(rtrim(name))) 'Name' ,Present,Day_status 
from  tbl_HRstaffnew a,  tblstaffattendence b where  ISNULL(IsActive,0)=0 and a.Staff_ID=b.staffcode and b.stafftype='{2}' and  isnull(iscancelled,0)!=1 and 
DATEDIFF(d,convert(varchar,AttendenceDate,101),'{1}')=0  and a.acadmic_year={0} order by staffcode", Convert.ToInt32(HttpContext.Current.Session["year"]), dateAttendence.ToString("MM/dd/yyyy"), Type);
                }
                DataTable dt = opration.GetTable4Command(selectstatment);
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        BusinessEntities bussinesss = new BusinessEntities();

                        bussinesss.ID = Convert.ToInt32(row["teacher_code"]);
                        bussinesss.Name = Convert.ToString(row["Name"]).ToUpper();
                        bussinesss.DayStatus = Convert.ToString(row["Day_status"]);

                        //if (Status == 1)
                        bussinesss.Present = Convert.ToString(row["Present"]).ToUpper();
                        //else if (Status == 2)
                        //    bussinesss.Present = "H";
                        //else if (Status == 3)
                        //    bussinesss.Present = "U";

                        ilist.Add(bussinesss);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return ilist;
    }

    [WebMethod]
    public static string Insertupdateattendence(List<string> ilist)
    {
        string strResult = "", statement = "";
        OperationClass operationclass = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();      
        try
        {
            DateTime dateAttendence = DateTime.ParseExact(ilist[2], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            DateTime moti = DateTime.Now;  //moti intime/outtime                                                     
            string hour = moti.Hour.ToString();
            string mins = moti.Minute.ToString();
            string sec = moti.Second.ToString();
            string milisec = moti.Millisecond.ToString();
            string date = dateAttendence.Date.ToString("yyyy-MM-dd");
            string inoutdatetime = date + " " + hour + ":" + mins + ":" + sec + "." + milisec;      //end
            string attendance_type = "Web Attendance";
            if (Convert.ToInt32(ilist[3]) == 1)
            {
                statement = string.Format(@"if not exists(select * from tblstaffattendence where staffcode={0} 
                                    and DATEDIFF(d,convert(varchar,AttendenceDate,101),'{3}')=0 )
                                        Begin INSERT INTO tblstaffattendence
                      (staffcode,  present, AttendenceDate, Day_status, AttendenceMonth, created_on, created_by,stafftype,acadmic_year,attendancetype,intime)
                       VALUES ({0},'{2}','{3}',{4},'{5}',getdate(),{6},'{7}',{1},'{8}','{9}')
                        select 100 end else begin select 300 end",
                                       ilist[0], Convert.ToInt32(HttpContext.Current.Session["year"]), ilist[1],
                                       dateAttendence.ToString("MM/dd/yyyy"), ilist[4], ilist[5],
                                       Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[6], attendance_type, inoutdatetime);

                strResult = operationclass.ExecuteScalar4Command(statement);
            }
            else if(Convert.ToInt32(ilist[4]) == 1)
            {
                statement = string.Format(@"if  exists(select * from tblstaffattendence where staffcode={0}  and DATEDIFF(d,convert(varchar,AttendenceDate,101),'{3}')=0 )
 Begin update tblstaffattendence set present='{2}',Day_status='{4}', outtime='{5}'
where staffcode={0} and DATEDIFF(d,convert(varchar,AttendenceDate,101),'{3}')=0 
                        select 200 end else begin select 300 end", ilist[0], Convert.ToInt32(HttpContext.Current.Session["year"]), ilist[1],
                                       dateAttendence.ToString("MM/dd/yyyy"), ilist[4], inoutdatetime);

                strResult = operationclass.ExecuteScalar4Command(statement);
            }
            else
            {
                strResult = "Jaishreeram";
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return strResult;
    }

    [WebMethod]
    public static List<BusinessEntities> GetPreviousDate(string Month, string ratio)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        BusinessEntities bussinesss = new BusinessEntities();
        string selectstatment = "";
        try
        {
            string updatedDate = string.Format(@"select convert (varchar,(select max(AttendenceDate)),103) AttendenceDate  from tblstaffattendence 
where stafftype='{1}'  and lower(Attendencemonth)='{2}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), ratio, Month);

            DataTable dt = opration.GetTable4Command(updatedDate);
            HttpContext.Current.Session["previousDate"] = dt;
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    bussinesss.Date = Convert.ToString(rows["AttendenceDate"] == null ? "" : rows["AttendenceDate"]);
                ilist.Add(bussinesss);
            }
            else
            {
                bussinesss.Date = "0";
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return ilist;
    }

 
    [WebMethod]
    public static List<BusinessEntities> Postdetailsdrop()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        DataTable dt = new DataTable();
        try
        {
           //  dt = operation.GetTable4Command(string.Format(@"select distinct()post from tblTeacherMaster"));
            dt = operation.GetTable4Command(string.Format(@"select Department'post',DepartmentCode 'Id'  from tbl_departmentmaster  order by Department")); 
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    BusinessEntities buss = new BusinessEntities();
                    buss.ID = Convert.ToInt32(dr["Id"]);
                    buss.Destination = Convert.ToString(dr["post"]);
                    ilist.Add(buss);
                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return ilist;
    }
}
