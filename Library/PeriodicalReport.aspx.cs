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
using System.Globalization;
using System.Collections.Generic;
using System.Text;
using System.IO;

public partial class Reports_PeriodicalReport : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserName"] == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }
       
    }

    [WebMethod]
    public static List<BusinessEntities> GetpublicationDetails()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select Publication_Name,BookPublicationID from tblpublicationmaster order by Publication_Name");

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.Category = Convert.ToString(rows["Publication_Name"]);
                    bussiness.ID = Convert.ToInt32(rows["BookPublicationID"]);
                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetBooktypeDetails()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select  BookTitle,BookCode from tblbookmaster order by BookTitle ");

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.Category = Convert.ToString(rows["BookTitle"]);
                    //bussiness.ID = Convert.ToInt32(rows["BookCode"]);
                    ilist.Add(bussiness);
                }
            }

        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetCategoryDetails()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select Category_Name,BookCategoryID from tblbookcategorymaster order by Category_Name");

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.Category = Convert.ToString(rows["Category_Name"]);
                    bussiness.ID = Convert.ToInt32(rows["BookCategoryID"]);
                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetSubscription()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select subscription from tblperiodicalrecordregisterentry ");

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.Category = Convert.ToString(rows["subscription"]);
                    //bussiness.ID = Convert.ToInt32(rows["BookCategoryID"]);
                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetDetails(string Category, string Title, string JournalType, string Subscription, string Publishers)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string Condition = "";
            if (Category.ToUpper() != "YYY")
            {
                Condition += " and Book_category='" + Category + "'";
            }

           else if (Title.ToUpper() != "YYY")
            { 
                Condition += "and book_title='"+ Title +"'";

            }
            else if (JournalType != "0")
            {
                Condition += "and journal_type='" + JournalType + "'";

            }
            else if (Subscription.ToUpper() != "YYY")
            {
                Condition += " and subscription='" + Subscription + "'";

            }
            else if  (Publishers.ToUpper() != "YYY")
            {
                Condition += " and publication='" + Publishers + "'";

            }


            string selectstatment = string.Format(@"select b.category_name 'Category Name',book_title 'Book Title',case when journal_type='1' then 'Journal' when journal_type='2' then 'Magazine'
 when journal_type='3' then 'NewsPaper' end JournalType
,upper(Subscription) Subscription ,c.Publication_Name 'PublicationName',upper(Faundation) Faundation,Bill_No 'BillNo',Amount,CD_No 'CdNo',CD_facility 'CdFacility',Racknumber,Order_No 'OrderNo'
from tblperiodicalrecordregisterentry a,tblbookcategorymaster b,tblpublicationmaster c
where a.Book_category=b.BookCategoryID  and a.publication=c.BookPublicationID {0}", Condition);

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.Name = Convert.ToString(rows["Category Name"]);
                    bussiness.SurName = Convert.ToString(rows["Book Title"]);
                    bussiness.Author = Convert.ToString(rows["JournalType"]);
                    bussiness.Subject = Convert.ToString(rows["Subscription"]);
                    bussiness.Category = Convert.ToString(rows["PublicationName"]);
                    bussiness.BookName = Convert.ToString(rows["Faundation"]);
                    bussiness.subject1 = Convert.ToString(rows["BillNo"]);
                    bussiness.subject10 = Convert.ToString(rows["Amount"]);
                    bussiness.subject2 = Convert.ToString(rows["CdNo"]);
                    bussiness.subject3 = Convert.ToString(rows["CdFacility"]);
                    bussiness.subject5 = Convert.ToString(rows["Racknumber"]);
                    bussiness.subject6 = Convert.ToString(rows["OrderNo"]);

                    ilist.Add(bussiness);
                }
            }
            //createhtml(dt, "PeriodicalReport", "Periodic Report", 0);
            HttpContext.Current.Session["dt"] = dt;
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }


    [WebMethod]
    public static void ViewFile()
    {
        try
        {
            OperationClass operation = new OperationClass();
            DataTable dtadmission = (DataTable)HttpContext.Current.Session["dt"];
            //PeriodicalReport rs = new PeriodicalReport();
            //rs.createhtml(dt, "PeriodicalReport", "Periodic Report", 0);
            createhtml(dtadmission, "PeriodicalReport", "Periodic Report", 0);

        }
        catch (Exception ex)
        {

            throw;
        }

    }


    public static string MakeImageSrcData(string filename)
    {
        FileStream fs = new FileStream(filename, FileMode.Open, FileAccess.Read);
        byte[] filebytes = new byte[fs.Length];
        fs.Read(filebytes, 0, Convert.ToInt32(fs.Length));
        return "data:image/png;base64," +
          Convert.ToBase64String(filebytes, Base64FormattingOptions.None);
    }

    public static void createhtml(System.Data.DataTable dt, string FileName, string HearderName, Int32 MinusColumn)
    {
        try
        {
            OperationClass opration = new OperationClass();
            string date = (string)HttpContext.Current.Session["date"];
            StringBuilder sb = new StringBuilder();
            string select = string.Format(@"select * from tblcompanymaster   where isselected ='1'");
            DataTable ot = opration.GetTable4Command(select);

            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:10.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            //Sets the table border, cell spacing, border color, font of the text, background, 
            //foreground, font height 

            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR style='border:1px solid black;'>");
            // Check not to increase number of records more than 65k according to excel,03 
            Int32 columncount = dt.Columns.Count - MinusColumn;
            if (dt.Rows.Count <= 65536)
            {
                sb.Append("<TD style='border:1px solid black;' colspan='" + (columncount +1) + "'>");
                sb.Append("<header valign='top'>");
                sb.Append("<Table border='0' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; width:100%; background:white;'>");
                sb.Append("<Tr><Td align='right' style='margin-top:0px; width:200px;' rowspan='3' colspan='3'>");
                // sb.Append("<img style='width:95px;margin-top:0px;height:90px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/gks_logo10.jpg")) + "\"/></td>");
                sb.Append("<img style='width:95px;margin-top:0px;height:90px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/logo.png")) + "\"/></td>");
                OperationClass operation = new OperationClass();
                sb.Append("<Td align='left'>");
                //sb.Append("<span style='font-size:11.0pt; font-family:algerian;'>&nbsp;&nbsp;&emsp;&emsp;"+ot.Rows[0]["TrustName"]+"</span><br/>");
                //sb.Append("<span style='font-size:11.5pt; font-family:Book Antiqua;font-weight:Bold;'>KAMLA RAHEJA VIDYANIDHI INSTITUTE FOR</span><br/>");
                sb.Append("<span style='font-size:11.5pt; font-family:Book Antiqua;font-weight:Bold;'>&emsp;" + ot.Rows[0]["CompanyName"] + "</span>");
                //sb.Append("<Tr><Td align='center'>" + Convert.ToString(dt.Rows[0]["Address"]) + "</Td></Tr>");
                //sb.Append("<tr><td align='left'><span style='font-size:11.0pt; font-family:Calibri;'>Nabajyoti Vihar, Nijigarh Kurki, Post Harirajpur, Jatni,<br/>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Bhubaneswar, Odisha 752050</span><br/>");
                //sb.Append("<span style='font-size:11.0pt; font-family:Calibri;'>&emsp;&emsp;&emsp;&emsp;&emsp;TEL NO.: 06758 239 723</span></Td></Tr>");
                //sb.Append("<tr><Td text-align='center'>Date Wise Report</Tr></Td></tr>");
                sb.Append("</table>");
                sb.Append("</header>");
                //}
                Hashtable htEmpInformaiton = (Hashtable)HttpContext.Current.Session["BatchFor"];
                if (HttpContext.Current.Session["BatchFor"] != null)
                {

                    sb.Append("<tr style='border:1px solid black'><td colspan='26'style='border-right:0px;'>"); sb.Append("<div align='left' style='width:4  0%;'><font size='3px'><b>" + htEmpInformaiton["BatchFor"].ToString() + "</b><b> Div:" + htEmpInformaiton["div"].ToString() + "</b> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<b>" + htEmpInformaiton["MONTH"].ToString() + "</b></font></div>");
                    //  sb.Append("</td><td align='right'style='border-left:0px; border-right:0px;'><div align='left' style='width:70%;'><font size='3px'><b>" + htEmpInformaiton["MONTH"].ToString() +" </b></font></div></td></tr>");

                }
                sb.Append("<tr><td style='text-align:center; font-size:11.5pt; font-family:Book Antiqua;font-weight:Bold;' colspan=" + (columncount+1) + ">" + HearderName + "</td></tr>");
                sb.Append("<tr style='border:1px solid black;'>");
                // Get DataTable Column's Header 
                //foreach (DataColumn column in dt.Columns)
              
                //ForHeader
                sb.Append("<Td style='border:1px solid black;text-align:center;'>SR No</td>");
                for (Int32 z = 0; z < columncount; z++)
                {
                    //Write in new column 
                    sb.Append("<Td style='border:1px solid black;text-align:center;'>");
                    //Get column headers  and make it as bold in excel columns 
                    sb.Append("<B>");
                    sb.Append(dt.Columns[z].ColumnName);
                    sb.Append("</B>");
                    sb.Append("</Td>");
                }
                sb.Append("</TR>");

                int sr = 1;
                // Get DataTable Column's Row 
                foreach (DataRow row in dt.Rows)
                {
                    //Write in new row 
                    sb.Append("<TR style='border:1px solid black;'>");
                    sb.Append("<Td style='border:1px solid black; width:300px'>"+sr+"</td>");
                    for (int i = 0; i <= columncount - 1; i++)
                    {
                        sb.Append("<Td style='border:1px solid black; width:300px'>");
                        sb.Append(row[i].ToString());
                        sb.Append("</Td>");
                    }
                    sb.Append("</TR>");
                    sr++;
                }
            }
            sb.Append("</Table>");
            sb.Append("</font>");
            //context.Response.TransmitFile(Server.MapPath(".")+"\\Report_"+DateTime.Now+".xls");

            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles//")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles//"));

            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles//") + "/" + FileName + ".html");
            if (ff1.Exists)
                ff1.Delete();
            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles//") + FileName + ".html", false);
            sw.WriteLine(sb);
            sw.Close();
            sb = null;


        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
   
}

