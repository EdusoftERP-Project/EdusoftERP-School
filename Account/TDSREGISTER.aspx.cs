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

public partial class Account_TDSREGISTER : System.Web.UI.Page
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
    public static List<string> GetCompany_NamewithDetails()
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {

            string selectstatment = string.Format(@"SELECT distinct CompanyExpense_Code,UPPER(CompanyExpense_Name) CompanyExpense_Name,UPPER(CompanyExpense_Address)CompanyExpense_Address,UPPER(Job_Of_Company)Job_Of_Company,CompanyExpense_PhoneNo,CompanyExpense_FaxNo,CompanyExpense_EmailID,UPPER(ServiceTax_RegNo)ServiceTax_RegNo,UPPER(Proprieter_Name)Proprieter_Name,UPPER(Proprieter_Address)Proprieter_Address,Proprieter_MobileNo,Proprieter_EmailID,Is_Cancel_Company FROM tblCompanyExpenseMaster ", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["CompanyExpense_Code"]) + "|" +
                        Convert.ToString(rows["CompanyExpense_Name"]));
            }

        }
        catch (Exception ex)
        {
        }
        return ilist;
    }
    [WebMethod]
    public static List<BusinessEntities> InsertUpdate(string startdate, string enddate, string companyname, string ispaid)
    {
        decimal GrandTotal = 0, GrandPaidFee = 0, GrandBalanceFee = 0;
        string condition = "";
        string insert = "";
        string order = "";
        string company = "";
        OperationClass operation = new OperationClass();
        DateTime datefrom = new DateTime();
        DateTime dateto = new DateTime();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        DataTable dt = new DataTable();
        DataTable dtadmission = new DataTable();
        OperationClass op = new OperationClass();
        try
        {
            if (startdate != "" && enddate == "")
            {
                datefrom = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datefrom.ToString("MM/dd/yyyy");
                condition = condition + "DATEDIFF(d,convert(varchar,b.Date,101),'" + startdate + "')=0";
                order = "order by a convert(varchar,b.Date,103)asc ";
            }
            if (startdate != "" && enddate != "")

            {

                datefrom = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datefrom.ToString("MM/dd/yyyy");
                dateto = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                enddate = dateto.ToString("MM/dd/yyyy");
                condition = condition + "DATEDIFF(d,convert(varchar,b.Date,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,b.Date,101),'" + enddate + "')>=0";
                order = "order by a convert (varchar, b.Date,103) asc";
            }
            if (companyname != "")
            {
                if (companyname.ToLower() != "yyy")
                {
                    company = company + " and  rtrim(ltrim(lower(a.CompanyExpense_Name))) ='" + companyname.ToLower().Trim() + "'";
                }

            }

            if (ispaid == "0")
            {

                if (companyname.ToLower() != "yyy")
                {

                    dtadmission = operation.GetTable4Command(
                                       insert = string.Format(@"select  a.CompanyExpense_Name as Company_Name,billamount,c.Bill_EntryNo,a.proprieter_panno,convert(varchar,b.Date,103)Date,
b.AmountToPay,b.Amountoftds,case when b.istdspaid_unpaid=1 then 'Paid' when b.istdspaid_unpaid=0 then 'UnPaid' end 'Paid/UnPaid',b.RateTDS,
c.ChequeNo,C.TranId,convert(varchar,c.Cheque_Date,103)Cheque_Date,d.BankName
 from tblCompanyExpenseMaster a, tblBillEntry b, tblPaymentEntry c,TBL_ACCOUNTBANKLIST d where b.Bill_Invoice_No=c.Bill_Invoice_No 
  and b.Bill_Invoice_No=c.Bill_Invoice_No and a.CompanyExpense_Code=b.Company_Expense_Code 
  and d.id=c.bank_code AND a.Acadamic_Year=c.Acadamic_Year and b.istdspaid_unpaid='{2}'
{0} and {1}", company, condition, ispaid));
                }
                else
                {
                    dtadmission = operation.GetTable4Command(
           insert = string.Format(@"select  a.CompanyExpense_Name as Company_Name,c.Bill_EntryNo,a.panno,convert(varchar,b.Date,103)Date,b.AmountToPay,b.Amtoftds,billamount,case
when b.istdspaid_unpaid='1' then 'Paid' when b.istdspaid_unpaid='0' then 'UnPaid' end 'Paid/UnPaid',b.tdsrate,c.ChequeNo,C.TranId,convert(varchar,c.Cheque_Date,103)Cheque_Date,(c.bank_name+'/ '+ c.AccountNo) AS 'bankname'
 from tblCompanyExpenseMaster a, tblBillEntry b, tblPaymentEntry c , TBL_ACCOUNTBANKLIST d where 
b.Bill_Invoice_No=c.Bill_Invoice_No and a.CompanyExpense_Code=b.Company_Expense_Code and c.istdspaid_unpaid='0'  and b.Amtoftds='0' and a.CompanyExpense_Code!=1
and a.CompanyExpense_Code=b.Company_Expense_Code and d.id=c.bank_code 
  and  a.Acadamic_Year=c.Acadamic_Year and {1}", company, condition));

                }

            }
            else if (ispaid == "9")
            {
                if (companyname.ToLower() != "yyy")
                {

                    dtadmission = operation.GetTable4Command(
             insert = string.Format(@"select  a.CompanyExpense_Name as Company_Name,c.Bill_EntryNo,a.proprieter_panno,convert(varchar,b.Date,103)Date,b.BillAmount,b.TotalTDSAmount,case 
when b.istdspaid_unpaid=1 then 'Paid' when b.istdspaid_unpaid=0 then 'UnPaid' end 'Paid/UnPaid',b.RateTDS,c.ChequeNo,C.TranId,convert(varchar,c.Cheque_Date,103)Cheque_Date,
(c.bank_name+'/ '+ c.AccountNo) AS 'bankname',c.tdspayment
 from tblCompanyExpenseMaster a, tblBillEntry b, tblPaymentEntry c, TBL_ACCOUNTBANKLIST d  where b.Bill_Invoice_No=c.Bill_Invoice_No 
  and b.Bill_Invoice_No=c.Bill_Invoice_No and a.CompanyExpense_Code=b.Company_Expense_Code and RateTDS!= 'null'
  and d.Id=c.Bank_Code   {0} and  {1}  ", company, condition, ispaid, Convert.ToString(HttpContext.Current.Session["Year"])));

                }
                else
                {


                    dtadmission = operation.GetTable4Command(
           insert = string.Format(@"select  a.CompanyExpense_Name as Company_Name,c.Bill_EntryNo,a.proprieter_panno,convert(varchar,b.Date,103)Date,billamount,
b.AmountToPay,b.TotalTDSAmount,case when b.istdspaid_unpaid='1' then 'Paid' when b.istdspaid_unpaid='0' then 'UnPaid'
 end 'Paid/UnPaid',b.RateTDS,c.ChequeNo,C.TranId,convert(varchar,c.Cheque_Date,103)Cheque_Date,(c.bank_name+'/ '+ c.AccountNo) AS 'bankname'
 from tblCompanyExpenseMaster a, tblBillEntry b, tblPaymentEntry c , TBL_ACCOUNTBANKLIST d  where 
   a.CompanyExpense_Code=b.Company_Expense_Code    and c.Bill_EntryNo=b.bill_id   and d.id=c.bank_code
  and b.istdspaid_unpaid !='null' and   Rateofamount!='NULL'  
 and {1}", company, condition));

                }

            }
            else
            {

                if (companyname.ToLower() != "yyy")
                {

                    dtadmission = operation.GetTable4Command(
                                       //               insert = string.Format(@"select  a.CompanyExpense_Name as Company_Name,c.Bill_EntryNo,a.proprieter_panno,convert(varchar,b.Date,103)Date,b.BillAmount,b.Amountoftds,case when b.istdspaid_unpaid=1 then 'Paid' when b.istdspaid_unpaid=0 then 'UnPaid' end 'Paid/UnPaid',b.RateTDS,c.ChequeNo,C.TranId,convert(varchar,c.Cheque_Date,103)Cheque_Date,d.Bank_Name,d.Account_No,c.tdspayment
                                       // from tblCompanyExpenseMaster a, tblBillEntry b, tblPaymentEntry c,tblBankMaster d where b.Bill_Invoice_No=c.Bill_Invoice_No and RateTDS!= 0
                                       //  and b.Bill_Invoice_No=c.Bill_Invoice_No and a.CompanyExpense_Code=b.Company_Expense_Code  and c.tdspayment='1'  and  c.Rateoftds is not null
                                       //  and d.Bank_Id=c.Bank_Codeand b.istdspaid_unpaid={2}
                                       //{0} and {1} and b.Acadamic_Year='{3}'  order by b.Date ", company, condition, ispaid, Convert.ToString(HttpContext.Current.Session["Year"])));



                                       insert = string.Format(@"select  a.CompanyExpense_Name as Company_Name,billamount,c.Bill_EntryNo,a.proprieter_panno,convert(varchar,b.Date,103)Date,
b.AmountToPay,b.Amountoftds,case when b.istdspaid_unpaid=1 then 'Paid' when b.istdspaid_unpaid=0 then 'UnPaid' end 'Paid/UnPaid',b.RateTDS,
c.ChequeNo,C.TranId,convert(varchar,c.Cheque_Date,103)Cheque_Date,d.BankName
 from tblCompanyExpenseMaster a, tblBillEntry b, tblPaymentEntry c,TBL_ACCOUNTBANKLIST d where b.Bill_Invoice_No=c.Bill_Invoice_No 
  and b.Bill_Invoice_No=c.Bill_Invoice_No and a.CompanyExpense_Code=b.Company_Expense_Code 
  and d.id=c.bank_code AND a.Acadamic_Year=c.Acadamic_Year and b.istdspaid_unpaid='{2}'
{0} and {1}", company, condition, ispaid));






                }
                else
                {
                    dtadmission = operation.GetTable4Command(
               insert = string.Format(@"select  a.CompanyExpense_Name as Company_Name,c.Bill_EntryNo,a.proprieter_panno,convert(varchar,b.Date,103)Date,billamount,
b.AmountToPay,b.TotalTDSAmount,case when b.istdspaid_unpaid='1' then 'Paid' when b.istdspaid_unpaid='0' then 'UnPaid'
 end 'Paid/UnPaid',b.RateTDS,c.ChequeNo,C.TranId,convert(varchar,c.Cheque_Date,103)Cheque_Date,(c.bank_name+'/ '+ c.AccountNo) AS 'bankname'
 from tblCompanyExpenseMaster a, tblBillEntry b, tblPaymentEntry c , TBL_ACCOUNTBANKLIST d  where 
   a.CompanyExpense_Code=b.Company_Expense_Code    and c.Bill_EntryNo=b.bill_id  and d.id=c.bank_code and b.istdspaid_unpaid='{2}'
   and b.istdspaid_unpaid !='null' and   Rateofamount!='NULL' 
 and {1}", company, condition, ispaid));

                }

            }

            if (dtadmission.Rows.Count > 0)
            {
                HttpContext.Current.Session["dt"] = dtadmission;
                foreach (DataRow row in dtadmission.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.CompanyExpense_Name = Convert.ToString(row["Company_Name"]);
                    bussiness.Bill_Invoice_No = Convert.ToString(row["Bill_EntryNo"]);
                    bussiness.GovtNumber = Convert.ToString(row["proprieter_panno"]);
                    bussiness.Date = Convert.ToString(row["Date"]);
                    bussiness.Name = Convert.ToString(row["billamount"]);
                    //  bussiness.Amount = Convert.ToInt32(row["Amountoftds"] == DBNull.Value ? "0" : row["Amountoftds"]);

                    bussiness.Name = Convert.ToString(row["billamount"] == DBNull.Value ? "0" : row["billamount"]);
                    GrandTotal += Convert.ToDecimal(row["billamount"] == DBNull.Value ? "0" : row["billamount"]);
                    bussiness.GrandTotalFee = GrandTotal;

                    bussiness.Amount = Convert.ToDecimal(row["TotalTDSAmount"] == DBNull.Value ? "0" : row["TotalTDSAmount"]);
                    GrandPaidFee += Convert.ToDecimal(row["TotalTDSAmount"] == DBNull.Value ? "0" : row["TotalTDSAmount"]);
                    bussiness.GrandTotalPaidFee = GrandPaidFee;

                    bussiness.Status = Convert.ToString(row["Paid/UnPaid"]);
                    bussiness.Rate = Convert.ToString(row["RateTDS"]);
                    if (Convert.ToString(row["ChequeNo"]) == "0")
                    {
                        bussiness.Caste = Convert.ToString(row["TranId"]);
                    }
                    else
                    {
                        bussiness.Caste = Convert.ToString(row["ChequeNo"]);
                    }
                    if (row["Paid/UnPaid"].ToString() == "UnPaid")
                    {
                        bussiness.Caste = Convert.ToString("-");
                    }
                    else
                    {
                        bussiness.Caste = Convert.ToString(row["ChequeNo"]);
                    }
                    if (row["Paid/UnPaid"].ToString() == "UnPaid")
                    {
                        bussiness.ChequeDate = Convert.ToString("-");
                    }
                    else
                    {
                        bussiness.ChequeDate = Convert.ToString(row["Cheque_Date"]);
                    }
                    if (row["Paid/UnPaid"].ToString() == "UnPaid")
                    {
                        bussiness.BankName = Convert.ToString("-");
                    }
                    else
                    {
                        bussiness.BankName = Convert.ToString(row["bankname"]);
                    }
                    //bussiness.AccountNo = Convert.ToString(row["Account_No"]);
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
    public static string viewfile()
    {
        try
        {
            OperationClass op = new OperationClass();

            DataTable dtr = new DataTable();
            dtr = (DataTable)HttpContext.Current.Session["dt"];
            createTDSRegister(dtr, "TDSREGISTER", "TDS_REGISTER", 0);

        }
        catch (Exception ex)
        {
            throw;
        }
        return "success";
    }
    public static void createTDSRegister(System.Data.DataTable dtadmission, string FileName, string HearderName, Int32 MinusColumn)
    {
        try
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:11.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            Int32 columncount = dtadmission.Columns.Count - MinusColumn;
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white;'> <TR>");
            if (dtadmission.Rows.Count <= 65536)
            {
                sb.Append("<TD colspan='" + dtadmission.Columns.Count + "'>");
                OperationClass operation = new OperationClass();
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                sb.Append("<div align='center' style='width:1000px;'><font size='4px'><b>" + SchoolName + "</b></font></div>");
                sb.Append("<div align='center' style='width:1000px;'><font size='3px'>" + HearderName + "-" + DateTime.Today.ToString("MM/dd/yyyy") + "</font></div>");
                sb.Append("</td></TR><TR>");
                for (Int32 z = 0; z < columncount; z++)
                {
                    sb.Append("<Td align='center'>");
                    sb.Append("<B>");
                    sb.Append(dtadmission.Columns[z].ColumnName.ToString().ToUpper());
                    sb.Append("</B>");
                    sb.Append("</Td>");
                }
                sb.Append("</TR>");
                decimal total = 0;
                decimal Totalamt = 0;
                foreach (DataRow row in dtadmission.Rows)
                {
                    sb.Append("<TR>");
                    for (int i = 0; i <= columncount - 1; i++)
                    {
                        if (i == 0 || i == 2 || i == 3)
                            sb.Append("<Td align='center'>");
                        else if (i == 1 || i == 4 || i == 6 || i == 9)
                            sb.Append("<Td align='center'>");
                        else
                            sb.Append("<Td align='center'>");

                        if (row[6].ToString() == "UnPaid")
                        {
                            if (i == 8 || i == 9 || i == 10 || i == 11)
                            {
                                sb.Append("--");
                            }
                            else
                            {
                                sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
                            }
                        }
                        else
                        {

                            sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
                        }
                        sb.Append("</Td>");


                        if (i == 4)
                        {
                            total += Convert.ToDecimal(row[i]);

                        }
                        if (i == 5)
                        {
                            Totalamt += Convert.ToDecimal((row[i]) == DBNull.Value ? "0" : (row[i]));

                        }
                    }


                    sb.Append("</TR>");

                }
                sb.Append("<tr><td colspan='4' style='text-align:right;'><b>TOTAL</B></td><td>");
                sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;'><b>" + total + "</b>&emsp;&emsp;</font>");

                sb.Append("<td><font style='font-size:10.0pt; font-family:Times New Roman;'><b>" + Totalamt + "</b>&emsp;&emsp;</font></td>");
                sb.Append("</td></tr>");
            }
            sb.Append("<TR>");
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

            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
            StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false);
            sw.WriteLine(sb);
            sw.Close();

            sw1.WriteLine(sb);
            sw1.Close();
            sb = null;
        }
        catch (Exception ex)
        {

        }
    }

    [WebMethod]
    public static void CreateTDSExcel(string FileName, string HeaderName)
    {
        try
        {
            OperationClass operation = new OperationClass();
            StringBuilder sb = new StringBuilder();

            sb.Append("<html><head>");
            sb.Append("<meta http-equiv='Content-Type' content='text/html; charset=utf-8' />");
            sb.Append("</head><body>");

            // ===== School Header =====
            string schoolName = operation.ExecuteScalar4Command(
                "select upper(CompanyName) from tblcompanymaster where Isselected=1");

            string address = operation.ExecuteScalar4Command(
                "select upper(Address) from tblcompanymaster where Isselected=1");

            sb.Append("<div style='text-align:center;font-size:22px;font-weight:bold;font-family:Book Antiqua;'>"
                      + schoolName + "</div>");

            sb.Append("<div style='text-align:center;font-size:14px;font-weight:bold;font-family:Book Antiqua;'>"
                      + address + "</div>");

            sb.Append("<div style='text-align:center;font-size:15px;font-weight:bold;color:red;font-family:Book Antiqua;'>"
                      + HeaderName + " : " + DateTime.Now.ToString("dd/MM/yyyy") + "</div><br/>");

            // ===== Table Wrapper =====
            sb.Append("<table border='1' cellspacing='0' cellpadding='5' " +
                      "style='border-collapse:collapse;font-family:Book Antiqua;font-size:12px;width:100%;'>");

            // ===== Inject table body (UI table) =====
            DataTable dt = (DataTable)HttpContext.Current.Session["dt"];

            // ===== Table Start =====
            sb.Append("<table border='1' cellspacing='0' cellpadding='5' " +
                      "style='border-collapse:collapse;font-family:Book Antiqua;font-size:12px;width:100%;'>");

            // ===== Header Row =====
            sb.Append("<tr style='background:#e6f0ff;font-weight:bold;text-align:center;'>");
            sb.Append("<td>Sr No</td>");
            sb.Append("<td>Vendor Name</td>");
            sb.Append("<td>Bill Serial No</td>");
            sb.Append("<td>Pan Card</td>");
            sb.Append("<td>Bill Date</td>");
            sb.Append("<td>Bill Amount</td>");
            sb.Append("<td>TDS Rate</td>");
            sb.Append("<td>TDS Amount</td>");
            sb.Append("<td>Status</td>");
            sb.Append("<td>Cheque / Transaction No</td>");
            sb.Append("<td>Bank / Account</td>");
            sb.Append("<td>Payment Date</td>");
            sb.Append("</tr>");

            // ===== Data Rows =====
            int sr = 1;
            decimal totalBill = 0;
            decimal totalTds = 0;

            foreach (DataRow row in dt.Rows)
            {
                sb.Append("<tr>");
                sb.Append("<td align='center'>" + sr++ + "</td>");
                sb.Append("<td>" + row["Company_Name"] + "</td>");
                sb.Append("<td align='center'>" + row["Bill_EntryNo"] + "</td>");
                sb.Append("<td>" + row["proprieter_panno"] + "</td>");
                sb.Append("<td align='center'>" + row["Date"] + "</td>");

                decimal billAmt = Convert.ToDecimal(row["billamount"] == DBNull.Value ? 0 : row["billamount"]);
                decimal tdsAmt = Convert.ToDecimal(row["TotalTDSAmount"] == DBNull.Value ? 0 : row["TotalTDSAmount"]);

                totalBill += billAmt;
                totalTds += tdsAmt;

                sb.Append("<td align='right'>" + billAmt.ToString("0.00") + "</td>");
                sb.Append("<td align='center'>" + row["RateTDS"] + "</td>");
                sb.Append("<td align='right'>" + tdsAmt.ToString("0.00") + "</td>");
                sb.Append("<td align='center'>" + row["Paid/UnPaid"] + "</td>");
                sb.Append("<td align='center'>" + row["ChequeNo"] + "</td>");
                sb.Append("<td>" + row["bankname"] + "</td>");
                sb.Append("<td align='center'>" + row["Cheque_Date"] + "</td>");
                sb.Append("</tr>");
            }

            // ===== Total Row =====
            sb.Append("<tr style='font-weight:bold;'>");
            sb.Append("<td colspan='5' align='right'>TOTAL</td>");
            sb.Append("<td align='right'>" + totalBill.ToString("0.00") + "</td>");
            sb.Append("<td></td>");
            sb.Append("<td align='right'>" + totalTds.ToString("0.00") + "</td>");
            sb.Append("<td colspan='4'></td>");
            sb.Append("</tr>");

            sb.Append("</table>");


            sb.Append("</table>");
            sb.Append("</body></html>");

            // ===== Save File =====
            string folderPath = HttpContext.Current.Server.MapPath("~/reportfiles/");
            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            string fullPath = Path.Combine(folderPath, FileName + ".xls");
            File.WriteAllText(fullPath, sb.ToString(), Encoding.UTF8);
        }
        catch (Exception ex)
        {
            File.WriteAllText(
                HttpContext.Current.Server.MapPath("~/reportfiles/TDS_Excel_Error.txt"),
                ex.ToString());
            throw;
        }
    }

}