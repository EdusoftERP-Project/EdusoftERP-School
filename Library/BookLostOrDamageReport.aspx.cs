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
using System.Text;

public partial class Library_BookLostOrDamageReport : System.Web.UI.Page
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
    public static List<string> AccessAutoComple(string AccessionNo)
    {
        List<string> ilist = new List<string>();
        OperationClass operation = new OperationClass();
        string sql = string.Format(@"Select distinct BookCode from  tblbookmaster", AccessionNo);
        DataTable dt = operation.GetTable4Command(sql);

        foreach (DataRow row in dt.Rows)
        {
            ilist.Add(row["BookCode"].ToString());
        }

        return ilist;
    }


    [WebMethod]
    public static List<BusinessEntities> InsetMethod(string AccessionNo, string FromDate, string ToDate, string RadioButton)
    {

        string selectStatement = "", condition = "";
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();

        DateTime dateofissue = new DateTime();
        DateTime dateofreturn = new DateTime();

        //DateTime dateofissue = DateTime.ParseExact(FromDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);
        //DateTime dateofreturn = DateTime.ParseExact(ToDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);

        try
        {
            if (RadioButton == "2")
            {
                //condition += "and a.active=1";
                condition += "and AccessionNo in (Select distinct AccessionNo from tbl_Libraryentry where active=1)";
            }
            if (RadioButton == "3")
            {
                //condition += "and a.active=0";
                condition += "and AccessionNo in (Select distinct AccessionNo from tbl_Libraryentry where active=0)";
            }
            if (FromDate != "" && ToDate != "")
            {
                dateofissue = DateTime.ParseExact(FromDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                FromDate = dateofissue.ToString("MM/dd/yyyy");


                dateofreturn = DateTime.ParseExact(ToDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                ToDate = dateofreturn.ToString("MM/dd/yyyy");

                if (RadioButton == "1" || RadioButton == "4")
                {
                    condition = condition + " and  DATEDIFF(d,convert(varchar,a.CreatedOn,101),'" + FromDate + "')<=0 and DATEDIFF(d,convert(varchar,a.CreatedOn,101),'" + ToDate + "')>=0";
                }
                else if (RadioButton == "2" || RadioButton == "3")
                {
                    condition = condition + " and  DATEDIFF(d,convert(varchar,a.CreatedOn,101),'" + FromDate + "')<=0 and DATEDIFF(d,convert(varchar,a.CreatedOn,101),'" + ToDate + "')>=0";
                }

            }
            if (RadioButton == "1")
            {
                if (AccessionNo == "YYY")
                {
                    selectStatement = string.Format(@"Select distinct b.BookCode as AccessionNo,c.categoryname 'Category Name',b.BookTitle 'Book Title',b.Author,Upper(b.Status)Status
from  tblbookmaster b,tblbooktypemaster c
where  {0}", condition);
                }
                else
                {
                    selectStatement = string.Format(@"Select distinct b.BookCode as AccessionNo,c.categoryname 'Category Name',b.BookTitle 'Book Title',b.Author,Upper(b.Status)Status
from  tblbookmaster b,tblbooktypemaster c
where  {0} and BookCode='{1}'", condition, AccessionNo);
                }

            }
            else if (RadioButton == "2")
            {
                if (AccessionNo == "YYY")
                {
                    selectStatement = string.Format(@"Select distinct a.AccessionNo,c.categoryname 'Category Name',b.BookTitle 'Book Title',b.Author,Upper(b.Status)Status
from tbl_Libraryentry a,tblbookmaster b,tblbooktypemaster c
where c.Category_ID=b.Book_Category	and a.accessionNo=b.BookCode and Active=1 {0}", condition);
                }
                else
                {
                    selectStatement = string.Format(@"Select distinct a.AccessionNo,c.categoryname 'Category Name',b.BookTitle 'Book Title',b.Author,Upper(b.Status)Status
from tbl_Libraryentry a,tblbookmaster b,tblbooktypemaster c
where a.accessionNo=b.BookCode {0} and BookCode='{1}' and Active=1", condition, AccessionNo);
                }

            }

            else if (RadioButton == "3")
            {
                if (AccessionNo == "YYY")
                {
                    selectStatement = string.Format(@"Select distinct a.AccessionNo,c.categoryname 'Category Name',b.BookTitle 'Book Title',b.Author,Upper(b.Status)Status
from tbl_Libraryentry a,tblbookmaster b,tblbooktypemaster c
where c.Category_ID=b.Book_Category	and a.accessionNo=b.BookCode 
and a.AccessionNo not in (Select distinct AccessionNo from tbl_Libraryentry where active=1) {0}", condition);
                }
                else
                {
                    selectStatement = string.Format(@"Select distinct a.AccessionNo,c.categoryname 'Category Name',b.BookTitle 'Book Title',b.Author,Upper(b.Status)Status
from tbl_Libraryentry a,tblbookmaster b,tblbooktypemaster c
where c.Category_ID=b.Book_Category	and a.accessionNo=b.BookCode and a.AccessionNo not in (Select distinct AccessionNo from tbl_Libraryentry where active=1)
{0} and BookCode='{1}'", condition, AccessionNo);
                }
            }

            else
            {
                if (AccessionNo == "YYY")
                {
                    selectStatement = string.Format(@"Select distinct  ROW_NUMBER() OVER (ORDER BY (SELECT 1)) AS 'Sr No',Convert(varchar,a.CreatedOn,103) as Date,BookCode as 'Accession No.',
b.BookTitle 'Book Title',b.Author,UPPER(Surname+' '+name) Name,Student_Code as 'ID No.',Convert(decimal(18,2),FineAmount) as 'Fine Amount'
,TotalAmount as 'Lost/Damage Amount',(Convert(decimal(18,2),FineAmount) + Convert(decimal(18,2),TotalAmount)) as 'Total'
from tbl_LibraryBookLostDamage a inner join tbl_Libraryentry as ar on a.StudentCode=ar.studentcode 
--and a.Books=ar.AccessionNo 
left join tblstudentmaster as aru on ar.studentcode=aru.student_code,tblbookmaster b 
where ar.AccessionNo=b.BookCode-- a.Books=b.BookCode 
and isnull(active,0)=0 {0}", condition);
                }
                else
                {
                    selectStatement = string.Format(@"Select distinct  ROW_NUMBER() OVER (ORDER BY (SELECT 1)) AS 'Sr No',Convert(varchar,a.CreatedOn,103) as Date,BookCode as 'Accession No.',
b.BookTitle 'Book Title',b.Author,UPPER(Surname+' '+name) Name,Student_Code as 'ID No.',Convert(decimal(18,2),FineAmount) as 'Fine Amount'
,TotalAmount as 'Lost/Damage Amount',(Convert(decimal(18,2),FineAmount) + Convert(decimal(18,2),TotalAmount)) as 'Total'
from tbl_LibraryBookLostDamage a inner join tbl_Libraryentry as ar on a.StudentCode=ar.studentcode 
--and a.Books=ar.AccessionNo 
left join tblstudentmaster as aru on ar.studentcode=aru.student_code,tblbookmaster b 
where ar.AccessionNo=b.BookCode -- a.Books=b.BookCode 
and isnull(active,0)=0 {0} and Books='{1}'", condition, AccessionNo);
                }

            }

            DataTable dt = operation.GetTable4Command(selectStatement);

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.SrNo = Convert.ToInt32(row["Sr No"]);
                    bussiness.Date = Convert.ToString(row["Date"]);
                    bussiness.Access = Convert.ToString(row["Accession No."]).ToUpper();
                    bussiness.BookType = Convert.ToString(row["Book Title"]);
                    bussiness.Title = Convert.ToString(row["Author"]);
                    bussiness.Name = Convert.ToString(row["Name"]);
                    bussiness.StudentCode = Convert.ToString(row["ID No."]);
                    bussiness.NoteBook_quantity = Convert.ToString(row["Fine Amount"]);
                    bussiness.Destination = Convert.ToString(row["Lost/Damage Amount"]);
                    bussiness.Tele_No = Convert.ToString(row["Total"]);
                    ilist.Add(bussiness);
                }
            }

            createhtml(dt, "BookLostOrDamageReport", "Book Lost Or Damage Report", 0);
        }
        catch (Exception ex)
        {
        }

        return ilist;
    }





    
 public static string MakeImageSrcData(string filename)
    {
        FileStream fs = new FileStream(filename, FileMode.Open, FileAccess.Read);
        byte[] filebytes = new byte[fs.Length];
        fs.Read(filebytes, 0, Convert.ToInt32(fs.Length));
        return "data:image/png;base64," +
          Convert.ToBase64String(filebytes, Base64FormattingOptions.None);
    }

    public static  void createhtml(System.Data.DataTable dt, string FileName, string HearderName, Int32 MinusColumn)
    {
        try
        {
            string date = (string)HttpContext.Current.Session["date"];
            StringBuilder sb = new StringBuilder();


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
                sb.Append("<TD style='border:1px solid black;' colspan='" + columncount + "'>");
                sb.Append("<header valign='top'>");
                sb.Append("<Table border='0' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; width:100%; background:white;'>");
                sb.Append("<Tr><Td align='right' style='margin-top:0px; width:200px;' rowspan='3' colspan='3'>");
                sb.Append("<img style='width:95px;margin-top:0px;height:90px; padding-right: 70px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                OperationClass operation = new OperationClass();

                DataTable qry = operation.GetTable4Command(string.Format(@"SELECT CompanyName,Address,phonenumber FROM tblcompanymaster WHERE CompanyCode = {0};", Convert.ToString(HttpContext.Current.Session["Year"].ToString())));

                sb.Append("<Td align='left'>");
                sb.Append("<div style='text-align: center; font-family:Times New Roman;font-weight:bold; color:blue; font-size: 15px;'><h3>" + qry.Rows[0]["CompanyName"] + "</h3></div>");
                sb.Append("<div style='text-align: center; font-family:Times New Roman;font-weight:bold; line-height: 0.0; padding-right: 60px;'><h3>" + qry.Rows[0]["Address"] + "</h3></div>");
                sb.Append("<div style='text-align: center; font-family:Times New Roman;font-weight:bold;'><h3>TEL NO.:" + qry.Rows[0]["phonenumber"] + "</h3></div>");

                sb.Append("</table>");
                sb.Append("</header>");
                //}
                Hashtable htEmpInformaiton = (Hashtable)HttpContext.Current.Session["BatchFor"];
                if (HttpContext.Current.Session["BatchFor"] != null)
                {

                    sb.Append("<tr style='border:1px solid black'><td colspan='26'style='border-right:0px;'>"); sb.Append("<div align='left' style='width:4  0%;'><font size='3px'><b>" + htEmpInformaiton["BatchFor"].ToString() + "</b><b> Div:" + htEmpInformaiton["div"].ToString() + "</b> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<b>" + htEmpInformaiton["MONTH"].ToString() + "</b></font></div>");
                    //  sb.Append("</td><td align='right'style='border-left:0px; border-right:0px;'><div align='left' style='width:70%;'><font size='3px'><b>" + htEmpInformaiton["MONTH"].ToString() +" </b></font></div></td></tr>");

                }
                sb.Append("<tr><td style='text-align:center; font-size:11.5pt; font-family:Book Antiqua;font-weight:Bold;' colspan=" + columncount + ">" + HearderName + "</td></tr>");
                sb.Append("<tr style='border:1px solid black;'>");
                // Get DataTable Column's Header 
                //foreach (DataColumn column in dt.Columns)
                for (Int32 z = 0; z < columncount; z++)
                {
                    //Write in new column 
                    sb.Append("<Td style='border:1px solid black;'>");
                    //Get column headers  and make it as bold in excel columns 
                    sb.Append("<B>");
                    sb.Append(dt.Columns[z].ColumnName);
                    sb.Append("</B>");
                    sb.Append("</Td>");
                }
                sb.Append("</TR>");
                // Get DataTable Column's Row 
                decimal Total = 0;
                foreach (DataRow row in dt.Rows)
                {
                    //Write in new row 
                    sb.Append("<TR style='border:1px solid black;'>");
                    for (int i = 0; i <= columncount - 1; i++)
                    {
                        sb.Append("<Td style='border:1px solid black;'>");
                        sb.Append(row[i].ToString());
                        sb.Append("</Td>");
                        if(i == 9)
                        {
                            Total += Convert.ToDecimal(row[i]);
                        }
                    }
                    sb.Append("</TR>");
                }
                sb.Append("<TR>");
                sb.Append("<Td style='text-align:right;font-weight:bold;color:red' colspan='9'>Total</Td>");
                sb.Append("<Td style='text-align:right;font-weight:bold;color:red' colspan='1'>" + Total + "</Td>");
                sb.Append("</TR>");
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