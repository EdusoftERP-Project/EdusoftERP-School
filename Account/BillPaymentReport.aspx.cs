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
using System.IO;
using System.Text;

public partial class Accounts_BillPaymentReport : System.Web.UI.Page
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
    }



    #region Commented NK

    #region Method1

    //    [WebMethod]
    //    public static List<BusinessEntities> GetBillPaymentDetails(string detailsummary, string startdate, string enddate, int companyCode, int expenditureCode, string CompanyName, string Expenditurename, string status, string isChequeCash, string collegeSchool, string bankname, Int32 bankcode)
    //    {
    //        OperationClass operation = new OperationClass();
    //        List<BusinessEntities> ilist = new List<BusinessEntities>();
    //        string condition = ""; string condition1 = ""; string con = ""; string condition2 = ""; string mode = "", mode1 = "";
    //        string con1 = "";
    //        string condition4 = "";
    //        try
    //        {
    //            DateTime datestart = new DateTime();
    //            DateTime dateend = new DateTime();
    //            if (startdate != "" && enddate == "")
    //            {

    //                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
    //                startdate = datestart.ToString("MM/dd/yyyy");
    //                con = con + " and  DATEDIFF(d,convert(varchar,b.created_on,101),'" + startdate + "')=0";

    //            }
    //            if (startdate != "" && enddate != "")
    //            {

    //                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
    //                startdate = datestart.ToString("MM/dd/yyyy");


    //                dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
    //                enddate = dateend.ToString("MM/dd/yyyy");


    //                con = con + " and  (CASE WHEN p.Is_Cheque_Cash =3 THEN DATEDIFF(d,convert(varchar,p.Cheque_Date,101),'" + startdate + "') when p.Is_Cheque_Cash =4 then DATEDIFF(d,convert(varchar,p.Cash_Date,101),'" + startdate
    //                    + "') ELSE DATEDIFF(d,convert(varchar,p.Ecs_Date,101),'" + startdate + "') end)<=0  and (CASE WHEN p.Is_Cheque_Cash =3 THEN DATEDIFF(d,convert(varchar,p.Cheque_Date,101),'" + enddate + "') when p.Is_Cheque_Cash =4 then  DATEDIFF(d,convert(varchar,p.Cash_Date,101),'" + enddate + "')  ELSE DATEDIFF(d,convert(varchar,p.Ecs_Date,101),'" + enddate + "') end)>=0";
    //                con1 = con1 + " and  DATEDIFF(d,convert(varchar,b.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,b.created_on,101),'" + enddate + "')>=0";
    //            }

    //            if (CompanyName != "")
    //            {
    //                if (CompanyName.ToLower() != "yyy")
    //                {
    //                    condition = "(select CompanyExpense_code from tblCompanyExpenseMaster where CompanyExpense_code=" + companyCode + " )";
    //                }
    //                else
    //                {
    //                    condition = "(select CompanyExpense_code from tblCompanyExpenseMaster)";
    //                }
    //            }
    //            if (Expenditurename != "")
    //            {
    //                if (Expenditurename.ToLower() != "yyy")
    //                {
    //                    condition1 = "(select Expenditure_Code from tblExpendituremaster where Expenditure_Code=" + expenditureCode + ")";
    //                }
    //                else
    //                {
    //                    condition1 = "(select Expenditure_Code from tblExpendituremaster )";
    //                }
    //            }

    //            if (bankname != "")
    //            {
    //                if (bankname.ToLower() != "yyy")
    //                {
    //                    condition4 = string.Format(@" and bank_code={0}", bankcode);
    //                }
    //                else
    //                {
    //                    condition4 = "";
    //                }
    //            }
    //            if (status != "")
    //            {
    //                if (status.ToLower() != "yyy")
    //                {
    //                    int state = 0;
    //                    if (status == "P" || status == "p")
    //                        state = 1;
    //                    else
    //                        state = 0;

    //                    condition2 = "(select is_billPaid_Unpaid from tblBillEntry where is_billPaid_Unpaid=" + state + ")";
    //                }
    //                else
    //                {
    //                    condition2 = "(select is_billPaid_Unpaid from tblBillEntry)";
    //                }
    //            }
    //            if (isChequeCash != "")
    //            {
    //                if (isChequeCash != "2")
    //                {
    //                    mode = string.Format(@" and p.Is_Cheque_Cash={0}", isChequeCash);
    //                }
    //                else
    //                {
    //                    mode = "";
    //                }
    //            }
    //            else
    //            {
    //                mode = "";
    //            }

    //            if (collegeSchool != "")
    //            {
    //                if (collegeSchool != "0")
    //                {
    //                    mode1 = string.Format(@" for_college_school={0} and", collegeSchool);
    //                }
    //                else
    //                {
    //                    mode1 = "";
    //                }
    //            }
    //            else
    //            {
    //                mode1 = "";
    //            }

    //            string condition3;
    //            if (isChequeCash == "" || isChequeCash.ToUpper() == "YYY" || isChequeCash == "2")
    //            {

    //                condition3 = string.Format(@"union all 
    //select distinct b.Bill_Id,c.CompanyExpense_Name,b.Bill_Invoice_No 'Bill Invoice No' ,
    //b.Created_On,b.Particulars,b.AmountToPay,b.Is_BillPaid_UnPaid,a.Expenditure_Name,
    //c.companyexpense_Address,Cheque_Date=0
    //,Cash_Date=0,Ecs_Date=0,Bill_date=0,chequeno=0,bankname='',AccountNo='' from tblBillEntry b,tblCompanyExpenseMaster c,
    //tblExpenditureMaster a,tblpaymententry p
    //where {6}  c.CompanyExpense_code=b.Company_Expense_code  and
    //a.expenditure_code=b.expenditure_code 
    //and c.CompanyExpense_code in {0} and a.expenditure_code in {1} {3} 
    //and Is_BillPaid_UnPaid=0 and b.company_expense_code=c.companyexpense_code and b.bill_id!=p.bill_EntryNo and  
    //b.Bill_Invoice_No not in(select t.Bill_Invoice_No from tblpaymententry t where t.Bill_Invoice_No=b.Bill_Invoice_No ) {5}
    //and p.Created_On=(select max(t1.Created_On) from tblpaymententry t1 where t1.bill_EntryNo=p.bill_EntryNo) {7}
    //order by Bill_Id", condition, condition1, Convert.ToInt32(HttpContext.Current.Session["Year"]), con1, condition2, mode, mode1, condition4);

    //            }
    //            else
    //                condition3 = "";

    //            string sqlBillPayment = string.Format(@"select distinct b.Bill_Id,c.CompanyExpense_Name,
    //b.Bill_Invoice_No 'Bill Invoice No' ,p.Created_On,b.Particulars,b.AmountToPay,b.Is_BillPaid_UnPaid,a.Expenditure_Name,
    //c.companyexpense_Address, p.Cheque_Date,p.Cash_Date,p.Ecs_Date,Is_Cheque_Cash,p.chequeno,
    //bankname=(select bank_name from tblbankmaster b1 where isnull(p.bank_code,1)=b1.bank_id),
    //AccountNo=(select Account_No from tblbankmaster b1 
    //where isnull(p.bank_code,1)=b1.bank_id)
    //from tblBillEntry b,tblCompanyExpenseMaster c,tblExpenditureMaster a,tblpaymententry p where {7}   
    //c.CompanyExpense_code=b.Company_Expense_code and
    //a.expenditure_code=b.expenditure_code 
    //and b.is_billPaid_Unpaid in {4} and c.CompanyExpense_code in {0} 
    //and a.expenditure_code in  {1} {3} 
    //and b.company_expense_code=c.companyexpense_code and b.bill_id=p.bill_EntryNo 
    //and p.Created_On=(select max(t1.Created_On) from tblpaymententry t1 where t1.bill_EntryNo=p.bill_EntryNo) {5} {8}
    //{6} ",
    //condition, condition1, Convert.ToInt32(HttpContext.Current.Session["Year"]), con, condition2, mode, condition3, mode1, condition4, isChequeCash);



    //            DataTable dtpaymentReport1 = operation.GetTable4Command(sqlBillPayment);

    //            HttpContext.Current.Session["dt"] = dtpaymentReport1;



    //            DataView dv = dtpaymentReport1.DefaultView;
    //            dv.Sort = "bill_id asc";
    //            DataTable dtpaymentReport = dv.ToTable();

    //            DataSet ds = new DataSet();
    //            ds = new BillPayment();
    //            double amt = 0.0;
    //            int cunt = 0;

    //            if (dtpaymentReport.Rows.Count > 0)
    //            {
    //                HttpContext.Current.Session["dtPayment"] = dtpaymentReport;
    //                foreach (DataRow row in dtpaymentReport.Rows)
    //                {
    //                    BusinessEntities business = new BusinessEntities();
    //                    business.Bill_No = Convert.ToInt32(row["Bill_Id"]);
    //                    business.CompanyExpense_Name = Convert.ToString(row["CompanyExpense_Name"]);
    //                    business.Bill_Invoice_No = Convert.ToString(row["Bill Invoice No"]);
    //                    business.CompanyAddress = Convert.ToString(row["CompanyExpense_Address"]);
    //                    business.Particulars = Convert.ToString(row["Particulars"]);
    //                    business.AmountToPay = Convert.ToDouble(row["AmountToPay"]);
    //                    amt = amt + Convert.ToDouble(row["AmountToPay"]);
    //                    //business.Is_BillPaid_UnPaid = Convert.ToInt32(row["Is_BillPaid_UnPaid"]);
    //                    if (Convert.ToInt32(row["Is_BillPaid_UnPaid"]) == 0)
    //                        business.Is_BillPaid_UnPaid1 = "UnPaid";
    //                    else
    //                        business.Is_BillPaid_UnPaid1 = "Paid";


    //                    //if (Convert.ToInt32(row["Is_cheque_cash"]) == 3)
    //                    //    business.Email = "Cheque";
    //                    //else
    //                    //    business.Email = "Cash";
    //                    //if (Convert.ToInt32(row["Is_cheque_cash"]) == 3)
    //                    //    business.Rate = Convert.ToString(row["chequeno"]);
    //                    //else
    //                    //    business.Rate = "-";
    //                    //if (Convert.ToInt32(row["Is_cheque_cash"]) == 3)
    //                    //    business.Address = Convert.ToString(row["bankname"]);
    //                    //else
    //                    //    business.Address = "-";


    //                    if (Convert.ToInt32(row["Is_cheque_cash"]) == 3)
    //                        business.status1 = "Cheque";
    //                    else if (Convert.ToInt32(row["Is_cheque_cash"]) == 5)
    //                        business.status1 = "Ecs";
    //                    else
    //                        business.status1 = "Cash";
    //                    if (Convert.ToInt32(row["Is_cheque_cash"]) == 3)
    //                        business.result = Convert.ToString(row["chequeno"]);
    //                    else
    //                        business.result = "-";
    //                    if (Convert.ToInt32(row["Is_cheque_cash"]) == 3)
    //                        business.PERCENT = Convert.ToString(row["bankname"]);
    //                    else
    //                        business.PERCENT = "-";
    //                    if (Convert.ToInt32(row["Is_cheque_cash"]) == 3)
    //                        business.PNRStatus = Convert.ToString(row["AccountNo"]);
    //                    else
    //                        business.PNRStatus = "-";












    //                    // business
    //                    business.Expenditure_Type = Convert.ToString(row["Expenditure_Name"]);
    //                    DateTime dt123 = new DateTime();
    //                    if (Convert.ToInt32(row["Is_Cheque_Cash"]) == 3)
    //                    {
    //                        dt123 = Convert.ToDateTime(row["Cheque_Date"]);
    //                    }
    //                    else if (Convert.ToInt32(row["Is_Cheque_Cash"]) == 4)
    //                    {
    //                        dt123 = Convert.ToDateTime(row["Cash_Date"]);
    //                    }
    //                    else if (Convert.ToInt32(row["Is_Cheque_Cash"]) == 5)
    //                    {
    //                        dt123 = Convert.ToDateTime(row["Ecs_Date"]);
    //                    }
    //                    else
    //                    {
    //                        if (Convert.ToInt32(row["Is_BillPaid_UnPaid"]) == 0)
    //                        {
    //                            dt123 = Convert.ToDateTime(row["Created_On"]);
    //                        }
    //                        else
    //                        {
    //                        }
    //                    }


    //                    DateTime date1;
    //                    string dateTimeString123 = dt123.ToString("MM/dd/yyyy");
    //                    if (dateTimeString123 == "01/01/1900")
    //                    {
    //                        dateTimeString123 = Convert.ToString("-");
    //                        business.CreatedDate = Convert.ToString(dateTimeString123);
    //                    }
    //                    else
    //                    {
    //                        dateTimeString123 = dt123.ToString("MM/dd/yyyy");
    //                        if (dateTimeString123 != "null" && dateTimeString123 != "" && dateTimeString123 != "MM/dd/yyyy" && dateTimeString123 != null)
    //                        {
    //                            date1 = DateTime.ParseExact(dateTimeString123, "MM/dd/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
    //                            business.CreatedDate = Convert.ToString(date1.ToString("dd/MM/yyyy"));
    //                        }
    //                    }

    //                    ilist.Add(business);
    //                    try
    //                    {
    //                        //DataRow dr = ds.Tables["ProfessorLecDetails"].NewRow();
    //                        DataRow dr1 = ds.Tables["Bill_All"].NewRow();
    //                        dr1["Sr.No"] = cunt + 1;
    //                        dr1["Bill_Id"] = Convert.ToInt32(row["Bill_Id"]);
    //                        dr1["Billno"] = Convert.ToString(row["Bill Invoice No"]);
    //                        DateTime dt = new DateTime();
    //                        if (Convert.ToInt32(row["Is_Cheque_Cash"]) == 3)
    //                        {
    //                            dt = Convert.ToDateTime(row["Cheque_Date"]);
    //                        }
    //                        else if (Convert.ToInt32(row["Is_Cheque_Cash"]) == 4)
    //                        {
    //                            dt = Convert.ToDateTime(row["Cash_Date"]);
    //                        }
    //                        else if (Convert.ToInt32(row["Is_Cheque_Cash"]) == 5)
    //                        {
    //                            dt = Convert.ToDateTime(row["Ecs_Date"]);
    //                        }
    //                        else
    //                        {
    //                            if (Convert.ToInt32(row["Is_BillPaid_UnPaid"]) == 0)
    //                            {
    //                                dt = Convert.ToDateTime(row["Created_On"]);
    //                            }
    //                            else
    //                            {
    //                            }
    //                        }
    //                        DateTime date;
    //                        // DateTime dateOnly = date1.Date;
    //                        // dr1["Date"] = Convert.ToString(dt.ToString("d"));
    //                        string dateTimeString = dt.ToString("MM/dd/yyyy");
    //                        if (dateTimeString != "null" && dateTimeString != "" && dateTimeString != "MM/dd/yyyy" && dateTimeString != null)
    //                        {
    //                            date = DateTime.ParseExact(dateTimeString, "MM/dd/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
    //                            dr1["Date"] = Convert.ToString(date.ToString("dd/MM/yyyy"));
    //                        }
    //                        if (Convert.ToString(dr1["Date"]) == "01/01/1900")
    //                        {
    //                            dr1["Date"] = Convert.ToString("-");
    //                        }
    //                        else
    //                        {
    //                            dr1["Date"] = dr1["Date"];
    //                        }
    //                        // dr1["Date"] = DateTime.ParseExact(dateTimeString, "dd/MM/yyyy", null).ToString("MM/dd/yyyy");
    //                        dr1["Particular"] = Convert.ToString(row["Particulars"]);
    //                        dr1["Amount"] = Convert.ToString(row["AmountToPay"]);
    //                        if (Convert.ToInt32(row["Is_BillPaid_UnPaid"]) == 0)
    //                            dr1["Status"] = "UnPaid";
    //                        else
    //                            dr1["Status"] = "Paid";
    //                        //Convert.ToInt32(row["Is_BillPaid_UnPaid"]);
    //                        dr1["Exp_type"] = Convert.ToString(row["Expenditure_Name"]);
    //                        // dr1["Total"] =
    //                        dr1["Address"] = Convert.ToString(row["CompanyExpense_Address"]);
    //                        dr1["Company_Name"] = Convert.ToString(row["CompanyExpense_Name"]);
    //                        dr1["Mode of Payment"] = Convert.ToInt32(row["Is_cheque_cash"]) == 3 ? "Cheque" : "Cash";
    //                        dr1["chequeno"] = Convert.ToInt32(row["Is_cheque_cash"]) == 3 ? Convert.ToString(row["chequeno"]) : "";
    //                        dr1["bankname"] = Convert.ToInt32(row["Is_cheque_cash"]) == 3 ? Convert.ToString(row["bankname"]) : "";

    //                        ds.Tables["Bill_All"].Rows.Add(dr1);
    //                        //cunt++

    //                        //dr["StartTime"] = Convert.ToString(row["StartTime"]);
    //                        //dr["EndTime"] = Convert.ToString(row["EndTime"]);

    //                        //ds.Tables["ProfessorLecDetails"].Rows.Add(dr);
    //                        cunt++;
    //                    }
    //                    catch (Exception ex)
    //                    { }

    //                }
    //                DataRow dr2 = ds.Tables["Total_Amount"].NewRow();
    //                dr2["Total"] = Convert.ToString(amt);
    //                ds.Tables["Total_Amount"].Rows.Add(dr2);

    //            }

    //            HttpContext.Current.Session["BillPaymnetReport_All"] = ds;
    //            HttpContext.Current.Session["isChequeCash"] = isChequeCash;

    //        }
    //        catch (Exception ex)
    //        {
    //        }
    //        return ilist;
    //    }

    #endregion Method1

    #region Method2

    //    [WebMethod]
    //    public static List<BusinessEntities> GetBillPaymentDetailsExpenditure(string detailsummary, string startdate, string enddate, int companyCode, int expenditureCode, string CompanyName, string Expenditurename, string status, string isChequeCash, string collegeSchool, string bankname, Int32 bankcode)
    //    {
    //        OperationClass operation = new OperationClass();
    //        List<BusinessEntities> ilist = new List<BusinessEntities>();
    //        string condition = ""; string condition1 = ""; string con = ""; string condition2 = ""; string mode = "", mode1 = "";
    //        string con1 = "";
    //        string condition4 = "";
    //        try
    //        {
    //            DateTime datestart = new DateTime();
    //            DateTime dateend = new DateTime();

    //            #region Condition
    //            if (startdate != "" && enddate == "")
    //            {

    //                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
    //                startdate = datestart.ToString("MM/dd/yyyy");
    //                con = con + " and  DATEDIFF(d,convert(varchar,b.created_on,101),'" + startdate + "')=0";

    //            }
    //            if (startdate != "" && enddate != "")
    //            {

    //                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
    //                startdate = datestart.ToString("MM/dd/yyyy");


    //                dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
    //                enddate = dateend.ToString("MM/dd/yyyy");


    //                con = con + " and  (CASE WHEN p.Is_Cheque_Cash =3 THEN DATEDIFF(d,convert(varchar,p.Cheque_Date,101),'" + startdate + "') when p.Is_Cheque_Cash =4 then DATEDIFF(d,convert(varchar,p.Cash_Date,101),'" + startdate
    //                    + "') ELSE DATEDIFF(d,convert(varchar,p.Ecs_Date,101),'" + startdate + "') end)<=0  and (CASE WHEN p.Is_Cheque_Cash =3 THEN DATEDIFF(d,convert(varchar,p.Cheque_Date,101),'" + enddate + "') when p.Is_Cheque_Cash =4 then  DATEDIFF(d,convert(varchar,p.Cash_Date,101),'" + enddate + "')  ELSE DATEDIFF(d,convert(varchar,p.Ecs_Date,101),'" + enddate + "') end)>=0";
    //                con1 = con1 + " and  DATEDIFF(d,convert(varchar,b.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,b.created_on,101),'" + enddate + "')>=0";
    //            }

    //            if (CompanyName != "")
    //            {
    //                if (CompanyName.ToLower() != "yyy")
    //                {
    //                    condition = "(select CompanyExpense_code from tblCompanyExpenseMaster where CompanyExpense_code=" + companyCode + " )";
    //                }
    //                else
    //                {
    //                    condition = "(select CompanyExpense_code from tblCompanyExpenseMaster)";
    //                }
    //            }
    //            if (Expenditurename != "")
    //            {
    //                if (Expenditurename.ToLower() != "yyy")
    //                {
    //                    condition1 = "(select Expenditure_Code from tblExpendituremaster where Expenditure_Code=" + expenditureCode + ")";
    //                }
    //                else
    //                {
    //                    condition1 = "(select Expenditure_Code from tblExpendituremaster )";
    //                }
    //            }

    //            if (bankname != "")
    //            {
    //                if (bankname.ToLower() != "yyy")
    //                {
    //                    condition4 = string.Format(@" and bank_code={0}", bankcode);
    //                }
    //                else
    //                {
    //                    condition4 = "";
    //                }
    //            }
    //            if (status != "")
    //            {
    //                if (status.ToLower() != "yyy")
    //                {
    //                    int state = 0;
    //                    if (status == "P" || status == "p")
    //                        state = 1;
    //                    else
    //                        state = 0;

    //                    condition2 = "(select is_billPaid_Unpaid from tblBillEntry where is_billPaid_Unpaid=" + state + ")";
    //                }
    //                else
    //                {
    //                    condition2 = "(select is_billPaid_Unpaid from tblBillEntry)";
    //                }
    //            }
    //            if (isChequeCash != "")
    //            {
    //                if (isChequeCash != "2")
    //                {
    //                    mode = string.Format(@" and p.Is_Cheque_Cash={0}", isChequeCash);
    //                }
    //                else
    //                {
    //                    mode = "";
    //                }
    //            }
    //            else
    //            {
    //                mode = "";
    //            }

    //            if (collegeSchool != "")
    //            {
    //                if (collegeSchool != "0")
    //                {
    //                    mode1 = string.Format(@" for_college_school={0} and", collegeSchool);
    //                }
    //                else
    //                {
    //                    mode1 = "";
    //                }
    //            }
    //            else
    //            {
    //                mode1 = "";
    //            }
    //            #endregion

    //            string condition3 = "";
    //            if (isChequeCash == "" || isChequeCash.ToUpper() == "YYY" || isChequeCash == "2")
    //            {

    //                condition3 = string.Format(@"union all 
    //select distinct CONVERT(int,b.Expenditure_Code) Expenditure_Code,upper(a.Expenditure_Name) Expenditure_Name,
    //Cheque_Amount=0,Cash_Amount=0,Ecs_Amount=0,AmountToPay=0,
    //balance_amount=(select SUM(AmountToPay) from tblBillEntry b1 where b1.expenditure_code=b.expenditure_code
    //and Is_BillPaid_UnPaid=0),
    //b.Is_BillPaid_UnPaid
    //from tblBillEntry b,tblCompanyExpenseMaster c,tblExpenditureMaster a,tblpaymententry p
    //where {6}  c.CompanyExpense_code=b.Company_Expense_code  and
    //a.expenditure_code=b.expenditure_code 
    //and c.CompanyExpense_code in {0} and a.expenditure_code in {1} {3} 
    //and Is_BillPaid_UnPaid=0 and b.company_expense_code=c.companyexpense_code and b.bill_id!=p.bill_EntryNo and  
    //b.Bill_Invoice_No not in(select t.Bill_Invoice_No from tblpaymententry t where t.Bill_Invoice_No=b.Bill_Invoice_No ) {5}
    //and p.Created_On=(select max(t1.Created_On) from tblpaymententry t1 where t1.bill_EntryNo=p.bill_EntryNo) {7}
    //group by a.Expenditure_Name,Is_BillPaid_UnPaid,b.Expenditure_Code
    //order by Expenditure_Name", condition, condition1, Convert.ToInt32(HttpContext.Current.Session["Year"]), con1, condition2, mode, mode1, condition4);

    //            }
    //            else
    //            {
    //                condition3 = "";
    //            }


    //            string sqlBillPayment = string.Format(@"select distinct CONVERT(int,b.Expenditure_Code) Expenditure_Code,upper(a.Expenditure_Name) 
    //Expenditure_Name,
    //sum(p.Cheque_Amount) Cheque_Amount,SUM(p.Cash_Amount) Cash_Amount,SUM(p.Ecs_Amount) Ecs_Amount,
    //AmountToPay =(select SUM(AmountToPay) from tblBillEntry b1 where b1.Expenditure_Code=b.Expenditure_Code),
    //balance_amount,
    //b.Is_BillPaid_UnPaid
    //from tblBillEntry b,tblCompanyExpenseMaster c,tblExpenditureMaster a,tblpaymententry p
    //where {7}   
    //c.CompanyExpense_code=b.Company_Expense_code and
    //a.expenditure_code=b.expenditure_code 
    //and b.is_billPaid_Unpaid in {4} and c.CompanyExpense_code in {0} 
    //and a.expenditure_code in  {1} {3} 
    //and b.company_expense_code=c.companyexpense_code and b.bill_id=p.bill_EntryNo {5} {8}
    //group by a.Expenditure_Name,Is_BillPaid_UnPaid,b.Expenditure_Code,balance_amount
    //{6} ",
    //condition, condition1, Convert.ToInt32(HttpContext.Current.Session["Year"]), con, condition2, mode, condition3, mode1, condition4, isChequeCash);

    //            DataTable dtpaymentReport1 = operation.GetTable4Command(sqlBillPayment);
    //            HttpContext.Current.Session["dt"] = dtpaymentReport1;
    //            DataView dv = dtpaymentReport1.DefaultView;
    //            dv.Sort = "Expenditure_Name asc";
    //            DataTable dtpaymentReport = dv.ToTable();


    //            DataSet ds = new DataSet();
    //            ds = new BillPayment();
    //            double amt = 0.0;
    //            decimal amt1 = 0m;
    //            decimal amt2 = 0m;
    //            decimal cheque = 0m;
    //            decimal cash = 0m;
    //            decimal ecs = 0m;
    //            decimal bal = 0m;

    //            int cunt = 0;

    //            // 
    //            DataTable dtmain = new DataTable();
    //            if (dtpaymentReport1.Rows.Count > 0)
    //            {
    //                dtmain.Columns.AddRange(
    //                new DataColumn[] 
    //               {
    //                    new DataColumn("Expenditure_Code"),
    //                    new DataColumn("Expenditure_Name"),
    //                    new DataColumn("Cheque_Amount"),
    //                    new DataColumn("Cash_Amount"),
    //                    new DataColumn("Ecs_Amount"),
    //                    new DataColumn("AmountToPay"),
    //                    new DataColumn("balance_amount"),
    //                    new DataColumn("Is_BillPaid_UnPaid")
    //                });
    //            }

    //            DataView dv1 = new DataView(dtpaymentReport1);
    //            DataTable dt = dv1.ToTable(true, "Expenditure_Code");

    //            foreach (DataRow rows in dt.Rows)
    //            {
    //                DataView dvstudentwise = new DataView(dtpaymentReport1, "Expenditure_Code=" + Convert.ToString(rows["Expenditure_Code"]) + "", "Is_BillPaid_UnPaid", DataViewRowState.OriginalRows);
    //                DataRow row = dtmain.NewRow();
    //                decimal cheque1 = 0, cash1 = 0, ecs1 = 0, amount1 = 0, bal1 = 0;
    //                foreach (DataRow rr in dvstudentwise.ToTable().Rows)
    //                {
    //                    row[0] = rr["Expenditure_Code"];
    //                    row[1] = rr["Expenditure_Name"];
    //                    row[2] = rr["Cheque_Amount"];
    //                    row[3] = rr["Cash_Amount"];
    //                    row[4] = rr["Ecs_Amount"];
    //                    row[5] = rr["AmountToPay"];
    //                    row[6] = rr["balance_amount"];
    //                    //if (Convert.ToInt32(rr["Is_BillPaid_UnPaid"]) == 1)
    //                    //{
    //                    //    row[2] = rr["Cheque_Amount"];
    //                    //    row[3] = rr["Cash_Amount"];
    //                    //    row[4] = rr["Ecs_Amount"];
    //                    //    row[5] = rr["AmountToPay"];
    //                    //}
    //                    //else
    //                    //{
    //                    //    row[6] = rr["balance_amount"];
    //                    //}
    //                    cheque1 += Convert.ToDecimal(rr["Cheque_Amount"] == DBNull.Value ? "0" : rr["Cheque_Amount"]);
    //                    row[2] = cheque1;
    //                    cash1 += Convert.ToDecimal(rr["Cash_Amount"] == DBNull.Value ? "0" : rr["Cash_Amount"]);
    //                    row[3] = cash1;
    //                    ecs1 += Convert.ToDecimal(rr["Ecs_Amount"] == DBNull.Value ? "0" : rr["Ecs_Amount"]);
    //                    row[4] = ecs1;
    //                    amount1 += Convert.ToDecimal(rr["AmountToPay"] == DBNull.Value ? "0" : rr["AmountToPay"]);
    //                    row[5] = amount1;
    //                    bal1 += Convert.ToDecimal(rr["balance_amount"] == DBNull.Value ? "0" : rr["balance_amount"]);
    //                    row[6] = bal1;
    //                    row[7] = rr["Is_BillPaid_UnPaid"];
    //                }

    //                dtmain.Rows.Add(row);
    //            }

    //            //

    //            #region old
    //            //if (dtpaymentReport.Rows.Count > 0)
    //            //{
    //            //    HttpContext.Current.Session["dtPayment"] = dtpaymentReport;
    //            //    foreach (DataRow row in dtpaymentReport.Rows)
    //            //    {
    //            //        BusinessEntities business = new BusinessEntities();

    //            //        //business.Bill_No = Convert.ToInt32(row["Bill_Id"]);
    //            //        //business.CompanyExpense_Name = Convert.ToString(row["CompanyExpense_Name"]);
    //            //        //business.Bill_Invoice_No = Convert.ToString(row["Bill Invoice No"]);
    //            //        //business.CompanyAddress = Convert.ToString(row["CompanyExpense_Address"]);
    //            //        //business.Particulars = Convert.ToString(row["Particulars"]);


    //            //            business.AdmissionFee = Convert.ToDecimal(row["Cheque_Amount"]);
    //            //            cheque = business.AdmissionFee;

    //            //            business.PreviousTotalPaidFee = Convert.ToDecimal(row["Cash_Amount"]);
    //            //            cash = business.PreviousTotalPaidFee;


    //            //        amt1 = cheque + cash;
    //            //        business.AmountToPay = Convert.ToDouble(amt1);
    //            //        amt2 += amt1;
    //            //        business.Is_BillPaid_UnPaid = Convert.ToInt32(row["Is_BillPaid_UnPaid"]);

    //            //        if (Convert.ToInt32(row["Is_BillPaid_UnPaid"]) == 0)
    //            //            business.Is_BillPaid_UnPaid1 = "UnPaid";
    //            //        else
    //            //            business.Is_BillPaid_UnPaid1 = "Paid";
    //            //        business.Expenditure_Type = Convert.ToString(row["Expenditure_Name"]);
    //            //        ilist.Add(business);

    //            //        #region Download
    //            //        try
    //            //        {
    //            //            DataRow dr1 = ds.Tables["Bill_All"].NewRow();
    //            //            dr1["Sr.No"] = cunt + 1;
    //            //            dr1["Exp_type"] = Convert.ToString(row["Expenditure_Name"]);
    //            //            dr1["Amount"] = Convert.ToString(row["Cheque_Amount"]);
    //            //            dr1["Bill_EntryNo"] = Convert.ToString(row["Cash_Amount"]);
    //            //            dr1["Status"] = Convert.ToString(amt1);
    //            //            dr1["chequeno"] = Convert.ToString(amt2);
    //            //            ds.Tables["Bill_All"].Rows.Add(dr1);
    //            //            cunt++;
    //            //        }
    //            //        catch (Exception ex)
    //            //        { }
    //            //        #endregion

    //            //    }

    //            //    //DataRow dr3 = ds.Tables["Total_Amount"].NewRow();
    //            //    //dr3["Total"] = Convert.ToString(amt1);
    //            //    //ds.Tables["Total_Amount"].Rows.Add(dr3);

    //            //}
    //            #endregion

    //            #region New
    //            if (dtmain.Rows.Count > 0)
    //            {
    //                HttpContext.Current.Session["dtPayment"] = dtmain;
    //                foreach (DataRow row in dtmain.Rows)
    //                {
    //                    BusinessEntities business = new BusinessEntities();

    //                    business.AdmissionFee = Convert.ToDecimal(row["Cheque_Amount"] == DBNull.Value ? "0" : row["Cheque_Amount"]);
    //                    cheque = business.AdmissionFee;

    //                    business.PreviousTotalPaidFee = Convert.ToDecimal(row["Cash_Amount"] == DBNull.Value ? "0" : row["Cash_Amount"]);
    //                    cash = business.PreviousTotalPaidFee;

    //                    business.TutionFee = Convert.ToDecimal(row["Ecs_Amount"] == DBNull.Value ? "0" : row["Ecs_Amount"]);
    //                    ecs = business.TutionFee;

    //                    if (Convert.ToString(row["balance_amount"]) == "")
    //                    {
    //                        decimal bal1 = 0m;
    //                        business.totalbounce = bal1;
    //                    }
    //                    else
    //                    {
    //                        business.totalbounce = Convert.ToDecimal(row["balance_amount"] == DBNull.Value ? "0" : row["balance_amount"]);
    //                    }
    //                    bal = business.totalbounce;

    //                    amt1 = cheque + cash + ecs + bal;
    //                    business.AmountToPay = Convert.ToDouble(amt1);
    //                    amt2 += amt1;

    //                    business.Bill_Invoice_No = Convert.ToString(row["balance_amount"]) == "" ? "0" : Convert.ToString(row["balance_amount"]);
    //                    business.Is_BillPaid_UnPaid = Convert.ToInt32(row["Is_BillPaid_UnPaid"]);

    //                    if (Convert.ToInt32(row["Is_BillPaid_UnPaid"]) == 0)
    //                        business.Is_BillPaid_UnPaid1 = "UnPaid";
    //                    else
    //                        business.Is_BillPaid_UnPaid1 = "Paid";
    //                    business.Expenditure_Type = Convert.ToString(row["Expenditure_Name"]);
    //                    ilist.Add(business);

    //                    #region Download
    //                    try
    //                    {
    //                        DataRow dr1 = ds.Tables["Bill_All"].NewRow();
    //                        dr1["Sr.No"] = cunt + 1;
    //                        dr1["Exp_type"] = Convert.ToString(row["Expenditure_Name"]);
    //                        dr1["Amount"] = Convert.ToString(row["Cheque_Amount"]);
    //                        dr1["Bill_EntryNo"] = Convert.ToString(row["Cash_Amount"]);
    //                        dr1["Billno"] = Convert.ToString(row["Ecs_Amount"]);
    //                        dr1["Bill_Id"] = Convert.ToString(row["balance_Amount"]);
    //                        dr1["Status"] = Convert.ToString(amt1);
    //                        dr1["chequeno"] = Convert.ToString(amt2);
    //                        ds.Tables["Bill_All"].Rows.Add(dr1);
    //                        cunt++;
    //                    }
    //                    catch (Exception ex)
    //                    { }
    //                    #endregion

    //                }
    //            }
    //            #endregion


    //            HttpContext.Current.Session["BillPaymnetReport_All"] = ds;
    //            HttpContext.Current.Session["isChequeCash"] = isChequeCash;

    //        }
    //        catch (Exception ex)
    //        {
    //        }
    //        return ilist;
    //    }

    #endregion Method2


    #endregion Commented NK

    #region Code NK

    //    [WebMethod]
    //    public static List<BusinessEntities> GetBillPaymentDetails(string detailsummary, string startdate, string enddate, int companyCode, int expenditureCode, string CompanyName, string Expenditurename, string status, string isChequeCash, string collegeSchool, string bankname, Int32 bankcode)
    //    {
    //        OperationClass operation = new OperationClass();
    //        List<BusinessEntities> ilist = new List<BusinessEntities>();
    //        string condition = ""; string condition1 = ""; string con = ""; string condition2 = ""; string mode = "", mode1 = "";
    //        string con1 = "";
    //        string condition4 = "";
    //        try
    //        {
    //            DateTime datestart = new DateTime();
    //            DateTime dateend = new DateTime();
    //            if (startdate != "" && enddate == "")
    //            {

    //                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
    //                startdate = datestart.ToString("MM/dd/yyyy");
    //                con = con + " and  DATEDIFF(d,convert(varchar,b.created_on,101),'" + startdate + "')=0";

    //            }
    //            if (startdate != "" && enddate != "")
    //            {

    //                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
    //                startdate = datestart.ToString("MM/dd/yyyy");


    //                dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
    //                enddate = dateend.ToString("MM/dd/yyyy");


    //                con = con + " and  (CASE WHEN p.Is_Cheque_Cash =3 THEN DATEDIFF(d,convert(varchar,p.Cheque_Date,101),'" + startdate + "') when p.Is_Cheque_Cash =4 then DATEDIFF(d,convert(varchar,p.Cash_Date,101),'" + startdate
    //                    + "') ELSE DATEDIFF(d,convert(varchar,p.Ecs_Date,101),'" + startdate + "') end)<=0  and (CASE WHEN p.Is_Cheque_Cash =3 THEN DATEDIFF(d,convert(varchar,p.Cheque_Date,101),'" + enddate + "') when p.Is_Cheque_Cash =4 then  DATEDIFF(d,convert(varchar,p.Cash_Date,101),'" + enddate + "')  ELSE DATEDIFF(d,convert(varchar,p.Ecs_Date,101),'" + enddate + "') end)>=0";
    //                con1 = con1 + " and  DATEDIFF(d,convert(varchar,b.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,b.created_on,101),'" + enddate + "')>=0";

    //            }

    //            if (CompanyName != "")
    //            {
    //                //if (CompanyName.ToLower() != "yyy")
    //                //{
    //                //    condition = "(select CompanyExpense_code from tblCompanyExpenseMaster where CompanyExpense_code=" + companyCode + " )";
    //                //}
    //                //else
    //                //{
    //                //    condition = "(select CompanyExpense_code from tblCompanyExpenseMaster)";
    //                //}

    //                if (CompanyName.ToLower() != "yyy")
    //                {
    //                    condition = string.Format(@"(select distinct CompanyExpense_code from tblpaymententry p where CompanyExpense_code=" + companyCode + " {0})", con);
    //                }
    //                else
    //                {
    //                    condition = string.Format(@"(select distinct CompanyExpense_code from tblpaymententry p where CompanyExpense_code is not null {0})", con);
    //                }
    //            }
    //            if (Expenditurename != "")
    //            {
    //                //if (Expenditurename.ToLower() != "yyy")
    //                //{
    //                //    condition1 = "(select Expenditure_Code from tblExpendituremaster where Expenditure_Code=" + expenditureCode + ")";
    //                //}
    //                //else
    //                //{
    //                //    condition1 = "(select Expenditure_Code from tblExpendituremaster )";
    //                //}

    //                if (Expenditurename.ToLower() != "yyy")
    //                {
    //                    condition1 = string.Format(@"(select distinct Expenditure_Code from tblBillEntry where Expenditure_Code=" + expenditureCode + " and Bill_Invoice_NO IN (select distinct Bill_Invoice_NO from tblpaymententry p where CompanyExpense_code is not null {0}) )", con);
    //                }
    //                else
    //                {
    //                    condition1 = string.Format(@"(select distinct Expenditure_Code from tblBillEntry where Bill_Invoice_NO IN (select distinct Bill_Invoice_NO from tblpaymententry p where CompanyExpense_code is not null {0}) )", con);
    //                }
    //            }

    //            if (bankname != "")
    //            {
    //                if (bankname.ToLower() != "yyy")
    //                {
    //                    condition4 = string.Format(@" and bank_code={0}", bankcode);
    //                }
    //                else
    //                {
    //                    condition4 = "";
    //                }
    //            }
    //            if (status != "")
    //            {
    //                if (status.ToLower() != "yyy")
    //                {
    //                    int state = 0;
    //                    if (status == "P" || status == "p")
    //                        state = 1;
    //                    else
    //                        state = 0;

    //                    condition2 = "(select is_billPaid_Unpaid from tblBillEntry where is_billPaid_Unpaid=" + state + ")";
    //                }
    //                else
    //                {
    //                    condition2 = "(select is_billPaid_Unpaid from tblBillEntry)";
    //                }
    //            }
    //            if (isChequeCash != "")
    //            {
    //                if (isChequeCash != "2")
    //                {
    //                    mode = string.Format(@" and p.Is_Cheque_Cash={0}", isChequeCash);
    //                }
    //                else
    //                {
    //                    mode = "";
    //                }
    //            }
    //            else
    //            {
    //                mode = "";
    //            }

    //            if (collegeSchool != "")
    //            {
    //                if (collegeSchool != "0")
    //                {
    //                    mode1 = string.Format(@" for_college_school={0} and", collegeSchool);
    //                }
    //                else
    //                {
    //                    mode1 = "";
    //                }
    //            }
    //            else
    //            {
    //                mode1 = "";
    //            }

    //            string condition3;
    //            if (isChequeCash == "" || isChequeCash.ToUpper() == "YYY" || isChequeCash == "2")
    //            {

    ////                condition3 = string.Format(@"union all 
    ////select distinct b.Bill_Id,c.CompanyExpense_Name,b.Bill_Invoice_No 'Bill Invoice No' ,
    ////b.Created_On,b.Particulars,b.AmountToPay,b.Is_BillPaid_UnPaid,a.Expenditure_Name,
    ////c.companyexpense_Address,Cheque_Date=0
    ////,Cash_Date=0,Ecs_Date=0,Bill_date=0,chequeno=0,bankname='',AccountNo='' from tblBillEntry b,tblCompanyExpenseMaster c,
    ////tblExpenditureMaster a,tblpaymententry p
    ////where {6}  c.CompanyExpense_code=b.Company_Expense_code  and
    ////a.expenditure_code=b.expenditure_code 
    ////and c.CompanyExpense_code in {0} and a.expenditure_code in {1} {3} 
    ////and Is_BillPaid_UnPaid=0 and b.company_expense_code=c.companyexpense_code and b.bill_id!=p.bill_EntryNo
    ////and b.Bill_Invoice_No not in(select t.Bill_Invoice_No from tblpaymententry t where t.Bill_Invoice_No=b.Bill_Invoice_No and b.bill_id!=p.bill_EntryNo) 
    ////{5}
    ////and p.Created_On=(select max(t1.Created_On) from tblpaymententry t1 where t1.bill_EntryNo=p.bill_EntryNo) {7}
    ////order by Bill_Id", condition, condition1, Convert.ToInt32(HttpContext.Current.Session["Year"]), con1, condition2, mode, mode1, condition4);


    //                /*Condition Tore move Duplicates 
    //                 * and b.Bill_Invoice_No not in(select t.Bill_Invoice_No from tblpaymententry t where t.Bill_Invoice_No=b.Bill_Invoice_No and b.bill_id!=p.bill_EntryNo) 
    //                */


    //                condition3 = string.Format(@"union all 
    //select distinct b.Bill_Id,c.CompanyExpense_Name,b.Bill_Invoice_No 'Bill Invoice No' ,
    //b.Created_On,b.Particulars,b.AmountToPay,b.Is_BillPaid_UnPaid,a.Expenditure_Name,
    //c.companyexpense_Address,Cheque_Date=0
    //,Cash_Date=0,Ecs_Date=0,Bill_date=0,chequeno=0,bankname='',AccountNo='' from tblBillEntry b,tblCompanyExpenseMaster c,
    //tblExpenditureMaster a,tblpaymententry p
    //where {6}  c.CompanyExpense_code=b.Company_Expense_code  and
    //a.expenditure_code=b.expenditure_code 
    //and c.CompanyExpense_code in {0} and a.expenditure_code in {1} {3} 
    //and Is_BillPaid_UnPaid=0 and b.company_expense_code=c.companyexpense_code and b.bill_id!=p.bill_EntryNo
    //and b.Bill_Invoice_No not in(select t.Bill_Invoice_No from tblpaymententry t where t.Bill_Invoice_No=b.Bill_Invoice_No and b.bill_id!=p.bill_EntryNo) 
    //{5}
    //and p.Created_On=(select max(t1.Created_On) from tblpaymententry t1 where t1.bill_EntryNo=p.bill_EntryNo) {7} {3}
    //order by Bill_Id", condition, condition1, Convert.ToInt32(HttpContext.Current.Session["Year"]), con1, condition2, mode, mode1, condition4);

    //            }
    //            else
    //                condition3 = "";



    //            string sqlBillPayment = string.Format(@"select distinct b.Bill_Id,c.CompanyExpense_Name,
    //b.Bill_Invoice_No 'Bill Invoice No' ,p.Created_On,b.Particulars,b.AmountToPay,b.Is_BillPaid_UnPaid,a.Expenditure_Name,
    //c.companyexpense_Address, p.Cheque_Date,p.Cash_Date,p.Ecs_Date,Is_Cheque_Cash,p.chequeno,
    //bankname=(select bank_name from tblbankmaster b1 where isnull(p.bank_code,1)=b1.bank_id),
    //AccountNo=(select Account_No from tblbankmaster b1 
    //where isnull(p.bank_code,1)=b1.bank_id)
    //from tblBillEntry b,tblCompanyExpenseMaster c,tblExpenditureMaster a,tblpaymententry p where {7}   
    //c.CompanyExpense_code=b.Company_Expense_code and
    //a.expenditure_code=b.expenditure_code 
    //and b.is_billPaid_Unpaid in {4} and c.CompanyExpense_code in {0} 
    //and a.expenditure_code in  {1} {3} 
    //and b.company_expense_code=c.companyexpense_code and b.bill_id=p.bill_EntryNo 
    //and p.Created_On=(select max(t1.Created_On) from tblpaymententry t1 where t1.bill_EntryNo=p.bill_EntryNo) {5} {8} {10}
    //{6} ",
    //condition, condition1, Convert.ToInt32(HttpContext.Current.Session["Year"]), con, condition2, mode, condition3, mode1, condition4, isChequeCash, con1);




    //            DataTable dtpaymentReport1 = operation.GetTable4Command(sqlBillPayment);

    //            HttpContext.Current.Session["dt"] = dtpaymentReport1;



    //            DataView dv = dtpaymentReport1.DefaultView;
    //            dv.Sort = "bill_id asc";
    //            DataTable dtpaymentReport = dv.ToTable();

    //            DataSet ds = new DataSet();
    //            ds = new BillPayment();
    //            double amt = 0.0;
    //            int cunt = 0;

    //            if (dtpaymentReport.Rows.Count > 0)
    //            {
    //                HttpContext.Current.Session["dtPayment"] = dtpaymentReport;
    //                foreach (DataRow row in dtpaymentReport.Rows)
    //                {
    //                    BusinessEntities business = new BusinessEntities();
    //                    business.Bill_No = Convert.ToInt32(row["Bill_Id"]);
    //                    business.CompanyExpense_Name = Convert.ToString(row["CompanyExpense_Name"]);
    //                    business.Bill_Invoice_No = Convert.ToString(row["Bill Invoice No"]);
    //                    business.CompanyAddress = Convert.ToString(row["CompanyExpense_Address"]);
    //                    business.Particulars = Convert.ToString(row["Particulars"]);
    //                    business.AmountToPay = Convert.ToDouble(row["AmountToPay"]);
    //                    amt = amt + Convert.ToDouble(row["AmountToPay"]);
    //                    //business.Is_BillPaid_UnPaid = Convert.ToInt32(row["Is_BillPaid_UnPaid"]);
    //                    if (Convert.ToInt32(row["Is_BillPaid_UnPaid"]) == 0)
    //                        business.Is_BillPaid_UnPaid1 = "UnPaid";
    //                    else
    //                        business.Is_BillPaid_UnPaid1 = "Paid";

    //                    if (Convert.ToInt32(row["Is_cheque_cash"]) == 3)
    //                        business.status1 = "Cheque";
    //                    else if (Convert.ToInt32(row["Is_cheque_cash"]) == 5)
    //                        business.status1 = "Ecs";
    //                    else
    //                        business.status1 = "Cash";
    //                    if (Convert.ToInt32(row["Is_cheque_cash"]) == 3)
    //                        business.result = Convert.ToString(row["chequeno"]);
    //                    else
    //                        business.result = "-";
    //                    if (Convert.ToInt32(row["Is_cheque_cash"]) == 3)
    //                        business.PERCENT = Convert.ToString(row["bankname"]);
    //                    else
    //                        business.PERCENT = "-";
    //                    if (Convert.ToInt32(row["Is_cheque_cash"]) == 3)
    //                        business.PNRStatus = Convert.ToString(row["AccountNo"]);
    //                    else
    //                        business.PNRStatus = "-";



    //                    // business
    //                    business.Expenditure_Type = Convert.ToString(row["Expenditure_Name"]);
    //                    DateTime dt123 = new DateTime();
    //                    if (Convert.ToInt32(row["Is_Cheque_Cash"]) == 3)
    //                    {
    //                        dt123 = Convert.ToDateTime(row["Cheque_Date"]);
    //                    }
    //                    else if (Convert.ToInt32(row["Is_Cheque_Cash"]) == 4)
    //                    {
    //                        dt123 = Convert.ToDateTime(row["Cash_Date"]);
    //                    }
    //                    else if (Convert.ToInt32(row["Is_Cheque_Cash"]) == 5)
    //                    {
    //                        dt123 = Convert.ToDateTime(row["Ecs_Date"]);
    //                    }
    //                    else
    //                    {
    //                        if (Convert.ToInt32(row["Is_BillPaid_UnPaid"]) == 0)
    //                        {
    //                            dt123 = Convert.ToDateTime(row["Created_On"]);
    //                        }
    //                        else
    //                        {
    //                        }
    //                    }


    //                    DateTime date1;
    //                    string dateTimeString123 = dt123.ToString("MM/dd/yyyy");
    //                    if (dateTimeString123 == "01/01/1900")
    //                    {
    //                        dateTimeString123 = Convert.ToString("-");
    //                        business.CreatedDate = Convert.ToString(dateTimeString123);
    //                    }
    //                    else
    //                    {
    //                        dateTimeString123 = dt123.ToString("MM/dd/yyyy");
    //                        if (dateTimeString123 != "null" && dateTimeString123 != "" && dateTimeString123 != "MM/dd/yyyy" && dateTimeString123 != null)
    //                        {
    //                            date1 = DateTime.ParseExact(dateTimeString123, "MM/dd/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
    //                            business.CreatedDate = Convert.ToString(date1.ToString("dd/MM/yyyy"));
    //                        }
    //                    }

    //                    ilist.Add(business);
    //                    try
    //                    {
    //                        //DataRow dr = ds.Tables["ProfessorLecDetails"].NewRow();
    //                        DataRow dr1 = ds.Tables["Bill_All"].NewRow();
    //                        dr1["Sr.No"] = cunt + 1;
    //                        dr1["Bill_Id"] = Convert.ToInt32(row["Bill_Id"]);
    //                        dr1["Billno"] = Convert.ToString(row["Bill Invoice No"]);
    //                        DateTime dt = new DateTime();
    //                        if (Convert.ToInt32(row["Is_Cheque_Cash"]) == 3)
    //                        {
    //                            dt = Convert.ToDateTime(row["Cheque_Date"]);
    //                        }
    //                        else if (Convert.ToInt32(row["Is_Cheque_Cash"]) == 4)
    //                        {
    //                            dt = Convert.ToDateTime(row["Cash_Date"]);
    //                        }
    //                        else if (Convert.ToInt32(row["Is_Cheque_Cash"]) == 5)
    //                        {
    //                            dt = Convert.ToDateTime(row["Ecs_Date"]);
    //                        }
    //                        else
    //                        {
    //                            if (Convert.ToInt32(row["Is_BillPaid_UnPaid"]) == 0)
    //                            {
    //                                dt = Convert.ToDateTime(row["Created_On"]);
    //                            }
    //                            else
    //                            {
    //                            }
    //                        }
    //                        DateTime date;
    //                        // DateTime dateOnly = date1.Date;
    //                        // dr1["Date"] = Convert.ToString(dt.ToString("d"));
    //                        string dateTimeString = dt.ToString("MM/dd/yyyy");
    //                        if (dateTimeString != "null" && dateTimeString != "" && dateTimeString != "MM/dd/yyyy" && dateTimeString != null)
    //                        {
    //                            date = DateTime.ParseExact(dateTimeString, "MM/dd/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
    //                            dr1["Date"] = Convert.ToString(date.ToString("dd/MM/yyyy"));
    //                        }
    //                        if (Convert.ToString(dr1["Date"]) == "01/01/1900")
    //                        {
    //                            dr1["Date"] = Convert.ToString("-");
    //                        }
    //                        else
    //                        {
    //                            dr1["Date"] = dr1["Date"];
    //                        }
    //                        // dr1["Date"] = DateTime.ParseExact(dateTimeString, "dd/MM/yyyy", null).ToString("MM/dd/yyyy");
    //                        dr1["Particular"] = Convert.ToString(row["Particulars"]);
    //                        dr1["Amount"] = Convert.ToString(row["AmountToPay"]);
    //                        if (Convert.ToInt32(row["Is_BillPaid_UnPaid"]) == 0)
    //                            dr1["Status"] = "UnPaid";
    //                        else
    //                            dr1["Status"] = "Paid";
    //                        //Convert.ToInt32(row["Is_BillPaid_UnPaid"]);
    //                        dr1["Exp_type"] = Convert.ToString(row["Expenditure_Name"]);
    //                        // dr1["Total"] =
    //                        dr1["Address"] = Convert.ToString(row["CompanyExpense_Address"]);
    //                        dr1["Company_Name"] = Convert.ToString(row["CompanyExpense_Name"]);
    //                        dr1["Mode of Payment"] = Convert.ToInt32(row["Is_cheque_cash"]) == 3 ? "Cheque" : "Cash";
    //                        dr1["chequeno"] = Convert.ToInt32(row["Is_cheque_cash"]) == 3 ? Convert.ToString(row["chequeno"]) : "";
    //                        dr1["bankname"] = Convert.ToInt32(row["Is_cheque_cash"]) == 3 ? Convert.ToString(row["bankname"]) : "";

    //                        ds.Tables["Bill_All"].Rows.Add(dr1);
    //                        //cunt++

    //                        //dr["StartTime"] = Convert.ToString(row["StartTime"]);
    //                        //dr["EndTime"] = Convert.ToString(row["EndTime"]);

    //                        //ds.Tables["ProfessorLecDetails"].Rows.Add(dr);
    //                        cunt++;
    //                    }
    //                    catch (Exception ex)
    //                    { }

    //                }
    //                DataRow dr2 = ds.Tables["Total_Amount"].NewRow();
    //                dr2["Total"] = Convert.ToString(amt);
    //                ds.Tables["Total_Amount"].Rows.Add(dr2);

    //            }

    //            HttpContext.Current.Session["BillPaymnetReport_All"] = ds;
    //            HttpContext.Current.Session["isChequeCash"] = isChequeCash;

    //        }
    //        catch (Exception ex)
    //        {
    //        }
    //        return ilist;
    //    }

    [WebMethod]
    public static void createhtml(string dtsb, string FileName, string HearderName)
    {
        try
        {
            OperationClass operation = new OperationClass();
            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:11.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;'> <TR>");
            string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
            string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
            sb.Append("<div align='center' style='width:100%; font-size:21px; font-weight:bold; font-family:book-antiqua;'>" + SchoolName + "</div>");
            sb.Append("<div align='center' style='width:100%; font-size:15px; font-weight:bold; font-family:book-antiqua;'>" + Address + "</div>");
            sb.Append("<div align='center' style='width:100%;font-weight:bold; font-family:book-antiqua; color:red'><font size='3px'>" + HearderName + " : " + DateTime.Now.ToString("dd/MM/yyyy") + "</font></div>");
            sb.Append("<tr>");
            sb.Append(dtsb);
            sb.Append("</tr>");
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


    [WebMethod]
    public static void createExcel(string dtsb, string FileName, string HearderName)
    {
        try
        {
            OperationClass operation = new OperationClass();
            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:11.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;'> <TR>");
            string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
            string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
            sb.Append("<div align='center' style='width:100%; font-size:21px; font-weight:bold; font-family:book-antiqua;'>" + SchoolName + "</div>");
            sb.Append("<div align='center' style='width:100%; font-size:15px; font-weight:bold; font-family:book-antiqua;'>" + Address + "</div>");
            sb.Append("<div align='center' style='width:100%;font-weight:bold; font-family:book-antiqua; color:red'><font size='3px'>" + HearderName + " : " + DateTime.Now.ToString("dd/MM/yyyy") + "</font></div>");
            //sb.Append("<tr>");
            sb.Append(dtsb);
            //sb.Append("</tr>");
            sb.Append("</table>");
            sb.Append("</font></body></html>");

            // Save to file
            string folderPath = HttpContext.Current.Server.MapPath("../reportfiles/");
            string fullPath = Path.Combine(folderPath, FileName + ".xls");

            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            File.WriteAllText(fullPath, sb.ToString(), Encoding.UTF8);
        }
        catch (Exception ex)
        {
            File.WriteAllText(HttpContext.Current.Server.MapPath("~/reportfiles/error_excel_log.txt"), ex.ToString());
            throw new Exception("Error while generating Excel file.");
        }
    }

    [WebMethod]
    public static List<BusinessEntities> GetBillPaymentDetails(string detailsummary, string startdate, string enddate, int companyCode, int expenditureCode, string CompanyName, string Expenditurename, string status, string isChequeCash, string collegeSchool, string bankname, Int32 bankcode)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string condition = ""; string condition1 = ""; string con = ""; string condition2 = ""; string mode = "", mode1 = "";
        string con1 = "";
        string condition4 = "";
        try
        {
            DateTime datestart = new DateTime();
            DateTime dateend = new DateTime();
            if (startdate != "" && enddate == "")
            {

                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");
                con = con + " and  DATEDIFF(d,convert(varchar,b.created_on,101),'" + startdate + "')=0";

            }
            if (startdate != "" && enddate != "")
            {

                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");


                dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                enddate = dateend.ToString("MM/dd/yyyy");


                con = con + " and  (CASE WHEN p.Is_Cheque_Cash =3 THEN DATEDIFF(d,convert(varchar,p.Cheque_Date,101),'" + startdate + "') when p.Is_Cheque_Cash =4 then DATEDIFF(d,convert(varchar,p.Cash_Date,101),'" + startdate
                    + "') ELSE DATEDIFF(d,convert(varchar,p.Ecs_Date,101),'" + startdate + "') end)<=0  and (CASE WHEN p.Is_Cheque_Cash =3 THEN DATEDIFF(d,convert(varchar,p.Cheque_Date,101),'" + enddate + "') when p.Is_Cheque_Cash =4 then  DATEDIFF(d,convert(varchar,p.Cash_Date,101),'" + enddate + "')  ELSE DATEDIFF(d,convert(varchar,p.Ecs_Date,101),'" + enddate + "') end)>=0";
                //con1 = con1 + " and  DATEDIFF(d,convert(varchar,b.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,b.created_on,101),'" + enddate + "')>=0";

            }

            if (CompanyName != "")
            {
                if (CompanyName.ToLower() != "yyy")
                {
                    condition = "(select CompanyExpense_code from tblCompanyExpenseMaster where CompanyExpense_code=" + companyCode + " )";
                }
                else
                {
                    condition = "(select CompanyExpense_code from tblCompanyExpenseMaster)";
                }

                //if (CompanyName.ToLower() != "yyy")
                //{
                //    condition = string.Format(@"(select distinct CompanyExpense_code from tblpaymententry p where CompanyExpense_code=" + companyCode + " {0})", con);
                //}
                //else
                //{
                //    condition = string.Format(@"(select distinct CompanyExpense_code from tblpaymententry p where CompanyExpense_code is not null {0})", con);
                //}
            }
            if (Expenditurename != "")
            {
                if (Expenditurename.ToLower() != "yyy")
                {
                    condition1 = "(select Expenditure_Code from tblExpendituremaster where Expenditure_Code=" + expenditureCode + ")";
                }
                else
                {
                    condition1 = "(select Expenditure_Code from tblExpendituremaster )";
                }

                //if (Expenditurename.ToLower() != "yyy")
                //{
                //    condition1 = string.Format(@"(select distinct Expenditure_Code from tblBillEntry where Expenditure_Code=" + expenditureCode + " and Bill_Invoice_NO IN (select distinct Bill_Invoice_NO from tblpaymententry p where CompanyExpense_code is not null {0}) )", con);
                //}
                //else
                //{
                //    condition1 = string.Format(@"(select distinct Expenditure_Code from tblBillEntry where Bill_Invoice_NO IN (select distinct Bill_Invoice_NO from tblpaymententry p where CompanyExpense_code is not null {0}) )", con);
                //}
            }

            if (bankname != "")
            {
                if (bankname.ToLower() != "yyy")
                {
                    condition4 = string.Format(@" and bank_code={0}", bankcode);
                }
                else
                {
                    condition4 = "";
                }
            }
            if (status != "")
            {
                if (status.ToLower() != "yyy")
                {
                    int state = 0;
                    if (status.ToUpper() == "P" || status.ToLower() == "p")
                        state = 1;
                    else
                        state = 0;

                    condition2 = "(select is_billPaid_Unpaid from tblBillEntry where is_billPaid_Unpaid=" + state + ")";
                }
                else
                {
                    condition2 = "(select is_billPaid_Unpaid from tblBillEntry)";
                }
            }
            if (isChequeCash != "")
            {
                if (isChequeCash != "2")
                {
                    mode = string.Format(@" and p.Is_Cheque_Cash={0}", isChequeCash);
                }
                else
                {
                    mode = "";
                }
            }
            else
            {
                mode = "";
            }

            if (collegeSchool != "")
            {
                if (collegeSchool != "0")
                {
                    mode1 = string.Format(@" for_college_school={0} and", collegeSchool);
                }
                else
                {
                    mode1 = "";
                }
            }
            else
            {
                mode1 = "";
            }

            string condition3;
            if (isChequeCash == "" || isChequeCash.ToUpper() == "YYY" || isChequeCash == "2")
            {


                /*Condition Tore move Duplicates 
                 * and b.Bill_Invoice_No not in(select t.Bill_Invoice_No from tblpaymententry t where t.Bill_Invoice_No=b.Bill_Invoice_No and b.bill_id!=p.bill_EntryNo) 
                */

                //Removed as Useless in new Code

//                condition3 = string.Format(@"union all 
//select distinct b.Bill_Id,c.CompanyExpense_Name,b.Bill_Invoice_No 'Bill Invoice No' ,
//b.Created_On,b.Particulars,b.AmountToPay,b.Is_BillPaid_UnPaid,a.Expenditure_Name,
//c.companyexpense_Address,Cheque_Date=0
//,Cash_Date=0,Ecs_Date=0,Bill_date=0,chequeno=0,bankname='',AccountNo='' from tblBillEntry b,tblCompanyExpenseMaster c,
//tblExpenditureMaster a,tblpaymententry p
//where {6}  c.CompanyExpense_code=b.Company_Expense_code  and
//a.expenditure_code=b.expenditure_code 
//and c.CompanyExpense_code in {0} and a.expenditure_code in {1} {3} 
//and Is_BillPaid_UnPaid=1 and b.company_expense_code=c.companyexpense_code and b.bill_id!=p.bill_EntryNo
//and b.Bill_Invoice_No not in(select t.Bill_Invoice_No from tblpaymententry t where t.Bill_Invoice_No=b.Bill_Invoice_No and b.bill_id!=p.bill_EntryNo) 
//{5}
//and p.Created_On=(select max(t1.Created_On) from tblpaymententry t1 where t1.bill_EntryNo=p.bill_EntryNo) {7} {3}
//order by Bill_Id", condition, condition1, Convert.ToInt32(HttpContext.Current.Session["Year"]), con1, condition2, mode, mode1, condition4);

                condition3 = "";
            }
            else
                condition3 = "and Is_Cheque_Cash='" + isChequeCash + "'";


            //Added p.Voucher_NO,

//            string sqlBillPayment = string.Format(@"select distinct b.Bill_Id,c.CompanyExpense_Name,
//b.Bill_Invoice_No 'Bill Invoice No' ,p.Created_On,b.Particulars,AmountToPay=(P.Cash_Amount+p.Cheque_Amount+P.Ecs_Amount),b.Is_BillPaid_UnPaid,a.Expenditure_Name,
//c.companyexpense_Address, p.Cheque_Date,p.Cash_Date,p.Ecs_Date,Is_Cheque_Cash,p.chequeno,p.Voucher_NO,
//bankname=(select bank_name from tblbankmaster b1 where isnull(p.bank_code,1)=b1.bank_id),
//AccountNo=(select Account_No from tblbankmaster b1 
//where isnull(p.bank_code,1)=b1.bank_id)
//from tblBillEntry b,tblCompanyExpenseMaster c,tblExpenditureMaster a,tblpaymententry p where {7}   
//c.CompanyExpense_code=b.Company_Expense_code and
//a.expenditure_code=b.expenditure_code 
//and b.is_billPaid_Unpaid='1' and c.CompanyExpense_code in {0} 
//and a.expenditure_code in  {1} {3} 
//and b.company_expense_code=c.companyexpense_code and b.bill_id=p.bill_EntryNo 
//and p.Acadamic_Year=b.Acadamic_Year
//{5} {8} {10}
//{6} ",
//condition, condition1, Convert.ToInt32(HttpContext.Current.Session["Year"]), con, condition2, mode, condition3, mode1, condition4, isChequeCash, con1);

            // BIll AMount & Paid AMount are from tblBillEntry and b.Bill_Invoice_No=p.Bill_Invoice_No
            string sqlBillPayment = string.Format(@"select distinct b.Bill_Id,c.CompanyExpense_Name,
b.Bill_Invoice_No 'Bill Invoice No' ,p.Created_On,b.Particulars,b.AmountToPay,b.Paid_Amount,b.Is_BillPaid_UnPaid,
c.companyexpense_Address, p.Cheque_Date,p.Cash_Date,p.Ecs_Date,Is_Cheque_Cash,p.chequeno,p.Voucher_NO,
bankname=(select bank_name from tblbankmaster b1 where isnull(p.bank_code,1)=b1.bank_id),
cash_amount,cheque_amount,ecs_amount,P.Bank_Name,P.AccountNo,b.Expenditure_Code,GrossAmount,b.cgst,b.SGST,B.IGST,b.Amountoftds,b.TotalAmountToPay,b.TotalGrossAmount,b.TotalTDSAmount,b.AmountToPay,b.States
from tblBillEntry b,tblCompanyExpenseMaster c,tblExpenditureMaster a,tblpaymententry p where {7}   
 b.is_billPaid_Unpaid=(case when '{11}'='YYY' then b.is_billPaid_Unpaid else '{11}' end) and 
c.CompanyExpense_code in {0} 
and a.expenditure_code in  {1} {3} 
and b.company_expense_code=c.companyexpense_code and b.bill_id=p.bill_EntryNo 
and b.Bill_Invoice_No=p.Bill_Invoice_No and b.company_expense_code=p.companyexpense_code {5} {8} {10}
{6} ",
condition, condition1, Convert.ToInt32(HttpContext.Current.Session["Year"]), con, condition2, mode, condition3, mode1, condition4, isChequeCash, con1, status.ToUpper()== "P" ? "1" : status.ToUpper() == "UN" ? "0" : status.ToUpper());




            DataTable dtpaymentReport1 = operation.GetTable4Command(sqlBillPayment);

            HttpContext.Current.Session["dt"] = dtpaymentReport1;



            DataView dv = dtpaymentReport1.DefaultView;
            dv.Sort = "bill_id asc";
            DataTable dtpaymentReport = dv.ToTable();

            DataSet ds = new DataSet();
            ds = new BillPayment();
            double amt = 0.0;
            int cunt = 0;

            if (dtpaymentReport.Rows.Count > 0)
            {
                HttpContext.Current.Session["dtPayment"] = dtpaymentReport;
                foreach (DataRow row in dtpaymentReport.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.Bill_No = Convert.ToInt32(row["Bill_Id"]);
                    business.CompanyExpense_Name = Convert.ToString(row["CompanyExpense_Name"]);
                    business.Bill_Invoice_No = Convert.ToString(row["Bill Invoice No"]);
                    business.CompanyAddress = Convert.ToString(row["CompanyExpense_Address"]);
                    business.Particulars = Convert.ToString(row["Particulars"]);
                    business.AmountToPay = Convert.ToDouble(row["AmountToPay"] == DBNull.Value ? "0" : row["AmountToPay"]);
                    amt = amt + Convert.ToDouble(row["AmountToPay"] == DBNull.Value ? "0" : row["AmountToPay"]);
                    //business.Is_BillPaid_UnPaid = Convert.ToInt32(row["Is_BillPaid_UnPaid"]);

                    //business.PaidFee = Convert.ToDecimal(row["Paid_Amount"] == DBNull.Value ? "0" : row["Paid_Amount"]);

                    business.PaidFee = Convert.ToDecimal(row["cash_amount"] == DBNull.Value ? "0" : row["cash_amount"]) + Convert.ToDecimal(row["cheque_amount"] == DBNull.Value ? "0" : row["cheque_amount"]) + Convert.ToDecimal(row["ecs_amount"] == DBNull.Value ? "0" : row["ecs_amount"]);

                    if (Convert.ToInt32(row["Is_BillPaid_UnPaid"]) == 0)
                        business.Is_BillPaid_UnPaid1 = "UnPaid";
                    else
                        business.Is_BillPaid_UnPaid1 = "Paid";

                    if (Convert.ToInt32(row["Is_cheque_cash"]) == 3)
                        business.status1 = "Cheque";
                    else if (Convert.ToInt32(row["Is_cheque_cash"]) == 5)
                        business.status1 = "Transfer";
                    else
                        business.status1 = "Cash";
                    if (Convert.ToInt32(row["Is_cheque_cash"]) == 3)
                        business.result = Convert.ToString(row["chequeno"]);
                    else
                        business.result = "-";
                    if (Convert.ToInt32(row["Is_cheque_cash"]) == 3)
                        business.PERCENT = Convert.ToString(row["Bank_Name"]);
                    else
                        business.PERCENT = "-";
                    if (Convert.ToInt32(row["Is_cheque_cash"]) == 3)
                        business.PNRStatus = Convert.ToString(row["AccountNo"]);
                    else
                        business.PNRStatus = "-";



                    business.VoucherNo = Convert.ToString(row["Voucher_NO"].ToString() == "0" ? "- -" : row["Voucher_NO"]);


                    // business  // business   // business   // business   // business   // business
                    business.Expenditure_Type = Convert.ToString(row["Expenditure_Code"]).Remove(0, 1);


                        business.Name = Convert.ToString(row["GrossAmount"]).Remove(0, 1);
             

                    if (Convert.ToString(row["States"]) != "MAHARASHTRA")
                    {
                        business.Name1 = Convert.ToString(row["igst"]).Remove(0, 1);
                        business.ParentName = Convert.ToString(row["SGST"]);
                    }
                    else {

                        business.Name1 = Convert.ToString(row["cgst"]).Remove(0, 1);
                        business.ParentName = Convert.ToString(row["SGST"]).Remove(0, 1);
                    }


                    business.ProjectName = Convert.ToString(row["Amountoftds"]).Remove(0, 1); 
                    business.Sector_Name = Convert.ToString(row["TotalAmountToPay"]).Remove(0, 1);



                    business.state = Convert.ToString(row["States"]);

                    business.FatherMail = Convert.ToString(row["TotalTDSAmount"]);
                    business.MotherMail = Convert.ToString(row["TotalGrossAmount"]);
                    business.MotherName = Convert.ToString(row["AmountToPay"]);
                    // business  // business   // business   // business   // business   // business

                    DateTime dt123 = new DateTime();
                    if (Convert.ToInt32(row["Is_Cheque_Cash"]) == 3)
                    {
                        dt123 = Convert.ToDateTime(row["Cheque_Date"]);
                    }
                    else if (Convert.ToInt32(row["Is_Cheque_Cash"]) == 4)
                    {
                        dt123 = Convert.ToDateTime(row["Cash_Date"]);
                    }
                    else if (Convert.ToInt32(row["Is_Cheque_Cash"]) == 5)
                    {
                        dt123 = Convert.ToDateTime(row["Ecs_Date"]);
                    }
                    else
                    {
                        if (Convert.ToInt32(row["Is_BillPaid_UnPaid"]) == 0)
                        {
                            dt123 = Convert.ToDateTime(row["Created_On"]);
                        }
                        else
                        {
                        }
                    }


                    DateTime date1;
                    string dateTimeString123 = dt123.ToString("MM/dd/yyyy");
                    if (dateTimeString123 == "01/01/1900")
                    {
                        dateTimeString123 = Convert.ToString("-");
                        business.CreatedDate = Convert.ToString(dateTimeString123);
                    }
                    else
                    {
                        dateTimeString123 = dt123.ToString("MM/dd/yyyy");
                        if (dateTimeString123 != "null" && dateTimeString123 != "" && dateTimeString123 != "MM/dd/yyyy" && dateTimeString123 != null)
                        {
                            date1 = DateTime.ParseExact(dateTimeString123, "MM/dd/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                            business.CreatedDate = Convert.ToString(date1.ToString("dd/MM/yyyy"));
                        }
                    }

                    ilist.Add(business);
                    try
                    {
                        //DataRow dr = ds.Tables["ProfessorLecDetails"].NewRow();
                        DataRow dr1 = ds.Tables["Bill_All"].NewRow();
                        dr1["Sr.No"] = cunt + 1;
                        dr1["Bill_Id"] = Convert.ToInt32(row["Bill_Id"]);
                        dr1["Billno"] = Convert.ToString(row["Bill Invoice No"]);
                        DateTime dt = new DateTime();
                        if (Convert.ToInt32(row["Is_Cheque_Cash"]) == 3)
                        {
                             dt = Convert.ToDateTime(row["Cheque_Date"]);
                        }
                        else if (Convert.ToInt32(row["Is_Cheque_Cash"]) == 4)
                        {
                            dt = Convert.ToDateTime(row["Cash_Date"]);
                        }
                        else if (Convert.ToInt32(row["Is_Cheque_Cash"]) == 5)
                        {
                            dt = Convert.ToDateTime(row["Ecs_Date"]);
                        }
                        else
                        {
                            if (Convert.ToInt32(row["Is_BillPaid_UnPaid"]) == 0)
                            {
                                dt = Convert.ToDateTime(row["Created_On"]);
                            }
                            else
                            {
                            }
                        }
                        DateTime date;
                        // DateTime dateOnly = date1.Date;
                        // dr1["Date"] = Convert.ToString(dt.ToString("d"));
                        string dateTimeString = dt.ToString("MM/dd/yyyy");
                        if (dateTimeString != "null" && dateTimeString != "" && dateTimeString != "MM/dd/yyyy" && dateTimeString != null)
                        {
                            date = DateTime.ParseExact(dateTimeString, "MM/dd/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                            dr1["Date"] = Convert.ToString(date.ToString("dd/MM/yyyy"));
                        }
                        if (Convert.ToString(dr1["Date"]) == "01/01/1900")
                        {
                            dr1["Date"] = Convert.ToString("-");
                        }
                        else
                        {
                            dr1["Date"] = dr1["Date"];
                        }
                        // dr1["Date"] = DateTime.ParseExact(dateTimeString, "dd/MM/yyyy", null).ToString("MM/dd/yyyy");
                        dr1["Particular"] = Convert.ToString(row["Particulars"]);
                        dr1["Amount"] = Convert.ToString(row["AmountToPay"]);
                        if (Convert.ToInt32(row["Is_BillPaid_UnPaid"]) == 0)
                            dr1["Status"] = "UnPaid";
                        else
                            dr1["Status"] = "Paid";
                        //Convert.ToInt32(row["Is_BillPaid_UnPaid"]);
                       // dr1["Exp_type"] = Convert.ToString(row["Expenditure_Name"]);
                        // dr1["Total"] =
                        dr1["Address"] = Convert.ToString(row["CompanyExpense_Address"]);
                        dr1["Company_Name"] = Convert.ToString(row["CompanyExpense_Name"]);
                        dr1["Mode of Payment"] = Convert.ToInt32(row["Is_cheque_cash"]) == 3 ? "Cheque" : "Cash";
                        dr1["chequeno"] = Convert.ToInt32(row["Is_cheque_cash"]) == 3 ? Convert.ToString(row["chequeno"]) : "";
                        dr1["bankname"] = Convert.ToInt32(row["Is_cheque_cash"]) == 3 ? Convert.ToString(row["Bank_Name"]) : "";

                        ds.Tables["Bill_All"].Rows.Add(dr1);
                        //cunt++

                        //dr["StartTime"] = Convert.ToString(row["StartTime"]);
                        //dr["EndTime"] = Convert.ToString(row["EndTime"]);

                        //ds.Tables["ProfessorLecDetails"].Rows.Add(dr);
                        cunt++;
                    }
                    catch (Exception ex)
                    { }

                }
                DataRow dr2 = ds.Tables["Total_Amount"].NewRow();
                dr2["Total"] = Convert.ToString(amt);
                ds.Tables["Total_Amount"].Rows.Add(dr2);

            }

            HttpContext.Current.Session["BillPaymnetReport_All"] = ds;
            HttpContext.Current.Session["isChequeCash"] = isChequeCash;

        }
        catch (Exception ex)
        {
        }
        return ilist;
    }


    [WebMethod]
    public static List<BusinessEntities> GetBillPaymentDetailsExpenditure(string detailsummary, string startdate, string enddate, int companyCode, int expenditureCode, string CompanyName, string Expenditurename, string status, string isChequeCash, string collegeSchool, string bankname, Int32 bankcode)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string condition = ""; string condition1 = ""; string con = ""; string condition2 = ""; string mode = "", mode1 = "";
        string con1 = "", conBillBalance = "";
        string condition4 = "";
        try
        {
            DateTime datestart = new DateTime();
            DateTime dateend = new DateTime();

            #region Condition
            if (startdate != "" && enddate == "")
            {

                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");
                con = con + " and  DATEDIFF(d,convert(varchar,b.created_on,101),'" + startdate + "')=0";

            }
            if (startdate != "" && enddate != "")
            {

                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");


                dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                enddate = dateend.ToString("MM/dd/yyyy");


                con = con + " and  (CASE WHEN p.Is_Cheque_Cash =3 THEN DATEDIFF(d,convert(varchar,p.Cheque_Date,101),'" + startdate + "') when p.Is_Cheque_Cash =4 then DATEDIFF(d,convert(varchar,p.Cash_Date,101),'" + startdate
                    + "') ELSE DATEDIFF(d,convert(varchar,p.Ecs_Date,101),'" + startdate + "') end)<=0  and (CASE WHEN p.Is_Cheque_Cash =3 THEN DATEDIFF(d,convert(varchar,p.Cheque_Date,101),'" + enddate + "') when p.Is_Cheque_Cash =4 then  DATEDIFF(d,convert(varchar,p.Cash_Date,101),'" + enddate + "')  ELSE DATEDIFF(d,convert(varchar,p.Ecs_Date,101),'" + enddate + "') end)>=0";
                
                //con1 = con1 + " and  DATEDIFF(d,convert(varchar,b.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,b.created_on,101),'" + enddate + "')>=0";

                conBillBalance = " and  DATEDIFF(d,convert(varchar,created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,created_on,101),'" + enddate + "')>=0";
            }

            if (CompanyName != "")
            {
                if (CompanyName.ToLower() != "yyy")
                {
                    condition = "(select CompanyExpense_code from tblCompanyExpenseMaster where CompanyExpense_code=" + companyCode + " )";
                }
                else
                {
                    condition = "(select CompanyExpense_code from tblCompanyExpenseMaster)";
                }

                //if (CompanyName.ToLower() != "yyy")
                //{
                //    condition = string.Format(@"(select distinct CompanyExpense_code from tblpaymententry p where CompanyExpense_code=" + companyCode + " {0})", con);
                //}
                //else
                //{
                //    condition = string.Format(@"(select distinct CompanyExpense_code from tblpaymententry p where CompanyExpense_code is not null {0})", con);
                //}
            }
            if (Expenditurename != "")
            {
                if (Expenditurename.ToLower() != "yyy")
                {
                    condition1 = "(select Expenditure_Code from tblExpendituremaster where Expenditure_Code=" + expenditureCode + ")";
                }
                else
                {
                    condition1 = "(select Expenditure_Code from tblExpendituremaster )";
                }

                //if (Expenditurename.ToLower() != "yyy")
                //{
                //    condition1 = string.Format(@"(select distinct Expenditure_Code from tblBillEntry where Expenditure_Code=" + expenditureCode + " and Bill_Invoice_NO IN (select distinct Bill_Invoice_NO from tblpaymententry p where CompanyExpense_code is not null {0}) )", con);
                //}
                //else
                //{
                //    condition1 = string.Format(@"(select distinct Expenditure_Code from tblBillEntry where Bill_Invoice_NO IN (select distinct Bill_Invoice_NO from tblpaymententry p where CompanyExpense_code is not null {0}) )", con);
                //}
            }

            if (bankname != "")
            {
                if (bankname.ToLower() != "yyy")
                {
                    condition4 = string.Format(@" and bank_code={0}", bankcode);
                }
                else
                {
                    condition4 = "";
                }
            }
            if (status != "")
            {
                if (status.ToLower() != "yyy")
                {
                    int state = 0;
                    if (status == "P" || status == "p")
                        state = 1;
                    else
                        state = 0;

                    condition2 = "(select is_billPaid_Unpaid from tblBillEntry where is_billPaid_Unpaid=" + state + ")";
                }
                else
                {
                    condition2 = "(select is_billPaid_Unpaid from tblBillEntry)";
                }
            }
            if (isChequeCash != "")
            {
                if (isChequeCash != "2")
                {
                    mode = string.Format(@" and p.Is_Cheque_Cash={0}", isChequeCash);
                }
                else
                {
                    mode = "";
                }
            }
            else
            {
                mode = "";
            }

            if (collegeSchool != "")
            {
                if (collegeSchool != "0")
                {
                    mode1 = string.Format(@" for_college_school={0} and", collegeSchool);
                }
                else
                {
                    mode1 = "";
                }
            }
            else
            {
                mode1 = "";
            }
            #endregion

            string condition3 = "";
            if (isChequeCash == "" || isChequeCash.ToUpper() == "YYY" || isChequeCash == "2")
            {
                // Balnce Not Needed


                condition3 = string.Format(@"union all 
select distinct CONVERT(int,b.Expenditure_Code) Expenditure_Code,upper(a.Expenditure_Name) Expenditure_Name,
Cheque_Amount=0,Cash_Amount=0,Ecs_Amount=0,AmountToPay=0,
balance_amount=(select SUM(AmountToPay) from tblBillEntry where company_expense_code in {0} 
{9} and Is_BillPaid_UnPaid=0 and expenditure_code=b.expenditure_code and(Paid_Amount is null or Bill_Invoice_NO in (select distinct Bill_Invoice_NO from tblpaymententry p where CompanyExpense_code is not null {8}  )) ),
b.Is_BillPaid_UnPaid
from tblBillEntry b,tblCompanyExpenseMaster c,tblExpenditureMaster a,tblpaymententry p
where {6}  c.CompanyExpense_code=b.Company_Expense_code  and
a.expenditure_code=b.expenditure_code 
and c.CompanyExpense_code in {0} and a.expenditure_code in {1} {3} 
and Is_BillPaid_UnPaid=0 and b.company_expense_code=c.companyexpense_code and b.bill_id!=p.bill_EntryNo   
{5} 
and p.Created_On=(select max(t1.Created_On) from tblpaymententry t1 where t1.bill_EntryNo=p.bill_EntryNo) {7} {3}
group by a.Expenditure_Name,Is_BillPaid_UnPaid,b.Expenditure_Code
order by Expenditure_Name", condition, condition1, Convert.ToInt32(HttpContext.Current.Session["Year"]), con1, condition2, mode, mode1, condition4, con, conBillBalance);

                //condition3 = "";
            }
            else
            {
                condition3 = "";
            }

            
            // OLD WOrking NK Code
            
//            string sqlBillPayment = string.Format(@"select distinct CONVERT(int,b.Expenditure_Code) Expenditure_Code,upper(a.Expenditure_Name) 
//Expenditure_Name,
//Cheque_Amount=(Select sum(p.Cheque_Amount) where b.Is_BillPaid_UnPaid=1 ),
//Cash_Amount=(Select sum(p.Cash_Amount) where b.Is_BillPaid_UnPaid=1 ),
//Ecs_Amount=(Select sum(p.Ecs_Amount) where b.Is_BillPaid_UnPaid=1 ),
//AmountToPay =(select SUM(AmountToPay) from tblBillEntry b1 where b1.Expenditure_Code=b.Expenditure_Code),
//balance_amount=0,
//b.Is_BillPaid_UnPaid
//from tblBillEntry b,tblCompanyExpenseMaster c,tblExpenditureMaster a,tblpaymententry p
//where {7}   
//c.CompanyExpense_code=b.Company_Expense_code and
//a.expenditure_code=b.expenditure_code 
//and b.is_billPaid_Unpaid in {4} and c.CompanyExpense_code in {0}  
//and a.expenditure_code in  {1} {3} 
//and b.company_expense_code=c.companyexpense_code and b.bill_id=p.bill_EntryNo 
//and p.Acadamic_Year=b.Acadamic_Year
//{5} {8} {10}
//group by a.Expenditure_Name,Is_BillPaid_UnPaid,b.Expenditure_Code,balance_amount
//{6} ",
//condition, condition1, Convert.ToInt32(HttpContext.Current.Session["Year"]), con, condition2, mode, condition3, mode1, condition4, isChequeCash, con1);


            //New Code NK

//            string sqlBillPayment = string.Format(@"select distinct CONVERT(int,b.Expenditure_Code) Expenditure_Code,upper(a.Expenditure_Name) 
//Expenditure_Name,
//Cheque_Amount=(Select sum(p.Cheque_Amount) where b.Is_BillPaid_UnPaid=1 ),
//Cash_Amount=(Select sum(p.Cash_Amount) where b.Is_BillPaid_UnPaid=1 ),
//Ecs_Amount=(Select sum(p.Ecs_Amount) where b.Is_BillPaid_UnPaid=1 ),
//AmountToPay =(Select sum(p.Cheque_Amount) where b.Is_BillPaid_UnPaid=1 )+(Select sum(p.Cash_Amount) where b.Is_BillPaid_UnPaid=1 )+(Select sum(p.Ecs_Amount) where b.Is_BillPaid_UnPaid=1 ),
//balance_amount=0,
//b.Is_BillPaid_UnPaid
//from tblBillEntry b,tblCompanyExpenseMaster c,tblExpenditureMaster a,tblpaymententry p
//where {7}   
//c.CompanyExpense_code=b.Company_Expense_code and
//a.expenditure_code=b.expenditure_code 
//and b.is_billPaid_Unpaid in {4} and c.CompanyExpense_code in {0}  
//and a.expenditure_code in  {1} {3} 
//and b.company_expense_code=c.companyexpense_code and b.bill_id=p.bill_EntryNo 
//and p.Acadamic_Year=b.Acadamic_Year
//and b.Is_BillPaid_UnPaid=1 {5} {8} {10}
//group by a.Expenditure_Name,Is_BillPaid_UnPaid,b.Expenditure_Code,balance_amount
//{6} ",
//condition, condition1, Convert.ToInt32(HttpContext.Current.Session["Year"]), con, condition2, mode, condition3, mode1, condition4, isChequeCash, con1);

            //Adding and b.Bill_Invoice_No=p.Bill_Invoice_No
            string sqlBillPayment = string.Format(@"select distinct CONVERT(int,b.Expenditure_Code) Expenditure_Code,upper(a.Expenditure_Name) 
Expenditure_Name,
Cheque_Amount=(Select sum(p.Cheque_Amount) where b.Is_BillPaid_UnPaid=1 ),
Cash_Amount=(Select sum(p.Cash_Amount) where b.Is_BillPaid_UnPaid=1 ),
Ecs_Amount=(Select sum(p.Ecs_Amount) where b.Is_BillPaid_UnPaid=1 ),
AmountToPay =(Select sum(p.Cheque_Amount) where b.Is_BillPaid_UnPaid=1 )+(Select sum(p.Cash_Amount) where b.Is_BillPaid_UnPaid=1 )+(Select sum(p.Ecs_Amount) where b.Is_BillPaid_UnPaid=1 ),
balance_amount=0,
b.Is_BillPaid_UnPaid
from tblBillEntry b,tblCompanyExpenseMaster c,tblExpenditureMaster a,tblpaymententry p
where {7}   
c.CompanyExpense_code=b.Company_Expense_code and
a.expenditure_code=b.expenditure_code 
and b.is_billPaid_Unpaid in {4} and c.CompanyExpense_code in {0}  
and a.expenditure_code in  {1} {3} 
and b.company_expense_code=c.companyexpense_code and b.bill_id=p.bill_EntryNo 
and p.Acadamic_Year=b.Acadamic_Year and b.Bill_Invoice_No=p.Bill_Invoice_No
and b.Is_BillPaid_UnPaid=1 {5} {8} {10}
group by a.Expenditure_Name,Is_BillPaid_UnPaid,b.Expenditure_Code,balance_amount
{6} ",
condition, condition1, Convert.ToInt32(HttpContext.Current.Session["Year"]), con, condition2, mode, condition3, mode1, condition4, isChequeCash, con1);




            DataTable dtpaymentReport1 = operation.GetTable4Command(sqlBillPayment);
            HttpContext.Current.Session["dt"] = dtpaymentReport1;
            DataView dv = dtpaymentReport1.DefaultView;
            dv.Sort = "Expenditure_Name asc";
            DataTable dtpaymentReport = dv.ToTable();


            DataSet ds = new DataSet();
            ds = new BillPayment();
            double amt = 0.0;
            decimal amt1 = 0m;
            decimal amt2 = 0m;
            decimal cheque = 0m;
            decimal cash = 0m;
            decimal ecs = 0m;
            decimal bal = 0m;

            int cunt = 0;

            // 
            DataTable dtmain = new DataTable();
            if (dtpaymentReport1.Rows.Count > 0)
            {
                dtmain.Columns.AddRange(
                new DataColumn[] 
               {
                    new DataColumn("Expenditure_Code"),
                    new DataColumn("Expenditure_Name"),
                    new DataColumn("Cheque_Amount"),
                    new DataColumn("Cash_Amount"),
                    new DataColumn("Ecs_Amount"),
                    new DataColumn("AmountToPay"),
                    new DataColumn("balance_amount"),
                    new DataColumn("Is_BillPaid_UnPaid")
                });
            }

            DataView dv1 = new DataView(dtpaymentReport1);
            DataTable dt = dv1.ToTable(true, "Expenditure_Code");

            foreach (DataRow rows in dt.Rows)
            {
                DataView dvstudentwise = new DataView(dtpaymentReport1, "Expenditure_Code=" + Convert.ToString(rows["Expenditure_Code"]) + "", "Is_BillPaid_UnPaid", DataViewRowState.OriginalRows);
                DataRow row = dtmain.NewRow();
                decimal cheque1 = 0, cash1 = 0, ecs1 = 0, amount1 = 0, bal1 = 0;
                foreach (DataRow rr in dvstudentwise.ToTable().Rows)
                {
                    row[0] = rr["Expenditure_Code"];
                    row[1] = rr["Expenditure_Name"];
                    row[2] = rr["Cheque_Amount"];
                    row[3] = rr["Cash_Amount"];
                    row[4] = rr["Ecs_Amount"];
                    row[5] = rr["AmountToPay"];
                    row[6] = rr["balance_amount"];
                    cheque1 += Convert.ToDecimal(rr["Cheque_Amount"] == DBNull.Value ? "0" : rr["Cheque_Amount"]);
                    row[2] = cheque1;
                    cash1 += Convert.ToDecimal(rr["Cash_Amount"] == DBNull.Value ? "0" : rr["Cash_Amount"]);
                    row[3] = cash1;
                    ecs1 += Convert.ToDecimal(rr["Ecs_Amount"] == DBNull.Value ? "0" : rr["Ecs_Amount"]);
                    row[4] = ecs1;
                    amount1 += Convert.ToDecimal(rr["AmountToPay"] == DBNull.Value ? "0" : rr["AmountToPay"]);
                    row[5] = amount1;

                    //COMMENTED IMPORTANT PART

                    //bal1 += Convert.ToDecimal(rr["balance_amount"] == DBNull.Value ? "0" : rr["balance_amount"]);
                    //row[6] = bal1;

                    // NOT USEFUL BUT NOW USE

                    //bal1 += Convert.ToDecimal(rr["balance_amount"] == DBNull.Value ? "0" : rr["balance_amount"]);
                    row[6] = "";
                    row[7] = rr["Is_BillPaid_UnPaid"];
                }

                dtmain.Rows.Add(row);
            }



            #region New
            if (dtmain.Rows.Count > 0)
            {
                HttpContext.Current.Session["dtPayment"] = dtmain;
                foreach (DataRow row in dtmain.Rows)
                {
                    BusinessEntities business = new BusinessEntities();

                    business.AdmissionFee = Convert.ToDecimal(row["Cheque_Amount"] == DBNull.Value ? "0" : row["Cheque_Amount"]);
                    cheque = business.AdmissionFee;

                    business.PreviousTotalPaidFee = Convert.ToDecimal(row["Cash_Amount"] == DBNull.Value ? "0" : row["Cash_Amount"]);
                    cash = business.PreviousTotalPaidFee;

                    business.TutionFee = Convert.ToDecimal(row["Ecs_Amount"] == DBNull.Value ? "0" : row["Ecs_Amount"]);
                    ecs = business.TutionFee;

                    if (Convert.ToString(row["balance_amount"]) == "")
                    {
                        decimal bal1 = 0m;
                        business.totalbounce = bal1;
                    }
                    else
                    {
                        business.totalbounce = Convert.ToDecimal(row["balance_amount"] == DBNull.Value ? "0" : row["balance_amount"]);
                    }
                    bal = business.totalbounce;

                    amt1 = cheque + cash + ecs + bal;


                    business.AmountToPay = Convert.ToDouble(amt1);
                    amt2 += amt1;

                    business.Bill_Invoice_No = Convert.ToString(row["balance_amount"]) == "" ? "0" : Convert.ToString(row["balance_amount"]);
                    business.Is_BillPaid_UnPaid = Convert.ToInt32(row["Is_BillPaid_UnPaid"]);

                    if (Convert.ToInt32(row["Is_BillPaid_UnPaid"]) == 0)
                        business.Is_BillPaid_UnPaid1 = "UnPaid";
                    else
                        business.Is_BillPaid_UnPaid1 = "Paid";
                    business.Expenditure_Type = Convert.ToString(row["Expenditure_Name"]);
                    ilist.Add(business);

                    #region Download
                    try
                    {
                        DataRow dr1 = ds.Tables["Bill_All"].NewRow();
                        dr1["Sr.No"] = cunt + 1;
                        dr1["Exp_type"] = Convert.ToString(row["Expenditure_Name"]);
                        dr1["Amount"] = Convert.ToString(row["Cheque_Amount"]);
                        dr1["Bill_EntryNo"] = Convert.ToString(row["Cash_Amount"]);
                        dr1["Billno"] = Convert.ToString(row["Ecs_Amount"]);
                        dr1["Bill_Id"] = Convert.ToString(row["balance_Amount"]);
                        dr1["Status"] = Convert.ToString(amt1);
                        dr1["chequeno"] = Convert.ToString(amt2);
                        ds.Tables["Bill_All"].Rows.Add(dr1);
                        cunt++;
                    }
                    catch (Exception ex)
                    { }
                    #endregion

                }
            }
            #endregion


            HttpContext.Current.Session["BillPaymnetReport_All"] = ds;
            HttpContext.Current.Session["isChequeCash"] = isChequeCash;

        }
        catch (Exception ex)
        {
        }
        return ilist;
    }



//    [WebMethod]
//    public static List<BusinessEntities> GetBillPaymentDetailsExpenditure(string detailsummary, string startdate, string enddate, int companyCode, int expenditureCode, string CompanyName, string Expenditurename, string status, string isChequeCash, string collegeSchool, string bankname, Int32 bankcode)
//    {
//        OperationClass operation = new OperationClass();
//        List<BusinessEntities> ilist = new List<BusinessEntities>();
//        string condition = ""; string condition1 = ""; string con = ""; string condition2 = ""; string mode = "", mode1 = "";
//        string con1 = "", conBillBalance="";
//        string condition4 = "";
//        try
//        {
//            DateTime datestart = new DateTime();
//            DateTime dateend = new DateTime();

//            #region Condition
//            if (startdate != "" && enddate == "")
//            {

//                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
//                startdate = datestart.ToString("MM/dd/yyyy");
//                con = con + " and  DATEDIFF(d,convert(varchar,b.created_on,101),'" + startdate + "')=0";

//            }
//            if (startdate != "" && enddate != "")
//            {

//                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
//                startdate = datestart.ToString("MM/dd/yyyy");


//                dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
//                enddate = dateend.ToString("MM/dd/yyyy");


//                con = con + " and  (CASE WHEN p.Is_Cheque_Cash =3 THEN DATEDIFF(d,convert(varchar,p.Cheque_Date,101),'" + startdate + "') when p.Is_Cheque_Cash =4 then DATEDIFF(d,convert(varchar,p.Cash_Date,101),'" + startdate
//                    + "') ELSE DATEDIFF(d,convert(varchar,p.Ecs_Date,101),'" + startdate + "') end)<=0  and (CASE WHEN p.Is_Cheque_Cash =3 THEN DATEDIFF(d,convert(varchar,p.Cheque_Date,101),'" + enddate + "') when p.Is_Cheque_Cash =4 then  DATEDIFF(d,convert(varchar,p.Cash_Date,101),'" + enddate + "')  ELSE DATEDIFF(d,convert(varchar,p.Ecs_Date,101),'" + enddate + "') end)>=0";
//                con1 = con1 + " and  DATEDIFF(d,convert(varchar,b.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,b.created_on,101),'" + enddate + "')>=0";
                
//                conBillBalance = " and  DATEDIFF(d,convert(varchar,created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,created_on,101),'" + enddate + "')>=0";
//            }

//            if (CompanyName != "")
//            {
//                //if (CompanyName.ToLower() != "yyy")
//                //{
//                //    condition = "(select CompanyExpense_code from tblCompanyExpenseMaster where CompanyExpense_code=" + companyCode + " )";
//                //}
//                //else
//                //{
//                //    condition = "(select CompanyExpense_code from tblCompanyExpenseMaster)";
//                //}

//                if (CompanyName.ToLower() != "yyy")
//                {
//                    condition = string.Format(@"(select distinct CompanyExpense_code from tblpaymententry p where CompanyExpense_code=" + companyCode + " {0})",con);
//                }
//                else
//                {
//                    condition = string.Format(@"(select distinct CompanyExpense_code from tblpaymententry p where CompanyExpense_code is not null {0})", con);
//                }
//            }
//            if (Expenditurename != "")
//            {
//                //if (Expenditurename.ToLower() != "yyy")
//                //{
//                //    condition1 = "(select Expenditure_Code from tblExpendituremaster where Expenditure_Code=" + expenditureCode + ")";
//                //}
//                //else
//                //{
//                //    condition1 = "(select Expenditure_Code from tblExpendituremaster )";
//                //}

//                if (Expenditurename.ToLower() != "yyy")
//                {
//                    condition1 = string.Format(@"(select distinct Expenditure_Code from tblBillEntry where Expenditure_Code=" + expenditureCode + " and Bill_Invoice_NO IN (select distinct Bill_Invoice_NO from tblpaymententry p where CompanyExpense_code is not null {0}) )", con);
//                }
//                else
//                {
//                    condition1 = string.Format(@"(select distinct Expenditure_Code from tblBillEntry where Bill_Invoice_NO IN (select distinct Bill_Invoice_NO from tblpaymententry p where CompanyExpense_code is not null {0}) )", con);
//                }
//            }

//            if (bankname != "")
//            {
//                if (bankname.ToLower() != "yyy")
//                {
//                    condition4 = string.Format(@" and bank_code={0}", bankcode);
//                }
//                else
//                {
//                    condition4 = "";
//                }
//            }
//            if (status != "")
//            {
//                if (status.ToLower() != "yyy")
//                {
//                    int state = 0;
//                    if (status == "P" || status == "p")
//                        state = 1;
//                    else
//                        state = 0;

//                    condition2 = "(select is_billPaid_Unpaid from tblBillEntry where is_billPaid_Unpaid=" + state + ")";
//                }
//                else
//                {
//                    condition2 = "(select is_billPaid_Unpaid from tblBillEntry)";
//                }
//            }
//            if (isChequeCash != "")
//            {
//                if (isChequeCash != "2")
//                {
//                    mode = string.Format(@" and p.Is_Cheque_Cash={0}", isChequeCash);
//                }
//                else
//                {
//                    mode = "";
//                }
//            }
//            else
//            {
//                mode = "";
//            }

//            if (collegeSchool != "")
//            {
//                if (collegeSchool != "0")
//                {
//                    mode1 = string.Format(@" for_college_school={0} and", collegeSchool);
//                }
//                else
//                {
//                    mode1 = "";
//                }
//            }
//            else
//            {
//                mode1 = "";
//            }
//            #endregion

//            string condition3 = "";
//            if (isChequeCash == "" || isChequeCash.ToUpper() == "YYY" || isChequeCash == "2")
//            {

////                condition3 = string.Format(@"union all 
////select distinct CONVERT(int,b.Expenditure_Code) Expenditure_Code,upper(a.Expenditure_Name) Expenditure_Name,
////Cheque_Amount=0,Cash_Amount=0,Ecs_Amount=0,AmountToPay=0,
////balance_amount=(select SUM(AmountToPay) from tblBillEntry where company_expense_code in {0}
////and Is_BillPaid_UnPaid=0 and expenditure_code=b.expenditure_code and(Paid_Amount is null or Bill_Invoice_NO in (select distinct Bill_Invoice_NO from tblpaymententry p where CompanyExpense_code is not null {8}  )) ),
////b.Is_BillPaid_UnPaid
////from tblBillEntry b,tblCompanyExpenseMaster c,tblExpenditureMaster a,tblpaymententry p
////where {6}  c.CompanyExpense_code=b.Company_Expense_code  and
////a.expenditure_code=b.expenditure_code 
////and c.CompanyExpense_code in {0} and a.expenditure_code in {1} {3} 
////and Is_BillPaid_UnPaid=0 and b.company_expense_code=c.companyexpense_code and b.bill_id!=p.bill_EntryNo   
////{5} 
////and p.Created_On=(select max(t1.Created_On) from tblpaymententry t1 where t1.bill_EntryNo=p.bill_EntryNo) {7} {3}
////group by a.Expenditure_Name,Is_BillPaid_UnPaid,b.Expenditure_Code
////order by Expenditure_Name", condition, condition1, Convert.ToInt32(HttpContext.Current.Session["Year"]), con1, condition2, mode, mode1, condition4, con);

//                condition3 = string.Format(@"union all 
//select distinct CONVERT(int,b.Expenditure_Code) Expenditure_Code,upper(a.Expenditure_Name) Expenditure_Name,
//Cheque_Amount=0,Cash_Amount=0,Ecs_Amount=0,AmountToPay=0,
//balance_amount=(select SUM(AmountToPay) from tblBillEntry where company_expense_code in {0} 
//{9} and Is_BillPaid_UnPaid=0 and expenditure_code=b.expenditure_code and(Paid_Amount is null or Bill_Invoice_NO in (select distinct Bill_Invoice_NO from tblpaymententry p where CompanyExpense_code is not null {8}  )) ),
//b.Is_BillPaid_UnPaid
//from tblBillEntry b,tblCompanyExpenseMaster c,tblExpenditureMaster a,tblpaymententry p
//where {6}  c.CompanyExpense_code=b.Company_Expense_code  and
//a.expenditure_code=b.expenditure_code 
//and c.CompanyExpense_code in {0} and a.expenditure_code in {1} {3} 
//and Is_BillPaid_UnPaid=0 and b.company_expense_code=c.companyexpense_code and b.bill_id!=p.bill_EntryNo   
//{5} 
//and p.Created_On=(select max(t1.Created_On) from tblpaymententry t1 where t1.bill_EntryNo=p.bill_EntryNo) {7} {3}
//group by a.Expenditure_Name,Is_BillPaid_UnPaid,b.Expenditure_Code
//order by Expenditure_Name", condition, condition1, Convert.ToInt32(HttpContext.Current.Session["Year"]), con1, condition2, mode, mode1, condition4, con, conBillBalance);


//            }
//            else
//            {
//                condition3 = "";
//            }

////            string sqlBillPayment = string.Format(@"select distinct CONVERT(int,b.Expenditure_Code) Expenditure_Code,upper(a.Expenditure_Name) 
////Expenditure_Name,
////Cheque_Amount=(Select sum(p.Cheque_Amount) where b.Is_BillPaid_UnPaid=1 ),
////Cash_Amount=(Select sum(p.Cash_Amount) where b.Is_BillPaid_UnPaid=1 ),
////Ecs_Amount=(Select sum(p.Ecs_Amount) where b.Is_BillPaid_UnPaid=1 ),
////AmountToPay =(select SUM(AmountToPay) from tblBillEntry b1 where b1.Expenditure_Code=b.Expenditure_Code),
////balance_amount=0,
////b.Is_BillPaid_UnPaid
////from tblBillEntry b,tblCompanyExpenseMaster c,tblExpenditureMaster a,tblpaymententry p
////where {7}   
////c.CompanyExpense_code=b.Company_Expense_code and
////a.expenditure_code=b.expenditure_code 
////and b.is_billPaid_Unpaid in {4} and c.CompanyExpense_code in {0}  
////and a.expenditure_code in  {1} {3} 
////and b.company_expense_code=c.companyexpense_code and b.bill_id=p.bill_EntryNo {5} {8}
////group by a.Expenditure_Name,Is_BillPaid_UnPaid,b.Expenditure_Code,balance_amount
////{6} ",
////condition, condition1, Convert.ToInt32(HttpContext.Current.Session["Year"]), con, condition2, mode, condition3, mode1, condition4, isChequeCash);

//            string sqlBillPayment = string.Format(@"select distinct CONVERT(int,b.Expenditure_Code) Expenditure_Code,upper(a.Expenditure_Name) 
//Expenditure_Name,
//Cheque_Amount=(Select sum(p.Cheque_Amount) where b.Is_BillPaid_UnPaid=1 ),
//Cash_Amount=(Select sum(p.Cash_Amount) where b.Is_BillPaid_UnPaid=1 ),
//Ecs_Amount=(Select sum(p.Ecs_Amount) where b.Is_BillPaid_UnPaid=1 ),
//AmountToPay =(select SUM(AmountToPay) from tblBillEntry b1 where b1.Expenditure_Code=b.Expenditure_Code),
//balance_amount=0,
//b.Is_BillPaid_UnPaid
//from tblBillEntry b,tblCompanyExpenseMaster c,tblExpenditureMaster a,tblpaymententry p
//where {7}   
//c.CompanyExpense_code=b.Company_Expense_code and
//a.expenditure_code=b.expenditure_code 
//and b.is_billPaid_Unpaid in {4} and c.CompanyExpense_code in {0}  
//and a.expenditure_code in  {1} {3} 
//and b.company_expense_code=c.companyexpense_code and b.bill_id=p.bill_EntryNo {5} {8} {10}
//group by a.Expenditure_Name,Is_BillPaid_UnPaid,b.Expenditure_Code,balance_amount
//{6} ",
//condition, condition1, Convert.ToInt32(HttpContext.Current.Session["Year"]), con, condition2, mode, condition3, mode1, condition4, isChequeCash,con1);

          

//            DataTable dtpaymentReport1 = operation.GetTable4Command(sqlBillPayment);
//            HttpContext.Current.Session["dt"] = dtpaymentReport1;
//            DataView dv = dtpaymentReport1.DefaultView;
//            dv.Sort = "Expenditure_Name asc";
//            DataTable dtpaymentReport = dv.ToTable();


//            DataSet ds = new DataSet();
//            ds = new BillPayment();
//            double amt = 0.0;
//            decimal amt1 = 0m;
//            decimal amt2 = 0m;
//            decimal cheque = 0m;
//            decimal cash = 0m;
//            decimal ecs = 0m;
//            decimal bal = 0m;

//            int cunt = 0;

//            // 
//            DataTable dtmain = new DataTable();
//            if (dtpaymentReport1.Rows.Count > 0)
//            {
//                dtmain.Columns.AddRange(
//                new DataColumn[] 
//               {
//                    new DataColumn("Expenditure_Code"),
//                    new DataColumn("Expenditure_Name"),
//                    new DataColumn("Cheque_Amount"),
//                    new DataColumn("Cash_Amount"),
//                    new DataColumn("Ecs_Amount"),
//                    new DataColumn("AmountToPay"),
//                    new DataColumn("balance_amount"),
//                    new DataColumn("Is_BillPaid_UnPaid")
//                });
//            }

//            DataView dv1 = new DataView(dtpaymentReport1);
//            DataTable dt = dv1.ToTable(true, "Expenditure_Code");

//            foreach (DataRow rows in dt.Rows)
//            {
//                DataView dvstudentwise = new DataView(dtpaymentReport1, "Expenditure_Code=" + Convert.ToString(rows["Expenditure_Code"]) + "", "Is_BillPaid_UnPaid", DataViewRowState.OriginalRows);
//                DataRow row = dtmain.NewRow();
//                decimal cheque1 = 0, cash1 = 0, ecs1 = 0, amount1 = 0, bal1 = 0;
//                foreach (DataRow rr in dvstudentwise.ToTable().Rows)
//                {
//                    row[0] = rr["Expenditure_Code"];
//                    row[1] = rr["Expenditure_Name"];
//                    row[2] = rr["Cheque_Amount"];
//                    row[3] = rr["Cash_Amount"];
//                    row[4] = rr["Ecs_Amount"];
//                    row[5] = rr["AmountToPay"];
//                    row[6] = rr["balance_amount"];
//                    cheque1 += Convert.ToDecimal(rr["Cheque_Amount"] == DBNull.Value ? "0" : rr["Cheque_Amount"]);
//                    row[2] = cheque1;
//                    cash1 += Convert.ToDecimal(rr["Cash_Amount"] == DBNull.Value ? "0" : rr["Cash_Amount"]);
//                    row[3] = cash1;
//                    ecs1 += Convert.ToDecimal(rr["Ecs_Amount"] == DBNull.Value ? "0" : rr["Ecs_Amount"]);
//                    row[4] = ecs1;
//                    amount1 += Convert.ToDecimal(rr["AmountToPay"] == DBNull.Value ? "0" : rr["AmountToPay"]);
//                    row[5] = amount1;
//                    bal1 += Convert.ToDecimal(rr["balance_amount"] == DBNull.Value ? "0" : rr["balance_amount"]);
//                    row[6] = bal1;
//                    row[7] = rr["Is_BillPaid_UnPaid"];
//                }

//                dtmain.Rows.Add(row);
//            }

 

//            #region New
//            if (dtmain.Rows.Count > 0)
//            {
//                HttpContext.Current.Session["dtPayment"] = dtmain;
//                foreach (DataRow row in dtmain.Rows)
//                {
//                    BusinessEntities business = new BusinessEntities();

//                    business.AdmissionFee = Convert.ToDecimal(row["Cheque_Amount"] == DBNull.Value ? "0" : row["Cheque_Amount"]);
//                    cheque = business.AdmissionFee;

//                    business.PreviousTotalPaidFee = Convert.ToDecimal(row["Cash_Amount"] == DBNull.Value ? "0" : row["Cash_Amount"]);
//                    cash = business.PreviousTotalPaidFee;

//                    business.TutionFee = Convert.ToDecimal(row["Ecs_Amount"] == DBNull.Value ? "0" : row["Ecs_Amount"]);
//                    ecs = business.TutionFee;

//                    if (Convert.ToString(row["balance_amount"]) == "")
//                    {
//                        decimal bal1 = 0m;
//                        business.totalbounce = bal1;
//                    }
//                    else
//                    {
//                        business.totalbounce = Convert.ToDecimal(row["balance_amount"] == DBNull.Value ? "0" : row["balance_amount"]);
//                    }
//                    bal = business.totalbounce;

//                    amt1 = cheque + cash + ecs + bal;
                    
                    
//                    business.AmountToPay = Convert.ToDouble(amt1);
//                    amt2 += amt1;

//                    business.Bill_Invoice_No = Convert.ToString(row["balance_amount"]) == "" ? "0" : Convert.ToString(row["balance_amount"]);
//                    business.Is_BillPaid_UnPaid = Convert.ToInt32(row["Is_BillPaid_UnPaid"]);

//                    if (Convert.ToInt32(row["Is_BillPaid_UnPaid"]) == 0)
//                        business.Is_BillPaid_UnPaid1 = "UnPaid";
//                    else
//                        business.Is_BillPaid_UnPaid1 = "Paid";
//                    business.Expenditure_Type = Convert.ToString(row["Expenditure_Name"]);
//                    ilist.Add(business);

//                    #region Download
//                    try
//                    {
//                        DataRow dr1 = ds.Tables["Bill_All"].NewRow();
//                        dr1["Sr.No"] = cunt + 1;
//                        dr1["Exp_type"] = Convert.ToString(row["Expenditure_Name"]);
//                        dr1["Amount"] = Convert.ToString(row["Cheque_Amount"]);
//                        dr1["Bill_EntryNo"] = Convert.ToString(row["Cash_Amount"]);
//                        dr1["Billno"] = Convert.ToString(row["Ecs_Amount"]);
//                        dr1["Bill_Id"] = Convert.ToString(row["balance_Amount"]);
//                        dr1["Status"] = Convert.ToString(amt1);
//                        dr1["chequeno"] = Convert.ToString(amt2);
//                        ds.Tables["Bill_All"].Rows.Add(dr1);
//                        cunt++;
//                    }
//                    catch (Exception ex)
//                    { }
//                    #endregion

//                }
//            }
//            #endregion


//            HttpContext.Current.Session["BillPaymnetReport_All"] = ds;
//            HttpContext.Current.Session["isChequeCash"] = isChequeCash;

//        }
//        catch (Exception ex)
//        {
//        }
//        return ilist;
//    }

    #endregion Code NK



    [WebMethod]
    public static List<string> GetCompany_NamewithDetails()
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            //    string selectstatment = string.Format(@"SELECT distinct CompanyExpense_Code,UPPER(CompanyExpense_Name) CompanyExpense_Name,UPPER(CompanyExpense_Address)CompanyExpense_Address,UPPER(Job_Of_Company)Job_Of_Company,CompanyExpense_PhoneNo,CompanyExpense_FaxNo,CompanyExpense_EmailID,UPPER(ServiceTax_RegNo)ServiceTax_RegNo,UPPER(Proprieter_Name)Proprieter_Name,UPPER(Proprieter_Address)Proprieter_Address,Proprieter_MobileNo,Proprieter_EmailID,Is_Cancel_Company FROM tblCompanyExpenseMaster where Acadamic_Year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));

            string selectstatment = string.Format(@"SELECT distinct CompanyExpense_Code,UPPER(CompanyExpense_Name) CompanyExpense_Name,UPPER(CompanyExpense_Address)CompanyExpense_Address,UPPER(Job_Of_Company)Job_Of_Company,CompanyExpense_PhoneNo,CompanyExpense_FaxNo,CompanyExpense_EmailID,UPPER(ServiceTax_RegNo)ServiceTax_RegNo,UPPER(Proprieter_Name)Proprieter_Name,UPPER(Proprieter_Address)Proprieter_Address,Proprieter_MobileNo,Proprieter_EmailID,Is_Cancel_Company FROM tblCompanyExpenseMaster ", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["CompanyExpense_Code"]) + "|" +
                        Convert.ToString(rows["CompanyExpense_Name"]) + "|" +
                        Convert.ToString(rows["CompanyExpense_Address"]) + "|" +
                        Convert.ToString(rows["Job_Of_Company"]) + "|" +
                        Convert.ToString(rows["CompanyExpense_PhoneNo"]) + "|" +
                        Convert.ToString(rows["CompanyExpense_FaxNo"]) + "|" +
                        Convert.ToString(rows["CompanyExpense_EmailID"]) + "|" +
                        Convert.ToString(rows["ServiceTax_RegNo"]) + "|" +
                        Convert.ToString(rows["Proprieter_Name"]) + "|" +
                        Convert.ToString(rows["Proprieter_Address"]) + "|" +
                        Convert.ToString(rows["Proprieter_MobileNo"]) + "|" +
                        Convert.ToString(rows["Proprieter_EmailID"]) + "|" +
                        Convert.ToInt32(rows["Is_Cancel_Company"]));

            }

        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<string> GetExistingExpenditureDetails(string Expenditure_Name)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            //string sql = string.Format("select * from tblProfessordetails where lower(ltrim(rtrim(Professor_Name)))=lower(ltrim(rtrim('{0}'))) and Acadamic_Year={1}", Professor_Name, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            string sql = string.Format(@"select * from tblExpenditureMaster 
where lower(ltrim(rtrim(Expenditure_Name))) like '{0}%'  and Is_Cancel_Expenditure!=1 ",
Expenditure_Name, Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    ilist.Add(Convert.ToInt32(row["Expenditure_Code"]) + "|" +
                        (Convert.ToString(row["Expenditure_Name"])).ToUpper() + "|" +
                        Convert.ToString(row["Is_Cancel_Expenditure"]));

                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<string> getExpenditure()  
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {

            string sql = string.Format(@"select * from tblExpenditureMaster where Is_Cancel_Expenditure!=1 order by Expenditure_Name",
Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    ilist.Add(Convert.ToInt32(row["Expenditure_Code"]) + "|" +
                        (Convert.ToString(row["Expenditure_Name"])).ToUpper() + "|" +
                        Convert.ToString(row["Is_Cancel_Expenditure"]));

                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;

    }

    [WebMethod]
    public static List<string> getExpenditureOnChange(string Expenditure_Name)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {

            string sql = string.Format(@"select * from tblExpenditureMaster 
where lower(ltrim(rtrim(Expenditure_Name))) = '{0}' and Is_Cancel_Expenditure!=1 order by Expenditure_Name",
Expenditure_Name,
Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    ilist.Add(Convert.ToInt32(row["Expenditure_Code"]) + "|" +
                        (Convert.ToString(row["Expenditure_Name"])).ToUpper() + "|" +
                        Convert.ToString(row["Is_Cancel_Expenditure"]));

                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;

    }

    [WebMethod]
    public static List<string> Getbankname(string bankname)
    {
        List<string> ilist = new List<string>();

        OperationClass opration = new OperationClass();
        try
        {

            string sql = string.Format(@"select Bank_id,Bank_Name,Account_No from tblBankMaster 
where (ltrim(rtrim(Bank_Name)) like '{0}%' or ltrim(rtrim(Account_No)) like '{0}%')",
bankname, Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    ilist.Add(Convert.ToInt32(row["Bank_id"]) + "|" +
                        Convert.ToString(row["Bank_Name"]).ToUpper() + "|" +
                        Convert.ToInt64(row["Account_No"]));

                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;

    }

    [WebMethod]
    public static void ViewFile(string detailsummary, string Expenditurename, string CompanyName, string isChequeCash, string startdate,string enddate)
    {
        try
        {
            OperationClass operationclass = new OperationClass();
            DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
            if (detailsummary == "1")
              // startdate = datestart.ToString("dd/MM/yyyy");
                //enddate = datestart.ToString("dd/MM/yyyy");
                HttpContext.Current.Session["FileName"] = CreatePRNReport1_HTML(dt, "BillPaymentReport", "admission", Expenditurename, CompanyName, isChequeCash,startdate,enddate);
            else if (detailsummary == "2")
                HttpContext.Current.Session["FileName"] = CreatePRNReport2_HTML(dt, "BillPaymentReport", "admission", Expenditurename, CompanyName, isChequeCash,startdate,enddate);
            else
                HttpContext.Current.Session["FileName"] = CreatePRNReport3_HTML(dt, "BillPaymentReport", "admission", Expenditurename, CompanyName, isChequeCash, startdate, enddate);
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    public static string CreatePRNReport1_HTML(DataTable dt, string FileName, string HeaderName, string Expenditurename, string CompanyName, string isChequeCash,string startdate,string enddate)
    {

        OperationClass operation = new OperationClass();
        decimal GrandTotal = 0;
        try
        {
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/"));
            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + FileName + ".html"));
            if (ff.Exists)
                ff.Delete();

            string schoolName = string.Format(@"select upper(companyname) companyname from tblcompanymaster where isselected=1");
            string name = operation.ExecuteScalar4Command(schoolName);
            string schoolAddress = string.Format(@"select address from tblcompanymaster where isselected=1");
            string address = operation.ExecuteScalar4Command(schoolAddress);
            StringBuilder sb = new StringBuilder();



            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<head>");
            sb.Append("<style type='text/css'>  .outertabletoptd  { text-align: center; border: solid 1px; border-color:#000000; border-left:0; } ");
            sb.Append(" .signborder { border:solid 1px; text-align: center; border-bottom:0; border-right:0;}");
            sb.Append(" .rightborder  { border-right:solid 1px; text-align: center; }");
            sb.Append(" .bottomborder  { border-bottom:solid 1px; text-align: center; }");
            sb.Append(" .bottomtopborder  { border-bottom:solid 1px; border-top:solid 1px; text-align: center; }");
            sb.Append(" .righttopborder  { border-top:solid 1px; border-right:solid 1px; text-align: center; }");
            sb.Append(" .startborder  { border-top:solid 1px; border-right:0; text-align: center; border-left: }");
            sb.Append(" .topborder  { border-top:solid 1px; text-align: center; }");
            sb.Append(" .leftborder  { border-left:solid 1px; text-align: center; }");
            sb.Append(" .lefttopborder  { border-left:solid 1px; border-top:solid 1px; text-align: center; }");
            sb.Append(" .leftbottomborder  { border-left:solid 1px; border-bottom:solid 1px;  text-align: center; }");
            sb.Append(" .leftbottomtopborder  { border-left:solid 1px; border-bottom:solid 1px; border-top:solid 1px;  text-align: center; }");
            sb.Append(" .leftbottomrightborder  { border-left:solid 1px;border-right:solid 1px;border-top:solid 1px;  text-align: center; }");
            sb.Append(" .zerorightborder  { border:solid 1px; }");
            sb.Append("div { border-top:solid 1px; border-bottom:solid 1px;  }");
            sb.Append("</style>");
            sb.Append("</head>");

            sb.Append("<div style='font-size:8.0pt; font-family:Calibri; border: solid 1px;'>");

            sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:30.0pt; font-family:Lucida Fax; width:100%;'>");
            sb.Append("<tr>");
            sb.Append("<td rowspan='3' style='text-align:left; width:15%;' >");
            sb.Append("<img style='width:90px;height:95px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/logo.gif")) + "\"/></td>");
            sb.Append("<td style='font-family:Lucida Fax; font-size:14pt; text-align:center;'>" + name + "</td>");
            sb.Append("</tr>");
            sb.Append("<tr><td style='font-family:Lucida Fax; font-size:10pt; text-align:center;'  >" + address + "</td></tr>");
            sb.Append("<tr><td style='font-family:Lucida Fax; font-size:14pt; text-align:center; font-weight:bold;'  >BILL PAYMENT REPORT : " + startdate + " - " + enddate + "</td></tr>");
            sb.Append("<tr><td style='font-family:Lucida Fax; font-size:10pt; text-align:right;' colspan='2' >" + DateTime.Now.ToString("dd/MM/yyyy hh:mm tt") + "</td></tr>");
            sb.Append("</table>");
            

            //sb.Append("<center><font size='5px';family='calibri'>2015-2016:LIST OF FAULTY / PENDING PRN STUDENTS</font></center>");

            sb.Append("<div>");

            sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:9.0pt; font-family:Calibri; width:100%;'>");
            if (Expenditurename.ToUpper() != "YYY")
                sb.Append("<tr><td colspan='12' style='height:40px; border-bottom:solid 1px;'><b>Expenditure Type: " + Expenditurename + "</b></td></tr>");
            if (CompanyName.ToUpper() != "YYY")
                sb.Append("<tr><td colspan='12' style='height:40px; border-bottom:solid 1px;'><b>Company Name: " + CompanyName + "</b></td></tr>");
            sb.Append("<tr>");
            sb.Append("<td style='width:2%;' class='rightborder'><b>Sr No.</b></td>");
            sb.Append("<td style='width:5%;' class='rightborder' ><b>Bill Sr No.</b></td>");
            if (CompanyName.ToUpper() == "YYY")
                sb.Append("<td style='width:15%;' class='rightborder'><b>Company Name</b></td>");
            sb.Append("<td style='width:5%;' class='rightborder'><b>Bill Invoice No</b></td>");
            sb.Append("<td style='width:2%;' class='rightborder' ><b>Date</b></td>");
            sb.Append("<td style='width:20%;' class='rightborder'><b>Particulars</b></td>");
            sb.Append("<td style='width:5%;' class='rightborder'><b>Amount</b></td>");
            sb.Append("<td style='width:2%;' class='rightborder'><b>Status</b></td>");
            if (Expenditurename.ToUpper() == "YYY")
                sb.Append("<td style='width:10%;' class='rightborder'><b>Expenditure Type</b></td>");
            if (isChequeCash == "2")
                sb.Append("<td style='width:2%;' class='rightborder'><b>Mode of Payment</b></td>");
            sb.Append("<td style='width:2%;' class='rightborder'><b>Cheque No</b></td>");
            sb.Append("<td style='width:2%;' class='rightborder'><b>Voucher No</b></td>");
            sb.Append("<td style='width:10%;' class='rightborder'><b>Bank Name</b></td>");
            sb.Append("<td style='width:10%;' class='rightborder'><b>Account No</b></td>");
            sb.Append("</tr>");

            int y, m = 36;
            
            //int os = 35;
            int os = 20;
            string remark = "";
            int count = 1;

            DateTime dt1 = new DateTime();
            DateTime date;
            string date1 = "";
            string dateTimeString = "";

            for (y = 0; y < dt.Rows.Count; y++)
            {
                if (y >= os)
                {
                    if (y == os)
                    {
                        sb.Append("<div style='font-size:8.0pt; font-family:Calibri; border: solid 1px;'>");

                        if (y == 1)
                        {
                            sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:30.0pt; font-family:Lucida Fax; width:100%;'>");
                            sb.Append("<tr>");
                            sb.Append("<td rowspan='3' style='text-align:left; width:15%;'>");
                            sb.Append("<img style='width:90px;height:95px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/logo.gif")) + "\"/></td>");
                            sb.Append("<td style='font-family:Lucida Fax; font-size:14pt; text-align:center;'>" + name + "</td>");
                            sb.Append("</tr>");
                            sb.Append("<tr><td style='font-family:Lucida Fax; font-size:10pt; text-align:center;'  >" + address + "</td></tr>");
                            sb.Append("</table>");
                        
                        sb.Append("<center><font size='5px';family='calibri'>BILL PAYMENT REPORT</font></center>");
                        sb.Append("<div>");

                        }

                        sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:9.0pt; font-family:Calibri; width:100%;'>");

                        //os = os + 35;
                        os = os + 20;

                        sb.Append("<tr>");
                        sb.Append("<td style='width:2%;' class='rightborder'><b>Sr No.</b></td>");
                        sb.Append("<td style='width:5%;' class='rightborder' ><b>Bill Sr No.</b></td>");
                        if (CompanyName.ToUpper() == "YYY")
                            sb.Append("<td style='width:15%;' class='rightborder'><b>Company Name</b></td>");
                        sb.Append("<td style='width:5%;' class='rightborder'><b>Bill Invoice No</b></td>");
                        sb.Append("<td style='width:2%;' class='rightborder' ><b>Date</b></td>");
                        sb.Append("<td style='width:20%;' class='rightborder'><b>Particulars</b></td>");
                        sb.Append("<td style='width:5%;' class='rightborder'><b>Amount</b></td>");
                        sb.Append("<td style='width:2%;' class='rightborder'><b>Status</b></td>");
                        if (Expenditurename.ToUpper() == "YYY")
                            sb.Append("<td style='width:10%;' class='rightborder'><b>Expenditure Type</b></td>");
                        if (isChequeCash == "2")
                            sb.Append("<td style='width:2%;' class='rightborder'><b>Mode of Payment</b></td>");
                        sb.Append("<td style='width:2%;' class='rightborder'><b>Cheque No</b></td>");
                        sb.Append("<td style='width:2%;' class='rightborder'><b>Voucher No</b></td>");
                        sb.Append("<td style='width:10%;' class='rightborder'><b>Bank Name</b></td>");
                        sb.Append("<td style='width:10%;' class='rightborder'><b>Account No</b></td>");
                        sb.Append("</tr>");

                        sb.Append("<tr>");

                        sb.Append("<td style='width:2%;text-align:center;' class='righttopborder'>" + count + "</td>");
                        sb.Append("<td style='width:5%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["Bill_Id"]) + "</td>");
                        if (CompanyName.ToUpper() == "YYY")
                            sb.Append("<td style='width:15%;text-align:left;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["CompanyExpense_Name"]) + "</td>");
                        sb.Append("<td style='width:5%;text-align:left;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["Bill Invoice No"]) + "</td>");
                        #region Date

                        if (Convert.ToInt32(dt.Rows[y]["Is_Cheque_Cash"]) == 3)
                        {
                            dt1 = Convert.ToDateTime(dt.Rows[y]["Cheque_Date"]);
                        }
                        else if (Convert.ToInt32(dt.Rows[y]["Is_Cheque_Cash"]) == 4)
                        {
                            dt1 = Convert.ToDateTime(dt.Rows[y]["Cash_Date"]);
                        }
                        else if (Convert.ToInt32(dt.Rows[y]["Is_Cheque_Cash"]) == 5)
                        {
                            dt1 = Convert.ToDateTime(dt.Rows[y]["Ecs_Date"]);
                        }
                        else
                        {
                            if (Convert.ToInt32(dt.Rows[y]["Is_BillPaid_UnPaid"]) == 0)
                            {
                                dt1 = Convert.ToDateTime(dt.Rows[y]["Created_On"]);
                            }
                            else
                            {
                            }
                        }

                        dateTimeString = dt1.ToString("MM/dd/yyyy");
                        if (dateTimeString != "null" && dateTimeString != "" && dateTimeString != "MM/dd/yyyy" && dateTimeString != null)
                        {
                            date = DateTime.ParseExact(dateTimeString, "MM/dd/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                            date1 = Convert.ToString(date.ToString("dd/MM/yyyy"));
                        }
                        sb.Append("<td style='width:2%;text-align:center;' class='righttopborder'>" + date1 + "</td>");
                        #endregion
                        sb.Append("<td style='width:20%;text-align:left;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["Particulars"]) + "</td>");
                        sb.Append("<td style='width:5%;text-align:right;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["AmountToPay"]) + "</td>");

                        GrandTotal += Convert.ToDecimal(dt.Rows[y]["AmountToPay"]);

                        if (Convert.ToInt32(dt.Rows[y]["Is_BillPaid_UnPaid"]) == 0)
                            sb.Append("<td style='width:2%;text-align:left;' class='righttopborder'>UnPaid</td>");
                        else
                            sb.Append("<td style='width:2%;text-align:left;' class='righttopborder'>Paid</td>");
                        if (Expenditurename.ToUpper() == "YYY")
                            sb.Append("<td style='width:10%;text-align:left;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["Expenditure_Name"]) + "</td>");
                        if (isChequeCash == "2")
                        {
                            if (Convert.ToInt32(dt.Rows[y]["Is_cheque_cash"]) == 3)
                                sb.Append("<td style='width:2%;text-align:left;' class='righttopborder'>Cheque</td>");
                            else if (Convert.ToInt32(dt.Rows[y]["Is_cheque_cash"]) == 4)
                                sb.Append("<td style='width:2%;text-align:left;' class='righttopborder'>Cash</td>");
                            else
                                sb.Append("<td style='width:2%;text-align:left;' class='righttopborder'>ECS</td>");
                        }
                        if (Convert.ToString(dt.Rows[y]["chequeno"]) != "0")
                        {
                            sb.Append("<td style='width:2%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["chequeno"]) + "</td>");
                            sb.Append("<td style='width:2%;text-align:center;' class='righttopborder'>&nbsp;</td>");
                            sb.Append("<td style='width:10%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["bankname"]) + "</td>");
                            sb.Append("<td style='width:10%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["AccountNo"]) + "</td>");
                        }
                        else
                        {
                            sb.Append("<td style='width:2%;text-align:center;' class='righttopborder'></td>");
                            sb.Append("<td style='width:2%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["Voucher_NO"]) + "</td>");
                            sb.Append("<td style='width:10%;text-align:center;' class='righttopborder'></td>");
                            sb.Append("<td style='width:10%;text-align:center;' class='righttopborder'></td>");
                        }

                        sb.Append("</tr>");
                        count++;
                    }
                    if ((y + 1) == dt.Rows.Count)
                    {
                        sb.Append("<tr>");

                        sb.Append("<td style='width:2%;text-align:center;' class='righttopborder'>" + count + "</td>");
                        sb.Append("<td style='width:5%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["Bill_Id"]) + "</td>");
                        if (CompanyName.ToUpper() == "YYY")
                            sb.Append("<td style='width:15%;text-align:left;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["CompanyExpense_Name"]) + "</td>");
                        sb.Append("<td style='width:5%;text-align:left;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["Bill Invoice No"]) + "</td>");
                        #region Date

                        if (Convert.ToInt32(dt.Rows[y]["Is_Cheque_Cash"]) == 3)
                        {
                            dt1 = Convert.ToDateTime(dt.Rows[y]["Cheque_Date"]);
                        }
                        else if (Convert.ToInt32(dt.Rows[y]["Is_Cheque_Cash"]) == 4)
                        {
                            dt1 = Convert.ToDateTime(dt.Rows[y]["Cash_Date"]);
                        }
                        else if (Convert.ToInt32(dt.Rows[y]["Is_Cheque_Cash"]) == 5)
                        {
                            dt1 = Convert.ToDateTime(dt.Rows[y]["Ecs_Date"]);
                        }
                        else
                        {
                            if (Convert.ToInt32(dt.Rows[y]["Is_BillPaid_UnPaid"]) == 0)
                            {
                                dt1 = Convert.ToDateTime(dt.Rows[y]["Created_On"]);
                            }
                            else
                            {
                            }
                        }

                        dateTimeString = dt1.ToString("MM/dd/yyyy");
                        if (dateTimeString != "null" && dateTimeString != "" && dateTimeString != "MM/dd/yyyy" && dateTimeString != null)
                        {
                            date = DateTime.ParseExact(dateTimeString, "MM/dd/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                            date1 = Convert.ToString(date.ToString("dd/MM/yyyy"));
                        }
                        sb.Append("<td style='width:2%;text-align:center;' class='righttopborder'>" + date1 + "</td>");
                        #endregion
                        sb.Append("<td style='width:20%;text-align:left;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["Particulars"]) + "</td>");
                        sb.Append("<td style='width:5%;text-align:right;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["AmountToPay"]) + "</td>");

                        GrandTotal += Convert.ToDecimal(dt.Rows[y]["AmountToPay"]);

                        if (Convert.ToInt32(dt.Rows[y]["Is_BillPaid_UnPaid"]) == 0)
                            sb.Append("<td style='width:2%;text-align:left;' class='righttopborder'>UnPaid</td>");
                        else
                            sb.Append("<td style='width:2%;text-align:left;' class='righttopborder'>Paid</td>");
                        if (Expenditurename.ToUpper() == "YYY")
                            sb.Append("<td style='width:10%;text-align:left;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["Expenditure_Name"]) + "</td>");
                        if (isChequeCash == "2")
                        {
                            if (Convert.ToInt32(dt.Rows[y]["Is_cheque_cash"]) == 3)
                                sb.Append("<td style='width:2%;text-align:left;' class='righttopborder'>Cheque</td>");
                            else if (Convert.ToInt32(dt.Rows[y]["Is_cheque_cash"]) == 4)
                                sb.Append("<td style='width:2%;text-align:left;' class='righttopborder'>Cash</td>");
                            else
                                sb.Append("<td style='width:2%;text-align:left;' class='righttopborder'>ECS</td>");
                        }
                        if (Convert.ToString(dt.Rows[y]["chequeno"]) != "0")
                        {
                            sb.Append("<td style='width:2%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["chequeno"]) + "</td>");
                            sb.Append("<td style='width:2%;text-align:center;' class='righttopborder'>&nbsp;</td>");
                            sb.Append("<td style='width:10%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["bankname"]) + "</td>");
                            sb.Append("<td style='width:10%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["AccountNo"]) + "</td>");
                        }
                        else
                        {
                            sb.Append("<td style='width:2%;text-align:center;' class='righttopborder'></td>");
                            sb.Append("<td style='width:2%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["Voucher_NO"]) + "</td>");
                            sb.Append("<td style='width:10%;text-align:center;' class='righttopborder'></td>");
                            sb.Append("<td style='width:10%;text-align:center;' class='righttopborder'></td>");
                        }

                        sb.Append("</tr>");
                        count++;

                    }
                }
                else
                {
                    sb.Append("<tr>");

                    sb.Append("<td style='width:2%;text-align:center;' class='righttopborder'>" + count + "</td>");
                    sb.Append("<td style='width:5%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["Bill_Id"]) + "</td>");
                    if (CompanyName.ToUpper() == "YYY")
                        sb.Append("<td style='width:15%;text-align:left;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["CompanyExpense_Name"]) + "</td>");
                    sb.Append("<td style='width:5%;text-align:left;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["Bill Invoice No"]) + "</td>");
                    #region Date

                    if (Convert.ToInt32(dt.Rows[y]["Is_Cheque_Cash"]) == 3)
                    {
                        dt1 = Convert.ToDateTime(dt.Rows[y]["Cheque_Date"]);
                    }
                    else if (Convert.ToInt32(dt.Rows[y]["Is_Cheque_Cash"]) == 4)
                    {
                        dt1 = Convert.ToDateTime(dt.Rows[y]["Cash_Date"]);
                    }
                    else if (Convert.ToInt32(dt.Rows[y]["Is_Cheque_Cash"]) == 5)
                    {
                        dt1 = Convert.ToDateTime(dt.Rows[y]["Ecs_Date"]);
                    }
                    else
                    {
                        if (Convert.ToInt32(dt.Rows[y]["Is_BillPaid_UnPaid"]) == 0)
                        {
                            dt1 = Convert.ToDateTime(dt.Rows[y]["Created_On"]);
                        }
                        else
                        {
                        }
                    }

                    dateTimeString = dt1.ToString("MM/dd/yyyy");
                    if (dateTimeString != "null" && dateTimeString != "" && dateTimeString != "MM/dd/yyyy" && dateTimeString != null)
                    {
                        date = DateTime.ParseExact(dateTimeString, "MM/dd/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                        date1 = Convert.ToString(date.ToString("dd/MM/yyyy"));
                    }
                    sb.Append("<td style='width:2%;text-align:center;' class='righttopborder'>" + date1 + "</td>");
                    #endregion
                    sb.Append("<td style='width:20%;text-align:left;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["Particulars"]) + "</td>");
                    sb.Append("<td style='width:5%;text-align:right;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["AmountToPay"]) + "</td>");
                    GrandTotal += Convert.ToDecimal(dt.Rows[y]["AmountToPay"]);

                    if (Convert.ToInt32(dt.Rows[y]["Is_BillPaid_UnPaid"]) == 0)
                        sb.Append("<td style='width:2%;text-align:left;' class='righttopborder'>UnPaid</td>");
                    else
                        sb.Append("<td style='width:2%;text-align:left;' class='righttopborder'>Paid</td>");
                    if (Expenditurename.ToUpper() == "YYY")
                        sb.Append("<td style='width:10%;text-align:left;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["Expenditure_Name"]) + "</td>");
                    if (isChequeCash == "2")
                    {
                        if (Convert.ToInt32(dt.Rows[y]["Is_cheque_cash"]) == 3)
                            sb.Append("<td style='width:2%;text-align:left;' class='righttopborder'>Cheque</td>");
                        else if (Convert.ToInt32(dt.Rows[y]["Is_cheque_cash"]) == 4)
                            sb.Append("<td style='width:2%;text-align:left;' class='righttopborder'>Cash</td>");
                        else
                            sb.Append("<td style='width:2%;text-align:left;' class='righttopborder'>ECS</td>");
                    }
                    if (Convert.ToString(dt.Rows[y]["chequeno"]) != "0")
                    {
                        sb.Append("<td style='width:2%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["chequeno"]) + "</td>");
                        sb.Append("<td style='width:2%;text-align:center;' class='righttopborder'></td>");
                        sb.Append("<td style='width:10%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["bankname"]) + "</td>");
                        sb.Append("<td style='width:10%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["AccountNo"]) + "</td>");
                    }
                    else
                    {
                        sb.Append("<td style='width:2%;text-align:center;' class='righttopborder'></td>");
                        sb.Append("<td style='width:2%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["Voucher_NO"]) + "</td>");
                        sb.Append("<td style='width:10%;text-align:center;' class='righttopborder'></td>");
                        sb.Append("<td style='width:10%;text-align:center;' class='righttopborder'></td>");
                    }

                    sb.Append("</tr>");
                    count++;
                    if (os - (y + 1) == 0)
                    {
                        sb.Append("</table>");
                        sb.Append("</div>");
                        sb.Append("</div>");
                        if (dt.Rows.Count > m)
                            sb.Append("<p style='page-break-after:always'></p>");

                    }
                }
            }

            sb.Append("<tr style='font-weight:bold;'>");
            sb.Append("<td style='width:2%;text-align:right;' class='righttopborder' colspan='6'>TOTAL</td>");
            sb.Append("<td style='width:2%;text-align:left;' class='righttopborder' colspan='7'>" + GrandTotal + "</td>");
            sb.Append("</tr>");       

            if (os - (y + 1) != 0)
            {
                sb.Append("</table>");
                sb.Append("</div>");
                sb.Append("</div>");
            }
            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false))
            {
                sw.WriteLine(sb);
                sw.Close();
                sb = null;
            }
        }
        catch (Exception m)
        {

        }
        return FileName + ".html";
    }

    public static string CreatePRNReport2_HTML(DataTable dt, string FileName, string HeaderName, string Expenditurename, string CompanyName, string isChequeCash, string startdate, string enddate)
    {

        OperationClass operation = new OperationClass();
        try
        {
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/"));
            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + FileName + ".html"));
            if (ff.Exists)
                ff.Delete();

            string schoolName = string.Format(@"select upper(companyname) companyname from tblcompanymaster where isselected=1");
            string name = operation.ExecuteScalar4Command(schoolName);
            string schoolAddress = string.Format(@"select address from tblcompanymaster where isselected=1");
            string address = operation.ExecuteScalar4Command(schoolAddress);
            StringBuilder sb = new StringBuilder();



            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<head>");
            sb.Append("<style type='text/css'>  .outertabletoptd  { text-align: center; border: solid 1px; border-color:#000000; border-left:0; } ");
            sb.Append(" .signborder { border:solid 1px; text-align: center; border-bottom:0; border-right:0;}");
            sb.Append(" .rightborder  { border-right:solid 1px; text-align: center; }");
            sb.Append(" .bottomborder  { border-bottom:solid 1px; text-align: center; }");
            sb.Append(" .bottomtopborder  { border-bottom:solid 1px; border-top:solid 1px; text-align: center; }");
            sb.Append(" .righttopborder  { border-top:solid 1px; border-right:solid 1px; text-align: center; }");
            sb.Append(" .startborder  { border-top:solid 1px; border-right:0; text-align: center; border-left: }");
            sb.Append(" .topborder  { border-top:solid 1px; text-align: center; }");
            sb.Append(" .leftborder  { border-left:solid 1px; text-align: center; }");
            sb.Append(" .lefttopborder  { border-left:solid 1px; border-top:solid 1px; text-align: center; }");
            sb.Append(" .leftbottomborder  { border-left:solid 1px; border-bottom:solid 1px;  text-align: center; }");
            sb.Append(" .leftbottomtopborder  { border-left:solid 1px; border-bottom:solid 1px; border-top:solid 1px;  text-align: center; }");
            sb.Append(" .leftbottomrightborder  { border-left:solid 1px;border-right:solid 1px;border-top:solid 1px;  text-align: center; }");
            sb.Append(" .zerorightborder  { border:solid 1px; }");
            sb.Append("div { border-top:solid 1px; border-bottom:solid 1px;  }");
            sb.Append("</style>");
            sb.Append("</head>");

            sb.Append("<div style='font-size:8.0pt; font-family:Calibri; border: solid 1px;'>");

            sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:30.0pt; font-family:Lucida Fax; width:100%;'>");
            sb.Append("<tr>");
            sb.Append("<td rowspan='3' style='text-align:left; width:15%;' >");
            sb.Append("<img style='width:90px;height:95px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/logo.gif")) + "\"/></td>");
            sb.Append("<td style='font-family:Lucida Fax; font-size:14pt; text-align:center;'>" + name + "</td>");
            sb.Append("</tr>");
            sb.Append("<tr><td style='font-family:Lucida Fax; font-size:10pt; text-align:center;'  >" + address + "</td></tr>");
            sb.Append("<tr><td style='font-family:Lucida Fax; font-size:10pt; text-align:center;'  >BILL PAYMENT REPORT " + startdate + " - " + enddate + "</td></tr>");
            sb.Append("<tr><td style='font-family:Lucida Fax; font-size:10pt; text-align:right;' colspan='2' >"+DateTime.Now.ToString("dd/MM/yyyy hh:mm tt")+"</td></tr>");
            sb.Append("</table>");

            //sb.Append("<center><font size='5px';family='calibri'>BILL PAYMENT REPORT</font></center>");

            sb.Append("<div>");

            sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:9.0pt; font-family:Calibri; width:100%;'>");
            sb.Append("<tr>");
            sb.Append("<td style='width:5%;' class='rightborder'><b>Sr No.</b></td>");
            sb.Append("<td style='width:45%;' class='rightborder' ><b>Expenditure Name</b></td>");
            sb.Append("<td style='width:10%;' class='rightborder'><b>Cash</b></td>");
            sb.Append("<td style='width:10%;' class='rightborder' ><b>Cheque</b></td>");
            sb.Append("<td style='width:10%;' class='rightborder'><b>Ecs</b></td>");
            sb.Append("<td style='width:10%;' class='rightborder'><b>Balance</b></td>");
            sb.Append("<td style='width:10%;' class='rightborder'><b>Amount</b></td>");
            sb.Append("</tr>");

            int y, m = 36;
            int os = 35;
            string remark = "";
            int count = 1;

            DateTime dt1 = new DateTime();
            DateTime date;
            string date1 = "";
            string dateTimeString = "";
            decimal CashAmt = 0, chequeAmt = 0, EcsAmt = 0;
            decimal TotalAmt = 0;
            for (y = 0; y < dt.Rows.Count; y++)
            {
                if (y >= os)
                {
                    if (y == os)
                    {
                        //For Repeating Header ON PageBreak

                        //sb.Append("<div style='font-size:8.0pt; font-family:Calibri; border: solid 1px;'>");

                        //sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:30.0pt; font-family:Lucida Fax; width:100%;'>");
                        //sb.Append("<tr>");
                        //sb.Append("<td rowspan='3' style='text-align:left; width:15%;'>");
                        //sb.Append("<img style='width:90px;height:95px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/logo.gif")) + "\"/></td>");
                        //sb.Append("<td style='font-family:Lucida Fax; font-size:14pt; text-align:center;'>" + name + "</td>");
                        //sb.Append("</tr>");
                        //sb.Append("<tr><td style='font-family:Lucida Fax; font-size:10pt; text-align:center;'  >" + address + "</td></tr>");
                        //sb.Append("</table>");

                        //sb.Append("<center><font size='5px';family='calibri'>2015-2016:LIST OF FAULTY / PENDING PRN STUDENTS</font></center>");

                        //sb.Append("<div>");

                        sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:9.0pt; font-family:Calibri; width:100%;border: solid 1px;''>");

                        os = os + 35;
                        sb.Append("<tr>");
                        sb.Append("<td style='width:5%;' class='rightborder'><b>Sr No.</b></td>");
                        sb.Append("<td style='width:45%;' class='rightborder' ><b>Expenditure Name</b></td>");
                        sb.Append("<td style='width:10%;' class='rightborder'><b>Cash</b></td>");
                        sb.Append("<td style='width:10%;' class='rightborder' ><b>Cheque</b></td>");
                        sb.Append("<td style='width:10%;' class='rightborder'><b>Ecs</b></td>");
                        sb.Append("<td style='width:10%;' class='rightborder'><b>Balance</b></td>");
                        sb.Append("<td style='width:10%;' class='rightborder'><b>Amount</b></td>");
                        sb.Append("</tr>");

                        sb.Append("<tr>");
                        sb.Append("<td style='width:5%;text-align:center;' class='righttopborder'>" + count + "</td>");
                        sb.Append("<td style='width:45%;text-align:left;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["Expenditure_Name"]) + "</td>");
                        sb.Append("<td style='width:10%;text-align:right;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["Cash_Amount"]) + "</td>");
                        sb.Append("<td style='width:10%;text-align:right;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["Cheque_Amount"]) + "</td>");
                        sb.Append("<td style='width:10%;text-align:right;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["Ecs_Amount"]) + "</td>");
                        sb.Append("<td style='width:10%;text-align:right;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["balance_amount"]) + "</td>");
                        sb.Append("<td style='width:10%;text-align:right;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["AmountToPay"]) + "</td>");
                        sb.Append("</tr>");

                        CashAmt += Convert.ToDecimal(dt.Rows[y]["Cash_Amount"] == DBNull.Value ? 0 : dt.Rows[y]["Cash_Amount"]);
                        chequeAmt += Convert.ToDecimal(dt.Rows[y]["Cheque_Amount"] == DBNull.Value ? 0 : dt.Rows[y]["Cheque_Amount"]);
                        EcsAmt += Convert.ToDecimal(dt.Rows[y]["Ecs_Amount"] == DBNull.Value ? 0 : dt.Rows[y]["Ecs_Amount"]);
                        //TotalAmt += Convert.ToDecimal(dt.Rows[y]["AmountToPay"] == DBNull.Value ? 0 : dt.Rows[y]["AmountToPay"]);

                        count++;
                    }
                    if ((y + 1) == dt.Rows.Count)
                    {
                        sb.Append("<tr>");
                        sb.Append("<td style='width:5%;text-align:center;' class='righttopborder'>" + count + "</td>");
                        sb.Append("<td style='width:45%;text-align:left;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["Expenditure_Name"]) + "</td>");
                        sb.Append("<td style='width:10%;text-align:right;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["Cash_Amount"]) + "</td>");
                        sb.Append("<td style='width:10%;text-align:right;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["Cheque_Amount"]) + "</td>");
                        sb.Append("<td style='width:10%;text-align:right;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["Ecs_Amount"]) + "</td>");
                        sb.Append("<td style='width:10%;text-align:right;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["balance_amount"]) + "</td>");
                        sb.Append("<td style='width:10%;text-align:right;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["AmountToPay"]) + "</td>");
                        sb.Append("</tr>");

                        CashAmt += Convert.ToDecimal(dt.Rows[y]["Cash_Amount"] == DBNull.Value ? 0 : dt.Rows[y]["Cash_Amount"]);
                        chequeAmt += Convert.ToDecimal(dt.Rows[y]["Cheque_Amount"] == DBNull.Value ? 0 : dt.Rows[y]["Cheque_Amount"]);
                        EcsAmt += Convert.ToDecimal(dt.Rows[y]["Ecs_Amount"] == DBNull.Value ? 0 : dt.Rows[y]["Ecs_Amount"]);
                        //TotalAmt += Convert.ToDecimal(dt.Rows[y]["AmountToPay"] == DBNull.Value ? 0 : dt.Rows[y]["AmountToPay"]);
                        count++;

                    }
                }
                else
                {
                    sb.Append("<tr>");
                    sb.Append("<td style='width:5%;text-align:center;' class='righttopborder'>" + count + "</td>");
                    sb.Append("<td style='width:45%;text-align:left;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["Expenditure_Name"]) + "</td>");
                    sb.Append("<td style='width:10%;text-align:right;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["Cash_Amount"]) + "</td>");
                    sb.Append("<td style='width:10%;text-align:right;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["Cheque_Amount"]) + "</td>");
                    sb.Append("<td style='width:10%;text-align:right;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["Ecs_Amount"]) + "</td>");
                    sb.Append("<td style='width:10%;text-align:right;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["balance_amount"]) + "</td>");
                    sb.Append("<td style='width:10%;text-align:right;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["AmountToPay"]) + "</td>");

                    CashAmt += Convert.ToDecimal(dt.Rows[y]["Cash_Amount"] == DBNull.Value ? 0 : dt.Rows[y]["Cash_Amount"]);
                    chequeAmt += Convert.ToDecimal(dt.Rows[y]["Cheque_Amount"] == DBNull.Value ? 0 : dt.Rows[y]["Cheque_Amount"]);
                    EcsAmt += Convert.ToDecimal(dt.Rows[y]["Ecs_Amount"] ==  DBNull.Value ? 0 : dt.Rows[y]["Ecs_Amount"]);

                    

                    sb.Append("</tr>");
                    count++;
                    if (os - (y + 1) == 0)
                    {
                        sb.Append("</table>");
                        sb.Append("</div>");
                        sb.Append("</div>");
                        if (dt.Rows.Count > m)
                            sb.Append("<p style='page-break-after:always'></p>");

                    }
                }
            }

            TotalAmt += CashAmt + chequeAmt + EcsAmt;
            sb.Append("<tr style='font-weight:bold;text-align:right;'><td style='width:10%;text-align:right;' class='righttopborder' colspan='2'>TOTAL : </td><td class='righttopborder' align='right'>" + CashAmt + "</td><td class='righttopborder' align='right'>" + chequeAmt + "</td><td class='righttopborder' align='right'>" + EcsAmt + "</td><td class='righttopborder' align='right'></td><td class='righttopborder' align='right'>" + TotalAmt + "</td></tr>");

            if (os - (y + 1) != 0)
            {
                sb.Append("</table>");
                sb.Append("</div>");
                sb.Append("</div>");
            }
            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false))
            {
                sw.WriteLine(sb);
                sw.Close();
                sb = null;
            }
        }
        catch (Exception m)
        {

        }
        return FileName + ".html";
    }

    public static string CreatePRNReport3_HTML(DataTable dt, string FileName, string HeaderName, string Expenditurename, string CompanyName, string isChequeCash, string startdate, string enddate)
    {
         
        OperationClass operation = new OperationClass();
        try
        {
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/"));
            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + FileName + ".html"));
            if (ff.Exists)
                ff.Delete();

            string schoolName = string.Format(@"select upper(companyname) companyname from tblcompanymaster where isselected=1");
            string name = operation.ExecuteScalar4Command(schoolName);
            string schoolAddress = string.Format(@"select address from tblcompanymaster where isselected=1");
            string address = operation.ExecuteScalar4Command(schoolAddress);
            StringBuilder sb = new StringBuilder();



            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<head>");
            sb.Append("<style type='text/css'>  .outertabletoptd  { text-align: center; border: solid 1px; border-color:#000000; border-left:0; } ");
            sb.Append(" .signborder { border:solid 1px; text-align: center; border-bottom:0; border-right:0;}");
            sb.Append(" .rightborder  { border-right:solid 1px; text-align: center; }");
            sb.Append(" .bottomborder  { border-bottom:solid 1px; text-align: center; }");
            sb.Append(" .bottomtopborder  { border-bottom:solid 1px; border-top:solid 1px; text-align: center; }");
            sb.Append(" .righttopborder  { border-top:solid 1px; border-right:solid 1px; text-align: center; }");
            sb.Append(" .startborder  { border-top:solid 1px; border-right:0; text-align: center; border-left: }");
            sb.Append(" .topborder  { border-top:solid 1px; text-align: center; }");
            sb.Append(" .leftborder  { border-left:solid 1px; text-align: center; }");
            sb.Append(" .lefttopborder  { border-left:solid 1px; border-top:solid 1px; text-align: center; }");
            sb.Append(" .leftbottomborder  { border-left:solid 1px; border-bottom:solid 1px;  text-align: center; }");
            sb.Append(" .leftbottomtopborder  { border-left:solid 1px; border-bottom:solid 1px; border-top:solid 1px;  text-align: center; }");
            sb.Append(" .leftbottomrightborder  { border-left:solid 1px;border-right:solid 1px;border-top:solid 1px;  text-align: center; }");
            sb.Append(" .zerorightborder  { border:solid 1px; }");
            sb.Append("div { border-top:solid 1px; border-bottom:solid 1px;  }");
            sb.Append("</style>");
            sb.Append("</head>");

            sb.Append("<div style='font-size:8.0pt; font-family:Calibri; border: solid 1px;'>");

            sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:30.0pt; font-family:Lucida Fax; width:100%;'>");
            sb.Append("<tr>");
            sb.Append("<td rowspan='3' style='text-align:left; width:15%;' >");
            sb.Append("<img style='width:90px;height:95px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/logo.gif")) + "\"/></td>");
            sb.Append("<td style='font-family:Lucida Fax; font-size:14pt; text-align:center;'>" + name + "</td>");
            sb.Append("</tr>");
            sb.Append("<tr><td style='font-family:Lucida Fax; font-size:10pt; text-align:center;'  >" + address + "</td></tr>");
            sb.Append("<tr><td style='font-family:Lucida Fax; font-size:10pt; text-align:center;'  >BILL PAYMENT REPORT " + startdate + " - " + enddate + "</td></tr>");
            sb.Append("<tr><td style='font-family:Lucida Fax; font-size:10pt; text-align:right;' colspan='2' >" + DateTime.Now.ToString("dd/MM/yyyy hh:mm tt") + "</td></tr>");
            sb.Append("</table>");

            //sb.Append("<center><font size='5px';family='calibri'>BILL PAYMENT REPORT</font></center>");

            sb.Append("<div>");

            sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:9.0pt; font-family:Calibri; width:100%;'>");
            sb.Append("<tr>");
            sb.Append("<td style='width:2%;' class='rightborder'><b>Sr No.</b></td>");
            sb.Append("<td style='width:15%;' class='rightborder' ><b>Company Name</b></td>");
            sb.Append("<td style='width:7%;' class='rightborder'><b>Company Code</b></td>");
            sb.Append("<td style='width:12%;' class='rightborder' ><b>Address</b></td>");
            sb.Append("<td style='width:30%;' class='rightborder'><b>Bill Serial No</b></td>");
            sb.Append("<td style='width:5%;' class='rightborder'><b>Total Bill</b></td>");
            sb.Append("<td style='width:10%;' class='rightborder'><b>Total Amount Paid <br/> To The Company</b></td>");
            sb.Append("</tr>");

            int y, m = 16;
            int os = 15;
            int count = 1;

            decimal TotalBill = 0, TotalPaid = 0; 
            
            for (y = 0; y < dt.Rows.Count; y++)
            {
                if (y >= os)
                {
                    if (y == os)
                    {
                        
                        sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:9.0pt; font-family:Calibri; width:100%;border: solid 1px;''>");

                        os = os + 15;
                        sb.Append("<tr>");
                        sb.Append("<td style='width:2%;' class='rightborder'><b>Sr No.</b></td>");
                        sb.Append("<td style='width:15%;' class='rightborder' ><b>Company Name</b></td>");
                        sb.Append("<td style='width:7%;' class='rightborder'><b>Company Code</b></td>");
                        sb.Append("<td style='width:12%;' class='rightborder' ><b>Address</b></td>");
                        sb.Append("<td style='width:30%;' class='rightborder'><b>Bill Serial No</b></td>");
                        sb.Append("<td style='width:5%;' class='rightborder'><b>Total Bill</b></td>");
                        sb.Append("<td style='width:10%;' class='rightborder'><b>Total Amount Paid <br/> To The Company</b></td>");
                        sb.Append("</tr>");

                        sb.Append("<tr>");
                        sb.Append("<td style='width:2%;text-align:center;' class='righttopborder'>" + count + "</td>");
                        sb.Append("<td style='width:15%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["CompanyExpense_Name"]) + "</td>");
                        sb.Append("<td style='width:7%;text-align:right;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["CompanyExpense_code"]) + "</td>");
                        sb.Append("<td style='width:12%;text-align:left;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["CompanyExpense_Address"]) + "</td>");
                        sb.Append("<td style='width:30%;text-align:right;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["BillNo"]) + "</td>");
                        sb.Append("<td style='width:5%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["Total Bills"]) + "</td>");
                        sb.Append("<td style='width:10%;text-align:right;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["PaidAmount"]) + "</td>");
                        sb.Append("</tr>");

                        TotalBill += Convert.ToDecimal(dt.Rows[y]["Total Bills"] == DBNull.Value ? 0 : dt.Rows[y]["Total Bills"]);
                        TotalPaid += Convert.ToDecimal(dt.Rows[y]["PaidAmount"] == DBNull.Value ? 0 : dt.Rows[y]["PaidAmount"]);
                        
                        count++;
                    }
                    if ((y + 1) == dt.Rows.Count)
                    {

                        sb.Append("<tr>");
                        sb.Append("<td style='width:2%;text-align:center;' class='righttopborder'>" + count + "</td>");
                        sb.Append("<td style='width:15%;text-align:left;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["CompanyExpense_Name"]) + "</td>");
                        sb.Append("<td style='width:7%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["CompanyExpense_code"]) + "</td>");
                        sb.Append("<td style='width:12%;text-align:left;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["CompanyExpense_Address"]) + "</td>");
                        sb.Append("<td style='width:30%;text-align:right;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["BillNo"]) + "</td>");
                        sb.Append("<td style='width:5%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["Total Bills"]) + "</td>");
                        sb.Append("<td style='width:10%;text-align:right;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["PaidAmount"]) + "</td>");
                        sb.Append("</tr>");
                        
                        TotalBill += Convert.ToDecimal(dt.Rows[y]["Total Bills"] == DBNull.Value ? 0 : dt.Rows[y]["Total Bills"]);
                        TotalPaid += Convert.ToDecimal(dt.Rows[y]["PaidAmount"] == DBNull.Value ? 0 : dt.Rows[y]["PaidAmount"]);
                        count++;

                    }
                }
                else
                {
                    sb.Append("<tr>");
                    sb.Append("<td style='width:2%;text-align:center;' class='righttopborder'>" + count + "</td>");
                    sb.Append("<td style='width:15%;text-align:left;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["CompanyExpense_Name"]) + "</td>");
                    sb.Append("<td style='width:7%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["CompanyExpense_code"]) + "</td>");
                    sb.Append("<td style='width:12%;text-align:left;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["CompanyExpense_Address"]) + "</td>");
                    sb.Append("<td style='width:30%;text-align:right;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["BillNo"]) + "</td>");
                    sb.Append("<td style='width:5%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["Total Bills"]) + "</td>");
                    sb.Append("<td style='width:10%;text-align:right;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["PaidAmount"]) + "</td>");
                    sb.Append("</tr>");

                    TotalBill += Convert.ToDecimal(dt.Rows[y]["Total Bills"] == DBNull.Value ? 0 : dt.Rows[y]["Total Bills"]);
                    TotalPaid += Convert.ToDecimal(dt.Rows[y]["PaidAmount"] == DBNull.Value ? 0 : dt.Rows[y]["PaidAmount"]);

                    count++;
                    if (os - (y + 1) == 0)
                    {
                        sb.Append("</table>");
                        sb.Append("</div>");
                        sb.Append("</div>");
                        if (dt.Rows.Count > m)
                            sb.Append("<p style='page-break-after:always'></p>");

                    }
                }
            }

            
            //sb.Append("<tr style='font-weight:bold;text-align:right;'><td style='width:10%;text-align:right;' class='righttopborder' colspan='5'>TOTAL : </td><td class='righttopborder' align='right'>" + TotalBill + "</td><td class='righttopborder' align='right'>" + TotalPaid + "</td></tr>");
            sb.Append("<tr style='font-weight:bold;text-align:right;'><td style='width:10%;text-align:right;' class='righttopborder' colspan='6'>TOTAL : </td><td class='righttopborder' align='right'>" + TotalPaid + "</td></tr>");


            if (os - (y + 1) != 0)
            {
                sb.Append("</table>");
                sb.Append("</div>");
                sb.Append("</div>");
            }
            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false))
            {
                sw.WriteLine(sb);
                  sw.Close();
                sb = null;
            }
        }
        catch (Exception m)
        {

        }
        return FileName + ".html";
    }


    [WebMethod] 
    public static List<BusinessEntities> GetBillPaymentDetailsCompanyWise(string detailsummary, string startdate, string enddate, int companyCode, int expenditureCode, string CompanyName, string Expenditurename, string status, string isChequeCash, string collegeSchool, string bankname, Int32 bankcode)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string condition = ""; string condition1 = ""; string con = ""; string condition2 = ""; string mode = "", mode1 = "";
        string con1 = "", conBillBalance = "";
        string condition4 = "";
        string BillNOCase = "";
        try
        {
            DateTime datestart = new DateTime();
            DateTime dateend = new DateTime();

            #region Condition
            if (startdate != "" && enddate == "")
            {

                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");
                con = con + " and  DATEDIFF(d,convert(varchar,b.created_on,101),'" + startdate + "')=0";

            }
            if (startdate != "" && enddate != "")
            {

                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");


                dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                enddate = dateend.ToString("MM/dd/yyyy");


                con = con + " and  (CASE WHEN p.Is_Cheque_Cash =3 THEN DATEDIFF(d,convert(varchar,p.Cheque_Date,101),'" + startdate + "') when p.Is_Cheque_Cash =4 then DATEDIFF(d,convert(varchar,p.Cash_Date,101),'" + startdate
                    + "') ELSE DATEDIFF(d,convert(varchar,p.Ecs_Date,101),'" + startdate + "') end)<=0  and (CASE WHEN p.Is_Cheque_Cash =3 THEN DATEDIFF(d,convert(varchar,p.Cheque_Date,101),'" + enddate + "') when p.Is_Cheque_Cash =4 then  DATEDIFF(d,convert(varchar,p.Cash_Date,101),'" + enddate + "')  ELSE DATEDIFF(d,convert(varchar,p.Ecs_Date,101),'" + enddate + "') end)>=0";

                //con1 = con1 + " and  DATEDIFF(d,convert(varchar,b.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,b.created_on,101),'" + enddate + "')>=0";

                BillNOCase =   " and  (CASE WHEN p.Is_Cheque_Cash =3 THEN DATEDIFF(d,convert(varchar,p.Cheque_Date,101),'" + startdate + "') when p.Is_Cheque_Cash =4 then DATEDIFF(d,convert(varchar,p.Cash_Date,101),'" + startdate
                    + "') ELSE DATEDIFF(d,convert(varchar,p.Ecs_Date,101),'" + startdate + "') end)<=0  and (CASE WHEN p.Is_Cheque_Cash =3 THEN DATEDIFF(d,convert(varchar,p.Cheque_Date,101),'" + enddate + "') when p.Is_Cheque_Cash =4 then  DATEDIFF(d,convert(varchar,p.Cash_Date,101),'" + enddate + "')  ELSE DATEDIFF(d,convert(varchar,p.Ecs_Date,101),'" + enddate + "') end)>=0";


                conBillBalance = " and  DATEDIFF(d,convert(varchar,created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,created_on,101),'" + enddate + "')>=0";
            }

            if (CompanyName != "")
            {
                if (CompanyName.ToLower() != "yyy")
                {
                    condition = "(select CompanyExpense_code from tblCompanyExpenseMaster where CompanyExpense_code=" + companyCode + " )";
                }
                else
                {
                    condition = "(select CompanyExpense_code from tblCompanyExpenseMaster)";
                }

            }
            if (Expenditurename != "")
            {
                if (Expenditurename.ToLower() != "yyy")
                {
                    condition1 = "(select Expenditure_Code from tblExpendituremaster where Expenditure_Code=" + expenditureCode + ")";
                }
                else
                {
                    condition1 = "(select Expenditure_Code from tblExpendituremaster )";
                }

            }

            if (bankname != "")
            {
                if (bankname.ToLower() != "yyy")
                {
                    condition4 = string.Format(@" and bank_code={0}", bankcode);
                }
                else
                {
                    condition4 = "";
                }
            }
            if (status != "")
            {
                if (status.ToLower() != "yyy")
                {
                    int state = 0;
                    if (status == "P" || status == "p")
                        state = 1;
                    else
                        state = 0;

                    condition2 = "(select is_billPaid_Unpaid from tblBillEntry where is_billPaid_Unpaid=" + state + ")";
                }
                else
                {
                    condition2 = "(select is_billPaid_Unpaid from tblBillEntry)";
                }
            }
            if (isChequeCash != "")
            {
                if (isChequeCash != "2")
                {
                    mode = string.Format(@" and p.Is_Cheque_Cash={0}", isChequeCash);
                }
                else
                {
                    mode = "";
                }
            }
            else
            {
                mode = "";
            }

            if (collegeSchool != "")
            {
                if (collegeSchool != "0")
                {
                    mode1 = string.Format(@" for_college_school={0} and", collegeSchool);
                }
                else
                {
                    mode1 = "";
                }
            }
            else
            {
                mode1 = "";
            }
            #endregion

            string condition3 = "";
            




            //Working Old

//            string sqlBillPayment = string.Format(@"select distinct CONVERT(int,c.CompanyExpense_code) CompanyExpense_code,upper(c.CompanyExpense_Name) 
//CompanyExpense_Name,CompanyExpense_Address,
// --Sum(b.AmountToPay) 'Total Bills', 
//0 'Total Bills', 
//PaidAmount =(Select sum(p.Cheque_Amount) where b.Is_BillPaid_UnPaid=1 )+(Select sum(p.Cash_Amount) where b.Is_BillPaid_UnPaid=1 )+(Select sum(p.Ecs_Amount) where b.Is_BillPaid_UnPaid=1 ),
// STUFF((Select ', '+cast(bill_EntryNo  as varchar) from tblpaymententry p where p.CompanyExpense_code=c.CompanyExpense_code {13}
// for xml path ('')),1,1,'') BillNo,b.Is_BillPaid_UnPaid
//from tblBillEntry b,tblCompanyExpenseMaster c,tblExpenditureMaster a,tblpaymententry p
//where {7}   
//c.CompanyExpense_code=b.Company_Expense_code and
//a.expenditure_code=b.expenditure_code 
//and b.is_billPaid_Unpaid in {4} and c.CompanyExpense_code in {0}  
//and a.expenditure_code in  {1} {3} 
//and b.company_expense_code=c.companyexpense_code and b.bill_id=p.bill_EntryNo 
//and p.Acadamic_Year=b.Acadamic_Year
//and b.Is_BillPaid_UnPaid=1 
//and (p.Cheque_Amount!=0 or p.Cash_Amount!=0 or p.Ecs_Amount!=0)
//{5} {8} {10}
//group by c.CompanyExpense_Name,Is_BillPaid_UnPaid,c.CompanyExpense_code,balance_amount,CompanyExpense_Address
//{6} order by CompanyExpense_Name ",
//condition, condition1, Convert.ToInt32(HttpContext.Current.Session["Year"]), con, condition2, mode, condition3, mode1, condition4, isChequeCash, con1,   //10
//startdate, enddate,BillNOCase);



            // Added Condition
            string sqlBillPayment = string.Format(@"select distinct CONVERT(int,c.CompanyExpense_code) CompanyExpense_code,upper(c.CompanyExpense_Name) 
CompanyExpense_Name,CompanyExpense_Address,
 --Sum(b.AmountToPay) 'Total Bills', 
0 'Total Bills', 
PaidAmount =(Select sum(p.Cheque_Amount) where b.Is_BillPaid_UnPaid=1 )+(Select sum(p.Cash_Amount) where b.Is_BillPaid_UnPaid=1 )+(Select sum(p.Ecs_Amount) where b.Is_BillPaid_UnPaid=1 ),
 STUFF((Select ', '+cast(bill_EntryNo  as varchar) from tblpaymententry p where p.CompanyExpense_code=c.CompanyExpense_code {13}
 for xml path ('')),1,1,'') BillNo,b.Is_BillPaid_UnPaid
from tblBillEntry b,tblCompanyExpenseMaster c,tblExpenditureMaster a,tblpaymententry p
where {7}   
c.CompanyExpense_code=b.Company_Expense_code and
a.expenditure_code=b.expenditure_code 
and b.is_billPaid_Unpaid in {4} and c.CompanyExpense_code in {0}  
and a.expenditure_code in  {1} {3} 
and b.company_expense_code=c.companyexpense_code and b.bill_id=p.bill_EntryNo 
and p.Acadamic_Year=b.Acadamic_Year
and b.Is_BillPaid_UnPaid=1 
and (p.Cheque_Amount!=0 or p.Cash_Amount!=0 or p.Ecs_Amount!=0) and b.Bill_Invoice_No=p.Bill_Invoice_No
{5} {8} {10}
group by c.CompanyExpense_Name,Is_BillPaid_UnPaid,c.CompanyExpense_code,balance_amount,CompanyExpense_Address
{6} order by CompanyExpense_Name ",
condition, condition1, Convert.ToInt32(HttpContext.Current.Session["Year"]), con, condition2, mode, condition3, mode1, condition4, isChequeCash, con1,   //10
startdate, enddate, BillNOCase);


            DataTable dtpaymentReport1 = operation.GetTable4Command(sqlBillPayment);
            //HttpContext.Current.Session["dt"] = dtpaymentReport1;
            DataView dv = dtpaymentReport1.DefaultView;
            dv.Sort = "CompanyExpense_Name asc";
            DataTable dtpaymentReport = dv.ToTable();


            DataSet ds = new DataSet();
            ds = new BillPayment();
           
            DataTable dtmain = new DataTable();
            if (dtpaymentReport1.Rows.Count > 0)
            {
                dtmain.Columns.AddRange(
                new DataColumn[] 
               {
                    new DataColumn("CompanyExpense_code"),
                    new DataColumn("CompanyExpense_Name"),
                    new DataColumn("CompanyExpense_Address"),
                    new DataColumn("Total Bills"),
                    new DataColumn("PaidAmount"),
                    new DataColumn("BillNo"),
                    new DataColumn("Is_BillPaid_UnPaid")
                });
            }

            DataView dv1 = new DataView(dtpaymentReport1);
            DataTable dt = dv1.ToTable(true, "CompanyExpense_code");
            string TotalBill = "";
            foreach (DataRow rows in dt.Rows)
            {
                DataView dvstudentwise = new DataView(dtpaymentReport1, "CompanyExpense_code=" + Convert.ToString(rows["CompanyExpense_code"]) + "", "Is_BillPaid_UnPaid", DataViewRowState.OriginalRows);
                DataRow row = dtmain.NewRow();
                
                foreach (DataRow rr in dvstudentwise.ToTable().Rows)
                {
                    TotalBill = operation.ExecuteScalar4Command(string.Format(@"Select isnull(sum(AmountToPay),0) from tblBillEntry
where Bill_ID in ({0}) ", rr["BillNo"]));

                    row[0] = rr["CompanyExpense_code"];
                    row[1] = rr["CompanyExpense_Name"];
                    row[2] = rr["CompanyExpense_Address"];

                    //row[3] = TotalBill;
                    row[3] = rr["BillNo"].ToString().Split(',').Length;
                    
                    row[4] = rr["PaidAmount"];

                    
                    row[5] = rr["BillNo"];
                    row[6] = rr["Is_BillPaid_UnPaid"];
                }

                dtmain.Rows.Add(row);
            }

            HttpContext.Current.Session["dt"] = dtmain;

            #region New
            if (dtmain.Rows.Count > 0)
            {
                HttpContext.Current.Session["dtPayment"] = dtmain;
                foreach (DataRow row in dtmain.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.CompanyExpense_Name = Convert.ToString(row["CompanyExpense_Name"]);
                    business.Company_Expense_Code = Convert.ToInt32(row["CompanyExpense_code"]);
                    business.CompanyAddress = Convert.ToString(row["CompanyExpense_Address"]);
                    business.Bill_Invoice_No = Convert.ToString(row["BillNo"]);
                    business.TotalFee = Convert.ToDecimal(row["Total Bills"]);
                    business.PaidFee = Convert.ToDecimal(row["PaidAmount"]);
                    business.Is_BillPaid_UnPaid = Convert.ToInt32(row["Is_BillPaid_UnPaid"]);
                    ilist.Add(business);

                    #region Download
                    try
                    {
                        //DataRow dr1 = ds.Tables["Bill_All"].NewRow();
                        //dr1["Sr.No"] = cunt + 1;
                        //dr1["Exp_type"] = Convert.ToString(row["Expenditure_Name"]);
                        //dr1["Amount"] = Convert.ToString(row["Cheque_Amount"]);
                        //dr1["Bill_EntryNo"] = Convert.ToString(row["Cash_Amount"]);
                        //dr1["Billno"] = Convert.ToString(row["Ecs_Amount"]);
                        //dr1["Bill_Id"] = Convert.ToString(row["balance_Amount"]);
                        //dr1["Status"] = Convert.ToString(amt1);
                        //dr1["chequeno"] = Convert.ToString(amt2);
                        //ds.Tables["Bill_All"].Rows.Add(dr1);
                        //cunt++;
                    }
                    catch (Exception ex)
                    { }
                    #endregion

                }
            }
            #endregion


            HttpContext.Current.Session["BillPaymnetReport_All"] = ds;
            HttpContext.Current.Session["isChequeCash"] = isChequeCash;

        }
        catch (Exception ex)
        {
        }
        return ilist;
    }




}
