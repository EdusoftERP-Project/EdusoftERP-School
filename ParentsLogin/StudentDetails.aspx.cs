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

public partial class RecordRetrieval_StudentDetails : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (Session["StudentCode"] == null)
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
            HttpContext.Current.Session["acadmicyear"] = AC;

            HttpContext.Current.Session["StudentCode"] = moticode;
            HttpContext.Current.Session["class"] = moticlass;
            HttpContext.Current.Session["batch"] = motibatch;
            HttpContext.Current.Session["Year"] = Year;
            HttpContext.Current.Session["Sname"] = Sname;
            HttpContext.Current.Session["trust"] = trust;
        }
        if (!IsPostBack)
        {
            if (Request.QueryString["ReceiptNo"] != null)
            {
                if (ClientScript.IsStartupScriptRegistered("Ispostback") == false)
                {
                    var data = Convert.ToString(Request.QueryString["ReceiptNo"]) + "|" + Convert.ToString(Request.QueryString["AccountId"]);
                    hiddenreceipt.Value = Convert.ToString(Request.QueryString["ReceiptNo"]);
                    hiddenyear.Value = Convert.ToString(Request.QueryString["AccountId"]);

                    ClientScript.RegisterStartupScript(GetType(), "Ispostback", "javascript:getPersonalDetail(" + Convert.ToString(Request.QueryString["ReceiptNo"]) + ");", true);
                }
            }
        }
        if (!IsPostBack)
        {
            if (Request.QueryString["StudentCode"] != null)
            {
                if (ClientScript.IsStartupScriptRegistered("Ispostback") == false)
                {
                    ClientScript.RegisterStartupScript(GetType(), "Ispostback", "javascript:ViewAcadmicyeardetails(" + Convert.ToString(HttpContext.Current.Session["StudentCode"]) + ");", true);
                }
            }
        }
    }

    [WebMethod]
    public static List<BusinessEntities> FeeDetails(string studentCode, string ReceiptNo, string AcadmicCode)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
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
surname+' '+name+' '+father_name as 'Name',(isnull(Fee_Paid,0)-(ISNULL(uniform_fee,0)-(ISNULL(Book_fee,0)*ISNULL(noofbookset,0)))) 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,103) 'Date',case when isnull(isdiscount,0)=0 then 'AF'
when isnull(isdiscount,0)=1 then 'RTE' end 'Fee Type',
b.BatchCode,Roman_Keyword std,a.division,a.created_on,isnull(istransfer,0) istransfer,a.Acadmic_Year,isnull(No_Month_Fees,0) 'noofmonth',1 Fee_Type,a.id,b.total_fee 'Total Fee',Discount_Fee 'Discount Amount',Cheque_DD_No 'Cheque No',Isbounced 'Cheque Bounced',TrustDiscount 'Isdiscount',isnull(isdiscount,0) 'discnt' 
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d
where a.batch_code=b.batchcode and a.Acadmic_Year = c.CompanyCode  and a.class_name=d.class_name and b.acadmic_year={0} and applicant_type='{1}' and batch_for=a.class_name
union all
select distinct receipt_no 'Receipt No',a.roll_number 'Roll No',a.gr_number 'GR No',convert(varchar,applicant_no) Studentcode,surname+' '+name+' '+father_name as 'Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,103) 'Date',
case
	 when Fee_Type=5 then 'UF' 
	 when Fee_Type=6 then 'BKF' 
	 when Fee_Type=7 then 'ADF'
     when Fee_Type=9 then 'TU/CM/T-II/EX/IN' 
     when Fee_Type=10 then 'DF' 
     when Fee_Type=11 then 'BF' 
        when Fee_Type=13 then 'EF'
     when Fee_Type=14 then 'OF' 
END	 'Fee Type',c.BatchCode,Roman_Keyword std,upper(a.division),a.created_on, 0 istransfer,a.Acadmic_Year,isnull(No_month_fees,0) 'noofmonth',Fee_Type,a.id,c.total_fee 'Total Fee',0 as 'Discount Amount',Cheque_DD_No 'Cheque No',isnull(IsBounced,0) 'Cheque Bounced',0 'Isdiscount',0 'discnt' 
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where Fee_Type!=2 and Fee_Type!=10 and Fee_Type!=7 and Fee_Type!=11 and Fee_Type!=14 and a.applicant_no =convert(varchar, b.Student_Code) and a.batch_code = c.batchcode and a.Acadmic_Year=d.CompanyCode  and a.class_id=e.class_name and c.acadmic_year={0} and applicant_no='{1}'  and batch_for=e.class_name", AcadmicCode, studentCode);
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
            //dtincome.Columns.Add("AcadmicYear");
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
                    string Month = ""; int ChequeNumber = 0;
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
                                balanceamount = discountamount - Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["amount"]) == "" ? "0.00" : dtfees.Rows[j]["amount"]);
                            else
                                balanceamount = balanceamount1 - Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["amount"]) == "" ? "0.00" : dtfees.Rows[j]["amount"]);//Convert.ToDecimal(Convert.ToString(dtfees.Rows[j]["Total Fee"]))-totalAmount
                            balanceamount1 = balanceamount;
                        }
                        bussiness.BalanceFee = balanceamount;

                        ChequeNumber = Convert.ToInt32(Convert.ToString(dtfees.Rows[j]["Cheque No"]));
                        bussiness.ChequeNo = ChequeNumber;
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
                        else if (ChequeNumber == 0)
                            bussiness.Category = "CASH";
                        else
                            bussiness.Category = "CHEQUE" + "-" + ChequeNumber;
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
        string.Format(@"select sum(No_Month_Fees)from tblfeemaster where applicant_no='{0}' and fee_type=3 and acadmic_year={1} and id<{2}", dtfees.Rows[j]["studentcode"], Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dtfees.Rows[j]["Id"])));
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
                            int ChequeNumber1 = Convert.ToInt32(Convert.ToString(dtfees.Rows[j]["Cheque No"]));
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
                            else if (ChequeNumber == 0)
                                dr1["PaymentMode"] = "CASH";
                            else
                                dr1["PaymentMode"] = "CHEQUE" + "-" + ChequeNumber;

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
    public static List<BusinessEntities> AdditionalFeeDetails(string studentCode, string ReceiptNo, string AcadmicCode)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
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
	 when Fee_Type=6 then 'BKF' 
	 when Fee_Type=7 then 'ADF'
     when Fee_Type=8 then 'TF'
     when Fee_Type=9 then 'TUF' 
     when Fee_Type=10 then 'DF' 
     when Fee_Type=11 then 'BF' 
     when Fee_Type=12 then 'IF' 
     when Fee_Type=14 then 'OF' 
