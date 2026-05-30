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

public partial class Library_BookDetailsBranchWise : System.Web.UI.Page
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
    public static List<BusinessEntities> Getbookdetails(string startdate, string enddate, string student, string batchcode, string onlynew, string RadioButton, string Department)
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
                orderClause = " order by aconvert(varchar,a.created_on,103) asc";
            }
            if (startdate != "" && enddate != "")
            {

                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");


                dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                enddate = dateend.ToString("MM/dd/yyyy");

                condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.created_on,101),'" + enddate + "')>=0";
                orderClause = " order by aconvert(varchar,a.created_on,103) asc";
            }
            if (RadioButton == "3")
            {

                if (onlynew == "1")
                {
                    condition = condition + " and a.Active=1";

                }
                else if (onlynew == "2")
                {
                    condition = condition + " and a.Active=0";

                }

                if (student != "")
                {
                    if (student.ToLower() != "yyy")
                    {
                        condition = condition + " and  rtrim(ltrim(lower(a.studentcode))) ='" + student.ToLower().Trim() + "'";
                    }
                    orderClause = "  order by a.batch_id asc";

                }
                if (batchcode != "")
                {
                    if (batchcode.ToLower() != "yyy")
                    {
                        condition = condition + " and d.batch_ID in (select Batch_ID from tblbatchmaster_new where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
                    }
                    orderClause = " order by convert(varchar,d.Admission_Date,103) asc";
                }

                DataTable dtadmission = operation.GetTable4Command(
                        string.Format(@"Select d.Applicant_type 'Student Code',d.Name+' '+d.SurName 'Student Name',b.BatchCode 'Batch Code',a.id 'Entry NO',c.BookTitle,c.Author,Upper(a.AccessionNo) 'Book Code',
Convert(varchar(10),Issuedate,103)Issuedate,Convert(varchar(10), DueDate,103) DueDate,
case when a.active='1' then 'Borrowed' when a.active='0' then 'Returned' end Status
from tbladmissionfeemaster d,tblbatchmaster_new b,tblbookmaster c,tbl_Libraryentry a
where d.Batch_ID=b.Batch_ID	and a.AccessionNo=c.BookCode  and d.applicant_type=a.StudentCode {1} ", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, orderClause));

                if (dtadmission.Rows.Count > 0)
                {
                    //save datatable for download
                    //For Student
                    HttpContext.Current.Session["dt"] = dtadmission;
                    foreach (DataRow row in dtadmission.Rows)
                    {
                        BusinessEntities bussiness = new BusinessEntities();
                        bussiness.StudentCode = Convert.ToString(row["Student Code"]).ToLower();
                        bussiness.Name = Convert.ToString(row["Student Name"]);
                        bussiness.BatchCode = Convert.ToString(row["Batch Code"]);
                        bussiness.ReceiptNo = Convert.ToInt32(row["Entry NO"]);
                        bussiness.Title = Convert.ToString(row["BookTitle"]);
                        bussiness.Date = Convert.ToString(row["Author"]);
                        bussiness.BookName = Convert.ToString(row["Book Code"]);
                        bussiness.Datenew = Convert.ToString(row["Issuedate"]);
                        bussiness.DueDate = Convert.ToString(row["DueDate"]);
                        bussiness.CreditPoint = Convert.ToString(row["Status"]);

                        ilist.Add(bussiness);
                    }
                }
            }
            else
            {
                if (onlynew == "1")
                {
                    condition = condition + " and a.Active=1";

                }
                else if (onlynew == "2")
                {
                    condition = condition + " and a.Active=0";

                }
                if (student != "")
                {
                    if (student.ToLower() != "yyy")
                    {
                        condition = condition + "and  rtrim(ltrim(lower(a.StaffID))) ='" + student.ToLower().Trim() + "'";
                    }
                    // orderClause = "  order by a.batch_id asc";

                }
                if (Department.ToLower() != "yyy")
                {
                    condition = condition += " and c.Department='" + Department + "'";
                }


                DataTable dtadmission = operation.GetTable4Command(
                    string.Format(@"Select a.StaffId 'Staff ID',c.Name 'Staff Name',c.Department,b.BookCode 'Book Code',b.BookTitle 'Book Title',b.Author,a.ID EntryNo, 
Convert(varchar(10),Issuedate,103) 'Issue Date',Convert(varchar(20),Duedate,103) 'Due Date',case when active=1 then 'BORROWED' when active=0 then 'Returned' end 'Book Status'
from tbl_Libraryentry a, tblBookmaster b,	tbl_HRInterviewmaster  c
where c.id=a.StaffID and a.AccessionNO=b.BookCode {1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, orderClause));
                if (dtadmission.Rows.Count > 0)
                {
                    //save datatable for download
                    //Staff
                    HttpContext.Current.Session["dt"] = dtadmission;
                    foreach (DataRow row in dtadmission.Rows)
                    {
                        BusinessEntities bussiness = new BusinessEntities();

                        bussiness.StudentCode = Convert.ToString(row["Staff ID"]).ToLower();
                        bussiness.Name = Convert.ToString(row["Staff Name"]);
                        bussiness.Departure_AMPM = Convert.ToString(row["Department"]);
                        bussiness.BatchCode = Convert.ToString(row["Book Code"]);
                        bussiness.BookName = Convert.ToString(row["Book Title"]);
                        bussiness.Author = Convert.ToString(row["Author"]);
                        bussiness.ReceiptNo = Convert.ToInt32(row["EntryNo"]);
                        bussiness.Date = Convert.ToString(row["Issue Date"]);
                        bussiness.DueDate = Convert.ToString(row["Due Date"]);
                        bussiness.FatherMail = Convert.ToString(row["Book Status"]);

                        ilist.Add(bussiness);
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
    
    [WebMethod]
    public static List<BusinessEntities> GetbookdetailsOnBatchEnter(string batchcode, string onlynew)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string condition = "", orderClause = "";
           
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
    public static List<string> BAtchAutoComple(string BatchCode)
    {
        List<string> ilist = new List<string>();
        OperationClass operation = new OperationClass();
        string sql = string.Format(@"select  BatchCode from tblbatchmaster_new", BatchCode);
        DataTable dt = operation.GetTable4Command(sql);

        foreach (DataRow row in dt.Rows)
        {
            ilist.Add(row["BatchCode"].ToString());
        }

        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetbookCategory()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select categoryname from tblbooktypemaster ");

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.Category = Convert.ToString(rows["categoryname"]);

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
    public static List<BusinessEntities> GetBooktype()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select booktype from tblbooktypemaster r ");

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.Category = Convert.ToString(rows["booktype"]);
                    //bussiness.ID = Convert.ToInt32(rows["BookRackID"]);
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
    public static List<BusinessEntities> GetBookDetails()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select BookTitle from tblbookmaster  ");

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.Category = Convert.ToString(rows["BookTitle"]);
                    //bussiness.ID = Convert.ToInt32(rows["BookRackID"]);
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
    public static List<BusinessEntities> GetAuthorDetails()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select Author from tblbookmaster ");

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.Category = Convert.ToString(rows["Author"]);
                    //bussiness.ID = Convert.ToInt32(rows["BookRackID"]);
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
    public static List<BusinessEntities> InsetMethod(string BatchCode, string BookCategory, string Booktype, string BookTitle, string AuthorName, string RadioButton)
    {
        string selectStatement = "";
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();

        string condition = "";
        if (BatchCode.ToUpper() != "yyy")
        {
            condition += "where BookCode='" + BatchCode + "'";
        }
        else if (BookCategory.ToUpper() != "yyy")
        {
            condition += "and Book_Category='" + BookCategory + "'";
        }
        else if (Booktype.ToUpper() != "yyy")
        {
            condition += "and booktype ='" + Booktype + "'";
        }
        else if (BookTitle.ToUpper() != "yyy")
        {
            condition += "and BookTitle='" + BookTitle + "'";
        }
        else if (AuthorName.ToUpper() != "yyy")
        {
            condition += "and Author='" + AuthorName + "'";
        }




        selectStatement = string.Format(@"select distinct b.BatchCode,a.BookCode,a.BookTitle,a.Author,a.status,c.booktype,c.categoryname,d.Publication_Name,a.Total_Price,a.Edition,a.bill_no,a.ISBN from 
tblbatchmaster_new b,tblbookmaster a,tblbooktypemaster c,tblPublicationmaster d 
where a.Book_Category=c.Category_id and a.publication= d.BookPublicationID  
  ", condition);

        DataTable dt = operation.GetTable4Command(selectStatement);

        if (dt.Rows.Count > 0)
        {
            foreach (DataRow row in dt.Rows)
            {
                BusinessEntities bussiness = new BusinessEntities();
                bussiness.Access = Convert.ToString(row["BatchCode No"]);
                bussiness.Code = Convert.ToString(row["BookCode"]);
                bussiness.Category = Convert.ToString(row["BookTitle"]);
                bussiness.BookName = Convert.ToString(row["Author"]).ToUpper();
                bussiness.Title = Convert.ToString(row["status"]);
                bussiness.BranchName = Convert.ToString(row["booktype"]);
                bussiness.Status = Convert.ToString(row["categoryname"]);
                bussiness.Rate = Convert.ToString(row["Publication_Name"]);
                bussiness.Present = Convert.ToString(row["Total_Price"]);
                bussiness.GovtNumber = Convert.ToString(row["Edition No"]);
                bussiness.FormNumber = Convert.ToString(row["bill_no"]);
                bussiness.ISBN = Convert.ToString(row["ISBN"]);

            }
        }
        createhtml(dt, "BookStatusReport", " Book Status Report", 0);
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

    public static void createhtml(System.Data.DataTable dt, string FileName, string HearderName, Int32 MinusColumn)
    {
        try
        {
            string date = (string)HttpContext.Current.Session["date"];
            StringBuilder sb = new StringBuilder();


            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:10.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");

            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR style='border:1px solid black;'>");

            Int32 columncount = dt.Columns.Count - MinusColumn;
            if (dt.Rows.Count <= 65536)
            {
                sb.Append("<TD style='border:1px solid black;' colspan='" + columncount + "'>");
                sb.Append("<header valign='top'>");
                sb.Append("<Table border='0' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; width:100%; background:white;'>");
                sb.Append("<Tr><Td align='right' style='margin-top:0px; width:200px;' rowspan='3' colspan='3'>");
                sb.Append("<img style='width:95px;margin-top:0px;height:90px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/logo.png")) + "\"/></td>");
                OperationClass operation = new OperationClass();
                sb.Append("<Td align='left'>");
                sb.Append("<span style='font-size:11.5pt; font-family:Book Antiqua;font-weight:Bold;'>ORISSA ENGINEERING COLLEGE</span>");
                sb.Append("<tr><td align='left'><span style='font-size:11.0pt; font-family:Calibri;'>Nabajyoti Vihar, Nijigarh Kurki, Post Harirajpur, Jatni,<br/>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Bhubaneswar, Odisha 752050</span><br/>");
                sb.Append("<span style='font-size:11.0pt; font-family:Calibri;'>&emsp;&emsp;&emsp;&emsp;&emsp;TEL NO.: 06758 239 723</span></Td></Tr>");
                sb.Append("</table>");
                sb.Append("</header>");

                Hashtable htEmpInformaiton = (Hashtable)HttpContext.Current.Session["BatchFor"];
                if (HttpContext.Current.Session["BatchFor"] != null)
                {

                    sb.Append("<tr style='border:1px solid black'><td colspan='26'style='border-right:0px;'>"); sb.Append("<div align='left' style='width:4  0%;'><font size='3px'><b>" + htEmpInformaiton["BatchFor"].ToString() + "</b><b> Div:" + htEmpInformaiton["div"].ToString() + "</b> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<b>" + htEmpInformaiton["MONTH"].ToString() + "</b></font></div>");

                }
                sb.Append("<tr><td style='text-align:center; font-size:11.5pt; font-family:Book Antiqua;font-weight:Bold;' colspan=" + columncount + ">" + HearderName + "</td></tr>");
                sb.Append("<tr style='border:1px solid black;'>");

                for (Int32 z = 0; z < columncount; z++)
                {

                    sb.Append("<Td style='border:1px solid black;'>");

                    sb.Append("<B>");
                    sb.Append(dt.Columns[z].ColumnName);
                    sb.Append("</B>");
                    sb.Append("</Td>");
                }
                sb.Append("</TR>");

                foreach (DataRow row in dt.Rows)
                {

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
