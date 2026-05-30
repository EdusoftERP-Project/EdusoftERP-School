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


public partial class Accounts_BankStatement : System.Web.UI.Page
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
    public static string GetAccountsDetails(string startdate, string enddate, string BankId, string BranchId, string AccountId)
    {
        string strResult = string.Empty;

        string openingbalance1 = string.Empty;
        string qry = string.Empty;

        string PreviMainBalance = string.Empty;
        DataTable dt = new DataTable();
        DataTable data1 = new DataTable();
        OperationClass operation = new OperationClass();
        string condition = "", orderClause = "";
        DateTime datestart = new DateTime();
        DateTime dateend = new DateTime();
        DateTime staretdate12 = new DateTime();
        string date2 = startdate + "-" + enddate;
        HttpContext.Current.Session["date"] = date2;
        string Start_Date = startdate, end_date = enddate;
        Decimal TotalPreviousBalacne2 = 0;
        if (startdate != "" && enddate == "")
        {

            datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            startdate = datestart.ToString("MM/dd/yyyy");

            condition = condition + " and  DATEDIFF(d,convert(varchar,a.createdon,101),'" + startdate + "')=0";

            orderClause = " order by a.created_on asc";
        }
        if (startdate != "" && enddate != "")
        {

            datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            startdate = datestart.ToString("MM/dd/yyyy");

            dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            enddate = dateend.ToString("MM/dd/yyyy");
            //condition = condition + " and  DATEDIFF(d,convert(varchar,a.CreatedOn,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.CreatedOn,101),'" + enddate + "')>=0";
        }

        string Startdate1 = operation.ExecuteScalar4Command(string.Format(@"select DateOfOpening from tbl_AccountBankAccount where AccountHolderName={0}", AccountId));
        staretdate12 = DateTime.ParseExact(Startdate1, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
        // string ss = staretdate12.ToString("MM/dd/yyyy");


        if (staretdate12.Date < datestart.Date)
        {
            string previousStartdate = operation.ExecuteScalar4Command(string.Format(@"select DateOfOpening from tbl_AccountBankAccount where AccountHolderName={0}", AccountId));
            //datestart = DateTime.ParseExact(previousStartdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            //previousStartdate = datestart.ToString("MM/dd/yyyy");

            string previousEndDate1 = "";
            DateTime time = new DateTime();
            previousEndDate1 = operation.ExecuteScalar4Command(string.Format(@"select DATEADD(DD,-1, '{0}') from tbl_AccountTransaction where AccountId={2} ", startdate, enddate, AccountId, BankId, BranchId));
            previousEndDate1 = operation.ExecuteScalar4Command(string.Format(@"select  DATEADD(DD,-1, '{0}')  from tblExpenditure_Entry where Account in(select AccountNo from tbl_AccountBankAccount where AccountHolderName={2} )", startdate, enddate, AccountId, BankId, BranchId));
            if (previousEndDate1 != "")
            {
                time = DateTime.Parse(Convert.ToString(previousEndDate1));
            }


            var previousEndDate = Convert.ToString(time.ToString("MM/dd/yyyy"));
            string mainbalance = "";
            string creditbalance = "";
            string debitbalance = "";
            string expencebalance = "";
            string creditbalance1 = "";
            string creditbalance2 = "";
            //Main Balance Amount
            mainbalance = operation.ExecuteScalar4Command(string.Format(@"select MainBalance  from tbl_AccountBankAccount  where AccountHolderName={2} and BankId={0} and IFSCCode='{1}'", BankId, BranchId, AccountId));
            //Total Income Amount of tbl_AccountTransaction   
            creditbalance = operation.ExecuteScalar4Command(string.Format(@" select ISNULL(sum(convert(decimal(10,2),Amount)),0) from tbl_AccountTransaction where  TransactionType=1 and AccountId={4} and   
              convert(date, chkDepositeDate, 103) < convert(date, '{5}', 103)", previousStartdate, previousEndDate, BankId, BranchId, AccountId, Start_Date, end_date));

            //Total Income Amount of Donation
            creditbalance1 = operation.ExecuteScalar4Command(string.Format(@" select ISNULL(sum(convert(float,Amount)),0) from DonationPaymet_Entry where  AccountNo in (select AccountNo from tbl_AccountBankAccount where AccountHolderName={4}) and   
     convert(date, chkDepositeDate, 103) < convert(date, '{5}', 103)", previousStartdate, previousEndDate, BankId, BranchId, AccountId, Start_Date, end_date));


            //Total Deposite Amount of tblBankIntrestEntry
            creditbalance2 = operation.ExecuteScalar4Command(string.Format(@" select ISNULL(sum(convert(decimal(10,2),Amount)),0) from tblBankIntrestEntry where  AccountNo in (select AccountHolderName from tbl_AccountBankAccount where AccountHolderName={4}) and   
      convert(date, chkDepositeDate, 103) < convert(date, '{5}', 103)", previousStartdate, previousEndDate, BankId, BranchId, AccountId, Start_Date, end_date));


            debitbalance = operation.ExecuteScalar4Command(string.Format(@" select ISNULL(sum(convert(decimal(10,2),Amount)),0) from tbl_AccountTransaction where  TransactionType!=1 and AccountId={4} and  
     convert(date, chkDepositeDate, 103) < convert(date, '{5}', 103)", previousStartdate, previousEndDate, BankId, BranchId, AccountId, Start_Date, end_date));

            expencebalance = operation.ExecuteScalar4Command(string.Format(@" select ISNULL(sum(convert(decimal(10,2),Amount)),0) from  tblExpenditure_Entry where  account in (select AccountNo from tbl_accountbankaccount where AccountHolderName={4} ) and
     convert(date, chkDepositeDate, 103) < convert(date, '{6}', 103) ", previousStartdate, previousEndDate, BankId, BranchId, AccountId, Convert.ToInt32(HttpContext.Current.Session["Year"]), Start_Date, end_date));
            //------------------------------------------------------------
            //-
            string LoanExpense = operation.ExecuteScalar4Command(string.Format(@" select ISNULL(sum(convert(decimal(10,2),ReceivedAmount)),0) from  tblLoanaaccountentry where  AccountNumber in (select AccountNo from tbl_accountbankaccount where AccountHolderName={4} ) and
     convert(date, chkDepositeDate, 103) < convert(date, '{5}', 103)", previousStartdate, previousEndDate, BankId, BranchId, AccountId, Start_Date, end_date));

            // +
            string LoanIncome = operation.ExecuteScalar4Command(string.Format(@" select ISNULL(sum(convert(decimal(10,2),ReceivedAmount)),0) from  tblLoanAccountIncomeentry where AccountNumber in (select AccountNo from tbl_accountbankaccount where AccountHolderName={4} ) and
     convert(date, chkDepositeDate, 103) < convert(date, '{5}', 103)", previousStartdate, previousEndDate, BankId, BranchId, AccountId, Start_Date, end_date));

            //-
            string BillEntry = operation.ExecuteScalar4Command(string.Format(@" select ISNULL(sum(convert(decimal(10,2),Cheque_Amount)),0) from  tblPaymentEntry where AccountNo in (select AccountNo from tbl_accountbankaccount where AccountHolderName={4} ) and
  convert(date, chkDepositeDate, 103) < convert(date, '{5}', 103)", previousStartdate, previousEndDate, BankId, BranchId, AccountId, Start_Date, end_date));

            // +
            string SaleEntry = operation.ExecuteScalar4Command(string.Format(@" select ISNULL(sum(convert(decimal(10,2),Cheque_Amount)),0) from  tblSalePaymentEntry where AccountNo in (select AccountNo from tbl_accountbankaccount where AccountHolderName={4} ) and
  convert(date, chkDepositeDate, 103) < convert(date, '{5}', 103)", previousStartdate, previousEndDate, BankId, BranchId, AccountId, Start_Date, end_date));


            Decimal TotalPreviousBalacne = Convert.ToDecimal(mainbalance) + Convert.ToDecimal(creditbalance) + Convert.ToDecimal(creditbalance1) + Convert.ToDecimal(LoanIncome) + Convert.ToDecimal(SaleEntry);
            Decimal TotalPreviousBalacne1 = Convert.ToDecimal(debitbalance) + Convert.ToDecimal(expencebalance) + Convert.ToDecimal(LoanExpense) + Convert.ToDecimal(BillEntry);
            TotalPreviousBalacne2 = Convert.ToDecimal(TotalPreviousBalacne) - Convert.ToDecimal(TotalPreviousBalacne1);


            #region old
            //            qry = string.Format(@"
            //      SELECT  distinct  AccountNo, CONVERT(VARCHAR(50), TransactionDate, 103) AS 'TransactionDate', ISNULL(c.PettyCashType,'-') as Description, Amount, 
            //a.TransactionType, a.TransactionMode, convert(nvarchar(50),ChequeNo) ChequeNo, ChequeDate Date, a.createdon as 'Created_On',null as totalamountpp,a.chkDepositeDate,
            //datepart(year,convert(datetime, a.chkDepositeDate, 103)) as ranjeet,datepart(month,convert(datetime, a.chkDepositeDate, 103)) as ranjeet1 ,datepart(day,convert(datetime, a.chkDepositeDate, 103)) as ranjeet2  
            //FROM tbl_AccountTransaction a,tbl_AccountBankAccount b,tbl_PettyCashEntry c
            //where   DATEDIFF(d,convert(varchar (50),a.TransactionDate,101),'{1}')<=0 and DATEDIFF(d,convert(varchar (50),a.TransactionDate,101),'{2}')>=0  AND b.BankId ={3}
            // AND BranchId = {4}  AND a.AccountId =b.id  AND AccountId = {5} and a.BankId=b.BankId and a.BranchId=b.Branch and a.chkDepositeDate is not  null  and a.SectionName=convert(varchar,c.ID) 
            //union all 
            //select AccountNo,Expenditure_Date,Discriptions COLLATE DATABASE_DEFAULT as  Discriptions,Amount, case when Payement_Type=1 then 1 
            // when Payement_Type=2 then 1 when Payement_Type=3 then 1 when Payement_Type=4 then 1 end Payement_Type,null as TransactionMode, convert(nvarchar(50),Cheque_No) ChequeNo,cheque_date,Created_on as 'Created_On',null as totalamountpp,chkDepositeDate,
            // datepart(year,convert(datetime, Expenditure_Date, 103)) as ranjeet,datepart(month,convert(datetime, Expenditure_Date, 103)) as ranjeet1 ,
            //datepart(day,convert(datetime, Expenditure_Date, 103)) as ranjeet2  from DonationPaymet_Entry where AccountNo in (select AccountNo from tbl_AccountBankAccount where ID={5})
            //and DATEDIFF(d,convert(datetime,Expenditure_Date,103),'{1}')<=0 and DATEDIFF(d,convert(datetime,Expenditure_Date,103),'{2}')>=0 and chkDepositeDate is null 
            //union all 
            //select distinct c.AccountNo as AccountNo,Expenditure_Date AS 'TransactionDate',d.PettyCashType as Discriptions, a.Amount,isnull(null,'2') as TransactionType
            //,isnull(null,'2') as TransactionMode , convert(nvarchar(50),Cheque_No)  COLLATE DATABASE_DEFAULT  as 'ChequeNo' ,cheque_date date, a.CreatedOn as 'Created_On',null as totalamountpp,
            //a.chkDepositeDate,datepart(year,convert(datetime, cast(a.chkDepositeDate as varchar),103)) as ranjeet,datepart(month,convert(datetime, cast(a.chkDepositeDate as varchar),103)) as ranjeet1 ,datepart(day,convert(datetime, cast(a.chkDepositeDate as varchar),103)) as ranjeet2 
            //from tblExpenditure_Entry a, tblExpenditureMaster b ,tbl_AccountBankAccount c,tbl_PettyCashEntry d   where account is not null  and account='{5}'
            //and  DATEDIFF(d,convert(varchar,a.CreatedOn,101),'{1}')<=0 and DATEDIFF(d,convert(varchar,a.CreatedOn,101),'{2}')>=0 and  
            //  b.Expenditure_Code=a.Expenditure_type and a.chkDepositeDate is not  null and a.account=c.Id and a.AccountHolderName=d.Id
            //  union all
            //select   b.AccountNo,Intrest_Date COLLATE DATABASE_DEFAULT  as TransactionDate ,   Discriptions   as 'Discriptions' ,Amount,
            //isnull(null,'1') as TransactionType,isnull(null,'-1')  as TransactionMode, isnull(null,'-') as ChequeNo,null as Date,a.Created_On  as 'Created_On',null as totalamountpp,a.chkDepositeDate,
            //datepart(year,convert(datetime, a.chkDepositeDate, 103)) as ranjeet,datepart(month,convert(datetime, a.chkDepositeDate, 103)) as ranjeet1 ,datepart(day,convert(datetime, a.chkDepositeDate, 103)) as ranjeet2 
            //from tblBankIntrestEntry a,tbl_AccountBankAccount b  where    DATEDIFF(d,convert(varchar,a.Created_On,101),'{1}')<=0 and DATEDIFF(d,convert(varchar,a.Created_On,101),'{2}')>=0   
            //and a.AccountNo='{5}' and  a.chkDepositeDate is not null and BankName='{3}'  and a.Branch='{4}'  and a.AccountNo=b.Id 
            //union all 
            //select   b.AccountNo as AccountNo,Date as TransactionDate ,   Description   as 'Discriptions' ,ReceivedAmount as Amount,
            //isnull(null,'2') as TransactionType,case when PaymentMode='Cash' then 1 
            // when PaymentMode='Cheque' then 2 end PaymentMode, ChequeNo as ChequeNo,null as Date,a.Created_On  as 'Created_On',null as totalamountpp,a.chkDepositeDate,
            //datepart(year,convert(datetime, a.chkDepositeDate, 103)) as ranjeet,datepart(month,convert(datetime, a.chkDepositeDate, 103)) as ranjeet1 ,datepart(day,convert(datetime, a.chkDepositeDate, 103)) as ranjeet2
            //from tblLoanaaccountentry a, tbl_AccountBankAccount b where  DATEDIFF(d,convert(datetime,Date,103),'{1}')<=0 and DATEDIFF(d,convert(datetime,Date,103),'{2}')>=0 
            //and AccountNumber='{5}' and  a.chkDepositeDate is not null 
            //and BankName='{3}'  and a.Branch='{4}'  and a.AccountNumber=b.Id
            //union all 
            //select   b.AccountNo as AccountNo,Date as TransactionDate ,   Description   as 'Discriptions' ,ReceivedAmount as Amount,
            //isnull(null,'1') as TransactionType,case when PaymentMode='Cash' then 1 
            // when PaymentMode='Cheque' then 2 end PaymentMode, ChequeNo as ChequeNo,null as Date,a.Created_On  as 'Created_On',null as totalamountpp,a.chkDepositeDate,
            //datepart(year,convert(datetime, a.chkDepositeDate, 103)) as ranjeet,datepart(month,convert(datetime, a.chkDepositeDate, 103)) as ranjeet1 ,datepart(day,convert(datetime, a.chkDepositeDate, 103)) as ranjeet2
            //from tblLoanAccountIncomeentry a, tbl_AccountBankAccount b where  DATEDIFF(d,convert(datetime,Date,103),'{1}')<=0 and DATEDIFF(d,convert(datetime,Date,103),'{2}')>=0 
            //and AccountNumber='{5}' and  a.chkDepositeDate is not null 
            //and BankName='{3}'  and a.Branch='{4}'  and a.AccountNumber=b.Id
            //union all
            //select  AccountNo as AccountNo,convert(varchar(50),Cheque_Date,103) as TransactionDate ,   b.Particulars   as 'Discriptions' ,Cheque_Amount as Amount,
            //isnull(null,'2') as TransactionType,ISNULL(null,'2') AS paymentmode, convert(nvarchar(50),ChequeNo) as ChequeNo,null as Date,a.Created_On  as 'Created_On',null as totalamountpp,chkDepositeDate,
            //datepart(year,convert(datetime, chkDepositeDate, 103)) as ranjeet,datepart(month,convert(datetime, chkDepositeDate, 103)) as ranjeet1 ,datepart(day,convert(datetime, chkDepositeDate, 103)) as ranjeet2 
            //from tblPaymentEntry a, tblBillEntry b where  DATEDIFF(d,convert(varchar,Cheque_Date,101),'{1}')<=0 and DATEDIFF(d,convert(varchar,Cheque_Date,101),'{2}')>=0
            //and AccountNo in (select AccountNo from tbl_AccountBankAccount where ID={5}) and chkDepositeDate is  not null 
            //and Bank_Name in (select BankName from  tbl_accountBankList where ID={3}) and a.Bill_EntryNo=b.Bill_Id
            //union all
            //select  AccountNo as AccountNo,convert(varchar(50),Cheque_Date,103) as TransactionDate ,   b.Particulars   as 'Discriptions' ,Cheque_Amount as Amount,
            //isnull(null,'1') as TransactionType,ISNULL(null,'2') AS paymentmode, convert(nvarchar(50),ChequeNo) as ChequeNo,null as Date,a.Created_On  as 'Created_On',null as totalamountpp,chkDepositeDate,
            //datepart(year,convert(datetime, chkDepositeDate, 103)) as ranjeet,datepart(month,convert(datetime, chkDepositeDate, 103)) as ranjeet1 ,datepart(day,convert(datetime, chkDepositeDate, 103)) as ranjeet2 
            //from tblSalePaymentEntry a, tblsalesentry b where  DATEDIFF(d,convert(varchar,Cheque_Date,101),'{1}')<=0 and DATEDIFF(d,convert(varchar,Cheque_Date,101),'{2}')>=0
            //and AccountNo in (select AccountNo from tbl_AccountBankAccount where ID={5}) and chkDepositeDate is not  null 
            //and Bank_Name in (select BankName from  tbl_accountBankList where ID={3}) and a.Bill_EntryNo=b.Bill_Id
            //order by ranjeet,ranjeet1,ranjeet2,Created_On asc
            //", Convert.ToInt32(HttpContext.Current.Session["Year"]), startdate, enddate, BankId, BranchId, AccountId, TotalPreviousBalacne2);
            #endregion
            #region new
            qry = string.Format(@"
      SELECT  distinct  AccountNo, CONVERT(VARCHAR(50), a.chkDepositeDate, 103) AS 'TransactionDate',  --c.PettyCashType
Description as Description, Amount, 
a.TransactionType, a.TransactionMode,   convert(nvarchar(50),ChequeNo) ChequeNo, ChequeDate Date, a.createdon as 'Created_On',0.00 as 'totalamountpp',
datepart(year,convert(date,a.chkDepositeDate,103)) as ranjeet,datepart(month,convert(date,a.chkDepositeDate,103)) as ranjeet1 ,datepart(day,convert(date,a.chkDepositeDate,103)) as ranjeet2
FROM tbl_AccountTransaction a,tbl_AccountBankAccount b,tbl_PettyCashEntry c
where (convert(date, a.chkDepositeDate, 103) between convert(date, '{7}', 103) and convert(date, '{8}', 103)) AND b.BankId ={3}
 AND b.IFSCCode = '{4}'  AND a.AccountId =b.AccountHolderName  AND AccountId = {5} and a.BankId=b.BankId and a.BranchId=b.Branch and a.SectionName=convert(varchar,c.ID) 
 union all 
  select AccountNo,chkDepositeDate as 'TransactionDate',Discriptions COLLATE DATABASE_DEFAULT as  Description,Amount, case when Payement_Type=1 then 1 
 when Payement_Type=2 then 1 when Payement_Type=3 then 1 when Payement_Type=4 then 1 end Payement_Type,null as TransactionMode, convert(nvarchar(50),Cheque_No) ChequeNo,cheque_date,Created_on as 'Created_On',0.00 as 'totalamountpp',
 datepart(year,convert(date,chkDepositeDate,103)) as ranjeet,datepart(month,convert(date,chkDepositeDate,103)) as ranjeet1 ,
datepart(day,convert(date,chkDepositeDate,103)) as ranjeet2  from DonationPaymet_Entry where AccountNo in (select AccountNo from tbl_AccountBankAccount where AccountHolderName={5})
and (convert(date, chkDepositeDate, 103) between convert(date, '{7}', 103) and convert(date, '{8}', 103))
union all 
select distinct AccountNo as AccountNo,a.chkDepositeDate AS 'TransactionDate',--b.Expenditure_Name
a.Discriptions as Description, a.Amount,(case when Payement_Type=31 then '5' else isnull(null,'2') end) as TransactionType
,(case when Payement_Type=31 then '5' else isnull(null,'2') end) as TransactionMode ,  convert(nvarchar(50),Cheque_No) COLLATE DATABASE_DEFAULT AS 'ChequeNo' ,cheque_date date, a.CreatedOn as 'Created_On',0.00 as 'totalamountpp',
datepart(year,convert(date,a.chkDepositeDate,103)) as ranjeet,datepart(month,convert(date,a.chkDepositeDate,103)) as ranjeet1 ,
datepart(day,convert(date,a.chkDepositeDate,103)) as ranjeet2 
from tblExpenditure_Entry a, tblExpenditureMaster b ,tbl_AccountBankAccount c  where AccountHolder='{5}'
  and (convert(date, a.chkDepositeDate, 103) between convert(date, '{7}', 103) and convert(date, '{8}', 103))  and   
  b.Expenditure_Code=a.Expenditure_type  and a.account=c.AccountNo 
 union all
select   b.AccountNo,a.chkDepositeDate COLLATE DATABASE_DEFAULT  as TransactionDate ,   Discriptions   as 'Description' ,Amount,
isnull(null,'1') as TransactionType,isnull(null,'-1')  as TransactionMode, isnull(null,'-') as ChequeNo,null as Date,a.Created_On  as 'Created_On',0.00 as 'totalamountpp',
datepart(year,convert(date,a.chkDepositeDate,103)) as ranjeet,datepart(month,convert(date,a.chkDepositeDate,103)) as ranjeet1 ,
datepart(day,convert(date,a.chkDepositeDate,103)) as ranjeet2 
from tblBankIntrestEntry a,tbl_AccountBankAccount b where 
(convert(date, a.chkDepositeDate, 103) between convert(date, '{7}', 103) and convert(date, '{8}', 103))
and a.AccountNo='{5}' and  a.chkDepositeDate is not null
and a.BankName='{3}'  and b.IFSCCode='{4}' and a.AccountNo=b.AccountHolderName 
union all 
select   b.AccountNo as AccountNo,convert(varchar(50),a.chkDepositeDate,103) as TransactionDate ,   Description   as 'Description' ,ReceivedAmount as Amount,
isnull(null,'1') as TransactionType,(Case when PaymentMode=5 then 4 else 5 end) AS paymentmode, ChequeNo as ChequeNo,null as Date,a.Created_On  as 'Created_On',0.00 as 'totalamountpp',
datepart(year,convert(date,a.chkDepositeDate,103)) as ranjeet,datepart(month,convert(date,a.chkDepositeDate,103)) as ranjeet1 ,datepart(day,convert(date,a.chkDepositeDate,103)) as ranjeet2 
from tblLoanaaccountentry a, tbl_AccountBankAccount b where (convert(date, a.chkDepositeDate, 103) between convert(date, '{7}', 103) and convert(date, '{8}', 103))
and AccountNumber in (select AccountNo from tbl_AccountBankAccount where ID='{5}') and a.BankName='{3}' and b.IFSCCode='{4}'  and a.AccountNumber=b.AccountNo   and b.AccountHolderName=c.AccountHolderName and a.BankName=b.BankId and a.Branch=b.Branch 
union all 
select   b.AccountNo as AccountNo,a.chkDepositeDate as TransactionDate ,   Description   as 'Description' ,ReceivedAmount as Amount,
PaymentMode as TransactionType,PaymentMode as TransactionMode, ChequeNo as ChequeNo,null as Date,a.Created_On  as 'Created_On',0.00 as 'totalamountpp',
datepart(year,convert(date,a.chkDepositeDate,103)) as ranjeet,datepart(month,convert(date,a.chkDepositeDate,103)) as ranjeet1 ,datepart(day,convert(date,a.chkDepositeDate,103)) as ranjeet2 
from tblLoanAccountIncomeentry a, tbl_AccountBankAccount b where  (convert(date, a.chkDepositeDate, 103) between convert(date, '{7}', 103) and convert(date, '{8}', 103))
and AccountNumber in (select AccountNo from tbl_AccountBankAccount where ID='{5}') and a.BankName='{3}' and b.IFSCCode='{4}'  and a.AccountNumber=b.AccountNo  and b.AccountHolderName=c.AccountHolderName and a.BankName=b.BankId and a.Branch=b.Branch 
union all
select  AccountNo as AccountNo,convert(varchar(50),a.chkDepositeDate,103) as TransactionDate ,   b.Particulars   as 'Description' ,(case when Is_Cheque_Cash=5 then Ecs_Amount else Cheque_Amount end) as Amount,
Is_Cheque_Cash as TransactionType,Is_Cheque_Cash AS TransactionMode, convert(nvarchar(50),ChequeNo) as ChequeNo,null as Date,a.Created_On  as 'Created_On',0.00 as 'totalamountpp',
datepart(year,convert(date,a.chkDepositeDate,103)) as ranjeet,datepart(month,convert(date,a.chkDepositeDate,103)) as ranjeet1 ,datepart(day,convert(date,a.chkDepositeDate,103)) as ranjeet2 
from tblPaymentEntry a, tblBillEntry b where (convert(date, a.chkDepositeDate, 103) between convert(date, '{7}', 103) and convert(date, '{8}', 103))
and AccountNo in (select AccountNo from tbl_AccountBankAccount where AccountHolderName={5})
and Bank_Name in (select BankName from  tbl_accountBankList where ID={3}) and a.Bill_EntryNo=b.Bill_Id
union all
select  AccountNo as AccountNo,convert(varchar(50),a.chkDepositeDate,103) as TransactionDate ,   b.Particulars   as 'Description' ,(isnull(Cheque_Amount,0)+isnull(Cash_Amount,0)+isnull(Ecs_Amount,0)+isnull(UPI_Amount,0)) as Amount,
isnull(null,'2') as TransactionType,ISNULL(null,'2') AS paymentmode, (case when Is_Cheque_Cash=7 then Refrence_No else Convert(varchar(max),ChequeNo) end) as ChequeNo,null as Date,a.Created_On  as 'Created_On',0.00 as 'totalamountpp',
datepart(year,convert(date,a.chkDepositeDate,103)) as ranjeet,datepart(month,convert(date,a.chkDepositeDate,103)) as ranjeet1 ,datepart(day,convert(date,a.chkDepositeDate,103)) as ranjeet2 
from tblSalePaymentEntry a, tblsalesentry b where (convert(date, a.chkDepositeDate, 103) between convert(date, '{7}', 103) and convert(date, '{8}', 103))
and AccountNo in (select AccountNo from tbl_AccountBankAccount where AccountHolderName={5})
and Bank_Name in (select BankName from  tbl_accountBankList where ID={3}) and a.Bill_EntryNo=b.Bill_Id

union all

select distinct a.AccountNo as AccountNo,convert(varchar(50),a.chkDepositeDate,103) as TransactionDate ,   'GST Payment'  as 'Description' ,(Total) as Amount,
Is_Cheque_Cash as TransactionType,Is_Cheque_Cash AS paymentmode, convert(nvarchar(50),ChequeNo_RefrenceID) as ChequeNo,null as Date,a.Created_On  as 'Created_On',0.00 as 'totalamountpp',
datepart(year,convert(date,a.chkDepositeDate,103)) as ranjeet,datepart(month,convert(date,a.chkDepositeDate,103)) as ranjeet1 ,datepart(day,convert(date,a.chkDepositeDate,103)) as ranjeet2 
from TblGSTPaymentEntry a, tblsalesentry b where (convert(date, a.chkDepositeDate, 103) between convert(date, '{7}', 103) and convert(date, '{8}', 103))
and AccountNo in (select AccountNo from tbl_AccountBankAccount where AccountHolderName={5})
and Bank_Name in (select BankName from  tbl_accountBankList where ID={3}) and a.id=b.GST_ID and a.Acadamic_Year=b.Acadamic_Year
and a.id=b.GST_ID and a.Acadamic_Year=b.Acadamic_Year

union all
select b.AccountNo as AccountNo,convert(varchar(50),a.chkDepositeDate,103) as TransactionDate ,   a.Address   as 'Description' ,LoanAmount as Amount,
Is_Cheque_Cash as TransactionType,Is_Cheque_Cash  as paymentmode, convert(nvarchar(50),ChequeNo_Transaction) as ChequeNo,null as Date,a.Created_On  as 'Created_On',0.00 as 'totalamountpp',
datepart(year,convert(date,a.chkDepositeDate,103)) as ranjeet,datepart(month,convert(date,a.chkDepositeDate,103)) as ranjeet1 ,datepart(day,convert(date,a.chkDepositeDate,103)) as ranjeet2 
from tblLoanAccountMaster a,tbl_AccountBankAccount b where  (convert(date, a.chkDepositeDate, 103) between convert(date, '{7}', 103) and convert(date, '{8}', 103))
and a.AccountNo in (select AccountNo from tbl_AccountBankAccount where ID={5})
and a.BankId='{3}' and a.AccountNo=b.AccountNo  and a.BankId=b.BankId
and a.Branch=b.Branch

union all
select b.AccountNo,convert(varchar(50),a.chkDepositeDate,103)  as TransactionDate ,   a.Address   as 'Discriptions' ,LoanAmount as Amount,
isnull(null,'1') as TransactionType,(Case when Is_Cheque_Cash=5 then 4 else 5 end) AS paymentmode, convert(nvarchar(50),ChequeNo_Transaction) as ChequeNo,null as Date,a.Created_On  as 'Created_On',null as totalamountpp,
datepart(year,convert(date,a.chkDepositeDate,103)) as ranjeet,datepart(month,convert(date,a.chkDepositeDate,103)) as ranjeet1 ,datepart(day,convert(date,a.chkDepositeDate,103)) as ranjeet2 
from tblLoanAccountIncomeMaster a,tbl_AccountBankAccount b where  (convert(date, a.chkDepositeDate, 103) between convert(date, '{7}', 103) and convert(date, '{8}', 103))
and a.AccountNo in (select AccountNo from tbl_AccountBankAccount where ID={5})
and a.BankId='{3}' and a.AccountNo=b.AccountNo  and a.BankId=b.BankId
and a.Branch=b.Branch

order by ranjeet,ranjeet1,ranjeet2,Created_On 

", Convert.ToInt32(HttpContext.Current.Session["Year"]), startdate, enddate, BankId, BranchId, AccountId, TotalPreviousBalacne2, Start_Date, end_date);
            #endregion



            dt = operation.GetTable4Command(qry);
            if (dt.Rows.Count > 0)
            {
                Decimal sum = Convert.ToDecimal(TotalPreviousBalacne2);
                (dt.Rows[0]["totalamountpp"]) = Convert.ToDecimal(TotalPreviousBalacne2);
            }



        }

        else
        {
            #region old
            //            qry = string.Format(@"
            //      SELECT  distinct  AccountNo, CONVERT(VARCHAR(50), TransactionDate, 103) AS 'TransactionDate', ISNULL(c.PettyCashType,'-') as Description, Amount, 
            //a.TransactionType, a.TransactionMode, convert(nvarchar(50),ChequeNo) ChequeNo, ChequeDate Date, a.createdon as 'Created_On',null as totalamountpp,a.chkDepositeDate,
            //datepart(year,convert(datetime, a.chkDepositeDate, 103)) as ranjeet,datepart(month,convert(datetime, a.chkDepositeDate, 103)) as ranjeet1 ,datepart(day,convert(datetime, a.chkDepositeDate, 103)) as ranjeet2  
            //FROM tbl_AccountTransaction a,tbl_AccountBankAccount b,tbl_PettyCashEntry c
            //where   DATEDIFF(d,convert(varchar (50),a.TransactionDate,101),'{1}')<=0 and DATEDIFF(d,convert(varchar (50),a.TransactionDate,101),'{2}')>=0  AND b.BankId ={3}
            // AND BranchId = {4}  AND a.AccountId =b.id  AND AccountId = {5} and a.BankId=b.BankId and a.BranchId=b.Branch and a.chkDepositeDate is not  null  and a.SectionName=convert(varchar,c.ID) 
            //union all 
            //  select AccountNo,Expenditure_Date,Discriptions COLLATE DATABASE_DEFAULT as  Discriptions,Amount, case when Payement_Type=1 then 1 
            //when Payement_Type=2 then 1 when Payement_Type=3 then 1 when Payement_Type=4 then 1 end Payement_Type,null as TransactionMode, 
            //convert(nvarchar(50),Cheque_No) ChequeNo,cheque_date,Created_on as Created_On,null as totalamountpp,chkDepositeDate,
            // datepart(year,convert(datetime, Expenditure_Date, 103)) as ranjeet,datepart(month,convert(datetime, Expenditure_Date, 103)) as ranjeet1 ,
            //datepart(day,convert(datetime, Expenditure_Date, 103)) as ranjeet2  from DonationPaymet_Entry where AccountNo in (select AccountNo from tbl_AccountBankAccount where ID={5})
            //and  DATEDIFF(d,convert(varchar,Created_on,101),'{1}')<=0 and DATEDIFF(d,convert(varchar,Created_on,101),'{2}')>=0 and chkDepositeDate is null 
            //union all
            //select  AccountNo as  AccountNo,DateOfOpening COLLATE DATABASE_DEFAULT as 'TransactionDate',
            //isnull(null,'OPENING BALANCE') as [Description],MainBalance as  Amount, TransactionType as TransactionType, isnull(null,'-1') as TransactionMode,
            //isnull(null,'-') as ChequeNo, null as date,Created_On as Created_On,null as totalamountpp,chkDepositeDate,datepart(year,DateOfOpening) as ranjeet,datepart(month,DateOfOpening) as ranjeet1 ,datepart(day,DateOfOpening) as ranjeet2 
            //from tbl_AccountBankAccount  where Id={5} and chkDepositeDate is not null
            //union all 
            //select distinct c.AccountNo as AccountNo,Expenditure_Date AS 'TransactionDate',d.PettyCashType as Discriptions, a.Amount,isnull(null,'2') as TransactionType
            //,isnull(null,'2') as TransactionMode , convert(nvarchar(50),Cheque_No)  COLLATE DATABASE_DEFAULT  as 'ChequeNo' ,cheque_date date, a.CreatedOn as 'Created_On',null as totalamountpp,
            //a.chkDepositeDate,datepart(year,convert(datetime, cast(a.chkDepositeDate as varchar),103)) as ranjeet,datepart(month,convert(datetime, cast(a.chkDepositeDate as varchar),103)) as ranjeet1 ,datepart(day,convert(datetime, cast(a.chkDepositeDate as varchar),103)) as ranjeet2 
            //from tblExpenditure_Entry a, tblExpenditureMaster b ,tbl_AccountBankAccount c,tbl_PettyCashEntry d   where account is not null  and account='{5}'
            //and  DATEDIFF(d,convert(varchar,a.CreatedOn,101),'{1}')<=0 and DATEDIFF(d,convert(varchar,a.CreatedOn,101),'{2}')>=0 and  
            //  b.Expenditure_Code=a.Expenditure_type and a.chkDepositeDate is not  null and a.account=c.Id and a.AccountHolderName=d.Id
            //  union all
            //select   b.AccountNo,Intrest_Date COLLATE DATABASE_DEFAULT  as TransactionDate ,   Discriptions   as 'Discriptions' ,Amount,
            //isnull(null,'1') as TransactionType,isnull(null,'-1')  as TransactionMode, isnull(null,'-') as ChequeNo,null as Date,a.Created_On  as 'Created_On',null as totalamountpp,a.chkDepositeDate,
            //datepart(year,convert(datetime, a.chkDepositeDate, 103)) as ranjeet,datepart(month,convert(datetime, a.chkDepositeDate, 103)) as ranjeet1 ,datepart(day,convert(datetime, a.chkDepositeDate, 103)) as ranjeet2 
            //from tblBankIntrestEntry a,tbl_AccountBankAccount b  where    DATEDIFF(d,convert(varchar,a.Created_On,101),'{1}')<=0 and DATEDIFF(d,convert(varchar,a.Created_On,101),'{2}')>=0   
            //and a.AccountNo='{5}' and  a.chkDepositeDate is not null and BankName='{3}'  and a.Branch='{4}'  and a.AccountNo=b.Id 
            //union all 
            //select   b.AccountNo as AccountNo,Date as TransactionDate ,   Description   as 'Discriptions' ,ReceivedAmount as Amount,
            //isnull(null,'2') as TransactionType,case when PaymentMode='Cash' then 1 
            // when PaymentMode='Cheque' then 2 end PaymentMode, ChequeNo as ChequeNo,null as Date,a.Created_On  as 'Created_On',null as totalamountpp,a.chkDepositeDate,
            //datepart(year,convert(datetime, a.chkDepositeDate, 103)) as ranjeet,datepart(month,convert(datetime, a.chkDepositeDate, 103)) as ranjeet1 ,datepart(day,convert(datetime, a.chkDepositeDate, 103)) as ranjeet2
            //from tblLoanaaccountentry a, tbl_AccountBankAccount b where  DATEDIFF(d,convert(datetime,Date,103),'{1}')<=0 and DATEDIFF(d,convert(datetime,Date,103),'{2}')>=0 
            //and AccountNumber='{5}' and  a.chkDepositeDate is not null 
            //and BankName='{3}'  and a.Branch='{4}'  and a.AccountNumber=b.Id
            //union all 
            //select   b.AccountNo as AccountNo,Date as TransactionDate ,   Description   as 'Discriptions' ,ReceivedAmount as Amount,
            //isnull(null,'1') as TransactionType,case when PaymentMode='Cash' then 1 
            // when PaymentMode='Cheque' then 2 end PaymentMode, ChequeNo as ChequeNo,null as Date,a.Created_On  as 'Created_On',null as totalamountpp,a.chkDepositeDate,
            //datepart(year,convert(datetime, a.chkDepositeDate, 103)) as ranjeet,datepart(month,convert(datetime, a.chkDepositeDate, 103)) as ranjeet1 ,datepart(day,convert(datetime, a.chkDepositeDate, 103)) as ranjeet2
            //from tblLoanAccountIncomeentry a, tbl_AccountBankAccount b where  DATEDIFF(d,convert(datetime,Date,103),'{1}')<=0 and DATEDIFF(d,convert(datetime,Date,103),'{2}')>=0 
            //and AccountNumber='{5}' and  a.chkDepositeDate is not null 
            //and BankName='{3}'  and a.Branch='{4}'  and a.AccountNumber=b.Id
            //union all
            //select  AccountNo as AccountNo,convert(varchar(50),Cheque_Date,103) as TransactionDate ,   b.Particulars   as 'Discriptions' ,Cheque_Amount as Amount,
            //isnull(null,'2') as TransactionType,ISNULL(null,'2') AS paymentmode, convert(nvarchar(50),ChequeNo) as ChequeNo,null as Date,a.Created_On  as 'Created_On',null as totalamountpp,chkDepositeDate,
            //datepart(year,convert(datetime, chkDepositeDate, 103)) as ranjeet,datepart(month,convert(datetime, chkDepositeDate, 103)) as ranjeet1 ,datepart(day,convert(datetime, chkDepositeDate, 103)) as ranjeet2 
            //from tblPaymentEntry a, tblBillEntry b where  DATEDIFF(d,convert(varchar,Cheque_Date,101),'{1}')<=0 and DATEDIFF(d,convert(varchar,Cheque_Date,101),'{2}')>=0
            //and AccountNo in (select AccountNo from tbl_AccountBankAccount where ID={5}) and chkDepositeDate is  not null 
            //and Bank_Name in (select BankName from  tbl_accountBankList where ID={3}) and a.Bill_EntryNo=b.Bill_Id
            //union all
            //select  AccountNo as AccountNo,convert(varchar(50),Cheque_Date,103) as TransactionDate ,   b.Particulars   as 'Discriptions' ,Cheque_Amount as Amount,
            //isnull(null,'1') as TransactionType,ISNULL(null,'2') AS paymentmode, convert(nvarchar(50),ChequeNo) as ChequeNo,null as Date,a.Created_On  as 'Created_On',null as totalamountpp,chkDepositeDate,
            //datepart(year,convert(datetime, chkDepositeDate, 103)) as ranjeet,datepart(month,convert(datetime, chkDepositeDate, 103)) as ranjeet1 ,datepart(day,convert(datetime, chkDepositeDate, 103)) as ranjeet2 
            //from tblSalePaymentEntry a, tblsalesentry b where  DATEDIFF(d,convert(varchar,Cheque_Date,101),'{1}')<=0 and DATEDIFF(d,convert(varchar,Cheque_Date,101),'{2}')>=0
            //and AccountNo in (select AccountNo from tbl_AccountBankAccount where ID={5}) and chkDepositeDate is not  null 
            //and Bank_Name in (select BankName from  tbl_accountBankList where ID={3}) and a.Bill_EntryNo=b.Bill_Id
            //order by ranjeet,ranjeet1,ranjeet2,Created_On asc
            //", Convert.ToInt32(HttpContext.Current.Session["Year"]), startdate, enddate, BankId, BranchId, AccountId);
            //            dt = operation.GetTable4Command(qry);
            #endregion

            #region New
            qry = string.Format(@"
      SELECT  distinct  AccountNo, CONVERT(VARCHAR(50), a.chkDepositeDate, 103) AS 'TransactionDate', --c.PettyCashType 
Description as Description, Amount, 
a.TransactionType, a.TransactionMode,   convert(nvarchar(50),ChequeNo) ChequeNo, ChequeDate Date, a.createdon as 'Created_on',0.00 as 'totalamountpp',
datepart(year,convert(date,a.chkDepositeDate,103)) as ranjeet,datepart(month,convert(date,a.chkDepositeDate,103)) as ranjeet1 ,datepart(day,convert(date,a.chkDepositeDate,103)) as ranjeet2 
FROM tbl_AccountTransaction a,tbl_AccountBankAccount b,tbl_PettyCashEntry c
where (convert(date, a.chkDepositeDate, 103) between convert(date, '{6}', 103) and convert(date, '{7}', 103)) AND b.BankId ='{3}'
 AND b.IFSCCode = '{4}'  AND a.AccountId =b.AccountHolderName  AND AccountId = {5} and a.BankId=b.BankId and a.BranchId=b.Branch  and a.SectionName=convert(varchar,c.ID)
 union all 
  select AccountNo,chkDepositeDate as 'TransactionDate',Discriptions COLLATE DATABASE_DEFAULT as  Description,Amount, case when Payement_Type=1 then 1 
when Payement_Type=2 then 1 when Payement_Type=3 then 1 when Payement_Type=4 then 1 end Payement_Type,null as TransactionMode, 
 convert(nvarchar(50),Cheque_No) ChequeNo,cheque_date,Created_on as 'Created_on',0.00 as 'totalamountpp',
 datepart(year,convert(date,chkDepositeDate,103)) as ranjeet,datepart(month,convert(date,chkDepositeDate,103)) as ranjeet1 ,
datepart(day,convert(date,chkDepositeDate,103)) as ranjeet2  from DonationPaymet_Entry where AccountNo in (select AccountNo from tbl_AccountBankAccount where AccountHolderName={5})
and  (convert(date, chkDepositeDate, 103) between convert(date, '{6}', 103) and convert(date, '{7}', 103))
union all 
select   AccountNo as  AccountNo,chkDepositeDate COLLATE DATABASE_DEFAULT as 'TransactionDate',
isnull(null,'OPENING BALANCE') as [Description],MainBalance as  Amount, TransactionType as TransactionType, isnull(null,'-1') as TransactionMode,
isnull(null,'') as ChequeNo, null as date,Created_On as 'Created_On',0.00 as 'totalamountpp',datepart(year,convert(date,chkDepositeDate,103)) as ranjeet,datepart(month,convert(date,chkDepositeDate,103)) as ranjeet1 ,
datepart(day,convert(date,chkDepositeDate,103)) as ranjeet2   from tbl_AccountBankAccount  where AccountHolderName={5}
union all 
select distinct AccountNo as AccountNo,a.chkDepositeDate AS 'TransactionDate',--b.Expenditure_Name
a.Discriptions as Description, a.Amount,(case when Payement_Type=31 then '5' else isnull(null,'2') end) as TransactionType
,(case when Payement_Type=31 then '5' else isnull(null,'2') end) as  TransactionMode ,  convert(nvarchar(50),Cheque_No) COLLATE DATABASE_DEFAULT AS 'ChequeNo' ,cheque_date date, a.CreatedOn as 'Created_On',0.00 as 'totalamountpp',
datepart(year,convert(date,a.chkDepositeDate,103)) as ranjeet,datepart(month,convert(date,a.chkDepositeDate,103)) as ranjeet1 ,
datepart(day,convert(date,a.chkDepositeDate,103)) as ranjeet2 
from tblExpenditure_Entry a, tblExpenditureMaster b ,tbl_AccountBankAccount c  where account is not null  and AccountHolder='{5}' 
and  (convert(date, a.chkDepositeDate, 103) between convert(date, '{6}', 103) and convert(date, '{7}', 103)) and  
  b.Expenditure_Code=a.Expenditure_type and a.account=c.AccountNo 
  union all
select   b.AccountNo,a.chkDepositeDate COLLATE DATABASE_DEFAULT  as TransactionDate ,   Discriptions   as 'Description' ,Amount,
isnull(null,'1') as TransactionType,isnull(null,'-1')  as TransactionMode, isnull(null,'-') as ChequeNo,null as Date,a.Created_On  as 'Created_On',0.00 as 'totalamountpp',
datepart(year,convert(date,a.chkDepositeDate,103)) as ranjeet,datepart(month,convert(date,a.chkDepositeDate,103)) as ranjeet1 ,
datepart(day,convert(date,a.chkDepositeDate,103)) as ranjeet2 
from tblBankIntrestEntry a,tbl_AccountBankAccount b where  
(convert(date, a.chkDepositeDate, 103) between convert(date, '{6}', 103) and convert(date, '{7}', 103))
and a.AccountNo='{5}' and a.BankName='{3}' and b.IFSCCode='{4}' and a.AccountNo=b.AccountHolderName

union all 
select  b.AccountNo as AccountNo,a.chkDepositeDate as TransactionDate ,   Description   as 'Description' ,ReceivedAmount as Amount,
isnull(null,'1') as TransactionType,(Case when PaymentMode=5 then 4 else 5 end) AS paymentmode, ChequeNo as ChequeNo,null as Date,a.Created_On  as 'Created_On',0.00 as 'totalamountpp',
datepart(year,convert(date,a.chkDepositeDate,103)) as ranjeet,datepart(month,convert(date,a.chkDepositeDate,103)) as ranjeet1 ,
datepart(day,convert(date,a.chkDepositeDate,103)) as ranjeet2 
from tblLoanaaccountentry a, tbl_AccountBankAccount b where (convert(date, a.chkDepositeDate, 103) between convert(date, '{6}', 103) and convert(date, '{7}', 103))
and AccountNumber in (select AccountNo from tbl_AccountBankAccount where ID='{5}') and a.BankName='{3}' and b.IFSCCode='{4}'  and a.AccountNumber=b.AccountNo  and b.AccountHolderName=c.AccountHolderName and a.BankName=b.BankId and a.Branch=b.Branch 
union all 
select  b.AccountNo as AccountNo,a.chkDepositeDate as TransactionDate ,   Description   as 'Description' ,ReceivedAmount as Amount,
PaymentMode as TransactionType,PaymentMode as TransactionMode, ChequeNo as ChequeNo,null as Date,a.Created_On  as 'Created_On',0.00 as 'totalamountpp',
datepart(year,convert(date,a.chkDepositeDate,103)) as ranjeet,datepart(month,convert(date,a.chkDepositeDate,103)) as ranjeet1 ,
datepart(day,convert(date,a.chkDepositeDate,103)) as ranjeet2 
from tblLoanAccountIncomeentry a, tbl_AccountBankAccount b where (convert(date, a.chkDepositeDate, 103) between convert(date, '{6}', 103) and convert(date, '{7}', 103))
and AccountNumber in (select AccountNo from tbl_AccountBankAccount where ID='{5}') and a.BankName='{3}' and b.IFSCCode='{4}'  and a.AccountNumber=b.AccountNo  and b.AccountHolderName=c.AccountHolderName and a.BankName=b.BankId and a.Branch=b.Branch 
union all
select  AccountNo as AccountNo,convert(varchar(50),a.chkDepositeDate,103) as TransactionDate ,   b.Particulars   as 'Description' ,(case when Is_Cheque_Cash=5 then Ecs_Amount else Cheque_Amount end) as Amount,
Is_Cheque_Cash as TransactionType,Is_Cheque_Cash AS TransactionMode, convert(nvarchar(50),ChequeNo) as ChequeNo,null as Date,a.Created_On  as 'Created_On',0.00 as 'totalamountpp',
datepart(year,convert(date,a.chkDepositeDate,103)) as ranjeet,datepart(month,convert(date,a.chkDepositeDate,103)) as ranjeet1 
,datepart(day,convert(date,a.chkDepositeDate,103)) as ranjeet2 
from tblPaymentEntry a, tblBillEntry b where 
(convert(date, a.chkDepositeDate, 103) between convert(date, '{6}', 103) and convert(date, '{7}', 103))
and AccountNo in (select AccountNo from tbl_AccountBankAccount where AccountHolderName={5})
and Bank_Name in (select BankName from  tbl_accountBankList where ID={3}) and a.Bill_EntryNo=b.Bill_Id
union all
select  AccountNo as AccountNo,convert(varchar(50),a.chkDepositeDate,103) as TransactionDate ,   b.Particulars   as 'Description' ,(isnull(Cheque_Amount,0)+isnull(Cash_Amount,0)+isnull(Ecs_Amount,0)+isnull(UPI_Amount,0)) as Amount,
isnull(null,'1') as TransactionType,ISNULL(null,'2') AS paymentmode, (case when Is_Cheque_Cash=7 then Refrence_No else Convert(varchar(max),ChequeNo) end) as ChequeNo,null as Date,a.Created_On  as 'Created_On',0.00 as 'totalamountpp',
 datepart(year,convert(date,a.chkDepositeDate,103)) as ranjeet,
datepart(month,convert(date,a.chkDepositeDate,103)) as ranjeet1 ,
  datepart(day,convert(date,a.chkDepositeDate,103)) as ranjeet2 
from tblSalePaymentEntry a, tblsalesentry b where  (convert(date, a.chkDepositeDate, 103) between convert(date, '{6}', 103) and convert(date, '{7}', 103))
and AccountNo in (select AccountNo from tbl_AccountBankAccount where AccountHolderName={5})
and Bank_Name in (select BankName from  tbl_accountBankList where ID={3}) and a.Bill_EntryNo=b.Bill_Id

union all
select distinct a.AccountNo as AccountNo,convert(varchar(50),a.chkDepositeDate,103) as TransactionDate ,'GST Payment' as 'Description' ,(Total) as Amount,
Is_Cheque_Cash as TransactionType,Is_Cheque_Cash AS paymentmode, convert(nvarchar(50),ChequeNo_RefrenceID) as ChequeNo,null as Date,a.Created_On  as 'Created_On',0.00 as 'totalamountpp',
 datepart(year,convert(date,a.chkDepositeDate,103)) as ranjeet,
datepart(month,convert(date,a.chkDepositeDate,103)) as ranjeet1 ,
  datepart(day,convert(date,a.chkDepositeDate,103)) as ranjeet2 
from TblGSTPaymentEntry a, tblsalesentry b where (convert(date, a.chkDepositeDate, 103) between convert(date, '{6}', 103) and convert(date, '{7}', 103))
and AccountNo in (select AccountNo from tbl_AccountBankAccount where AccountHolderName={5})
and Bank_Name in (select BankName from  tbl_accountBankList where ID={3})
and a.id=b.GST_ID and a.Acadamic_Year=b.Acadamic_Year


union all
select b.AccountNo as AccountNo,convert(varchar(50),a.chkDepositeDate,103) as TransactionDate ,   a.Address   as 'Description' ,LoanAmount as Amount,
Is_Cheque_Cash as TransactionType,Is_Cheque_Cash  as paymentmode, convert(nvarchar(50),ChequeNo_Transaction) as ChequeNo,null as Date,a.Created_On  as 'Created_On',0.00 as 'totalamountpp',
datepart(year,convert(date,a.chkDepositeDate,103)) as ranjeet,datepart(month,convert(date,a.chkDepositeDate,103)) as ranjeet1 ,datepart(day,convert(date,a.chkDepositeDate,103)) as ranjeet2 
from tblLoanAccountMaster a,tbl_AccountBankAccount b where  (convert(date, a.chkDepositeDate, 103) between convert(date, '{6}', 103) and convert(date, '{7}', 103))
and a.AccountNo in (select AccountNo from tbl_AccountBankAccount where ID={5})
and a.BankId='{3}' and a.AccountNo=b.AccountNo  and a.BankId=b.BankId
and a.Branch=b.Branch

union all
select b.AccountNo,convert(varchar(50),a.chkDepositeDate,103)  as TransactionDate ,   a.Address   as 'Discriptions' ,LoanAmount as Amount,
isnull(null,'1') as TransactionType,(Case when Is_Cheque_Cash=5 then 4 else 5 end) AS paymentmode, convert(nvarchar(50),ChequeNo_Transaction) as ChequeNo,null as Date,a.Created_On  as 'Created_On',null as totalamountpp,
datepart(year,convert(date,a.chkDepositeDate,103)) as ranjeet,datepart(month,convert(date,a.chkDepositeDate,103)) as ranjeet1 ,datepart(day,convert(date,a.chkDepositeDate,103)) as ranjeet2 
from tblLoanAccountIncomeMaster a,tbl_AccountBankAccount b where  (convert(date, a.chkDepositeDate, 103) between convert(date, '{6}', 103) and convert(date, '{7}', 103))
and a.AccountNo in (select AccountNo from tbl_AccountBankAccount where ID={5})
and a.BankId='{3}' and a.AccountNo=b.AccountNo  and a.BankId=b.BankId
and a.Branch=b.Branch


order by ranjeet,ranjeet1,ranjeet2,Created_On
", Convert.ToInt32(HttpContext.Current.Session["Year"]), startdate, enddate, BankId, BranchId, AccountId, Start_Date, end_date);
            dt = operation.GetTable4Command(qry);
            #endregion

        }
        strResult = operation.ConvertDataTableTojSonString(dt);
        // bs.TermFee=Convert.ToString("Amount");
        //  bussiness.TermFee = Convert.ToDecimal(row["Term_Fee_I"]);
        data1 = dt.DefaultView.ToTable(true, "TransactionDate", "Description", "AccountNo", "ChequeNo", "TransactionMode", "TransactionType", "Amount");
        HttpContext.Current.Session["dt"] = data1;

        return strResult;

    }


    [WebMethod]
    public static string GetAccountsDetailsold(string startdate, string enddate, string BankId, string BranchId, string AccountId)
    {
        string strResult = string.Empty;
   
        string openingbalance1 = string.Empty;  
        string qry = string.Empty;

        string PreviMainBalance = string.Empty;
        DataTable dt = new DataTable();
        DataTable data1 = new DataTable();
        OperationClass operation = new OperationClass();
        string condition = "", orderClause = "";
        DateTime datestart = new DateTime();
        DateTime dateend = new DateTime();
        DateTime staretdate12 = new DateTime();
        string date2 = startdate + "-" + enddate;
        HttpContext.Current.Session["date"] = date2;
  
        Decimal TotalPreviousBalacne2 = 0;
        if (startdate != "" && enddate == "")
        {

            datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            startdate = datestart.ToString("MM/dd/yyyy");

            condition = condition + " and  DATEDIFF(d,convert(varchar,a.createdon,101),'" + startdate + "')=0";

            orderClause = " order by a.created_on asc";
        }
        if (startdate != "" && enddate != "")
        {

            datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            startdate = datestart.ToString("MM/dd/yyyy");

            dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            enddate = dateend.ToString("MM/dd/yyyy");
            //condition = condition + " and  DATEDIFF(d,convert(varchar,a.CreatedOn,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.CreatedOn,101),'" + enddate + "')>=0";
        }

        string Startdate1 = operation.ExecuteScalar4Command(string.Format(@"select DateOfOpening from tbl_AccountBankAccount where AccountHolderName={0}", AccountId));
         staretdate12 = DateTime.ParseExact(Startdate1, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
        // string ss = staretdate12.ToString("MM/dd/yyyy");
        if (staretdate12.Date < datestart.Date)
        {
            string previousStartdate = operation.ExecuteScalar4Command(string.Format(@"select DateOfOpening from tbl_AccountBankAccount where AccountHolderName={0}", AccountId));
            //datestart = DateTime.ParseExact(previousStartdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            //previousStartdate = datestart.ToString("MM/dd/yyyy");
            string previousEndDate1 = "";
            DateTime time = new DateTime();
            previousEndDate1 = operation.ExecuteScalar4Command(string.Format(@"select DATEADD(DD,-1, '{0}') from tbl_AccountTransaction where AccountId={2} ", startdate, enddate, AccountId, BankId, BranchId));
            previousEndDate1 = operation.ExecuteScalar4Command(string.Format(@"select  DATEADD(DD,-1, '{0}')  from tblExpenditure_Entry where Account in(select AccountNo from tbl_AccountBankAccount where AccountHolderName={2} )", startdate, enddate, AccountId, BankId, BranchId));

            if (previousEndDate1 != "")
            {
                time = DateTime.Parse(Convert.ToString(previousEndDate1));
            }
            var previousEndDate = Convert.ToString(time.ToString("MM/dd/yyyy"));
            string mainbalance = "";
            string creditbalance = "";
            string creditbalance1 = "";
            string creditbalance2 = "";
            string debitbalance = "";
            string expencebalance = "";

            //Main Balance Amount
            mainbalance = operation.ExecuteScalar4Command(string.Format(@"select MainBalance  from tbl_AccountBankAccount  where AccountHolderName={2} and BankId={0} and IFSCCode='{1}'", BankId, BranchId, AccountId));

            //Total Income Amount of tbl_AccountTransaction
            creditbalance = operation.ExecuteScalar4Command(string.Format(@" select ISNULL(sum(convert(float,Amount)),0) from tbl_AccountTransaction where  TransactionType=1 and AccountId={4} and   
     DATEDIFF(d,convert(varchar,TransactionDate,101),'{0}')<=0 and DATEDIFF(d,convert(varchar,TransactionDate,101),'{1}')>=0", previousStartdate, previousEndDate, BankId, BranchId, AccountId));

            //Total Income Amount of Donation
            creditbalance1 = operation.ExecuteScalar4Command(string.Format(@" select ISNULL(sum(convert(float,Amount)),0) from DonationPaymet_Entry where  AccountNo in (select AccountNo from tbl_AccountBankAccount where ID={4}) and   
     DATEDIFF(d,convert(varchar,Expenditure_Date,101),'{0}')<=0 and DATEDIFF(d,convert(varchar,Expenditure_Date,101),'{1}')>=0", previousStartdate, previousEndDate, BankId, BranchId, AccountId));

            //Total Deposite Amount of tblBankIntrestEntry
            creditbalance2 = operation.ExecuteScalar4Command(string.Format(@" select ISNULL(sum(convert(float,Amount)),0) from tblBankIntrestEntry where  AccountNo={4} and   
      DATEDIFF(d,convert(datetime,Intrest_Date,103),'{0}')<=0 and DATEDIFF(d,convert(datetime,Intrest_Date,103),'{1}')>=0 ", previousStartdate, previousEndDate, BankId, BranchId, AccountId));

            //Total Expense Amount of tbl_AccountTransaction
            debitbalance = operation.ExecuteScalar4Command(string.Format(@" select ISNULL(sum(convert(float,Amount)),0) from tbl_AccountTransaction where  TransactionType!=1 and AccountId={4} and  
     DATEDIFF(d,convert(varchar,TransactionDate,101),'{0}')<=0 and DATEDIFF(d,convert(varchar,TransactionDate,101),'{1}')>=0", previousStartdate, previousEndDate, BankId, BranchId, AccountId));

            //Total Expense Amount of tbl_AccountTransaction
            expencebalance = operation.ExecuteScalar4Command(string.Format(@" select ISNULL(sum(convert(float,Amount)),0) from  tblExpenditure_Entry where AccountHolderName='{4}' and
     DATEDIFF(d,convert(datetime,Expenditure_Date,103),'{0}')<=0 and DATEDIFF(d,convert(datetime,Expenditure_Date,103),'{1}')>=0  ", previousStartdate, previousEndDate, BankId, BranchId, AccountId));
            //------------------------------------------------------------

            //Total Expense Amount of tbl_AccountTransaction -
           string  LoanExpense = operation.ExecuteScalar4Command(string.Format(@" select ISNULL(sum(convert(float,ReceivedAmount)),0) from  tblLoanaaccountentry where  AccountNumber='{4}'and
     DATEDIFF(d,convert(datetime,Date,103),'{0}')<=0 and DATEDIFF(d,convert(datetime,Date,103),'{1}')>=0  ", previousStartdate, previousEndDate, BankId, BranchId, AccountId));

            //Total Expense Amount of tbl_AccountTransaction +
           string LoanIncome = operation.ExecuteScalar4Command(string.Format(@" select ISNULL(sum(convert(float,ReceivedAmount)),0) from  tblLoanAccountIncomeentry where AccountNumber='{4}' and
     DATEDIFF(d,convert(datetime,Date,103),'{0}')<=0 and DATEDIFF(d,convert(datetime,Date,103),'{1}')>=0  ", previousStartdate, previousEndDate, BankId, BranchId, AccountId));

            //Total Expense Amount of tbl_AccountTransaction -
           string BillEntry = operation.ExecuteScalar4Command(string.Format(@" select ISNULL(sum(convert(float,Cheque_Amount)),0) from  tblPaymentEntry where AccountNo in (select AccountNo from tbl_accountbankaccount where ID={4} ) and
  DATEDIFF(d,convert(varchar,Cheque_Date,101),'{0}')<=0 and DATEDIFF(d,convert(varchar,Cheque_Date,101),'{1}')>=0 ", previousStartdate, previousEndDate, BankId, BranchId, AccountId));

            //Total Expense Amount of tbl_AccountTransaction +
           string  SaleEntry = operation.ExecuteScalar4Command(string.Format(@" select ISNULL(sum(convert(float,Cheque_Amount)),0) from  tblSalePaymentEntry where AccountNo in (select AccountNo from tbl_accountbankaccount where ID={4} ) and
  DATEDIFF(d,convert(varchar,Cheque_Date,101),'{0}')<=0 and DATEDIFF(d,convert(varchar,Cheque_Date,101),'{1}')>=0 ", previousStartdate, previousEndDate, BankId, BranchId, AccountId));


           Decimal TotalPreviousBalacne = Convert.ToDecimal(mainbalance) + Convert.ToDecimal(creditbalance) + Convert.ToDecimal(creditbalance1) + Convert.ToDecimal(LoanIncome) + Convert.ToDecimal(SaleEntry);
            Decimal TotalPreviousBalacne1 = Convert.ToDecimal(debitbalance) + Convert.ToDecimal(expencebalance) + Convert.ToDecimal(LoanExpense) + Convert.ToDecimal(BillEntry);
            TotalPreviousBalacne2 = Convert.ToDecimal(TotalPreviousBalacne) - Convert.ToDecimal(TotalPreviousBalacne1);



            qry = string.Format(@"
      SELECT  distinct  AccountNo, CONVERT(VARCHAR(50), TransactionDate, 103) AS 'TransactionDate',  c.PettyCashType as Description, Amount, 
a.TransactionType, a.TransactionMode,   convert(nvarchar(50),ChequeNo) ChequeNo, ChequeDate Date, a.createdon as 'Created_On',null as totalamountpp,
datepart(year,TransactionDate) as ranjeet,datepart(month,TransactionDate) as ranjeet1 ,datepart(day,TransactionDate) as ranjeet2
FROM tbl_AccountTransaction a,tbl_AccountBankAccount b,tbl_PettyCashEntry c
where DATEDIFF(d,convert(varchar (50),a.TransactionDate,101),'{1}')<=0 and DATEDIFF(d,convert(varchar (50),a.TransactionDate,101),'{2}')>=0  AND b.BankId ={3}
 AND b.IFSCCode = '{4}'  AND a.AccountId =b.AccountHolderName  AND AccountId = {5} and a.BankId=b.BankId and a.BranchId=b.Branch and a.SectionName=convert(varchar,c.ID) 
 union all 
  select AccountNo,Expenditure_Date,Discriptions COLLATE DATABASE_DEFAULT as  Discriptions,Amount, case when Payement_Type=1 then 1 
 when Payement_Type=2 then 1 when Payement_Type=3 then 1 when Payement_Type=4 then 1 end Payement_Type,null as TransactionMode, convert(nvarchar(50),Cheque_No) ChequeNo,cheque_date,Created_on as 'Created_On',null as totalamountpp,
 datepart(year,convert(datetime, Expenditure_Date, 103)) as ranjeet,datepart(month,convert(datetime, Expenditure_Date, 103)) as ranjeet1 ,
datepart(day,convert(datetime, Expenditure_Date, 103)) as ranjeet2  from DonationPaymet_Entry where AccountNo in (select AccountNo from tbl_AccountBankAccount where AccountHolderName={5})
and DATEDIFF(d,convert(datetime,Expenditure_Date,103),'{1}')<=0 and DATEDIFF(d,convert(datetime,Expenditure_Date,103),'{2}')>=0 
union all 
select distinct AccountNo as AccountNo,Expenditure_Date AS 'TransactionDate',b.Expenditure_Name as Discriptions, a.Amount,isnull(null,'2') as TransactionType
,isnull(null,'2') as TransactionMode ,  convert(nvarchar(50),Cheque_No) COLLATE DATABASE_DEFAULT AS 'ChequeNo' ,cheque_date date, a.CreatedOn as 'Created_On',null as totalamountpp,datepart(year,convert(datetime, Expenditure_Date, 103)) as ranjeet,datepart(month,convert(datetime, Expenditure_Date, 103)) as ranjeet1 ,
datepart(day,convert(datetime, Expenditure_Date, 103)) as ranjeet2 
from tblExpenditure_Entry a, tblExpenditureMaster b ,tbl_AccountBankAccount c  where AccountHolder='{5}'
  and  DATEDIFF(d,convert(datetime,a.Expenditure_Date,103),'{1}')<=0 and DATEDIFF(d,convert(datetime,a.Expenditure_Date,103),'{2}')>=0  and   
  b.Expenditure_Code=a.Expenditure_type  and a.account=c.AccountNo 
 union all
select   b.AccountNo,Intrest_Date COLLATE DATABASE_DEFAULT  as TransactionDate ,   Discriptions   as 'Discriptions' ,Amount,
isnull(null,'1') as TransactionType,isnull(null,'-1')  as TransactionMode, isnull(null,'-') as ChequeNo,null as Date,a.Created_On  as 'Created_On',null as totalamountpp,
datepart(year,convert(datetime, Intrest_Date, 103)) as ranjeet,datepart(month,convert(datetime, Intrest_Date, 103)) as ranjeet1 ,datepart(day,convert(datetime, Intrest_Date, 103)) as ranjeet2 
from tblBankIntrestEntry a,tbl_AccountBankAccount b where  DATEDIFF(d,convert(datetime,Intrest_Date,103),'{1}')<=0 and DATEDIFF(d,convert(datetime,Intrest_Date,103),'{2}')>=0 
and a.AccountNo='{5}' and  a.chkDepositeDate is  null
and a.BankName='{3}'  and b.IFSCCode='{4}' and a.AccountNo=b.AccountHolderName 
union all 
select   b.AccountNo as AccountNo,Date as TransactionDate ,   Description   as 'Discriptions' ,ReceivedAmount as Amount,
isnull(null,'2') as TransactionType,case when PaymentMode='Cash' then 1 
 when PaymentMode='Cheque' then 2 end PaymentMode, ChequeNo as ChequeNo,null as Date,a.Created_On  as 'Created_On',null as totalamountpp,
datepart(year,convert(datetime, Date, 103)) as ranjeet,datepart(month,convert(datetime, Date, 103)) as ranjeet1 ,datepart(day,convert(datetime, Date, 103)) as ranjeet2 
from tblLoanaaccountentry a, tbl_AccountBankAccount b where  DATEDIFF(d,convert(datetime,Date,103),'{1}')<=0 and DATEDIFF(d,convert(datetime,Date,103),'{2}')>=0 
and AccountNumber='{5}' and a.BankName='{3}' and b.IFSCCode='{4}'  and a.AccountNumber=b.AccountHolderName  
union all 
select   b.AccountNo as AccountNo,Date as TransactionDate ,   Description   as 'Discriptions' ,ReceivedAmount as Amount,
isnull(null,'1') as TransactionType,case when PaymentMode='Cash' then 1 
 when PaymentMode='Cheque' then 2 end PaymentMode, ChequeNo as ChequeNo,null as Date,a.Created_On  as 'Created_On',null as totalamountpp,
datepart(year,convert(datetime, Date, 103)) as ranjeet,datepart(month,convert(datetime, Date, 103)) as ranjeet1 ,datepart(day,convert(datetime, Date, 103)) as ranjeet2 
from tblLoanAccountIncomeentry a, tbl_AccountBankAccount b where  DATEDIFF(d,convert(datetime,Date,103),'{1}')<=0 and DATEDIFF(d,convert(datetime,Date,103),'{2}')>=0 
and a.AccountNumber='{5}'
and a.BankName='{3}'  and b.IFSCCode='{4}' and a.AccountNumber=b.AccountHolderName 
union all
select  AccountNo as AccountNo,convert(varchar(50),Cheque_Date,103) as TransactionDate ,   b.Particulars   as 'Discriptions' ,Cheque_Amount as Amount,
isnull(null,'2') as TransactionType,ISNULL(null,'2') AS paymentmode, convert(nvarchar(50),ChequeNo) as ChequeNo,null as Date,a.Created_On  as 'Created_On',null as totalamountpp,
datepart(year,convert(datetime, Cheque_Date, 103)) as ranjeet,datepart(month,convert(datetime, Cheque_Date, 103)) as ranjeet1 ,datepart(day,convert(datetime, Cheque_Date, 103)) as ranjeet2 
from tblPaymentEntry a, tblBillEntry b where  DATEDIFF(d,convert(varchar,Cheque_Date,101),'{1}')<=0 and DATEDIFF(d,convert(varchar,Cheque_Date,101),'{2}')>=0
and AccountNo in (select AccountNo from tbl_AccountBankAccount where AccountHolderName={5})
and Bank_Name in (select BankName from  tbl_accountBankList where ID={3}) and a.Bill_EntryNo=b.Bill_Id
union all
select  AccountNo as AccountNo,convert(varchar(50),Cheque_Date,103) as TransactionDate ,   b.Particulars   as 'Discriptions' ,(isnull(Cheque_Amount,0)+isnull(Cash_Amount,0)+isnull(Ecs_Amount,0)) as Amount,
isnull(null,'2') as TransactionType,ISNULL(null,'2') AS paymentmode, convert(nvarchar(50),ChequeNo) as ChequeNo,null as Date,a.Created_On  as 'Created_On',null as totalamountpp,
datepart(year,convert(datetime, Cheque_Date, 103)) as ranjeet,datepart(month,convert(datetime, Cheque_Date, 103)) as ranjeet1 ,datepart(day,convert(datetime, Cheque_Date, 103)) as ranjeet2 
from tblSalePaymentEntry a, tblsalesentry b where  DATEDIFF(d,convert(varchar,Cheque_Date,101),'{1}')<=0 and DATEDIFF(d,convert(varchar,Cheque_Date,101),'{2}')>=0
and AccountNo in (select AccountNo from tbl_AccountBankAccount where AccountHolderName={5})
and Bank_Name in (select BankName from  tbl_accountBankList where ID={3}) and a.Bill_EntryNo=b.Bill_Id
order by ranjeet,ranjeet1,ranjeet2,Created_On 


", Convert.ToInt32(HttpContext.Current.Session["Year"]), startdate, enddate, BankId, BranchId, AccountId, TotalPreviousBalacne2);

            dt = operation.GetTable4Command(qry);
            if (dt.Rows.Count > 0)
            {
                Decimal sum = Convert.ToDecimal(TotalPreviousBalacne2);
                dt.Rows[0]["totalamountpp"] = sum;
            }
           
        
        
        }
        else
        {

            qry = string.Format(@"
      SELECT  distinct  AccountNo, CONVERT(VARCHAR(50), TransactionDate, 103) AS 'TransactionDate', c.PettyCashType  as Description, Amount, 
a.TransactionType, a.TransactionMode,   convert(nvarchar(50),ChequeNo) ChequeNo, ChequeDate Date, a.createdon as 'Created_on',null as totalamountpp,
datepart(year,TransactionDate) as ranjeet,datepart(month,TransactionDate) as ranjeet1 ,datepart(day,TransactionDate) as ranjeet2 
FROM tbl_AccountTransaction a,tbl_AccountBankAccount b,tbl_PettyCashEntry c
where  DATEDIFF(d,convert(varchar (50),a.TransactionDate,101),'{1}')<=0 and DATEDIFF(d,convert(varchar (50),a.TransactionDate,101),'{2}')>=0  AND b.BankId ='{3}'
 AND b.IFSCCode = '{4}'  AND a.AccountId =b.AccountHolderName  AND AccountId = {5} and a.BankId=b.BankId and a.BranchId=b.Branch  and a.SectionName=convert(varchar,c.ID)
 union all 
  select AccountNo,Expenditure_Date,Discriptions COLLATE DATABASE_DEFAULT as  Discriptions,Amount, case when Payement_Type=1 then 1 
when Payement_Type=2 then 1 when Payement_Type=3 then 1 when Payement_Type=4 then 1 end Payement_Type,null as TransactionMode, 
 convert(nvarchar(50),Cheque_No) ChequeNo,cheque_date,Created_on as 'Created_on',null as totalamountpp,
 datepart(year,convert(datetime, Expenditure_Date, 103)) as ranjeet,datepart(month,convert(datetime, Expenditure_Date, 103)) as ranjeet1 ,
datepart(day,convert(datetime, Expenditure_Date, 103)) as ranjeet2  from DonationPaymet_Entry where AccountNo in (select AccountNo from tbl_AccountBankAccount where AccountHolderName={5})
and  DATEDIFF(d,convert(varchar,Created_on,101),'{1}')<=0 and DATEDIFF(d,convert(varchar,Created_on,101),'{2}')>=0
union all 
select   AccountNo as  AccountNo,DateOfOpening COLLATE DATABASE_DEFAULT as 'TransactionDate',
isnull(null,'OPENING BALANCE') as [Description],MainBalance as  Amount, TransactionType as TransactionType, isnull(null,'-1') as TransactionMode,
isnull(null,'') as ChequeNo, null as date,Created_On as 'Created_On',null as totalamountpp,datepart(year,DateOfOpening) as ranjeet,datepart(month,DateOfOpening) as ranjeet1 ,datepart(day,DateOfOpening) as ranjeet2   from tbl_AccountBankAccount  where AccountHolderName={5}
union all 
select distinct AccountNo as AccountNo,Expenditure_Date AS 'TransactionDate',b.Expenditure_Name as Discriptions, a.Amount,isnull(null,'2') as TransactionType
,isnull(null,'2') as  TransactionMode ,  convert(nvarchar(50),Cheque_No) COLLATE DATABASE_DEFAULT AS 'ChequeNo' ,cheque_date date, a.CreatedOn as 'Created_On',null as totalamountpp,datepart(year,convert(datetime, Expenditure_Date, 103)) as ranjeet,datepart(month,convert(datetime, Expenditure_Date, 103)) as ranjeet1 ,
datepart(day,convert(datetime, Expenditure_Date, 103)) as ranjeet2 
from tblExpenditure_Entry a, tblExpenditureMaster b ,tbl_AccountBankAccount c  where account is not null  and AccountHolder='{5}' 
and DATEDIFF(d,convert(datetime,a.Expenditure_Date,103),'{1}')<=0 and DATEDIFF(d,convert(datetime,a.Expenditure_Date,103),'{2}')>=0 and  
  b.Expenditure_Code=a.Expenditure_type and a.account=c.AccountNo 
  union all
select   b.AccountNo,Intrest_Date COLLATE DATABASE_DEFAULT  as TransactionDate ,   Discriptions   as 'Discriptions' ,Amount,
isnull(null,'1') as TransactionType,isnull(null,'-1')  as TransactionMode, isnull(null,'-') as ChequeNo,null as Date,a.Created_On  as 'Created_On',null as totalamountpp,
datepart(year,convert(datetime, Intrest_Date, 103)) as ranjeet,datepart(month,convert(datetime, Intrest_Date, 103)) as ranjeet1 ,datepart(day,convert(datetime, Intrest_Date, 103)) as ranjeet2 
from tblBankIntrestEntry a,tbl_AccountBankAccount b where  DATEDIFF(d,convert(datetime,Intrest_Date,103),'{1}')<=0 and DATEDIFF(d,convert(datetime,Intrest_Date,103),'{2}')>=0 
and a.AccountNo='{5}' and a.BankName='{3}' and b.IFSCCode='{4}' and a.AccountNo=b.AccountHolderName

union all 
select  b.AccountNo as AccountNo,Date as TransactionDate ,   Description   as 'Discriptions' ,ReceivedAmount as Amount,
isnull(null,'2') as TransactionType,case when PaymentMode='Cash' then 1 
 when PaymentMode='Cheque' then 2 end PaymentMode, ChequeNo as ChequeNo,null as Date,a.Created_On  as 'Created_On',null as totalamountpp,
datepart(year,convert(datetime, Date, 103)) as ranjeet,datepart(month,convert(datetime, Date, 103)) as ranjeet1 ,datepart(day,convert(datetime, Date, 103)) as ranjeet2 
from tblLoanaaccountentry a, tbl_AccountBankAccount b where  DATEDIFF(d,convert(datetime,Date,103),'{1}')<=0 and DATEDIFF(d,convert(datetime,Date,103),'{2}')>=0 
and a.AccountNumber='{5}' and a.BankName='{3}' and b.IFSCCode='{4}' and a.AccountNumber=b.AccountHolderName 
union all 
select  b.AccountNo as AccountNo,Date as TransactionDate ,   Description   as 'Discriptions' ,ReceivedAmount as Amount,
isnull(null,'1') as TransactionType,case when PaymentMode='Cash' then 1 
 when PaymentMode='Cheque' then 2 end PaymentMode, ChequeNo as ChequeNo,null as Date,a.Created_On  as 'Created_On',null as totalamountpp,
datepart(year,convert(datetime, Date, 103)) as ranjeet,datepart(month,convert(datetime, Date, 103)) as ranjeet1 ,datepart(day,convert(datetime, Date, 103)) as ranjeet2 
from tblLoanAccountIncomeentry a, tbl_AccountBankAccount b where  DATEDIFF(d,convert(datetime,Date,103),'{1}')<=0 and DATEDIFF(d,convert(datetime,Date,103),'{2}')>=0 
and a.AccountNumber='{5}' and a.BankName='{3}' and b.IFSCCode='{4}' and a.AccountNumber=b.AccountHolderName 
union all
select  AccountNo as AccountNo,convert(varchar(50),Cheque_Date,103) as TransactionDate ,   b.Particulars   as 'Discriptions' ,Cheque_Amount as Amount,
isnull(null,'2') as TransactionType,ISNULL(null,'2') AS paymentmode, convert(nvarchar(50),ChequeNo) as ChequeNo,null as Date,a.Created_On  as 'Created_On',null as totalamountpp,
datepart(year,convert(datetime, Cheque_Date, 103)) as ranjeet,datepart(month,convert(datetime, Cheque_Date, 103)) as ranjeet1 ,datepart(day,convert(datetime, Cheque_Date, 103)) as ranjeet2 
from tblPaymentEntry a, tblBillEntry b where  DATEDIFF(d,convert(varchar,Cheque_Date,101),'{1}')<=0 and DATEDIFF(d,convert(varchar,Cheque_Date,101),'{2}')>=0
and AccountNo in (select AccountNo from tbl_AccountBankAccount where AccountHolderName={5})
and Bank_Name in (select BankName from  tbl_accountBankList where ID={3}) and a.Bill_EntryNo=b.Bill_Id
union all
select  AccountNo as AccountNo,convert(varchar(50),Cheque_Date,103) as TransactionDate ,   b.Particulars   as 'Discriptions' ,(isnull(Cheque_Amount,0)+isnull(Cash_Amount,0)+isnull(Ecs_Amount,0)) as Amount,
isnull(null,'1') as TransactionType,ISNULL(null,'2') AS paymentmode, convert(nvarchar(50),ChequeNo) as ChequeNo,null as Date,a.Created_On  as 'Created_On',null as totalamountpp,
datepart(year,convert(datetime, Cheque_Date, 103)) as ranjeet,datepart(month,convert(datetime, Cheque_Date, 103)) as ranjeet1 ,datepart(day,convert(datetime, Cheque_Date, 103)) as ranjeet2 
from tblSalePaymentEntry a, tblsalesentry b where  DATEDIFF(d,convert(varchar,Cheque_Date,101),'{1}')<=0 and DATEDIFF(d,convert(varchar,Cheque_Date,101),'{2}')>=0
and AccountNo in (select AccountNo from tbl_AccountBankAccount where AccountHolderName={5})
and Bank_Name in (select BankName from  tbl_accountBankList where ID={3}) and a.Bill_EntryNo=b.Bill_Id
order by ranjeet,ranjeet1,ranjeet2,Created_On
", Convert.ToInt32(HttpContext.Current.Session["Year"]), startdate, enddate, BankId, BranchId, AccountId);
           dt = operation.GetTable4Command(qry);
        }

        strResult = operation.ConvertDataTableTojSonString(dt);
        // bs.TermFee=Convert.ToString("Amount");
       //  bussiness.TermFee = Convert.ToDecimal(row["Term_Fee_I"]);
        data1 = dt.DefaultView.ToTable(true, "TransactionDate", "Description", "AccountNo", "ChequeNo", "TransactionMode", "TransactionType", "Amount");
        HttpContext.Current.Session["dt"] = data1;

            return strResult;
        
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
            DataTable dtview = (DataTable)HttpContext.Current.Session["dt"];
            //DataTable dtview1 = (DataTable)HttpContext.Current.Session["bus"];
            //DataTable dtview2 = (DataTable)HttpContext.Current.Session["dance"];
            Accounts_BankStatement pr = new Accounts_BankStatement();
            //operation.CreatePaidfeeinhtml(dtview, "OtherPaidfeeRegister", "Other Paid Fee Register", 0, feetype);
            pr.Createdancepaidfeeinhtml(dtview, "BusPaidfeeRegister", "Bank Statement", 0);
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
            decimal busfee = 0, totalbussfee = 0, closingBalance = 0, DebitTotal = 0, CreditTotal = 0;
            Int32 columncount = dt.Columns.Count - MinusColumn;
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11px;width:70%; font-family:Calibri; background:white;'> <TR>");
            if (dt.Rows.Count <= 65536)
            {
                sb.Append("<TD colspan='" + dt.Columns.Count + 1 + "'>");
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                sb.Append("<div align='center' style='width:100%; font-size:15px; font-weight:bold; font-family:algerian;'>" + SchoolName + "</div>");
                sb.Append("<div align='center' style='width:100%; font-size:9px; font-weight:bold; font-family:calibri;'>" + Address + "</div>");
                sb.Append("<div align='center' style='width:100%;font-weight:bold;font-size:10px; font-family:calibri;'>" + HeaderName + ":-" + DateTime.Today.ToString("dd/MM/yyyy") + "</div>");
                sb.Append("</td></TR><TR>");

                sb.Append("<Td align='center'><B>Sr.No</B></Td>");
                sb.Append("<Td align='center'><B>Date</B></Td>");
                sb.Append("<Td align='center'><B>Description</B></Td>");
                sb.Append("<Td align='center'><B>Account No</B></Td>");
                sb.Append("<Td align='center'><B>Cheque</B></Td>");
                sb.Append("<Td align='center'><B>PaymentMode</B></Td>");
                sb.Append("<Td align='center'><B>Debit</B></Td>");
                sb.Append("<Td align='center'><B>Credit</B></Td>");
                sb.Append("<Td align='center'><B>Amount</B></Td>");

                sb.Append("</TR>");
                var count = 1;
                foreach (DataRow row in dt.Rows)
                {
                    sb.Append("<TR>");
                    sb.Append("<Td align='center'><b>" + count++ + "</b>");
                    sb.Append("<Td align='center'><b>" + row["TransactionDate"] + "</b>");
                    sb.Append("<Td align='left'><b>" + row["Description"] + "</b>");
                    sb.Append("<Td align='center'><b>" + row["AccountNo"] + "</b>");
                    sb.Append("<Td align='center'><b>" + row["ChequeNo"] + "</b>");
                    if (row["TransactionMode"].ToString() == "1")
                    {
                        sb.Append("<Td align='left'><b>By Cash</b>");

                    }
                    else if (row["TransactionMode"].ToString() == "2")
                    {
                        sb.Append("<Td align='left'><b>BY Cheque</b>");
                    }
                    else if (row["TransactionMode"].ToString() == "3")
                    {
                        sb.Append("<Td align='left'><b>By Online</b>");

                    }

                    else if (row["TransactionMode"].ToString() == "4")
                    {
                        sb.Append("<Td align='left'><b>By Pay Order</b>");

                    }
                    else
                    {
                        sb.Append("<Td align='left'><b>-</b>");

                    }


                    if (row["TransactionType"].ToString() == "1")
                    {
                        sb.Append("<Td align='left'><b>-</b>");
                    }
                    else
                    {
                        sb.Append("<Td align='right'><b>" + row["Amount"] + "</b>");
                        closingBalance -= Convert.ToDecimal(row["Amount"]);
                        DebitTotal += Convert.ToDecimal(row["Amount"]);
                    }
                    if (row["TransactionType"].ToString() == "1")
                    {
                        sb.Append("<Td align='right'><b>" + row["Amount"] + "</b>");
                        closingBalance += Convert.ToDecimal(row["Amount"]);
                        CreditTotal += Convert.ToDecimal(row["Amount"]);
                    }
                    else
                    {
                        sb.Append("<Td align='right'><b>-</b>");
                    }
                    // sb.Append("<Td align='center'><b>" + row["TransactionMode"] + "</b>");
                    sb.Append("<Td align='right'><b>" + closingBalance + "</b>");

                    //closingBalance += Convert.ToDecimal(row["Amount"]);
                    //busfee += Convert.ToDecimal(Convert.ToString(row["Amount"]) == "" ? "0.00" : row["Amount"]);
                    //sb.Append("<Td align='right'><b>" + busfee + "</b>");
                    sb.Append("</TR>");
                }
            }
            totalbussfee = CreditTotal - DebitTotal;
            // totalbussfee = CreditTotal;
            sb.Append("<TR>");
            sb.Append("<Td align='center' colspan='3'><b>Total</b></Td>");
            sb.Append("<Td align='right' colspan='3'><b></b></Td>");
            sb.Append("<Td align='right' colspan='1'><b>" + DebitTotal + "</b></Td>");
            sb.Append("<Td align='right' colspan='1'><b>" + CreditTotal + "</b></Td>");
            sb.Append("<Td align='right' colspan='1'><b>" + totalbussfee + "</b></Td>");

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
    public static string GetBranchList(string BankId)
    {
        string strResult = string.Empty;
        string qry = string.Empty;
        DataTable dt = new DataTable();
        OperationClass operation = new OperationClass();

        qry = string.Format(@"SELECT  IFSCCode 'Id', Branch FROM tbl_AccountBankMaster WHERE BankName = '{0}' and Acadmic_year={1};", BankId, Convert.ToInt32(HttpContext.Current.Session["year"]));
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
    public static string GetAccountNumbers(string BankId, string BranchId)
    {
        string strResult = string.Empty;
        string qry = string.Empty;
        DataTable dt = new DataTable();
        OperationClass operation = new OperationClass();
        qry = string.Format(@"SELECT Id, AccountNo FROM tbl_AccountBankAccount WHERE BankId = {0} AND IFSCCode = '{1}' and Acadamic_Year={2};", BankId, BranchId, Convert.ToInt32(HttpContext.Current.Session["year"]));
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }



}