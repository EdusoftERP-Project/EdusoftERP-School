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
public partial class Reports_PendingReturnBookRegister : System.Web.UI.Page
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
    public static List<BusinessEntities> Getbookdetails(string startdate, string enddate, string student, string batchcode, string onlynew)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string condition = "", orderClause = "";
            DateTime datestart = new DateTime(); DataTable dtmain = new DataTable();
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
            if (student != "")
            {
                if (student.ToLower() != "yyy")
                {
                    condition = condition + " and  rtrim(ltrim(lower(a.student_code))) ='" + student.ToLower().Trim() + "'";
                }
                orderClause = "  order by a.batch_id asc";

            }
            if (batchcode != "")
            {
                if (batchcode.ToLower() != "yyy")
                {
                    condition = condition + " and a.batch_code in (select distinct BatchCode from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
                }
                orderClause = " order by convert(varchar,a.Admission_Date,103) asc";
            }
            if (onlynew.ToLower().Trim() == "y")
                condition = condition + " and  isreturned=0";
            else if(onlynew.ToLower().Trim() == "n")
                condition = condition + " and  isreturned=1";
            int ii = 0;
            string sqladmis = string.Format(@"select distinct entryno 'Entry No',isnull(a.Roll_Number,0) [Roll No],a.student_code as Code,roman_keyword+'/'+a.division 'STD',
Surname +' '+Name+' '+ Father_Name as 'Name',upper(a.Batch_Code) BatchCode,upper(a.GR_Number) GRNumber,a.Bookcode,Booktitle,Author,
convert(varchar(12),a.created_on,103) 'Issue Date',convert(varchar(12),a.Return_date,103) DueDate, isnull(isreturned,0) IsReturned
 from tblliabrarydetails a,tblbatchmaster b,tblbookmaster c,tblstudentmaster d,tblclassmaster e where a.student_code=d.student_code and 
a.acadmic_year = b.acadmic_year and a.division=e.division  and a.class_name=e.class_name and a.bookcode=c.bookcode and a.acadmic_year={0} {1} ",
Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, orderClause);
            DataTable dtadmission = operation.GetTable4Command(sqladmis);
            if (dtadmission.Rows.Count > 0)
            {
                //HttpContext.Current.Session["dt"] = dtadmission.DefaultView.ToTable(true, "Name", "STD", "Roll No", "Booktitle", "Author", "Issue Date", "DueDate", "IsReturned");
                dtmain.Columns.AddRange(new DataColumn[]
                                {
                                new DataColumn("Sr No"),         new DataColumn("Name"),
                                new DataColumn("[Roll No]"),   new DataColumn("Standard"),   //3    
                                new DataColumn("Book"),    new DataColumn("Author"),        
                                new DataColumn("Issue Date"),               //6     
                                new DataColumn("Due Date"),      new DataColumn("IsReturned"),  //8           
                                });
                DataView dvfilter = new DataView(dtadmission);
                DataTable dttr = new DataTable();
                DataTable dt = dvfilter.ToTable(true, "Roll No", "Name", "STD");
                foreach (DataRow rows in dt.Rows)
                {
                    ii++;
                    DataView dvstudentwise = new DataView();

                    dvstudentwise = new DataView(dtadmission, " [Roll No]='" + Convert.ToString(rows["Roll No"]) + "' and Name='" + Convert.ToString(rows["Name"]) + "' and STD='" + Convert.ToString(rows["STD"]) + "' ", "Booktitle", DataViewRowState.OriginalRows);
    
                    DataRow row = dtmain.NewRow();
                    
                    
                    foreach (DataRow rr in dvstudentwise.ToTable().Rows)
                    {
                        row[0] = Convert.ToString(ii); row[1] = rr["Name"];
                        row[2] = rr["Roll No"]; row[3] = rr["STD"];
                        row[4] = rr["Booktitle"]; row[5] = rr["Author"];
                        row[6] = rr["Issue Date"]; row[7] = rr["DueDate"];
                        if (Convert.ToString(rr["IsReturned"]) == "0")
                            row[8] = "Book Borrowed";
                        else
                            row[8] = "Book Returned";
                    }
                    dtmain.Rows.Add(row);
                }
            }
            if (dtadmission.Rows.Count > 0)
            {
                foreach (DataRow row in dtadmission.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.ReceiptNo = Convert.ToInt32(row["Entry No"]);
                    bussiness.RollNumber = Convert.ToInt32(row["Roll No"]);
                    bussiness.StudentCode = Convert.ToString(row["code"]).ToLower();
                    bussiness.Name = Convert.ToString(row["Name"]);
                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]);
                    bussiness.strClass = Convert.ToString(row["STD"]);
                    bussiness.BatchFor = Convert.ToString(row["STD"]);
                    bussiness.GRNumber = Convert.ToString(row["GRNumber"]);
                    bussiness.Date = Convert.ToString(row["issue Date"]);
                    bussiness.IsCencelled = Convert.ToBoolean(row["IsReturned"]);
                    if (bussiness.IsCencelled)
                        bussiness.Remarks = "Book Returned";
                    else
                        bussiness.Remarks = "Book Borrowed";
                    bussiness.BookName = Convert.ToString(row["Bookcode"]);
                    bussiness.Title = Convert.ToString(row["Booktitle"]);
                    bussiness.Author = Convert.ToString(row["Author"]);
                    bussiness.DueDate = Convert.ToString(row["DueDate"]);
                    ilist.Add(bussiness);
                }
                HttpContext.Current.Session["dt"] = dtmain;
            }
        }
        catch (Exception a)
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
                    string.Format(@"select distinct entryno 'Entry No',isnull(a.Roll_Number,0) RN,a.student_code as Code,
Surname +' '+Name+' '+ Father_Name as 'Name',upper(BatchCode) BatchCode,upper(a.GR_Number) GRNumber,a.Bookcode,Booktitle,Author,convert(varchar(12),a.created_on,103) 'Issue Date',convert(varchar(12),a.Return_date,103) DueDate, isnull(isreturned,0) IsReturned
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
                    string.Format(@"select distinct entryno 'Entry No',isnull(a.Roll_Number,0) RN,a.student_code as Code,
Surname +' '+Name+' '+ Father_Name as 'Name',upper(BatchCode) BatchCode,upper(a.GR_Number) GRNumber,a.Bookcode,Booktitle,Author,convert(varchar(12),a.created_on,103) 'Issue Date',convert(varchar(12),a.Return_date,103) DueDate, isnull(isreturned,0) IsReturned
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
            operation.createhtml(dtadmission, "LibraryManagementRegister", "Library Management Register", 0);
        }
        catch (Exception)
        {
            throw;
        }
    }

    [WebMethod]
    public static List<BusinessEntities> GetbookdetailsOnEnter(string startdate, string enddate, string student, string batchcode, string onlynew)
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
            DataTable dtadmission = operation.GetTable4Command(
                    string.Format(@"select distinct count(*) borrowed,isnull(quanity,0) quantity
                             from tblliabrarydetails a,tblbatchmaster b,tblbookmaster c,tblstudentmaster d 
                             where a.student_code=d.student_code and b.batch_for=a.class_name and
                             a.bookcode=c.bookcode and a.acadmic_year={0} and isnull(isreturned,0)=0 {1}
                             group by quanity  ", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, orderClause));
            if (dtadmission.Rows.Count > 0)
            {
                foreach (DataRow row in dtadmission.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.RollNumber = Convert.ToInt32(row["borrowed"]);
                    bussiness.RollNumber1 = Convert.ToInt32(row["quantity"]);
                        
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


}