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
using System.Globalization;
using System.IO;
using System.Text;

public partial class Account_Profitandlossstatment : System.Web.UI.Page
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
    public static string GetExpList()
    {

        string strResult = string.Empty;
        string qry = string.Empty;
        DataTable dtBanks = new DataTable();
        OperationClass operation = new OperationClass();
        qry = string.Format(@"select ID,PettyCashType from tbl_PettyCashEntry where  Acadamic_Year={0} order by id ASC;",Convert.ToInt32(HttpContext.Current.Session["year"]));
        dtBanks = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dtBanks);
        return strResult;
    }



    [WebMethod]
    public static List<BusinessEntities> GetFeeReceipt(string startdate, string enddate, string BankName)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string condition = "", orderClause = "";
            DateTime datestart = new DateTime();
            DateTime dateend = new DateTime();
            string date2 = startdate + "-" + enddate;
            string dt = "";
            //DataTable bankid = new DataTable();
            // DataTable dtadmission = new DataTable(); 



            HttpContext.Current.Session["date"] = date2;
            if (startdate != "" && enddate == "")
            {

                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");

                // condition = condition + " and  DATEDIFF(d,convert(varchar,a.createdon,101),'" + startdate + "')=0";

                //orderClause = " order by a.created_on asc";
            }
            if (startdate != "" && enddate != "")
            {

                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");


                dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                enddate = dateend.ToString("MM/dd/yyyy");
            }


            #region regi1

            DataTable dtadmission = new DataTable();   

            DataTable dt1 = operation.GetTable4Command(string.Format(@"select  max(Expenditure_type) COLLATE SQL_Latin1_General_CP1_CI_AS Expenditure_type,sum(isnull(Amount,0))Amount ,'' EXTotal,'' income,'' incSubTotal,'' incTotal
from
(

select max(c.Expenditure_Name) COLLATE SQL_Latin1_General_CP1_CI_AS Expenditure_type,sum(isnull(ExpenseAmount,0))Amount, max(b.PettyCashType)AccountHolderName
from tblpettycashtransaction a, tbl_PettyCashEntry b,tblExpenditureMaster c
where DATEDIFF (d,convert(datetime,Date,103),'{0}')<=0 and  DATEDIFF(d,convert(datetime,Date,103),'{1}')>=0 and Expenditure_type is not null
and a.PettyCashType='{2}' and  a.PettyCashType=Convert(varchar(6),b.ID) and a.Expenditure_type=convert(varchar(10),c.Expenditure_Code)
group by Expenditure_type
union all 
select max(b.AccountHolderName)  as Expenditure_type, sum(convert(decimal (10,2),Amount))as Amount,max(b.AccountHolderName) as AccountHolderName 
from tbl_accounttransaction a,tbl_AccountBankAccount b
where   a.AccountId=b.id and b.AccountHolderName='{2}' and 
DATEDIFF(d,convert(varchar,TransactionDate,101),'{0}')<=0 
and DATEDIFF(d,convert(varchar,TransactionDate,101),'{1}')>=0 and a.TransactionType in (2,3)
union all 
select B.Expenditure_Name,  sum (convert(decimal(10,2),a.Amount))Amount,max(d.PettyCashType)AccountHolderName
from tblExpenditure_Entry a,tblExpenditureMaster b,tbl_AccountBankAccount c ,tbl_PettyCashEntry d
where 
b.Expenditure_Code=a.Expenditure_type  and
DATEDIFF (d,convert(datetime,Expenditure_Date,103),'{0}')<=0 and DATEDIFF(d,convert(datetime,Expenditure_Date,103),'{1}')>=0 
and c.AccountHolderName='{2}' and a.AccountHolderName=convert(varchar,d.ID)
 GROUP BY Expenditure_Name   
 )as fdsgfhj   GROUP BY Expenditure_type ", startdate, enddate, BankName));

            DataTable dt2 = operation.GetTable4Command(string.Format(@"  select SectionName,sum(Amount) Amount from(
select PettyCashType as SectionName,  Amount from tbl_AccountTransaction a,tbl_PettyCashEntry b  where SectionName='{2}' 
and  DATEDIFF(d,convert(varchar,TransactionDate,101),'{0}')<=0 and DATEDIFF(d,convert(varchar,TransactionDate,101),'{1}')>=0 and  SectionName is not null and a.SectionName=b.ID
union all
select b.PettyCashType, Amount from tblpettycashtransaction a,tbl_PettyCashEntry b where a.PettyCashType='{2}' 
and DATEDIFF (d,convert(datetime,Date,103),'{0}')<=0 and DATEDIFF(d,convert(datetime,Date,103),'{1}')>=0 and  a.PettyCashType is not null and a.PettyCashType=b.ID
union all
select c.PettyCashType,a.Amount from  tblBankIntrestEntry a,tbl_AccountBankAccount b,tbl_PettyCashEntry c  
where DATEDIFF (d,convert(datetime,Intrest_Date,103),'{0}')<=0 
and DATEDIFF(d,convert(datetime,Intrest_Date,103),'{1}')>=0 and a.AccountNo in(select convert(varchar,ID) 
from tbl_AccountBankAccount where AccountHolderName='{2}')and   b.AccountHolderName is not null  and b.AccountHolderName= convert(varchar,c.ID)
) ranjeet group by SectionName    ", startdate, enddate, BankName));
            decimal dt1toal = 0, dt2total = 0;



            for (int a = 0; a < dt1.Rows.Count; a++)//dt1 total
            {
                dt1toal += Convert.ToDecimal(dt1.Rows[a]["Amount"]);
            }
            for (int b = 0; b < dt2.Rows.Count; b++)//dt2 total
            {
                dt2total += Convert.ToDecimal(dt2.Rows[b]["Amount"]);
            }


            for (int p = 0; p < dt2.Rows.Count;p++ )
            {
                dt1.Rows[p]["income"] = dt2.Rows[p]["SectionName"];
                dt1.Rows[p]["incSubTotal"] = dt2.Rows[p]["Amount"];
            }


            dtadmission = operation.GetTable4Command(string.Format(@"select  '' Expence, '' ExpSubAmt ,'' EXTotal,'' income,'' incSubTotal,'' incTotal"));


            dtadmission.Rows[0]["Expence"] = "EXPENSES A/C ";
            dtadmission.Rows[0]["income"] = "INCOMES A/C";


            //reg2.Rows[0]["Expence"] = "Expenses ";
            //reg2.Rows[0]["income"] = "Incomes ";

          


            dtadmission.Rows[0]["EXTotal"] = dt1toal;
            dtadmission.Rows[0]["incTotal"] = dt2total;

         

            for (int pp = 0; pp < dt1.Rows.Count; pp++)
            {
                DataRow dr = dtadmission.NewRow();

                dr[0] = dt1.Rows[pp]["Expenditure_type"];
                dr[1] = dt1.Rows[pp]["Amount"];
                dr[2] = "";
                dr[3] = dt1.Rows[pp]["income"];
                dr[4] = dt1.Rows[pp]["incSubTotal"];
                dr[5] = "";
                dtadmission.Rows.Add(dr);

                
            }


            decimal pg = 0; decimal NETTPROFIT = 0;
            if (dt1toal > dt2total)
            {
                pg = dt1toal;
                NETTPROFIT = dt1toal - dt2total;
                for (int pp = 0; pp < 1; pp++)
                {
                    DataRow dr = dtadmission.NewRow();

                    dr[0] ="";
                    dr[1] = "";
                    dr[2] = "";
                    dr[3] = "NET LOSS";
                    dr[4] = "";
                    dr[5] = Convert.ToString(NETTPROFIT);

                    dtadmission.Rows.Add(dr);
                }

            }
            else
            {
                pg = dt2total;
                NETTPROFIT = dt2total - dt1toal;

                for (int pp = 0; pp < 1; pp++)
                {
                    DataRow dr = dtadmission.NewRow();

                    dr[0] = "NET PROFIT";
                    dr[1] = "";
                    dr[2] = Convert.ToString(NETTPROFIT);
                    dr[3] = "";
                    dr[4] = "";
                    dr[5] ="";

                    dtadmission.Rows.Add(dr);

                }

            }

            for (int pp = 0; pp < 1; pp++)
            {
                DataRow dr = dtadmission.NewRow();

                dr[0] = "";
                dr[1] = "";
                dr[2] = Convert.ToString(pg);
                dr[3] = "";
                dr[4] = "";
                dr[5] = Convert.ToString(pg);

                dtadmission.Rows.Add(dr);

            }

            #endregion regi1


            #region reg2

            DataTable reg2 = new DataTable();
          

            DataTable dp=operation.GetTable4Command(string.Format(@"
select c.Expenditure_Name ,Cheque_Amount ,'' EXTotal,'' income,'' incSubTotal,'' incTotal
from tblPaymentEntry a,tbl_AccountBankAccount b,tblExpenditureMaster c
where  DATEDIFF (d,convert(varchar,Cheque_Date,101),'{0}')<=0 and  DATEDIFF(d,convert(varchar,Cheque_Date,101),'{1}')>=0 and 
 a.AccountNo=b.AccountNo and  c.Expenditure_Code=a.CompanyExpense_Code and b.AccountHolderName='{2}' ", startdate,enddate,BankName));


            DataTable dp1 = operation.GetTable4Command(string.Format(@"
select b.AccountHolderName, a.Cheque_Amount 
from tblSalePaymentEntry a,tbl_AccountBankAccount b 
where a.AccountNo=b.AccountNo and  DATEDIFF (d,convert(varchar,Cheque_Date,101),'{0}')<=0 and  DATEDIFF(d,convert(varchar,Cheque_Date,101),'{1}')>=0 
and  AccountHolderName='{2}' ", startdate, enddate, BankName));


            Decimal dt1toal1 = 0, dt2toal2 = 0; 

            for (int b = 0; b < dp.Rows.Count;b++)//dt1 total
            {
                dt1toal1 += Convert.ToDecimal(dp.Rows[b]["Cheque_Amount"]);
            }

            for (int b = 0; b < dp1.Rows.Count; b++)//dt1 total
            {
                dt2toal2 += Convert.ToDecimal(dp1.Rows[b]["Cheque_Amount"]);
            }

            reg2 = operation.GetTable4Command(string.Format(@"select  '' Expence, '' ExpSubAmt ,'' EXTotal,'' income,'' incSubTotal,'' incTotal"));


            reg2.Rows[0]["Expence"] = "PURCHASES A/C ";
            reg2.Rows[0]["income"] = "SALES A/C ";

            //reg2.Rows[0]["Expence"] = "Expenses ";
            //reg2.Rows[0]["income"] = "Incomes ";

            reg2.Rows[0]["EXTotal"] = dt1toal1;
            reg2.Rows[0]["incTotal"] = dt2toal2;
            for (int pp = 0; pp < dp1.Rows.Count; pp++)
            {
                dp.Rows[pp]["income"] = dp1.Rows[pp]["AccountHolderName"];
                dp.Rows[pp]["incSubTotal"] = dp1.Rows[pp]["Cheque_Amount"];
            }

            for (int pp = 0; pp < dp.Rows.Count; pp++)
            {
                DataRow dr = reg2.NewRow();

                dr[0] = dp.Rows[pp]["Expenditure_Name"];
                dr[1] = dp.Rows[pp]["Cheque_Amount"];
                dr[2] = dp.Rows[pp]["EXTotal"];
                dr[3] = dp.Rows[pp]["income"];
                dr[4] = dp.Rows[pp]["incSubTotal"];
                dr[5] = dp.Rows[pp]["incTotal"];

                reg2.Rows.Add(dr);

            }

            #endregion reg2

            string xyz = "";

            //for (int pp = 0; pp < dtadmission.Rows.Count; pp++)
            //{
            //    DataRow dr = dtadmission.NewRow();

            //    dr[0] = dtadmission.Rows[pp]["Expence"];
            //    dr[1] = dtadmission.Rows[pp]["ExpSubAmt"];
            //    dr[2] = dtadmission.Rows[pp]["EXTotal"];
            //    dr[3] = dtadmission.Rows[pp]["income"];
            //    dr[4] = dtadmission.Rows[pp]["incSubTotal"];
            //    dr[5] = dtadmission.Rows[pp]["incTotal"];

            //    reg2.Rows.Add(dr);

            //}
            reg2.Merge(dtadmission);

            HttpContext.Current.Session["PLS"] = reg2;

            if (reg2.Rows.Count > 0)
            {
                // operation.createhtml(dtadmission, "FeeReceiptRegister", "Installment Receipt Register");
                int cnt = 1;
                decimal GrandPaidFee = 0;
                foreach (DataRow row in reg2.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.CollgCode = Convert.ToString(row["Expence"]);
                    bussiness.FatherOccupation = Convert.ToString(row["ExpSubAmt"]);
                    bussiness.Name = Convert.ToString(row["EXTotal"]);
                    bussiness.Name1 = Convert.ToString(row["income"]);
                    bussiness.Address = Convert.ToString(row["incSubTotal"]);
                    bussiness.FatherName = Convert.ToString(row["incTotal"]);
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
    public static void ViewFile()
    {
        try
        {
            OperationClass operation = new OperationClass();

            DataTable dt = (DataTable)HttpContext.Current.Session["PLS"];
            //DataTable dtview = (DataTable)HttpContext.Current.Session["dt"];
            //DataTable dtview1 = (DataTable)HttpContext.Current.Session["bus"];
            //DataTable dtview2 = (DataTable)HttpContext.Current.Session["dance"];
            Account_Profitandlossstatment pr = new Account_Profitandlossstatment();

            //operation.CreatePaidfeeinhtml(dtview, "OtherPaidfeeRegister", "Other Paid Fee Register", 0, feetype);

            pr.Createdancepaidfeeinhtml(dt, "profitandlossRegister", "Profit And Loss Statement", 0);
        }
        catch (Exception ex)
        {   
        }
    }

    public void Createdancepaidfeeinhtml(DataTable dt, string FileName, string HeaderName, Int32 MinusColumn)
    {
        try
        {
            StringBuilder sb = new StringBuilder();
            OperationClass operation = new OperationClass();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:11px; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
            decimal busfee = 0, totalbussfee = 0;
            Int32 columncount = dt.Columns.Count - MinusColumn;
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11px;width:100%; font-family:Calibri; background:white;'> <TR>");
            if (dt.Rows.Count <= 65536)
            {
                sb.Append("<TD colspan='" + dt.Columns.Count + 1 + "'>");
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                sb.Append("<div align='center' style='width:100%; font-size:15px; font-weight:bold; font-family:algerian;'>" + SchoolName + "</div>");
                sb.Append("<div align='center' style='width:100%; font-size:9px; font-weight:bold; font-family:calibri;'>" + Address + "</div>");
                sb.Append("<div align='center' style='width:100%;font-weight:bold;font-size:10px; font-family:calibri;'>" + HeaderName + ":-" + DateTime.Today.ToString("dd/MM/yyyy") + "</div>");
                sb.Append("</td></TR><TR>");
               sb.Append("<Td align='center'><B>Sr.No</B></Td>");
                // sb.Append("<Td align='center'><B>Expense Type</B></Td>");
                sb.Append("<Td align='center'><B>Expense</B></Td>");
                sb.Append("<Td align='center'><B>Expense SubTotal</B></Td>");
                sb.Append("<Td align='center'><B>Expense Total</B></Td>");
                sb.Append("<Td align='center'><B>Incomes</B></Td>");
                sb.Append("<Td align='center'><B>Incomes SubTotal</B></Td>");
                sb.Append("<Td align='center'><B>Incomes Total</B></Td>");

                sb.Append("</TR>");
                var count = 1;
                //foreach (DataRow row in dt.Rows)
                //{
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        sb.Append("<TR>");
                        sb.Append("<Td align='center'><b>" + count++ + "</b>");
                        sb.Append("<Td align='left'><b>" + dt.Rows[i]["Expence"].ToString() + "</b></td>");
                        sb.Append("<Td align='right'><b>" + dt.Rows[i]["ExpSubAmt"].ToString() + "</b></td>");
                        sb.Append("<Td align='right'><b>" + dt.Rows[i]["EXTotal"].ToString() + "</b></td>");
                        sb.Append("<Td align='left'><b>" + dt.Rows[i]["income"].ToString() + "</b></td>");
                        sb.Append("<Td align='right'><b>" + dt.Rows[i]["incSubTotal"].ToString() + "</b></td>");
                        sb.Append("<Td align='right'><b>" + dt.Rows[i]["incTotal"].ToString() + "</b></td>");
                   
                        //sb.Append("<Td align='left'><b>" + row["SectionName"] + "</b>");
                        //// sb.Append("<Td align='center'><b>" + row["AccountHolderName"] + "</b>");
                        //sb.Append("<Td align='right'><b>" + row["Amount"] + "</b>");
                        //busfee += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                        //sb.Append("<Td align='right'><b>" + busfee + "</b>");
                        sb.Append("</TR>");
                        count++;
                    }
                //}
            }
            //totalbussfee = busfee;
            //sb.Append("<TR>");
            //sb.Append("<Td align='center' colspan='2'><b>Total</b></Td>");
            //sb.Append("<Td align='right'><b>" + totalbussfee + "</b></Td>");

            //sb.Append("</TR>");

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






    private void NormalExcelFileStudentList(string MinusColumn)
    {
        try
        {
            DataTable dt = (DataTable)HttpContext.Current.Session["PLS"];
            DataTable dta = (DataTable)HttpContext.Current.Session["Cancel"];
            decimal Cash1 = 0, Cheque1 = 0, Online1 = 0, DD1 = 0, Card1 = 0;
            string date = (string)HttpContext.Current.Session["date"];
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
                string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
                string Acadmicyear = operation.ExecuteScalar4Command("select (acadmicyear) from tblcompanymaster where Isselected=1");
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");



                //context.Response.Write("<div align='center'  style='color:blue;width:100%; font-family:algerian;font-size:20px;font-weight:bold;'>" + SchoolName.ToUpper() + "</div>");
                //context.Response.Write("<div align='center'  style='width:100%;font-family:Calibri;font-size:13px;font-weight:bold;'>" + Address.ToUpper() + "</div>");
                //context.Response.Write("<div align='center'  style='color:red;width:100%;font-family:Arial;font-size:14px;font-weight:bold;'>" + Convert.ToString(Request.QueryString["Heading"]) + " :- " + date + "</div>");



                context.Response.Write("<Table border='0' bgColor='#ffffff'  cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white; width:100%;'> <TR>");

                context.Response.Write("<TD colspan='7'>");
                context.Response.Write("<span style='font-size:11.0pt; font-family:Cooper Black; color:#2471A3;'>SANATAN DHARAM EDUCATION SOCIETY (REGD.)</span><br/>");
                context.Response.Write("<span style='font-size:12.0pt; font-family:Cooper Black; color:#2471A3;'>SHREE SANATAN DHARAM VIDYALAYA & JR. COLLEGE</span>");
               // context.Response.Write("<span style='font-size:12.0pt; font-family:Cooper Black; color:#2471A3;'>INSTITUTE OF HEALTH & TECHNOLOGY</span></td>");
                context.Response.Write("<Td colspan='11' align='right' style='margin-top:0px;' rowspan='3'>");
                //context.Response.Write("<img style='width:100px;margin-top:0px;height:95px; margin-right:50px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/logo.gif")) + "\"/></td>");
                context.Response.Write("</td>");
                //sb.Append("<Tr><Td align='center'>" + Convert.ToString(dt.Rows[0]["Address"]) + "</Td></Tr>");
                context.Response.Write("<tr><td colspan='11' align='left'><span style='font-size:10.0pt; font-family:Calibri; color:#2471A3;'>R.C. MARG, CHEMBUR, MUMBAI-74</td>");
                context.Response.Write("<tr><td colspan='11' align='left'><span style='font-size:10.0pt; font-family:Calibri; color:#2471A3;'>TEL NO.: 022-255322887 / 22255322887</td>");
                //sb.Append("TEL NO.: 9136359544 / 9870786783</span></Td></Tr>");
                context.Response.Write("</TR>");
                context.Response.Write("</Td></Tr></TABLE>");
                context.Response.Write("<TABLE style='width:100%;'>");
                context.Response.Write("<tr>");
                context.Response.Write("<td align='center' style='border-bottom:3px solid black;' colspan='7'><b> Profit And Loss Statement</b></td>");
                context.Response.Write("</tr>");
                context.Response.Write("<TABLE>");
                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> ");
                //  context.Response.Write("<tr><td align='center' colspan='10'><b>Daily Collection Register</b></td></tr>");
                context.Response.Write("<TR>");
                decimal tcashh = 0, tcheque = 0, tonline = 0, tamout = 0;
                decimal Total = 0, CancelTotal = 0, Cash = 0, Cheque = 0, online = 0, DD = 0, Card = 0;
                decimal total = 0, paid = 0, balance = 0;
                if (dt.Rows.Count <= 65536)
                {
                    context.Response.Write("<Td><B>SR NO.</B></Td>");
                    context.Response.Write("<Td><B>Expense</B></Td>");
                    context.Response.Write("<Td><B>Expense SubTotal</B></Td>");
                    context.Response.Write("<Td><B>Expense Total</B></Td>");
                    context.Response.Write("<Td><B>Incomes</B></Td>");
                    context.Response.Write("<Td><B>Incomes SubTotal</B></Td>");
                    context.Response.Write("<Td><B>Incomes Total </B></Td>");
                    context.Response.Write("</TR>");

                    int count = 1;
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        context.Response.Write("<TR>");
                        context.Response.Write("<Td style='text-align:left'> " + count + "</Td>");
                        context.Response.Write("<Td style='text-align:left'> " + dt.Rows[i]["Expence"] + "</Td>");
                        context.Response.Write("<Td style='text-align:right'> " + dt.Rows[i]["ExpSubAmt"] + "</Td>");
                        context.Response.Write("<Td style='text-align:right'> " + dt.Rows[i]["EXTotal"] + "</Td>");
                        context.Response.Write("<Td style='text-align:left'> " + dt.Rows[i]["income"] + "</Td>");
                        context.Response.Write("<Td style='text-align:right'> " + dt.Rows[i]["incSubTotal"] + "</Td>");
                        context.Response.Write("<Td style='text-align:right'> " + dt.Rows[i]["incTotal"] + "</Td>");
                        context.Response.Write("</TR>");
                        //total += Convert.ToDecimal(dt.Rows[i]["Total Fees"]);
                        //paid += Convert.ToDecimal(dt.Rows[i]["Paid Fees"]);
                        //balance += Convert.ToDecimal(dt.Rows[i]["Balance Fees"]);
                        count++;
                    }


                }
                //context.Response.Write("<tr><td colspan='5' align='center'><b>TOTAL</b></td><td align='right'><b>" + total + "</b></td><td align='right'><b>" + paid + "</b></td><td></td><td></td><td align='right'><b>" + balance + "</b></td><td></td>/tr>");
                //context.Response.Write("</Table>");
                //context.Response.Write("</font>");
                //context.Response.Write("<Table style='width:100%'>");
                //context.Response.Write("<tr><td style='height:50px' colspan='7'></td></tr>");
                //context.Response.Write("<tr><td style='width:50%;' colspan='4'>");
                //context.Response.Write("<font style='font-size:10.0pt; font-family:Times New Roman; font-weight:bold;'>Generated By:" + Convert.ToString(HttpContext.Current.Session["Username"]) + "</font>");
                //context.Response.Write("</td><td align='right' style='width:50%;' colspan='6'>");
                //context.Response.Write("<font style='font-size:10.0pt; font-family:Times New Roman; margin-right:0px; font-weight:bold'>Receiver's Signature</font>");
                //context.Response.Write("</td></tr>");
                //context.Response.Write("<tr><td colspan='4'>");
                //context.Response.Write("<font style='font-size:10.0pt; font-family:Times New Roman; font-weight:bold;'>Generated On:" + DateTime.Now.ToString("dd/MM/yyyy HH:mm") + "</font>");
                //context.Response.Write("</td></tr>");
                //context.Response.Write("</Table>");

                context.Response.Flush();
                context.Response.End();

            }


        }
        catch (Exception ex)
        {

        }
    }








}