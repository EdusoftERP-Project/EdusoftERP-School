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
using System.Threading;

public partial class Reports_BalanceSheet : System.Web.UI.Page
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
    public static List<BusinessEntities> GetDailyCollection(string startdate, string enddate)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();

        try
        {
            string condition = "", orderClause = "";
            DateTime datestart = new DateTime();
            HttpContext.Current.Session["date"] = startdate + "-" + enddate;
            DateTime dateend = new DateTime();
            if (startdate != "" && enddate == "")
            {
                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");
                condition = condition + "where DATEDIFF(d,convert(varchar,created_on,101),'" + startdate + "')=0";
                orderClause = " order by created_on asc";
            }
            if (startdate != "" && enddate != "")
            {
                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");
                dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                enddate = dateend.ToString("MM/dd/yyyy");
                condition = condition + " where DATEDIFF(d,convert(varchar,created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,created_on,101),'" + enddate + "')>=0";
                orderClause = " order by created_on asc";
            }
            condition = condition + " and isnull(isbounced,0)!=1";
            //            string selectstatement = string.Format(@"select sum(fee_paid) 'Fee','AF' 'Fee Type' from tbladmissionfeemaster {0} and isnull(isdiscount,0)!=1
            //union all
            //select sum(receipt_amount),case 
            //when Fee_Type=5 then 'UMF' 
            //	 when Fee_Type=6 then 'BKF' 
            //	 when Fee_Type=7 then 'ALF'
            //     when Fee_Type=9 then 'TU/CM/T-II/EX/IN'
            //     when Fee_Type=10 then 'DEF' 
            //     when Fee_Type=11 then 'BSF'  
            //	when Fee_Type =14 then 'ORF' 
            //    when Fee_Type =16 then 'LBF' 
            //END	 'Fee Type' from tblfeemaster {0} and ISNULL(receipt_amount,0)!=0
            //group by fee_type
            //
            // ", condition);
            string selectstatement = string.Format(@"select (select ISNULL(SUM(Fee_Paid),0) from tbladmissionfeemaster where isnull(Cheque_DD_No,0)!=0 and ISNULL(Isbounced,0)!=1 and 
DATEDIFF(d,convert(varchar,created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,created_on,101), '" + enddate + "')>=0)+(select isnull(SUM(Receipt_Amount),0)  from tblfeemaster where isnull(Cheque_DD_No,0)!=0 and ISNULL(Isbounced,0)!=1 and DATEDIFF(d,convert(varchar,created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,created_on,101), '" + enddate + "')>=0) as Cheque, (select isnull(SUM(Fee_Paid),0) as Cash from tbladmissionfeemaster where isnull(Cheque_DD_No,0)=0 and DATEDIFF(d,convert(varchar,created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,created_on,101), '" + enddate + "')>=0)+(select isnull(SUM(Receipt_Amount),0) as Cheque from tblfeemaster where isnull(Cheque_DD_No,0)=0  and DATEDIFF(d,convert(varchar,created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,created_on,101), '" + enddate + "')>=0) as Cash");
            DataTable dtadmission = operation.GetTable4Command(selectstatement);
            //DataTable dtincome = new DataTable();
            //dtincome.Columns.Add("Sr.");
            //dtincome.Columns.Add("Income Type");
            //dtincome.Columns.Add("Amount");
            if (dtadmission.Rows.Count > 0)
            {
                HttpContext.Current.Session["Balancesheetdt"] = dtadmission;
                int count = 1;
                decimal totalAmount = 0;
                BusinessEntities bussiness = null;
                foreach (DataRow row in dtadmission.Rows)
                {
                    bussiness = new BusinessEntities();
                    bussiness.SrNo = count;
                    bussiness.Amount = Convert.ToDecimal(row["Cash"]);
                    bussiness.Fund = Convert.ToDecimal(row["Cheque"]);
                    bussiness.balanceamount = Convert.ToDecimal(Convert.ToDecimal(row["Cash"]) + Convert.ToDecimal(row["Cheque"]));
                    //bussiness.PaidFee = Convert.ToDecimal(row["Fee"] == "" ? "0" : row["Fee"] == null ? "0" : row["Fee"]);
                    //var fee_type = "";
                    //if (Convert.ToString(row["Fee Type"]) == "AF")
                    //{
                    //    fee_type = "Admission Fee";
                    //}
                    //if (Convert.ToString(row["Fee Type"]) == "TU/CM/T-II/EX/IN")
                    //{
                    //    fee_type = "Tuition/Computer/Term-II/Exam/Installment Fee";
                    //}
                    //else if (Convert.ToString(row["Fee Type"]) == "UMF")
                    //{
                    //    fee_type = "Uniform Fee";
                    //}
                    //else if (Convert.ToString(row["Fee Type"]) == "BKF")
                    //{
                    //    fee_type = "Book Fee";
                    //}
                    //else if (Convert.ToString(row["Fee Type"]) == "ALF")
                    //{
                    //    fee_type = "Additional Fee";
                    //}

                    //else if (Convert.ToString(row["Fee Type"]) == "DEF")
                    //{
                    //    fee_type = "Dance Fee";
                    //}
                    //else if (Convert.ToString(row["Fee Type"]) == "BSF")
                    //{
                    //    fee_type = "Bus Fee";
                    //}
                    //else if (Convert.ToString(row["Fee Type"]) == "ORF")
                    //{
                    //    fee_type = "Other Fee";
                    //}
                    //else if (Convert.ToString(row["Fee Type"]) == "LBF")
                    //{
                    //    fee_type = "Library Fine";
                    //}
                    //bussiness.Remarks = Convert.ToString(fee_type);
                    //bussiness.TotalFee = totalAmount;
                    ilist.Add(bussiness);
                    //try
                    //{
                    //    DataRow dr1 = dtincome.NewRow();
                    //    dr1["Sr."] = count;
                    //    dr1["Income Type"] = fee_type;
                    //    dr1["Amount"] = Convert.ToString(row["Fee"]).ToString();
                    //    dtincome.Rows.Add(dr1);
                    //}
                    //catch (Exception ex)
                    //{
                    //}
                    //count = count + 1;
                }
                //HttpContext.Current.Session["Income"] = dtincome;
            }
        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetExpense(string startdate, string enddate)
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
            }
            string selectstatement = string.Format(@"select distinct expencestype,isnull(sum(amount),0) 'amount' from tblexpencesentry a
where isActive=1 and DATEDIFF(d,convert(varchar,a.createdOn,101),'" + startdate + "')<=0 and  DATEDIFF(d,convert(varchar,a.createdOn,101),'" + enddate + "')>=0 group by expencestype,amount");
            DataTable dt = operation.GetTable4Command(selectstatement);
            //  DataTable dtincome = (DataTable)HttpContext.Current.Session["dt"];
            if (dt.Rows.Count > 0)
            {
                BusinessEntities bussiness = null;
                DataTable dtExpence = new DataTable();
                dtExpence.Columns.Add("Sr.");
                dtExpence.Columns.Add("Expense Type");
                dtExpence.Columns.Add("Amount");
                int count = 1;
                foreach (DataRow row in dt.Rows)
                {
                    bussiness = new BusinessEntities();
                    bussiness.Expenditure_Type = Convert.ToString(row["expencestype"]);
                    bussiness.Address = Convert.ToString(row["amount"]);
                    ilist.Add(bussiness);
                    try
                    {
                        DataRow dr1 = dtExpence.NewRow();
                        dr1["Sr."] = count;
                        dr1["Expense Type"] = Convert.ToString(row["expencestype"]);
                        dr1["Amount"] = Convert.ToString(row["amount"]).ToString();
                        dtExpence.Rows.Add(dr1);
                    }
                    catch (Exception ex)
                    {
                    }
                    count = count + 1;
                }
                HttpContext.Current.Session["Expence"] = dtExpence;
            }
        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist;
    }

    protected void ExportToWord(object sender, EventArgs e)
    {
        DataTable dtExpence = new DataTable();
        DataTable dtIncome = new DataTable();
        dtExpence = (DataTable)HttpContext.Current.Session["Expence"];
        dtIncome = (DataTable)HttpContext.Current.Session["Income"];
        Double dtExpencevalue = 0;
        Double dtIncomevalue = 0;
        for (int i = 0; i < dtExpence.Rows.Count; i++)
        {
            dtExpencevalue = dtExpencevalue + Convert.ToDouble(dtExpence.Rows[i]["Amount"]);
        }
        for (int i = 0; i < dtIncome.Rows.Count; i++)
        {
            dtIncomevalue = dtIncomevalue + Convert.ToDouble(dtIncome.Rows[i]["Amount"]);
        }
        DataRow dr = dtExpence.NewRow();
        dr["Sr."] = "";
        dr["Expense Type"] = "Total";
        dr["Amount"] = dtExpencevalue;
        dtExpence.Rows.Add(dr);
        DataRow dr1 = dtIncome.NewRow();
        dr1["Sr."] = "";
        dr1["Income Type"] = "Total";
        dr1["Amount"] = dtIncomevalue;
        dtIncome.Rows.Add(dr1);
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

            // GridView1.CaptionAlign = "TOP";
            Response.Clear();
            Response.Buffer = true;
            Response.AddHeader("content-disposition",
                "attachment;filename=BalanceSheet_" + System.DateTime.Now + ".doc");
            Response.Charset = "";
            Response.ContentType = "application/vnd.ms-word ";
            StringWriter sw = new StringWriter();

            OperationClass operation = new OperationClass();
            string CollegeName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");

            string address = operation.ExecuteScalar4Command("select upper(address) from tblcompanymaster where Isselected=1");
            var strs = address.Split(','); string a = "", b = "", cc = "";
            for (int i = 0; i < strs.Length; i++)
            {
                if (i > 2)
                    b = b + " " + strs[i];
                else if (i < 3)
                    a = a + " " + strs[i];
            }
            sw.WriteLine("<Table border='0' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; width:100%; background:white;'>");
            sw.WriteLine("<tr>");
            sw.WriteLine("<Td align='center'><font style='font-size:10.0pt; font-family:algerian;'>Pragati Educational Trust</font><br/><font style='font-size:12.0pt; font-family:Cooper Black;'>" + CollegeName + "</font></td>");
            sw.WriteLine("<Tr><Td align='center'>" + a + "</Td></Tr>");
            sw.WriteLine("<Tr><Td align='center'>" + b + "</Td></Tr>");
            sw.WriteLine("</Td></Tr></TABLE>");
            sw.WriteLine("<br/><br/>");
            sw.WriteLine("<table><tr><td><b>INCOME : </b></td><td></td></tr>");
            sw.WriteLine("<tr><td></td><td>");
            HtmlTextWriter hw = new HtmlTextWriter(sw);
            GridView1.RenderControl(hw);
            sw.WriteLine("</td></tr>");
            sw.WriteLine("<tr><td><b>EXPENSE </b></td><td></td></tr>");
            sw.WriteLine("<b>: </b>");
            sw.WriteLine("<tr><td></td><td>");
            GridView2.RenderControl(hw);
            sw.WriteLine("</td></tr></table>");
            sw.WriteLine("<br/><br/><table><tr><td>");
            sw.WriteLine("Total Amount</td><td> = Total Income Amount - Total Expense Amount </td></tr><tr><td>&nbsp;</td>");
            sw.WriteLine("<td>= " + dtIncomevalue + "-" + dtExpencevalue + "</td></tr>");
            sw.WriteLine("<tr><td>&nbsp</td><td>=" + Convert.ToDouble((dtIncomevalue - dtExpencevalue)) + "</td></tr>");
            Response.Output.Write(sw.ToString());
            Response.Flush();
            Response.End();
        }
        catch (Exception ex)
        {

        }
    }

    [WebMethod]
    public static string ViewFile()
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            DataTable dtview = (DataTable)HttpContext.Current.Session["Balancesheetdt"];
            DataTable dtview1 = (DataTable)HttpContext.Current.Session["Expence"];
            DataTable dtview2 = (DataTable)HttpContext.Current.Session["BalanceCashStatement"];
            DataTable dtview3 = (DataTable)HttpContext.Current.Session["BalanceBankStatement"];
            operation.createhtmlBalanceSheetReport(dtview, dtview1, dtview2, dtview3, "BalanceSheetReport", "Balance Sheet Report", 0);
        }
        catch (Exception)
        {
            return null;
        }
        return "success";
    }

    [WebMethod]
    public static List<BusinessEntities> getCashTransDetails(string startdate, string enddate)
    {
        List<BusinessEntities> cashdetails = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        DataTable newdt1 = new DataTable();
        DataTable newdt2 = new DataTable();
        DataTable dt = new DataTable();
        DateTime datestart = new DateTime();
        DateTime dateend = new DateTime();
        datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
        startdate = datestart.ToString("MM/dd/yyyy");
        dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
        enddate = dateend.ToString("MM/dd/yyyy");
        string remark = "";
        try
        {
            dt = operation.GetTable4Command(string.Format(
                           @"select CONVERT(varchar,CashDate,103) as Date,CashToName,case
when CashDescribtion!='' or CashDescribtion!=null then upper(CashDescribtion) 
when CashDescribtion='' or CashDescribtion=null then '-' 
End
'CashDescribtion',upper(TranscationType) as TranscationType,CashAmount,BalanceCashAmount from tblCashTransaction 
where Acadmic_year={0} and Created_By={1} and DATEDIFF(d,convert(varchar,created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,created_on,101),'" + enddate + "')>=0 order by Created_On", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserId"])));
            int cnt = 1;
            if (dt.Rows.Count > 0)
            {
                //    newdt1.Columns.AddRange(new DataColumn[] {
                //new DataColumn("Sr No."),new DataColumn("Date"),new DataColumn("Description"),new DataColumn("Debit"),new DataColumn("Credit"),new DataColumn("Balance"),new DataColumn("CashToName"),
                //});
                newdt1.Columns.AddRange(new DataColumn[] {
            new DataColumn("Sr No."),new DataColumn("Date"),new DataColumn("Debit"),new DataColumn("Credit"),new DataColumn("Balance"),new DataColumn("CashToName"),
            });
                foreach (DataRow rows in dt.Rows)
                {
                    DataRow row = newdt1.NewRow();
                    row[0] = cnt;
                    row[1] = Convert.ToString(rows["Date"]);
                    //row[2] = Convert.ToString(rows["CashDescribtion"]);
                    if (Convert.ToString(rows["TranscationType"]) == "DEPOSIT")
                    {
                        row[2] = Convert.ToString(rows["CashAmount"]);
                    }
                    else
                    {
                        row[2] = Convert.ToString(0.00);
                    }
                    if (Convert.ToString(rows["TranscationType"]) == "WITHDRAW")
                    {
                        row[3] = Convert.ToString(rows["CashAmount"]);
                    }
                    else
                    {
                        row[3] = Convert.ToString(0.00);
                    }
                    row[4] = Convert.ToString(rows["BalanceCashAmount"]);
                    row[5] = Convert.ToString(rows["CashToName"]);
                    newdt1.Rows.Add(row);
                    newdt2 = newdt1;
                    cnt++;
                }
                if (newdt2.Rows.Count > 0)
                {
                    foreach (DataRow dr in newdt2.Rows)
                    {
                        BusinessEntities buss = new BusinessEntities();
                        buss.ID = Convert.ToInt32(dr["Sr No."]);
                        buss.Date = Convert.ToString(dr["Date"]);
                        //buss.Destination = Convert.ToString(dr["Description"]);
                        buss.NewAmount = Convert.ToInt32(dr["Debit"]);
                        buss.Amount = Convert.ToInt32(dr["Credit"]);
                        buss.balanceamount = Convert.ToInt32(dr["Balance"]);
                        buss.AccountType = Convert.ToString(dr["CashToName"]);
                        cashdetails.Add(buss);
                    }
                }
            }
            HttpContext.Current.Session["BalanceCashStatement"] = newdt2;
        }
        catch (Exception df)
        {
            throw df;
        }
        return cashdetails;
    }

    [WebMethod]
    public static List<BusinessEntities> getTransDetails(string startdate, string enddate)
    {
        List<BusinessEntities> details = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        DateTime datestart = new DateTime();
        DateTime dateend = new DateTime();
        datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
        startdate = datestart.ToString("MM/dd/yyyy");
        dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
        enddate = dateend.ToString("MM/dd/yyyy");
        string remark = "";
        try
        {
            DataTable dt = operation.GetTable4Command(string.Format(
            @"select  convert(varchar(12),a.trans_date,103) date,a.amount,a.trans_type,a.trans_mode,isnull((a.cheque_no),0) [cheque no],b.bank_name,a.closing_balance,Upper(batch) Remark 
            from tblTransactionDetails a,tblbankmaster b where a.account_id=b.bank_id and  a.acadmic_year={0} and DATEDIFF(d,convert(varchar,a.createdon,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.createdon,101),'" + enddate + "')>=0 order by a.Account_ID,CreatedOn", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserId"])));
            DataSet ds = new DataSet();
            ds = new BankStatement();
            int cnt = 1;
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    CultureInfo cultureInfo = Thread.CurrentThread.CurrentCulture;
                    TextInfo textInfo = cultureInfo.TextInfo;
                    BusinessEntities list = new BusinessEntities();
                    list.BankName = Convert.ToString(rows["bank_name"]);
                    list.ChequeNo = Convert.ToInt32(rows["cheque no"]);
                    list.TransType = Convert.ToString(rows["trans_type"]);
                    list.TransMode = Convert.ToString(rows["trans_mode"]);
                    list.ORAL = Convert.ToString(rows["amount"]);
                    list.Date = Convert.ToString(rows["date"]);
                    list.Occupation = Convert.ToString(rows["closing_balance"]);
                    if (Convert.ToString(rows["Remark"]) != "")
                    {
                        remark = Convert.ToString(rows["Remark"]);
                    }
                    else
                    {
                        remark = "OPENING BALANCE";
                    }
                    list.Remark1 = Convert.ToString(remark);
                    details.Add(list);
                    DataRow dr1 = ds.Tables["BankStatement"].NewRow();
                    dr1["SrNo"] = cnt;
                    dr1["Date"] = Convert.ToString(rows["date"]);
                    dr1["Remark"] = Convert.ToString(remark);
                    dr1["Particular"] = "By" + " " + textInfo.ToTitleCase(Convert.ToString(rows["trans_mode"]));
                    string Mode = Convert.ToString(rows["trans_type"]).ToLower();
                    if (Mode == "deposit")
                    {
                        dr1["Credit"] = Convert.ToDecimal(rows["amount"]);
                    }
                    else
                        dr1["Credit"] = "";

                    string Mode1 = Convert.ToString(rows["trans_type"]).ToLower();
                    if (Mode1 == "withdraw")
                    {
                        dr1["Debit"] = Convert.ToDecimal(rows["amount"]); ;
                    }
                    else
                        dr1["Debit"] = "";
                    dr1["Closing Amount"] = Convert.ToDecimal(rows["closing_balance"]);
                    dr1["Bank Name"] = Convert.ToString(rows["bank_name"]);
                    ds.Tables["BankStatement"].Rows.Add(dr1);
                    cnt++;

                }
            }
            HttpContext.Current.Session["BalanceBankStatement"] = dt;
        }
        catch (Exception df)
        {

            throw;
        }
        return details;
    }
}
