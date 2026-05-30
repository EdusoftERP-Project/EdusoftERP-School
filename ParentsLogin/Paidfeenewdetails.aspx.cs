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
using System.Text;
using System.IO;
using System.Globalization;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.html;
using iTextSharp.text.html.simpleparser;

public partial class ParentsLogin_Paidfeenewdetails : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (Session["StudentCode"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
        //    return;
        //}
        //if (Session["Acadmicyear"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
        //    return;
        //}
        HttpCookie motiCookie = Request.Cookies["myCookie"];
        if (motiCookie == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
        }
        else
        {
            string motiName = motiCookie["Studentname"].ToString();
            string AC = motiCookie["AC"].ToString();

            string moticode = motiCookie["StudentCode"].ToString();
            string moticlass = motiCookie["class"].ToString();
            string motibatch = motiCookie["batch"].ToString();
            string Year = motiCookie["Year"].ToString();
            string Sname = motiCookie["Sname"].ToString();
            string trust = motiCookie["trust"].ToString();

            //Yes userId is found. Mission accomplished.
            HttpContext.Current.Session["Studentname"] = motiName;
            HttpContext.Current.Session["UserName"] = motiName;
            HttpContext.Current.Session["acadmicyear"] = AC;

            HttpContext.Current.Session["StudentCode"] = moticode;
            HttpContext.Current.Session["class"] = moticlass;
            HttpContext.Current.Session["batch"] = motibatch;
            HttpContext.Current.Session["Year"] = Year;
            HttpContext.Current.Session["Sname"] = Sname;
            HttpContext.Current.Session["trust"] = trust;
        }
    }
    [WebMethod]
    public static List<BusinessEntities> FeeDetails()
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            //, string ReceiptNo, string AcadmicCode;
            string studentCode = Convert.ToString(HttpContext.Current.Session["StudentCode"]);
            string ReceiptNo = Convert.ToString(HttpContext.Current.Session["Receipt_No"]);
            string AcadmicCode = Convert.ToString(HttpContext.Current.Session["Year"]);
            string selectstatement = "";
            if (studentCode == "" || studentCode.ToUpper() == "NEW")
            {
                selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',a.roll_number 'Roll No',gr_number 'GR No',applicant_type Studentcode,
surname+' '+name+' '+father_name as 'Name',fee_paid 'Amount',acadmicyear 'Year',Discount_Fee,convert(varchar,a.Created_On,103) 'Date','AF' 'Fee Type',BatchCode,Roman_Keyword std,a.division,a.created_on,isnull(istransfer,0) istransfer,a.Acadmic_Year,No_Month_Fees 'noofmonth',1 Fee_Type,a.id,b.total_fee 'Total Fee',Discount_Fee 'Discount Amount',Cheque_DD_No 'Cheque No',isbounced 'Cheque Bounced',TrustDiscount 'IsDiscount' from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d
where a.batch_id=b.batch_id and a.Acadmic_Year = c.CompanyCode and fee_paid != '0.00'  and a.class_id=d.class_id and a.acadmic_year={0} and Receipt_No={1}
", Convert.ToInt32(HttpContext.Current.Session["Year"]), ReceiptNo);
            }
            else
            {
                selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',a.roll_number 'Roll No',gr_number 'GR No',applicant_type Studentcode,
surname+' '+name+' '+father_name as 'Name',
(isnull(Fee_Paid,0)-(ISNULL(uniform_fee,0)-(ISNULL(Book_fee,0)*ISNULL(noofbookset,0)))) 'Amount',
acadmicyear 'Year',convert(varchar,a.Created_On,103) 'Date',
case when isnull(isdiscount,0)=0 then 'AF'when isnull(isdiscount,0)=1 then 'RTE' end 'Fee Type',
b.BatchCode,Roman_Keyword std,a.division,a.created_on,isnull(istransfer,0) istransfer,a.Acadmic_Year,
isnull(No_Month_Fees,0) 'noofmonth',1 Fee_Type,a.id,a.total_fee 'Total Fee',Discount_Fee 'Discount Amount',
Cheque_DD_No collate database_default 'Cheque No',Isbounced 'Cheque Bounced',TrustDiscount 'Isdiscount',isnull(isdiscount,0) 'discnt', isnull(a.paymentmode,1) paymentmode
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d
where a.batch_code=b.batchcode and a.Acadmic_Year = c.CompanyCode  and a.class_name=d.class_name and a.acadmic_year={0} and applicant_type='{1}' and batch_for=a.class_name
union all
select distinct a.Receipt_No 'Receipt No',a.roll_number 'Roll No',a.gr_number 'GR No',
convert(varchar,applicant_no) Studentcode,b.surname+' '+b.Name+' '+b.father_name as 'Name',
receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,103) 'Date',
case
	 when Fee_Type=5 then 'UF' 
	 when Fee_Type=6 then 'BKF' 
	 when Fee_Type=7 then 'ADF'
	 when Fee_Type=3 then 'Computer'
     when Fee_Type=9 then 'Fee' 
     when Fee_Type=10 then 'DF' 
     when Fee_Type=11 then 'BF' 
        when Fee_Type=13 then 'EF'
     when Fee_Type=14 then 'OF' 
END	 'Fee Type',c.BatchCode,Roman_Keyword std,upper(a.division),a.created_on, 0 istransfer,
a.Acadmic_Year,isnull(a.No_month_fees,0) 'noofmonth',Fee_Type,a.id,f.total_fee 'Total Fee',0 as 'Discount Amount',
a.Cheque_DD_No collate database_default 'Cheque No',isnull(a.isbounced,0) 'Cheque Bounced',0 'Isdiscount',0 'discnt',isnull(a.paymentmode,1) paymentmode 
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e,tbladmissionfeemaster f
where Fee_Type!=2 and Fee_Type!=10 and Fee_Type!=7 and Fee_Type!=11 and Fee_Type!=14 
and a.applicant_no =convert(varchar, b.Student_Code) and a.batch_code = c.batchcode
 and a.Acadmic_Year=f.Acadmic_Year and a.Applicant_No=f.Applicant_type and   f.Applicant_type =convert(varchar, a.Applicant_No) and  f.Applicant_type!='NEW' and 
a.Acadmic_Year=d.CompanyCode  and a.class_id=e.class_name and a.acadmic_year={0} and applicant_no='{1}'  and batch_for=e.class_name  
  order by a.Created_On asc ", AcadmicCode, studentCode);
            }
            DataTable dtfees = operation.GetTable4Command(selectstatement);
            DataTable dtincome = new DataTable();
            dtincome.Columns.Add("SrNo");

            dtincome.Columns.Add("Total");
            dtincome.Columns.Add("DiscountAmount");
            dtincome.Columns.Add("TotalAmount");
            dtincome.Columns.Add("ReceivedAmount");
            dtincome.Columns.Add("PaymentMode");
            dtincome.Columns.Add("Date");
            dtincome.Columns.Add("ReceiptNo");
            dtincome.Columns.Add("Type");
            dtincome.Columns.Add("Month");
            dtincome.Columns.Add("Balance");
            //dtincome.Columns.Add("Mode");
            int cnt = 1;
            if (dtfees.Rows.Count > 0)
            {
                HttpContext.Current.Session["dt"] = dtfees;
                int count = 1;
                decimal totalAmount = 0, discountamount = 0, balanceamount = 0, balanceamount2 = 0, balanceamount3 = 0;
                int Bounced = 0;
                decimal balanceamount1 = 0;
                BusinessEntities bussiness = null;
                for (int j = 0; j < dtfees.Rows.Count; j++)
                {
                    bussiness = new BusinessEntities();
                    bussiness.SrNo = count;
                    bussiness.Date = Convert.ToString(dtfees.Rows[j]["date"]);
                    string acadmicyear = Convert.ToString(dtfees.Rows[j]["year"]).ToUpper();
                    bussiness.Remarks = Convert.ToString(dtfees.Rows[j]["fee type"]);

                    if (j == 0)
                        bussiness.Acadmicyear = acadmicyear;
                    else if (acadmicyear == (Convert.ToString(dtfees.Rows[j - 1]["year"]).ToUpper()))
                        bussiness.Acadmicyear = "-";
                    else
                        bussiness.Acadmicyear = acadmicyear;
                    bussiness.ReceiptNo = Convert.ToInt32(dtfees.Rows[j]["receipt no"]);
                    string div = Convert.ToString(dtfees.Rows[j]["division"]) == "" ? Convert.ToString(dtfees.Rows[j]["std"]) : Convert.ToString(dtfees.Rows[j]["std"]) + "/" + Convert.ToString(dtfees.Rows[j]["division"]);

                    if (j == 0)
                        bussiness.strClass = div;
                    else if (div.Trim() == (Convert.ToString(dtfees.Rows[j - 1]["division"]) == "" ? Convert.ToString(dtfees.Rows[j - 1]["std"]) : Convert.ToString(dtfees.Rows[j - 1]["std"]) + "/" + Convert.ToString(dtfees.Rows[j - 1]["division"])).Trim())
                        bussiness.strClass = "-";
                    else
                        bussiness.strClass = div;
                    bussiness.BatchCode = Convert.ToString(dtfees.Rows[j]["BatchCode"]);
                    string rollno = Convert.ToString(dtfees.Rows[j]["Roll No"]);

                    if (j == 0)
                        bussiness.GRNumber = rollno;
                    else if (rollno == Convert.ToString(dtfees.Rows[j - 1]["Roll No"]))
                        bussiness.GRNumber = "-";
                    else
                        bussiness.GRNumber = rollno;

                    decimal totalyearlyfees = Convert.ToDecimal(Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["Total Fee"])));
                    if (j == 0)
                        bussiness.TotalFeeNEW = totalyearlyfees;
                    else if (totalyearlyfees == Convert.ToDecimal(Convert.ToString(dtfees.Rows[j - 1]["Total Fee"])))
                        bussiness.TotalFeeNEW = 0;
                    else
                        bussiness.TotalFeeNEW = totalyearlyfees;

                    string name = Convert.ToString(dtfees.Rows[j]["Name"]).ToUpper();
                    if (j == 0)
                        bussiness.Name = name;
                    else if (name == (Convert.ToString(dtfees.Rows[j - 1]["Name"]).ToUpper()))
                        bussiness.Name = "-";
                    else
                        bussiness.Name = name;
                    string studentcode = Convert.ToString(dtfees.Rows[j]["studentcode"]).ToUpper();

                    if (j == 0)
                        bussiness.StudentCode = studentcode;
                    else if (studentcode == (Convert.ToString(dtfees.Rows[j]["studentcode"]).ToUpper()))
                        bussiness.StudentCode = "-";
                    else
                        bussiness.StudentCode = studentcode;
                    string Month = ""; string ChequeNumber = "0"; int ChequeNo = 0;
                    if (Convert.ToInt32(dtfees.Rows[j]["discnt"]) != 1)
                    {
                        bussiness.PaidFee = Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["amount"]) == "" ? "0.00" : dtfees.Rows[j]["amount"]);
                        totalAmount += Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["amount"]) == "" ? "0.00" : dtfees.Rows[j]["amount"]);
                        discountamount = totalyearlyfees - (Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["Discount Amount"])));
                        decimal discountamount2 = discountamount;
                        decimal discountamount1 = discountamount;

                        if (j == 0)
                            bussiness.Amount = discountamount;
                        else if (discountamount == discountamount1)
                            bussiness.Amount = 0;
                        else
                            bussiness.Amount = discountamount;
                        decimal discount = Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["Discount Amount"]));

                        if (j == 0)
                            bussiness.DiscountFee = discount;
                        else if (discount == Convert.ToDecimal(Convert.ToString(dtfees.Rows[j - 1]["Discount Amount"])))
                            bussiness.DiscountFee = 0;
                        else
                            bussiness.DiscountFee = discount;

                        if (Convert.ToInt32(dtfees.Rows[j]["Isdiscount"]) == 1 || Convert.ToInt32(dtfees.Rows[j]["Isdiscount"]) == 2)
                        {
                            balanceamount = totalyearlyfees - (Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["Discount Amount"]))) - totalAmount;
                            balanceamount1 = balanceamount;
                        }
                        else
                        {
                            if (Convert.ToString(dtfees.Rows[j]["Fee Type"]) == "AF")
                            {
                                balanceamount = discountamount - Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["amount"]) == "" ? "0.00" : dtfees.Rows[j]["amount"]);
                            }
                            else if (Convert.ToString(dtfees.Rows[j]["Fee Type"]) == "Computer")
                            {
                                balanceamount = Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["amount"]) == "" ? "0.00" : dtfees.Rows[j]["amount"]) - balanceamount1;//Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["Total Fee"]))-totalAmount
                            }
                            else
                            {
                                balanceamount = balanceamount1 -Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["amount"]) == "" ? "0.00" : dtfees.Rows[j]["amount"]);//Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["Total Fee"]))-totalAmount
                            }
                            balanceamount1 = balanceamount;
                        }
                        bussiness.BalanceFee = balanceamount;

                         ChequeNo = Convert.ToInt32(Convert.ToString(dtfees.Rows[j]["paymentmode"] == "" ? "0" : dtfees.Rows[j]["paymentmode"]));

                        ChequeNumber = Convert.ToString(Convert.ToString(dtfees.Rows[j]["Cheque No"] == "" ? "0" : dtfees.Rows[j]["Cheque No"]));
                        bussiness.DueDate = ChequeNumber;
                        if (Convert.ToString(dtfees.Rows[j]["Cheque Bounced"]).ToLower() == "true")
                            Bounced = 1;
                        else
                            Bounced = 0;

                        if (Bounced == 1)
                        {
                            bussiness.Category = "CHEQUE BOUNCED" + "-" + ChequeNumber;
                            bussiness.BalanceFee = balanceamount1 + Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["amount"]) == "" ? "0.00" : dtfees.Rows[j]["amount"]) + 500;
                            balanceamount1 = balanceamount1 + Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["amount"]) == "" ? "0.00" : dtfees.Rows[j]["amount"]) + 500;

                        }
                        else if (ChequeNo == 1)
                            bussiness.Category = "CASH";
                        else if (ChequeNo == 2)
                            bussiness.Category = "CHEQUE" + "-" + ChequeNumber;
                        else
                            bussiness.Category = "ONLINE" + "-" + ChequeNumber;
                        bussiness.TotalFee = totalAmount;

                        #region //1
                        if (Convert.ToString(dtfees.Rows[j]["fee_type"]) == "1")
                        {
                            Int32 intMonth = Convert.ToInt32(Convert.ToString(dtfees.Rows[j]["noofmonth"]) == "" ? "0" : Convert.ToString(dtfees.Rows[j]["noofmonth"]));
                            Month = operation.GetMonth(6);
                            for (int i = 0; i < intMonth; i++)
                            {
                                if (i == intMonth - 1)
                                    if (intMonth < 6)
                                    {
                                        if ((i + 6) != 6)
                                            Month = Month + "-" + operation.GetMonth(i + 6);
                                    }
                                    else
                                        Month = Month + "-" + operation.GetMonth(i - 6);
                            }
                        }
                        #endregion
                        #region //5
                        else if (Convert.ToString(dtfees.Rows[j]["fee_type"]) == "3")
                        {
                            string previousmonth = operation.ExecuteScalar4Command(
    string.Format(@"select isnull(No_Month_Fees,0)
 from tblstudentmaster a,tbladmissionfeemaster b,tblbatchmaster c where b.batch_code=c.batchcode and convert(varchar,student_code)=applicant_type and ispassed=0 and b.acadmic_year={1} and  student_code={0}", dtfees.Rows[j]["studentcode"], Convert.ToInt32(HttpContext.Current.Session["Year"])));
                            string previousmonth1 = operation.ExecuteScalar4Command(
    string.Format(@"select isnull(c.Noofcomputermonth,0)
 from tblstudentmaster a,tbladmissionfeemaster b,tblbatchmaster c where b.batch_code=c.batchcode and convert(varchar,student_code)=applicant_type and ispassed=0 and b.acadmic_year={1}  and student_code={0}", dtfees.Rows[j]["studentcode"], Convert.ToInt32(HttpContext.Current.Session["Year"])));

                            Int32 CMonth = Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + Convert.ToInt32(previousmonth1 == "" ? "0" : previousmonth1);

                            string NoofMonth_fee = operation.ExecuteScalar4Command(
        string.Format(@"select sum(Nofocompmonth)from tblfeemaster where applicant_no='{0}' and fee_type=3 and acadmic_year={1} and id<={2}", dtfees.Rows[j]["studentcode"], Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtfees.Rows[j]["Id"])));
                            Int32 NMonth = Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee);

                            Int32 PMonth = CMonth + NMonth;

                            Int32 intMonth = PMonth + Convert.ToInt32(Convert.ToString(dtfees.Rows[j]["noofmonth"]) == "" ? "0" : Convert.ToString(dtfees.Rows[j]["noofmonth"]));

                            if (intMonth <= 6)
                            {
                                Month = operation.GetMonth(PMonth + 6);
                                if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1)) != PMonth + 6)
                                    Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1);
                            }
                            else
                            {
                                intMonth = PMonth + 6;
                                if (intMonth <= 6)
                                {
                                    Month = operation.GetMonth(PMonth + 6);
                                    if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1)) != PMonth + 6)
                                        Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1);
                                }
                                else
                                {
                                    Month = operation.GetMonth(intMonth);
                                    int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])));
                                    for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
                                    {
                                        if (i == (MonthNew + intMonth) - 1)
                                        {
                                            if (i > 12)
                                                Month = Month + "-" + operation.GetMonth(i - 12);
                                            else
                                                Month = Month + "-" + operation.GetMonth(i);

                                        }
                                    }
                                }
                            }
                        }
                        #endregion
                        #region //9
                        else if (Convert.ToString(dtfees.Rows[j]["fee_type"]) == "9")
                        {
                            string previousmonth = operation.ExecuteScalar4Command(
    string.Format(@"select isnull(No_Month_Fees,0)
 from tblstudentmaster a,tbladmissionfeemaster b,tblbatchmaster c where b.batch_code=c.batchcode and convert(varchar,student_code)=applicant_type and ispassed=0 and b.acadmic_year={1} and student_code={0}", dtfees.Rows[j]["studentcode"], Convert.ToInt32(HttpContext.Current.Session["Year"])));


                            string NoofMonth_fee = operation.ExecuteScalar4Command(
        string.Format(@"select sum(No_Month_Fees)from tblfeemaster where applicant_no='{0}' and fee_type=9 and acadmic_year={1} and id<{2}", dtfees.Rows[j]["studentcode"], Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtfees.Rows[j]["Id"])));
                            Int32 NMonth = Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee);

                            Int32 PMonth = Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + NMonth;

                            Int32 intMonth = PMonth + Convert.ToInt32(Convert.ToString(dtfees.Rows[j]["noofmonth"]) == "" ? "0" : Convert.ToString(dtfees.Rows[j]["noofmonth"]));

                            if (intMonth <= 6)
                            {
                                Month = operation.GetMonth(PMonth + 6);
                                if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1)) != PMonth + 6)
                                    Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1);
                            }
                            else
                            {
                                intMonth = PMonth + 6;
                                if (intMonth <= 6)
                                {
                                    Month = operation.GetMonth(PMonth + 6);
                                    if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1)) != PMonth + 6)
                                        Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1);
                                }
                                else
                                {
                                    Month = operation.GetMonth(intMonth);
                                    int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])));
                                    for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
                                    {
                                        if (i == (MonthNew + intMonth) - 1)
                                        {
                                            if (i > 12)
                                                Month = Month + "-" + operation.GetMonth(i - 12);
                                            else
                                                Month = Month + "-" + operation.GetMonth(i);

                                        }
                                    }
                                }
                            }
                        }
                        #endregion
                        #region //10
                        else if (Convert.ToString(dtfees.Rows[j]["fee_type"]) == "10")
                        {
                            string NoofMonth_fee = operation.ExecuteScalar4Command(
        string.Format(@"select sum(No_Month_Fees)from tblfeemaster where applicant_no='{0}' and fee_type=10 and acadmic_year={1} and id<{2}", dtfees.Rows[j]["studentcode"], Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtfees.Rows[j]["Id"])));

                            Int32 NMonth = Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee);

                            Int32 PMonth = NMonth;

                            Int32 intMonth = PMonth + Convert.ToInt32(Convert.ToString(dtfees.Rows[j]["noofmonth"]) == "" ? "0" : Convert.ToString(dtfees.Rows[j]["noofmonth"]));

                            if (intMonth <= 6)
                            {
                                Month = operation.GetMonth(PMonth + 6);
                                if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1)) != PMonth + 6)
                                    Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1);
                            }
                            else
                            {
                                intMonth = PMonth + 6;
                                if (intMonth <= 6)
                                {
                                    Month = operation.GetMonth(PMonth + 6);
                                    if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1)) != PMonth + 6)
                                        Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1);
                                }
                                else
                                {
                                    Month = operation.GetMonth(intMonth);
                                    int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])));
                                    for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
                                    {
                                        if (i == (MonthNew + intMonth) - 1)
                                        {
                                            if (i > 12)
                                                Month = Month + "-" + operation.GetMonth(i - 12);
                                            else
                                                Month = Month + "-" + operation.GetMonth(i);

                                        }
                                    }
                                }
                            }
                        }
                        #endregion
                        #region //11
                        else if (Convert.ToString(dtfees.Rows[j]["fee_type"]) == "11")
                        {
                            string NoofMonth_fee = operation.ExecuteScalar4Command(
        string.Format(@"select sum(No_Month_Fees)from tblfeemaster where applicant_no='{0}' and fee_type=11 and acadmic_year={1} and id<{2}", dtfees.Rows[j]["studentcode"], Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtfees.Rows[j]["Id"])));
                            Int32 NMonth = Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee);

                            Int32 PMonth = NMonth;

                            Int32 intMonth = PMonth + Convert.ToInt32(Convert.ToString(dtfees.Rows[j]["noofmonth"]) == "" ? "0" : Convert.ToString(dtfees.Rows[j]["noofmonth"]));

                            if (intMonth <= 6)
                            {
                                Month = operation.GetMonth(PMonth + 6);
                                if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1)) != PMonth + 6)
                                    Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1);
                            }
                            else
                            {
                                intMonth = PMonth + 6;
                                if (intMonth <= 6)
                                {
                                    Month = operation.GetMonth(PMonth + 6);
                                    if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1)) != PMonth + 6)
                                        Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1);
                                }
                                else
                                {
                                    Month = operation.GetMonth(intMonth);
                                    int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])));
                                    for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
                                    {
                                        if (i == (MonthNew + intMonth) - 1)
                                        {
                                            if (i > 12)
                                                Month = Month + "-" + operation.GetMonth(i - 12);
                                            else
                                                Month = Month + "-" + operation.GetMonth(i);

                                        }
                                    }
                                }
                            }
                        }
                        #endregion
                        #region //12
                        else if (Convert.ToString(dtfees.Rows[j]["fee_type"]) == "12")
                        {
                            string NoofMonth_fee = operation.ExecuteScalar4Command(
        string.Format(@"select sum(No_Month_Fees)from tblfeemaster where applicant_no='{0}' and fee_type=12 and acadmic_year={1} and id<{2}", dtfees.Rows[j]["studentcode"], Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtfees.Rows[j]["Id"])));

                            Int32 NMonth = Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee);

                            Int32 PMonth = NMonth;

                            Int32 intMonth = PMonth + Convert.ToInt32(Convert.ToString(dtfees.Rows[j]["noofmonth"]) == "" ? "0" : Convert.ToString(dtfees.Rows[j]["noofmonth"]));

                            if (intMonth <= 6)
                            {
                                Month = operation.GetMonth(PMonth + 6);
                                if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1)) != PMonth + 6)
                                    Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1);
                            }
                            else
                            {
                                intMonth = PMonth + 6;
                                if (intMonth <= 6)
                                {
                                    Month = operation.GetMonth(PMonth + 6);
                                    if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1)) != PMonth + 6)
                                        Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1);
                                }
                                else
                                {
                                    Month = operation.GetMonth(intMonth);
                                    int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])));
                                    for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
                                    {
                                        if (i == (MonthNew + intMonth) - 1)
                                        {
                                            if (i > 12)
                                                Month = Month + "-" + operation.GetMonth(i - 12);
                                            else
                                                Month = Month + "-" + operation.GetMonth(i);
                                        }
                                    }
                                }
                            }
                        }
                        #endregion
                        bussiness.Remark1 = Month.ToUpper();
                    }
                    else
                    {
                        bussiness.PaidFee = 0; bussiness.BalanceFee = 0;
                        bussiness.Remark1 = ""; bussiness.Category = "";
                    }
                    ilist.Add(bussiness);
                    HttpContext.Current.Session["StudentName"] = Convert.ToString(dtfees.Rows[j]["Name"]).ToUpper();
                    HttpContext.Current.Session["Standard"] = Convert.ToString(dtfees.Rows[j]["division"]) == "" ? Convert.ToString(dtfees.Rows[j]["std"]) : Convert.ToString(dtfees.Rows[j]["std"]) + "/" + Convert.ToString(dtfees.Rows[j]["division"]); ;
                    HttpContext.Current.Session["RollNo"] = Convert.ToString(dtfees.Rows[j]["Roll No"]);
                    HttpContext.Current.Session["Acadmicyear"] = Convert.ToString(dtfees.Rows[j]["year"]).ToUpper();
                    HttpContext.Current.Session["StudentCode"] = Convert.ToString(dtfees.Rows[j]["studentcode"]).ToUpper();
                    try
                    {
                        DataRow dr1 = dtincome.NewRow();
                        dr1["SRNo"] = count;
                        decimal totalyearlyfees1 = Convert.ToDecimal(Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["Total Fee"])));
                        if (j == 0)
                            dr1["Total"] = totalyearlyfees1;
                        else if (totalyearlyfees1 == Convert.ToDecimal(Convert.ToString(dtfees.Rows[j - 1]["Total Fee"])))
                            dr1["Total"] = "";
                        else
                            dr1["Total"] = totalyearlyfees1;
                        dr1["Date"] = Convert.ToString(dtfees.Rows[j]["date"]);
                        dr1["ReceiptNo"] = Convert.ToInt32(dtfees.Rows[j]["receipt no"]);

                        if (Convert.ToInt32(dtfees.Rows[j]["discnt"]) != 1)
                        {
                            decimal discount2 = Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["Discount Amount"]));
                            if (j == 0)
                                dr1["DiscountAmount"] = discount2;
                            else if (discount2 == Convert.ToDecimal(Convert.ToString(dtfees.Rows[j - 1]["Discount Amount"])))
                                dr1["DiscountAmount"] = "";
                            else
                                dr1["DiscountAmount"] = discount2;
                            decimal discountamount3 = totalyearlyfees1 - (Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["Discount Amount"])));
                            decimal discountamount5 = discountamount3;
                            decimal discountamount4 = discountamount3;
                            if (j == 0)
                                dr1["TotalAmount"] = discountamount3;
                            else if (discountamount3 == discountamount4)
                                dr1["TotalAmount"] = "";
                            else
                                dr1["TotalAmount"] = discountamount3;

                            dr1["ReceivedAmount"] = Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["amount"]) == "" ? "0.00" : dtfees.Rows[j]["amount"]);

                            if (Convert.ToInt32(dtfees.Rows[j]["Isdiscount"]) == 1 || Convert.ToInt32(dtfees.Rows[j]["Isdiscount"]) == 2)
                            {
                                balanceamount2 = totalyearlyfees1 - (Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["Discount Amount"]))) - totalAmount;
                                balanceamount3 = balanceamount2;
                            }
                            else
                            {
                                if (Convert.ToString(dtfees.Rows[j]["Fee Type"]) == "AF")
                                    balanceamount2 = discountamount3 - Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["amount"]) == "" ? "0.00" : dtfees.Rows[j]["amount"]);
                                else
                                    balanceamount2 = balanceamount3 - Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["amount"]) == "" ? "0.00" : dtfees.Rows[j]["amount"]);//Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["Total Fee"]))-totalAmount
                                balanceamount3 = balanceamount2;
                            }
                            dr1["Balance"] = balanceamount2;

                          //  int chequNo = Convert.ToInt32(Convert.ToString(dtfees.Rows[j]["Cheque No"] == "" ? "0" : dtfees.Rows[j]["Cheque No"]));
                            int chequNo = Convert.ToInt32(Convert.ToString(dtfees.Rows[j]["paymentmode"] == "" ? "0" : dtfees.Rows[j]["paymentmode"]));
                         //   string ChequeNumber1 = Convert.ToString(Convert.ToString(dtfees.Rows[j]["Cheque No"] == "" ? "0" : dtfees.Rows[j]["Mode"]));
                           // dr1["Mode"] = balanceamount2;
                            if (Convert.ToString(dtfees.Rows[j]["Cheque Bounced"]).ToLower() == "true")
                                Bounced = 1;
                            else
                                Bounced = 0;

                            if (Bounced == 1)
                            {
                                dr1["PaymentMode"] = "CHEQUE BOUNCED" + "-" + ChequeNumber;
                                dr1["Balance"] = balanceamount3 + Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["amount"]) == "" ? "0.00" : dtfees.Rows[j]["amount"]) + 500;
                                balanceamount3 = balanceamount3 + Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["amount"]) == "" ? "0.00" : dtfees.Rows[j]["amount"]) + 500;

                            }
                            else if (chequNo ==1)
                                dr1["PaymentMode"] = "CASH";
                            else if (chequNo==2)
                                dr1["PaymentMode"] = "CHEQUE" + "-" + ChequeNumber;
                            else
                                dr1["PaymentMode"] = "Online" + "-" + ChequeNumber;

                            dr1["Type"] = Convert.ToString(dtfees.Rows[j]["fee type"]);
                            dr1["Month"] = Month.ToUpper();
                        }
                        else
                        {
                            dr1["DiscountAmount"] = 0; dr1["PaymentMode"] = "";
                            dr1["ReceivedAmount"] = 0; dr1["Balance"] = "";
                            dr1["Balance"] = 0;
                            dr1["Type"] = "RTE";
                            dr1["Month"] = 0;

                        }
                        dtincome.Rows.Add(dr1);
                    }
                    catch (Exception ex)
                    {
                    }
                    count++;

                }
            }
            HttpContext.Current.Session["FeeDetails1"] = dtincome;
        }

        catch (Exception)
        {
            return null;
        }
        return ilist;
    }
    [WebMethod]
    public static List<BusinessEntities> AdditionalFeeDetails()
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string studentCode = Convert.ToString(HttpContext.Current.Session["StudentCode"]);
            string ReceiptNo = Convert.ToString(HttpContext.Current.Session["Receipt_No"]);
            string AcadmicCode = Convert.ToString(HttpContext.Current.Session["Year"]);
            string selectstatement = "";
            if (studentCode == "" || studentCode.ToUpper() == "NEW")
            {
                selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',a.roll_number 'Roll No',gr_number 'GR No',applicant_type Studentcode,
surname+' '+name+' '+father_name as 'Name',fee_paid 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,103) 'Date','AF' 'Fee Type',BatchCode,Roman_Keyword std,a.division,a.created_on,isnull(istransfer,0) istransfer,a.Acadmic_Year,No_Month_Fees 'noofmonth',1 Fee_Type,a.id,b.total_fee 'Total Fee' from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d
where a.batch_id=b.batch_id and a.Acadmic_Year = c.CompanyCode and fee_paid != '0.00' and a.class_id=d.class_id and a.acadmic_year={0} and Receipt_No={1}
", Convert.ToInt32(HttpContext.Current.Session["Year"]), ReceiptNo);
            }
            else
            {
                selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',a.roll_number 'Roll No',a.gr_number 'GR No',convert(varchar,applicant_no) Studentcode,surname+' '+name+' '+father_name as 'Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,103) 'Date',
