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

public partial class Accounts_TransactionEntry : System.Web.UI.Page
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
    public static string GetIncomeList()
    {
        string strResult = string.Empty;
        string qry = string.Empty;
        DataTable dtBanks = new DataTable();
        OperationClass operation = new OperationClass();

        qry = string.Format(@"SELECT Expenditure_code,Expenditure_Name FROM dbo.tblIncomeMaster where is_Cancel_Expenditure=0;");
        dtBanks = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dtBanks);

        return strResult;
    }

    [WebMethod]
    public static string GetBankList1()
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        DataTable dt = new DataTable();

        string qry = string.Format(@"SELECT ID,Cash_Account FROM tblCashAccount ORDER BY Cash_Account;");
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
    public static string GetBranchList(string BankId)
    {
        string strResult = string.Empty;
        string qry = string.Empty;
        DataTable dt = new DataTable();
        OperationClass operation = new OperationClass();

        qry = string.Format(@"SELECT Id, Branch FROM tbl_AccountBankMaster WHERE id = {0};", BankId);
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

        //qry = string.Format(@"SELECT Id, AccountNo FROM tbl_AccountBankAccount WHERE BankId = {0} AND Branch = {1};", BankId, BranchId);
        qry = string.Format(@"SELECT Id, AccountNo FROM tbl_AccountBankAccount WHERE BankId = {0} AND Branch =(SELECT distinct Branch FROM tbl_AccountBankMaster WHERE id =  {1});", BankId, BranchId);
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

    [WebMethod]
    public static string InsertCashTransfers(string Status, string TransDate, string CashAccount, int Account, string TransType, string TransMode, string BankId, string BranchId, string AccountNo, string GivenBy, string HandOverTo, string IFISCode, string Amount, string Description, string ChequeNo, string ChequeBankName, string ChequeBranchName, string SlipNo, string Section, string IncomeType)
    {
        string strResult = string.Empty;
        string qry = string.Empty;
        OperationClass operation = new OperationClass();
        string maibalance = "";

        DateTime TransactionDate = new DateTime();
        DateTime chequeDate = new DateTime();
         if (Account == 2)
        {
            string accountname = string.Format(@"select Cash_Account from tblCashAccount where ID={0}", CashAccount);
            DataTable name = operation.GetTable4Command(accountname);
            string CashierName = name.Rows[0]["Cash_Account"].ToString();
            HttpContext.Current.Session["name"] = CashierName;
        }
         try
         {

             TransactionDate = DateTime.ParseExact(TransDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
             TransDate = TransactionDate.ToString("MM/dd/yyyy");
             //if (Status == "2")
             //{
             //    chequeDate = DateTime.ParseExact(ChequeDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
             //    ChequeDate = chequeDate.ToString("MM/dd/yyyy");
             //}
             //else
             //{
             //    ChequeDate = "01/01/2018";      // Default date if date not available
             //}

             maibalance = operation.ExecuteScalar4Command(string.Format(@"select OpeningBalance from tbl_AccountBankAccount where id='{0}' 
             and branch='{1}' and bankid ='{2}'", AccountNo, BranchId, BankId));
             if (Convert.ToDecimal(maibalance) >= Convert.ToDecimal(Amount))
             {


                 if (Account == 1)
                 {
                     qry = string.Format(@"INSERT INTO tbl_AccountTransaction 
(TransactionDate, TransactionType, TransactionMode, BankId, BranchId, AccountId, ChequeNo, BankSlipNo, TransferBank, TransferBranch, Amount, [Description], GivenBy, TransferAcctNo, IFISCode, CreatedOn, CreatedBy, Acadmic_year,SectionName,IncomeType) VALUES
('" + TransDate + "', " + TransType + ", " + TransMode + ",'" + BankId + "', '" + BranchId + "', '" + AccountNo + "',  '" + ChequeNo + "','" + SlipNo + "', '" + ChequeBankName.ToUpper() + "', '" + ChequeBranchName.ToUpper() + "', '" + Amount + "', '" + Description.ToUpper() + "', '" + GivenBy.ToUpper() + "', '" + HandOverTo.ToUpper() + "', '" + IFISCode.ToUpper() + "', GETDATE(), " + Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString()) + ", " + Convert.ToInt32(HttpContext.Current.Session["Year"].ToString()) + ",'" + Section + "','" + IncomeType + "'); SELECT @@IDENTITY;");

                     decimal convertamount = Convert.ToDecimal(Amount);

                     string checkprevopenbalance = operation.ExecuteScalar4Command(string.Format(@"select openingbalance from tbl_AccountBankAccount where bankId={0} and Branch='{1}' and Id='{2}'", BankId, BranchId, AccountNo));

                     string updateopenbalance = operation.ExecuteScalar4Command(string.Format(@"update tbl_AccountBankAccount set openingbalance={0}-{3} where bankid={4} and branch='{1}' and Id='{2}'", checkprevopenbalance, BranchId, AccountNo, convertamount, BankId));
                 }
                 else
                 {
                     string name = (string)HttpContext.Current.Session["name"];

                     qry = string.Format(@"INSERT INTO tblCashTransaction 
(TransactionDate, TransactionType, TransactionMode, AccountId,Cashname,ChequeNo, ChequeBankName, ChequeBranch, Amount, [Description], CreatedBy, CreatedOn, Acadmic_year)
VALUES 
('" + TransDate + "', '" + TransType + "', '" + TransMode + "', '" + CashAccount + "','" + name.ToUpper() + "','" + ChequeNo + "',  '" + ChequeBankName.ToUpper() + "', '" + ChequeBranchName.ToUpper() + "', '" + Amount + "', '" + Description.ToUpper() + "', '" + Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString()) + "', GETDATE(), " + Convert.ToInt32(HttpContext.Current.Session["Year"].ToString()) + "); SELECT 10;");

                     decimal convertamount = Convert.ToDecimal(Amount);

                     string checkprevopenbalance = operation.ExecuteScalar4Command(string.Format(@"select openingbalance from tbl_AccountBankAccount where bankId={0} and Branch='{1}' and Id='{2}'", BankId, BranchId, AccountNo));

                     string updateopenbalance = operation.ExecuteScalar4Command(string.Format(@"update tbl_AccountBankAccount set openingbalance={0}-{3} where bankid={4} and branch='{1}' and Id='{2}'", checkprevopenbalance, BranchId, AccountNo, convertamount, BankId));

                 }
             }

             strResult = operation.ExecuteScalar4Command(qry);
         }
         catch (Exception a)
         { 
         }
        return strResult;
    }

    [WebMethod]
    public static string RegisterDeposits(string Status, string TransDate, string CashAccount, int Account, string TransType, string TransMode, string BankId, string BranchId, string AccountNo, string BankSlip, string Amount, string Description, string ChequeNo, string ChequeDate, string ChequeBankName, string ChequeBranchName, string Section, string IncomeType)
    {
        string strResult = string.Empty;
        string qry = string.Empty;


        string updateopenbalance = "";

        OperationClass operation = new OperationClass();
        DateTime TransactionDate = new DateTime();
        DateTime chequeDate = new DateTime();
        if (Account == 2)
        {
            string accountname = string.Format(@"select Cash_Account from tblCashAccount where ID={0}", CashAccount);
            DataTable name = operation.GetTable4Command(accountname);
            string CashierName = name.Rows[0]["Cash_Account"].ToString();
            HttpContext.Current.Session["name"] = CashierName;
        }
        try
        {
            TransactionDate = DateTime.ParseExact(TransDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            TransDate = TransactionDate.ToString("MM/dd/yyyy");
            if (Status == "2")
            {
                chequeDate = DateTime.ParseExact(ChequeDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ChequeDate = chequeDate.ToString("MM/dd/yyyy");
            }
            else
            {
                ChequeDate = "01/01/2018";      // Default date if date not available
            }



            if (Account == 1)
            {
                qry = string.Format(@"INSERT INTO tbl_AccountTransaction 
(TransactionDate, TransactionType, TransactionMode, BankId, BranchId, AccountId, BankSlipNo, ChequeNo, ChequeDate, ChequeBankName, ChequeBranch, Amount, [Description], CreatedBy, CreatedOn, Acadmic_year,SectionName,IncomeType)
VALUES 
('" + TransDate + "', '" + TransType + "', '" + TransMode + "', '" + BankId + "', '" + BranchId + "', '" + AccountNo + "', '" + BankSlip.ToUpper() + "', '" + ChequeNo + "', '" + ChequeDate.ToUpper() + "', '" + ChequeBankName.ToUpper() + "', '" + ChequeBranchName.ToUpper() + "', '" + Amount + "', '" + Description.ToUpper() + "', '" + Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString()) + "', GETDATE(), " + Convert.ToInt32(HttpContext.Current.Session["Year"].ToString()) + ",'" + Section + "','" + IncomeType + "'); SELECT @@IDENTITY;");

                decimal convertamount = Convert.ToDecimal(Amount);

                string checkprevopenbalance = operation.ExecuteScalar4Command(string.Format(@"select openingbalance from tbl_AccountBankAccount where bankId={0} and Branch='{1}' and Id='{2}'", BankId, BranchId, AccountNo));

                updateopenbalance = operation.ExecuteScalar4Command(string.Format(@"update tbl_AccountBankAccount set openingbalance={0}+{3} where bankid={4} and branch='{1}' and Id='{2}'", checkprevopenbalance, BranchId, AccountNo, convertamount, BankId));

                // updateopenbalance = operation.ExecuteScalar4Command(string.Format(@"update tbl_AccountTransaction set totalamount={0}+{3} where bankid={4} and branchid='{1}' and Id='{2}'", checkprevopenbalance, BranchId, AccountNo, convertamount, BankId));

            }
            else
            {
                string name = (string)HttpContext.Current.Session["name"];

                qry = string.Format(@"INSERT INTO tblCashTransaction 
(TransactionDate, TransactionType, TransactionMode, AccountId,Cashname,ChequeNo, ChequeDate, ChequeBankName, ChequeBranch, Amount, [Description], CreatedBy, CreatedOn, Acadmic_year,SectionName)
VALUES 
('" + TransDate + "', '" + TransType + "', '" + TransMode + "', '" + CashAccount + "','" + name.ToUpper() + "','" + ChequeNo + "', '" + ChequeDate.ToUpper() + "', '" + ChequeBankName.ToUpper() + "', '" + ChequeBranchName.ToUpper() + "', '" + Amount + "', '" + Description.ToUpper() + "', '" + Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString()) + "', GETDATE(), " + Convert.ToInt32(HttpContext.Current.Session["Year"].ToString()) + ",'" + Section + "'); SELECT 10;");

                decimal convertamount = Convert.ToDecimal(Amount);

                string checkprevopenbalance = operation.ExecuteScalar4Command(string.Format(@"select openingbalance from tbl_AccountBankAccount where bankId={0} and Branch='{1}' and Id='{2}'", BankId, BranchId, AccountNo));


                updateopenbalance = operation.ExecuteScalar4Command(string.Format(@"update tbl_AccountBankAccount set openingbalance={0}+{3} where bankid={4} and branch='{1}' and Id='{2}'", checkprevopenbalance, BranchId, AccountNo, convertamount, BankId));

                //updateopenbalance = operation.ExecuteScalar4Command(string.Format(@"update tbl_AccountTransaction set totalamount={0}+{3} where bankid={4} and branch='{1}' and Id='{2}'", checkprevopenbalance, BranchId, AccountNo, convertamount, BankId));

            }

            strResult = operation.ExecuteScalar4Command(qry);
        }
        catch (Exception a)
        {
        }
        return strResult;
    }

    [WebMethod]
    public static string RegisterWithdrawls(string Status, string TransDate, string CashAccount, int Account, string TransType, string TransMode, string BankId, string BranchId, string AccountNo, string BankSlip, string Amount, string Description, string ChequeNo, string ChequeDate, string ChequeBankName, string ChequeBranchName, string Section, string IncomeType)
    {
        string strResult = string.Empty;
        string qry = string.Empty;
        OperationClass operation = new OperationClass();
        string maibalance = "";

        if (Account == 2)
        {
            string accountname = string.Format(@"select Cash_Account from tblCashAccount where ID={0}", CashAccount);
            DataTable name = operation.GetTable4Command(accountname);
            string CashierName = name.Rows[0]["Cash_Account"].ToString();
            HttpContext.Current.Session["name"] = CashierName;
        }
        try
        {
            DateTime TransactionDate = new DateTime();
            DateTime chequeDate = new DateTime();

            TransactionDate = DateTime.ParseExact(TransDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            TransDate = TransactionDate.ToString("MM/dd/yyyy");
            if (Status == "2")
            {
                chequeDate = DateTime.ParseExact(ChequeDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ChequeDate = chequeDate.ToString("MM/dd/yyyy");
            }
            else
            {
                ChequeDate = "01/01/1900";      // Default date if date not available
            }
            maibalance = operation.ExecuteScalar4Command(string.Format(@"select OpeningBalance from tbl_AccountBankAccount where id='{0}' 
             and branch='{1}' and bankid ='{2}'", AccountNo, BranchId, BankId));
            if (Convert.ToDecimal(maibalance) >= Convert.ToDecimal(Amount))
            {
                //   for Bank
                if (Account == 1)
                {
                    qry = string.Format(@"INSERT INTO tbl_AccountTransaction 
(TransactionDate, TransactionType, TransactionMode, BankId, BranchId, AccountId, BankSlipNo, ChequeNo, ChequeDate, ChequeBankName, ChequeBranch, Amount, [Description], CreatedBy, CreatedOn, Acadmic_year,SectionName,IncomeType)
VALUES 
('" + TransDate + "', '" + TransType + "', '" + TransMode + "', '" + BankId + "', '" + BranchId + "', '" + AccountNo + "', '" + BankSlip.ToUpper() + "', '" + ChequeNo + "', '" + ChequeDate.ToUpper() + "', '" + ChequeBankName.ToUpper() + "', '" + ChequeBranchName.ToUpper() + "', '" + Amount + "', '" + Description.ToUpper() + "', '" + Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString()) + "', GETDATE(), " + Convert.ToInt32(HttpContext.Current.Session["Year"].ToString()) + ",'" + Section + "','" + IncomeType + "'); SELECT @@IDENTITY;");

                    decimal convertamount = Convert.ToDecimal(Amount);

                    string checkprevopenbalance = operation.ExecuteScalar4Command(string.Format(@"select openingbalance from tbl_AccountBankAccount where bankId={0} and Branch='{1}' and Id='{2}'", BankId, BranchId, AccountNo));
                    string updateopenbalance = operation.ExecuteScalar4Command(string.Format(@"update tbl_AccountBankAccount set openingbalance={0}-{3} where bankid={4} and branch='{1}' and Id='{2}'", checkprevopenbalance, BranchId, AccountNo, convertamount, BankId));


                }
                else//  for Cash Account
                {
                    string name = (string)HttpContext.Current.Session["name"];

                    qry = string.Format(@"INSERT INTO tblCashTransaction 
(TransactionDate, TransactionType, TransactionMode, AccountId,Cashname,ChequeNo, ChequeDate, ChequeBankName, ChequeBranch, Amount, [Description], CreatedBy, CreatedOn, Acadmic_year)
VALUES 
('" + TransDate + "', '" + TransType + "', '" + TransMode + "', '" + CashAccount + "','" + name.ToUpper() + "','" + ChequeNo + "', '" + ChequeDate.ToUpper() + "', '" + ChequeBankName.ToUpper() + "', '" + ChequeBranchName.ToUpper() + "', '" + Amount + "', '" + Description.ToUpper() + "', '" + Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString()) + "', GETDATE(), " + Convert.ToInt32(HttpContext.Current.Session["Year"].ToString()) + "); SELECT 10;");


                }
                strResult = operation.ExecuteScalar4Command(qry);
            }
        }
        catch (Exception a)
        {
        }
        return strResult;
    }

    [WebMethod]
    public static string Getsection(string AccountNumber)
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        System.Data.DataTable dt = new System.Data.DataTable();
        string qry = string.Format(@"select id,AccountHolderName1 as AccountHolderName from tbl_accountbankaccount  where id={0} ", AccountNumber);
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

    [WebMethod]
    public static string InsertupdateCourseDetails(List<string> ilist)
    {
        string strResult = string.Empty;
        string qry = string.Empty;
        OperationClass operation = new OperationClass();
        string maibalance = "";

        DateTime TransactionDate = new DateTime();
        DateTime chequeDate = new DateTime();
        if (ilist[2] == "2")
        {
            string accountname = string.Format(@"select Cash_Account from tblCashAccount where ID={0}", ilist[7]);
            DataTable name = operation.GetTable4Command(accountname);
            string CashierName = name.Rows[0]["Cash_Account"].ToString();
            HttpContext.Current.Session["name"] = CashierName;
        }
        try
        {
            TransactionDate = DateTime.ParseExact(ilist[0], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            ilist[0] = TransactionDate.ToString("MM/dd/yyyy");
            //if (Status == "2")
            //{
            //    chequeDate = DateTime.ParseExact(ChequeDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            //    ChequeDate = chequeDate.ToString("MM/dd/yyyy");
            //}
            //else
            //{
            //    ChequeDate = "01/01/2018";      // Default date if date not available
            //}
            maibalance = operation.ExecuteScalar4Command(string.Format(@"select OpeningBalance from tbl_AccountBankAccount where id='{0}' 
             and branch='{1}' and bankid ='{2}'", ilist[7], ilist[6], ilist[5]));

         //   if (Convert.ToDecimal(maibalance) <= Convert.ToDecimal(ilist[15]))
            //if (Convert.ToDecimal(ilist[15]) <= Convert.ToDecimal(maibalance))
            //{
                if (ilist[2] =="1")
                {
                     DataTable ifexist= new DataTable();
                     ifexist = operation.GetTable4Command(string.Format(@"select * from tbl_AccountTransaction where TransactionDate='{0}'  and ChequeNo='{1}'  and  BatchName='{2}'  ",ilist[0],ilist[14], ilist[18]));
                     if (ifexist.Rows.Count == 0)
                     {
                         qry = string.Format(@"INSERT INTO tbl_AccountTransaction 
(TransactionDate, TransactionType, TransactionMode, BankId, BranchId, AccountId, ChequeNo, BankSlipNo, TransferBank, TransferBranch, Amount, [Description],  CreatedOn, CreatedBy, Acadmic_year,SectionName,IncomeType,BatchName) VALUES
('" + ilist[0] + "', " + ilist[3] + ", " + ilist[4] + ",'" + ilist[5] + "', '" + ilist[6] + "', '" + ilist[7] + "',  '" + ilist[14] + "','" + ilist[8] + "','','','" + ilist[15] + "', '" + ilist[17].ToUpper() + "', GETDATE(), " + Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString()) + ", " + Convert.ToInt32(HttpContext.Current.Session["Year"].ToString()) + ",'" + ilist[13] + "','" + ilist[16] + "','" + ilist[18] + "'); SELECT @@IDENTITY;");

                         decimal convertamount = Convert.ToDecimal(ilist[15]);
                         string checkprevopenbalance = operation.ExecuteScalar4Command(string.Format(@"select openingbalance from tbl_AccountBankAccount where bankId={0} and Branch='{1}' and Id='{2}'", ilist[5], ilist[6], ilist[7]));
                         string updateopenbalance = operation.ExecuteScalar4Command(string.Format(@"update tbl_AccountBankAccount set openingbalance={0}+{3} where bankid={4} and branch='{1}' and Id='{2}'", checkprevopenbalance, ilist[6], ilist[7], convertamount, ilist[5]));
                         strResult = operation.ExecuteScalar4Command(qry);
                     }
                     else
                     {
                         strResult = "Ranjeet";
                     }


                }
                else
                {
                    string name = (string)HttpContext.Current.Session["name"];

                    qry = string.Format(@"INSERT INTO tblCashTransaction 
(TransactionDate, TransactionType, TransactionMode, AccountId,Cashname,ChequeNo, Amount, [Description], CreatedBy, CreatedOn, Acadmic_year)
VALUES 
('" + ilist[0] + "', '" + ilist[3] + "', '" + ilist[4] + "', '" + ilist[7] + "','" + name.ToUpper() + "','" + ilist[11] + "','" + ilist[9] + "', '" + ilist[10].ToUpper() + "', '" + Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString()) + "', GETDATE(), " + Convert.ToInt32(HttpContext.Current.Session["Year"].ToString()) + "); SELECT 10;");

                    decimal convertamount = Convert.ToDecimal(ilist[15]);

                    string checkprevopenbalance = operation.ExecuteScalar4Command(string.Format(@"select openingbalance from tbl_AccountBankAccount where bankId={0} and Branch='{1}' and Id='{2}'", ilist[5], ilist[6], ilist[7]));

                    string updateopenbalance = operation.ExecuteScalar4Command(string.Format(@"update tbl_AccountBankAccount set openingbalance={0}+{3} where bankid={4} and branch='{1}' and Id='{2}'", checkprevopenbalance, ilist[6], ilist[7], convertamount, ilist[5]));
                    strResult = operation.ExecuteScalar4Command(qry);
                }
            //}
           // strResult = operation.ExecuteScalar4Command(qry);
        }
        catch (Exception ex)
        {
            return null;
        }
        return strResult;
    }

    [WebMethod]
    public static List<BusinessEntities> GetExistingCourseDetails(string TransDate, string TransactionMode, string Section)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        DataTable dt = new DataTable();
        DataTable dt1 = new DataTable();
        DataTable dt2 = new DataTable();
        DataTable dt3 = new DataTable();
        DataTable dt4 = new DataTable();
        DateTime dateend = new DateTime();
        string enddate = "";

        string condition = "";
        if (TransactionMode != "1")
        {
            condition += "and ISNULL(a.Cheque_DD_No, 0) != 0";
        }
        if (TransactionMode == "1")
        {
            condition += "and ISNULL(a.Cheque_DD_No, 0) = 0 ";
        }


        dateend = DateTime.ParseExact(TransDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
        enddate = dateend.ToString("MM/dd/yyyy");
        try
        {
            string sql = string.Format(@"select distinct receipt_no 'Receipt No',applicant_type'Student Code'
,(isnull(fee_paid,0)+ISNULL(charityfee,0)) 'Amount',

case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
when  paymentmode=4 then 'Pay Order /'+Cheque_DD_No  when  paymentmode=5 then 'Card /'+Cheque_DD_No  
when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
else 'Cash' end 'Payment Mode',Cheque_DD_No
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and 
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name and  a.Division=d.division {3}  and  DATEDIFF(d,convert(varchar,a.admission_date,101),'{0}')<=0 and DATEDIFF(d,convert(varchar,a.admission_date,101), '{0}')>=0and a.Batch_Code='{2}'  and a.paymentmode={1}
union all
select distinct receipt_no 'Receipt No',convert(varchar,applicant_no) 'Student Code',
receipt_amount 'Amount' ,

case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
when  paymentmode=4 then 'Pay Order /'+Cheque_DD_No  when  paymentmode=5 then 'Card /'+Cheque_DD_No  
when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
else 'Cash' end 'Payment Mode',Cheque_DD_No  
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) {3}
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name  and a.paymentmode={1} 
 and  DATEDIFF(d,convert(varchar,a.created_on,101),'{0}')<=0 and DATEDIFF(d,convert(varchar,a.created_on,101), ' {0}')>=0and a.Batch_Code='{2}' ", enddate, TransactionMode, Section, condition);

            //string sql = string.Format("select * from tblcoursemaster where upper(BatchCode)='{0}' and semester={1} and Acadmic_Year={2} and class_name=(rtrim(ltrim('{3}')))");
            DataTable dtsubject = opration.GetTable4Command(sql);

            decimal totalamount = 0;
    
            foreach (DataRow row in dtsubject.Rows)
            {
                BusinessEntities bussiness = new BusinessEntities();

                bussiness.DD = Convert.ToString(row["Cheque_DD_No"]);
                bussiness.Amount = Convert.ToDecimal(row["Amount"]);
                totalamount += Convert.ToDecimal(row["Amount"]);
                bussiness.TotalFee = totalamount;

                ilist.Add(bussiness);
            }

            HttpContext.Current.Session["ppAmount"] = 0;
            HttpContext.Current.Session["ppAmount"] = totalamount;
            
        }
        catch (Exception)
        {

        }
        HttpContext.Current.Session["ilist"] = ilist;
        return ilist;
    }


    [WebMethod]
    public static string GetExistingCourseDetailsForTotal(string TransDate, string TransactionMode, string Section)
    {
        decimal totalamount = 0;
        string totalamountpp = "";
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        DataTable dt = new DataTable();
        DataTable dt1 = new DataTable();
        DataTable dt2 = new DataTable();
        DataTable dt3 = new DataTable();
        DataTable dt4 = new DataTable();
        DateTime dateend = new DateTime();
        string enddate = "";


        dateend = DateTime.ParseExact(TransDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
        enddate = dateend.ToString("MM/dd/yyyy");
        try
        {
            string sql = string.Format(@"select distinct receipt_no 'Receipt No',applicant_type'Student Code'
,(isnull(fee_paid,0)+ISNULL(charityfee,0)) 'Amount',

case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
when  paymentmode=4 then 'Pay Order /'+Cheque_DD_No  when  paymentmode=5 then 'Card /'+Cheque_DD_No  
when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
else 'Cash' end 'Payment Mode',Cheque_DD_No
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and 
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name and  a.Division=d.division and ISNULL(a.Cheque_DD_No, 0) != 0   and  DATEDIFF(d,convert(varchar,a.admission_date,101),'{0}')<=0 and DATEDIFF(d,convert(varchar,a.admission_date,101), '{0}')>=0and a.Batch_Code='{2}'  and a.paymentmode={1}
union all
select distinct receipt_no 'Receipt No',convert(varchar,applicant_no) 'Student Code',
receipt_amount 'Amount' ,
case when Fee_Type=5 then 'UNIFORM'  when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'ADDITIONAL' when Fee_Type=8 then 'Transfer' 
when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' 
END	 'Fee Type' ,Cheque_DD_No
  
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) and ISNULL(a.Cheque_DD_No, 0) != 0 
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name  and a.paymentmode={1} 
 and  DATEDIFF(d,convert(varchar,a.created_on,101),'{0}')<=0 and DATEDIFF(d,convert(varchar,a.created_on,101), ' {0}')>=0and a.Batch_Code='{2}' ", enddate, TransactionMode, Section);

            //string sql = string.Format("select * from tblcoursemaster where upper(BatchCode)='{0}' and semester={1} and Acadmic_Year={2} and class_name=(rtrim(ltrim('{3}')))");
            DataTable dtsubject = opration.GetTable4Command(sql);

           
            foreach (DataRow row in dtsubject.Rows)
            {
                BusinessEntities bussiness = new BusinessEntities();

                bussiness.DD = Convert.ToString(row["Cheque_DD_No"]);
                bussiness.Amount = Convert.ToDecimal(row["Amount"]);
                totalamount += Convert.ToDecimal(row["Amount"]);
                // bussiness.TotalFee = totalamount;
                totalamountpp = Convert.ToString(totalamount);
                ilist.Add(bussiness);
            }

          

        }
        catch (Exception)
        {

        }

        return totalamountpp;
    }


}