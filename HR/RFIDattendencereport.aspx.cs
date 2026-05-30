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
using System.IO;
using System.Net;
using System.Diagnostics;
using System.Xml;
using System.Text.RegularExpressions;
using System.Text;

public partial class HR_RFIDattendencereport : System.Web.UI.Page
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
    }

    [WebMethod]
    public static List<BusinessEntities> GetDailyReport(string startdate, string enddate, string group)
    {                                                                                                      
         OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string selectstatement = "";
            string condition = "", condition1 = "";
            DateTime datestart = new DateTime();
            DataTable data = new DataTable();
            DateTime dateend = new DateTime();
            string Month = "";
            string date2 = startdate + "-" + enddate;
            HttpContext.Current.Session["date"] = date2;
            if (startdate != "" && enddate == "")
            {
                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");
                condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')=0";
            }
            if (startdate != "" && enddate != "")
            {
                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");

                dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                enddate = dateend.ToString("MM/dd/yyyy");

                condition1 = condition1 + " and  DATEDIFF(d,convert(varchar,a.attendencedate,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.attendencedate,101), '" + enddate + "')>=0";
                condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.created_on,101), ' " + enddate + "')>=0";
            }
            if (group != "" && group != "0" && group != "null" && group.ToLower() != "select")
            {
                condition1 += "and lower(a.group_name)='" + group + "'";
                condition += "and lower(a.group_name)='" + group + "'";
            }

            if (group == "YYY")
            {
                selectstatement = string.Format(@"select distinct a.candidate_id 'ID',a.Emp_name 'NAME',a.InTime 'INTIME',b.OutTime 'OUTTIME',
Convert(varchar(10),a.attendencedate,103)  'DATE' 
from tblstaffattendencedetailsIn a,tblstaffattendencedetailsOut b WHERE a.candidate_id=b.candidate_id order by DATE",
           condition, Convert.ToInt32(HttpContext.Current.Session["Year"]));

            }
            else {
                 selectstatement = string.Format(@"select distinct a.candidate_id 'ID',a.Emp_name 'NAME',a.InTime 'INTIME',b.OutTime 'OUTTIME',
Convert(varchar(10),a.attendencedate,103)  'DATE'
            from tblstaffattendencedetailsIn a,tblstaffattendencedetailsOut b WHERE a.candidate_id=b.candidate_id order by DATE",
           condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1);
            
            }

            DataTable dtadmission = operation.GetTable4Command(selectstatement);
            BusinessEntities business = null;
            if (dtadmission.Rows.Count > 0)
            {
                foreach (DataRow row in dtadmission.Rows)
                {
                    business = new BusinessEntities();
                   // string terms = "";
                  
                   
                    //DateTime dt = DateTime.ParseExact(Convert.ToString(row["DATE"]), "MM/dd/yyyy", CultureInfo.InvariantCulture);
                    //string s = dt.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);

                   // business.Date =s;
                    business.CreatedDate = Convert.ToString(row["date"]).ToUpper();
                    business.Name = Convert.ToString(row["NAME"]);
                    business.StudentCode = Convert.ToString(row["INTIME"]);
                    business.Time = Convert.ToString(row["OUTTIME"]);
                    //business.GRNumber = Convert.ToString(row["GR"]);

                    ilist.Add(business);
                   }
    
                }
            HttpContext.Current.Session["dtadmission"] = dtadmission;
            }
        catch (Exception ex)
        { 
        
        }
        return ilist;
        }

    [WebMethod]
    public static void ViewFile(string startdate, string enddate)             
    {
        DateTime datestart = new DateTime();
        DateTime dateend = new DateTime();
        HR_RFIDattendencereport dr = new HR_RFIDattendencereport();
        
      
        try
        {
            if (startdate != "" && enddate == "")
            {

                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");


            }
            if (startdate != "" && enddate != "")
            {

                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");


                dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                enddate = dateend.ToString("MM/dd/yyyy");
            }
            OperationClass operation = new OperationClass();
            DataTable dtadmission1 = (DataTable)HttpContext.Current.Session["dtadmission"];




            createhtmlDailyCollection1(dtadmission1, "DailyAttendenceRegister", "Daily Attendence Register",startdate,enddate);
        }
        catch (Exception)
        {
            throw;
        }

    }


    public static void createhtmlDailyCollection1(DataTable dtadmission1, string FileName, string HearderName, string startdate, string enddate)
    {
        try
        {
            StringBuilder sb = new StringBuilder();
            string date = (string)HttpContext.Current.Session["date"];
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:11.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            decimal Total = 0, CancelTotal = 0, Total2 = 0, Total3 = 0, Total4 = 0;
             int count = 1;
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;'> <TR>");
            OperationClass operation = new OperationClass();
            string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
            string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
            string Acadmicyear = operation.ExecuteScalar4Command("select (acadmicyear) from tblcompanymaster where Isselected=1");
          sb.Append("<td colspan='5'>");
            sb.Append("<div align='center' style='width:900px; font-size:21px; font-weight:bold; font-family:algerian;'>" + SchoolName + "</div>");
            sb.Append("<div align='center' style='width:900px; font-size:15px; font-weight:bold; font-family:calibri;'>" + Address + "</div>");
            sb.Append("<div align='center' style='width:900px;font-weight:bold; font-family:calibri;'><font size='3px'>" + HearderName + "-" + date + "</font></div></td></tr>");


            sb.Append("<tr>");
            sb.Append("<td>SrNo</td>");
            sb.Append("<td>Date</td>");
            sb.Append("<td>Staff_Name</td>");
            sb.Append("<td>InTime</td>");
            sb.Append("<td>OutTime</td>");
            sb.Append("</tr>");




          
            foreach (DataRow row in dtadmission1.Rows)
            {
                sb.Append("<tr>");
                sb.Append("<td>" + count + "</td>");
                sb.Append("<td>'" + dtadmission1.Rows[0]["Date"] + "'</td>");
                sb.Append("<td>" + dtadmission1.Rows[0]["Name"] + "</td>");
                sb.Append("<td>" + dtadmission1.Rows[0]["InTime"] + "</td>");
                sb.Append("<td>" + dtadmission1.Rows[0]["OutTime"] + "</td>");
                count++;

            }
           
            sb.Append("</tr>");
             sb.Append("</Table>");
            

        //   // if (dt4 != null)
        //    {
        //        Int32 columncount = dt4.Columns.Count - MinusColumn;
        //        sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;width:900px;'> <TR>");
        //        //if (dt4.Rows.Count <= 65536)
        //        {
        //            int count = 1;
        //            // sb.Append("<TD colspan='" + (dt4.Columns.Count + 1) + "'>");


        //            sb.Append("</td></TR><tr><td colspan='13' align='center'>" + dt4.Rows[0]["Batch_code"] + "</td></tr><TR>");
        //            sb.Append("<td>Sr.No.</td>");
        //            for (Int32 z = 0; z < columncount - 1; z++)
        //            {
        //                sb.Append("<Td align='center' style='font-weight:bold;'>");
        //                sb.Append("<B>");
        //                sb.Append(dt4.Columns[z].ColumnName);
        //                sb.Append("</B>");
        //                sb.Append("</Td>");
        //            }
        //            sb.Append("</TR>");

        //            // Get DataTable Column's Row 
        //            foreach (DataRow row in dt4.Rows)
        //            {
        //                //Write in new row 
        //                sb.Append("<TR>");
        //                sb.Append("<td>" + count + "</td>");
        //                for (int i = 0; i <= columncount - 2; i++)
        //                {
        //                    if (i == 11)
        //                    {
        //                        sb.Append("<Td align='right'>");
        //                        Total += Convert.ToDecimal(row[i]);
        //                    }
        //                    else
        //                        sb.Append("<Td align='left'>");
        //                    if (i == 6)
        //                    {
        //                        DateTime dtime = DateTime.ParseExact(Convert.ToString(row["date"]).ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture);

        //                        strg = dtime.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
        //                    }
        //                    if (Convert.ToString(row[7]).ToLower() == "cash" && i == 7)
        //                        Cash += Convert.ToDecimal(Convert.ToString(row[11]) == "" ? "0.00" : row[11]);
        //                    else if (i == 7)
        //                        Cheque += Convert.ToDecimal(Convert.ToString(row[11]) == "" ? "0.00" : row[11]);
        //                    if (i == 6)
        //                    {
        //                        sb.Append(strg);
        //                    }
        //                    else
        //                        sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
        //                    sb.Append("</Td>");

        //                }
        //                sb.Append("</TR>");
        //                count++;
        //            }
        //            sb.Append("<TR>");
        //            sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cash&emsp;&emsp;" + Cash + "</Td>");
        //            sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='5'>Cheque&emsp;&emsp;" + Cheque + "</Td>");
        //            sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='5'>Total&emsp;&emsp;" + Total + "</Td>");
        //            sb.Append("</TR>");
        //        }
        //        sb.Append("</Table>");
        //        sb.Append("</font>");
        //    }
        //    sb.Append("<br/><br/>");
        //    if (dt != null)
        //    {
        //        Int32 columncount = dt.Columns.Count - MinusColumn;
        //        sb.Append("<Table border='1'  borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;width:900px;'> <TR>");
        //        if (dt.Rows.Count <= 65536)
        //        {
        //            int count = 1;
        //            // sb.Append("<TD colspan='" + (dt.Columns.Count + 1) + "'>");



        //            sb.Append("</td></TR><tr><td colspan='13'  align='center'>" + dt.Rows[0]["Batch_code"] + "</td></tr><TR>");
        //            sb.Append("<td>Sr.No.</td>");
        //            for (Int32 z = 0; z < columncount - 1; z++)
        //            {
        //                sb.Append("<Td align='center' style='font-weight:bold;'>");
        //                sb.Append("<B>");
        //                sb.Append(dt.Columns[z].ColumnName);
        //                sb.Append("</B>");
        //                sb.Append("</Td>");
        //            }
        //            sb.Append("</TR>");

        //            // Get DataTable Column's Row 
        //            foreach (DataRow row in dt.Rows)
        //            {
        //                //Write in new row 
        //                sb.Append("<TR>");
        //                sb.Append("<td>" + count + "</td>");
        //                for (int i = 0; i <= columncount - 2; i++)
        //                {
        //                    if (i == 11)
        //                    {
        //                        sb.Append("<Td align='right'>");
        //                        Total2 += Convert.ToDecimal(row[i]);
        //                    }
        //                    else
        //                        sb.Append("<Td align='left'>");
        //                    if (i == 6)
        //                    {
        //                        DateTime dtime = DateTime.ParseExact(Convert.ToString(row["date"]).ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture);

        //                        strg = dtime.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
        //                    }
        //                    if (Convert.ToString(row[7]).ToLower() == "cash" && i == 7)
        //                        Cash1 += Convert.ToDecimal(Convert.ToString(row[11]) == "" ? "0.00" : row[11]);
        //                    else if (i == 7)
        //                        Cheque1 += Convert.ToDecimal(Convert.ToString(row[11]) == "" ? "0.00" : row[11]);
        //                    if (i == 6)
        //                    {
        //                        sb.Append(strg);
        //                    }
        //                    else
        //                        sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
        //                    sb.Append("</Td>");

        //                }
        //                sb.Append("</TR>");
        //                count++;
        //            }
        //            sb.Append("<TR>");
        //            sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cash&emsp;&emsp;" + Cash1 + "</Td>");
        //            sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='5'>Cheque&emsp;&emsp;" + Cheque1 + "</Td>");
        //            sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='5'>Total&emsp;&emsp;" + Total2 + "</Td>");
        //            sb.Append("</TR>");
        //        }
        //        sb.Append("</Table>");
        //        sb.Append("</font>");
        //    }
        //    sb.Append("<br/><br/>");
        //    if (dt2 != null)
        //    {
        //        Int32 columncount = dt2.Columns.Count - MinusColumn;
        //        sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;width:900px;'> <TR>");
        //        if (dt2.Rows.Count <= 65536)
        //        {
        //            int count = 1;
        //            // sb.Append("<TD colspan='" + (dt2.Columns.Count + 1) + "'>");


        //            sb.Append("</td></TR><tr><td colspan='13'  align='center'>" + dt2.Rows[0]["Batch_code"] + "</td></tr><TR>");
        //            sb.Append("<td>Sr.No.</td>");
        //            for (Int32 z = 0; z < columncount - 1; z++)
        //            {
        //                sb.Append("<Td align='center' style='font-weight:bold;'>");
        //                sb.Append("<B>");
        //                sb.Append(dt2.Columns[z].ColumnName);
        //                sb.Append("</B>");
        //                sb.Append("</Td>");
        //            }
        //            sb.Append("</TR>");

        //            // Get DataTable Column's Row 
        //            foreach (DataRow row in dt2.Rows)
        //            {
        //                //Write in new row 
        //                sb.Append("<TR>");
        //                sb.Append("<td>" + count + "</td>");
        //                for (int i = 0; i <= columncount - 2; i++)
        //                {
        //                    if (i == 11)
        //                    {
        //                        sb.Append("<Td align='right'>");
        //                        Total3 += Convert.ToDecimal(row[i]);
        //                    }
        //                    else
        //                        sb.Append("<Td align='left'>");
        //                    if (i == 6)
        //                    {
        //                        DateTime dtime = DateTime.ParseExact(Convert.ToString(row["date"]).ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture);

        //                        strg = dtime.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
        //                    }
        //                    if (Convert.ToString(row[7]).ToLower() == "cash" && i == 7)
        //                        Cash2 += Convert.ToDecimal(Convert.ToString(row[11]) == "" ? "0.00" : row[11]);
        //                    else if (i == 7)
        //                        Cheque2 += Convert.ToDecimal(Convert.ToString(row[11]) == "" ? "0.00" : row[11]);
        //                    if (i == 6)
        //                    {
        //                        sb.Append(strg);
        //                    }
        //                    else
        //                        sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
        //                    sb.Append("</Td>");

        //                }
        //                sb.Append("</TR>");
        //                count++;
        //            }
        //            sb.Append("<TR>");
        //            sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cash&emsp;&emsp;" + Cash2 + "</Td>");
        //            sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='5'>Cheque&emsp;&emsp;" + Cheque2 + "</Td>");
        //            sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='5'>Total&emsp;&emsp;" + Total3 + "</Td>");
        //            sb.Append("</TR>");
        //        }
        //        sb.Append("</Table>");
        //        sb.Append("</font>");
        //    }
        //    sb.Append("<br/><br/>");
        //    if (dt3 != null)
        //    {
        //        Int32 columncount = dt3.Columns.Count - MinusColumn;
        //        sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;width:900px;'> <TR>");
        //        if (dt3.Rows.Count <= 65536)
        //        {
        //            int count = 1;
        //            //   sb.Append("<TD colspan='" + (dt3.Columns.Count + 1) + "'>");


        //            sb.Append("</td></TR><tr><td colspan='13'  align='center'>" + dt3.Rows[0]["Batch_code"] + "</td></tr><TR>");
        //            sb.Append("<td>Sr.No.</td>");
        //            for (Int32 z = 0; z < columncount - 1; z++)
        //            {
        //                sb.Append("<Td align='center' style='font-weight:bold;'>");
        //                sb.Append("<B>");
        //                sb.Append(dt3.Columns[z].ColumnName);
        //                sb.Append("</B>");
        //                sb.Append("</Td>");
        //            }
        //            sb.Append("</TR>");

        //            // Get DataTable Column's Row 
        //            foreach (DataRow row in dt3.Rows)
        //            {
        //                //Write in new row 
        //                sb.Append("<TR>");
        //                sb.Append("<td>" + count + "</td>");
        //                for (int i = 0; i <= columncount - 2; i++)
        //                {
        //                    if (i == 11)
        //                    {
        //                        sb.Append("<Td align='right'>");
        //                        Total4 += Convert.ToDecimal(row[i]);
        //                    }
        //                    else
        //                        sb.Append("<Td align='left'>");
        //                    if (i == 6)
        //                    {
        //                        DateTime dtime = DateTime.ParseExact(Convert.ToString(row["date"]).ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture);

        //                        strg = dtime.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
        //                    }
        //                    if (Convert.ToString(row[7]).ToLower() == "cash" && i == 7)
        //                        Cash3 += Convert.ToDecimal(Convert.ToString(row[11]) == "" ? "0.00" : row[11]);
        //                    else if (i == 7)
        //                        Cheque3 += Convert.ToDecimal(Convert.ToString(row[11]) == "" ? "0.00" : row[11]);
        //                    if (i == 6)
        //                    {
        //                        sb.Append(strg);
        //                    }
        //                    else
        //                        sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
        //                    sb.Append("</Td>");

        //                }
        //                sb.Append("</TR>");
        //                count++;
        //            }
        //            sb.Append("<TR>");
        //            sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cash&emsp;&emsp;" + Cash3 + "</Td>");
        //            sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='5'>Cheque&emsp;&emsp;" + Cheque3 + "</Td>");
        //            sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='5'>Total&emsp;&emsp;" + Total4 + "</Td>");
        //            sb.Append("</TR>");
        //        }
        //        sb.Append("</Table>");
        //        sb.Append("</font>");
        //    }
        //    decimal alltotal = Total + Total2 + Total3 + Total4;
        //    decimal Cashall = 0, Chequeall = 0;
        //    Cashall = Cash + Cash1 + Cash2 + Cash3;
        //    Chequeall = Cheque1 + Cheque2 + Cheque3 + Cheque;
        //    sb.Append("<br/><br/>");
        //    sb.Append("<table  border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;width:900px;'>");
        //    sb.Append("<tr><td colspan='10' align='center'><b>TOTAL</b></td></tr>");
        //    sb.Append("<TR>");
        //    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cash&emsp;&emsp;" + Cashall + "</Td>");
        //    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='5'>Cheque&emsp;&emsp;" + Chequeall + "</Td>");
        //    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='5'>Total&emsp;&emsp;" + alltotal + "</Td>");
        //    sb.Append("</TR>");
         

             if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"])))
                 Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]));

             FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls");
            // FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html");
             if (ff.Exists)
                 ff.Delete();
           //  if (ff1.Exists)
             //    ff1.Delete();

             //StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls", false);
             StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
             //StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false);
             sw.WriteLine(sb);
             sw.Close();

            // sw1.WriteLine(sb);
            // sw1.Close();
             sb = null;
        }
        catch (Exception m)
        {

        }
    }


    [WebMethod]
    public static string fngetgrop()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        string strre = "";
        try
        {
            string selectstatment = string.Format(@"select distinct Groupname,Description from tblWorkGroupMaster");

            DataTable dt = opration.GetTable4Command(selectstatment);
            strre = opration.ConvertDataTableTojSonString(dt);
            //if (dt.Rows.Count > 0)
            //{
            //    foreach (DataRow rows in dt.Rows)
            //    {
            //        BusinessEntities business = new BusinessEntities();

            //        business.strClass = Convert.ToString(rows["Groupname"]).ToUpper();

            //        business.Division = Convert.ToString(rows["Description"]).ToUpper();

            //        ilist.Add(business);
            //    }
            //}
        }
        catch (Exception)
        {
        }
        return strre;
    }

   
}