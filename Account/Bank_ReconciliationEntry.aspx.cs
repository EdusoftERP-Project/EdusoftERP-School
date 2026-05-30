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


public partial class Bank_ReconciliationEntry : System.Web.UI.Page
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
    public static string GetBranchList(string BankId)
    {
        string strResult = string.Empty;
        string qry = string.Empty;
        DataTable dt = new DataTable();
        OperationClass operation = new OperationClass();

        qry = string.Format(@" SELECT distinct Branch as Id, Branch FROM tbl_AccountBankMaster WHERE BankName 
             =(SELECT DISTINCT BankName FROM TBL_ACCOUNTBANKLIST where Id='{0}') and Acadmic_year={1}", BankId, Convert.ToInt32(HttpContext.Current.Session["year"]));
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }


    [WebMethod]
    public static string GetAccountNumbers(string BankId, string BranchId)
    {
        string strResult = string.Empty;
        string qry = string.Empty;
        DataTable dt = new DataTable();
        OperationClass operation = new OperationClass();

        qry = string.Format(@"SELECT Id, AccountNo FROM tbl_AccountBankAccount WHERE BankId = {0} AND Branch = '{1}' and  Acadamic_Year={2}", BankId, BranchId, Convert.ToInt32(HttpContext.Current.Session["year"]));
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }




    [WebMethod]
    public static string GetAccountsDetails(string startdate, string enddate, string BankId, string BranchId, string AccountId, string isupdate)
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

        string Startdate1 = operation.ExecuteScalar4Command(string.Format(@"select DateOfOpening from tbl_AccountBankAccount where ID={0}", AccountId));
        staretdate12 = DateTime.ParseExact(Startdate1, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
        // string ss = staretdate12.ToString("MM/dd/yyyy");
        if (isupdate == "1")
        {
            if (staretdate12.Date < datestart.Date)
            {
                string previousStartdate = operation.ExecuteScalar4Command(string.Format(@"select DateOfOpening from tbl_AccountBankAccount where Id={0}", AccountId));
                //datestart = DateTime.ParseExact(previousStartdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                //previousStartdate = datestart.ToString("MM/dd/yyyy");
                string previousEndDate1 = "";
                DateTime time = new DateTime();
                previousEndDate1 = operation.ExecuteScalar4Command(string.Format(@"select DATEADD(DD,-1, '{0}') from tbl_AccountTransaction where AccountId={2} ", startdate, enddate, AccountId, BankId, BranchId));
                previousEndDate1 = operation.ExecuteScalar4Command(string.Format(@"select  DATEADD(DD,-1, '{0}')  from tblExpenditure_Entry where Account in(select AccountNo from tbl_AccountBankAccount where Id={2} )", startdate, enddate, AccountId, BankId, BranchId));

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
                mainbalance = operation.ExecuteScalar4Command(string.Format(@"select MainBalance  from tbl_AccountBankAccount  where ID={2} and BankId={0} and Branch={1}", BankId, BranchId, AccountId));
                creditbalance = operation.ExecuteScalar4Command(string.Format(@" select ISNULL(sum(convert(float,Amount)),0) from tbl_AccountTransaction where  TransactionType=1 and AccountId={4} and   
     DATEDIFF(d,convert(varchar,TransactionDate,101),'{0}')<=0 and DATEDIFF(d,convert(varchar,TransactionDate,101),'{1}')>=0", previousStartdate, previousEndDate, BankId, BranchId, AccountId));

                //Total Income Amount of Donation
                creditbalance1 = operation.ExecuteScalar4Command(string.Format(@" select ISNULL(sum(convert(float,Amount)),0) from DonationPaymet_Entry where  AccountNo in (select AccountNo from tbl_AccountBankAccount where ID={4}) and   
     DATEDIFF(d,convert(varchar,Expenditure_Date,101),'{0}')<=0 and DATEDIFF(d,convert(varchar,Expenditure_Date,101),'{1}')>=0", previousStartdate, previousEndDate, BankId, BranchId, AccountId));


                //Total Deposite Amount of tblBankIntrestEntry
                creditbalance2 = operation.ExecuteScalar4Command(string.Format(@" select ISNULL(sum(convert(float,Amount)),0) from tblBankIntrestEntry where  AccountNo in (select AccountNo from tbl_AccountBankAccount where ID={4}) and   
      DATEDIFF(d,convert(datetime,Intrest_Date,103),'{0}')<=0 and DATEDIFF(d,convert(datetime,Intrest_Date,103),'{1}')>=0 ", previousStartdate, previousEndDate, BankId, BranchId, AccountId));


                debitbalance = operation.ExecuteScalar4Command(string.Format(@" select ISNULL(sum(convert(float,Amount)),0) from tbl_AccountTransaction where  TransactionType!=1 and AccountId={4} and  
     DATEDIFF(d,convert(varchar,TransactionDate,101),'{0}')<=0 and DATEDIFF(d,convert(varchar,TransactionDate,101),'{1}')>=0", previousStartdate, previousEndDate, BankId, BranchId, AccountId));

                expencebalance = operation.ExecuteScalar4Command(string.Format(@" select ISNULL(sum(convert(float,Amount)),0) from  tblExpenditure_Entry where Acadmic_year={5} and account in (select AccountNo from tbl_accountbankaccount where ID={4} ) and
     DATEDIFF(d,convert(datetime,Expenditure_Date,103),'{0}')<=0 and DATEDIFF(d,convert(datetime,Expenditure_Date,103),'{1}')>=0  ", previousStartdate, previousEndDate, BankId, BranchId, AccountId, Convert.ToInt32(HttpContext.Current.Session["Year"])));

                //------------------------------------------------------------

                //Total Expense Amount of tbl_AccountTransaction -
                string LoanExpense = operation.ExecuteScalar4Command(string.Format(@" select ISNULL(sum(convert(float,ReceivedAmount)),0) from  tblLoanaaccountentry where  AccountNumber in (select AccountNo from tbl_accountbankaccount where ID={4} ) and
     DATEDIFF(d,convert(datetime,Date,103),'{0}')<=0 and DATEDIFF(d,convert(datetime,Date,103),'{1}')>=0  ", previousStartdate, previousEndDate, BankId, BranchId, AccountId));

                //Total Expense Amount of tbl_AccountTransaction +
                string LoanIncome = operation.ExecuteScalar4Command(string.Format(@" select ISNULL(sum(convert(float,ReceivedAmount)),0) from  tblLoanAccountIncomeentry where AccountNumber in (select AccountNo from tbl_accountbankaccount where ID={4} ) and
     DATEDIFF(d,convert(datetime,Date,103),'{0}')<=0 and DATEDIFF(d,convert(datetime,Date,103),'{1}')>=0  ", previousStartdate, previousEndDate, BankId, BranchId, AccountId));

                //Total Expense Amount of tbl_AccountTransaction -
                string BillEntry = operation.ExecuteScalar4Command(string.Format(@" select ISNULL(sum(convert(float,Cheque_Amount)),0) from  tblPaymentEntry where AccountNo in (select AccountNo from tbl_accountbankaccount where ID={4} ) and
  DATEDIFF(d,convert(varchar,Cheque_Date,101),'{0}')<=0 and DATEDIFF(d,convert(varchar,Cheque_Date,101),'{1}')>=0 ", previousStartdate, previousEndDate, BankId, BranchId, AccountId));

                //Total Expense Amount of tbl_AccountTransaction +
                string SaleEntry = operation.ExecuteScalar4Command(string.Format(@" select ISNULL(sum(convert(float,Cheque_Amount)),0) from  tblSalePaymentEntry where AccountNo in (select AccountNo from tbl_accountbankaccount where ID={4} ) and
  DATEDIFF(d,convert(varchar,Cheque_Date,101),'{0}')<=0 and DATEDIFF(d,convert(varchar,Cheque_Date,101),'{1}')>=0 ", previousStartdate, previousEndDate, BankId, BranchId, AccountId));


                Decimal TotalPreviousBalacne = Convert.ToDecimal(mainbalance) + Convert.ToDecimal(creditbalance) + Convert.ToDecimal(creditbalance1) + Convert.ToDecimal(LoanIncome) + Convert.ToDecimal(SaleEntry);
                Decimal TotalPreviousBalacne1 = Convert.ToDecimal(debitbalance) + Convert.ToDecimal(expencebalance) + Convert.ToDecimal(LoanExpense) + Convert.ToDecimal(BillEntry);
                TotalPreviousBalacne2 = Convert.ToDecimal(TotalPreviousBalacne) - Convert.ToDecimal(TotalPreviousBalacne1);



                qry = string.Format(@"
      SELECT  distinct AccountNo, CONVERT(VARCHAR(50), TransactionDate, 103) AS 'TransactionDate', -- c.PettyCashType 
 Description as SectionName, Amount, 
a.TransactionType, a.TransactionMode,  convert(nvarchar(50),ChequeNo) ChequeNo, ChequeDate Date, a.createdon as 'Created_On',null as totalamountpp,a.chkDepositeDate ,  
datepart(year,TransactionDate) as ranjeet,datepart(month,TransactionDate) as ranjeet1 ,datepart(day,TransactionDate) as ranjeet2
FROM tbl_AccountTransaction a,tbl_AccountBankAccount b,tbl_PettyCashEntry c
where Acadmic_year={0} and  DATEDIFF(d,convert(varchar (50),a.TransactionDate,101),'{1}')<=0 and DATEDIFF(d,convert(varchar (50),a.TransactionDate,101),'{2}')>=0  AND b.BankId ={3}
 AND BranchId = '{4}'  AND a.AccountId =b.id  AND AccountId = {5} and a.BankId=b.BankId and a.BranchId=b.Branch  and a.chkDepositeDate is null and a.SectionName=convert(varchar,c.ID)  
union all 
select AccountNo,Expenditure_Date,Discriptions COLLATE DATABASE_DEFAULT as  Discriptions,Amount, case when Payement_Type=1 then 1 
 when Payement_Type=2 then 1 when Payement_Type=3 then 1 when Payement_Type=4 then 1 end Payement_Type,null as TransactionMode, convert(nvarchar(50),Cheque_No) ChequeNo,cheque_date,Created_on as 'Created_On',null as totalamountpp,chkDepositeDate,
 datepart(year,convert(datetime, Expenditure_Date, 103)) as ranjeet,datepart(month,convert(datetime, Expenditure_Date, 103)) as ranjeet1 ,
datepart(day,convert(datetime, Expenditure_Date, 103)) as ranjeet2  from DonationPaymet_Entry where AccountNo in (select AccountNo from tbl_AccountBankAccount where ID={5})
and DATEDIFF(d,convert(datetime,Expenditure_Date,103),'{1}')<=0 and DATEDIFF(d,convert(datetime,Expenditure_Date,103),'{2}')>=0 and chkDepositeDate is null  
union all 
select distinct c.AccountNo  as AccountNo,Expenditure_Date AS 'TransactionDate',--d.PettyCashType 
Discriptions as Discriptions, a.Amount,(case when Payement_Type=31 then '5' else null end) as TransactionType
,(case when Payement_Type=31 then '5' else null end) as TransactionMode , convert(nvarchar(50),Cheque_No) COLLATE DATABASE_DEFAULT  as 'ChequeNo' ,cheque_date date, a.CreatedOn as 'Created_On',null as totalamountpp,a.chkDepositeDate,datepart(year,convert(datetime, Expenditure_Date, 103)) as ranjeet,datepart(month,convert(datetime, Expenditure_Date, 103)) as ranjeet1 ,
datepart(day,convert(datetime, Expenditure_Date, 103)) as ranjeet2 
from tblExpenditure_Entry a, tblExpenditureMaster b ,tbl_AccountBankAccount c,tbl_PettyCashEntry d   where account is not null and Acadmic_year={0} and a.AccountHolderName='{5}'--and account='{5}'
and  DATEDIFF(d,convert(datetime,a.Expenditure_Date,103),'{1}')<=0 and DATEDIFF(d,convert(datetime,a.Expenditure_Date,103),'{2}')>=0  and   
b.Expenditure_Code=a.Expenditure_type and a.chkDepositeDate is null -- and a.account=c.Id and a.AccountHolderName=d.Id
and a.AccountHolderName=c.AccountHolderName
and a.AccountHolderName=d.AccountHolderName
 union all
select   b.AccountNo,Intrest_Date COLLATE DATABASE_DEFAULT  as TransactionDate ,   Discriptions   as 'Discriptions' ,Amount,
isnull(null,'1') as TransactionType,isnull(null,'-1')  as TransactionMode, isnull(null,'-') as ChequeNo,null as Date,a.Created_On  as 'Created_On',null as totalamountpp,a.chkDepositeDate,
datepart(year,convert(datetime, Intrest_Date, 103)) as ranjeet,datepart(month,convert(datetime, Intrest_Date, 103)) as ranjeet1 ,datepart(day,convert(datetime, Intrest_Date, 103)) as ranjeet2 
from tblBankIntrestEntry a,tbl_AccountBankAccount b where  DATEDIFF(d,convert(datetime,Intrest_Date,103),'{1}')<=0 and DATEDIFF(d,convert(datetime,Intrest_Date,103),'{2}')>=0 
and a.AccountNo='{5}' and  a.chkDepositeDate is  null and a.BankName='{3}'  and a.Branch='{4}'  and a.AccountNo=b.Id 
union all 
select   b.AccountNo as AccountNo,Date as TransactionDate ,  c.PettyCashType +'/'+ Description   as 'Discriptions' ,ReceivedAmount as Amount,
isnull(null,'1') as TransactionType,(Case when PaymentMode=5 then 4 else 5 end) AS paymentmode, ChequeNo as ChequeNo,null as Date,a.Created_On  as 'Created_On',null as totalamountpp,a.chkDepositeDate,
datepart(year,convert(datetime, Date, 103)) as ranjeet,datepart(month,convert(datetime, Date, 103)) as ranjeet1 ,datepart(day,convert(datetime, Date, 103)) as ranjeet2 
from tblLoanaaccountentry a, tbl_AccountBankAccount b, tbl_PettyCashEntry c where  DATEDIFF(d,convert(datetime,Date,103),'{1}')<=0 and DATEDIFF(d,convert(datetime,Date,103),'{2}')>=0 
and AccountNumber in (select AccountNo from tbl_AccountBankAccount where ID='{5}')  and  a.chkDepositeDate is  null and a.BankName='{3}'  and a.Branch='{4}'  and a.AccountNumber=b.AccountNo  and b.AccountHolderName=c.AccountHolderName and a.BankName=b.BankId and a.Branch=b.Branch --and a.AccountHolderName=c.ID 
union all 
select   b.AccountNo as AccountNo,Date as TransactionDate ,   c.PettyCashType +'/'+ Description   as 'Discriptions' ,ReceivedAmount as Amount,
PaymentMode as TransactionType,PaymentMode as TransactionMode, ChequeNo as ChequeNo,null as Date,a.Created_On  as 'Created_On',null as totalamountpp,a.chkDepositeDate,
datepart(year,convert(datetime, Date, 103)) as ranjeet,datepart(month,convert(datetime, Date, 103)) as ranjeet1 ,datepart(day,convert(datetime, Date, 103)) as ranjeet2 
from tblLoanAccountIncomeentry  a, tbl_AccountBankAccount b, tbl_PettyCashEntry c where  DATEDIFF(d,convert(datetime,Date,103),'{1}')<=0 and DATEDIFF(d,convert(datetime,Date,103),'{2}')>=0 
and AccountNumber in (select AccountNo from tbl_AccountBankAccount where ID='{5}') and  a.chkDepositeDate is  null and a.BankName='{3}'  and a.Branch='{4}' and a.AccountNumber=b.AccountNo  and b.AccountHolderName=c.AccountHolderName and a.BankName=b.BankId and a.Branch=b.Branch --and a.AccountHolderName=c.ID 
union all
select  AccountNo as AccountNo,convert(varchar(50),Cheque_Date,103) as TransactionDate ,   b.Particulars   as 'Discriptions' ,(case when Cheque_Amount='0' then Ecs_Amount else  Cheque_Amount end) as Amount,
--isnull(null,'2') 
Is_Cheque_Cash
as TransactionType,Is_Cheque_Cash AS TransactionMode, convert(nvarchar(50),ChequeNo) as ChequeNo,null as Date,a.Created_On  as 'Created_On',null as totalamountpp,chkDepositeDate,
datepart(year,convert(datetime, Cheque_Date, 103)) as ranjeet,datepart(month,convert(datetime, Cheque_Date, 103)) as ranjeet1 ,datepart(day,convert(datetime, Cheque_Date, 103)) as ranjeet2 
from tblPaymentEntry a, tblBillEntry b where  DATEDIFF(d,convert(varchar,Cheque_Date,101),'{1}')<=0 and DATEDIFF(d,convert(varchar,Cheque_Date,101),'{2}')>=0
and AccountNo in (select AccountNo from tbl_AccountBankAccount where ID={5}) and chkDepositeDate is  null 
and Bank_Name in (select BankName from  tbl_accountBankList where ID={3}) and a.Bill_EntryNo=b.Bill_Id
union all
select  AccountNo as AccountNo,convert(varchar(50),Cheque_Date,103) as TransactionDate ,   b.Particulars   as 'Discriptions' ,(case when Cheque_Amount='0' then UPI_Amount else  Cheque_Amount end) as Amount,
isnull(null,'1') as TransactionType,ISNULL(null,'2') AS paymentmode,(case when Is_Cheque_Cash=7 then Refrence_No else Convert(varchar(max),ChequeNo) end) as ChequeNo,null as Date,a.Created_On  as 'Created_On',null as totalamountpp,chkDepositeDate,
datepart(year,convert(datetime, Cheque_Date, 103)) as ranjeet,datepart(month,convert(datetime, Cheque_Date, 103)) as ranjeet1 ,datepart(day,convert(datetime, Cheque_Date, 103)) as ranjeet2 
from tblSalePaymentEntry a, tblsalesentry b where  DATEDIFF(d,convert(varchar,Cheque_Date,101),'{1}')<=0 and DATEDIFF(d,convert(varchar,Cheque_Date,101),'{2}')>=0
and AccountNo in (select AccountNo from tbl_AccountBankAccount where ID={5}) and chkDepositeDate is  null 
and Bank_Name in (select BankName from  tbl_accountBankList where ID={3}) and a.Bill_EntryNo=b.Bill_Id

union all
select distinct a.AccountNo as AccountNo,convert(varchar(50),Cheque_Date,103) as TransactionDate ,   'GST Payment'   as 'Discriptions' ,Total as Amount,
Is_Cheque_Cash as TransactionType,Is_Cheque_Cash AS paymentmode,convert(nvarchar(50),ChequeNo_RefrenceID) as ChequeNo,null as Date,a.Created_On  as 'Created_On',null as totalamountpp,chkDepositeDate,
datepart(year,convert(datetime, Cheque_Date, 103)) as ranjeet,datepart(month,convert(datetime, Cheque_Date, 103)) as ranjeet1 ,datepart(day,convert(datetime, Cheque_Date, 103)) as ranjeet2 
from TblGSTPaymentEntry a, tblsalesentry b where  DATEDIFF(d,convert(varchar,Cheque_Date,101),'{1}')<=0 and DATEDIFF(d,convert(varchar,Cheque_Date,101),'{2}')>=0
and AccountNo in (select AccountNo from tbl_AccountBankAccount where ID={5}) and chkDepositeDate is  null 
and Bank_Name in (select BankName from  tbl_accountBankList where ID={3}) 
and a.id=b.GST_ID and a.Acadamic_Year=b.Acadamic_Year
union all
select b.AccountNo,Loandate COLLATE DATABASE_DEFAULT  as TransactionDate ,   a.Address   as 'Discriptions' ,LoanAmount as Amount,
Is_Cheque_Cash as TransactionType,Is_Cheque_Cash  as TransactionMode, convert(nvarchar(50),ChequeNo_Transaction) as ChequeNo,null as Date,a.Created_On  as 'Created_On',null as totalamountpp,a.chkDepositeDate,
datepart(year,convert(datetime, Loandate, 103)) as ranjeet,datepart(month,convert(datetime, Loandate, 103)) as ranjeet1 ,datepart(day,convert(datetime, Loandate, 103)) as ranjeet2 
from tblLoanAccountMaster a,tbl_AccountBankAccount b where  DATEDIFF(d,convert(datetime,Loandate,103),'{1}')<=0 and DATEDIFF(d,convert(datetime,Loandate,103),'{2}')>=0 
and a.AccountNo in (select AccountNo from tbl_AccountBankAccount where ID={5})
and  (a.chkDepositeDate =''  or a.chkDepositeDate is  null )
and a.BankId='{3}'  and a.Branch='{4}'  and a.AccountNo=b.AccountNo  and a.BankId=b.BankId
and a.Branch=b.Branch

union all
select b.AccountNo,Loandate COLLATE DATABASE_DEFAULT  as TransactionDate ,   a.Address   as 'Discriptions' ,LoanAmount as Amount,
isnull(null,'1') as TransactionType,(Case when Is_Cheque_Cash=5 then 4 else 5 end) AS paymentmode, convert(nvarchar(50),ChequeNo_Transaction) as ChequeNo,null as Date,a.Created_On  as 'Created_On',null as totalamountpp,a.chkDepositeDate,
datepart(year,convert(datetime, Loandate, 103)) as ranjeet,datepart(month,convert(datetime, Loandate, 103)) as ranjeet1 ,datepart(day,convert(datetime, Loandate, 103)) as ranjeet2 
from tblLoanAccountIncomeMaster a,tbl_AccountBankAccount b where  DATEDIFF(d,convert(datetime,Loandate,103),'{1}')<=0 and DATEDIFF(d,convert(datetime,Loandate,103),'{2}')>=0 
and a.AccountNo in (select AccountNo from tbl_AccountBankAccount where ID={5})
and  (a.chkDepositeDate =''  or a.chkDepositeDate is  null )
and a.BankId='{3}'  and a.Branch='{4}'  and a.AccountNo=b.AccountNo  and a.BankId=b.BankId
and a.Branch=b.Branch
order by ranjeet,ranjeet1,ranjeet2,Created_On asc 

", Convert.ToInt32(HttpContext.Current.Session["Year"]), startdate, enddate, BankId, BranchId, AccountId, TotalPreviousBalacne2);

                dt = operation.GetTable4Command(qry);
                if (dt.Rows.Count > 0)
                {
                    Decimal sum = Convert.ToDecimal(TotalPreviousBalacne2);
                    (dt.Rows[0]["totalamountpp"]) = Convert.ToDecimal(TotalPreviousBalacne2);
                }
                //Decimal sum = Convert.ToDecimal(TotalPreviousBalacne2);
                //dt.Rows[0]["totalamountpp"] = sum;


            }
            else
            {


                qry = string.Format(@"
      SELECT  distinct  AccountNo, CONVERT(VARCHAR(50), TransactionDate, 103) AS 'TransactionDate', --c.PettyCashType
Description as SectionName, Amount, 
a.TransactionType, a.TransactionMode, convert(nvarchar(50),ChequeNo) ChequeNo, ChequeDate Date, a.createdon as 'Created_On',null as totalamountpp,a.chkDepositeDate,
datepart(year,TransactionDate) as ranjeet,datepart(month,TransactionDate) as ranjeet1 ,datepart(day,TransactionDate) as ranjeet2 
FROM tbl_AccountTransaction a,tbl_AccountBankAccount b,tbl_PettyCashEntry c
where Acadmic_year={0} and  DATEDIFF(d,convert(varchar (50),a.TransactionDate,101),'{1}')<=0 and DATEDIFF(d,convert(varchar (50),a.TransactionDate,101),'{2}')>=0  AND b.BankId ={3}
 AND BranchId = '{4}' AND a.AccountId =b.id  AND AccountId = {5} and  a.BankId=b.BankId and a.BranchId=b.Branch and a.chkDepositeDate is  null  and a.SectionName=convert(varchar,c.ID)
union all 
  select AccountNo,Expenditure_Date,Discriptions COLLATE DATABASE_DEFAULT as  Discriptions,Amount, case when Payement_Type=1 then 1 
when Payement_Type=2 then 1 when Payement_Type=3 then 1 when Payement_Type=4 then 1 end Payement_Type,null as TransactionMode, 
 convert(nvarchar(50),Cheque_No) ChequeNo,cheque_date,Created_on as 'Created_On',null as totalamountpp,chkDepositeDate,
 datepart(year,convert(datetime, Expenditure_Date, 103)) as ranjeet,datepart(month,convert(datetime, Expenditure_Date, 103)) as ranjeet1 ,
datepart(day,convert(datetime, Expenditure_Date, 103)) as ranjeet2  from DonationPaymet_Entry where AccountNo in (select AccountNo from tbl_AccountBankAccount where ID={5})
and  DATEDIFF(d,convert(varchar,Created_on,101),'{1}')<=0 and DATEDIFF(d,convert(varchar,Created_on,101),'{2}')>=0 and chkDepositeDate is null 
union all 
select   AccountNo as  AccountNo,DateOfOpening COLLATE DATABASE_DEFAULT as 'TransactionDate',
isnull(null,'OPENING BALANCE') as [Description],MainBalance as  Amount, TransactionType as TransactionType, isnull(null,'-1') as TransactionMode,
isnull(null,'-') as ChequeNo, null as date,Created_On as 'Created_On',null as totalamountpp,chkDepositeDate,datepart(year,chkDepositeDate) as ranjeet,datepart(month,chkDepositeDate) as ranjeet1 ,datepart(day,chkDepositeDate) as ranjeet2  
from tbl_AccountBankAccount  where Id={5} and chkDepositeDate is not null
union all 
select distinct  c.AccountNo as AccountNo,Expenditure_Date AS 'TransactionDate',--d.PettyCashType 
Discriptions as Discriptions, a.Amount,(case when Payement_Type=31 then '5' else null end) as TransactionType
,(case when Payement_Type=31 then '5' else null end) as TransactionMode , convert(nvarchar(50),Cheque_No)  COLLATE DATABASE_DEFAULT  as 'ChequeNo' ,cheque_date date, a.CreatedOn as 'Created_On',null as totalamountpp,a.chkDepositeDate,datepart(year,convert(datetime, Expenditure_Date, 103)) as ranjeet,datepart(month,convert(datetime, Expenditure_Date, 103)) as ranjeet1 ,
datepart(day,convert(datetime, Expenditure_Date, 103)) as ranjeet2 
from tblExpenditure_Entry a, tblExpenditureMaster b ,tbl_AccountBankAccount c,tbl_PettyCashEntry d   where account is not null and Acadmic_year={0} 
--and account='{5}' 
and a.AccountHolderName='{5}' 
and  DATEDIFF(d,convert(varchar,a.CreatedOn,101),'{1}')<=0 and DATEDIFF(d,convert(varchar,a.CreatedOn,101),'{2}')>=0 and  
b.Expenditure_Code=a.Expenditure_type and a.chkDepositeDate is  null -- and a.account=c.Id and a.AccountHolderName=d.Id
and a.AccountHolderName=c.AccountHolderName
and a.AccountHolderName=d.AccountHolderName
  union all
select   b.AccountNo,Intrest_Date COLLATE DATABASE_DEFAULT  as TransactionDate ,   Discriptions   as 'Discriptions' ,Amount,
isnull(null,'1') as TransactionType,isnull(null,'-1')  as TransactionMode, isnull(null,'-') as ChequeNo,null as Date,a.Created_On  as 'Created_On',null as totalamountpp,a.chkDepositeDate,
datepart(year,convert(datetime, Intrest_Date, 103)) as ranjeet,datepart(month,convert(datetime, Intrest_Date, 103)) as ranjeet1 ,datepart(day,convert(datetime, Intrest_Date, 103)) as ranjeet2 
from tblBankIntrestEntry a,tbl_AccountBankAccount b where  DATEDIFF(d,convert(datetime,Intrest_Date,103),'{1}')<=0 and DATEDIFF(d,convert(datetime,Intrest_Date,103),'{2}')>=0 
and a.AccountNo='{5}' and  a.chkDepositeDate is  null and a.BankName='{3}'  and a.Branch='{4}'  and a.AccountNo=b.Id
union all
select   b.AccountNo as AccountNo,Date as TransactionDate ,  c.PettyCashType +'/'+ Description   as 'Discriptions' ,ReceivedAmount as Amount,
isnull(null,'1') as TransactionType,(Case when PaymentMode=5 then 4 else 5 end) AS paymentmode, ChequeNo as ChequeNo,null as Date,a.Created_On  as 'Created_On',null as totalamountpp,a.chkDepositeDate,
datepart(year,convert(datetime, Date, 103)) as ranjeet,datepart(month,convert(datetime, Date, 103)) as ranjeet1 ,datepart(day,convert(datetime, Date, 103)) as ranjeet2 
from tblLoanaaccountentry a, tbl_AccountBankAccount b, tbl_PettyCashEntry c where  DATEDIFF(d,convert(datetime,Date,103),'{1}')<=0 and DATEDIFF(d,convert(datetime,Date,103),'{2}')>=0 
and AccountNumber in (select AccountNo from tbl_AccountBankAccount where ID='{5}')  and  a.chkDepositeDate is  null and a.BankName='{3}'  and a.Branch='{4}'  and a.AccountNumber=b.AccountNo  and b.AccountHolderName=c.AccountHolderName and a.BankName=b.BankId and a.Branch=b.Branch --and a.AccountHolderName=c.ID 
union all 
select   b.AccountNo as AccountNo,Date as TransactionDate ,   c.PettyCashType +'/'+ Description   as 'Discriptions' ,ReceivedAmount as Amount,
PaymentMode as TransactionType,PaymentMode as TransactionMode, ChequeNo as ChequeNo,null as Date,a.Created_On  as 'Created_On',null as totalamountpp,a.chkDepositeDate,
datepart(year,convert(datetime, Date, 103)) as ranjeet,datepart(month,convert(datetime, Date, 103)) as ranjeet1 ,datepart(day,convert(datetime, Date, 103)) as ranjeet2 
from tblLoanAccountIncomeentry  a, tbl_AccountBankAccount b, tbl_PettyCashEntry c where  DATEDIFF(d,convert(datetime,Date,103),'{1}')<=0 and DATEDIFF(d,convert(datetime,Date,103),'{2}')>=0 
and AccountNumber in (select AccountNo from tbl_AccountBankAccount where ID='{5}') and  a.chkDepositeDate is  null and a.BankName='{3}'  and a.Branch='{4}' and a.AccountNumber=b.AccountNo  and b.AccountHolderName=c.AccountHolderName and a.BankName=b.BankId and a.Branch=b.Branch  --and a.AccountHolderName=c.ID 
union all
select  AccountNo as AccountNo,convert(varchar(50),Cheque_Date,103) as TransactionDate ,   b.Particulars   as 'Discriptions' ,(case when Cheque_Amount='0' then Ecs_Amount else  Cheque_Amount end) as Amount,
Is_Cheque_Cash as TransactionType,Is_Cheque_Cash AS TransactionMode, convert(nvarchar(50),ChequeNo) as ChequeNo,null as Date,a.Created_On  as 'Created_On',null as totalamountpp,chkDepositeDate,
datepart(year,convert(datetime, Cheque_Date, 103)) as ranjeet,datepart(month,convert(datetime, Cheque_Date, 103)) as ranjeet1 ,datepart(day,convert(datetime, Cheque_Date, 103)) as ranjeet2 
from tblPaymentEntry a, tblBillEntry b where  DATEDIFF(d,convert(varchar,Cheque_Date,101),'{1}')<=0 and DATEDIFF(d,convert(varchar,Cheque_Date,101),'{2}')>=0
and AccountNo in (select AccountNo from tbl_AccountBankAccount where ID={5}) and chkDepositeDate is  null 
and a.Bank_Name in (select BankName from  tbl_accountBankList where ID={3}) and a.Bill_EntryNo=b.Bill_Id
union all
select  AccountNo as AccountNo,convert(varchar(50),Cheque_Date,103) as TransactionDate ,   b.Particulars   as 'Discriptions' ,(case when Cheque_Amount='0' then UPI_Amount else  Cheque_Amount end) as Amount,
isnull(null,'1') as TransactionType,ISNULL(null,'2') AS paymentmode, (case when Is_Cheque_Cash=7 then Refrence_No else Convert(varchar(max),ChequeNo) end) as ChequeNo,null as Date,a.Created_On  as 'Created_On',null as totalamountpp,chkDepositeDate,
datepart(year,convert(datetime, Cheque_Date, 103)) as ranjeet,datepart(month,convert(datetime, Cheque_Date, 103)) as ranjeet1 ,datepart(day,convert(datetime, Cheque_Date, 103)) as ranjeet2 
from tblSalePaymentEntry a, tblsalesentry b where  DATEDIFF(d,convert(varchar,Cheque_Date,101),'{1}')<=0 and DATEDIFF(d,convert(varchar,Cheque_Date,101),'{2}')>=0
and AccountNo in (select AccountNo from tbl_AccountBankAccount where ID={5}) and chkDepositeDate is  null 
and Bank_Name in (select BankName from  tbl_accountBankList where ID={3}) and a.Bill_EntryNo=b.Bill_Id
union all
select distinct a.AccountNo as AccountNo,convert(varchar(50),Cheque_Date,103) as TransactionDate ,  'GST Payment'    as 'Discriptions' ,Total as Amount,
Is_Cheque_Cash as TransactionType,Is_Cheque_Cash AS paymentmode, convert(nvarchar(50),ChequeNo_RefrenceID) as ChequeNo,null as Date,a.Created_On  as 'Created_On',null as totalamountpp,chkDepositeDate,
datepart(year,convert(datetime, Cheque_Date, 103)) as ranjeet,datepart(month,convert(datetime, Cheque_Date, 103)) as ranjeet1 ,datepart(day,convert(datetime, Cheque_Date, 103)) as ranjeet2 
from TblGSTPaymentEntry a, tblsalesentry b where  DATEDIFF(d,convert(varchar,Cheque_Date,101),'{1}')<=0 and DATEDIFF(d,convert(varchar,Cheque_Date,101),'{2}')>=0
and AccountNo in (select AccountNo from tbl_AccountBankAccount where ID={5}) and chkDepositeDate is  null 
and Bank_Name in (select BankName from  tbl_accountBankList where ID={3}) and a.id=b.GST_ID and a.Acadamic_Year=b.Acadamic_Year

union all
select b.AccountNo,Loandate COLLATE DATABASE_DEFAULT  as TransactionDate ,   a.Address   as 'Discriptions' ,LoanAmount as Amount,
Is_Cheque_Cash as TransactionType,Is_Cheque_Cash  as TransactionMode, convert(nvarchar(50),ChequeNo_Transaction) as ChequeNo,null as Date,a.Created_On  as 'Created_On',null as totalamountpp,a.chkDepositeDate,
datepart(year,convert(datetime, Loandate, 103)) as ranjeet,datepart(month,convert(datetime, Loandate, 103)) as ranjeet1 ,datepart(day,convert(datetime, Loandate, 103)) as ranjeet2 
from tblLoanAccountMaster a,tbl_AccountBankAccount b where  DATEDIFF(d,convert(datetime,Loandate,103),'{1}')<=0 and DATEDIFF(d,convert(datetime,Loandate,103),'{2}')>=0 
and a.AccountNo in (select AccountNo from tbl_AccountBankAccount where ID={5})
and  (a.chkDepositeDate =''  or a.chkDepositeDate is  null )
and a.BankId='{3}'  and a.Branch='{4}'  and a.AccountNo=b.AccountNo  and a.BankId=b.BankId
and a.Branch=b.Branch

union all
select b.AccountNo,Loandate COLLATE DATABASE_DEFAULT  as TransactionDate ,   a.Address   as 'Discriptions' ,LoanAmount as Amount,
isnull(null,'1') as TransactionType,(Case when Is_Cheque_Cash=5 then 4 else 5 end) AS paymentmode, convert(nvarchar(50),ChequeNo_Transaction) as ChequeNo,null as Date,a.Created_On  as 'Created_On',null as totalamountpp,a.chkDepositeDate,
datepart(year,convert(datetime, Loandate, 103)) as ranjeet,datepart(month,convert(datetime, Loandate, 103)) as ranjeet1 ,datepart(day,convert(datetime, Loandate, 103)) as ranjeet2 
from tblLoanAccountIncomeMaster a,tbl_AccountBankAccount b where  DATEDIFF(d,convert(datetime,Loandate,103),'{1}')<=0 and DATEDIFF(d,convert(datetime,Loandate,103),'{2}')>=0 
and a.AccountNo in (select AccountNo from tbl_AccountBankAccount where ID={5})
and  (a.chkDepositeDate =''  or a.chkDepositeDate is  null )
and a.BankId='{3}'  and a.Branch='{4}'  and a.AccountNo=b.AccountNo  and a.BankId=b.BankId
and a.Branch=b.Branch

order by ranjeet,ranjeet1,ranjeet2,Created_On asc 

", Convert.ToInt32(HttpContext.Current.Session["Year"]), startdate, enddate, BankId, BranchId, AccountId);
                dt = operation.GetTable4Command(qry);



            }
        }

        else
        {

            if (staretdate12.Date < datestart.Date)
            {
                string previousStartdate = operation.ExecuteScalar4Command(string.Format(@"select DateOfOpening from tbl_AccountBankAccount where ID={0}", AccountId));
                //datestart = DateTime.ParseExact(previousStartdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                //previousStartdate = datestart.ToString("MM/dd/yyyy");
                string previousEndDate1 = "";
                DateTime time = new DateTime();
                previousEndDate1 = operation.ExecuteScalar4Command(string.Format(@"select DATEADD(DD,-1, '{0}') from tbl_AccountTransaction where AccountId={2} ", startdate, enddate, AccountId, BankId, BranchId));
                previousEndDate1 = operation.ExecuteScalar4Command(string.Format(@"select  DATEADD(DD,-1, '{0}')  from tblExpenditure_Entry where Account in(select AccountNo from tbl_AccountBankAccount where Id={2} )", startdate, enddate, AccountId, BankId, BranchId));

                if (previousEndDate1 != "")
                {
                    time = DateTime.Parse(Convert.ToString(previousEndDate1));
                }
                var previousEndDate = Convert.ToString(time.ToString("MM/dd/yyyy"));
                string mainbalance = "";
                string creditbalance = "";
                string creditbalance1 = "";
                string debitbalance = "";
                string expencebalance = "";
                string creditbalance2 = "";
                mainbalance = operation.ExecuteScalar4Command(string.Format(@"select MainBalance  from tbl_AccountBankAccount  where ID={2} and BankId={0} and Branch={1}", BankId, BranchId, AccountId));
                creditbalance = operation.ExecuteScalar4Command(string.Format(@" select ISNULL(sum(convert(float,Amount)),0) from tbl_AccountTransaction where  TransactionType=1 and AccountId={4} and   
     DATEDIFF(d,convert(varchar,TransactionDate,101),'{0}')<=0 and DATEDIFF(d,convert(varchar,TransactionDate,101),'{1}')>=0", previousStartdate, previousEndDate, BankId, BranchId, AccountId));

                //Total Income Amount of Donation
                creditbalance1 = operation.ExecuteScalar4Command(string.Format(@" select ISNULL(sum(convert(float,Amount)),0) from DonationPaymet_Entry where  AccountNo in (select AccountNo from tbl_AccountBankAccount where ID={4}) and   
     DATEDIFF(d,convert(varchar,Expenditure_Date,101),'{0}')<=0 and DATEDIFF(d,convert(varchar,Expenditure_Date,101),'{1}')>=0", previousStartdate, previousEndDate, BankId, BranchId, AccountId));



                //Total Deposite Amount of tblBankIntrestEntry
                creditbalance2 = operation.ExecuteScalar4Command(string.Format(@" select ISNULL(sum(convert(float,Amount)),0) from tblBankIntrestEntry where  AccountNo in (select AccountNo from tbl_AccountBankAccount where ID={4}) and   
      DATEDIFF(d,convert(datetime,Intrest_Date,103),'{0}')<=0 and DATEDIFF(d,convert(datetime,Intrest_Date,103),'{1}')>=0 ", previousStartdate, previousEndDate, BankId, BranchId, AccountId));



                debitbalance = operation.ExecuteScalar4Command(string.Format(@" select ISNULL(sum(convert(float,Amount)),0) from tbl_AccountTransaction where  TransactionType!=1 and AccountId={4} and  
     DATEDIFF(d,convert(varchar,TransactionDate,101),'{0}')<=0 and DATEDIFF(d,convert(varchar,TransactionDate,101),'{1}')>=0", previousStartdate, previousEndDate, BankId, BranchId, AccountId));

                expencebalance = operation.ExecuteScalar4Command(string.Format(@" select ISNULL(sum(convert(float,Amount)),0) from  tblExpenditure_Entry where Acadmic_year={5} and account in (select AccountNo from tbl_accountbankaccount where ID={4} ) and
     DATEDIFF(d,convert(datetime,Expenditure_Date,103),'{0}')<=0 and DATEDIFF(d,convert(datetime,Expenditure_Date,103),'{1}')>=0  ", previousStartdate, previousEndDate, BankId, BranchId, AccountId, Convert.ToInt32(HttpContext.Current.Session["Year"])));

                //------------------------------------------------------------

                // -
                string LoanExpense = operation.ExecuteScalar4Command(string.Format(@" select ISNULL(sum(convert(float,ReceivedAmount)),0) from  tblLoanaaccountentry where  AccountNumber in (select AccountNo from tbl_accountbankaccount where ID={4} ) and
     DATEDIFF(d,convert(datetime,Date,103),'{0}')<=0 and DATEDIFF(d,convert(datetime,Date,103),'{1}')>=0  ", previousStartdate, previousEndDate, BankId, BranchId, AccountId));

                // +
                string LoanIncome = operation.ExecuteScalar4Command(string.Format(@" select ISNULL(sum(convert(float,ReceivedAmount)),0) from  tblLoanAccountIncomeentry where AccountNumber in (select AccountNo from tbl_accountbankaccount where ID={4} ) and
     DATEDIFF(d,convert(datetime,Date,103),'{0}')<=0 and DATEDIFF(d,convert(datetime,Date,103),'{1}')>=0  ", previousStartdate, previousEndDate, BankId, BranchId, AccountId));

                // -
                string BillEntry = operation.ExecuteScalar4Command(string.Format(@" select ISNULL(sum(convert(float,Cheque_Amount)),0) from  tblPaymentEntry where AccountNo in (select AccountNo from tbl_accountbankaccount where ID={4} ) and
  DATEDIFF(d,convert(varchar,Cheque_Date,101),'{0}')<=0 and DATEDIFF(d,convert(varchar,Cheque_Date,101),'{1}')>=0 ", previousStartdate, previousEndDate, BankId, BranchId, AccountId));

                // +
                string SaleEntry = operation.ExecuteScalar4Command(string.Format(@" select ISNULL(sum(convert(float,Cheque_Amount)),0) from  tblSalePaymentEntry where AccountNo in (select AccountNo from tbl_accountbankaccount where ID={4} ) and
  DATEDIFF(d,convert(varchar,Cheque_Date,101),'{0}')<=0 and DATEDIFF(d,convert(varchar,Cheque_Date,101),'{1}')>=0 ", previousStartdate, previousEndDate, BankId, BranchId, AccountId));


                Decimal TotalPreviousBalacne = Convert.ToDecimal(mainbalance) + Convert.ToDecimal(creditbalance) + Convert.ToDecimal(creditbalance1) + Convert.ToDecimal(LoanIncome) + Convert.ToDecimal(SaleEntry);
                Decimal TotalPreviousBalacne1 = Convert.ToDecimal(debitbalance) + Convert.ToDecimal(expencebalance) + Convert.ToDecimal(LoanExpense) + Convert.ToDecimal(BillEntry);
                TotalPreviousBalacne2 = Convert.ToDecimal(TotalPreviousBalacne) - Convert.ToDecimal(TotalPreviousBalacne1);




                qry = string.Format(@"
      SELECT  distinct  AccountNo, CONVERT(VARCHAR(50), TransactionDate, 103) AS 'TransactionDate',--c.PettyCashType 
Description as SectionName, Amount, 
a.TransactionType, a.TransactionMode, convert(nvarchar(50),ChequeNo) ChequeNo, ChequeDate Date, a.createdon as 'Created_On',null as totalamountpp,a.chkDepositeDate,
datepart(year,TransactionDate) as ranjeet,datepart(month,TransactionDate) as ranjeet1 ,datepart(day,TransactionDate) as ranjeet2
FROM tbl_AccountTransaction a,tbl_AccountBankAccount b,tbl_PettyCashEntry c
where Acadmic_year={0} and  DATEDIFF(d,convert(varchar (50),a.TransactionDate,101),'{1}')<=0 and DATEDIFF(d,convert(varchar (50),a.TransactionDate,101),'{2}')>=0  AND b.BankId ={3}
  AND BranchId = '{4}'  AND a.AccountId =b.id  AND AccountId = {5} and a.BankId=b.BankId and a.BranchId=b.Branch and a.chkDepositeDate is not null  and a.SectionName=convert(varchar,c.ID)
union all 
select AccountNo ,Expenditure_Date,Discriptions COLLATE DATABASE_DEFAULT as  Discriptions,Amount, case when Payement_Type=1 then 1 
 when Payement_Type=2 then 1 when Payement_Type=3 then 1 when Payement_Type=4 then 1 end Payement_Type,null as TransactionMode,convert(nvarchar(50),Cheque_No) ChequeNo,cheque_date,Created_on as 'Created_On',null as totalamountpp,chkDepositeDate,
 datepart(year,convert(datetime, Expenditure_Date, 103)) as ranjeet,datepart(month,convert(datetime, Expenditure_Date, 103)) as ranjeet1 ,
datepart(day,convert(datetime, Expenditure_Date, 103)) as ranjeet2  from DonationPaymet_Entry where AccountNo in (select AccountNo from tbl_AccountBankAccount where ID={5})
and DATEDIFF(d,convert(datetime,Expenditure_Date,103),'{1}')<=0 and DATEDIFF(d,convert(datetime,Expenditure_Date,103),'{2}')>=0 and chkDepositeDate is not null  
union all
select distinct c.AccountNo  as AccountNo,Expenditure_Date AS 'TransactionDate',--d.PettyCashType 
Discriptions as Discriptions, a.Amount,(case when Payement_Type=31 then '5' else null end) as TransactionType
,(case when Payement_Type=31 then '5' else null end) as TransactionMode ,convert(nvarchar(50),Cheque_No)  COLLATE DATABASE_DEFAULT  as 'ChequeNo' ,cheque_date date, a.CreatedOn as 'Created_On',null as totalamountpp,a.chkDepositeDate,datepart(year,convert(datetime, Expenditure_Date, 103)) as ranjeet,datepart(month,convert(datetime, Expenditure_Date, 103)) as ranjeet1 ,
datepart(day,convert(datetime, Expenditure_Date, 103)) as ranjeet2 
from tblExpenditure_Entry a, tblExpenditureMaster b ,tbl_AccountBankAccount c,tbl_PettyCashEntry d  where account is not null and Acadmic_year={0} and a.AccountHolderName= '{5}' --and account='{5}' 
and  DATEDIFF(d,convert(varchar,a.CreatedOn,101),'{1}')<=0 and DATEDIFF(d,convert(varchar,a.CreatedOn,101),'{2}')>=0 and  
  b.Expenditure_Code=a.Expenditure_type and a.chkDepositeDate is not  null --and a.account=c.Id and a.AccountHolderName=d.Id 
and a.AccountHolderName=c.AccountHolderName
and a.AccountHolderName=d.AccountHolderName
  union all
select    b.AccountNo,Intrest_Date COLLATE DATABASE_DEFAULT  as TransactionDate ,   Discriptions   as 'Discriptions' ,Amount,
isnull(null,'1') as TransactionType,isnull(null,'-1')  as TransactionMode, isnull(null,'-') as ChequeNo,null as Date,a.Created_On  as 'Created_On',null as totalamountpp,a.chkDepositeDate,
datepart(year,convert(datetime, Intrest_Date, 103)) as ranjeet,datepart(month,convert(datetime, Intrest_Date, 103)) as ranjeet1 ,datepart(day,convert(datetime, Intrest_Date, 103)) as ranjeet2 
from tblBankIntrestEntry a,tbl_AccountBankAccount b where  DATEDIFF(d,convert(datetime,Intrest_Date,103),'{1}')<=0 and DATEDIFF(d,convert(datetime,Intrest_Date,103),'{2}')>=0 
and a.AccountNo='{5}' and  a.chkDepositeDate is not null
and a.BankName='{3}' and a.Branch='{4}' and a.AccountNo=b.Id 
union all 

select   b.AccountNo as AccountNo,Date as TransactionDate ,  c.PettyCashType +'/'+ Description   as 'Discriptions' ,ReceivedAmount as Amount,
isnull(null,'1') as TransactionType,(Case when PaymentMode=5 then 4 else 5 end) AS paymentmode, ChequeNo as ChequeNo,null as Date,a.Created_On  as 'Created_On',null as totalamountpp,a.chkDepositeDate,
datepart(year,convert(datetime, Date, 103)) as ranjeet,datepart(month,convert(datetime, Date, 103)) as ranjeet1 ,datepart(day,convert(datetime, Date, 103)) as ranjeet2 
from tblLoanaaccountentry a, tbl_AccountBankAccount b, tbl_PettyCashEntry c where  DATEDIFF(d,convert(datetime,Date,103),'{1}')<=0 and DATEDIFF(d,convert(datetime,Date,103),'{2}')>=0 
and AccountNumber in (select AccountNo from tbl_AccountBankAccount where ID='{5}')  and  a.chkDepositeDate is not null and a.BankName='{3}'  and a.Branch='{4}'  and a.AccountNumber=b.AccountNo  and b.AccountHolderName=c.AccountHolderName and a.BankName=b.BankId and a.Branch=b.Branch --and a.AccountHolderName=c.ID 
union all 
select   b.AccountNo as AccountNo,Date as TransactionDate ,   c.PettyCashType +'/'+ Description   as 'Discriptions' ,ReceivedAmount as Amount,
PaymentMode as TransactionType,PaymentMode as TransactionMode, ChequeNo as ChequeNo,null as Date,a.Created_On  as 'Created_On',null as totalamountpp,a.chkDepositeDate,
datepart(year,convert(datetime, Date, 103)) as ranjeet,datepart(month,convert(datetime, Date, 103)) as ranjeet1 ,datepart(day,convert(datetime, Date, 103)) as ranjeet2 
from tblLoanAccountIncomeentry  a, tbl_AccountBankAccount b, tbl_PettyCashEntry c where  DATEDIFF(d,convert(datetime,Date,103),'{1}')<=0 and DATEDIFF(d,convert(datetime,Date,103),'{2}')>=0 
and AccountNumber in (select AccountNo from tbl_AccountBankAccount where ID='{5}') and  a.chkDepositeDate is not null and a.BankName='{3}'  and a.Branch='{4}' and a.AccountNumber=b.AccountNo  and b.AccountHolderName=c.AccountHolderName and a.BankName=b.BankId and a.Branch=b.Branch --and a.AccountHolderName=c.ID 

union all
select  AccountNo as AccountNo,convert(varchar(50),Cheque_Date,103) as TransactionDate ,   b.Particulars   as 'Discriptions' ,(case when Cheque_Amount='0' then Ecs_Amount else  Cheque_Amount end) as Amount,
Is_Cheque_Cash as TransactionType,Is_Cheque_Cash AS TransactionMode, convert(nvarchar(50),ChequeNo) as ChequeNo,null as Date,a.Created_On  as 'Created_On',null as totalamountpp,chkDepositeDate,
datepart(year,convert(datetime, Cheque_Date, 103)) as ranjeet,datepart(month,convert(datetime, Cheque_Date, 103)) as ranjeet1 ,datepart(day,convert(datetime, Cheque_Date, 103)) as ranjeet2 
from tblPaymentEntry a, tblBillEntry b where  DATEDIFF(d,convert(varchar,Cheque_Date,101),'{1}')<=0 and DATEDIFF(d,convert(varchar,Cheque_Date,101),'{2}')>=0
and AccountNo in (select AccountNo from tbl_AccountBankAccount where ID={5}) and chkDepositeDate is  not null 
and Bank_Name in (select BankName from  tbl_accountBankList where ID={3}) and a.Bill_EntryNo=b.Bill_Id
union all
select  AccountNo as AccountNo,convert(varchar(50),Cheque_Date,103) as TransactionDate ,   b.Particulars   as 'Discriptions' ,(case when Cheque_Amount='0' then UPI_Amount else  Cheque_Amount end) as Amount,
isnull(null,'1') as TransactionType,ISNULL(null,'2') AS paymentmode, convert(nvarchar(50),ChequeNo) as ChequeNo,null as Date,a.Created_On  as 'Created_On',null as totalamountpp,chkDepositeDate,
datepart(year,convert(datetime, Cheque_Date, 103)) as ranjeet,datepart(month,convert(datetime, Cheque_Date, 103)) as ranjeet1 ,datepart(day,convert(datetime, Cheque_Date, 103)) as ranjeet2 
from tblSalePaymentEntry a, tblsalesentry b where  DATEDIFF(d,convert(varchar,Cheque_Date,101),'{1}')<=0 and DATEDIFF(d,convert(varchar,Cheque_Date,101),'{2}')>=0
and AccountNo in (select AccountNo from tbl_AccountBankAccount where ID={5}) and chkDepositeDate is not null 
and Bank_Name in (select BankName from  tbl_accountBankList where ID={3}) and a.Bill_EntryNo=b.Bill_Id

union all
select distinct a.AccountNo as AccountNo,convert(varchar(50),Cheque_Date,103) as TransactionDate ,  'GST Payment'    as 'Discriptions' ,Total as Amount,
Is_Cheque_Cash as TransactionType,Is_Cheque_Cash AS paymentmode, convert(nvarchar(50),ChequeNo_RefrenceID) as ChequeNo,null as Date,a.Created_On  as 'Created_On',null as totalamountpp,chkDepositeDate,
datepart(year,convert(datetime, Cheque_Date, 103)) as ranjeet,datepart(month,convert(datetime, Cheque_Date, 103)) as ranjeet1 ,datepart(day,convert(datetime, Cheque_Date, 103)) as ranjeet2 
from TblGSTPaymentEntry a, tblsalesentry b where  DATEDIFF(d,convert(varchar,Cheque_Date,101),'{1}')<=0 and DATEDIFF(d,convert(varchar,Cheque_Date,101),'{2}')>=0
and AccountNo in (select AccountNo from tbl_AccountBankAccount where ID={5}) and chkDepositeDate is not null 
and Bank_Name in (select BankName from  tbl_accountBankList where ID={3}) and a.id=b.GST_ID and a.Acadamic_Year=b.Acadamic_Year



union all
select b.AccountNo,Loandate COLLATE DATABASE_DEFAULT  as TransactionDate ,   a.Address   as 'Discriptions' ,LoanAmount as Amount,
Is_Cheque_Cash as TransactionType,Is_Cheque_Cash  as TransactionMode, convert(nvarchar(50),ChequeNo_Transaction) as ChequeNo,null as Date,a.Created_On  as 'Created_On',null as totalamountpp,a.chkDepositeDate,
datepart(year,convert(datetime, Loandate, 103)) as ranjeet,datepart(month,convert(datetime, Loandate, 103)) as ranjeet1 ,datepart(day,convert(datetime, Loandate, 103)) as ranjeet2 
from tblLoanAccountMaster a,tbl_AccountBankAccount b where  DATEDIFF(d,convert(datetime,Loandate,103),'{1}')<=0 and DATEDIFF(d,convert(datetime,Loandate,103),'{2}')>=0 
and a.AccountNo in (select AccountNo from tbl_AccountBankAccount where ID={5})
and  a.chkDepositeDate is not null 
and a.BankId='{3}'  and a.Branch='{4}'  and a.AccountNo=b.AccountNo  and a.BankId=b.BankId
and a.Branch=b.Branch

union all
select b.AccountNo,Loandate COLLATE DATABASE_DEFAULT  as TransactionDate ,   a.Address   as 'Discriptions' ,LoanAmount as Amount,
isnull(null,'1') as TransactionType,(Case when Is_Cheque_Cash=5 then 4 else 5 end) AS paymentmode, convert(nvarchar(50),ChequeNo_Transaction) as ChequeNo,null as Date,a.Created_On  as 'Created_On',null as totalamountpp,a.chkDepositeDate,
datepart(year,convert(datetime, Loandate, 103)) as ranjeet,datepart(month,convert(datetime, Loandate, 103)) as ranjeet1 ,datepart(day,convert(datetime, Loandate, 103)) as ranjeet2 
from tblLoanAccountIncomeMaster a,tbl_AccountBankAccount b where  DATEDIFF(d,convert(datetime,Loandate,103),'{1}')<=0 and DATEDIFF(d,convert(datetime,Loandate,103),'{2}')>=0 
and a.AccountNo in (select AccountNo from tbl_AccountBankAccount where ID={5})
and  a.chkDepositeDate is not null 
and a.BankId='{3}'  and a.Branch='{4}'  and a.AccountNo=b.AccountNo  and a.BankId=b.BankId
and a.Branch=b.Branch

order by ranjeet,ranjeet1,ranjeet2,Created_On asc 




", Convert.ToInt32(HttpContext.Current.Session["Year"]), startdate, enddate, BankId, BranchId, AccountId, TotalPreviousBalacne2);

                dt = operation.GetTable4Command(qry);
                if (dt.Rows.Count > 0)
                {
                    Decimal sum = Convert.ToDecimal(TotalPreviousBalacne2);
                    (dt.Rows[0]["totalamountpp"]) = Convert.ToDecimal(TotalPreviousBalacne2);
                }
                //Decimal sum = Convert.ToDecimal(TotalPreviousBalacne2);
                //dt.Rows[0]["totalamountpp"] = sum;
            }
            #region update
            else
            {

                qry = string.Format(@"
      SELECT  distinct AccountNo, CONVERT(VARCHAR(50), TransactionDate, 103) AS 'TransactionDate', -- c.PettyCashType
Description as SectionName, Amount, 
a.TransactionType, a.TransactionMode, convert(nvarchar(50),ChequeNo) ChequeNo, ChequeDate Date, a.createdon as 'Created_On',null as totalamountpp,a.chkDepositeDate,
datepart(year,TransactionDate) as ranjeet,datepart(month,TransactionDate) as ranjeet1 ,datepart(day,TransactionDate) as ranjeet2  
FROM tbl_AccountTransaction a,tbl_AccountBankAccount b,tbl_PettyCashEntry c
where Acadmic_year={0} and  DATEDIFF(d,convert(varchar (50),a.TransactionDate,101),'{1}')<=0 and DATEDIFF(d,convert(varchar (50),a.TransactionDate,101),'{2}')>=0  AND b.BankId ={3}
 AND BranchId = '{4}'  AND a.AccountId =b.id  AND AccountId = {5} and a.BankId=b.BankId and a.BranchId=b.Branch and a.chkDepositeDate is not  null   and a.SectionName=convert(varchar,c.ID)
union all 
  select AccountNo,Expenditure_Date,Discriptions COLLATE DATABASE_DEFAULT as  Discriptions,Amount, case when Payement_Type=1 then 1 
when Payement_Type=2 then 1 when Payement_Type=3 then 1 when Payement_Type=4 then 1 end Payement_Type,null as TransactionMode, 
convert(nvarchar(50),Cheque_No) ChequeNo,cheque_date,Created_on as 'Created_On',null as totalamountpp,chkDepositeDate,
 datepart(year,convert(datetime, Expenditure_Date, 103)) as ranjeet,datepart(month,convert(datetime, Expenditure_Date, 103)) as ranjeet1 ,
datepart(day,convert(datetime, Expenditure_Date, 103)) as ranjeet2  from DonationPaymet_Entry where AccountNo in (select AccountNo from tbl_AccountBankAccount where ID={5})
and  DATEDIFF(d,convert(varchar,Created_on,101),'{1}')<=0 and DATEDIFF(d,convert(varchar,Created_on,101),'{2}')>=0 and chkDepositeDate is not  null 
union all 
select   AccountNo as  AccountNo,DateOfOpening COLLATE DATABASE_DEFAULT as 'TransactionDate',
isnull(null,'OPENING BALANCE') as [Description],MainBalance as  Amount, TransactionType as TransactionType, isnull(null,'-1') as TransactionMode,
isnull(null,'-') as ChequeNo, null as date,Created_On as 'Created_On',null as totalamountpp,chkDepositeDate,datepart(year,DateOfOpening) as ranjeet,datepart(month,DateOfOpening) as ranjeet1 ,datepart(day,DateOfOpening) as ranjeet2 
from tbl_AccountBankAccount  where Id={5} and chkDepositeDate is not null
union all 
select distinct c.AccountNo  as AccountNo,Expenditure_Date AS 'TransactionDate',--d.PettyCashType 
Discriptions as Discriptions, a.Amount,(case when Payement_Type=31 then '5' else null end) as TransactionType
,(case when Payement_Type=31 then '5' else null end) as TransactionMode ,convert(nvarchar(50),Cheque_No)  COLLATE DATABASE_DEFAULT  as 'ChequeNo' ,cheque_date date, a.CreatedOn as 'Created_On',null as totalamountpp,a.chkDepositeDate,datepart(year,convert(datetime, Expenditure_Date, 103)) as ranjeet,datepart(month,convert(datetime, Expenditure_Date, 103)) as ranjeet1 ,
datepart(day,convert(datetime, Expenditure_Date, 103)) as ranjeet2 
from tblExpenditure_Entry a, tblExpenditureMaster b ,tbl_AccountBankAccount c,tbl_PettyCashEntry d  where account is not null and Acadmic_year={0} and a.AccountHolderName='{5}' --and account='{5}' 
and  DATEDIFF(d,convert(varchar,a.CreatedOn,101),'{1}')<=0 and DATEDIFF(d,convert(varchar,a.CreatedOn,101),'{2}')>=0 and  
  b.Expenditure_Code=a.Expenditure_type and a.chkDepositeDate is not  null --and a.account=c.Id and a.AccountHolderName=d.Id 
and a.AccountHolderName=c.AccountHolderName
and a.AccountHolderName=d.AccountHolderName
  union all
select    b.AccountNo,Intrest_Date COLLATE DATABASE_DEFAULT  as TransactionDate ,   Discriptions   as 'Discriptions' ,Amount,
isnull(null,'1') as TransactionType,isnull(null,'-1')  as TransactionMode, isnull(null,'-') as ChequeNo,null as Date,a.Created_On  as 'Created_On',null as totalamountpp,a.chkDepositeDate,
datepart(year,convert(datetime, Intrest_Date, 103)) as ranjeet,datepart(month,convert(datetime, Intrest_Date, 103)) as ranjeet1 ,datepart(day,convert(datetime, Intrest_Date, 103)) as ranjeet2 
from tblBankIntrestEntry a,tbl_AccountBankAccount b where  DATEDIFF(d,convert(datetime,Intrest_Date,103),'{1}')<=0 and DATEDIFF(d,convert(datetime,Intrest_Date,103),'{2}')>=0 
and a.AccountNo='{5}' and  a.chkDepositeDate is not null
and a.BankName='{3}' and a.Branch='{4}' and a.AccountNo=b.Id 
union all

select   b.AccountNo as AccountNo,Date as TransactionDate ,  c.PettyCashType +'/'+ Description   as 'Discriptions' ,ReceivedAmount as Amount,
isnull(null,'1') as TransactionType,(Case when PaymentMode=5 then 4 else 5 end) AS paymentmode, ChequeNo as ChequeNo,null as Date,a.Created_On  as 'Created_On',null as totalamountpp,a.chkDepositeDate,
datepart(year,convert(datetime, Date, 103)) as ranjeet,datepart(month,convert(datetime, Date, 103)) as ranjeet1 ,datepart(day,convert(datetime, Date, 103)) as ranjeet2 
from tblLoanaaccountentry a, tbl_AccountBankAccount b, tbl_PettyCashEntry c where  DATEDIFF(d,convert(datetime,Date,103),'{1}')<=0 and DATEDIFF(d,convert(datetime,Date,103),'{2}')>=0 
and AccountNumber in (select AccountNo from tbl_AccountBankAccount where ID='{5}')  and  a.chkDepositeDate is not  null and a.BankName='{3}'  and a.Branch='{4}'  and a.AccountNumber=b.AccountNo  and b.AccountHolderName=c.AccountHolderName and a.BankName=b.BankId and a.Branch=b.Branch --and a.AccountHolderName=c.ID 
union all 
select   b.AccountNo as AccountNo,Date as TransactionDate ,   c.PettyCashType +'/'+ Description   as 'Discriptions' ,ReceivedAmount as Amount,
PaymentMode as TransactionType,PaymentMode as TransactionMode, ChequeNo as ChequeNo,null as Date,a.Created_On  as 'Created_On',null as totalamountpp,a.chkDepositeDate,
datepart(year,convert(datetime, Date, 103)) as ranjeet,datepart(month,convert(datetime, Date, 103)) as ranjeet1 ,datepart(day,convert(datetime, Date, 103)) as ranjeet2 
from tblLoanAccountIncomeentry  a, tbl_AccountBankAccount b, tbl_PettyCashEntry c where  DATEDIFF(d,convert(datetime,Date,103),'{1}')<=0 and DATEDIFF(d,convert(datetime,Date,103),'{2}')>=0 
and AccountNumber in (select AccountNo from tbl_AccountBankAccount where ID='{5}') and  a.chkDepositeDate is not null and a.BankName='{3}'  and a.Branch='{4}' and a.AccountNumber=b.AccountNo  and b.AccountHolderName=c.AccountHolderName and a.BankName=b.BankId and a.Branch=b.Branch --and a.AccountHolderName=c.ID 
union all

select  AccountNo as AccountNo,convert(varchar(50),Cheque_Date,103) as TransactionDate ,   b.Particulars   as 'Discriptions' ,(case when Cheque_Amount='0' then Ecs_Amount else  Cheque_Amount end) as Amount,
Is_Cheque_Cash as TransactionType,Is_Cheque_Cash AS TransactionMode, convert(nvarchar(50),ChequeNo) as ChequeNo,null as Date,a.Created_On  as 'Created_On',null as totalamountpp,chkDepositeDate,
datepart(year,convert(datetime, Cheque_Date, 103)) as ranjeet,datepart(month,convert(datetime, Cheque_Date, 103)) as ranjeet1 ,datepart(day,convert(datetime, Cheque_Date, 103)) as ranjeet2 
from tblPaymentEntry a, tblBillEntry b where  DATEDIFF(d,convert(varchar,Cheque_Date,101),'{1}')<=0 and DATEDIFF(d,convert(varchar,Cheque_Date,101),'{2}')>=0
and AccountNo in (select AccountNo from tbl_AccountBankAccount where ID={5}) and chkDepositeDate is  not null 
and Bank_Name in (select BankName from  tbl_accountBankList where ID={3}) and a.Bill_EntryNo=b.Bill_Id
union all
select  AccountNo as AccountNo,convert(varchar(50),Cheque_Date,103) as TransactionDate ,   b.Particulars   as 'Discriptions' ,(case when Cheque_Amount='0' then UPI_Amount else  Cheque_Amount end) as Amount,
isnull(null,'1') as TransactionType,ISNULL(null,'2') AS paymentmode, convert(nvarchar(50),ChequeNo) as ChequeNo,null as Date,a.Created_On  as 'Created_On',null as totalamountpp,chkDepositeDate,
datepart(year,convert(datetime, Cheque_Date, 103)) as ranjeet,datepart(month,convert(datetime, Cheque_Date, 103)) as ranjeet1 ,datepart(day,convert(datetime, Cheque_Date, 103)) as ranjeet2 
from tblSalePaymentEntry a, tblsalesentry b where  DATEDIFF(d,convert(varchar,Cheque_Date,101),'{1}')<=0 and DATEDIFF(d,convert(varchar,Cheque_Date,101),'{2}')>=0
and AccountNo in (select AccountNo from tbl_AccountBankAccount where ID={5}) and chkDepositeDate is not  null 
and Bank_Name in (select BankName from  tbl_accountBankList where ID={3}) and a.Bill_EntryNo=b.Bill_Id

union all

select distinct a.AccountNo as AccountNo,convert(varchar(50),Cheque_Date,103) as TransactionDate ,  'GST Payment'    as 'Discriptions' ,Total as Amount,
Is_Cheque_Cash as TransactionType,Is_Cheque_Cash AS paymentmode, convert(nvarchar(50),ChequeNo_RefrenceID) as ChequeNo,null as Date,a.Created_On  as 'Created_On',null as totalamountpp,chkDepositeDate,
datepart(year,convert(datetime, Cheque_Date, 103)) as ranjeet,datepart(month,convert(datetime, Cheque_Date, 103)) as ranjeet1 ,datepart(day,convert(datetime, Cheque_Date, 103)) as ranjeet2 
from TblGSTPaymentEntry a, tblsalesentry b where  DATEDIFF(d,convert(varchar,Cheque_Date,101),'{1}')<=0 and DATEDIFF(d,convert(varchar,Cheque_Date,101),'{2}')>=0
and AccountNo in (select AccountNo from tbl_AccountBankAccount where ID={5}) and chkDepositeDate is not null 
and Bank_Name in (select BankName from  tbl_accountBankList where ID={3}) and a.id=b.GST_ID and a.Acadamic_Year=b.Acadamic_Year


union all
select b.AccountNo,Loandate COLLATE DATABASE_DEFAULT  as TransactionDate ,   a.Address   as 'Discriptions' ,LoanAmount as Amount,
Is_Cheque_Cash as TransactionType,Is_Cheque_Cash  as TransactionMode, convert(nvarchar(50),ChequeNo_Transaction) as ChequeNo,null as Date,a.Created_On  as 'Created_On',null as totalamountpp,a.chkDepositeDate,
datepart(year,convert(datetime, Loandate, 103)) as ranjeet,datepart(month,convert(datetime, Loandate, 103)) as ranjeet1 ,datepart(day,convert(datetime, Loandate, 103)) as ranjeet2 
from tblLoanAccountMaster a,tbl_AccountBankAccount b where  DATEDIFF(d,convert(datetime,Loandate,103),'{1}')<=0 and DATEDIFF(d,convert(datetime,Loandate,103),'{2}')>=0 
and a.AccountNo in (select AccountNo from tbl_AccountBankAccount where ID={5})
and  a.chkDepositeDate is not null 
and a.BankId='{3}'  and a.Branch='{4}'  and a.AccountNo=b.AccountNo  and a.BankId=b.BankId
and a.Branch=b.Branch

union all
select b.AccountNo,Loandate COLLATE DATABASE_DEFAULT  as TransactionDate ,   a.Address   as 'Discriptions' ,LoanAmount as Amount,
isnull(null,'1') as TransactionType,(Case when Is_Cheque_Cash=5 then 4 else 5 end) AS paymentmode, convert(nvarchar(50),ChequeNo_Transaction) as ChequeNo,null as Date,a.Created_On  as 'Created_On',null as totalamountpp,a.chkDepositeDate,
datepart(year,convert(datetime, Loandate, 103)) as ranjeet,datepart(month,convert(datetime, Loandate, 103)) as ranjeet1 ,datepart(day,convert(datetime, Loandate, 103)) as ranjeet2 
from tblLoanAccountIncomeMaster a,tbl_AccountBankAccount b where  DATEDIFF(d,convert(datetime,Loandate,103),'{1}')<=0 and DATEDIFF(d,convert(datetime,Loandate,103),'{2}')>=0 
and a.AccountNo in (select AccountNo from tbl_AccountBankAccount where ID={5})
and  a.chkDepositeDate is not null 
and a.BankId='{3}'  and a.Branch='{4}'  and a.AccountNo=b.AccountNo  and a.BankId=b.BankId
and a.Branch=b.Branch

order by ranjeet,ranjeet1,ranjeet2,Created_On asc 
", Convert.ToInt32(HttpContext.Current.Session["Year"]), startdate, enddate, BankId, BranchId, AccountId);
                dt = operation.GetTable4Command(qry);
            }
            #endregion 

        }

        strResult = operation.ConvertDataTableTojSonString(dt);
        // bs.TermFee=Convert.ToString("Amount");
        //  bussiness.TermFee = Convert.ToDecimal(row["Term_Fee_I"]);
        data1 = dt.DefaultView.ToTable(true, "TransactionDate", "SectionName", "AccountNo", "ChequeNo", "TransactionType", "TransactionMode");
        HttpContext.Current.Session["dtmain"] = data1;

        return strResult;

    }


    [WebMethod]
    public static string InsertupdateMarkDetails(List<string> ilist)
    {
        string strResult = "", condition = "";
        OperationClass operationclass = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();

        // if (ilist[1]!='0')
        // {
        //   condition += "cheque_no='" + ilist[1] + "'";
        //}
        //ilist[7] = ilist[7] + ".00";

        ilist[7] = Convert.ToDecimal(ilist[7]).ToString();
        string ranjeet = operationclass.ExecuteScalar4Command(string.Format(@"select Id from tbl_AccountBankAccount where AccountNo='{0}' and Acadamic_Year={1}", ilist[2], Convert.ToInt32(HttpContext.Current.Session["year"])));
        string ranjeet1 = operationclass.ExecuteScalar4Command(string.Format(@"select ID from tbl_PettyCashEntry where PettyCashType='{0}' and  Acadamic_Year={1}", ilist[3], Convert.ToInt32(HttpContext.Current.Session["year"])));
        ilist[2] = ranjeet;
        ilist[3] = ranjeet1;


        try
        {
            string insertstatement = "";

            //            string chk = operationclass.ExecuteScalar4Command(string.Format(@"if exists(select * from tblExpenditure_Entry a, tblExpenditureMaster b 
            //where Expenditure_Date='{0}' and   cheque_no={1} and account='{2}' and 
            //AccountHolderName='{3}' and  a.Amount={4}  and a.Expenditure_Type=b.Expenditure_Code ) 
            //select 0  else select -3", ilist[0], ilist[1], ilist[2], ilist[3], ilist[7]));
            string chk = operationclass.ExecuteScalar4Command(string.Format(@"if exists(select * from tblExpenditure_Entry a, tblExpenditureMaster b 
where Expenditure_Date='{0}' and   cheque_no='{1}'  and a.AccountHolderName='{3}' and  a.Amount={4}  and a.Expenditure_Type=b.Expenditure_Code ) 
select 0  else select -3", ilist[0], ilist[1], ilist[2], ilist[3], ilist[7]));


            string chk1 = operationclass.ExecuteScalar4Command(string.Format(@"if exists(select * from DonationPaymet_Entry  where Expenditure_Date='{0}' and  cheque_no={1} and AccountNo=(select distinct AccountNo from tbl_accountbankaccount where id='{2}') --and  Discriptions='{3}' 
and amount={4}) select 1  else select -3", ilist[0], ilist[1], ilist[2], ilist[3], ilist[7]));


            string chk2 = operationclass.ExecuteScalar4Command(string.Format(@"if exists(select * from tblBankIntrestEntry  where Intrest_Date='{0}' and AccountNo='{2}' and amount={4}) select 2  else select -3", ilist[0], ilist[1], ilist[2], ilist[3], ilist[7]));

            string chk3 = operationclass.ExecuteScalar4Command(string.Format(@"if exists(select * from tblLoanaaccountentry  where Date='{0}' and AccountNumber in (select AccountNo from tbl_AccountBankAccount where ID='{2}') and ChequeNo={1} and   AccountHolderName='{3}' and ReceivedAmount={4}) select 3  else select -3", ilist[0], ilist[1], ilist[2], ilist[3], ilist[7]));

            string chkGiven3 = operationclass.ExecuteScalar4Command(string.Format(@"if exists(select * from tblLoanAccountMaster  where Date='{0}' and AccountNo in (select AccountNo from tbl_AccountBankAccount where ID='{2}') and ChequeNo_Transaction={1} and   AccountHolderName='{3}' and LoanAmount={4}) select 3  else select -3", ilist[0], ilist[1], ilist[2], ilist[3], ilist[7]));

            string chk4 = operationclass.ExecuteScalar4Command(string.Format(@"if exists(select * from tblLoanAccountIncomeentry  where Date='{0}' and AccountNumber in (select AccountNo from tbl_AccountBankAccount where ID='{2}') and ChequeNo={1} and   AccountHolderName='{3}' and ReceivedAmount={4}) select 4  else select -3", ilist[0], ilist[1], ilist[2], ilist[3], ilist[7]));

            string chkTake4 = operationclass.ExecuteScalar4Command(string.Format(@"if exists(select * from tblLoanAccountIncomeMaster  where Date='{0}' and AccountNo in (select AccountNo from tbl_AccountBankAccount where ID='{2}') and ChequeNo_Transaction={1} and   AccountHolderName='{3}' and LoanAmount={4}) select 4  else select -3", ilist[0], ilist[1], ilist[2], ilist[3], ilist[7]));

            //            string checkpayment = operationclass.ExecuteScalar4Command(string.Format(@"select isnull(Ecs_Amount,0) from tblPaymentEntry where convert(varchar(50),Cheque_Date,103)='{0}' and  chequeno={1}  
            //and AccountNo= (select distinct AccountNo from tbl_accountbankaccount where id='{2}') and isnull(Is_Cheque_Cash,0)=5",ilist[0], ilist[1], ilist[2], ilist[3], ilist[7]));


            string checkpayment = operationclass.ExecuteScalar4Command(string.Format(@"if exists(select  isnull(Ecs_Amount,0) from tblPaymentEntry a, tblBillEntry b   where convert(varchar(50),Cheque_Date,103)='{0}' and  chequeno={1} 
and AccountNo= (select distinct AccountNo from tbl_accountbankaccount where id='{2}')
and Ecs_Amount = '{4}' and  isnull(Is_Cheque_Cash,0)=5
and a.Bill_EntryNo=b.Bill_Id) select  " + ilist[7] + " else select 0", ilist[0], ilist[1], ilist[2], ilist[3], ilist[7]));


            string chk5 = operationclass.ExecuteScalar4Command(string.Format(@"if exists(select * from tblPaymentEntry a, tblBillEntry b   where convert(varchar(50),Cheque_Date,103)='{0}' and  chequeno={1} 
--and AccountNo='{2}'
and AccountNo= (select distinct AccountNo from tbl_accountbankaccount where id='{2}')
and 
(case when '{5}'='0' then case when Cheque_Amount = '{4}'
then 1 else 0 end else case when Ecs_Amount = '{4}' then 1 else 0 end end)=1
--Cheque_Amount={4} 
and a.Bill_EntryNo=b.Bill_Id) select 5  else select -3", ilist[0], ilist[1], ilist[2], ilist[3], ilist[7], checkpayment));

            string checkpayment1 = operationclass.ExecuteScalar4Command(string.Format(@"if exists(select  isnull(UPI_Amount,0) from tblSalePaymentEntry a, tblsalesentry b   where convert(varchar(50),Cheque_Date,103)='{0}' and  chequeno={1} 
and AccountNo= (select distinct AccountNo from tbl_accountbankaccount where id='{2}')
and UPI_Amount = '{4}' and  isnull(Is_Cheque_Cash,0)=7
and a.Bill_EntryNo=b.Bill_Id) select  " + ilist[7] + " else select 0", ilist[0], ilist[1], ilist[2], ilist[3], ilist[7]));


            string chk6 = operationclass.ExecuteScalar4Command(string.Format(@"if exists(select * from tblSalePaymentEntry a, tblsalesentry b   where convert(varchar(50),Cheque_Date,103)='{0}' and  chequeno={1} 
and AccountNo= (select AccountNo from tbl_accountbankaccount where id={2}) 
--and Cheque_Amount={4} 
and (case when '{5}'='0' then case when Cheque_Amount = '{4}'
then 1 else 0 end else case when UPI_Amount = '{4}' then 1 else 0 end end)=1
and a.Bill_EntryNo=b.Bill_Id) select 6  else select -3", ilist[0], ilist[1], ilist[2], ilist[3], ilist[7], checkpayment1));


            string chk7 = operationclass.ExecuteScalar4Command(string.Format(@"if exists(select * from tbl_AccountTransaction where convert(decimal(11,2),amount)={7} and  ChequeNo='{2}' and AccountId ={3} and TransactionType={5} and TransactionMode={6}) select 7  else select -3",
                Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[0], ilist[1], ilist[2], ilist[3], ilist[5], ilist[6], ilist[7], ilist[8]));

            string ch8 = operationclass.ExecuteScalar4Command(string.Format(@"if exists(select * from TblGSTPaymentEntry a, tblsalesentry b   where convert(varchar(50),Cheque_Date,103)='{0}' and  ChequeNo_RefrenceID='{1}' 
and AccountNo= (select AccountNo from tbl_accountbankaccount where id={2}) 
and Total = '{4}' and a.id=b.GST_ID and a.Acadamic_Year=b.Acadamic_Year) select 6  else select -3", ilist[0], ilist[1], ilist[2], ilist[3], ilist[7], checkpayment1));

            if (chk == "0")
            {
                //                insertstatement = string.Format(@"if exists(select * from tblExpenditure_Entry a,tblExpenditureMaster b  where Expenditure_Date='{1}' and cheque_no='{2}' and account='{3}' and a.amount={5} and b.Expenditure_Code=a.Expenditure_type and AccountHolderName='{4}'  )
                //begin update tblExpenditure_Entry set chkDepositeDate='{6}',Modified_on=getdate(),
                //Modified_by={0} where cheque_no='{2}' and account='{3}' and Expenditure_Date='{1}' and amount={5}
                //select 3
                //end else begin select -3 end", Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[0], ilist[1], ilist[2], ilist[3], ilist[7], ilist[8]);
                insertstatement = string.Format(@"if exists(select * from tblExpenditure_Entry a,tblExpenditureMaster b  where Expenditure_Date='{1}' and cheque_no='{2}' and a.amount={5} and b.Expenditure_Code=a.Expenditure_type and a.AccountHolderName='{4}'  )
begin update tblExpenditure_Entry set chkDepositeDate='{6}',Modified_on=getdate(),
Modified_by={0} where cheque_no='{2}' and AccountHolderName='{3}' and Expenditure_Date='{1}' and amount={5}
select 3
end else begin select -3 end", Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[0], ilist[1], ilist[2], ilist[3], ilist[7], ilist[8]);

            }
            else if (chk1 == "1")
            {
                insertstatement = string.Format(@"if exists(select * from DonationPaymet_Entry  where Expenditure_Date='{1}' and   cheque_no={2} and AccountNo=(select distinct AccountNo from tbl_accountbankaccount where id='{3}') and amount={5})
begin update DonationPaymet_Entry set chkDepositeDate='{6}',Modified_on=getdate(),
Modified_by={0} where cheque_no={2} and AccountNo=(select distinct AccountNo from tbl_accountbankaccount where id='{3}') and Expenditure_Date='{1}' and amount={5}
select 3
end else begin select -3 end", Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[0], ilist[1], ilist[2], ilist[3], ilist[7], ilist[8]);

            }
            else if (chk2 == "2")
            {
                insertstatement = string.Format(@"if exists(select * from tblBankIntrestEntry  where Intrest_Date='{1}' and  AccountNo='{3}' and Amount={5})
begin update tblBankIntrestEntry set chkDepositeDate='{6}',Modified_on=getdate(),
Modified_by={0} where  AccountNo='{3}' and Intrest_Date='{1}' and Amount={5}
select 3
end else begin select -3 end", Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[0], ilist[1], ilist[2], ilist[3], ilist[7], ilist[8]);

            }
            else if (chk3 == "3")
            {
                insertstatement = string.Format(@"if exists(select * from tblLoanaaccountentry  where Date='{1}' and  AccountNumber in (select AccountNo from tbl_AccountBankAccount where ID='{3}') and ReceivedAmount={5})
begin update tblLoanaaccountentry set chkDepositeDate='{6}',Modified_on=getdate(),
Modified_by={0} where ChequeNo={2} and  AccountNumber in (select AccountNo from tbl_AccountBankAccount where ID='{3}') and Date='{1}' and ReceivedAmount={5}
select 3
end else begin select -3 end", Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[0], ilist[1], ilist[2], ilist[3], ilist[7], ilist[8]);

            }
            else if (chkGiven3 == "3")
            {
                insertstatement = string.Format(@"if exists(select * from tblLoanAccountMaster  where Date='{1}' and  AccountNo in (select AccountNo from tbl_AccountBankAccount where ID='{3}') and LoanAmount={5})
begin update tblLoanAccountMaster set chkDepositeDate='{6}',Modified_on=getdate(),
Modified_by={0} where ChequeNo_Transaction={2} and  AccountNo in (select AccountNo from tbl_AccountBankAccount where ID='{3}') and Date='{1}' and LoanAmount={5}
select 3
end else begin select -3 end", Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[0], ilist[1], ilist[2], ilist[3], ilist[7], ilist[8]);

            }
            else if (chk4 == "4")
            {
                insertstatement = string.Format(@"if exists(select * from tblLoanAccountIncomeentry  where Date='{1}' and  AccountNumber in (select AccountNo from tbl_AccountBankAccount where ID='{3}') and ReceivedAmount={5})
begin update tblLoanAccountIncomeentry set chkDepositeDate='{6}',Modified_on=getdate(),
Modified_by={0} where ChequeNo={2} and  AccountNumber in (select AccountNo from tbl_AccountBankAccount where ID='{3}') and Date='{1}' and ReceivedAmount={5}
select 3
end else begin select -3 end", Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[0], ilist[1], ilist[2], ilist[3], ilist[7], ilist[8]);
            }            
            else if (chkTake4 == "4")
            {
                insertstatement = string.Format(@"if exists(select * from tblLoanAccountIncomeMaster  where Date='{1}' and  AccountNo in (select AccountNo from tbl_AccountBankAccount where ID='{3}') and LoanAmount={5})
begin update tblLoanAccountIncomeMaster set chkDepositeDate='{6}',Modified_on=getdate(),
Modified_by={0} where ChequeNo_Transaction={2} and  AccountNo in (select AccountNo from tbl_AccountBankAccount where ID='{3}') and Date='{1}' and LoanAmount={5}
select 3
end else begin select -3 end", Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[0], ilist[1], ilist[2], ilist[3], ilist[7], ilist[8]);
            }
            else if (chk5 == "5")
            {
                insertstatement = string.Format(@"if exists(select * from tblPaymentEntry  where  convert(varchar(50),Cheque_Date,103)='{1}' 
--and  AccountNo='{3}'
and AccountNo= (select distinct AccountNo from tbl_accountbankaccount where id='{3}')
and --Cheque_Amount={5}
(case when '{7}'='0' then case when Cheque_Amount = '{5}'
then 1 else 0 end else case when Ecs_Amount = '{5}' then 1 else 0 end end)=1

)
begin update tblPaymentEntry set chkDepositeDate='{6}',Modified_on=getdate(),
Modified_by={1} where ChequeNo={2} 
--and  AccountNo='{3}' 
and AccountNo= (select distinct AccountNo from tbl_accountbankaccount where id='{3}')
and convert(varchar(50),Cheque_Date,103)='{1}' and --Cheque_Amount={5}
(case when '{7}'='0' then case when Cheque_Amount = '{5}'
then 1 else 0 end else case when Ecs_Amount = '{5}' then 1 else 0 end end)=1
select 3
end else begin select -3 end", Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[0], ilist[1], ilist[2], ilist[3], ilist[7], ilist[8],checkpayment);
            }


            else if (chk6 == "6")
            {
                insertstatement = string.Format(@"if exists(select * from tblSalePaymentEntry  where  convert(varchar(50),Cheque_Date,103)='{1}' and  AccountNo= (select AccountNo from tbl_accountbankaccount where id={3}) 
--and Cheque_Amount={5}
and (case when '{7}'='0' then case when Cheque_Amount = '{5}'
then 1 else 0 end else case when UPI_Amount = '{5}' then 1 else 0 end end)=1
)
begin update tblSalePaymentEntry set chkDepositeDate='{6}',Modified_on=getdate(),
Modified_by={1} where ChequeNo={2} and  AccountNo= (select AccountNo from tbl_accountbankaccount where id={3}) and convert(varchar(50),Cheque_Date,103)='{1}' 
--and Cheque_Amount={5}
and (case when '{7}'='0' then case when Cheque_Amount = '{5}'
then 1 else 0 end else case when UPI_Amount = '{5}' then 1 else 0 end end)=1
select 3
end else begin select -3 end", Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[0], ilist[1], ilist[2], ilist[3], ilist[7], ilist[8], checkpayment1);
            }


            else if (chk7 == "7")
            {
                insertstatement = string.Format(@"if exists(select * from tbl_AccountTransaction where convert(decimal(11,2),amount)={7} and  ChequeNo='{2}' and AccountId='{3}' and TransactionType={5} and TransactionMode={6})
begin update tbl_AccountTransaction set chkDepositeDate='{8}',ModifiedOn=getdate(),
ModifiedBy={0} where  ChequeNo='{2}' and AccountId='{3}' and TransactionType={5} and TransactionMode={6} and convert(decimal(11,2),amount)={7}
select 3
end else begin select -3 end",
                               Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[0], ilist[1], ilist[2], ilist[3], ilist[5], ilist[6], ilist[7], ilist[8]);
            }

            else if (ch8 == "6")
            {
                insertstatement = string.Format(@"if exists(select * from TblGSTPaymentEntry  where  convert(varchar(50),Cheque_Date,103)='{1}' and  AccountNo= (select AccountNo from tbl_accountbankaccount where id={3}) 
and Total={5} and ChequeNo_RefrenceID={2}
)
begin update TblGSTPaymentEntry set chkDepositeDate='{6}',Modified_on=getdate(),
Modified_by={1} where ChequeNo_RefrenceID={2} and  AccountNo= (select AccountNo from tbl_accountbankaccount where id={3}) and convert(varchar(50),Cheque_Date,103)='{1}' 
and Total={5}
select 3
end else begin select -3 end", Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[0], ilist[1], ilist[2], ilist[3], ilist[7], ilist[8], checkpayment1);
            }
            strResult = operationclass.ExecuteScalar4Command(insertstatement);
        }
        catch (Exception ex)
        {
            return null;
        }
        return strResult;
    }





}