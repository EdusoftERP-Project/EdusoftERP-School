using System;
using System.Collections;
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
using System.Collections.Generic;
using System.Globalization;
//---------------------------------
using System.Data.Common;
using System.Data.SqlClient;
using System.Net.Mail;
using System.IO;
using System.Text;
using System.Reflection;
using PdfToImage;

public partial class Reports_FeesCollectionReport : System.Web.UI.Page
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
    public static List<BusinessEntities> GetDailyCollection(string startdate, string enddate, string batchcode, string ClassID, string Division, string student, string radiobtn)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string condition = "", condition1 = "", condition2 = "", condition3 = "";
            DateTime datestart = new DateTime();
            DataTable data = new DataTable(); DataTable dtmain = new DataTable();
            DateTime dateend = new DateTime();
            HttpContext.Current.Session["date"] = startdate + "-" + enddate;
            if (startdate != "" && enddate == "")
            {
                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");
                condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')=0";
            }
            if (startdate != "" && enddate != "")
            {
                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");
                dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                enddate = dateend.ToString("MM/dd/yyyy");
                condition1 = condition1 + " and  DATEDIFF(d,convert(varchar,a.admission_date,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.admission_date,101), '" + enddate + "')>=0";
                condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.created_on,101), ' " + enddate + "')>=0";
            }
            if (batchcode != "" && batchcode.ToLower() != "yyy" && batchcode.ToLower() != "select")
            {
                condition2 += "and a.batch_code='" + batchcode + "'";
                condition3 += "and a.batch_code='" + batchcode + "'";
            }
            if (ClassID != "0" && ClassID.ToLower() != "select")
            {
                condition2 += "and a.class_name='" + ClassID + "'";
                condition3 += "and a.class_id='" + ClassID + "'";
            }
            if (Division != "0" && Division.ToLower() != "select")
            {
                condition2 += "and a.division='" + Division + "'";
                condition3 += "and a.division='" + Division + "'";
            }
            if (student.ToLower() != "yyy" && student != "")
            {
                condition2 += "and a.applicant_type='" + student + "'";
                condition3 += "and a.applicant_no='" + student + "'";
            }
            if (radiobtn != "1")
            {
                if (radiobtn == "2")
                {
                    condition2 += "and a.paymentmode=1";
                    condition3 += "and a.paymentmode=1";
                }
                if (radiobtn== "3")
                {
                    condition2 += "and a.paymentmode=2";
                    condition3 += "and a.paymentmode=2";
                }
                if (radiobtn == "4")
                {
                    condition2 += "and a.paymentmode=3";
                    condition3 += "and a.paymentmode=3";
                }
                if (radiobtn == "5")
                {
                    condition2 += "and a.paymentmode=4";
                    condition3 += "and a.paymentmode=4";
                }
                if (radiobtn == "6")
                {
                    condition2 += "and a.paymentmode=5";
                    condition3 += "and a.paymentmode=5";
                }
            }
            string selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',gr_number 'GR No',applicant_type
'Student Code',a.roll_number 'Roll No',a.class_name 'Classs',
surname+' '+name+' '+father_name as 'Name',a.Created_On,a.ID,'1' 'Fee Type',
isnull(fee_paid,0) 'Amount',acadmicyear 'Year',convert(varchar,a.admission_date,103) 'Date',
'Admission' 'Fee Type1',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std',a.isrenewed,a.Acadmic_Year ,ISNULL(b.month_fee,0) 'Month Fee',
(isnull(a.Term_Fee_I,0)+ISNULL(a.Term_Fee_II,0)) 'Term Fee',a.No_Month_Fees 'No of month',0 Total, 0 'Sr No',
case when a.paymentmode=1 then 'Cash' when a.paymentmode=2 then 'Cheque' when a.paymentmode=3 then 'Online'
when a.paymentmode=4 then 'DD' when a.paymentmode=5 then 'Card'end 'Payment Mode'
,a.paymentmode 'paymentradio'