END	 'Fee Type',c.BatchCode,Roman_Keyword std,upper(a.division) 'division',a.created_on, 0 istransfer,a.Acadmic_Year,isnull(No_month_fees,0) 'noofmonth',Fee_Type,a.id,c.total_fee 'Total Fee' 
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where Fee_Type!=2 and Fee_Type!=3 and Fee_Type!=4 and Fee_Type!=5 and Fee_Type!=6 and Fee_Type!=8 and Fee_Type!=9 and Fee_Type!=13 and Fee_Type!=12 and a.applicant_no =convert(varchar, b.Student_Code) and a.batch_code = c.batchcode and a.Acadmic_Year=d.CompanyCode  and a.class_id=e.class_name and c.acadmic_year={0} and applicant_no='{1}'  and batch_for=e.class_name", AcadmicCode, studentCode);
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
    public static List<BusinessEntities> ViewStudentAcadmicyeardetails(string StudentCode)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {

            string selectstatment = string.Format(@"SELECT Applicant_Type 'Code',Receipt_No 'ReceiptNo',
Upper(SurName)+' '+upper(Name)+' '+Upper(Father_Name) as 'Name',acadmicyear 'Year',CompanyCode 'Acadmic Year'
            FROM  tbladmissionfeemaster a, tblcompanymaster c where a.Acadmic_Year=c.CompanyCode and a.applicant_type='{0}'", StudentCode);

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                HttpContext.Current.Session["dt"] = dt;
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.ReceiptNo = Convert.ToInt32(rows["ReceiptNo"]);
                    //business.RollNumber = Convert.ToInt32(rows["RN"]);
                    business.StudentCode = Convert.ToString(rows["Code"]);
                    business.Name = Convert.ToString(rows["Name"]);
                    business.Acadmicyear = Convert.ToString(rows["Year"]);
                    business.AccountId = Convert.ToInt32(rows["Acadmic Year"]);
                    business.Remark1 = Convert.ToInt32(rows["Acadmic Year"]) + "_" + Convert.ToInt32(rows["ReceiptNo"]);
                    ilist.Add(business);
                }
            }
        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist;
    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        DataTable dtIncome = new DataTable();
        DataTable dtExpence = new DataTable();

        dtIncome = (DataTable)HttpContext.Current.Session["FeeDetails1"];
        dtExpence = (DataTable)HttpContext.Current.Session["AdditionalFeeDetails1"];

        Double dtIncomevalue = 0;
        Double dtExpencevalue = 0;
        OperationClass operation = new OperationClass();
        for (int i = 0; i < dtIncome.Rows.Count; i++)
        {
            dtIncomevalue = dtIncomevalue + Convert.ToDouble(dtIncome.Rows[i]["ReceivedAmount"]);
        }
        for (int i = 0; i < dtExpence.Rows.Count; i++)
        {
            dtExpencevalue = dtExpencevalue + Convert.ToDouble(dtExpence.Rows[i]["ReceivedAmount"]);
        }
        DataRow dr = dtIncome.NewRow();
        dr["SrNo"] = "";
        dr["TotalAmount"] = "Total Fees";
        dr["ReceivedAmount"] = dtIncomevalue;
        dr["Date"] = "";
        dr["ReceiptNo"] = "";
        dr["Type"] = "";
        dr["Month"] = "";
        dr["Balance"] = "";
        dtIncome.Rows.Add(dr);


        DataRow dr1 = dtExpence.NewRow();
        dr1["SrNo"] = "Total Fees";
        dr1["ReceivedAmount"] = dtExpencevalue;
        dr1["Date"] = "";
        dr1["ReceiptNo"] = "";
        dr1["Type"] = "";
        dtExpence.Rows.Add(dr1);
        //HttpContext.Current.Session["dtIncomess"] = dtIncome;
        //HttpContext.Current.Session["dtExpencess"] = dtExpence;
        //double val1 =dtIncomevalue;
        //HttpContext.Current.Session["dtIncomevalue"] = val1;
        //double val11 = dtExpencevalue;
        //HttpContext.Current.Session["dtExpencevalue"] = val11;
        try
        {
            GridView GridView1 = new GridView();
            GridView1.AllowPaging = false;
            GridView1.DataSource = dtIncome;
            GridView1.CellPadding = 5;
            GridView1.DataBind();

            GridView GridView2 = new GridView();
            GridView2.AllowPaging = false;
            GridView2.DataSource = dtExpence;
            GridView2.CellPadding = 5;
            GridView2.DataBind();
            Response.ContentType = "application/pdf ";
            Response.AddHeader("content-disposition",
                "attachment;filename=AllFeeDetails.pdf");
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            StringWriter sw = new StringWriter();

            DataTable dt = operation.GetTable4Command("select upper(OrgName) OrgName,Address,Trust from tblorgmaster");


            sw.WriteLine("<Table border='0' cellSpacing='0' cellPadding='0' style='font-size:medium; font-family:Calibri; width:100%; background:white;'>");
            sw.WriteLine("<tr>");
            sw.WriteLine("<Td style='text-align:center;'><span style='font-size:14px; font-weight:bold; font-family:algerian;'>" + dt.Rows[0]["Trust"] + "</span><br/><span style='font-size:18px; font-family:arial;'>" + dt.Rows[0]["OrgName"] + "</span></td>");
            sw.WriteLine("<Tr><Td align='center' >" + dt.Rows[0]["Address"] + "</Td></Tr>");
            sw.WriteLine("</Td></Tr></TABLE>");
            sw.WriteLine("<br/><br/>");
            sw.WriteLine("<table style='font-size:medium; font-weight:500; font-style:times new roman;' ><tr><td colspan='2' style='height:20px;'></td></tr>");
            sw.WriteLine("<tr><td>");
            sw.WriteLine("NAME : " + HttpContext.Current.Session["StudentName"]);
            sw.WriteLine("</td><td>");
            sw.WriteLine("STUDENT CODE : " + HttpContext.Current.Session["StudentCode"]);
            sw.WriteLine("</td></tr>");
            sw.WriteLine("<tr><td>");
            sw.WriteLine("STD : " + HttpContext.Current.Session["Standard"]);
            sw.WriteLine("</td><td>");
            sw.WriteLine("ROLLNO : " + HttpContext.Current.Session["RollNo"]);
            sw.WriteLine("</td></tr>");
            sw.WriteLine("<tr><td>ACADMIC YEAR : " + HttpContext.Current.Session["Acadmicyear"]);
            sw.WriteLine("</td><td>Date:" + System.DateTime.Today.ToShortDateString());
            sw.WriteLine("</td></tr>");
            sw.WriteLine("</Table>");
            sw.WriteLine("<table border='0'><tr><td colspan='2'><b>FEE DETAILS : </b></td></tr>");

            sw.WriteLine("<tr><td colspan='2'>");

            HtmlTextWriter hw = new HtmlTextWriter(sw);
            GridView1.RenderControl(hw);
            sw.WriteLine("</td></tr>");
            sw.WriteLine("<tr><td colspan='2'><blockquote>    </blockquote></td></tr>");
            if (dtExpence.Rows.Count < 0)
            {
                sw.WriteLine("<tr><td colspan='2'><b>ADDITIONAL FEE DETAILS : </b></td></tr>");

                //sw.WriteLine("<b></b>");
                sw.WriteLine("<tr><td colspan='2'>");
                GridView2.RenderControl(hw);
                sw.WriteLine("</td></tr>");
            }
            else if (dtExpence.Rows.Count > 1)
            {
                sw.WriteLine("<tr><td colspan='2'><b>ADDITIONAL FEE DETAILS : </b></td></tr>");

                //sw.WriteLine("<b></b>");
                sw.WriteLine("<tr><td colspan='2'>");
                GridView2.RenderControl(hw);
                sw.WriteLine("</td></tr>");
            }
            sw.WriteLine("</table>");
            sw.WriteLine("<br/><br/>");
            sw.WriteLine("<table ><tr><td><b></b></td><td></td><td><b></b></td><td><b></b></td></tr>");
            sw.WriteLine("<tr><td colspan='4'>");
            sw.WriteLine("* FEE TYPES");
            sw.WriteLine("</td></tr>");
            sw.WriteLine("<tr>");
            sw.WriteLine("<td>AF : Admission Fee </td>");
            sw.WriteLine("<td>ITF : IT Lab Fees </td>");
            sw.WriteLine("<td>TRF : Term Fees </td>");
            sw.WriteLine("<td>OF : Other Fees </td>");
            sw.WriteLine("<tr>");
            sw.WriteLine("<tr>");
            sw.WriteLine("<td>UF : Uniform Fees </td>");
            sw.WriteLine("<td>BKF : Book Fees </td>");
            sw.WriteLine("<td>ADF : Additional Fees </td>");
            sw.WriteLine("<td>TF : Transfer Fees </td>");
            sw.WriteLine("<tr>");
            sw.WriteLine("<tr>");
            sw.WriteLine("<td>TUF : Tution Fees </td>");
            sw.WriteLine("<td>DF : Dance Fees </td>");
            sw.WriteLine("<td>BF : Bus Fees </td>");
            sw.WriteLine("<td>IF : Installment Fees </td>");
            sw.WriteLine("<tr>");
            sw.WriteLine("<tr>");
            sw.WriteLine("<td>Cheque Bounce Fees : 500 </td>");
            sw.WriteLine("<td>EF : Exam Fees</td>");
            sw.WriteLine("<td></td>");
            sw.WriteLine("<td></td>");
            sw.WriteLine("<tr>");

            sw.WriteLine("</Table>");
            StringReader sr = new StringReader(sw.ToString());
            Document pdfDoc = new Document(PageSize.A4, 10f, 10f, 10f, 0f);
            HTMLWorker htmlparser = new HTMLWorker(pdfDoc);
            PdfWriter.GetInstance(pdfDoc, Response.OutputStream);
            pdfDoc.Open();
            htmlparser.Parse(sr);
            pdfDoc.Close();
            Response.Write(pdfDoc);

            Response.End();
        }
        catch (Exception ex)
        {

        }

    }

    [WebMethod]
    public static List<BusinessEntities> PersonalDetails(string Receipt, string AcadmicCode)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass oc = new OperationClass();
        try
        {

            string select = @"  select distinct applicant_type 'Student Code', isnull(b.Roll_Number,0) RN, isnull(b.gr_Number,'') 'GR',
b.Form_Number 'Form Number', upper(b.Name)+' '+upper(b.Father_Name)+'. '+upper(b.SurName) as 'Name',
upper(isnull(Res_Address,' ')) 'Res Address', upper(isnull(Per_Address,' ')) 'Per Address',ISNULL(Blood_Group,'') Blood_Group,ISNULL(Email_Address,'') Email_Address,
upper(isnull(Caste,'')) Caste,upper(isnull(Sub_Caste,'')) 'Sub Caste',
 convert(varchar,Birth_date,103) 'Birth Date',convert(varchar,Admission_Date,106) Admission_Date,Applicant_type,
 b.division,upper(isnull(Birth_Place,' ')) 'Birth Place',
  upper(Gender) Gender,isnull(Father_Mobile_number,0) 'Father Mobile',
  isnull(Self_Moblie_Number,0) 'Self Mobile',isnull(Mother_Mobile_Number,0) 'Mother Mobile',
  upper(isnull(a.Father_Name,'')+' '+b.SurName) 'Father Name',upper(isnull(a.Mother_Name,'')+' '+b.SurName) 'Mother Name', 
  Mother_Tounge 'Mother Tongue',isnull(AadharCard,0) AadharCard,isnull(Height,'') Height,
  isnull(Weight,'') Weight, b.Receipt_No 'Receipt No' ,c.acadmicyear 'Acadmic Year' ,Roman_Keyword 'Std' 
  from tblstudentmaster a,tbladmissionfeemaster b ,tblcompanymaster c,tblclassmaster d
  where Convert(varchar,student_code)=applicant_type
  and a.acadmic_year=c.companyCode 
  and d.acadmic_year=b.acadmic_year and  b.batch_code=d.BatchCode and b.class_name=d.class_name and b.acadmic_year=" + AcadmicCode + " and b.Receipt_No=" + Receipt + "";
            DataTable dtpersonal = oc.GetTable4Command(select);
            DataSet ds = new DataSet();
            ds = new PersonalDetails();
            if (dtpersonal.Rows.Count > 0)
            {
                HttpContext.Current.Session["dt"] = dtpersonal;
                foreach (DataRow rows in dtpersonal.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.ReceiptNo = Convert.ToInt32(rows["Receipt No"]);
                    business.RollNumber = Convert.ToInt32(rows["RN"]);
                    business.GRNumber = Convert.ToString(rows["GR"]);
                    business.StudentCode = Convert.ToString(rows["Student Code"]);
                    business.Name = Convert.ToString(rows["Name"]);
                    business.FormNumber = Convert.ToString(rows["Form Number"]);
                    business.LocalAddress = Convert.ToString(rows["Res Address"]) == "null" ? "-" : Convert.ToString(rows["Res Address"]) == "NULL" ? "-" : Convert.ToString(rows["Res Address"]) == " " ? "-" : Convert.ToString(rows["Res Address"]);
                    business.Address = Convert.ToString(rows["Per Address"]) == "null" ? "-" : Convert.ToString(rows["Per Address"]) == "NULL" ? "-" : Convert.ToString(rows["Per Address"]) == " " ? "-" : Convert.ToString(rows["Per Address"]);
                    business.Caste = Convert.ToString(rows["Caste"]) == "null" ? "-" : Convert.ToString(rows["Caste"]) == "NULL" ? "-" : Convert.ToString(rows["Caste"]) == " " ? "-" : Convert.ToString(rows["Caste"]).ToUpper();
                    business.SubCaste = Convert.ToString(rows["Sub Caste"]) == "null" ? "-" : Convert.ToString(rows["Sub Caste"]) == "NULL" ? "-" : Convert.ToString(rows["Sub Caste"]) == " " ? "-" : Convert.ToString(rows["Sub Caste"]).ToUpper();
                    business.BirthDate = Convert.ToString(rows["Birth Date"]) == "null" ? "-" : Convert.ToString(rows["Birth Date"]) == "NULL" ? "-" : Convert.ToString(rows["Birth Date"]) == " " ? "-" : Convert.ToString(rows["Birth Date"]);
                    business.BirthPlace = Convert.ToString(rows["Birth Place"]) == "NULL" ? "-" : Convert.ToString(rows["Birth Place"]) == "null" ? "-" : Convert.ToString(rows["Birth Place"]) == "0" ? "-" : Convert.ToString(rows["Birth Place"]) == " " ? "-" : Convert.ToString(rows["Birth Place"]).ToUpper();
                    business.Gender = Convert.ToString(rows["Gender"]);
                    business.FatherName = Convert.ToString(rows["Father Name"]).ToLower() == "null" ? "-" : Convert.ToString(rows["Father Name"]).ToLower() == "NULL" ? "-" : Convert.ToString(rows["Father Name"]).ToLower() == "0" ? "-" : Convert.ToString(rows["Father Name"]).ToLower() == " " ? "-" : Convert.ToString(rows["Father Name"]).ToUpper();
                    business.MotherName = Convert.ToString(rows["Mother Name"]).ToLower() == "null" ? "-" : Convert.ToString(rows["Mother Name"]).ToLower() == "NULL" ? "-" : Convert.ToString(rows["Mother Name"]).ToLower() == "0" ? "-" : Convert.ToString(rows["Mother Name"]).ToLower() == " " ? "-" : Convert.ToString(rows["Mother Name"]).ToUpper();
                    business.MotherTongue = Convert.ToString(rows["Mother Tongue"]) == "null" ? "-" : Convert.ToString(rows["Mother Tongue"]) == "NULL" ? "-" : Convert.ToString(rows["Mother Tongue"]) == "0" ? "-" : Convert.ToString(rows["Mother Tongue"]) == " " ? "-" : Convert.ToString(rows["Mother Tongue"]).ToUpper();
                    business.FatherMobile = Convert.ToString(rows["Father Mobile"]).ToLower() == "null" ? "-" : Convert.ToString(rows["Father Mobile"]) == "0" ? "-" : Convert.ToString(rows["Father Mobile"]);
                    business.MotherMobile = Convert.ToString(rows["Mother Mobile"]).ToLower() == "null" ? "-" : Convert.ToString(rows["Mother Mobile"]) == "0" ? "-" : Convert.ToString(rows["Mother Mobile"]);
                    business.SelfMobile = Convert.ToString(rows["Self Mobile"]) == "NULL" ? "-" : Convert.ToString(rows["Self Mobile"]) == "0" ? "-" : Convert.ToString(rows["Self Mobile"]);
                    business.Height = Convert.ToString(rows["Height"]) == "NULL" ? "-" : Convert.ToString(rows["Height"]) == "null" ? "-" : Convert.ToString(rows["Height"]) == "0" ? "-" : Convert.ToString(rows["Height"]) == " " ? "-" : Convert.ToString(rows["Height"]);
                    business.Weight = Convert.ToString(rows["Weight"]) == "NULL" ? "-" : Convert.ToString(rows["Weight"]) == "null" ? "-" : Convert.ToString(rows["Weight"]) == "0" ? "-" : Convert.ToString(rows["Weight"]) == " " ? "-" : Convert.ToString(rows["Weight"]) == "0" ? "-" : Convert.ToString(rows["Weight"]);
                    business.Remark1 = Convert.ToString(rows["AadharCard"]) == "NULL" ? "-" : Convert.ToString(rows["AadharCard"]) == "null" ? "-" : Convert.ToString(rows["AadharCard"]) == "0" ? "-" : Convert.ToString(rows["AadharCard"]) == " " ? "-" : Convert.ToString(rows["AadharCard"]); ;
                    business.strClass = Convert.ToString(rows["division"]) == "" ? Convert.ToString(rows["std"]) : Convert.ToString(rows["std"]).ToUpper() + "/" + Convert.ToString(rows["division"]).ToUpper();
                    business.Acadmicyear = Convert.ToString(rows["Acadmic Year"]);

                    business.Email = Convert.ToString(rows["Email_Address"]) == "NULL" ? "-" : Convert.ToString(rows["Email_Address"]) == "null" ? "-" : Convert.ToString(rows["Email_Address"]) == "0" ? "-" : Convert.ToString(rows["Email_Address"]) == " " ? "-" : Convert.ToString(rows["Email_Address"]) == "0" ? "-" : Convert.ToString(rows["Email_Address"]);
                    business.BloodGroup = Convert.ToString(rows["Blood_Group"]) == "NULL" ? "-" : Convert.ToString(rows["Blood_Group"]) == "null" ? "-" : Convert.ToString(rows["Blood_Group"]) == "0" ? "-" : Convert.ToString(rows["Blood_Group"]) == " " ? "-" : Convert.ToString(rows["Blood_Group"]) == "0" ? "-" : Convert.ToString(rows["Blood_Group"]);
                    business.StudentCode = Convert.ToString(rows["Applicant_type"]) == "NULL" ? "-" : Convert.ToString(rows["Applicant_type"]) == "null" ? "-" : Convert.ToString(rows["Applicant_type"]) == "0" ? "-" : Convert.ToString(rows["Applicant_type"]) == " " ? "-" : Convert.ToString(rows["Applicant_type"]) == "0" ? "-" : Convert.ToString(rows["Applicant_type"]);
                    business.Date = Convert.ToString(rows["Admission_Date"]) == "NULL" ? "-" : Convert.ToString(rows["Admission_Date"]) == "null" ? "-" : Convert.ToString(rows["Admission_Date"]) == "0" ? "-" : Convert.ToString(rows["Admission_Date"]) == " " ? "-" : Convert.ToString(rows["Admission_Date"]) == "0" ? "-" : Convert.ToString(rows["Admission_Date"]);

                    ilist.Add(business);
                    DataRow dr1 = ds.Tables["PersonalDetails"].NewRow();
                    dr1["Standard"] = Convert.ToString(rows["division"]) == "" ? Convert.ToString(rows["std"]) : Convert.ToString(rows["std"]).ToUpper() + "/" + Convert.ToString(rows["division"]).ToUpper(); ;
                    dr1["RollNumber"] = Convert.ToInt32(rows["RN"]);
                    dr1["GrNo"] = Convert.ToString(rows["GR"]);
                    dr1["FormNo"] = Convert.ToString(rows["Form Number"]);
                    dr1["StudentName"] = Convert.ToString(rows["Name"]);
                    dr1["SelfMobileNo"] = Convert.ToString(rows["Self Mobile"]) == "NULL" ? " " : Convert.ToString(rows["Self Mobile"]) == "0" ? " " : Convert.ToString(rows["Self Mobile"]);
                    dr1["FatherName"] = Convert.ToString(rows["Father Name"]).ToLower() == "null" ? "" : Convert.ToString(rows["Father Name"]);
                    dr1["FatherMobileNo"] = Convert.ToString(rows["Father Mobile"]).ToLower() == "null" ? " " : Convert.ToString(rows["Father Mobile"]) == "0" ? " " : Convert.ToString(rows["Father Mobile"]);
                    dr1["MotherName"] = Convert.ToString(rows["Mother Name"]).ToLower() == "null" ? "" : Convert.ToString(rows["Mother Name"]).ToUpper();
                    dr1["MotherMobileNo"] = Convert.ToString(rows["Mother Mobile"]).ToLower() == "null" ? " " : Convert.ToString(rows["Mother Mobile"]) == "0" ? " " : Convert.ToString(rows["Mother Mobile"]);
                    dr1["ResidentialAddress"] = Convert.ToString(rows["Res Address"]);
                    dr1["PermanantAddress"] = Convert.ToString(rows["Per Address"]);
                    dr1["Gender"] = Convert.ToString(rows["Gender"]);
                    dr1["DateOfBirth"] = Convert.ToString(rows["Birth Date"]);
                    dr1["BirthPlace"] = Convert.ToString(rows["Birth Place"]) == "NULL" ? " " : Convert.ToString(rows["Birth Place"]);
                    dr1["AcadmicYear"] = Convert.ToString(rows["Acadmic Year"]);
                    dr1["Caste"] = Convert.ToString(rows["Caste"]);
                    dr1["Sub-Caste"] = Convert.ToString(rows["Sub Caste"]) == "null" ? " " : Convert.ToString(rows["Sub Caste"]); ;
                    dr1["Height"] = Convert.ToString(rows["Height"]) == "NULL" ? " " : Convert.ToString(rows["Height"]) == "0" ? " " : Convert.ToString(rows["Height"]);
                    dr1["Weight"] = Convert.ToString(rows["Weight"]) == "NULL" ? " " : Convert.ToString(rows["Weight"]) == "0" ? " " : Convert.ToString(rows["Weight"]);
                    dr1["MotherTongue"] = Convert.ToString(rows["Mother Tongue"]);
                    dr1["AadharNo"] = Convert.ToString(rows["AadharCard"]) == "NULL" ? " " : Convert.ToString(rows["AadharCard"]);
                   
                    dr1["EmailID"] = Convert.ToString(rows["Email_Address"]) == "NULL" ? " " : Convert.ToString(rows["Email_Address"]);
                    dr1["Blood"] = Convert.ToString(rows["Blood_Group"]) == "NULL" ? " " : Convert.ToString(rows["Blood_Group"]);

                    dr1["AdmDate"] = Convert.ToString(rows["Admission_Date"]) == "NULL" ? " " : Convert.ToString(rows["Admission_Date"]);
                    dr1["Applicant"] = Convert.ToString(rows["Applicant_type"]) == "NULL" ? " " : Convert.ToString(rows["Applicant_type"]); 
                    ds.Tables["PersonalDetails"].Rows.Add(dr1);

                }
            }
            HttpContext.Current.Session["PersonalDetails1"] = ds;
            DataTable dtrs = ds.Tables[0];
            HttpContext.Current.Session["PersonalStudentDetails"] = dtrs;
        }
        catch (Exception)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> FamilyDetails(string Receipt, string AcadmicCode)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass oc = new OperationClass();
        try
        {
            string select = @"SELECT upper(a.Father_Name) 'Father Name',isnull(Father_Occupation,'') Father_Occupation,
            isnull(Mother_Occupation,'') Mother_Occupation FROM tblstudentmaster a,tbladmissionfeemaster b where  convert(varchar,a.Student_Code)=b.Applicant_type  
            and b.Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + " and Receipt_No=" + Receipt + "";
            DataTable dtfamily = oc.GetTable4Command(select);
            if (dtfamily.Rows.Count > 0)
            {
                HttpContext.Current.Session["dt"] = dtfamily;
                foreach (DataRow rows in dtfamily.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.FatherName = Convert.ToString(rows["Father Name"]).ToLower() == "null" ? "" : Convert.ToString(rows["Father Name"]);
                    business.FatherOccupation = Convert.ToString(rows["Father_Occupation"]);
                    business.MotherOccupation = Convert.ToString(rows["Mother_Occupation"]);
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
    public static List<BusinessEntities> PreviousFeeDetails(string studentCode, string AcadmicCode)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            if (studentCode != "" && studentCode.ToUpper() != "NEW")
            {
                string selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',gr_number 'GR No',
applicant_type Studentcode,surname+' '+name+' '+father_name as 'Name',fee_paid 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,103) 'Date','AF' 'Fee Type',BatchCode,a.created_on,isnull(istransfer,0) istransfer,a.Acadmic_Year,Roman_Keyword std,a.division,No_Month_Fees 'noofmonth',1 Fee_Type,a.id from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d
where a.batch_code=b.batchcode and a.Acadmic_Year = c.CompanyCode and fee_paid != '0.00' and a.class_name=d.class_name and a.acadmic_year={0} and applicant_type='{1}'
union all
select receipt_no 'Receipt No',a.gr_number 'GR No',convert(varchar,applicant_no) Studentcode,surname+' '+name+' '+father_name as 'Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,103) 'Date',
case when Fee_Type=2 then 'TF' 
	 when Fee_Type=3 then 'CF' 
	 when Fee_Type=4 then 'TRF' 
	 when Fee_Type=5 then 'UF' 
	 when Fee_Type=6 then 'BF' 
	 when Fee_Type=7 then 'SLB'
     when Fee_Type=8 then 'TRF'
     when Fee_Type=9 then 'CF' 
END	 'Fee Type',b.BatchCode,a.created_on, 0 istransfer,a.Acadmic_Year,Roman_Keyword std,a.division,No_Month_Fees 'noofmonth',1 Fee_Type,a.id
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = convert(varchar(10),b.Student_Code) and a.batch_code = c.batchcode and a.Acadmic_Year=d.CompanyCode  and a.class_id=e.class_id and a.acadmic_year={0} and applicant_no='{1}' ", Convert.ToInt32(HttpContext.Current.Session["Year"]) - 1, studentCode);
                DataTable dtfees = operation.GetTable4Command(selectstatement);

                if (dtfees.Rows.Count > 0)
                {
                    // save datatable for download
                    HttpContext.Current.Session["dt"] = dtfees;
                    // operation.createhtml(dtfees, "DailyCollectionRegister", "Daily Collection Receipt Register");
                    int count = 1;
                    decimal totalAmount = 0;
                    BusinessEntities bussiness = null;
                    foreach (DataRow row in dtfees.Rows)
                    {
                        bussiness = new BusinessEntities();
                        bussiness.SrNo = count;
                        bussiness.Date = Convert.ToString(row["date"]);

                        bussiness.Acadmicyear = Convert.ToString(row["year"]).ToUpper();
                        bussiness.ReceiptNo = Convert.ToInt16(row["receipt no"]);
                        bussiness.strClass = Convert.ToString(row["division"]) == "" ? Convert.ToString(row["std"]) : Convert.ToString(row["std"]) + "/" + Convert.ToString(row["division"]);

                        bussiness.IsTransfer = Convert.ToBoolean(row["istransfer"]);

                        bussiness.BatchCode = Convert.ToString(row["BatchCode"]);
                        bussiness.GRNumber = Convert.ToString(row["Gr No"]).ToUpper();
                        bussiness.PaidFee = Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                        totalAmount += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);

                        bussiness.Name = Convert.ToString(row["Name"]).ToUpper();
                        bussiness.StudentCode = Convert.ToString(row["studentcode"]).ToUpper();
                        bussiness.Remarks = Convert.ToString(row["fee type"]);
                        bussiness.TotalFee = totalAmount;

                        //get month 
                        string Month = "";
                        if (Convert.ToString(row["fee_type"]) == "1")
                        {
                            Int32 intMonth = Convert.ToInt32(Convert.ToString(row["noofmonth"]) == "" ? "0" : Convert.ToString(row["noofmonth"]));
                            Month = operation.GetMonth(6);
                            for (int i = 0; i < intMonth; i++)
                            {
                                if (i == intMonth - 1)
                                    if (intMonth < 6)
                                    {
                                        if (i + 6 != 6)
                                        {
                                            Month = Month + "-" + operation.GetMonth(i + 6);
                                        }
                                    }
                                    else
                                        Month = Month + "-" + operation.GetMonth(i - 6);
                            }
                        }
                        else if (Convert.ToString(row["fee_type"]) == "2")
                        {
                            string previousmonth = operation.ExecuteScalar4Command(
    string.Format(@"select isnull(No_Month_Fees,0)
 from tblstudentmaster a,tbladmissionfeemaster b,tblbatchmaster c where b.batch_id=c.batch_id and convert(varchar,student_code)=applicant_type and ispassed=0 and b.acadmic_year={1}  and student_code={0}", bussiness.StudentCode, Convert.ToInt32(HttpContext.Current.Session["Year"]) - 1));


                            string NoofMonth_fee = operation.ExecuteScalar4Command(
        string.Format(@"select isnull(sum(No_Month_Fees),0)
 from tblfeemaster a,tblbatchmaster b where a.batch_id=b.batch_id and a.acadmic_year={1} and applicant_no='{0}' and receipt_no!={2} and a.id < {3}", bussiness.StudentCode, Convert.ToInt32(HttpContext.Current.Session["Year"]) - 1, bussiness.ReceiptNo, Convert.ToInt32(row["Id"])));


                            Int32 PMonth = Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee);

                            Int32 intMonth = PMonth + Convert.ToInt32(Convert.ToString(row["noofmonth"]) == "" ? "0" : Convert.ToString(row["noofmonth"]));
                            if (intMonth <= 6)
                            {
                                Month = operation.GetMonth(PMonth + 6);
                                if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(row["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(row["noofmonth"]))) - 1)) != PMonth + 6)
                                    Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(row["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(row["noofmonth"]))) - 1);

                                // Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(row["noofmonth"]) == "0" ? "0" : Convert.ToString(row["noofmonth"])) - 1);
                            }
                            else
                            {
                                intMonth = PMonth + 6;
                                if (intMonth <= 6)
                                {
                                    Month = operation.GetMonth(PMonth + 6);
                                    if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(row["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(row["noofmonth"]))) - 1)) != PMonth + 6)
                                        Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(row["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(row["noofmonth"]))) - 1);
                                }
                                else
                                {
                                    Month = operation.GetMonth(intMonth);
                                    int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(row["noofmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(row["noofmonth"])));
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
                        count++;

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
    public static List<BusinessEntities> PendingFeeDetails(string studentCode, string ReceiptNo, string AcadmicCode)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        DataTable dtmain = new DataTable(); DataTable dtmains = new DataTable();
        DataTable dtadmission = new DataTable();
        DataTable dtBus = new DataTable(); DataTable dtDance = new DataTable();
        try
        {

            int ii = 0, zx = 12, zb = 0, busm = 0, DropMonth = 5;

            string condition = "", sqlstatement = "";

            sqlstatement = string.Format(@"select distinct Applicant_type Code,UPPER(a.Surname+' '+a.Name+' '+a.Father_Name) Name,a.Division,a.Roll_Number 'Roll No',
Batch_Code,b.Term_FeeII,a.Class_name,isnull(Fee_Paid,0)-(ISNULL(uniform_fee,0)+(ISNULL(Book_fee,0)*isnull(noofbookset,0))) Fee_Paid,isnull(a.Net_Fee,0)-(ISNULL(uniform_fee,0)+(ISNULL(Book_fee,0)*isnull(noofbookset,0))) Net_Fee,a.Term_Fee_II,a.Exam,a.noofcomputermonth ,a.No_Month_Fees,Isdiscount,b.Noofcomputermonth Duration,
TrustDiscount,ISNULL(b.month_fee,0) month_fee,ISNULL(b.ITLabfee,0) ITLabfee,ISNULL(b.Bookfee,0) ExamFee,ISNULL(b.Total_Fee,0) Total_Fee,
ISNULL(a.Discount_Fee,0) Discount_Fee,Roman_Keyword+'/'+a.Division Std
from tbladmissionfeemaster a,tblbatchmaster b ,tblclassmaster c  
where a.Acadmic_Year=b.Acadmic_Year and a.Acadmic_Year=c.Acadmic_year and lower(Applicant_type)!='new' and a.Class_name=b.Batch_for and 
a.Class_name=c.Class_Name and a.Acadmic_Year={0} and applicant_type='{1}'
order by a.Batch_Code,a.Class_name,a.Roll_Number", AcadmicCode, studentCode);

            dtadmission = operation.GetTable4Command(sqlstatement);

            if (dtadmission.Rows.Count > 0)
            {
                dtmain.Columns.AddRange(new DataColumn[]
                                {
                                    new DataColumn("Sr No"),
                                new DataColumn("Code"),         new DataColumn("Name"),
                                new DataColumn("Roll No"),   new DataColumn("Std"),    //4   
                                new DataColumn("Tuition"),                    
                                new DataColumn("Tuition Fee"),      new DataColumn("Computer"),     //7        
                                new DataColumn("Computer Fee"),          new DataColumn("Term-II"),//9
                                new DataColumn("Exam"),             new DataColumn("Exam Fee"),//11
                                new DataColumn("Installment"),              new DataColumn("Total Pending"),//13
                                new DataColumn("Bus"),             new DataColumn("Bus Fee"),//15
                                new DataColumn("Dance"),             new DataColumn("Dance Fee"),//17
                                new DataColumn("TuitionMon"),      new DataColumn("ComputerMon"),//19
                                new DataColumn("BusMon"),      new DataColumn("DanceMon"),//21
                                new DataColumn("IsDiscount"),
                                });
                DataView dvfilter = new DataView(dtadmission);
                DataTable dttr = new DataTable();
                DataTable dt = dvfilter.ToTable(true, "Code", "Name", "Roll No", "Std");

                foreach (DataRow rows in dt.Rows)
                {
                    ii++;
                    decimal Tuitionrowfe = 0, Computerrowfe = 0, Dancerowfe = 0, Busrowfe = 0, Examrowfe = 0, Termrowfe = 0, Installrowfe = 0,
                        TotalTuition = 0, TotalComputer = 0, TotalTerm = 0, TotalInstallmnt = 0, TotalExam = 0;
                    Int32 Tuitionrowmn = 0, Computerrowmn = 0, Dancerowmn = 0, Busrowmn = 0, RegBus = 0, RegDance = 0, counts = 0;
                    string Tuitionrowty = "", Computerrowty = "", Dancerowty = "", Busrowty = "", Examrowty = "";


                    decimal TuitionMonth = 0, ComputerMonth = 0, TermII = 0, Installment = 0, Duration = 0;
                    string ExamType = ""; string[] Exm12;

                    Int32 CalMonth = 0;

                    DataView dvstudentwise = new DataView(dtadmission, " Code='" + Convert.ToString(rows["Code"]) + "'  ", "Roll No", DataViewRowState.OriginalRows);
                    DataRow row = dtmain.NewRow();
                    dtDance = operation.GetTable4Command(string.Format(@"select distinct duration,a.dancefee,convert(varchar(12),c.created_on,103),
                            month(c.registrationdate) 'date' ,(select sum(isnull(no_month_fees,0)) from tblfeemaster 
                            where fee_type=10 and applicant_no={0} and isnull(isbounced,0)!=1 and acadmic_year={1}) noofmonth
                            from tbldancefeemaster a,tblStudentRegisterforDance c where ltrim(rtrim(a.Code))=ltrim(rtrim(c.dancetype))  
                            and applicant_type='{0}' and c.acadmic_year={1} group by duration,a.dancefee,c.created_on,registrationdate",
                                         studentCode, AcadmicCode));

                    dtBus = operation.GetTable4Command(string.Format(@"select distinct c.busfee,convert(varchar(12),c.created_on,103),
                                    Dmonth=(select isnull(sum(no_month_fees),0) 'Dmonth' from tblfeemaster where fee_type=11 and isnull(isbounced,0)!=1 and applicant_no={0} and 
                                    acadmic_year={1}),month(c.registrationdate) 'date'from tblbusmaster a,tblStudentRegisterforbus c 
                                    where applicant_type='{0}' and c.acadmic_year={1} group by c.busfee,c.created_on,applicant_type,registrationdate,
                                    c.acadmic_year", studentCode, AcadmicCode));

                    if (dtDance.Rows.Count > 0)
                        RegDance = Convert.ToInt32(dtDance.Rows[0]["date"]);
                    if (dtBus.Rows.Count > 0)
                        RegBus = Convert.ToInt32(dtBus.Rows[0]["date"]);

                    DataTable DtFeemaster = operation.GetTable4Command(string.Format(@"select distinct applicant_no,
(select ISNULL(SUM(No_month_fees),0) from tblfeemaster where Acadmic_Year={0} and Applicant_No={1} and Fee_Type=9  and ISNULL(IsBounced,0)=0) NoofMonthT,
(select ISNULL(SUM(Nofocompmonth),0) from tblfeemaster where Acadmic_Year={0} and Applicant_No={1} and Fee_Type=9  and ISNULL(IsBounced,0)=0) NoofMonthC,
(select ISNULL(SUM(term_fee_II),0) from tblfeemaster where Acadmic_Year={0} and Applicant_No={1} and Fee_Type=9  and ISNULL(IsBounced,0)=0) Termii,
(select ISNULL(SUM(installmentfee),0) from tblfeemaster where Acadmic_Year={0} and Applicant_No={1} and Fee_Type=9  and ISNULL(IsBounced,0)=0) Installment
from tblfeemaster where Acadmic_Year={0} and Applicant_No={1}", AcadmicCode, studentCode));

                    #region

                    if (RegBus == 6 || RegDance == 6)
                        zb = 1;
                    else if (RegBus == 7 || RegDance == 7)
                        zb = 2;
                    else if (RegBus == 8 || RegDance == 8)
                        zb = 3;
                    else if (RegBus == 9 || RegDance == 9)
                        zb = 4;
                    else if (RegBus == 10 || RegDance == 10)
                        zb = 5;
                    else if (RegBus == 11 || RegDance == 11)
                        zb = 6;
                    else if (RegBus == 12 || RegDance == 12)
                        zb = 7;
                    else if (RegBus == 1 || RegDance == 1)
                        zb = 8;
                    else if (RegBus == 2 || RegDance == 2)
                        zb = 9;
                    else if (RegBus == 3 || RegDance == 3)
                        zb = 10;
                    else if (RegBus == 4 || RegDance == 4)
                        zb = 11;
                    else if (RegBus == 5 || RegDance == 5)
                        zb = 12;

                    busm = 12 - (zb - 1);

                    #endregion

                    if (DtFeemaster.Rows.Count > 0)
                    {
                        foreach (DataRow rows1 in DtFeemaster.Rows)
                        {
                            TuitionMonth = Convert.ToDecimal(rows1["NoofMonthT"]);
                            ComputerMonth = Convert.ToDecimal(rows1["NoofMonthC"]);
                            TermII = Convert.ToDecimal(rows1["Termii"]);
                            Installment = Convert.ToDecimal(rows1["Installment"]);
                            ExamType = operation.ExecuteScalar4Command(string.Format(@"select distinct Exams from tblfeemaster where Applicant_No={1} and Fee_Type=9 and 
isnull(convert(varchar,Exams),0)!='0' and ISNULL(IsBounced,0)=0 and Acadmic_Year={0}",
                                  AcadmicCode, studentCode));
                        }
                    }
                    else
                    {
                        TuitionMonth = 0; ComputerMonth = 0; TermII = 0; Installment = 0; ExamType = "0";
                    }

                    row[6] = 0; row[8] = 0; row[11] = 0; row[12] = 0; row[13] = 0; row[14] = 0; row[15] = 0; row[16] = 0; row[17] = 0; row[20] = 0; row[21] = 0;
                    foreach (DataRow rr in dvstudentwise.ToTable().Rows)
                    {
                        decimal GrandPending = 0;
                        row[0] = Convert.ToInt32(ii);

                        #region Tuition

                        Int32 strmon21 = 0;
                        Int32 MonthT = Convert.ToInt32(Convert.ToInt32(TuitionMonth) + Convert.ToInt32(rr["No_Month_Fees"]));
                        if (Convert.ToInt32(MonthT) < Convert.ToInt32(zx))
                            counts = Convert.ToInt32(zx) - Convert.ToInt32(MonthT);
                        else
                            counts = 0;

                        if (counts > 0)
                        {
                            CalMonth = Convert.ToInt32(12 - Convert.ToInt32(MonthT.ToString() == "" ? "0" : MonthT.ToString()));

                            strmon21 = 12 - CalMonth + 1;
                            if (strmon21 > 0 && strmon21 < 13)
                            {
                                string b2 = Convert.ToString(operation.GetMMonth(strmon21.ToString()));
                                string c2 = Convert.ToString(operation.GetMonthDan(DropMonth.ToString()));
                                if (b2 == c2)
                                    Tuitionrowty = Convert.ToString(b2) + " | " + counts;
                                else
                                    Tuitionrowty = Convert.ToString(b2 + "-" + c2) + " | " + counts;
                                Tuitionrowfe = Convert.ToDecimal(Convert.ToDecimal(rr["month_fee"]) * Convert.ToInt32(counts.ToString() == "" ? "0" : counts.ToString()));
                                GrandPending += Tuitionrowfe;
                                Tuitionrowmn = counts;
                            }
                        }
                        #endregion

                        #region Computer

                        Int32 strmon2 = 0, compmonth1 = 0;
                        if (Convert.ToInt32(rr["Duration"]) != 0 && Convert.ToInt32(rr["Duration"]).ToString() != "")
                        {
                            Duration = (Convert.ToInt32(rr["noofcomputermonth"]) + Convert.ToInt32(ComputerMonth));

                            if (Convert.ToInt32(rr["Duration"]) == 1)
                            {
                                strmon2 = 12 - Convert.ToInt32(Duration.ToString() == "" ? "0" : Duration.ToString());
                                compmonth1 = Convert.ToInt32(Duration.ToString() == "" ? "0" : Duration.ToString());
                            }
                            else if (Convert.ToInt32(rr["Duration"]) == 2)
                            {
                                strmon2 = 4 - Convert.ToInt32(Duration);
                                compmonth1 = Convert.ToInt32(Duration * 3);
                            }
                            else if (Convert.ToInt32(rr["Duration"]) == 3)
                            {
                                strmon2 = 2 - Convert.ToInt32(Duration);
                                compmonth1 = Convert.ToInt32(Duration * 6);
                            }
                            else if (Convert.ToInt32(rr["Duration"]) == 4)
                            {
                                strmon2 = 1 - Convert.ToInt32(Duration);
                                compmonth1 = Convert.ToInt32(Duration * 12);
                            }
                            Int32 a11 = Convert.ToInt32(compmonth1) + 1;
                            if (a11 > 0 && a11 < 13)
                            {
                                string b1 = Convert.ToString(operation.GetMMonth(a11.ToString()));
                                string c1 = Convert.ToString(operation.GetMonthDan(DropMonth.ToString()));
                                Computerrowty = Convert.ToString(b1 + "-" + c1) + " | " + strmon2;
                                Computerrowfe = Convert.ToDecimal(Convert.ToInt32(strmon2) * Convert.ToDecimal(rr["ITLabfee"]));
                                GrandPending += Computerrowfe;
                                Computerrowmn = compmonth1;
                            }
                        }

                        #endregion

                        #region TermII

                        decimal Term = Convert.ToDecimal(Convert.ToDecimal(rr["Term_FeeII"]) - Convert.ToDecimal(Convert.ToDecimal(rr["Term_Fee_II"]) + Convert.ToDecimal(TermII.ToString() == "" ? 0 : TermII)));
                        Termrowfe = Convert.ToDecimal(Term.ToString() == "" ? "0" : Term.ToString() == null ? "0" : Term.ToString());
                        GrandPending += Convert.ToDecimal(Termrowfe.ToString() == "" ? "0" : Termrowfe.ToString());

                        #endregion

                        #region Installment

                        decimal discountamt = 0;
                        if (Convert.ToDecimal(rr["TrustDiscount"]) == 2)
                            discountamt = (Convert.ToDecimal(rr["Discount_Fee"]) / 100) * Convert.ToDecimal(rr["Total_Fee"]);
                        else if (Convert.ToDecimal(rr["TrustDiscount"]) == 1)
                            discountamt = Convert.ToDecimal(rr["Discount_Fee"]);

                        Installrowfe = Convert.ToDecimal(rr["Net_Fee"]) - Convert.ToDecimal(Convert.ToDecimal(rr["Fee_Paid"]) + Convert.ToDecimal(discountamt) + Convert.ToDecimal(Installment));
                        GrandPending += Convert.ToDecimal(Installrowfe.ToString() == "" ? "0" : Installrowfe.ToString());

                        #endregion

                        #region Exam

                        int Exax = 0, a = 0, b11 = 0, b22 = 0;
                        string ExamA = Convert.ToString(rr["Exam"]);
                        string[] Exm2 = ExamType.Split(',');
                        string[] Exm1 = ExamA.Split(',');
                        Exm12 = Exm2.Concat(Exm1).ToArray();
                        foreach (string pqr in Exm12)
                        {
                            if (pqr.Trim() == "" || pqr.Trim() == "0")
                                a = 1;
                            else if (pqr.Trim() == "1")
                                b11 = 1;
                            else if (pqr.Trim() == "2")
                                b22 = 2;
                        }
                        Examrowty = Convert.ToString(b11.ToString() != "1" && b22.ToString() != "2" ? "Sem-I & Sem-II" : b11.ToString() == "1" && b22.ToString() == "2" ? "--" : (b11.ToString() == "1" && b22.ToString() != "2") ? "Sem=II" : b11.ToString());
                        Examrowfe = Convert.ToDecimal(b11.ToString() != "1" && b22.ToString() != "2" ? (Convert.ToDecimal(rr["ExamFee"]) * 2).ToString() : b11.ToString() == "1" && b22.ToString() == "2" ? "0" : (b11.ToString() == "1" && b22.ToString() != "2") ? Convert.ToDecimal(rr["ExamFee"]).ToString() : b11.ToString());
                        GrandPending += Examrowfe;

                        #endregion

                        #region Bus

                        Int32 count = 0;

                        string GetBusdetails = operation.ExecuteScalar4Command(string.Format(@"if exists(select * from tblstudentregisterforbus
                            where acadmic_year={1} and applicant_type='{0}')begin select 2 end else begin select  0 end",
                            Convert.ToString(rr["code"]), Convert.ToInt32(HttpContext.Current.Session["year"])));

                        if (Convert.ToInt32(GetBusdetails) == 2)
                        {
                            Int32 danc = Convert.ToInt32(dtBus.Rows[0]["date"]);
                            //int asd = Convert.ToInt32(zx - zb - Convert.ToInt32(dtBus.Rows[0]["Dmonth"]) + 1);
                            Busrowmn = (busm) - Convert.ToInt32(dtBus.Rows[0]["Dmonth"] == "" ? "0" : dtBus.Rows[0]["Dmonth"] == null ? "0" : dtBus.Rows[0]["Dmonth"]);

                            Busrowfe = Busrowmn * Convert.ToDecimal(dtBus.Rows[0]["busfee"]);
                            Int32 aa1 = Convert.ToInt32(dtBus.Rows[0]["Dmonth"]) + danc;
                            if (Convert.ToString(aa1) != "0")
                            {
                                for (Int32 i = Convert.ToInt32(danc); i <= aa1; i++)
                                {
                                    if (i > 12)
                                        count = i - 12;
                                    else
                                        count = i;
                                }
                                string b = Convert.ToString(operation.GetMonthDan(count.ToString()));
                                string c = Convert.ToString(operation.GetMonthDan("5"));
                                if (b == c)
                                    Busrowty = Convert.ToString(b) + " | " + Busrowmn;
                                else
                                    Busrowty = Convert.ToString(b + "-" + c) + " | " + Busrowmn;
                            }
                            GrandPending += Busrowfe;
                        }

                        #endregion

                        #region Dance

                        string GetDancedetails = operation.ExecuteScalar4Command(string.Format(@"if exists(select * from tblstudentregisterforbus
                            where acadmic_year={1} and applicant_type='{0}')begin select 2 end else begin select  0 end",
                            Convert.ToString(rr["code"]), Convert.ToInt32(HttpContext.Current.Session["year"])));

                        if (Convert.ToInt32(GetDancedetails) == 2)
                        {
                            Dancerowmn = Convert.ToInt32(dtDance.Rows[0]["duration"] == "" ? "0" : dtDance.Rows[0]["duration"] == null ? "0" : dtDance.Rows[0]["duration"]) - Convert.ToInt32(dtDance.Rows[0]["noofmonth"].ToString() == "" ? "0" : dtDance.Rows[0]["noofmonth"].ToString());
                            string paidmonth = Convert.ToString(dtDance.Rows[0]["noofmonth"].ToString() == "" ? "0" : dtDance.Rows[0]["noofmonth"].ToString());
                            Int32 danc = Convert.ToInt32(dtDance.Rows[0]["date"]) + Convert.ToInt32(paidmonth);
                            Int32 danc1 = Convert.ToInt32(dtDance.Rows[0]["duration"]);

                            Int32 total = Convert.ToInt32(danc) + Convert.ToInt32(danc1) - Convert.ToInt32(paidmonth);
                            if (Dancerowmn != 0)
                            {
                                if (Convert.ToInt32(danc) > 12)
                                    danc = Convert.ToInt32(danc) - 12;
                                for (Int32 i = danc; i < total; i++)
                                {
                                    if (i > 12)
                                        a = i - 12;
                                    else
                                        a = i;
                                }
                                string getmonth = Convert.ToString(operation.GetMonthDan(danc.ToString()));
                                string getmonth1 = Convert.ToString(operation.GetMonthDan(a.ToString()));
                                if (getmonth == getmonth1)
                                    Dancerowty = Convert.ToString(getmonth) + " | " + Dancerowmn;
                                else
                                    Dancerowty = Convert.ToString(getmonth + "-" + Convert.ToString(getmonth1)) + " | " + Dancerowmn;
                                Dancerowfe = Convert.ToDecimal(dtDance.Rows[0]["dancefee"]) * Convert.ToInt32(Dancerowmn == null ? 0 : Dancerowmn);
                            }
                            GrandPending += Dancerowfe;
                        }
                        #endregion

                        if (Tuitionrowmn < zx || Computerrowmn < zx || Installrowfe != 0 || Termrowfe != 0)
                        {
                            row[1] = rr["Code"]; row[2] = rr["Name"];
                            row[3] = rr["Roll No"]; row[4] = rr["Std"];
                            row[22] = rr["Isdiscount"];
                            if (Tuitionrowmn < zx)
                            {
                                row[5] = Tuitionrowty;
                                row[6] = Tuitionrowfe;
                                row[18] = Tuitionrowmn;
                            }
                            if (Computerrowmn < zx)
                            {
                                row[7] = Computerrowty;
                                row[8] = Computerrowfe;
                                row[19] = Computerrowmn;
                            }
                            if (Examrowty != "--")
                            {
                                row[10] = Examrowty;
                                row[11] = Examrowfe;
                            }
                            if (Installrowfe != 0)
                                row[12] = Installrowfe;
                            if (Termrowfe != 0)
                                row[9] = Termrowfe;
                            if (RegBus != 0)
                            {
                                if (Convert.ToInt32(zb + Convert.ToInt32(dtBus.Rows[0]["Dmonth"]) - 1) < zx)
                                {
                                    row[14] = Busrowty;
                                    row[15] = Busrowfe;
                                }
                            }
                            if (RegDance != 0)
                            {
                                if (Convert.ToInt32(zb + Convert.ToInt32(dtDance.Rows[0]["noofmonth"]) - 1) < zx)
                                {
                                    row[16] = Dancerowty;
                                    row[17] = Dancerowfe;
                                }
                            }
                            row[13] = GrandPending;
                        }
                    }
                    dtmain.Rows.Add(row);
                }
                HttpContext.Current.Session["dt"] = dtmain.DefaultView.ToTable(true, "Sr No", "Code", "Name", "Roll No", "Std", "Tuition", "Tuition Fee", "Computer", "Computer Fee", "Term-II", "Installment", "Exam", "Exam Fee", "Bus", "Bus Fee", "Dance", "Dance Fee", "Total Pending");
                decimal TotalPending = 0, Tuition = 0, Computer = 0, Termii = 0, Installmnt = 0, Exam = 0, Bus = 0, Dance = 0;
                foreach (DataRow row in dtmain.Rows)
                {
                    BusinessEntities business = new BusinessEntities();

                    TotalPending = 0;

                    business.StudentCode = Convert.ToString(row["Code"]);
                    business.Name = Convert.ToString(row["Name"]);
                    business.strClass = Convert.ToString(row["Std"]);
                    business.RollNumber = Convert.ToInt32(row["Roll No"]);

                    if (Convert.ToBoolean(row["Isdiscount"]) == true)
                        business.num = 1;
                    else
                        business.num = 0;
                    business.uniform = Convert.ToString(row["Tuition"]);
                    business.TutionFee = Convert.ToDecimal(row["Tuition Fee"]);
                    TotalPending += Convert.ToDecimal(row["Tuition Fee"]);
                    Tuition += Convert.ToDecimal(row["Tuition Fee"]);
                    business.monthfee = Tuition;

                    business.TermFee2 = Convert.ToDecimal(row["Term-II"] == "" ? "0" : row["Term-II"] == DBNull.Value ? "0" : row["Term-II"]);
                    TotalPending += Convert.ToDecimal(row["Term-II"] == "" ? "0" : row["Term-II"] == DBNull.Value ? "0" : row["Term-II"]);
                    Termii += Convert.ToDecimal(row["Term-II"] == "" ? "0" : row["Term-II"] == DBNull.Value ? "0" : row["Term-II"]);
                    business.GrandTermII = Termii;

                    business.InstallmentFee = Convert.ToDecimal(row["Installment"]);
                    TotalPending += Convert.ToDecimal(row["Installment"]);
                    Installmnt += Convert.ToDecimal(row["Installment"]);
                    business.GrandSchoolfund = Installmnt;

                    business.ExamType = Convert.ToString(row["Exam"] == "" ? "--" : row["Exam"] == DBNull.Value ? "0" : row["Exam"]);
                    business.ExamFee = Convert.ToDecimal(row["Exam Fee"]);
                    TotalPending += Convert.ToDecimal(row["Exam Fee"]);
                    Exam += Convert.ToDecimal(row["Exam Fee"]);
                    business.Grandsport = Exam;

                    business.BookName = Convert.ToString(row["Computer"]);
                    business.ComputerFee = Convert.ToDecimal(row["Computer Fee"]);
                    TotalPending += Convert.ToDecimal(row["Computer Fee"]);
                    Computer += Convert.ToDecimal(row["Computer Fee"]);
                    business.GrandComputer = Computer;

                    business.Source = Convert.ToString(row["Dance"]);
                    business.DanceFee = Convert.ToDecimal(row["Dance Fee"]);
                    TotalPending += Convert.ToDecimal(row["Dance Fee"]);
                    Dance += Convert.ToDecimal(row["Dance Fee"]);
                    business.GrandDance = Dance;

                    business.Destination = Convert.ToString(row["Bus"]);
                    business.Busfee = Convert.ToDecimal(row["Bus Fee"]);
                    TotalPending += Convert.ToDecimal(row["Bus Fee"]);
                    Bus += Convert.ToDecimal(row["Bus Fee"]);
                    business.GrandBus = Bus;

                    business.GrandTotal = TotalPending;

                    ilist.Add(business);
                }
            }
        }
        catch (Exception es)
        {

        }
        return ilist;
    }

    [WebMethod]
    public static string CreateStudentListinHtml()
    {
        string strmsg = "Error";
        try
        {
            OperationClass operation = new OperationClass();

            DataTable dtIncome = new DataTable();
            DataTable dtExpence = new DataTable();

            dtIncome = (DataTable)HttpContext.Current.Session["FeeDetails1"];
            dtExpence = (DataTable)HttpContext.Current.Session["AdditionalFeeDetails1"];

            Double dtIncomevalue = 0,dtExpencevalue = 0;
            
            for (int i = 0; i < dtIncome.Rows.Count; i++)
            {
                dtIncomevalue = dtIncomevalue + Convert.ToDouble(dtIncome.Rows[i]["ReceivedAmount"]);
            }
            for (int i = 0; i < dtExpence.Rows.Count; i++)
            {
                dtExpencevalue = dtExpencevalue + Convert.ToDouble(dtExpence.Rows[i]["ReceivedAmount"]);
            }
            DataRow dr = dtIncome.NewRow();
            dr["SrNo"] = "";
            dr["TotalAmount"] = "Total Fees";
            dr["ReceivedAmount"] = dtIncomevalue;
            dr["Date"] = "";
            dr["ReceiptNo"] = "";
            dr["Type"] = "";
            dr["Month"] = "";
            dr["Balance"] = "";
            dtIncome.Rows.Add(dr);

            DataTable dts = dtIncome.DefaultView.ToTable(true, "SrNo", "Total", "DiscountAmount", "ReceivedAmount", "PaymentMode", "Date", "ReceiptNo", "Type", "Month", "Balance");

            DataRow dr1 = dtExpence.NewRow();
            dr1["SrNo"] = "Total Fees";
            dr1["ReceivedAmount"] = dtExpencevalue;
            dr1["Date"] = "";
            dr1["ReceiptNo"] = "";
            dr1["Type"] = "";
            dtExpence.Rows.Add(dr1);

            operation.CreateHTMLFileStudentDetails(dts, dtExpence, dtIncomevalue, dtExpencevalue, "StudentRecordDetails");
        }
        catch (Exception es)
        {

        }
        return strmsg;
    }


    [WebMethod]
    public static string CreateStudentdeatilsinHtml()
    {
        string strmsg = "Error";
        try
        {
            OperationClass operation = new OperationClass();

            DataTable dtdetails = (DataTable)HttpContext.Current.Session["PersonalStudentDetails"];

            operation.CreateHTMLFileRetrievalStudentDetails(dtdetails, "StudentPersonalDetails");
        }
        catch (Exception es)
        {

        }
        return strmsg;
    }
}
