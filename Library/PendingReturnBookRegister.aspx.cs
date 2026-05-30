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
        if (Session["UserName"] == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }
    }


    //ddl for Department

    [WebMethod]
    public static string GetPostList()
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        System.Data.DataTable dt = new System.Data.DataTable();

        string qry = string.Format(@"SELECT distinct  Department FROM tbl_HRInterviewmasternew ORDER BY Department;");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }

    #region Commented NK
    //For All Book Radio Button
//    [WebMethod]
//    public static List<BusinessEntities> Getbookdetails(string startdate, string enddate, string student, string batchcode, string onlynew,string RadioButton,string Department)
//    {
//        OperationClass operation = new OperationClass();
//        List<BusinessEntities> ilist = new List<BusinessEntities>();
//        try
//        {
//            string condition = "", orderClause = "";
//            DateTime datestart = new DateTime();
//            DateTime dateend = new DateTime();

//            if (startdate != "" && enddate != "")
//            {

//                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
//                startdate = datestart.ToString("MM/dd/yyyy");


//                dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
//                enddate = dateend.ToString("MM/dd/yyyy");

//                condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.created_on,101),'" + enddate + "')>=0";
//                orderClause = " order by aconvert(varchar,a.created_on,103) asc";
//            }
//            if (RadioButton == "3")
//            {

//                if (onlynew =="1")
//                {
//                    condition = condition + " and a.Active=1";

//                }
//                else if (onlynew == "2")
//                {
//                    condition = condition + " and a.Active=0";

//                }

//                if (student != "")
//                {
//                    if (student.ToLower() != "yyy")
//                    {
//                        condition = condition + " and  rtrim(ltrim(lower(a.studentcode))) ='" + student.ToLower().Trim() + "'";
//                    }
//                    orderClause = "  order by a.batch_id asc";

//                }
//                if (batchcode != "")
//                {
//                    if (batchcode.ToLower() != "yyy")
//                    {
//                        condition = condition + " and d.batch_ID in (select Batch_ID from tblbatchmaster_new where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
//                    }
//                    orderClause = " order by convert(varchar,d.Admission_Date,103) asc";
//                }

//                DataTable dtadmission = operation.GetTable4Command(
//                        string.Format(@"Select d.Applicant_type 'Student Code',d.Name+' '+d.SurName 'Student Name',b.BatchCode 'Batch Code',a.id 'Entry NO',c.BookTitle,c.Author,Upper(a.AccessionNo) 'Book Code',
//Convert(varchar(10),Issuedate,103)Issuedate,Convert(varchar(10), DueDate,103) DueDate,
//case when a.active='1' then 'Borrowed' when a.active='0' then 'Returned' end Status
//from tbladmissionfeemaster d,tblbatchmaster_new b,tblbookmaster c,tbl_Libraryentry a
//where d.Batch_ID=b.Batch_ID	and a.AccessionNo=c.BookCode  and d.applicant_type=a.StudentCode {1} ", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, orderClause));
                
//                if (dtadmission.Rows.Count > 0)
//                {
//                    //save datatable for download
//                    //For Student
//                    HttpContext.Current.Session["dt"] = dtadmission;
//                    foreach (DataRow row in dtadmission.Rows)
//                    {
//                        BusinessEntities bussiness = new BusinessEntities();
//                        bussiness.StudentCode = Convert.ToString(row["Student Code"]).ToLower();
//                        bussiness.Name = Convert.ToString(row["Student Name"]);
//                        bussiness.BatchCode = Convert.ToString(row["Batch Code"]);
//                        bussiness.ReceiptNo = Convert.ToInt32(row["Entry NO"]);
//                        bussiness.Title = Convert.ToString(row["BookTitle"]);
//                        bussiness.Date = Convert.ToString(row["Author"]);
//                        bussiness.BookName = Convert.ToString(row["Book Code"]);
//                        bussiness.Datenew = Convert.ToString(row["Issuedate"]);
//                        bussiness.DueDate = Convert.ToString(row["DueDate"]);
//                        bussiness.CreditPoint = Convert.ToString(row["Status"]);

