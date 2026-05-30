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
public partial class Reports_BookstockRegister : System.Web.UI.Page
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

    }

    [WebMethod]
    public static List<BusinessEntities> Getbookdetails( string author, string bookcode, string publication)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string condition = "", orderClause = "";
            DateTime datestart = new DateTime();
            DateTime dateend = new DateTime();
            //if (startdate != "" && enddate == "")
            //{

            //    datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            //    startdate = datestart.ToString("MM/dd/yyyy");

            //    condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')=0";
            //    orderClause = " order by aconvert(varchar,a.created_on,103) asc";
            //}
            //if (startdate != "" && enddate != "")
            //{

            //    datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            //    startdate = datestart.ToString("MM/dd/yyyy");
            //    dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            //    enddate = dateend.ToString("MM/dd/yyyy");
            //    condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.created_on,101),'" + enddate + "')>=0";
            //    orderClause = " order by aconvert(varchar,a.created_on,103) asc";
            //}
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
                    condition = condition + " and rtrim(ltrim(lower(a.BookCode)))='" + bookcode.ToLower().Trim() + "'";
                }
            }
            if (publication != "" && publication.ToLower().Trim() != "yyy")
            {
                condition = condition + " and  ltrim(rtrim(lower(Publication)))='"+publication.ToLower().Trim()+"'";
            }

            string sqlstock = (string.Format(@"select BookCode,(BookTitle )as 'Book Name',Author,Publish_Year Year,b.category_name as Category,upper(Publication)Publication,Quanity,(a.Quanity-a.issued_Quantity)as'Available Stock',
            Issued_Quantity 'Issued',RackNumber,convert(varchar(12), dateofarrived,103) Date from tblbookmaster a,tblbookcategorymaster b 
            where a.category_id=b.BookCategoryID {1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, orderClause));
           
            DataTable dtadmission = operation.GetTable4Command(sqlstock);
            if (dtadmission.Rows.Count > 0)
            {
                //save datatable for download
                HttpContext.Current.Session["dt"] = dtadmission.DefaultView.ToTable(true, "Book Name", "Category", "Author", "Available Stock","RackNumber");
                foreach (DataRow row in dtadmission.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.Date = Convert.ToString(row["Date"]);                  
                    bussiness.BookName = Convert.ToString(row["Bookcode"]);
                    bussiness.Title = Convert.ToString(row["Book Name"]);
                    bussiness.Author = Convert.ToString(row["Author"]);
                    bussiness.Date = Convert.ToString(row["Date"]);
                    bussiness.Publication = Convert.ToString(row["Publication"]).ToUpper();
                    bussiness.PublishYear = Convert.ToString(row["Year"]);
                    bussiness.Quantity = Convert.ToString(row["Available Stock"]);
                    bussiness.Remark2 = Convert.ToString(row["Issued"]);
                    bussiness.Remark1 = Convert.ToString(row["RackNumber"]);
                    bussiness.Name1 = Convert.ToString(row["Category"]);
                    ilist.Add(bussiness);
                }
            }

        }
        catch (Exception)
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
                    condition = condition + " and a.batch_ID in (select Batch_ID from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))like '" + batchcode.ToLower().Trim() + "%' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
                }
                orderClause = " order by convert(varchar,a.created_on,103),BatchCode asc";
            }
            if (onlynew != "" && onlynew.ToLower().Trim() == "y")
            {
                condition = condition + " and  isreturned=0";
                orderClause = "  order by a.batch_id asc";
            }

            DataTable dtadmission = operation.GetTable4Command(
                    string.Format(@"select distinct entryno 'Entry No',isnull(a.Roll_Number,0) RN,a.student_code as Code,Surname +' '+Name+' '+ Father_Name as 'Name',upper(BatchCode) BatchCode,upper(a.GR_Number) GRNumber,a.Bookcode,Booktitle,Author,convert(varchar(12),a.created_on,103) 'Issue Date',convert(varchar(12),a.Return_date,103) DueDate, isnull(isreturned,0) IsReturned
 from tblliabrarydetails a,tblbatchmaster b,tblbookmaster c,tblstudentmaster d where a.student_code=d.student_code and a.batch_id = b.batch_id and a.bookcode=c.bookcode and a.acadmic_year={0} {1} ", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, orderClause));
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
        catch (Exception)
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
                    string.Format(@"select distinct entryno 'Entry No',isnull(a.Roll_Number,0) RN,a.student_code as Code,Surname +' '+Name+' '+ Father_Name as 'Name',upper(BatchCode) BatchCode,upper(a.GR_Number) GRNumber,a.Bookcode,Booktitle,Author,convert(varchar(12),a.created_on,103) 'Issue Date',convert(varchar(12),a.Return_date,103) DueDate, isnull(isreturned,0) IsReturned
 from tblliabrarydetails a,tblbatchmaster b,tblbookmaster c,tblstudentmaster d where a.student_code=d.student_code and a.batch_id = b.batch_id and a.bookcode=c.bookcode and a.acadmic_year={0} {1} ", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, orderClause));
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
        catch (Exception)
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
            operation.createhtml1(dtadmission, "bookstockRegister", "Book Stock Register",0);

        }
        catch (Exception)
        {

            throw;
        }

    }

}