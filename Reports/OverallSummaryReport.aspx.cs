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
using System.Text;
using System.IO;
public partial class Reports_OverallSummaryReport : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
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

        DataTable dtview = (DataTable)HttpContext.Current.Session["dtOverallSummary"];

        if (Request.QueryString["Name"] == "Overall Summary Report")
             normalexcelfileOverallSummaryReport(dtview, "OverallSummaryReport", "Overall Summary Report");
    }
 
    [WebMethod]
    public static List<BusinessEntities> GetActivity(string batchcode, string ClassID, string Division, string student)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        Decimal Alltotal = 0, Alldiscount = 0, AllReceived = 0, AllLate = 0, AllChequebounced = 0, AllPaid = 0, AllPending = 0;

        try
        {
            string condition = "", condition2="";

            if (batchcode != "" && batchcode.ToLower() != "select" && batchcode != "0" && batchcode.ToUpper() != "YYY")
            {
                condition += "and e.batch_code='" + batchcode + "'";
                condition2 += "and e.batch_code='" + batchcode + "'";
            }

            if (ClassID != "" && ClassID != "0" && ClassID.ToLower() != "select" && ClassID.ToUpper() != "YYY")
            {
                condition += "and e.class_name='" + ClassID + "'";
                condition2 += "and e.class_id='" + ClassID + "'";
            }

            if (Division != "" && Division != "0" && Division != "null" && Division.ToLower() != "select" && Division.ToUpper() != "YYY")
            {
                condition += " and lower(e.division)='" + Division + "'";
                condition2 += " and lower(e.division)='" + Division + "'";
            }
            
            if (student != "" && student.ToLower() != "yyy")
            {
                condition += " and e.applicant_type='" + student.Trim() + "'";
                condition2 += " and e.applicant_no=" + student.Trim();
              
            }
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
            string sqlattendance = (string.Format(@"select distinct convert(varchar,Student_Code) as code,
e.class_name+'/'+e.division 'STD',e.roll_number 'Roll No',
e.name+' '+e.father_name+' '+e.surname as Names,e.division,c.batchcode,d.class_name,
b.gr_Number, e.Total_Fee,isnull(Discount_Fee,0) Discount_Fee, (e.Fee_Paid -isnull(e.latefees,0)) 'Receipt Amount', 
isnull(e.latefees,0) latefee,convert(varchar,e.admission_date,103) Date, e.admission_date, e.receipt_no,
case when convert(varchar,isnull(e.isbounced,0))=0 then '0' when convert(varchar,isnull(e.isbounced,0))=1 then '500.00' end isbounced,
case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
when  paymentmode=4 then 'Pay Order /'+Cheque_DD_No  when  paymentmode=5 then 'Card /'+Cheque_DD_No  
when paymentmode=3 and Cheque_DD_No  is null then 'Online'  else 'Cash' collate database_default end 'Payment Mode','AF' 'Fee Type', '' as 'Paid Fee', '' as 'Pending Fee',isnull(e.iscancelled,0) iscancelled,
e.Acadmic_Year,isnull(No_Month_Fees,0) 'noofmonth',isnull(e.noofcomputermonth,0) 'Nofocompmonth', e.id, c.noofcomputermonth comp,seqence_no 
from tblstudentmaster b,tblbatchmaster c,tblclassmaster d ,tbladmissionfeemaster e 
where Convert(varchar,e.applicant_type) = b.student_code and e.batch_code=c.batchcode   and e.acadmic_year=c.acadmic_year and e.acadmic_year=d.acadmic_year
and e.class_name=d.class_name and d.division=e.division and c.Batch_for = d.class_name  and isnull(e.isbounced,0)!=1
and e.applicant_type!='NEW'  and e.acadmic_year={0} and e.batch_code in ({3}) {1} 
union all
select distinct convert(varchar,Student_Code) as code,
e.class_id+'/'+e.division 'STD',e.roll_number 'Roll No',
b.name+' '+b.father_name+' '+b.surname as Names,e.division,c.batchcode,d.class_name,
b.gr_Number, '0' Total_Fee,isnull(e.Discount,0) Discount_Fee,(e.Receipt_Amount- isnull(e.latefee,0)) 'Receipt Amount', 
isnull(e.latefee,0) latefee, convert(varchar,e.Created_On,103) Date, e.Created_On, e.receipt_no,
case when convert(varchar,isnull(e.isbounced,0))=0 then '0' when convert(varchar,isnull(e.isbounced,0))=1 then '500.00' end isbounced,
case  when  e.paymentmode=2 then 'Cheque / '+e.Cheque_DD_No when  e.paymentmode=3  and e.Cheque_DD_No is not null then 'Online /'+e.Cheque_DD_No 
when  e.paymentmode=4 then 'Pay Order /'+e.Cheque_DD_No  when  e.paymentmode=5 then 'Card /'+e.Cheque_DD_No  
when e.paymentmode=3 and e.Cheque_DD_No  is null then 'Online'  else 'Cash' collate database_default end 'Payment Mode',
case when Fee_Type=5 then 'UNIFORM'  when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'MISCELLANEOUS' when Fee_Type=8 then 'Transfer' 
when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' 
when Fee_Type=88 then 'BATCH TRANSFER FEE' END	 'Fee Type', '' as 'Paid Fee', '' as 'Pending Fee',isnull(f.iscancelled,0) iscancelled,
e.Acadmic_Year,isnull(e.No_month_fees,0) 'noofmonth', isnull(e.Nofocompmonth,0) 'Nofocompmonth' , e.id, c.noofcomputermonth comp,seqence_no
from tblstudentmaster b,tblbatchmaster c,tblclassmaster d ,tblfeemaster e, tbladmissionfeemaster f
where Convert(varchar,e.Applicant_No) = b.student_code and e.batch_code=c.batchcode and Convert(varchar,e.Applicant_No) =f.applicant_type
and e.Class_ID=f.class_name and e.division=f.division and e.acadmic_year=f.acadmic_year and e.acadmic_year=c.acadmic_year and e.acadmic_year=d.acadmic_year
and e.Class_ID=d.class_name and d.division=e.division and c.Batch_for = d.class_name  and isnull(e.isbounced,0)!=1
and e.applicant_no=convert(varchar,b.Student_Code) and e.acadmic_year={0} and e.batch_code in ({3}) and  Fee_type in(9,3) {2} 
order by seqence_no,e.Roll_Number,code,batchcode,class_name,e.division, total_fee desc, admission_date",
Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, condition2,BatchCodeList));

            DataTable dtadmission = operation.GetTable4Command(sqlattendance);



            for (int i = 0; i < dtadmission.Rows.Count; i++)
            {
                string totalfee = operation.ExecuteScalar4Command(string.Format(@"select Total_fee from tbladmissionfeemaster where applicant_type='{1}' and acadmic_year={0} ", HttpContext.Current.Session["Year"], dtadmission.Rows[i]["code"]));

//                string paidfee = operation.ExecuteScalar4Command(string.Format(@"select isnull((
//select   sum(isnull(Discount_Fee,0)) +( sum(isnull(e.Fee_Paid,0))- 
//sum(isnull(e.latefees,0)) ) paid
//from tbladmissionfeemaster e 
//where 
// e.applicant_type!='NEW'  and e.acadmic_year={0} and e.applicant_type='{1}' and isnull(e.iscancelled,0)=0
//)
//+
//(select   sum(isnull(e.Discount,0))+( sum(isnull(e.Receipt_Amount,0))-sum(isnull(e.latefee,0)) ) paid 
//from tblfeemaster e where
// e.acadmic_year={0} and e.applicant_no={1} and isnull(e.iscancelled,0)=0),0)", HttpContext.Current.Session["Year"], dtadmission.Rows[i]["code"]));


                string paidfee = operation.ExecuteScalar4Command(string.Format(@"select isnull(
isnull((select ( sum(isnull(e.Fee_Paid,0))- 
sum(isnull(e.latefees,0)) ) paid
from tbladmissionfeemaster e 
where 
 e.applicant_type!='NEW'  and isnull(e.isbounced,0)!=1  and e.acadmic_year={0} and e.applicant_type='{1}'),0)
+
isnull((select   ( sum(isnull(e.Receipt_Amount,0))-sum(isnull(e.latefee,0)) ) paid 
from tblfeemaster e where Fee_Type in (3,9) and
 e.acadmic_year={0} and   isnull(e.isbounced,0)!=1 and e.applicant_no={1}),0),0)", HttpContext.Current.Session["Year"], dtadmission.Rows[i]["code"]));

                string Discountfee = operation.ExecuteScalar4Command(string.Format(@"select isnull((
select   sum(isnull(Discount_Fee,0))  Discountfee
from tbladmissionfeemaster e 
where 
 e.applicant_type!='NEW'  and isnull(e.isbounced,0)!=1 and e.acadmic_year={0} and e.applicant_type='{1}' 
)
+
isnull((select   sum(isnull(e.Discount,0)) Discountfee
from tblfeemaster e where Fee_Type in (3,9) and
 e.acadmic_year={0}  and isnull(e.isbounced,0)!=1 and e.applicant_no={1} ),0),0)", HttpContext.Current.Session["Year"], dtadmission.Rows[i]["code"]));

                Decimal balancefee = 0;

                balancefee = Convert.ToDecimal(totalfee) - Convert.ToDecimal(paidfee) - Convert.ToDecimal(Discountfee);
                dtadmission.Rows[i]["Paid Fee"] = paidfee;
                dtadmission.Rows[i]["Pending Fee"] = balancefee;


            }


            if (dtadmission.Rows.Count > 0)
            {
                HttpContext.Current.Session["dtOverallSummary"] = null;
                HttpContext.Current.Session["dtOverallSummary"] = dtadmission;
                   
               // foreach (DataRow row in dtadmission.Rows)
                for (int pr = 0; pr < dtadmission.Rows.Count; pr++)
                {
                    // HttpContext.Current.Session["dt"] = dtadmission.DefaultView.ToTable(true, "code", "Names", "Roll No", "STD", "activityid", "ContactNo");

                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.StudentCode = Convert.ToString(dtadmission.Rows[pr]["code"]);
                    // bussiness.RollNumber = Convert.ToInt32(row["RN"]);
                    bussiness.Name = Convert.ToString(dtadmission.Rows[pr]["Names"]).ToUpper();
                    bussiness.strClass = Convert.ToString(dtadmission.Rows[pr]["STD"]).ToUpper();
                    bussiness.RollNumber = Convert.ToInt32(dtadmission.Rows[pr]["Roll No"]);
                    bussiness.Division = Convert.ToString(dtadmission.Rows[pr]["division"]).ToUpper();
                    bussiness.BatchFor = Convert.ToString(dtadmission.Rows[pr]["batchcode"]).ToUpper();
                    bussiness.ClassFor = Convert.ToString(dtadmission.Rows[pr]["class_name"]).ToUpper();
                    bussiness.GRNumber = Convert.ToString(dtadmission.Rows[pr]["gr_Number"]);
                    bussiness.BranchName = Convert.ToString(dtadmission.Rows[pr]["iscancelled"]);

                    bussiness.TotalFee = Convert.ToDecimal(Convert.ToString(dtadmission.Rows[pr]["Total_Fee"]) == "" ? "0.00" : dtadmission.Rows[pr]["Total_Fee"]);
                    Alltotal += Convert.ToDecimal(Convert.ToString(dtadmission.Rows[pr]["Total_Fee"]) == "" ? "0.00" : dtadmission.Rows[pr]["Total_Fee"]);
                    bussiness.GrandTotal = Alltotal;

                    bussiness.DiscountFee = Convert.ToDecimal(Convert.ToString(dtadmission.Rows[pr]["Discount_Fee"]) == "" ? "0.00" : dtadmission.Rows[pr]["Discount_Fee"]);
                    Alldiscount += Convert.ToDecimal(Convert.ToString(dtadmission.Rows[pr]["Discount_Fee"]) == "" ? "0.00" : dtadmission.Rows[pr]["Discount_Fee"]);
                    bussiness.GrandDiscount = Alldiscount;

                    bussiness.PaidFee = Convert.ToDecimal(Convert.ToString(dtadmission.Rows[pr]["Receipt Amount"]) == "" ? "0.00" : dtadmission.Rows[pr]["Receipt Amount"]);
                    AllReceived += Convert.ToDecimal(Convert.ToString(dtadmission.Rows[pr]["Receipt Amount"]) == "" ? "0.00" : dtadmission.Rows[pr]["Receipt Amount"]);
                    bussiness.GrandPaid = AllReceived;

                    bussiness.lateFee = Convert.ToDecimal(Convert.ToString(dtadmission.Rows[pr]["latefee"]) == "" ? "0.00" : dtadmission.Rows[pr]["latefee"]);
                    AllLate += Convert.ToDecimal(Convert.ToString(dtadmission.Rows[pr]["latefee"]) == "" ? "0.00" : dtadmission.Rows[pr]["latefee"]);
                    bussiness.GrandOther = AllLate;

                    bussiness.bookfees = Convert.ToDecimal(dtadmission.Rows[pr]["isbounced"]);
                    AllChequebounced += Convert.ToDecimal(dtadmission.Rows[pr]["isbounced"]);
                    bussiness.GrandBook = AllChequebounced;

                    if (Convert.ToDecimal(dtadmission.Rows[pr]["Receipt Amount"]) == 0)
                    {
                        bussiness.Source = "-";
                    }
                    else
                    {
                        bussiness.Source = Convert.ToString(dtadmission.Rows[pr]["Payment Mode"]);
                    }
                    bussiness.Date = Convert.ToString(dtadmission.Rows[pr]["Date"]);
                    bussiness.ReceiptNo = Convert.ToInt32(dtadmission.Rows[pr]["receipt_no"]);
                    bussiness.FeeType = Convert.ToString(dtadmission.Rows[pr]["Fee Type"]);
                    string Month = "", Month1 = "", strmonth = "", str1month = "";

                    #region Admission
                    if (Convert.ToString(dtadmission.Rows[pr]["Fee Type"]) == "AF")
                    {
                        if (Convert.ToInt32(dtadmission.Rows[pr]["noofmonth"]) > 0)
                        {
                            Int32 intMonth = 0;

                            string previousmonth = "0";

                            string NoofMonth_fee = "0";

                            Int32 PMonth = Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee) + 1;

                            intMonth = Convert.ToInt32(dtadmission.Rows[pr]["noofmonth"]) - 1;

                            str1month = Convert.ToString(operation.GetMMonth(PMonth.ToString()));
                            strmonth = Convert.ToString(operation.GetMMonth((PMonth + intMonth).ToString()));
                            if (str1month != strmonth)
                                Month = str1month + "-" + strmonth;
                            else
                                Month = str1month;

                        }
                    }
                    #endregion
                      #region 9

                    if (Convert.ToString(dtadmission.Rows[pr]["Fee Type"]) == "FEE")
                    {
                        if (Convert.ToInt32(dtadmission.Rows[pr]["noofmonth"]) > 0)
                        {
                            Int32 intMonth = 0;

                            string previousmonth = operation.ExecuteScalar4Command(
        string.Format(@"select isnull(No_Month_Fees,0) from tbladmissionfeemaster where acadmic_year={1} and applicant_type='{0}'", dtadmission.Rows[pr]["code"], dtadmission.Rows[pr]["Acadmic_Year"]));


                            string NoofMonth_fee = operation.ExecuteScalar4Command(
        string.Format(@"select isnull(sum(No_Month_Fees),0) from tblfeemaster where applicant_no='{0}' and fee_type=9 and acadmic_year={1} and isnull(isbounced,0)!=1 and id<{2}", dtadmission.Rows[pr]["code"], dtadmission.Rows[pr]["Acadmic_Year"], Convert.ToInt32(dtadmission.Rows[pr]["Id"])));

                            Int32 PMonth = Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee) + 1;

                            intMonth = Convert.ToInt32(dtadmission.Rows[pr]["noofmonth"]) - 1;

                            str1month = Convert.ToString(operation.GetMMonth(PMonth.ToString()));
                            strmonth = Convert.ToString(operation.GetMMonth((PMonth + intMonth).ToString()));
                            if (str1month != strmonth)
                                Month = str1month + "-" + strmonth;
                            else
                                Month = str1month;

                        }
                    }
                        
                             #endregion

                        #region computer
                    if (Convert.ToInt32(dtadmission.Rows[pr]["Nofocompmonth"]) > 0)
                        {
                            Int32 intMonths = 0, PMonth = 0; string str2 = "", str21 = "";

                            string previousmonth = operation.ExecuteScalar4Command(
        string.Format(@"select isnull(b.noofcomputermonth,0)
 from tblstudentmaster a,tbladmissionfeemaster b,tblbatchmaster c where b.batch_code=c.batchcode and b.class_name=c.batch_for and 
convert(varchar,student_code)=applicant_type and b.acadmic_year={1} and isnull(iscancelled,0)=0 and b.acadmic_year=c.acadmic_year and 
student_code={0}", dtadmission.Rows[pr]["code"], dtadmission.Rows[pr]["Acadmic_Year"]));

                            string NoofMonth_fee = operation.ExecuteScalar4Command(
        string.Format(@"select sum(Nofocompmonth)from tblfeemaster where applicant_no='{0}' and fee_type in (9,3) and acadmic_year={1} and id<{2}", dtadmission.Rows[pr]["code"], dtadmission.Rows[pr]["Acadmic_Year"], Convert.ToInt32(dtadmission.Rows[pr]["Id"])));

                            if (Convert.ToInt32(dtadmission.Rows[pr]["comp"]) == 1)
                            {
                                intMonths = Convert.ToInt32(dtadmission.Rows[pr]["Nofocompmonth"]) * 1 - 1;
                                PMonth = Convert.ToInt32(Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee)) * 1 + 1;
                            }
                            else if (Convert.ToInt32(dtadmission.Rows[pr]["comp"]) == 2)
                            {
                                intMonths = Convert.ToInt32(dtadmission.Rows[pr]["Nofocompmonth"]) * 3 - 1;
                                PMonth = Convert.ToInt32(Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee)) * 3 + 1;
                            }
                            else if (Convert.ToInt32(dtadmission.Rows[pr]["comp"]) == 3)
                            {
                                intMonths = Convert.ToInt32(dtadmission.Rows[pr]["Nofocompmonth"]) * 6 - 1;
                                PMonth = Convert.ToInt32(Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee)) * 6 + 1;
                            }
                            else if (Convert.ToInt32(dtadmission.Rows[pr]["comp"]) == 4)
                            {
                                intMonths = Convert.ToInt32(dtadmission.Rows[pr]["Nofocompmonth"]) * 12 - 1;
                                PMonth = Convert.ToInt32(Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee)) * 12 + 1;
                            }

                            str21 = Convert.ToString(operation.GetMMonth(PMonth.ToString()));
                            str2 = Convert.ToString(operation.GetMMonth((PMonth + intMonths).ToString()));
                            if (str21 == str2)
                                Month1 = str21;
                            else
                                Month1 = str21 + "-" + str2;
                        }
                        #endregion

                    bussiness.Month_String = Month;
                    bussiness.Monday = Month1;
                    bussiness.PaidFeeNEW = Convert.ToDecimal(dtadmission.Rows[pr]["Paid Fee"]);
                    if (pr == 0 || dtadmission.Rows[pr]["code"].ToString() != dtadmission.Rows[pr - 1]["code"].ToString())
                    {
                        AllPaid += Convert.ToDecimal(dtadmission.Rows[pr]["Paid Fee"]);
                    }
                    else
                    {
                        AllPaid += 0;
                    }
                    bussiness.GrandTotalPaidFee = AllPaid;

                    bussiness.BalanceFee = Convert.ToDecimal(dtadmission.Rows[pr]["Pending Fee"]);
                    if (pr == 0 || dtadmission.Rows[pr]["code"].ToString() != dtadmission.Rows[pr - 1]["code"].ToString())
                    {
                           AllPending += Convert.ToDecimal(dtadmission.Rows[pr]["Pending Fee"]);
                    }
                    else
                    {
                        AllPending += 0;
                    }
                    bussiness.GrandBalance = AllPending;

                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception f)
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
            DataTable dtview = (DataTable)HttpContext.Current.Session["dtOverallSummary"];
            Reports_OverallSummaryReport pr = new Reports_OverallSummaryReport();
            pr.createhtmlActivity(dtview, "OverallSummaryReport", "Overall Summary Report");
        }
        catch (Exception ex)
        {
            throw;
        }

    }


    public void createhtmlActivity(DataTable dt, string FileName, string HearderName)
    {
        try
        {
            StringBuilder sb = new StringBuilder();
            DataTable dtmain = new DataTable();
            int i = 0;
            Int32 columncount = dt.Columns.Count;

            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:11.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white;'> <TR>");
            sb.Append("<TD colspan='" + dt.Columns.Count + "'>");
            OperationClass operation = new OperationClass();
            string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
            string Address = operation.ExecuteScalar4Command("select upper(Address) From tblcompanymaster where Isselected=1");

            sb.Append("<tr><td align='center' style='width:1200px;' colspan='" + columncount + "'><font size='4px'><b>" + SchoolName + "<br/>");
            sb.Append("" + Address + "</b></font></td></tr>");
            sb.Append("<tr><td align='center' style='width:1200px;' colspan='" + columncount + "'><font size='3px'><b>" + HearderName + "</b></font></td></tr>");

            Decimal Alltotal = 0, Alldiscount = 0, AllReceived = 0, AllLate = 0, AllChequebounced = 0, AllPaid = 0, AllPending = 0;

            if (dt.Rows.Count <= 65536)
            {
                int ColumnNo = dt.Columns.Count;

                sb.Append("<td><b>Sr.No</b></td>");
                sb.Append("<td><b>Std/Div</b></td>");
                sb.Append("<td><b>Roll No.</b></td>");
                sb.Append("<td><b>GR No.</b></td>");
                sb.Append("<td><b>Student Code</b></td>");

                sb.Append("<td><b> Student Name</b></td>");
                sb.Append("<td><b>Total Yearly Amount</b></td>");
                sb.Append("<td><b>Concession Amount</b></td>");
                sb.Append("<td><b>Received Amount</b></td>");
                sb.Append("<td><b>Late Fees</b></td>");
                sb.Append("<td><b>Cheque Bounced</b></td>");

                sb.Append("<td><b>Payment Mode</b></td>");
                sb.Append("<td><b>Date</b></td>");
                sb.Append("<td><b>Receipt No</b></td>");
                sb.Append("<td><b>Type</b></td>");
                sb.Append("<td><b>Tuition Month</b></td>");
                sb.Append("<td><b>Comp Month</b></td>");
                sb.Append("<td><b>Paid Fee</b></td>");
                sb.Append("<td><b>Balance Fee</b></td>");

                sb.Append("</TR>");

                int count = 0;
                
                for (int j = 0; j < dt.Rows.Count; j++)
                {
                    string Month = "", Month1 = "", strmonth = "", str1month = "";

                    #region Admission
                    if (Convert.ToString(dt.Rows[j]["Fee Type"]) == "AF")
                    {
                        if (Convert.ToInt32(dt.Rows[j]["noofmonth"]) > 0)
                        {
                            Int32 intMonth = 0;

                            string previousmonth = "0";

                            string NoofMonth_fee = "0";

                            Int32 PMonth = Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee) + 1;

                            intMonth = Convert.ToInt32(dt.Rows[j]["noofmonth"]) - 1;

                            str1month = Convert.ToString(operation.GetMMonth(PMonth.ToString()));
                            strmonth = Convert.ToString(operation.GetMMonth((PMonth + intMonth).ToString()));
                            if (str1month != strmonth)
                                Month = str1month + "-" + strmonth;
                            else
                                Month = str1month;

                        }
                    }
                    #endregion
                    #region 9

                    if (Convert.ToString(dt.Rows[j]["Fee Type"]) == "FEE")
                    {
                        if (Convert.ToInt32(dt.Rows[j]["noofmonth"]) > 0)
                        {
                            Int32 intMonth = 0;

                            string previousmonth = operation.ExecuteScalar4Command(
        string.Format(@"select isnull(No_Month_Fees,0) from tbladmissionfeemaster where acadmic_year={1} and applicant_type='{0}'", dt.Rows[j]["code"], dt.Rows[j]["Acadmic_Year"]));


                            string NoofMonth_fee = operation.ExecuteScalar4Command(
        string.Format(@"select isnull(sum(No_Month_Fees),0) from tblfeemaster where applicant_no='{0}' and fee_type=9 and acadmic_year={1} and isnull(isbounced,0)!=1 and id<{2}", dt.Rows[j]["code"], dt.Rows[j]["Acadmic_Year"], Convert.ToInt32(dt.Rows[j]["Id"])));

                            Int32 PMonth = Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee) + 1;

                            intMonth = Convert.ToInt32(dt.Rows[j]["noofmonth"]) - 1;

                            str1month = Convert.ToString(operation.GetMMonth(PMonth.ToString()));
                            strmonth = Convert.ToString(operation.GetMMonth((PMonth + intMonth).ToString()));
                            if (str1month != strmonth)
                                Month = str1month + "-" + strmonth;
                            else
                                Month = str1month;

                        }
                    }

                    #endregion

                    #region computer
                    if (Convert.ToInt32(dt.Rows[j]["Nofocompmonth"]) > 0)
                    {
                        Int32 intMonths = 0, PMonth = 0; string str2 = "", str21 = "";

                        string previousmonth = operation.ExecuteScalar4Command(
    string.Format(@"select isnull(b.noofcomputermonth,0)
 from tblstudentmaster a,tbladmissionfeemaster b,tblbatchmaster c where b.batch_code=c.batchcode and b.class_name=c.batch_for and 
convert(varchar,student_code)=applicant_type and b.acadmic_year={1} and isnull(iscancelled,0)=0 and b.acadmic_year=c.acadmic_year and 
student_code={0}", dt.Rows[j]["code"], dt.Rows[j]["Acadmic_Year"]));

                        string NoofMonth_fee = operation.ExecuteScalar4Command(
    string.Format(@"select sum(Nofocompmonth)from tblfeemaster where applicant_no='{0}' and fee_type in (9,3) and acadmic_year={1} and id<{2}", dt.Rows[j]["code"], dt.Rows[j]["Acadmic_Year"], Convert.ToInt32(dt.Rows[j]["Id"])));

                        if (Convert.ToInt32(dt.Rows[j]["comp"]) == 1)
                        {
                            intMonths = Convert.ToInt32(dt.Rows[j]["Nofocompmonth"]) * 1 - 1;
                            PMonth = Convert.ToInt32(Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee)) * 1 + 1;
                        }
                        else if (Convert.ToInt32(dt.Rows[j]["comp"]) == 2)
                        {
                            intMonths = Convert.ToInt32(dt.Rows[j]["Nofocompmonth"]) * 3 - 1;
                            PMonth = Convert.ToInt32(Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee)) * 3 + 1;
                        }
                        else if (Convert.ToInt32(dt.Rows[j]["comp"]) == 3)
                        {
                            intMonths = Convert.ToInt32(dt.Rows[j]["Nofocompmonth"]) * 6 - 1;
                            PMonth = Convert.ToInt32(Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee)) * 6 + 1;
                        }
                        else if (Convert.ToInt32(dt.Rows[j]["comp"]) == 4)
                        {
                            intMonths = Convert.ToInt32(dt.Rows[j]["Nofocompmonth"]) * 12 - 1;
                            PMonth = Convert.ToInt32(Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee)) * 12 + 1;
                        }

                        str21 = Convert.ToString(operation.GetMMonth(PMonth.ToString()));
                        str2 = Convert.ToString(operation.GetMMonth((PMonth + intMonths).ToString()));
                        if (str21 == str2)
                            Month1 = str21;
                        else
                            Month1 = str21 + "-" + str2;
                    }
                    #endregion


                    Alltotal += Convert.ToDecimal(dt.Rows[j]["Total_Fee"]);
                    Alldiscount += Convert.ToDecimal(dt.Rows[j]["Discount_Fee"]);
                    AllReceived += Convert.ToDecimal(dt.Rows[j]["Receipt Amount"]);
                    AllLate += Convert.ToDecimal(dt.Rows[j]["latefee"]);

                    AllChequebounced += Convert.ToDecimal(dt.Rows[j]["isbounced"]);

                    sb.Append("<TR>");
                    if (j == 0 || dt.Rows[j]["code"].ToString() != dt.Rows[(j - 1)]["code"].ToString())
                    {
                        count++;
                    }

                    if (j == 0 || dt.Rows[j]["code"].ToString() != dt.Rows[(j - 1)]["code"].ToString())
                    {
                        AllPaid += Convert.ToDecimal(dt.Rows[j]["Paid Fee"]);
                        AllPending += Convert.ToDecimal(dt.Rows[j]["Pending Fee"]);

                        sb.Append("<td style='text-align:left;width:5%;' class='righttopborder'>" + count + "</td>");
                        sb.Append("<td style='text-align:left;width:5%;' class='righttopborder'>" + dt.Rows[j]["STD"].ToString() + "</td>");
                        sb.Append("<td style='text-align:center;width:5%;' class='righttopborder'>" + dt.Rows[j]["Roll No"].ToString() + "</td>");
                        sb.Append("<td style='text-align:center;width:5%;' class='righttopborder'>" + dt.Rows[j]["gr_Number"].ToString() + "</td>");
                        sb.Append("<td style='text-align:center;width:5%;' class='righttopborder'>" + dt.Rows[j]["code"].ToString() + "</td>");

                        if (Convert.ToString(dt.Rows[j]["iscancelled"]).ToLower() == "true")
                        {
                            sb.Append("<td style='text-align:left;width:20%; color:red;' class='righttopborder'>" + dt.Rows[j]["Names"].ToString() + " (Cancelled)</td>");
                        }
                        else
                        {
                            sb.Append("<td style='text-align:left;width:20%;' class='righttopborder'>" + dt.Rows[j]["Names"].ToString() + "</td>");
                        }
                        sb.Append("<td style='text-align:right;width:10%;' class='righttopborder'>" + dt.Rows[j]["Total_Fee"].ToString() + "</td>");
                        sb.Append("<td style='text-align:right;width:10%;' class='righttopborder'>" + dt.Rows[j]["Discount_Fee"].ToString() + "</td>");
                        sb.Append("<td style='text-align:right;width:10%;' class='righttopborder'>" + dt.Rows[j]["Receipt Amount"].ToString() + "</td>");
                        sb.Append("<td style='text-align:right;width:10%;' class='righttopborder'>" + dt.Rows[j]["latefee"].ToString() + "</td>");

                        sb.Append("<td style='text-align:right;width:10%;' class='righttopborder'>" + dt.Rows[j]["isbounced"].ToString() + "</td>");
                        if (Convert.ToDecimal(dt.Rows[j]["Receipt Amount"]) == 0)
                        {
                            sb.Append("<td style='text-align:left;width:10%;' class='righttopborder'>-</td>");
                        }
                        else
                        {
                            sb.Append("<td style='text-align:left;width:10%;' class='righttopborder'>" + dt.Rows[j]["Payment Mode"].ToString() + "</td>");
                        }
                        sb.Append("<td style='text-align:center;width:10%;' class='righttopborder'>" + dt.Rows[j]["Date"].ToString() + "</td>");
                        sb.Append("<td style='text-align:center;width:5%;' class='righttopborder'>" + dt.Rows[j]["receipt_no"].ToString() + "</td>");
                        sb.Append("<td style='text-align:center;width:5%;' class='righttopborder'>" + dt.Rows[j]["Fee Type"].ToString() + "</td>");
                        sb.Append("<td style='text-align:center;width:5%;' class='righttopborder'>" + Month + "</td>");
                        sb.Append("<td style='text-align:center;width:5%;' class='righttopborder'>" + Month1 + "</td>");
                        sb.Append("<td style='text-align:right;width:10%;' class='righttopborder'>" + dt.Rows[j]["Paid Fee"].ToString() + "</td>");
                        sb.Append("<td style='text-align:right;width:10%;' class='righttopborder'>" + dt.Rows[j]["Pending Fee"].ToString() + "</td>");

                    }
                    else
                    {
                        AllPaid += 0;
                        AllPending += 0;

                        sb.Append("<td style='text-align:left;width:5%;' class='righttopborder'> </td>");
                        sb.Append("<td style='text-align:left;width:5%;' class='righttopborder'> </td>");
                        sb.Append("<td style='text-align:center;width:5%;' class='righttopborder'> </td>");
                        sb.Append("<td style='text-align:center;width:5%;' class='righttopborder'> </td>");
                        sb.Append("<td style='text-align:center;width:5%;' class='righttopborder'> </td>");
                        sb.Append("<td style='text-align:left;width:20%;' class='righttopborder'> </td>");
                        sb.Append("<td style='text-align:right;width:10%;' class='righttopborder'> </td>");
                        sb.Append("<td style='text-align:right;width:10%;' class='righttopborder'>" + dt.Rows[j]["Discount_Fee"].ToString() + "</td>");
                        sb.Append("<td style='text-align:right;width:10%;' class='righttopborder'>" + dt.Rows[j]["Receipt Amount"].ToString() + "</td>");
                        sb.Append("<td style='text-align:right;width:10%;' class='righttopborder'>" + dt.Rows[j]["latefee"].ToString() + "</td>");

                        sb.Append("<td style='text-align:right;width:10%;' class='righttopborder'>" + dt.Rows[j]["isbounced"].ToString() + "</td>");
                        sb.Append("<td style='text-align:left;width:10%;' class='righttopborder'>" + dt.Rows[j]["Payment Mode"].ToString() + "</td>");
                        sb.Append("<td style='text-align:center;width:10%;' class='righttopborder'>" + dt.Rows[j]["Date"].ToString() + "</td>");
                        sb.Append("<td style='text-align:center;width:5%;' class='righttopborder'>" + dt.Rows[j]["receipt_no"].ToString() + "</td>");
                        sb.Append("<td style='text-align:center;width:5%;' class='righttopborder'>" + dt.Rows[j]["Fee Type"].ToString() + "</td>");
                        sb.Append("<td style='text-align:center;width:5%;' class='righttopborder'>" + Month + "</td>");
                        sb.Append("<td style='text-align:center;width:5%;' class='righttopborder'>" + Month1 + "</td>");
                        sb.Append("<td style='text-align:right;width:10%;' class='righttopborder'> </td>");
                        sb.Append("<td style='text-align:right;width:10%;' class='righttopborder'> </td>");
                    }

                    sb.Append("</TR>");
                    //count++;
                }
            }
           
            sb.Append("<TR>");
            sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='6'>TOTAL</Td>");
            sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'>" + Alltotal + "</Td>");
            sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'>" + Alldiscount + "</Td>");
            sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'>" + AllReceived + "</Td>");
            sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'>" + AllLate + "</Td>");
            sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'>" + AllChequebounced + "</Td>");
            sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'></Td>");
            sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'></Td>");
            sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'></Td>");
            sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'></Td>");
            sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'></Td>");
            sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'></Td>");
            sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'>" + AllPaid + "</Td>");
            sb.Append("<Td style='text-align:right;font-weight:bold;' colspan='1'>" + AllPending + "</Td>");


            sb.Append("</TR></table>");
            sb.Append("</font>");
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"])))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]));
            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls");
            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html");
            if (ff.Exists)
                ff.Delete();
            if (ff1.Exists)
                ff1.Delete();
            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".xls", false);
            sw.WriteLine(sb);
            sw.Close();
            //sb = null;

            StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
            sw1.WriteLine(sb);
            sw1.Close();
            sb = null;
        }
        catch (Exception ex)
        {
        }
    }


    private void normalexcelfileOverallSummaryReport(DataTable dt, string FileName, string HearderName)
    {
        try
        {
            // DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
          //  DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
            if (dt.Rows.Count > 0)
            {
                HttpContext context = HttpContext.Current;
                context.Response.Clear();
                context.Response.ClearContent();
                context.Response.ClearHeaders();
                context.Response.Buffer = true;
                context.Response.ContentType = "application/vnd.ms-excel";
                context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
                context.Response.AddHeader("content-disposition", "attachment;filename=Report_" + DateTime.Now + ".xls");
                context.Response.ContentEncoding = Encoding.UTF8;
                context.Response.Charset = "";
                context.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
                context.Response.Write("<BR><BR><BR>");
                OperationClass operation = new OperationClass();
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                context.Response.Write("<div align='center'  style='width:100%;font-weight:bold;  font-family:algerian;'><font size='14.0pt'>" + SchoolName.ToUpper() + "</font></div>");
              //  context.Response.Write("<div align='center'  style='width:100%;font-weight:bold'><font size='12.0pt'>" + Convert.ToString(Request.QueryString["Heading"]) + " for " + Convert.ToString(dt.Rows[0]["Standard"]) + " - " + DateTime.Today.ToString("dd/MM/yyyy") + "</font></div>");
                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");

                Decimal Alltotal = 0, Alldiscount = 0, AllReceived = 0, AllLate = 0, AllChequebounced = 0, AllPaid = 0, AllPending = 0;

                if (dt.Rows.Count <= 65536)
                {
                    int ColumnNo = dt.Columns.Count;
                    //if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
                    //    ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);
                    ////for (int i = 0; i < ColumnNo; i++)
                    //{
                    //    context.Response.Write("<Td>");
                    //    context.Response.Write("<B>");
                    //    context.Response.Write(dt.Columns[i].ColumnName.ToUpper());
                    //    context.Response.Write("</B>");
                    //    context.Response.Write("</Td>");
                    //}
                    context.Response.Write("<td><b>Sr.No</b></td>");
                    context.Response.Write("<td><b>Std/Div</b></td>");
                    context.Response.Write("<td><b>Roll No.</b></td>");
                    context.Response.Write("<td><b>GR No.</b></td>");
                    context.Response.Write("<td><b>Student Code</b></td>");
                   
                    context.Response.Write("<td><b> Student Name</b></td>");
                    context.Response.Write("<td><b>Total Yearly Amount</b></td>");
                    context.Response.Write("<td><b>Concession Amount</b></td>");
                    context.Response.Write("<td><b>Received Amount</b></td>");
                    context.Response.Write("<td><b>Late Fees</b></td>");
                    context.Response.Write("<td><b>Cheque Bounced</b></td>");

                    context.Response.Write("<td><b>Payment Mode</b></td>");
                    context.Response.Write("<td><b>Date</b></td>");
                    context.Response.Write("<td><b>Receipt No</b></td>");
                    context.Response.Write("<td><b>Type</b></td>");
                    context.Response.Write("<td><b>Tuition Month</b></td>");
                    context.Response.Write("<td><b>Comp Month</b></td>");
                    context.Response.Write("<td><b>Paid Fee</b></td>");
                    context.Response.Write("<td><b>Balance Fee</b></td>");

                    context.Response.Write("</TR>");

                    int count = 0;
                    //foreach (DataRow row in dt.Rows)

                    for (int j = 0; j < dt.Rows.Count; j++)
                    {
                        string Month = "", Month1 = "", strmonth = "", str1month = "";

                        #region Admission
                        if (Convert.ToString(dt.Rows[j]["Fee Type"]) == "AF")
                        {
                            if (Convert.ToInt32(dt.Rows[j]["noofmonth"]) > 0)
                            {
                                Int32 intMonth = 0;

                                string previousmonth = "0";

                                string NoofMonth_fee = "0";

                                Int32 PMonth = Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee) + 1;

                                intMonth = Convert.ToInt32(dt.Rows[j]["noofmonth"]) - 1;

                                str1month = Convert.ToString(operation.GetMMonth(PMonth.ToString()));
                                strmonth = Convert.ToString(operation.GetMMonth((PMonth + intMonth).ToString()));
                                if (str1month != strmonth)
                                    Month = str1month + "-" + strmonth;
                                else
                                    Month = str1month;

                            }
                        }
                        #endregion
                        #region 9

                        if (Convert.ToString(dt.Rows[j]["Fee Type"]) == "FEE")
                        {
                            if (Convert.ToInt32(dt.Rows[j]["noofmonth"]) > 0)
                            {
                                Int32 intMonth = 0;

                                string previousmonth = operation.ExecuteScalar4Command(
            string.Format(@"select isnull(No_Month_Fees,0) from tbladmissionfeemaster where acadmic_year={1} and applicant_type='{0}'", dt.Rows[j]["code"], dt.Rows[j]["Acadmic_Year"]));


                                string NoofMonth_fee = operation.ExecuteScalar4Command(
            string.Format(@"select isnull(sum(No_Month_Fees),0) from tblfeemaster where applicant_no='{0}' and fee_type=9 and acadmic_year={1} and isnull(isbounced,0)!=1 and id<{2}", dt.Rows[j]["code"], dt.Rows[j]["Acadmic_Year"], Convert.ToInt32(dt.Rows[j]["Id"])));

                                Int32 PMonth = Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee) + 1;

                                intMonth = Convert.ToInt32(dt.Rows[j]["noofmonth"]) - 1;

                                str1month = Convert.ToString(operation.GetMMonth(PMonth.ToString()));
                                strmonth = Convert.ToString(operation.GetMMonth((PMonth + intMonth).ToString()));
                                if (str1month != strmonth)
                                    Month = str1month + "-" + strmonth;
                                else
                                    Month = str1month;

                            }
                        }

                        #endregion

                        #region computer
                        if (Convert.ToInt32(dt.Rows[j]["Nofocompmonth"]) > 0)
                        {
                            Int32 intMonths = 0, PMonth = 0; string str2 = "", str21 = "";

                            string previousmonth = operation.ExecuteScalar4Command(
        string.Format(@"select isnull(b.noofcomputermonth,0)
 from tblstudentmaster a,tbladmissionfeemaster b,tblbatchmaster c where b.batch_code=c.batchcode and b.class_name=c.batch_for and 
convert(varchar,student_code)=applicant_type and b.acadmic_year={1} and isnull(iscancelled,0)=0 and b.acadmic_year=c.acadmic_year and 
student_code={0}", dt.Rows[j]["code"], dt.Rows[j]["Acadmic_Year"]));

                            string NoofMonth_fee = operation.ExecuteScalar4Command(
        string.Format(@"select sum(Nofocompmonth)from tblfeemaster where applicant_no='{0}' and fee_type in (9,3) and acadmic_year={1} and id<{2}", dt.Rows[j]["code"], dt.Rows[j]["Acadmic_Year"], Convert.ToInt32(dt.Rows[j]["Id"])));

                            if (Convert.ToInt32(dt.Rows[j]["comp"]) == 1)
                            {
                                intMonths = Convert.ToInt32(dt.Rows[j]["Nofocompmonth"]) * 1 - 1;
                                PMonth = Convert.ToInt32(Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee)) * 1 + 1;
                            }
                            else if (Convert.ToInt32(dt.Rows[j]["comp"]) == 2)
                            {
                                intMonths = Convert.ToInt32(dt.Rows[j]["Nofocompmonth"]) * 3 - 1;
                                PMonth = Convert.ToInt32(Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee)) * 3 + 1;
                            }
                            else if (Convert.ToInt32(dt.Rows[j]["comp"]) == 3)
                            {
                                intMonths = Convert.ToInt32(dt.Rows[j]["Nofocompmonth"]) * 6 - 1;
                                PMonth = Convert.ToInt32(Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee)) * 6 + 1;
                            }
                            else if (Convert.ToInt32(dt.Rows[j]["comp"]) == 4)
                            {
                                intMonths = Convert.ToInt32(dt.Rows[j]["Nofocompmonth"]) * 12 - 1;
                                PMonth = Convert.ToInt32(Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee)) * 12 + 1;
                            }

                            str21 = Convert.ToString(operation.GetMMonth(PMonth.ToString()));
                            str2 = Convert.ToString(operation.GetMMonth((PMonth + intMonths).ToString()));
                            if (str21 == str2)
                                Month1 = str21;
                            else
                                Month1 = str21 + "-" + str2;
                        }
                        #endregion

                        Alltotal += Convert.ToDecimal(dt.Rows[j]["Total_Fee"]);
                        Alldiscount += Convert.ToDecimal(dt.Rows[j]["Discount_Fee"]);
                        AllReceived += Convert.ToDecimal(dt.Rows[j]["Receipt Amount"]);
                        AllLate += Convert.ToDecimal(dt.Rows[j]["latefee"]);

                        AllChequebounced += Convert.ToDecimal(dt.Rows[j]["isbounced"]);

                        //AllPaid = Convert.ToDecimal(dt.Rows[j]["Paid Fee"]);
                        //AllPending = Convert.ToDecimal(dt.Rows[j]["Pending Fee"]);
                        

                        context.Response.Write("<TR>");
                        if (j == 0 || dt.Rows[j]["code"].ToString() != dt.Rows[(j - 1)]["code"].ToString())
                        {
                            count++;
                        }

                        if (j == 0 || dt.Rows[j]["code"].ToString() != dt.Rows[(j - 1)]["code"].ToString())
                        {
                            AllPaid += Convert.ToDecimal(dt.Rows[j]["Paid Fee"]);
                            AllPending += Convert.ToDecimal(dt.Rows[j]["Pending Fee"]);

                            context.Response.Write("<td style='text-align:left;width:5%;' class='righttopborder'>" + count + "</td>");
                            context.Response.Write("<td style='text-align:left;width:5%;' class='righttopborder'>" + dt.Rows[j]["STD"].ToString() + "</td>");
                            context.Response.Write("<td style='text-align:center;width:5%;' class='righttopborder'>" + dt.Rows[j]["Roll No"].ToString() + "</td>");
                            context.Response.Write("<td style='text-align:center;width:5%;' class='righttopborder'>" + dt.Rows[j]["gr_Number"].ToString() + "</td>");
                            context.Response.Write("<td style='text-align:center;width:5%;' class='righttopborder'>" + dt.Rows[j]["code"].ToString() + "</td>");

                            if (Convert.ToString(dt.Rows[j]["iscancelled"]).ToLower() == "true")
                            {
                                context.Response.Write("<td style='text-align:left;width:20%; color:red;' class='righttopborder'>" + dt.Rows[j]["Names"].ToString() + " (Cancelled)</td>");
                            }
                            else
                            {
                                context.Response.Write("<td style='text-align:left;width:20%;' class='righttopborder'>" + dt.Rows[j]["Names"].ToString() + "</td>");
                            }
                            context.Response.Write("<td style='text-align:right;width:10%;' class='righttopborder'>" + dt.Rows[j]["Total_Fee"].ToString() + "</td>");
                            context.Response.Write("<td style='text-align:right;width:10%;' class='righttopborder'>" + dt.Rows[j]["Discount_Fee"].ToString() + "</td>");
                            context.Response.Write("<td style='text-align:right;width:10%;' class='righttopborder'>" + dt.Rows[j]["Receipt Amount"].ToString() + "</td>");
                            context.Response.Write("<td style='text-align:right;width:10%;' class='righttopborder'>" + dt.Rows[j]["latefee"].ToString() + "</td>");

                            context.Response.Write("<td style='text-align:right;width:10%;' class='righttopborder'>" + dt.Rows[j]["isbounced"].ToString() + "</td>");
                            if (Convert.ToDecimal(dt.Rows[j]["Receipt Amount"]) == 0)
                            {
                                context.Response.Write("<td style='text-align:left;width:10%;' class='righttopborder'>-</td>");
                            }
                            else
                            {
                                context.Response.Write("<td style='text-align:left;width:10%;' class='righttopborder'>" + dt.Rows[j]["Payment Mode"].ToString() + "</td>");
                            }
                            context.Response.Write("<td style='text-align:center;width:10%;' class='righttopborder'>" + dt.Rows[j]["Date"].ToString() + "</td>");
                            context.Response.Write("<td style='text-align:center;width:5%;' class='righttopborder'>" + dt.Rows[j]["receipt_no"].ToString() + "</td>");
                            context.Response.Write("<td style='text-align:center;width:5%;' class='righttopborder'>" + dt.Rows[j]["Fee Type"].ToString() + "</td>");
                            context.Response.Write("<td style='text-align:center;width:5%;' class='righttopborder'>" + Month + "</td>");
                            context.Response.Write("<td style='text-align:center;width:5%;' class='righttopborder'>" + Month1 + "</td>");
                            context.Response.Write("<td style='text-align:right;width:10%;' class='righttopborder'>" + dt.Rows[j]["Paid Fee"].ToString() + "</td>");
                            context.Response.Write("<td style='text-align:right;width:10%;' class='righttopborder'>" + dt.Rows[j]["Pending Fee"].ToString() + "</td>");
                        
                        }
                        else 
                        {
                            AllPaid += 0;
                            AllPending += 0;

                            context.Response.Write("<td style='text-align:left;width:5%;' class='righttopborder'> </td>");
                            context.Response.Write("<td style='text-align:left;width:5%;' class='righttopborder'> </td>");
                            context.Response.Write("<td style='text-align:center;width:5%;' class='righttopborder'> </td>");
                            context.Response.Write("<td style='text-align:center;width:5%;' class='righttopborder'> </td>");
                            context.Response.Write("<td style='text-align:center;width:5%;' class='righttopborder'> </td>");
                            context.Response.Write("<td style='text-align:left;width:20%;' class='righttopborder'> </td>");
                            context.Response.Write("<td style='text-align:right;width:10%;' class='righttopborder'> </td>");
                            context.Response.Write("<td style='text-align:right;width:10%;' class='righttopborder'>" + dt.Rows[j]["Discount_Fee"].ToString() + "</td>");
                            context.Response.Write("<td style='text-align:right;width:10%;' class='righttopborder'>" + dt.Rows[j]["Receipt Amount"].ToString() + "</td>");
                            context.Response.Write("<td style='text-align:right;width:10%;' class='righttopborder'>" + dt.Rows[j]["latefee"].ToString() + "</td>");

                            context.Response.Write("<td style='text-align:right;width:10%;' class='righttopborder'>" + dt.Rows[j]["isbounced"].ToString() + "</td>");
                            context.Response.Write("<td style='text-align:left;width:10%;' class='righttopborder'>" + dt.Rows[j]["Payment Mode"].ToString() + "</td>");
                            context.Response.Write("<td style='text-align:center;width:10%;' class='righttopborder'>" + dt.Rows[j]["Date"].ToString() + "</td>");
                            context.Response.Write("<td style='text-align:center;width:5%;' class='righttopborder'>" + dt.Rows[j]["receipt_no"].ToString() + "</td>");
                            context.Response.Write("<td style='text-align:center;width:5%;' class='righttopborder'>" + dt.Rows[j]["Fee Type"].ToString() + "</td>");
                            context.Response.Write("<td style='text-align:center;width:5%;' class='righttopborder'>" + Month + "</td>");
                            context.Response.Write("<td style='text-align:center;width:5%;' class='righttopborder'>" + Month1 + "</td>");
                            context.Response.Write("<td style='text-align:right;width:10%;' class='righttopborder'> </td>");
                            context.Response.Write("<td style='text-align:right;width:10%;' class='righttopborder'> </td>");
                        }
                       

                        //for (int i = 0; i < ColumnNo; i++)
                        //{
                        //    context.Response.Write("<Td>");
                        //    context.Response.Write(row[i].ToString());
                        //    context.Response.Write("</Td>");
                        //}
                        context.Response.Write("</TR>");
                        //count++;
                    }
                }
                //context.Response.Write("</Table>");
                //context.Response.Write("</font>");

                //context.Response.Write("<BR><BR>");
                //context.Response.Write("<table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'>");
               // context.Response.Write("<TR><td colspan='5' align='center'>TOTAL</td></tr>");
                context.Response.Write("<TR>");
                context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='6'>TOTAL</Td>");
                context.Response.Write("<Td style='text-align:right;font-weight:bold;' colspan='1'>" + Alltotal + "</Td>");
                context.Response.Write("<Td style='text-align:right;font-weight:bold;' colspan='1'>" + Alldiscount + "</Td>");
                context.Response.Write("<Td style='text-align:right;font-weight:bold;' colspan='1'>" + AllReceived + "</Td>");
                context.Response.Write("<Td style='text-align:right;font-weight:bold;' colspan='1'>" + AllLate + "</Td>");
                context.Response.Write("<Td style='text-align:right;font-weight:bold;' colspan='1'>" + AllChequebounced + "</Td>");
                context.Response.Write("<Td style='text-align:right;font-weight:bold;' colspan='1'></Td>");
                context.Response.Write("<Td style='text-align:right;font-weight:bold;' colspan='1'></Td>");
                context.Response.Write("<Td style='text-align:right;font-weight:bold;' colspan='1'></Td>");
                context.Response.Write("<Td style='text-align:right;font-weight:bold;' colspan='1'></Td>");
                context.Response.Write("<Td style='text-align:right;font-weight:bold;' colspan='1'></Td>");
                context.Response.Write("<Td style='text-align:right;font-weight:bold;' colspan='1'></Td>");
                context.Response.Write("<Td style='text-align:right;font-weight:bold;' colspan='1'>" + AllPaid + "</Td>");
                context.Response.Write("<Td style='text-align:right;font-weight:bold;' colspan='1'>" + AllPending + "</Td>");
                
                
                context.Response.Write("</TR></table>");
                context.Response.Write("</font>");
                context.Response.Flush();
                context.Response.End();
            }
        }
        catch (Exception e)
        {

        }
    }
}
