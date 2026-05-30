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
using System.Data.Common;
using System.Data.SqlClient;
using System.Net.Mail;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
using System.Text;
using System.Reflection;
//using Microsoft.Office.Interop.Word;
using PdfToImage;
using System.IO;
using System.Threading;

public partial class Account_BalanceSheet : System.Web.UI.Page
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
                condition =" DATEDIFF(d,convert(varchar,created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,created_on,101),'" + enddate + "')>=0";
                orderClause = " order by created_on asc";
            }
            //condition = condition + " and isnull(isbounced,0)!=1";

//            string selectstatement = string.Format(@"select (select ISNULL(SUM(Fee_Paid),0) from tbladmissionfeemaster where isnull(Cheque_DD_No,0)!=0 and ISNULL(Isbounced,0)!=1 and 
//DATEDIFF(d,convert(varchar,created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,created_on,101), '" + enddate + "')>=0) +(select isnull(SUM(Receipt_Amount),0)  from tblfeemaster where isnull(Cheque_DD_No,0)!=0 and ISNULL(Isbounced,0)!=1 and DATEDIFF(d,convert(varchar,created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,created_on,101), '" + enddate + "')>=0) as Cheque, (select isnull(SUM(Fee_Paid),0) as Cash from tbladmissionfeemaster where isnull(Cheque_DD_No,0)=0 and DATEDIFF(d,convert(varchar,created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,created_on,101), '" + enddate + "')>=0)+(select isnull(SUM(Receipt_Amount),0) as Cheque from tblfeemaster where isnull(Cheque_DD_No,0)=0  and DATEDIFF(d,convert(varchar,created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,created_on,101), '" + enddate + "')>=0) as Cash");
//            DataTable dtadmission = operation.GetTable4Command(selectstatement);
              string selectstatement = string.Format(@"select (select ISNULL(SUM(Fee_Paid),0) from tbladmissionfeemaster where isnull(Cheque_DD_No,0)!=0 and 
ISNULL(Isbounced,0)!=1 and Acadmic_Year={0} and {1})+(select isnull(SUM(Receipt_Amount),0)  from tblfeemaster where isnull(Cheque_DD_No,0)!=0 and ISNULL(Isbounced,0)!=1 and Acadmic_Year={0} and {1})+(select isnull(SUM(Amount),0)
 from tblNgoandGiftAmountEntry where isnull(ChequeNo,0)!=0   and Acadmic_Year={0} and {1}) as Cheque, 
 
 (select isnull(SUM(Fee_Paid),0) as Cash 
 from tbladmissionfeemaster where isnull(Cheque_DD_No,0)=0 and Acadmic_year={0} and {1})
  +(select isnull(SUM(Receipt_Amount),0) as Cheque 
  from tblfeemaster where isnull(Cheque_DD_No,0)=0  and Acadmic_year={0} and {1})
  +(select isnull(SUM(Amount),0) as Cheque 
  from tblNgoandGiftAmountEntry where isnull(ChequeNo,0)=0  and Acadmic_year={0} and {1}) as Cash", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition);
    DataTable dtadmission = operation.GetTable4Command(selectstatement);

    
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
                bussiness.PaidFee = Convert.ToDecimal(Convert.ToDecimal(row["Cash"]) + Convert.ToDecimal(row["Cheque"]));
                totalAmount = Convert.ToDecimal(Convert.ToDecimal(row["Cash"]) + Convert.ToDecimal(row["Cheque"]));
                HttpContext.Current.Session["IncomeTotal"] = totalAmount;
                //bussiness.PaidFee = Convert.ToDecimal(row["Fee"] == "" ? "0" : row["Fee"] == null ? "0" : row["Fee"]);

                ilist.Add(bussiness);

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
    //    first method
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
            string selectstatement = string.Format(@"select distinct ID,CONVERT(VARCHAR(10),cast(Created_On as date), 103) as Date,Expenditure_type,case when Payement_Type='11' then 
'CASH' when Payement_Type=21 then '-' end CASH,case when Payement_Type='21' then 'CHEQUE' when  
Payement_Type='11' then 
'-' END CHEQUE,Amount from tblExpenditure_Entry
where DATEDIFF(d,convert(varchar,Created_On,101),'" + startdate + "')<=0 and  DATEDIFF(d,convert(varchar,Created_On,101),'" + enddate + "')>=0");
            DataTable dt = operation.GetTable4Command(selectstatement);
            //  DataTable dtincome = (DataTable)HttpContext.Current.Session["dt"];
            if (dt.Rows.Count > 0)
            {
                BusinessEntities bussiness = null;
                DataTable dtExpence = new DataTable();
                dtExpence.Columns.Add("Sr.");
                dtExpence.Columns.Add("Date");
                dtExpence.Columns.Add("Expenditure_type");
                dtExpence.Columns.Add("CASH");
                dtExpence.Columns.Add("CHEQUE");
                dtExpence.Columns.Add("Amount");
                int count = 1;
                foreach (DataRow row in dt.Rows)
                {
                    bussiness = new BusinessEntities();
                    bussiness.Expenditure_Type = Convert.ToString(row["Date"]);
                    bussiness.Password = Convert.ToString(row["CASH"]);
                    bussiness.UserName = Convert.ToString(row["CHEQUE"]);
                   // bussiness.Address = Convert.ToString(row["Amount"]);
                    bussiness.Address = Convert.ToString(row["Amount"]);
                    ilist.Add(bussiness);
                    try
                    {
                        DataRow dr1 = dtExpence.NewRow();
                        dr1["Sr."] = count;
                        dr1["Date"] = Convert.ToString(row["Date"]).ToString();
                       // dr1["Expenditure_type"] = Convert.ToString(row["Expenditure_type"]);
                        dr1["CASH"] = Convert.ToString(row["CASH"]).ToString();
                        dr1["CHEQUE"] = Convert.ToString(row["CHEQUE"]).ToString();
                        dr1["Amount"] = Convert.ToString(row["Amount"]).ToString();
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
           // DataTable dtview1 = (DataTable)HttpContext.Current.Session["Expence"];
            DataTable dtview2 = (DataTable)HttpContext.Current.Session["BalanceCash"];
            DataTable dtview3 = (DataTable)HttpContext.Current.Session["BalanceBankStatement"];
            Account_BalanceSheet bs = new Account_BalanceSheet();
            bs.createhtmlBalanceSheetReport(dtview, dtview2, dtview3, "BalanceSheetReport", "Balance Sheet Report", 0);
        }
        catch (Exception)
        {
            return null;
        }
        return "success";
    }

    public string createhtmlBalanceSheetReport(DataTable dt, DataTable dt2, DataTable dt3, string FileName, string HearderName, Int32 MinusColumn)
    {
        try
        {
          
            decimal total1 = (decimal)HttpContext.Current.Session["IncomeTotal"];
           
            int total11 = (int)HttpContext.Current.Session["CashTotal"];
            Int32 total12 = (Int32)HttpContext.Current.Session["TransactionTotal"];
            

            StringBuilder sb = new StringBuilder();
            decimal totalincomeamount = 0, total = 0, totalexpence = 0, totalexpenceamount = 0;
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<BR>");
            if (dt.Rows.Count < 65536)
            {
                OperationClass operation = new OperationClass();
                string schoolName = string.Format(@"select companyname from tblcompanymaster where isselected=1");
                string name = operation.ExecuteScalar4Command(schoolName);
                string schoolAddress = string.Format(@"select address from tblcompanymaster where isselected=1");
                string address = operation.ExecuteScalar4Command(schoolAddress);
                string Acadmic = operation.ExecuteScalar4Command(string.Format(@"select acadmicyear from tblcompanymaster where isselected=1"));
                DataTable dtmain = operation.GetTable4Command(string.Format(@"select distinct CompanyCode,CompanyName,Address,acadmicyear from tblcompanymaster  
	            where CompanyCode={0}", Convert.ToInt32(HttpContext.Current.Session["year"])));
                string date = System.DateTime.Today.ToString("dd/MM/yyyy");
                string data = (string)HttpContext.Current.Session["date"];

                var str = address.Split(','); string a = "", b = "";
                for (int ie = 0; ie < str.Length; ie++)
                {
                    if (ie > 2)
                        b = b + " " + str[ie];
                    else if (ie < 3)
                        a = a + " " + str[ie];
                }
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:90%;background:white; margin:0px auto;'>");
                sb.Append("<Tr><Td align='right' rowspan='7' style='margin:0px;'>");
               // sb.Append("<img style='width:120px; margin:0px; height:90px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                sb.Append(@"<Td align='center' rowspan='7' style='margin: 0px;'></td><td style='text-align: center;margin:0px;'><font style='font-size:algerian; marin:0px;'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;</font><br><font style='font-size:14.0pt; font-family:cooper black; marin:0px;'>&emsp;&emsp;" + name + "</font></Td>");
                sb.Append("<tr><Td style='word-wrap: break-word;margin-top:0px;text-align: center;padding-right: 54px;'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(a)) + "</Td></Tr>");
                sb.Append("<tr><style='text-align:  center;'><td style='word-wrap: break-word;margin-top:0px;text-align: center;padding-right: 129px;'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(b)) + "</Td></Tr>");
                sb.Append("</td></tr>");
                sb.Append("<tr><td style='height:40px;' colspan='3'><br></td></tr>");

                sb.Append("<tr><td  style='width:100%;font-size:13px; text-align:center;font-weight: bold;' colspan='3'><h1> <u>" + HearderName + " :- " + data + "</u></h1><br/><br/></td></tr>");
                sb.Append("</Table'>");
                Int32 columncount = dt.Columns.Count;
                if (dt.Rows.Count > 0)
                {
                    sb.Append("<Table border='1' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:90%;background:white; margin:0px auto;'>");
                    sb.Append("<tr><td align='center' colspan='4'><b>INCOME DETAILS</b></td></tr>");
                    sb.Append("<tr><td align='center'><b>Sr. No</b></td><td align='center'><b>Cash</b></td><td align='center'><b>Cheque</b></td><td align='center'><b>Total Amount</b></td></tr>");
                   // sb.Append("<TR>");
                    int c = 1;
                    foreach (DataRow row in dt.Rows)
                    {
                        //Write in new row 
                        sb.Append("<tr>");// 
                        sb.Append("<Td style='border:1px solid black;text-align:center;'> " + c + "</Td>");
                        for (int i = 0; i <= columncount-1; i++)
                        {
                            sb.Append("<Td style='border:1px solid black;text-align:  center;'>");
                            sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString() == "NA" ? "-" : row[i].ToString());
                            sb.Append("</Td>");
                            // }
                        }
                        sb.Append("<Td style='border:1px solid black;text-align:  center;'> " + total1 + "</Td>");
                        sb.Append("</tr>");// total1
                        
                        
                        c++;
                    }
                 

                    //foreach (DataRow row in dt.Rows)
                    //{
                    //    int c = 1;
                    //    sb.Append("<td align='center'>" + c + "</td>");
                    //    sb.Append("<td align='center'>" + row["Cash"] + "</td>");
                    //    sb.Append("<td align='center'>" + row["Cheque"] + "</td>");
                    //    int totalbalance = Convert.ToInt32(row["Cash"]) + Convert.ToInt32(row["Cheque"]);
                    //    sb.Append("<td align='center'>" + totalbalance + "</td>");
                    //    c++;
                    //}
                   // sb.Append("</TR>");
                    sb.Append("</Table>");
                }
                sb.Append("<BR>");

                //          total  total1
                    sb.Append("<Table border='1' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:90%;background:white; margin:0px auto;'>");
                    sb.Append("<TR>");
                    sb.Append("<td align='right' style='padding-right: 122px;'>Total</td><td align='center'>" + total1 + "</td>");
                    sb.Append("</TR>");
                    //decimal totalbalance=0;
                    sb.Append("</Table>");
                    //          total  
                    sb.Append("<BR>");
                    sb.Append("<BR>");
                    Int32 columncount1 = dt2.Columns.Count;
                    if (dt2.Rows.Count > 0)
                    {
                        sb.Append("<Table border='1' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:90%;background:white; margin:0px auto;'>");
                        sb.Append("<tr><td align='center' colspan='7'><b>CASH TRANSACTION EXPENSE</b></td></tr>");
                        sb.Append("<tr><td align='center'><b>Sr. No</b></td><td align='center'><b>Date</b></td><td align='center'><b>Debit</b></td><td align='center'><b>Credit</b></td><td align='center'><b>Transfer</b></td><td align='center'><b>Cash To</b></td><td align='center'><b>Balance Amount</b></td></tr>");
                        foreach (DataRow row in dt2.Rows)
                        {
                            //Write in new row 
                            sb.Append("<tr>");// 
                            for (int i = 0; i <= columncount1 - 1; i++)
                            {
                                sb.Append("<Td style='border:1px solid black;'>");
                                sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString() == "NA" ? "-" : row[i].ToString());
                                sb.Append("</Td>");
                            }
                            sb.Append("</tr>");// 

                        }
                        // sb.Append("<TR>");
                        //foreach (DataRow row in dt2.Rows)
                        //{
                        //    sb.Append("<TR><td align='center'>" + row["Sr No."] + "</td>");
                        //    sb.Append("<td align='center'>" + row["Date"] + "</td>");
                        //    sb.Append("<td align='center'>" + row["CashToName"] + "</td>");
                        //    sb.Append("<td align='center'>" + row["Debit"] + "</td>");
                        //    sb.Append("<td align='center'>" + row["Credit"] + "</td>");
                        //    sb.Append("<td align='center'>" + row["Balance"] + "</td></TR>");
                        //}
                        sb.Append("</Table>");
                    }
                    sb.Append("<BR>");

                    //          total  total1
                    sb.Append("<Table border='1' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:90%;background:white; margin:0px auto;'>");
                    sb.Append("<TR>");
                    sb.Append("<td align='right' style='padding-right: 94px;'>Total</td><td align='center'>" + total11 + "</td>");
                    sb.Append("</TR>");
                    //decimal totalbalance=0;
                    sb.Append("</Table>");
                    sb.Append("<BR>");
                    sb.Append("<BR>");
                    Int32 columncount12 = dt3.Columns.Count;
                    if (dt3.Rows.Count > 0)
                    {
                        sb.Append("<Table border='1' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:90%;background:white; margin:0px auto;'>");
                        sb.Append("<tr><td align='center' colspan='7'><b>CEQUE TRANSACTION</b></td></tr>");
                        sb.Append("<tr><td align='center'><b>Sr. No</b></td><td align='center'><b>Date</b></td><td align='center'><b>Batch</b></td><td align='center'><b>Particular</b></td><td align='center'><b>Debit</b></td><td align='center'><b>Credit</b></td><td align='center'><b>Closing Amount</b></td></tr>");

                        foreach (DataRow row in dt3.Rows)
                        {
                            //Write in new row 
                            sb.Append("<tr>");// 
                            for (int i = 0; i <= columncount12 - 1; i++)
                            {
                                sb.Append("<Td style='border:1px solid black;'>");
                                sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString() == "NA" ? "-" : row[i].ToString());
                                sb.Append("</Td>");
                            }
                            sb.Append("</tr>");// 

                        }
                         
                        sb.Append("</Table>");
                    }
                    sb.Append("<BR>");
                    sb.Append("<BR>");
                    //          total  total1
                    sb.Append("<Table border='1' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:90%;background:white; margin:0px auto;'>");
                    sb.Append("<TR>");
                    sb.Append("<td style='width: 428px;'></td><td align='right' style='padding-right: 40px;'>Total</td><td align='left'>" + total12 + "</td>");
                    sb.Append("</TR>");
                    //decimal totalbalance=0;
                    int grandtotal = Convert.ToInt32(total1) - (Convert.ToInt32(total11) + Convert.ToInt32(total12));
                    sb.Append("</Table>");
                    sb.Append("<BR>");
                    sb.Append("<BR>");
                    sb.Append("<Table border='1' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:90%;background:white; margin:0px auto;'>");
                    sb.Append("<TR>");
                    //DateTime today = DateTime.Today;
                    //DateTime dateTime = DateTime.UtcNow.Date;
                    //DateTime.Now.ToString("HH:mm:ss");
                    //DateTime.Today.ToString("dd-MM-yyyy");
                    //DateTime.Now.ToString("M-d-yyyy");
                    //DateTime.Now.ToString("M/d/yyyy");
                    DateTime now = DateTime.Now;
                    string date1 = now.GetDateTimeFormats('d')[0];
                    string time = now.GetDateTimeFormats('t')[0];
                 //  for month     
                       DateTime.Now.ToString("MM");
                   //for Date     
                       DateTime.Now.ToString("dd");
                 //  for year     
                       DateTime.Now.ToString("yyyy");
                      
                     //sb.Append("<td style='width: 428px;'>Acurate Balance</td><td align='right' style='padding-right: 40px;'>" + grandtotal + "</td><td align='left'>On Date</td><td align='left'>" + date1 + "</td>");
                       sb.Append("<tr><td style='width: 119px;'>Accurate Balance</td><td align='left'>" + grandtotal + "</td><td align='right' style='padding-right: 35px;'>On Date</td><td align='left'>" + date1 + "</td></tr>");
                
                
                sb.Append("</TR>");
                    //decimal totalbalance=0;
                    sb.Append("</Table>");
                    //sb.Append("<p style='padding-left:35px;'>Total Amount	= Total Income Amount - Total Expense Amount </p>");
                    //sb.Append("<p style='padding-left:3.4cm;'>=" + total + " - " + totalexpenceamount + "</p>");
                    //sb.Append(" <p style='padding-left:3.4cm;'>=" + totalbalance + "</p>");

                
                if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"])))
                    Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]));

                FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls");
                FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html");
                if (ff.Exists)
                    ff.Delete();
                if (ff1.Exists)
                    ff1.Delete();

                StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
                StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false);
                sw.WriteLine(sb);
                sw.Close();

                sw1.WriteLine(sb);
                sw1.Close();
                sb = null;
            }
        }
        catch (Exception d)
        {
            throw d;
        }
        return FileName + ".html";
    }


    public string MakeImageSrcData(string filename)
    {
        FileStream fs = new FileStream(filename, FileMode.Open, FileAccess.Read);
        byte[] filebytes = new byte[fs.Length];
        fs.Read(filebytes, 0, Convert.ToInt32(fs.Length));
        return "data:image/png;base64," +
          Convert.ToBase64String(filebytes, Base64FormattingOptions.None);
    }
     
    // second transcation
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
            dt = operation.GetTable4Command(string.Format(@"select CONVERT(varchar,TransactionDate,103) as Date,CashName,case when TransactionType=1 then 'Debit' when  TransactionType=2 then '-' when  TransactionType=3 then '-'  end DEBIT,
case when TransactionType=2 then 'Credit' when  TransactionType=1 then '-' when  TransactionType=3 then '-'end CREDIT,
case when TransactionType=3 then 'Treansfer'when  TransactionType=1 then '-' when  TransactionType=2 then '-' end TRANSFERR,Amount,OpeningBalance,TransactionType
FROM tblCashTransaction a,tbl_AccountBankAccount b
WHERE Acadmic_year={0} and CreatedBy={1} and DATEDIFF(d,convert(varchar,CreatedOn,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,CreatedOn,101),'" + enddate + "')>=0 ", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserId"])));
            int cnt = 1;
            if (dt.Rows.Count > 0)
            {
                //    newdt1.Columns.AddRange(new DataColumn[] {
                //new DataColumn("Sr No."),new DataColumn("Date"),new DataColumn("Description"),new DataColumn("Debit"),new DataColumn("Credit"),new DataColumn("Balance"),new DataColumn("CashToName"),
                //});
                newdt1.Columns.AddRange(new DataColumn[] {
            new DataColumn("Sr No."),new DataColumn("Date"),new DataColumn("Debit"),new DataColumn("Credit"),new DataColumn("transfer"),new DataColumn("CashToName"),new DataColumn("BalanceAmount")
            });
                foreach (DataRow rows in dt.Rows)
                {
                    DataRow row = newdt1.NewRow();
                    row[0] = cnt;
                    row[1] = Convert.ToString(rows["Date"]);
                    //row[2] = Convert.ToString(rows["CashName"]);
                    if (Convert.ToString(rows["TransactionType"]) == "1")
                    {
                        row[2] = Convert.ToString(rows["Amount"]);
                    }
                    else
                    {
                        row[2] = Convert.ToString(0.00);
                    }
                    if (Convert.ToString(rows["TransactionType"]) == "2")
                    {
                        row[3] = Convert.ToString(rows["Amount"]);
                    }
                    else
                    {
                        row[3] = Convert.ToString(0.00);
                    }
                    if (Convert.ToString(rows["TransactionType"]) == "3")
                    {
                        row[4] = Convert.ToString(rows["Amount"]);
                    }
                    else
                    {
                        row[4] = Convert.ToString(0.00);
                    }
                    row[5] = Convert.ToString(rows["CashName"]);
                    row[6] = Convert.ToString(rows["OpeningBalance"]); 
                   
                    newdt1.Rows.Add(row);
                    newdt2 = newdt1;
                    cnt++;
                }
                if (newdt2.Rows.Count > 0)
                {
                    int total=0;
                    foreach (DataRow dr in newdt2.Rows)
                    {
                        BusinessEntities buss = new BusinessEntities();
                        buss.ID = Convert.ToInt32(dr["Sr No."]);
                        buss.Date = Convert.ToString(dr["Date"]);
                        //buss.Destination = Convert.ToString(dr["Description"]);
                        buss.ReceiptNo = Convert.ToInt32(dr["Debit"]);
                        buss.Amount = Convert.ToInt32(dr["Credit"]);
                        buss.PaidFeeNEW = Convert.ToInt32(dr["transfer"]);
                        buss.ChequeNo = Convert.ToInt32(dr["BalanceAmount"]);

                         total += Convert.ToInt32(dr["BalanceAmount"]);
                        //buss.PaidFee = total;
                         buss.TotalFee = total;
                         HttpContext.Current.Session["CashTotal"] = total;
                        buss.GRNumber = Convert.ToString(dr["CashToName"]);
                        cashdetails.Add(buss);
                    }
                }
            }
            HttpContext.Current.Session["BalanceCash"] = newdt2;
        }
        catch (Exception df)
        {
            throw df;
        }
        return cashdetails;
    }

    //    third trancescstion
    [WebMethod]
    public static List<BusinessEntities> getTransDetails(string startdate, string enddate)
    {
        List<BusinessEntities> details = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        DateTime datestart = new DateTime();
        DateTime dateend = new DateTime();
        DataTable newdt1 = new DataTable();
        DataTable newdt2 = new DataTable();
        datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
        startdate = datestart.ToString("MM/dd/yyyy");
        dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
        enddate = dateend.ToString("MM/dd/yyyy");
        string remark = "";
        try
        {
//            DataTable dt = operation.GetTable4Command(string.Format(
//            @"select  convert(varchar(12),a.TransactionDate,103) date,a.Amount,a.TransactionType,a.TransactionMode,
//isnull((a.ChequeNo),0) [cheque no],b.bankname
//from tbl_AccountTransaction a,tbl_AccountBankMaster b where a.accountid=b.id 
// and a.Acadmic_year={0} and DATEDIFF(d,convert(varchar,a.createdon,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.createdon,101),'" + enddate + "')>=0 order by  a.AccountId,CreatedOn", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserId"])));
//            DataSet ds = new DataSet();
            DataTable dt = operation.GetTable4Command(string.Format(
           @"select  convert(varchar(12),TransactionDate,103) date,GivenBy,TransactionMode,TransactionType,
isnull((ChequeNo),0) [cheque no],Amount
from tbl_AccountTransaction where TransactionMode!=1
 and Acadmic_year={0} and DATEDIFF(d,convert(varchar,createdon,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,createdon,101),'" + enddate + "')>=0", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserId"])));
           
             int cnt = 1;
            if (dt.Rows.Count > 0)
            {
                newdt1.Columns.AddRange(new DataColumn[] {
            new DataColumn("Sr No."),new DataColumn("Date"),new DataColumn("Debit"),new DataColumn("Credit"),new DataColumn("transfer"),new DataColumn("PaidTo"),new DataColumn("BalanceAmount")
            });
                foreach (DataRow rows in dt.Rows)
                {
                    DataRow row = newdt1.NewRow();
                    row[0] = cnt;
                    row[1] = Convert.ToString(rows["date"]);
                    //row[2] = Convert.ToString(rows["CashName"]);
                    if (Convert.ToString(rows["TransactionType"]) == "1")
                    {
                        row[2] = Convert.ToString(rows["Amount"]);
                    }
                    else
                    {
                        row[2] = Convert.ToString(0.00);
                    }
                    if (Convert.ToString(rows["TransactionType"]) == "2")
                    {
                        row[3] = Convert.ToString(rows["Amount"]);
                    }
                    else
                    {
                        row[3] = Convert.ToString(0.00);
                    }
                    if (Convert.ToString(rows["TransactionType"]) == "3")
                    {
                        row[4] = Convert.ToString(rows["Amount"]);
                    }
                    else
                    {
                        row[4] = Convert.ToString(0.00);
                    }
                    row[5] = Convert.ToString(rows["GivenBy"]);
                    row[6] = Convert.ToString(rows["Amount"]); 
                   
                    newdt1.Rows.Add(row);
                    newdt2 = newdt1;
                    cnt++;
                }
                if (newdt2.Rows.Count > 0)
                {
                    Int32 CreditTotal = 0; Int32 DebitTotal = 0; Int32 TransferTotal = 0; Int32 AmountTotal = 0;
                    foreach (DataRow dr in newdt2.Rows)
                    {
                        BusinessEntities buss = new BusinessEntities();
                        buss.ID = Convert.ToInt32(dr["Sr No."]);
                        buss.Date = Convert.ToString(dr["Date"]);
                        //buss.Destination = Convert.ToString(dr["Description"]);
                        buss.ReceiptNo = Convert.ToInt32(dr["Debit"]);
                        //DebitTotal += Convert.ToInt32("Debit");
                        //buss.ReturnAmountTostudent = DebitTotal;

                        buss.Amount = Convert.ToInt32(dr["Credit"]);
                        //CreditTotal+=Convert.ToInt32(dr["Credit"]);
                        //buss.UID = CreditTotal;

                        buss.PaidFeeNEW = Convert.ToInt32(dr["transfer"]);
                        //TransferTotal+= Convert.ToInt32(dr["transfer"]);
                        //buss.Is_BillPaid_UnPaid = TransferTotal;

                        buss.ChequeNo = Convert.ToInt32(dr["BalanceAmount"]);
                        AmountTotal += Convert.ToInt32(dr["BalanceAmount"]);

                        buss.Company_Expense_Code = AmountTotal;
                        HttpContext.Current.Session["TransactionTotal"] = AmountTotal;
                        buss.GRNumber = Convert.ToString(dr["PaidTo"]);
                        details.Add(buss);
                    }
                }
            
            //DataSet ds = new DataSet();
            //ds = new BankStatement();
            //int cnt = 1;
            //if (dt.Rows.Count > 0)
            //{
            //    foreach (DataRow rows in dt.Rows)
            //    {
            //        CultureInfo cultureInfo = Thread.CurrentThread.CurrentCulture;
            //        TextInfo textInfo = cultureInfo.TextInfo;
            //        BusinessEntities list = new BusinessEntities();
            //        list.BankName = Convert.ToString(rows["bankname"]);
            //        list.LocalAddress = Convert.ToString(rows["cheque no"]);
            //        list.DueDate = Convert.ToString(rows["Credit"]);
            //        list.NativeAddress = Convert.ToString(rows["Debit"]);
            //        list.CreatedDate = Convert.ToString(rows["Amount"]);
            //        list.ChequeDate = Convert.ToString(rows["TransactionMode"]);
            //        list.Date = Convert.ToString(rows["date"]);
            //        list.Datenew = Convert.ToString(rows["GivenBy"]);
            //        //list.LocalAddress = Convert.ToString(rows["closing_balance"]);
            //        //if (Convert.ToString(rows["Remark"]) != "")
            //        //{
            //        //    remark = Convert.ToString(rows["Remark"]);
            //        //}
            //        //else
            //        //{
            //        //    remark = "OPENING BALANCE";
            //        //}
            //        //list.Remark1 = Convert.ToString(remark);
            //        details.Add(list);
            //        DataRow dr1 = ds.Tables["BankStatement"].NewRow();
            //        dr1["SrNo"] = cnt;
            //        dr1["Date"] = Convert.ToString(rows["date"]);
            //       // dr1["Remark"] = Convert.ToString(remark);
            //       // dr1["Particular"] = "By" + " " + textInfo.ToTitleCase(Convert.ToString(rows["TransactionMode"]));
            //        string Amountmode = Convert.ToString(rows["TransactionMode"]).ToLower();
            //        if (Amountmode == "2")
            //        {
            //            dr1["Particular"] = "CHEQUE";
            //        }
            //        else
            //            dr1["Particular"] = "";

            //        string Mode = Convert.ToString(rows["TransactionType"]).ToLower();
            //        if (Mode == "1")
            //        {
            //            dr1["Credit"] = Convert.ToDecimal(rows["Amount"]);
            //        }
            //        else
            //            dr1["Credit"] = "";

            //        string Mode1 = Convert.ToString(rows["TransactionType"]).ToLower();
            //        if (Mode1 == "2")
            //        {
            //            dr1["Debit"] = Convert.ToDecimal(rows["Amount"]); ;
            //        }
            //        else
            //            dr1["Debit"] = "";
            //        //dr1["Closing Amount"] = Convert.ToDecimal(rows["closing_balance"]);
            //        dr1["Bank Name"] = Convert.ToString(rows["bankname"]);
            //        ds.Tables["BankStatement"].Rows.Add(dr1);
                   
            //        cnt++;
                
            }
            HttpContext.Current.Session["BalanceBankStatement"] = newdt1;
        }
        catch (Exception df)
        {

            throw;
        }
        return details;
    }
}