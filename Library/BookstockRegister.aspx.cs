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
public partial class Library_BookstockRegister : System.Web.UI.Page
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
    public static List<string> BookNameAutoComple(string BookName)
    {
        List<string> ilist = new List<string>();
        OperationClass operation = new OperationClass();
        string sql = string.Format(@" Select distinct BookTitle from  tblbookmaster", BookName);
        DataTable dt = operation.GetTable4Command(sql);

        foreach (DataRow row in dt.Rows)
        {
            ilist.Add(row["BookTitle"].ToString());
        }

        return ilist;
    }
    [WebMethod]
    public static List<string> PublicationAutoComple(string PublicationName)
    {
        List<string> ilist = new List<string>();
        OperationClass operation = new OperationClass();
        string sql = string.Format(@" Select distinct Publication_Name from  tblPublicationmaster", PublicationName);
        DataTable dt = operation.GetTable4Command(sql);

        foreach (DataRow row in dt.Rows)
        {
            ilist.Add(row["Publication_Name"].ToString());
        }

        return ilist;
    }


    [WebMethod]
    public static List<BusinessEntities> Getbookdetails(string startdate, string enddate, string author, string bookcode, string publication)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string condition = "", orderClause = "";
            DateTime datestart = new DateTime();
            DateTime dateend = new DateTime();
            if (startdate != "" && enddate == "")
            {

                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");

                condition = condition + " and  DATEDIFF(d,convert(varchar,a.Created_on,101),'" + startdate + "')=0";
                orderClause = " order by aconvert(varchar,a.Created_on,103) asc";
            }
            if (startdate != "" && enddate != "")
            {

                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");


                dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                enddate = dateend.ToString("MM/dd/yyyy");

                condition = condition + " and  DATEDIFF(d,convert(varchar,a.Created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.Created_on,101),'" + enddate + "')>=0";
                orderClause = " order by aconvert(varchar,a.Created_on,103) asc";
            }
            if (author != "")
            {
                if (author.ToLower() != "yyy")
                {
                    condition = condition + " and  rtrim(ltrim(lower(a.author))) ='" + author.ToLower().Trim() + "'";
                }

            }
            if (bookcode != "")
            {
                if (bookcode.ToLower() != "yyy")
                {
                    condition = condition + " and rtrim(ltrim(lower(a.BookTitle)))='" + bookcode.ToLower().Trim() + "'";
                }
            }
            if (publication != "" && publication.ToLower().Trim() != "y")
            {
                condition = condition + " and  ltrim(rtrim(lower(Publication)))='" + publication.ToLower().Trim() + "'";
            }


            DataTable dtadmission = operation.GetTable4Command(
                    string.Format(@"select a.BookCode,BookTitle,Author,Publish_Year Year,Publication,c.Purchased,c.Stock,c.Borrowed 'Issued',
RackNumber,convert(varchar(12), dateofarrived,103) Date from tblbookmaster a,tblbookcategorymaster b,
tblstockmaster c where a.Book_category=b.BookCategoryID and  a.BookCode=c.BookCode {1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, orderClause));
            if (dtadmission.Rows.Count > 0)
            {
                //save datatable for download
                HttpContext.Current.Session["dt"] = dtadmission;
                foreach (DataRow row in dtadmission.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.Date = Convert.ToString(row["Date"]);



                    bussiness.BookName = Convert.ToString(row["Bookcode"]);
                    bussiness.Title = Convert.ToString(row["Booktitle"]);
                    bussiness.Author = Convert.ToString(row["Author"]);
                    bussiness.Date = Convert.ToString(row["Date"]);
                    bussiness.Publication = Convert.ToString(row["Publication"]).ToUpper();
                    bussiness.PublishYear = Convert.ToString(row["Year"]);
                    bussiness.Quantity = Convert.ToString(row["Purchased"]);
                    bussiness.Remark2 = Convert.ToString(row["Issued"]);
                    bussiness.Remark3 = Convert.ToString(row["Stock"]);
                    bussiness.Remark1 = Convert.ToString(row["RackNumber"]);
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
    public static List<BusinessEntities> GetbookdetailsOnBatchEnter(string startdate, string enddate, string student, string batchcode, string onlynew)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string condition = "", orderClause = "";
            DateTime datestart = new DateTime();
            DateTime dateend = new DateTime();
            if (startdate != "" && enddate == "")
            {

                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");

                condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')=0";
                orderClause = " order by convert(varchar,a.created_on,103) asc";
            }
            if (startdate != "" && enddate != "")
            {

                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");


                dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                enddate = dateend.ToString("MM/dd/yyyy");

                condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.created_on,101),'" + enddate + "')>=0";
                orderClause = " order by convert(varchar,a.created_on,103) asc";
            }
            if (batchcode != "")
            {
                if (batchcode.ToLower() != "yyy")
                {
                    condition = condition + " and a.batch_ID in (select Batch_ID from tblbatchmaster_new where rtrim(ltrim(lower(BatchCode)))like '" + batchcode.ToLower().Trim() + "%' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
                }
                orderClause = " order by convert(varchar,a.created_on,103),BatchCode asc";
            }
            if (onlynew != "" && onlynew.ToLower().Trim() == "y")
            {
                condition = condition + " and  isreturned=0";
                orderClause = "  order by a.batch_id asc";

            }


            DataTable dtadmission = operation.GetTable4Command(
                    string.Format(@"select distinct entryno 'Entry No',isnull(a.Roll_Number,0) RN,a.student_code as Code,Name +' '+Father_Name+' '+ Surname as 'Name',upper(BatchCode) BatchCode,upper(a.GR_Number) GRNumber,a.Bookcode,Booktitle,Author,convert(varchar(12),a.created_on,103) 'Issue Date',convert(varchar(12),a.Return_date,103) DueDate, isnull(isreturned,0) IsReturned
 from tblliabrarydetails a,tblbatchmaster_new b,tblbookmaster c,tblstudentmaster d where a.student_code=d.student_code and a.batch_id = b.batch_id and a.bookcode=c.bookcode and a.acadmic_year={0} {1} ", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, orderClause));
            if (dtadmission.Rows.Count > 0)
            {
                //save datatable for download
                HttpContext.Current.Session["dt"] = dtadmission;
                foreach (DataRow row in dtadmission.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.ReceiptNo = Convert.ToInt32(row["Entry No"]);
                    bussiness.RollNumber = Convert.ToInt32(row["RN"]);
                    bussiness.StudentCode = Convert.ToString(row["code"]).ToLower();
                    bussiness.Name = Convert.ToString(row["Name"]);
                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]);
                    bussiness.GRNumber = Convert.ToString(row["GRNumber"]);

                    bussiness.Date = Convert.ToString(row["issue Date"]);

                    bussiness.IsCencelled = Convert.ToBoolean(row["IsReturned"]);
                    if (bussiness.IsCencelled)
                        bussiness.Remarks = "Retruned";
                    else
                        bussiness.Remarks = "Borrowed";

                    bussiness.BookName = Convert.ToString(row["Bookcode"]);
                    bussiness.Title = Convert.ToString(row["Booktitle"]);
                    bussiness.Author = Convert.ToString(row["Author"]);
                    bussiness.DueDate = Convert.ToString(row["DueDate"]);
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
    public static List<BusinessEntities> GetbookdetailsOnStudentEnter(string startdate, string enddate, string student, string batchcode, string onlynew)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string condition = "", orderClause = "";
            if (student != "")
            {
                if (student.ToLower() != "yyy")
                {
                    condition = condition + " and  a.student_code ='" + student.ToLower().Trim() + "'";
                }

            }
            if (onlynew != "" && onlynew.ToLower().Trim() == "y")
            {
                condition = condition + " and  isreturned=0";
                orderClause = "  order by a.batch_id asc";
            }


            DataTable dtadmission = operation.GetTable4Command(
                    string.Format(@"select distinct entryno 'Entry No',isnull(a.Roll_Number,0) RN,a.student_code as Code,Name +' '+Father_Name+' '+ Surname as 'Name',upper(BatchCode) BatchCode,upper(a.GR_Number) GRNumber,a.Bookcode,Booktitle,Author,convert(varchar(12),a.created_on,103) 'Issue Date',convert(varchar(12),a.Return_date,103) DueDate, isnull(isreturned,0) IsReturned
 from tblliabrarydetails a,tblbatchmaster_new b,tblbookmaster c,tblstudentmaster d where a.student_code=d.student_code and a.batch_id = b.batch_id and a.bookcode=c.bookcode and a.acadmic_year={0} {1} ", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, orderClause));
            if (dtadmission.Rows.Count > 0)
            {
                //save datatable for download
                HttpContext.Current.Session["dt"] = dtadmission;
                foreach (DataRow row in dtadmission.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.ReceiptNo = Convert.ToInt32(row["Entry No"]);
                    bussiness.RollNumber = Convert.ToInt32(row["RN"]);
                    bussiness.StudentCode = Convert.ToString(row["code"]).ToLower();
                    bussiness.Name = Convert.ToString(row["Name"]);
                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]);
                    bussiness.GRNumber = Convert.ToString(row["GRNumber"]);
                    bussiness.Date = Convert.ToString(row["issue Date"]);
                    bussiness.IsCencelled = Convert.ToBoolean(row["IsReturned"]);
                    if (bussiness.IsCencelled)
                        bussiness.Remarks = "Retruned";
                    else
                    bussiness.Remarks = "Borrowed";
                    bussiness.BookName = Convert.ToString(row["Bookcode"]);
                    bussiness.Title = Convert.ToString(row["Booktitle"]);
                    bussiness.Author = Convert.ToString(row["Author"]);
                    bussiness.DueDate = Convert.ToString(row["DueDate"]);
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
    public static void ViewFile()
    {
        try
        {
            OperationClass operation = new OperationClass();
            DataTable dtadmission = (DataTable)HttpContext.Current.Session["dt"];
            Library_BookstockRegister brs = new Library_BookstockRegister();
            brs.createhtml(dtadmission, "bookstockRegister", "Book Stock Register",0);

        }
        catch (Exception ex)
        {

            throw;
        }

    }

    public string MakeImageSrcData(string filename)
    {
        FileStream fs = new FileStream(filename, FileMode.Open, FileAccess.Read);
        byte[] filebytes = new byte[fs.Length];
        fs.Read(filebytes, 0, Convert.ToInt32(fs.Length));
        return "data:image/png;base64," +
          Convert.ToBase64String(filebytes, Base64FormattingOptions.None);
    }
    public void createhtml(System.Data.DataTable dt, string FileName, string HearderName, Int32 MinusColumn)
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
                sb.Append("<img style='width:95px;margin-top:0px;height:90px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/gks_logo10.jpg")) + "\"/></td>");
                OperationClass operation = new OperationClass();
                sb.Append("<Td align='left'>");
                sb.Append("<span style='font-size:11.0pt; font-family:algerian;'>&nbsp;&nbsp;&emsp;&emsp;NABAJYOTI CHARITABLE TRUST'S</span><br/>");
                //sb.Append("<span style='font-size:11.5pt; font-family:Book Antiqua;font-weight:Bold;'>KAMLA RAHEJA VIDYANIDHI INSTITUTE FOR</span><br/>");
                sb.Append("<span style='font-size:11.5pt; font-family:Book Antiqua;font-weight:Bold;'>ORISSA ENGINEERING COLLEGE</span>");
                //sb.Append("<Tr><Td align='center'>" + Convert.ToString(dt.Rows[0]["Address"]) + "</Td></Tr>");
                sb.Append("<tr><td align='left'><span style='font-size:11.0pt; font-family:Calibri;'>Nabajyoti Vihar, Nijigarh Kurki, Post Harirajpur, Jatni,<br/>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Bhubaneswar, Odisha 752050</span><br/>");
                sb.Append("<span style='font-size:11.0pt; font-family:Calibri;'>&emsp;&emsp;&emsp;&emsp;&emsp;TEL NO.: 06758 239 723</span></Td></Tr>");
                sb.Append("</Td></Tr></TABLE>");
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
                foreach (DataRow row in dt.Rows)
                {
                    //Write in new row 
                    sb.Append("<TR style='border:1px solid black;'>");
                    for (int i = 0; i <= columncount - 1; i++)
                    {
                        sb.Append("<Td style='border:1px solid black;'>");
                        sb.Append(row[i].ToString());
                        sb.Append("</Td>");
                    }
                    sb.Append("</TR>");
                }
            }
            sb.Append("</Table>");
            sb.Append("</font>");
            //context.Response.TransmitFile(Server.MapPath(".")+"\\Report_"+DateTime.Now+".xls");

            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/Admin/")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/Admin/"));

            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/Admin/") + "/" + FileName + ".html");
            if (ff1.Exists)
                ff1.Delete();
            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/Admin/") + FileName + ".html", false);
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