//                        ilist.Add(bussiness);
//                    }
//                }
//            }
//            else
//            {
//                if (onlynew=="1")
//                {
//                    condition = condition + " and a.Active=1";

//                }
//                else if (onlynew=="2")
//                {
//                    condition = condition + " and a.Active=0";

//                }
//                if (student != "")
//                {
//                    if (student.ToLower() != "yyy")
//                    {
//                        condition = condition + "and  rtrim(ltrim(lower(a.StaffID))) ='" + student.ToLower().Trim() + "'";
//                    }
//                   // orderClause = "  order by a.batch_id asc";

//                }
//                if (Department.ToLower() != "yyy")
//                {
//                    condition = condition += " and c.Department='" + Department + "'";
//                }


//                DataTable dtadmission = operation.GetTable4Command(
//                    string.Format(@"Select a.StaffId 'Staff ID',c.Name 'Staff Name',c.Department,b.BookCode 'Book Code',b.BookTitle 'Book Title',b.Author,a.ID EntryNo, 
//Convert(varchar(10),Issuedate,103) 'Issue Date',Convert(varchar(20),Duedate,103) 'Due Date',case when active=1 then 'BORROWED' when active=0 then 'Returned' end 'Book Status'
//from tbl_Libraryentry a, tblBookmaster b,	tbl_HRInterviewmasternew  c
//where c.id=a.StaffID and a.AccessionNO=b.BookCode {1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, orderClause));
//                if (dtadmission.Rows.Count > 0)
//                {
//                    //save datatable for download
//                    //Staff
//                    HttpContext.Current.Session["dt"] = dtadmission;
//                    foreach (DataRow row in dtadmission.Rows)
//                    {
//                        BusinessEntities bussiness = new BusinessEntities();

//                        bussiness.StudentCode = Convert.ToString(row["Staff ID"]).ToLower();
//                        bussiness.Name = Convert.ToString(row["Staff Name"]);
//                        bussiness.Departure_AMPM = Convert.ToString(row["Department"]);
//                        bussiness.BatchCode = Convert.ToString(row["Book Code"]);
//                        bussiness.BookName = Convert.ToString(row["Book Title"]);
//                        bussiness.Author = Convert.ToString(row["Author"]);
//                        bussiness.ReceiptNo = Convert.ToInt32(row["EntryNo"]);
//                        bussiness.Date = Convert.ToString(row["Issue Date"]);
//                        bussiness.DueDate = Convert.ToString(row["Due Date"]);
//                        bussiness.FatherMail = Convert.ToString(row["Book Status"]);

//                        ilist.Add(bussiness);
//                    }
//                }
//            }
          

