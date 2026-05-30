using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;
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
using System.Globalization;
using System.IO;
using System.Text;

public partial class Account_Collection_Statement : System.Web.UI.Page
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
    public static string GetAccountNumbers(string BankId, string BranchId)
    {
        string strResult = string.Empty;
        string qry = string.Empty;
        DataTable dt = new DataTable();
        OperationClass operation = new OperationClass();

        qry = string.Format(@"SELECT Id, AccountNo FROM tbl_AccountBankAccount WHERE BankId = {0} and Acadamic_Year={2};", BankId, BranchId,Convert.ToInt32(HttpContext.Current.Session["year"]));
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

    [WebMethod]
    public static string GetBranchList(string BankId)
    {
        string strResult = string.Empty;
        string qry = string.Empty;
        DataTable dt = new DataTable();
        OperationClass operation = new OperationClass();

        qry = string.Format(@"SELECT Id, Branch FROM tbl_AccountBankMaster WHERE BankName = {0} and Acadmic_year={1};", BankId, Convert.ToInt32(HttpContext.Current.Session["year"]));
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

    [WebMethod]
    public static string DropdownlistForAcademic()
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        DataTable dt = new DataTable();

        string qry = string.Format(@"select CompanyCode ,acadmicyear from tblcompanymaster order by isselected desc;");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }

    [WebMethod]
    public static string GetBankList()
    {
        string strResult = string.Empty;
        string qry = string.Empty;
        DataTable dtBanks = new DataTable();
        OperationClass operation = new OperationClass();

        qry = string.Format(@"SELECT DISTINCT BankName, Id FROM TBL_ACCOUNTBANKLIST ORDER BY BankName;");
        dtBanks = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dtBanks);

        return strResult;
    }

    [WebMethod]
    public static void ViewFile()
    {
        try
        {
            OperationClass operation = new OperationClass();
            DataTable dt2 = (DataTable)HttpContext.Current.Session["dtmain"];
            Account_Collection_Statement dt1 = new Account_Collection_Statement();
            dt1.createhtmlendtermattandance(dt2, "Collection_Statement", "COLLECTION STATEMENT");
        }
        catch (Exception m)
        {
            throw;
        }
    }


    public void createhtmlendtermattandance(System.Data.DataTable dtmain, string FileName, string HearderName)
    {
        try
        {
            //string date = (string)HttpContext.Current.Session["date"];
            StringBuilder sb = new StringBuilder();
            OperationClass operation = new OperationClass();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:10.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            //Sets the table border, cell spacing, border color, font of the text, background, 
            //foreground, font height 
            sb.Append("<tr><b style=' font-size: 27px; padding-left: 369px;'>" + HearderName + "</b></tr>");
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' width='100%' style='font-size:10.0pt; font-family:Calibri; background:white; '> <TR style='border:1px solid black;'>");
            // Check not to increase number of records more than 65k according to excel,03 
            // sb.Append("<tr><b>"+HearderName+"</b></tr>");
            Int32 columncount = dtmain.Columns.Count;
            //    
            //foreach (DataRow row in dtmain.Rows)
            //{
            sb.Append("<tr>");
            for (Int32 z = 0; z < columncount; z++)
            {
                if (z == 0 || z == 1 || z == 2 || z == 3 || z == 4 || z == 5)
                {
                    //Write in new column 
                    sb.Append("<Td style='border:1px solid black;'>");
                    //Get column headers  and make it as bold in excel columns 
                    sb.Append("<B>");
                    sb.Append(dtmain.Columns[z].ColumnName);
                    sb.Append("</B>");
                    sb.Append("</Td>");
                }
            }
            sb.Append("</tr>");// 
            //}
            // Get DataTable Column's Row 
            foreach (DataRow row in dtmain.Rows)
            {
                //Write in new row 
                sb.Append("<tr>");// 
                for (int i = 0; i <= columncount - 1; i++)
                {
                    if (i == 0 || i == 1 || i == 2 || i == 3 || i == 4 || i == 5)
                    {
                        sb.Append("<Td style='border:1px solid black;'>");

                        sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString() == "NA" ? "-" : row[i].ToString());
                        sb.Append("</Td>");
                    }
                }
                sb.Append("</tr>");// 
            }

            sb.Append("</Table>");
            sb.Append("</font>");
            //context.Response.TransmitFile(Server.MapPath(".")+"\\Report_"+DateTime.Now+".xls");

            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/"));

            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + "/" + FileName + ".html");
            if (ff1.Exists)
                ff1.Delete();
            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
            sw.WriteLine(sb);
            sw.Close();
            sb = null;

        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    //public void createhtmlendtermattandance(System.Data.DataTable dtmain, string FileName, string HearderName)
    //{
    //    try
    //    {
    //        //string date = (string)HttpContext.Current.Session["date"];
    //        StringBuilder sb = new StringBuilder();
    //        OperationClass operation = new OperationClass();
    //        sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
    //        sb.Append("<font style='font-size:10.0pt; font-family:Calibri;'>");
    //        sb.Append("<BR><BR><BR>");
    //        //Sets the table border, cell spacing, border color, font of the text, background, 
    //        //foreground, font height 
    //        sb.Append("<tr><b style=' font-size: 27px; padding-left: 369px;'>" + HearderName + "</b></tr>");
    //        sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' width='100%' style='font-size:10.0pt; font-family:Calibri; background:white; '> <TR style='border:1px solid black;'>");
    //        // Check not to increase number of records more than 65k according to excel,03 
    //        // sb.Append("<tr><b>"+HearderName+"</b></tr>");
    //        Int32 columncount = dtmain.Columns.Count;
    //        //    
    //        //foreach (DataRow row in dtmain.Rows)
    //        //{
    //        sb.Append("<tr>");
    //        for (Int32 z = 0; z < columncount; z++)
    //        {
    //            // if (z == 0 || z == 1 || z == 2 || z == 3 || z == 4 || z == 5 || z == 6 || z == 7 || z == 8)
    //            // {
    //            //Write in new column 
    //            sb.Append("<Td style='border:1px solid black;'>");
    //            //Get column headers  and make it as bold in excel columns 
    //            sb.Append("<B>");
    //            sb.Append(dtmain.Columns[z].ColumnName);
    //            sb.Append("</B>");
    //            sb.Append("</Td>");
    //            // }
    //        }
    //        sb.Append("</tr>");// 
    //        //}
    //        // Get DataTable Column's Row 
    //        foreach (DataRow row in dtmain.Rows)
    //        {
    //            //Write in new row 
    //            sb.Append("<tr>");// 
    //            for (int i = 0; i <= columncount - 1; i++)
    //            {
    //                //  if (i == 0 || i == 1 || i == 2 || i == 3 || i == 4 || i == 5 || i == 6 || i == 7 || i == 8)
    //                // {
    //                sb.Append("<Td style='border:1px solid black;'>");
    //                //sb.Append(row[i].ToString());
    //                //sb.Append("</Td>");
    //                sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString() == "NA" ? "-" : row[i].ToString());
    //                sb.Append("</Td>");
    //                // }
    //            }
    //            sb.Append("</tr>");// 
    //        }

    //        sb.Append("</Table>");
    //        sb.Append("</font>");
    //        //context.Response.TransmitFile(Server.MapPath(".")+"\\Report_"+DateTime.Now+".xls");

    //        if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/Admin/")))
    //            Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/Admin/"));

    //        FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/Admin/") + "/" + FileName + ".html");
    //        if (ff1.Exists)
    //            ff1.Delete();
    //        StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/Admin/") + FileName + ".html", false);
    //        sw.WriteLine(sb);
    //        sw.Close();
    //        sb = null;

    //    }
    //    catch (Exception ex)
    //    {
    //        throw ex;
    //    }
    //}

    [WebMethod]
    public static string GetAccountsDetails(string StartDate, string Enddate, string BankId, string AccountId, string section)
    {
        string strResult = string.Empty;
        string qry = string.Empty;
        DateTime datestart = new DateTime();
        DataTable data1 = new DataTable();
        DateTime dateend = new DateTime();
        DataTable dt = new DataTable();
        OperationClass operation = new OperationClass();
        string condition = "";
        string condition1 = "";
        string condition2 = "";
        string condition3 = "";
        if (StartDate != "" && StartDate == "")
        {

            datestart = DateTime.ParseExact(StartDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            StartDate = datestart.ToString("MM/dd/yyyy");


        }
        if (StartDate != "" && Enddate != "")
        {

            datestart = DateTime.ParseExact(StartDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            StartDate = datestart.ToString("MM/dd/yyyy");


            dateend = DateTime.ParseExact(Enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            Enddate = dateend.ToString("MM/dd/yyyy");
        } 
      
        condition = " and  DATEDIFF(d,convert(varchar,a.TransactionDate,101),'" + StartDate + "')<=0 and DATEDIFF(d,convert(varchar,a.TransactionDate,101),'" + Enddate + "')>=0";

        condition1 = " and  DATEDIFF(d,convert(varchar,Created_On,101),'" + StartDate + "')<=0 and DATEDIFF(d,convert(varchar,Created_On,101),'" + Enddate + "')>=0";
        condition2 = " and  DATEDIFF(d,convert(varchar,Cheque_Date,101),'" + StartDate + "')<=0 and DATEDIFF(d,convert(varchar,Cheque_Date,101),'" + Enddate + "')>=0";

        condition3 = " and DATEDIFF(d,convert(datetime,a.Date,103),'" + StartDate + "')<=0 and DATEDIFF(d,convert(datetime,a.Date,103),'" + Enddate + "')>=0 ";



        //if (section!="0")
        //{
        //    condition2 = " and  SectionName='" + section + "'";
        //}
        
        //        qry = string.Format(@"
        //SELECT  distinct AccountHolderName,AccountNo,CONVERT(VARCHAR, TransactionDate, 103) AS 'TransactionDate', [Description], Amount, 
        //TransactionType, TransactionMode, BankSlipNo, ChequeNo, ChequeDate
        //FROM tbl_AccountTransaction a,tbl_AccountBankAccount b
        //WHERE Acadmic_year = {0} AND b.BankId = {1} AND BranchId = {2} AND AccountId = {3} OR TransactionMode IN (1, 2, 3)
        //and a.BankId=b.BankId and a.BranchId=b.Branch order by AccountNo desc;", AcademicYear, BankId, BranchId, AccountId);
        //        dt = operation.GetTable4Command(qry);
        //        strResult = operation.ConvertDataTableTojSonString(dt);



        if (BankId == "0" && AccountId == "0")
        {
             qry = string.Format(@"
SELECT  distinct AccountHolderName,AccountNo,OpeningBalance,CONVERT(VARCHAR, TransactionDate, 103) AS 'TransactionDate', [Description], Amount, 
a.TransactionType, a.TransactionMode, BankSlipNo, ChequeNo, ChequeDate Date,case when a.TransactionMode=2 then 'Cheque'
when a.TransactionMode=1 then 'Cash'
when a.TransactionMode=3 then 'transfer' end 	PARTICULARS
FROM tbl_AccountTransaction a,tbl_AccountBankAccount b
WHERE Acadmic_year = {0} {3}
and a.BankId=b.BankId and a.BranchId=b.Branch order by AccountNo desc;", Convert.ToInt32(HttpContext.Current.Session["Year"].ToString()), BankId, AccountId, condition);
        }
        else if (BankId != "" && AccountId == "0")
        {
            
                qry = string.Format(@"
SELECT  distinct AccountHolderName,AccountNo,OpeningBalance,CONVERT(VARCHAR, TransactionDate, 103) AS 'TransactionDate', [Description], Amount, 
a.TransactionType, a.TransactionMode, BankSlipNo, ChequeNo, ChequeDate Date,case when a.TransactionMode=2 then 'Cheque'
when a.TransactionMode=1 then 'Cash'
when a.TransactionMode=3 then 'transfer' end 	PARTICULARS
FROM tbl_AccountTransaction a,tbl_AccountBankAccount b
WHERE Acadmic_year = {0} AND a.bankid = {1}{3}
and a.BankId=b.BankId and a.BranchId=b.Branch order by AccountNo desc;", Convert.ToInt32(HttpContext.Current.Session["Year"].ToString()), BankId, AccountId, condition);

        }

        else
        {
            #region old
//            qry = string.Format(@"select   AccountNo as  AccountNo,
//DateOfOpening COLLATE DATABASE_DEFAULT as 'TransactionDate',isnull(null,'') as [Description],
//MainBalance as  Amount,null as TransactionType, null as TransactionMode,
//isnull(null,'----') as ChequeNo,null as ChequeDate,isnull(null,'---') as PARTICULARS,
//datepart(year,convert(datetime, DateOfOpening, 103)) as ranjeet,datepart(month,convert(datetime, DateOfOpening, 103)) as ranjeet1 ,datepart(day,convert(datetime, DateOfOpening, 103)) as ranjeet2
//from tbl_AccountBankAccount
//where BankId = {0} and id={1}  
//union all 
//SELECT  distinct AccountNo,CONVERT(VARCHAR, TransactionDate, 103) AS 'TransactionDate',c.PettyCashType as SectionName,
//Amount, a.TransactionType,a.TransactionMode,convert(nvarchar(50),ChequeNo) as ChequeNo,ChequeDate Date,case when a.TransactionMode=2 then 'By Cheque'
//when a.TransactionMode=1 then 'By Cash'
//when a.TransactionMode=3 then 'By Online' when a.TransactionMode=4 then 'Pay Order'  end 	PARTICULARS,
//datepart(year,convert(datetime, a.TransactionDate, 103)) as ranjeet,datepart(month,convert(datetime, a.TransactionDate, 103)) as ranjeet1 ,datepart(day,convert(datetime, a.TransactionDate, 103)) as ranjeet2  
//FROM tbl_AccountTransaction a,tbl_AccountBankAccount b,tbl_PettyCashEntry c
//WHERE  b.BankId = {0} AND AccountId = {1}{2}
//and a.BankId=b.BankId and a.BranchId=b.Branch and a.AccountId=b.Id and  a.TransactionType=1  and a.SectionName=convert(varchar,c.ID)
//union all 
//select distinct AccountNo,Expenditure_Date,Discriptions COLLATE DATABASE_DEFAULT as Discriptions ,Amount,isnull(null,1) as TransactionType,
//Payement_Type as TransactionMode,convert(nvarchar(50),Cheque_No) as Cheque_No ,null as Date,null as PARTICULARS,
//datepart(year,convert(datetime, Expenditure_Date, 103)) as ranjeet,datepart(month,convert(datetime, Expenditure_Date, 103)) as ranjeet1 ,datepart(day,convert(datetime, Expenditure_Date, 103)) as ranjeet2 
//from DonationPaymet_Entry
//where AccountNo in(select AccountNo from tbl_AccountBankAccount where ID={1}){3}
//union all  
//select AccountNo,Intrest_Date COLLATE DATABASE_DEFAULT,Discriptions,Amount,isnull(null,'') as TransactionType, 
//isnull(null,'')  as TransactionMode,isnull(null,'----') as cheque_no,null as Date,isnull(null,'---') as PARTICULARS,
//datepart(year,convert(datetime, Intrest_Date, 103)) as ranjeet,datepart(month,convert(datetime, Intrest_Date, 103)) as ranjeet1 ,datepart(day,convert(datetime, Intrest_Date, 103)) as ranjeet2 
//from tblBankIntrestEntry where AccountNo in(select AccountNo from tbl_AccountBankAccount where ID={1}) {3}
//union all  
//SELECT   AccountNo,CONVERT(varchar, a.Cheque_Date,103) AS 'TransactionDate',b.Particulars,
//Cheque_Amount, null as TransactionType,Is_Cheque_Cash as  TransactionMode ,convert(nvarchar(50),ChequeNo) as ChequeNo,null as ChequeDate,
//case when a.Is_Cheque_Cash=4 then 'By Cash' when a.Is_Cheque_Cash=3 then 'By Cheque'when a.Is_Cheque_Cash=5 then 'By Transfer' end 	PARTICULARS,
//datepart(year,convert(datetime, Cheque_Date, 103)) as ranjeet,datepart(month,convert(datetime, Cheque_Date, 103)) as ranjeet1 ,datepart(day,convert(datetime, Cheque_Date, 103)) as ranjeet2 
//FROM tblSalePaymentEntry a , tblsalesentry b
//WHERE a.Bill_EntryNo=b.Bill_Id and AccountNo in (select AccountNo from tbl_AccountBankAccount where id={1}){4}
// union all 
//SELECT AccountNumber,Date AS 'TransactionDate',a.Description,
//ReceivedAmount, isnull (null,'-') as TransactionType,isnull(null,'-') as    TransactionMode ,convert(nvarchar(50),ChequeNo) COLLATE DATABASE_DEFAULT as ChequeNo,null as ChequeDate,
// PaymentMode as PARTICULARS,
//datepart(year,convert(datetime, Date, 103)) as ranjeet,datepart(month,convert(datetime, Date, 103)) as ranjeet1 ,datepart(day,convert(datetime, Date, 103)) as ranjeet2 
//FROM tblLoanAccountIncomeentry a 
//WHERE   AccountNumber in (select AccountNo from tbl_AccountBankAccount where id={1}){5}
//order by ranjeet,ranjeet1,ranjeet2 asc;", BankId, AccountId, condition, condition1, condition2, condition3);
            #endregion
            #region new
            qry = string.Format(@"select   AccountNo as  AccountNo,
DateOfOpening COLLATE DATABASE_DEFAULT as 'TransactionDate',isnull(null,'') as [Description],
MainBalance as  Amount,null as TransactionType, null as TransactionMode,
isnull(null,'----') as ChequeNo,null as ChequeDate,isnull(null,'---') as PARTICULARS,
datepart(year,convert(datetime, DateOfOpening, 103)) as ranjeet,datepart(month,convert(datetime, DateOfOpening, 103)) as ranjeet1 ,datepart(day,convert(datetime, DateOfOpening, 103)) as ranjeet2
from tbl_AccountBankAccount
where BankId = (case when '{0}'='-1' then BankId else '{0}' end) and id=(case when '{1}'='-1' then id else '{1}' end)  
union all 
SELECT  distinct AccountNo,CONVERT(VARCHAR, TransactionDate, 103) AS 'TransactionDate',c.PettyCashType as SectionName,
Amount, a.TransactionType,a.TransactionMode,convert(nvarchar(50),ChequeNo) as ChequeNo,ChequeDate Date,case when a.TransactionMode=2 then 'By Cheque'
when a.TransactionMode=1 then 'By Cash'
when a.TransactionMode=3 then 'By Online' when a.TransactionMode=4 then 'Pay Order'  end 	PARTICULARS,
datepart(year,convert(datetime, a.TransactionDate, 103)) as ranjeet,datepart(month,convert(datetime, a.TransactionDate, 103)) as ranjeet1 ,datepart(day,convert(datetime, a.TransactionDate, 103)) as ranjeet2  
FROM tbl_AccountTransaction a,tbl_AccountBankAccount b,tbl_PettyCashEntry c
WHERE  b.BankId = (case when '{0}'='-1' then b.BankId else '{0}' end) AND AccountId = (case when '{1}'='-1' then b.BankId else '{1}' end) {2}
and a.BankId=b.BankId and a.BranchId=b.Branch and a.AccountId=b.Id and  a.TransactionType=1  and a.SectionName=convert(varchar,c.ID)
union all 
select distinct AccountNo,Expenditure_Date,Discriptions COLLATE DATABASE_DEFAULT as Discriptions ,Amount,isnull(null,1) as TransactionType,
Payement_Type as TransactionMode,convert(nvarchar(50),Cheque_No) as Cheque_No ,null as Date,null as PARTICULARS,
datepart(year,convert(datetime, Expenditure_Date, 103)) as ranjeet,datepart(month,convert(datetime, Expenditure_Date, 103)) as ranjeet1 ,datepart(day,convert(datetime, Expenditure_Date, 103)) as ranjeet2 
from DonationPaymet_Entry
where AccountNo in(select AccountNo from tbl_AccountBankAccount where ID=(case when '{1}'='-1' then ID else '{1}' end)){3}
union all  
select AccountNo,Intrest_Date COLLATE DATABASE_DEFAULT,Discriptions,Amount,isnull(null,'') as TransactionType, 
isnull(null,'')  as TransactionMode,isnull(null,'----') as cheque_no,null as Date,isnull(null,'---') as PARTICULARS,
datepart(year,convert(datetime, Intrest_Date, 103)) as ranjeet,datepart(month,convert(datetime, Intrest_Date, 103)) as ranjeet1 ,datepart(day,convert(datetime, Intrest_Date, 103)) as ranjeet2 
from tblBankIntrestEntry where AccountNo in(select AccountNo from tbl_AccountBankAccount where ID=(case when '{1}'='-1' then ID else '{1}' end)) {3}
union all  
SELECT   AccountNo,CONVERT(varchar, a.Cheque_Date,103) AS 'TransactionDate',b.Particulars,
Cheque_Amount, null as TransactionType,Is_Cheque_Cash as  TransactionMode ,convert(nvarchar(50),ChequeNo) as ChequeNo,null as ChequeDate,
case when a.Is_Cheque_Cash=4 then 'By Cash' when a.Is_Cheque_Cash=3 then 'By Cheque'when a.Is_Cheque_Cash=5 then 'By Transfer' end 	PARTICULARS,
datepart(year,convert(datetime, Cheque_Date, 103)) as ranjeet,datepart(month,convert(datetime, Cheque_Date, 103)) as ranjeet1 ,datepart(day,convert(datetime, Cheque_Date, 103)) as ranjeet2 
FROM tblSalePaymentEntry a , tblsalesentry b
WHERE a.Bill_EntryNo=b.Bill_Id and AccountNo in (select AccountNo from tbl_AccountBankAccount where id=(case when '{1}'='-1' then ID else '{1}' end)){4}
 union all 
SELECT AccountNumber,Date AS 'TransactionDate',a.Description,
ReceivedAmount, isnull (null,'-') as TransactionType,isnull(null,'-') as    TransactionMode ,convert(nvarchar(50),ChequeNo) COLLATE DATABASE_DEFAULT as ChequeNo,null as ChequeDate,
 PaymentMode as PARTICULARS,
datepart(year,convert(datetime, Date, 103)) as ranjeet,datepart(month,convert(datetime, Date, 103)) as ranjeet1 ,datepart(day,convert(datetime, Date, 103)) as ranjeet2 
FROM tblLoanAccountIncomeentry a 
WHERE   AccountNumber in (select AccountNo from tbl_AccountBankAccount where id=(case when '{1}'='-1' then ID else '{1}' end)){5}
order by ranjeet,ranjeet1,ranjeet2 asc;", BankId, AccountId, condition, condition1, condition2, condition3);
            #endregion



        }
        dt = operation.GetTable4Command(qry);
     
        strResult = operation.ConvertDataTableTojSonString(dt);
        data1 = dt.DefaultView.ToTable(true, "TransactionDate", "Description", "PARTICULARS", "ChequeNo", "Amount");
        HttpContext.Current.Session["dtmain"] = data1;
        return strResult;
    }

    //[WebMethod]
    //public static string Getsection()
    //{
    //    string strResult = string.Empty;
    //    OperationClass operation = new OperationClass();
    //    System.Data.DataTable dt = new System.Data.DataTable();

    //    string qry = string.Format(@"select ID,PettyCashType from tbl_PettyCashEntry order by id ASC;");
    //    dt = operation.GetTable4Command(qry);
    //    strResult = operation.ConvertDataTableTojSonString(dt);

    //    return strResult;
    //}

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

}