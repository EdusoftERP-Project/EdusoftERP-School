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
public partial class Entry_LiabraryManagement : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserName"] == null || Session["UserName"] == "")
        {
            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }

    }

    [WebMethod]
    public static List<string> GetStudentCodeon(string isCondition, string studentcode)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select b.Staff_ID,a.Name,a.Post,a.ContactNo,a.Address FROM tbl_HRInterviewMaster a,tbl_HRStaff b where a.Id=b.Id and  b.Staff_ID like '%{0}%'", studentcode);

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
        catch (Exception ex)
        {
        }
        return ilist;
    }


    [WebMethod]
    public static string fungetnoofbooktaken1(string StudentCode)
    {
        string strResult = string.Empty;
        string qry = string.Empty;
        DataTable dt = new DataTable();
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select count(No_Book_taken) as Takenbook from tblliabrarydetails where Student_code={0}  and Applicant_type=4  and Isreturned=0 and acadmic_year={1}"
            , StudentCode, Convert.ToInt32(HttpContext.Current.Session["Year"]));
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }
    [WebMethod]
    public static string fungetnoofbooktaken(string StudentCode, string BatchCode)
    {
        string strResult = string.Empty;
        string qry = string.Empty;
        DataTable dt = new DataTable();
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select count(No_Book_taken) as Takenbook from tblliabrarydetails where Student_code={0} and batch_id={1} and acadmic_year={2} and Applicant_type=3  and Isreturned=0"
            , StudentCode, BatchCode,Convert.ToInt32(HttpContext.Current.Session["Year"]));
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

    [WebMethod]
    public static string fnGetExistingReceiptDetails()
    {
        string strResult = string.Empty;
        string qry = string.Empty;
        DataTable dt = new DataTable();
        OperationClass operation = new OperationClass();

        qry = string.Format(@"SELECT isnull(MAX(EntryNo)+1,'') as ID FROM tblliabrarydetails;");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }


    [WebMethod]
    public static string fnGetExistingRegistationnoDetails()
    {
        string strResult = string.Empty;
        string qry = string.Empty;
        DataTable dt = new DataTable();
        OperationClass operation = new OperationClass();

        qry = string.Format(@"SELECT isnull(MAX(Reg_No)+1,'') as Reg_ID FROM tblliabrarydetails; ");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

    [WebMethod]
    public static List<string> GetBookswithcategory(string BookName, string category)
  {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select BookCode,BookTitle,Author,Publication,Total_price,Rate,Quanity,
ISBN,Publish_Year,ID,Author
from tblbookmaster
where (ltrim(lower(BookCode)) like '{0}%' or LTRIM(LOWER(booktitle)) like '{0}%') and book_category={1} 
order by BookCode",
BookName, category);

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    ilist.Add(
                        Convert.ToString(rows["BookCode"]) + "  |  " +
                        Convert.ToString(rows["BookTitle"]).ToUpper() + "  |  " +
                        Convert.ToString(rows["Author"]).ToUpper() + "  |  " +
                        Convert.ToString(rows["Publication"]).ToUpper() + "  |  " +
                        Convert.ToString(rows["Rate"]).ToUpper() + "  |  " +
                        Convert.ToString(rows["Quanity"]).ToUpper() + "  |  " +
                        Convert.ToString(rows["ID"]).ToUpper());
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> gewtstaffDetails(string Code, Int32 Iscondition)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select b.Staff_ID,a.Name,a.Post,a.ContactNo,a.Address FROM tbl_HRInterviewMaster a,tbl_HRStaff b where a.Id=b.Id and  b.Staff_ID like '%{0}%'", Code);

            DataTable dtdetails = operation.GetTable4Command(selectstatment);

            if (dtdetails != null)
                if (dtdetails.Rows.Count > 0)
                    foreach (DataRow row in dtdetails.Rows)
                    {
                        BusinessEntities business = new BusinessEntities();
                        business.Name = Convert.ToString(row["Name"]);
                        business.BatchFor = Convert.ToString(row["Post"]);
                        business.GRNumber = Convert.ToString(row["ContactNo"]);
                        business.BatchCode = Convert.ToString(row["Address"]);
                        ilist.Add(business);
                    }
        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetDetailsOnStudentCode(string Code, Int32 Iscondition)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            opration.AcadmicYear();
        try
        {
            string selectstatment = "";
            if (Iscondition == 0)
                selectstatment = string.Format(@"select distinct Applicant_Type Student_Code,a.ReturnAmount,a.SurName,a.Name,a.Father_Name,batchCode,d.PRN_No,Batch_for,
a.roll_number,Balance_fee,convert(varchar,Due_Date,103) Due_Date,c.batch_id,a.Cheque_Bounce_Amount,a.total_fee,a.Net_Fee from tbladmissionfeemaster a,tblbatchmaster_new c,tblstudentmaster d  where a.batch_id=c.batch_id and applicant_type=Student_Code 
and a.acadmic_year={0} and lower(applicant_type)!='new' and applicant_type='{1}' and isnull(iscancelled,0)=0",
Convert.ToInt32(HttpContext.Current.Session["Year"]), Code);

//          else if (Iscondition == 1)
            //selectstatment = string.Format(@"select distinct Applicant_Type Student_Code, a.SurName,a.Name,a.Father_Name,batchCode,a.Gr_Number,Batch_for,a.roll_number,Balance_fee,convert(varchar,Due_Date,103) Due_Date,c.batch_id from tbladmissionfeemaster a,tblbatchmaster_new c where a.batch_id=c.batch_id and 
            //a.acadmic_year={0} and lower(applicant_type)!='new' and isnull(ispending,0)=1 and applicant_type='{1}'  and isnull(iscancelled,0)=0",Convert.ToInt32(HttpContext.Current.Session["Year"]), Code);

            else if (Iscondition == 1)
                selectstatment = string.Format(@"select distinct Applicant_Type Student_Code,a.ReturnAmount, a.SurName,a.Name,a.Father_Name,batchCode,d.PRN_No,Batch_for,
a.roll_number,Balance_fee,convert(varchar,Due_Date,103) Due_Date,a.total_fee,a.Net_Fee,c.batch_id from tbladmissionfeemaster a,tblbatchmaster_new c,tblstudentmaster d  where a.batch_id=c.batch_id and applicant_type=Student_Code and 
a.acadmic_year={0} and lower(applicant_type)!='new' and isnull(ispending,0)=1 and applicant_type='{1}'  and isnull(iscancelled,0)=0",
           Convert.ToInt32(HttpContext.Current.Session["Year"]), Code);

            DataTable dtCheque = new DataTable();
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    //string sqlPreviousTotalPaidFee = string.Format(@"select (select isnull(sum(receipt_amount),0) from tblfeemaster where acadmic_year={1} 
                    //and fee_type=2 and applicant_no='{0}' and isnull(isbounced,0) != 1 and receipt_amount is not null and receipt_amount>0)
                    //+(select isnull(fee_paid,0) from tbladmissionfeemaster where acadmic_year={1} and isnull(isbounced,0) != 1 and applicant_type='{0}')", Code, Convert.ToInt32(HttpContext.Current.Session["Year"]));

                    string sqlPreviousTotalPaidFee = string.Format(@"select (select isnull((select isnull(sum(receipt_amount),0) from tblfeemaster where 
acadmic_year={1} and fee_type=2 and applicant_no='{0}' and isnull(isbounced,0) != 1 and receipt_amount is not null and receipt_amount>0),0))
+(select isnull((select isnull(fee_paid,0) from tbladmissionfeemaster where acadmic_year={1} and isnull(isbounced,0) != 1 and applicant_type='{0}'
and isnull(iscancelled,0)!=1),0))
", Code, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                    string PreviousTotalPaidFee = opration.ExecuteScalar4Command(sqlPreviousTotalPaidFee);

                    if (PreviousTotalPaidFee == "" || PreviousTotalPaidFee.ToUpper() == "NULL")
                        PreviousTotalPaidFee = "0";

                    //string sqlBounced = string.Format(@"if exists(select * from tblfeemaster where applicant_no='{0}' and fee_type=2 and acadmic_year={1} and batch_id={2})
                    //select isnull(isbounced,'') isbounced from tblfeemaster where applicant_no='{0}' and balance_amount+receipt_amount={3} and batch_id={2} and acadmic_year={1}
                    //and receipt_no=(select max(receipt_no) from tblfeemaster where fee_type=2 and acadmic_year={1} and applicant_no='{0}' and batch_id={2}) else
                    //select isnull(isbounced,'') isbounced from tbladmissionfeemaster where applicant_type='{0}' and applicant_type!='new' and acadmic_year={1} and batch_id={2}",
                    // row["Student_Code"], Convert.ToInt32(HttpContext.Current.Session["Year"]), row["Batch_ID"], row["Balance_fee"]);

                    string sqlCheque = string.Format(@"select cheque_dd_no from tblfeemaster where applicant_no='{0}' and acadmic_year={1} and isbounced=1 and 
cheque_dd_no>0 union select cheque_dd_no from tbladmissionfeemaster where applicant_type='{0}' and acadmic_year={1} and cheque_dd_no>0 and isbounced=1"
 , Code, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                    dtCheque = opration.GetTable4Command(sqlCheque);
                    string chequeNo = "";
                    if (dtCheque != null && dtCheque.Rows.Count > 0)
                    {
                        foreach (DataRow rChequeNo in dtCheque.Rows)
                        {
                            if (chequeNo == "")
                                chequeNo = Convert.ToString(rChequeNo["cheque_dd_no"]);
                            else
                                chequeNo = chequeNo + "," + Convert.ToString(rChequeNo["cheque_dd_no"]);
                        }
                    }
                    bussiness.TotalCheque = chequeNo;
                    //string bounced = opration.ExecuteScalar4Command(sqlBounced);
                    //bussiness.installmment_isbounced = Convert.ToString(bounced);
                    //if (Convert.ToString(row["ReturnAmount"]) == null)
                    //    row["ReturnAmount"] = 0;
                    bussiness.ReturnAmountTostudent = Convert.ToInt32(row["ReturnAmount"].ToString() == "NULL" ? "0" : row["ReturnAmount"].ToString() == "" ? "0" : row["ReturnAmount"].ToString() == "0.00" ? "0" : row["ReturnAmount"].ToString());
                    bussiness.ID = Convert.ToInt32(row["Batch_ID"]);
                    bussiness.TotalFee = Convert.ToInt32(row["Total_fee"]);
                    bussiness.Year = Convert.ToInt32(row["Net_Fee"]);
                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]).ToUpper();
                    bussiness.BatchFor = Convert.ToString(row["Batch_for"]).ToUpper();
                    bussiness.Name = Convert.ToString(row["Name"]) == "NULL" ? "" : Convert.ToString(row["Name"]).ToUpper();
                    bussiness.FatherName = Convert.ToString(row["Father_Name"]) == "NULL" ? "" : Convert.ToString(row["Father_Name"]).ToUpper();
                    bussiness.SurName = Convert.ToString(row["SurName"]) == "NULL" ? "" : Convert.ToString(row["SurName"]).ToUpper();
                    bussiness.BalanceFee = Convert.ToDecimal(row["Balance_fee"]);
                    bussiness.Date = Convert.ToString(row["Due_Date"]) == "01/01/1900" ? "" : Convert.ToString(row["Due_Date"]);
                    bussiness.StudentCode = Convert.ToString(row["Student_Code"]);
                    bussiness.GRNumber = Convert.ToString(row["PRN_No"]);
                    bussiness.GRNumber = Convert.ToString(row["PRN_No"]);
                    bussiness.RollNumber = Convert.ToInt32(row["roll_number"].ToString());
                    bussiness.PreviousTotalPaidFee = Convert.ToDecimal(PreviousTotalPaidFee);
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
    public static string InsertupdateBook(List<string> ilist)
    {
        string strResult = "Error";
        OperationClass operationclass = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();

        try
        {
            DateTime datecheque = new DateTime();

            if (ilist[1] != "null" && ilist[1] != "" && ilist[1] != "dd/mm/yyyy")
            {
                datecheque = DateTime.ParseExact(ilist[1], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[1] = datecheque.ToString("MM/dd/yyyy");
            }
            else
            {
                ilist[1] = null;
            }
            if (ilist[19] != "null" && ilist[19] != "" && ilist[19] != "dd/mm/yyyy")
            {
                datecheque = DateTime.ParseExact(ilist[19], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[19] = datecheque.ToString("MM/dd/yyyy");
            }
            else
            {
                ilist[19] = null;
            }
            //get roll number
            // Int32 Ispending = ilist[14] == "0" ? 0 : 1;

            Int32 ReceiptNo1 =
Convert.ToInt32(
operationclass.ExecuteScalar4Command(string.Format(@"select isnull(max(Reg_No),0)+1 from tblliabrarydetails where acadmic_year={0}", System.Convert.ToInt32(HttpContext.Current.Session["Year"]))));
            string insertstatement = "";
            if (ilist[22] == "1")
            {

                insertstatement = string.Format(@"if not exists(select * from  tblliabrarydetails where Isreturned=0 and Student_Code={1} and lower(rtrim(ltrim(BookCode)))=ltrim(rtrim(lower('{8}'))))
begin
insert into tblliabrarydetails(Entry_Date,Student_Code,Batch_Id,Roll_Number,BookCode,book_category,Reg_No,Accession_No,RackNumber,
Return_date,Fine_Amount,Returned_on,Created_on,Acadmic_Year,Created_By,No_Book_taken,Issue_Quentity,applicant_type
)
values('{0}',{1},{2},{3},'{8}',{5},{6},'{8}','{7}','{10}',{4},'{10}',getdate(),{15},{16},'{17}',1,{14})
select @@identity
begin
update tblstockmaster
set Borrowed=Borrowed+1,
Stock=Stock-1
where BookCode='{8}'
end
update tblbookmaster set Quanity=isnull(Quanity,0)-1 where ltrim(rtrim(lower(bookcode)))=lower(ltrim(rtrim('{8}')))
end
else
begin
select -2
end",
    ilist[1], ilist[2], ilist[3], ilist[4], ilist[7], ilist[9], ReceiptNo1, ilist[12], ilist[13],//7  //123 13 16 7
     ilist[18], ilist[19], ilist[20], ilist[21], ilist[22], ilist[23],
    Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]),ilist[11]);
            }
            else
            {
                datecheque = DateTime.ParseExact(ilist[19], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);

                System.TimeSpan diffResult = DateTime.Now - datecheque;
                if (diffResult.Days < 0)
                {
                    insertstatement = string.Format(@"update tblliabrarydetails set Isreturned=1 ,Returned_on='{0}',Fine_Amount={1} where entryno={2} and Isreturned=0  select {1}", ilist[1], ilist[5], ilist[0]);
                }
                else
                {
                    Int32 ReceiptNo =
Convert.ToInt32(
operationclass.ExecuteScalar4Command(string.Format(@"select isnull(max(receipt_no),0)+1 from tblfeemaster where acadmic_year={0} and fee_type=2 or fee_type=10", System.Convert.ToInt32(HttpContext.Current.Session["Year"]))));

                    insertstatement = string.Format(@"insert into tblfeemaster(
                Acadmic_Year,
                Applicant_No,
                Batch_Id,
                Roll_Number,
                Receipt_Amount,
                Particulars,
                Fee_Type,
                Cheque_Date,
                Cheque_DD_No,
                Bank_Name,
                Branch,
                Created_On,
                Created_By,receipt_no)
                values(
                {0},{1},'{2}',{3},{4},{5},'{6}','{7}',null,null,null,getdate(),{8},{9}
                ) select @@identity", Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[2], ilist[3], ilist[4], ilist[5],
                     ilist[6], ilist[7], ilist[20], Convert.ToInt32(HttpContext.Current.Session["UserID"]), ReceiptNo);

                    operationclass.ExecuteScalar4Command(insertstatement);

                    insertstatement = string.Format(@"update tblliabrarydetails set isreturned=1 ,Returned_on='{0}' where entryno={1}  and Isreturned=0 select {1}", ilist[20], ilist[0]);

                }
                string ReceiptNo11 = Convert.ToString(operationclass.ExecuteScalar4Command(string.Format(@"update tblbookmaster set Quanity=isnull(Quanity,0)+1 where ltrim(rtrim(lower(bookcode)))=lower(ltrim(rtrim('{0}')))", ilist[13])));
            }

            strResult = operationclass.ExecuteScalar4Command(insertstatement);
           
        }
        catch (Exception ex)
        {
            return null;
        }
        return strResult;
    }

    [WebMethod]
    public static List<BusinessEntities> GetExistingFeeEntryDetails(Int32 ReceiptNumber)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            opration.AcadmicYear();

        try
        {
            string sql = string.Format(@"select a.EntryNo,
a.Acadmic_Year,
isnull(a.Roll_Number,0) Roll_Number,
student_code,
isnull(Surname,'')Surname,
isnull(Name,'') Name,
isnull(Father_Name,'') Father_Name,
a.Batch_ID,d.booktitle,
Fine_Amount Fee_Paid,a.Reg_No,a.No_Book_taken
,BatchCode,Batch_for,a.BookCode,a.book_category,a.RackNumber
,convert(varchar,a.Return_date,103) DueDate,convert(varchar,a.Created_On,101) CreatedOn,
convert(varchar,a.Created_On,101) Created_On from tblliabrarydetails a,tblbatchmaster_new b,
tbladmissionfeemaster c,tblbookmaster d where a.batch_id =b.Batch_ID and a.book_category=d.Book_category and a.RackNumber=d.RAckNumber and a.BookCode=d.BookCode
and c.Applicant_type in (select convert(varchar,student_code) from tblliabrarydetails where EntryNo={0} and Isreturned=0  and Acadmic_Year={1})
 and  a.EntryNo={0} and a.Acadmic_Year={1} and Isreturned=0", ReceiptNumber, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.ID = Convert.ToInt32(row["Batch_ID"]);
                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]).ToUpper();
                    bussiness.BatchFor = Convert.ToString(row["Batch_for"]).ToUpper();

                    bussiness.Name = Convert.ToString(row["Name"]) == "NULL" ? "" : Convert.ToString(row["Name"]).ToUpper();
                    bussiness.FatherName = Convert.ToString(row["Father_Name"]) == "NULL" ? "" : Convert.ToString(row["Father_Name"]).ToUpper();
                    bussiness.SurName = Convert.ToString(row["SurName"]) == "NULL" ? "" : Convert.ToString(row["SurName"]).ToUpper();
                    bussiness.PaidFee = Convert.ToDecimal(row["Fee_Paid"]);

                    bussiness.DueDate = Convert.ToString(row["DueDate"]) == "01/01/1900" ? "" : Convert.ToString(row["DueDate"]); ;
                    bussiness.CreatedDate = Convert.ToString(row["CreatedOn"]);
                    bussiness.Applicant = Convert.ToString(row["student_code"]);
                    bussiness.GRNumber = Convert.ToString(row["Reg_No"]);
                    bussiness.FormNumber = Convert.ToString(row["No_Book_taken"]);
                    bussiness.Date = Convert.ToString(row["Created_On"]);
                    bussiness.RollNumber = Convert.ToInt32(row["Roll_Number"].ToString());
                    bussiness.BookName = Convert.ToString(row["BookCode"]) == "NULL" ? "" : Convert.ToString(row["BookCode"]).ToUpper();
                    bussiness.Remark3 = Convert.ToString(row["RackNumber"]).ToUpper();

                    bussiness.Category = Convert.ToString(row["book_category"]);
                    string selectstatment = string.Format(@"select a.BookCode,Quanity,Stock,a.RackNumber,BookTitle,Author,Publish_Year from tblbookmaster a,tblstockmaster b where a.BookCode=b.BookCode and ltrim(lower(b.Bookcode)) = ltrim(lower('{0}')) and book_category={1} order by a.Bookcode", bussiness.BookName, bussiness.Category);

                    DataTable dtdetails = opration.GetTable4Command(selectstatment);

                    if (dtdetails != null)
                        if (dtdetails.Rows.Count > 0)
                            foreach (DataRow rr in dtdetails.Rows)
                            {
                                bussiness.Title = Convert.ToString(rr["BookTitle"]).ToUpper();
                                bussiness.Author = Convert.ToString(rr["Author"]).ToUpper();
                                bussiness.PublishYear = Convert.ToString(rr["Publish_Year"]).ToUpper();
                                bussiness.Remark1 = Convert.ToString(rr["Stock"]);
                                bussiness.Remark2 = Convert.ToString(rr["Quanity"]);
                                bussiness.GivenDate = Convert.ToString(rr["BookCode"]);

                            }
                    DateTime datecheque = DateTime.ParseExact(bussiness.DueDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                    //DateTime.Now-datecheque
                    System.TimeSpan diffResult = DateTime.Now - datecheque;
                    bussiness.NO = diffResult.Days;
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
    public static List<BusinessEntities> GetExistingEnterStaffDetails(Int32 ReceiptNumber)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            opration.AcadmicYear();

        try
        {
            string sql = string.Format(@"select a.EntryNo,
a.Acadmic_Year,
isnull(a.Roll_Number,0) Roll_Number,
student_code,
isnull(b.Name,'') Name,
a.Batch_ID,d.booktitle,b.Address,
Fine_Amount Fee_Paid,a.Reg_No,a.No_Book_taken,a.BookCode,a.book_category,a.RackNumber
,convert(varchar,a.Return_date,103) DueDate,convert(varchar,a.Created_On,101) CreatedOn,
convert(varchar,a.Created_On,101) Created_On from tblliabrarydetails a,tbl_HRInterviewMaster b,
tbl_HRStaff c,tblbookmaster d where  a.book_category=d.Book_category 
and a.RackNumber=d.RAckNumber and a.BookCode=d.BookCode and c.Staff_ID=a.Student_Code and  b.Id=c.Id
and c.Staff_ID in (select convert(varchar,student_code) from tblliabrarydetails 
where EntryNo={0} and Isreturned=0  and Acadmic_Year={1})
 and  a.EntryNo={0} and a.Acadmic_Year={1} and Isreturned=0", ReceiptNumber, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.ID = Convert.ToInt32(row["Batch_ID"]);
                    //bussiness.BatchCode = Convert.ToString(row["BatchCode"]).ToUpper();
                    bussiness.BatchFor = Convert.ToString(row["Address"]);

                    bussiness.Name = Convert.ToString(row["Name"]) == "NULL" ? "" : Convert.ToString(row["Name"]).ToUpper();
                    //bussiness.FatherName = Convert.ToString(row["Father_Name"]) == "NULL" ? "" : Convert.ToString(row["Father_Name"]).ToUpper();
                    //bussiness.SurName = Convert.ToString(row["SurName"]) == "NULL" ? "" : Convert.ToString(row["SurName"]).ToUpper();
                    bussiness.PaidFee = Convert.ToDecimal(row["Fee_Paid"]);

                    bussiness.DueDate = Convert.ToString(row["DueDate"]) == "01/01/1900" ? "" : Convert.ToString(row["DueDate"]); ;
                    bussiness.CreatedDate = Convert.ToString(row["CreatedOn"]);
                    bussiness.Applicant = Convert.ToString(row["student_code"]);
                    bussiness.GRNumber = Convert.ToString(row["Reg_No"]);
                    bussiness.FormNumber = Convert.ToString(row["No_Book_taken"]);
                    bussiness.Date = Convert.ToString(row["Created_On"]);
                    bussiness.BatchCode = Convert.ToString(row["Roll_Number"]);
                    bussiness.BookName = Convert.ToString(row["BookCode"]) == "NULL" ? "" : Convert.ToString(row["BookCode"]).ToUpper();
                    bussiness.Remark3 = Convert.ToString(row["RackNumber"]).ToUpper();

                    bussiness.Category = Convert.ToString(row["book_category"]);
                    string selectstatment = string.Format(@"select a.BookCode,Quanity,Stock,a.RackNumber,BookTitle,Author,Publish_Year from tblbookmaster a,tblstockmaster b where a.BookCode=b.BookCode and ltrim(lower(b.Bookcode)) = ltrim(lower('{0}')) and book_category={1} order by a.Bookcode", bussiness.BookName, bussiness.Category);

                    DataTable dtdetails = opration.GetTable4Command(selectstatment);

                    if (dtdetails != null)
                        if (dtdetails.Rows.Count > 0)
                            foreach (DataRow rr in dtdetails.Rows)
                            {
                                bussiness.Title = Convert.ToString(rr["BookTitle"]).ToUpper();
                                bussiness.Author = Convert.ToString(rr["Author"]).ToUpper();
                                bussiness.PublishYear = Convert.ToString(rr["Publish_Year"]).ToUpper();
                                bussiness.Remark1 = Convert.ToString(rr["Stock"]);
                                bussiness.Remark2 = Convert.ToString(rr["Quanity"]);
                                bussiness.GivenDate = Convert.ToString(rr["BookCode"]);

                            }
                    DateTime datecheque = DateTime.ParseExact(bussiness.DueDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                    //DateTime.Now-datecheque
                    System.TimeSpan diffResult = DateTime.Now - datecheque;
                    bussiness.NO = diffResult.Days;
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
    public static List<string> GetStaffforreceiptdetails(Int32 isCondition, string surname)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = "";
          if (isCondition == 11)
            {
                selectstatment = string.Format(@"select distinct EntryNo Receipt_no,c.Name,a.batch_id 
from tblliabrarydetails a,tbl_HRStaff b,tbl_HRInterviewMaster c 
where a.student_code=b.Staff_ID and b.Id=c.Id
and a.acadmic_year={0} and applicant_type!=3 and  (lower(EntryNo) like '{1}%') order by EntryNo", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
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
                        ilist.Add(Convert.ToString(rows["Receipt_no"]) + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + " | " + Convert.ToString(rows["batch_id"]).ToUpper());
                }
            }
        }
        catch (Exception ex)
        {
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
            if (isCondition == 11)
            {
                selectstatment = string.Format(@"select distinct entryno Receipt_no, SurName,Name,Father_Name,batchCode,a.batch_id from 
tblliabrarydetails a,tblstudentmaster b,tblbatchmaster_new c where a.student_code=b.student_code 
and a.batch_id=c.batch_id 
and a.acadmic_year={0} and applicant_type!=4 and (lower(entryno) like '%{1}%')", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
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
    public static void ViewFile(string ReceiptNo)
    {
        try
        {
            OperationClass operationclass = new OperationClass();
            //Create Text File 
            //get data from tbladdminsion
            //get data from tbladdminsion
            DataTable dt = operationclass.GetTable4Command(string.Format("select Receipt_no Receiptno,isnull(c.Roll_Number,0) Rollnumber,upper(Name+' '+Father_Name+' '+SurName) as 'Name',case when isnull(c.Gr_Number,0)=0 then 'N.A' else c.Gr_Number end 'GRNumber',Rtrim(ltrim(upper(Form_Number))) 'FormNumber',upper(Applicant_no) 'code', balance_amount 'TotalFee',receipt_amount 'PaidFee',(balance_amount - receipt_amount ) 'Balance',convert(varchar,a.created_on,103) date,Batch_for 'Class',b.Stream,Class_Group, case when isnull(upper(Subjects),'')= 'null' then '' end subjects,particulars,isnull(upper(Divison),'') division,case when ltrim(rtrim(Cheque_DD_No))='null' then 0 else isnull(Cheque_DD_No,0) end cno,convert(varchar(12),Cheque_date,103) cdate,isnull(Bank_Name,'') bank,isnull(Branch,'') Branch from tblbatchmaster_new b,tblfeemaster a,tblstudentmaster c where a.batch_id=b.batch_Id and a.applicant_no =c.Student_Code and fee_type= 4 and a.receipt_no={0} and a.acadmic_year={1}", ReceiptNo, Convert.ToInt32(HttpContext.Current.Session["Year"])));
            HttpContext.Current.Session["FileName"] = HttpContext.Current.Session["FileName"] = operationclass.createExamReceiptTextFile(dt, "misfeereceipt.txt", "MIS fee");

        }
        catch (Exception ex)
        {

            throw;
        }

    }

    [WebMethod]
    public static List<BusinessEntities> GetavailableBooks(string Bookcode, string category)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select a.BookCode,Borrowed as Issued_Quantity,Stock,a.RackNumber,b.Purchased from tblbookmaster a,tblstockmaster b where a.BookCode=b.BookCode and ltrim(lower(b.Bookcode)) = ltrim(lower('{0}')) and book_category={1}", Bookcode, category);

            DataTable dtdetails = operation.GetTable4Command(selectstatment);

            if (dtdetails != null)
                if (dtdetails.Rows.Count > 0)
                    foreach (DataRow row in dtdetails.Rows)
                    {
                        BusinessEntities business = new BusinessEntities();
                        business.Remark1 = Convert.ToString(row["Stock"]);
                        business.Remark2 = Convert.ToString(row["Issued_Quantity"]);
                        business.Remark3 = Convert.ToString(row["RackNumber"]).ToUpper();
                        business.Remark4 = Convert.ToString(row["Purchased"]);
                        ilist.Add(business);
                    }
        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist;
    }


}
