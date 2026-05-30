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
using System.Web.Services;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

public partial class HR_StaffattendenceRegister : System.Web.UI.Page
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
        if (Session["UserName"] == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }
        if (Session["Acadmicyear"] == null)
        {
            Response.Redirect("~/Master/CompanyMaster.aspx", false);
            return;
        }
        if (Request.QueryString["Name"] == "Staff Attendance Report")
            normalexcelfilestudentlist("0");
        else if (Request.QueryString["Name"] == "Staff Attendance Report")
            normalexcelfilestudentlist("0"); 
    }

    private void normalexcelfilestudentlist(string MinusColumn)
    {
        try
        {
          
            //HttpContext.Current.Session["EmpStartAttedate"] = newstartdate;
           // HttpContext.Current.Session["EmpEndAttedate"] = newenddate;
            string stdate = (string)HttpContext.Current.Session["EmpStartAttedate"];           
            DataTable dt = (DataTable)HttpContext.Current.Session["StaffAttendanceDetails"];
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
                context.Response.Write("<div align='center'  style='width:100%;font-weight:bold;  font-family:algerian;color:blue'><font size='14.0pt'>" + SchoolName.ToUpper() + "</font></div>");
                context.Response.Write("<div align='center'  style='width:100%; color:red;font-weight:bold'><font size='12.0pt'>" + Convert.ToString(Request.QueryString["Heading"]) + "-" + stdate + "</font></div>");
                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");
                if (dt.Rows.Count <= 65536)
                {
                    int ColumnNo = dt.Columns.Count;
                    if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
                        ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);
                    for (int i = 0; i < ColumnNo; i++)
                    {
                        context.Response.Write("<Td>");
                        context.Response.Write("<B>");
                        context.Response.Write(dt.Columns[i].ColumnName.ToUpper());
                        context.Response.Write("</B>");
                        context.Response.Write("</Td>");
                    }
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
    [WebMethod]
    public static List<BusinessEntities> GetStudentDetails1(string Type, string startdate, string enddate)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        HttpContext.Current.Session["staffattendancetype"] = Type;
        try
        {
            string show, showw;
            string condition = "", condition2 = "", orderClause = "", condition1 = "", condtnstdcode = "", con = "";
            DateTime datestart = new DateTime();
            DateTime dateend = new DateTime();
            string newstartdate = startdate;
            string newenddate = enddate;
            if (startdate != "" && enddate == "")
            {

                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");

                condition = condition + " and  DATEDIFF(d,convert(varchar,a.DateOfTransaction,101),'" + startdate + "')=0";
                condition2 = condition2 + "  DATEDIFF(d,convert(varchar,s.DateOfTransaction,101),'" + startdate + "')=0";

                orderClause = " order by a.created_on asc";
            }
            if (startdate != "" && enddate != "")
            {

                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");

                dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                enddate = dateend.ToString("MM/dd/yyyy");
                condition = condition + " and  DATEDIFF(d,convert(varchar,a.DateOfTransaction,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.DateOfTransaction,101),'" + enddate + "')>=0";
                condition2 = condition2 + "   DATEDIFF(d,convert(varchar,s.DateOfTransaction,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,s.DateOfTransaction,101),'" + enddate + "')>=0";

                orderClause = " order by a.created_on asc";
            }
            if (Type == "Present")
            {
//                show = string.Format(@"select distinct 
//right('000' +convert(varchar(2), day(AttendenceDate)),2) as 'AttendenceDate' from tblstaffattendence a,tblteachermaster b 
//where  staffcode=teacher_code   {1} ", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, Type);

                show = string.Format(@"select distinct 
right('000' +convert(varchar(2), day(DateOfTransaction)),2) as 'AttendenceDate' from tblattendance s 
where     {1} ", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition2, Type);
            }
            else
            {
                show = string.Format(@"select distinct 
right('000' +convert(varchar(2), day(DateOfTransaction)),2) as 'AttendenceDate' from tblattendance a,tblteachermaster b 
where  staffcode=teacher_code  {1} ", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, Type);
            }
            DataTable dtdate = operation.GetTable4Command(show);

            if (Type == "Present")
            {
//                showw = string.Format(@"select distinct staffcode 'code',teacher_name as 'Name',
//Ltrim(Rtrim(present)) present,day(a.AttendenceDate) as 'days',Month(a.AttendenceDate) as 'MM',
//upper (LEFT(DATENAME(MONTH,[AttendenceDate]),3) ) + '-' + CAST(YEAR(AttendenceDate) AS VARCHAR(4)) MONTH,day_status
//from tblstaffattendence a,tblteachermaster b where teacher_code = staffcode and ISNULL(iscancel,0)=0   {1} ",
//                 Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, Type);

//                showw = string.Format(@"select h.name,h.staff_id code, * from  tbl_hrstaffnew h , tblattendance s where h.userid=s.staffcode   
//and {1} order by s.userid    ",
//                Convert.ToInt32(HttpContext.Current.Session["Year"]), condition2, Type);

                showw = string.Format(@"select distinct h.userid code,convert(varchar,DateOfTransaction,106) as 'DateOfTransaction', 
h.username, Ltrim(Rtrim(present)) present,day(s.DateOfTransaction) as 'days',Month(s.DateOfTransaction) as 'MM',
upper (LEFT(DATENAME(MONTH,[DateOfTransaction]),3) ) + '-' + CAST(YEAR(DateOfTransaction) 
AS VARCHAR(4)) MONTH,format(DateOfTransaction,'hh:mm tt')as Time,
--(case day_status when 0 then format(s.created_on,'hh:mm tt') end) as 'outtime',day_status
format(s.created_on,'hh:mm tt') as 'outtime',day_status
 from  tblregistration h , tblattendance s where h.userid=s.userid and day_status=1 
and {1} order by h.userid    ",
                Convert.ToInt32(HttpContext.Current.Session["Year"]), condition2, Type);              

            }
            else 
            {
                showw = string.Format(@"select distinct userid 'code',convert(varchar,DateOfTransaction,106) as 'DateOfTransaction',teacher_name as 'Name',
Ltrim(Rtrim(present)) present,day(a.DateOfTransaction) as 'days',Month(a.DateOfTransaction) as 'MM',
upper (LEFT(DATENAME(MONTH,[DateOfTransaction]),3) ) + '-' + CAST(YEAR(DateOfTransaction) AS VARCHAR(4)) MONTH,format(DateOfTransaction,'hh:mm tt')as Time,
(case day_status when 0 then format(DateOfTransaction,'hh:mm tt') end) as 'outtime' ,day_status
from tblattendance a,tblteachermaster b where teacher_code = userid and ISNULL(iscancel,0)=0  {1} ",
                       Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, Type);
            }
            DataTable dtadmission = operation.GetTable4Command(showw);


            DataTable dtmain = new DataTable();

            if (dtadmission.Rows.Count > 0)
            {
                dtmain.Columns.AddRange(new DataColumn[]
                {
                     new DataColumn("code"),
                     new DataColumn("username"),
                 });
                if (dtdate.Rows.Count > 0)
                {
                    var i = 0;
                    foreach (DataRow rr2 in dtdate.Rows)
                    {
                        dtmain.Columns.AddRange(new DataColumn[] { new DataColumn(dtdate.Rows[i]["AttendenceDate"].ToString()) });
                        i++;
                    }
                    dtmain.Columns.AddRange(new DataColumn[]
                {
                     new DataColumn("Present"),
                     new DataColumn("Working"),
                     new DataColumn("%(Atnd)"),
                });
                }
                var pre = "";
                DataView dvfilter = new DataView(dtadmission);
                DataTable dt = dvfilter.ToTable(true, "code");
                foreach (DataRow rows in dt.Rows)
                {

                    foreach (DataRow rr2 in dtdate.Rows)
                    {

                        float TP = 0; float TW = 0; float TH = 0; float TU = 0;
                        var z = 2;

                        //DataView dvstudentwise = new DataView(dtadmission, "code=" + Convert.ToString(rows["code"]) + " ", "days", DataViewRowState.OriginalRows);
                        DataView dvstudentwise = new DataView(dtadmission);
                        DataRow row = dtmain.NewRow();
                        foreach (DataRow rr in dvstudentwise.ToTable().Rows)
                        {
                            Hashtable BatchDetails = new Hashtable();
                            z = 2;
                            row[0] = rr["code"];
                            row[1] = rr["username"];
                            if (dtdate.Rows.Count > 0)
                            {
                                row[z] = rr["present"];
                                if (row[z].ToString() == "P" || row[z].ToString() == "p")
                                {
                                    TP = TP + 1;
                                    TW = TW + 1;
                                }
                                else if (row[z].ToString() != "H" && row[z].ToString() != "U" && row[z].ToString() != "")
                                {
                                    TW = TW + 1;
                                }
                                if (row[z].ToString() == "H" || row[z].ToString() == "h")
                                {
                                    TW = TW + 1;
                                    TP = TP + 1;
                                }
                                if (row[z].ToString() == "U" || row[z].ToString() == "u")
                                {
                                    TW = TW + 1;
                                }
                                z++;
                            }
                            row[z + 0] = TP;
                            row[z + 1] = TW;
                            row[z + 2] = Math.Round((TP / TW) * 100);
                        }
                        if (pre != row[1])
                        {
                            dtmain.Rows.Add(row);
                            pre = row[1].ToString();
                        }
                    }

                }
                if (dtmain.Rows.Count > 0)
                {
                    int cnt = 0;
                    foreach (DataRow row in dtadmission.Rows)
                    {
                        BusinessEntities bussiness = new BusinessEntities();
                        bussiness.StudentCode = Convert.ToString(row["code"]);
                        bussiness.DueDate = Convert.ToString(row["DateOfTransaction"]);
                        bussiness.Name = Convert.ToString(row["username"]).ToUpper();
                        bussiness.Present = Convert.ToString(row["present"]);
                        bussiness.Time = Convert.ToString(row["Time"]);
                        bussiness.isInOutPaid = Convert.ToString(row["outtime"]);
                        bussiness.Date = Convert.ToString(row["days"]) + "/" + Convert.ToString(row["mm"]);
                        ilist.Add(bussiness);
                    }
                }
                HttpContext.Current.Session["StudentAttendanceDetails"] = dtmain;
                HttpContext.Current.Session["EmpStartAttedate"] = newstartdate;
                HttpContext.Current.Session["EmpEndAttedate"] = newenddate;
            }           
        }

        catch (Exception ex)
        {
            return null;
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetDate(string Type, string startdate, string enddate)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string condition = "", orderClause = "", condition1 = "", condtnstdcode = "", con = "";
            DateTime datestart = new DateTime();
            DateTime dateend = new DateTime();
            DataTable dtadmission;

            if (startdate != "" && enddate == "")
            {

                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");

                condition = condition + " and  DATEDIFF(d,convert(varchar,a.AttendenceDate,101),'" + startdate + "')=0";

            }
            if (startdate != "" && enddate != "")
            {

                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");


                dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                enddate = dateend.ToString("MM/dd/yyyy");

                condition = condition + "and  DATEDIFF(d,convert(varchar,a.AttendenceDate,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.AttendenceDate,101),'" + enddate + "')>=0";

            }

            if (Type == "YYY")
            {
                dtadmission = operation.GetTable4Command(
                string.Format(@"select distinct day(a.AttendenceDate) as 'days',Month(a.AttendenceDate) as 'MM',day_status
from tblstaffattendence a,tbl_hrstaffnew b
where  staffcode=staff_id  and a.acadmic_year=b.acadmic_year and a.acadmic_year={0}  {1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, Type));
            }
            else
            {
                dtadmission = operation.GetTable4Command(
                        string.Format(@"select distinct day(a.AttendenceDate) as 'days',Month(a.AttendenceDate) as 'MM',day_status
from tblstaffattendence a,tbl_hrstaffnew b
where  staffcode=staff_id  and a.acadmic_year=b.acadmic_year and a.acadmic_year={0} and b.Department='{2}' {1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, Type));
            }
            HttpContext.Current.Session["StudentDailyStatusDetails"] = dtadmission;
            if (dtadmission.Rows.Count > 0)
            {
                foreach (DataRow row in dtadmission.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.Date = Convert.ToString(row["days"]) + "/" + Convert.ToString(row["mm"]);
                    bussiness.Day = Convert.ToInt32(row["days"]);
                    int DyStatus = Convert.ToInt32(row["day_status"]);
                    if (DyStatus == 1)
                    {
                        bussiness.DayStatus = "W";
                    }
                    else if (DyStatus == 2)
                    {
                        bussiness.DayStatus = "H";
                    }
                    else
                    {
                        bussiness.DayStatus = "U";
                    }
                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetStudentDetails(string Type, string startdate, string enddate)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operation.AcadmicYear();  
        HttpContext.Current.Session["staffattendancetype"] = Type;
        DataTable dtmain = new DataTable();
        DataRow dr = dtmain.NewRow();
        string newstartdate = startdate;
        string newenddate = enddate;
        string startdate1 = "";
        string CheckAbsent = "";
        int moti = 0;
        try
        {
            string condition = "", condition2="",orderClause = "", condition1 = "", condtnstdcode = "", con = "";
            DateTime datestart = new DateTime();
            DateTime dateend = new DateTime();
            DataTable dtadmission;

            if (startdate != "" && enddate == "")
            {

                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");

                condition = condition + " and  DATEDIFF(d,convert(varchar,a.AttendenceDate,101),'" + startdate + "')=0";
                condition2 = condition2 + "  DATEDIFF(d,convert(varchar,s.AttendenceDate,101),'" + startdate + "')=0";

                orderClause = " order by a.created_on asc";
            }
            if (startdate != "" && enddate != "")
            {

                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");

                dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                enddate = dateend.ToString("MM/dd/yyyy");
                condition = condition + " and  DATEDIFF(d,convert(varchar,a.AttendenceDate,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.AttendenceDate,101),'" + enddate + "')>=0";
                condition2 = condition2 + "   DATEDIFF(d,convert(varchar,AttendenceDate,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,AttendenceDate,101),'" + enddate + "')>=0";

                orderClause = " order by a.created_on asc";
            }
            dtmain.Columns.AddRange(new DataColumn[]
                    {
                    new DataColumn("Sr.No"),                     
                    new DataColumn("Staff_Id"),
                    new DataColumn("StaffName"),
                    new DataColumn("Status"),                
                    new DataColumn("Intime"),  
                    new DataColumn("Outtime"),
                   }
                  );
            DataTable staffcount = operation.GetTable4Command(string.Format(@"select * from tbl_hrstaffnew where acadmic_year={0} and isnull(iscancelled,0)!=1
order by staff_id", Convert.ToInt32(HttpContext.Current.Session["Year"])));



            for (int i = 0; i < staffcount.Rows.Count; i++)
            {
                CheckAbsent = operation.ExecuteScalar4Command(string.Format(@"select top(1) day_status from tblstaffattendence where staffcode='{1}' --and acadmic_year={2} 
and
{0}", condition2, staffcount.Rows[i]["staff_id"].ToString(), Convert.ToInt32(HttpContext.Current.Session["Year"])));
                 moti++;

                    if (CheckAbsent != null && CheckAbsent != "")
                {
                // present

                    DataTable dtadmission1 = operation.GetTable4Command(
                            string.Format(@"select distinct convert(varchar,staff_id) as code,
name as 'Name',--Day_status,
Convert(varchar(5),Day_status) +'/'+present AS Day_status,
(select top(1)format(intime,'hh:mm tt') as intime from tblstaffattendence where staffcode='{1}' and {2}) as 'intime',
(select top(1)format(outtime,'hh:mm tt') as outtime from tblstaffattendence where staffcode='{1}' and {2} --and convert(varchar(5), created_on, 24)>='13:00'    
)as 'outtime'

from tblstaffattendence a,tbl_hrstaffnew b where  a.staffcode = b.staff_id and isnull(b.iscancelled,0)!=1

--and a.acadmic_year={0}
and staff_id='{1}'and {2}"
 , Convert.ToInt32(HttpContext.Current.Session["Year"]), staffcount.Rows[i]["staff_id"].ToString(), condition2));

                         DataRow row = dtmain.NewRow();

                         row[0] =moti;
                         row[1] = staffcount.Rows[i]["Staff_id"].ToString();
                         row[2] = staffcount.Rows[i]["name"].ToString();
                         if (dtadmission1.Rows[0]["Day_status"].ToString() == "1/P")
                         {
                             row[3] = "WORKING DAY/P";
                             row[4] = dtadmission1.Rows[0]["intime"].ToString();
                             row[5] = dtadmission1.Rows[0]["outtime"].ToString();
                         }
                         else if (dtadmission1.Rows[0]["Day_status"].ToString() == "1/A")
                         {
                             row[3] = "WORKING DAY/A";
                             row[4] = "-";
                             row[5] = "-";
                         }
                         else if (dtadmission1.Rows[0]["Day_status"].ToString() == "2/H")
                         {
                             row[3] = "HOLIDAY/H";
                             row[4] = "-";
                             row[5] = "-";
                         }
                         else if (dtadmission1.Rows[0]["Day_status"].ToString() == "2/P")
                         {
                             row[3] = "HOLIDAY/P";
                             row[4] = dtadmission1.Rows[0]["intime"].ToString();
                             row[5] = dtadmission1.Rows[0]["outtime"].ToString();
                         }
                         else if (dtadmission1.Rows[0]["Day_status"].ToString() == "3/U")
                         {
                             row[3] = "UN-INSTRUCTIONAL DAY/U";
                             row[4] = "-";
                             row[5] = "-";
                         }
                         else if (dtadmission1.Rows[0]["Day_status"].ToString() == "3/P")
                         {
                             row[3] = "UN-INSTRUCTIONAL DAY/P";
                             row[4] = dtadmission1.Rows[0]["intime"].ToString();
                             row[5] = dtadmission1.Rows[0]["outtime"].ToString();
                         }
                         else if (dtadmission1.Rows[0]["Day_status"].ToString() == "4/S")
                         {
                             row[3] = "SUNDAY/S";
                             row[4] = "-";
                             row[5] = "-";
                         }
                         else if (dtadmission1.Rows[0]["Day_status"].ToString() == "4/P")
                         {
                             row[3] = "SUNDAY/P";
                             row[4] = dtadmission1.Rows[0]["intime"].ToString();
                             row[5] = dtadmission1.Rows[0]["outtime"].ToString();
                         }                                      
                    dtmain.Rows.Add(row);                                                
                }
                else
                {
                // absent

                       DataRow row = dtmain.NewRow();
                       row[0] = moti;
                       row[1] = staffcount.Rows[i]["Staff_Id"].ToString();
                       row[2] = staffcount.Rows[i]["name"].ToString();
                       row[3] = "ABSENT";
                       row[4] = "-";
                       row[5] = "-";                  
                       dtmain.Rows.Add(row);
                  
                }




            }
            HttpContext.Current.Session["dt"] = dtmain;
            if (dtmain.Rows.Count > 0)
            {
                foreach (DataRow row in dtmain.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();


                    bussiness.RollNumber = Convert.ToInt32(row["Sr.No"]);
                    bussiness.DueDate = Convert.ToString(row["Staff_id"]);
                    bussiness.Name = Convert.ToString(row["StaffName"]).ToUpper();
                    bussiness.Present = Convert.ToString(row["Status"]);
                    if (row["Status"] == "WORKING DAY/P")
                    {
                        bussiness.Time = Convert.ToString(row["Intime"]);
                        bussiness.isInOutPaid = Convert.ToString(row["Outtime"] == DBNull.Value ? "-" : row["Outtime"]);
                    }
                    if (row["Status"] == "WORKING DAY/A")
                    {
                        bussiness.Time = "-";
                        bussiness.isInOutPaid = "-";
                    }
                    else if (row["Status"] == "HOLIDAY/P")
                    {
                        bussiness.Time = Convert.ToString(row["Intime"]);
                        bussiness.isInOutPaid = Convert.ToString(row["Outtime"] == DBNull.Value ? "-" : row["Outtime"]);
                    }
                    else if (row["Status"] == "HOLIDAY/H")
                    {
                        bussiness.Time = "-";
                        bussiness.isInOutPaid = "-";
                    }
                    else if (row["Status"] == "SUNDAY/P")
                    {
                        bussiness.Time = Convert.ToString(row["Intime"]);
                        bussiness.isInOutPaid = Convert.ToString(row["Outtime"] == DBNull.Value ? "-" : row["Outtime"]);
                    }
                    else if (row["Status"] == "SUNDAY/S")
                    {
                        bussiness.Time = "-";
                        bussiness.isInOutPaid = "-";
                    }
                    else if (row["Status"] == "UN-INSTRUCTIONAL DAY/P")
                    {
                        bussiness.Time = Convert.ToString(row["Intime"]);
                        bussiness.isInOutPaid = Convert.ToString(row["Outtime"] == DBNull.Value ? "-" : row["Outtime"]);
                    }
                    else if (row["Status"] == "UN-INSTRUCTIONAL DAY/U")
                    {
                        bussiness.Time = "-";
                        bussiness.isInOutPaid = "-";
                    }
                    else if (row["Status"].ToString().ToUpper() == "ABSENT")
                    {
                        bussiness.Time = "-";
                        bussiness.isInOutPaid = "-";
                    }
                    //else
                    //{
                    //    bussiness.Time = "-";
                    //    bussiness.isInOutPaid = "-";
                    //}
                   // bussiness.Time = Convert.ToString(row["Intime"]);
                   // bussiness.isInOutPaid = Convert.ToString(row["Outtime"]);


                    ilist.Add(bussiness);
                }
                HttpContext.Current.Session["dt"] = dtmain;
                HttpContext.Current.Session["StaffAttendanceDetails"] = dtmain;
                HttpContext.Current.Session["EmpStartAttedate"] = newstartdate;
                HttpContext.Current.Session["EmpEndAttedate"] = newenddate;
            }
           
        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist;
    }

    [WebMethod]
    public static void ViewFile(string Type)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            DataTable dtadmission = (DataTable)(HttpContext.Current.Session["dt"]);
            if (Type == "Teacher")
                operation.createhtml(dtadmission, "TeacherAttendanceRegister", "Teacher Attendance Register", 0);
            else if (Type == "Clerk")
                operation.createhtml(dtadmission, "ClerkAttendanceRegister", "Clerk Attendance Register", 0);
            else if (Type == "YYY")
                operation.createhtml(dtadmission, "OtherAttendanceRegister", "Other Attendance Register", 0);
        }
        catch (Exception)
        {
            throw;
        }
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
            dt = operation.GetTable4Command(string.Format(@"select Department,DepartmentCode from tbl_departmentmaster;"));
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    BusinessEntities buss = new BusinessEntities();
                    buss.ID = Convert.ToInt32(dr["DepartmentCode"]);
                    buss.Destination = Convert.ToString(dr["Department"]);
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

    [WebMethod]
    public static string ViewStaffattendencePrint()
    {
        DataTable dt = (DataTable)HttpContext.Current.Session["StudentAttendanceDetails"];
        DataTable newdt = (DataTable)HttpContext.Current.Session["StudentDailyStatusDetails"];
        string type = Convert.ToString(HttpContext.Current.Session["staffattendancetype"]);
        string result = "";
        if (Convert.ToString(type) == "YYY")
        {
            result = "ALL";
        }
        else
        {
            result = type.ToUpper();
        }

        string Startdate = Convert.ToString(HttpContext.Current.Session["EmpStartAttedate"]);
        string Enddate = Convert.ToString(HttpContext.Current.Session["EmpEndAttedate"]);
       // int radiovalue = Convert.ToInt32(HttpContext.Current.Session["Radiovalue"]);
        DateTime newsd = DateTime.ParseExact(Startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
        string newattsd = newsd.ToString("MM/dd/yyyy");
        DateTime newed = DateTime.ParseExact(Enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
        string newatted = newed.ToString("MM/dd/yyyy");
        string FileName = "Staffattendence";
        int cols = dt.Rows.Count;
        string Listvalue = "";
        int count = 0;
        OperationClass operation = new OperationClass();
        try
        {
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/"));
            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + FileName + ".html"));
            if (ff.Exists)
                ff.Delete();
            string schoolName = string.Format(@"select companyname from tblcompanymaster where isselected=1");
            string name = operation.ExecuteScalar4Command(schoolName);
            string schoolAddress = string.Format(@"select address from tblcompanymaster where isselected=1");
            string AcadmicYear = operation.ExecuteScalar4Command(string.Format(@"select acadmicyear from tblcompanymaster where Companycode={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
            string address = operation.ExecuteScalar4Command(schoolAddress);
            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<head>");
            sb.Append("<style type='text/css'>  .outertabletoptd  { text-align: center; border: solid 1px; border-color:#000000; border-left:0; } ");
            sb.Append(" .signborder { border:solid 1px; text-align: center; border-bottom:0; border-right:0;}");
            sb.Append(" .rightborder  { border-right:solid 1px; text-align: center; }");
            sb.Append(" .bottomborder  { border-bottom:solid 1px; text-align: center; }");
            sb.Append(" .bottomtopborder  { border-bottom:solid 1px; border-top:solid 1px; text-align: center; }");
            sb.Append(" .righttopborder  { border-top:solid 1px; border-right:solid 1px; text-align: center; }");
            sb.Append(" .startborder  { border-top:solid 1px; border-right:0; text-align: center; border-left: }");
            sb.Append(" .topborder  { border-top:solid 1px; text-align: center; }");
            sb.Append(" .leftborder  { border-left:solid 1px; text-align: center; }");
            sb.Append(" .lefttopborder  { border-left:solid 1px; border-top:solid 1px; text-align: center; }");
            sb.Append(" .leftbottomborder  { border-left:solid 1px; border-bottom:solid 1px;  text-align: center; }");
            sb.Append(" .leftbottomtopborder  { border-left:solid 1px; border-bottom:solid 1px; border-top:solid 1px;  text-align: center; }");
            sb.Append(" .leftbottomrightborder  { border-left:solid 1px;border-right:solid 1px;border-top:solid 1px;  text-align: center; }");
            sb.Append(" .zerorightborder  { border:solid 1px; }");
            sb.Append("div { border-top:solid 1px; border-bottom:solid 1px;  }");
            //sb.Append("table , tr, td, thead, tbody {page-break-inside: avoid !important;}");
            //sb.Append("thead, tbody {page-break-inside: avoid; page-break-before: always;}");
            sb.Append("</style>");
            sb.Append("</head>");
            sb.Append("<div style='font-size:8.0pt; font-family:Calibri; border: solid 1px;'>");
            sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:30.0pt; font-family:Lucida Fax; width:100%;'>");
            sb.Append("<tr>");
            sb.Append("<td style='font-family:Lucida Fax; font-size:14pt; text-align:center;' rowspan='1' colspan='" + cols + "'>" + name + "</td></tr>");
            sb.Append("<tr><td style='font-family:Lucida Fax; font-size:8pt; text-align:center;' rowspan='1' colspan='" + cols + "'>" + address + "</td></tr>");

            //sb.Append("<tr><td style='font-family:Lucida Fax; font-size:10pt; text-align:center;'  >" + address + "</td></tr>");
            //sb.Append("<tr><td style='font-family:Lucida Fax; font-size:12pt; text-align:center;' >&nbsp;</td></tr>");
            sb.Append("<br/>");
            sb.Append("</table>");
            sb.Append("<center><font size='5px';family='calibri'>EMPLOYEE(" + result + ") ATTENDANCE From&nbsp;" + Startdate + "&nbsp;To&nbsp;" + Enddate + "</font></center>");
            sb.Append("<div>");
            sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:11.0pt; font-family:Calibri; width:100%;' border='1'>");
            sb.Append("<tr>");
            sb.Append("<td style=' width:4%'><b>Sr No.</b></td>");
            sb.Append("<td style=' width:15%'><b>Name</b></td>");
            //if (dt.Rows.Count > 0)
            //{
            //    foreach (DataRow dtnew in dt.Rows)
            //    {
            //        if (Convert.ToString(dtnew["day_status"]) == "1")
            //        {
            //            sb.Append("<td style='width:5%;text-align:center;'>(W)" + dtnew["days"] + "</td>");
            //        }
            //        else if (Convert.ToString(dtnew["day_status"]) == "2")
            //        {
            //            sb.Append("<td style='width:5%;text-align:center;'>(H)" + dtnew["days"] + "</td>");
            //        }
            //        else if (Convert.ToString(dtnew["day_status"]) == "3")
            //        {
            //            sb.Append("<td style='width:5%;text-align:center;'>(U)" + dtnew["days"] + "</td>");
            //        }
            //    }
            //    sb.Append("<td style='width:5%;text-align:center;'>TP/TW</td>");
            //    sb.Append("<td style='width:5%;text-align:center;'>Attendance(%)</td>");
            //    sb.Append("</tr>");
            //}
            if (dt.Rows.Count > 0)
            {
                int y = 1;
                //int wd = 0, hd = 0, ap = 0, totalperce = 0, pre = 0, att = 0;

                for (int x = 0; x < dt.Rows.Count; x++)
                {
                    int wd = 0, hd = 0, ap = 0, totalperce = 0, pre = 0, att = 0;
                    count++;
                    sb.Append("<tr><td style=' width:4%'>" + count + "</td>");
                    sb.Append("<td style=' width:4%'>" + dt.Rows[x]["StaffName"] + "</td>");
//                    DataTable attdt = operation.GetTable4Command(string.Format(@"select distinct staffcode 'code',teacher_name as 'Name',
//Ltrim(Rtrim(present)) present,day(a.AttendenceDate) as 'days',Month(a.AttendenceDate) as 'MM',
//upper (LEFT(DATENAME(MONTH,[AttendenceDate]),3) ) + '-' + CAST(YEAR(AttendenceDate) AS VARCHAR(4)) MONTH,day_status
//from tblstaffattendence a,tblteachermaster b where teacher_code = staffcode and ISNULL(iscancel,0)=0 
//and a.acadmic_year={0}  and a.staffcode={1}  and  DATEDIFF(d,convert(varchar,a.AttendenceDate,101),'" + newattsd + "')<=0 and DATEDIFF(d,convert(varchar,a.AttendenceDate,101),'" + newatted + "')>=0 order by code,days", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dt.Rows[x]["code"])));
                    DataTable attdt = operation.GetTable4Command(string.Format(@" select distinct username as 'Name',
 Ltrim(Rtrim(present)) present,day(a.DateOfTransaction)
 as 'days',Month(DateOfTransaction) as 'MM',
upper (LEFT(DATENAME(MONTH,[DateOfTransaction]),3) ) + '-' + 
CAST(YEAR(DateOfTransaction) AS VARCHAR(4)) MONTH,day_status from tblattendance a , tbl_hrstaffnew as 
b where  staff_id = userid and b.acadmic_year={0}
and a.userid={1}  and  DATEDIFF(d,convert(varchar,a.DateOfTransaction,101),'" + newattsd + "')<=0 and DATEDIFF(d,convert(varchar,a.DateOfTransaction,101),'" + newatted + "')>=0 order by code,days", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dt.Rows[x]["code"])));
             
                    if (attdt.Rows.Count > 0)
                    {
                        for (y = 1; y <= dt.Rows.Count; y++)
                        {
//                            string firstprenstday = operation.ExecuteScalar4Command(string.Format(@"select top 1 day(a.AttendenceDate) as 'days'
//from tblstaffattendence a,tblteachermaster b where teacher_code = staffcode and ISNULL(iscancel,0)=0 
//and a.acadmic_year={0}  and a.staffcode={1}  and  DATEDIFF(d,convert(varchar,a.AttendenceDate,101),'" + newattsd + "')<=0 and DATEDIFF(d,convert(varchar,a.AttendenceDate,101),'" + newatted + "')>=0 order by days", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dt.Rows[x]["code"])));
                            string firstprenstday = operation.ExecuteScalar4Command(string.Format(@"select  top 1 day(a.DateOfTransaction) as 'days'
from tblattendance a,tbl_hrstaffnew b  where staff_id = userid 
and b.acadmic_year={0}  and a.userid={1}  and  DATEDIFF(d,convert(varchar,a.DateOfTransaction,101),'" + newattsd + "')<=0 and DATEDIFF(d,convert(varchar,a.DateOfTransaction,101),'" + newatted + "')>=0 order by days", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dt.Rows[x]["code"])));
                            if (y == Convert.ToInt32(firstprenstday))
                            {
                                foreach (DataRow dr in attdt.Rows)
                                {
                                    if (Convert.ToInt32(y) == Convert.ToInt32(dr["days"]))
                                    {
                                        if (Convert.ToString(dr["present"]) == "P" || Convert.ToString(dr["present"]) == "H" || Convert.ToString(dr["present"]) == "U")
                                        {
                                            sb.Append("<td style=' width:4%'>" + dr["present"] + "</td>");
                                            if (Convert.ToInt32(dr["day_status"]) == 1)
                                            {
                                                wd += 1;
                                            }
                                            else if (Convert.ToInt32(dr["day_status"]) == 2)
                                            {
                                                hd += 1;
                                            }
                                            else
                                            {
                                                ap += 1;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        sb.Append("<td style=' width:4%'>-</td>");
                                    }
                                    y++;
                                }
                                pre = Convert.ToInt32(wd) + Convert.ToInt32(hd) - Convert.ToInt32(ap);
                                att = Convert.ToInt32(wd) + Convert.ToInt32(hd) + Convert.ToInt32(ap);
                                totalperce = (pre / att) * 100;
                            }
                            else
                            {
                                sb.Append("<td style=' width:4%'>-</td>");
                            }
                        }
                    }
                    if (pre == 0 || att == 0 || totalperce == 0)
                    {
                        //sb.Append("<td style=' width:4%'>" + dt.Rows[x]["Present"] + "</td>");
                        sb.Append("<td style=' width:4%'>" + dt.Rows[x]["Present"] + "/" + dt.Rows[x]["Working"] + "</td>");
                        sb.Append("<td style=' width:4%'>" + dt.Rows[x]["%(Atnd)"] + "</td></tr>");
                    }
                    else
                    {
                        //sb.Append("<td style=' width:4%'>" + pre + "</td>");
                        sb.Append("<td style=' width:4%'>" + pre + "/" + att + "</td>");
                        sb.Append("<td style=' width:4%'>" + totalperce + "</td>");
                        wd = 0;
                        hd = 0;
                        ap = 0;
                    }
                }
                sb.Append("</table>");
            }
            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false))
            {
                sw.WriteLine(sb);
                sw.Close();
                sb = null;
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return FileName + ".html";
    }
}