//        }
//        catch (Exception ex)
//        {
//            return null;
//        }
//        return ilist;
    //    }

    #endregion Commented NK



    #region COde NK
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
                    //condition = condition + " and c.BookCode in (Select distinct AccessionNO  from tbl_Libraryentry where active=1) ";
                    condition = "and a.active='1' ";
                }
                if (onlynew == "2")
                {
                    condition = condition + " and c.BookCode not in (Select distinct AccessionNO  from tbl_Libraryentry where active=1) ";
                }

                if (student != "" && student.ToLower() != "yyy")
                {
                    condition = condition + " and  rtrim(ltrim(lower(a.studentcode))) ='" + student.ToLower().Trim() + "'";
                }
                if (batchcode != "" && batchcode.ToLower() != "yyy")
                {
                    condition = condition + " and d.batch_ID in (select Batch_ID from tblbatchmaster_new where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
                }

                DataTable dtadmission = operation.GetTable4Command(
                        string.Format(@"Select d.Applicant_type 'Student Code',d.Name+' '+d.SurName 'Student Name',b.BatchCode 'Batch Code',a.id 'Entry NO',c.BookTitle,c.Author,Upper(a.AccessionNo) 'Book Code',
Convert(varchar(10),Issuedate,103)Issuedate,case when a.active='0' then '- -' else Convert(varchar(10), DueDate,103) end DueDate,
case when a.active='1' then 'Borrowed' when a.active='0' then 'Returned' end Status
from tbladmissionfeemaster d,tblbatchmaster b,tblbookmaster c,tbl_Libraryentry a
where d.Batch_Code=b.BatchCode and d.Class_Name=b.Batch_for and d.Acadmic_Year=b.Acadmic_Year and a.AccessionNo=c.BookCode  and d.applicant_type=a.StudentCode {1} ", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, orderClause));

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
                    condition = condition + " and b.BookCode not in (Select distinct AccessionNO  from tbl_Libraryentry where active=1) ";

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
Convert(varchar(10),Issuedate,103) 'Issue Date',case when a.active='0' then '- -' else Convert(varchar(10), DueDate,103) end 'Due Date',
case when active=1 then 'BORROWED' when active=0 then 'Returned' end 'Book Status'
from tbl_Libraryentry a, tblBookmaster b,	tbl_HRInterviewmasternew  c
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

    #endregion COde NK

    [WebMethod]
    public static List<string> Getstudentforreceiptdetails(Int32 isCondition, string surname)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = "";
            if (isCondition == 1)
            {
                selectstatment = string.Format(@"select distinct Receipt_no, SurName,Name,Father_Name,batchCode,a.batch_id from tbladmissionfeemaster a,tblbatchmaster_new c where a.batch_id=c.batch_id and a.acadmic_year={0} and (lower(surname) like '{1}%') and isnull(iscancelled,0)=0 order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            else if (isCondition == 2)
            {
                selectstatment = string.Format(@"select distinct Receipt_no, SurName,Name,Father_Name,batchCode,a.batch_id from tblfeemaster a,tblstudentmaster b,tblbatchmaster_new c where a.applicant_no=b.student_code and a.batch_id=c.batch_id and a.acadmic_year={0} and (lower(surname) like '{1}%') and fee_type=2 order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            else if (isCondition == 3)
            {
                selectstatment = string.Format(@"select distinct Receipt_no, SurName,Name,Father_Name,batchCode,a.batch_id from tblfeemaster a,tblstudentmaster b,tblbatchmaster_new c where a.applicant_no=b.student_code and a.batch_id=c.batch_id and a.acadmic_year={0} and (lower(surname) like '{1}%') and fee_type=3 order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            else if (isCondition == 4)
            {
                selectstatment = string.Format(@"select distinct Receipt_no, SurName,Name,Father_Name,batchCode,a.batch_id from tblfeemaster a,tblstudentmaster b,tblbatchmaster_new c where a.applicant_no=b.student_code and a.batch_id=c.batch_id and a.acadmic_year={0} and (lower(surname) like '{1}%') and fee_type=4 order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            else if (isCondition == 5)
            {
                selectstatment = string.Format(@"select distinct Receipt_no, SurName,Name,Father_Name,batchCode,a.batch_id from tblfeemaster a,tblstudentmaster b,tblbatchmaster_new c where a.applicant_no=b.student_code and a.batch_id=c.batch_id and a.acadmic_year={0} and (lower(surname) like '{1}%') and fee_type=5 order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            else if (isCondition == 6)
            {
                selectstatment = string.Format(@"select distinct Receipt_no, SurName,Name,Father_Name,batchCode,a.batch_id from tblfeemaster a,tblstudentmaster b,tblbatchmaster_new c where a.applicant_no=b.student_code and a.batch_id=c.batch_id and a.acadmic_year={0} and (lower(surname) like '{1}%') and fee_type=6 order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            else if (isCondition == 7)
            {
                selectstatment = string.Format(@"select distinct Receipt_no, SurName,Name,Father_Name,batchCode,a.batch_id from tblfeemaster a,tblstudentmaster b,tblbatchmaster_new c where a.applicant_no=b.student_code and a.batch_id=c.batch_id and a.acadmic_year={0} and (lower(surname) like '{1}%') and fee_type=7 order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            else if (isCondition == 8)
            {
                selectstatment = string.Format(@"select distinct Receipt_no, SurName,Name,Father_Name,batchCode,a.batch_id from tbladmissionfeemaster a,tblbatchmaster_new c where a.batch_id=c.batch_id and a.acadmic_year={0} and (lower(surname) like '{1}%') and isnull(iscancelled,0)=1 order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            else if (isCondition == 9)
            {
                selectstatment = string.Format(@"select distinct Receipt_no, SurName,Name,Father_Name,batchCode,a.batch_id from tbladmissionfeemaster a,tblbatchmaster_new c where a.batch_id=c.batch_id and a.acadmic_year={0} and (lower(surname) like '{1}%') and isnull(IsTransfer,0)=0 order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            else if (isCondition == 10)
            {
                selectstatment = string.Format(@"select distinct Receipt_no, SurName,Name,Father_Name,batchCode,a.batch_id from tbladmissionfeemaster a,tblbatchmaster_new c where a.batch_id=c.batch_id and a.acadmic_year={0} and (lower(surname) like '{1}%') and isnull(IsTransfer,0)=1 order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            else if (isCondition == 11)
            {
                selectstatment = string.Format(@"select distinct entryno Receipt_no, SurName,Name,Father_Name,batchCode,a.batch_id from tblliabrarydetails a,tblstudentmaster b,tblbatchmaster_new c where a.student_code=b.student_code and a.batch_id=c.batch_id and a.acadmic_year={0} and (lower(surname) like '{1}%')  order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            else if (isCondition == 12)
            {
                selectstatment = string.Format(@"select distinct Receipt_no, SurName,Name,Father_Name,batchCode,a.batch_id,d.location,d.project_name,d.amount from tblfeemaster a,tblstudentmaster b,tblbatchmaster_new c,tblindvisitMaster d where a.applicant_no=b.student_code and a.batch_id=c.batch_id and a.particulars=d.project_name and a.acadmic_year={0} and (lower(surname) like '{1}%') and fee_type=12 order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    if (isCondition == 12)
                        ilist.Add(Convert.ToString(rows["Receipt_no"]) + "  |  " + Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["batchCode"]).ToUpper() + "  |  " + Convert.ToString(rows["batch_id"]).ToUpper() + "  |  " + Convert.ToString(rows["project_name"]).ToUpper() + "  |  " + Convert.ToString(rows["location"]).ToUpper() + "  |  " + Convert.ToString(rows["amount"]));
                    else
                        ilist.Add(Convert.ToString(rows["Receipt_no"]) + "  |  " + Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["batchCode"]).ToUpper() + "  |  " + Convert.ToString(rows["batch_id"]).ToUpper());
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }
    [WebMethod]
    public static List<string> GetStudentCode_Newwithstudencode(Int32 isCondition, string surname,Int32 RadioButton)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = "";
            if (isCondition == 10 && RadioButton==3)
            {
                selectstatment = string.Format(@"select distinct a.Student_Code, SurName,Name,Father_Name,Gr_Number,batchCode,a.batch_id,Batch_for,a.roll_number
 from tblliabrarydetails a,tblstudentmaster b,tblbatchmaster_new c where a.student_code=b.student_code and 
 a.batch_id=c.batch_id and a.acadmic_year={0} and (lower(a.Student_Code) like '{1}%') order by batchCode asc", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            else
            {
                selectstatment = string.Format(@"select b.Staff_ID,a.Name,a.Post,a.ContactNo,a.Address FROM tbl_HRInterviewmasternew a,tbl_HRStaff b where a.Id=b.Id and  b.Staff_ID like '%{0}%'", surname);
            }
            if (RadioButton == 3)
            {
                DataTable dt = opration.GetTable4Command(selectstatment);
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow rows in dt.Rows)
                    {
                        ilist.Add(Convert.ToString(rows["SurName"]).ToUpper() + "  |  "
                            + Convert.ToString(rows["Name"]).ToUpper() + "  |  "
                            + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  "
                            + Convert.ToString(rows["batchCode"]).ToUpper() + "  |  "
                            + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  "
                            + Convert.ToString(rows["Batch_for"]).ToUpper() + "  |  "
                            + Convert.ToString(rows["Roll_number"]).ToUpper() + "  |  "
                            + Convert.ToString(rows["batch_id"]).ToUpper() + "  |  "
                            + Convert.ToString(rows["Student_Code"]));
                    }
                }
            }
            else
            {
                DataTable dt = opration.GetTable4Command(selectstatment);
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow rows in dt.Rows)
                    {
                        ilist.Add(
                            Convert.ToString(rows["Staff_ID"]) + "  |  " +
                            Convert.ToString(rows["Name"]).ToUpper() + "  |  " +
                            Convert.ToString(rows["ContactNo"]).ToUpper() + "  |  " +
                            Convert.ToString(rows["Post"]).ToUpper() + "  |  " +
                            Convert.ToString(rows["Address"]).ToUpper());
                    }
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }


    [WebMethod]
    public static List<string> GetBatchcode(string batchcode)
    {
        List<string> ilist = new List<string>();
        OperationClass operation = new OperationClass();


        string selectstatement = string.Format(@"SELECT distinct UPPER(a.BatchCode) BatchCode,UPPER(Batch_for) Batch_for,class,upper(Divison) Divison,
isnull(Current_Strength,0) Current_Strength,Max_student_Class,batch_Id,a.Acadmic_Year 
from tblbatchmaster_new a,tbl_AdditionalFee b where a.BatchCode like '1%' and class in (1,2,3,4,5) 
and a.Acadmic_year={1}", batchcode, HttpContext.Current.Session["Year"]);

        System.Data.DataTable dt = operation.GetTable4Command(selectstatement);

        if (dt.Rows.Count > 0)
        {
            foreach (DataRow rows in dt.Rows)
            {
                ilist.Add(
                        Convert.ToString(rows["BatchCode"]) + " | " +
                        Convert.ToString(rows["Batch_For"]) + " | " +
                        Convert.ToString(rows["batch_id"]) + " | " +
                        Convert.ToString(rows["class"]) + " | " +
                        Convert.ToString(rows["divison"]).ToUpper() + " | " +
                        Convert.ToString(rows["acadmic_year"]).ToUpper());
            }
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

                    string sqlsmsquery = string.Format(@"select isnull(Self_Moblie_Number,'0') 'Self_Moblie_Number',isnull(Father_Mobile_number,'0') 'Father_Mobile_number',isnull(Mother_Mobile_Number,'0') 'Mother_Mobile_Number',Student_Email,Father_Email,Mother_Email
                                            from tblstudentmaster where Convert(varchar,student_code)='{0}'", Convert.ToString(row["code"]));
                    DataTable dt1 = operation.GetTable4Command(sqlsmsquery);
                    if (dt1.Rows.Count > 0)
                    {
                        string sm = "", fm = "", mm = "";
                        if (dt1.Rows[0]["Student_Email"] != null || dt1.Rows[0]["Student_Email"] != "0")
                            if (Convert.ToString(dt1.Rows[0]["Student_Email"]).Length > 5)
                                sm = Convert.ToString(dt1.Rows[0]["Student_Email"]);
                        if (dt1.Rows[0]["Father_Email"] != null || dt1.Rows[0]["Father_Email"] != "0")
                            if (Convert.ToString(dt1.Rows[0]["Father_Email"]).Length > 5)
                                fm = Convert.ToString(dt1.Rows[0]["Father_Email"]);
                        if (dt1.Rows[0]["Mother_Email"] != null || dt1.Rows[0]["Mother_Email"] != "0")
                            if (Convert.ToString(dt1.Rows[0]["Mother_Email"]).Length > 5)
                                mm = Convert.ToString(dt1.Rows[0]["Mother_Email"]);
                        bussiness.SelfMail = (sm + " " + fm + " " + mm).Trim();

                        string sph = "", fph = "", mph = "";
                        if (dt1.Rows[0]["Self_Moblie_Number"] != null || dt1.Rows[0]["Self_Moblie_Number"] != "0")
                            if (Convert.ToString(dt1.Rows[0]["Self_Moblie_Number"]).Length > 9)
                                sph = Convert.ToString(dt1.Rows[0]["Self_Moblie_Number"]);
                        if (dt1.Rows[0]["Father_Mobile_number"] != null || dt1.Rows[0]["Father_Mobile_number"] != "0")
                            if (Convert.ToString(dt1.Rows[0]["Father_Mobile_number"]).Length > 9)
                                fph = Convert.ToString(dt1.Rows[0]["Father_Mobile_number"]);
                        if (dt1.Rows[0]["Mother_Mobile_Number"] != null || dt1.Rows[0]["Mother_Mobile_Number"] != "0")
                            if (Convert.ToString(dt1.Rows[0]["Mother_Mobile_Number"]).Length > 9)
                                mph = Convert.ToString(dt1.Rows[0]["Mother_Mobile_Number"]);
                        bussiness.FatherMobile = (sph + " " + fph + " " + mph).Trim();
                    }
                    else
                    {
                        bussiness.SelfMail = "";
                        bussiness.FatherMobile = "";
                    }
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
    public static List<BusinessEntities> GetbookdetailsOnStudentEnter(string startdate, string enddate, string student, string batchcode, string onlynew,Int32 RadioButton)
    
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

                    string sqlsmsquery = string.Format(@"select isnull(Self_Moblie_Number,'0') 'Self_Moblie_Number',isnull(Father_Mobile_number,'0') 'Father_Mobile_number',isnull(Mother_Mobile_Number,'0') 'Mother_Mobile_Number',Student_Email,Father_Email,Mother_Email
                                            from tblstudentmaster where Convert(varchar,student_code)='{0}'", Convert.ToString(row["code"]));
                    DataTable dt1 = operation.GetTable4Command(sqlsmsquery);
                    if (dt1.Rows.Count > 0)
                    {
                        string sm = "", fm = "", mm = "";
                        if (dt1.Rows[0]["Student_Email"] != null || dt1.Rows[0]["Student_Email"] != "0")
                            if (Convert.ToString(dt1.Rows[0]["Student_Email"]).Length > 5)
                                sm = Convert.ToString(dt1.Rows[0]["Student_Email"]);
                        if (dt1.Rows[0]["Father_Email"] != null || dt1.Rows[0]["Father_Email"] != "0")
                            if (Convert.ToString(dt1.Rows[0]["Father_Email"]).Length > 5)
                                fm = Convert.ToString(dt1.Rows[0]["Father_Email"]);
                        if (dt1.Rows[0]["Mother_Email"] != null || dt1.Rows[0]["Mother_Email"] != "0")
                            if (Convert.ToString(dt1.Rows[0]["Mother_Email"]).Length > 5)
                                mm = Convert.ToString(dt1.Rows[0]["Mother_Email"]);
                        bussiness.SelfMail = (sm + " " + fm + " " + mm).Trim();

                        string sph = "", fph = "", mph = "";
                        if (dt1.Rows[0]["Self_Moblie_Number"] != null || dt1.Rows[0]["Self_Moblie_Number"] != "0")
                            if (Convert.ToString(dt1.Rows[0]["Self_Moblie_Number"]).Length > 9)
                                sph = Convert.ToString(dt1.Rows[0]["Self_Moblie_Number"]);
                        if (dt1.Rows[0]["Father_Mobile_number"] != null || dt1.Rows[0]["Father_Mobile_number"] != "0")
                            if (Convert.ToString(dt1.Rows[0]["Father_Mobile_number"]).Length > 9)
                                fph = Convert.ToString(dt1.Rows[0]["Father_Mobile_number"]);
                        if (dt1.Rows[0]["Mother_Mobile_Number"] != null || dt1.Rows[0]["Mother_Mobile_Number"] != "0")
                            if (Convert.ToString(dt1.Rows[0]["Mother_Mobile_Number"]).Length > 9)
                                mph = Convert.ToString(dt1.Rows[0]["Mother_Mobile_Number"]);
                        bussiness.FatherMobile = (sph + " " + fph + " " + mph).Trim();
                    }
                    else
                    {
                        bussiness.SelfMail = "";
                        bussiness.FatherMobile = "";
                    }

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
            Reports_PendingReturnBookRegister rs = new Reports_PendingReturnBookRegister();
            rs.createhtml(dtadmission, "PendingreturnbookRegister", "Pending/Return Book Register", 0);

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
            OperationClass operation = new OperationClass();

            DataTable orgdt = operation.GetTable4Command(string.Format("Select * from tblcompanymaster where CompanyCode='{0}'",HttpContext.Current.Session["Year"]));

            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:10.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            //Sets the table border, cell spacing, border color, font of the text, background, 
            //foreground, font height 

            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;width:100%;'> <TR style='border:1px solid black;'>");
            // Check not to increase number of records more than 65k according to excel,03 
            Int32 columncount = dt.Columns.Count - MinusColumn;
            if (dt.Rows.Count <= 65536)
            {
                sb.Append("<TD style='border:1px solid black;' colspan='" + (columncount+1) + "'>");
                sb.Append("<header valign='top'>");
                sb.Append("<Table border='0' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; width:100%; background:white;'>");
                sb.Append("<Tr><Td align='right' style='margin-top:0px; width:200px;' rowspan='3' colspan='3'>");
                sb.Append("<img style='width:95px;margin-top:0px;height:90px; padding-right: 70px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                //OperationClass operation = new OperationClass();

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
                sb.Append("<tr><td style='text-align:center; font-size:11.5pt; font-family:Book Antiqua;font-weight:Bold;' colspan=" + (columncount+1) + ">" + HearderName + "</td></tr>");
                sb.Append("<tr style='border:1px solid black;'>");
                sb.Append("<Td style='border:1px solid black;text-align:center;font-weight:bold;'>Sr No</TD>");
                // Get DataTable Column's Header 
                //foreach (DataColumn column in dt.Columns)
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
                // Get DataTable Column's Row 
                int Sr = 1;
                foreach (DataRow row in dt.Rows)
                {
                    //Write in new row 
                    sb.Append("<TR style='border:1px solid black;'>");
                    sb.Append("<Td style='border:1px solid black;text-align:center;'>"+Sr+"</td>");
                    for (int i = 0; i <= columncount - 1; i++)
                    {
                        if (i == 1)
                        {
                            sb.Append("<Td style='border:1px solid black;text-align:left;'>");
                        }
                        else
                        {
                            sb.Append("<Td style='border:1px solid black;text-align:center;'>");
                        }
                        sb.Append(row[i].ToString());
                        sb.Append("</Td>");
                    }
                    Sr++;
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

    [WebMethod]
    public static string addTOSession(string data)
    {
        string returnStr = "a";
        try
        {
            //data.TrimEnd(",","");
            //data = data.Replace(",", "");
            string data1 = data.Replace(" ", ",");
            // data1 = data1.Replace(",,", ",");
            //string[] array=data.Split();
            // char[] MyChar = { ',', ' ' };
            //  string NewString = data1.TrimEnd(MyChar);
            //data1 = data1.TrimEnd(",");
            if (data1.Trim() == "")
            {
                returnStr = "100";
            }
            else
                HttpContext.Current.Session["phonedata"] = data1;
        }
        catch (Exception ex)
        { }
        return returnStr;
    }
    [WebMethod]
    public static string addTOSessionMobile(string data)
    {
        string returnStr = "a";
        try
        {

            string data1 = data.Replace(" ", ",");
            // data1 = data1.Replace(",,", ",");
            //string[] array=data.Split();
            if (data1.Trim() == "")
            {
                returnStr = "100";
            }
            else
                HttpContext.Current.Session["phonedata"] = data1;
        }
        catch (Exception ex)
        { }
        return returnStr;
    }


}