from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where convert(varchar,a.batch_code) =convert(varchar,b.batchcode)  and a.Acadmic_Year = c.CompanyCode and fee_paid != '0.00' and 
a.class_name=d.class_name {2} and batch_for=a.class_name and a.division=d.division and a.acadmic_year=b.acadmic_year
and a.batch_code=b.batchCode {3} and a.acadmic_year=d.acadmic_year  and ( a.term_fee_II!=0  or a.month_fee!=0 or a.term_fee_I!=0)
union all
select distinct receipt_no 'Receipt No',a.gr_number 'GR No',convert(varchar,applicant_no) 'Student Code',a.roll_number 'Roll No',a.class_id 'Classs',
surname+' '+name+' '+father_name as 'Name',a.Created_On,a.ID,case when Fee_Type=9 then '9' when Fee_Type=4 then '4' end 'Fee Type',
receipt_amount 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,103) 'Date',
Fee_Type 'Fee Type1',a.Batch_Code,Roman_Keyword+'/'+a.Division 'Std',a.gr_number 'GR No',a.Acadmic_Year,ISNULL(c.month_fee,0) 'Month Fee',
(isnull(a.Term_Fee_I,0)+ISNULL(a.Term_Fee_II,0)) 'Term Fee',a.No_month_fees 'No of month',0 Total, 0 'Sr No',
case when a.paymentmode=1 then 'Cash' when a.paymentmode=2 then 'Cheque' when a.paymentmode=3 then 'Online'
when a.paymentmode=4 then 'DD' when a.paymentmode=5 then 'Card' end 'Payment Mode'
,a.paymentmode 'paymentradio'
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) 
and batch_for=a.class_id and Fee_Type=9 and (ISNULL(term_fee_I,0)!=0 or ISNULL(term_fee_II,0)!=0 or ISNULL(No_month_fees,0)!=0) and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode  and ( a.term_fee_II!=0  or a.month_fee!=0 or a.term_fee_I!=0) and a.acadmic_year=c.acadmic_year
{4} and a.class_id=e.class_name
{0}  order by a.receipt_no asc", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1, condition2, condition3);
            DataTable dtadmission = operation.GetTable4Command(selectstatement);
            decimal Cash = 0, Cheque = 0, Online=0, DD=0, Card=0;
            if (dtadmission.Rows.Count > 0)
            {
                dtmain.Columns.AddRange(new DataColumn[]
                    {
                    new DataColumn("Sr No"),         new DataColumn("Date"),new DataColumn("Code"),new DataColumn("Name"),       new DataColumn("Std"),    //4    
                    new DataColumn("Receipt No"),      new DataColumn("Term Fee"),      new DataColumn("Month Fee"),        //7    
                    new DataColumn("No of month"),        new DataColumn("Total"), new DataColumn("Payment Mode"), //10
                   new DataColumn("Roll No"),new DataColumn("Tuition Month"),
                    
                    });


                DataView dvfilter = new DataView(dtadmission);
                int counts = 1; decimal TotalAmt = 0, PaidAmt = 0;
                DataTable dt = dvfilter.ToTable(true, "Student Code", "Receipt No", "ID", "Fee Type", "Date");
                decimal totalAmount = 0;
                decimal totaltermfee = 0;
                decimal totalmonthfee = 0;
                foreach (DataRow rows in dt.Rows)
                {
                    DataView dvstudentwise = new DataView();
                    if (ClassID != "0" && ClassID != "Select")
                        dvstudentwise = new DataView(dtadmission, " [Student Code]='" + Convert.ToString(rows["Student Code"]) + "' and [Fee Type]=" + Convert.ToInt32(rows["Fee Type"]) + " and Date='" + Convert.ToString(rows["Date"]) + "' and [Receipt No]='" + Convert.ToUInt32(rows["Receipt No"]) + "' and Classs='" + ClassID + "' ", "ID", DataViewRowState.OriginalRows);
                    else
                        dvstudentwise = new DataView(dtadmission, " [Student Code]='" + Convert.ToString(rows["Student Code"]) + "' and [Fee Type]=" + Convert.ToInt32(rows["Fee Type"]) + " and Date='" + Convert.ToString(rows["Date"]) + "' and [Receipt No]='" + Convert.ToString(rows["Receipt No"]) + "'", "ID", DataViewRowState.OriginalRows);

                    DataRow row = dtmain.NewRow();

                    foreach (DataRow rr in dvstudentwise.ToTable().Rows)
                    {
                        row[0] = counts++; row[1] = rr["date"]; row[2] = rr["student code"]; row[3] = rr["Name"];
                        row[4] = rr["Std"]; row[5] = rr["receipt no"]; row[6] = rr["Term Fee"];
                        row[7] = Convert.ToDecimal(Convert.ToDecimal(rr["Month Fee"]) * Convert.ToDecimal(rr["No of month"])); row[10] = rr["Payment Mode"];
                        row[11] = rr["Roll No"]; row[12] = rr["No of month"];
                        string Month = "";
                        #region Month
                        if (Convert.ToString(rr["Fee Type"]) == "1")
                        {
                            Int32 intMonth = Convert.ToInt32(Convert.ToString(rr["No of month"]) == "" ? "0" : Convert.ToString(rr["No of month"]));
                            if(intMonth!=0)
                            Month = operation.GetMonth(6);
                            for (int i = 0; i < intMonth; i++)
                            {
                                if (i == intMonth - 1)
                                    if (intMonth <= 6)
                                    {
                                        if ((i + 6) != 6)
                                            Month = Month + "-" + operation.GetMonth(i + 6) + "|" + intMonth;
                                    }
                                    else
                                        Month = Month + "-" + operation.GetMonth(i - 6) + "|" + intMonth;
                            }
                        }
                        else if (Convert.ToString(rr["Fee Type"]) == "9")
                        {
                            string previousmonth = operation.ExecuteScalar4Command(
    string.Format(@"select isnull(No_Month_Fees,0)
 from tblstudentmaster a,tbladmissionfeemaster b,tblbatchmaster c where b.batch_code=c.batchcode and convert(varchar,student_code)=applicant_type and ispassed=0 and b.acadmic_year={1} and isnull(iscancelled,0)=0 and student_code={0}",
                                                                                                                                        Convert.ToInt32(rr["student code"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));
                            string NoofMonth_fee = operation.ExecuteScalar4Command(
        string.Format(@"select sum(No_Month_Fees)from tblfeemaster where applicant_no='{0}' and fee_type=9 and acadmic_year={1} and id<{2}", Convert.ToInt32(rr["student code"]),
        Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(rr["Id"])));
                            Int32 NMonth = Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee);

                            Int32 PMonth = Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + NMonth;

                            Int32 intMonth = PMonth + Convert.ToInt32(Convert.ToString(rr["No of month"]) == "" ? "0" : Convert.ToString(rr["No of month"]));

                            if (intMonth > 6)
                            {
                                Month = operation.GetMonth(PMonth + 6);
                                if (Month != "")
                                {
                                    if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(rr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(rr["No of month"]))) - 1)) != PMonth + 6)
                                        // Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(rr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(rr["No of month"]))) - 1);
                                        Month = Month + "-" + operation.GetMonth(Convert.ToInt32(Convert.ToString(Convert.ToString(rr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(rr["No of month"]))) - 6 + NMonth-1);
                                }
                                else
                                {
                                    if (intMonth >= 12)
                                    {
                                        intMonth = intMonth - 6 - Convert.ToInt32(Convert.ToString(rr["No of month"]) == "" ? "0" : Convert.ToString(rr["No of month"]));
                                        Month = operation.GetMonth(intMonth);
                                    }
                                    else
                                    {
                                        Month = operation.GetMonth(intMonth - 6 - Convert.ToInt32(Convert.ToString(rr["No of month"]) == "" ? "0" : Convert.ToString(rr["No of month"])));
                                    }
                                    int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(rr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(rr["No of month"])));
                                    for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
                                    {
                                        if (i == (MonthNew + intMonth) - 1)
                                        {
                                            if (i > 12)
                                                Month = Month + "-" + operation.GetMonth(i + MonthNew - 12);
                                            else
                                                Month = Month + "-" + operation.GetMonth(i);
                                        }
                                    }
                                }

                            }
                            else
                            {
                                intMonth = PMonth + 6;
                                if (intMonth <= 6)
                                {
                                    Month = operation.GetMonth(PMonth + 6);
                                    if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(rr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(rr["No of month"]))) - 1)) != PMonth + 6)
                                        Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(rr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(rr["No of month"]))) - 1);
                                }
                                else
                                {
                                    if (intMonth > 12)
                                    {
                                        intMonth = intMonth - 12;
                                    }
                                    Month = operation.GetMonth(intMonth);
                                    int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(rr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(rr["No of month"])));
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
                        if (Month.Length == 6)
                            Month = Month.Remove(0, 1);
                        #endregion
                        row[8] = Month;

                        row[9] = Convert.ToDecimal(Convert.ToDecimal(rr["Term Fee"] == "" ? "0" : rr["Term Fee"]) + Convert.ToDecimal(Convert.ToDecimal(rr["Month Fee"]) * (Convert.ToDecimal(rr["No of month"]))));
                    }
                    dtmain.Rows.Add(row);
                }

                //----data = dtmain.DefaultView.ToTable(true, "Sr No", "Date", "Name", "Roll No", "Std", "Receipt No", "Term Fee", "Month Fee", "No of month", "Total", "Payment Mode", "Tuition Month");
                data = dtmain.DefaultView.ToTable(true, "Sr No", "Receipt No", "Date", "Name", "Std", "Term Fee", "Month Fee", "Total", "Payment Mode");
                HttpContext.Current.Session["dt"] = data;
                int count = 1;
                foreach (DataRow row in dtmain.Rows)
                {
                    string Noofmonth = "0";
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.Name = Convert.ToString(row["Name"]).ToUpper();
                    bussiness.ReceiptNo = Convert.ToInt16(row["Receipt No"]);
                    bussiness.strClass = Convert.ToString(row["Std"]);
                    bussiness.SrNo = Convert.ToInt32(row["Sr No"]);
                    bussiness.Date = Convert.ToString(row["Date"]);
                    bussiness.RollNumber = Convert.ToInt32(row["Roll No"]);
                    bussiness.Author = Convert.ToString(row["No of month"]);
                    bussiness.monthfee = Convert.ToDecimal(row["Month Fee"]);
                    totalmonthfee += Convert.ToDecimal(row["Month Fee"]);
                    bussiness.GrandTotalFee = totalmonthfee;

                    bussiness.TermFee = Convert.ToDecimal(row["Term Fee"]);
                    totaltermfee += Convert.ToDecimal(row["Term Fee"]);
                    bussiness.GrandTotal = totaltermfee;

                    bussiness.PaidFee = Convert.ToDecimal(Convert.ToDecimal(row["Term Fee"] == "" ? "0" : row["Term Fee"]) + Convert.ToDecimal(row["Month Fee"]));
                    bussiness.StudentCode = Convert.ToString(row["Code"]).ToUpper();
                    totalAmount += Convert.ToDecimal(Convert.ToDecimal(row["Term Fee"] == "" ? "0" : row["Term Fee"]) + Convert.ToDecimal(row["Month Fee"]));

                    if (Convert.ToString(row["Payment Mode"]).ToLower() == "cheque")
                        Cheque += Convert.ToDecimal(Convert.ToDecimal(Convert.ToDecimal(row["Term Fee"] == "" ? "0" : row["Term Fee"]) + (Convert.ToDecimal(row["Month Fee"]))));
                    else if (Convert.ToString(row["Payment Mode"]).ToLower() == "cash")
                        Cash += Convert.ToDecimal(Convert.ToDecimal(Convert.ToDecimal(row["Term Fee"] == "" ? "0" : row["Term Fee"]) + (Convert.ToDecimal(row["Month Fee"]))));
                    else if (Convert.ToString(row["Payment Mode"]).ToLower() == "online")
                        Online += Convert.ToDecimal(Convert.ToDecimal(Convert.ToDecimal(row["Term Fee"] == "" ? "0" : row["Term Fee"]) + (Convert.ToDecimal(row["Month Fee"]))));

                    else if (Convert.ToString(row["Payment Mode"]).ToLower() == "dd")
                        DD += Convert.ToDecimal(Convert.ToDecimal(Convert.ToDecimal(row["Term Fee"] == "" ? "0" : row["Term Fee"]) + (Convert.ToDecimal(row["Month Fee"]))));
                    else
                        Card += Convert.ToDecimal(Convert.ToDecimal(Convert.ToDecimal(row["Term Fee"] == "" ? "0" : row["Term Fee"]) + (Convert.ToDecimal(row["Month Fee"]))));

                    bussiness.Source = Convert.ToString(row["Payment Mode"]);
                    bussiness.GrandUniform = Cheque;
                    bussiness.GrandBook = Cash;
                    bussiness.GrandOther = Online;
                    bussiness.GrandExam = DD;
                    bussiness.GrandDance = Card;
                    bussiness.TotalFee = totalAmount;
   
                    ilist.Add(bussiness);
                    count++;
                }
            }
        }
        catch (Exception b)
        {
            return null;
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetRefundAmountDetails(string startdate, string enddate)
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

                orderClause = " order by a.created_on asc";
            }
            if (startdate != "" && enddate != "")
            {

                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");


                dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                enddate = dateend.ToString("MM/dd/yyyy");

                condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.created_on,101),'" + enddate + "')>=0";

                orderClause = " order by a.created_on asc";
            }

            //GET TRANSFER & CANCELLATION REFUND AMOUNT DETAILS
            DataTable dtTFCF = operation.GetTable4Command(
            string.Format(@"SELECT distinct a.receipt_no 'Receipt No',gr_number 'GR No',applicant_type Studentcode,
surname+' '+name+' '+father_name as 'Name',fee_refund 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,103) 'Date',
'CF' 'Fee Type',c.BatchCode,a.created_on,isnull(istransfer,0) istransfer,a.Acadmic_Year,Roman_Keyword+'/'+b.Division 'Std'
FROM tbladmissioncancellationdetails a,tbladmissionfeemaster b,tblbatchmaster c,tblcompanymaster d,tblclassmaster e
WHERE  b.Acadmic_Year = d.CompanyCode and c.batchcode=b.batch_code and b.division=e.division and b.class_name=e.class_name and a.receipt_no = b.receipt_no and b.Acadmic_Year=c.Acadmic_Year  and  
b.class_name=c.batch_for and a.Acadmic_Year=c.Acadmic_Year  and isnull(fee_refund,0) !='0.00'  {0} {1}", condition, orderClause));

            if (dtTFCF.Rows.Count > 0)
            {
                decimal totalAmount = 0;
                foreach (DataRow rr in dtTFCF.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.Date = Convert.ToString(rr["date"]);

                    bussiness.Acadmicyear = Convert.ToString(rr["year"]).ToUpper();
                    bussiness.ReceiptNo = Convert.ToInt16(rr["receipt no"]);
                    bussiness.strClass = Convert.ToString(rr["Std"]);
                    bussiness.BatchCode = Convert.ToString(rr["BatchCode"]);
                    bussiness.GRNumber = Convert.ToString(rr["Gr No"]).ToUpper();

                    bussiness.PaidFee = Convert.ToDecimal(Convert.ToString(rr["amount"]) == "" ? "0.00" : rr["amount"]);
                    totalAmount += Convert.ToDecimal(Convert.ToString(rr["amount"]) == "" ? "0.00" : rr["amount"]);
                    bussiness.TotalFee = totalAmount;

                    bussiness.Name = Convert.ToString(rr["Name"]).ToUpper();
                    bussiness.StudentCode = Convert.ToString(rr["studentcode"]).ToUpper();
                    bussiness.Remarks = Convert.ToString(rr["fee type"]);


                    ilist.Add(bussiness);

                }
            }
        }
        catch (Exception)
        { return null; }
        return ilist;
    }

    [WebMethod]
    public static void ViewFile()
    {
        try
        {
            Reports_FeesCollectionReport FcR = new Reports_FeesCollectionReport();
            OperationClass operation = new OperationClass();
            DataTable dtadmission = (DataTable)HttpContext.Current.Session["dt"];
            FcR.createhtmlFeecol(dtadmission, "FeeCollectionRegister", "Fee Collection Register", 0);
        }
        catch (Exception)
        {
            throw;
        }

    }

    public void createhtmlFeecol(DataTable dt, string FileName, string HearderName, Int32 MinusColumn)
    {
        try
        {
            string date = (string)HttpContext.Current.Session["date"];
            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:11.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            Int32 columncount = dt.Columns.Count - MinusColumn;
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white;'> <TR>");
            decimal TotalPaid = 0, amount = 0, Tuition = 0, Online = 0, Term = 0, Cheque = 0, Cash = 0, Totalpaid = 0, DD=0, Card=0, finaltotal=0;
            if (dt.Rows.Count <= 65536)
            {
                sb.Append("<TD colspan='" + dt.Columns.Count + "'>");
                OperationClass operation = new OperationClass();
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                sb.Append("<div align='center' style='width:900px;'><font size='4px'>" + SchoolName + "</font></div>");
                sb.Append("<div align='center' style='width:900px;'><font size='3px'>" + HearderName + "-" + date + "</font></div>");
                //sb.Append("<div align='center' style='width:900px;'><font size='4px'>" + date + "</font></div>");
                sb.Append("</td></TR><TR>");

                for (Int32 z = 0; z < columncount; z++)
                {
                    if (z != 11)
                    {
                        sb.Append("<Td align='center'>");
                        sb.Append("<B>");
                        sb.Append(dt.Columns[z].ColumnName);
                        sb.Append("</B>");
                        sb.Append("</Td>");
                    }
                } int za = 0;
                // Get DataTable Column's Row int
                foreach (DataRow row in dt.Rows)
                {
                    za++; decimal TuitionTerm = 0;
                    //Write in new row 
                    sb.Append("<TR>");
                    for (int i = 0; i <= columncount - 1; i++)
                    {
                        if (i == 5)
                        {
                            amount += Convert.ToDecimal(row[i]);
                            TuitionTerm += Convert.ToDecimal(row[i]);
                            Totalpaid = TuitionTerm;
                            Term += Convert.ToDecimal(row[i]);
                        }
                        else if (i == 6)
                        {
                            //amount += Convert.ToDecimal(Convert.ToDecimal(row[i]) * Convert.ToDecimal(row[11]));
                            //TuitionTerm += Convert.ToDecimal(Convert.ToDecimal(row[i]) * Convert.ToDecimal(row[11]));
                            //Totalpaid = TuitionTerm;
                            //Tuition += Convert.ToDecimal(Convert.ToDecimal(row[i]) * Convert.ToDecimal(row[11]));
                            amount += Convert.ToDecimal(Convert.ToDecimal(row[i]));
                            TuitionTerm += Convert.ToDecimal(Convert.ToDecimal(row[i]));
                            Totalpaid = TuitionTerm;
                            Tuition += Convert.ToDecimal(Convert.ToDecimal(row[i]));
                        }
                        else if (i == 7)
                        {
                            //amount += Convert.ToDecimal(Convert.ToDecimal(row[i]) * Convert.ToDecimal(row[11]));
                            //TuitionTerm += Convert.ToDecimal(Convert.ToDecimal(row[i]) * Convert.ToDecimal(row[11]));
                            //Totalpaid = TuitionTerm;
                            //Tuition += Convert.ToDecimal(Convert.ToDecimal(row[i]) * Convert.ToDecimal(row[11]));
                            amount += Convert.ToDecimal(Convert.ToDecimal(row[i]));
                            //TuitionTerm += Convert.ToDecimal(Convert.ToDecimal(row[i]));
                            //Totalpaid = TuitionTerm;
                            finaltotal += Convert.ToDecimal(Convert.ToDecimal(row[i]));
                        }
                        if (Convert.ToString(row[i]) == "Cheque")
                            Cheque += Convert.ToDecimal(Totalpaid);
                        else if (Convert.ToString(row[i]) == "Online")
                            Online += Convert.ToDecimal(Totalpaid);
                        else if (Convert.ToString(row[i]) == "Cash")
                            Cash += Convert.ToDecimal(Totalpaid);
                        else if (Convert.ToString(row[i]) == "DD")
                            DD += Convert.ToDecimal(Totalpaid);
                        else if (Convert.ToString(row[i]) == "Card")
                            Card += Convert.ToDecimal(Totalpaid);


                        if (i != 11)
                        {
                            //if (i == 0)
                            //    sb.Append("<Td align='center'>" + Convert.ToString(za));
                            //else
                            //{
                            if ((i <= 5) || i == 8 || i == 10)
                                sb.Append("<Td align='left'>");
                            else
                                sb.Append("<Td align='right'>");

                            if (i == 9)
                                sb.Append(decimal.Round(Convert.ToDecimal(TuitionTerm), 2, MidpointRounding.AwayFromZero));
                            else
                                sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
                            //}
                        }
                        sb.Append("</Td>");
                    }
                    sb.Append("</TR>");
                }
            }
            sb.Append("<TR>");
            sb.Append("<Td align='center' colspan='5'><b>Total<b></Td>");
            sb.Append("<Td align='right'><b>" + decimal.Round(Convert.ToDecimal(Term), 2, MidpointRounding.AwayFromZero) + "</b></Td>");
            sb.Append("<Td align='right'><b>" + decimal.Round(Convert.ToDecimal(Tuition), 2, MidpointRounding.AwayFromZero) + "</b></Td>");
            sb.Append("<Td align='right'><b>" + decimal.Round(Convert.ToDecimal(finaltotal), 2, MidpointRounding.AwayFromZero) + "</b></Td>");

            sb.Append("<Td></Td>");
            //--sb.Append("<Td align='right'><b>" + decimal.Round(Convert.ToDecimal(amount), 2, MidpointRounding.AwayFromZero) + "</b></Td>");
            sb.Append("<Td></Td>");
            sb.Append("</TR>");
            sb.Append("<TR>");
            sb.Append("<Td align='center' colspan='3'><b>By Cash&emsp;:&emsp;" + decimal.Round(Convert.ToDecimal(Cash), 2, MidpointRounding.AwayFromZero) + "</b></Td>");
            sb.Append("<Td align='center' colspan='1'><b>By Cheque&emsp;:&emsp;" + decimal.Round(Convert.ToDecimal(Cheque), 2, MidpointRounding.AwayFromZero) + "</b></Td>");
            
            sb.Append("<Td align='center' colspan='2'><b>By Pay Order&emsp;:&emsp;" + decimal.Round(Convert.ToDecimal(DD), 2, MidpointRounding.AwayFromZero) + "</b></Td>");
            sb.Append("<Td align='center' colspan='1'><b>By Card&emsp;:&emsp;" + decimal.Round(Convert.ToDecimal(Card), 2, MidpointRounding.AwayFromZero) + "</b></Td>");
            sb.Append("<Td align='center' colspan='2'><b>By Online&emsp;:&emsp;" + decimal.Round(Convert.ToDecimal(Online), 2, MidpointRounding.AwayFromZero) + "</b></Td>");
            
            sb.Append("</TR>");
            sb.Append("</Table>");
            sb.Append("</font>");

            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"])))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls");
            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html");
            if (ff.Exists)
                ff.Delete();
            if (ff1.Exists)
                ff1.Delete();

            //StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls", false);
            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
            StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false);
            sw.WriteLine(sb);
            sw.Close();

            sw1.WriteLine(sb);
            sw1.Close();
            sb = null;
        }
        catch (Exception m)
        {

        }
    }
}
