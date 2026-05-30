using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Globalization;
using System.Net;
using System.IO;
using System.Diagnostics;
using System.Xml;
using System.Text.RegularExpressions;
using System.ComponentModel;
using System.Windows.Forms;
using System.Text;

public partial class Entry_BookFee : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (Session["UserName"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
        //    return;
        //}
        //if (Session["Acadmicyear"] == null)
        //{
        //    Response.Redirect("~/Master/CompanyMaster.aspx", false);
        //    return;
        //}
        //HttpContext.Current.Session["UserName"] = Session["UserName"];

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
            string Access = myCookie["Access"].ToString();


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
            HttpContext.Current.Session["Access"] = Access;
        }
    }
    [WebMethod]
    public static string getsee()
    {
        string jaishreeram = "", paymodename = "";
        DataTable dtmoti = null;
        OperationClass moti = new OperationClass();
        try
        {

            dtmoti = (DataTable)HttpContext.Current.Session["moti"];
            if (dtmoti != null)
            {
                if (Convert.ToString(dtmoti.Rows[0]["paymentmode"]) == "1")
                {
                    paymodename = "CASH";
                }
                else if (Convert.ToString(dtmoti.Rows[0]["paymentmode"]) == "2")
                {
                    paymodename = "CHEQUE/";
                    paymodename += "Cheque No:" + Convert.ToString(dtmoti.Rows[0]["cno"]) + " of " + Convert.ToString(dtmoti.Rows[0]["bank"] == DBNull.Value ? "" : dtmoti.Rows[0]["bank"] == "Select" ? "" : dtmoti.Rows[0]["bank"]).ToUpper();
                    // Convert.ToString(dt.Rows[0]["Branch"]).ToUpper();                  
                }
                else if (Convert.ToString(dtmoti.Rows[0]["paymentmode"]) == "4")
                {
                    paymodename = "DD/";
                    paymodename += "DD No." + Convert.ToString(dtmoti.Rows[0]["cno"]) + " of " + Convert.ToString(dtmoti.Rows[0]["bank"] == DBNull.Value ? "" : dtmoti.Rows[0]["bank"] == "Select" ? "" : dtmoti.Rows[0]["bank"]).ToUpper();
                    // Convert.ToString(dt.Rows[0]["Branch"]).ToUpper() ;                  
                }
                else if (Convert.ToString(dtmoti.Rows[0]["paymentmode"]) == "3")
                {
                    paymodename = "ONLINE/";
                    paymodename += "Reference No." + Convert.ToString(dtmoti.Rows[0]["cno"]) + " of " + Convert.ToString(dtmoti.Rows[0]["bank"] == DBNull.Value ? "" : dtmoti.Rows[0]["bank"] == "Select" ? "" : dtmoti.Rows[0]["bank"]).ToUpper();
                    // Convert.ToString(dt.Rows[0]["Branch"]).ToUpper() ;
                }

                else if (Convert.ToString(dtmoti.Rows[0]["paymentmode"]) == "5")
                {

                    paymodename = "UPI ";
                    paymodename = Convert.ToString(dtmoti.Rows[0]["cno"]) + " of " + Convert.ToString(dtmoti.Rows[0]["bank"] == DBNull.Value ? "" : dtmoti.Rows[0]["bank"] == "Select" ? "" : dtmoti.Rows[0]["bank"]).ToUpper();
                    //Convert.ToString(dt.Rows[0]["bank"]).ToUpper();
                }
                DataTable kgnl = moti.GetTable4Command(string.Format(@"select Contact_no from tbladmissionfeemaster where upper(Applicant_type)='{0}' and Acadmic_Year='{1}'", Convert.ToString(dtmoti.Rows[0]["code"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));
                //string motoparents = "Dear Parents, Your payment has been received of :" + dtmoti.Rows[0]["Name"] + "Student Code:" + dtmoti.Rows[0]["code"] + ",\n Thank you for payment of Rs." + dtmoti.Rows[0]["PaidFee"] + "/- only with the receipt no:" + dtmoti.Rows[0]["receiptno"] + ". \n Regards." + Convert.ToString(HttpContext.Current.Session["Sname"]).ToUpper() + "";
                string motoparents = "Dear Parents\n, You have paid the amount Rs-" + dtmoti.Rows[0]["PaidFee"] + " by " + paymodename + " with the receipt no:" + dtmoti.Rows[0]["receiptno"] + ", For: " + dtmoti.Rows[0]["Name"] + ",Student Code:" + dtmoti.Rows[0]["code"] + "\n Regards," + Convert.ToString(HttpContext.Current.Session["Sname"]).ToUpper() + "";
                string motiwhatsappno = Convert.ToString(kgnl.Rows[0]["contact_no"].ToString());
                string motino = motiwhatsappno;
                motino = Regex.Replace(motino, @"\r\n", @"%0A");
                motino = Regex.Replace(motino, @" ", @"");
                if (motino.Length <= 0)
                {
                    motino = "+91" + motino;
                }
                motino = motino.Replace(" ", "");
                string babuapi = ConfigurationManager.AppSettings["sona"].ToString();
                jaishreeram = (babuapi + motino + "&text=" + motoparents + "&source=&data=&app_absent");
            }

        }

        catch (Exception sorry)
        {
            Console.WriteLine("\nMessage ---\n{0}", sorry.Message);
        }
        return jaishreeram;
    }

    [WebMethod]
    public static string GetStudentCodeFromRef(string RefNO)
    {
        string strResult = "";
        OperationClass operation = new OperationClass();
        string selectStatement = string.Format(@"If Exists(Select * from tblstudentmaster where Ref_No='{0}')
begin Select Student_Code from tblstudentmaster where Ref_No='{0}' end else begin select -10 end", RefNO);

        strResult = operation.ExecuteScalar4Command(selectStatement);

        return strResult;
    }

    [WebMethod]
    public static string InsertupdateAdmissionForm(List<string> ilist)
    {
        string strResult = "Error";
        OperationClass operationclass = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();
        try
        {
            DateTime date = new DateTime();
            if (ilist[8] != "null" && ilist[8] != "" && ilist[8] != "dd/MM/yyyy" && ilist[8] != null)
            {
                date = DateTime.ParseExact(ilist[8], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[8] = date.ToString("MM/dd/yyyy");
            }
            else
            {
                ilist[8] = null;
            }
            if (ilist[18] != "null" && ilist[18] != "" && ilist[18] != "dd/MM/yyyy" && ilist[18] != null)
            {
                date = DateTime.ParseExact(ilist[18], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[18] = date.ToString("MM/dd/yyyy");
            }
            else
            {
                ilist[18] = null;
            }
            string insertstatement = "";
            if (ilist[13] == "1")
            {
                Int32 ReceiptNo = Convert.ToInt32(operationclass.ExecuteScalar4Command(string.Format(@"select isnull(max(receipt_no),0)+1 
from tblfeemaster where acadmic_year={0} and fee_type=6", System.Convert.ToInt32(HttpContext.Current.Session["Year"]))));

                insertstatement = string.Format(@"insert into tblBookfee(Acadmic_Year,Applicant_No,GR_Number,Batch_code,Roll_Number,
Receipt_Amount,Other_Fee_Type,Cheque_Date,Cheque_DD_No,Bank_Name,Branch,Created_On,Created_By,Class_name,Division,receipt_no,currency,balance_Amount,Cansessionamount,Consessiondescription,
Book_type,TotalAmount,Paymentmode)
values({0},{1},'{2}','{3}',{4},{5},'{6}','{7}',{8},'{9}','{10}',getdate(),'{11}','{12}','{13}','{14}','{15}','{16}',{17},'{18}','{19}',{20},{21}) select {14}",
 Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[0], ilist[1], ilist[2], ilist[3], ilist[4], ilist[6], ilist[8]
 , Convert.ToInt64(ilist[9] == "null" ? "0" : ilist[9] == "" ? "0" : ilist[9]),
        ilist[10], ilist[11],
        Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[17].Trim(), ilist[16], ReceiptNo,
         ilist[21], ilist[14], ilist[22], ilist[23], ilist[20], ilist[7], ilist[24]);


                strResult = operationclass.ExecuteScalar4Command(insertstatement);
                if (Convert.ToInt32(strResult) == Convert.ToInt32(ReceiptNo))
                {

                    insertstatement = string.Format(@"insert into tblfeemaster(
Acadmic_Year,Applicant_No,GR_Number,Batch_Code,Roll_Number,Receipt_Amount,Particulars,Fee_Type,Due_Date,Cheque_Date,
Cheque_DD_No,Bank_Name,Branch,Created_On,Created_By,Class_ID,Division,No_month_fees,ispaid,BookTypeID,
No_Of_set,receipt_no,Book_type,book_fee,penalty_amount,currency,paymentmode, Original_Created_on)values(
{0},{1},'{2}','{3}',{4},{5},'{6}','{7}','{8}','{9}',
{10},'{11}','{12}','{13}',{14},'{15}','{16}',0,1,upper(''),
'',{17},'{18}',{19},{20},'{21}',{22}, getdate()
) select {17}",
 Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[0], ilist[1], ilist[2], ilist[3], ilist[4], ilist[5], ilist[6], ilist[8], ilist[8], 
 Convert.ToInt64(ilist[9] == "null" ? "0" : ilist[9] == "" ? "0" : ilist[9]),ilist[10], ilist[11], ilist[18], Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[17].Trim(), ilist[16].ToUpper(),
       ReceiptNo,ilist[20], ilist[4], ilist[15],
 ilist[21],ilist[24]);
                    strResult = operationclass.ExecuteScalar4Command(insertstatement);
                    //addTOSessionMobile(ilist[18], ilist[4]);
                }
                if (Convert.ToInt32(strResult) == Convert.ToInt32(ReceiptNo))
                {

                    insertstatement = string.Format(@"update tblfeemaster set balance_amount={0} where Acadmic_Year={1} and isbounced=1 and fee_type=6 and applicant_no={2} select {3} ",
                                      ilist[14], Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[0], ReceiptNo);
                    strResult = operationclass.ExecuteScalar4Command(insertstatement);

                    //addTOSessionMobile(ilist[24], ilist[4]);
                }
            }
            else
            {
                insertstatement = string.Format(@"update tblBookfee set
Acadmic_Year={0},
Applicant_No={1},
GR_Number={2},
Batch_code='{3}',
Roll_Number={4},
Receipt_Amount={5},
Other_Fee_Type='{6}',
Cheque_Date='{7}',
Cheque_DD_No='{8}',
Bank_Name='{9}',
Branch='{10}',
Modified_On=getdate(),
modified_By={11},
Class_name='{12}',
Division='{13}',
currency='{15}',
balance_Amount={16},
Cansessionamount={17},
Consessiondescription='{18}',
Book_type='{19}', Paymentmode={21}
where receipt_no={14} and Acadmic_Year={0}
 select {20} 
", Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[0], ilist[1], ilist[2], ilist[3], ilist[4], ilist[6], ilist[8]
 , Convert.ToInt64(ilist[9] == "null" ? "0" : ilist[9] == "" ? "0" : ilist[9]), ilist[10], ilist[11],
        Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[17].Trim(), ilist[16], ilist[12],
         ilist[21], ilist[14], Convert.ToInt32(ilist[22] == "null" ? "0" : ilist[22] == "" ? "0" : ilist[22]), ilist[23], ilist[20], ilist[13], ilist[24]);


                strResult = operationclass.ExecuteScalar4Command(insertstatement);

                if (strResult == ilist[13])
                {

                    insertstatement = string.Format(@"update tblfeemaster set
Acadmic_Year={0},Applicant_No={1},GR_Number='{2}',Batch_Code='{3}',Roll_Number={4},Receipt_Amount={5},Particulars='{6}',Fee_Type={7},
Due_Date='{8}',Cheque_Date='{9}',Cheque_DD_No={10},Bank_Name='{11}',Branch='{12}',Modified_On=getdate(),
modified_By={13},Class_ID='{14}',Division='{15}',book_type=upper('{16}'),created_on='{17}',currency='{18}',paymentmode={21}
where receipt_no={19}  and fee_type=6 and acadmic_year={0} select {20} 
", Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[0], ilist[1], ilist[2], ilist[3], ilist[4],
     ilist[5], ilist[6], ilist[8],ilist[8], Convert.ToInt64(ilist[9] == "null" ? "0" : ilist[9] == "" ? "0" : ilist[9]), ilist[10], ilist[11],
     Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[17].Trim(), ilist[16].ToUpper(), ilist[20], ilist[18], ilist[21], ilist[12], ilist[13],ilist[24]);
                    strResult = operationclass.ExecuteScalar4Command(insertstatement);
                }
            }

        }
        catch (Exception ex)
        {
            return ex.Message;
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
            //            DataTable dtadmission = opration.GetTable4Command(string.Format(@"select distinct student_code code,upper(A.Name) Name ,
            //upper(a.Father_Name) Father_Name, upper(a.Surname) Surname ,upper(b.GR_Number) GR_Number,b.Class_ID,b.batch_code,b.division,
            //b.Roll_Number,isnull(Receipt_Amount,0) Receipt_Amount,convert(varchar(12),Cheque_Date,103) Chequedate,Cheque_DD_No,Bank_Name,
            //isnull(b.penalty_amount,0) penalty_amount,Branch,convert(varchar(12),b.Created_On,103) date,
            //b.book_type,b.No_Of_set,newamount 'bookfee',e.booktype,b.booktypeid,d.newamount,case when Father_Mobile_number>9  then Father_Mobile_number else '' end 'Fatherno',
            //case	 when Mother_Mobile_Number>9 then Mother_Mobile_Number else '' end 'Motherno',case	 when Self_Moblie_Number>9 then Self_Moblie_Number else '' end 'Selfno' 
            //from tblstudentmaster a,tblfeemaster b,tblbatchmaster c,tblbooktypefeemaster d,tblbooktypemaster e 
            //where Student_Code=Applicant_No and ltrim(rtrim(d.class_name))=ltrim(rtrim(c.batch_for))
            //and d.booktypeid=e.id and b.Acadmic_Year=d.Acadmic_Year and b.Acadmic_Year=c.Acadmic_Year and d.class_name=b.class_id and b.acadmic_year={1} and  receipt_no={0}  and fee_type=6 and b.book_type=e.id", ReceiptNumber,
            //  Convert.ToInt32(HttpContext.Current.Session["Year"])));

            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code => !string.IsNullOrWhiteSpace(code)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
            
                        DataTable dtadmission = opration.GetTable4Command(string.Format(@"select distinct student_code code,upper(A.Name) Name ,
upper(a.Father_Name) Father_Name, upper(a.Surname) Surname ,upper(b.GR_Number) GR_Number,b.Class_ID,b.batch_code,
d.division,
b.Roll_Number,isnull(d.Receipt_Amount,0) Receipt_Amount,convert(varchar(12),d.Cheque_Date,103) Chequedate,d.Cheque_DD_No,
d.Bank_Name,d.currency,Cansessionamount,Consessiondescription,
isnull(b.penalty_amount,0) penalty_amount,d.Branch,convert(varchar(12),b.Created_On,103) date,
b.book_type,b.No_Of_set,b.booktypeid,case when Father_Mobile_number>9  then Father_Mobile_number else '' end 
'Fatherno',
case	 when Mother_Mobile_Number>9 then Mother_Mobile_Number else '' end 'Motherno',case	 when 
Self_Moblie_Number>9 then Self_Moblie_Number 
else '' end 'Selfno' , d.Paymentmode 
from tblstudentmaster a,tblfeemaster b,tblbatchmaster c,tblbookfee d
where a.Student_Code=d.Applicant_No and b.Acadmic_Year=c.Acadmic_Year
and b.acadmic_year=d.Acadmic_year and b.Receipt_No=d.Receipt_No and b.Applicant_No=d.Applicant_No 
and d.Roll_Number=b.Roll_Number and d.Division=b.Division and  b.acadmic_year={1} and  d.receipt_no={0}  and fee_type=6 and b.Batch_Code in ({2})", ReceiptNumber, Convert.ToInt32(HttpContext.Current.Session["Year"]),BatchCodeList));


            if (dtadmission.Rows.Count > 0)
            {
                foreach (DataRow row in dtadmission.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.StudentCode = Convert.ToString(row["code"]).ToLower();
                    bussiness.Name = Convert.ToString(row["Name"]);
                    bussiness.FatherName = Convert.ToString(row["Father_name"]);
                    bussiness.SurName = Convert.ToString(row["surname"]);
                    bussiness.GRNumber = Convert.ToString(row["GR_Number"]);
                    bussiness.strClass = Convert.ToString(row["class_ID"]);
                    bussiness.BatchCode = Convert.ToString(row["batch_code"]);
                    bussiness.Division = Convert.ToString(row["division"]);
                    bussiness.ID = Convert.ToInt32(row["booktypeid"]);
                    bussiness.TotalFee = Convert.ToDecimal(row["Receipt_Amount"]);
                    //bussiness.Month = Convert.ToInt32(row["No_Of_set"]);
                    bussiness.RollNumber = Convert.ToInt32(row["Roll_Number"]);
                    //bussiness.PaidFee = Convert.ToDecimal(row["newamount"]);
                   // bussiness.ChequeNo = Convert.ToInt32(row["Cheque_DD_No"]);
                    bussiness.Amount = Convert.ToDecimal(row["penalty_amount"]);
                    bussiness.GRNumber1 = Convert.ToString(row["currency"]);
                    bussiness.BankName = Convert.ToString(row["Bank_Name"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Bank_Name"]).ToUpper();

                    bussiness.SingleMonthFee = Convert.ToDecimal(row["Cansessionamount"] == "" ? "0" : row["Cansessionamount"] == "null" ? "0" : row["Cansessionamount"]);
                    bussiness.ObtainExam = Convert.ToString(row["Consessiondescription"]);
                    string otherfee = opration.ExecuteScalar4Command(string.Format(@"select distinct isnull(TotalAmount,0) 'Total Amount' from tblbookfee
where other_fee_type=6 and receipt_no={0} and applicant_no={1} and Class_Name=ltrim(rtrim('{2}')) and acadmic_year={3}",
            ReceiptNumber, bussiness.StudentCode, bussiness.strClass, Convert.ToInt32(HttpContext.Current.Session["Year"])));

                    bussiness.PaidFee = Convert.ToDecimal(otherfee == "" ? "0" : otherfee == "null" ? "0" : otherfee);

                    string sph = "", fph = "", mph = "", call = "";

                    sph = Convert.ToString(row["Selfno"] == "" ? "0" : row["Selfno"] == null ? "0" : row["Selfno"]);
                    fph = Convert.ToString(row["Fatherno"] == "" ? "0" : row["Fatherno"] == null ? "0" : row["Fatherno"]);
                    mph = Convert.ToString(row["Motherno"] == "" ? "0" : row["Motherno"] == null ? "0" : row["Motherno"]);

                    call = sph != "0" && fph != "0" && mph != "0" ? call = sph + "," + fph + "," + mph :
                           sph != "0" && fph != "0" && mph == "0" ? call = sph + "," + fph :
                           sph != "0" && fph == "0" && mph != "0" ? call = sph + "," + mph :
                           sph == "0" && fph != "0" && mph != "0" ? call = fph + "," + mph : sph;
                    bussiness.SelfMobile = call;
                    string isbounced = opration.ExecuteScalar4Command(string.Format(@"select isnull(isbounced,0) 
from tblfeemaster  
where fee_type=6 and isbounced=1 and acadmic_year={1} and applicant_no={0} and receipt_no={2}",

                    bussiness.StudentCode, Convert.ToInt32(HttpContext.Current.Session["Year"]), ReceiptNumber));
                    bussiness.SubCaste = Convert.ToString(isbounced == "True" ? "1" : isbounced == "False" ? "0" : isbounced == "" ? "0" : isbounced == "null" ? "0" : isbounced);

                    bussiness.SrNo = Convert.ToInt32(row["paymentmode"] == DBNull.Value ? 1 : row["paymentmode"]);
                    bussiness.cheque = Convert.ToString(row["Cheque_DD_No"]);
                    bussiness.BranchName = Convert.ToString(row["Branch"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Branch"]).ToUpper();
                    bussiness.ChequeDate = Convert.ToString(row["Chequedate"]) == "01/01/1900" ? "" : Convert.ToString(row["Chequedate"]); ;
                    bussiness.CreatedDate = Convert.ToString(row["date"]);
                    bussiness.Remark1 = Convert.ToString(row["book_type"]);

                   // bussiness.ITFee = Convert.ToDecimal(row["bookfee"]);
                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static void ViewFile(string ReceiptNo)
    {
        try
        {
            Entry_BookFee bk = new Entry_BookFee();
            OperationClass operationclass = new OperationClass();
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code => !string.IsNullOrWhiteSpace(code)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";

            string ss = string.Format(@"select distinct upper(companyname) SchoolName,ltrim(rtrim(isnull(g.address,''))) address,e.Receipt_no Receiptno,
e.Roll_Number RollNumber,e.currency,
upper(isnull(Name,'')+' '+isnull(SurName,'')) as 'Name',case when 
isnull(a.Gr_Number,0)=0 then 'N.A' else a.Gr_Number end 'GRNumber',
e.Applicant_no 'code', e.Receipt_Amount 'TotalFee',e.Receipt_Amount 'PaidFee',e.Batch_Code,0 'Balance',0 Panalty_amount,
convert(varchar,a.Created_On,103) date,
a.Class_ID 'Class',0 Addmission_Fee ,0 Tuition_Fees,0 Term_Fee_I,a.term_fee_II,0 Computer_Fee,0 Other_Fee,
e.balance_amount,e.Cansessionamount,e.Consessiondescription,
isnull(upper(c.Division),'') division,No_Month_Fees,a.uniform_type,a.uniform_size,a.no_of_set,e.Book_type 
as 'booktype',case when 
ltrim(rtrim(e.Cheque_DD_No))='null' then '0' else isnull(e.Cheque_DD_No,0) end cno,convert(varchar(12),e.Cheque_date,103)
 cdate,
isnull(e.Bank_Name,'') bank,isnull(e.Branch,'') Branch , e.paymentmode , e.currency  
from tblfeemaster a,tblbatchmaster b,tblclassmaster c,tblstudentmaster d,tblcompanymaster g,tblbookfee e
where e.applicant_no=d.student_code and convert(varchar,a.batch_code)=convert(varchar,b.batchcode) 
and a.acadmic_year=g.companycode and b.acadmic_year=a.acadmic_year and c.division=a.division and 
a.Applicant_no=e.applicant_no and a.acadmic_Year=e.Acadmic_Year and a.Roll_number=e.Roll_number and 
b.BatchCode=c.BatchCode and a.Batch_code=e.Batch_code and b.Acadmic_year=e.Acadmic_year 
and a.Receipt_No=e.Receipt_No and ltrim(rtrim(a.Class_ID))=ltrim(rtrim(c.Class_Name)) and e.receipt_no={0} and fee_type=6 and 
a.acadmic_year={1} and a.Batch_Code in ({2})", ReceiptNo, Convert.ToInt32(HttpContext.Current.Session["Year"]),BatchCodeList);
            DataTable dt = operationclass.GetTable4Command(ss);
            //HttpContext.Current.Session["FileName"] = operationclass.createbookTextFile(dt, "bookfeereceipt", "BOOK FEE RECEIPT", 0);
            HttpContext.Current.Session["FileName"] = bk.createbookTextFile(dt, "bookfeereceipt", "BOOK FEE RECEIPT", 0);
            HttpContext.Current.Session["moti"] = dt;
        }
        catch (Exception)
        {
            throw;
        }
    }

    [WebMethod]
    public static List<BusinessEntities> GetpaidOtherfeedetails(string student, string receipt_no)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string msg = "";
            string condition = "";

            if (student.Trim() != "")
            {
                if (student.ToLower() != "new")
                {
                    condition = condition + " and applicant_no =" + student.ToLower().Trim();
                }

                if (receipt_no != "0" && receipt_no != "000" && receipt_no != "")
                {
                    condition = condition + " and receipt_no =" + receipt_no.Trim();
                }

//                DataTable dtadmission = operation.GetTable4Command(
//                       string.Format(@"select distinct ISNULL(Receipt_Amount,0) Receipt_Amount,Book_type,Balance_Amount from tblbookfee 
// where Other_Fee_Type=6 and Acadmic_Year={1} {0}", condition, Convert.ToInt32(HttpContext.Current.Session["Year"])));
                    DataTable dtadmission = operation.GetTable4Command(
                      string.Format(@"select distinct Sum(Receipt_Amount) Receipt_Amount,MAx(Book_type) Book_type,Min(Balance_Amount) Balance_Amount from tblbookfee 
 where Other_Fee_Type=6 and Acadmic_Year={1} {0}", condition, Convert.ToInt32(HttpContext.Current.Session["Year"])));
                    if (Convert.ToString(dtadmission.Rows[0]["Balance_Amount"].ToString()) == "0.00")
                    {
                        MessageBox.Show("Already Paid");
                     //   msg = "90";

                    }
                    else
                    {
                        if (dtadmission.Rows.Count > 0)
                        {
                            foreach (DataRow row in dtadmission.Rows)
                            {
                                BusinessEntities bussiness = new BusinessEntities();

                                bussiness.Remark1 = Convert.ToString(row["Book_type"]).ToUpper();
                                bussiness.PaidFee = Convert.ToDecimal(row["Receipt_Amount"]);
                                bussiness.BalanceFee = Convert.ToDecimal(row["Balance_Amount"]);
                                ilist.Add(bussiness);

                            }
                        }
                   }
            }
           // ViewState["Var"] = Count;
          //  HttpContext.Current.Session["rdx"] = msg;
        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist;
    }



    public object createbookTextFile(DataTable dt, string FileName, string HeaderName, Int32 isuniform)
    {
        try
        {
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["UserName"]))))
            Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["Username"])));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles") + Convert.ToString(HttpContext.Current.Session["Username"]) + "/" + FileName + ".html");
            if (ff.Exists)
                ff.Delete();

            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<BR>");
            if (dt.Rows.Count < 65536)
            {
                OperationClass operation = new OperationClass();
                DataTable orgdt = operation.GetTable4Command("Select * from tblOrgMaster");
                string address = Convert.ToString(dt.Rows[0]["address"]);
                var str = address.Split(','); string a = "", b = "";
                for (int ie = 0; ie < str.Length; ie++)
                {
                    if (ie > 2)
                        b = b + " " + str[ie];
                    else if (ie < 3)
                        a = a + " " + str[ie];
                }
                sb.Append("<header valign='top'>");
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:Book Antiqua; width:100%;background:white;'>");
                sb.Append("<Tr><Td align='right' rowspan='4' style='margin:0px;'>");
                sb.Append("<img style='width:85px; margin:0px; height:80px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                //sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>




                //                sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; color:red; marin:0px;'>&emsp;&emsp;&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>
                //                <font style='font-size:16.0pt;text-align:center; font-family:cooper black; marin:0px;color:blue'>&emsp;&emsp;" + Convert.ToString(dt.Rows[0]["SchoolName"]) + "</font></Td>");

                sb.Append("<Td align='left' style='padding-left: 20px;'>");
                // sb.Append("<span style='font-size:13px;'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;SHREE SANATAN DHARAM EDUCATION SOCIETY (REGD.)</span><br/>");
                sb.Append("<span style='font-size:18px; font-family:Book Antiqua;color:#03789c;'><b>" + Convert.ToString(orgdt.Rows[0]["orgname"]) + " </b></span></td>");
                // sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; color:#03789c;  padding-left: 50px;'>" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(a)) + "</Td></Tr>");
                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; color:#03789c;  padding-left: 20px;'>" + Convert.ToString(orgdt.Rows[0]["address"]) + "</Td></Tr>");

                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; color:#03789c; padding-left: 20px;'>Tel: " + Convert.ToString(orgdt.Rows[0]["telephoneno"]) + "  " + Convert.ToString(orgdt.Rows[0]["alternateno"]) + "</Td></Tr>");
                sb.Append("</td></tr></Table>");

                sb.Append("</header>");
                sb.Append("<br>");
                sb.Append("<Table style='width:100%; text-align:center;'><tr><td  style='width:100%; align:center;'><font style='font-size:20px; font-family:calibri;'> <b>BOOK - RECEIPT</b></font></td></tr></Table>");
                Int32 i = 1;
                decimal totaluniformbook = 0;
                sb.Append("<Table style='width:576px;'>");
                //sb.Append("<tr><td colspan='3'>_____________________________________________________________________<td>");
                //sb.Append("<tr><td style='font-size:11pt; ' colspan='2'>&nbsp;Acadmic Year &emsp;:&nbsp;" + Convert.ToString(HttpContext.Current.Session["acadmicyear"]) + "</td><td style='width:189px; font-size:11pt; '>Date &emsp;&emsp;&emsp;&emsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["date"]) + "</td>");
                //sb.Append("</tr>");
                //sb.Append("<tr><td style='font-size:11pt; ' colspan='2'>&nbsp;Receipt No &emsp;&emsp;&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["ReceiptNo"]) + "</td><td style='width:189px; '>Student Code &nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["code"]) + "</td></tr>");
                //sb.Append("<tr><td style='font-size:11pt; ' colspan='3'>&nbsp;Student Name &nbsp;&emsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["Name"]) + "</td></tr>");
                ////sb.Append("<tr><td style='font-size:11pt; ' >&nbsp;Student Code &nbsp;&nbsp;&emsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["code"]) + "</td><td style='width:170px; '></td><td style='width:189px; '>Class &emsp;&emsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["class"]) + "</td></tr>");

                sb.AppendFormat(@"<tr><td colspan='4' style='border-top:solid 1px black'>
  <table style='width:100%;font-size:14.0pt; font-family:Book Antiqua;' align='center' cellspacing='0' cellpadding='0'>
    <tbody>
      <tr>
      <td style='width:25%;'>Academic Year </td>
      <td style='width:25%;'>:&nbsp;{0} </td>
      <td style='width:25%;'>Date</td>
      <td style='width:25%;'>:&nbsp;{1} </td>
    </tr>
      <tr>
      <td style='width:15%;'>Student Code</td>
      <td style='width:20%;'>:&nbsp;{3} </td>
      <td style='width:20%;'>Receipt No</td>
      <td style='width:32%;'>:&nbsp;{2} </td>
    </tr>
       
      <tr>
      <td style='width:15%;'>Student's Name </td>
      <td style='width:30%;' colspan='3'>:&nbsp;{4} </td>
    </tr>
       <tr>
      <td style='width:11%;'>Standard </td>
      <td style='width:20%;'>:&nbsp;{5} </td>
      <td style='width:18%;'>Division </td>
      <td style='width:32%;'>:&nbsp;{6} </td>
    </tr>
  </tbody></table>
  </td>
</tr>", Convert.ToString(HttpContext.Current.Session["acadmicyear"]), Convert.ToString(dt.Rows[0]["date"]), Convert.ToString(dt.Rows[0]["ReceiptNo"]), Convert.ToString(dt.Rows[0]["code"]), Convert.ToString(dt.Rows[0]["Name"]), Convert.ToString(dt.Rows[0]["class"]), Convert.ToString(dt.Rows[0]["Division"]));

                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td colspan='2' style='font-size:14.0pt;'>&nbsp;Sr No. &emsp;Particular's</td><td style='font-size:14.0pt; width:200px; text-align:right; padding-right:70px;'>Amount(Rs.)</td></tr>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");

                //for specific subjects
                Int32 j = 0;
                decimal Totalamount = 0;
                string[] words = (Convert.ToString(dt.Rows[0]["booktype"])).Split(',');
                foreach (string word in words)
                {
                    j++;
                    string getbookfeetype = string.Format(@"select distinct b.category_id,booktype,a.NewAmount from tblbooktypefeeMaster a, tblBookTypeMaster b 
where a.BookTypeID=b.category_id and a.acadmic_year={0} and b.category_id={1} and 
BatchCode='{2}' and Class_Name=ltrim(rtrim('{3}'))",
                    Convert.ToInt32(HttpContext.Current.Session["Year"]), word, Convert.ToString(dt.Rows[0]["Batch_Code"]), Convert.ToString(dt.Rows[0]["Class"]));

                    DataTable dtbookType = operation.GetTable4Command(getbookfeetype);
                    sb.Append("<tr><td colspan='2' style='width:189px; font-size:11pt; '>&nbsp;" + j + "&emsp;&nbsp;&emsp;&nbsp;&emsp;&nbsp;&nbsp;<span style='word-wrap: break-word;'>" + Convert.ToString(dtbookType.Rows[0]["booktype"]) + "</span></td>");
                    sb.Append("<td style=' width:189px; font-size:11pt;  text-align:right;'><font style='padding-right:120px;'>" + Convert.ToString(dtbookType.Rows[0]["NewAmount"]).PadLeft(10, ' ') + "</font></td></tr>");
                    Totalamount += Convert.ToDecimal(dtbookType.Rows[0]["NewAmount"]);
                }

                //for all subjects
                //if (Convert.ToString(dt.Rows[0]["PaidFee"]) != "0" && Convert.ToString(dt.Rows[0]["PaidFee"]) != "0.00" && (dt.Rows[0]["PaidFee"]) != "")
                //{
                //    sb.Append("<tr><td style='width:189px; font-size:11pt; '>&nbsp;" + i + "&emsp;&nbsp;&nbsp;Book Fees</td><td style=' width:170px;font-size:11pt; '></td>");
                //    sb.Append("<td style=' width:189px; font-size:11pt;  text-align:right;'> <font style='padding-right:120px;'>" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["PaidFee"])).PadLeft(10, ' ') + "</font></td></tr>");
                //    sb.Append("<tr><td style='width:189px; font-size:11pt; '>&emsp; &emsp;Book Type</td>");
                //    sb.Append("<td style='width:170px; font-size:11pt; text-align:center; '>" + Convert.ToString(dt.Rows[0]["booktype"]).ToUpper() + "</td><td style=' width:189px;font-size:11pt; '></td></tr>");
                //    sb.Append("<tr><td style='width:189px; font-size:11pt; '>&emsp; &emsp;No of Set</td>");
                //    sb.Append("<td style='width:170px; font-size:11pt; text-align:center; '>" + Convert.ToString(dt.Rows[0]["No_Of_set"]) + "</td><td style=' width:189px;font-size:11pt; '></td></tr>");
                totaluniformbook += Convert.ToDecimal(dt.Rows[0]["PaidFee"]);
                //    i++;
                //}


                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td style='width:189px; font-size:11pt; '>Paid Fee<td style='width:170px '></td>");
                sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + Convert.ToString(totaluniformbook.ToString().Contains(".") == false ? totaluniformbook.ToString() + ".00" : totaluniformbook.ToString()).PadLeft(10, ' ') + "</font></td>");
                if (Convert.ToString(dt.Rows[0]["Cansessionamount"]) == "0.00" || Convert.ToString(dt.Rows[0]["Cansessionamount"]) == "")
                {
                }
                else
                {
                    sb.Append("<tr><td style='width:189px; font-size:11pt; '>Cansession Amount</td><td style='width:170px '></td>");
                    sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + Convert.ToString(dt.Rows[0]["Cansessionamount"]).PadLeft(10, ' ') + "</font></td>");
                }
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td style='width:189px; font-size:11pt; '><b>Net Amount</b></td><td style='width:170px '></td>");
                sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + Totalamount + "</font></td>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td style='width:189px; font-size:11pt; '><b>Balance Amount</b></td><td style='width:170px '></td>");
                sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + Convert.ToString(dt.Rows[0]["balance_amount"]).PadLeft(10, ' ') + "</font></td>");


                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "2")
                {

                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'><b>Payment Mode:</b>&nbsp;&nbsp;&nbsp;CHEQUE</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Cheque No &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper() + "</td></tr>");

                }
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "3")
                {

                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'><b>Payment Mode:</b>&nbsp;&nbsp;&nbsp;ONLINE</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Reference No &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</td></tr>");
                    //sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).PadLeft(10, ' ').ToUpper() + "</td></tr>");

                }
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "4")
                {

                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'><b>Payment Mode:</b>&nbsp;&nbsp;&nbsp;DD</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>DD No &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper() + "</td></tr>");

                }
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "5")
                {

                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'><b>Payment Mode:</b>&nbsp;&nbsp;&nbsp;UPI</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Reference No &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</td></tr>");
                    //sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).PadLeft(10, ' ').ToUpper() + "</td></tr>");

                }
                if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "1")
                {
                    //sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                    sb.Append("<tr><td style='width:30%'><font style='font-size:11pt; font-family:Times New Roman'><b>Payment Mode:</b>&nbsp;&nbsp;&nbsp;CASH</font></td></tr>");
                }
                if (Convert.ToString(dt.Rows[0]["Currency"]).Length > 0)
                {
                    //sb.Append("<tr><td colspan='4'>__________________________________________________________________________</td></tr>");
                    sb.AppendFormat(@"<tr>
		  <td style='width:35%;font-size:14.0pt;'>Currency: </td>
		  <td style='font-size:14.0pt;' colspan='3'> {0}</td>
		
	</tr>", Convert.ToString(dt.Rows[0]["Currency"]).ToUpper().PadLeft(10, ' '));
                }
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "2")
                {
                    //sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                    sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Note: Cheque Bounced Penalty &emsp;Rs.500/-</td></tr>");
                    sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Received By&emsp;&emsp;&emsp;&emsp;:&nbsp;&nbsp;" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "</td></tr>");
                    sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Receiver's Signature&emsp;:</td></tr>");
                }
                else
                {
                    sb.Append("<tr><td style='width:30%; height:90px;'></td>");
                    sb.Append("<td style='width:30%; height:90px;'><img style='width:80px; margin:0px; height:69px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/RoundStamp.jpeg")) + "\"/></td></tr>");
                    sb.Append("<tr><td style='width:55%'>");
                    sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman;'>Generated By:" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "</font>");
                    sb.Append("</td><td colspan='3'>");
                    sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman;margin-right:0;'>Receiver's Signature </font>");


                    sb.Append("</td></tr></table>");

                    sb.Append("<Table border='0' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; width:100%; background:white;'>");
                    sb.Append("<tr><td height='20px'></td></tr>");
                    sb.Append("<td>");                    
                    sb.Append("</td></tr>");
                    sb.Append("</table>");
                    //sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Received By&emsp;&emsp;&emsp;&emsp;:&nbsp;&nbsp;" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "</td></tr>");
                    //sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Receiver's Signature&emsp;:</td></tr>");
                }
                sb.Append("</Table>");
                using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false))
                {
                    sw.WriteLine(sb);
                    sw.Close();
                    sb = null;
                }
            }

        }
        catch (Exception d)
        {

        }

        return FileName + ".html";
    }



    [WebMethod]
    public static decimal GetBookFees(string Booktype, string BatchID, string class_id, string admissiontype)
    {
        decimal amount = 0;
        try
        {
            OperationClass operationclass = new OperationClass();
            //string stramt = operationclass.ExecuteScalar4Command(string.Format("select isnull(amount,'0.00') from tblbookfeemaster where lower(book_type)=lower('{0}') and batch_id={1}", Booktype, BatchID));
            //amount = Convert.ToDecimal(stramt == "" ? "0.00" : stramt);

            string sql = "";

            sql = string.Format("select isnull(newamount,'0.00') from tblbooktypefeeMaster where booktypeid={0} and class_name=ltrim(rtrim('{1}'))  and batchcode='{2}' and acadmic_year={3}", Booktype, class_id, BatchID, Convert.ToInt32(HttpContext.Current.Session["year"]));

            string stramt = operationclass.ExecuteScalar4Command(sql);
            amount = Convert.ToDecimal(stramt == "" ? "0.00" : stramt);
        }
        catch (Exception)
        {
            return amount;
        }
        return amount;
    }

    [WebMethod]
    public static List<BusinessEntities> GetdetailsOnStudentEnter(string student)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string condition = "", id = "", balnceamout = "", message = "";
            DataTable dtadmission = new DataTable();
            if (student.Trim() != "")
            {
                if (student.ToLower() != "new")
                {
                    condition = condition + " and student_code =" + student.ToLower().Trim();
                }
                List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
                List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code => !string.IsNullOrWhiteSpace(code)).ToList();
                string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";


                id = operation.ExecuteScalar4Command(string.Format(@"if not exists (select * from tblbookfee where applicant_no={0} and acadmic_year={1} and Batch_Code in ({2})) begin select 100 end else begin select 90 end", student, HttpContext.Current.Session["Year"],BatchCodeList));
                HttpContext.Current.Session["id"] = id;
                balnceamout = operation.ExecuteScalar4Command(string.Format(@"select min(balance_amount) from tblbookfee where applicant_no={0} and acadmic_year={1} and Batch_Code in ({2})", student, HttpContext.Current.Session["Year"],BatchCodeList));


                if (balnceamout != "0.00")
                {
                    if (id == "100")
                    {
                        dtadmission = operation.GetTable4Command(


                               string.Format(@"select top 1 student_code code,upper(A.Name) Name ,upper(a.Father_Name) Father_Name, upper(a.Surname) Surname ,upper(b.GR_Number) GR_Number,Class_Name,
batchcode,b.division,isnull(c.Term_FeeII,0) Term_FeeII,b.Roll_Number,
case when Father_Mobile_number>9  then Father_Mobile_number else '' end 'Fatherno',
case	 when Mother_Mobile_Number>9 then Mother_Mobile_Number else '' end 'Motherno',
case	 when Self_Moblie_Number>9 then Self_Moblie_Number else '' end 'Selfno' 
 from tblstudentmaster a,tbladmissionfeemaster b,tblbatchmaster c where 
convert(varchar,b.batch_code)=convert(varchar,c.batchcode)  
and convert(varchar,student_code)=applicant_type and (b.acadmic_year={1} OR b.acadmic_year={1}-1)  and isnull(iscancelled,0)=0  and b.Batch_Code in ({2}) {0}  order by  b.acadmic_year desc", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]),BatchCodeList));
                    }
                    else
                    {
                        // MessageBox.Show("Already Paid");
                        dtadmission = operation.GetTable4Command(



                                       string.Format(@"select top 1 student_code code,upper(A.Name) Name ,upper(a.Father_Name) Father_Name, upper(a.Surname) Surname ,upper(b.GR_Number) GR_Number,Class_Name,
batchcode,b.division,isnull(c.Term_FeeII,0) Term_FeeII,b.Roll_Number,
case when Father_Mobile_number>9  then Father_Mobile_number else '' end 'Fatherno',
case	 when Mother_Mobile_Number>9 then Mother_Mobile_Number else '' end 'Motherno',
case	 when Self_Moblie_Number>9 then Self_Moblie_Number else '' end 'Selfno' 
 from tblstudentmaster a,tbladmissionfeemaster b,tblbatchmaster c where 
convert(varchar,b.batch_code)=convert(varchar,c.batchcode)  
and convert(varchar,student_code)=applicant_type and (b.acadmic_year={1} OR b.acadmic_year={1}-1)  and isnull(iscancelled,0)=0 and b.Batch_Code in ({2}) {0}  order by  b.acadmic_year desc", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]),BatchCodeList));

                    }
                }
                else
                {
                    // MessageBox.Show("Already Paid"); 
                    message = "9";

                }
//                DataTable dtadmission = operation.GetTable4Command(
//        string.Format(@"select top 1 student_code code,upper(A.Name) Name ,upper(a.Father_Name) Father_Name, upper(a.Surname) Surname ,upper(b.GR_Number) GR_Number,Class_Name,
//batchcode,b.division,isnull(c.Term_FeeII,0) Term_FeeII,b.Roll_Number,
//case when Father_Mobile_number>9  then Father_Mobile_number else '' end 'Fatherno',
//case	 when Mother_Mobile_Number>9 then Mother_Mobile_Number else '' end 'Motherno',
//case	 when Self_Moblie_Number>9 then Self_Moblie_Number else '' end 'Selfno' 
// from tblstudentmaster a,tbladmissionfeemaster b,tblbatchmaster c where 
//convert(varchar,b.batch_code)=convert(varchar,c.batchcode)  
//and convert(varchar,student_code)=applicant_type and (b.acadmic_year={1} OR b.acadmic_year={1}-1)  and isnull(iscancelled,0)=0 {0}  order by  b.acadmic_year desc", condition, Convert.ToInt32(HttpContext.Current.Session["Year"])));

                if (dtadmission.Rows.Count > 0)
                {
                    foreach (DataRow row in dtadmission.Rows)
                    {
                        BusinessEntities bussiness = new BusinessEntities();
                        bussiness.StudentCode = Convert.ToString(row["code"]).ToLower();
                        bussiness.Name = Convert.ToString(row["Name"]);
                        bussiness.FatherName = Convert.ToString(row["Father_name"]);
                        bussiness.SurName = Convert.ToString(row["surname"]);

                        bussiness.GRNumber = Convert.ToString(row["GR_Number"]);
                        bussiness.strClass = Convert.ToString(row["class_Name"]);
                        bussiness.BatchCode = Convert.ToString(row["batchcode"]);
                        //bussiness.BatchID = Convert.ToInt32(row["batch_id"]);
                        bussiness.Division = Convert.ToString(row["division"]);
                        string sph = "", fph = "", mph = "", call = "";

                        sph = Convert.ToString(row["Selfno"] == "" ? "0" : row["Selfno"] == null ? "0" : row["Selfno"]);
                        fph = Convert.ToString(row["Fatherno"] == "" ? "0" : row["Fatherno"] == null ? "0" : row["Fatherno"]);
                        mph = Convert.ToString(row["Motherno"] == "" ? "0" : row["Motherno"] == null ? "0" : row["Motherno"]);

                        call = sph != "0" && fph != "0" && mph != "0" ? call = sph + "," + fph + "," + mph :
                               sph != "0" && fph != "0" && mph == "0" ? call = sph + "," + fph :
                               sph != "0" && fph == "0" && mph != "0" ? call = sph + "," + mph :
                               sph == "0" && fph != "0" && mph != "0" ? call = fph + "," + mph : sph;
                        bussiness.SelfMobile = call;
                        bussiness.RollNumber = Convert.ToInt32(row["Roll_Number"]);
                        //bussiness.BatchFor = Convert.ToString(row["batch_for"]);
                        string balance = operation.ExecuteScalar4Command(
                                         string.Format(@"select isnull(balance_amount,0)  from tblfeemaster
                                         where isbounced=1 and fee_type=6 and acadmic_year={0} and applicant_no={1}",
                                         Convert.ToInt32(HttpContext.Current.Session["Year"]), bussiness.StudentCode));
                        bussiness.BalanceFee = Convert.ToDecimal(balance == "" || balance == null ? "0" : balance);
                        ilist.Add(bussiness);

                    }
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
    public static string DelBookReceptCS(List<string> ilist)
    {
        OperationClass operationclass = new OperationClass();
        string strResult = "", result = "", val = "6";
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();
        try
        {
            string sql = string.Format(@"if exists(select * from tblfeemaster where Applicant_no={1} and fee_type=6 and 
Receipt_No={0} and Acadmic_Year={4}) begin delete from tblfeemaster where Receipt_No={0} and Applicant_no={1} and Acadmic_Year={4} 
and fee_type=6 select 100 end else begin  select 150 end", ilist[0], ilist[1], ilist[3],
            ilist[4], Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[5]);
            strResult = operationclass.ExecuteScalar4Command(sql);
            //}
        }
        catch (Exception ex)
        {

        }
        return strResult;
    }

    [WebMethod]
    public static List<BusinessEntities> GetBookType(string batchcode, string classname)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string selectstatment = "";
        OperationClass opration = new OperationClass();
        try
        {
            if (batchcode != "" && classname != "" && classname != "SELECT")
                selectstatment = string.Format(@"
select distinct a.Category_id,a.BookType,b.class_name from tblBookTypeMaster a,tblbooktypefeeMaster b,tblbatchmaster c 
where a.Category_id=b.booktypeid and ltrim(rtrim(b.class_name))=ltrim(rtrim(c.batch_for)) and b.batchcode=c.batchcode and
b.acadmic_year={0} and ltrim(rtrim(lower(b.batchcode)))='{2}' and ltrim(rtrim(b.class_name))=ltrim(rtrim('{1}'))",
               Convert.ToInt32(HttpContext.Current.Session["Year"]), classname, batchcode);
            else
                selectstatment = string.Format(@"
select distinct a.Category_id,a.BookType,b.class_name from tblBookTypeMaster a,tblbooktypefeeMaster b,tblbatchmaster c 
where a.Category_id=b.booktypeid and ltrim(rtrim(b.class_name))=ltrim(rtrim(c.batch_for)) and b.batchcode=c.batchcode and
b.acadmic_year={0}",
               Convert.ToInt32(HttpContext.Current.Session["Year"]), classname, batchcode);

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.BookType = Convert.ToString(rows["BookType"]).ToUpper();
                    business.ID = Convert.ToInt32(rows["Category_id"]);
                    ilist.Add(business);
                }
            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }


    [WebMethod]
    public static List<BusinessEntities> GetbookFees(string Batchcode, string Classname)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {

            DataTable dtadmission = operation.GetTable4Command(
                    string.Format(@"select b.Category_id,BookType,NewAmount from tblbooktypefeeMaster a, tblbooktypeMaster b 
where b.Category_id=a.BookTypeID and a.BatchCode='{0}' and a.Acadmic_Year={1} and Class_Name=LTRIM(RTRIM('{2}'))", Batchcode, Convert.ToInt32(HttpContext.Current.Session["Year"]), Classname));
            if (dtadmission.Rows.Count > 0)
            {
                foreach (DataRow row in dtadmission.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.ID = Convert.ToInt32(row["Category_id"]);
                    bussiness.Remark1 = Convert.ToString(row["BookType"]);
                    bussiness.Remark2 = Convert.ToString(row["NewAmount"]);

                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception ex)
        {
            return ilist;
        }
        return ilist;
    }

    [WebMethod]
    public static void addTOSessionMobile(string data, string Amount)
    {
        try
        {
            string SMSUSER = ConfigurationManager.AppSettings["SMSUSER"].ToString();//"signumitechnology123@gmail.com";// use sender’s email id here..

            string SMSPWD = ConfigurationManager.AppSettings["SMSPWD"].ToString(); //"signum123"; // sender password here…

            string username = ConfigurationManager.AppSettings["SMSID"].ToString();

            //string url = string.Format(@"http://mainadmin.dove-sms.com/sendsms.jsp?user=" + username + "&password=" + password + "&mobiles={0}&sms={1}&senderid=" + userid + "", txtContactNo.Text, txtmessage.Text);
            string msg1 = "Book Fee \n Thank you for payment of Rs." + Amount + "/- only";


            //msg1 = Regex.Replace(msg1, @"\r\n", @"%0A");
            string msg2 = "8652393360";

            msg2 = Regex.Replace(msg2, @"\r\n", @"%0A");
            msg2 = Regex.Replace(msg2, @" ", @"");
            string url = string.Format(@"http://sms1.businesslead.co.in:/sendSMS?username=Signum&message=" + msg1 + "&sendername=" + SMSUSER + "&smstype=TRANS&numbers=" + msg2 + "&apikey=f59a7478-c64e-4c16-b00e-8f156db38d39");

            //     string url = string.Format(@"http://mainadmin.dove-sms.com/sendsms.jsp?&username=" + SMSUSER + "&password=" + SMSPWD + "&sendername=" + username + "&mobileno=" + msg2 + "&message=" + msg1);
            //Response.Redirect(url);
            string msg;

            if ((!(string.IsNullOrEmpty(data))))
            {
                MakeRequest(url, out msg);

                if (msg == "")
                {

                    msg = "Message Send Sucessfully!!";
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("StartSending0", ex.Message);
        }
    }
    public static void MakeRequest(string url, out string msg)
    {
        // Stopwatch timer = new Stopwatch();
        msg = "";
        System.IO.StreamReader respBody = default(System.IO.StreamReader);
        System.Net.HttpWebRequest fr = default(System.Net.HttpWebRequest);
        string str = "";

        Xml xml = new Xml();

        fr = (System.Net.HttpWebRequest)System.Net.HttpWebRequest.Create(url);


        try
        {
            if ((fr.GetResponse().ContentLength > 0))
            {
                respBody = new System.IO.StreamReader(fr.GetResponse().GetResponseStream());
                while (!respBody.EndOfStream)
                {
                    str = respBody.ReadToEnd();

                }

                XmlDocument xdoc = new XmlDocument();
                xdoc.LoadXml(str);

                XmlNode MyNode = xdoc.SelectSingleNode("smslist/error/error-description");
                msg = MyNode.InnerXml;
                respBody.Close();
            }
            else
            {
                msg = "Error Please Enter Valid Phone number and Message";
            }


        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);

        }
    }


    [WebMethod]
    public static string getbankname()
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select bankid,bankname from tblbankname ");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }


}