case when Fee_Type=2 then 'TF' 
	 when Fee_Type=3 then 'ITF' 
	 when Fee_Type=4 then 'TRF' 
	 when Fee_Type=5 then 'UF' 
	 when Fee_Type=6 then 'BOF' 
	 when Fee_Type=7 then 'MISF'
     when Fee_Type=8 then 'TF'
     when Fee_Type=9 then 'TUF' 
     when Fee_Type=10 then 'DF' 
     when Fee_Type=11 then 'BUF' 
     when Fee_Type=12 then 'IF' 
     when Fee_Type=14 then 'OF'
END	 'Fee Type',c.BatchCode,Roman_Keyword std,upper(a.division) 'division',a.created_on, 0 istransfer,a.Acadmic_Year,isnull(No_month_fees,0) 'noofmonth',Fee_Type,a.id,c.total_fee 'Total Fee' 
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where Fee_Type!=2 and Fee_Type!=3 and Fee_Type!=11 and Fee_Type!=4 and Fee_Type!=5 and Fee_Type!=6 and Fee_Type!=8 and Fee_Type!=9 and Fee_Type!=13 and Fee_Type!=12 and a.applicant_no =convert(varchar, b.Student_Code) and a.batch_code = c.batchcode and a.Acadmic_Year=d.CompanyCode  and a.class_id=e.class_name and c.acadmic_year={0} and applicant_no='{1}'  and batch_for=e.class_name  
  order by a.Created_On asc ", AcadmicCode, studentCode);
            }
            DataTable dtfees = operation.GetTable4Command(selectstatement);
            //DataSet ds1 = new DataSet();
            //ds1 = new AdditionalFeeDetails();
            DataTable dtExpence = new DataTable();
            dtExpence.Columns.Add("SrNo");
            //dtExpence.Columns.Add("Standard");
            //dtExpence.Columns.Add("RollNo");
            //dtExpence.Columns.Add("StudentCode");
            //dtExpence.Columns.Add("Name");
            dtExpence.Columns.Add("ReceivedAmount");
            dtExpence.Columns.Add("Date");
            dtExpence.Columns.Add("ReceiptNo");
            dtExpence.Columns.Add("Type");
            int cnt = 1;
            if (dtfees.Rows.Count > 0)
            {
                // save datatable for download
                HttpContext.Current.Session["dt"] = dtfees;
                // operation.createhtml(dtfees, "DailyCollectionRegister", "Daily Collection Receipt Register");
                int count = 1;
                decimal totalAmount1 = 0;
                BusinessEntities bussiness = null;
                for (int j = 0; j < dtfees.Rows.Count; j++)//(DataRow dtfees.Rows[j] in dtfees.Rows)
                {
                    bussiness = new BusinessEntities();
                    bussiness.SrNo = count;
                    bussiness.Date = Convert.ToString(dtfees.Rows[j]["date"]);
                    string acadmicyear = Convert.ToString(dtfees.Rows[j]["year"]).ToUpper();
                    if (j == 0)
                        bussiness.Acadmicyear = acadmicyear;
                    else if (acadmicyear == (Convert.ToString(dtfees.Rows[j - 1]["year"]).ToUpper()))
                    {
                        bussiness.Acadmicyear = "-";
                    }
                    else
                        bussiness.Acadmicyear = acadmicyear;
                    //bussiness.Acadmicyear = Convert.ToString(dtfees.Rows[j]["year"]).ToUpper();
                    bussiness.ReceiptNo = Convert.ToInt32(dtfees.Rows[j]["receipt no"]);
                    string div = Convert.ToString(dtfees.Rows[j]["division"]) == "" ? Convert.ToString(dtfees.Rows[j]["std"]) : Convert.ToString(dtfees.Rows[j]["std"]) + "/" + Convert.ToString(dtfees.Rows[j]["division"]);
                    if (j == 0)
                        bussiness.strClass = div;// Convert.ToString(dtfees.Rows[j]["division"]) == "" ? Convert.ToString(dtfees.Rows[j]["std"]) : Convert.ToString(dtfees.Rows[j]["std"]) + "/" + Convert.ToString(dtfees.Rows[j]["division"]);
                    else if (div.Trim() == (Convert.ToString(dtfees.Rows[j - 1]["division"]) == "" ? Convert.ToString(dtfees.Rows[j - 1]["std"]) : Convert.ToString(dtfees.Rows[j - 1]["std"]) + "/" + Convert.ToString(dtfees.Rows[j - 1]["division"])).Trim())
                    {
                        bussiness.strClass = "-";
                    }
                    else
                        bussiness.strClass = div;
                    bussiness.BatchCode = Convert.ToString(dtfees.Rows[j]["BatchCode"]);
                    string rollno = Convert.ToString(dtfees.Rows[j]["Roll No"]);
                    if (j == 0)
                        bussiness.GRNumber = rollno;
                    else if (rollno == Convert.ToString(dtfees.Rows[j - 1]["Roll No"]))
                    {
                        bussiness.GRNumber = "-";
                    }
                    else
                        bussiness.GRNumber = rollno;
                    //bussiness.GRNumber = Convert.ToString(dtfees.Rows[j]["Roll No"]);
                    //decimal totalyearlyfees = Convert.ToDecimal(Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["Total Fee"])));
                    //if (j == 0)
                    //    bussiness.TotalFeeNEW = totalyearlyfees;
                    //else if (totalyearlyfees == Convert.ToDecimal(Convert.ToString(dtfees.Rows[j - 1]["Total Fee"])))
                    //{
                    //    bussiness.TotalFeeNEW = 0;
                    //}
                    //else
                    //    bussiness.TotalFeeNEW = totalyearlyfees;

                    //bussiness.TotalFeeNEW =Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["Total Fee"]));
                    bussiness.PaidFee = Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["amount"]) == "" ? "0.00" : dtfees.Rows[j]["amount"]);
                    totalAmount1 += Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["amount"]) == "" ? "0.00" : dtfees.Rows[j]["amount"]);
                    //bussiness.RefundFee = totalAmount1;
                    //bussiness.BalanceFee = Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["Total Fee"])) - totalAmount; ;
                    string name = Convert.ToString(dtfees.Rows[j]["Name"]).ToUpper();
                    //bussiness.Name = Convert.ToString(dtfees.Rows[j]["Name"]).ToUpper();
                    if (j == 0)
                        bussiness.Name = name;
                    else if (name == (Convert.ToString(dtfees.Rows[j - 1]["Name"]).ToUpper()))
                    {
                        bussiness.Name = "-";
                    }
                    else
                        bussiness.Name = name;
                    string studentcode = Convert.ToString(dtfees.Rows[j]["studentcode"]).ToUpper();
                    if (j == 0)
                        bussiness.StudentCode = studentcode;
                    else if (studentcode == (Convert.ToString(dtfees.Rows[j]["studentcode"]).ToUpper()))
                    {
                        bussiness.StudentCode = "-";
                    }
                    else
                        bussiness.StudentCode = studentcode;

                    bussiness.Remarks = Convert.ToString(dtfees.Rows[j]["fee type"]);
                    bussiness.TotalFee = totalAmount1;
                    //get month 
                    string Month = "";

                    if (Convert.ToString(dtfees.Rows[j]["fee_type"]) == "10")
                    {

                        string NoofMonth_fee = operation.ExecuteScalar4Command(
    string.Format(@"select sum(No_Month_Fees)from tblfeemaster where applicant_no='{0}' and fee_type=10 and acadmic_year={1} and id<{2}", dtfees.Rows[j]["studentcode"], Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtfees.Rows[j]["Id"])));

                        Int32 NMonth = Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee);


                        Int32 PMonth = NMonth;


                        Int32 intMonth = PMonth + Convert.ToInt32(Convert.ToString(dtfees.Rows[j]["noofmonth"]) == "" ? "0" : Convert.ToString(dtfees.Rows[j]["noofmonth"]));


                        if (intMonth <= 6)
                        {
                            Month = operation.GetMonth(PMonth + 6);
                            if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1)) != PMonth + 6)
                                Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1);

                            // Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(dtfees.Rows[j]["noofmonth"]) == "0" ? "0" : Convert.ToString(dtfees.Rows[j]["noofmonth"])) - 1);
                        }
                        else
                        {
                            intMonth = PMonth + 6;
                            if (intMonth <= 6)
                            {
                                Month = operation.GetMonth(PMonth + 6);
                                if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1)) != PMonth + 6)
                                    Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1);
                            }
                            else
                            {
                                Month = operation.GetMonth(intMonth);
                                int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])));
                                for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
                                {
                                    if (i == (MonthNew + intMonth) - 1)
                                    {
                                        if (i > 12)
                                            Month = Month + "-" + operation.GetMonth(i - 12);
                                        else
                                            Month = Month + "-" + operation.GetMonth(i);

                                    }
                                }
                            }
                        }
                    }
                    else if (Convert.ToString(dtfees.Rows[j]["fee_type"]) == "11")
                    {

                        string NoofMonth_fee = operation.ExecuteScalar4Command(
    string.Format(@"select sum(No_Month_Fees)from tblfeemaster where applicant_no='{0}' and fee_type=11 and acadmic_year={1} and id<{2}", dtfees.Rows[j]["studentcode"], Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtfees.Rows[j]["Id"])));

                        Int32 NMonth = Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee);


                        Int32 PMonth = NMonth;


                        Int32 intMonth = PMonth + Convert.ToInt32(Convert.ToString(dtfees.Rows[j]["noofmonth"]) == "" ? "0" : Convert.ToString(dtfees.Rows[j]["noofmonth"]));


                        if (intMonth <= 6)
                        {
                            Month = operation.GetMonth(PMonth + 6);
                            if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1)) != PMonth + 6)
                                Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1);
                        }
                        else
                        {
                            intMonth = PMonth + 6;
                            if (intMonth <= 6)
                            {
                                Month = operation.GetMonth(PMonth + 6);
                                if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1)) != PMonth + 6)
                                    Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1);
                            }
                            else
                            {
                                Month = operation.GetMonth(intMonth);
                                int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])));
                                for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
                                {
                                    if (i == (MonthNew + intMonth) - 1)
                                    {
                                        if (i > 12)
                                            Month = Month + "-" + operation.GetMonth(i - 12);
                                        else
                                            Month = Month + "-" + operation.GetMonth(i);

                                    }
                                }
                            }
                        }
                    }
                    else if (Convert.ToString(dtfees.Rows[j]["fee_type"]) == "7")
                    {

                        string NoofMonth_fee = operation.ExecuteScalar4Command(
    string.Format(@"select sum(No_Month_Fees)from tblfeemaster where applicant_no='{0}' and fee_type=7 and acadmic_year={1} and id<{2}", dtfees.Rows[j]["studentcode"], Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtfees.Rows[j]["Id"])));

                        Int32 NMonth = Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee);


                        Int32 PMonth = NMonth;


                        Int32 intMonth = PMonth + Convert.ToInt32(Convert.ToString(dtfees.Rows[j]["noofmonth"]) == "" ? "0" : Convert.ToString(dtfees.Rows[j]["noofmonth"]));


                        if (intMonth <= 6)
                        {
                            Month = operation.GetMonth(PMonth + 6);
                            if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1)) != PMonth + 6)
                                Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1);
                        }
                        else
                        {
                            intMonth = PMonth + 6;
                            if (intMonth <= 6)
                            {
                                Month = operation.GetMonth(PMonth + 6);
                                if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1)) != PMonth + 6)
                                    Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1);
                            }
                            else
                            {
                                Month = operation.GetMonth(intMonth);
                                int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])));
                                for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
                                {
                                    if (i == (MonthNew + intMonth) - 1)
                                    {
                                        if (i > 12)
                                            Month = Month + "-" + operation.GetMonth(i - 12);
                                        else
                                            Month = Month + "-" + operation.GetMonth(i);

                                    }
                                }
                            }
                        }
                    }
                    else if (Convert.ToString(dtfees.Rows[j]["fee_type"]) == "13")
                    {
                        string NoofMonth_fee = operation.ExecuteScalar4Command(
    string.Format(@"select sum(No_Month_Fees)from tblfeemaster where applicant_no='{0}' and fee_type=13 and acadmic_year={1} and id<{2}", dtfees.Rows[j]["studentcode"], Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtfees.Rows[j]["Id"])));

                        Int32 NMonth = Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee);
                        Int32 PMonth = NMonth;

                        Int32 intMonth = PMonth + Convert.ToInt32(Convert.ToString(dtfees.Rows[j]["noofmonth"]) == "" ? "0" : Convert.ToString(dtfees.Rows[j]["noofmonth"]));

                        if (intMonth <= 6)
                        {
                            Month = operation.GetMonth(PMonth + 6);
                            if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1)) != PMonth + 6)
                                Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1);
                        }
                        else
                        {
                            intMonth = PMonth + 6;
                            if (intMonth <= 6)
                            {
                                Month = operation.GetMonth(PMonth + 6);
                                if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1)) != PMonth + 6)
                                    Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"]))) - 1);
                            }
                            else
                            {
                                Month = operation.GetMonth(intMonth);
                                int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dtfees.Rows[j]["noofmonth"])));
                                for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
                                {
                                    if (i == (MonthNew + intMonth) - 1)
                                    {
                                        if (i > 12)
                                            Month = Month + "-" + operation.GetMonth(i - 12);
                                        else
                                            Month = Month + "-" + operation.GetMonth(i);

                                    }
                                }
                            }
                        }
                    }
                    bussiness.Remark1 = Month.ToUpper();
                    ilist.Add(bussiness);
                    try
                    {
                        DataRow dr1 = dtExpence.NewRow();
                        dr1["SRNo"] = count;
                        dr1["ReceivedAmount"] = Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["amount"]) == "" ? "0.00" : dtfees.Rows[j]["amount"]);
                        dr1["Date"] = Convert.ToString(dtfees.Rows[j]["date"]);
                        dr1["ReceiptNo"] = Convert.ToInt32(dtfees.Rows[j]["receipt no"]);
                        dr1["Type"] = Convert.ToString(dtfees.Rows[j]["fee type"]);
                        dtExpence.Rows.Add(dr1);

                    }
                    catch (Exception ex)
                    {
                    }
                    count++;

                }
            }
            HttpContext.Current.Session["AdditionalFeeDetails1"] = dtExpence;
        }
        catch (Exception)
        {
            return null;
        }
        return ilist;
    }


    [WebMethod]
    public static void ViewFile(string ReceiptNo, string tpy, string Year)
    {
        try
        {

            OperationClass operationclass = new OperationClass();
            if (tpy.ToUpper() == "FEE")
            {
                DataTable dtPaymentmode = operationclass.GetTable4Command(string.Format(@"select distinct Receipt_no Receiptno,Applicant_no 'code',upper(SurName+' '+Name) as 'Name',
a.Roll_Number RollNumber,case when isnull(a.Gr_Number,0)=0 then 'N.A' else a.Gr_Number end 'GRNumber',a.class_id 'Class',isnull(upper(a.Division),'') division,isnull(latefee,0) latefee,a.currency,
case when ltrim(rtrim(Cheque_DD_No))='null' then '0' else isnull(Cheque_DD_No,'0') end cno,convert(varchar(12),Cheque_date,103) cdate,isnull(a.term_fee_I,0) term_fee_I,isnull(a.term_fee_II,0) term_fee_II,
a.month_fee,isnull(a.computer_fee,0) computer_fee,ISNULL(a.ExamFee,0) ExamFee,isnull(a.installmentfee,0) installmentfee,No_Month_Fees,ISNULL(a.Nofocompmonth,0) Noofcompmonth,Receipt_Amount 'TotalFee',Receipt_Amount 'PaidFee',
isnull(a.balance_Amount,0) 'Balance',convert(varchar,a.Created_On,103) date,Penalty_Amount,b.month_fee 'MonthFee',isnull(Bank_Name,'') bank,isnull(Branch,'') Branch,k.UserName,upper(companyname) SchoolName,
g.address,case when ISNULL(a.Modified_By,'')!='' then a.Modified_By else a.Created_By end 'user' ,a.Discount,g.phonenumber,a.batch_code,a.paymentmode, isnull(a.discount_note,'') discount_note
from tblfeemaster a,tblbatchmaster b,tblcompanymaster g,tblclassmaster c,tblstudentmaster d,tblUserMaster k 
where applicant_no=student_code and a.Modified_By=k.UserId and b.Acadmic_Year=c.Acadmic_Year and a.Acadmic_Year=b.Acadmic_Year and a.class_id=b.batch_for and  
a.acadmic_year=g.companycode and a.Class_ID=c.Class_name and fee_type=9  and a.paymentmode=3  and receipt_no={0} and a.acadmic_year={1}",
                                                                         ReceiptNo, Convert.ToInt32(Year)));

                if (dtPaymentmode.Rows.Count > 0)
                {
                    DataTable dt = operationclass.GetTable4Command(string.Format(@"select distinct a.Receipt_no Receiptno,Applicant_no 'code',upper(d.SurName+' '+d.Name) as 'Name',
a.Roll_Number RollNumber,case when isnull(a.Gr_Number,0)=0 then 'N.A' else a.Gr_Number end 'GRNumber',a.class_id 'Class',isnull(upper(a.Division),'') division,isnull(latefee,0) latefee,a.currency,
case when ltrim(rtrim(a.Cheque_DD_No))='null' then '0' else isnull(a.Cheque_DD_No,'0') end cno,convert(varchar(12),a.Cheque_date,103) cdate,isnull(a.term_fee_I,0) term_fee_I,isnull(a.term_fee_II,0) term_fee_II,
a.month_fee,isnull(a.computer_fee,0) computer_fee,ISNULL(a.ExamFee,0) ExamFee,isnull(a.installmentfee,0) installmentfee,a.No_Month_Fees,ISNULL(a.Nofocompmonth,0) Noofcompmonth,Receipt_Amount 'TotalFee',Receipt_Amount 'PaidFee',
isnull(a.balance_Amount,0) 'Balance',convert(varchar,a.Created_On,103) date,a.Penalty_Amount,b.month_fee 'MonthFee',isnull(a.Bank_Name,'') bank,isnull(a.Branch,'') Branch,k.UserName,upper(companyname) SchoolName,
g.address,case when ISNULL(a.Modified_By,'')!='' then a.Modified_By else a.Created_By end 'user' ,a.Discount,g.phonenumber,a.batch_code,a.paymentmode,  isnull(a.discount_note,'') discount_note, 
isnull(p.total_fee,0) 'batchtotal', a.ID, b.noofcomputermonth comp,Fee_Type
from tblfeemaster a,tblbatchmaster b,tblcompanymaster g,tblclassmaster c,tblstudentmaster d,tblUserMaster k , tbladmissionfeemaster p 
where applicant_no=student_code and a.Modified_By=k.UserId and b.Acadmic_Year=c.Acadmic_Year and a.Acadmic_Year=b.Acadmic_Year and a.class_id=b.batch_for and  
a.acadmic_year=g.companycode and a.Class_ID=c.Class_name and fee_type=9 and a.receipt_no={0} and a.acadmic_year={1} and convert(varchar,a.applicant_no)=p.applicant_type
and a.acadmic_year=p.acadmic_year",
                                                                         ReceiptNo, Convert.ToInt32(Year)));


                    ParentsLogin_Paidfeenewdetails allse = new ParentsLogin_Paidfeenewdetails();

                    HttpContext.Current.Session["FileName"] = allse.createTextFileFeeReceipt(dt, "FeeReceipt", "Fees Receipt");
                }

                else
                {

                    DataTable dt = operationclass.GetTable4Command(string.Format(@"select distinct a.Receipt_no Receiptno,Applicant_no 'code',upper(d.SurName+' '+d.Name) as 'Name',
a.Roll_Number RollNumber,case when isnull(a.Gr_Number,0)=0 then 'N.A' else a.Gr_Number end 'GRNumber',a.class_id 'Class',isnull(upper(a.Division),'') division,isnull(latefee,0) latefee,a.currency,
case when ltrim(rtrim(a.Cheque_DD_No))='null' then '0' else isnull(a.Cheque_DD_No,'0') end cno,convert(varchar(12),a.Cheque_date,103) cdate,isnull(a.term_fee_I,0) term_fee_I,isnull(a.term_fee_II,0) term_fee_II,
a.month_fee,isnull(a.computer_fee,0) computer_fee,ISNULL(a.ExamFee,0) ExamFee,isnull(a.installmentfee,0) installmentfee,a.No_Month_Fees,ISNULL(a.Nofocompmonth,0) Noofcompmonth,Receipt_Amount 'TotalFee',Receipt_Amount 'PaidFee',
isnull(a.balance_Amount,0) 'Balance',convert(varchar,a.Created_On,103) date,a.Penalty_Amount,b.month_fee 'MonthFee',isnull(a.Bank_Name,'') bank,isnull(a.Branch,'') Branch,k.UserName,upper(companyname) SchoolName,
g.address,case when ISNULL(a.Modified_By,'')!='' then a.Modified_By else a.Created_By end 'user' ,a.Discount,g.phonenumber,a.batch_code,a.paymentmode, isnull(a.discount_note,'') discount_note,
isnull(p.total_fee,0) 'batchtotal', a.ID, b.noofcomputermonth comp,Fee_Type
from tblfeemaster a,tblbatchmaster b,tblcompanymaster g,tblclassmaster c,tblstudentmaster d,tblUserMaster k , tbladmissionfeemaster p 
where applicant_no=student_code and a.Created_By=k.UserId and b.Acadmic_Year=c.Acadmic_Year and a.Acadmic_Year=b.Acadmic_Year and a.class_id=b.batch_for and  
a.acadmic_year=g.companycode and a.Class_ID=c.Class_name and fee_type=9 and a.receipt_no={0} and a.acadmic_year={1} and convert(varchar,a.applicant_no)=p.applicant_type
and a.acadmic_year=p.acadmic_year",
                                                         ReceiptNo, Convert.ToInt32(Year)));


                    ParentsLogin_Paidfeenewdetails allse = new ParentsLogin_Paidfeenewdetails();
                    HttpContext.Current.Session["FileName"] = allse.createTextFileFeeReceipt(dt, "FeeReceipt", "Fees Receipt");
                }
            }
            if (tpy.ToUpper() == "AF")
            {
                DataTable dt = operationclass.GetTable4Command(string.Format(@"select distinct upper(companyname) SchoolName,Receipt_no Receiptno,Roll_Number RollNumber,card,
upper(SurName+' '+Name) as 'Name',case when isnull(Gr_Number,0)=0 then 'N.A' else Gr_Number end 'GRNumber',SecurityDeposite,
Rtrim(ltrim(upper(Form_Number))) 'FormNumber',upper(Applicant_type) 'code', Net_Fee 'TotalFee',Fee_Paid 'PaidFee',Balance_fee 'Balance',a.uniform_type,
convert(varchar,a.Admission_Date,103) date,a.class_name  'Class',a.Addmission_Fee ,a.Tuition_Fees,a.Term_Fee_I,isnull(a.ITLabfee1,0),a.Currency,a.latefees,
a.Term_Fee_II,a.ITLabfee,a.Month_Fee,a.materialcharge,a.IDCard,g.address,Discount_fee,isnull(a.SchoolActivities,0) SchoolActivities,isnull(a.Sportsfee,0) Sportsfee,isnull(a.Bookfee,0) Bookfee,
a.Other_Fee,isnull(upper(c.Division),'') division,No_Month_Fees,a.batch_code,a.size,ISNULL(Isdiscount,0) Isdiscount,isnull(b.noofcomputermonth,0) computerduration,
isnull(uniform_fee,0) uniform_fee,isnull(noofuniformset,0) noofuniformset,isnull(Book_type,0) Book_type,isnull(Book_fee,0) Book_fee,
isnull(noofbookset,0) noofbookset,case when ltrim(rtrim(Cheque_DD_No))='null' then '0' else isnull(Cheque_DD_No,0) end cno,convert(varchar(12),Cheque_date,103) cdate,isnull(Bank_Name,'') bank,isnull(Branch,'') Branch , isnull(a.formfee,0) formfee,isnull(a.noofcomputermonth,0) noofcomputermonth,
isnull(a.total_fee,0) 'batchtotal',isnull(a.Schoolfund,0) 'Schoolfund',isnull(exam,0) Exam,
(select distinct isnull(f.Booktype,'') from tblBookTypeMaster f where acadmic_year={1} and f.Category_ID=a.Book_type) Book ,phonenumber,paymentmode,card
,isnull(concession_reason,'')concession_reason
from tbladmissionfeemaster a,tblbatchmaster b,tblclassmaster c,tblcompanymaster g
where convert(varchar,a.batch_code)=convert(varchar,c.batchcode) and a.Class_name=b.Batch_for and ltrim(rtrim(a.division))=ltrim(rtrim(c.division))
and a.acadmic_year=g.companycode and a.acadmic_year=b.acadmic_year and 
ltrim(rtrim(a.Class_Name))=ltrim(rtrim(c.Class_Name))  and receipt_no={0} and a.acadmic_year={1}",
                      ReceiptNo, Convert.ToInt32(Year)));

                ParentsLogin_Paidfeenewdetails rsdsds = new ParentsLogin_Paidfeenewdetails();
                HttpContext.Current.Session["FileName"] = rsdsds.createTextFileNewRenew_Admissionfee(dt, "admissionreceipt", "Student Admission", Convert.ToInt32(Year));
            }
        }
        catch (Exception ex)
        {

            throw;
        }
    }

    public object createTextFileNewRenew_Admissionfee(DataTable dt, string FileName, string HeaderName, int Year)
    {
        try
        {
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["UserName"]))))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["Username"])));
            decimal discount = 0; string sem = "", strResult = "";
            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles") + Convert.ToString(HttpContext.Current.Session["Username"]) + "/" + FileName + ".html");
            if (ff.Exists)
                ff.Delete();

            StringBuilder sb = new StringBuilder();


            HttpContext.Current.Session["Year"] = Convert.ToInt32(Year);
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            //sb.Append("<BR>");            

            if (dt.Rows.Count < 65536)
            {
                string radio = "2";
                OperationClass operation = new OperationClass();
                DataTable orgdt = operation.GetTable4Command("Select * from tblOrgMaster");
                string address = Convert.ToString(dt.Rows[0]["address"]);
                var str = address.Split(','); string a = "", b = "";

                for (int ie = 0; ie < str.Length; ie++)
                {
                    if (ie > 2)
                    {
                        if (ie == 3)
                        {
                            b = b + " " + str[ie];
                        }
                        else
                        {
                            b = b + "," + str[ie];
                        }
                    }
                    else if (ie < 3)
                    {
                        if (ie != 0)
                        {
                            a = a + "" + str[ie].Trim() + "," + " ";
                        }
                        else
                        {
                            a = a + "" + str[ie] + "," + " ";
                        }
                    }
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

                //sb.Append("<Table align='center'><tr><td align='center'><font style='color:red;font-size:23px; font-family:calibri;'> <b>FEE-RECEIPT</b></font></td></tr><tr><td>&emsp;<b>" + Convert.ToString(dt.Rows[0]["batch_code"]) + " ENGLISH MEDIUM</b></td></tr></Table>");

                if (Convert.ToString(dt.Rows[0]["batch_code"]) == "JR.COLLEGE")
                {
                    sb.Append("<Table align='center' style='margin-top:10px;'><tr><td align='center'><font style='font-size:20px; font-family:Book Antiqua;'> <b>ADMISSION - RECEIPT</b></font></td></tr><tr><td align='center'><b>JUNIOR COLLEGE</b></td></tr></Table>");
                }
                else
                {
                    sb.Append("<Table align='center' style='margin-top:10px;'><tr><td align='center'><font style='font-size:20px; font-family:Book Antiqua;'> <b>ADMISSION - RECEIPT</b></font></td></tr><tr><td align='center'><b>" + Convert.ToString(dt.Rows[0]["batch_code"]) + "</b></td></tr></Table>");
                }

                //sb.Append("<Table align='center'><tr><td align='center'><font style='color:red;font-size:23px; font-family:calibri;'> <b>ADMISSION-RECEIPT</b></font></td></tr><tr><td>&emsp;" + Convert.ToString(dt.Rows[0]["batch_code"]) + "(SECTION)</td></tr>");
                //sb.Append("<tr><td>Phone No: " + Convert.ToString(orgdt.Rows[0]["telephoneno"]) + " / " + Convert.ToString(orgdt.Rows[0]["alternateno"]) + "</td></tr></table>");


                sb.Append("<table align='center' cellSpacing='0' cellPadding='0'>");

                if (Convert.ToString(dt.Rows[0]["batch_code"]) == "JR.COLLEGE")
                {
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
      <td style='width:25%;'>Student Code</td>
      <td style='width:25%;'>:&nbsp;{3} </td>
      <td style='width:25%;'>Receipt No</td>
      <td style='width:25%;'>:&nbsp;{2} </td>
    </tr>
       
      <tr>
      <td style='width:25%;'>Student's Name </td>
      <td  colspan='3'>:&nbsp;{4} </td>
    </tr>
       <tr>
      <td style='width:25%;'>Standard </td>
      <td  colspan='3'>:&nbsp;{5} </td>
    </tr>
      <tr>
      <td style='width:25%;'>Form No </td>
      <td  colspan='3'>:&nbsp;{6} </td>
    </tr>
  </tbody></table>
  </td>
</tr>", Convert.ToString(HttpContext.Current.Session["acadmicyear"]), Convert.ToString(dt.Rows[0]["date"]), Convert.ToString(dt.Rows[0]["ReceiptNo"]), Convert.ToString(dt.Rows[0]["code"]), Convert.ToString(dt.Rows[0]["Name"]), Convert.ToString(dt.Rows[0]["class"]), Convert.ToString(dt.Rows[0]["FormNumber"]));
                }
                else
                {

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
      <td style='width:18%;'>Form No </td>
      <td style='width:32%;'>:&nbsp;{6} </td>
    </tr>
  </tbody></table>
  </td>
</tr>", Convert.ToString(HttpContext.Current.Session["acadmicyear"]), Convert.ToString(dt.Rows[0]["date"]), Convert.ToString(dt.Rows[0]["ReceiptNo"]), Convert.ToString(dt.Rows[0]["code"]), Convert.ToString(dt.Rows[0]["Name"]), Convert.ToString(dt.Rows[0]["class"]), Convert.ToString(dt.Rows[0]["FormNumber"]));
                }

                //sb.Append("<tr><td><font style='font-size:11.0pt; font-family:Times New Roman'>Academic Year&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(HttpContext.Current.Session["acadmicyear"]) + "</font></td>");
                //sb.Append("<td style='width:30%'><font style='font-size:11.0pt; font-family:Times New Roman;' align='left'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Date&nbsp;&nbsp&nbsp;&nbsp;&nbsp;&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["date"]) + "</font></td></tr>");

                //sb.Append("<td width='30%'><font style='font-size:11.0pt; font-family:Times New Roman';>Receipt No&nbsp;&nbsp&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["ReceiptNo"]) + "</font></td><td style='width:30%'><font style='font-size:11.0pt; font-family:Times New Roman' align='left'>&emsp;&emsp;&emsp;&emsp;Student Code&nbsp;&nbsp;&nbsp;&nbsp;:&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["code"]) + "</font></td>");
                //sb.Append("<tr><td colspan='3'><font style='font-size:11.0pt; font-family:Times New Roman';>Student's Name&nbsp;&nbsp;&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["Name"]) + "</font></td></tr>");

                //sb.Append("<tr><td style='width:30%'><font style='font-size:11.0pt; font-family:Times New Roman'>Class&emsp;&emsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["class"]) + "</font></td>");
                //sb.Append("<td style='width:30%'><font style='font-size:11.0pt' font-family:Times New Roman' align='left'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Division &nbsp;&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["division"]) + "</font></td></tr>");



                //sb.Append("<tr><td colspan='3'>_________________________________________________________________</td></tr>");
                sb.AppendFormat(@"<td colspan='4' style='border-top:solid 1px black; border-bottom:solid 1px black'>
  <table style='width:100%;font-size:14.0pt; font-family:Book Antiqua;' align='center' cellspacing='0' cellpadding='0'>
    <tbody><tr>
      <td style='width:10%;'>Sr No.</td>
      <td style='width:40%;'>Description's</td>
      <td style='width:35%; padding-right:20px;' align='right'>Amount(Rs.)</td>
    </tr>
    </tbody></table>
  </td>");
                //sb.Append("<tr><td><font style='font-size:11.0pt; font-family:Times New Roman;'>Sr No.&nbsp;&nbsp;</font>");
                //sb.Append("<span style='width:15px;'></span>");
                //sb.Append("<span style='width:15px;'></span>");
                //sb.Append("<span style='width:15px;'></span>");
                //sb.Append("<font style='font-size:11.0pt; font-family:Times New Roman;'>Particulars </font>");
                //sb.Append("</td><td style='width:30%'>");
                //sb.Append("<font style='font-size:11.0pt; font-family:Times New Roman;'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Amount(Rs.)</font></td></tr>");

                //sb.Append("<tr><td colspan='3'>_________________________________________________________________</td></tr>");
                sb.Append(@"<tr><td colspan='4'>
  <table style='width:100%;font-size:14.0pt; font-family:Book Antiqua;' align='center' cellspacing='0' cellpadding='0' border='0'>");
                Int32 i = 1, Computerdur = 0;
                if (Convert.ToInt32(dt.Rows[0]["computerduration"]) == 1)
                    Computerdur = 1;
                else if (Convert.ToInt32(dt.Rows[0]["computerduration"]) == 2)
                    Computerdur = 3;
                else if (Convert.ToInt32(dt.Rows[0]["computerduration"]) == 3)
                    Computerdur = 6;
                else if (Convert.ToInt32(dt.Rows[0]["computerduration"]) == 4)
                    Computerdur = 12;

                Int32 intCMonth = Convert.ToInt32(Convert.ToString(dt.Rows[0]["noofcomputermonth"]) == "" ? "0" : Convert.ToString(dt.Rows[0]["noofcomputermonth"])) * Convert.ToInt32(Computerdur);
                string MonthCst = operation.GetMonth(6);
                for (int ipr = 0; ipr < intCMonth; ipr++)
                {
                    if (ipr == intCMonth - 1)
                        if (intCMonth < 6)
                        {
                            if ((ipr + 6) != 6)
                                MonthCst = MonthCst + "-" + operation.GetMonth(ipr + 6);
                        }
                        else
                            MonthCst = MonthCst + "-" + operation.GetMonth(ipr - 6);
                }

                Int32 intMonth = Convert.ToInt32(Convert.ToString(dt.Rows[0]["No_Month_Fees"]) == "" ? "0" : Convert.ToString(dt.Rows[0]["No_Month_Fees"]));
                string Monthst = operation.GetMonth(6);
                for (int ip = 0; ip < intMonth; ip++)
                {
                    if (ip == intMonth - 1)
                    {
                        if (intMonth <= 6)
                        {
                            if ((ip + 6) != 6)
                                Monthst = Monthst + "-" + operation.GetMonth(ip + 6);
                        }
                        else
                        {
                            if (intMonth > 6 && intMonth < 8)
                            {
                                Monthst = Monthst + "-" + operation.GetMonth(ip + 6);
                            }
                            else
                            {
                                Monthst = Monthst + "-" + operation.GetMonth(ip - 6);
                            }
                        }

                    }
                }
                string acti = Convert.ToString(Convert.ToString(dt.Rows[0]["Exam"]));
                string[] id = acti.Split(',');
                string amount = "0"; decimal amt = 0;
                for (int j = 0; j < id.Length; j++)
                {
                    if (id[j] == "1")
                        strResult = "Sem-I";
                    else if (id[j] == "2")
                        strResult = "Sem-II";
                    if (sem != "")
                        sem = sem + "&" + strResult;
                    else
                        sem = strResult;
                }
                string charity = operation.ExecuteScalar4Command(string.Format(@"select ISNULL(Total,0) from tblCharitableEntry where form_no='{1}' and Receiptno={2} and acadmicyear={0}",
                    Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(dt.Rows[0]["FormNumber"]), Convert.ToInt32(dt.Rows[0]["Receiptno"])));

                amount = operation.ExecuteScalar4Command(string.Format(@"select isnull(fee_paid,0) - ((ISNULL(Book_fee,0)*ISNULL(noofbookset,0))+
(isnull(uniform_fee,0))) from tbladmissionfeemaster a where Receipt_No={0} and roll_number= {1} and a.acadmic_year={2} ",
                  Convert.ToString(dt.Rows[0]["Receiptno"]), Convert.ToInt32(dt.Rows[0]["Rollnumber"]), Convert.ToInt32(HttpContext.Current.Session["year"])));

                if (Convert.ToDecimal(amount) > 0)
                    amt = Convert.ToDecimal(amount);
                //- Convert.ToDecimal(charity == "" ? "0" : charity == null ? "0" : charity);
                decimal totalAmount = 0;
                if (Convert.ToString(dt.Rows[0]["Addmission_Fee"]) != "" && Convert.ToString(dt.Rows[0]["Addmission_Fee"]) != "" && Convert.ToString(dt.Rows[0]["Addmission_Fee"]) != "0" && Convert.ToString(dt.Rows[0]["Addmission_Fee"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:40%;'>Admission Fee</td>
	                                      <td style='width:32%;'></td><td style='width:33%;padding-right:40px;text-align:right;'>{1}</td>
                                     </tr>", i, Convert.ToString(dt.Rows[0]["Addmission_Fee"]).PadRight(10, ' '));

                    totalAmount += Convert.ToDecimal(dt.Rows[0]["Addmission_Fee"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["formfee"]) != "" && Convert.ToString(dt.Rows[0]["formfee"]) != "" && Convert.ToString(dt.Rows[0]["formfee"]) != "0" && Convert.ToString(dt.Rows[0]["formfee"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:40%;'>Registration Fee</td>
	                                      <td style='width:32%;'></td><td style='width:33%;padding-right:40px;text-align:right;'>{1}</td>
                                     </tr>", i, Convert.ToString(dt.Rows[0]["formfee"]).PadRight(10, ' '));

                    totalAmount += Convert.ToDecimal(dt.Rows[0]["formfee"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["Month_Fee"]) != "" && Convert.ToString(dt.Rows[0]["Month_Fee"]) != "" && Convert.ToString(dt.Rows[0]["Month_Fee"]) != "0" && Convert.ToString(dt.Rows[0]["Month_Fee"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:27%;'>Tuition Fee</td>
	                                      <td style='width:32%;'>{2}</td><td style='width:33%;padding-right:40px;text-align:right;'>{1}</td>
                                     </tr>", i, Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["Month_Fee"])), Monthst);

                    totalAmount += Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["Month_Fee"]));
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "0" && Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:40%;'>Term I Fee</td>
	                                      <td style='width:32%;'></td><td style='width:33%;padding-right:40px;text-align:right;'>{1}</td>
                                     </tr>", i, Convert.ToString(dt.Rows[0]["Term_Fee_I"]).PadLeft(10, ' '));

                    totalAmount += Convert.ToDecimal(dt.Rows[0]["Term_Fee_I"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "0" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:40%;'>Term II Fee</td>
	                                      <td style='width:32%;'></td><td style='width:33%;padding-right:40px;text-align:right;'>{1}</td>
                                     </tr>", i, Convert.ToString(dt.Rows[0]["Term_Fee_II"]).PadLeft(10, ' '));

                    totalAmount += Convert.ToDecimal(dt.Rows[0]["Term_Fee_II"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["Tuition_Fees"]) != "" && Convert.ToString(dt.Rows[0]["Tuition_Fees"]) != "" && Convert.ToString(dt.Rows[0]["Tuition_Fees"]) != "0" && Convert.ToString(dt.Rows[0]["Tuition_Fees"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:40%;'>Monthly Fee</td>
	                                      <td style='width:32%;'></td><td style='width:33%;padding-right:40px;text-align:right;'>{1}</td>
                                     </tr>", i, Convert.ToString(dt.Rows[0]["Tuition_Fees"]).PadLeft(10, ' '));

                    totalAmount += Convert.ToDecimal(dt.Rows[0]["Tuition_Fees"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["ITLabfee"]) != "" && Convert.ToString(dt.Rows[0]["ITLabfee"]) != "" && Convert.ToString(dt.Rows[0]["ITLabfee"]) != "0" && Convert.ToString(dt.Rows[0]["ITLabfee"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:40%;'>I.T </td>
	                                      <td style='width:32%;'>{2}</td><td style='width:33%;padding-right:40px;text-align:right;'>{1}</td>
                                     </tr>", i, Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["ITLabfee"])), MonthCst);

                    totalAmount += Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["ITLabfee"]) * Convert.ToInt32(dt.Rows[0]["noofcomputermonth"]));
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["other_fee"]) != "" && Convert.ToString(dt.Rows[0]["other_fee"]) != "" && Convert.ToString(dt.Rows[0]["other_fee"]) != "0" && Convert.ToString(dt.Rows[0]["other_fee"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:40%;'>I.T Fee</td>
	                                      <td style='width:32%;'></td><td style='width:33%;padding-right:40px;text-align:right;'>&nbsp;&nbsp;{1}</td>
                                     </tr>", i, Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["other_fee"])), Monthst);

                    totalAmount += Convert.ToDecimal(dt.Rows[0]["other_fee"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["MaterialCharge"]) != "" && Convert.ToString(dt.Rows[0]["MaterialCharge"]) != "" && Convert.ToString(dt.Rows[0]["MaterialCharge"]) != "0" && Convert.ToString(dt.Rows[0]["MaterialCharge"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:40%;'>Lab Fee</td>
	                                      <td style='width:32%;'></td><td style='width:33%;padding-right:40px;text-align:right;'>&nbsp;&nbsp;{1}</td>
                                     </tr>", i, Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["MaterialCharge"])), Monthst);

                    totalAmount += Convert.ToDecimal(dt.Rows[0]["MaterialCharge"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["IDCard"]) != "" && Convert.ToString(dt.Rows[0]["IDCard"]) != "" && Convert.ToString(dt.Rows[0]["IDCard"]) != "0" && Convert.ToString(dt.Rows[0]["IDCard"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:40%;'>I-Card & Class Photo </td>
	                                      <td style='width:32%;'></td><td style='width:33%;padding-right:40px;text-align:right;'>&nbsp;&nbsp;{1}</td>
                                     </tr>", i, Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["IDCard"])), Monthst);

                    totalAmount += Convert.ToDecimal(dt.Rows[0]["IDCard"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["SchoolActivities"]) != "" && Convert.ToString(dt.Rows[0]["SchoolActivities"]) != "" && Convert.ToString(dt.Rows[0]["SchoolActivities"]) != "0" && Convert.ToString(dt.Rows[0]["SchoolActivities"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:40%;'>Activity Fee</td>
	                                      <td style='width:32%;'></td><td style='width:33%;padding-right:40px;text-align:right;'>&nbsp;&nbsp;{1}</td>
                                     </tr>", i, Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["SchoolActivities"])), Monthst);

                    totalAmount += Convert.ToDecimal(dt.Rows[0]["SchoolActivities"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["Sportsfee"]) != "" && Convert.ToString(dt.Rows[0]["Sportsfee"]) != "" && Convert.ToString(dt.Rows[0]["Sportsfee"]) != "0" && Convert.ToString(dt.Rows[0]["Sportsfee"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:40%;'>Smart Class Fee</td>
	                                      <td style='width:32%;'></td><td style='width:33%;padding-right:40px;text-align:right;'>&nbsp;&nbsp;{1}</td>
                                     </tr>", i, Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["Sportsfee"])), Monthst);

                    totalAmount += Convert.ToDecimal(dt.Rows[0]["Sportsfee"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["Bookfee"]) != "" && Convert.ToString(dt.Rows[0]["Bookfee"]) != "" && Convert.ToString(dt.Rows[0]["Bookfee"]) != "0" && Convert.ToString(dt.Rows[0]["Bookfee"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:40%;'>Exam Fee</td>
	                                      <td style='width:32%;'>[ {2} ]</td><td style='width:33%;padding-right:40px;text-align:right;'>&nbsp;&nbsp;{1}</td>
                                     </tr>", i, Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["Bookfee"])), sem);

                    totalAmount += Convert.ToDecimal(dt.Rows[0]["Bookfee"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["Schoolfund"]) != "" && Convert.ToString(dt.Rows[0]["Schoolfund"]) != "" && Convert.ToString(dt.Rows[0]["Schoolfund"]) != "0" && Convert.ToString(dt.Rows[0]["Schoolfund"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:40%;'>Student Welfare Fund</td>
	                                      <td style='width:32%;'></td><td style='width:33%;padding-right:40px;text-align:right;'>{1}</td>
                                     </tr>", i, Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["Schoolfund"])));

                    totalAmount += Convert.ToDecimal(dt.Rows[0]["Schoolfund"]);
                    i++;
                }
                if (Convert.ToInt32(dt.Rows[0]["Isdiscount"]) == 1 && Convert.ToString(dt.Rows[0]["Isdiscount"]) != "" && Convert.ToInt32(dt.Rows[0]["Isdiscount"]) != 0 && Convert.ToString(dt.Rows[0]["Isdiscount"]) != "null")
                {
                    sb.AppendFormat(@"<tr><td colspan='4'>RTE STUDENT</td></tr>");
                }
                sb.Append("</table></td></tr>");

                string netfee = operation.ExecuteScalar4Command(string.Format(@"select ISNULL(Net_Fee,0)-((ISNULL(Book_fee,0)*ISNULL(noofbookset,0))+
(isnull(uniform_fee,0))) from tbladmissionfeemaster where Receipt_No='{0}' and Acadmic_Year={1}",
                       Convert.ToString(dt.Rows[0]["Receiptno"]), Convert.ToInt32(HttpContext.Current.Session["year"])));
                //sb.Append("<tr><td colspan='2'>_________________________________________________________________</td></tr>");

                //sb.Append("<tr><td style='width:30%'><font style='font-size:11.0pt; font-family:Times New Roman'>TOTAL FEE:</font></td>");
                //sb.Append("<td  style='width:30%; text-align:right;'><font style='font-size:11.0pt; font-family:Times New Roman; margin-right:120; '>" + Convert.ToDecimal(dt.Rows[0]["batchtotal"]) + "</font></td></tr>");
                //sb.Append("<tr><td style='width:30%'><font style='font-size:11.0pt; font-family:Times New Roman'>NET FEE:</font></td>");
                //sb.Append("<td  style='width:30%; text-align:right;'><font style='font-size:11.0pt; font-family:Times New Roman; margin-right:120; '>" + Convert.ToDecimal(netfee) + "</font></td></tr>");
                sb.AppendFormat(@"<tr>
                                  <td colspan='4' style='border-top:solid 1px black'>
                                  <table border='0' style='width:100%;font-size:11.0pt; font-family:Book Antiqua;' align='center' cellspacing='0' cellpadding='0'>
                                    <tr>
                                          <td style='width:25%;font-size:14.0pt;'><b>Total Fees</b></td>
                                          <td style='width:15%;font-size:14.0pt;'><b> {0}</b></td>
                                          <td style='width:35%;font-size:14.0pt;'><b>Selected</b></td>
                                          <td style='width:15%;font-size:14.0pt; padding-right:40px;' align='right'><b> {1}</b></td>
                                            
                                    </tr>
                                ", Convert.ToDecimal(dt.Rows[0]["batchtotal"]), Convert.ToDecimal(netfee));

                if (radio == "1")
                {
                    if (Convert.ToDecimal(dt.Rows[0]["Discount_fee"]) > 0)
                    {
                        sb.Append("<tr><td colspan='4'>__________________________________________________________________________</td></tr>");
                        sb.AppendFormat(@"<tr>
                                              <td style='width:25%;font-size:14.0pt;'><b>Concession</b></td>
                                               <td style='width:25%;font-size:14.0pt;'><b>{0}</b></td>
                                                <td style='width:15%;font-size:14.0pt;'><b>Received</b></td>
                                              <td style='width:31%;font-size:14.0pt; padding-right:40px;' align='right'><b>{1}</b></td>
                                                                  </tr>", decimal.Round(Convert.ToDecimal(dt.Rows[0]["Discount_fee"]), 2, MidpointRounding.AwayFromZero), decimal.Round(Convert.ToDecimal(amt), 2, MidpointRounding.AwayFromZero));
                    }

                    else
                    {
                        sb.AppendFormat(@"<tr>
                      <td style='width:25%;'></td>
                      <td style='width:20%;'></td>
                      <td style='width:30%;font-size:14.0pt;'><b>Received</b></td>
                      <td style='width:25%;font-size:14.0pt; padding-right:40px;' align='right'><b>{0}</b></td>
                    </tr>", decimal.Round(Convert.ToDecimal(amt), 2, MidpointRounding.AwayFromZero));
                    }
                    discount = Convert.ToDecimal(dt.Rows[0]["Discount_fee"]);
                }
                else if (radio == "2")
                {
                    if (Convert.ToDecimal(dt.Rows[0]["Discount_fee"]) > 0)
                    {
                        sb.AppendFormat(@"<tr>
      <td style='width:20%;font-size:14.0pt;'><b>Concession</b></td>
      <td style='width:15%;font-size:14.0pt;'><b>{0}</b></td>
      <td style='width:25%;font-size:14.0pt;'><b>Received</b></td>
      <td style='width:40%;font-size:14.0pt; padding-right:40px;' align='right'>  <b>{1} %</b></td>
    </tr>", Convert.ToInt32(dt.Rows[0]["Discount_fee"]), decimal.Round(Convert.ToDecimal(amt), 2, MidpointRounding.AwayFromZero));
                    }
                    else
                    {
                        sb.AppendFormat(@"<tr>
                      <td style='width:25%;'></td>
                      <td style='width:20%;'></td>
                      <td style='width:30%;font-size:14.0pt;'><b>Received</b></td>
                      <td style='width:25%;font-size:14.0pt; padding-right:40px;' align='right'><b>{0}</b></td>
                    </tr>", decimal.Round(Convert.ToDecimal(amt), 2, MidpointRounding.AwayFromZero));
                    }
                    discount = ((Convert.ToDecimal(dt.Rows[0]["Discount_fee"]) / 100) * Convert.ToDecimal(dt.Rows[0]["batchtotal"]));

                }



                sb.Append("<tr><td colspan='4'>__________________________________________________________________________</td></tr>");
                //sb.Append("<tr><td colspan='4' style='border-top:solid 1px black'></td></tr>");
                if (Convert.ToInt32(dt.Rows[0]["Isdiscount"]) != 1)
                {
                    //                    sb.AppendFormat(@"<tr>
                    //		  <td style='width:32%;font-size:14.0pt;'><b>Balance Amount</b></td>
                    //		  <td style='width:15%;font-size:14.0pt;'> {0}</td>
                    //          <td style='width:35%;font-size:14.0pt;'><b>Net Balance</b> </td>
                    //          <td style='width:15%;font-size:14.0pt; padding-right:40px;' align='right'> {1}</td>
                    //      </tr>
                    //      </tr>",
                    //          decimal.Round(Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["batchtotal"]) - Convert.ToDecimal(discount) - Convert.ToDecimal(amt)), 2, MidpointRounding.AwayFromZero), decimal.Round(Convert.ToDecimal(Convert.ToDecimal(netfee) - Convert.ToDecimal(discount) - Convert.ToDecimal(amt)), 2, MidpointRounding.AwayFromZero),
                    //           decimal.Round((Convert.ToDecimal(netfee))-(Convert.ToDecimal(amt))));

                    sb.AppendFormat(@"<tr>
		  <td style='width:32%;font-size:14.0pt;'><b></b></td>
		  <td style='width:15%;font-size:14.0pt;'> </td>
          <td style='width:35%;font-size:14.0pt;'><b>Balance</b> </td>
          <td style='width:15%;font-size:14.0pt; padding-right:40px;' align='right'><b> {0}</b></td>
      </tr>
      </tr>",
          decimal.Round(Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["batchtotal"]) - Convert.ToDecimal(discount) - Convert.ToDecimal(amt)), 2, MidpointRounding.AwayFromZero), decimal.Round(Convert.ToDecimal(Convert.ToDecimal(netfee) - Convert.ToDecimal(discount) - Convert.ToDecimal(amt)), 2, MidpointRounding.AwayFromZero),
           decimal.Round((Convert.ToDecimal(netfee)) - (Convert.ToDecimal(amt))));

                }

                if (Convert.ToString(dt.Rows[0]["Currency"]).Length > 0)
                {
                    //sb.Append("<tr><td colspan='4'>__________________________________________________________________________</td></tr>");
                    sb.AppendFormat(@"<tr>
		  <td style='width:35%;font-size:14.0pt;'><b>Currency</b></td>
		  <td style='font-size:14.0pt;' colspan='3'> {0}</td>
		
	</tr>", Convert.ToString(dt.Rows[0]["Currency"]).ToUpper().PadLeft(10, ' '));
                }


                //                if (Convert.ToString(dt.Rows[0]["Latefees"]).Length > 0)
                //                                {
                //                                    //sb.Append("<tr><td colspan='4'>__________________________________________________________________________</td></tr>");
                //                                    sb.AppendFormat(@"<tr>
                //                		  <td style='width:35%;font-size:14.0pt;'>LateFee: </td>
                //                		  <td style='font-size:14.0pt;' colspan='3'> {0}</td>
                //                		
                //                	</tr>", Convert.ToString(dt.Rows[0]["latefees"]).ToUpper().PadLeft(10, ' '));
                //                }
                //                }
                else if (Convert.ToInt32(dt.Rows[0]["Isdiscount"]) == 1)
                {
                    //                    sb.AppendFormat(@"<tr>
                    //		  <td style='width:32%;font-size:14.0pt;'><b>Balance Amount</b></td>
                    //		  <td style='width:15%;font-size:14.0pt;'> 0.00</td>
                    //		 <td style='width:35%;font-size:14.0pt;'><b>Net Balance</b> </td>
                    //          <td style='width:15%;font-size:14.0pt; padding-right:40px;' align='right'> {1}</td>
                    //	</tr>", decimal.Round((Convert.ToDecimal(netfee))-(Convert.ToDecimal(amt))));

                    sb.AppendFormat(@"<tr>
		  <td style='width:32%;font-size:14.0pt;'><b> </b></td>
		  <td style='width:15%;font-size:14.0pt;'> </td>
		 <td style='width:35%;font-size:14.0pt;'><b>Balance</b> </td>
          <td style='width:15%;font-size:14.0pt; padding-right:40px;' align='right'><b> 0.00</b></td>
	</tr>", decimal.Round((Convert.ToDecimal(netfee)) - (Convert.ToDecimal(amt))));

                }
                //                if (Convert.ToInt32(dt.Rows[0]["SecurityDeposite"] == DBNull.Value ? "0" : dt.Rows[0]["SecurityDeposite"]) != 0)
                //                {
                //                    sb.Append("<tr><td colspan='4'>__________________________________________________________________________</td></tr>");
                //                    sb.AppendFormat(@"<tr>
                //		  <td style='width:35%;font-size:14.0pt;'>Security Deposit</td>
                //		  <td style='font-size:14.0pt;'> {0}.00</td>
                //		
                //	</tr>", Convert.ToInt32(dt.Rows[0]["SecurityDeposite"] == DBNull.Value ? "0" : dt.Rows[0]["SecurityDeposite"]));
                //                }


                sb.Append(@"</table></td></tr>");

                //  sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr>");
                sb.Append("<tr><td colspan='3' style='height:30px;'></td></tr>");


                if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "1")
                {
                    if (Convert.ToString(dt.Rows[0]["Isdiscount"]).ToLower() == "true" || dt.Rows[0]["Isdiscount"] == "1")
                    {
                        sb.Append("<tr><td style='width:30%; text-align: center;'><font style='font-size:14.0pt; font-family:Book Antiqua; color: red; font-weight: bold;'>THIS STUDENT IS RTE STUDENT</font></td></tr>");
                    }
                    else
                        sb.Append("<tr><td style='width:30%'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode:&nbsp;&nbsp;&nbsp; CASH</font></td></tr>");

                }
                else if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "2")
                {
                    sb.Append("<tr><td style='width:30%'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode:&nbsp;&nbsp;&nbsp;CHEQUE</font></td></tr>");
                    // sb.Append("<tr><td colspan='3' style='width:30%;border-top:solid 1px black;'><font style='font-size:14.0pt; font-family:Book Antiqua'>Cheque No&nbsp; :" + Convert.ToString(dt.Rows[0]["cno"]).PadLeft(10, ' ') + "</font></td></tr>");
                    sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr>");
                    sb.Append("<tr><td colspan='3'><table>");
                    // card
                    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Cheque No. &nbsp; </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</font></td></tr>");
                    //if (Convert.ToString(dt.Rows[0]["bank"]).Length < 10)
                    //{
                    //    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper().PadLeft(10, ' ') + "</font></td>");
                    //}
                    //else
                    //{
                    //    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper().Substring(0, 10).PadLeft(10, ' ') + "</font></td>");
                    //}
                    //if (Convert.ToString(dt.Rows[0]["Branch"]).Length < 10)
                    //{
                    //    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Branch </td><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper().PadLeft(10, ' ') + "</font></td>");
                    //}
                    //else
                    //{
                    //    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Branch </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper().Substring(0, 10).PadLeft(10, ' ') + "</font></td>");
                    //}
                    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</font></td>");
                    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Branch </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper() + "</font></td>");

                    sb.Append("</table></td></tr>");
                    //  sb.Append("<tr><td style='font-size:14.0pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).PadLeft(10, ' ').ToUpper() + "</td></tr>");
                }
                else if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "4")
                {
                    sb.Append("<tr><td style='width:30%'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode:&nbsp;&nbsp;&nbsp;DD</font></td></tr>");
                    //  sb.Append("<tr><td colspan='3' style='width:30%;border-top:solid 1px black;'><font style='font-size:14.0pt; font-family:Book Antiqua'>PAYORDER&nbsp; :" + Convert.ToString(dt.Rows[0]["cno"]).PadLeft(10, ' ') + "</font></td></tr>");

                    sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr>");
                    sb.Append("<tr><td colspan='3'><table>");
                    // card
                    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>DD No &nbsp; </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</font></td></tr>");
                    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</font></td>");
                    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Branch </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper() + "</font></td>");

                    sb.Append("</table></td></tr>");
                }
                else if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "3")
                {
                    sb.Append("<tr><td colspan='3' style='width:30%'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode:&nbsp;&nbsp;&nbsp;ONLINE</font></td></tr>");

                    // card
                    sb.Append("<tr><td style='width:30%;border-top:solid 1px black;' colspan='3'><font style='font-size:14.0pt; font-family:Book Antiqua'>Reference No. &nbsp; :" + Convert.ToString(dt.Rows[0]["cno"]) + "</font></td></tr>");

                    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</font></td>");

                }

                else if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "5")
                {
                    sb.Append("<tr><td style='width:30%'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode : UPI</font></td></tr>");
                    sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr>");
                    sb.Append("<tr><td colspan='3'><table>");
                    // card
                    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Reference No. &nbsp; </td><td colspan='1'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</font></td></tr>");
                    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</font></td>");
                    sb.Append("</table></td></tr>");
                }
                if (Convert.ToString(discount) != "" && Convert.ToString(dt.Rows[0]["concession_reason"]) != "")
                {
                    sb.Append("<tr><td style='width:30%;><font style='font-size:14.0pt; font-family:Book Antiqua'><b>Concession Reason : &nbsp;" + Convert.ToString(dt.Rows[0]["concession_reason"]) + "</b></font></td></tr>");
                    //sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Concession Reason </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["concession_reason"]).ToUpper() + "</font></td></tr>");
                }
                if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "2")
                {
                    sb.Append("<tr><td colspan='3' style='width:30%'><font style='font-size:14.0pt; font-family:Book Antiqua; color: #d20de8e8;'>Note:If Cheque Bounced,Penalty will be Rs.500/-</font></td></tr>");
                }


                sb.Append("<tr><td style='width:30%; height:90px;'></td>");
                sb.Append("<td style='width:30%; height:90px;'><img style='width:80px; margin:0px; height:69px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/RoundStamp.jpeg")) + "\"/></td></tr>");
                sb.Append("<tr><td style='width:55%'>");
                sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman;'>Generated By:" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "</font>");
                sb.Append("</td><td>");
                sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman;margin-right:0;'>Receiver's Signature </font>");

                sb.Append("</td></tr></table>");

                sb.Append("<Table border='0' cellSpacing='0' cellPadding='0' style=' font-size:10.0pt; font-family:Calibri; width:100%; background:white;'>");
                sb.Append("<tr><td height='20px'></td></tr>");
                sb.Append("<td>");
                //sb.Append("<tr style='color:red' ><td colspan='3' <font style='font-size:10.5pt;   font-family:Times New Roman; '>NOTE:" + Convert.ToString(dt.Rows[0]["Note"]) + "</font>");
                sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman; color:red;'>Note: After admission, total fees/ part of fees, once paid will not be refunded or transferable or adjustable for cancellation of admission under any circumstances.</font>");
                sb.Append("</td></tr>");
                sb.Append("</table>");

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
            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false))
            {
                sw.WriteLine("");
                sw.Close();
            }
        }

        return FileName + ".html";
    }

    public object createTextFileFeeReceipt(DataTable dt, string FileName, string HeaderName)
    {
        try
        {
            OperationClass operation = new OperationClass();
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["UserName"]))))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["Username"])));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles") + Convert.ToString(HttpContext.Current.Session["Username"]) + "/" + FileName + ".html");
            if (ff.Exists)
                ff.Delete();
            StringBuilder sb = new StringBuilder();

            DataTable orgdt = operation.GetTable4Command("Select * from tblOrgMaster");


            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<BR>");
            if (dt.Rows.Count < 65536)
            {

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


                if (Convert.ToString(dt.Rows[0]["batch_code"]) == "JR.COLLEGE")
                {
                    sb.Append("<Table align='center' style='margin-top:10px;'><tr><td align='center'><font style='font-size:20px; font-family:Book Antiqua;'> <b>FEE - RECEIPT</b></font></td></tr><tr><td align='center'><b>JUNIOR COLLEGE</b></td></tr></Table>");
                }
                else
                {
                    sb.Append("<Table align='center' style='margin-top:10px;'><tr><td align='center'><font style='font-size:20px; font-family:Book Antiqua;'> <b>FEE - RECEIPT</b></font></td></tr><tr><td align='center'><b>" + Convert.ToString(dt.Rows[0]["batch_code"]) + "</b></td></tr></Table>");
                }


                sb.Append("<table align='center' cellSpacing='0' cellPadding='0'>");

                if (Convert.ToString(dt.Rows[0]["batch_code"]) == "JR.COLLEGE")
                {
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
      <td style='width:25%;'>Student Code</td>
      <td style='width:25%;'>:&nbsp;{3} </td>
      <td style='width:25%;'>Receipt No</td>
      <td style='width:25%;'>:&nbsp;{2} </td>
    </tr>
       
      <tr>
      <td style='width:25%;'>Student's Name </td>
      <td  colspan='3'>:&nbsp;{4} </td>
    </tr>
       <tr>
      <td style='width:25%;'>Standard </td>
      <td  colspan='3'>:&nbsp;{5} </td>
    </tr>
      <tr>
      <td style='width:25%;'>Division </td>
      <td  colspan='3'>:&nbsp;{6} </td>
    </tr>
  </tbody></table>
  </td>
</tr>", Convert.ToString(HttpContext.Current.Session["acadmicyear"]), Convert.ToString(dt.Rows[0]["date"]), Convert.ToString(dt.Rows[0]["ReceiptNo"]), Convert.ToString(dt.Rows[0]["code"]), Convert.ToString(dt.Rows[0]["Name"]), Convert.ToString(dt.Rows[0]["class"]), Convert.ToString(dt.Rows[0]["division"]));
                }
                else
                {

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
                }

                //sb.Append("<tr><td style='font-size:11pt; ' >&nbsp;Division &emsp;&emsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["division"]) + "</td><td style='width:170px; '></td><td style='width:189px; '>Roll No &emsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["Rollnumber"]) + "</td></tr>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td colspan='2' style='font-size:14.0pt;'>&nbsp;Sr No. &emsp;Description's</td><td style='font-size:14.0pt; width:200px; text-align:right; padding-right:10px;'>Amount(Rs.)</td></tr>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr>");
                Int32 i = 1;
                decimal totalAmount = 0;

                string Month = "", Months = "";
                string strmonth = "", str1month = "";
                #region month
                if (Convert.ToString(dt.Rows[0]["fee_type"]) == "9")
                {

                    Int32 intMonth = 0;

                    string previousmonth = operation.ExecuteScalar4Command(
string.Format(@"select isnull(No_Month_Fees,0) from tbladmissionfeemaster where acadmic_year={1} and applicant_type='{0}'", dt.Rows[0]["code"], Convert.ToInt32(HttpContext.Current.Session["Year"])));


                    string NoofMonth_fee = operation.ExecuteScalar4Command(
string.Format(@"select isnull(sum(No_Month_Fees),0) from tblfeemaster where applicant_no='{0}' and fee_type=9 and acadmic_year={1} and isnull(isbounced,0)!=1 and id<{2}", dt.Rows[0]["code"], Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dt.Rows[0]["Id"])));

                    Int32 PMonth = Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee) + 1;

                    intMonth = Convert.ToInt32(dt.Rows[0]["No_Month_Fees"]) - 1;

                    str1month = Convert.ToString(operation.GetMMonth(PMonth.ToString()));
                    strmonth = Convert.ToString(operation.GetMMonth((PMonth + intMonth).ToString()));
                    if (str1month != strmonth)
                        Month = str1month + "-" + strmonth;
                    else
                        Month = str1month;

                }
                #endregion


                #region computer
                if (Convert.ToInt32(dt.Rows[0]["Noofcompmonth"]) > 0)
                {
                    Int32 intMonths = 0, PMonth = 0; string str2 = "", str21 = "";

                    string previousmonth = operation.ExecuteScalar4Command(
string.Format(@"select isnull(b.noofcomputermonth,0)
 from tblstudentmaster a,tbladmissionfeemaster b,tblbatchmaster c where b.batch_code=c.batchcode and b.class_name=c.batch_for and 
convert(varchar,student_code)=applicant_type and b.acadmic_year={1} and isnull(iscancelled,0)=0 and b.acadmic_year=c.acadmic_year and 
student_code={0}", dt.Rows[0]["code"], Convert.ToInt32(HttpContext.Current.Session["Year"])));

                    string NoofMonth_fee = operation.ExecuteScalar4Command(
string.Format(@"select sum(Nofocompmonth)from tblfeemaster where applicant_no='{0}' and fee_type in (9,3) and acadmic_year={1} and id<{2}", dt.Rows[0]["code"], Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dt.Rows[0]["Id"])));

                    if (Convert.ToInt32(dt.Rows[0]["comp"]) == 1)
                    {
                        intMonths = Convert.ToInt32(dt.Rows[0]["Noofcompmonth"]) * 1 - 1;
                        PMonth = Convert.ToInt32(Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee)) * 1 + 1;
                    }
                    else if (Convert.ToInt32(dt.Rows[0]["comp"]) == 2)
                    {
                        intMonths = Convert.ToInt32(dt.Rows[0]["Noofcompmonth"]) * 3 - 1;
                        PMonth = Convert.ToInt32(Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee)) * 3 + 1;
                    }
                    else if (Convert.ToInt32(dt.Rows[0]["comp"]) == 3)
                    {
                        intMonths = Convert.ToInt32(dt.Rows[0]["Noofcompmonth"]) * 6 - 1;
                        PMonth = Convert.ToInt32(Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee)) * 6 + 1;
                    }
                    else if (Convert.ToInt32(dt.Rows[0]["comp"]) == 4)
                    {
                        intMonths = Convert.ToInt32(dt.Rows[0]["Noofcompmonth"]) * 12 - 1;
                        PMonth = Convert.ToInt32(Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee)) * 12 + 1;
                    }

                    str21 = Convert.ToString(operation.GetMMonth(PMonth.ToString()));
                    str2 = Convert.ToString(operation.GetMMonth((PMonth + intMonths).ToString()));
                    if (str21 == str2)
                        Months = str21;
                    else
                        Months = str21 + "-" + str2;
                }
                #endregion

                if (Convert.ToString(dt.Rows[0]["Month_Fee"]) != "" && Convert.ToString(dt.Rows[0]["Month_Fee"]) != "" && Convert.ToString(dt.Rows[0]["Month_Fee"]) != "0" && Convert.ToString(dt.Rows[0]["Month_Fee"]) != "0.00")
                {
                    sb.Append("<tr><td style='width:500px; font-size:14.0pt;'>&nbsp;" + i + "&emsp;&emsp;&emsp;Tuition Fee</td><td style=' width:150px;font-size:14.0pt; '>" + Month + "</td>");
                    sb.Append("<td style='width:150px; font-size:14.0pt;  text-align:right; padding-right:20px;'>&emsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["Month_Fee"]) * Convert.ToInt32(dt.Rows[0]["No_Month_Fees"])).PadLeft(10, ' ') + "</td></tr>");
                    totalAmount += Convert.ToDecimal(dt.Rows[0]["Month_Fee"]) * Convert.ToInt32(dt.Rows[0]["No_Month_Fees"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["batch_code"]) == "JR.COLLEGE")
                {
                    //if (Convert.ToString(dt.Rows[0]["term_fee_I"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "0" && Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "0.00")
                    //{
                    //    sb.Append("<tr><td style='width:500px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Tuition/Term 1 Fee</td><td style=' width:150px;font-size:14.0pt; '></td>");
                    //    sb.Append("<td style=' width:150px; font-size:14.0pt;   text-align:right; padding-right:20px;'>&emsp;&nbsp;&nbsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["Term_Fee_I"])).PadLeft(10, ' ') + "</td></tr>");
                    //    totalAmount += Convert.ToDecimal(dt.Rows[0]["Term_Fee_I"]);
                    //    i++;
                    //}
                    if (Convert.ToString(dt.Rows[0]["term_fee_I"]) != "" && Convert.ToString(dt.Rows[0]["term_fee_I"]) != "" && Convert.ToString(dt.Rows[0]["term_fee_I"]) != "0" && Convert.ToString(dt.Rows[0]["term_fee_I"]) != "0.00")
                    {
                        sb.Append("<tr><td style='width:500px; font-size:14.0pt;'>&nbsp;" + i + "&emsp;&emsp;&emsp;I-Term Fee</td><td style=' width:150px;font-size:14.0pt; '></td>");
                        sb.Append("<td style='width:150px; font-size:14.0pt;  text-align:right; padding-right:20px;'>&emsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["Term_Fee_I"])).PadLeft(10, ' ') + "</td></tr>");
                        totalAmount += Convert.ToDecimal(dt.Rows[0]["Term_Fee_I"]);
                        i++;
                    }
                }
                else
                {
                    //if (Convert.ToString(dt.Rows[0]["term_fee_I"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "0" && Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "0.00")
                    //{
                    //    sb.Append("<tr><td style='width:500px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;I-Term Fee</td><td style=' width:150px;font-size:14.0pt; '></td>");
                    //    sb.Append("<td style=' width:150px; font-size:14.0pt;    text-align:right;'>&emsp;&nbsp;&nbsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["Term_Fee_I"])).PadLeft(10, ' ') + "</td></tr>");
                    //    totalAmount += Convert.ToDecimal(dt.Rows[0]["Term_Fee_I"]);
                    //    i++;
                    //}
                    if (Convert.ToString(dt.Rows[0]["term_fee_I"]) != "" && Convert.ToString(dt.Rows[0]["term_fee_I"]) != "" && Convert.ToString(dt.Rows[0]["term_fee_I"]) != "0" && Convert.ToString(dt.Rows[0]["term_fee_I"]) != "0.00")
                    {
                        sb.Append("<tr><td style='width:500px; font-size:14.0pt;'>&nbsp;" + i + "&emsp;&emsp;&emsp;I-Term Fee</td><td style=' width:150px;font-size:14.0pt; '></td>");
                        sb.Append("<td style='width:150px; font-size:14.0pt;  text-align:right; padding-right:20px;'>&emsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["Term_Fee_I"])).PadLeft(10, ' ') + "</td></tr>");
                        totalAmount += Convert.ToDecimal(dt.Rows[0]["Term_Fee_I"]);
                        i++;
                    }
                }

                if (Convert.ToString(dt.Rows[0]["batch_code"]) == "JR.COLLEGE")
                {
                    if (Convert.ToString(dt.Rows[0]["term_fee_II"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "0" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "0.00")
                    {
                        sb.Append("<tr><td style='width:500px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Tuition/Term 2 Fee</td><td style=' width:150px;font-size:14.0pt; '></td>");
                        sb.Append("<td style=' width:150px; font-size:14.0pt;    text-align:right; padding-right:20px;'>" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["Term_Fee_II"])).PadLeft(10, ' ') + "</td></tr>");
                        totalAmount += Convert.ToDecimal(dt.Rows[0]["Term_Fee_II"]);
                        i++;
                    }
                }
                else
                {
                    if (Convert.ToString(dt.Rows[0]["term_fee_II"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "0" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "0.00")
                    {
                        sb.Append("<tr><td style='width:500px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;II-Term Fee</td><td style=' width:150px;font-size:14.0pt; '></td>");
                        sb.Append("<td style=' width:150px; font-size:14.0pt;    text-align:right; padding-right:20px;'>" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["Term_Fee_II"])).PadLeft(10, ' ') + "</td></tr>");

                        totalAmount += Convert.ToDecimal(dt.Rows[0]["Term_Fee_II"]);
                        i++;
                    }
                }


                if (Convert.ToString(dt.Rows[0]["computer_fee"]) != "" && Convert.ToString(dt.Rows[0]["computer_fee"]) != "" && Convert.ToString(dt.Rows[0]["computer_fee"]) != "0" && Convert.ToString(dt.Rows[0]["computer_fee"]) != "0.00")
                {
                    sb.Append("<tr><td style='width:500px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Computer Fee</td><td style=' width:150px;font-size:14.0pt; '>" + Months + "</td>");
                    sb.Append("<td style=' width:150px; font-size:14.0pt;  text-align:right; padding-right:20px;'>" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["computer_fee"]) * Convert.ToInt32(dt.Rows[0]["Noofcompmonth"])).PadLeft(10, ' ') + "</font></td></tr>");
                    totalAmount += Convert.ToDecimal(dt.Rows[0]["computer_fee"]) * Convert.ToInt32(dt.Rows[0]["Noofcompmonth"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["ExamFee"]) != "" && Convert.ToString(dt.Rows[0]["ExamFee"]) != "" && Convert.ToString(dt.Rows[0]["ExamFee"]) != "0" && Convert.ToString(dt.Rows[0]["ExamFee"]) != "0.00")
                {
                    sb.Append("<tr><td style='width:500px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Exam Fee</td><td style=' width:150px;font-size:14.0pt; '></td>");
                    sb.Append("<td style=' width:150px; font-size:14.0pt;  text-align:right; padding-right:20px;'>&emsp;&nbsp;&nbsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["ExamFee"])).PadLeft(10, ' ') + "</td></tr>");
                    totalAmount += Convert.ToDecimal(dt.Rows[0]["ExamFee"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["installmentfee"]) != "" && Convert.ToString(dt.Rows[0]["installmentfee"]) != "" && Convert.ToString(dt.Rows[0]["installmentfee"]) != "0" && Convert.ToString(dt.Rows[0]["installmentfee"]) != "0.00")
                {
                    sb.Append("<tr><td style='width:500px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Installment / Other Fee</td><td style=' width:150px;font-size:14.0pt; '></td>");
                    sb.Append("<td style=' width:150px; font-size:14.0pt;  text-align:right; padding-right:20px;'>&emsp;&nbsp;&nbsp;&nbsp;&nbsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["installmentfee"])).PadLeft(10, ' ') + "</td></tr>");
                    totalAmount += Convert.ToDecimal(dt.Rows[0]["installmentfee"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["latefee"]) != "" && Convert.ToString(dt.Rows[0]["latefee"]) != "" && Convert.ToString(dt.Rows[0]["latefee"]) != "0" && Convert.ToString(dt.Rows[0]["latefee"]) != "0.00")
                {
                    sb.Append("<tr><td style='width:500px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Late Fee</td><td style=' width:150px;font-size:14.0pt; '></td>");
                    sb.Append("<td style=' width:150px; font-size:14.0pt;  text-align:right; padding-right:20px;'>&emsp;&nbsp;&nbsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["latefee"])).PadLeft(10, ' ') + "</td></tr>");
                    totalAmount += Convert.ToDecimal(dt.Rows[0]["latefee"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["Penalty_amount"]) != "0" && Convert.ToString(dt.Rows[0]["Penalty_amount"]) != "0.00" && (dt.Rows[0]["Penalty_amount"]) != "")
                {
                    sb.Append("<tr><td style='width:500px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Penalty Amount</td><td style=' width:150px;font-size:14.0pt; '></td>");
                    sb.Append("<td style=' width:150px; font-size:14.0pt;  text-align:right; padding-right:20px;'> &emsp;&nbsp;&nbsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["Penalty_amount"])).PadLeft(10, ' ') + "</td></tr>");
                    totalAmount += Convert.ToDecimal(dt.Rows[0]["Penalty_amount"]);
                    i++;
                }



                //if (Convert.ToString(dt.Rows[0]["paymentmode"]) != "3")
                //{
                sb.Append("<tr><td colspan='6' style='border-top:solid 1px black'></td><tr>");
                sb.Append("<tr><td style='width:189px; font-size:14pt; '><b>Total Fees &emsp;&emsp;&emsp; &emsp;" + Convert.ToDecimal(dt.Rows[0]["batchtotal"]) + "</b></td>");
                //sb.Append("<td style='width:189px; font-size:14pt; ' align='left'><b>Net Amount</b> </td>");
                sb.Append("<td style='width:189px; font-size:14pt; ' align='left'><b>Selected</b></td>");
                if (Convert.ToString(dt.Rows[0]["TotalFee"]) != "0")
                {

                    // sb.Append("<td style=' width:189px; font-size:14.0pt;  text-align:left;'> &emsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["TotalFee"])).PadLeft(10, ' ') + "</td></tr>");
                    sb.Append("<td style='width:189px; font-size:14pt;'><b>&emsp;" + Convert.ToString(totalAmount.ToString().Contains(".") == false ? totalAmount.ToString() + ".00" : totalAmount.ToString()).PadLeft(10, ' ') + "</b></td>");
                }
                else
                {
                    sb.Append("<td style='width:189px; font-size:14pt;'><b>&emsp;" + Convert.ToString(totalAmount.ToString().Contains(".") == false ? totalAmount.ToString() + ".00" : totalAmount.ToString()).PadLeft(10, ' ') + "</b></td>");
                }
                //}
                // sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + Convert.ToString(totaluniformbook.ToString().Contains(".") == false ? totaluniformbook.ToString() + ".00" : totaluniformbook.ToString()).PadLeft(10, ' ') + "</font></td>");


                string Previous_Balance = operation.ExecuteScalar4Command(string.Format(@"select 
isnull(
(select isnull(total_fee,0) from tbladmissionfeemaster where applicant_type='{2}' and acadmic_year={1})
-
(select isnull(Fee_Paid,0)+isnull(Discount_Fee,0)-isnull(latefees,0) from tbladmissionfeemaster where applicant_type='{2}' and acadmic_year={1}  and isnull(isbounced,0)=0)
-
(select isnull(sum(receipt_amount),0) +isnull(sum(Discount),0)-isnull(sum(latefee),0) from tblfeemaster where applicant_no='{2}' and acadmic_year={1} and fee_type in (9,3) 
  and isnull(isbounced,0)=0 and receipt_no <(select receipt_no from tblfeemaster where applicant_no='{2}' and acadmic_year={1} and receipt_no={0} and fee_type=9)),0) 'Previous Balance'
from tbladmissionfeemaster where applicant_type='{2}' and acadmic_year={1}",
                       Convert.ToString(dt.Rows[0]["Receiptno"]), Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(dt.Rows[0]["code"])));


                sb.Append("<tr><td colspan='6' style='border-top:solid 1px black'></td><tr>");
                //sb.Append("<tr><td style='width:189px; font-size:14pt; '><b>Previous Balance &emsp;&emsp; </b>" + Previous_Balance + "</td>");
                sb.Append("<tr><td style='width:189px; font-size:14pt; '><b>Previous Balance&emsp;&nbsp;&nbsp;" + Previous_Balance + "</b></td>");

                sb.Append("<td style='width:30%; font-size:14pt; ' align='left'><b>Received</b></td>");
                if (Convert.ToString(dt.Rows[0]["Discount"]) != "0")
                {

                    //sb.Append("<tr><td style='width:189px; font-size:11pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Installment Fees</td><td style=' width:170px;font-size:11pt; '></td>");
                    sb.Append("<td style='width:189px; font-size:14pt;'><b>&emsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["PaidFee"])).PadLeft(10, ' ') + "</b></td></tr>");
                    //sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + "0.00".PadLeft(10, ' ') + "</font></td></tr>");


                }
                else
                {
                    sb.Append("<td style='width:189px; font-size:14pt;'><b>&emsp;" + Convert.ToString(totalAmount.ToString().Contains(".") == false ? totalAmount.ToString() + ".00" : totalAmount.ToString()).PadLeft(10, ' ') + "</b></td>");
                }
                if (Convert.ToInt32(dt.Rows[0]["Discount"]).ToString() != "0")
                {
                    sb.Append("<tr><td colspan='6' style='border-top:solid 1px black'></td><tr>");

                    //sb.Append("<tr><td style='width:189px; font-size:14pt; '><b>Concession Amount&emsp;&emsp;</b>" + Convert.ToString(dt.Rows[0]["Discount"]) + "</td>");
                    sb.Append("<tr><td style='width:189px; font-size:14pt; '><b>Concession &emsp;&nbsp; &nbsp;" + Convert.ToString(dt.Rows[0]["Discount"]) + "</b></td>");

                    string yearly_Balance = operation.ExecuteScalar4Command(string.Format(@"select 
isnull(
(select isnull(total_fee,0) from tbladmissionfeemaster where applicant_type='{2}' and acadmic_year={1})
-
(select isnull(Fee_Paid,0)+isnull(Discount_Fee,0)-isnull(latefees,0) from tbladmissionfeemaster where applicant_type='{2}' and acadmic_year={1}   and isnull(isbounced,0)=0)
-
(select isnull(sum(receipt_amount),0)+isnull(sum(Discount),0)-isnull(sum(latefee),0)  from tblfeemaster where applicant_no='{2}' and acadmic_year={1}   and isnull(isbounced,0)=0
and fee_type in (9,3) and receipt_no <=(select receipt_no from tblfeemaster where applicant_no='{2}' and acadmic_year={1} and receipt_no={0} and fee_type=9)),0) 'yearly Balancee'
from tbladmissionfeemaster where applicant_type='{2}' and acadmic_year={1}",
                           Convert.ToString(dt.Rows[0]["Receiptno"]), Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(dt.Rows[0]["code"])));
                    sb.Append("<td style='width:30%; font-size:14pt; ' align='left'><b>Balance</td>");
                    if (Convert.ToInt32(dt.Rows[0]["Balance"] == "" ? "0" : dt.Rows[0]["Balance"]).ToString() != "" || Convert.ToInt32(dt.Rows[0]["Balance"] == "" ? "0" : dt.Rows[0]["Balance"]).ToString() != "0" || dt.Rows[0]["Balance"] == DBNull.Value)
                    {
                        sb.Append("<td style='width:189px; font-size:14pt;'> &emsp;&emsp; " + yearly_Balance + "</b></td></tr>");


                    }
                    else
                    {
                        sb.Append("<td style='width:189px; font-size:14pt;'>&emsp;&emsp;&nbsp" + yearly_Balance + "</b></td>");


                    }
                    //sb.Append("<td> &emsp;"  "</td></tr>");
                    //sb.Append("<tr><td   colspan='3' style='font-size:14.0pt;  text-align:left;'>Concession Reason : &emsp;" + Convert.ToString(dt.Rows[0]["discount_note"]).ToUpper() + "</td></tr>");

                    //sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + "0.00".PadLeft(10, ' ') + "</font></td></tr>");
                    //sb.Append("<td style='width:189px font-size:11pt; text-align:right;'><font style='panding-right:120px;'>" + Convert.ToString(dt.Rows[0]["Discount"]) + "</font></td>");
                }
                else
                {
                    string yearly_Balance = operation.ExecuteScalar4Command(string.Format(@"select 
isnull(
(select isnull(total_fee,0) from tbladmissionfeemaster where applicant_type='{2}' and acadmic_year={1})
-
(select isnull(Fee_Paid,0)+isnull(Discount_Fee,0)-isnull(latefees,0) from tbladmissionfeemaster where applicant_type='{2}' and acadmic_year={1}   and isnull(isbounced,0)=0)
-
(select isnull(sum(receipt_amount),0)+isnull(sum(Discount),0)-isnull(sum(latefee),0)  from tblfeemaster where applicant_no='{2}' and acadmic_year={1}   and isnull(isbounced,0)=0
and fee_type in (9,3) and receipt_no <=(select receipt_no from tblfeemaster where applicant_no='{2}' and acadmic_year={1} and receipt_no={0} and fee_type=9)),0) 'yearly Balancee'
from tbladmissionfeemaster where applicant_type='{2}' and acadmic_year={1}",
                                               Convert.ToString(dt.Rows[0]["Receiptno"]), Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(dt.Rows[0]["code"])));

                    sb.Append("<tr><td colspan='6' style='border-top:solid 1px black'></td></tr>");
                    //sb.Append("<tr><td style='width:189px; font-size:14pt; '><b>Concession Amount&emsp;&emsp;</b>" + Convert.ToString(dt.Rows[0]["Discount"]) + "</td>");
                    sb.Append("<tr><td style='width:189px; font-size:14pt;'></td>");

                    sb.Append("<td colspan='2' style='width:189px; font-size:14pt;'><b>Balance &emsp;&emsp;&emsp;&emsp;&emsp;&nbsp" + Convert.ToDecimal(yearly_Balance) + "</b></td></tr>");


                    //sb.Append("<td style='width:30%; font-size:14pt; ' align='left'><b>Balance Amount</b></td>");
                    //if (Convert.ToInt32(dt.Rows[0]["Balance"] == "" ? "0" : dt.Rows[0]["Balance"]).ToString() != "" || Convert.ToInt32(dt.Rows[0]["Balance"] == "" ? "0" : dt.Rows[0]["Balance"]).ToString() != "0" || dt.Rows[0]["Balance"] == DBNull.Value)
                    //{
                    //    sb.Append("<td > &emsp;&emsp; " + yearly_Balance + "</td></tr>");


                    //}
                    //else
                    //{
                    //    sb.Append("<td > &emsp;&emsp; " + yearly_Balance + "</td>");


                    //}
                }




                //if (Convert.ToString(dt.Rows[0]["paymentmode"]) != "3")
                //{

                //}
            }

            if (Convert.ToInt32(dt.Rows[0]["Discount"]).ToString() != "0" && Convert.ToString(dt.Rows[0]["discount_note"]) != "")
            {
                sb.Append("<tr><td colspan='6' style='border-top:solid 1px black'></td><tr>");
                sb.Append("<tr><td colspan='6'>Concession Reason:-" + Convert.ToString(dt.Rows[0]["discount_note"]) + "</td><tr>");
                //sb.Append("<tr><td style='width:30%;><font style='font-size:14.0pt; font-family:Book Antiqua'>Concession Reason :&emsp;&emsp;" + Convert.ToString(dt.Rows[0]["discount_note"]) + "</font></td></tr>");
                //sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + "0.00".PadLeft(10, ' ') + "</font></td></tr>");
                //sb.Append("<td style='width:189px font-size:11pt; text-align:right;'><font style='panding-right:120px;'>" + Convert.ToString(dt.Rows[0]["Discount"]) + "</font></td>");
            }

            sb.Append("<tr><td colspan='3' style='height:30px;'></td></tr>");

            if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "1")
            {
                //if (Convert.ToString(dt.Rows[0]["Isdiscount"]).ToLower() == "true" || dt.Rows[0]["Isdiscount"] == "1")
                //{
                //    sb.Append("<tr><td style='width:30%; text-align: center;'><font style='font-size:14.0pt; font-family:Book Antiqua; color: red; font-weight: bold;'>THIS STUDENT IS RTE STUDENT</font></td></tr>");
                //}
                //else
                sb.Append("<tr><td style='width:30%' colspan='3'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode:&nbsp;&nbsp;&nbsp;CASH</font></td></tr>");
            }
            else if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "2")
            {
                sb.Append("<tr><td style='width:30%' colspan='3'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode:&nbsp;&nbsp;&nbsp;CHEQUE</font></td></tr>");
                // sb.Append("<tr><td colspan='3' style='width:30%;border-top:solid 1px black;'><font style='font-size:14.0pt; font-family:Book Antiqua'>Cheque No&nbsp; :" + Convert.ToString(dt.Rows[0]["cno"]).PadLeft(10, ' ') + "</font></td></tr>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr>");
                sb.Append("<tr><td colspan='3'><table cellspacing='0' cellpadding='0' >");
                // card
                sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Cheque No. &nbsp; </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</font></td></tr>");
                //if (Convert.ToString(dt.Rows[0]["bank"]).Length < 10)
                //{
                //    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper().PadLeft(10, ' ') + "</font></td>");
                //}
                //else
                //{
                //    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper().Substring(0, 10).PadLeft(10, ' ') + "</font></td>");
                //}
                sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</font></td>");

                //if (Convert.ToString(dt.Rows[0]["Branch"]).Length < 10)
                //{
                //    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Branch </td><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper().PadLeft(10, ' ') + "</font></td>");
                //}
                //else
                //{
                //    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Branch </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper().Substring(0, 10).PadLeft(10, ' ') + "</font></td>");
                //}
                sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Branch </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper() + "</font></td>");

                sb.Append("</table></td></tr>");
                //  sb.Append("<tr><td style='font-size:14.0pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).PadLeft(10, ' ').ToUpper() + "</td></tr>");
            }
            else if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "4")
            {
                sb.Append("<tr><td style='width:30%' colspan='3'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode:&nbsp;&nbsp;&nbsp;DD</font></td></tr>");
                //  sb.Append("<tr><td colspan='3' style='width:30%;border-top:solid 1px black;'><font style='font-size:14.0pt; font-family:Book Antiqua'>PAYORDER&nbsp; :" + Convert.ToString(dt.Rows[0]["cno"]).PadLeft(10, ' ') + "</font></td></tr>");

                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr>");
                sb.Append("<tr><td colspan='3'><table cellspacing='0' cellpadding='0' >");
                // card
                sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>DD No &nbsp; </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</font></td></tr>");
                sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</font></td>");
                sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Branch </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper() + "</font></td>");

                sb.Append("</table></td></tr>");
            }
            else if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "3")
            {
                sb.Append("<tr><td colspan='3' style='width:30%'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode:&nbsp;&nbsp;&nbsp;ONLINE</font></td></tr>");

                // card
                sb.Append("<tr><td style='width:30%;border-top:solid 1px black;' colspan='3'><font style='font-size:14.0pt; font-family:Book Antiqua'>Reference No. &nbsp; :" + Convert.ToString(dt.Rows[0]["cno"]) + "</font></td></tr>");

                sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</font></td>");


            }

            else if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "5")
            {
                sb.Append("<tr><td style='width:30%' colspan='3'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode : UPI</font></td></tr>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr>");
                sb.Append("<tr><td colspan='3'><table cellspacing='0' cellpadding='0' >");
                // card
                sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Reference No. &nbsp; </td><td colspan='1'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</font></td></tr>");
                sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</font></td>");

                sb.Append("</table></td></tr>");
            }

            if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "2")
            {
                sb.Append("<tr><td colspan='3' style='width:30%'><font style='font-size:14.0pt; font-family:Book Antiqua; color: #0de88d;'>Note:If Cheque Bounced,Penalty will be Rs.500/-</font></td></tr>");
            }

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
            //sb.Append("<tr style='color:red' ><td colspan='3' <font style='font-size:10.5pt;   font-family:Times New Roman; '>NOTE:" + Convert.ToString(dt.Rows[0]["Note"]) + "</font>");
            sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman; color:red;'>Note: After admission, total fees/ part of fees, once paid will not be refunded or transferable or adjustable for cancellation of admission under any circumstances.</font>");
            sb.Append("</td></tr>");
            sb.Append("</table>");

            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false))
            {
                sw.WriteLine(sb);
                sw.Close();
                sb = null;
            }

        }
        catch (Exception d)
        {

        }
        return FileName + ".html";
    }
    public object createTextFileFeeReceiptold(DataTable dt, string FileName, string HeaderName)
    {
        try
        {
            OperationClass operation = new OperationClass();
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["UserName"]))))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["Username"])));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles") + Convert.ToString(HttpContext.Current.Session["Username"]) + "/" + FileName + ".html");
            if (ff.Exists)
                ff.Delete();
            StringBuilder sb = new StringBuilder();

            DataTable orgdt = operation.GetTable4Command("Select * from tblOrgMaster");


            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<BR>");
            if (dt.Rows.Count < 65536)
            {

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

                if (Convert.ToString(dt.Rows[0]["batch_code"]) == "JR.COLLEGE")
                {
                    sb.Append("<Table align='center' style='margin-top:10px;'><tr><td align='center'><font style='font-size:20px; font-family:Book Antiqua;'> <b>FEE - RECEIPT</b></font></td></tr><tr><td align='center'><b>JUNIOR COLLEGE</b></td></tr></Table>");
                }
                else
                {
                    sb.Append("<Table align='center' style='margin-top:10px;'><tr><td align='center'><font style='font-size:20px; font-family:Book Antiqua;'> <b>FEE - RECEIPT</b></font></td></tr><tr><td align='center'><b>" + Convert.ToString(dt.Rows[0]["batch_code"]) + "</b></td></tr></Table>");
                }

                sb.Append("<table align='center' cellSpacing='0' cellPadding='0'>");

                if (Convert.ToString(dt.Rows[0]["batch_code"]) == "JR.COLLEGE")
                {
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
      <td style='width:25%;'>Student Code</td>
      <td style='width:25%;'>:&nbsp;{3} </td>
      <td style='width:25%;'>Receipt No</td>
      <td style='width:25%;'>:&nbsp;{2} </td>
    </tr>
       
      <tr>
      <td style='width:25%;'>Student's Name </td>
      <td  colspan='3'>:&nbsp;{4} </td>
    </tr>
       <tr>
      <td style='width:25%;'>Standard </td>
      <td  colspan='3'>:&nbsp;{5} </td>
    </tr>
      <tr>
      <td style='width:25%;'>Division </td>
      <td  colspan='3'>:&nbsp;{6} </td>
    </tr>
  </tbody></table>
  </td>
</tr>", Convert.ToString(HttpContext.Current.Session["acadmicyear"]), Convert.ToString(dt.Rows[0]["date"]), Convert.ToString(dt.Rows[0]["ReceiptNo"]), Convert.ToString(dt.Rows[0]["code"]), Convert.ToString(dt.Rows[0]["Name"]), Convert.ToString(dt.Rows[0]["class"]), Convert.ToString(dt.Rows[0]["division"]));
                }
                else
                {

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
                }


                //sb.Append("<tr><td style='font-size:11pt; ' >&nbsp;Division &emsp;&emsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["division"]) + "</td><td style='width:170px; '></td><td style='width:189px; '>Roll No &emsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["Rollnumber"]) + "</td></tr>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td colspan='2' style='font-size:14.0pt;'>&nbsp;Sr No. &emsp;Particular's</td><td style='font-size:14.0pt; width:200px; text-align:right; padding-right:10px;'>Amount(Rs.)</td></tr>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr>");
                Int32 i = 1;
                decimal totalAmount = 0;

                string Month = "", Months = "";
                string strmonth = "", str1month = "";
                #region month
                if (Convert.ToString(dt.Rows[0]["fee_type"]) == "9")
                {

                    Int32 intMonth = 0;

                    string previousmonth = operation.ExecuteScalar4Command(
string.Format(@"select isnull(No_Month_Fees,0) from tbladmissionfeemaster where acadmic_year={1} and applicant_type='{0}'", dt.Rows[0]["code"], Convert.ToInt32(HttpContext.Current.Session["Year"])));


                    string NoofMonth_fee = operation.ExecuteScalar4Command(
string.Format(@"select isnull(sum(No_Month_Fees),0) from tblfeemaster where applicant_no='{0}' and fee_type=9 and acadmic_year={1} and isnull(isbounced,0)!=1 and id<{2}", dt.Rows[0]["code"], Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dt.Rows[0]["Id"])));

                    Int32 PMonth = Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee) + 1;

                    intMonth = Convert.ToInt32(dt.Rows[0]["No_Month_Fees"]) - 1;

                    str1month = Convert.ToString(operation.GetMMonth(PMonth.ToString()));
                    strmonth = Convert.ToString(operation.GetMMonth((PMonth + intMonth).ToString()));
                    if (str1month != strmonth)
                        Month = str1month + "-" + strmonth;
                    else
                        Month = str1month;

                }
                #endregion


                #region computer
                if (Convert.ToInt32(dt.Rows[0]["Noofcompmonth"]) > 0)
                {
                    Int32 intMonths = 0, PMonth = 0; string str2 = "", str21 = "";

                    string previousmonth = operation.ExecuteScalar4Command(
string.Format(@"select isnull(b.noofcomputermonth,0)
 from tblstudentmaster a,tbladmissionfeemaster b,tblbatchmaster c where b.batch_code=c.batchcode and b.class_name=c.batch_for and 
convert(varchar,student_code)=applicant_type and b.acadmic_year={1} and isnull(iscancelled,0)=0 and b.acadmic_year=c.acadmic_year and 
student_code={0}", dt.Rows[0]["code"], Convert.ToInt32(HttpContext.Current.Session["Year"])));

                    string NoofMonth_fee = operation.ExecuteScalar4Command(
string.Format(@"select sum(Nofocompmonth)from tblfeemaster where applicant_no='{0}' and fee_type in (9,3) and acadmic_year={1} and id<{2}", dt.Rows[0]["code"], Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dt.Rows[0]["Id"])));

                    if (Convert.ToInt32(dt.Rows[0]["comp"]) == 1)
                    {
                        intMonths = Convert.ToInt32(dt.Rows[0]["Noofcompmonth"]) * 1 - 1;
                        PMonth = Convert.ToInt32(Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee)) * 1 + 1;
                    }
                    else if (Convert.ToInt32(dt.Rows[0]["comp"]) == 2)
                    {
                        intMonths = Convert.ToInt32(dt.Rows[0]["Noofcompmonth"]) * 3 - 1;
                        PMonth = Convert.ToInt32(Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee)) * 3 + 1;
                    }
                    else if (Convert.ToInt32(dt.Rows[0]["comp"]) == 3)
                    {
                        intMonths = Convert.ToInt32(dt.Rows[0]["Noofcompmonth"]) * 6 - 1;
                        PMonth = Convert.ToInt32(Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee)) * 6 + 1;
                    }
                    else if (Convert.ToInt32(dt.Rows[0]["comp"]) == 4)
                    {
                        intMonths = Convert.ToInt32(dt.Rows[0]["Noofcompmonth"]) * 12 - 1;
                        PMonth = Convert.ToInt32(Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee)) * 12 + 1;
                    }

                    str21 = Convert.ToString(operation.GetMMonth(PMonth.ToString()));
                    str2 = Convert.ToString(operation.GetMMonth((PMonth + intMonths).ToString()));
                    if (str21 == str2)
                        Months = str21;
                    else
                        Months = str21 + "-" + str2;
                }
                #endregion

                if (Convert.ToString(dt.Rows[0]["Month_Fee"]) != "" && Convert.ToString(dt.Rows[0]["Month_Fee"]) != "" && Convert.ToString(dt.Rows[0]["Month_Fee"]) != "0" && Convert.ToString(dt.Rows[0]["Month_Fee"]) != "0.00")
                {
                    sb.Append("<tr><td style='width:500px; font-size:14.0pt;'>&nbsp;" + i + "&emsp;&emsp;&emsp;Tuition Fee</td><td style=' width:150px;font-size:14.0pt; '>" + Month + "</td>");
                    sb.Append("<td style='width:150px; font-size:14.0pt;  text-align:right; padding-right:2px;'>&emsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["Month_Fee"]) * Convert.ToInt32(dt.Rows[0]["No_Month_Fees"])).PadLeft(10, ' ') + "</td></tr>");
                    totalAmount += Convert.ToDecimal(dt.Rows[0]["Month_Fee"]) * Convert.ToInt32(dt.Rows[0]["No_Month_Fees"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["batch_code"]) == "JR.COLLEGE")
                {
                    if (Convert.ToString(dt.Rows[0]["term_fee_I"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "0" && Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "0.00")
                    {
                        sb.Append("<tr><td style='width:500px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Tuition/Term 1 Fee</td><td style=' width:150px;font-size:14.0pt; '></td>");
                        sb.Append("<td style=' width:150px; font-size:14.0pt;   text-align:right; padding-right:2px;'>&emsp;&nbsp;&nbsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["Term_Fee_I"])).PadLeft(10, ' ') + "</td></tr>");
                        totalAmount += Convert.ToDecimal(dt.Rows[0]["Term_Fee_I"]);
                        i++;
                    }
                }
                else
                {
                    if (Convert.ToString(dt.Rows[0]["term_fee_I"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "0" && Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "0.00")
                    {
                        sb.Append("<tr><td style='width:500px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;I-Term Fee</td><td style=' width:150px;font-size:14.0pt; '></td>");
                        sb.Append("<td style=' width:150px; font-size:14.0pt;    text-align:right; padding-right:2px;'>&emsp;&nbsp;&nbsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["Term_Fee_I"])).PadLeft(10, ' ') + "</td></tr>");
                        totalAmount += Convert.ToDecimal(dt.Rows[0]["Term_Fee_I"]);
                        i++;
                    }
                }

                if (Convert.ToString(dt.Rows[0]["batch_code"]) == "JR.COLLEGE")
                {
                    if (Convert.ToString(dt.Rows[0]["term_fee_II"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "0" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "0.00")
                    {
                        sb.Append("<tr><td style='width:500px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Tuition/Term 2 Fee</td><td style=' width:150px;font-size:14.0pt; '></td>");
                        sb.Append("<td style=' width:150px; font-size:14.0pt;   text-align:right; padding-right:2px;'>&emsp;&nbsp;&nbsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["Term_Fee_II"])).PadLeft(10, ' ') + "</td></tr>");
                        totalAmount += Convert.ToDecimal(dt.Rows[0]["Term_Fee_II"]);
                        i++;
                    }
                }
                else
                {
                    if (Convert.ToString(dt.Rows[0]["term_fee_II"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "0" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "0.00")
                    {
                        sb.Append("<tr><td style='width:500px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;II-Term Fee</td><td style=' width:150px;font-size:14.0pt; '></td>");
                        sb.Append("<td style=' width:150px; font-size:14.0pt;   text-align:right; padding-right:2px;'>&emsp;&nbsp;&nbsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["Term_Fee_II"])).PadLeft(10, ' ') + "</td></tr>");
                        totalAmount += Convert.ToDecimal(dt.Rows[0]["Term_Fee_II"]);
                        i++;
                    }
                }


                if (Convert.ToString(dt.Rows[0]["computer_fee"]) != "" && Convert.ToString(dt.Rows[0]["computer_fee"]) != "" && Convert.ToString(dt.Rows[0]["computer_fee"]) != "0" && Convert.ToString(dt.Rows[0]["computer_fee"]) != "0.00")
                {
                    sb.Append("<tr><td style='width:500px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Computer Fee</td><td style=' width:150px;font-size:14.0pt; '>" + Months + "</td>");
                    sb.Append("<td style=' width:150px; font-size:14.0pt;  text-align:right; padding-right:2px;'>&emsp;&nbsp;&nbsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["computer_fee"]) * Convert.ToInt32(dt.Rows[0]["Noofcompmonth"])).PadLeft(10, ' ') + "</font></td></tr>");
                    totalAmount += Convert.ToDecimal(dt.Rows[0]["computer_fee"]) * Convert.ToInt32(dt.Rows[0]["Noofcompmonth"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["ExamFee"]) != "" && Convert.ToString(dt.Rows[0]["ExamFee"]) != "" && Convert.ToString(dt.Rows[0]["ExamFee"]) != "0" && Convert.ToString(dt.Rows[0]["ExamFee"]) != "0.00")
                {
                    sb.Append("<tr><td style='width:500px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Exam Fee</td><td style=' width:150px;font-size:14.0pt; '></td>");
                    sb.Append("<td style=' width:150px; font-size:14.0pt;  text-align:right; padding-right:2px;'>&emsp;&nbsp;&nbsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["ExamFee"])).PadLeft(10, ' ') + "</td></tr>");
                    totalAmount += Convert.ToDecimal(dt.Rows[0]["ExamFee"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["installmentfee"]) != "" && Convert.ToString(dt.Rows[0]["installmentfee"]) != "" && Convert.ToString(dt.Rows[0]["installmentfee"]) != "0" && Convert.ToString(dt.Rows[0]["installmentfee"]) != "0.00")
                {
                    sb.Append("<tr><td style='width:500px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Installment / Other Fee</td><td style=' width:150px;font-size:14.0pt; '></td>");
                    sb.Append("<td style=' width:150px; font-size:14.0pt;  text-align:right; padding-right:2px;'>&emsp;&nbsp;&nbsp;&nbsp;&nbsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["installmentfee"])).PadLeft(10, ' ') + "</td></tr>");
                    totalAmount += Convert.ToDecimal(dt.Rows[0]["installmentfee"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["latefee"]) != "" && Convert.ToString(dt.Rows[0]["latefee"]) != "" && Convert.ToString(dt.Rows[0]["latefee"]) != "0" && Convert.ToString(dt.Rows[0]["latefee"]) != "0.00")
                {
                    sb.Append("<tr><td style='width:500px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Late Fee</td><td style=' width:150px;font-size:14.0pt; '></td>");
                    sb.Append("<td style=' width:150px; font-size:14.0pt;  text-align:right; padding-right:2px;'>&emsp;&nbsp;&nbsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["latefee"])).PadLeft(10, ' ') + "</td></tr>");
                    totalAmount += Convert.ToDecimal(dt.Rows[0]["latefee"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["Penalty_amount"]) != "0" && Convert.ToString(dt.Rows[0]["Penalty_amount"]) != "0.00" && (dt.Rows[0]["Penalty_amount"]) != "")
                {
                    sb.Append("<tr><td style='width:500px; font-size:14.0pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Penalty Amount</td><td style=' width:150px;font-size:14.0pt; '></td>");
                    sb.Append("<td style=' width:150px; font-size:14.0pt;  text-align:right; padding-right:2px;'> &emsp;&nbsp;&nbsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["Penalty_amount"])).PadLeft(10, ' ') + "</td></tr>");
                    totalAmount += Convert.ToDecimal(dt.Rows[0]["Penalty_amount"]);
                    i++;
                }



                //if (Convert.ToString(dt.Rows[0]["paymentmode"]) != "3")
                //{
                sb.Append("<tr><td colspan='6' style='border-top:solid 1px black'></td><tr>");
                sb.Append("<tr><td style='width:189px; font-size:14pt; '><b>Yearly Fee &emsp;&emsp;&emsp; &emsp; </b>" + Convert.ToDecimal(dt.Rows[0]["batchtotal"]) + "</td>");
                //sb.Append("<td style='width:189px; font-size:14pt; ' align='left'><b>Net Amount</b> </td>");
                sb.Append("<td style='width:189px; font-size:14pt; ' align='left'><b>Selected Amount</b> </td>");
                if (Convert.ToString(dt.Rows[0]["TotalFee"]) != "0")
                {

                    // sb.Append("<td style=' width:189px; font-size:14.0pt;  text-align:left;'> &emsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["TotalFee"])).PadLeft(10, ' ') + "</td></tr>");
                    sb.Append("<td style=' width:150px; font-size:14.0pt;  text-align:right; padding-right:2px;'> &emsp;&emsp;" + Convert.ToString(totalAmount.ToString().Contains(".") == false ? totalAmount.ToString() + ".00" : totalAmount.ToString()).PadLeft(10, ' ') + "</td>");
                }
                else
                {
                    sb.Append("<td style=' width:150px; font-size:14.0pt;  text-align:right; padding-right:2px;'> &emsp;&emsp;" + Convert.ToString(totalAmount.ToString().Contains(".") == false ? totalAmount.ToString() + ".00" : totalAmount.ToString()).PadLeft(10, ' ') + "</td>");
                }
                //}
                // sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + Convert.ToString(totaluniformbook.ToString().Contains(".") == false ? totaluniformbook.ToString() + ".00" : totaluniformbook.ToString()).PadLeft(10, ' ') + "</font></td>");


                string Previous_Balance = operation.ExecuteScalar4Command(string.Format(@"select 
isnull(
(select isnull(total_fee,0) from tbladmissionfeemaster where applicant_type='{2}' and acadmic_year={1})
-
(select isnull(Fee_Paid,0)+isnull(Discount_Fee,0)-isnull(latefees,0) from tbladmissionfeemaster where applicant_type='{2}' and acadmic_year={1}  and isnull(isbounced,0)=0)
-
(select isnull(sum(receipt_amount),0) +isnull(sum(Discount),0)-isnull(sum(latefee),0) from tblfeemaster where applicant_no='{2}' and acadmic_year={1} and fee_type in (9,3) 
  and isnull(isbounced,0)=0 and receipt_no <(select receipt_no from tblfeemaster where applicant_no='{2}' and acadmic_year={1} and receipt_no={0} and fee_type=9)),0) 'Previous Balance'
from tbladmissionfeemaster where applicant_type='{2}' and acadmic_year={1}",
                       Convert.ToString(dt.Rows[0]["Receiptno"]), Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(dt.Rows[0]["code"])));


                sb.Append("<tr><td colspan='6' style='border-top:solid 1px black'></td><tr>");
                sb.Append("<tr><td style='width:189px; font-size:14pt; '><b>Previous Balance &emsp;&emsp; </b>" + Previous_Balance + "</td>");
                sb.Append("<td style='width:30%; font-size:14pt; ' align='left'><b>Received Amount</b></td>");
                if (Convert.ToString(dt.Rows[0]["Discount"]) != "0")
                {

                    //sb.Append("<tr><td style='width:189px; font-size:11pt; '>&nbsp;" + i + "&emsp;&emsp;&emsp;Installment Fees</td><td style=' width:170px;font-size:11pt; '></td>");
                    sb.Append("<td style=' width:150px; font-size:14.0pt;  text-align:right; padding-right:2px;'> &emsp;&emsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["PaidFee"])).PadLeft(10, ' ') + "</td></tr>");

                    //sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + "0.00".PadLeft(10, ' ') + "</font></td></tr>");


                }
                else
                {
                    sb.Append("<td  style=' width:150px; font-size:14.0pt;  text-align:right; padding-right:2px;'> &emsp;&emsp;" + Convert.ToString(totalAmount.ToString().Contains(".") == false ? totalAmount.ToString() + ".00" : totalAmount.ToString()).PadLeft(10, ' ') + "</td>");
                }
                if (Convert.ToInt32(dt.Rows[0]["Discount"]).ToString() != "0")
                {
                    sb.Append("<tr><td colspan='6' style='border-top:solid 1px black'></td><tr>");

                    sb.Append("<tr><td style='width:189px; font-size:14pt; '><b>Concession Amount&emsp;&emsp;</b>" + Convert.ToString(dt.Rows[0]["Discount"]) + "</td>");


                    string yearly_Balance = operation.ExecuteScalar4Command(string.Format(@"select 
isnull(
(select isnull(total_fee,0) from tbladmissionfeemaster where applicant_type='{2}' and acadmic_year={1})
-
(select isnull(Fee_Paid,0)+isnull(Discount_Fee,0)-isnull(latefees,0) from tbladmissionfeemaster where applicant_type='{2}' and acadmic_year={1}   and isnull(isbounced,0)=0)
-
(select isnull(sum(receipt_amount),0)+isnull(sum(Discount),0)-isnull(sum(latefee),0)  from tblfeemaster where applicant_no='{2}' and acadmic_year={1}   and isnull(isbounced,0)=0
and fee_type in (9,3) and receipt_no <=(select receipt_no from tblfeemaster where applicant_no='{2}' and acadmic_year={1} and receipt_no={0} and fee_type=9)),0) 'yearly Balancee'
from tbladmissionfeemaster where applicant_type='{2}' and acadmic_year={1}",
                           Convert.ToString(dt.Rows[0]["Receiptno"]), Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(dt.Rows[0]["code"])));
                    sb.Append("<td style='width:30%; font-size:14pt; ' align='left'><b>Balance Amount</b></td>");
                    if (Convert.ToInt32(dt.Rows[0]["Balance"] == "" ? "0" : dt.Rows[0]["Balance"]).ToString() != "" || Convert.ToInt32(dt.Rows[0]["Balance"] == "" ? "0" : dt.Rows[0]["Balance"]).ToString() != "0" || dt.Rows[0]["Balance"] == DBNull.Value)
                    {
                        sb.Append("<td  style=' width:150px; font-size:14.0pt;  text-align:right; padding-right:2px;' > &emsp;&emsp; " + yearly_Balance + "</td></tr>");


                    }
                    else
                    {
                        sb.Append("<td  style=' width:150px; font-size:14.0pt;  text-align:right; padding-right:2px;' > &emsp;&emsp; " + yearly_Balance + "</td></tr>");


                    }
                    //sb.Append("<td> &emsp;"  "</td></tr>");
                    //sb.Append("<tr><td   colspan='3' style='font-size:14.0pt;  text-align:left;'>Concession Reason : &emsp;" + Convert.ToString(dt.Rows[0]["discount_note"]).ToUpper() + "</td></tr>");

                    //sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + "0.00".PadLeft(10, ' ') + "</font></td></tr>");
                    //sb.Append("<td style='width:189px font-size:11pt; text-align:right;'><font style='panding-right:120px;'>" + Convert.ToString(dt.Rows[0]["Discount"]) + "</font></td>");
                }





                //if (Convert.ToString(dt.Rows[0]["paymentmode"]) != "3")
                //{

                //}
            }

            if (Convert.ToInt32(dt.Rows[0]["Discount"]).ToString() != "0" && Convert.ToString(dt.Rows[0]["discount_note"]) != "")
            {
                sb.Append("<tr><td colspan='6' style='border-top:solid 1px black'></td><tr>");
                sb.Append("<tr><td colspan='6'>Concession Reason:-" + Convert.ToString(dt.Rows[0]["discount_note"]) + "</td><tr>");
                //sb.Append("<tr><td style='width:30%;><font style='font-size:14.0pt; font-family:Book Antiqua'>Concession Reason :&emsp;&emsp;" + Convert.ToString(dt.Rows[0]["discount_note"]) + "</font></td></tr>");
                //sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + "0.00".PadLeft(10, ' ') + "</font></td></tr>");
                //sb.Append("<td style='width:189px font-size:11pt; text-align:right;'><font style='panding-right:120px;'>" + Convert.ToString(dt.Rows[0]["Discount"]) + "</font></td>");
            }

            sb.Append("<tr><td colspan='3' style='height:30px;'></td></tr>");


            if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "1")
            {
                //if (Convert.ToString(dt.Rows[0]["Isdiscount"]).ToLower() == "true" || dt.Rows[0]["Isdiscount"] == "1")
                //{
                //    sb.Append("<tr><td style='width:30%; text-align: center;'><font style='font-size:14.0pt; font-family:Book Antiqua; color: red; font-weight: bold;'>THIS STUDENT IS RTE STUDENT</font></td></tr>");
                //}
                //else
                sb.Append("<tr><td style='width:30%' colspan='3'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode:&nbsp;&nbsp;&nbsp;CASH</font></td></tr>");
            }
            else if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "2")
            {
                sb.Append("<tr><td style='width:30%' colspan='3'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode:&nbsp;&nbsp;&nbsp;CHEQUE</font></td></tr>");
                // sb.Append("<tr><td colspan='3' style='width:30%;border-top:solid 1px black;'><font style='font-size:14.0pt; font-family:Book Antiqua'>Cheque No&nbsp; :" + Convert.ToString(dt.Rows[0]["cno"]).PadLeft(10, ' ') + "</font></td></tr>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr>");
                sb.Append("<tr><td colspan='3'><table cellspacing='0' cellpadding='0' >");
                // card
                sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Cheque No. &nbsp; </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</font></td></tr>");
                //if (Convert.ToString(dt.Rows[0]["bank"]).Length < 10)
                //{
                //    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper().PadLeft(10, ' ') + "</font></td>");
                //}
                //else
                //{
                //    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper().Substring(0, 10).PadLeft(10, ' ') + "</font></td>");
                //}
                sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</font></td>");

                //if (Convert.ToString(dt.Rows[0]["Branch"]).Length < 10)
                //{
                //    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Branch </td><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper().PadLeft(10, ' ') + "</font></td>");
                //}
                //else
                //{
                //    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Branch </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper().Substring(0, 10).PadLeft(10, ' ') + "</font></td>");
                //}
                sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Branch </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper() + "</font></td>");

                sb.Append("</table></td></tr>");
                //  sb.Append("<tr><td style='font-size:14.0pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).PadLeft(10, ' ').ToUpper() + "</td></tr>");
            }
            else if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "4")
            {
                sb.Append("<tr><td style='width:30%' colspan='3'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode:&nbsp;&nbsp;&nbsp;DD</font></td></tr>");
                //  sb.Append("<tr><td colspan='3' style='width:30%;border-top:solid 1px black;'><font style='font-size:14.0pt; font-family:Book Antiqua'>PAYORDER&nbsp; :" + Convert.ToString(dt.Rows[0]["cno"]).PadLeft(10, ' ') + "</font></td></tr>");

                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr>");
                sb.Append("<tr><td colspan='3'><table cellspacing='0' cellpadding='0' >");
                // card
                sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>DD No &nbsp; </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</font></td></tr>");
                sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</font></td>");
                sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Branch </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper() + "</font></td>");

                sb.Append("</table></td></tr>");
            }
            else if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "3")
            {
                sb.Append("<tr><td colspan='3' style='width:30%'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode:&nbsp;&nbsp;&nbsp;ONLINE</font></td></tr>");

                // card
                sb.Append("<tr><td style='width:30%;border-top:solid 1px black;' colspan='3'><font style='font-size:14.0pt; font-family:Book Antiqua'>Reference No. &nbsp; :" + Convert.ToString(dt.Rows[0]["cno"]) + "</font></td></tr>");

                sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</font></td>");


            }

            else if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "5")
            {
                sb.Append("<tr><td style='width:30%' colspan='3'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode : UPI</font></td></tr>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr>");
                sb.Append("<tr><td colspan='3'><table cellspacing='0' cellpadding='0' >");
                // card
                sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Reference No. &nbsp; </td><td colspan='1'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</font></td></tr>");
                sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</font></td>");

                sb.Append("</table></td></tr>");
            }

            if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "2")
            {
                sb.Append("<tr><td colspan='3' style='width:30%'><font style='font-size:14.0pt; font-family:Book Antiqua; color: #0de88d;'>Note:If Cheque Bounced,Penalty will be Rs.500/-</font></td></tr>");
            }

            sb.Append("<tr><td style='width:30%; height:90px;'></td>");
            //sb.Append("<td style='width:30%; height:90px;'><img style='width:80px; margin:0px; height:69px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/RoundStamp.jpeg")) + "\"/></td></tr>");
            sb.Append("<tr><td style='width:55%'>");
            sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman;'>Generated By:" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "</font>");
            sb.Append("</td><td colspan='3'>");
            sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman;margin-right:0;'>Receiver's Signature </font>");

            sb.Append("</td></tr></table>");

            sb.Append("<Table border='0' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; width:100%; background:white;'>");
            sb.Append("<tr><td height='20px'></td></tr>");
            sb.Append("<td>");
            //sb.Append("<tr style='color:red' ><td colspan='3' <font style='font-size:10.5pt;   font-family:Times New Roman; '>NOTE:" + Convert.ToString(dt.Rows[0]["Note"]) + "</font>");
            sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman; color:red;'>Note: After admission, total fees/ part of fees, once paid will not be refunded or transferable or adjustable for cancellation of admission under any circumstances.</font>");
            sb.Append("</td></tr>");
            sb.Append("</table>");

            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false))
            {
                sw.WriteLine(sb);
                sw.Close();
                sb = null;
            }

        }
        catch (Exception d)
        {

        }
        return FileName + ".html";
    }

    [WebMethod]
    public static void ViewFile1(string ReceiptNo, string type, string Year)
    {
        try
        {
            OperationClass operationclass = new OperationClass();
            if (type.ToUpper() == "MISF")
            {
                string applicantno = string.Format(@" select Applicant_No from tbladditionfee where Acadmic_Year={0} and  Receipt_No={1} ", Year, ReceiptNo);
                DataTable dt1 = operationclass.GetTable4Command(applicantno);
                if (Convert.ToInt32(dt1.Rows[0]["Applicant_No"]) != 0)
                {
                    string sqll = string.Format(@"select distinct penalty_amount, upper(companyname) SchoolName,ltrim(rtrim(g.address)) Address,e.Receipt_no Receiptno,e.Roll_Number RollNumber,upper(e.SurName+' '+e.Name) as 'Name',
case when isnull(e.Gr_Number,0)=0 then 'N.A' else e.Gr_Number end 'GRNumber',e.Applicant_no 'code', e.Receipt_Amount 'TotalFee',
e.Receipt_Amount 'PaidFee',0 'Balance',convert(varchar,e.Created_On,103) date,c.Class_Name 'Class',e.Receipt_amount,
isnull(upper(e.Division),'') division,e.additional_fee_type,b.batchcode,c.Class_name,ltrim(rtrim(g.address)),
case when ltrim(rtrim(e.Cheque_DD_No))='null' then '0' else isnull(e.Cheque_DD_No,0) end cno,convert(varchar(12),e.Cheque_date,103) cdate,
isnull(e.Bank_Name,'') bank,isnull(e.Branch,'') Branch , e.paymentmode, f.currency 
from tblbatchmaster b,tblclassmaster c,tblstudentmaster d, tbladditionfee e,tblcompanymaster g,tblfeemaster f
where e.applicant_no=d.student_code  and convert(varchar,e.batch_code) =convert(varchar,b.batchcode)  and 
ltrim(rtrim(e.Class_Name))=ltrim(rtrim(c.Class_Name)) and f.acadmic_year=g.companycode and f.acadmic_year=b.acadmic_year and
c.division=f.division and ltrim(rtrim(e.Class_Name))=ltrim(rtrim(f.Class_id)) and f.fee_type=7 and e.receipt_no={0} and 
e.acadmic_year={1} ", ReceiptNo, Year);
                    DataTable dt = operationclass.GetTable4Command(sqll);
                    //HttpContext.Current.Session["FileName"] = operationclass.createadditionalTextFile(dt, "additionalfeereceipt.txt", "");
                    ParentsLogin_Paidfeenewdetails esadasd = new ParentsLogin_Paidfeenewdetails();

                    HttpContext.Current.Session["FileName"] = esadasd.createadditionalTextFile_inHtml(dt, "additionalfeereceipt.txt", "Additional Fee Receipt");
                }
                else
                {
                    string sqll = string.Format(@"select convert(varchar,Created_on,103) date,*,upper(SurName+' '+Name) as 'Name' from tbladditionfee where receipt_no={0}  and acadmic_year={1} ", ReceiptNo, System.Convert.ToInt32(HttpContext.Current.Session["Year"]));
                    DataTable dt = operationclass.GetTable4Command(sqll);
                    //HttpContext.Current.Session["FileName"] = operationclass.createadditionalTextFile(dt, "additionalfeereceipt.txt", "");
                    ParentsLogin_Paidfeenewdetails esadasd = new ParentsLogin_Paidfeenewdetails();

                    HttpContext.Current.Session["FileName"] = esadasd.createadditionalTextFile_inHtml(dt, "additionalfeereceipt.txt", "Additional Fee Receipt");
                }
            }
            else if (type.ToUpper() == "OF")
            {
                string sqll = string.Format(@"select distinct upper(companyname) SchoolName,ltrim(rtrim(g.address)) Address,e.Receipt_no Receiptno,e.Roll_Number RollNumber,upper(SurName+' '+Name) as 'Name',
case when isnull(e.Gr_Number,0)=0 then 'N.A' else e.Gr_Number end 'GRNumber',e.Applicant_no 'code', e.Receipt_Amount 'TotalFee',
e.Receipt_Amount 'PaidFee',0 'Balance',Penalty_Amount,convert(varchar,e.Created_On,103) date,c.Roman_Keyword 'Class',e.Receipt_amount,
isnull(upper(e.Division),'') division,e.other_fee_type,b.batchcode,c.Class_name,e.balance_amount,e.Cansessionamount,e.Consessiondescription,
case when ltrim(rtrim(e.Cheque_DD_No))='null' then '0' else isnull(e.Cheque_DD_No,0) end cno,convert(varchar(12),e.Cheque_date,103) cdate,
isnull(e.Bank_Name,'') bank,isnull(e.Branch,'') Branch, e.paymentmode , e.currency 
from tblbatchmaster b,tblclassmaster c,tblstudentmaster d, tblotherfee e,tblcompanymaster g,tblfeemaster f
where e.applicant_no=d.student_code  and convert(varchar,e.batch_code)=convert(varchar,b.batchcode)  and 
convert(varchar,e.Class_name) = convert(varchar,c.Class_name) and f.acadmic_year=g.companycode and f.acadmic_year=b.acadmic_year and
c.division=f.division and 
ltrim(rtrim(e.Class_name))=ltrim(rtrim(f.Class_id)) and fee_type=14  and e.receipt_no={0} and e.acadmic_year={1} ",
ReceiptNo, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                DataTable dt = operationclass.GetTable4Command(sqll);
                ParentsLogin_Paidfeenewdetails other = new ParentsLogin_Paidfeenewdetails();
                HttpContext.Current.Session["FileName"] = other.createotherTextFile_other(dt, "otherfeereceipt.txt", "Other Fee Receipt");
            }
            else if (type.ToUpper() == "UF")
            {
                string sqll = string.Format(@"select distinct upper(companyname) SchoolName,ltrim(rtrim(g.address)) Address,e.Receipt_no Receiptno,e.Roll_Number RollNumber,upper(SurName+' '+Name) as 'Name',
case when isnull(e.Gr_Number,0)=0 then 'N.A' else e.Gr_Number end 'GRNumber',e.Applicant_no 'code', e.Receipt_Amount 'TotalFee',
e.Receipt_Amount 'PaidFee',Penalty_Amount,convert(varchar,e.Created_On,103) date,c.Roman_Keyword 'Class',e.Receipt_amount,
isnull(upper(e.Division),'') division,f.uniform_type,e.No_Of_set,e.Uniform_size,f.Uniform_fee,b.batchcode,c.Class_name,e.balance_amount,e.Cansessionamount,e.Consessiondescription,
case when ltrim(rtrim(e.Cheque_DD_No))='null' then '0' else isnull(e.Cheque_DD_No,0) end cno,convert(varchar(12),e.Cheque_date,103) cdate,
isnull(e.Bank_Name,'') bank,isnull(e.Branch,'') Branch,  e.paymentmode , e.currency   
from tblbatchmaster b,tblclassmaster c,tblstudentmaster d, tbluniformfee e,tblcompanymaster g,tblfeemaster f
where e.applicant_no=d.student_code  and convert(varchar,e.batch_code)=convert(varchar,b.batchcode)  and 
convert(varchar,e.Class_name) = convert(varchar,c.Class_name) and f.acadmic_year=g.companycode and f.acadmic_year=b.acadmic_year and
c.division=f.division and f.Fee_type=5 and 
ltrim(rtrim(e.Class_name))=ltrim(rtrim(f.Class_id)) and fee_type=5 and e.receipt_no={0} and e.acadmic_year={1}", ReceiptNo, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                DataTable dt = operationclass.GetTable4Command(sqll);
                ParentsLogin_Paidfeenewdetails motiUniform = new ParentsLogin_Paidfeenewdetails();
                HttpContext.Current.Session["FileName"] = motiUniform.createuniformTextFileextra_UniforminHtml(dt, "Uniformfeereceipt", "UNIFORM FEE RECEIPT", 1);
            }
            else if (type.ToUpper() == "BOF")
            {
                string moti123 = string.Format(@"select distinct upper(companyname) SchoolName,ltrim(rtrim(isnull(g.address,''))) address,e.Receipt_no Receiptno,
e.Roll_Number RollNumber,e.currency,
upper(isnull(SurName,'')+' '+isnull(Name,'')) as 'Name',case when 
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
b.BatchCode=c.BatchCode and a.Batch_code=e.Batch_code and b.Acadmic_year=e.Acadmic_year and a.Receipt_No=e.Receipt_No and ltrim(rtrim(a.Class_ID))=ltrim(rtrim(c.Class_Name)) and e.receipt_no={0} and fee_type=6 and 
a.acadmic_year={1}", ReceiptNo, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                DataTable book_fee = operationclass.GetTable4Command(moti123);
                ParentsLogin_Paidfeenewdetails MC_BK = new ParentsLogin_Paidfeenewdetails();
                HttpContext.Current.Session["FileName"] = MC_BK.createbookTextFile_book_fee(book_fee, "bookfeereceipt", "BOOK FEE RECEIPT", 0);
            }
        }
        catch (Exception)
        {

            throw;
        }

    }
    public object createbookTextFile_book_fee(DataTable dt, string FileName, string HeaderName, Int32 isuniform)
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
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:100%;background:white;'>");
                sb.Append("<Tr><Td align='right' rowspan='3' style='margin:0px;'>");
                //                sb.Append("<img style='width:85px; margin:0px; height:80px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");

                //                sb.Append("</td>");
                //                sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;&emsp;&emsp;&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>
                //                    <font style='font-size:12.0pt;text-align:center; font-family:cooper black; marin:0px; color:blue;'>&emsp;" + Convert.ToString(dt.Rows[0]["SchoolName"]) + "</font></Td>");
                //                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:center;'>" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(a)) + "</Td></Tr>");
                //                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:center;color:red;'>" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(b)) + "</Td></Tr>");
                sb.Append("</td></tr></Table>");
                sb.Append("</header>");
                sb.Append("<Table style='width:100%; text-align:center;'><tr><td  style='width:100%; align:center;'><font style='font-size:20px; font-family:calibri;'> <b>RECEIPT</b></font></td></tr></Table>");
                Int32 i = 1;
                decimal totaluniformbook = 0;
                sb.Append("<Table style='width:576px;'>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________<td>");
                //sb.Append("<tr><td style='font-size:11pt; ' colspan='2'>&nbsp;Acadmic Year &emsp;:&nbsp;" + Convert.ToString(HttpContext.Current.Session["acadmicyear"]) + "</td><td style='width:189px; font-size:11pt; '>Date &emsp;&emsp;&emsp;&emsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["date"]) + "</td>");
                //sb.Append("</tr>");
                //sb.Append("<tr><td style='font-size:11pt; ' colspan='2'>&nbsp;Receipt No &emsp;&emsp;&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["ReceiptNo"]) + "</td><td style='width:189px; '>Student Code &nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["code"]) + "</td></tr>");
                //sb.Append("<tr><td style='font-size:11pt; ' colspan='3'>&nbsp;Student Name &nbsp;&emsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["Name"]) + "</td></tr>");
                ////sb.Append("<tr><td style='font-size:11pt; ' >&nbsp;Student Code &nbsp;&nbsp;&emsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["code"]) + "</td><td style='width:170px; '></td><td style='width:189px; '>Class &emsp;&emsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["class"]) + "</td></tr>");

                sb.Append("<tr><td style='font-size:14.0pt;' colspan='4'>&nbsp;Academic Year&nbsp;&nbsp;&nbsp;&nbsp;:&nbsp;" + Convert.ToString(HttpContext.Current.Session["acadmicyear"]) + "&emsp;&emsp;&nbsp;Date&emsp;&emsp;&emsp;&nbsp;&nbsp;&nbsp;:" + Convert.ToString(dt.Rows[0]["date"]) + "</td>");
                sb.Append("</tr>");
                // sb.Append("<tr><td style='font-size:14.0pt; ' colspan='2'>&nbsp;Receipt No &emsp;&emsp;&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["ReceiptNo"]) + "</td><td style='width:189px; font-size:14.0pt; '>Student Code &nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["code"]) + "</td></tr>");
                sb.Append("<tr><td style='font-size:14.0pt; ' colspan='1'>&nbsp;Receipt No &emsp;&emsp;&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["ReceiptNo"]) + "</td><td style='font-size:14.0pt;'colspan='2'>&emsp;&emsp;&emsp;Student Code&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["code"]) + "</td></tr>");
                // sb.Append("<tr><td style='font-size:14.0pt; ' colspan='3'>&nbsp;Student's Name &nbsp;&emsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["Name"]) + "</td></tr>");
                sb.Append("<tr><td style='font-size:13.0pt; ' colspan='3'>&nbsp;Student's Name&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["Name"]) + "</td></tr>");
                sb.Append("<tr><td style='font-size:12.0pt;'colspan='4' >&nbsp;Class &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;:&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["class"]) + "&emsp;&emsp;&emsp;&nbsp;&nbsp;&nbsp;Division&emsp;&emsp;&emsp;&nbsp;&nbsp;&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["division"]) + "</td></tr>");

                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td colspan='2'>&nbsp;Sr No. &nbsp;&emsp;Particular</td><td style='font-size:11pt; width:189px; ' >Amount(Rs.)</td></tr>");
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
                    sb.Append("<tr><td colspan='2' style='width:189px; font-size:11pt; '>&nbsp;" + j + "&emsp;&nbsp;<span style='word-wrap: break-word;'>" + Convert.ToString(dtbookType.Rows[0]["booktype"]) + "</span></td>");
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
                sb.Append("<tr><td style='width:189px; font-size:11pt; '>Net Amount</td><td style='width:170px '></td>");
                sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + Totalamount + "</font></td>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td style='width:189px; font-size:11pt; '>Balance Amount</td><td style='width:170px '></td>");
                sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + Convert.ToString(dt.Rows[0]["balance_amount"]).PadLeft(10, ' ') + "</font></td>");


                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "2")
                {

                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Payment Mode:&nbsp;&nbsp;&nbsp;CHEQUE</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Cheque No &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper() + "</td></tr>");

                }
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "3")
                {

                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Payment Mode:&nbsp;&nbsp;&nbsp;ONLINE</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Reference No &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</td></tr>");
                    //sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).PadLeft(10, ' ').ToUpper() + "</td></tr>");

                }
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "4")
                {

                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Payment Mode:&nbsp;&nbsp;&nbsp;DD</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>DD No &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper() + "</td></tr>");

                }
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "5")
                {

                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Payment Mode:&nbsp;&nbsp;&nbsp;UPI</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Reference No &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</td></tr>");
                    //sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).PadLeft(10, ' ').ToUpper() + "</td></tr>");

                }
                if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "1")
                {
                    sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                    sb.Append("<tr><td style='width:30%'><font style='font-size:11pt; font-family:Times New Roman'>Payment Mode:&nbsp;&nbsp;&nbsp;CASH</font></td></tr>");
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
                    sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                    sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Note: Cheque Bounced Penalty &emsp;Rs.500/-</td></tr>");
                    sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Received By&emsp;&emsp;&emsp;&emsp;:&nbsp;&nbsp;" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "</td></tr>");
                    sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Receiver's Signature&emsp;:</td></tr>");
                }
                else
                {
                    //sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                    //sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'> Received By&emsp;&emsp;&emsp;&emsp;:&nbsp;&nbsp;" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "</td></tr>");
                    //sb.Append("<tr></tr><br/><br><tr><td style='width:189px; font-size:11pt; ' colspan='3'> Receiver's Signature&emsp;:</td></tr>");
                }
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
                //sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman; color:red;'>Note: After admission, total fees/ part of fees, once paid will not be refunded or transferable or adjustable for cancellation of admission under any circumstances.</font>");
                sb.Append("</td></tr>");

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
    public object createuniformTextFileextra_UniforminHtml(DataTable dt, string FileName, string HeaderName, Int32 isuniform)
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
                    {
                        if (ie == 3)
                        {
                            b = b + " " + str[ie];
                        }
                        else
                        {
                            b = b + "," + str[ie];
                        }
                    }
                    else if (ie < 3)
                    {
                        if (ie != 0)
                        {
                            a = a + "" + str[ie].Trim() + "," + " ";
                        }
                        else
                        {
                            a = a + "" + str[ie] + "," + " ";
                        }
                    }
                }
                //sb.Append("<header valign='top'>");
                //sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:100%;background:white;'>");
                //sb.Append("<Tr><Td align='right' rowspan='3' style='margin:0px;'>");              
                //sb.Append(@"<Td style='text-align:center;margin:0px; '><font style='font-size:12.0pt;text-align:center; font-family:cooper black; marin:0px; color:blue;'>&emsp;" + Convert.ToString(dt.Rows[0]["SchoolName"]) + "</font></Td>");
                //sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:center;'>" + Convert.ToString(dt.Rows[0]["address"]) + "</Td></Tr>");               
                //sb.Append("</td></tr></Table>");
                //sb.Append("</header>");

                sb.Append("<header valign='top'>");
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:Book Antiqua; width:100%;background:white;'>");
                sb.Append("<Tr><Td align='right' rowspan='4' style='margin:0px;'>");
                sb.Append("<img style='width:85px; margin:0px; height:80px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                sb.Append("<Td align='left' style='padding-left: 20px;'>");
                sb.Append("<span style='font-size:18px; font-family:Book Antiqua;color:#03789c;'><b>" + Convert.ToString(orgdt.Rows[0]["orgname"]) + " </b></span></td>");
                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; color:#03789c;  padding-left: 20px;'>" + Convert.ToString(orgdt.Rows[0]["address"]) + "</Td></Tr>");

                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; color:#03789c; padding-left: 20px;'>Tel: " + Convert.ToString(orgdt.Rows[0]["telephoneno"]) + "  " + Convert.ToString(orgdt.Rows[0]["alternateno"]) + "</Td></Tr>");
                sb.Append("</td></tr></Table>");

                sb.Append("</header>");

                Int32 i = 1, set1 = 0, set2 = 0;

                string type = "", size = "", set = "0", unifee1 = "0", unifee2 = "0";
                type = Convert.ToString(dt.Rows[0]["uniform_type"]);
                set = Convert.ToString(dt.Rows[0]["no_of_set"]);
                size = Convert.ToString(dt.Rows[0]["Uniform_size"]);

                string[] sts = set.Split(',');
                string[] tpes = type.Split(',');
                string[] szes = size.Split(',');

                string uni1 = "", uni2 = "";
                for (int p = 0; p < tpes.Length; p++)
                {
                    if (p == 0)
                    {
                        uni1 = operation.ExecuteScalar4Command(string.Format(@"select distinct isnull(type,0) 
from tbluniformtypemaster f where acadmic_year={0} and ID={1}", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(tpes[0])));
                        unifee1 = operation.ExecuteScalar4Command(string.Format(@"select ISNULL(NewAmount,0) from tblUniformFeeMasterNew 
                        where Acadmic_Year={0} and Uniform_type={1} and Size='{2}'", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(tpes[p]), Convert.ToString(szes[p])));
                        set1 = Convert.ToInt32(sts[0]);
                    }
                    else if (p == 1)
                    {
                        uni2 = operation.ExecuteScalar4Command(string.Format(@"select distinct isnull(type,0) 
from tbluniformtypemaster f where acadmic_year={0} and ID={1}", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(tpes[1])));
                        unifee2 = operation.ExecuteScalar4Command(string.Format(@"select ISNULL(NewAmount,0) from tblUniformFeeMasterNew 
                        where Acadmic_Year={0} and Uniform_type={1} and Size='{2}'", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(tpes[p]), Convert.ToString(szes[p])));

                        set2 = Convert.ToInt32(sts[1]);
                    }
                }
                // sb.Append("<Table style='width:100%; text-align:center;'><tr><td  style='width:100%; align:center; color:RED;'><font style='font-size:20px; font-family:calibri;'> <b>RECEIPT</b></font></td></tr></Table>");
                if (Convert.ToString(dt.Rows[0]["batchcode"]) == "JR.COLLEGE")
                {
                    sb.Append("<Table align='center' style='margin-top:10px;'><tr><td align='center'><font style='font-size:20px; font-family:Book Antiqua;'> <b>UNIFORM - RECEIPT</b></font></td></tr><tr><td align='center'><b>JUNIOR COLLEGE</b></td></tr></Table>");
                }
                else
                {
                    sb.Append("<Table align='center' style='margin-top:10px;'><tr><td align='center'><font style='font-size:20px; font-family:Book Antiqua;'> <b>UNIFORM - RECEIPT</b></font></td></tr><tr><td align='center'><b>" + Convert.ToString(dt.Rows[0]["batchcode"]) + "</b></td></tr></Table>");
                }
                decimal Totalamount = 0;
                decimal totaluniformbook = 0;
                //sb.Append("<Table style='width:576px;'>");
                //sb.Append("<tr><td colspan='3'>_____________________________________________________________________<td>");               
                //sb.Append("<tr><td style='font-size:14.0pt;' colspan='1'>&nbsp;Academic Year </td><td style='font-size:14.0pt;' colspan='1'>:&nbsp;" + Convert.ToString(HttpContext.Current.Session["acadmicyear"]) + " </td><td style='font-size:14.0pt;' colspan='1'>Date </td><td style='font-size:14.0pt;' colspan='1'>:&nbsp;" + Convert.ToString(dt.Rows[0]["date"]) + "</td>");
                //sb.Append("</tr>");              
                //sb.Append("<tr><td style='font-size:14.0pt; ' colspan='1'>&nbsp;Receipt No </td><td style='font-size:14.0pt;' colspan='1'>:&nbsp;" + Convert.ToString(dt.Rows[0]["ReceiptNo"]) + "</td><td style='font-size:14.0pt;'colspan='1'>Student Code </td><td style='font-size:14.0pt;' colspan='1'>:&nbsp;" + Convert.ToString(dt.Rows[0]["code"]) + "</td></tr>");               
                //sb.Append("<tr><td style='font-size:13.0pt; ' colspan='1'>&nbsp;Student's Name </td><td style='font-size:14.0pt;' colspan='1'>:&nbsp;" + Convert.ToString(dt.Rows[0]["Name"]) + "</td></tr>");
                //sb.Append("<tr><td style='font-size:12.0pt;'colspan='1' >&nbsp;Class </td><td style='font-size:14.0pt;' colspan='1'>:&nbsp;" + Convert.ToString(dt.Rows[0]["class"]) + "</td><td style='font-size:14.0pt;' colspan='1'>Division</td><td style='font-size:14.0pt;' colspan='1'>:&nbsp;" + Convert.ToString(dt.Rows[0]["division"]) + "</td></tr>");

                //sb.Append("</Table>");
                //sb.Append("<Table style='width:576px;'>");
                sb.Append("<table align='center' cellSpacing='0' cellPadding='0'>");

                if (Convert.ToString(dt.Rows[0]["batchcode"]) == "JR.COLLEGE")
                {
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
      <td style='width:25%;'>Student Code</td>
      <td style='width:25%;'>:&nbsp;{3} </td>
      <td style='width:25%;'>Receipt No</td>
      <td style='width:25%;'>:&nbsp;{2} </td>
    </tr>
       
      <tr>
      <td style='width:25%;'>Student's Name </td>
      <td  colspan='3'>:&nbsp;{4} </td>
    </tr>
       <tr>
      <td style='width:25%;'>Standard </td>
      <td  colspan='3'>:&nbsp;{5} </td>
    </tr>
      <tr>
      <td style='width:25%;'>Division </td>
      <td  colspan='3'>:&nbsp;{6} </td>
    </tr>
  </tbody></table>
  </td>
</tr>", Convert.ToString(HttpContext.Current.Session["acadmicyear"]), Convert.ToString(dt.Rows[0]["date"]), Convert.ToString(dt.Rows[0]["ReceiptNo"]), Convert.ToString(dt.Rows[0]["code"]), Convert.ToString(dt.Rows[0]["Name"]), Convert.ToString(dt.Rows[0]["class"]), Convert.ToString(dt.Rows[0]["division"]));
                }
                else
                {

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
                }
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td colspan='2'>&nbsp;Sr No. &nbsp; &emsp;Particular</td><td style='font-size:11pt; width:189px; ' >Amount(Rs.)</td></tr>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");

                if (Convert.ToString(dt.Rows[0]["PaidFee"]) != "0" && Convert.ToString(dt.Rows[0]["PaidFee"]) != "0.00" && (dt.Rows[0]["PaidFee"]) != "")
                {
                    sb.Append("<tr><td style='width:189px; font-size:11pt; '>&nbsp;" + i + "&emsp;&nbsp;&nbsp;Uniform Fee</td><td style=' width:170px;font-size:11pt; '></td>");
                    sb.Append("<td style=' width:189px; font-size:11pt;  text-align:right;'> <font style='padding-right:120px;'>" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["PaidFee"])).PadLeft(10, ' ') + "</font></td></tr>");
                    if (uni1 != "" && uni2 != "")
                        sb.Append("<tr><td style='width:189px; font-size:11pt;' colspan='2'>&emsp; &emsp;Uniform Type&emsp; &emsp;" + Convert.ToString(uni1) + " ,<br>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;" + Convert.ToString(uni2) + "</br></td></tr>");
                    else if (uni1 != "" && uni2 == "")
                        sb.Append("<tr><td style='width:189px; font-size:11pt;' colspan='2'>&emsp; &emsp;Uniform Type&emsp; &emsp;" + Convert.ToString(uni1) + "</td></tr>");
                    //if (uni1 != "" && uni2 != "")
                    //    sb.Append("<td style='width:170px; font-size:11pt; text-align:center; '>" + Convert.ToString(uni1) + " , " + Convert.ToString(uni2) + "</td><td style=' width:189px;font-size:11pt; '></td></tr>");
                    //else if (uni1 != "" && uni2 == "")
                    //    sb.Append("<td style='width:170px; font-size:11pt; text-align:center; '>" + Convert.ToString(uni1) + "</td><td style=' width:189px;font-size:11pt; '></td></tr>");
                    if (set1 != 0 && set2 != 0)
                        sb.Append("<tr><td style='width:189px; font-size:11pt;' colspan='2'>&emsp; &emsp;No of Set&emsp;&emsp;&emsp; &emsp;" + Convert.ToString(set1) + " , " + Convert.ToString(set2) + "</td></tr>");
                    else if (set1 != 0 && set2 == 0)
                        sb.Append("<tr><td style='width:189px; font-size:11pt;' colspan='2'>&emsp; &emsp;No of Set&emsp;&emsp;&emsp; &emsp;" + Convert.ToString(set1) + "</td></tr>");
                    //if (set1 != 0 && set2 != 0)
                    //    sb.Append("<td style='width:170px; font-size:11pt; text-align:center; '>" + Convert.ToString(set1) + " , " + Convert.ToString(set2) + "</td><td style=' width:189px;font-size:11pt; '></td></tr>");
                    //else if (set1 != 0 && set2 == 0)
                    //    sb.Append("<td style='width:170px; font-size:11pt; text-align:center; '>" + Convert.ToString(set1) + "</td><td style=' width:189px;font-size:11pt; '></td></tr>");

                    totaluniformbook += Convert.ToDecimal(dt.Rows[0]["PaidFee"]);
                    i++;
                }

                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td style='width:189px; font-size:11pt; '>Fee Paid</td><td style='width:170px '></td>");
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
                sb.Append("<tr><td style='width:189px; font-size:11pt; '>Net Amount</td><td style='width:170px '></td>");
                sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + Convert.ToString(dt.Rows[0]["uniform_fee"]).PadLeft(10, ' ') + "</font></td>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td style='width:189px; font-size:11pt; '>Balance Amount</td><td style='width:170px '></td>");
                sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + Convert.ToString(dt.Rows[0]["balance_amount"]).PadLeft(10, ' ') + "</font></td>");

                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "2")
                {

                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Payment Mode:&nbsp;&nbsp;&nbsp;CHEQUE</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Cheque No &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper() + "</td></tr>");

                }
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "3")
                {

                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Payment Mode:&nbsp;&nbsp;&nbsp;ONLINE</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Reference No &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</td></tr>");
                    //sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).PadLeft(10, ' ').ToUpper() + "</td></tr>");

                }
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "4")
                {

                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Payment Mode:&nbsp;&nbsp;&nbsp;DD</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>DD No &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper() + "</td></tr>");

                }
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "5")
                {

                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Payment Mode:&nbsp;&nbsp;&nbsp;UPI</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Reference No &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</td></tr>");
                    //sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).PadLeft(10, ' ').ToUpper() + "</td></tr>");

                }
                if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "1")
                {
                    //sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                    sb.Append("<tr><td style='width:30%'><font style='font-size:11pt; font-family:Times New Roman'>Payment Mode:&nbsp;&nbsp;&nbsp;CASH</font></td></tr>");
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
                    sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                    sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Note: Cheque Bounced Penalty &emsp;Rs.200/-</td></tr>");
                    //sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Received By&emsp;&emsp;&emsp;&emsp;:&nbsp;&nbsp;" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "</td></tr>");
                    // sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Receiver's Signature&emsp;:</td></tr>");
                }
                else
                {
                    //sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Received By&emsp;&emsp;&emsp;&emsp;:&nbsp;&nbsp;" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "</td></tr>");
                    //sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Receiver's Signature&emsp;:</td></tr>");
                }

                sb.Append("<tr><td style='width:30%; height:90px;'></td>");
                //sb.Append("<td style='width:30%; height:90px;'><img style='width:80px; margin:0px; height:69px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/RoundStamp.jpeg")) + "\"/></td></tr>");
                sb.Append("<tr><td style='width:55%'>");
                sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman;'>Generated By:" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "</font>");
                sb.Append("</td><td colspan='3'>");
                sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman;margin-right:0;'>Receiver's Signature </font>");

                sb.Append("</td></tr></table>");

                sb.Append("<Table border='0' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; width:100%; background:white;'>");
                sb.Append("<tr><td height='20px'></td></tr>");
                sb.Append("<td>");
                //sb.Append("<tr style='color:red' ><td colspan='3' <font style='font-size:10.5pt;   font-family:Times New Roman; '>NOTE:" + Convert.ToString(dt.Rows[0]["Note"]) + "</font>");
                sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman; color:red;'>Note: After admission, total fees/ part of fees, once paid will not be refunded or transferable or adjustable for cancellation of admission under any circumstances.</font>");
                sb.Append("</td></tr>");
                sb.Append("</table>");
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
    public object createadditionalTextFile_inHtml(DataTable dt, string FileName, string HeaderName)
    {
        try
        {
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["UserName"]))))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["Username"])));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles") + Convert.ToString(HttpContext.Current.Session["Username"]) + "/" + FileName + ".html");
            if (ff.Exists)
                ff.Delete();
            StringBuilder sb = new StringBuilder();
            OperationClass operation = new OperationClass();
            DataTable orgdt = operation.GetTable4Command("Select * from tblOrgMaster");
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<BR>");
            if (dt.Rows.Count < 65536)
            {

                string address = Convert.ToString(dt.Rows[0]["address"]);
                var str = address.Split(','); string a = "", b = "";
                for (int ie = 0; ie < str.Length; ie++)
                {
                    if (ie > 2)
                    {
                        if (ie == 3)
                        {
                            b = b + " " + str[ie];
                        }
                        else
                        {
                            b = b + "," + str[ie];
                        }
                    }
                    else if (ie < 3)
                    {
                        if (ie != 0)
                        {
                            a = a + "" + str[ie].Trim() + "," + " ";
                        }
                        else
                        {
                            a = a + "" + str[ie] + "," + " ";
                        }
                    }
                }
                sb.Append("<header valign='top'>");
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:Book Antiqua; width:100%;background:white;'>");
                sb.Append("<Tr><Td align='right' rowspan='4' style='margin:0px;'>");
                sb.Append("<img style='width:85px; margin:0px; height:80px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                sb.Append("<Td align='left' style='padding-left: 20px;'>");
                sb.Append("<span style='font-size:18px; font-family:Book Antiqua;color:#03789c;'><b>" + Convert.ToString(orgdt.Rows[0]["orgname"]) + " </b></span></td>");
                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; color:#03789c;  padding-left: 20px;'>" + Convert.ToString(orgdt.Rows[0]["address"]) + "</Td></Tr>");

                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; color:#03789c; padding-left: 20px;'>Tel: " + Convert.ToString(orgdt.Rows[0]["telephoneno"]) + "  " + Convert.ToString(orgdt.Rows[0]["alternateno"]) + "</Td></Tr>");
                sb.Append("</td></tr></Table>");

                sb.Append("</header>");

                if (Convert.ToString(dt.Rows[0]["batchcode"]) == "JR.COLLEGE")
                {
                    sb.Append("<Table align='center' style='margin-top:10px;'><tr><td align='center'><font style='font-size:20px; font-family:Book Antiqua;'> <b>MISCELLANEOUS - RECEIPT</b></font></td></tr><tr><td align='center'><b>JUNIOR COLLEGE</b></td></tr></Table>");
                }
                else
                {
                    sb.Append("<Table align='center' style='margin-top:10px;'><tr><td align='center'><font style='font-size:20px; font-family:Book Antiqua;'> <b>MISCELLANEOUS - RECEIPT</b></font></td></tr><tr><td align='center'><b>" + Convert.ToString(dt.Rows[0]["batchcode"]) + "</b></td></tr></Table>");
                }

                sb.Append("<table align='center' cellSpacing='0' cellPadding='0'>");

                if (Convert.ToString(dt.Rows[0]["batchcode"]) == "JR.COLLEGE")
                {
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
      <td style='width:25%;'>Student Code</td>
      <td style='width:25%;'>:&nbsp;{3} </td>
      <td style='width:25%;'>Receipt No</td>
      <td style='width:25%;'>:&nbsp;{2} </td>
    </tr>
       
      <tr>
      <td style='width:25%;'>Student's Name </td>
      <td  colspan='3'>:&nbsp;{4} </td>
    </tr>
       <tr>
      <td style='width:25%;'>Standard </td>
      <td  colspan='3'>:&nbsp;{5} </td>
    </tr>
      <tr>
      <td style='width:25%;'>Division </td>
      <td  colspan='3'>:&nbsp;{6} </td>
    </tr>
  </tbody></table>
  </td>
</tr>", Convert.ToString(HttpContext.Current.Session["acadmicyear"]), Convert.ToString(dt.Rows[0]["date"]), Convert.ToString(dt.Rows[0]["ReceiptNo"]), Convert.ToString(dt.Rows[0]["code"]), Convert.ToString(dt.Rows[0]["Name"]), Convert.ToString(dt.Rows[0]["class"]), Convert.ToString(dt.Rows[0]["division"]));
                }
                else
                {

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
                }

                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td colspan='2'>&nbsp;Sr No. &nbsp;&emsp;Particular</td><td style='font-size:11pt; width:189px; ' >Amount(Rs.)</td></tr>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                Int32 i = 1;
                // decimal totalAmount = 0;
                string[] words = (Convert.ToString(dt.Rows[0]["additional_fee_type"])).Split(',');
                //   old             foreach (string word in words)
                //                {
                //                    string getadditionalfeetype = string.Format(@"select distinct additional_type,ltrim(rtrim(Convert(numeric(18,2),fee_amount))) fee_amount
                //        from tbladditionaltypemaster a,tbladditionalfeemaster b where a.Additional_Type='{1}' and a.id=b.additional_type_id and b.acadmic_year={0}",
                //            Convert.ToInt32(HttpContext.Current.Session["Year"]), word, Convert.ToString(dt.Rows[0]["batchcode"]), Convert.ToString(dt.Rows[0]["Class_name"]));
                //                    DataTable dtAddiotionalType = operation.GetTable4Command(getadditionalfeetype);
                //                    sb.Append("<tr><td style='width:189px; font-size:11pt; '>&nbsp;" + i + "&emsp;&nbsp;&nbsp;" + Convert.ToString(dtAddiotionalType.Rows[0]["additional_type"]) + "</td><td style=' width:170px;font-size:11pt; '></td>");
                //                    sb.Append("<td style=' width:189px; font-size:11pt;  text-align:right;'><font style='padding-right:120px;'>" + "</font></td></tr>");
                //                    // totalAmount += Convert.ToDecimal(dt.Rows[0]["Term_Fee_II"]);
                //                    i++;
                //                }
                //---new
                foreach (string word in words)
                {
                    string getadditionalfeetype = string.Format(@"select distinct additional_type,ltrim(rtrim(Convert(numeric(18,2),fee_amount))) fee_amount
        from tbladditionaltypemaster a,tbladditionalfeemaster b where a.Additional_Type='{1}' and a.id=b.additional_type_id and b.acadmic_year={0}",
            Convert.ToInt32(HttpContext.Current.Session["Year"]), word);
                    DataTable dtAddiotionalType = operation.GetTable4Command(getadditionalfeetype);
                    #region Avnish  pahle jo tha vo else main hain
                    string[] av = words[0].Split(new string[] { "xx" }, StringSplitOptions.None);
                    if (av.Count() > 0)
                    {
                        int count = 0;
                        foreach (var item in av)
                        {
                            if (item != "")
                            {
                                count++;
                                string[] NewValues = item.Split('_');
                                string NamePaymorde = operation.ExecuteScalar4Command(string.Format(@"SELECT Additional_Type  FROM tbladditionaltypemaster where acadmic_year={0} and id={1}", HttpContext.Current.Session["Year"], NewValues[0]));
                                sb.Append("<tr><td style='width:189px; font-size:11pt; '>&nbsp;" + count + "&emsp;&nbsp;&nbsp;" + NamePaymorde + "</td><td style=' width:170px;font-size:11pt; '></td>");
                                sb.Append("<td style=' width:189px; font-size:11pt;  text-align:right;'><font style='padding-right:120px;'>" + (NewValues[1] + ".00") + "</font></td></tr>");
                            }

                        }
                    }
                    else
                    {
                        sb.Append("<tr><td style='width:189px; font-size:11pt; '>&nbsp;" + i + "&emsp;&nbsp;&nbsp;" + words[0] + "</td><td style=' width:170px;font-size:11pt; '></td>");
                        sb.Append("<td style=' width:189px; font-size:11pt;  text-align:right;'><font style='padding-right:120px;'>" + "</font></td></tr>");
                    }
                    #endregion                   
                    i++;
                }

                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td style='width:189px; font-size:11pt; '>Fee Paid</td><td style='width:170px '></td>");
                sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + Convert.ToString(dt.Rows[0]["TotalFee"]).PadLeft(10, ' ') + "</font></td>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "2")
                {
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Payment Mode:&nbsp;&nbsp;&nbsp;CHEQUE</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Cheque No &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper() + "</td></tr>");

                }
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "3")
                {
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Payment Mode:&nbsp;&nbsp;&nbsp;ONLINE</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Reference No &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</td></tr>");
                    //sb.Append("<tr><td style='font-size:14.0pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).PadLeft(10, ' ').ToUpper() + "</td></tr>");

                }
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "4")
                {
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Payment Mode:&nbsp;&nbsp;&nbsp;DD</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>DD No &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cno"]).PadLeft(10, ' ') + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper() + "</td></tr>");

                }
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "5")
                {
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Payment Mode:&nbsp;&nbsp;&nbsp;UPI</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Reference No &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</td></tr>");
                    //sb.Append("<tr><td style='font-size:14.0pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).PadLeft(10, ' ').ToUpper() + "</td></tr>");

                }
                if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "1")
                {
                    //sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                    sb.Append("<tr><td style='width:30%'><font style='font-size:11pt; font-family:Times New Roman'>Payment Mode:&nbsp;&nbsp;&nbsp;CASH</font></td></tr>");
                }

                if (Convert.ToString(dt.Rows[0]["Currency"]).Length > 0)
                {
                    //sb.Append("<tr><td colspan='4'>__________________________________________________________________________</td></tr>");
                    sb.AppendFormat(@"<tr>
		  <td style='width:35%;font-size:11pt;'>Currency: </td>
		  <td style='font-size:11pt;' colspan='3'> {0}</td>
		
	</tr>", Convert.ToString(dt.Rows[0]["Currency"]).ToUpper().PadLeft(10, ' '));
                }
                else
                {
                }
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "2")
                {
                    sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                    sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Note: Cheque Bounced Penalty &emsp;Rs.500/-</td></tr>");
                    //sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Received By&emsp;&emsp;&emsp;&emsp;:&nbsp;&nbsp;" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "</td></tr>");
                    //sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Receiver's Signature&emsp;:</td></tr>");

                }
                else
                {
                    //sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Received By&emsp;&emsp;&emsp;&emsp;:&nbsp;&nbsp;" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "</td></tr>");
                    //sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Receiver's Signature&emsp;:</td></tr>");
                }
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
                sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman; color:red;'>Note: After admission, total fees/ part of fees, once paid will not be refunded or transferable or adjustable for cancellation of admission under any circumstances.</font>");
                sb.Append("</td></tr>");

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

    public object createotherTextFile_other(DataTable dt, string FileName, string HeaderName)
    {

        try
        {
            StringBuilder sb = new StringBuilder();
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["UserName"])))) ;
            Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["Username"])));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles") + Convert.ToString(HttpContext.Current.Session["Username"]) + "/" + FileName + ".html");
            if (ff.Exists)
                ff.Delete();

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
                    {
                        if (ie == 3)
                        {
                            b = b + " " + str[ie];
                        }
                        else
                        {
                            b = b + "," + str[ie];
                        }
                    }
                    else if (ie < 3)
                    {
                        if (ie != 0)
                        {
                            a = a + "" + str[ie].Trim() + "," + " ";
                        }
                        else
                        {
                            a = a + "" + str[ie] + "," + " ";
                        }
                    }
                }

                #region
                //                sb.Append("<header valign='top'>");
                //                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:100%;background:white;'>");
                //                sb.Append("<Tr><Td align='right' rowspan='3' style='margin:0px;'>");
                //                sb.Append("<img style='width:85px; margin:0px; height:60px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                //                sb.Append(@"<Td style='text-align:center;margin:0px; '><font style='font-size:algerian; marin:0px;'>" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>
                //                    <font style='font-size:12.0pt;text-align:center; font-family:cooper black; margin:0px; color:blue;'><center>" + Convert.ToString(dt.Rows[0]["SchoolName"]) + "</center></font></Td>");
                //                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:center;'>" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(a)) + "</Td></Tr>");
                //                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px;'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(b)) + "</Td></Tr>");
                //                sb.Append("</td></tr></Table>");
                //                sb.Append("</header>");
                //                if (Convert.ToString(dt.Rows[0]["batchcode"]) == "JR.COLLEGE")
                //                {
                //                    sb.Append("<Table align='center' style='margin-top:10px;'><tr><td align='center'><font style='font-size:20px; font-family:Book Antiqua;'> <b>OTHER - RECEIPT</b></font></td></tr><tr><td align='center'><b>JUNIOR COLLEGE</b></td></tr></Table>");
                //                }
                //                else
                //                {
                //                    sb.Append("<Table align='center' style='margin-top:10px;'><tr><td align='center'><font style='font-size:20px; font-family:Book Antiqua;'> <b>OTHER - RECEIPT</b></font></td></tr><tr><td align='center'><b>" + Convert.ToString(dt.Rows[0]["batchcode"]) + "</b></td></tr></Table>");
                //                }

                //                sb.Append("<Table style='width:576px;'>");
                //                sb.Append("<tr><td colspan='3'>_____________________________________________________________________<td>");

                //                sb.Append("<tr><td style='font-size:14.0pt;' colspan='4'>&nbsp;Academic Year&nbsp;&nbsp;&nbsp;&nbsp;:&nbsp;" + Convert.ToString(HttpContext.Current.Session["acadmicyear"]) + "&emsp;&emsp;&nbsp;Date&emsp;&emsp;&emsp;&nbsp;&nbsp;&nbsp;:" + Convert.ToString(dt.Rows[0]["date"]) + "</td>");
                //                sb.Append("</tr>");               
                //                sb.Append("<tr><td style='font-size:14.0pt; ' colspan='1'>&nbsp;Receipt No &emsp;&emsp;&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["ReceiptNo"]) + "</td><td style='font-size:14.0pt;'colspan='2'>&emsp;&emsp;&emsp;&emsp;Enrollment no&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["code"]) + "</td></tr>");               
                //                sb.Append("<tr><td style='font-size:13.0pt; ' colspan='3'>&nbsp;Student's Name&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["Name"]) + "</td></tr>");
                //                sb.Append("<tr><td style='font-size:12.0pt;'colspan='4' >&nbsp;Standard &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;:&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["class"]) + "&emsp;&emsp;&emsp;&nbsp;&nbsp;Division&emsp;&emsp;&emsp;&nbsp;&nbsp;&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["division"]) + "</td></tr>");
                #endregion
                sb.Append("<header valign='top'>");
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:Book Antiqua; width:100%;background:white;'>");
                sb.Append("<Tr><Td align='right' rowspan='4' style='margin:0px;'>");
                sb.Append("<img style='width:85px; margin:0px; height:80px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                sb.Append("<Td align='left' style='padding-left: 20px;'>");
                sb.Append("<span style='font-size:18px; font-family:Book Antiqua;color:#03789c;'><b>" + Convert.ToString(orgdt.Rows[0]["orgname"]) + " </b></span></td>");
                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; color:#03789c;  padding-left: 20px;'>" + Convert.ToString(orgdt.Rows[0]["address"]) + "</Td></Tr>");
                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; color:#03789c; padding-left: 20px;'>Tel: " + Convert.ToString(orgdt.Rows[0]["telephoneno"]) + "  " + Convert.ToString(orgdt.Rows[0]["alternateno"]) + "</Td></Tr>");
                sb.Append("</td></tr></Table>");

                sb.Append("</header>");


                if (Convert.ToString(dt.Rows[0]["batchcode"]) == "JR.COLLEGE")
                {
                    sb.Append("<Table align='center' style='margin-top:10px;'><tr><td align='center'><font style='font-size:20px; font-family:Book Antiqua;'> <b>OTHER - RECEIPT</b></font></td></tr><tr><td align='center'><b>JUNIOR COLLEGE</b></td></tr></Table>");
                }
                else
                {
                    sb.Append("<Table align='center' style='margin-top:10px;'><tr><td align='center'><font style='font-size:20px; font-family:Book Antiqua;'> <b>OTHER - RECEIPT</b></font></td></tr><tr><td align='center'><b>" + Convert.ToString(dt.Rows[0]["batchcode"]) + "</b></td></tr></Table>");
                }


                sb.Append("<table align='center' cellSpacing='0' cellPadding='0'>");

                if (Convert.ToString(dt.Rows[0]["batchcode"]) == "JR.COLLEGE")
                {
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
      <td style='width:25%;'>Student Code</td>
      <td style='width:25%;'>:&nbsp;{3} </td>
      <td style='width:25%;'>Receipt No</td>
      <td style='width:25%;'>:&nbsp;{2} </td>
    </tr>
       
      <tr>
      <td style='width:25%;'>Student's Name </td>
      <td  colspan='3'>:&nbsp;{4} </td>
    </tr>
       <tr>
      <td style='width:25%;'>Standard </td>
      <td  colspan='3'>:&nbsp;{5} </td>
    </tr>
      <tr>
      <td style='width:25%;'>Division </td>
      <td  colspan='3'>:&nbsp;{6} </td>
    </tr>
  </tbody></table>
  </td>
</tr>", Convert.ToString(HttpContext.Current.Session["acadmicyear"]), Convert.ToString(dt.Rows[0]["date"]), Convert.ToString(dt.Rows[0]["ReceiptNo"]), Convert.ToString(dt.Rows[0]["code"]), Convert.ToString(dt.Rows[0]["Name"]), Convert.ToString(dt.Rows[0]["class"]), Convert.ToString(dt.Rows[0]["division"]));
                }
                else
                {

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
                }


                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td colspan='2'>&nbsp;Sr No.&emsp;Particular</td><td style='font-size:11pt; width:189px; ' >Amount(Rs.)</td></tr>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                decimal Totalamount = 0;
                Int32 i = 0;
                string[] words = (Convert.ToString(dt.Rows[0]["other_fee_type"])).Split(',');
                foreach (string word in words)
                {
                    i++;
                    string getotherfeetype = string.Format(@"select other_type,Convert(numeric(18,2),fee_amount) fee_amount
                    from tblothertypemaster a,tblotherfeemaster b where a.id={1} and a.id=b.other_type_id and b.acadmic_year={0} and 
                    batchcode='{2}' and class_name=ltrim(rtrim('{3}'))",
     Convert.ToInt32(HttpContext.Current.Session["Year"]), word, Convert.ToString(dt.Rows[0]["batchcode"]), Convert.ToString(dt.Rows[0]["Class_name"]));

                    DataTable dtOtherType = operation.GetTable4Command(getotherfeetype);
                    sb.Append("<tr><td colspan='2' style='width:189px; font-size:11pt; '>&nbsp;" + i + "&emsp;&nbsp;<span style='word-wrap: break-word;'>" + Convert.ToString(dtOtherType.Rows[0]["other_type"]) + "</span></td>");
                    sb.Append("<td style=' width:189px; font-size:11pt;  text-align:right;'><font style='padding-right:120px;'>" + Convert.ToString(dtOtherType.Rows[0]["fee_amount"]).PadLeft(10, ' ') + "</font></td></tr>");
                    Totalamount += Convert.ToDecimal(dtOtherType.Rows[0]["fee_amount"]);
                }
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td style='width:189px; font-size:11pt; '>Fee Paid</td><td style='width:170px '></td>");
                sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + Convert.ToString(dt.Rows[0]["TotalFee"]).PadLeft(10, ' ') + "</font></td>");
                // decimal amiunt = gettotalamoutn(dt);
                if (Convert.ToString(dt.Rows[0]["Cansessionamount"]) == "0.00" || Convert.ToString(dt.Rows[0]["Cansessionamount"]) == "")
                {
                }
                else
                {
                    sb.Append("<tr><td style='width:189px; font-size:11pt; '>Cansession Amount</td><td style='width:170px '></td>");
                    sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + Convert.ToString(dt.Rows[0]["Cansessionamount"]).PadLeft(10, ' ') + "</font></td>");
                }
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td style='width:189px; font-size:11pt; '>Net Amount</td><td style='width:170px '></td>");
                sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + Totalamount + "</font></td>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td style='width:189px; font-size:11pt; '>Balance Amount</td><td style='width:170px '></td>");
                sb.Append("<td style='width:189px; font-size:11pt; text-align:right;'> <font style='padding-right:120px;'>" + Convert.ToString(dt.Rows[0]["balance_amount"]).PadLeft(10, ' ') + "</font></td>");

                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "2")
                {

                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Payment Mode:&nbsp;&nbsp;&nbsp;CHEQUE</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Cheque No &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper() + "</td></tr>");

                }
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "3")
                {

                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Payment Mode:&nbsp;&nbsp;&nbsp;ONLINE</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Reference No &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</td></tr>");
                    //sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).PadLeft(10, ' ').ToUpper() + "</td></tr>");

                }
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "4")
                {

                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Payment Mode:&nbsp;&nbsp;&nbsp;DD</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>DD No &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper() + "</td></tr>");

                }
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "5")
                {

                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Payment Mode:&nbsp;&nbsp;&nbsp;UPI</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Reference No &emsp;&nbsp;:&emsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Bank Name &emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</td></tr>");
                    //sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).PadLeft(10, ' ').ToUpper() + "</td></tr>");

                }
                if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "1")
                {
                    //sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                    sb.Append("<tr><td style='width:30%'><font style='font-size:11pt; font-family:Times New Roman'>Payment Mode:&nbsp;&nbsp;&nbsp;CASH</font></td></tr>");
                }

                if (Convert.ToString(dt.Rows[0]["Currency"]).Length > 0)
                {
                    //sb.Append("<tr><td colspan='4'>__________________________________________________________________________</td></tr>");
                    //                    sb.AppendFormat(@"<tr>
                    //		  <td style='width:35%;font-size:11pt;'>Currency: </td>
                    //		  <td style='font-size:11pt;' colspan='3'> {0}</td>
                    //		
                    //	</tr>", Convert.ToString(dt.Rows[0]["Currency"]).ToUpper().PadLeft(10, ' '));
                    sb.Append("<tr><td style='font-size:11pt;' colspan='3'>Currency : &nbsp;&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["Currency"]).ToUpper().PadLeft(10, ' ') + "</td></tr>");
                }
                else
                {
                }
                if (Convert.ToString(dt.Rows[0]["cno"]) != "0" && Convert.ToString(dt.Rows[0]["cno"]) != "null" && Convert.ToString(dt.Rows[0]["paymentmode"]) == "2")
                {
                    sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                    sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Note: Cheque Bounced Penalty &emsp;Rs.200/-</td></tr>");
                    // sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Received By&emsp;&emsp;&emsp;&emsp;:&nbsp;&nbsp;" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "</td></tr>");
                    //sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Receiver's Signature&emsp;:</td></tr>");
                }
                else
                {
                    //sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Received By&emsp;&emsp;&emsp;&emsp;:&nbsp;&nbsp;" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "</td></tr>");
                    // sb.Append("<tr><td style='width:189px; font-size:11pt; ' colspan='3'>Receiver's Signature&emsp;:</td></tr>");
                }
                sb.Append("<tr><td style='width:30%; height:90px;'></td>");
                //sb.Append("<td style='width:30%; height:90px;'><img style='width:80px; margin:0px; height:69px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/RoundStamp.jpeg")) + "\"/></td></tr>");
                sb.Append("<tr><td style='width:55%'>");
                sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman;'>Generated By:" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "</font>");
                sb.Append("</td><td colspan='3'>");
                sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman;margin-right:0;'>Receiver's Signature </font>");

                sb.Append("</td></tr></table>");

                sb.Append("<Table border='0' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; width:100%; background:white;'>");
                sb.Append("<tr><td height='20px'></td></tr>");
                sb.Append("<td>");
                sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman; color:red;'>Note: After admission, total fees/ part of fees, once paid will not be refunded or transferable or adjustable for cancellation of admission under any circumstances.</font>");
                sb.Append("</td></tr>");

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
}