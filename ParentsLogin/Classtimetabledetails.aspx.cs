using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;
using System.Globalization;
using System.Text;
using System.IO;
using System.Web.Services;


public partial class ParentsLogin_Classtimetabledetails : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (Session["StudentCode"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
        //    return;
        //}
        //if (Session["Acadmicyear"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
        //    return;
        //}
        HttpCookie motiCookie = Request.Cookies["myCookie"];
        if (motiCookie == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
        }
        else
        {
            string motiName = motiCookie["Studentname"].ToString();
            string AC = motiCookie["AC"].ToString();

            string moticode = motiCookie["StudentCode"].ToString();
            string moticlass = motiCookie["class"].ToString();
            string motibatch = motiCookie["batch"].ToString();
            string Year = motiCookie["Year"].ToString();
            string Sname = motiCookie["Sname"].ToString();
            string trust = motiCookie["trust"].ToString();

            //Yes userId is found. Mission accomplished.
            HttpContext.Current.Session["Studentname"] = motiName;
            HttpContext.Current.Session["acadmicyear"] = AC;

            HttpContext.Current.Session["StudentCode"] = moticode;
            HttpContext.Current.Session["class"] = moticlass;
            HttpContext.Current.Session["batch"] = motibatch;
            HttpContext.Current.Session["Year"] = Year;
            HttpContext.Current.Session["Sname"] = Sname;
            HttpContext.Current.Session["trust"] = trust;
        }
    }

    [WebMethod]
    public static List<BusinessEntities> fngettimetabledetails()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            String a = operation.ExecuteScalar4Command(string.Format(@"select Class_Name from tbladmissionfeemaster where applicant_type='{0}' and acadmic_year={1}", Convert.ToString(HttpContext.Current.Session["StudentCode"]), Convert.ToInt32(HttpContext.Current.Session["Year"]))

              );
            string div = operation.ExecuteScalar4Command(string.Format(@"select Division from tbladmissionfeemaster where applicant_type='{0}' and acadmic_year={1}", Convert.ToString(HttpContext.Current.Session["StudentCode"]), Convert.ToInt32(HttpContext.Current.Session["Year"]))

              );
            /*string acadmi = operation.ExecuteScalar4Command(string.Format(@"
 select  CAST(b.acadmicyear AS nvarchar) AS 'acadmicyear'from tblstudentmaster a,tblcompanymaster b
 where a.Student_Code={0} and b.CompanyCode='{1}'", HttpContext.Current.Session["StudentCode"], HttpContext.Current.Session["Year"]));
            string sql = string.Format(@"Select ID,Subject_Title,Professor_Id,isnull(Professor_Name,' ')as Professor_Name,Upper(DateNAme(dw,(Day-1)))DayName,
CONVERT(varchar(10),CAST(StartTime AS TIME),100)StartTime,CONVERT(varchar(10),CAST(EndTime AS TIME),100)EndTime,Day
from tbltimetabledetails  where classname='{0}' and  acadmic_year={1}  order by ID,StartTime,Day", a, Convert.ToInt32(HttpContext.Current.Session["year"]));*/
            string sql2 =string.Format(@"Select distinct day,Upper(DateNAme(dw,(Day-1)))DayName
from tbltimetabledetails  where classname='{0}' and division='{2}' and  acadmic_year={1}   order by Day", a, Convert.ToInt32(HttpContext.Current.Session["year"]), div);
            DataTable dt1 = operation.GetTable4Command(sql2);
            DataTable dt2 = operation.GetTable4Command(string.Format(@"Select distinct convert(varchar, StartTime, 25) StartTime, convert(varchar, EndTime, 25) EndTime from tbltimetabledetails  where classname='{0}' and  acadmic_year={1}  and division='{2}'  order by StartTime ", a, Convert.ToInt32(HttpContext.Current.Session["year"]), div));

            DataTable dt = new DataTable();
            foreach(DataRow row1 in dt1.Rows){
                
                 Int32 i=1;
                string c1="select";
                foreach (DataRow  row in dt2.Rows)
	{
                   
                    string e1= "Subject "+i;
                     c1 += string.Format(@"(select subject_Title
from tbltimetabledetails  where classname='{0}' and  acadmic_year={1} and Day={2} and StartTime='{3}' and EndTime='{4}' and division='{6}')  '{5}',", a, Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(row1["day"]), row
                                                                                                                                         ["StartTime"], row["EndTime"], e1, div);
                    
                    i++;
		 
	}
                string b1 = string.Format(@"(select distinct Upper(DateNAme(dw,(Day-1)))DayName
from tbltimetabledetails  where classname='{0}' and  acadmic_year={1} and Day={2} and division='{3}' )  'Day'", a, Convert.ToInt32(HttpContext.Current.Session["Year"]), row1["day"], div);
                string d1= c1+b1;
                DataTable dta= operation.GetTable4Command(d1);
                dt.Merge(dta);
            }



          /*  DataTable dt = operation.GetTable4Command(strin);
            DataTable dtmain = new DataTable();
            DataView dv = new DataView(dt, "Day='" + dt.Rows[]["Day"] + "' and StartTime='" + rows["StartTime"] + "' and EndTime='" + rows["EndTime"] + "'", "", DataViewRowState.OriginalRows);*/

            
           /* if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities buss = new BusinessEntities();
                    buss.BatchCode = Convert.ToString(rows["Batch_Code"]);
                    buss.Classname = Convert.ToString(rows["class_name"]);
                    buss.Division = Convert.ToString(rows["Division"]);
                    buss.Acadmicyear = Convert.ToString(acadmi);
                    ilist.Add(buss);

                    


                  //   dtmain = dv.ToTable();
                }
            }*/
          
            if (dt2.Rows.Count > 0)
            {
                foreach (DataRow rows in dt2.Rows)
                {
                    string f1 = operation.ExecuteScalar4Command(string.Format(@"select CONVERT(varchar(100),CAST(StartTime AS TIME),100)StartTime from tbltimetabledetails where StartTime='{0}' and  classname='{1}' and  acadmic_year={2}  and division='{3}'", rows["StartTime"], a, Convert.ToInt32(HttpContext.Current.Session["year"]), div));
                    string f2 = operation.ExecuteScalar4Command(string.Format(@"select CONVERT(varchar(100),CAST(EndTime AS TIME),100)EndTime from tbltimetabledetails where EndTime='{0}' and classname='{1}' and  acadmic_year={2} and division='{3}'", rows["EndTime"], a, Convert.ToInt32(HttpContext.Current.Session["year"]), div));
                    string f3 = operation.ExecuteScalar4Command(string.Format(@"select Subject_Title from tbltimetabledetails where StartTime='{0}' and  classname='{1}' and  acadmic_year={2} and division='{3}' and day={4}", rows["StartTime"], a, Convert.ToInt32(HttpContext.Current.Session["year"]), div, dt1.Rows[0]["Day"]));
                    string f4 = operation.ExecuteScalar4Command(string.Format(@"select Subject_Title from tbltimetabledetails where StartTime='{0}' and  classname='{1}' and  acadmic_year={2} and division='{3}' and day={4}", rows["StartTime"], a, Convert.ToInt32(HttpContext.Current.Session["year"]), div, dt1.Rows[1]["Day"]));
                    string f5 = operation.ExecuteScalar4Command(string.Format(@"select Subject_Title from tbltimetabledetails where StartTime='{0}' and  classname='{1}' and  acadmic_year={2} and division='{3}' and day={4}", rows["StartTime"], a, Convert.ToInt32(HttpContext.Current.Session["year"]), div, dt1.Rows[2]["Day"]));
                    string f6 = operation.ExecuteScalar4Command(string.Format(@"select Subject_Title from tbltimetabledetails where StartTime='{0}' and  classname='{1}' and  acadmic_year={2} and division='{3}' and day={4}", rows["StartTime"], a, Convert.ToInt32(HttpContext.Current.Session["year"]), div, dt1.Rows[3]["Day"]));
                    string f7 = operation.ExecuteScalar4Command(string.Format(@"select Subject_Title from tbltimetabledetails where StartTime='{0}' and  classname='{1}' and  acadmic_year={2} and division='{3}' and day={4}", rows["StartTime"], a, Convert.ToInt32(HttpContext.Current.Session["year"]), div, dt1.Rows[4]["Day"]));
                    string f8 = operation.ExecuteScalar4Command(string.Format(@"select Subject_Title from tbltimetabledetails where StartTime='{0}' and  classname='{1}' and  acadmic_year={2} and division='{3}' and day={4}", rows["StartTime"], a, Convert.ToInt32(HttpContext.Current.Session["year"]), div, dt1.Rows[5]["Day"]));
                    string f9 = operation.ExecuteScalar4Command(string.Format(@"select Professor_Name from tbltimetabledetails where StartTime='{0}' and  classname='{1}' and  acadmic_year={2} and division='{3}' and day={4}", rows["StartTime"], a, Convert.ToInt32(HttpContext.Current.Session["year"]), div, dt1.Rows[0]["Day"]));
                    string f10 = operation.ExecuteScalar4Command(string.Format(@"select Professor_Name from tbltimetabledetails where StartTime='{0}' and  classname='{1}' and  acadmic_year={2} and division='{3}' and day={4}", rows["StartTime"], a, Convert.ToInt32(HttpContext.Current.Session["year"]), div, dt1.Rows[1]["Day"]));
                    string f11 = operation.ExecuteScalar4Command(string.Format(@"select Professor_Name from tbltimetabledetails where StartTime='{0}' and  classname='{1}' and  acadmic_year={2} and division='{3}' and day={4}", rows["StartTime"], a, Convert.ToInt32(HttpContext.Current.Session["year"]), div, dt1.Rows[2]["Day"]));
                    string f12 = operation.ExecuteScalar4Command(string.Format(@"select Professor_Name from tbltimetabledetails where StartTime='{0}' and  classname='{1}' and  acadmic_year={2} and division='{3}' and day={4}", rows["StartTime"], a, Convert.ToInt32(HttpContext.Current.Session["year"]), div, dt1.Rows[3]["Day"]));
                    string f13 = operation.ExecuteScalar4Command(string.Format(@"select Professor_Name from tbltimetabledetails where StartTime='{0}' and  classname='{1}' and  acadmic_year={2} and division='{3}' and day={4}", rows["StartTime"], a, Convert.ToInt32(HttpContext.Current.Session["year"]), div, dt1.Rows[4]["Day"]));
                    string f14 = operation.ExecuteScalar4Command(string.Format(@"select Professor_Name from tbltimetabledetails where StartTime='{0}' and  classname='{1}' and  acadmic_year={2} and division='{3}' and day={4}", rows["StartTime"], a, Convert.ToInt32(HttpContext.Current.Session["year"]), div, dt1.Rows[5]["Day"]));
                    BusinessEntities bus = new BusinessEntities();
                    bus.Datenew = f1 + "-" + f2;
                    bus.subject5 = f3 == "" ? "━" : f3;
                    bus.subject6 = f4 == "" ? "━" : f4;
                    bus.subject7 = f5 == "" ? "━" : f5;
                    bus.subject8 = f6 == "" ? "━" : f6;
                    bus.subject9 = f7 == "" ? "━" : f7;
                    bus.subject10 = f8 == "" ? "━" : f8;
                    bus.N = f9==""?"" : f9;
                    bus.P = f10 == "" ? "" : f10;
                    bus.Q = f11 == "" ? "" : f11;
                    bus.R = f12 == "" ? "" : f12;
                    bus.L = f13 == "" ? "" : f13;
                    bus.K = f14 == "" ? "" : f14; ;
                    bus.Confirm = Convert.ToString(dt.Rows[0]["Day"].ToString() == "" ? "━" : dt.Rows[0]["Day"]);
                    bus.HandicapId = Convert.ToString(dt.Rows[1]["Day"].ToString() == "" ? "━" : dt.Rows[1]["Day"]);
                    bus.subject1 = Convert.ToString(dt.Rows[2]["Day"].ToString() == "" ? "━" : dt.Rows[2]["Day"]);
                    bus.subject2 = Convert.ToString(dt.Rows[3]["Day"].ToString() == "" ? "━" : dt.Rows[3]["Day"]);
                    bus.subject3 = Convert.ToString(dt.Rows[4]["Day"].ToString() == "" ? "━" : dt.Rows[4]["Day"]);
                    bus.subject4 = Convert.ToString(dt.Rows[5]["Day"].ToString() == "" ? "━" : dt.Rows[5]["Day"]);
                    ilist.Add(bus);
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> details()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            string acadmi = operation.ExecuteScalar4Command(string.Format(@"
 select  CAST(b.acadmicyear AS nvarchar) AS 'acadmicyear'from tblstudentmaster a,tblcompanymaster b
 where a.Student_Code={0} and b.CompanyCode='{1}'", HttpContext.Current.Session["StudentCode"], HttpContext.Current.Session["Year"]));
            string studentdetails = string.Format(@"select Batch_Code,class_name,Division from tbladmissionfeemaster where acadmic_year={0} and Applicant_type='{1}'", HttpContext.Current.Session["Year"], HttpContext.Current.Session["StudentCode"]);
            DataTable dt = operation.GetTable4Command(studentdetails);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities buss = new BusinessEntities();
                    buss.BatchCode = Convert.ToString(rows["Batch_Code"]);
                    buss.Classname = Convert.ToString(rows["class_name"]);
                    buss.Division = Convert.ToString(rows["Division"]);
                    buss.Acadmicyear = Convert.ToString(acadmi);
                    ilist.Add(buss);
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static string fncreatefile(string batch, string clas, string division)
    {
        string strmsg = "";
        try
        {
            OperationClass operation = new OperationClass();
            string acadmi = operation.ExecuteScalar4Command(string.Format(@" select  CAST(b.acadmicyear AS nvarchar) AS 'acadmicyear'from tblstudentmaster a,tblcompanymaster b
 where a.Student_Code={0} and b.CompanyCode='{1}' ", HttpContext.Current.Session["StudentCode"], HttpContext.Current.Session["Year"]));
            string genrate = string.Format(@"select a.batchcode,a.classname,a.division,c.subject_name,b.Teacher_Name,a.Day,a.StartTime,a.EndTime from tbltimetabledetails a, tblTeacherMaster b,tblsubjectmaster c,tblcompanymaster d where a.Subject_Code=c.id and a.Professor_Id=b.Teacher_Code", acadmi);
            DataTable dt = operation.GetTable4Command(genrate);
            GenerateHTML(dt, batch, clas, division, acadmi);
            if (dt.Rows.Count > 0)
            {
                strmsg = "Success";
            }
            else
            {
                strmsg = "Error";
            }
        }
        catch (Exception ex)
        {
        }
        return strmsg;
    }

    public static void GenerateHTML(DataTable dt, string Batch, string Class, string Division, string acadmi)
    {
        OperationClass operation = new OperationClass();
        DataTable dtvalue = dt;
        string day = "";
        try
        {
            DataTable dtorg = operation.GetTable4Command(string.Format(@"select trust,orgname,address,telephoneno,Emailid from tblorgmaster"));
            StringBuilder sb = new StringBuilder();
            sb.Append("<html>");
            sb.Append("<head>");
            sb.Append(@"<style >
.tds{text-align:center;}
.capitalize{text-transform:capitalize;}
.h3{font-family:arial, 'san-sarif', calibri; font-size:19px; font-weight:bold;}
.nett{font -family:arial,'san-sarif',calibri; font-size:16px; font-weight:bold;}
.value{padding-right:40px; text-align:right;}</style>");
            sb.Append("</head>");
            sb.Append("<body>");
            sb.Append("<table border='1' cellspacing='0' cellpadding='0' align='center' width='100%' style='font-size:12px;'>");
            sb.Append("<tr>");
            string dd = operation.ExecuteScalar4Command(string.Format("select distinct Day from tbltimetabledetails where Acadmic_Year={0} and Day=1", Convert.ToInt32(HttpContext.Current.Session["Year"])));
            if (dd == "1")
            {
                DataTable d = operation.GetTable4Command(string.Format(@"select a.batchcode,a.classname,b.subject_name,a.division,a.Professor_Name,CONVERT(varchar(15),CAST(a.StartTime AS Time),100) as 'StartTime',
CONVERT(varchar(15),CAST(a.EndTime AS Time),100) as 'EndTime'
  from tbltimetabledetails a left join tblsubjectmaster b  on b.id = a.Subject_Code

where  Day=1 and classname = '" + Class + "' and division = '" + Division + "';", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                string y = operation.ExecuteScalar4Command(string.Format("select count(Day) from tbltimetabledetails where Day=1 and Acadmic_Year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                sb.Append("<td colspan='" + y + 2 + "' style='text-align:center;'>");
                sb.Append("<header><hgroup>");
                sb.Append(@"<span class='capitalize' colspan='" + y + "'>" + dtorg.Rows[0]["trust"] + @"</span><br>
            <span class='h3 capitalize' colspan='" + y + 2 + "'>" + dtorg.Rows[0]["orgname"] + @"</span><br>
            <span class='capitalize' colspan='" + y + 2 + "'>" + dtorg.Rows[0]["address"] + @"</span>");
                sb.Append("</hgroup></header>");
                sb.Append("</td></tr>");
                sb.Append("<tr>");
                sb.Append("<td class='capitalize' colspan='3' align='center'>Batch:" + dtvalue.Rows[0]["batchcode"] + "</td>");
                string classstarttime = operation.ExecuteScalar4Command(string.Format("select top 1(CONVERT(varchar(15),CAST(StartTime AS Time),100))  as 'StartTime' from tbltimetabledetails where Day=1 and Acadmic_Year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                string classendtime = operation.ExecuteScalar4Command(string.Format("select top 1(CONVERT(varchar(15),CAST(EndTime AS Time),100))  as 'EndTime' from tbltimetabledetails where day=1 and Acadmic_Year={0} order by EndTime", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                sb.Append("<td colspan='2' align='center'>Class:" + dtvalue.Rows[0]["classname"] + "</td><td colspan='2' align='center'> Division:" + dtvalue.Rows[0]["division"] + "</td>");
                long z = long.Parse(y);
                long f = z - 7;
                sb.Append("<td colspan='" + f + 2 + "' align='center'> Class Time:" + classstarttime + "--" + classendtime + "</td></tr>");
                sb.Append("<tr><td align='center' colspan='2'>Period</td>");
                for (int i = 1; i <= d.Rows.Count; i++)
                {
                    sb.Append("<td align='center'>" + i + "</td>");
                }
                sb.Append("</tr>");
                sb.Append("<tr><td align='center' colspan='2'>TIME</td>");
                for (int i = 0; i < d.Rows.Count; i++)
                {
                    sb.Append("<td align='center'>" + d.Rows[i]["StartTime"] + "-" + d.Rows[i]["EndTime"] + "</td>");
                }
                sb.Append("</tr>");
                sb.Append("<tr><td align='center' rowspan='2'>Monday</td><td align='center'>Subject</td>");
                for (int i = 0; i < d.Rows.Count; i++)
                {
                    sb.Append("<td align='center' width='10%'>" + d.Rows[i]["subject_name"].ToString().ToUpper() + "</td>");
                }
                sb.Append("<table1>");
                sb.Append("<tr><td align='center'>Professor Name</td>");
                DataTable dy = operation.GetTable4Command(string.Format(@"select a.batchcode,a.classname,b.subject_name,a.division,a.Professor_Name 'Teacher_Name',CONVERT(varchar(15),CAST(a.StartTime AS Time),100) as 'StartTime',
CONVERT(varchar(15),CAST(a.EndTime AS Time),100) as 'EndTime'
  from tbltimetabledetails a left join tblsubjectmaster b  on b.id = a.Subject_Code

where  Day=1 and classname = '" + Class + "' and division = '" + Division + "';", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                for (int i = 0; i < dy.Rows.Count; i++)
                {
                    if (dy.Rows[i]["Teacher_Name"].ToString() == "" || dy.Rows[i]["Teacher_Name"].ToString() == null)
                    {
                        sb.Append("<td align='center' width='10%'>Break </td>");
                    }
                    else
                    {
                        sb.Append("<td align='center' width='10%'>" + dy.Rows[i]["Teacher_Name"].ToString().ToUpper() + "</td>");
                    }
                }
                sb.Append("</tr>");
                sb.Append("</table1>");
                sb.Append("</tr>");
            }
            string dd1 = operation.ExecuteScalar4Command(string.Format("select distinct Day from tbltimetabledetails where Day=2 and Acadmic_Year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
            if (dd1 == "2")
            {
                DataTable d = operation.GetTable4Command(string.Format(@"select a.batchcode,a.classname,b.subject_name,a.division,a.Professor_Name 'Teacher_Name',CONVERT(varchar(15),CAST(a.StartTime AS Time),100) as 'StartTime',
CONVERT(varchar(15),CAST(a.EndTime AS Time),100) as 'EndTime'
  from tbltimetabledetails a left join tblsubjectmaster b  on b.id = a.Subject_Code

where  Day=2 and classname = '" + Class + "' and division = '" + Division + "';", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                sb.Append("<tr><td align='center' rowspan='2'>Tuesday</td><td align='center'>Subject</td>");
                for (int i = 0; i < d.Rows.Count; i++)
                {
                    sb.Append("<td align='center' width='10%'>" + d.Rows[i]["subject_name"].ToString().ToUpper() + "</td>");
                }
                sb.Append("<table1>");
           
                sb.Append("<tr><td align='center'>Professor Name</td>");
                DataTable dy = operation.GetTable4Command(string.Format(@"select a.batchcode,a.classname,b.subject_name,a.division,a.Professor_Name 'Teacher_Name',CONVERT(varchar(15),CAST(a.StartTime AS Time),100) as 'StartTime',
CONVERT(varchar(15),CAST(a.EndTime AS Time),100) as 'EndTime'
  from tbltimetabledetails a left join tblsubjectmaster b  on b.id = a.Subject_Code

where  Day=2 and classname = '" + Class + "' and division = '" + Division + "';", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                for (int i = 0; i < dy.Rows.Count; i++)
                {
                    if (dy.Rows[i]["Teacher_Name"].ToString() == "" || dy.Rows[i]["Teacher_Name"].ToString() == null)
                    {
                        sb.Append("<td align='center' width='10%'>Break </td>");
                    }
                    else
                    {
                        sb.Append("<td align='center' width='10%'>" + dy.Rows[i]["Teacher_Name"].ToString().ToUpper() + "</td>");
                    }
                }
                sb.Append("</tr>");
                sb.Append("</table1>");
                sb.Append("</tr>");
            }
            string dd2 = operation.ExecuteScalar4Command(string.Format("select distinct Day from tbltimetabledetails where Day=3 and Acadmic_Year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
            if (dd2 == "3")
            {
                DataTable d = operation.GetTable4Command(string.Format(@"select a.batchcode,a.classname,b.subject_name,a.division,a.Professor_Name 'Teacher_Name',CONVERT(varchar(15),CAST(a.StartTime AS Time),100) as 'StartTime',
CONVERT(varchar(15),CAST(a.EndTime AS Time),100) as 'EndTime'
  from tbltimetabledetails a left join tblsubjectmaster b  on b.id = a.Subject_Code

where  Day=3 and classname = '" + Class + "' and division = '" + Division + "';", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                sb.Append("<tr><td align='center' rowspan='2'>Wensday</td><td align='center'>Subject</td>");
                for (int i = 0; i < d.Rows.Count; i++)
                {
                    sb.Append("<td align='center' width='10%'>" + d.Rows[i]["subject_name"].ToString().ToUpper() + "</td>");
                }
                sb.Append("<table1>");
                sb.Append("<tr><td align='center'>Professor Name</td>");
                DataTable dy = operation.GetTable4Command(string.Format(@"select a.batchcode,a.classname,b.subject_name,a.division,a.Professor_Name 'Teacher_Name',CONVERT(varchar(15),CAST(a.StartTime AS Time),100) as 'StartTime',
CONVERT(varchar(15),CAST(a.EndTime AS Time),100) as 'EndTime'
  from tbltimetabledetails a left join tblsubjectmaster b  on b.id = a.Subject_Code

where  Day=3 and classname = '" + Class + "' and division = '" + Division + "';", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                for (int i = 0; i < dy.Rows.Count; i++)
                {
                    if (dy.Rows[i]["Teacher_Name"].ToString() == "" || dy.Rows[i]["Teacher_Name"].ToString() == null)
                    {
                        sb.Append("<td align='center' width='10%'>Break </td>");
                    }
                    else
                    {
                        sb.Append("<td align='center' width='10%'>" + dy.Rows[i]["Teacher_Name"].ToString().ToUpper() + "</td>");
                    }
                }
                sb.Append("</tr>");
                sb.Append("</table1>");
                sb.Append("</tr>");
            }
            string dd3 = operation.ExecuteScalar4Command(string.Format("select distinct Day from tbltimetabledetails where Day=4 and Acadmic_Year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
            if (dd3 == "4")
            {
                DataTable d = operation.GetTable4Command(string.Format(@"select a.batchcode,a.classname,b.subject_name,a.division,a.Professor_Name 'Teacher_Name',CONVERT(varchar(15),CAST(a.StartTime AS Time),100) as 'StartTime',
CONVERT(varchar(15),CAST(a.EndTime AS Time),100) as 'EndTime'
  from tbltimetabledetails a left join tblsubjectmaster b  on b.id = a.Subject_Code

where  Day=4 and classname = '" + Class + "' and division = '" + Division + "';", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                sb.Append("<tr><td align='center' rowspan='2'>Thursday</td><td align='center'>Subject</td>");
                for (int i = 0; i < d.Rows.Count; i++)
                {
                    sb.Append("<td align='center' width='10%'>" + d.Rows[i]["subject_name"].ToString().ToUpper() + "</td>");
                }
                sb.Append("<table1>");
                sb.Append("<tr><td align='center'>Professor Name</td>");
                DataTable dy = operation.GetTable4Command(string.Format(@"select a.batchcode,a.classname,b.subject_name,a.division,a.Professor_Name 'Teacher_Name',CONVERT(varchar(15),CAST(a.StartTime AS Time),100) as 'StartTime',
CONVERT(varchar(15),CAST(a.EndTime AS Time),100) as 'EndTime'
  from tbltimetabledetails a left join tblsubjectmaster b  on b.id = a.Subject_Code

where  Day=4 and classname = '" + Class + "' and division = '" + Division + "';", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                for (int i = 0; i < dy.Rows.Count; i++)
                {
                    if (dy.Rows[i]["Teacher_Name"].ToString() == "" || dy.Rows[i]["Teacher_Name"].ToString() == null)
                    {
                        sb.Append("<td align='center' width='10%'>Break </td>");
                    }
                    else
                    {
                        sb.Append("<td align='center' width='10%'>" + dy.Rows[i]["Teacher_Name"].ToString().ToUpper() + "</td>");
                    }
                }
                sb.Append("</tr>");
                sb.Append("</table1>");
                sb.Append("</tr>");
            }
            string dd4 = operation.ExecuteScalar4Command(string.Format("select distinct Day from tbltimetabledetails where Day=5 and Acadmic_Year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
            if (dd4 == "5")
            {
                DataTable d = operation.GetTable4Command(string.Format(@"select a.batchcode,a.classname,b.subject_name,a.division,a.Professor_Name 'Teacher_Name',CONVERT(varchar(15),CAST(a.StartTime AS Time),100) as 'StartTime',
CONVERT(varchar(15),CAST(a.EndTime AS Time),100) as 'EndTime'
  from tbltimetabledetails a left join tblsubjectmaster b  on b.id = a.Subject_Code

where  Day=5 and classname = '" + Class + "' and division = '" + Division + "';", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                sb.Append("<tr><td align='center' rowspan='2'>Friday</td><td align='center'>Subject</td>");
                for (int i = 0; i < d.Rows.Count; i++)
                {
                    sb.Append("<td align='center' width='10%'>" + d.Rows[i]["subject_name"].ToString().ToUpper() + "</td>");
                }
                sb.Append("<table1>");
                sb.Append("<tr><td align='center'>Professor Name</td>");
                DataTable dy = operation.GetTable4Command(string.Format(@"select a.batchcode,a.classname,b.subject_name,a.division,a.Professor_Name 'Teacher_Name',CONVERT(varchar(15),CAST(a.StartTime AS Time),100) as 'StartTime',
CONVERT(varchar(15),CAST(a.EndTime AS Time),100) as 'EndTime'
  from tbltimetabledetails a left join tblsubjectmaster b  on b.id = a.Subject_Code

where  Day=5 and classname = '" + Class + "' and division = '" + Division + "';", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                for (int i = 0; i < dy.Rows.Count; i++)
                {
                    if (dy.Rows[i]["Teacher_Name"].ToString() == "" || dy.Rows[i]["Teacher_Name"].ToString() == null)
                    {
                        sb.Append("<td align='center' width='10%'>Break </td>");
                    }
                    else
                    {
                        sb.Append("<td align='center' width='10%'>" + dy.Rows[i]["Teacher_Name"].ToString().ToUpper() + "</td>");
                    }
                }
                sb.Append("</tr>");
                sb.Append("</table1>");
                sb.Append("</tr>");
            }
            string dd5 = operation.ExecuteScalar4Command(string.Format("select distinct Day from tbltimetabledetails where Day=6 and Acadmic_Year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
            if (dd5 == "6")
            {
                DataTable d = operation.GetTable4Command(string.Format(@"select a.batchcode,a.classname,b.subject_name,a.division,a.Professor_Name 'Teacher_Name',CONVERT(varchar(15),CAST(a.StartTime AS Time),100) as 'StartTime',
CONVERT(varchar(15),CAST(a.EndTime AS Time),100) as 'EndTime'
  from tbltimetabledetails a left join tblsubjectmaster b  on b.id = a.Subject_Code

where  Day=6 and classname = '" + Class + "' and division = '" + Division + "';", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                sb.Append("<tr><td align='center' rowspan='2'>Saturday</td><td align='center'>Subject</td>");
                for (int i = 0; i < d.Rows.Count; i++)
                {
                    sb.Append("<td align='center' width='10%'>" + d.Rows[i]["subject_name"].ToString().ToUpper() + "</td>");
                }
                sb.Append("<table1>");
                sb.Append("<tr><td align='center'>Professor Name</td>");
                DataTable dy = operation.GetTable4Command(string.Format(@"select a.batchcode,a.classname,b.subject_name,a.division,a.Professor_Name 'Teacher_Name',CONVERT(varchar(15),CAST(a.StartTime AS Time),100) as 'StartTime',
CONVERT(varchar(15),CAST(a.EndTime AS Time),100) as 'EndTime'
  from tbltimetabledetails a left join tblsubjectmaster b  on b.id = a.Subject_Code

where  Day=6 and classname = '" + Class + "' and division = '" + Division + "';", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                for (int i = 0; i < dy.Rows.Count; i++)
                {
                    if (dy.Rows[i]["Teacher_Name"].ToString() == "" || dy.Rows[i]["Teacher_Name"].ToString() == null)
                    {
                        sb.Append("<td align='center' width='10%'>Break </td>");
                    }
                    else
                    {
                        sb.Append("<td align='center' width='10%'>" + dy.Rows[i]["Teacher_Name"].ToString().ToUpper() + "</td>");
                    }
                }
                sb.Append("</tr>");
                sb.Append("</table1>");
                sb.Append("</tr>");
            }
            sb.Append("</tbody>");
            sb.Append("</table>");
            sb.Append("</body>");
            sb.Append("</html>");
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["Studentname"])))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["Studentname"]));
            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["Studentname"]) + "/" + "logintimetable1.html");
            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + "logintimetable.html");
            if (ff.Exists)
                ff.Delete();
            if (ff1.Exists)
                ff1.Delete();
            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + "logintimetable.html", false);
            StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["Studentname"]) + "/" + "logintimetable1.html", false);
            sw.WriteLine(sb);
            sw.Close();
            sw1.WriteLine(sb);
            sw1.Close();
            sb = null;
        }
        catch (Exception ex)
        {

        }
    }
}