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
using System.Text;
using System.IO;

using System.Globalization;



public partial class Reports_RFIDAttendenceRegister : System.Web.UI.Page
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

        if (Request.QueryString["Name"] == "Student List For ALL Batches")
            normalexcelfilestudentlist("0");
        else if (Request.QueryString["Name"] == "Student List")
            normalexcelfilestudentlist("0");
    }

    private void normalexcelfilestudentlist(string MinusColumn)
    {
        try
        {
            // DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
            DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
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
                context.Response.Write("<div align='center'  style='width:100%; color:red;font-weight:bold'><font size='12.0pt'>" + Convert.ToString(Request.QueryString["Heading"]) + " for " + Convert.ToString(dt.Rows[0]["Standard"]) + " - " + DateTime.Today.ToString("dd/MM/yyyy") + "</font></div>");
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
                    context.Response.Write("<td><b>Sr.No</b></td>");
                    context.Response.Write("<td><b>Date</b></td>");
                    context.Response.Write("<td><b>Standard</b></td>");
                    context.Response.Write("<td><b>Roll No</b></td>");
                    context.Response.Write("<td><b>Student Name</b></td>");
                    context.Response.Write("<td><b>In Time</b></td>");
                    context.Response.Write("<td><b>Out Time</b></td>");
                 
                    context.Response.Write("</TR>");
                    int count = 0;
                    foreach (DataRow row in dt.Rows)
                    {
                        context.Response.Write("<TR>");
                        context.Response.Write("<Td>");
                        context.Response.Write(count);
                        context.Response.Write("</Td>");
                        context.Response.Write("</TR>");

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
    public static List<BusinessEntities> fnshowDetails(string startdate, string enddate, string student, string batchcode, string ClassID, string Division)
    {
        OperationClass operation = new OperationClass();

        DataTable Data = new DataTable();
        decimal totalAdmission = 0;
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string condition = "", condition1 = "", orderClause = "", conn = "", conn1 = "", conn2 = "";
            DateTime datestart = new DateTime();
            DateTime dateend = new DateTime();
            string stdate = "", eddate = "";
            HttpContext.Current.Session["stdate"] = startdate;
            HttpContext.Current.Session["eddate"] = enddate;
            if (startdate != "" && enddate == "")
            {
                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");
                condition = condition + " and  DATEDIFF(d,convert(varchar,a.Created_On,101),'" + startdate + "')=0";
                orderClause = " order by aconvert(varchar,a.Admission_Date,103) asc";
            }
            else if (startdate != "" && enddate != "")
            {
                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");
                dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                enddate = dateend.ToString("MM/dd/yyyy");
                conn = condition + " and  DATEDIFF(d,convert(varchar,a.Created_On,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.Created_On,101),'" + enddate + "')>=0";
                conn2 = condition + " and  DATEDIFF(d,convert(varchar,d.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,d.created_on,101),'" + enddate + "')>=0";
                conn1 = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.created_on,101),'" + enddate + "')>=0";
                orderClause = " order by convert(varchar,a.Admission_Date,103) asc";
            }
            if (batchcode != "")
            {
                if (batchcode.ToLower() != "yyy" && batchcode.ToLower() != "select")
                {
                    condition = condition + " and convert(varchar,a.batch_code) in (select distinct BatchCode from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
                    condition1 = condition1 + " and convert(varchar,a.batch_code) in (select distinct BatchCode from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
                }
                orderClause = " order by convert(varchar,a.Admission_Date,103) asc";
            }

            if (ClassID != "" && ClassID != "0" && ClassID.ToLower() != "select")
            {
                condition += " and convert(varchar,d.class_name) in (select distinct Roman_Keyword from tblclassmaster where Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + "and  rtrim(ltrim(lower(class_name)))='" + ClassID + "')";
                condition1 += " and b.class_id='" + ClassID + "'";
            }

            if (Division != "" && Division != "0" && Division != "null" && Division.ToLower() != "select")
            {
                condition += " and lower(a.division)='" + Division + "'";
                condition1 += " and lower(a.division)='" + Division + "'";
            }



            if (student.ToUpper() == "YYY")
            {
//                string totalstudent = string.Format(@"select distinct convert(varchar,c.AttendenceDate,101)AttendenceDate, (c.Class_Name +'/'+c.Division) standard,a.Roll_Number, (a.Surname+ ' ' +a.Name+ ' ' +a.Father_Name)
// studentName , 
// c.InTime,d.OutTime
//from tbladmissionfeemaster a ,tblstudentattendencedetails c,tblstudentattendencedetailsOUT d
//where a.Acadmic_Year={0} and a.Applicant_type!='NEW'
// and  a.acadmic_year=c.acadmic_year
//and a.Acadmic_Year={0} and a.Acadmic_Year=c.Acadmic_year 
//and a.Acadmic_Year=c.Acadmic_year and c.Batch_Code=d.Batch_Code and c.Class_Name=d.Class_Name and a.Division=c.Division
// and c.StudentCode=d.StudentCode and a.Roll_Number=c.Roll_Number and a.Roll_Number=d.Roll_Number and a.ID=c.ID
// and c.Class_Name='V' and c.Class_Name=d.Class_Name
// and 
//DATEDIFF(d,convert(varchar,c.AttendenceDate,101),'{1}' )<=0 
//and DATEDIFF(d,convert(varchar,c.AttendenceDate,101),'{2}')>=0", Convert.ToInt32(HttpContext.Current.Session["Year"]), startdate, enddate);


                string totalstudent = string.Format(@"select distinct convert(varchar,c.AttendenceDate,101)AttendenceDate, (c.Class_Name +'/'+c.Division) standard,
a.Roll_Number, (a.Surname+ ' ' +a.Name+ ' ' +a.Father_Name)
 studentName , 
 c.InTime,d.OutTime
from tbladmissionfeemaster a ,tblstudentattendencedetails c,tblstudentattendencedetailsOUT d
where a.Acadmic_Year={0} and a.Applicant_type!='NEW'
 and  a.acadmic_year=c.acadmic_year
and a.Acadmic_Year={0} and a.Acadmic_Year=c.Acadmic_year 
and a.Acadmic_Year=c.Acadmic_year and c.Batch_Code=d.Batch_Code and c.Class_Name=d.Class_Name 
and a.Division=c.Division
 and c.StudentCode=d.StudentCode 
 and a.Applicant_type=d.StudentCode  and a.Applicant_type=c.StudentCode and c.Class_Name=d.Class_Name {3}
 ", Convert.ToInt32(HttpContext.Current.Session["Year"]), startdate, enddate, condition);


                DataTable dt = operation.GetTable4Command(totalstudent);

                if (dt.Rows.Count > 0)
                {
                    HttpContext.Current.Session["dt"] = dt;
                    foreach (DataRow row in dt.Rows)
                    {
                        BusinessEntities business = new BusinessEntities();
                        business.CreatedDate = Convert.ToString(row["AttendenceDate"]);
                        business.ColUserName = Convert.ToString(row["standard"]);
                        business.Applicant = Convert.ToString(row["Roll_Number"]);
                        business.Name = Convert.ToString(row["studentName"]);
                        business.StartTime = Convert.ToString(row["InTime"]);
                        business.EndTime = Convert.ToString(row["OutTime"]);



                        ilist.Add(business);
                    }
                }


            }

            if (student.ToUpper() != "YYY")
            {
                string totalstudent = string.Format(@"select distinct convert(varchar,c.AttendenceDate,101)AttendenceDate, (c.Class_Name +'/'+c.Division) standard,a.Roll_Number, (a.Surname+ ' ' +a.Name+ ' ' +a.Father_Name)
 studentName , 
 c.InTime,d.OutTime
from tbladmissionfeemaster a ,tblstudentattendencedetails c,tblstudentattendencedetailsOUT d
where a.Acadmic_Year={0} and a.Applicant_type!='NEW'
 and  a.acadmic_year=c.acadmic_year
and a.Acadmic_Year={0} and a.Acadmic_Year=c.Acadmic_year 
and a.Acadmic_Year=c.Acadmic_year and c.Batch_Code=d.Batch_Code and c.Class_Name=d.Class_Name and a.Division=c.Division
 and c.StudentCode=d.StudentCode and a.Roll_Number=c.Roll_Number and a.Roll_Number=d.Roll_Number and a.ID=c.ID
 and c.Class_Name='V' and c.Class_Name=d.Class_Name
 and c.StudentCode={3}
DATEDIFF(d,convert(varchar,c.AttendenceDate,101),'{1}' )<=0 
and DATEDIFF(d,convert(varchar,c.AttendenceDate,101),'{2}')>=0", Convert.ToInt32(HttpContext.Current.Session["Year"]), startdate, enddate, student);
                DataTable dt = operation.GetTable4Command(totalstudent);

                if (dt.Rows.Count > 0)
                {
                    HttpContext.Current.Session["dt"] = dt;
                    foreach (DataRow row in dt.Rows)
                    {
                        BusinessEntities business = new BusinessEntities();
                        business.CreatedDate = Convert.ToString(row["AttendenceDate"]);
                        business.ColUserName = Convert.ToString(row["standard"]);
                        business.Applicant = Convert.ToString(row["Roll_Number"]);
                        business.Name = Convert.ToString(row["studentName"]);
                        business.StartTime = Convert.ToString(row["InTime"]);
                        business.EndTime = Convert.ToString(row["OutTime"]);



                        ilist.Add(business);
                    }
                }


            }

        }


        catch (Exception ex)
        {
            return null;
        }
        return ilist;
    }
}