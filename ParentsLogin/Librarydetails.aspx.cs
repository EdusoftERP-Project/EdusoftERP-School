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
public partial class ParentsLogin_Librarydetails : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["StudentCode"] == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }
        if (Session["Acadmicyear"] == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }
        HttpContext.Current.Session["StudentCode"] = Session["StudentCode"];
    }


    [WebMethod]
    public static List<BusinessEntities> Getbookdetails(string startdate, string enddate, string student, string batchcode, string onlynew, string RadioButton)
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


                if (onlynew != "" && onlynew.ToLower().Trim() == "y")
                {
                    //  condition = condition + " and  isreturned=0";
                    condition = condition + "";
                    orderClause = "  order by a.batch_id asc";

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
                        condition = condition + " and b.BatchCode in (select BatchCode from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
                    }
                    orderClause = " order by convert(varchar,a.Admission_Date,103) asc";
                }

                DataTable dtadmission = operation.GetTable4Command(
                        string.Format(@"select distinct a.ID 'Entry No',isnull(Roll_Number,0) Batchcode,a.studentcode as Code,
Upper(Surname +' '+ Name+' '+Father_Name) as 'Name',
a.AccessionNo,Booktitle,Author,convert(varchar(12),a.created_on,103) 'Issue Date',
convert(varchar(12),a.DueDate,103) DueDate, isnull(a.Issuedate,0) IsReturned
 from tbl_Libraryentry a,tblbatchmaster b,tblbookmaster c,tblstudentmaster d where 
 a.studentcode=d.student_code and a.AccessionNo=c.bookcode and b.Acadmic_Year={0} {1} ", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, orderClause));
                if (dtadmission.Rows.Count > 0)
                {
                    //save datatable for download
                    HttpContext.Current.Session["dt"] = dtadmission;
                    foreach (DataRow row in dtadmission.Rows)
                    {
                        BusinessEntities bussiness = new BusinessEntities();
                        bussiness.ReceiptNo = Convert.ToInt32(row["Entry No"]);
                        bussiness.GRNumber = Convert.ToString(row["Batchcode"]);
                        bussiness.StudentCode = Convert.ToString(row["code"]).ToLower();
                        bussiness.Name = Convert.ToString(row["Name"]);
                        bussiness.BatchCode = Convert.ToString(row["BatchCode"]);
                        //bussiness.GRNumber = Convert.ToString(row["GRNumber"]);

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

                        string sqlsmsquery = string.Format(@"select isnull(Self_Moblie_Number,'0') 'Self_Moblie_Number',isnull(Father_Mobile_number,'0') 'Father_Mobile_number',isnull(Mother_Mobile_Number,'0') 'Mother_Mobile_Number',isnull(Email_Address,0) Student_Email,
 isnull(Father_Email_Address,0) Father_Email,isnull(Mother_Email_Address,0) Mother_Email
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
            else
            {
                if (onlynew != "" && onlynew.ToLower().Trim() == "y")
                {
                    condition = condition + " and  isreturned=0";
                    //orderClause = "  order by a.batch_id asc";

                }
                if (student != "")
                {
                    if (student.ToLower() != "yyy")
                    {
                        condition = condition + "and  rtrim(ltrim(lower(a.Student_Code))) ='" + student.ToLower().Trim() + "'";
                    }
                    // orderClause = "  order by a.batch_id asc";

                }


                DataTable dtadmission = operation.GetTable4Command(
                    string.Format(@"select distinct entryno 'Entry No',isnull(a.Roll_Number,0) 'Mobile No',a.Student_Code as 'Staff Code',Upper(b.Name) as 'Staff Name',a.Bookcode,Booktitle,Author,convert(varchar(12),a.created_on,103) 'Issue Date',
convert(varchar(12),a.Return_date,103) DueDate, isnull(isreturned,0) IsReturned
 from tblliabrarydetails a,tbl_HRInterviewMaster b,tblbookmaster c,tbl_HRStaff d where b.Id=d.Id and
  b.Id=a.Student_Code and
  a.bookcode=c.bookcode and a.acadmic_year={0} and a.applicant_type=4 {1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, orderClause));
                if (dtadmission.Rows.Count > 0)
                {
                    //save datatable for download
                    HttpContext.Current.Session["dt"] = dtadmission;
                    foreach (DataRow row in dtadmission.Rows)
                    {
                        BusinessEntities bussiness = new BusinessEntities();
                        bussiness.ReceiptNo = Convert.ToInt32(row["Entry No"]);
                        bussiness.BatchCode = Convert.ToString(row["BatchCode"]);
                        bussiness.StudentCode = Convert.ToString(row["Staff Code"]).ToLower();
                        bussiness.Name = Convert.ToString(row["Staff Name"]);
                        //bussiness.BatchCode = Convert.ToString(row["BatchCode"]);
                        bussiness.Date = Convert.ToString(row["Issue Date"]);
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


        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist;
    }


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
                selectstatment = string.Format(@"select distinct Receipt_no, SurName,Name,Father_Name,batchCode,a.batch_id from tbladmissionfeemaster a,tblbatchmaster c where a.batch_id=c.batch_id and a.acadmic_year={0} and (lower(surname) like '{1}%') and isnull(iscancelled,0)=0 order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            else if (isCondition == 2)
            {
                selectstatment = string.Format(@"select distinct Receipt_no, SurName,Name,Father_Name,batchCode,a.batch_id from tblfeemaster a,tblstudentmaster b,tblbatchmaster c where a.applicant_no=b.student_code and a.batch_id=c.batch_id and a.acadmic_year={0} and (lower(surname) like '{1}%') and fee_type=2 order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            else if (isCondition == 3)
            {
                selectstatment = string.Format(@"select distinct Receipt_no, SurName,Name,Father_Name,batchCode,a.batch_id from tblfeemaster a,tblstudentmaster b,tblbatchmaster c where a.applicant_no=b.student_code and a.batch_id=c.batch_id and a.acadmic_year={0} and (lower(surname) like '{1}%') and fee_type=3 order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            else if (isCondition == 4)
            {
                selectstatment = string.Format(@"select distinct Receipt_no, SurName,Name,Father_Name,batchCode,a.batch_id from tblfeemaster a,tblstudentmaster b,tblbatchmaster c where a.applicant_no=b.student_code and a.batch_id=c.batch_id and a.acadmic_year={0} and (lower(surname) like '{1}%') and fee_type=4 order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            else if (isCondition == 5)
            {
                selectstatment = string.Format(@"select distinct Receipt_no, SurName,Name,Father_Name,batchCode,a.batch_id from tblfeemaster a,tblstudentmaster b,tblbatchmaster c where a.applicant_no=b.student_code and a.batch_id=c.batch_id and a.acadmic_year={0} and (lower(surname) like '{1}%') and fee_type=5 order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            else if (isCondition == 6)
            {
                selectstatment = string.Format(@"select distinct Receipt_no, SurName,Name,Father_Name,batchCode,a.batch_id from tblfeemaster a,tblstudentmaster b,tblbatchmaster c where a.applicant_no=b.student_code and a.batch_id=c.batch_id and a.acadmic_year={0} and (lower(surname) like '{1}%') and fee_type=6 order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            else if (isCondition == 7)
            {
                selectstatment = string.Format(@"select distinct Receipt_no, SurName,Name,Father_Name,batchCode,a.batch_id from tblfeemaster a,tblstudentmaster b,tblbatchmaster c where a.applicant_no=b.student_code and a.batch_id=c.batch_id and a.acadmic_year={0} and (lower(surname) like '{1}%') and fee_type=7 order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            else if (isCondition == 8)
            {
                selectstatment = string.Format(@"select distinct Receipt_no, SurName,Name,Father_Name,batchCode,a.batch_id from tbladmissionfeemaster a,tblbatchmaster c where a.batch_id=c.batch_id and a.acadmic_year={0} and (lower(surname) like '{1}%') and isnull(iscancelled,0)=1 order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            else if (isCondition == 9)
            {
                selectstatment = string.Format(@"select distinct Receipt_no, SurName,Name,Father_Name,batchCode,a.batch_id from tbladmissionfeemaster a,tblbatchmaster c where a.batch_id=c.batch_id and a.acadmic_year={0} and (lower(surname) like '{1}%') and isnull(IsTransfer,0)=0 order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            else if (isCondition == 10)
            {
                selectstatment = string.Format(@"select distinct Receipt_no, SurName,Name,Father_Name,batchCode,a.batch_id from tbladmissionfeemaster a,tblbatchmaster c where a.batch_id=c.batch_id and a.acadmic_year={0} and (lower(surname) like '{1}%') and isnull(IsTransfer,0)=1 order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            else if (isCondition == 11)
            {
                selectstatment = string.Format(@"select distinct entryno Receipt_no, SurName,Name,Father_Name,batchCode,a.batch_id from tblliabrarydetails a,tblstudentmaster b,tblbatchmaster c where a.student_code=b.student_code and a.batch_id=c.batch_id and a.acadmic_year={0} and (lower(surname) like '{1}%')  order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            else if (isCondition == 12)
            {
                selectstatment = string.Format(@"select distinct Receipt_no, SurName,Name,Father_Name,batchCode,a.batch_id,d.location,d.project_name,d.amount from tblfeemaster a,tblstudentmaster b,tblbatchmaster c,tblindvisitMaster d where a.applicant_no=b.student_code and a.batch_id=c.batch_id and a.particulars=d.project_name and a.acadmic_year={0} and (lower(surname) like '{1}%') and fee_type=12 order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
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
    public static List<string> GetStudentCode_Newwithstudencode(Int32 isCondition, string surname, Int32 RadioButton)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = "";
            if (isCondition == 10 && RadioButton == 3)
            {
                selectstatment = string.Format(@" 
select distinct a.Student_Code, SurName,Name,Father_Name,Gr_Number,a.roll_number
 from tblliabrarydetails a,tblstudentmaster b,tblbatchmaster c where a.student_code=b.student_code and a.acadmic_year={0} and (lower(a.Student_Code) like '{1}%') ", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            else
            {
                selectstatment = string.Format(@"select b.Staff_ID,a.Name,a.Post,a.ContactNo,a.Address FROM tbl_HRInterviewMaster a,tbl_HRStaff b where a.Id=b.Id and  b.Staff_ID like '%{0}%'", surname);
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

                            + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  "

                            + Convert.ToString(rows["Roll_number"]).ToUpper() + "  |  "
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


        string selectstatement = string.Format(@"SELECT distinct UPPER(a.BatchCode) BatchCode,UPPER(Batch_for) Batch_for,Class_Name,upper(Division) Divison,
isnull(Current_Strength,0) Current_Strength,Max_student_Class,batch_Id,a.Acadmic_Year 
from tblbatchmaster a,tbladditionalfeemaster b where a.BatchCode like '{0}%'  
and a.Acadmic_year={1}", batchcode, HttpContext.Current.Session["Year"]);

        System.Data.DataTable dt = operation.GetTable4Command(selectstatement);

        if (dt.Rows.Count > 0)
        {
            foreach (DataRow rows in dt.Rows)
            {
                ilist.Add(
                        Convert.ToString(rows["BatchCode"]) + " | " +
                        Convert.ToString(rows["Batch_For"]) + " | " +
                        Convert.ToString(rows["Class_Name"]) + " | " +
                        Convert.ToString(rows["Divison"]).ToUpper() + " | " +
                        Convert.ToString(rows["Acadmic_Year"]).ToUpper());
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
                    string.Format(@"select distinct entryno 'Entry No',isnull(a.Roll_Number,0) RN,a.student_code as Code,Name +' '+Father_Name+' '+ Surname as 'Name',upper(BatchCode) BatchCode,upper(a.GR_Number) GRNumber,a.Bookcode,Booktitle,Author,convert(varchar(12),a.created_on,103) 'Issue Date',convert(varchar(12),a.Return_date,103) DueDate, isnull(isreturned,0) IsReturned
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
    public static List<BusinessEntities> GetbookdetailsOnStudentEnter(string startdate, string enddate, string student, string batchcode, string onlynew, Int32 RadioButton)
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
            ParentsLogin_Librarydetails rs = new ParentsLogin_Librarydetails();
            rs.createhtml(dtadmission, "PendingreturnbookRegister", "Pending Return Book Register", 0);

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
                sb.Append("<Tr><Td align='right' style='margin-top:0px; width:94px;' rowspan='3' colspan='3'>");
                sb.Append("<img style='width:95px;margin-top:0px;height:90px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                OperationClass operation = new OperationClass();
                string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");

                sb.Append("<Td align='left'>");
                sb.Append("<span style='font-size:11.0pt; font-family:algerian;'>&nbsp;&nbsp;&emsp;&emsp;Smt. Shyampati Devi Mishra Educational Trust's</span><br/>");

              //  sb.Append("<span style='font-size:11.5pt; font-family:Book Antiqua;font-weight:Bold;'>" + SchoolName + "</span>");
                sb.Append("<div align='center' style='width:100%; font-size:21px; font-weight:bold; font-family:algerian;color:blue;'>" + SchoolName + "</div>");
                sb.Append("<div align='center' style='width:100%; font-size:15px; font-weight:bold; font-family:calibri;'>" + Address + "</div>");

                //sb.Append("<tr><td align='left'><span style='font-size:11.0pt; font-family:Calibri;'>Nabajyoti Vihar, Nijigarh Kurki, Post Harirajpur, Jatni,<br/>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Bhubaneswar, Odisha 752050</span><br/>");
                //sb.Append("<span style='font-size:11.0pt; font-family:Calibri;'>&emsp;&emsp;&emsp;&emsp;&emsp;TEL NO.: 06758 239 723</span></Td></Tr>");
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

            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/"));

            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + "/" + FileName + ".html");
            if (ff1.Exists)
                ff1.Delete();
            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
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