using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Globalization;
using System.Text;
using System.IO;

public partial class Reports_monthlyattendacerepot : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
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
            string GI = myCookie.Values["GroupID"].ToString();
            string Name = myCookie.Values["Name"].ToString();
            string GN = myCookie.Values["GroupName"].ToString();

            HttpContext.Current.Session["UserName"] = UName;
            HttpContext.Current.Session["acadmicyear"] = Ay;
            HttpContext.Current.Session["Year"] = Yr;
            HttpContext.Current.Session["UserID"] = UI;
            HttpContext.Current.Session["trust"] = tr;
            HttpContext.Current.Session["Access"] = Ac;
            HttpContext.Current.Session["Sname"] = sn;
            HttpContext.Current.Session["Name"] = Name;
            HttpContext.Current.Session["GroupID"] = GI;
            HttpContext.Current.Session["GroupName"] = GN;
        }
        if (Session["UserName"] == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }

        else if (Request.QueryString["Name"] == "Student List For ALL Batches")
            normalexcelfilestudentlist("0");


    }


    [WebMethod]
    public static List<BusinessEntities> getaatendanceinfo(string batch, string stander, string division, string studentcode, string checkbox)//, int selectmonth)
     {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        DataTable Dfee1 = new DataTable();
        DataTable Dfee = new DataTable();
        string condition = "", condition1 = "";

        if (batch != "" && batch != "0" && batch != "null")
        {
            condition = " and a.batch_Code='" + batch + "'";
            condition1 = " and batch_Code='" + batch + "'";
            HttpContext.Current.Session["batchid"] = batch;
        }
        if (stander != "" && stander != "0" && stander != "null")
        {
            condition += " and a.class_name='" + stander + "'";
            condition1 += " and class_name='" + stander + "'";
            HttpContext.Current.Session["classid"] = stander;
        }
        if (division != "" && division != "0" && division != "null")
        {
            condition += " and lower(a.division)='" + division.ToLower() + "'";
            condition1 += " and lower(division)='" + division.ToLower() + "'";
            HttpContext.Current.Session["division"] = division;
        }
        if (studentcode != "")
        {
            if (studentcode.ToLower() != "yyy")
            {
                condition = condition + " and  rtrim(ltrim(lower(applicant_type))) ='" + studentcode.ToLower().Trim() + "'";
            }


        }


        try
        {




            if (studentcode != "YYY")
            {
                DataTable totalstudent = opration.GetTable4Command(string.Format(@"select distinct Applicant_type from tbladmissionfeemaster a,tblstudentattendencedetailsMonthly b 
        where a.Acadmic_Year={0} and a.Batch_Code='{1}' and Applicant_type=CONVERT(varchar,StudentCode) and
        a.Class_name='{2}' and a.Division='{3}' and  a.acadmic_year=b.acadmic_year and StudentCode={4} ", Convert.ToString(HttpContext.Current.Session["Year"]), batch, stander, division, studentcode));

                if (totalstudent.Rows.Count > 0)
                {
                    Dfee1.Columns.AddRange(new DataColumn[]
                                        {
                                        new DataColumn("StudentCode"),new DataColumn("roll_number"), new DataColumn("Name"),  new DataColumn("division") , new DataColumn("Class_name"),               //2
                                        new DataColumn("Jun"),     new DataColumn("Jul"),new DataColumn("Aug"),new DataColumn("Sep"),new DataColumn("Oct"), new DataColumn("Nov"),   //6        
                                        new DataColumn("Dec"),        new DataColumn("Jan"), new DataColumn("Feb"),//10
                                        new DataColumn("Mar"), new DataColumn("Apr"),new DataColumn("May")
                                        });
                }


                foreach (DataRow yy in totalstudent.Rows)
                {
                    string selectstatment = "";
                    selectstatment = string.Format(@"select a.applicant_type,a.roll_number,a.division,a.Class_name,upper(a.name+' '+a.father_name+' '+a.surname) as 'Name',
        
        (select Present from tblstudentattendencedetailsMonthly where AttendenceMonth=6 and Acadmic_Year={1} and class_name='{5}' and batch_Code='{4}' and StudentCode ={3} )Jun,
        (select Present from tblstudentattendencedetailsMonthly where AttendenceMonth=7 and Acadmic_Year={1} and class_name='{5}' and batch_Code='{4}' and StudentCode ={3} )Jul,
        (select Present from tblstudentattendencedetailsMonthly where AttendenceMonth=8 and Acadmic_Year={1} and class_name='{5}' and batch_Code='{4}' and StudentCode ={3} )Aug,
        (select Present from tblstudentattendencedetailsMonthly where AttendenceMonth=9 and Acadmic_Year={1} and class_name='{5}' and batch_Code='{4}' and StudentCode ={3} )Sep,
        (select Present from tblstudentattendencedetailsMonthly where AttendenceMonth=10 and Acadmic_Year={1} and class_name='{5}' and batch_Code='{4}' and StudentCode ={3} )Oct,
        (select Present from tblstudentattendencedetailsMonthly where AttendenceMonth=11 and Acadmic_Year={1} and class_name='{5}' and batch_Code='{4}' and StudentCode ={3} )Nov,
        (select Present from tblstudentattendencedetailsMonthly where AttendenceMonth=12 and Acadmic_Year={1} and class_name='{5}' and batch_Code='{4}' and StudentCode ={3} )Dec,
        (select Present from tblstudentattendencedetailsMonthly where AttendenceMonth=1 and Acadmic_Year={1} and class_name='{5}' and batch_Code='{4}' and StudentCode ={3} )Jan,
        (select Present from tblstudentattendencedetailsMonthly where AttendenceMonth=2 and Acadmic_Year={1} and class_name='{5}' and batch_Code='{4}' and StudentCode ={3} )Feb,
        (select Present from tblstudentattendencedetailsMonthly where AttendenceMonth=3 and Acadmic_Year={1} and class_name='{5}' and batch_Code='{4}' and StudentCode ={3} )Mar,
        (select Present from tblstudentattendencedetailsMonthly where AttendenceMonth=4 and Acadmic_Year={1} and class_name='{5}' and batch_Code='{4}' and StudentCode ={3} )Apr,
        (select Present from tblstudentattendencedetailsMonthly where AttendenceMonth=5 and Acadmic_Year={1} and class_name='{5}' and batch_Code='{4}' and StudentCode ={3} )May
        from tbladmissionfeemaster a,tblstudentattendencedetails b where a.Applicant_type=convert(varchar,StudentCode)  and
         a.Acadmic_year=b.Acadmic_Year and a.Batch_code=b.Batch_code and a.Class_name=b.Class_name and b.Division=a.division and StudentCode={3}
        and a.Acadmic_Year={1} {0} order by a.roll_number", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), checkbox, yy["Applicant_type"], batch, stander);



                    DataTable yydt = opration.GetTable4Command(selectstatment);
                    if (yydt.Rows.Count > 0)
                    {
                        DataRow row = Dfee1.NewRow();
                        //row[4] = "0"; row[5] = "0"; row[6] = "0"; row[7] = "0"; row[8] = "0"; row[9] = "0"; row[10] = "0";
                        //row[11] = "0";

                        foreach (DataRow rr in yydt.Rows)
                        {


                            row[0] = rr["Applicant_type"];
                            row[1] = rr["roll_number"];
                            row[2] = rr["Name"];
                            row[3] = rr["division"];
                            row[4] = rr["Class_name"];
                             row[5] = rr["Jun"];

                            row[6] = rr["Jul"];
                            row[7] = rr["Aug"];
                            row[8] = rr["Sep"];
                            row[9] = rr["Oct"];
                            row[10] = rr["Nov"];
                            row[11] = rr["Dec"];
                            row[12] = rr["Jan"];
                            row[13] = rr["Feb"];
                            row[14] = rr["Mar"];
                            row[15] = rr["Apr"];
                            row[16] = rr["May"];



                        }
                        Dfee1.Rows.Add(row);
                    } 
                    Dfee = Dfee1;
                }


            }
            else
            {
                DataTable totalstudent = opration.GetTable4Command(string.Format(@"select distinct Applicant_type from tbladmissionfeemaster a,tblstudentattendencedetailsMonthly b 
        where a.Acadmic_Year={0} and a.Batch_Code='{1}' and Applicant_type=CONVERT(varchar,StudentCode) and
        a.Class_name='{2}' and a.Division='{3}' and  a.acadmic_year=b.acadmic_year", Convert.ToString(HttpContext.Current.Session["Year"]), batch, stander, division));

                if (totalstudent.Rows.Count > 0)
                {
                    Dfee1.Columns.AddRange(new DataColumn[]
                                        {
                                       new DataColumn("StudentCode"),new DataColumn("roll_number"), new DataColumn("Name"),  new DataColumn("division") , new DataColumn("Class_name"),               //2
                                        new DataColumn("Jun"),     new DataColumn("Jul"),new DataColumn("Aug"),new DataColumn("Sep"),new DataColumn("Oct"), new DataColumn("Nov"),   //6        
                                        new DataColumn("Dec"),        new DataColumn("Jan"), new DataColumn("Feb"),//10
                                        new DataColumn("Mar"), new DataColumn("Apr"),new DataColumn("May")
                                        });
                }


                foreach (DataRow yy in totalstudent.Rows)
                {
                    string selectstatment = "";
                    selectstatment = string.Format(@"select a.applicant_type,a.roll_number,a.division,a.Class_name,upper(a.name+' '+a.father_name+' '+a.surname) as 'Name',
        
        (select Present from tblstudentattendencedetailsMonthly where AttendenceMonth=6 and Acadmic_Year={1} and class_name='{5}' and batch_Code='{4}' and StudentCode ={3} )Jun,
        (select Present from tblstudentattendencedetailsMonthly where AttendenceMonth=7 and Acadmic_Year={1} and class_name='{5}' and batch_Code='{4}' and StudentCode ={3} )Jul,
        (select Present from tblstudentattendencedetailsMonthly where AttendenceMonth=8 and Acadmic_Year={1} and class_name='{5}' and batch_Code='{4}' and StudentCode ={3} )Aug,
        (select Present from tblstudentattendencedetailsMonthly where AttendenceMonth=9 and Acadmic_Year={1} and class_name='{5}' and batch_Code='{4}' and StudentCode ={3} )Sep,
        (select Present from tblstudentattendencedetailsMonthly where AttendenceMonth=10 and Acadmic_Year={1} and class_name='{5}' and batch_Code='{4}' and StudentCode ={3} )Oct,
        (select Present from tblstudentattendencedetailsMonthly where AttendenceMonth=11 and Acadmic_Year={1} and class_name='{5}' and batch_Code='{4}' and StudentCode ={3} )Nov,
        (select Present from tblstudentattendencedetailsMonthly where AttendenceMonth=12 and Acadmic_Year={1} and class_name='{5}' and batch_Code='{4}' and StudentCode ={3} )Dec,
        (select Present from tblstudentattendencedetailsMonthly where AttendenceMonth=1 and Acadmic_Year={1} and class_name='{5}' and batch_Code='{4}' and StudentCode ={3} )Jan,
        (select Present from tblstudentattendencedetailsMonthly where AttendenceMonth=2 and Acadmic_Year={1} and class_name='{5}' and batch_Code='{4}' and StudentCode ={3} )Feb,
        (select Present from tblstudentattendencedetailsMonthly where AttendenceMonth=3 and Acadmic_Year={1} and class_name='{5}' and batch_Code='{4}' and StudentCode ={3} )Mar,
        (select Present from tblstudentattendencedetailsMonthly where AttendenceMonth=4 and Acadmic_Year={1} and class_name='{5}' and batch_Code='{4}' and StudentCode ={3} )Apr,
         (select Present from tblstudentattendencedetailsMonthly where AttendenceMonth=5 and Acadmic_Year={1} and class_name='{5}' and batch_Code='{4}' and StudentCode ={3} )May
        from tbladmissionfeemaster a,tblstudentattendencedetailsMonthly b where a.Applicant_type=convert(varchar,StudentCode)  and
         a.Acadmic_year=b.Acadmic_Year and a.Batch_code=b.Batch_code and a.Class_name=b.Class_name and b.Division=a.division and StudentCode={3}
        and a.Acadmic_Year={1} {0} order by a.roll_number", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), checkbox, yy["Applicant_type"], batch, stander);



                    DataTable yydt = opration.GetTable4Command(selectstatment);
                    if (yydt.Rows.Count > 0)
                    {
                        DataRow row = Dfee1.NewRow();
                        //row[4] = "0"; row[5] = "0"; row[6] = "0"; row[7] = "0"; row[8] = "0"; row[9] = "0"; row[10] = "0";
                        //row[11] = "0";

                        foreach (DataRow rr in yydt.Rows)
                        {

                            row[0] = rr["Applicant_type"];
                            row[1] = rr["roll_number"];
                            row[2] = rr["Name"];
                            row[3] = rr["division"];
                            row[4] = rr["Class_name"];
                            row[5] = rr["Jun"];

                            row[6] = rr["Jul"];
                            row[7] = rr["Aug"];
                            row[8] = rr["Sep"];
                            row[9] = rr["Oct"];
                            row[10] = rr["Nov"];
                            row[11] = rr["Dec"];
                            row[12] = rr["Jan"];
                            row[13] = rr["Feb"];
                            row[14] = rr["Mar"];
                            row[15] = rr["Apr"];
                            row[16] = rr["May"];

                        }
                        Dfee1.Rows.Add(row);
                    }
                    Dfee = Dfee1;
                }
            }

            DataTable data = new DataTable();
            data = Dfee.Clone();
            int cnt = 0;

            int a = 0; int b = 0; int c = 0; int d = 0; int e = 0; int f = 0; int g = 0; int h = 0; int i = 0; int j = 0; int k = 0; int l = 0;
            int total = 0;

            foreach (DataRow row in Dfee.Rows)
            
            {

                BusinessEntities bussinesss = new BusinessEntities();
                bussinesss.StudentCode = Convert.ToString(row["StudentCode"]);
                bussinesss.RollNumber = Convert.ToInt32(row["roll_number"]);
                bussinesss.Name = Convert.ToString(row["Name"]);
                bussinesss.Subject = Convert.ToString(row["division"]);
                bussinesss.Applicant = Convert.ToString(row["Class_name"]);
                int total1 = 0;
                if (checkbox != "")
                {
                    string[] val = checkbox.Split(',');
                    if (val.Length > 0)
                        foreach (string ss in val)
                            switch (ss)
                            {
                                case "6":
                                    a = Convert.ToInt32(row["Jun"] == "" ? 0 : row["Jun"] == DBNull.Value ? 0 : row["Jun"]);
                                    bussinesss.Jun = a;
                                    break;
                                case "7":
                                    b = Convert.ToInt32(row["Jul"] == "" ? 0 : row["Jul"] == DBNull.Value ? 0 : row["Jul"]);
                                    bussinesss.July = b;
                                    break;
                                case "8":
                                    c = Convert.ToInt32(row["Aug"] == "" ? 0 : row["Aug"] == DBNull.Value ? 0 : row["Aug"]);
                                    bussinesss.Aug = c;
                                    break;
                                case "9":
                                    d = Convert.ToInt32(row["Sep"] == "" ? 0 : row["Sep"] == DBNull.Value ? 0 : row["Sep"]);
                                    bussinesss.Sep = d;
                                    break;
                                case "10":
                                    e = Convert.ToInt32(row["Oct"] == "" ? 0 : row["Oct"] == DBNull.Value ? 0 : row["Oct"]);
                                    bussinesss.Oct = e;
                                    break;
                                case "11":
                                    f = Convert.ToInt32(row["Nov"] == "" ? 0 : row["Nov"] == DBNull.Value ? 0 : row["Nov"]);
                                    bussinesss.Nov = f;
                                    break;
                                case "12":
                                    g = Convert.ToInt32(row["Dec"] == "" ? 0 : row["Dec"] == DBNull.Value ? 0 : row["Dec"]);
                                    bussinesss.Dec = g;
                                    break;
                                case "1":
                                    h = Convert.ToInt32(row["Jan"] == "" ? 0 : row["Jan"] == DBNull.Value ? 0 : row["Jan"]);
                                    bussinesss.Jan = h;

                                    break;
                                case "2":
                                    i = Convert.ToInt32(row["Feb"] == "" ? 0 : row["Feb"] == DBNull.Value ? 0 : row["Feb"]);
                                    bussinesss.Feb = i;

                                    break;
                                case "3":
                                    j = Convert.ToInt32(row["Mar"] == "" ? 0 : row["Mar"] == DBNull.Value ? 0 : row["Mar"]);
                                    bussinesss.March = j;
                                    break;
                              
                                case "4":
                                    k = Convert.ToInt32(row["Apr"] == "" ? 0 : row["Apr"] == DBNull.Value ? 0 : row["Apr"]);
                                    bussinesss.April = k;
                                    break;
                                case "5":
                                    l = Convert.ToInt32(row["May"] == "" ? 0 : row["May"] == DBNull.Value ? 0 : row["May"]);
                                    bussinesss.May = l;
                                    break;

                            }


                    total1 = a + b + c + d + e + f + g + h + i + j + k+l; 
                    bussinesss.Total1 = total1;



                }
                else
                {
                    //BusinessEntities bussinesss = new BusinessEntities();

                    bussinesss.StudentCode = Convert.ToString(row["StudentCode"]);
                    bussinesss.RollNumber = Convert.ToInt32(row["roll_number"]);
                    bussinesss.Name = Convert.ToString(row["Name"]);
                    bussinesss.Subject = Convert.ToString(row["division"]);
                    bussinesss.Applicant = Convert.ToString(row["Class_name"]);



                    a = Convert.ToInt32(row["Jun"] == DBNull.Value ? 0 : row["Jun"] == "" ? 0 : row["Jun"]);
                    bussinesss.Jun = a;

                    b = Convert.ToInt32(row["Jul"] == DBNull.Value ? 0 : row["Jul"] == "" ? 0 : row["Jul"]);
                    bussinesss.July = b;

                    c = Convert.ToInt32(row["Aug"] == "" ? 0 : row["Aug"] == DBNull.Value ? 0 : row["Aug"]);
                    bussinesss.Aug = c;
                    d = Convert.ToInt32(row["Sep"] == "" ? 0 : row["Sep"] == DBNull.Value ? 0 : row["Sep"]);
                    bussinesss.Sep = d;
                    e = Convert.ToInt32(row["Oct"] == "" ? 0 : row["Oct"] == DBNull.Value ? 0 : row["Oct"]);
                    bussinesss.Oct = e;

                    f = Convert.ToInt32(row["Nov"] == "" ? 0 : row["Nov"] == DBNull.Value ? 0 : row["Nov"]);
                    bussinesss.Nov = f;

                    g = Convert.ToInt32(row["Dec"] == "" ? 0 : row["Dec"] == DBNull.Value ? 0 : row["Dec"]);
                    bussinesss.Dec = g;

                    h = Convert.ToInt32(row["Jan"] == "" ? 0 : row["Jan"] == DBNull.Value ? 0 : row["Jan"]);
                    bussinesss.Jan = h;

                    i = Convert.ToInt32(row["Feb"] == "" ? 0 : row["Feb"] == DBNull.Value ? 0 : row["Feb"]);
                    bussinesss.Feb = i;

                    j = Convert.ToInt32(row["Mar"] == "" ? 0 : row["Mar"] == DBNull.Value ? 0 : row["Mar"]);
                    bussinesss.March = j;


                    k = Convert.ToInt32(row["Apr"] == "" ? 0 : row["Apr"] == DBNull.Value ? 0 : row["Apr"]);
                    bussinesss.April = k;

                    l = Convert.ToInt32(row["May"] == "" ? 0 : row["May"] == DBNull.Value ? 0 : row["May"]);
                    bussinesss.May = l;

                    total1 = a + b + c + d + e + f + g + h + i + j + k+l;
                    bussinesss.Total1 = total1;


                }

                DataTable dt1 = data;
                 
                //data=dt1;
                data.ImportRow(row);
                ilist.Add(bussinesss);
                HttpContext.Current.Session["dt"] = data.DefaultView.ToTable(true, "roll_number", "Name", "division", "Class_name", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec", "Jan", "Feb", "Mar", "Apr","May");
              
            }


        }


        catch (Exception ex)
        {
        }
        return ilist;


    }



    [WebMethod]
    public static void ViewFile()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        Reports_monthlyattendacerepot repot=new Reports_monthlyattendacerepot();
        try
        {



            DataTable dt1 = (DataTable)(HttpContext.Current.Session["dt"]);

            repot.createhtmlmonth1(dt1, "monthlyattendacerepot", "Monthly Attendace Register ", 0);


        }
        catch (Exception)
        {
            throw;
        }

 

    }











    public void createhtmlmonth1(DataTable dt1, string FileName, string HearderName, Int32 MinusColumn)
    {
        try
        {
            int total1 = 0;
            StringBuilder sb = new StringBuilder();
            string date1 = (string)HttpContext.Current.Session["date"];
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:11.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            Int32 columncount = dt1.Columns.Count - MinusColumn;
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white;'> <TR>");
            if (dt1.Rows.Count <= 65536)
            {
                sb.Append("<TD colspan='" + dt1.Columns.Count + 1 + "'>");
                OperationClass operation = new OperationClass();
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
                sb.Append("<div align='center' style='width:1200px;'><font size='4px'>" + SchoolName + "</font></div>");
                sb.Append("<div align='center' style='width:1200px;'><font size='4px'>" + Address + "</font></div>");
                sb.Append("<div align='center' style='width:1200px;'><font size='3px'>" + HearderName + "-" + date1 + "</font></div>");

                sb.Append("</td></TR><TR>");
                for (Int32 z = 0; z < columncount; z++)
                {
                    sb.Append("<Td align='center'>");
                    sb.Append("<B>");
                    sb.Append(dt1.Columns[z].ColumnName);
                    sb.Append("</B>");
                    sb.Append("</Td>");
                }
                sb.Append("<Td align='center'>");
                sb.Append("<B>");
                sb.Append("toatal");
                sb.Append("</B>");
                sb.Append("</Td>");

                sb.Append("</TR>");
                // Get DataTable Column's Row 

                foreach (DataRow row in dt1.Rows)
                {
                    total1 = 0;
                    //Write in new row 
                    sb.Append("<TR>");
                    for (int i = 0; i <= columncount - 1; i++)
                    {
                        sb.Append("<Td align='center'>");
                        sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
                        if (i >= 4 && i <= 15)
                        {
                            total1 += Convert.ToInt32(row[i].ToString() == "" ? "0" : row[i]);
                        }
                        sb.Append("</Td>");
                    }

                    sb.Append("<Td>");
                    sb.Append("<B>");
                    sb.Append("" + total1 + "");
                    sb.Append("</B>");
                    sb.Append("</Td>");
                    sb.Append("</TR>");
                }
            }
            sb.Append("</Table>");
            sb.Append("</font>");

            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"])))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls");
            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html");
            if (ff.Exists)
                ff.Delete();
            if (ff1.Exists)
                ff1.Delete();

            //StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls", false);
            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
            StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false);
            sw.WriteLine(sb);
            sw.Close();

            sw1.WriteLine(sb);
            sw1.Close();
            sb = null;
        }
        catch (Exception m)
        {

        }
    }










    private void normalexcelfilestudentlist(string MinusColumn)
    {
         try
            {
                DataTable dt1 = (DataTable)HttpContext.Current.Session["dt"];
                // DataTable dt = (DataTable)HttpContext.Current.Session["feechat"];
                if (dt1.Rows.Count > 0)
                {
                    int total1 = 0;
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
                    // EnableViewState = false;
                    //Set Fonts 
                    context.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
                    context.Response.Write("<BR><BR><BR>");
                    //Sets the table border, cell spacing, border color, font of the text, background, 
                    //foreground, font height 
                    OperationClass operation = new OperationClass();
                    string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                    string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");

                    context.Response.Write("<div align='center'  style='color:blue;width:100%;font-weight:bold;  font-family:algerian;'><font size='12.0pt'>" + SchoolName.ToUpper() + "</font></div>");
                    context.Response.Write("<div align='center'  style='color:red;width:100%;font-weight:bold;  font-family:algerian;'><font size='12.0pt'>" + Address.ToUpper() + "</font></div>");
                  //  context.Response.Write("<div align='center'  style='width:100%;font-weight:bold;'><font size='12.0pt'>" + Convert.ToString(Request.QueryString["Heading"]) + " - " + dt.Rows[0]["class"].ToString() + "/" + dt.Rows[0]["division"].ToString() + " - " + DateTime.Today.ToString("dd/MM/yyyy") + "</font></div>");

                    context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");
                    // Check not to increase number of records more than 65k according to excel,03 

                    // Check not to increase number of records more than 65k according to excel,03 
                   if (dt1.Rows.Count <= 65536)
                {
                    int ColumnNo = dt1.Columns.Count;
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
                    context.Response.Write("<td><b>Roll NO</b></td>");
                    context.Response.Write("<td><b>Name</b></td>");
                     context.Response.Write("<td><b> Div</b></td>");
                    context.Response.Write("<td><b>Standard</b></td>");
                    context.Response.Write("<td><b>Jun.</b></td>");
                    context.Response.Write("<td><b>Jul</b></td>");
                    context.Response.Write("<td><b>Aug</b></td>");
                    context.Response.Write("<td><b>Sep</b></td>");
                    context.Response.Write("<td><b>Oct</b></td>");
                    context.Response.Write("<td><b>Nov</b></td>");
                    context.Response.Write("<td><b>Dec</b></td>");
                    context.Response.Write("<td><b>Jan</b></td>");
                    context.Response.Write("<td><b>Feb</b></td>");
                    context.Response.Write("<td><b>Mar</b></td>");
                    context.Response.Write("<td><b>Apr</b></td>");
                    context.Response.Write("<td><b>Total</b></td>");


                    context.Response.Write("</TR>");
                    foreach (DataRow row in dt1.Rows)
                    {
                        total1 = 0;     
                        context.Response.Write("<TR>");
                        for (int i=0;i<ColumnNo;i++)
                        {
                            context.Response.Write("<Td>");
                            context.Response.Write(row[i].ToString());
                            if (i >= 4 && i <= 15)
                            {
                                total1 += Convert.ToInt32(row[i].ToString() == "" ? "0" : row[i]);
                            }
                            context.Response.Write("</Td>");
                     
                        }

                        context.Response.Write("<Td>" + total1 + "</Td>");
                     context.Response.Write("</TR>");
                    }
                }
                   context.Response.Write("</Table>");
                   context.Response.Write("</font>");
                   context.Response.Flush();
                   context.Response.End();
                }
            }
            catch (Exception)
            {

            }


        }




   

    

}
